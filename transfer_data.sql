SET IDENTITY_INSERT DBSMRS4.dbo.tbl_customer_mst ON;

INSERT INTO DBSMRS4.dbo.tbl_customer_mst (
    CustomerId, Name, Phone, Email, State, Pin, City, Address, UserName, Password, 
    Status, Rating, CreationDate, CreatedBy, UserType, GSTNo, postoffice, village, 
    AadhaarNo, PanNo
)
SELECT 
    CustomerId, Name, Phone, Email, State, Pin, City, Address, UserName, Password, 
    Status, Rating, CreationDate, CreatedBy, UserType, GSTNo, postoffice, village, 
    AadhaarNo, PanNo
FROM DBSMRS3.dbo.tbl_customer_mst t3
WHERE NOT EXISTS (
    SELECT 1 FROM DBSMRS4.dbo.tbl_customer_mst t4 
    WHERE t4.CustomerId = t3.CustomerId
);

SET IDENTITY_INSERT DBSMRS4.dbo.tbl_customer_mst OFF;

-- Verify count
SELECT COUNT(*) as FinalCount FROM DBSMRS4.dbo.tbl_customer_mst;
