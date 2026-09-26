using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataBaseLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddCalculateLoyaltyPointsStoredProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_CalculateLoyaltyPoints
                AS
                BEGIN
                    SET NOCOUNT ON;

                    -- ============================================================
                    -- STEP 1: Insert earned points for each sale, respecting
                    --         the customer's group when selecting the program.
                    --
                    --  Priority:  1. Active program assigned to customer's group
                    --             2. Active global program (CustomerGroupId IS NULL)
                    -- ============================================================
                    INSERT INTO LoyaltyPoints (
                        CustomerId, OrderId, PointsEarned, PointsRedeemed,
                        TransactionType, ReferenceNumber, Notes, CreatedAt, CompanyId, ShopId
                    )
                    SELECT
                        s.CustomerId,
                        s.SaleId,
                        FLOOR(
                            (s.TotalAmount /
                             CASE WHEN ISNULL(p.PointsPerRupee, 0) = 0 THEN 1
                                  ELSE p.PointsPerRupee END)
                            * ISNULL(p.RewardValue, 1)
                        ) AS PointsEarned,
                        0, 'Earned', s.SaleNumber,
                        CONCAT('Earned from Sale ', s.SaleNumber, ' (', p.ProgramName, ')'),
                        s.CreatedAt, s.CompanyId, s.ShopId
                    FROM Sales s
                    -- Resolve the best program for this customer's group
                    CROSS APPLY (
                        SELECT TOP 1
                            lp.ProgramId, lp.ProgramName, lp.PointsPerRupee, lp.RewardValue
                        FROM LoyaltyProgram lp
                        JOIN Customers c2 ON c2.CustomerId = s.CustomerId
                        WHERE lp.IsActive = 1
                          AND (lp.StartDate IS NULL OR lp.StartDate <= GETUTCDATE())
                          AND (lp.EndDate   IS NULL OR lp.EndDate   >= GETUTCDATE())
                          AND lp.PointsPerRupee > 0
                          AND (lp.CustomerGroupId IS NULL OR lp.CustomerGroupId = c2.CustomerGroupId)
                        ORDER BY
                            CASE WHEN lp.CustomerGroupId = c2.CustomerGroupId THEN 0 ELSE 1 END ASC,
                            lp.PointsPerRupee DESC
                    ) p
                    WHERE s.CustomerId IS NOT NULL
                      AND NOT EXISTS (
                          SELECT 1 FROM LoyaltyPoints lp2
                          WHERE lp2.OrderId = s.SaleId AND lp2.TransactionType = 'Earned'
                      )
                      AND FLOOR(
                            (s.TotalAmount /
                             CASE WHEN ISNULL(p.PointsPerRupee, 0) = 0 THEN 1
                                  ELSE p.PointsPerRupee END)
                            * ISNULL(p.RewardValue, 1)
                          ) > 0;

                    -- ============================================================
                    -- STEP 2: Recalculate TotalPurchases, balance and Tier
                    --         for every customer (group-aware tier resolution).
                    -- ============================================================
                    WITH CustomerTotals AS (
                        SELECT
                            c.CustomerId,
                            c.CustomerGroupId,
                            ISNULL(s.TotalPurchases, 0) AS CalculatedTotalPurchases,
                            ISNULL(lp.Balance, 0)       AS CalculatedLoyaltyPoints,
                            ISNULL(lp.TotalEarned, 0)   AS TotalEarnedPoints
                        FROM Customers c
                        OUTER APPLY (
                            SELECT SUM(TotalAmount) AS TotalPurchases
                            FROM Sales WHERE CustomerId = c.CustomerId
                        ) s
                        OUTER APPLY (
                            SELECT
                                SUM(ISNULL(PointsEarned, 0) - ISNULL(PointsRedeemed, 0)) AS Balance,
                                SUM(ISNULL(PointsEarned, 0)) AS TotalEarned
                            FROM LoyaltyPoints WHERE CustomerId = c.CustomerId
                        ) lp
                    ),
                    CustomerTiers AS (
                        SELECT
                            ct.CustomerId,
                            ct.CalculatedTotalPurchases,
                            ct.CalculatedLoyaltyPoints,
                            ISNULL((
                                SELECT TOP 1 lp.Tier
                                FROM LoyaltyProgram lp
                                WHERE lp.IsActive = 1
                                  AND (lp.MinPoints IS NULL OR ct.TotalEarnedPoints >= lp.MinPoints)
                                  AND (lp.MaxPoints IS NULL OR ct.TotalEarnedPoints <= lp.MaxPoints)
                                  AND (lp.CustomerGroupId IS NULL OR lp.CustomerGroupId = ct.CustomerGroupId)
                                ORDER BY
                                    CASE WHEN lp.CustomerGroupId = ct.CustomerGroupId THEN 0 ELSE 1 END ASC,
                                    lp.MinPoints DESC
                            ), 'Standard') AS CalculatedTier
                        FROM CustomerTotals ct
                    )
                    UPDATE c
                    SET
                        TotalPurchases = ct.CalculatedTotalPurchases,
                        LoyaltyPoints  = ct.CalculatedLoyaltyPoints,
                        LoyaltyTier    = ct.CalculatedTier,
                        UpdatedAt      = GETUTCDATE()
                    FROM Customers c
                    JOIN CustomerTiers ct ON c.CustomerId = ct.CustomerId;

                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE sp_CalculateLoyaltyPoints;");
        }
    }
}
