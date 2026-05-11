-- إنشاء جدول الحجوزات
CREATE TABLE [dbo].[tbReservations] (
    [Id]           INT           IDENTITY (1, 1) NOT NULL,
    [CustomerName] NVARCHAR (50) NOT NULL,
    [TableNumber]  INT           NOT NULL,
    [ResDate]      NVARCHAR (50) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

-- إضافة بعض الحجوزات الوهمية للتجربة
INSERT INTO tbReservations (CustomerName, TableNumber, ResDate) VALUES ('Ahmed Ali', 5, 'Monday 8:00 PM');
INSERT INTO tbReservations (CustomerName, TableNumber, ResDate) VALUES ('Sara Khalid', 2, 'Tuesday 9:30 PM');
GO