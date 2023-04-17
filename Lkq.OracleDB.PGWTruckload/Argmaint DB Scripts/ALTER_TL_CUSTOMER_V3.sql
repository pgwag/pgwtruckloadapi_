--Alter Customer table add new columns and modify the data type

ALTER TABLE
    TL_CUSTOMER ADD(
    INVOICE_BY_PO_IND VARCHAR2(1 BYTE),
    SHIPVIA VARCHAR2(20 BYTE));