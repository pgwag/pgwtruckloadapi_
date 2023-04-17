:: Program to Call (Stored Proc) for Creating files
:: FROM			: TruckLoad
:: TO			: WINS
:: FILES		: tmka.dat
:: LOGIC		: Send Aversion details from TrckLoad to WINS
:: FREQUENCY	:  
:: LOGFILE   	: Batchname.log

@ECHO OFF

SET BATCHNAME=tl_run_wins_aversion
SET FILENAME=tmka

:: Read from registry
for /F "tokens=3" %%B in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARGMaint\BatchCtm" /v "TL_Batch"') DO set WorkArea=%%B

FOR /f "delims=" %%a IN (%WorkArea%\Batfiles\data.txt) DO SET %%a
SET Database_key=%Database_key%

:: Read Database key from registry
for /F "tokens=3" %%A in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARGMaint\BatchCtm" /v "%Database_key%"') DO set ConnectionString=%%A

SET LOGFILE=%WorkArea%\Logs\%BATCHNAME%.log
SET TMPFILE=%WorkArea%\Bin\%FILENAME%_tmp.txt
SET OUTPUTFILE=%WorkArea%\DataOut\%FILENAME%.dat
SET SQLPlusfile=%WorkArea%\SQL\SqlPlus.sql

ECHO *********************************************************************************************>%LOGFILE%
ECHO Starting %BATCHNAME%.bat script %DATE% %TIME%>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%
ECHO.>>%LOGFILE%

::Check if error files and tmp file existing and clear the contents
IF EXIST %TMPFILE% (
	BREAK>%TMPFILE% )

ECHO Connecting to Database..>>%LOGFILE%

:: For Prod, uncomment the following line
SQLPLUS %ConnectionString% @%SQLPlusfile% %TMPFILE% 'p_tl_get_custaversion'

SET scriptstatus=%errorlevel%

IF %scriptstatus% == 0 (
	ECHO Stored Procedure executed successfully >>%LOGFILE%
	TYPE %TMPFILE%> %OUTPUTFILE%
	ECHO Successfully created the file - %OUTPUTFILE% >>%LOGFILE%

) ELSE (
	ECHO Error in creating the Output file - %OUTPUTFILE% >>%LOGFILE%
	ECHO Exception details:>>%LOGFILE%
	TYPE %TMPFILE%>> %LOGFILE%
)

ECHO.>>%LOGFILE%
ECHO ScriptStaus:%scriptstatus% >>%LOGFILE%
ECHO.>>%LOGFILE%

ECHO *********************************************************************************************>>%LOGFILE%
ECHO Completed %BATCHNAME%.bat>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%

ECHO Calling VersionFile script for Log files >>%LOGFILE%
cscript z:\argmaint\batch\scripts\VersionFile.vbs //nologo WINS -V5 %LOGFILE%

ECHO COMPLETED %BATCHNAME%.bat

:: Uncomment the following line when job scheduled in Control M
c:\ctmag\default\exe\_exit %scriptstatus%