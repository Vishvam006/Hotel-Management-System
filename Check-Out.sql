CREATE TABLE [dbo].[CheckOut] (
    [CheckOutID]    INT             IDENTITY (1, 1) NOT NULL,
    [CheckInID]     INT             NOT NULL,
    [CustomerID]    INT             NOT NULL,
    [CustomerName]  NVARCHAR (100)  NOT NULL,
    [RoomNumber]    INT             NOT NULL,
    [RoomType]      NVARCHAR (50)   NOT NULL,
    [TodaysCheckIn] DATE            NULL,
    [CheckOutDate]  DATE            NULL,
    [TotalDays]     INT             NOT NULL,
    [TotalAmount]   DECIMAL (10, 2) NULL,
    [PaymetMethod]  NVARCHAR (50)   NULL,
    [PaymentStatus] NVARCHAR (50)   NULL,
    PRIMARY KEY CLUSTERED ([CheckOutID] ASC)
);