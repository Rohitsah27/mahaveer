SELECT TOP 20 
    Order_Id, 
    Customer_Id 
FROM [DBSMRS2].dbo.tbl_Order_mst 
WHERE TRY_CAST(Customer_Id AS INT) NOT IN (SELECT CustomerId FROM [DBSMRS2].dbo.tbl_customer_mst)
OR Customer_Id IS NULL;
