

use  [care_6612];
go

IF OBJECT_ID('DBO.ROLES','U') IS NULL
CREATE TABLE DBO.ROLES (
ID INT IDENTITY(1,1) PRIMARY KEY,
ROLENAME VARCHAR(50) NOT NULL

);
GO



IF OBJECT_ID('DBO.USERS','U') IS NULL
CREATE TABLE DBO.USERS (
	ID INT IDENTITY(1,1) PRIMARY KEY,
	FIRSTNAME VARCHAR(25) NOT NULL ,
	LASTNAME VARCHAR(25) NOT NULL ,
	USER_PASSWORD_HASHED VARBINARY(255) NOT NULL,
	USERADDRESS VARCHAR(255) NOT NULL,
	EMAIL VARCHAR(100) unique NOT NULL,
	PHONE_NO VARCHAR(25) NOT NULL,
	ROLEID INT NOT NULL,
	CONSTRAINT FK_USER_ROLE FOREIGN KEY (ROLEID) REFERENCES DBO.ROLES(ID)
);
GO



IF OBJECT_ID('DBO.AUDITLOG','U') IS NULL
CREATE TABLE DBO.AUDITLOG(
ID INT IDENTITY(1,1) PRIMARY KEY,
_ACTION VARCHAR(25) NOT NULL,
_STATUS BIT NOT NULL DEFAULT 0,
_TIME DATETIME ,
DETAILS VARCHAR(200),
USERID INT NOT NULL,
CONSTRAINT FK_AUDIT_USER FOREIGN KEY (USERID) REFERENCES  DBO.USERS(ID)
);
GO

IF OBJECT_ID('DBO.PATIENTS','U') IS NULL
CREATE TABLE DBO.PATIENTS(
ID INT IDENTITY(1,1) PRIMARY KEY,
FIRSTNAME VARCHAR(25) NOT NULL,
LASTNAME VARCHAR(25) NOT NULL,
GENDER VARCHAR(10) NOT NULL,
USERADDRESS VARCHAR(255) NOT NULL,
EMAIL VARCHAR(100) UNIQUE NOT NULL,
PHONENO VARCHAR(25) NOT NULL,
EMERGENCY_PHONE VARCHAR(20) NOT NULL
);
GO


IF OBJECT_ID('DBO.PROVIDERS','U') IS NULL
CREATE TABLE DBO.PROVIDERS (
    ProviderId INT IDENTITY(1,1) PRIMARY KEY,
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    EMAIL VARCHAR(50) UNIQUE NOT NULL,
    PHONE VARCHAR(25) NOT NULL,
    EMERGENCY_PHONE VARCHAR(50) NOT NULL,
    StartTime TIME NOT NULL DEFAULT '09:00',
    EndTime TIME NOT NULL DEFAULT '17:00',
    BreakStart TIME NOT NULL DEFAULT '12:00',
    BreakEnd TIME NOT NULL DEFAULT '13:00'
);
GO

IF OBJECT_ID('DBO.APPOINTMENTS', 'U') IS NULL
CREATE TABLE DBO.APPOINTMENTS (
    AppointmentId INT IDENTITY(1,1) PRIMARY KEY,
    PatientId INT NOT NULL,
    ProviderId INT NOT NULL,
    AppointmentDate DATE NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'Scheduled', -- e.g., Scheduled, Completed, Cancelled
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_APPT_PATIENT FOREIGN KEY (PatientId) REFERENCES DBO.PATIENTS(ID),
    CONSTRAINT FK_APPT_PROVIDER FOREIGN KEY (ProviderId) REFERENCES DBO.PROVIDERS(ProviderId)
);
GO



IF OBJECT_ID('DBO.VISITS','U') IS NULL
CREATE TABLE DBO.VISITS (
    VisitId INT IDENTITY(1,1) PRIMARY KEY,
    AppointmentId INT NOT NULL UNIQUE,  
    Notes VARCHAR(MAX) NULL,            
    IsFinalized BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_VISIT_APPOINTMENT FOREIGN KEY (AppointmentId) 
        REFERENCES DBO.APPOINTMENTS(AppointmentId)
);
GO


IF OBJECT_ID('DBO.BILLS','U') IS NULL
CREATE TABLE DBO.BILLS (
    BillId INT IDENTITY(1,1) PRIMARY KEY,
    VisitId INT NOT NULL UNIQUE,
    IsFinalized BIT NOT NULL DEFAULT 0,
    TotalAmount DECIMAL(10,2) NOT NULL DEFAULT 0,
    CONSTRAINT FK_BILL_VISIT FOREIGN KEY (VisitId)
        REFERENCES DBO.VISITS(VisitId)
);
GO


