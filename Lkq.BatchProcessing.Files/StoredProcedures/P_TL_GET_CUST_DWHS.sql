create or replace PROCEDURE             "P_TL_GET_CUST_DWHS"          
      (Contact OUT sys_refcursor)   

IS
--
-- Purpose:Get the customer  information for sending it to Data Warehouse
--
-- MODIFICATION HISTORY
-- Person      Date    Comments
-- ---------   ------  -------------------------------------------
v_column_separator VARCHAR2(2) := ',' ;
BEGIN

OPEN Contact for
    SELECT  
        SUBSTR(OLD_CUST_NO, 1, 4) || v_column_separator ||  
        SUBSTR(OLD_CUST_NO, -4) || v_column_separator || 
        null || v_column_separator ||
        SUBSTR(OLD_CUST_NO, 1, 4) || v_column_separator ||  
        null || v_column_separator ||
        null || v_column_separator || 
        'BILLING ONLY' || v_column_separator || 
        (CASE active_ind 
            WHEN 'Y' THEN 'A' 
            ELSE 'D' END )  || v_column_separator ||
        (CASE active_ind 
            WHEN 'Y' THEN 'A' 
            ELSE 'D' END ) 
            || v_column_separator || 
        '"' || SUBSTR(OLD_CUST_NO, 1, 4) || ' ' || city_nm || '"' || v_column_separator || 
        (CASE 
            WHEN cust_nm IS NOT NULL THEN '"' || cust_nm || '"' 
            ELSE '' END ) 
            || v_column_separator || 
        (CASE 
            WHEN addr_1 IS NOT NULL THEN '"' || addr_1 || '"' 
            ELSE '' END ) 
            || v_column_separator || 
        (CASE 
            WHEN addr_2 IS NOT NULL THEN '"' || addr_2 || '"' 
            ELSE '' END )
            || v_column_separator || 
        (CASE 
            WHEN city_nm IS NOT NULL THEN '"' || city_nm || '"' 
            ELSE '' END ) 
            || v_column_separator || 
        NVL(state_cd, '') || v_column_separator ||
        NVL(zip_cd, '') || v_column_separator ||
        (CASE 
            WHEN tl_customer.contact IS NOT NULL THEN '"' || tl_customer.contact || '"' 
            ELSE '' END ) 
            || v_column_separator ||  
        NVL(null, '') || v_column_separator ||
        NVL(null, '') || v_column_separator ||
        NVL(null, '') || v_column_separator ||
        NVL(ar_no, '') || v_column_separator ||  
        NVL(null, '') || v_column_separator ||
        NVL(ARG_CUST_TYPE_CD, '') || v_column_separator ||
        NVL(bill_to_only_ind, '') || v_column_separator ||
        NVL(sales_resp_cd, '') || v_column_separator ||
        NVL(arg_geo_zone, '') || v_column_separator ||
        NVL(arg_geo_area, '') || v_column_separator ||
        NVL(branch_geo_zone, '') || v_column_separator ||
        NVL(branch_geo_area, '') || v_column_separator ||
        NVL(credit_rating_cd, '') || v_column_separator ||
        NVL('N', '') || v_column_separator ||
        NVL('0000', '') || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        NVL(paymt_terms_cd, '') || v_column_separator ||
        null || v_column_separator ||
        NVL(tax_flag, '') || v_column_separator ||
        NVL(fax_phone_no, '') || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        NVL(email_addr, '') || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        NVL(addr_3, '') || v_column_separator ||
        null || v_column_separator ||
        0 || v_column_separator ||
        'TRUCK' || v_column_separator ||
        'TL_CUSTOMER' || v_column_separator ||
        'TL_RUN_DWHS_CUSTOMER.BAT' || v_column_separator ||
        TO_CHAR(SYSDATE, 'DD-MON-YYYY') 
    FROM 
        tl_customer 
    UNION
    SELECT 
        SUBSTR(old_ship_to_no, 1, 4) || v_column_separator ||
        SUBSTR(old_ship_to_no, -4) || v_column_separator ||
        null || v_column_separator ||
        SUBSTR(old_ship_to_no, 1, 4) || v_column_separator ||  
        null || v_column_separator ||
        null || v_column_separator || 
        'SHIPPING ONLY' || v_column_separator || 
        (CASE active_ind 
            WHEN 'Y' THEN 'A' 
            ELSE 'D' END ) 
            || v_column_separator ||
        (CASE active_ind 
            WHEN 'Y' THEN 'A' 
            ELSE 'D' END) 
            || v_column_separator ||
        '"' || SUBSTR(old_ship_to_no, 1, 4) || ' ' || city_nm || '"'|| v_column_separator || 
        (CASE 
            WHEN cust_nm IS NOT NULL THEN '"' || cust_nm || '"' 
            ELSE '' END )
            || v_column_separator || 
        (CASE 
            WHEN addr_1 IS NOT NULL THEN '"' || addr_1 || '"' 
            ELSE '' END )
            || v_column_separator || 
        (CASE 
            WHEN addr_2 IS NOT NULL THEN '"' || addr_2 || '"' 
            ELSE '' END )
            || v_column_separator || 
        (CASE 
            WHEN city_nm IS NOT NULL THEN '"' || city_nm || '"' 
            ELSE '' END )
            || v_column_separator ||
        NVL(state_cd, '') || v_column_separator ||
        NVL(zip_cd, '') || v_column_separator ||
        NVL(tl_customer_shipto.contact, '') || v_column_separator ||
        NVL(null, '') || v_column_separator ||
        NVL(null, '') || v_column_separator ||
        NVL(null, '') || v_column_separator ||
        null || v_column_separator ||  
        NVL(null, '') || v_column_separator ||
        NVL(customer_type, '') || v_column_separator ||
        NVL(bill_to_only_ind, '') || v_column_separator ||
        NVL(sales_resp_cd, '') || v_column_separator ||
        NVL(arg_geo_zone, '') || v_column_separator ||
        NVL(arg_geo_area, '') || v_column_separator ||
        NVL(branch_geo_zone, '') || v_column_separator ||
        NVL(branch_geo_area, '') || v_column_separator ||
        NVL(credit_rating, '') || v_column_separator ||
        NVL('N', '') || v_column_separator ||
        NVL('0000', '') || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        NVL(tax_flag, '') || v_column_separator ||
        NVL(fax_phone_no, '') || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        NVL(email_addr, '') || v_column_separator ||
        null || v_column_separator ||
        null || v_column_separator ||
        cust_store_no || v_column_separator ||
        NVL(addr_3, '') || v_column_separator ||
        null || v_column_separator ||
        0 || v_column_separator ||
        'TRUCK' || v_column_separator ||
        'TL_CUSTOMER_SHIPTO' || v_column_separator ||
        'TL_RUN_DWHS_CUSTOMER.BAT' || v_column_separator ||
        TO_CHAR(SYSDATE, 'DD-MON-YYYY') 
    FROM 
        tl_customer_shipto; 




END;