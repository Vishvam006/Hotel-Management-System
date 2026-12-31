CREATE TABLE [dbo].[CheckIn] (
    [CheckInId]              INT             IDENTITY (1, 1) NOT NULL,
    [ReservationID]          INT             NOT NULL,
    [CustomerID]             INT             NOT NULL,
    [CustomerName]           NVARCHAR (100)  NOT NULL,
    [RoomNumber]             NVARCHAR (100)  NOT NULL,
    [RoomType]               NVARCHAR (100)  NOT NULL,
    [ReservationCheckInDate] DATE            NOT NULL,
    [ActualCheckInDate]      DATE            NOT NULL,
    [Adults]                 INT             NOT NULL,
    [Children]               INT             NOT NULL,
    [Status]                 NVARCHAR (50)   NOT NULL,
    [TotalDays]              INT             NOT NULL,
    [TotalAmount]            DECIMAL (10, 2) NOT NULL,
    PRIMARY KEY CLUSTERED ([CheckInId] ASC)
);