IF OBJECT_ID('DBO.BILLLINEITEMS','U') IS NULL
CREATE TABLE DBO.BILLLINEITEMS (
    LineItemId INT IDENTITY(1,1) PRIMARY KEY,
    BillId INT NOT NULL,
    Description NVARCHAR(255) NOT NULL,
    Quantity INT NOT NULL DEFAULT 1,
    UnitPrice DECIMAL(10,2) NOT NULL,
    Total DECIMAL(10,2) NOT NULL,
    CONSTRAINT FK_LINEITEM_BILL FOREIGN KEY (BillId)
        REFERENCES DBO.BILLS(BillId)
);
GO

INSERT INTO DBO.ROLES (ROLENAME)
VALUES ('admin'),('staff'),('clinician');


--EXEC STP_CREATE_USER 'noman','nawaz','noman123','lahore','noman@gmail.com','03180625268',1
--EXEC STP_CREATE_USER 'qarar','ahmad','qarar123','lahore','qarar@gmail.com','03180625268',2
--EXEC STP_CREATE_USER 'ali','hassan','ali123','lahore','ali@gmail.com','03180625268',3

select * from AUDITLOG

-- --Insert 12 appointments (one for each provider and patient pair)
--INSERT INTO DBO.APPOINTMENTS (PatientId, ProviderId, AppointmentDate, StartTime, EndTime, Status)
--VALUES
--(1, 1, '2025-09-15', '09:00', '09:30', 'Scheduled'),
--(2, 2, '2025-09-15', '09:30', '10:00', 'Scheduled'),
--(3, 3, '2025-09-15', '10:00', '10:30', 'Scheduled'),
--(4, 4, '2025-09-15', '10:30', '11:00', 'Scheduled'),
--(5, 5, '2025-09-15', '11:00', '11:30', 'Scheduled'),
--(6, 6, '2025-09-15', '11:30', '12:00', 'Scheduled'),
--(7, 7, '2025-09-15', '13:00', '13:30', 'Scheduled'),
--(8, 8, '2025-09-15', '13:30', '14:00', 'Scheduled'),
--(9, 9, '2025-09-15', '14:00', '14:30', 'Scheduled'),
--(10, 10, '2025-09-15', '14:30', '15:00', 'Scheduled'),
--(11, 11, '2025-09-15', '15:00', '15:30', 'Scheduled'),
--(12, 12, '2025-09-15', '15:30', '16:00', 'Scheduled');


