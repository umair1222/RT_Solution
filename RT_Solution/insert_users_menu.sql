-- Check if the "Security & Access" parent menu exists
DECLARE @ParentMenuId INT;

SELECT @ParentMenuId = MenuId 
FROM Menus 
WHERE MenuName = 'Security & Access';

-- If it doesn't exist, create it (fallback)
IF @ParentMenuId IS NULL
BEGIN
    INSERT INTO Menus (MenuName, Icon, DisplayOrder, IsActive, CreatedAt)
    VALUES ('Security & Access', 'fas fa-shield-alt', 90, 1, GETDATE());
    
    SET @ParentMenuId = SCOPE_IDENTITY();
END

-- Insert the "Users" menu
IF NOT EXISTS (SELECT 1 FROM Menus WHERE MenuName = 'Users' AND ControllerName = 'RoleApi' AND ActionName = 'Users')
BEGIN
    INSERT INTO Menus (MenuName, ControllerName, ActionName, Icon, ParentMenuId, DisplayOrder, IsActive, CreatedAt)
    VALUES ('Users', 'RoleApi', 'Users', 'fas fa-users', @ParentMenuId, 0, 1, GETDATE());
    
    DECLARE @NewMenuId INT = SCOPE_IDENTITY();
    
    -- Grant permission to Administrator (RoleId = 1)
    INSERT INTO RoleMenus (RoleId, MenuId, CanView, CanAdd, CanEdit, CanDelete)
    VALUES (1, @NewMenuId, 1, 1, 1, 1);
END
