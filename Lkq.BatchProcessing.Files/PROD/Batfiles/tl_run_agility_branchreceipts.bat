:: Program to update Agility PO# and HOLD_CD to 0 for Branch orders
:: FROM			: Agility
:: TO			: Truckload
:: FILES		: chillipos.out, arg_688_receipts.out
:: LOGIC		: Call Loader scripts for arg_688_receipts.out and chillipos.out. If successful, call stored procedure to update the details in Truckload
:: FREQUENCY	: Job called after Truckload\DataIn receives arg_688_receipts.out and chillipos.out files
:: LOGFILE   	: Batchname.log

@ECHO OFF

SET BATCHNAME=tl_run_agility_branch_receipts
SET filestr=%1%

:: Read from registry
for /F "tokens=3" %%A in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARGMaint\BatchCtm" /v "TL_Batch"') DO set WorkArea=%%A

FOR /f "delims=" %%a IN (%WorkArea%\Batfiles\data.txt) DO SET %%a
SET Database_key=%Database_key%

:: Read Database key from registry
for /F "tokens=3" %%B in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARGMaint\BatchCtm" /v "%Database_key%"') DO set ConnectionString=%%B
for /F "tokens=3" %%C in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARGMaint\BatchCtm" /v "TL_DB_Batch"') DO set DATAPATH=%%C

SET LOGFILE=%WorkArea%\Logs\%BATCHNAME%.log

ECHO *********************************************************************************************>%LOGFILE%
ECHO Starting %BATCHNAME%.bat script %DATE% %TIME%>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%
ECHO.>>%LOGFILE%

ECHO Finding the filename in %DATAPATH%\DataIn folder..>>%LOGFILE%

SET "filename=empty"

FOR /R %DATAPATH%\DataIn %%F in (*%filestr%*) do (
SET filename=%%~nF
SET fileext=%%~xF
)

IF "%filename%" == "empty" (
	ECHO No input file starting with %filestr% to process >>%LOGFILE%
	SET scriptstatus=1
	goto script_exit
) ELSE (
	ECHO Input file found>>%LOGFILE%
)

SET inputfile=%filename%%fileext%

ECHO Input file to process: %filename%%fileext%>>%LOGFILE%

SET sqlfile=%WorkArea%\SQL\p_tl_update_brchreceipts.sql
SET controlfile=%WorkArea%\Loader\tl_agility_brch_receipts_temp.ctl
SET badfile=%WorkArea%\Bad\%inputfile%.bad
SET datafile=%DATAPATH%\DataIn\%inputfile%
SET ctllog=%WorkArea%\Logs\tl_agility_brch_receipts_temp.ctl.log

SET DATASAVE=%WorkArea%\DataSave\%inputfile%
SET DISCARDFILE=%WorkArea%\Discard\%inputfile%.dsc

ECHO Loading %inputfile% data to table from datafile..>>%LOGFILE%
SQLLDR %ConnectionString% control=%controlfile% data=%datafile% bad=%badfile% LOG=%ctllog%

SET scriptstatus=%errorlevel%

IF %scriptstatus% == 0 (
	ECHO %inputfile% loaded successfully >>%LOGFILE%
) ELSE (
	ECHO %inputfile% contains bad data, so exiting job >>%LOGFILE%
	goto script_exit
)

ECHO.>>%LOGFILE%
ECHO Calling stored procedure to update Agility PO number information>>%LOGFILE%

:: For Prod, uncomment the following line
SQLPLUS %ConnectionString% @%SQLfile% %LOGFILE%

SET scriptstatus=%errorlevel%

IF %scriptstatus% == 0 (
	ECHO Stored procedure executed successfuy >>%LOGFILE%
	cscript z:\argmaint\batch\scripts\VersionFile.vbs //nologo AGILITY -M5 %datafile% %DATASAVE%
) ELSE (
	ECHO Error in p_tl_update_brchreceipts.sql. Check %LOGFILE% >>%LOGFILE%
	cscript z:\argmaint\batch\scripts\VersionFile.vbs //nologo AGILITY -M5 %datafile% %DISCARDFILE%
	goto script_exit
)

ECHO Calling VersionFile script for Log files >>%LOGFILE%
cscript z:\argmaint\batch\scripts\VersionFile.vbs //nologo AGILITY -V5 %LOGFILE%
cscript z:\argmaint\batch\scripts\VersionFile.vbs //nologo AGILITY -V5 %ctllog%

:script_exit
:: Uncomment the following line when job scheduled in Control M
c:\ctmag\default\exe\_exit %scriptstatus%