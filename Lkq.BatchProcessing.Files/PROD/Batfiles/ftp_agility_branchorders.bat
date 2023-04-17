:: Program to FTP from DataOut folder to Agility
:: FROM			: TruckLoad
:: TO			: AGILITY
:: FILES		: argship.dat
:: LOGIC		: FTP custmstr.dat file from DataOut to AGILITY
:: FREQUENCY	: Monday to Friday 
:: LOGFILE   	: Batchname.log

@ECHO OFF

SET BATCHNAME=ftp_agility_branchorders
SET FILENAME=argship

:: Read from registry
for /F "tokens=3" %%A in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARGMaint\BatchCtm" /v "TL_Batch"') DO set WorkArea=%%A

for /F "tokens=3" %%B in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARG2000+\BatchCtm" /v "PDataIn"') DO set Agility_directory=%%B

SET LOGFILE=%WorkArea%\Logs\%BATCHNAME%.log
SET SOURCEFILE=%WorkArea%\DataOut\%FILENAME%.dat
SET DATASAVE=%WorkArea%\DataSave\%FILENAME%.dat

ECHO.>>%LOGFILE%
ECHO Copying file to the Agility location.. >>%LOGFILE%

xcopy %SOURCEFILE% %Agility_directory%

SET scriptstatus=%errorlevel%
	
IF %scriptstatus% == 0 (
	ECHO.>>%LOGFILE%
	ECHO File %FILENAME%.dat copied to Agility directory successfully >>%LOGFILE%
	
	::Version and move the files
	ECHO Calling VersionFile script for data files >>%LOGFILE%
	cscript z:\argmaint\batch\scripts\VersionFile.vbs //nologo AGILITY -M5 %SOURCEFILE% %DATASAVE%
		
) ELSE (
	ECHO.>>%LOGFILE%
	ECHO Error in copying the file to Agility, Error Code: %scriptstatus% >>%LOGFILE%		
	)

ECHO %scriptstatus%
ECHO.>>%LOGFILE%
ECHO ScriptStaus:%scriptstatus% >>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%
ECHO Completed %BATCHNAME%.bat>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%

ECHO Calling VersionFile script for Log files >>%LOGFILE%
cscript z:\argmaint\batch\scripts\VersionFile.vbs //nologo AGILITY -V5 %LOGFILE%

ECHO COMPLETED %BATCHNAME%.bat

:: Uncomment the following line when job scheduled in Control M
c:\ctmag\default\exe\_exit %scriptstatus%