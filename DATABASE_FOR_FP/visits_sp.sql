use [care_6612];
go

IF OBJECT_ID('DBO.sp_CreateVisit', 'P') IS NOT NULL
    DROP PROCEDURE sp_CreateVisit;
GO
CREATE PROCEDURE DBO.sp_CreateVisit
    @AppointmentId INT,
    @Notes VARCHAR(MAX)
AS
BEGIN
    
    IF NOT EXISTS (
        SELECT 1 
        FROM DBO.APPOINTMENTS 
        WHERE AppointmentId = @AppointmentId 
          AND Status = 'Completed'
    )
    BEGIN
        RAISERROR('Visit can only be created for a completed appointment.', 16, 1);
        RETURN;
    END;

 
    IF EXISTS (
        SELECT 1 FROM DBO.VISITS WHERE AppointmentId = @AppointmentId
    )
    BEGIN
        RAISERROR('A visit already exists for this appointment.', 16, 1);
        RETURN;
    END;

 
    INSERT INTO DBO.VISITS (AppointmentId, Notes)
    VALUES (@AppointmentId, @Notes);
END;
GO


select * from visits



IF OBJECT_ID('DBO.sp_UpdateVisit', 'P') IS NOT NULL
    DROP PROCEDURE sp_UpdateVisit;
GO
CREATE PROCEDURE DBO.sp_UpdateVisit
    @VisitId INT,
    @Notes VARCHAR(MAX)
AS
BEGIN
    IF EXISTS (
        SELECT 1 FROM DBO.VISITS WHERE VisitId = @VisitId AND IsFinalized = 1
    )
    BEGIN
        RAISERROR('Visit cannot be updated once finalized.', 16, 1);
        RETURN;
    END;

   
    UPDATE DBO.VISITS
    SET Notes = @Notes
    WHERE VisitId = @VisitId;
END;
GO







IF OBJECT_ID('DBO.sp_GetVisitByAppointmentId', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetVisitByAppointmentId;
GO
CREATE PROCEDURE sp_GetVisitByAppointmentId
    @AppointmentId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT VisitId, AppointmentId, Notes, IsFinalized
    FROM DBO.VISITS
    WHERE AppointmentId = @AppointmentId;
END;
GO


IF OBJECT_ID('DBO.sp_GetAllVisits', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetAllVisits;
GO
CREATE PROCEDURE sp_GetAllVisits
AS
BEGIN
    SET NOCOUNT ON;

    SELECT VisitId, AppointmentId, Notes, IsFinalized
    FROM DBO.VISITS;
END;
GO


USE care_6612;
GO

IF OBJECT_ID('DBO.SP_FinalizeVisit', 'P') IS NOT NULL
    DROP PROCEDURE DBO.SP_FinalizeVisit;
GO

CREATE PROCEDURE DBO.SP_FinalizeVisit
    @VisitId INT,
    @Notes VARCHAR(MAX) = NULL
AS
BEGIN
    DECLARE @Message VARCHAR(200);

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 1. Check if visit exists
        IF NOT EXISTS (SELECT 1 FROM DBO.VISITS WHERE VisitId = @VisitId)
        BEGIN
            SET @Message = 'Error: Visit not found.';
            ROLLBACK TRANSACTION;
            SELECT @Message AS Result;
            RETURN;
        END;

        -- 2. Check if already finalized
        IF EXISTS (SELECT 1 FROM DBO.VISITS WHERE VisitId = @VisitId AND IsFinalized = 1)
        BEGIN
            SET @Message = 'Error: Visit is already finalized.';
            ROLLBACK TRANSACTION;
            SELECT @Message AS Result;
            RETURN;
        END;

        -- 3. Finalize visit (update IsFinalized and optional Notes)
        UPDATE DBO.VISITS
        SET 
            IsFinalized = 1,
            Notes = ISNULL(@Notes, Notes)
        WHERE VisitId = @VisitId;

        COMMIT TRANSACTION;
        SET @Message = 'Success: Visit finalized successfully.';
        SELECT @Message AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SET @Message = 'Error: ' + ERROR_MESSAGE();
        SELECT @Message AS Result;
    END CATCH
END;
GO





