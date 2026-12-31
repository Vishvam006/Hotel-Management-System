CREATE TABLE [dbo].[Reservation] (
    [ReservationID]   INT             IDENTITY (1, 1) NOT NULL,
    [CustomerID]      INT             NOT NULL,
    [CustomerName]    NVARCHAR (100)  NOT NULL,
    [RoomNumber]      INT             NOT NULL,
    [RoomType]        NVARCHAR (100)  NOT NULL,
    [ReservationDate] DATE            NOT NULL,
    [CheckInDate]     DATE            NOT NULL,
    [CheckOutDate]    DATE            NOT NULL,
    [Adults]          INT             NOT NULL,
    [Children]        INT             NOT NULL,
    [TotalDays]       INT             NOT NULL,
    [TotalAmount]     DECIMAL (10, 2) NOT NULL,
    [Status]          NVARCHAR (20)   NOT NULL,
    [Remarks]         NVARCHAR (200)  NULL,
    PRIMARY KEY CLUSTERED ([ReservationID] ASC),
    FOREIGN KEY ([CustomerID]) REFERENCES [dbo].[Customer1] ([CustomerId])
);

