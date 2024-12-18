namespace Lkq.Core.PGWTruckload.Common
{
    public class Constants
    {
        public const string STATUS_CODE_OK = "200";
        public const string STATUS_CODE_Accept = "202";
        public const string STATUS_CODE_NOCONTENT = "204";
        public const string STATUS_CODE_BADREQUEST = "400";
        public const string STATUS_CODE_UNAUTHORIZE = "401";
        public const string STATUS_CODE_FORBIDDEN = "403";
        public const string STATUS_CODE_NOTFOUND = "404";
        public const string STATUS_CODE_NOTALLOWED = "405";
        public const string MESSAGE_OK = "Success";
        public const string MESSAGE_NOCONTENT = "No Content Found";
        public const string MESSAGE_BADREQUEST = "Bad Request";
        public const string MESSAGE_FORBIDDEN = "Forbidden";
        public const string MESSAGE_NOTFOUND = "Not Found";
        public const string MESSAGE_NOTALLOWED = "Not Allowed";
        public const string SUCCESS = "Success";
        public const string FAILED = "Failed";
        public const string VALID_PARMS_CUSTOMERTYPE = "CUSTOMER TYPE";
        public const string VALID_PARMS_SALESRESPONSIBILITYCODE = "SALES RESPONSIBILITY CODE";
        public const string VALID_PARMS_SDISALESMANNO = "SDI SALESMAN NO";
        public const string VALID_PARMS_ORDER_LEAD_TIME = "ORDER ENTRY LEAD TIME";
        public const string VALID_PARMS_STATUS = "TRUCKLOAD_ORDER_STATUS";
        public const string VALID_PARMS_SHIPVIA = "TRUCKLOAD_SHIPVIA";
        public const string VALID_PARMS_ADDON = "TRUCKLOAD_ADDON";
        public const string VALID_PARMS_ORDER_TYPE = "TRUCKLOAD_ORDER_TYPE";
        public const string VALID_PARMS_COUNTRYCODE = "COUNTRY-CODE-NAME-TABLE";
        public const string VALID_PARMS_HARDWARE_PART_CODES = "HARDWARE PART CODES";
        public const string VALID_PARMS_BUILDLOAD_MODE = "TL_BUILDLOAD_MODE";
        public const string CUSTOMERTYPE_MASTER = "Master";
        public const string CUSTOMERTYPE_SHIPTO = "Ship To";
        public const string CUSTOMERTYPE_GENERAL = "General";
        public const string CUSTOMERTYPE_US = "US";
        public const string CUSTOMERTYPE_CANADA = "Canada";
        public const string ORDERSOURCECD_MANUSTD = "MANUSTD";
        public const string CUSTOMER_SIC_CANADA = "CANADA BRANCH";
        public const string CUSTOMERTYPE_PPG = "PPGC0688";
        public const string CUSTOMERTYPE_BRCH = "BRCH0688";
        public const int CUSTOMER_NOTE_TYPE_MAN = 5;
        public const int CUSTOMER_NOTE_TYPE_RBC = 4;
        public const string COMPANYCODE = "ARG";
        public const string ORDER_SOURCE_CD = "AGBULK";
        public const string REDIRECT_ORDER = "Redirect Order";
        public const string MISSING_TOPS_CODE = "Missing Tops Code";
        public const string COMMENT_ORDER = "Comment or Tag in the order";
        public const string MESSAGE_CREATEORDERLINE_DUPLICATERECORD = "Order Line already exists with the selected Part Number";
        public const string MESSAGE_CREATE_INTERCHANGE_ORDERLINE_DUPLICATERECORD = "The interchanged part already exists on the Order (interchange part-{0})";
        public const string MESSAGE_EDITORDER_INCORRECTCHANGEOFSTATUS = "Order cannot be moved from current status to the edited status.";
        public const string ORDERSTATUSNEW = "NEW";
        public const string ORDERSTATUSHOLD = "HOLD";
        public const string ORDERSTATUSRELEASED = "RELEASED";
        public const string ORDERSTATUSOPTIMIZED = "OPTIMIZED";
        public const string ORDERSTATUSTRANSMITTED = "TRANSMITTED";
        public const string ORDERSTATUSADDON = "ADD-ON";
        public const string ORDERSTATUSSHIPPED = "SHIPPED";
        public const string ORDERSTATUSINVOICED = "INVOICED";
        public const string ORDERSTATUSSCHEDULED = "SCHEDULED";
        public const string DUPLATE_CUSTOMER_PREFIX = "DUPL";
        public const string ORDER_TYPECD_EXP = "EXPORT";
        public const string OPERATION_TRANSMIT = "TRANSMIT";
        public const int SIC_CANADA_BRANCH = 2;
        public const int SIC_CANADA_FACTORY_BUYER = 3;
        public const int SIC_PPG_CANADA = 8;
        public const int SIC_EXPORT = 7;
        public const string VALID_PARMS_NAGS_PREFIX_DESCRIPTION = "NAGS PREFIX DESCRIPTION";
        public const string VALID_PARMS_NAGS_GLASS_COLORS = "NAGS GLASS COLORS";
        public const string VALID_PARMS_TL_INVOICE_FORMAT_CD = "TL_INVOICE_FORMAT_CD";
        public const string EDITOPTIMIZEORDER_NULLDATE = "PLEASE PROVIDE SCHEDULE AND DELIVERY DATES FOR ALL SELECTED ORDERS";
        public const string VALID_PARMS_CUST_ORDER_CMNT_NM = "TRUCKLOAD_CUST_ORDER_CMNT_TYPE_CD";
        public const string VALIDATECUSTOMERAVERSION = "AVERSION";
        public const string VALIDATECUSTOMERINTERCHANGE = "INTERCHANGE";
        public const string VALIDATERESTRICTEDCATEGORY = "RESTRICTED CATEGORY";
        public const string VALIDATEDELETEDPART = "DELETED PART";
        public const string VALIDATE_INTERCHANGE_DELETED_PART = "InterChange DELETED PART";
        public const string MESSAGE_CUSTOMERAVERSION = "Order Line cannot be created as the selected part is included in Customer Aversions";
        public const string MESSAGE_RESTRICTEDCATEGORY = "The Selected part is under restricted catagory";
        public const string MESSAGE_CUSTOMERINTERCHANGEINDYES = "Interchange of parts is allowed and included";
        public const string MESSAGE_CUSTOMERINTERCHANGEINDNO = "Interchange of parts is not allowed and hence not included";
        public const string MESSAGE_DELETEDPART = "The Selected part cannot be added as it is not in Active state";
        public const string INTERCHANGE_MESSAGE_DELETEDPART = "The interchange part cannot be added as it is not in Active state";
        public const string MESSAGE_USERROLEMAPPED = "User(s) is assigned to this role. Deletion Failed";
        public const string MESSAGE_USERTOKENNOTFOUND = "User Token Not found";
        public const string MESSAGE_USERNOTFOUND = "User Not Found";
        public const string MESSAGE_PART_NOTFOUND = "No parts found for the one of the selected orders";
        public const string MESSAGE_COMINESUCCESS_LOADFAILS = "Order was combined successfully , but load status fails";
        public const string MESSAGE_COMINEORDER_ADDPARTFAILS = "Order lines for combine order failed";
        public const string MESSAGE_NOPARTFOUND_MASTERORDER = "No part found for the master order";
        public const string MESSAGE_NOLOAD_FOUND = "Load no not available for the selected order";
        public const string MESSAGE_AIMBOCS_RUNNING = "AIMBOCS is running for the Order({0})";

        public const string ACTIVE_IND_Y = "Y";
        public const string ACTIVE_IND_N = "N";

        public const string MESSAGE_NO_COMBINE_ORDERS = " Can't be combined orders";
        public const string MESSAGE_ERROR = "Problem occured while building load for selected orders";
        public const string ROUTINGDESC_TRUCKLOAD = "TRUCKLOAD";
        public const string ROUTINGDESC_LTL = "LTL";
        public const string ROUTINGDESC_CUSTOMERPICKUP = "CUSTOMERPICKUP";
        public const string ROUTINGDESC_OCEANFREIGHT = "OCEANFREIGHT";
        public const string ROUTINGDESC_AIRFREIGHT = "AIRFREIGHT";

        public const string CREDIT_MEMO_REASONS = "CREDIT MEMO REASONS";

        //CSR Import
        public const string CSR_ORDER_SOURCE = "CSR";
        public const int LocNo = 329;
        public const string ALLOW_BACK_ORDER_YES = "Y";
        public const string ALLOW_BACK_ORDER_NO = "N";
        public const string FILE_SHOULD_NOT_EMPTY = "File should not be empty";
        public const string INVALID_CUST_NO = "Invalid customer number";
        public const string INACTIVE_CUSTOMER = "Inactive customer";
        public const string ORDER_SHOULD_NOT_ALLOW_MASTER_CUST = "Order not allowed for a Master Customer";
        public const string DEACTIVE = "D";
        public const string INVALID_QUANTITY = "Invalid quantity";
        public const string INACTIVE_PART = " This part is inactive";
        public const string INVALID_PART_NUMBER = " Invalid part number";
        public const string RESTRICT_PART = "RSTRCT";
        public const string CREDIT_MEMO_NO = "N";
        public const string CREDIT_MEMO_YES = "Y";
        public const string InterChange = "INTERCHANGE";
        public const string BREAK_ORDER_SEQUENCE = "BREAK ORDER SEQUENCE";
        public const string DISCONTINUED_PART = "DISCONTINUED PART";
        public const string STKOUT_CREDITMEMO = "Stock out report not generated as Order is a Credit Memo";
        public const string STKOUT_NORPTCUST = "Stock out report not generated as the Customer is not included in Valid_parms table";



        public const string EDITTRANSMITORDER_NULLINPUT = "PLEASE PROVIDE SCHEDULE DATE AND TIME FOR ALL SELECTED ORDERS";
        public const string AVERSION_ERROR_FLAGGED = "AVERSION PART";
        public const string INTERCHANGED_ERROR_FLAGGED = "ORDERED PART HAS BEEN INTERCHANGED";
        public const string BACKORDERED_ERROR_FLAGGED = "BACKORDERED";
        public const string RESTRICTED_ERROR_FLAGGED = "QUANTITY REDUCED - INVENTORY RESTRICTION";
        public const string REPORT_DOCUMENT_TITEL = "Stock out PDF Report";
        public const string NO_MAILID_FOUND = "Mail Id is not configured so stockout report can not be sent to CSR , please configure email id for CSR using Onbaord User Screen.";


        public const string VALID_PARMS_FULLPALLETS = "FULL PALLETS";
        public const string VALID_PARMS_SUNDRYPALLETS = "SUNDRY PALLETS";
        public const string VALID_PARMS_TEMPPALLETS = "TEMP PALLETS";
        public const string VALID_PARMS_LAMIPALLETS = "LAMI PALLETS";
        public const string VALID_PARMS_ENVELOPEPALLETS = "ENVELOPE PALLETS";
        public const string VALID_PARMS_CCARTONPALLETS = "C-CARTON PALLETS";
        public const string VALID_PARMS_AGBULK = "AGBULK";

        public const string NEW_ORDER = "New Order";
        public const char FULLPALLETS_INIT = 'F';
        public const char SUNDRYPALLETS_INIT = 'S';
        public const char TEMPPALLETS_INIT = 'T';
        public const char LAMIPALLETS_INIT = 'L';
        public const char ENVELOPEPALLETS_INIT = 'E';
        public const char CCARTONPALLETS_INIT = 'C';
        public const char AGBULK_INIT = 'W';

        public const string VALID_PARMS_TLCUSTOMERTYPE = "TL_CUSTOMER_TYPE";
        public const string VALID_PARMS_TLCONTAINERTYPE = "TL_CONTAINER_TYPE";
        public const string VALID_PARMS_TLFREIGHTPAYMENT = "TL_FREIGHT_PAYMENT";

        public const string ROLE_EXISTS = "Role has already been created";

        public const string MESSAGE_CUSTORDERCMNT_DUPLICATERECORD = "Order Comment already exists";
        public const string MESSAGE_UPDATEORDERLINE_NOORDERQTYININVT = "Requested Order Quantity not available";
        public const string MESSAGE_BUILD_LOAD_STATUS = "The Load cannot be edited as it is in Transmitted / Shipped / Add-on status.";
        public const string MESSAGE_FOR_EMPTY_TOPSCODE = "There is no TOPSCODE for the Redirect Name(Customer Name) entered.";
        public const string MESSAGE_NO_STOCK_AVAILABLE = "No stock available";
        public const string MESSAGE_NO_LOAD_AVAILABLE = "The Load doens't exist";
        public const string MESSAGE_INACTIVE_LOAD = "The Load is not active";
        public const int LOAD_MAX_PALLETS = 48;
        public const int LOAD_MAX_WEIGHT = 44000;
        public const string MESSAGE_NO_ORDER_LOAD = "The Load does not contain Orders";
        public const string NO_LOAD_SEQ = "Order numbers ({0}) doesn't have Load Sequence updated.";
        public const string INVT_INSERT_FAILED = "Inserting the Part in Inventory table failed";
        public const string DUPL_LOAD_SEQ = "Load numbers ({0}) have duplicate Load Sequence.";
        public const string CMNT_REQD_FOR_BATCH = "Comment required for Invoicing, can't be deleted or updated. ";
        public const string BRK_ORDER_PALLETS_MISS = "The Order cannot be broken as AIMBOCS has sent incomplete Pallet Information.";
        public const string ORADB_INVALID_CONNECTION = "Database connection not valid";
        public const string WMS_ADD_TRANSACTION_CD = "New";
        public const string WMS_UPDATE_TRANSACTION_CD = "Update";
        public const string WMS_DEL_TRANSACTION_CD = "Delete";
        public const string COMMON_YES = "Y";
        public const string COMMON_NO = "N";
        public const string VALID_PARM_PARM_CD = "PARM_CD";
        public const string VALID_PARM_PARM_NM = "PARM_NM";

        public const int DEFAULT_LOC_NO = 329;

    }
}