--INSERT INTO dbo.PATIENTS (FIRSTNAME, LASTNAME, GENDER, USERADDRESS, EMAIL, PHONENO, EMERGENCY_PHONE)
--VALUES
--('John', 'Doe', 'Male', '123 Main St, City', 'john.doe1@example.com', '123-456-7890', '987-654-3210'),
--('Jane', 'Smith', 'Female', '456 Oak Ave, City', 'jane.smith2@example.com', '234-567-8901', '876-543-2109'),
--('Michael', 'Johnson', 'Male', '789 Pine Rd, City', 'michael.johnson3@example.com', '345-678-9012', '765-432-1098'),
--('Emily', 'Williams', 'Female', '321 Maple St, City', 'emily.williams4@example.com', '456-789-0123', '654-321-0987'),
--('David', 'Brown', 'Male', '654 Elm Ave, City', 'david.brown5@example.com', '567-890-1234', '543-210-9876'),
--('Olivia', 'Jones', 'Female', '987 Cedar Rd, City', 'olivia.jones6@example.com', '678-901-2345', '432-109-8765'),
--('James', 'Garcia', 'Male', '147 Spruce St, City', 'james.garcia7@example.com', '789-012-3456', '321-098-7654'),
--('Sophia', 'Martinez', 'Female', '258 Birch Ave, City', 'sophia.martinez8@example.com', '890-123-4567', '210-987-6543'),
--('Benjamin', 'Rodriguez', 'Male', '369 Walnut Rd, City', 'benjamin.rodriguez9@example.com', '901-234-5678', '109-876-5432'),
--('Ava', 'Lopez', 'Female', '159 Chestnut St, City', 'ava.lopez10@example.com', '012-345-6789', '098-765-4321'),
--('William', 'Gonzalez', 'Male', '753 Willow Ave, City', 'william.gonzalez11@example.com', '123-456-7891', '987-654-3211'),
--('Mia', 'Wilson', 'Female', '852 Poplar Rd, City', 'mia.wilson12@example.com', '234-567-8902', '876-543-2102'),
--('Alexander', 'Anderson', 'Male', '951 Aspen St, City', 'alexander.anderson13@example.com', '345-678-9013', '765-432-1093'),
--('Isabella', 'Thomas', 'Female', '357 Cypress Ave, City', 'isabella.thomas14@example.com', '456-789-0124', '654-321-0984'),
--('Daniel', 'Taylor', 'Male', '258 Fir Rd, City', 'daniel.taylor15@example.com', '567-890-1235', '543-210-9875'),
--('Charlotte', 'Moore', 'Female', '147 Hemlock St, City', 'charlotte.moore16@example.com', '678-901-2346', '432-109-8766'),
--('Matthew', 'Jackson', 'Male', '369 Redwood Ave, City', 'matthew.jackson17@example.com', '789-012-3457', '321-098-7657'),
--('Amelia', 'Martin', 'Female', '753 Sequoia Rd, City', 'amelia.martin18@example.com', '890-123-4568', '210-987-6548'),
--('Joseph', 'Lee', 'Male', '852 Magnolia St, City', 'joseph.lee19@example.com', '901-234-5679', '109-876-5439'),
--('Harper', 'Perez', 'Female', '951 Dogwood Ave, City', 'harper.perez20@example.com', '012-345-6790', '098-765-4320'),
--('Samuel', 'Thompson', 'Male', '357 Hickory Rd, City', 'samuel.thompson21@example.com', '123-456-7892', '987-654-3212'),
--('Evelyn', 'White', 'Female', '258 Sycamore St, City', 'evelyn.white22@example.com', '234-567-8903', '876-543-2103'),
--('Henry', 'Harris', 'Male', '147 Alder Ave, City', 'henry.harris23@example.com', '345-678-9014', '765-432-1094'),
--('Abigail', 'Sanchez', 'Female', '369 Beech Rd, City', 'abigail.sanchez24@example.com', '456-789-0125', '654-321-0985'),
--('Elijah', 'Clark', 'Male', '753 Cottonwood St, City', 'elijah.clark25@example.com', '567-890-1236', '543-210-9876'),
--('Emily', 'Ramirez', 'Female', '852 Locust Ave, City', 'emily.ramirez26@example.com', '678-901-2347', '432-109-8767'),
--('Logan', 'Lewis', 'Male', '951 Palm Rd, City', 'logan.lewis27@example.com', '789-012-3458', '321-098-7658'),
--('Ella', 'Robinson', 'Female', '357 Maplewood St, City', 'ella.robinson28@example.com', '890-123-4569', '210-987-6549'),
--('Jackson', 'Walker', 'Male', '258 Pinewood Ave, City', 'jackson.walker29@example.com', '901-234-5670', '109-876-5430'),
--('Scarlett', 'Young', 'Female', '147 Oakwood Rd, City', 'scarlett.young30@example.com', '012-345-6781', '098-765-4322');




--INSERT INTO DBO.PROVIDERS (FirstName, LastName, EMAIL, PHONE, EMERGENCY_PHONE, StartTime, EndTime, BreakStart, BreakEnd)
--VALUES
--('John', 'Doe', 'johndoe1@example.com', '123-456-7890', '321-654-0987', '09:00', '17:00', '12:00', '13:00'),
--('Jane', 'Smith', 'janesmith2@example.com', '123-456-7891', '321-654-0988', '09:00', '17:00', '12:00', '13:00'),
--('Michael', 'Johnson', 'michaelj3@example.com', '123-456-7892', '321-654-0989', '09:00', '17:00', '12:00', '13:00'),
--('Emily', 'Davis', 'emilyd4@example.com', '123-456-7893', '321-654-0990', '09:00', '17:00', '12:00', '13:00'),
--('David', 'Brown', 'davidb5@example.com', '123-456-7894', '321-654-0991', '09:00', '17:00', '12:00', '13:00'),
--('Sophia', 'Wilson', 'sophiaw6@example.com', '123-456-7895', '321-654-0992', '09:00', '17:00', '12:00', '13:00'),
--('James', 'Taylor', 'jamest7@example.com', '123-456-7896', '321-654-0993', '09:00', '17:00', '12:00', '13:00'),
--('Olivia', 'Martinez', 'oliviam8@example.com', '123-456-7897', '321-654-0994', '09:00', '17:00', '12:00', '13:00'),
--('William', 'Anderson', 'williama9@example.com', '123-456-7898', '321-654-0995', '09:00', '17:00', '12:00', '13:00'),
--('Isabella', 'Thomas', 'isabellat10@example.com', '123-456-7899', '321-654-0996', '09:00', '17:00', '12:00', '13:00'),
--('Ethan', 'Moore', 'ethanm11@example.com', '123-456-7800', '321-654-0997', '09:00', '17:00', '12:00', '13:00'),
--('Mia', 'Jackson', 'miaj12@example.com', '123-456-7801', '321-654-0998', '09:00', '17:00', '12:00', '13:00');

