USE [DBSMRS2];
GO

-- 1. Identify all Customer IDs that are used in Orders but missing from Customer Master
-- 2. Create a temporary table to hold these IDs
IF OBJECT_ID('tempdb..#MissingCustomers') IS NOT NULL DROP TABLE #MissingCustomers;
SELECT DISTINCT TRY_CAST(Customer_Id AS INT) as MissingId
INTO #MissingCustomers
FROM tbl_Order_mst
WHERE TRY_CAST(Customer_Id AS INT) IS NOT NULL
AND TRY_CAST(Customer_Id AS INT) NOT IN (SELECT CustomerId FROM tbl_customer_mst);

-- 3. Insert Dummy Records for these missing IDs
SET IDENTITY_INSERT tbl_customer_mst ON;

INSERT INTO tbl_customer_mst (
    CustomerId, Name, Phone, Email, State, Pin, City, Address, 
    Status, Rating, CreationDate, UserType
)
SELECT 
    MissingId, 
    'Unknown (ID: ' + CAST(MissingId AS VARCHAR(10)) + ')', 
    '0000000000', 
    'unknown@example.com', 
    'NA', 
    '000000', 
    'Unknown', 
    'Record restored as placeholder', 
    'Active', 
    'Low', 
    GETDATE(), 
    '3' -- Default to Customer type
FROM #MissingCustomers;

SET IDENTITY_INSERT tbl_customer_mst OFF;

-- 4. Clean up
DROP TABLE #MissingCustomers;

-- 5. Verification
SELECT COUNT(*) as PlaceholderRecordsCreated FROM tbl_customer_mst WHERE Name LIKE 'Unknown (ID:%';
