/*

CREATE DATABASE [CustomerDB] 

*/


use[CustomerDB]
go
CREATE TABLE Customer (
    CustomerID INT IDENTITY PRIMARY KEY,
    Name VARBINARY(MAX),
    Mobile VARBINARY(MAX),
    Email VARBINARY(MAX),
    ProofType NVARCHAR(100),
    ProofRefNumber VARBINARY(MAX),
    Address VARBINARY(MAX),
    CreatedOn DATETIME DEFAULT (DATEADD(MINUTE, 330, GETUTCDATE()))
);


go
CREATE OR ALTER PROCEDURE sp_DeleteCustomer
@CustomerId INT
AS
BEGIN
DELETE FROM Customer WHERE CustomerId = @CustomerId;
END;

go
CREATE OR ALTER PROCEDURE sp_InsertCustomer
@Name VARBINARY(MAX),
@Mobile VARBINARY(MAX),
@Email VARBINARY(MAX),
@ProofType NVARCHAR(100),
@ProofRefNumber VARBINARY(MAX),
@Address VARBINARY(MAX)
AS
BEGIN
INSERT INTO Customer (Name, Mobile, Email, ProofType, ProofRefNumber, Address)
VALUES (@Name,@Mobile,@Email,@ProofType,@ProofRefNumber, @Address)
END;


go
CREATE OR ALTER PROCEDURE sp_UpdateCustomer
@CustomerId INT,
@Name VARBINARY(MAX),
@Mobile VARBINARY(MAX),
@Email VARBINARY(MAX),
@ProofType NVARCHAR(100),
@ProofRefNumber VARBINARY(MAX),
@Address VARBINARY(MAX)
AS
BEGIN
UPDATE Customer SET ProofType = @ProofType, Name = @Name,Mobile = @Mobile,Email = @Email,ProofRefNumber = @ProofRefNumber,Address = @Address
WHERE CustomerId = @CustomerId;
END;


go
CREATE OR ALTER PROCEDURE sp_GetCustomerById
@CustomerId INT
AS
BEGIN
SELECT 
CustomerId,ProofType,Name,Mobile,Email,ProofRefNumber,Address FROM Customer WHERE CustomerId = @CustomerId;
END;

go
CREATE OR ALTER PROCEDURE sp_GetAllCustomers
AS
BEGIN
SELECT CustomerId,'***' as Name,'***' as Mobile,'***' as Email,'***' as ProofRefNumber,'***' as Address,
ProofType,CreatedOn FROM Customer;
END;


