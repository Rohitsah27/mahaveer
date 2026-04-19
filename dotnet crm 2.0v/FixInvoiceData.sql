UPDATE inv
SET 
    inv.Shipping_Charge = ISNULL(o.Shipping_Charges, 0),
    inv.Inv_Discount_Amt = ISNULL(o.Order_Discount_Amt, 0)
FROM tbl_Invoice_mst inv
INNER JOIN tbl_Order_mst o ON inv.Order_Id = o.Order_Id
WHERE 
    (inv.Shipping_Charge = 0 OR inv.Inv_Discount_Amt = 0)
    AND (ISNULL(o.Shipping_Charges, 0) > 0 OR ISNULL(o.Order_Discount_Amt, 0) > 0);
