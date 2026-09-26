USE [RT_Solution_db];
GO

DECLARE @ParentMenuId INT;

-- 1. Try to find the parent menu of the ProductList menu item
SELECT @ParentMenuId = ParentMenuId 
FROM Menus 
WHERE ControllerName = 'Definition' AND ActionName = 'ProductList' AND ParentMenuId IS NOT NULL;

-- 2. Fallback to any menu called 'Definition' or 'Setup' or 'Product Definition'
IF @ParentMenuId IS NULL
BEGIN
    SELECT @ParentMenuId = MenuId 
    FROM Menus 
    WHERE MenuName IN ('Definition', 'Setup', 'Product Definition', 'Security & Access');
END

-- 3. Insert the "Pricing Template" menu item
DECLARE @NewMenuId INT;

IF NOT EXISTS (SELECT 1 FROM Menus WHERE MenuName = 'Pricing Template' AND ControllerName = 'Definition' AND ActionName = 'PricingTemplate')
BEGIN
    INSERT INTO Menus (MenuName, ControllerName, ActionName, Icon, ParentMenuId, IsActive, DisplayOrder)
    VALUES ('Pricing Template', 'Definition', 'PricingTemplate', 'fas fa-tags', @ParentMenuId, 1, 15);
    
    SET @NewMenuId = SCOPE_IDENTITY();
    PRINT 'Pricing Template menu inserted.';
END
ELSE
BEGIN
    SELECT @NewMenuId = MenuId 
    FROM Menus 
    WHERE MenuName = 'Pricing Template' AND ControllerName = 'Definition' AND ActionName = 'PricingTemplate';
    PRINT 'Pricing Template menu already exists.';
END

-- 4. Grant permission to Administrator (RoleId = 1)
IF @NewMenuId IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM RoleMenus WHERE RoleId = 1 AND MenuId = @NewMenuId)
    BEGIN
        INSERT INTO RoleMenus (RoleId, MenuId, CanView, CanAdd, CanEdit, CanDelete)
        VALUES (1, @NewMenuId, 1, 1, 1, 1);
        PRINT 'Administrator permission granted for Pricing Template menu.';
    END
    ELSE
    BEGIN
        PRINT 'Administrator permission already exists for Pricing Template menu.';
    END
END
GO
