-- ============================================================
-- Insert 'Reports Hub' as a top-level menu item
-- Controller: ReportsHub | Action: Index
-- Icon: fas fa-layer-group
-- ============================================================

DECLARE @NewMenuId INT;

IF NOT EXISTS (
    SELECT 1 FROM Menus 
    WHERE MenuName = 'Reports Hub' AND ControllerName = 'ReportsHub'
)
BEGIN
    INSERT INTO Menus (MenuName, ControllerName, ActionName, Icon, ParentMenuId, IsActive, DisplayOrder)
    VALUES ('Reports Hub', 'ReportsHub', 'Index', 'fas fa-layer-group', NULL, 1, 49);

    SET @NewMenuId = SCOPE_IDENTITY();

    PRINT 'Reports Hub menu inserted with MenuId = ' + CAST(@NewMenuId AS VARCHAR);

    -- Grant full permission to Administrator role (RoleId = 1)
    IF NOT EXISTS (SELECT 1 FROM RoleMenus WHERE RoleId = 1 AND MenuId = @NewMenuId)
    BEGIN
        INSERT INTO RoleMenus (RoleId, MenuId, CanView, CanAdd, CanEdit, CanDelete)
        VALUES (1, @NewMenuId, 1, 1, 1, 1);
        PRINT 'Administrator permission granted.';
    END
END
ELSE
BEGIN
    SELECT @NewMenuId = MenuId 
    FROM Menus 
    WHERE MenuName = 'Reports Hub' AND ControllerName = 'ReportsHub';

    PRINT 'Reports Hub menu already exists with MenuId = ' + CAST(@NewMenuId AS VARCHAR);

    -- Ensure Administrator permission exists
    IF NOT EXISTS (SELECT 1 FROM RoleMenus WHERE RoleId = 1 AND MenuId = @NewMenuId)
    BEGIN
        INSERT INTO RoleMenus (RoleId, MenuId, CanView, CanAdd, CanEdit, CanDelete)
        VALUES (1, @NewMenuId, 1, 1, 1, 1);
        PRINT 'Administrator permission granted.';
    END
    ELSE
    BEGIN
        PRINT 'Administrator permission already exists.';
    END
END
GO

-- Verify the entry
SELECT m.MenuId, m.MenuName, m.ControllerName, m.ActionName, m.Icon, m.IsActive, m.DisplayOrder,
       rm.RoleId, rm.CanView
FROM Menus m
LEFT JOIN RoleMenus rm ON m.MenuId = rm.MenuId AND rm.RoleId = 1
WHERE m.ControllerName = 'ReportsHub';
GO
