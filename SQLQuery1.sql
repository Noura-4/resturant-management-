CREATE TABLE [dbo].[tbOrders] (
    [Id]           INT             IDENTITY (1, 1) NOT NULL,
    [CustomerName] NVARCHAR (50)   NOT NULL,
    [MealName]     NVARCHAR (50)   NOT NULL,
    [Quantity]     INT             NOT NULL,
    [Price]        DECIMAL (18, 2) NOT NULL,
    [TotalPrice]   DECIMAL (18, 2) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);