:: Program to Call (Stored Proc) for Creating files
:: FROM			: TruckLoad
:: TO			: AIMBOCS
:: FILES		: ARGAIMORDER_NO-ORDER_DATETIME
:: LOGIC		: Call stored Procedure to create ARGAIMOrderNo-OrderDatetime.dat
:: FREQUENCY	: After EOS Order creation, this job is called to send order details to AIMBOCS
:: LOGFILE   	: Batchname.log

@ECHO OFF

SET BATCHNAME=tl_run_aimbocs_export
SET Order_No=910429
SET FILENAME=ARGAIM%Order_No%

:: Read from registry
for /F "tokens=3" %%B in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARGMaint\BatchCtm" /v "TL_Batch"') DO set WorkArea=%%B

FOR /f "delims=" %%a IN (%WorkArea%\Batfiles\data.txt) DO SET %%a
SET Database_key=%Database_key%

:: Read Database key from registry
for /F "tokens=3" %%A in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARGMaint\BatchCtm" /v "%Database_key%"') DO set ConnectionString=%%A
for /F "tokens=3" %%C in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\AIM\BatchCtm" /v "PDataIn"') DO set AIM_directory=%%C

SET LOGFILE=%WorkArea%\Logs\%BATCHNAME%.log
SET OUTPUTPATH=\\AGLAUR3VORA01.LKQ.LKQX.NET\zdrive\Truckload\Batch\DataOut\
SET SQLfile=%WorkArea%\SQL\p_tl_get_aimorder.sql

ECHO *********************************************************************************************>%LOGFILE%
ECHO Starting %BATCHNAME%.bat script %DATE% %TIME%>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%
ECHO.>>%LOGFILE%

ECHO Connecting to Database..>>%LOGFILE%

:: For Prod, uncomment the following line
SQLPLUS %ConnectionString% @%SQLfile% %LOGFILE% %Order_No%

SET scriptstatus=%errorlevel%

IF %scriptstatus% == 0 (
	ECHO Stored Procedure executed successfully >>%LOGFILE%
	ECHO Successfully created the file in %OUTPUTPATH% >>%LOGFILE%	
) ELSE (
	ECHO Error in creating the Output file - %OUTPUTPATH% >>%LOGFILE%
	ECHO Exception details:>>%LOGFILE%
)

ECHO.>>%LOGFILE%
ECHO ScriptStaus from Stored Procedure:%scriptstatus% >>%LOGFILE%
ECHO.>>%LOGFILE%

ECHO *********************************************************************************************>>%LOGFILE%
ECHO Completed %BATCHNAME%.bat>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%

ECHO Calling VersionFile script for Log files >>%LOGFILE%
cscript z:\argmaint\batch\scripts\VersionFile.vbs //nologo AIM -V5 %LOGFILE%

ECHO COMPLETED %BATCHNAME%.bat

:: Uncomment the following line when job scheduled in Control M
c:\ctmag\default\exe\_exit %scriptstatus%