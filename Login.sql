CREATE TABLE [dbo].[LogIn] (
    [UserNamae]   NVARCHAR (50)  NOT NULL,
    [Password]    NVARCHAR (100) NOT NULL,
    [CreatedDate] DATETIME       NULL,
    UNIQUE NONCLUSTERED ([UserNamae] ASC)
);

