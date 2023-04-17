:: Program to call tl_run_agility_brchreceipts.bat file for updatin Agility PO information


@ECHO OFF

:: Read from registry
for /F "tokens=3" %%A in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\ARGMaint\BatchCtm" /v "TL_Batch"') DO set WorkArea=%%A

call %WorkArea%\Batfiles\tl_run_agility_branchreceipts.bat arg_688_receipts.out