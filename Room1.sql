CREATE TABLE [dbo].[Room1] (
    [Id]          INT             IDENTITY (1, 1) NOT NULL,
    [RoomNumber]  NVARCHAR (100)  NOT NULL,
    [RoomType]    NVARCHAR (100)  NOT NULL,
    [FloorNo]     INT             NOT NULL,
    [BedType]     NVARCHAR (100)  NOT NULL,
    [Price]       DECIMAL (10, 2) NULL,
    [Capacity]    INT             NOT NULL,
    [Status]      NVARCHAR (30)   NOT NULL,
    [ACType]      NVARCHAR (20)   NOT NULL,
    [Description] NVARCHAR (200)  NOT NULL,
    [CreatedDate] DATETIME        DEFAULT (getdate()) NULL,
    PRIMARY KEY CLUSTERED ([RoomNumber] ASC)
);

