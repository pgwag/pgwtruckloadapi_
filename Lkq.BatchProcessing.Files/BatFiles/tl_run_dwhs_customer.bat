:: Program to Call (Stored Proc) for Creating files
:: FROM			: TruckLoad
:: TO			: WAREHOUSE
:: FILES		: customer.download.argaim.dat
:: LOGIC		: Send all Customer (Master, general, Ship to) informations from TruckLoad to WAREHOUSE
:: FREQUENCY	: Monday to Friday 
:: LOGFILE   	: Batchname.log

@ECHO OFF

SET BATCHNAME=tl_run_dwhs_customer
SET FILENAME=customer.download.argprism

:: Read from registry
::for /F "tokens=3" %A in ('reg query "PATH TO KEY" /v "KEYNAME"') DO (set UserID=%A)
::for /F "tokens=3" %A in ('reg query "PATH TO KEY" /v "KEYNAME"') DO (set Pwd=%A)

FOR /f "delims=" %%a IN (data.txt) DO SET %%a
SET UserID=%UserID%
SET Pwd=%Password%
SET Host=%Host%
SET Service=%Service%
SET Port=%Port%
SET WorkArea=%WorkArea%
SET DataPath=%DataPath%
::SET SQLPlusexe=%SQLPlusexe%

SET LOGFILE=%WorkArea%\Logs\%BATCHNAME%.log
SET TMPFILE=%WorkArea%\Bin\%FILENAME%_tmp.txt
SET OUTPUTFILE=%DataPath%\DataOut\%FILENAME%.dat
SET SQLPlusfile=%WorkArea%\SQL\SqlPlus.sql

ECHO *********************************************************************************************>%LOGFILE%
ECHO Starting %BATCHNAME%.bat script %DATE% %TIME%>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%
ECHO.>>%LOGFILE%

::Check if error files and tmp file existing and clear the contents
IF EXIST %TMPFILE% (
	BREAK>%TMPFILE% )

ECHO Connecting to Database..>>%LOGFILE%

::For Local development environment. For Prod, comment the folowing line
::%SQLPlusexe% %UserID%/%Pwd%@%Host%:%Port%/%Service% @%SQLPlusfile% %TMPFILE% 'P_TL_GET_CUST_DOWNLOAD_ARGMAINT'

:: For Prod, uncomment the following line
SQLPLUS %UserID%/%Pwd%@%Host%:%Port%/%Service% @%SQLPlusfile% %TMPFILE% 'P_TL_GET_CUST_DOWNLOAD_ARGMAINT'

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
ECHO ScriptStaus:%scriptstatus% >>%LOGFILE%
ECHO.>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%
ECHO Completed %BATCHNAME%.bat>>%LOGFILE%
ECHO *********************************************************************************************>>%LOGFILE%

ECHO COMPLETED %BATCHNAME%.bat

:: Uncomment the following line when job scheduled in Control M
c:\ctmag\default\exe\_exit %scriptstatus%