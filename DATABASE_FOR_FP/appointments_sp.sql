use care_6612;
go




IF OBJECT_ID('DBO.STP_ManageAppointment', 'P') IS NOT NULL
    DROP PROCEDURE DBO.STP_ManageAppointment;
GO
CREATE PROCEDURE dbo.STP_ManageAppointment
    @PatientId INT,
    @ProviderId INT,
    @AppointmentDate DATE,
    @StartTime TIME,
    @EndTime TIME,
	@Status VARCHAR
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Message VARCHAR(200);

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 1. Check if patient already has appointment with this provider on same day
        IF EXISTS (
            SELECT 1 FROM DBO.APPOINTMENTS
            WHERE PatientId = @PatientId
              AND ProviderId = @ProviderId
              AND AppointmentDate = @AppointmentDate
              AND Status = 'Scheduled'
        )
        BEGIN
            SET @Message = 'Conflict: Patient already has an appointment with this provider on this day.';
            ROLLBACK TRANSACTION;
            SELECT @Message AS Result;
            RETURN;
        END

        -- 2. Get provider working and break times
        DECLARE @ProvStart TIME, @ProvEnd TIME, @BreakStart TIME, @BreakEnd TIME;
        SELECT 
            @ProvStart = StartTime,
            @ProvEnd = EndTime,
            @BreakStart = BreakStart,
            @BreakEnd = BreakEnd
        FROM DBO.PROVIDERS
        WHERE ProviderId = @ProviderId;

        -- Check if appointment is within provider working hours
        IF @StartTime < @ProvStart OR @EndTime > @ProvEnd
        BEGIN
            SET @Message = 'Conflict: Appointment is outside provider working hours.';
            ROLLBACK TRANSACTION;
            SELECT @Message AS Result;
            RETURN;
        END

        -- Check if appointment overlaps with provider break
        IF @StartTime < @BreakEnd AND @EndTime > @BreakStart
        BEGIN
            SET @Message = 'Conflict: Appointment overlaps with provider break time.';
            ROLLBACK TRANSACTION;
            SELECT @Message AS Result;
            RETURN;
        END

        -- 3. Check if provider is already booked at this time
        IF EXISTS (
            SELECT 1 FROM DBO.APPOINTMENTS
            WHERE ProviderId = @ProviderId
              AND AppointmentDate = @AppointmentDate
              AND Status = 'Scheduled'
              AND (
                    (@StartTime >= StartTime AND @StartTime < EndTime) OR
                    (@EndTime > StartTime AND @EndTime <= EndTime) OR
                    (@StartTime <= StartTime AND @EndTime >= EndTime)
                  )
        )
        BEGIN
            SET @Message = 'Conflict: Provider is already booked at this time.';
            ROLLBACK TRANSACTION;
            SELECT @Message AS Result;
            RETURN;
        END

        -- 4. Insert the appointment
        INSERT INTO DBO.APPOINTMENTS (PatientId, ProviderId, AppointmentDate, StartTime, EndTime,Status)
        VALUES (@PatientId, @ProviderId, @AppointmentDate, @StartTime, @EndTime,@Status);

        COMMIT TRANSACTION;
        SET @Message = 'Success: Appointment added successfully.';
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


IF OBJECT_ID('DBO.GetAllAppointments', 'P') IS NOT NULL
    DROP PROCEDURE DBO.GetAllAppointments;
GO
CREATE PROCEDURE DBO.GetAllAppointments
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        A.AppointmentId,
        A.AppointmentDate,
        A.StartTime,
        A.EndTime,
        P.FirstName + ' ' + P.LastName AS PatientName,
        PR.FirstName + ' ' + PR.LastName AS ProviderName,
		Status
    FROM DBO.APPOINTMENTS AS A
    INNER JOIN DBO.PATIENTS AS P
        ON A.PatientId = P.ID
    INNER JOIN DBO.PROVIDERS AS PR
        ON A.ProviderId = PR.ProviderId
    ORDER BY A.AppointmentDate, A.StartTime;
END
GO



IF OBJECT_ID('DBO.STP_CHANGE_STATUS', 'P') IS NOT NULL
    DROP PROCEDURE DBO.STP_CHANGE_STATUS;
GO
CREATE PROCEDURE DBO.STP_CHANGE_STATUS
    @AppointmentId INT,
    @NewStatus VARCHAR(20)
AS
BEGIN
    
    IF NOT EXISTS (SELECT 1 FROM DBO.APPOINTMENTS WHERE AppointmentId = @AppointmentId)
    BEGIN
        RAISERROR('Appointment not found.', 16, 1);
        RETURN;
    END;

   
    IF @NewStatus NOT IN ('Scheduled', 'Completed', 'Cancelled')
    BEGIN
        RAISERROR('Invalid status. Allowed values: Scheduled, Completed, Cancelled.', 16, 1);
        RETURN;
    END;

    
    UPDATE DBO.APPOINTMENTS
    SET Status = @NewStatus
    WHERE AppointmentId = @AppointmentId;
END
GO





