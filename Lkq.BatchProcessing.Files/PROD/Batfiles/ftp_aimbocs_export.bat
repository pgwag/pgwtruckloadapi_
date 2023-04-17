:: Program to FTP from DataOut (DB server) folder to AIMBOCS
:: FROM			: TruckLoad
:: TO			: AIMBOCS
:: FILES		: ARGAIMOrderNo_OrderDatetime.dat
:: LOGIC		: FTP ARGAIMOrderNo_OrderDatetime.dat file from DataOut to AIMBOCS
:: FREQUENCY	: Order creation and Updation 
:: LOGFILE   	: Batchname.log

@ECHO OFF

SET BATCHNAME=ftp_aimbocs_export

:: Read from registry
for /F "tokens=3" %%A in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARGMaint\BatchCtm" /v "TL_Batch"') DO set WorkArea=%%A
for /F "tokens=3" %%B in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\AIM\BatchCtm" /v "PDataIn"') DO set AIM_directory=%%B
for /F "tokens=3" %%C in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARGMaint\BatchCtm" /v "TL_DB_Batch"') DO set DATAPATH=%%C

SET SOURCEFILE=%DATAPATH%\Dataout\ARGAIM*
SET LOGFILE=%WorkArea%\Logs\%BATCHNAME%.log
SET DATASAVE=%WorkArea%\DataSave\

ECHO.>>%LOGFILE%
ECHO Copying file to the AIMBOCS location.. >>%LOGFILE%

xcopy %SOURCEFILE% %AIM_directory%

SET scriptstatus=%errorlevel%
	
IF %scriptstatus% == 0 (
	ECHO.>>%LOGFILE%
	ECHO Files ARGAIM* copied to AIMBOCS directory successfully >>%LOGFILE%
	
	::Version and move the files
	move %SOURCEFILE% %DATASAVE%
	::ECHO Calling VersionFile script for data files >>%LOGFILE%
	::cscript z:\argmaint\batch\scripts\VersionFile.vbs //nologo AIMBOCS -M5 %SOURCEFILE% %DATASAVE%
		
) ELSE (
	ECHO.>>%LOGFILE%
	ECHO Error in copying the file to AIMBOCS, Error Code: %scriptstatus% >>%LOGFILE%		
	)

ECHO %scriptstatus%
ECHO.>>%LOGFILE%
ECHO ScriptStaus:%scriptstatus% >>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%
ECHO Completed %BATCHNAME%.bat>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%

ECHO Calling VersionFile script for Log files >>%LOGFILE%
cscript z:\argmaint\batch\scripts\VersionFile.vbs //nologo AIMBOCS -V5 %LOGFILE%

ECHO COMPLETED %BATCHNAME%.bat

:: Uncomment the following line when job scheduled in Control M
c:\ctmag\default\exe\_exit %scriptstatus%