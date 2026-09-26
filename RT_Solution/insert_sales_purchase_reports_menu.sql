-- Seed 'Sales & Purchase Reports' Root Menu
DECLARE @NewMenuId INT;

IF NOT EXISTS (SELECT 1 FROM Menus WHERE MenuName = 'Sales & Purchase Reports' AND ControllerName = 'SalesPurchaseReports')
BEGIN
    INSERT INTO Menus (MenuName, ControllerName, ActionName, Icon, ParentMenuId, IsActive, DisplayOrder)
    VALUES ('Sales & Purchase Reports', 'SalesPurchaseReports', 'Index', 'fas fa-chart-line', NULL, 1, 48);
    
    SET @NewMenuId = SCOPE_IDENTITY();
    
    -- Grant viewing permission to Administrator (RoleId = 1)
    IF NOT EXISTS (SELECT 1 FROM RoleMenus WHERE RoleId = 1 AND MenuId = @NewMenuId)
    BEGIN
        INSERT INTO RoleMenus (RoleId, MenuId, CanView, CanAdd, CanEdit, CanDelete)
        VALUES (1, @NewMenuId, 1, 1, 1, 1);
    END
END
ELSE
BEGIN
    SELECT @NewMenuId = MenuId FROM Menus WHERE MenuName = 'Sales & Purchase Reports' AND ControllerName = 'SalesPurchaseReports';
    
    -- Make sure Administrator has permission
    IF NOT EXISTS (SELECT 1 FROM RoleMenus WHERE RoleId = 1 AND MenuId = @NewMenuId)
    BEGIN
        INSERT INTO RoleMenus (RoleId, MenuId, CanView, CanAdd, CanEdit, CanDelete)
        VALUES (1, @NewMenuId, 1, 1, 1, 1);
    END
END
GO
