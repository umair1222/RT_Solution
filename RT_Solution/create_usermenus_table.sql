CREATE TABLE [dbo].[UserMenus] (
    [UserMenuId] INT IDENTITY (1, 1) NOT NULL,
    [UserId] INT NOT NULL,
    [MenuId] INT NOT NULL,
    [CanView] BIT DEFAULT ((1)) NULL,
    [CanAdd] BIT DEFAULT ((0)) NULL,
    [CanEdit] BIT DEFAULT ((0)) NULL,
    [CanDelete] BIT DEFAULT ((0)) NULL,
    CONSTRAINT [PK_UserMenus] PRIMARY KEY CLUSTERED ([UserMenuId] ASC),
    CONSTRAINT [FK_UserMenus_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId]),
    CONSTRAINT [FK_UserMenus_Menus] FOREIGN KEY ([MenuId]) REFERENCES [dbo].[Menus] ([MenuId]),
    CONSTRAINT [UQ_UserMenu] UNIQUE NONCLUSTERED ([UserId] ASC, [MenuId] ASC)
);
GO
