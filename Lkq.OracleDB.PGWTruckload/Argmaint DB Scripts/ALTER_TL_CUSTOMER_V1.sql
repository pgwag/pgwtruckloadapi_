--Alter Customer table add new columns 

ALTER TABLE
    TL_CUSTOMER ADD(
        PHONE_NO  NUMBER(10,0), --Phone_no        
        CUSTOMER_TYPE VARCHAR2(10 Byte),
        ALLOW_BACK_ORDERS VARCHAR2(1 BYTE), --Allow Backorders
        MANDATORY_PO_NO VARCHAR2(30 BYTE), --Mandatory P.O No.
        STATEMENT_FLAG VARCHAR2(2 BYTE), --Statement Flag
        COD_COMMENT VARCHAR2(50 BYTE), --COD Comment
        SERVICE_CHARGE VARCHAR2(2 BYTE), --Service Charge
        ARCASH_SCREEN_OPT NUMBER(10,0),--ARCASH Screen Opt.
        OTHER_AR_NO NUMBER(10,0), --Other AR Number
        PRINT_PRICE_ACKNOWLEDGE NUMBER(10,0),--Print Price on Acknowledgement
        TAX_RATE_CD NUMBER(10,0), --Tax Rate Code
        STATE_FOR_TAX VARCHAR2(10 BYTE), --State for Tax
        TAX_EXEMPT_CD NUMBER(10,0), --Exempt Code
        COMMISSION NUMBER(3,0), --Commission
        TAX_EXEMPT_NO VARCHAR2(10 BYTE), --Tax Exempt No
        FREIGHT_ALLOWANCE NUMBER(3,0), --Freight Allowance
        ALT_STATE VARCHAR2(10 BYTE), --Alternate State
        DISCOUNT NUMBER(3,0), --Discount
        ALT_TAX_CD NUMBER(10,0), --Alt Tax Code
        ALT_EXEMPT_CD NUMBER(10,0),-- Alt Exempt
        TAX_FLAG NUMBER(10,0), --Tax Flag
        EXEMPT_RATE_CD VARCHAR2(30 BYTE), --Exempt Rate Code
        ALLOW_SUBSTITUTIONS VARCHAR2(1 BYTE), 
        NO_PAST_DUE_CHK VARCHAR2(30 BYTE), 
        SLC VARCHAR2(30 BYTE), 
        MANDATORY_NOTES VARCHAR2(200 BYTE), 
        COMPANY VARCHAR2(30 BYTE), --Company THE VALUE WILL BE ARG HARDCODED
        DIVISION NUMBER(10,0), --Division
        START_DT Date, --Start Date
        PALLET_ROUNDING VARCHAR2(2 BYTE),--Pallet Rounding
        MAX_PALLETS_QTY  NUMBER(10,0), --Maximum Pallets
        MAX_WEIGHT NUMBER(10,0),--Maximum Weight
        LEAD_TYPE VARCHAR2(30 BYTE) ,--Lead Time
        FULL_STEEL_RACK_IND  VARCHAR2(10 BYTE),-- Steel Full Repack
        REPACK_STEEL_RACK_IND  VARCHAR2(10 BYTE), 
        CONTACT  VARCHAR2(30 BYTE),
        INTL_PHONE  NUMBER(20,0),
        INTL_FAX   NUMBER(20,0),
        ARG_GEO_ZONE  VARCHAR2(30 BYTE),
        ARG_GEO_AREA  VARCHAR2(30 BYTE),
        INVOICING_FORMAT  VARCHAR2(30 BYTE),
        BRANCH_GEO_ZONE  VARCHAR2(30 BYTE),
        BRANCH_GEO_AREA  VARCHAR2(30 BYTE)
    );