create or replace PROCEDURE             "P_TL_INSERT_PROJECTION_DATA" 
(in_start_dt    IN  DATE,
in_end_dt       IN DATE)

AS 
  -- IN start_dt , IN end_dt = should be in yyyy-MM-dd format while executing
  -- Purpose: To Insert 'n' years data into tl_packers_projection table
  --
  -- MODIFICATION HISTORY
  -- Person      Date    Comments
  -- ---------   ------  ------------------------------------------- 

v_start_dt  DATE;
v_end_dt    DATE;
  
BEGIN

v_start_dt := TO_DATE(in_start_dt, 'DD-MM-RRRR');
v_end_dt := TO_DATE(in_end_dt, 'DD-MM-RRRR');
   
INSERT INTO Truckload.tl_packers_projection
    (PROJECTION_DATE,
    PROJECTION_DAY,
    SERVICIBLITY,
    AVAILABLE_PACKERS
    )
SELECT
    TO_DATE("A1"."START_DATE",'DD-MM-RRRR') + level - 1 ,
    trim(to_char("A1"."START_DATE" + level - 1, 'DAY')) ,
    CASE
        WHEN trim(to_char("A1"."START_DATE" + level - 1, 'DAY')) = 'SATURDAY' THEN
            0
        WHEN trim(to_char("A1"."START_DATE" + level - 1, 'DAY')) = 'SUNDAY' THEN
            0
        ELSE
        1
    END,
    CASE
        WHEN trim(to_char("A1"."START_DATE" + level - 1, 'DAY')) = 'SATURDAY' THEN
            0
        WHEN trim(to_char("A1"."START_DATE" + level - 1, 'DAY')) = 'SUNDAY' THEN
            0
        ELSE
            36
    END 
FROM
    (SELECT
        TO_DATE(v_start_dt, 'DD-MM-RRRR') "START_DATE",
        TO_DATE(v_end_dt, 'DD-MM-RRRR') "END_DATE"
        FROM
        "SYS"."DUAL" "A2"
    ) "A1"
    CONNECT BY
    level <= trunc("A1"."END_DATE") - trunc("A1"."START_DATE") + 1;        

END P_TL_INSERT_PROJECTION_DATA;