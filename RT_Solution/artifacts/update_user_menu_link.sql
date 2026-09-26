-- Update Menu link for User Management
UPDATE Menus 
SET ControllerName = 'RoleApi', ActionName = 'Users'
WHERE MenuName LIKE '%User%' AND ControllerName = 'Definition';
