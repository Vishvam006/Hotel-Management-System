CREATE TABLE [dbo].[Customer1] (
    [CustomerId]    INT            IDENTITY (1, 1) NOT NULL,
    [CustomerName]  NVARCHAR (100) NOT NULL,
    [Gender]        NVARCHAR (30)  NOT NULL,
    [Age]           INT            NOT NULL,
    [Phone]         NVARCHAR (20)  NOT NULL,
    [Email]         NVARCHAR (100) NOT NULL,
    [Address]       NVARCHAR (200) NOT NULL,
    [Nationality]   NVARCHAR (100) DEFAULT ('INDIAN') NOT NULL,
    [IDProofType]   NVARCHAR (50)  NOT NULL,
    [IDProofNumber] NVARCHAR (50)  NOT NULL,
    [CheackInDate]  DATETIME       NOT NULL,
    [RoomNumber]    NVARCHAR (100) NOT NULL,
    PRIMARY KEY CLUSTERED ([CustomerId] ASC),
    FOREIGN KEY ([RoomNumber]) REFERENCES [dbo].[Room1] ([RoomNumber])
);

