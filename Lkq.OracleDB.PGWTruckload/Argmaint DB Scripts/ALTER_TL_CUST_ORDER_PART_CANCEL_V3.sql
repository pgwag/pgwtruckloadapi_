------- Part Cancel Index creation 
  CREATE INDEX PK_TL_CUST_ORDER_PART_CANCEL ON TL_CUST_ORDER_PART_CANCEL (ORDER_NO, LINE_NO);
  CREATE INDEX IDX1_TL_CUST_ORDER_PART_CANCEL ON TL_CUST_ORDER_PART_CANCEL (ORDER_NO, PART_UID_NO);
  CREATE INDEX IDX2_TL_CUST_ORDER_PART_CANCEL ON TL_CUST_ORDER_PART_CANCEL (ITEM_PROGRAM_ORDER_ID);
  
    
------- Part Cancel PrimaryKey creation 
  ALTER TABLE "ARGMAINT"."TL_CUST_ORDER_PART_CANCEL" ADD CONSTRAINT "PK_TL_CUST_ORDER_PART_CANCEL" PRIMARY KEY ("ORDER_NO", "LINE_NO")
  USING INDEX "ARGMAINT"."PK_TL_CUST_ORDER_PART_CANCEL"  ENABLE;
  
-------  Duplicate data checking in the table before executing Primary Key creation
SELECT Order_no, Line_No, COUNT(*) FROM TL_Cust_Order_Part_Cancel GROUP BY Order_No, Line_No HAVING COUNT(*) > 1;
  
  -----   Delete the duplicate values before creating the primary Key
DELETE FROM TL_Cust_Order_Part_Cancel
WHERE rowid not in
(SELECT MIN(rowid)
FROM TL_Cust_Order_Part_Cancel
GROUP BY Order_No, Line_No);