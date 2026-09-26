-- Create a Parent Menu for "Security & Access" if you'd like to group them
INSERT INTO Menus (MenuName, Icon, DisplayOrder, IsActive, CreatedAt)
VALUES ('Security & Access', 'fas fa-shield-alt', 90, 1, GETDATE());

DECLARE @ParentMenuId INT = SCOPE_IDENTITY();

-- Insert the submenus
INSERT INTO Menus (MenuName, ControllerName, ActionName, Icon, ParentMenuId, DisplayOrder, IsActive, CreatedAt)
VALUES 
('Roles', 'RoleApi', 'Roles', 'fas fa-user-shield', @ParentMenuId, 1, 1, GETDATE()),
('Menus', 'RoleApi', 'Menus', 'fas fa-list-alt', @ParentMenuId, 2, 1, GETDATE()),
('Assign Menus', 'RoleApi', 'AssignMenus', 'fas fa-tasks', @ParentMenuId, 3, 1, GETDATE());

-- Automatically grant full permissions to the "Administrator" role (RoleID = 1) for these new menus
INSERT INTO RoleMenus (RoleId, MenuId, CanView, CanAdd, CanEdit, CanDelete)
SELECT 1, MenuId, 1, 1, 1, 1
FROM Menus
WHERE ParentMenuId = @ParentMenuId OR MenuId = @ParentMenuId;
