-- Seed 'Inventory Reports' Menu
DECLARE @ParentMenuId INT;

-- Find parent menu ID for Inventory
SELECT @ParentMenuId = MenuId 
FROM Menus 
WHERE MenuName = 'Inventory' AND ParentMenuId IS NULL;

-- Fallback if Inventory parent menu is missing
IF @ParentMenuId IS NULL
BEGIN
    SELECT @ParentMenuId = MenuId
    FROM Menus
    WHERE MenuName = 'Inventory';
END

DECLARE @NewMenuId INT;

IF NOT EXISTS (SELECT 1 FROM Menus WHERE MenuName = 'Inventory Reports' AND ControllerName = 'InventoryReports')
BEGIN
    INSERT INTO Menus (MenuName, ControllerName, ActionName, Icon, ParentMenuId, IsActive, DisplayOrder)
    VALUES ('Inventory Reports', 'InventoryReports', 'Index', 'fas fa-chart-bar', @ParentMenuId, 1, 9);
    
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
    SELECT @NewMenuId = MenuId FROM Menus WHERE MenuName = 'Inventory Reports' AND ControllerName = 'InventoryReports';
    
    -- Make sure Administrator has permission
    IF NOT EXISTS (SELECT 1 FROM RoleMenus WHERE RoleId = 1 AND MenuId = @NewMenuId)
    BEGIN
        INSERT INTO RoleMenus (RoleId, MenuId, CanView, CanAdd, CanEdit, CanDelete)
        VALUES (1, @NewMenuId, 1, 1, 1, 1);
    END
END
GO
