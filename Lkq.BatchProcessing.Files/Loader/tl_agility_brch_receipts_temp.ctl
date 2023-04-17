-- ****************************************************************************
--
-- Script: tl_agility_brch_receipts_temp.ctl

--
-- ****************************************************************************

options (errors=10000)

load data


-- ****************************************************************************

replace into table tl_agility_brch_receipts_temp
FIELDS TERMINATED BY ',' OPTIONALLY ENCLOSED BY  '"' 
trailing nullcols
        (Invoice_No					position(01:08) integer external,				
         Customer_keyword        	position(09:16) char,      
         Agility_Po_No      		position(17:22) integer external,
		 Received_dt				position(39:46) "to_date(:Received_dt,'yyyy-mm-dd')",
		 Order_no					position(47:52) integer external
        )