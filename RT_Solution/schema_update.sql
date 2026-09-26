USE [RT_Solution_db];
GO

-- 1. Create Roles Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Roles')
BEGIN
    CREATE TABLE Roles (
        RoleId INT IDENTITY(1,1) PRIMARY KEY,
        RoleName NVARCHAR(100) NOT NULL UNIQUE,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME DEFAULT GETUTCDATE()
    );

    -- Insert Default Roles
    INSERT INTO Roles (RoleName) VALUES ('Admin'), ('Cashier'), ('Manager');
END
GO

-- 2. Modify Users Table
-- If Role is a string, we add RoleId
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'RoleId')
BEGIN
    ALTER TABLE Users ADD RoleId INT NULL;
    ALTER TABLE Users ADD CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId);
    
    -- Optional: Update RoleId based on existing Role string
    -- UPDATE Users SET RoleId = (SELECT RoleId FROM Roles WHERE Roles.RoleName = Users.Role) WHERE Role IS NOT NULL;
END
GO

-- 3. Create Menus Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Menus')
BEGIN
    CREATE TABLE Menus (
        MenuId INT IDENTITY(1,1) PRIMARY KEY,
        MenuName NVARCHAR(100) NOT NULL,
        ActionName NVARCHAR(100) NULL,
        ControllerName NVARCHAR(100) NULL,
        Icon NVARCHAR(50) NULL,
        ParentMenuId INT NULL,
        IsActive BIT DEFAULT 1,
        DisplayOrder INT DEFAULT 0,
        CONSTRAINT FK_Menus_ParentMenu FOREIGN KEY (ParentMenuId) REFERENCES Menus(MenuId)
    );

    -- Insert Default Menus
    INSERT INTO Menus (MenuName, ActionName, ControllerName, Icon, ParentMenuId, DisplayOrder) VALUES 
    ('Dashboard', 'Index', 'Home', 'fas fa-tachometer-alt', NULL, 1),
    ('Store Selection', 'StoreSelection', 'Home', 'fas fa-users', NULL, 2),
    ('Stores Orders', 'GetAllFirebaseorders', 'Home', 'fas fa-users', NULL, 3),
    ('Orders History', 'Orders', 'Home', 'fas fa-hand-holding', NULL, 4),
    ('BroadCast', 'BroadCast', 'Home', 'fas fa-hand-holding', NULL, 5),
    ('Change Raider', 'ChangeRaider', 'Home', 'fas fa-motorcycle', NULL, 6),
    ('Role Management', 'Index', 'Role', 'fas fa-user-shield', NULL, 7);
END
GO

-- 4. Create RoleMenus Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RoleMenus')
BEGIN
    CREATE TABLE RoleMenus (
        RoleMenuId INT IDENTITY(1,1) PRIMARY KEY,
        RoleId INT NOT NULL,
        MenuId INT NOT NULL,
        CanView BIT DEFAULT 1,
        CanAdd BIT DEFAULT 0,
        CanEdit BIT DEFAULT 0,
        CanDelete BIT DEFAULT 0,
        CONSTRAINT FK_RoleMenus_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId),
        CONSTRAINT FK_RoleMenus_Menus FOREIGN KEY (MenuId) REFERENCES Menus(MenuId),
        CONSTRAINT UQ_RoleMenu UNIQUE (RoleId, MenuId)
    );

    -- Assign all menus to Admin (Assuming Admin is RoleId = 1)
    INSERT INTO RoleMenus (RoleId, MenuId, CanView, CanAdd, CanEdit, CanDelete)
    SELECT 1, MenuId, 1, 1, 1, 1 FROM Menus;
END
GO
