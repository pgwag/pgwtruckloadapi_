:: Program to FTP from DataOut folder to WareHouse
:: FROM			: TruckLoad
:: TO			: WareHouse
:: FILES		: customer.download.argprism.dat
:: LOGIC		: FTP customer.download.argprism.dat file from DataOut to WareHouse
:: FREQUENCY	: Monday to Friday 
:: LOGFILE   	: Batchname.log

@ECHO OFF

:: To append datetime to filename, format datetime to Date_HHMMSS
SET mydate=%date:/=%
SET mytime=%time::=% 
set mydate=%mydate:~4,8%
set mytime=%mytime:~1,6%

SET BATCHNAME=ftp_dwhs_customer
SET FILENAME=customer.download.argprism
SET NEWFILENAME=%FILENAME%_%mydate: =_%_%mytime:.=_%.dat

:: Read from registry
for /F "tokens=3" %%A in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARGMaint\BatchCtm" /v "TL_Batch"') DO set WorkArea=%%A

::FTP Details
for /F "tokens=3" %%B in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARG2000+\FTP\DWHS" /v "Machine"') DO set dwhs_server=%%B
for /F "tokens=3" %%C in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARG2000+\FTP\DWHS" /v "Username"') DO set dwhs_user=%%C
for /F "tokens=3" %%D in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARG2000+\FTP\DWHS" /v "Password"') DO set dwhs_pwd=%%D
for /F "tokens=3" %%E in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARG2000+\FTP\DWHS" /v "Directory"') DO set dwhs_directory=%%E

SET LOGFILE=%WorkArea%\Logs\%BATCHNAME%.log
SET DATAFILE=%WorkArea%\DataOut\%FILENAME%.dat
SET FTPSCRIPTFILE=%WorkArea%\Batfiles\%BATCHNAME%_script.txt
SET DATASAVE=%WorkArea%\DataSave\

SET "ftp_response=error"

ECHO *********************************************************************************************>%LOGFILE%
ECHO Starting %BATCHNAME%.bat script %DATE% %TIME%>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%
ECHO.>>%LOGFILE%

ECHO Appending Datetime stamp to filename..>>%LOGFILE%
ECHO Newfilename: %NEWFILENAME%>>%LOGFILE%
ECHO.>>%LOGFILE%

rename %DATAFILE% %NEWFILENAME%

SET SOURCEFILE=%WorkArea%\DataOut\%NEWFILENAME%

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
	:: Move the files if FTP Successful
	move %SOURCEFILE% %DATASAVE%
)

ECHO.>>%LOGFILE%
ECHO ScriptStaus:%scriptstatus% >>%LOGFILE%
ECHO.>>%LOGFILE%

ECHO *********************************************************************************************>>%LOGFILE%
ECHO Completed %BATCHNAME%.bat>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%

ECHO Calling VersionFile script for Log files >>%LOGFILE%
cscript z:\argmaint\batch\scripts\VersionFile.vbs //nologo DWHS -M5 %LOGFILE% %LOGFILE%

ECHO COMPLETED %BATCHNAME%.bat

:: Uncomment the following line when job scheduled in Control M
c:\ctmag\default\exe\_exit %scriptstatus%