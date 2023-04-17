#Truckload Batch Processing 

 The project handles the Batch processing of Truckload application. Truckload communicates with other external systems like WINS, SCM, Agility,
 Data Warehouse, AIMBOCS and PartsPlus via batch jobs and files.

 ## Description
 The batch jobs are of 2 types:
 1) Import jobs - Files received from external applications are processed by Truckload
 2) Export Jobs - Files sent from Truckload to other external applications

 The jobs are scheduled at Control-M and are run on demand or at scheduled times. 
 Jobs scheduled in Control-M are .bat files (Windows Batch Script)
 Jobs invoked from the Truckload Web App are handled by API. The API calls a stored procedure, that creates the file.

 ###Dependencies

 * FOLDER STRUCTURE
 
1. BatFiles - All.bat files in PROD\Batfiles in this project folder go into Batfiles folder of the APP Server.
2. SQL      - All .sql files in SQL folder in this project go into SQL folder of the APP Server.
3. Loader	- All .ctl files in Loader folder in this project go into Loader folder of the APP Server.
4. data.txt - This file is places in Batfiles folder of the APP server
5. Bin		- A folder named "Bin" is created under Truckload\Batch\
6. DataOut	-
7. DataIn	-
8. Bad		-
9. DataSave	-
10.Logs		-


* Registry Keys

1.Keys are to be created in registry in the server in which the Batfiles are run.

* Database Dependencies

* 

