-- ****************************************************************************
--
-- Script: tl_aim_detail_temp.ctl

--
-- ****************************************************************************

options (errors=10000)

load data


-- ****************************************************************************

replace into table tl_aim_detail_temp
FIELDS TERMINATED BY ',' OPTIONALLY ENCLOSED BY  '"' 
trailing nullcols
        (Order_no		position(01:06) char,				
         Part_No        position(16:29) char,      
         Order_Qty      position(30:35) integer external,
		 Container_no	position(07:15) char,
		 PART_WGT		position(36:41) integer external
        )