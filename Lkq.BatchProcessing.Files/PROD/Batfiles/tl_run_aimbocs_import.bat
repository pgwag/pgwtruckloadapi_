:: Program to update AIMBOCS information in Truckload after receiving AIMBOCS information 
:: FROM			: AIMBOCS
:: TO			: Truckload
:: FILES		: aim_prism_summary, aim_prism_detail
:: LOGIC		: Call Loader scripts for aim_prism_summary and aim_prism_detail. If successful, call stored procedure to update the details in Truckload
:: FREQUENCY	: Job called after Truckload\DataIn receives aim_prism_detail and aim_prism_summary files
:: LOGFILE   	: Batchname.log

@ECHO OFF

SET BATCHNAME=tl_run_aimbocs_import
SET detail_filestr=aim_prism_detail.dat
SET summary_filestr=aim_prism_summary.dat

:: Read from registry
for /F "tokens=3" %%A in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARGMaint\BatchCtm" /v "TL_Batch"') DO set WorkArea=%%A

FOR /f "delims=" %%a IN (%WorkArea%\Batfiles\data.txt) DO SET %%a
SET Database_key=%Database_key%

:: Read Database key from registry
for /F "tokens=3" %%B in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARGMaint\BatchCtm" /v "%Database_key%"') DO set ConnectionString=%%B
for /F "tokens=3" %%C in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARGMaint\BatchCtm" /v "TL_DB_Batch"') DO set DATAPATH=%%C

SET LOGFILE=%WorkArea%\Logs\%BATCHNAME%.log

SET controlfile=%WorkArea%\Loader\tl_aim_detail_temp.ctl
SET ctllog=%WorkArea%\Logs\tl_aim_detail_temp.ctl.log

ECHO *********************************************************************************************>%LOGFILE%
ECHO Starting %BATCHNAME%.bat script %DATE% %TIME%>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%
ECHO.>>%LOGFILE%

SET "filename=empty"

ECHO Finding the full filename.. in %DATAPATH%\DataIn\ >>%LOGFILE%

FOR /R %DATAPATH%\DataIn\ %%F in (*%detail_filestr%*) do (
set filename=%%~nF
set filetype=%%~xF )

IF "%filename%" == "empty" (
	ECHO No input file starting with %detail_filestr% to process >>%LOGFILE%
	SET scriptstatus=1
	goto script_exit
) ELSE (
	ECHO Input file found>>%LOGFILE%
)

SET detail_file=%filename%%filetype%
SET datafile=%DATAPATH%\DataIn\%detail_file%
SET badfile=%WorkArea%\Bad\%detail_file%

ECHO Loading %datafile% data to table from datafile..>>%LOGFILE%
SQLLDR %ConnectionString% control=%controlfile% data=%datafile% BAD=%badfile% LOG=%ctllog%

SET scriptstatus=%errorlevel%

IF %scriptstatus% == 0 (
	ECHO %detail_file% loaded successfully >>%LOGFILE%
) ELSE (
	ECHO %detail_file% contains bad data, so exiting job >>%LOGFILE%
	goto script_exit
)

SET summary_file=%summary_filestr%%filetype%
SET summaryctlfile=%WorkArea%\Loader\tl_load_order_temp.ctl
SET summarybadfile=%WorkArea%\Bad\%summary_file%
SET summarydatafile=%DATAPATH%\DataIn\%summary_file%
SET summarylog=%WorkArea%\Logs\tl_load_order_temp.ctl.log

ECHO Loading %summary_file% data to table from datafile..>>%LOGFILE%
SQLLDR %ConnectionString% control=%summaryctlfile% data=%summarydatafile% bad=%summarybadfile% LOG=%summarylog%

SET scriptstatus=%errorlevel%

IF %scriptstatus% == 0 (
	ECHO %summary_file% loaded successfully >>%LOGFILE%
) ELSE (
	ECHO %summary_file% contains bad data, so exiting job >>%LOGFILE%
	goto script_exit
)

ECHO.>>%LOGFILE%
ECHO Calling stored procedure to update AIMBOCS information>>%LOGFILE%

SET sqldetail=%WorkArea%\SQL\p_tl_update_aim_details.sql
SET detail_datasave=%WorkArea%\DataSave\%detail_file%
SET detail_discard=%WorkArea%\Discard\%detail_file%.dsc

SQLPLUS %ConnectionString% @%sqldetail% %LOGFILE%

SET scriptstatus=%errorlevel%

IF %scriptstatus% == 0 (
	ECHO Stored Procedure p_tl_update_aim_details executed successfully >>%LOGFILE%
	ECHO Order Parts' weights updated successfully>>%LOGFILE%
	ECHO %detail_file% file moved to DataSave folder >>%LOGFILE%
	cscript z:\argmaint\batch\scripts\VersionFile.vbs //nologo AIM -M5 %datafile% %detail_datasave%
	
) ELSE (
	ECHO Stored Procedure p_tl_update_aim_details failed. Check logs >>%LOGFILE%
	ECHO %detail_file% file moved to Discard folder >>%LOGFILE%
	cscript z:\argmaint\batch\scripts\VersionFile.vbs //nologo AIM -M5 %datafile% %detail_discard%
	goto script_exit
)

SET sqlload=%WorkArea%\SQL\p_tl_update_aim_load.sql
SET summary_datasave=%WorkArea%\DataSave\%summary_file%
SET summary_discard=%WorkArea%\Discard\%summary_file%.dsc

SQLPLUS %ConnectionString% @%sqlload% %LOGFILE%

SET scriptstatus=%errorlevel%

IF %scriptstatus% == 0 (
	ECHO Stored Procedure p_tl_update_aim_load executed successfully >>%LOGFILE%
	ECHO Order weight, pallets and Load information updated successfully>>%LOGFILE%
	ECHO %summary_file% file moved to DataSave folder >>%LOGFILE%
	cscript z:\argmaint\batch\scripts\VersionFile.vbs //nologo AIM -M5 %summarydatafile% %summary_datasave%
	
) ELSE (
	ECHO Stored Procedure p_tl_update_aim_load failed. Check logs >>%LOGFILE%
	ECHO %summary_file% file moved to Discard folder >>%LOGFILE%
	cscript z:\argmaint\batch\scripts\VersionFile.vbs //nologo AIM -M5 %summarydatafile% %summary_discard%
	goto script_exit
)

ECHO Calling VersionFile script for Log files >>%LOGFILE%
cscript z:\argmaint\batch\scripts\VersionFile.vbs //nologo AIM -V5 %LOGFILE%

ECHO COMPLETED %BATCHNAME%.bat

:script_exit
:: Uncomment the following line when job scheduled in Control M
c:\ctmag\default\exe\_exit %scriptstatus%