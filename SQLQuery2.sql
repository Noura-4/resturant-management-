CREATE TABLE [dbo].[tbMenu] (
    [Id]        INT             IDENTITY (1, 1) NOT NULL,
    [MealName]  NVARCHAR (50)   NOT NULL,
    [Price]     DECIMAL (18, 2) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO  -- هذه الكلمة هي الحل! تخبره أن ينتهي من إنشاء الجدول أولاً

INSERT INTO tbMenu (MealName, Price) VALUES ('Classic Burger', 25.00);
INSERT INTO tbMenu (MealName, Price) VALUES ('Cheese Burger', 30.00);
INSERT INTO tbMenu (MealName, Price) VALUES ('Chicken Pasta', 45.00);
INSERT INTO tbMenu (MealName, Price) VALUES ('Margherita Pizza', 40.00);
INSERT INTO tbMenu (MealName, Price) VALUES ('Pepperoni Pizza', 50.00);
INSERT INTO tbMenu (MealName, Price) VALUES ('Caesar Salad', 20.00);
INSERT INTO tbMenu (MealName, Price) VALUES ('French Fries', 12.00);
INSERT INTO tbMenu (MealName, Price) VALUES ('Orange Juice', 15.00);
INSERT INTO tbMenu (MealName, Price) VALUES ('Chocolate Cake', 22.00);
GO