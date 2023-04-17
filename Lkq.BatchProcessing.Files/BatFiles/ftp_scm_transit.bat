:: Program to FTP from DataOut folder to SCM
:: FROM			: TruckLoad
:: TO			: SCM
:: FILES		: a_vehicle_loadline.prn
:: LOGIC		: FTP a_vehicle_loadline.prn file from DataOut to SCM (SFTP, no ssh keys required for sftp)
:: FREQUENCY	: Monday to Friday 
:: LOGFILE   	: Batchname.log

@ECHO OFF

SET BATCHNAME=ftp_scm_transit
SET FILENAME=a_vehicle_loadline

:: Read from registry
::for /F "tokens=3" %A in ('reg query "PATH TO KEY" /v "KEYNAME"') DO (set scm_uname=%A)
::for /F "tokens=3" %A in ('reg query "PATH TO KEY" /v "KEYNAME"') DO (set scm_pwd=%A)

FOR /f "delims=" %%a IN (ftp_data.txt) DO SET %%a
SET WorkArea=%WorkArea%
SET DataPath=%DataPath%
SET scm_server=%scm_server%
SET scm_directory=%scm_directory%
SET scm_uname=%scm_uname%
SET scm_pwd=%scm_pwd%

SET LOGFILE=%WorkArea%\Logs\%BATCHNAME%.log
SET FTPLOGS=%WorkArea%\Logs\%BATCHNAME%_ftp_log.txt
SET SOURCEFILE=%DataPath%\DataOut\%FILENAME%.prn

ECHO *********************************************************************************************>%LOGFILE%
ECHO Starting %BATCHNAME%.bat script %DATE% %TIME%>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%
ECHO.>>%LOGFILE%

ECHO Calling ARGSFTP for transferring the file>>%LOGFILE%	

ARGSFTP %SOURCEFILE%  PUT %SCMCloudDataDir% -m:%scm_server% -u:%scm_uname% -p:%scm_pwd% 

set scriptstatus=%errorlevel%
echo %scriptstatus%
if %scriptstatus% GEQ 1 (goto script_error) else (goto script_success)

:script_error
	ECHO.>>%LOGFILE%	
	ECHO Error in FTP'ing the file - %SOURCEFILE% >>%LOGFILE%
	goto script_exit

:script_success
	ECHO.>>%LOGFILE%
	ECHO File %SOURCEFILE% FTP'ed successfully >>%LOGFILE%
	goto script_exit
	
:script_exit
ECHO.>>%LOGFILE%
ECHO ScriptStaus:%scriptstatus% >>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%
ECHO Completed %BATCHNAME%.bat>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%

ECHO COMPLETED %BATCHNAME%.bat

:: Uncomment the following line when job scheduled in Control M
::c:\ctmag\default\exe\_exit %scriptstatus%