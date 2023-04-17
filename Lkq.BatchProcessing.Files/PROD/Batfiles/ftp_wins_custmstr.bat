:: Program to FTP from DataOut folder to WINS
:: FROM			: TruckLoad
:: TO			: WINS
:: FILES		: custmstr.dat
:: LOGIC		: FTP custmstr.dat file from DataOut to WINS
:: FREQUENCY	: Monday to Friday 
:: LOGFILE   	: Batchname.log

@ECHO OFF

SET BATCHNAME=ftp_wins_custmstr
SET FILENAME=custmstr

:: Read from registry
for /F "tokens=3" %%A in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARGMaint\BatchCtm" /v "TL_Batch"') DO set WorkArea=%%A

for /F "tokens=3" %%B in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARG2000+\FTP\WINS" /v "Machine"') DO set wins_cust_server=%%B
for /F "tokens=3" %%C in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARG2000+\FTP\WINS" /v "Username"') DO set wins_user=%%C
for /F "tokens=3" %%D in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARG2000+\FTP\WINS" /v "Password"') DO set wins_pwd=%%D
for /F "tokens=3" %%E in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARG2000+\FTP\WINS" /v "DirectoryCustomer"') DO set wins_cust_directory=%%E

SET LOGFILE=%WorkArea%\Logs\%BATCHNAME%.log
SET SOURCEFILE=%WorkArea%\DataOut\%FILENAME%.dat
SET FTPSCRIPTFILE=%WorkArea%\Batfiles\%BATCHNAME%_script.txt
SET DATASAVE=%WorkArea%\DataSave\%FILENAME%.dat

SET "ftp_response=error"

ECHO *********************************************************************************************>%LOGFILE%
ECHO Starting %BATCHNAME%.bat script %DATE% %TIME%>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%
ECHO.>>%LOGFILE%

ECHO Writing commands to FTP script file...>>%LOGFILE%	
	
ECHO open %wins_cust_server%>%FTPSCRIPTFILE%
ECHO %wins_user%>>%FTPSCRIPTFILE%
ECHO %wins_pwd%>>%FTPSCRIPTFILE%
ECHO cd %wins_cust_directory%>>%FTPSCRIPTFILE%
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
	
	:: Version and move the DataFile	
	ECHO Calling VersionFile script for data files >>%LOGFILE%
	cscript z:\argmaint\batch\scripts\VersionFile.vbs //nologo WINS -M5 %SOURCEFILE% %DATASAVE%
	
	SET scriptstatus=0	
)

ECHO %scriptstatus%
ECHO.>>%LOGFILE%
ECHO ScriptStaus:%scriptstatus% >>%LOGFILE%

ECHO *********************************************************************************************>>%LOGFILE%
ECHO Completed %BATCHNAME%.bat>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%

ECHO Calling VersionFile script for Log files >>%LOGFILE%
cscript z:\argmaint\batch\scripts\VersionFile.vbs //nologo WINS -V5 %LOGFILE% 

ECHO COMPLETED %BATCHNAME%.bat

:: Uncomment the following line when job scheduled in Control M
c:\ctmag\default\exe\_exit %scriptstatus%