:: Program to FTP from DataOut folder to WareHouse
:: FROM			: TruckLoad
:: TO			: WareHouse
:: FILES		: customer.download.argprism.dat
:: LOGIC		: FTP customer.download.argprism.dat file from DataOut to WareHouse
:: FREQUENCY	: Monday to Friday 
:: LOGFILE   	: Batchname.log

@ECHO OFF

SET BATCHNAME=ftp_dwhs_customer
SET FILENAME=customer.download.argprism

:: Read from registry
::for /F "tokens=3" %A in ('reg query "PATH TO KEY" /v "KEYNAME"') DO (set wins_user=%A)
::for /F "tokens=3" %A in ('reg query "PATH TO KEY" /v "KEYNAME"') DO (set wins_pwd=%A)

FOR /f "delims=" %%a IN (ftp_data.txt) DO SET %%a
SET dwhs_server=%dwhs_server%
SET dwhs_directory=%dwhs_directory%
SET dwhs_user=%dwhs_user%
SET dwhs_pwd=%dwhs_pwd%
SET WorkArea=%WorkArea%
SET DataPath=%DataPath%

SET LOGFILE=%WorkArea%\Logs\%BATCHNAME%.log
SET SOURCEFILE=%DataPath%\DataOut\%FILENAME%.dat
SET FTPSCRIPTFILE=%WorkArea%\Batfiles\%BATCHNAME%_script.txt

SET "ftp_response=error"

ECHO *********************************************************************************************>%LOGFILE%
ECHO Starting %BATCHNAME%.bat script %DATE% %TIME%>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%
ECHO.>>%LOGFILE%

ECHO Writing commands to FTP script file...>>%LOGFILE%	
	
ECHO open %dwhs_server%>%FTPSCRIPTFILE%
ECHO %dwhs_user%>>%FTPSCRIPTFILE%
ECHO %dwhs_pwd%>>%FTPSCRIPTFILE%
ECHO cd %dwhs_directory%>>%FTPSCRIPTFILE%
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

ECHO.>>%LOGFILE%
ECHO ScriptStaus:%scriptstatus% >>%LOGFILE%
ECHO.>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%
ECHO Completed %BATCHNAME%.bat>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%

ECHO COMPLETED %BATCHNAME%.bat

:: Uncomment the following line when job scheduled in Control M
c:\ctmag\default\exe\_exit %scriptstatus%