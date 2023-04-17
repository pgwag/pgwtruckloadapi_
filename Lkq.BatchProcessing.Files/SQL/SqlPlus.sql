
/* Get Outputfile path and Filename */
Spool &1
/* Remove Column names */ 
SET heading OFF 
SET TERMOUT OFF 
/* Disable logging of Stored Proc from DB  */
SET FEEDBACK OFF 
/* Disable page breaks in the output file path */
SET PAGES 0

/* Added these for removing space between rows */ 
SET TRIMSPOOL ON
SET LINESIZE 32767
SET TRIMOUT ON

var rc refcursor;
/* Call Stored Proc */
exec &2 (:rc); 
print rc

spool off

EXIT SQL.SQLCODE

