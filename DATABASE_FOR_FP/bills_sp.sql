USE [care_6612];
GO

-- 1. Generate or return existing bill for a visit
IF OBJECT_ID('dbo.sp_GenerateBillFromVisit', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GenerateBillFromVisit;
GO

CREATE PROCEDURE dbo.sp_GenerateBillFromVisit
    @VisitId INT,
    @NewBillId INT OUTPUT
AS
BEGIN

    -- Check if bill already exists
    SELECT @NewBillId = BillId
    FROM dbo.BILLS
    WHERE VisitId = @VisitId;

    IF @NewBillId IS NOT NULL
        RETURN;

    -- Create new bill
    INSERT INTO dbo.BILLS (VisitId, IsFinalized, TotalAmount)
    VALUES (@VisitId, 0, 0);

    SET @NewBillId = SCOPE_IDENTITY();

    -- Insert default line item
    INSERT INTO dbo.BILLLINEITEMS (BillId, Description, Quantity, UnitPrice, Total)
    VALUES (@NewBillId, 'Consultation Fee', 1, 100.00, 100.00);

    -- Update total
    UPDATE dbo.BILLS
    SET TotalAmount = (SELECT SUM(Total) FROM dbo.BILLLINEITEMS WHERE BillId = @NewBillId)
    WHERE BillId = @NewBillId;
END
GO



select * from BILLLINEITEMS


-- 2. Add a bill line item
IF OBJECT_ID('dbo.sp_AddBillLineItem', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_AddBillLineItem;
GO

CREATE PROCEDURE dbo.sp_AddBillLineItem
    @BillId INT,
    @Description NVARCHAR(255),
    @Quantity INT,
    @UnitPrice DECIMAL(10,2),
    @NewLineItemId INT OUTPUT
AS
BEGIN

    DECLARE @Total DECIMAL(10,2) = @Quantity * @UnitPrice;

    INSERT INTO dbo.BILLLINEITEMS (BillId, Description, Quantity, UnitPrice, Total)
    VALUES (@BillId, @Description, @Quantity, @UnitPrice, @Total);

    SET @NewLineItemId = SCOPE_IDENTITY();

    -- Update bill total
    UPDATE dbo.BILLS
    SET TotalAmount = (SELECT SUM(Total) FROM dbo.BILLLINEITEMS WHERE BillId = @BillId)
    WHERE BillId = @BillId;
END
GO






-- 3. Get bill by visit
IF OBJECT_ID('dbo.sp_GetBillByVisit', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetBillByVisit;
GO

CREATE PROCEDURE dbo.sp_GetBillByVisit
    @VisitId INT
AS
BEGIN

    SELECT b.BillId, b.VisitId, b.IsFinalized, b.TotalAmount
    FROM dbo.BILLS b
    WHERE b.VisitId = @VisitId;
END
GO

-- 4. Finalize bill
IF OBJECT_ID('dbo.sp_FinalizeBill', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_FinalizeBill;
GO

CREATE PROCEDURE dbo.sp_FinalizeBill
    @BillId INT
AS
BEGIN

    UPDATE dbo.BILLS
    SET IsFinalized = 1
    WHERE BillId = @BillId;

    SELECT * FROM dbo.BILLS WHERE BillId = @BillId;
END
GO

-- 5. Get all bills
IF OBJECT_ID('dbo.sp_GetAllBills', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetAllBills;
GO

CREATE PROCEDURE dbo.sp_GetAllBills
AS
BEGIN
    SELECT * FROM dbo.BILLS;
END
GO

-- 6. Get bill line items by BillId
IF OBJECT_ID('dbo.sp_GetBillLineItemsByBillId', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetBillLineItemsByBillId;
GO

CREATE PROCEDURE dbo.sp_GetBillLineItemsByBillId
    @BillId INT
AS
BEGIN
    SELECT LineItemId, BillId, Description, Quantity, UnitPrice, Total
    FROM dbo.BILLLINEITEMS
    WHERE BillId = @BillId;
END
GO


-- 1. Update Bill
IF OBJECT_ID('dbo.sp_UpdateBill', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_UpdateBill;
GO

CREATE PROCEDURE dbo.sp_UpdateBill
    @BillId INT,
    @IsFinalized BIT = NULL,
    @TotalAmount DECIMAL(10,2) = NULL
AS
BEGIN


    UPDATE dbo.BILLS
    SET 
        IsFinalized = COALESCE(@IsFinalized, IsFinalized),
        TotalAmount = COALESCE(@TotalAmount, TotalAmount)
    WHERE BillId = @BillId;

    SELECT * FROM dbo.BILLS WHERE BillId = @BillId;
END
GO

-- 2. Delete Bill (cascades to line items)
IF OBJECT_ID('dbo.sp_DeleteBill', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_DeleteBill;
GO

CREATE PROCEDURE dbo.sp_DeleteBill
    @BillId INT
AS
BEGIN

    -- Delete associated line items first
    DELETE FROM dbo.BILLLINEITEMS WHERE BillId = @BillId;

    -- Delete bill
    DELETE FROM dbo.BILLS WHERE BillId = @BillId;
END
GO


-- 3. Update Bill Line Item
IF OBJECT_ID('dbo.sp_UpdateBillLineItem', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_UpdateBillLineItem;
GO

CREATE PROCEDURE dbo.sp_UpdateBillLineItem
    @LineItemId INT,
    @Description NVARCHAR(255) = NULL,
    @Quantity INT = NULL,
    @UnitPrice DECIMAL(10,2) = NULL
AS
BEGIN


    -- Update line item
    UPDATE dbo.BILLLINEITEMS
    SET 
        Description = COALESCE(@Description, Description),
        Quantity = COALESCE(@Quantity, Quantity),
        UnitPrice = COALESCE(@UnitPrice, UnitPrice),
        Total = COALESCE(@Quantity, Quantity) * COALESCE(@UnitPrice, UnitPrice)
    WHERE LineItemId = @LineItemId;

    -- Update bill total
    DECLARE @BillId INT;
    SELECT @BillId = BillId FROM dbo.BILLLINEITEMS WHERE LineItemId = @LineItemId;

    UPDATE dbo.BILLS
    SET TotalAmount = (SELECT SUM(Total) FROM dbo.BILLLINEITEMS WHERE BillId = @BillId)
    WHERE BillId = @BillId;

    SELECT * FROM dbo.BILLLINEITEMS WHERE LineItemId = @LineItemId;
END
GO

-- 4. Delete Bill Line Item
IF OBJECT_ID('dbo.sp_DeleteBillLineItem', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_DeleteBillLineItem;
GO

CREATE PROCEDURE dbo.sp_DeleteBillLineItem
    @LineItemId INT
AS
BEGIN


    DECLARE @BillId INT;
    SELECT @BillId = BillId FROM dbo.BILLLINEITEMS WHERE LineItemId = @LineItemId;

    DELETE FROM dbo.BILLLINEITEMS WHERE LineItemId = @LineItemId;

    -- Update bill total
    IF @BillId IS NOT NULL
    BEGIN
        UPDATE dbo.BILLS
        SET TotalAmount = ISNULL((SELECT SUM(Total) FROM dbo.BILLLINEITEMS WHERE BillId = @BillId), 0)
        WHERE BillId = @BillId;
    END
END
GO


