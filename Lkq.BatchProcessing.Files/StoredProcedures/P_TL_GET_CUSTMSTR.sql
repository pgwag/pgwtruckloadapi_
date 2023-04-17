create or replace PROCEDURE "P_TL_GET_CUSTMSTR" (custmstr OUT SYS_REFCURSOR)
IS
  --
  -- Purpose: To get customer info for Batch Processing (TL to WINS, custmstr.dat)
  --
  -- MODIFICATION HISTORY
  -- Person      Date    Comments
  -- ---------   ------  -------------------------------------------
  v_column_separator VARCHAR2(2) := ';';
BEGIN
    OPEN custmstr FOR
      SELECT Rpad(Substr (c.old_cust_no, 1, 4), 4, ' ') || v_column_separator  ||           
            Rpad(Substr (c.old_cust_no, 5, Length(c.old_cust_no) - 4), 4,' ') || v_column_separator ||                
            NULL || v_column_separator ||
            NULL || v_column_separator || 
            NULL || v_column_separator || 
            Nvl(To_char(c.insert_dt, 'YYYYDDMM'), ' ')  || v_column_separator ||
            CASE c.active_ind
                  WHEN 'Y' THEN 'A'
                  ELSE 'D'
                END
             || v_column_separator ||
             NULL || v_column_separator || 
             ( Rpad(Substr (c.old_cust_no, 1, 4), 4, ' ')
                  || ' '
                  || Trim(c.city_nm) ) || v_column_separator ||
             Nvl(Trim(c.cust_nm), '')  || v_column_separator || 
             Nvl(Trim(c.addr_1), '')  || v_column_separator  || 
             Nvl(Trim(c.addr_2), '')  || v_column_separator  || 
             Nvl(Trim(c.city_nm), '') || v_column_separator  || 
             Nvl(Trim(c.state_cd), '')  || v_column_separator  || 
             Nvl(Trim(c.zip_cd), '') || v_column_separator  || 
             Nvl(Trim(To_char(c.ar_no)), '') || v_column_separator  ||
             Nvl(NULL, '') || v_column_separator || 
             Nvl(Trim(c.arg_cust_type_cd), '') || v_column_separator || 
             'B' || v_column_separator  || 
             Nvl(Trim(c.sales_resp_cd), '') || v_column_separator  || 
             NULL || v_column_separator || 
             Nvl(NULL, c.arg_geo_zone) || v_column_separator || 
             Nvl(NULL, c.arg_geo_area) || v_column_separator  || 
             Nvl(NULL, c.branch_geo_zone)  || v_column_separator  || 
             Nvl(NULL, c.branch_geo_area)  || v_column_separator  || 
             NULL  || v_column_separator  || 
             NULL  || v_column_separator  || 
             'N'|| v_column_separator  ||           
             NULL || v_column_separator || 
             Nvl(To_char(c.update_dt, 'YYYYDDMM'), ' ') || v_column_separator  || 
             Nvl(Trim(c.update_user_id_no), '') || v_column_separator ||
             Nvl(Trim(c.addr_3), '') || v_column_separator
      FROM   argmaint.tl_customer c
      UNION
      SELECT Rpad(Substr (s.old_ship_to_no, 1, 4), 4, ' ') || v_column_separator || 
             Rpad(Substr (s.old_ship_to_no, 5, Length(s.old_ship_to_no) - 4),4,  ' ') || v_column_separator ||             
             NULL  || v_column_separator  || 
             NULL  || v_column_separator || 
             NULL || v_column_separator || 
             Nvl(To_char(s.insert_dt, 'YYYYDDMM'), ' ')  || v_column_separator || 
             CASE s.active_ind
                  WHEN 'Y' THEN 'A'
                  ELSE 'D'
                END  || v_column_separator  || 
            NULL  || v_column_separator || 
            Rpad(Substr (s.old_ship_to_no, 1, 4), 4, ' ')   || ' ' || Trim(s.city_nm) || v_column_separator  || 
            Nvl(Trim(s.cust_nm), '')  || v_column_separator  || 
            Nvl(Trim(s.addr_1), '')  || v_column_separator  || 
            Nvl(Trim(s.addr_2), '') || v_column_separator || 
            Nvl(Trim(s.city_nm), '')  || v_column_separator || 
            Nvl(Trim(s.state_cd), '') || v_column_separator  || 
            Nvl(Trim(s.zip_cd), '') || v_column_separator || 
            (SELECT ar_no
                 FROM   tl_customer
                 WHERE  s.cust_no = tl_customer.cust_no) || v_column_separator  || 
             NULL || v_column_separator  || 
             NULL || v_column_separator ||
             'S' || v_column_separator  || 
             Nvl(Trim(s.sales_resp_cd), '') || v_column_separator || 
             Nvl(NULL, '')  || v_column_separator || 
             Nvl(NULL, s.arg_geo_zone)  || v_column_separator || 
             Nvl(NULL, s.arg_geo_area)  || v_column_separator || 
             Nvl(NULL, s.branch_geo_zone) || v_column_separator || 
             Nvl(NULL, s.branch_geo_area) || v_column_separator || 
             NULL  || v_column_separator || 
             NULL  || v_column_separator  || 
             'N' || v_column_separator ||
             NULL  || v_column_separator || 
             Nvl(To_char(s.update_dt, 'YYYYDDMM'), ' ')  || v_column_separator || 
             Nvl(Trim(s.update_user_id_no), '')  || v_column_separator || 
             Nvl(Trim(s.addr_3), '') || v_column_separator
      FROM   argmaint.tl_customer_shipto s;
END;