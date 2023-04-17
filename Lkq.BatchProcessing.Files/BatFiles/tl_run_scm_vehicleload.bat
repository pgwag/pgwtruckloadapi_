:: Program to Call (APIs) for Creating files
:: FROM			: TruckLoad
:: TO			: SCM
:: FILES		: a_vehicle_load.prn
:: LOGIC		: Send "TRANSMITTED" Orders from TrckLoad to SCM with Load details
:: FREQUENCY	: Monday to Friday (Time - 8:15 PM)
:: LOGFILE   	: Batchname.log

@ECHO OFF

SET BATCHNAME=tl_run_scm_vehicleload
SET FILENAME=a_vehicle_load

:: Read from registry
::for /F "tokens=3" %A in ('reg query "PATH TO KEY" /v "KEYNAME"') DO (set UserID=%A)
::for /F "tokens=3" %A in ('reg query "PATH TO KEY" /v "KEYNAME"') DO (set Pwd=%A)

FOR /f "delims=" %%a IN (data.txt) DO SET %%a
SET UserID=%UserID%
SET Pwd=%Password%
SET Host=%Host%
SET Service=%Service%
SET Port=%Port%
SET FolderPath=%ExportPath%
SET SQLPlusfile=%SQLPlusfile%
SET SQLPlusexe=%SQLPlusexe%

SET LOGFILE=%FolderPath%\DataOut\%BATCHNAME%.log
SET TMPFILE=%FolderPath%\DataOut\%FILENAME%_tmp.txt
SET OUTPUTFILE=%FolderPath%\DataOut\%FILENAME%.prn

ECHO *********************************************************************************************>%LOGFILE%
ECHO Starting %BATCHNAME%.bat script %DATE% %TIME%>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%
ECHO.>>%LOGFILE%

::Check if error files and tmp file existing and clear the contents
IF EXIST %TMPFILE% (
	BREAK>%TMPFILE% )

ECHO Connecting to Database..>>%LOGFILE%

::For Local development environment. For Prod, comment the folowing line
%SQLPlusexe% %UserID%/%Pwd%@%Host%:%Port%/%Service% @%SQLPlusfile% %TMPFILE% 'p_tl_get_vehicleload'

:: For Prod, uncomment the following line
::SQLPLUS %UserID%/%Pwd%@%Host%:%Port%/%Service% @%SQLPlusfile% %TMPFILE% 'p_tl_get_vehicleload'

ECHO Stored Procedure execution completed >>%LOGFILE%
ECHO.>>%LOGFILE%
ECHO SQLCODE from Stored Procedure:%errorlevel% >>%LOGFILE%

SET scriptstatus=%errorlevel%

IF %errorlevel% == 0 (
	ECHO Stored Procedure executed successfully >>%LOGFILE%
	TYPE %TMPFILE%> %OUTPUTFILE%
	ECHO Successfully created the file - %OUTPUTFILE% >>%LOGFILE%

) ELSE (
	ECHO Error in creating the Output file - %OUTPUTFILE% >>%LOGFILE%
	ECHO Exception details:>>%LOGFILE%
	TYPE %TMPFILE%>> %LOGFILE%
)

ECHO.>>%LOGFILE%
ECHO.>>%LOGFILE%
ECHO ScriptStaus:%scriptstatus% >>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%
ECHO Colpleted %BATCHNAME%.bat>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%

ECHO COMPLETED %BATCHNAME%.bat

:: Uncomment the following line when job scheduled in Control M
::c:\ctmag\default\exe\_exit %scriptstatus%