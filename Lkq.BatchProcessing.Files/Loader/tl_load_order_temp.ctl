-- ****************************************************************************
--
-- Script: tl_load_order_temp.ctl

--
-- ****************************************************************************

options (errors=10000)

load data


-- ****************************************************************************

replace into table tl_load_order_temp
FIELDS TERMINATED BY ',' OPTIONALLY ENCLOSED BY  '"' 
trailing nullcols
        (Order_no				   position(01:06) char,				
         full_pallet_pallets       position(07:12) integer external,      
         full_pallet_pieces        position(13:18) integer external,
		 lami_repack_pallets       position(19:24) integer external,      
         lami_repack_pieces        position(25:30) integer external,
		 temp_repack_pallets       position(31:36) integer external,      
         temp_repack_pieces        position(37:42) integer external,
		 sundry_repack_pallets     position(43:48) integer external,      
         sundry_repack_pieces      position(49:54) integer external,
		 cc_pieces                 position(55:60) integer external,      
         cc_pallets                position(61:66) integer external,
		 envelope_pieces           position(67:72) integer external,      
         envelope_pallets          position(73:78) integer external,
		 yellow_pallets            position(79:84) integer external, 
		 order_weight 			   position(85:90) integer external,
		 top_stack_count 		   position(91:96) integer external,
		 order_pallets 			   position(97:102) integer external
        )