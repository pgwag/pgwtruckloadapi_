:: Program to FTP from DataOut folder to WINS
:: FROM			: TruckLoad
:: TO			: WINS
:: FILES		: custmstr.dat
:: LOGIC		: FTP custmstr.dat file from DataOut to WINS
:: FREQUENCY	: Monday to Friday 
:: LOGFILE   	: Batchname.log

@ECHO OFF

SET BATCHNAME=ftp_wins_aversion
SET FILENAME=tmka_test_V1

:: Read from registry
::for /F "tokens=3" %A in ('reg query "PATH TO KEY" /v "KEYNAME"') DO (set wins_user=%A)
::for /F "tokens=3" %A in ('reg query "PATH TO KEY" /v "KEYNAME"') DO (set wins_pwd=%A)

FOR /f "delims=" %%a IN (ftp_data.txt) DO SET %%a
SET wins_cust_server=%wins_cust_server%
SET wins_aversion_directory=%wins_aversion_directory%
SET wins_user=%wins_user%
SET wins_pwd=%wins_pwd%
SET WorkArea=%WorkArea%
SET DataPath=%DataPath%

SET LOGFILE=%WorkArea%\Logs\%BATCHNAME%.log
SET FTPLOGS=%WorkArea%\Logs\%BATCHNAME%_ftp_log.txt
SET SOURCEFILE=%DataPath%\DataOut\%FILENAME%.dat

SET FTPSCRIPTFILE=%WorkArea%\Batfiles\%BATCHNAME%_script.txt

SET "ftp_response=error"

ECHO *********************************************************************************************>%LOGFILE%
ECHO Starting %BATCHNAME%.bat script %DATE% %TIME%>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%
ECHO.>>%LOGFILE%

ECHO Writing commands to FTP script file...>>%LOGFILE%	
	
ECHO open %wins_cust_server%>%FTPSCRIPTFILE%
ECHO %wins_user%>>%FTPSCRIPTFILE%
ECHO %wins_pwd%>>%FTPSCRIPTFILE%
ECHO cd %wins_aversion_directory%>>%FTPSCRIPTFILE%
ECHO put %SOURCEFILE%>>%FTPSCRIPTFILE%
ECHO quit>>%FTPSCRIPTFILE%

ECHO Calling the FTP Script file...>>%LOGFILE%
	
ftp -s:%FTPSCRIPTFILE% >> %LOGFILE%

for /f "delims=" %%a in ('findstr /C:"226 Transfer complete" %LOGFILE%') do set ftp_response=%%a

IF "%ftp_response%" == "error" (
	ECHO.>>%LOGFILE%	
	ECHO Error in FTP'ing the file - %SOURCEFILE% >>%LOGFILE%
	SET scriptstatus=1
) ELSE (
	ECHO.>>%LOGFILE%
	ECHO File %SOURCEFILE% FTP'ed successfully >>%LOGFILE%
	SET scriptstatus=0
)

ECHO %scriptstatus%
ECHO.>>%LOGFILE%
ECHO ScriptStaus:%scriptstatus% >>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%
ECHO Completed %BATCHNAME%.bat>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%

ECHO COMPLETED %BATCHNAME%.bat

:: Uncomment the following line when job scheduled in Control M
::c:\ctmag\default\exe\_exit %scriptstatus%