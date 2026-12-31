CREATE TABLE [dbo].[New] (
    [UserId]       INT            IDENTITY (1, 1) NOT NULL,
    [FullName]     NVARCHAR (100) NOT NULL,
    [UserName]     NVARCHAR (50)  NOT NULL,
    [Email]        NVARCHAR (100) NULL,
    [PasswordHash] NVARCHAR (255) NOT NULL,
    [UserRole]     NVARCHAR (30)  DEFAULT ('ADMIN') NULL,
    PRIMARY KEY CLUSTERED ([UserId] ASC),
    UNIQUE NONCLUSTERED ([UserName] ASC)
);

