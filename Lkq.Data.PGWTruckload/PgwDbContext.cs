using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Models.PGWTruckload;

using Microsoft.EntityFrameworkCore;

namespace Lkq.Data.PGWTruckload
{
    public partial class PgwDbContext : AuditContext
    {
        public PgwDbContext()
        {
        }

        public PgwDbContext(DbContextOptions<PgwDbContext> options, ICacheService cacheService, IUserService userService)
            : base(options, cacheService, userService)
        {
        }

        public virtual DbSet<TlCustOrder> TlCustOrders { get; set; }

        //public virtual DbSet<TlCustOrderPart> TlCustOrdersPart { get; set; }
        public virtual DbSet<TlCustOrderExport> TlCustOrderExports { get; set; }
        public virtual DbSet<TlCustOrderExportHist> TlCustOrderExportHist { get; set; }

        public virtual DbSet<TlCustOrderProfile> TlCustOrderProfiles { get; set; }
        public virtual DbSet<TlCustOrderProfileHist> TlCustOrderProfileHist { get; set; }
        public virtual DbSet<TlCustomer> TlCustomers { get; set; }
        public virtual DbSet<TlCustomerShipto> TlCustomerShiptos { get; set; }
        public virtual DbSet<TlCustomerExport> TlCustomerExports { get; set; }
        public virtual DbSet<TlCustOrderHist> TLCustOrderHist { get; set; }
        public virtual DbSet<ValidParm> ValidParms { get; set; }
        public virtual DbSet<ValidParmsDesc> ValidParmsDescs { get; set; }
        public virtual DbSet<ValidParmsStage> ValidParmsStages { get; set; }
        public virtual DbSet<TlCustOrderCmnt> TlCustOrderCmnts { get; set; }
        public virtual DbSet<TlSpaPrice> TlSpaPrice { get; set; }
        public virtual DbSet<TlAcre> TlAcres { get; set; }
        public virtual DbSet<TlLoadOrder> TlLoadOrders { get; set; }
        public virtual DbSet<TlCustOrderPart> TlCustOrderParts { get; set; }
        public virtual DbSet<TlCustOrderPartHist> TlCustOrderPartHists { get; set; }
        public virtual DbSet<TlCustOrderCmntHist> TlCustOrderCmntHists { get; set; }
        public virtual DbSet<OrderHeaderHistory> OrderHeaderHistories { get; set; }
        public virtual DbSet<TlCustomerRedirect> TlCustomerRedirects { get; set; }
        public virtual DbSet<TlVendor> TlVendors { get; set; }
        public virtual DbSet<TlCustomerNotes> TlCustomerNotes { get; set; }
        public virtual DbSet<TlCustomerNoteType> TlCustomerNoteTypes { get; set; }
        public virtual DbSet<TlCustomerNoteXref> TlCustomerNoteXrefs { get; set; }
        public virtual DbSet<TlCustomerAversion> TlCustAversions { get; set; }
        public virtual DbSet<TlCustomerAversionXref> TlCustAversionsXref { get; set; }
        public virtual DbSet<TlSundryPart> TlSundryParts { get; set; }
        public virtual DbSet<TlGlassPart> TlGlassParts { get; set; }
        public virtual DbSet<TlVendorPart> TlVendorParts { get; set; }
        public virtual DbSet<OrderHeader> OrderHeaders { get; set; }
        public virtual DbSet<TlCountry> TlCountries { get; set; }
        public virtual DbSet<TlState> TlStates { get; set; }
        public virtual DbSet<ArgPartMaster> ArgPartMasters { get; set; }
        public virtual DbSet<Zipcode> Zipcodes { get; set; }

        public virtual DbSet<TlPriceType> TlPriceTypes { get; set; }

        public virtual DbSet<TlAuditLogs> TlAuditLogs { get; set; }
        public virtual DbSet<TlRoles> TlRoles { get; set; }
        public virtual DbSet<TlUsers> TlUsers { get; set; }
        public virtual DbSet<TLMappingTableObject> TLMappingTableObject { get; set; }
        public virtual DbSet<TlPermission> TlPermission { get; set; }
        public virtual DbSet<TlPrice> TlPrice { get; set; }
        public virtual DbSet<TlRestrictCatgry> TlRestrictCatgry { get; set; }
        public virtual DbSet<CustOpenToBuyView> CustOpenToBuyView { get; set; }
        public virtual DbSet<NoCombineOrderShipto> NoCombineOrderShipto { get; set; }
        public virtual DbSet<TlPartInventory> TlPartInventory { get; set; }
        public virtual DbSet<TLInvt> TlInvt { get; set; }
        public virtual DbSet<TlLoadOrderHist> TlLoadOrderHists { get; set; }
        public virtual DbSet<TlLoadHist> TlLoadHists { get; set; }
        public virtual DbSet<TlBreakOrderSequence> TlBreakOrderSequences { get; set; }
        public virtual DbSet<TlCustOrderPartCancel> TlCustOrderPartCancels { get; set; }
        public virtual DbSet<TlCustOrderCancel> TlCustOrderCancels { get; set; }
        public virtual DbSet<TlCustOrderCmntCancel> TlCustOrderCmntCancels { get; set; }
        public virtual DbSet<TlInterchg> TlInterchgs { get; set; }
        public virtual DbSet<VwTlDotCode> VwTlDotCodes { get; set; }
        public virtual DbSet<VwTlActiveBranches> VwTlActiveBranches { get; set; }
        public virtual DbSet<VwTlAreaRegion> VwTlAreaRegion { get; set; }
        public virtual DbSet<VwTlArea> VwTlArea { get; set; }
        public virtual DbSet<VwTlCustomerAbvName> VwTlCustomerAbvName { get; set; }
        public virtual DbSet<TlPackersProdsetting> TlPackersProdsettings { get; set; }
        public virtual DbSet<TlCustOrderPallet> TlCustOrderPallets { get; set; }
        public virtual DbSet<TlPackersProjection> TlPackersProjections { get; set; }

        public virtual DbSet<VwTlPartVendorDot> VwTlPartVendorDot { get; set; }
        public virtual DbSet<VwEffTlVendorPart> VwEffTlVendorPart { get; set; }

        public virtual DbSet<TlPartInventorySummary> TlPartInventorySummarys { get; set; }
        public virtual DbSet<ValidUser> ValidUsers { get; set; }
        public virtual DbSet<CustStockoutView> CustStockoutView { get; set; }
        public virtual DbSet<VwPartInventory> VwPartInventory { get; set; }
        public virtual DbSet<VwCreditMemoParts> VwCreditMemoParts { get; set; }
        public virtual DbSet<TlBuildLoadTemp> TlBuildLoadTemp { get; set; }
        public virtual DbSet<VwOemPartInventory> VwOemPartInventory { get; set; }
        public virtual DbSet<VwOemParts> VwOemParts { get; set; }
        public virtual DbSet<TlHeavytruckPartXref> TlHeavytruckPartXref { get; set; }
        public virtual DbSet<TlCustomerComments> TlCustomerComments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("ARGMAINT")
                .HasAnnotation("Relational:Collation", "USING_NLS_COMP");

            // PartUIDNo is exposed as a string but stored as an Oracle NUMBER.
            modelBuilder.Entity<VwEffTlVendorPart>()
                .Property(e => e.PartUIDNo)
                .HasConversion<decimal>();

            modelBuilder.Entity<VwEffTlVendorPart>()
                .Property(e => e.SourceProrityCd)
                .HasConversion<decimal>();

            modelBuilder.Entity<ValidUser>(entity =>
            {
                entity.HasKey(e => e.UserIdNo);

                entity.ToTable("VALIDUSER", "ARG2000");

                entity.Property(e => e.UserIdNo)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.EmailADDR)
                   .HasMaxLength(50)
                   .IsUnicode(false)
                   .HasColumnName("EMAIL_ADDR");
                entity.Property(e => e.FirstName)
                   .HasMaxLength(20)
                   .IsUnicode(false)
                   .HasColumnName("USER_FIRST_NM");
                entity.Property(e => e.LastName)
                   .HasMaxLength(20)
                   .IsUnicode(false)
                   .HasColumnName("USER_LAST_NM");
            });

            modelBuilder.Entity<TlSpaPrice>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_EFF_TL_SPA_PRICE");

                entity.Property(e => e.Price_No)
                 .HasPrecision(10)
                 .HasColumnName("PRICE_NO");

                entity.Property(e => e.PriceTypeCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PRICE_TYPE_CD");

                entity.Property(e => e.RegObsInd)
                   .HasMaxLength(1)
                   .IsUnicode(false)
                   .HasColumnName("REJ_OBS_IND");

                entity.Property(e => e.PartUidNo)
                  .HasPrecision(7)
                  .HasColumnName("PART_UID_NO");

                entity.Property(e => e.VolBreakQty)
                    .HasPrecision(5)
                    .HasColumnName("VOL_BREAK_QTY");

                entity.Property(e => e.EffDt)
                    .HasColumnType("DATE")
                    .HasColumnName("EFF_DT");

                entity.Property(e => e.ExpDt)
                   .HasColumnType("DATE")
                   .HasColumnName("EXP_DT");
            });
            modelBuilder.Entity<TlVendor>(entity =>
        {
            entity.HasKey(e => e.VendorCd);

            entity.ToTable("TL_VENDOR");

            entity.Property(e => e.VendorCd)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("VENDOR_CD");

            entity.Property(e => e.ActiveInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("ACTIVE_IND");

            entity.Property(e => e.Addr1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ADDR_1");

            entity.Property(e => e.Addr2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ADDR_2");

            entity.Property(e => e.CaVendorDirectInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("CA_VENDOR_DIRECT_IND");

            entity.Property(e => e.CashDiscInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("CASH_DISC_IND");

            entity.Property(e => e.ChainDiscInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("CHAIN_DISC_IND");

            entity.Property(e => e.CityNm)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CITY_NM");

            entity.Property(e => e.CmntCd)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("CMNT_CD")
                .HasDefaultValueSql("'CR'");

            entity.Property(e => e.DirectShipInforBpNo)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("DIRECT_SHIP_INFOR_BP_NO");

            entity.Property(e => e.DirectShipOracleVendorCd)
                .HasPrecision(8)
                .HasColumnName("DIRECT_SHIP_ORACLE_VENDOR_CD");

            entity.Property(e => e.EncapInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("ENCAP_IND");

            entity.Property(e => e.FaxPhoneNo)
                .HasPrecision(10)
                .HasColumnName("FAX_PHONE_NO");

            entity.Property(e => e.InactiveDt)
                .HasColumnType("DATE")
                .HasColumnName("INACTIVE_DT");

            entity.Property(e => e.InforAddrNo)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("INFOR_ADDR_NO");

            entity.Property(e => e.InforBpNo)
                .HasMaxLength(9)
                .IsUnicode(false)
                .ValueGeneratedOnAdd()
                .HasColumnName("INFOR_BP_NO");

            entity.Property(e => e.InsertDt)
                .HasColumnType("DATE")
                .HasColumnName("INSERT_DT");

            entity.Property(e => e.LamRejAllowInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("LAM_REJ_ALLOW_IND");

            entity.Property(e => e.LastGeneratedPoDt)
                .HasColumnType("DATE")
                .HasColumnName("LAST_GENERATED_PO_DT");

            entity.Property(e => e.LastGeneratedPoNo)
                .HasPrecision(3)
                .HasColumnName("LAST_GENERATED_PO_NO");

            entity.Property(e => e.LastManualPoDt)
                .HasColumnType("DATE")
                .HasColumnName("LAST_MANUAL_PO_DT");

            entity.Property(e => e.LastManualPoNo)
                .HasPrecision(3)
                .HasColumnName("LAST_MANUAL_PO_NO");

            entity.Property(e => e.MasterVendorCd)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("MASTER_VENDOR_CD");

            entity.Property(e => e.OldInforBpNo)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("OLD_INFOR_BP_NO");

            entity.Property(e => e.OracleVendorCd)
                .HasPrecision(8)
                .ValueGeneratedOnAdd()
                .HasColumnName("ORACLE_VENDOR_CD");

            entity.Property(e => e.OrdTypeCd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("ORD_TYPE_CD");

            entity.Property(e => e.PhoneNo)
                .HasPrecision(10)
                .HasColumnName("PHONE_NO");

            entity.Property(e => e.PoPrefixCd)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("PO_PREFIX_CD");

            entity.Property(e => e.ProvinceCd)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("PROVINCE_CD");

            entity.Property(e => e.PurchasePriceMarkupPct)
                .HasColumnType("NUMBER(5,4)")
                .HasColumnName("PURCHASE_PRICE_MARKUP_PCT");

            entity.Property(e => e.SalesRepCellPhoneNo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SALES_REP_CELL_PHONE_NO");

            entity.Property(e => e.SalesRepNm)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SALES_REP_NM");

            entity.Property(e => e.SalesRepPhoneNo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SALES_REP_PHONE_NO");

            entity.Property(e => e.SdiXrefNo)
                .HasPrecision(5)
                .HasColumnName("SDI_XREF_NO");

            entity.Property(e => e.StateCd)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("STATE_CD");

            entity.Property(e => e.SupplierSiteId)
                .HasPrecision(8)
                .HasColumnName("SUPPLIER_SITE_ID");

            entity.Property(e => e.SupplyGlassInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SUPPLY_GLASS_IND");

            entity.Property(e => e.SupplyOemInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SUPPLY_OEM_IND");

            entity.Property(e => e.SupplySundryInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SUPPLY_SUNDRY_IND");

            entity.Property(e => e.TempObsAllowInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("TEMP_OBS_ALLOW_IND");

            entity.Property(e => e.UpdateDt)
                .HasColumnType("DATE")
                .HasColumnName("UPDATE_DT");

            entity.Property(e => e.UpdateUserIdNo)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("UPDATE_USER_ID_NO");

            entity.Property(e => e.UserIdNo)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("USER_ID_NO");

            entity.Property(e => e.VendCurrencyCd)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("VEND_CURRENCY_CD")
                .HasDefaultValueSql("'D'");

            entity.Property(e => e.VendDiscPctInd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("VEND_DISC_PCT_IND");

            entity.Property(e => e.VendorCntryCd)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("VENDOR_CNTRY_CD");

            entity.Property(e => e.VendorNm)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("VENDOR_NM");

            entity.Property(e => e.VendorTypeCd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("VENDOR_TYPE_CD");

            entity.Property(e => e.ZipCd)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("ZIP_CD");
        });

            modelBuilder.Entity<TlCustOrder>(entity =>
            {
                entity.HasKey(e => e.OrderNo);

                entity.ToTable("TL_CUST_ORDER");

                entity.HasIndex(e => e.ShipDt, "IDX1_TL_CUST_ORDER");

                entity.HasIndex(e => e.ProgramOrderId, "IDX2_TL_CUST_ORDER");

                entity.HasIndex(e => e.CustNo, "IDX3_TL_CUST_ORDER");

                entity.Property(e => e.OrderNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");

                entity.Property(e => e.AcctDt)
                    .HasPrecision(6)
                    .HasColumnName("ACCT_DT");

                entity.Property(e => e.AddOn1Amt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("ADD_ON_1_AMT");

                entity.Property(e => e.AddOn1Cd)
                    .HasPrecision(2)
                    .HasColumnName("ADD_ON_1_CD");

                entity.Property(e => e.AddOn2Amt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("ADD_ON_2_AMT");

                entity.Property(e => e.AddOn2Cd)
                    .HasPrecision(2)
                    .HasColumnName("ADD_ON_2_CD");

                entity.Property(e => e.AddOn3Amt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("ADD_ON_3_AMT");

                entity.Property(e => e.AddOn3Cd)
                    .HasPrecision(2)
                    .HasColumnName("ADD_ON_3_CD");

                entity.Property(e => e.AgilityPoNo)
                    .HasPrecision(6)
                    .HasColumnName("AGILITY_PO_NO");

                entity.Property(e => e.AllowBackOrders)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ALLOW_BACK_ORDERS");

                entity.Property(e => e.AimbocsProcessing)
                   .HasMaxLength(1)
                   .IsUnicode(false)
                   .HasColumnName("AIMBOCS_PROCESSING");
                entity.Property(e => e.AimIncompleteFlag)
                  .HasMaxLength(1)
                  .IsUnicode(false)
                  .HasColumnName("AIM_INCOMPLETE_FLAG");

                entity.Property(e => e.ArCustNo)
                    .HasPrecision(10)
                    .HasColumnName("AR_CUST_NO");

                entity.Property(e => e.ArNo)
                    .HasPrecision(8)
                    .HasColumnName("AR_NO");

                entity.Property(e => e.BatchProcessInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("BATCH_PROCESS_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.BillOfLadingNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("BILL_OF_LADING_NO");

                entity.Property(e => e.BillToNo)
                    .HasPrecision(10)
                    .HasColumnName("BILL_TO_NO");

                entity.Property(e => e.CancelDt)
                    .HasColumnType("DATE")
                    .HasColumnName("CANCEL_DT");

                entity.Property(e => e.Discount)
                    .HasColumnType("NUMBER(5,2)")
                    .HasColumnName("DISCOUNT");

                entity.Property(e => e.ContainerChgAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("CONTAINER_CHG_AMT");

                entity.Property(e => e.ContainerGstAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("CONTAINER_GST_AMT");

                entity.Property(e => e.ContainerTaxAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("CONTAINER_TAX_AMT");

                entity.Property(e => e.ContainerText1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TEXT_1");

                entity.Property(e => e.ContainerText2)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TEXT_2");

                entity.Property(e => e.ContainerText3)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TEXT_3");

                entity.Property(e => e.ContainerText4)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TEXT_4");

                entity.Property(e => e.ContainerText5)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TEXT_5");

                entity.Property(e => e.ContainerTypeCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE_CD");

                entity.Property(e => e.CreditMemoCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CREDIT_MEMO_CD");

                entity.Property(e => e.CreditMemoReasonCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CREDIT_MEMO_REASON_CD");

                entity.Property(e => e.CurrencyCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CURRENCY_CD")
                    .HasDefaultValueSql("'US'");

                entity.Property(e => e.CustDestCd)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("CUST_DEST_CD");

                entity.Property(e => e.CustNo)
                    .HasPrecision(10)
                    .HasColumnName("CUST_NO");

                entity.Property(e => e.CustPoNo)
                    .HasMaxLength(18)
                    .IsUnicode(false)
                    .HasColumnName("CUST_PO_NO");

                entity.Property(e => e.DelSurchGstAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("DEL_SURCH_GST_AMT");

                entity.Property(e => e.DelSurchTaxAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("DEL_SURCH_TAX_AMT");

                entity.Property(e => e.DeliveryDt)
                    .HasColumnType("DATE")
                    .HasColumnName("DELIVERY_DT");

                entity.Property(e => e.DestCd)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("DEST_CD");

                entity.Property(e => e.DirectShipCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("DIRECT_SHIP_CD");

                entity.Property(e => e.EstimateInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ESTIMATE_IND");

                entity.Property(e => e.EstimatedPackers)
                   .HasColumnType("NUMBER(5,1)")
                    .HasColumnName("ESTIMATED_PACKERS");

                entity.Property(e => e.ExchangeRt)
                    .HasColumnType("NUMBER(6,4)")
                    .HasColumnName("EXCHANGE_RT");

                entity.Property(e => e.ExportIntNo)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("EXPORT_INT_NO");

                entity.Property(e => e.ExpressInvoiceInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("EXPRESS_INVOICE_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.FinalIncoTermsCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("FINAL_INCO_TERMS_CD");

                entity.Property(e => e.FinalIncoTermsDesc)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("FINAL_INCO_TERMS_DESC");

                entity.Property(e => e.FreightAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("FREIGHT_AMT");

                entity.Property(e => e.FreightSurchargeAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("FREIGHT_SURCHARGE_AMT");

                entity.Property(e => e.FreightTypeCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("FREIGHT_TYPE_CD");

                entity.Property(e => e.FullSteelRackInd)
                   .HasMaxLength(10)
                   .IsUnicode(false)
                   .HasColumnName("FULL_STEEL_RACK_IND");

                entity.Property(e => e.GstTaxAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("GST_TAX_AMT");

                entity.Property(e => e.GstTaxPct)
                    .HasColumnType("NUMBER(6,3)")
                    .HasColumnName("GST_TAX_PCT");

                entity.Property(e => e.HoldCd)
                     .HasColumnType("NUMBER(1,0)")
                    .HasColumnName("HOLD_CD");

                entity.Property(e => e.InlandFreightAmt)
                    .HasColumnType("NUMBER(10,2)")
                    .HasColumnName("INLAND_FREIGHT_AMT");

                entity.Property(e => e.InsertDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT")
                    .HasDefaultValueSql("sysdate");

                entity.Property(e => e.InterIncoTermsCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("INTER_INCO_TERMS_CD");

                entity.Property(e => e.InterIncoTermsDesc)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("INTER_INCO_TERMS_DESC");

                entity.Property(e => e.InvoiceDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INVOICE_DT");

                entity.Property(e => e.InvoiceHoldInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("INVOICE_HOLD_IND");

                entity.Property(e => e.InvoiceNo)
                    .HasPrecision(11)
                    .HasColumnName("INVOICE_NO");

                entity.Property(e => e.InvoicePdfCreateDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INVOICE_PDF_CREATE_DT");

                entity.Property(e => e.InvoicePdfFileNm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("INVOICE_PDF_FILE_NM");

                entity.Property(e => e.InvoicePdfProcDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INVOICE_PDF_PROC_DT");

                entity.Property(e => e.InvoicePrintDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INVOICE_PRINT_DT");

                entity.Property(e => e.InvoicedInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("INVOICED_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.LastLoadDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_LOAD_DT");

                entity.Property(e => e.LastPricedDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_PRICED_DT");

                entity.Property(e => e.LastPrintDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_PRINT_DT");

                entity.Property(e => e.LastPrintErrorInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("LAST_PRINT_ERROR_IND");

                entity.Property(e => e.LastPrintErrorText)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("LAST_PRINT_ERROR_TEXT");

                entity.Property(e => e.LeadTimeDays)
                    .HasPrecision(2)
                    .HasColumnName("LEAD_TIME_DAYS");

                entity.Property(e => e.LoadNo)
                    .HasPrecision(6)
                    .HasColumnName("LOAD_NO");

                entity.Property(e => e.LoadSequence)
                    .HasPrecision(10)
                    .HasColumnName("LOAD_SEQUENCE");

                entity.Property(e => e.LocNo)
                    .HasPrecision(4)
                    .HasColumnName("LOC_NO");

                entity.Property(e => e.LockOrderCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("LOCK_ORDER_CD");

                entity.Property(e => e.MiscChgAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("MISC_CHG_AMT");

                entity.Property(e => e.OldBillToNo)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("OLD_BILL_TO_NO");

                entity.Property(e => e.OldCustNo)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("OLD_CUST_NO");

                entity.Property(e => e.OldShipToNo)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("OLD_SHIP_TO_NO");

                entity.Property(e => e.OrderDt)
                    .HasColumnType("DATE")
                    .HasColumnName("ORDER_DT");

                entity.Property(e => e.OrderPalletQty)
                    .HasPrecision(4)
                    .HasColumnName("ORDER_PALLET_QTY");

                entity.Property(e => e.OrderPrimeNo)
                    .HasPrecision(10)
                    .HasColumnName("ORDER_PRIME_NO");

                entity.Property(e => e.OrderSourceCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_SOURCE_CD");

                entity.Property(e => e.OrderStatusCd)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_STATUS_CD");

                entity.Property(e => e.OrderSubNo)
                    .HasPrecision(2)
                    .HasColumnName("ORDER_SUB_NO")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.OrderTakenByNm)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_TAKEN_BY_NM");

                entity.Property(e => e.OrderTypeCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_TYPE_CD");

                entity.Property(e => e.UserId)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_USER_ID_NO");

                entity.Property(e => e.OrderWgt)
                    .HasPrecision(10)
                    .HasColumnName("ORDER_WGT");

                entity.Property(e => e.OrigCreditMemoCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ORIG_CREDIT_MEMO_CD");

                entity.Property(e => e.OrigOrderNo)
                    .HasPrecision(10)
                    .HasColumnName("ORIG_ORDER_NO");

                entity.Property(e => e.PadId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("PAD_ID");

                entity.Property(e => e.PhoneNo)
                   .HasPrecision(10)
                   .HasColumnName("PHONE_NO");

                entity.Property(e => e.PaymtTermsCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("PAYMT_TERMS_CD");

                entity.Property(e => e.PaymtTermsDesc)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("PAYMT_TERMS_DESC");

                entity.Property(e => e.PaymtTermsPct)
                    .HasColumnType("NUMBER(4,2)")
                    .HasColumnName("PAYMT_TERMS_PCT");

                entity.Property(e => e.PreInvoiceNo)
                    .HasPrecision(11)
                    .HasColumnName("PRE_INVOICE_NO");

                entity.Property(e => e.PriceTypeCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PRICE_TYPE_CD");

                entity.Property(e => e.PricedInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PRICED_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.ProgramId)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("PROGRAM_ID");

                entity.Property(e => e.ProgramOrderId)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("PROGRAM_ORDER_ID");

                entity.Property(e => e.PstOnGstInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PST_ON_GST_IND");

                entity.Property(e => e.PhoneNo)
                   .HasPrecision(10)
                   .HasColumnName("PHONE_NO");

                entity.Property(e => e.ReceivedDt)
                    .HasColumnType("DATE")
                    .HasColumnName("RECEIVED_DT");

                entity.Property(e => e.RemitToAddr1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_ADDR_1");

                entity.Property(e => e.RemitToAddr2)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_ADDR_2");

                entity.Property(e => e.RemitToCityNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_CITY_NM");

                entity.Property(e => e.RemitToCountryCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_COUNTRY_CD");

                entity.Property(e => e.RemitToNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_NM");

                entity.Property(e => e.RemitToStateCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_STATE_CD");

                entity.Property(e => e.RemitToZipCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_ZIP_CD");

                entity.Property(e => e.RepackGstAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("REPACK_GST_AMT");

                entity.Property(e => e.RepackHandlingFeeAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("REPACK_HANDLING_FEE_AMT");

                entity.Property(e => e.RepackTaxAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("REPACK_TAX_AMT");

                entity.Property(e => e.RequestNo)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("REQUEST_NO");

                entity.Property(e => e.RequestedDt)
                    .HasColumnType("DATE")
                    .HasColumnName("REQUESTED_DT");

                entity.Property(e => e.RetPalletCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("RET_PALLET_CD");

                entity.Property(e => e.RevealPdfCreateDt)
                    .HasColumnType("DATE")
                    .HasColumnName("REVEAL_PDF_CREATE_DT");

                entity.Property(e => e.RevealPdfFileNm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("REVEAL_PDF_FILE_NM");

                entity.Property(e => e.RoutingDesc)
                    .HasMaxLength(32)
                    .IsUnicode(false)
                    .HasColumnName("ROUTING_DESC");

                entity.Property(e => e.SalesTaxAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("SALES_TAX_AMT");

                entity.Property(e => e.SalesTaxPct)
                    .HasColumnType("NUMBER(6,3)")
                    .HasColumnName("SALES_TAX_PCT");

                entity.Property(e => e.SalesPersonCd)
                    .HasPrecision(1)
                    .HasColumnName("SALES_PERSON_CD");

                entity.Property(e => e.ScheduleDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SCHEDULE_DT");

                entity.Property(e => e.ScheduleTime)
                    .HasColumnType("DATE")
                    .HasColumnName("SCHEDULE_TIME");

                entity.Property(e => e.ShipAcctDt)
                    .HasPrecision(6)
                    .HasColumnName("SHIP_ACCT_DT");

                entity.Property(e => e.ShipDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SHIP_DT");

                entity.Property(e => e.ShipProcDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SHIP_PROC_DT");

                entity.Property(e => e.ShipToAddr1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_ADDR_1");

                entity.Property(e => e.ShipToAddr2)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_ADDR_2");

                entity.Property(e => e.ShipToAddr3)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_ADDR_3");

                entity.Property(e => e.ShipToCityNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_CITY_NM");

                entity.Property(e => e.ShipToCountryCd)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_COUNTRY_CD");

                entity.Property(e => e.ShipToCustNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_CUST_NM");

                entity.Property(e => e.ShipToNo)
                    .HasPrecision(10)
                    .HasColumnName("SHIP_TO_NO");

                entity.Property(e => e.ShipToProvinceCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_PROVINCE_CD");

                entity.Property(e => e.ShipToStateCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_STATE_CD");

                entity.Property(e => e.ShipToZipCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_ZIP_CD");

                entity.Property(e => e.SoldToAddr1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_ADDR_1");

                entity.Property(e => e.SoldToAddr2)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_ADDR_2");

                entity.Property(e => e.SoldToAddr3)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_ADDR_3");

                entity.Property(e => e.SoldToCityNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_CITY_NM");

                entity.Property(e => e.SoldToCountryCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_COUNTRY_CD");

                entity.Property(e => e.SoldToCustNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_CUST_NM");

                entity.Property(e => e.SoldToProvinceCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_PROVINCE_CD");

                entity.Property(e => e.SoldToStateCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_STATE_CD");

                entity.Property(e => e.SoldToZipCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_ZIP_CD");

                entity.Property(e => e.SpclPriceInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SPCL_PRICE_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.SysProcDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SYS_PROC_DT");

                entity.Property(e => e.TaxCd)
                  .HasPrecision(10)
                  .HasColumnName("TAX_CD");

                entity.Property(e => e.EstimatedPackers)
                  .HasColumnType("NUMBER(5,1)")
                 .HasColumnName("ESTIMATED_PACKERS");

                entity.Property(e => e.TariffChgAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("TARIFF_CHG_AMT");

                entity.Property(e => e.TermsDiscPct)
                    .HasColumnType("NUMBER(5,4)")
                    .HasColumnName("TERMS_DISC_PCT");


                entity.Property(e => e.TransChgAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("TRANS_CHG_AMT");

                entity.Property(e => e.TransChgUnitAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("TRANS_CHG_UNIT_AMT");

                entity.Property(e => e.UsePriceDt)
                    .HasColumnType("DATE")
                    .HasColumnName("USE_PRICE_DT");

                entity.Property(e => e.WinsOrderPalletQty)
                    .HasPrecision(5)
                    .HasColumnName("WINS_ORDER_PALLET_QTY");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.CarrierServiceLevel)
                     .HasMaxLength(50)
                     .IsUnicode(false)
                     .HasColumnName("CARRIER_SERVICE_LEVEL");

                entity.Property(e => e.ProNumber)
                     .HasMaxLength(20)
                     .IsUnicode(false)
                     .HasColumnName("PRO_NUMBER");

                entity.Property(e => e.CarrierCode)
                   .HasMaxLength(30)
                   .IsUnicode(false)
                   .HasColumnName("CARRIER_CODE");

                entity.Property(e => e.CarrierScac)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CARRIER_SCAC");

                entity.Property(e => e.SealNumber)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER");

                entity.Property(e => e.OrderPriorityInd)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_PRIORITY_IND");

                entity.Property(e => e.ExactQtyInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("EXACT_QTY_IND");

                entity.Property(e => e.WmsOrderStatusCd)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("WMS_ORDER_STATUS_CD");

                entity.Property(e => e.EosSourceFileName)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("EOS_SOURCE_FILE_NAME");

                entity.Property(e => e.OrderInformation)
                   .HasMaxLength(500)
                   .IsUnicode(false)
                   .HasColumnName("ORDER_INFORMATION");

                entity.Property(e => e.InvoicePdfTemplateCd)
                  .HasMaxLength(1)
                  .IsUnicode(false)
                  .HasColumnName("INVOICE_PDF_TEMPLATE_CD");


                entity.HasOne(d => d.CustNoNavigation)
                    .WithMany(p => p.TlCustOrders)
                    .HasForeignKey(d => d.CustNo)
                    .HasConstraintName("FK_TL_CUST_ORDER");
            });

            modelBuilder.Entity<TlCustOrderCancel>(entity =>
            {
                entity.HasKey(e => e.OrderNo);

                entity.ToTable("TL_CUST_ORDER_CANCEL");

                entity.HasIndex(e => e.OrderNo, "IDX1_TL_CUST_ORDER_CANCEL");

                entity.Property(e => e.AcctDt)
                    .HasPrecision(6)
                    .HasColumnName("ACCT_DT");

                entity.Property(e => e.AddOn1Amt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("ADD_ON_1_AMT");

                entity.Property(e => e.AddOn1Cd)
                    .HasPrecision(2)
                    .HasColumnName("ADD_ON_1_CD");

                entity.Property(e => e.AddOn2Amt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("ADD_ON_2_AMT");

                entity.Property(e => e.AddOn2Cd)
                    .HasPrecision(2)
                    .HasColumnName("ADD_ON_2_CD");

                entity.Property(e => e.AddOn3Amt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("ADD_ON_3_AMT");

                entity.Property(e => e.AddOn3Cd)
                    .HasPrecision(2)
                    .HasColumnName("ADD_ON_3_CD");

                entity.Property(e => e.AgilityPoNo)
                    .HasPrecision(6)
                    .HasColumnName("AGILITY_PO_NO");

                entity.Property(e => e.ArCustNo)
                    .HasPrecision(10)
                    .HasColumnName("AR_CUST_NO");

                entity.Property(e => e.ArNo)
                    .HasPrecision(8)
                    .HasColumnName("AR_NO");

                entity.Property(e => e.BatchProcessInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("BATCH_PROCESS_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.BillOfLadingNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("BILL_OF_LADING_NO");

                entity.Property(e => e.BillToNo)
                    .HasPrecision(10)
                    .HasColumnName("BILL_TO_NO");

                entity.Property(e => e.CancelDt)
                    .HasColumnType("DATE")
                    .HasColumnName("CANCEL_DT")
                    .HasDefaultValueSql("sysdate");

                entity.Property(e => e.ContainerChgAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("CONTAINER_CHG_AMT");

                entity.Property(e => e.ContainerGstAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("CONTAINER_GST_AMT");

                entity.Property(e => e.ContainerTaxAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("CONTAINER_TAX_AMT");

                entity.Property(e => e.ContainerText1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TEXT_1");

                entity.Property(e => e.ContainerText2)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TEXT_2");

                entity.Property(e => e.ContainerText3)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TEXT_3");

                entity.Property(e => e.ContainerText4)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TEXT_4");

                entity.Property(e => e.ContainerText5)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TEXT_5");

                entity.Property(e => e.ContainerTypeCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE_CD");

                entity.Property(e => e.CreditMemoCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CREDIT_MEMO_CD");

                entity.Property(e => e.CreditMemoReasonCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CREDIT_MEMO_REASON_CD");

                entity.Property(e => e.CurrencyCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CURRENCY_CD")
                    .HasDefaultValueSql("'US'");

                entity.Property(e => e.CustDestCd)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("CUST_DEST_CD");

                entity.Property(e => e.CustNo)
                    .HasPrecision(10)
                    .HasColumnName("CUST_NO");

                entity.Property(e => e.CustPoNo)
                    .HasMaxLength(18)
                    .IsUnicode(false)
                    .HasColumnName("CUST_PO_NO");

                entity.Property(e => e.DelSurchGstAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("DEL_SURCH_GST_AMT");

                entity.Property(e => e.DelSurchTaxAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("DEL_SURCH_TAX_AMT");

                entity.Property(e => e.DestCd)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("DEST_CD");

                entity.Property(e => e.DirectShipCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("DIRECT_SHIP_CD");

                entity.Property(e => e.EstimateInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ESTIMATE_IND");

                entity.Property(e => e.ExchangeRt)
                    .HasColumnType("NUMBER(6,4)")
                    .HasColumnName("EXCHANGE_RT");

                entity.Property(e => e.ExportIntNo)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("EXPORT_INT_NO");

                entity.Property(e => e.ExpressInvoiceInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("EXPRESS_INVOICE_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.FinalIncoTermsCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("FINAL_INCO_TERMS_CD");

                entity.Property(e => e.FinalIncoTermsDesc)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("FINAL_INCO_TERMS_DESC");

                entity.Property(e => e.FreightAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("FREIGHT_AMT");

                entity.Property(e => e.FreightSurchargeAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("FREIGHT_SURCHARGE_AMT");

                entity.Property(e => e.FreightTypeCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("FREIGHT_TYPE_CD");

                entity.Property(e => e.GstTaxAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("GST_TAX_AMT");

                entity.Property(e => e.GstTaxPct)
                    .HasColumnType("NUMBER(6,3)")
                    .HasColumnName("GST_TAX_PCT");

                entity.Property(e => e.HoldCd)
                    .HasColumnType("NUMBER(1,0)")
                    .HasColumnName("HOLD_CD");

                entity.Property(e => e.InlandFreightAmt)
                    .HasColumnType("NUMBER(10,2)")
                    .HasColumnName("INLAND_FREIGHT_AMT");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT")
                    .HasDefaultValueSql("sysdate");

                entity.Property(e => e.InterIncoTermsCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("INTER_INCO_TERMS_CD");

                entity.Property(e => e.InterIncoTermsDesc)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("INTER_INCO_TERMS_DESC");

                entity.Property(e => e.InvoiceDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INVOICE_DT");

                entity.Property(e => e.InvoiceHoldInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("INVOICE_HOLD_IND");

                entity.Property(e => e.InvoiceNo)
                    .HasPrecision(11)
                    .HasColumnName("INVOICE_NO");

                entity.Property(e => e.InvoicePdfCreateDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INVOICE_PDF_CREATE_DT");

                entity.Property(e => e.InvoicePdfFileNm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("INVOICE_PDF_FILE_NM");

                entity.Property(e => e.InvoicePdfProcDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INVOICE_PDF_PROC_DT");

                entity.Property(e => e.InvoicePrintDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INVOICE_PRINT_DT");

                entity.Property(e => e.InvoicedInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("INVOICED_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.LastLoadDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_LOAD_DT");

                entity.Property(e => e.LastPricedDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_PRICED_DT");

                entity.Property(e => e.LastPrintDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_PRINT_DT");

                entity.Property(e => e.LastPrintErrorInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("LAST_PRINT_ERROR_IND");

                entity.Property(e => e.LastPrintErrorText)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("LAST_PRINT_ERROR_TEXT");

                entity.Property(e => e.LeadTimeDays)
                    .HasPrecision(2)
                    .HasColumnName("LEAD_TIME_DAYS");

                entity.Property(e => e.LoadNo)
                    .HasPrecision(6)
                    .HasColumnName("LOAD_NO");

                entity.Property(e => e.LocNo)
                    .HasPrecision(4)
                    .HasColumnName("LOC_NO");

                entity.Property(e => e.LockOrderCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("LOCK_ORDER_CD");

                entity.Property(e => e.MiscChgAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("MISC_CHG_AMT");

                entity.Property(e => e.OldBillToNo)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("OLD_BILL_TO_NO");

                entity.Property(e => e.OldCustNo)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("OLD_CUST_NO");

                entity.Property(e => e.OldShipToNo)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("OLD_SHIP_TO_NO");

                entity.Property(e => e.OrderDt)
                    .HasColumnType("DATE")
                    .HasColumnName("ORDER_DT");

                entity.Property(e => e.OrderNo)
                    .IsRequired()
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");

                entity.Property(e => e.OrderPalletQty)
                    .HasPrecision(4)
                    .HasColumnName("ORDER_PALLET_QTY");

                entity.Property(e => e.OrderPrimeNo)
                    .HasPrecision(10)
                    .HasColumnName("ORDER_PRIME_NO");

                entity.Property(e => e.OrderSourceCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_SOURCE_CD");

                entity.Property(e => e.OrderStatusCd)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_STATUS_CD");

                entity.Property(e => e.OrderSubNo)
                    .HasPrecision(2)
                    .HasColumnName("ORDER_SUB_NO")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.OrderTakenByNm)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_TAKEN_BY_NM");

                entity.Property(e => e.OrderTypeCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_TYPE_CD");

                entity.Property(e => e.UserId)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_USER_ID_NO");

                entity.Property(e => e.OrigCreditMemoCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ORIG_CREDIT_MEMO_CD");

                entity.Property(e => e.OrigOrderNo)
                    .HasPrecision(10)
                    .HasColumnName("ORIG_ORDER_NO");

                entity.Property(e => e.PaymtTermsCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("PAYMT_TERMS_CD");

                entity.Property(e => e.PaymtTermsDesc)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("PAYMT_TERMS_DESC");

                entity.Property(e => e.PaymtTermsPct)
                    .HasColumnType("NUMBER(4,2)")
                    .HasColumnName("PAYMT_TERMS_PCT");

                entity.Property(e => e.PreInvoiceNo)
                    .HasPrecision(11)
                    .HasColumnName("PRE_INVOICE_NO");

                entity.Property(e => e.PriceTypeCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PRICE_TYPE_CD");

                entity.Property(e => e.PricedInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PRICED_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.ProgramId)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("PROGRAM_ID");

                entity.Property(e => e.ProgramOrderId)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("PROGRAM_ORDER_ID");

                entity.Property(e => e.PstOnGstInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PST_ON_GST_IND");

                entity.Property(e => e.ReceivedDt)
                    .HasColumnType("DATE")
                    .HasColumnName("RECEIVED_DT");

                entity.Property(e => e.RemitToAddr1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_ADDR_1");

                entity.Property(e => e.RemitToAddr2)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_ADDR_2");

                entity.Property(e => e.RemitToCityNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_CITY_NM");

                entity.Property(e => e.RemitToCountryCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_COUNTRY_CD");

                entity.Property(e => e.RemitToNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_NM");

                entity.Property(e => e.RemitToStateCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_STATE_CD");

                entity.Property(e => e.RemitToZipCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_ZIP_CD");

                entity.Property(e => e.RepackGstAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("REPACK_GST_AMT");

                entity.Property(e => e.RepackHandlingFeeAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("REPACK_HANDLING_FEE_AMT");

                entity.Property(e => e.RepackTaxAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("REPACK_TAX_AMT");

                entity.Property(e => e.RequestNo)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("REQUEST_NO");

                entity.Property(e => e.RetPalletCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("RET_PALLET_CD");

                entity.Property(e => e.RevealPdfCreateDt)
                    .HasColumnType("DATE")
                    .HasColumnName("REVEAL_PDF_CREATE_DT");

                entity.Property(e => e.RevealPdfFileNm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("REVEAL_PDF_FILE_NM");

                entity.Property(e => e.RoutingDesc)
                    .HasMaxLength(32)
                    .IsUnicode(false)
                    .HasColumnName("ROUTING_DESC");

                entity.Property(e => e.SalesTaxAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("SALES_TAX_AMT");

                entity.Property(e => e.SalesTaxPct)
                    .HasColumnType("NUMBER(6,3)")
                    .HasColumnName("SALES_TAX_PCT");

                entity.Property(e => e.ShipAcctDt)
                    .HasPrecision(6)
                    .HasColumnName("SHIP_ACCT_DT");

                entity.Property(e => e.ShipDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SHIP_DT");

                entity.Property(e => e.ShipProcDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SHIP_PROC_DT");

                entity.Property(e => e.ShipToAddr1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_ADDR_1");

                entity.Property(e => e.ShipToAddr2)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_ADDR_2");

                entity.Property(e => e.ShipToAddr3)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_ADDR_3");

                entity.Property(e => e.ShipToCityNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_CITY_NM");

                entity.Property(e => e.ShipToCountryCd)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_COUNTRY_CD");

                entity.Property(e => e.ShipToCustNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_CUST_NM");

                entity.Property(e => e.ShipToNo)
                    .HasPrecision(10)
                    .HasColumnName("SHIP_TO_NO");

                entity.Property(e => e.ShipToProvinceCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_PROVINCE_CD");

                entity.Property(e => e.ShipToStateCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_STATE_CD");

                entity.Property(e => e.ShipToZipCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_ZIP_CD");

                entity.Property(e => e.SoldToAddr1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_ADDR_1");

                entity.Property(e => e.SoldToAddr2)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_ADDR_2");

                entity.Property(e => e.SoldToAddr3)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_ADDR_3");

                entity.Property(e => e.SoldToCityNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_CITY_NM");

                entity.Property(e => e.SoldToCountryCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_COUNTRY_CD");

                entity.Property(e => e.SoldToCustNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_CUST_NM");

                entity.Property(e => e.SoldToProvinceCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_PROVINCE_CD");

                entity.Property(e => e.SoldToStateCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_STATE_CD");

                entity.Property(e => e.SoldToZipCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_ZIP_CD");

                entity.Property(e => e.SpclPriceInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SPCL_PRICE_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.SysProcDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SYS_PROC_DT");

                entity.Property(e => e.TariffChgAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("TARIFF_CHG_AMT");

                entity.Property(e => e.TermsDiscPct)
                    .HasColumnType("NUMBER(5,4)")
                    .HasColumnName("TERMS_DISC_PCT");

                entity.Property(e => e.TransChgAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("TRANS_CHG_AMT");

                entity.Property(e => e.TransChgUnitAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("TRANS_CHG_UNIT_AMT");

                entity.Property(e => e.UsePriceDt)
                    .HasColumnType("DATE")
                    .HasColumnName("USE_PRICE_DT");

                entity.Property(e => e.WinsOrderPalletQty)
                    .HasPrecision(5)
                    .HasColumnName("WINS_ORDER_PALLET_QTY");


                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");



                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");
                entity.Property(e => e.OrderWgt)
                 .HasPrecision(10)
                 .HasColumnName("ORDER_WGT");

                entity.Property(e => e.RequestedDate)
                  .HasColumnType("DATE")
                  .HasColumnName("REQUESTED_DT");
                entity.Property(e => e.ScheduleTime)
                  .HasColumnType("TIMESTAMP")
                  .HasColumnName("SCHEDULE_TIME");
                entity.Property(e => e.DeliveryDt)
                  .HasColumnType("DATE")
                  .HasColumnName("DELIVERY_DT");
                entity.Property(e => e.ScheduleDt)
                  .HasColumnType("DATE")
                  .HasColumnName("SCHEDULE_DT");
                entity.Property(e => e.LoadSequence)
                  .HasPrecision(10)
                  .HasColumnName("LOAD_SEQUENCE");
                entity.Property(e => e.PhoneNo)
                 .HasPrecision(10)
                 .HasColumnName("PHONE_NO");
                entity.Property(e => e.AllowBackOrders)
                 .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ALLOW_BACK_ORDERS");
                entity.Property(e => e.SalesPersonCd)
                 .HasPrecision(1)
                 .HasColumnName("SALES_PERSON_CD");
                entity.Property(e => e.Discount)
                   .HasColumnType("NUMBER(5,2)")
                   .HasColumnName("DISCOUNT");
                entity.Property(e => e.FullSteelRackInd)
                   .HasMaxLength(10)
                    .IsUnicode(false)
                   .HasColumnName("FULL_STEEL_RACK_IND");
                entity.Property(e => e.TaxCd)
                .HasPrecision(10)
                .HasColumnName("TAX_CD");
                entity.Property(e => e.EstimatedPackers)
                .HasColumnType("NUMBER(5,1)")
                .HasColumnName("ESTIMATED_PACKERS");
                entity.Property(e => e.AimbocsProcessing)
                .HasMaxLength(1)
                    .IsUnicode(false)
                .HasColumnName("AIMBOCS_PROCESSING");
                entity.Property(e => e.PadId)
                  .HasMaxLength(5)
                   .IsUnicode(false)
                  .HasColumnName("PAD_ID");

                entity.Property(e => e.CarrierServiceLevel)
                     .HasMaxLength(50)
                     .IsUnicode(false)
                     .HasColumnName("CARRIER_SERVICE_LEVEL");

                entity.Property(e => e.ProNumber)
                     .HasMaxLength(20)
                     .IsUnicode(false)
                     .HasColumnName("PRO_NUMBER");

                entity.Property(e => e.CarrierCode)
                   .HasMaxLength(30)
                   .IsUnicode(false)
                   .HasColumnName("CARRIER_CODE");

                entity.Property(e => e.CarrierScac)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CARRIER_SCAC");

                entity.Property(e => e.SealNumber)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER");

                entity.Property(e => e.OrderPriorityInd)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_PRIORITY_IND");

                entity.Property(e => e.ExactQtyInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("EXACT_QTY_IND");

                entity.Property(e => e.OrderInformation)
                  .HasMaxLength(500)
                  .IsUnicode(false)
                  .HasColumnName("ORDER_INFORMATION");
            });

            modelBuilder.Entity<TlCustOrderCmntCancel>(entity =>
            {
                entity.HasKey(e => new { e.OrderNo, e.LineNo, e.ExtraLineNo });

                entity.ToTable("TL_CUST_ORDER_CMNT_CANCEL");

                entity.HasIndex(e => e.OrderNo, "IDX1_TL_CUST_ORDER_CMNT_CANCEL");

                //entity.Property(e => e.CmntCancelId)
                //    .HasPrecision(10)
                //    .HasColumnName("CMNT_CANCEL_ID")
                //    .HasDefaultValueSql("\"ARGMAINT\".\"CMNT_CANCEL_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.CancelDt)
                    .HasColumnType("DATE")
                    .HasColumnName("CANCEL_DT")
                    .HasDefaultValueSql("sysdate");

                entity.Property(e => e.CmntText)
                    .HasMaxLength(36)
                    .IsUnicode(false)
                    .HasColumnName("CMNT_TEXT");

                entity.Property(e => e.CmntTypeCd)
                    .HasMaxLength(22)
                    .IsUnicode(false)
                    .HasColumnName("CMNT_TYPE_CD");

                entity.Property(e => e.ExtraLineNo)
                    .HasPrecision(2)
                    .HasColumnName("EXTRA_LINE_NO");

                entity.Property(e => e.LineNo)
                    .HasPrecision(5)
                    .HasColumnName("LINE_NO");

                entity.Property(e => e.OrderNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");
                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<TlAuditLogs>(entity =>
            {
                entity.HasKey(e => e.AuditId);
                entity.ToTable("TL_AUDIT_LOG", "TRUCKLOAD");

                entity.Property(e => e.AuditId)
                    .HasPrecision(10)
                    .HasColumnName("AUDIT_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"AUDIT_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.UserId)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID");

                entity.Property(e => e.ActionType)
                   .HasMaxLength(50)
                   .IsUnicode(false)
                   .HasColumnName("ACTION_TYPE");

                entity.Property(e => e.TimeStamp)
                  .HasColumnType("DATE")
                  .HasColumnName("TIMESTAMP")
                  .HasDefaultValueSql("sysdate");

                entity.Property(e => e.ObjectType)
                  .HasMaxLength(50)
                  .IsUnicode(false)
                  .HasColumnName("OBJECT_TYPE");

                entity.Property(e => e.OldValue)
                  .HasColumnType("CLOB")
                  .IsUnicode(false)
                  .HasColumnName("OLD_VALUE");

                entity.Property(e => e.Newvalue)
                 .HasColumnType("CLOB")
                 .IsUnicode(false)
                 .HasColumnName("NEW_VALUE");

                entity.Property(e => e.AffectedColumns)
               .HasColumnType("CLOB")
               .IsUnicode(false)
               .HasColumnName("AFFECTED_COLUMNS");

                entity.Property(e => e.PrimaryKey)
                  .HasMaxLength(50)
                  .IsUnicode(false)
                  .HasColumnName("PRIMARY_KEY");

                entity.Property(e => e.TransactionId)
                  .HasMaxLength(50)
                  .IsUnicode(false)
                  .HasColumnName("TRANSACTION_ID");

                entity.Property(e => e.MasterPrimaryKey)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MASTER_PRIMARY_KEY");

                entity.Property(e => e.Active)
                   .HasMaxLength(1)
                   .IsUnicode(false)
                   .HasColumnName("ISACTIVE");
            });
            modelBuilder.Entity<TlUsers>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.ToTable("TL_USERS", "TRUCKLOAD");

                entity.Property(e => e.UserId)
                    .HasPrecision(10)
                    .HasColumnName("USER_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"USER_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.FirstName)
                  .HasMaxLength(50)
                  .IsUnicode(false)
                  .HasColumnName("FIRST_NAME");

                entity.Property(e => e.LastName)
                       .HasMaxLength(50)
                       .IsUnicode(false)
                       .HasColumnName("LAST_NAME");
                entity.Property(e => e.Email)
                  .HasMaxLength(50)
                  .IsUnicode(false)
                  .HasColumnName("EMAIL");
                entity.Property(e => e.PhoneNumber)
                   .HasMaxLength(50)
                   .IsUnicode(false)
                   .HasColumnName("PHONE_NUMBER");
                entity.Property(e => e.IsActive)
                 .HasMaxLength(1)
                 .IsUnicode(false)
                 .HasColumnName("ISACTIVE");

                entity.Property(e => e.CSR_Inits)
                   .HasMaxLength(50)
                   .IsUnicode(false)
                   .HasColumnName("CSR_INITS");

                entity.Property(e => e.InsertUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.DefaultLocNo)
                .HasPrecision(4)
                //   .HasColumnType("NUMBER(4)")
                .HasColumnName("DEFAULT_LOC_NO");
            });
            modelBuilder.Entity<TlRoles>(entity =>
            {
                entity.HasKey(e => e.RoleId);
                entity.ToTable("TL_ROLES", "TRUCKLOAD");

                entity.Property(e => e.RoleId)
                    .HasPrecision(10)
                    .HasColumnName("ROLE_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"ROLE_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.RoleName)
                   .HasMaxLength(50)
                   .IsUnicode(false)
                   .HasColumnName("ROLE_NAME");

                entity.Property(e => e.Description)
                  .HasMaxLength(50)
                  .IsUnicode(false)
                  .HasColumnName("DESCRIPTION");

                entity.Property(e => e.Active)
                   .HasMaxLength(1)
                   .IsUnicode(false)
                   .HasColumnName("ACTIVE");

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

            });
            modelBuilder.Entity<TlPermission>(entity =>
            {
                entity.HasKey(e => e.PermissionId);
                entity.ToTable("TL_ROLE_PERMISSIONS", "TRUCKLOAD");

                entity.Property(e => e.PermissionId)
                    .HasPrecision(10)
                    .HasColumnName("PERMISSION_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"PERMISSION_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.RoleId)
                   .HasMaxLength(10)
                   .IsUnicode(false)
                   .HasColumnName("ROLE_ID");

                entity.Property(e => e.ResourceId)
                  .HasMaxLength(10)
                  .IsUnicode(false)
                  .HasColumnName("RESOURCE_ID");

                entity.Property(e => e.CreatePermission)
                  .HasMaxLength(1)
                  .IsUnicode(false)
                  .HasColumnName("CREATE_PERMISSION");

                entity.Property(e => e.ViewPermission)
                   .HasMaxLength(1)
                   .IsUnicode(false)
                   .HasColumnName("VIEW_PERMISSION");
                entity.Property(e => e.EditPermission)
                   .HasMaxLength(1)
                   .IsUnicode(false)
                   .HasColumnName("EDIT_PERMISSION");
                entity.Property(e => e.DeletePermission)
                   .HasMaxLength(1)
                   .IsUnicode(false)
                   .HasColumnName("DELETE_PERMISSION");

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");
                //entity.HasOne(d => d.UserRoles)
                //    .WithMany(p => p.TlPermissionRoles)
                //    .HasForeignKey(d => d.RoleId)
                //    .HasConstraintName("FK_TL_USER_PERMISSIONS_ROLES_ID_IDX");
            });
            modelBuilder.Entity<TLMappingTableObject>(entity =>
            {
                entity.HasKey(e => e.MappingObjectId);
                entity.ToTable("TL_MAPPINGOBJECTS", "TRUCKLOAD");

                entity.Property(e => e.MappingObjectId)
                    .HasPrecision(10)
                    .HasColumnName("MAPPINGOBJECTS_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"MAPPINGOBJECTS_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.ObjectName)
                   .HasMaxLength(50)
                   .IsUnicode(false)
                   .HasColumnName("OBJECTNAME");
                entity.Property(e => e.TableName)
                   .HasMaxLength(50)
                   .IsUnicode(false)
                   .HasColumnName("TABLENAME");
            });
            modelBuilder.Entity<TlResources>(entity =>
            {
                entity.HasKey(e => e.ResourceID);
                entity.ToTable("TL_RESOURCES", "TRUCKLOAD");

                entity.Property(e => e.ResourceID)
                    .HasPrecision(10)
                    .HasColumnName("RESOURCE_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"RESOURCE_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.ResourceName)
                   .HasMaxLength(50)
                   .IsUnicode(false)
                   .HasColumnName("RESOURCE_NAME");
                entity.Property(e => e.ResourceATTR)
                   .HasMaxLength(50)
                   .IsUnicode(false)
                   .HasColumnName("RESOURCE_ATTR");
                entity.Property(e => e.ResourceATTRValue)
                   .HasMaxLength(50)
                   .IsUnicode(false)
                   .HasColumnName("RESOURCE_ATTR_VALUE");

                entity.HasOne(d => d.NoResourceNavigation)
                    .WithMany(p => p.TlResources)
                    .HasForeignKey(d => d.ResourceID)
                    .HasConstraintName("PK_RESOURCE_ID_IDX");
            });
            modelBuilder.Entity<TlUserRoles>(entity =>
            {
                entity.HasKey(e => e.UserRoleId);
                entity.Property(e => e.UserRoleId)
                  .HasPrecision(10)
                  .HasColumnName("USERROLES_ID")
                  .HasDefaultValueSql("\"TRUCKLOAD\".\"USERROLES_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.ToTable("TL_USERROLES", "TRUCKLOAD");

                entity.Property(e => e.UserId)
                 .HasMaxLength(50)
                 .IsUnicode(false)
                 .HasColumnName("USER_ID");

                entity.Property(e => e.RoleId)
                   .HasMaxLength(50)
                   .IsUnicode(false)
                   .HasColumnName("ROLE_ID");

                entity.Property(e => e.InsertUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");
            });
            modelBuilder.Entity<TlCustomer>(entity =>
            {
                entity.HasKey(e => e.CustNo);

                entity.ToTable("TL_CUSTOMER");

                entity.Property(e => e.CustNo)
                    .HasPrecision(10)
                    .HasColumnName("CUST_NO");

                entity.Property(e => e.ActiveInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ACTIVE_IND");
                entity.Property(e => e.AltFax)
                   .HasMaxLength(15)
                   .IsUnicode(false)
                   .HasColumnName("ALT_FAX");

                entity.Property(e => e.AltIntlFax)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("ALT_INTL_FAX");

                entity.Property(e => e.AltIntlPhone)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("ALT_INTL_PHONE");

                entity.Property(e => e.AltPhoneNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("ALT_PHONE_NO");

                entity.Property(e => e.AltContact)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ALT_CONTACT");

                entity.Property(e => e.Addr1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ADDR_1");

                entity.Property(e => e.Addr2)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ADDR_2");

                entity.Property(e => e.Addr3)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ADDR_3");

                entity.Property(e => e.Addr3Text1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ADDR3_TEXT1");

                entity.Property(e => e.Addr3Text2)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ADDR3_TEXT2");

                entity.Property(e => e.Addr3Text3)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ADDR3_TEXT3");

                entity.Property(e => e.AllowBackOrders)
                     .HasMaxLength(1)
                     .IsUnicode(false)
                     .HasColumnName("ALLOW_BACK_ORDERS");

                entity.Property(e => e.AllowSubstitutions)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ALLOW_SUBSTITUTIONS");

                entity.Property(e => e.AltEmailAddr)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ALT_EMAIL_ADDR");

                entity.Property(e => e.AltExemptCd)
                    .HasPrecision(10)
                    .HasColumnName("ALT_EXEMPT_CD");

                entity.Property(e => e.AltState)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ALT_STATE");

                entity.Property(e => e.AltTaxCd)
                    .HasPrecision(10)
                    .HasColumnName("ALT_TAX_CD");

                entity.Property(e => e.ArNo)
                    .HasPrecision(9)
                    .HasColumnName("AR_NO");

                entity.Property(e => e.ArcashScreenOpt)
                    .HasPrecision(10)
                    .HasColumnName("ARCASH_SCREEN_OPT");

                entity.Property(e => e.ArgCustTypeCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ARG_CUST_TYPE_CD");

                entity.Property(e => e.ArgGeoArea)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ARG_GEO_AREA");

                entity.Property(e => e.ArgGeoZone)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ARG_GEO_ZONE");

                entity.Property(e => e.BillToOnlyInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("BILL_TO_ONLY_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.BranchGeoArea)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("BRANCH_GEO_AREA");

                entity.Property(e => e.BusAnalystUserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("BUS_ANALYST_USER_ID_NO");

                entity.Property(e => e.CityNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CITY_NM");

                entity.Property(e => e.CodComment)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("COD_COMMENT");

                entity.Property(e => e.Commission)
                    .HasColumnType("NUMBER(5,2)")
                    .HasColumnName("COMMISSION");

                entity.Property(e => e.Company)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("COMPANY");

                entity.Property(e => e.Contact)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTACT");

                entity.Property(e => e.CountryCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("COUNTRY_CD");

                entity.Property(e => e.CountryNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("COUNTRY_NM");

                entity.Property(e => e.CreditMgrNm)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CREDIT_MGR_NM");

                entity.Property(e => e.CreditRatingCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CREDIT_RATING_CD");

                entity.Property(e => e.CsrInits)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CSR_INITS");

                entity.Property(e => e.CurrencyCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CURRENCY_CD")
                    .HasDefaultValueSql("'US'");

                entity.Property(e => e.CustNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CUST_NM");

                entity.Property(e => e.CustomerType)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CUSTOMER_TYPE");

                entity.Property(e => e.Discount)
                    .HasColumnType("NUMBER(5,2)")
                    .HasColumnName("DISCOUNT");

                entity.Property(e => e.Division)
                    .HasPrecision(10)
                    .HasColumnName("DIVISION");

                entity.Property(e => e.EmailAddr)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("EMAIL_ADDR");

                entity.Property(e => e.ExemptRateCd)
                    .HasPrecision(4)
                    .HasColumnName("EXEMPT_RATE_CD");

                entity.Property(e => e.FaxPhoneNo)
                    .HasPrecision(15)
                    .HasColumnName("FAX_PHONE_NO");

                entity.Property(e => e.FreightAllowance)
                    .HasPrecision(3)
                    .HasColumnName("FREIGHT_ALLOWANCE");

                entity.Property(e => e.FullSteelRackInd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("FULL_STEEL_RACK_IND");

                entity.Property(e => e.InforAddrNo)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("INFOR_ADDR_NO");

                entity.Property(e => e.InforBpNo)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("INFOR_BP_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT")
                    .HasDefaultValueSql("sysdate");

                entity.Property(e => e.InterchgInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("INTERCHG_IND");

                entity.Property(e => e.IntlFax)
                     .HasPrecision(20)
                    .HasColumnName("INTL_FAX");

                entity.Property(e => e.IntlPhone)
                     .HasPrecision(20)
                    .HasColumnName("INTL_PHONE");

                entity.Property(e => e.InvoiceFormatCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("INVOICE_FORMAT_CD");

                entity.Property(e => e.InvoiceSortCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("INVOICE_SORT_CD")
                    .HasDefaultValueSql("'A'");

                entity.Property(e => e.LastCreditSysProcDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_CREDIT_SYS_PROC_DT");

                entity.Property(e => e.LastInvoiceSysProcDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_INVOICE_SYS_PROC_DT");

                entity.Property(e => e.LeadTime)
                    .HasPrecision(10)
                    .HasColumnName("LEAD_TIME");

                entity.Property(e => e.MandatoryNotes)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("MANDATORY_NOTES");

                entity.Property(e => e.MandatoryPoNo)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("MANDATORY_PO_NO");

                entity.Property(e => e.MasterCustNo)
                    .HasPrecision(10)
                    .HasColumnName("MASTER_CUST_NO");

                entity.Property(e => e.MaxPalletsQty)
                    .HasPrecision(10)
                    .HasColumnName("MAX_PALLETS_QTY");

                entity.Property(e => e.MaxWeight)
                    .HasPrecision(10)
                    .HasColumnName("MAX_WEIGHT");

                entity.Property(e => e.MexicoInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("MEXICO_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.NoPastDueChk)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("NO_PAST_DUE_CHK");

                entity.Property(e => e.OldCustNo)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("OLD_CUST_NO");

                entity.Property(e => e.OrderTypeCd)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_TYPE_CD");

                entity.Property(e => e.OtherArNo)
                    .HasPrecision(10)
                    .HasColumnName("OTHER_AR_NO");

                entity.Property(e => e.PalletRounding)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("PALLET_ROUNDING");

                entity.Property(e => e.PartSplitInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PART_SPLIT_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.PaymtTermsCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("PAYMT_TERMS_CD");

                entity.Property(e => e.PhoneNo)
                    .HasPrecision(15)
                    .HasColumnName("PHONE_NO");

                entity.Property(e => e.PriceCountryCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("PRICE_COUNTRY_CD");

                entity.Property(e => e.PriceNo)
                    .HasPrecision(10)
                    .HasColumnName("PRICE_NO");

                entity.Property(e => e.PrintPriceAcknowledge)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PRINT_PRICE_ACKNOWLEDGE");

                entity.Property(e => e.ProvinceCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("PROVINCE_CD");

                entity.Property(e => e.RejObsInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REJ_OBS_IND")
                    .HasDefaultValueSql("'Y'");

                entity.Property(e => e.RepackSteelRackInd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("REPACK_STEEL_RACK_IND");

                entity.Property(e => e.SalesPersonCd)
                    .HasPrecision(1)
                    .HasColumnName("SALES_PERSON_CD");

                entity.Property(e => e.SalesRespCd)
                    .HasPrecision(1)
                    .HasColumnName("SALES_RESP_CD");

                entity.Property(e => e.SentToOracleInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SENT_TO_ORACLE_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.ServiceCharge)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SERVICE_CHARGE");

                entity.Property(e => e.Slc)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SLC");

                entity.Property(e => e.StartDt)
                    .HasColumnType("DATE")
                    .HasColumnName("START_DT");

                entity.Property(e => e.StateCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("STATE_CD");

                entity.Property(e => e.StateForTax)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("STATE_FOR_TAX");

                entity.Property(e => e.StatementFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATEMENT_FLAG");

                entity.Property(e => e.TaxExemptCd)
                    .HasPrecision(10)
                    .HasColumnName("TAX_EXEMPT_CD");

                entity.Property(e => e.TaxExemptNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("TAX_EXEMPT_NO");

                entity.Property(e => e.TaxFlag)
                    .HasPrecision(10)
                    .HasColumnName("TAX_FLAG");

                entity.Property(e => e.TaxRateCd)
                    .HasPrecision(10)
                    .HasColumnName("TAX_RATE_CD");

                entity.Property(e => e.TestInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TEST_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.UpdateUserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.ZipCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ZIP_CD");

                entity.Property(e => e.ShipVia)
                   .HasMaxLength(20)
                   .IsUnicode(false)
                   .HasColumnName("SHIPVIA");

                entity.Property(e => e.InvoiceByPoInd)
                   .HasMaxLength(1)
                   .IsUnicode(false)
                   .HasColumnName("INVOICE_BY_PO_IND");

                entity.Property(e => e.TopsCode)
                   .HasMaxLength(10)
                   .IsUnicode(false)
                   .HasColumnName("TOPS_CODE");


                entity.Property(e => e.BillingTerms)
                   .HasMaxLength(3)
                   .IsUnicode(false)
                   .HasColumnName("BILLING_TERMS");

                entity.Property(e => e.Credit_Limit)
                   .HasColumnType("NUMBER(12,2)")
                   .HasColumnName("CREDIT_LIMIT");

            });
            modelBuilder.Entity<TlCustomerShipto>(entity =>
            {
                entity.HasKey(e => e.ShipToNo);

                entity.ToTable("TL_CUSTOMER_SHIPTO");

                entity.Property(e => e.ShipToNo)
                    .HasPrecision(10)
                    .ValueGeneratedNever()
                    .HasColumnName("SHIP_TO_NO");

                entity.Property(e => e.ActiveInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ACTIVE_IND");

                entity.Property(e => e.CustomerType)
                   .HasMaxLength(10)
                   .IsUnicode(false)
                   .HasColumnName("CUSTOMER_TYPE");

                entity.Property(e => e.salesRespCd)
                   .HasPrecision(2)
                   .HasColumnName("SALES_RESP_CD");

                entity.Property(e => e.Company)
                   .HasMaxLength(30)
                   .IsUnicode(false)
                   .HasColumnName("COMPANY");

                entity.Property(e => e.Division)
                   .HasPrecision(10)
                   .HasColumnName("DIVISION");

                entity.Property(e => e.shipVia)
                   .HasMaxLength(20)
                   .IsUnicode(false)
                   .HasColumnName("SHIPVIA");

                entity.Property(e => e.OrderTypeCd)
                  .HasMaxLength(20)
                  .IsUnicode(false)
                  .HasColumnName("ORDER_TYPE_CD");

                entity.Property(e => e.BillToOnlyInd)
                  .HasMaxLength(1)
                  .IsUnicode(false)
                  .HasColumnName("BILL_TO_ONLY_IND");

                entity.Property(e => e.TopsCode)
                  .HasMaxLength(10)
                  .IsUnicode(false)
                  .HasColumnName("TOPS_CODE");

                entity.Property(e => e.Addr1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ADDR_1");

                entity.Property(e => e.Addr2)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ADDR_2");

                entity.Property(e => e.Addr3)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ADDR_3");

                entity.Property(e => e.Addr3Text1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ADDR3_TEXT1");

                entity.Property(e => e.Addr3Text2)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ADDR3_TEXT2");

                entity.Property(e => e.Addr3Text3)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ADDR3_TEXT3");

                entity.Property(e => e.AllowBackOrders)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ALLOW_BACK_ORDERS");

                entity.Property(e => e.AllowSubstitutions)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ALLOW_SUBSTITUTIONS");

                entity.Property(e => e.AltEmailAddr)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ALT_EMAIL_ADDR");

                entity.Property(e => e.AltExemptCd)
                    .HasPrecision(10)
                    .HasColumnName("ALT_EXEMPT_CD");

                entity.Property(e => e.AltTaxCd)
                    .HasPrecision(10)
                    .HasColumnName("ALT_TAX_CD");

                entity.Property(e => e.AlternateState)
                    .HasPrecision(4)
                    .HasColumnName("ALTERNATE_STATE");

                entity.Property(e => e.ArCashScreenOpt)
                    .HasPrecision(10)
                    .HasColumnName("AR_CASH_SCREEN_OPT");

                entity.Property(e => e.ArgGeoArea)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ARG_GEO_AREA");

                entity.Property(e => e.ArgGeoZone)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ARG_GEO_ZONE");

                entity.Property(e => e.BillToNo)
                    .HasPrecision(10)
                    .HasColumnName("BILL_TO_NO");

                entity.Property(e => e.BranchGeoArea)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("BRANCH_GEO_AREA");

                entity.Property(e => e.BusAnalystUserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("BUS_ANALYST_USER_ID_NO");

                entity.Property(e => e.CityNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CITY_NM");

                entity.Property(e => e.CodComment)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("COD_COMMENT");

                entity.Property(e => e.Commission)
                    .HasColumnType("NUMBER(5,2)")
                    .HasColumnName("COMMISSION");

                entity.Property(e => e.Contact)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTACT");

                entity.Property(e => e.CountryCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("COUNTRY_CD");

                entity.Property(e => e.CountryNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("COUNTRY_NM");

                entity.Property(e => e.CreditRating)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CREDIT_RATING");

                entity.Property(e => e.CsrInits)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CSR_INITS");

                entity.Property(e => e.CustFtpEdiId)
                    .HasPrecision(3)
                    .HasColumnName("CUST_FTP_EDI_ID");

                entity.Property(e => e.CustNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CUST_NM");

                entity.Property(e => e.CustNo)
                    .HasPrecision(10)
                    .HasColumnName("CUST_NO");

                entity.Property(e => e.CustStoreNo)
                    .HasPrecision(4)
                    .HasColumnName("CUST_STORE_NO");

                entity.Property(e => e.DiscountPer)
                    .HasColumnType("NUMBER(5,2)")
                    .HasColumnName("DISCOUNT_PER");

                entity.Property(e => e.EmailAddr)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("EMAIL_ADDR");

                entity.Property(e => e.ExemptRateCd)
                    .HasPrecision(10)
                    .HasColumnName("EXEMPT_RATE_CD");

                entity.Property(e => e.FaxPhoneNo)
                    .HasPrecision(15)
                    .HasColumnName("FAX_PHONE_NO");

                entity.Property(e => e.FctryDirectDescription)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FCTRY_DIRECT_DESCRIPTION");

                entity.Property(e => e.FreightAllowance)
                    .HasPrecision(3)
                    .HasColumnName("FREIGHT_ALLOWANCE");

                entity.Property(e => e.FullSteelRackInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FULL_STEEL_RACK_IND");

                entity.Property(e => e.InforAddrNo)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("INFOR_ADDR_NO");

                entity.Property(e => e.InforBpNo)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("INFOR_BP_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT")
                    .HasDefaultValueSql("sysdate");

                entity.Property(e => e.InterchgInd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("INTERCHG_IND");

                entity.Property(e => e.IntlFax)
                    .HasPrecision(20)
                    .HasColumnName("INTL_FAX");

                entity.Property(e => e.IntlPhone)
                    .HasPrecision(20)
                    .HasColumnName("INTL_PHONE");

                entity.Property(e => e.InvoiceByPoInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("INVOICE_BY_PO_IND");

                entity.Property(e => e.InvoiceFormatCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("INVOICE_FORMAT_CD");

                entity.Property(e => e.LastCreditSysProcDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_CREDIT_SYS_PROC_DT");

                entity.Property(e => e.LastInvoiceSysProcDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_INVOICE_SYS_PROC_DT");

                entity.Property(e => e.LeadTmCd)
                    .HasPrecision(1)
                    .HasColumnName("LEAD_TM_CD");

                entity.Property(e => e.MandatoryNotes)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("MANDATORY_NOTES");

                entity.Property(e => e.MandatoryPoNo)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("MANDATORY_PO_NO");

                entity.Property(e => e.MaxPalletQty)
                    .HasPrecision(7)
                    .HasColumnName("MAX_PALLET_QTY");

                entity.Property(e => e.MaxWgtQty)
                    .HasPrecision(7)
                    .HasColumnName("MAX_WGT_QTY");

                entity.Property(e => e.NoPastDueChk)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("NO_PAST_DUE_CHK");

                entity.Property(e => e.OldShipToNo)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("OLD_SHIP_TO_NO");

                entity.Property(e => e.OtherArNo)
                    .HasPrecision(10)
                    .HasColumnName("OTHER_AR_NO");

                entity.Property(e => e.PalletRoundingInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PALLET_ROUNDING_IND");

                entity.Property(e => e.PhoneNo)
                    .HasPrecision(15)
                    .HasColumnName("PHONE_NO");

                entity.Property(e => e.PrintPriceAcknowledge)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PRINT_PRICE_ACKNOWLEDGE");

                entity.Property(e => e.ProvinceCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("PROVINCE_CD");

                entity.Property(e => e.RepackSteelRackInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REPACK_STEEL_RACK_IND");

                entity.Property(e => e.SalesPersonCd)
                    .HasPrecision(1)
                    .HasColumnName("SALES_PERSON_CD");

                entity.Property(e => e.SentToOracleInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SENT_TO_ORACLE_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.ServiceCharge)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SERVICE_CHARGE");

                entity.Property(e => e.SLC)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SLC");

                entity.Property(e => e.StateCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("STATE_CD");

                entity.Property(e => e.StateForTax)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("STATE_FOR_TAX");

                entity.Property(e => e.StatementFlag)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("STATEMENT_FLAG");

                entity.Property(e => e.TaxExemptCd)
                    .HasPrecision(10)
                    .HasColumnName("TAX_EXEMPT_CD");

                entity.Property(e => e.TaxExemptInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TAX_EXEMPT_IND");

                entity.Property(e => e.TaxExemptNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("TAX_EXEMPT_NO");

                entity.Property(e => e.TaxFlag)
                    .HasPrecision(10)
                    .HasColumnName("TAX_FLAG");

                entity.Property(e => e.TaxRateCd)
                    .HasPrecision(10)
                    .HasColumnName("TAX_RATE_CD");

                entity.Property(e => e.TestInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TEST_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.UpdateUserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.ZipCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ZIP_CD");

                entity.Property(e => e.AltPhoneNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("ALT_PHONE_NO");

                entity.Property(e => e.AltIntlFax)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("ALT_INTL_FAX");

                entity.Property(e => e.AltFax)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("ALT_FAX");

                entity.Property(e => e.AltIntlPhone)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("ALT_INTL_PHONE");

                entity.Property(e => e.AltContact)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ALT_CONTACT");

                entity.Property(e => e.PrimaryLocNo)
                 .HasPrecision(4)
                 .HasColumnName("PRIMARY_LOC_NO");

                entity.Property(e => e.CustomerCategory)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CUSTOMER_CATEGORY");

                entity.Property(e => e.SentToWMSInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SENT_TO_WMS_IND");

                entity.Property(e => e.LastTransactionCd)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("LAST_TRANSACTION_CD");


                entity.HasOne(d => d.BillToNoNavigation)
                    .WithMany(p => p.TlCustomerShiptoBillToNoNavigations)
                    .HasForeignKey(d => d.BillToNo)
                    .HasConstraintName("FK_TL_CUSTOMER_BILLTO");

                entity.HasOne(d => d.CustNoNavigation)
                    .WithMany(p => p.TlCustomerShiptoCustNoNavigations)
                    .HasForeignKey(d => d.CustNo)
                    .HasConstraintName("FK_TL_CUSTOMER_SHIPTO");
            });
            modelBuilder.Entity<TlCustPriceProtect>(entity =>
            {
                entity.HasKey(e => new { e.CustNo, e.TlBulletinNo, e.EffDt });

                entity.ToTable("TL_CUST_PRICE_PROTECT");

                entity.Property(e => e.CustNo)
                    .HasPrecision(10)
                    .HasColumnName("CUST_NO");

                entity.Property(e => e.TlBulletinNo)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("TL_BULLETIN_NO");

                entity.Property(e => e.EffDt)
                    .HasColumnType("DATE")
                    .HasColumnName("EFF_DT");

                entity.Property(e => e.InsertDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT")
                    .HasDefaultValueSql("sysdate");

                entity.Property(e => e.ProtectThruDt)
                    .HasColumnType("DATE")
                    .HasColumnName("PROTECT_THRU_DT");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.UpdateUserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.UserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.HasOne(d => d.CustNoNavigation)
                    .WithMany(p => p.TlCustPriceProtects)
                    .HasForeignKey(d => d.CustNo)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TL_CUST_PRICE_PROTECT");

                //entity.HasOne(d => d.TlBulletinNoNavigation)
                //    .WithMany(p => p.TlCustPriceProtects)
                //    .HasForeignKey(d => d.TlBulletinNo)
                //    .OnDelete(DeleteBehavior.ClientSetNull)
                //    .HasConstraintName("FK_TL_CUST_PRICE_PROTECT_2");
            });
            modelBuilder.Entity<TlCustomerExport>(entity =>
            {
                entity.HasKey(e => e.ShipToNo);

                entity.ToTable("TL_CUSTOMER_EXPORT");

                entity.Property(e => e.ShipToNo)
                    .HasPrecision(10)
                    .ValueGeneratedNever()
                    .HasColumnName("SHIP_TO_NO");

                entity.Property(e => e.ConsigneeLine1)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_1");

                entity.Property(e => e.ConsigneeLine2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_2");

                entity.Property(e => e.ConsigneeLine3)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_3");

                entity.Property(e => e.ConsigneeLine4)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_4");

                entity.Property(e => e.ConsigneeLine5)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_5");

                entity.Property(e => e.ConsigneeLine6)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_6");

                entity.Property(e => e.ConsigneeLine7)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_7");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE");

                entity.Property(e => e.FinalIncoterm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("FINAL_INCOTERM");

                entity.Property(e => e.FinalIncotermDesc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FINAL_INCOTERM_DESC");

                entity.Property(e => e.FreightPayment)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("FREIGHT_PAYMENT");

                entity.Property(e => e.InsertDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT")
                    .HasDefaultValueSql("sysdate");

                entity.Property(e => e.IntIncoterm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("INT_INCOTERM");

                entity.Property(e => e.IntIncotermDesc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("INT_INCOTERM_DESC");

                entity.Property(e => e.NotifyFirstLine1)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_1");

                entity.Property(e => e.NotifyFirstLine2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_2");

                entity.Property(e => e.NotifyFirstLine3)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_3");

                entity.Property(e => e.NotifyFirstLine4)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_4");

                entity.Property(e => e.NotifyFirstLine5)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_5");

                entity.Property(e => e.NotifyFirstLine6)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_6");

                entity.Property(e => e.NotifyFirstLine7)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_7");

                entity.Property(e => e.NotifySecondLine1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_1");

                entity.Property(e => e.NotifySecondLine2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_2");

                entity.Property(e => e.NotifySecondLine3)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_3");

                entity.Property(e => e.NotifySecondLine4)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_4");

                entity.Property(e => e.NotifySecondLine5)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_5");

                entity.Property(e => e.NotifySecondLine6)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_6");

                entity.Property(e => e.NotifySecondLine7)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_7");

                entity.Property(e => e.OldShipToNo)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("OLD_SHIP_TO_NO");

                entity.Property(e => e.SalesRespCd)
                    .HasPrecision(1)
                    .HasColumnName("SALES_RESP_CD");

                entity.Property(e => e.ShippingContainerMark)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SHIPPING_CONTAINER_MARK");

                entity.Property(e => e.ShippingContainer1)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SHIPPING_CONTAINER_1");
                entity.Property(e => e.ShippingContainer2)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .HasColumnName("SHIPPING_CONTAINER_2");

                entity.Property(e => e.ShippingContainer3)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .HasColumnName("SHIPPING_CONTAINER_3");

                entity.Property(e => e.ShippingContainer4)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .HasColumnName("SHIPPING_CONTAINER_4");

                entity.Property(e => e.ShippingContainer5)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .HasColumnName("SHIPPING_CONTAINER_5");

                entity.Property(e => e.SoldToLine1)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_1");

                entity.Property(e => e.SoldToLine2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_2");

                entity.Property(e => e.SoldToLine3)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_3");

                entity.Property(e => e.SoldToLine4)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_4");

                entity.Property(e => e.SoldToLine5)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_5");

                entity.Property(e => e.SoldToLine6)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_6");

                entity.Property(e => e.SoldToLine7)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_7");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.UpdateUserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.AddressType)
                   .HasPrecision(5)
                   .HasColumnName("ADDR_TYPE");

                entity.Property(e => e.UserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.NotifyFirstAddress1)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .HasColumnName("NOTIFY_FIRST_ADDRESS_1");

                entity.Property(e => e.NotifyFirstAddress2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_ADDRESS_2");

                entity.Property(e => e.NotifySecondAddress1)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .HasColumnName("NOTIFY_SECOND_ADDRESS_1");

                entity.Property(e => e.NotifySecondAddress2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_ADDRESS_2");

                entity.Property(e => e.ConsigneeAddress1)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .HasColumnName("CONSIGNEE_ADDRESS_1");

                entity.Property(e => e.ConsigneeAddress2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_ADDRESS_2");

                entity.Property(e => e.SoldToAddress1)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .HasColumnName("SOLD_TO_ADDRESS_1");

                entity.Property(e => e.SoldToAddress2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_ADDRESS_2");
            });
            modelBuilder.Entity<TlCustOrderHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TL_CUST_ORDER_HIST");

                entity.HasIndex(e => e.OrderNo, "IDX1_TL_CUST_ORDER_HIST");

                entity.Property(e => e.AllowBackOrders)
                  .HasMaxLength(1)
                  .IsUnicode(false)
                  .HasColumnName("ALLOW_BACK_ORDERS");

                entity.Property(e => e.AcctDt)
                    .HasPrecision(6)
                    .HasColumnName("ACCT_DT");

                entity.Property(e => e.AddOn1Amt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("ADD_ON_1_AMT");

                entity.Property(e => e.AddOn1Cd)
                    .HasPrecision(2)
                    .HasColumnName("ADD_ON_1_CD");

                entity.Property(e => e.AddOn2Amt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("ADD_ON_2_AMT");

                entity.Property(e => e.AddOn2Cd)
                    .HasPrecision(2)
                    .HasColumnName("ADD_ON_2_CD");

                entity.Property(e => e.AddOn3Amt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("ADD_ON_3_AMT");

                entity.Property(e => e.AddOn3Cd)
                    .HasPrecision(2)
                    .HasColumnName("ADD_ON_3_CD");

                entity.Property(e => e.AgilityPoNo)
                    .HasPrecision(6)
                    .HasColumnName("AGILITY_PO_NO");

                entity.Property(e => e.ArCustNo)
                    .HasPrecision(10)
                    .HasColumnName("AR_CUST_NO");

                entity.Property(e => e.ArNo)
                    .HasPrecision(7)
                    .HasColumnName("AR_NO");

                entity.Property(e => e.BatchProcessInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("BATCH_PROCESS_IND");

                entity.Property(e => e.BillOfLadingNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("BILL_OF_LADING_NO");

                entity.Property(e => e.BillToNo)
                    .HasPrecision(10)
                    .HasColumnName("BILL_TO_NO");

                entity.Property(e => e.CancelDt)
                    .HasColumnType("DATE")
                    .HasColumnName("CANCEL_DT");

                entity.Property(e => e.ContainerChgAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("CONTAINER_CHG_AMT");

                entity.Property(e => e.ContainerGstAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("CONTAINER_GST_AMT");

                entity.Property(e => e.ContainerTaxAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("CONTAINER_TAX_AMT");

                entity.Property(e => e.ContainerText1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TEXT_1");

                entity.Property(e => e.ContainerText2)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TEXT_2");

                entity.Property(e => e.ContainerText3)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TEXT_3");

                entity.Property(e => e.ContainerText4)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TEXT_4");

                entity.Property(e => e.ContainerText5)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TEXT_5");

                entity.Property(e => e.ContainerTypeCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE_CD");

                entity.Property(e => e.CreditMemoCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CREDIT_MEMO_CD");

                entity.Property(e => e.CreditMemoReasonCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CREDIT_MEMO_REASON_CD");

                entity.Property(e => e.CurrencyCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CURRENCY_CD");

                entity.Property(e => e.CustDestCd)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("CUST_DEST_CD");

                entity.Property(e => e.CustNo)
                    .HasPrecision(10)
                    .HasColumnName("CUST_NO");

                entity.Property(e => e.CustPoNo)
                    .HasMaxLength(18)
                    .IsUnicode(false)
                    .HasColumnName("CUST_PO_NO");

                entity.Property(e => e.DestCd)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("DEST_CD");

                entity.Property(e => e.DirectShipCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("DIRECT_SHIP_CD");

                entity.Property(e => e.Discount)
                   .HasColumnType("NUMBER(5,2)")
                   .HasColumnName("DISCOUNT");

                entity.Property(e => e.EstimateInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ESTIMATE_IND");

                entity.Property(e => e.ExchangeRt)
                    .HasColumnType("NUMBER(6,4)")
                    .HasColumnName("EXCHANGE_RT");

                entity.Property(e => e.ExportIntNo)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("EXPORT_INT_NO");

                entity.Property(e => e.ExpressInvoiceInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("EXPRESS_INVOICE_IND");

                entity.Property(e => e.FullSteelRackInd)
                   .HasMaxLength(10)
                   .IsUnicode(false)
                   .HasColumnName("FULL_STEEL_RACK_IND");

                entity.Property(e => e.FinalIncoTermsCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("FINAL_INCO_TERMS_CD");

                entity.Property(e => e.FinalIncoTermsDesc)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("FINAL_INCO_TERMS_DESC");

                entity.Property(e => e.FreightAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("FREIGHT_AMT");

                entity.Property(e => e.FreightSurchargeAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("FREIGHT_SURCHARGE_AMT");

                entity.Property(e => e.FreightTypeCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("FREIGHT_TYPE_CD");

                entity.Property(e => e.GstTaxAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("GST_TAX_AMT");

                entity.Property(e => e.GstTaxPct)
                    .HasColumnType("NUMBER(5,2)")
                    .HasColumnName("GST_TAX_PCT");

                entity.Property(e => e.HoldCd)
                    .HasColumnType("NUMBER(1,0)")
                    .HasColumnName("HOLD_CD");

                entity.Property(e => e.InlandFreightAmt)
                    .HasColumnType("NUMBER(10,2)")
                    .HasColumnName("INLAND_FREIGHT_AMT");

                entity.Property(e => e.InsertDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.InterIncoTermsCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("INTER_INCO_TERMS_CD");

                entity.Property(e => e.InterIncoTermsDesc)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("INTER_INCO_TERMS_DESC");

                entity.Property(e => e.InvoiceDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INVOICE_DT");

                entity.Property(e => e.InvoiceHoldInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("INVOICE_HOLD_IND");

                entity.Property(e => e.InvoiceNo)
                    .HasPrecision(11)
                    .HasColumnName("INVOICE_NO");

                entity.Property(e => e.InvoicePdfCreateDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INVOICE_PDF_CREATE_DT");

                entity.Property(e => e.InvoicePdfFileNm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("INVOICE_PDF_FILE_NM");

                entity.Property(e => e.InvoicePdfProcDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INVOICE_PDF_PROC_DT");

                entity.Property(e => e.InvoicePrintDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INVOICE_PRINT_DT");

                entity.Property(e => e.InvoicedInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("INVOICED_IND");

                entity.Property(e => e.LastLoadDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_LOAD_DT");

                entity.Property(e => e.LastPricedDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_PRICED_DT");

                entity.Property(e => e.LastPrintDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_PRINT_DT");

                entity.Property(e => e.LastPrintErrorInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("LAST_PRINT_ERROR_IND");

                entity.Property(e => e.LastPrintErrorText)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("LAST_PRINT_ERROR_TEXT");

                entity.Property(e => e.LeadTimeDays)
                    .HasPrecision(2)
                    .HasColumnName("LEAD_TIME_DAYS");

                entity.Property(e => e.LoadNo)
                    .HasPrecision(6)
                    .HasColumnName("LOAD_NO");

                entity.Property(e => e.LocNo)
                    .HasPrecision(4)
                    .HasColumnName("LOC_NO");

                entity.Property(e => e.LockOrderCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("LOCK_ORDER_CD");

                entity.Property(e => e.MiscChgAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("MISC_CHG_AMT");

                entity.Property(e => e.OldBillToNo)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("OLD_BILL_TO_NO");

                entity.Property(e => e.OldCustNo)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("OLD_CUST_NO");

                entity.Property(e => e.OldShipToNo)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("OLD_SHIP_TO_NO");

                entity.Property(e => e.OrderDt)
                    .HasColumnType("DATE")
                    .HasColumnName("ORDER_DT");

                entity.Property(e => e.OrderNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");

                entity.Property(e => e.OrderPalletQty)
                    .HasPrecision(4)
                    .HasColumnName("ORDER_PALLET_QTY");

                entity.Property(e => e.OrderPrimeNo)
                    .HasPrecision(10)
                    .HasColumnName("ORDER_PRIME_NO");

                entity.Property(e => e.OrderSourceCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_SOURCE_CD");

                entity.Property(e => e.OrderStatusCd)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_STATUS_CD");

                entity.Property(e => e.OrderSubNo)
                    .HasPrecision(2)
                    .HasColumnName("ORDER_SUB_NO")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.OrderTakenByNm)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_TAKEN_BY_NM");

                entity.Property(e => e.OrderTypeCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_TYPE_CD");

                entity.Property(e => e.OrderUserIdNo)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_USER_ID_NO");

                entity.Property(e => e.OrigCreditMemoCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ORIG_CREDIT_MEMO_CD");

                entity.Property(e => e.OrigOrderNo)
                    .HasPrecision(10)
                    .HasColumnName("ORIG_ORDER_NO");

                entity.Property(e => e.OrderWgt)
                  .HasPrecision(10)
                  .HasColumnName("ORDER_WGT");

                //entity.Property(e => e.PackSeparateChgAmt)
                //    .HasColumnType("NUMBER(7,2)")
                //    .HasColumnName("PACK_SEPARATE_CHG_AMT");

                entity.Property(e => e.PaymtTermsCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("PAYMT_TERMS_CD");

                entity.Property(e => e.PaymtTermsDesc)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("PAYMT_TERMS_DESC");

                entity.Property(e => e.PaymtTermsPct)
                    .HasColumnType("NUMBER(4,2)")
                    .HasColumnName("PAYMT_TERMS_PCT");

                entity.Property(e => e.PreInvoiceNo)
                    .HasPrecision(11)
                    .HasColumnName("PRE_INVOICE_NO");

                entity.Property(e => e.PriceTypeCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PRICE_TYPE_CD");

                entity.Property(e => e.PricedInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PRICED_IND");

                entity.Property(e => e.ProgramId)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("PROGRAM_ID");

                entity.Property(e => e.ProgramOrderId)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("PROGRAM_ORDER_ID");

                entity.Property(e => e.PstOnGstInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PST_ON_GST_IND");

                entity.Property(e => e.ReceivedDt)
                    .HasColumnType("DATE")
                    .HasColumnName("RECEIVED_DT");

                entity.Property(e => e.RemitToAddr1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_ADDR_1");

                entity.Property(e => e.RemitToAddr2)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_ADDR_2");

                entity.Property(e => e.RemitToCityNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_CITY_NM");

                entity.Property(e => e.RemitToCountryCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_COUNTRY_CD");

                entity.Property(e => e.RemitToNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_NM");

                entity.Property(e => e.RemitToStateCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_STATE_CD");

                entity.Property(e => e.RemitToZipCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("REMIT_TO_ZIP_CD");

                entity.Property(e => e.RepackHandlingFeeAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("REPACK_HANDLING_FEE_AMT");

                entity.Property(e => e.RequestNo)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("REQUEST_NO");

                entity.Property(e => e.RetPalletCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("RET_PALLET_CD");

                entity.Property(e => e.RevealPdfCreateDt)
                    .HasColumnType("DATE")
                    .HasColumnName("REVEAL_PDF_CREATE_DT");

                entity.Property(e => e.RevealPdfFileNm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("REVEAL_PDF_FILE_NM");

                entity.Property(e => e.RoutingDesc)
                    .HasMaxLength(32)
                    .IsUnicode(false)
                    .HasColumnName("ROUTING_DESC");

                entity.Property(e => e.SalesPersonCd)
                   .HasPrecision(1)
                   .HasColumnName("SALES_PERSON_CD");

                entity.Property(e => e.SalesTaxAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("SALES_TAX_AMT");

                entity.Property(e => e.SalesTaxPct)
                    .HasColumnType("NUMBER(5,2)")
                    .HasColumnName("SALES_TAX_PCT");

                entity.Property(e => e.ShipAcctDt)
                    .HasPrecision(6)
                    .HasColumnName("SHIP_ACCT_DT");

                entity.Property(e => e.ShipDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SHIP_DT");

                entity.Property(e => e.ShipProcDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SHIP_PROC_DT");

                entity.Property(e => e.ShipToAddr1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_ADDR_1");

                entity.Property(e => e.ShipToAddr2)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_ADDR_2");

                entity.Property(e => e.ShipToAddr3)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_ADDR_3");

                entity.Property(e => e.ShipToCityNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_CITY_NM");

                entity.Property(e => e.ShipToCountryCd)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_COUNTRY_CD");

                entity.Property(e => e.ShipToCustNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_CUST_NM");

                entity.Property(e => e.ShipToNo)
                    .HasPrecision(10)
                    .HasColumnName("SHIP_TO_NO");

                entity.Property(e => e.ShipToProvinceCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_PROVINCE_CD");

                entity.Property(e => e.ShipToStateCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_STATE_CD");

                entity.Property(e => e.ShipToZipCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_ZIP_CD");

                entity.Property(e => e.SoldToAddr1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_ADDR_1");

                entity.Property(e => e.SoldToAddr2)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_ADDR_2");

                entity.Property(e => e.SoldToAddr3)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_ADDR_3");

                entity.Property(e => e.SoldToCityNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_CITY_NM");

                entity.Property(e => e.SoldToCountryCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_COUNTRY_CD");

                entity.Property(e => e.SoldToCustNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_CUST_NM");

                entity.Property(e => e.SoldToProvinceCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_PROVINCE_CD");

                entity.Property(e => e.SoldToStateCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_STATE_CD");

                entity.Property(e => e.SoldToZipCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_ZIP_CD");

                entity.Property(e => e.PhoneNo)
                   .HasPrecision(10)
                   .HasColumnName("PHONE_NO");

                entity.Property(e => e.SpclPriceInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SPCL_PRICE_IND");

                entity.Property(e => e.SysProcDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SYS_PROC_DT");

                entity.Property(e => e.TaxCd)
                   .HasPrecision(10)
                   .HasColumnName("TAX_CD");

                entity.Property(e => e.TariffChgAmt)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("TARIFF_CHG_AMT");

                entity.Property(e => e.TermsDiscPct)
                    .HasColumnType("NUMBER(5,4)")
                    .HasColumnName("TERMS_DISC_PCT");

                entity.Property(e => e.TransChgAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("TRANS_CHG_AMT");

                entity.Property(e => e.TransChgUnitAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("TRANS_CHG_UNIT_AMT");

                entity.Property(e => e.UsePriceDt)
                    .HasColumnType("DATE")
                    .HasColumnName("USE_PRICE_DT");

                entity.Property(e => e.WinsOrderPalletQty)
                    .HasPrecision(5)
                    .HasColumnName("WINS_ORDER_PALLET_QTY");
                entity.Property(e => e.RequestedDate)
                 .HasColumnType("DATE")
                 .HasColumnName("REQUESTED_DT");
                entity.Property(e => e.ScheduleTime)
                  .HasColumnType("TIMESTAMP")
                  .HasColumnName("SCHEDULE_TIME");
                entity.Property(e => e.DeliveryDt)
                  .HasColumnType("DATE")
                  .HasColumnName("DELIVERY_DT");
                entity.Property(e => e.ScheduleDt)
                  .HasColumnType("DATE")
                  .HasColumnName("SCHEDULE_DT");
                entity.Property(e => e.LoadSequence)
                  .HasPrecision(10)
                  .HasColumnName("LOAD_SEQUENCE");
                entity.Property(e => e.AimbocsProcessing)
               .HasMaxLength(1)
                   .IsUnicode(false)
               .HasColumnName("AIMBOCS_PROCESSING");
                entity.Property(e => e.PadId)
                  .HasMaxLength(5)
                   .IsUnicode(false)
                  .HasColumnName("PAD_ID");

                entity.Property(e => e.CarrierServiceLevel)
                     .HasMaxLength(50)
                     .IsUnicode(false)
                     .HasColumnName("CARRIER_SERVICE_LEVEL");

                entity.Property(e => e.ProNumber)
                     .HasMaxLength(20)
                     .IsUnicode(false)
                     .HasColumnName("PRO_NUMBER");

                entity.Property(e => e.CarrierCode)
                   .HasMaxLength(30)
                   .IsUnicode(false)
                   .HasColumnName("CARRIER_CODE");

                entity.Property(e => e.CarrierScac)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CARRIER_SCAC");

                entity.Property(e => e.SealNumber)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER");

                entity.Property(e => e.OrderPriorityInd)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_PRIORITY_IND");

                entity.Property(e => e.ExactQtyInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("EXACT_QTY_IND");

                entity.Property(e => e.OrderInformation)
                  .HasMaxLength(500)
                  .IsUnicode(false)
                  .HasColumnName("ORDER_INFORMATION");


            });
            modelBuilder.Entity<ValidParm>(entity =>
            {
                entity.HasKey(e => new { e.ParmNm, e.ParmCd });

                entity.ToTable("VALID_PARMS");

                entity.Property(e => e.ParmNm)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("PARM_NM");

                entity.Property(e => e.ParmCd)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("PARM_CD");

                entity.Property(e => e.ActiveInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ACTIVE_IND")
                    .HasDefaultValueSql("'Y'");

                entity.Property(e => e.InsertDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT")
                    .HasDefaultValueSql("sysdate");

                entity.Property(e => e.ParmDesc)
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("PARM_DESC");

                entity.Property(e => e.SortOrderNo)
                    .HasPrecision(5)
                    .HasColumnName("SORT_ORDER_NO")
                    .HasDefaultValueSql("NULL");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.UpdateUserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.UserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.HasOne(d => d.ParmNmNavigation)
                    .WithMany(p => p.ValidParms)
                    .HasForeignKey(d => d.ParmNm)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_VALID_PARMS");
            });
            modelBuilder.Entity<ValidParmsDesc>(entity =>
            {
                entity.HasKey(e => e.ParmNm);

                entity.ToTable("VALID_PARMS_DESC");

                entity.Property(e => e.ParmNm)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("PARM_NM");

                entity.Property(e => e.InsertDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT")
                    .HasDefaultValueSql("sysdate");

                entity.Property(e => e.ParmNmDesc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PARM_NM_DESC");

                entity.Property(e => e.SecureInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SECURE_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.UpdateUserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.UserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");
            });
            modelBuilder.Entity<ValidParmsStage>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("VALID_PARMS_STAGE");

                entity.Property(e => e.ActiveInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ACTIVE_IND");

                entity.Property(e => e.InsertDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.ParmCd)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("PARM_CD");

                entity.Property(e => e.ParmDesc)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("PARM_DESC");

                entity.Property(e => e.ParmNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("PARM_NM");

                entity.Property(e => e.SortOrderNo)
                    .HasPrecision(5)
                    .HasColumnName("SORT_ORDER_NO");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.UpdateUserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.UserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");
            });
            modelBuilder.Entity<TlAcre>(entity =>
            {
                entity.HasKey(e => e.ArNo);

                entity.ToTable("TL_ACRE");

                entity.Property(e => e.ArNo)
                    .HasPrecision(8)
                    .HasColumnName("AR_NO");

                entity.Property(e => e.Addr1st)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ADDR_1ST");

                entity.Property(e => e.Addr2nd)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ADDR_2ND");

                entity.Property(e => e.Addr3rd)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ADDR_3RD");

                entity.Property(e => e.ArBalanceAmt)
                    .HasColumnType("NUMBER(12,2)")
                    .HasColumnName("AR_BALANCE_AMT");

                entity.Property(e => e.ArNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("AR_NM");

                entity.Property(e => e.CanadaInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CANADA_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.CbPaymtTermsCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CB_PAYMT_TERMS_CD");

                entity.Property(e => e.CityNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CITY_NM");

                entity.Property(e => e.CountryCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("COUNTRY_CD");

                entity.Property(e => e.CreditMgrNm)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CREDIT_MGR_NM");

                entity.Property(e => e.CurrencyCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CURRENCY_CD");

                entity.Property(e => e.CurrentDueAmt)
                    .HasColumnType("NUMBER(12,2)")
                    .HasColumnName("CURRENT_DUE_AMT");

                entity.Property(e => e.FinancialGrp)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("FINANCIAL_GRP");

                entity.Property(e => e.InsertDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT")
                    .HasDefaultValueSql("sysdate");

                entity.Property(e => e.LastUpdateDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_UPDATE_DT");

                entity.Property(e => e.OverallCreditLimit)
                    .HasColumnType("NUMBER(12,2)")
                    .HasColumnName("OVERALL_CREDIT_LIMIT");

                entity.Property(e => e.PastDue130Amt)
                    .HasColumnType("NUMBER(12,2)")
                    .HasColumnName("PAST_DUE_1_30_AMT");

                entity.Property(e => e.PastDue3160Amt)
                    .HasColumnType("NUMBER(12,2)")
                    .HasColumnName("PAST_DUE_31_60_AMT");

                entity.Property(e => e.PastDue6190Amt)
                    .HasColumnType("NUMBER(12,2)")
                    .HasColumnName("PAST_DUE_61_90_AMT");

                entity.Property(e => e.PastDue91120Amt)
                    .HasColumnType("NUMBER(12,2)")
                    .HasColumnName("PAST_DUE_91_120_AMT");

                entity.Property(e => e.PastDueOver120Amt)
                    .HasColumnType("NUMBER(12,2)")
                    .HasColumnName("PAST_DUE_OVER_120_AMT");

                entity.Property(e => e.PastDueOver60Amt)
                    .HasColumnType("NUMBER(12,2)")
                    .HasColumnName("PAST_DUE_OVER_60_AMT");

                entity.Property(e => e.PastDueOver90Amt)
                    .HasColumnType("NUMBER(12,2)")
                    .HasColumnName("PAST_DUE_OVER_90_AMT");

                entity.Property(e => e.PaymtTermsCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)

                    .HasColumnName("PAYMT_TERMS_CD");

                entity.Property(e => e.PhoneNo)
                    .HasPrecision(10)
                    .HasColumnName("PHONE_NO");

                entity.Property(e => e.SentToOracleDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SENT_TO_ORACLE_DT");

                entity.Property(e => e.SentToOracleInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SENT_TO_ORACLE_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.StateCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("STATE_CD");

                entity.Property(e => e.UpdateUserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.UserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.ZipCd)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("ZIP_CD");
            });
            modelBuilder.Entity<TlCustOrderCmnt>(entity =>
            {
                entity.HasKey(e => new { e.OrderNo, e.LineNo, e.ExtraLineNo });

                entity.ToTable("TL_CUST_ORDER_CMNT");

                entity.Property(e => e.OrderNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");

                entity.Property(e => e.LineNo)
                    .HasPrecision(10)
                    .HasColumnName("LINE_NO");

                entity.Property(e => e.ExtraLineNo)
                    .HasPrecision(10)
                    .HasColumnName("EXTRA_LINE_NO");

                entity.Property(e => e.CmntText)
                    .HasMaxLength(36)
                    .IsUnicode(false)
                    .HasColumnName("CMNT_TEXT");

                entity.Property(e => e.CmntTypeCd)
                    .HasMaxLength(22)
                    .IsUnicode(false)
                    .HasColumnName("CMNT_TYPE_CD");

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.HasOne(d => d.OrderNoNavigation)
                    .WithMany(p => p.TlCustOrderCmnts)
                    .HasForeignKey(d => d.OrderNo)
                    .OnDelete(DeleteBehavior.ClientSetNull)
        .HasConstraintName("FK_TL_CUST_ORDER_CMNT");
            });
            modelBuilder.Entity<TlCustOrderPart>(entity =>
            {
                entity.HasKey(e => new { e.OrderNo, e.LineNo });

                entity.ToTable("TL_CUST_ORDER_PART");

                entity.HasIndex(e => new { e.OrderNo, e.PartUidNo }, "IDX1_TL_CUST_ORDER_PART");

                entity.HasIndex(e => e.ItemProgramOrderId, "IDX2_TL_CUST_ORDER_PART");

                entity.Property(e => e.OrderNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");

                entity.Property(e => e.LineNo)
                    .HasPrecision(5)
                    .HasColumnName("LINE_NO");

                entity.Property(e => e.ArgPartNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("ARG_PART_NO");

                entity.Property(e => e.CommentInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("COMMENT_IND");

                entity.Property(e => e.CreditMemoReasonCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CREDIT_MEMO_REASON_CD");

                entity.Property(e => e.CreditQty)
                    .HasPrecision(5)
                    .HasColumnName("CREDIT_QTY");

                entity.Property(e => e.CustPartNo)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("CUST_PART_NO");

                entity.Property(e => e.DiscCatgryCd)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("DISC_CATGRY_CD");

                entity.Property(e => e.DiscPct)
                    .HasColumnType("NUMBER(5,5)")
                    .HasColumnName("DISC_PCT");

                entity.Property(e => e.ExtraLineNo)
                    .HasPrecision(2)
                    .HasColumnName("EXTRA_LINE_NO");

                entity.Property(e => e.GstTaxAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("GST_TAX_AMT");

                entity.Property(e => e.HoldRestrictInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("HOLD_RESTRICT_IND");

                entity.Property(e => e.ItemCustDestCd)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("ITEM_CUST_DEST_CD");

                entity.Property(e => e.ItemDestCd)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("ITEM_DEST_CD");

                entity.Property(e => e.ItemPoNo)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ITEM_PO_NO");

                entity.Property(e => e.ItemProgramId)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ITEM_PROGRAM_ID");

                entity.Property(e => e.ItemProgramOrderId)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("ITEM_PROGRAM_ORDER_ID");

                entity.Property(e => e.LineCreditInd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("LINE_CREDIT_IND");

                entity.Property(e => e.LineOfBusinessCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("LINE_OF_BUSINESS_CD");

                entity.Property(e => e.MissShipCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("MISS_SHIP_CD");

                entity.Property(e => e.MissShipPartUidNo)
                    .HasPrecision(7)
                    .HasColumnName("MISS_SHIP_PART_UID_NO");

                entity.Property(e => e.MktStdCost)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("MKT_STD_COST");

                entity.Property(e => e.MoparBulkPkgAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("MOPAR_BULK_PKG_AMT");

                entity.Property(e => e.MoparFreightAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("MOPAR_FREIGHT_AMT");

                entity.Property(e => e.MoparPkgAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("MOPAR_PKG_AMT");

                entity.Property(e => e.NetPrice)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("NET_PRICE");

                entity.Property(e => e.NetPriceInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("NET_PRICE_IND");

                entity.Property(e => e.OrderQty)
                    .HasPrecision(5)
                    .HasColumnName("ORDER_QTY");

                entity.Property(e => e.OrigInterchgPartNo)
                    .HasMaxLength(22)
                    .IsUnicode(false)
                    .HasColumnName("ORIG_INTERCHG_PART_NO");

                entity.Property(e => e.OrigMissShipCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("ORIG_MISS_SHIP_CD");

                entity.Property(e => e.OrigOrderQty)
                    .HasPrecision(7)
                    .HasColumnName("ORIG_ORDER_QTY");

                entity.Property(e => e.OrigPartNo)
                    .HasMaxLength(22)
                    .IsUnicode(false)
                    .HasColumnName("ORIG_PART_NO");

                entity.Property(e => e.OrigSubPartNo)
                    .HasMaxLength(22)
                    .IsUnicode(false)
                    .HasColumnName("ORIG_SUB_PART_NO");

                entity.Property(e => e.OriginCountryCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("ORIGIN_COUNTRY_CD");

                entity.Property(e => e.PartDesc)
                    .HasMaxLength(36)
                    .IsUnicode(false)
                    .HasColumnName("PART_DESC");

                entity.Property(e => e.PartNo)
                    .HasMaxLength(22)
                    .IsUnicode(false)
                    .HasColumnName("PART_NO");

                entity.Property(e => e.PartNoFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PART_NO_FLAG");

                entity.Property(e => e.PartUidNo)
                    .HasPrecision(7)
                    .HasColumnName("PART_UID_NO");

                entity.Property(e => e.PkgTypeCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("PKG_TYPE_CD");

                entity.Property(e => e.PriceCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("PRICE_CD");

                entity.Property(e => e.PriceNo)
                    .HasPrecision(10)
                    .HasColumnName("PRICE_NO");

                entity.Property(e => e.PrismInvtCd)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("PRISM_INVT_CD");

                entity.Property(e => e.PrismPrice)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("PRISM_PRICE");

                entity.Property(e => e.RejObsCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REJ_OBS_CD");

                entity.Property(e => e.RejObsPct)
                    .HasColumnType("NUMBER(4,4)")
                    .HasColumnName("REJ_OBS_PCT");

                entity.Property(e => e.RejObsUnitAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("REJ_OBS_UNIT_AMT");

                entity.Property(e => e.ReleaseQty)
                    .HasPrecision(6)
                    .HasColumnName("RELEASE_QTY");

                entity.Property(e => e.RestrictInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("RESTRICT_IND");

                entity.Property(e => e.SalesTaxAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("SALES_TAX_AMT");

                entity.Property(e => e.SellingPrice)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("SELLING_PRICE");

                entity.Property(e => e.ShipCaseIdNo)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_CASE_ID_NO");

                entity.Property(e => e.ShipQty)
                    .HasPrecision(5)
                    .HasColumnName("SHIP_QTY");

                entity.Property(e => e.SpaPriceEffDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SPA_PRICE_EFF_DT");

                entity.Property(e => e.SpaRejObsInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SPA_REJ_OBS_IND");

                entity.Property(e => e.StdCost)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("STD_COST");

                entity.Property(e => e.TermsDiscUnitAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("TERMS_DISC_UNIT_AMT");

                entity.Property(e => e.TlPrice)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("TL_PRICE");

                entity.Property(e => e.TlPriceEffDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TL_PRICE_EFF_DT");

                entity.Property(e => e.TotShipQty)
                    .HasPrecision(5)
                    .HasColumnName("TOT_SHIP_QTY");

                entity.Property(e => e.TrademarkCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("TRADEMARK_CD");

                entity.Property(e => e.UomCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("UOM_CD");

                entity.Property(e => e.VolBreakQty)
                    .HasPrecision(5)
                    .HasColumnName("VOL_BREAK_QTY");

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.AddOnPartInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ADD_ON_PART_IND");

                entity.Property(e => e.PartFailedDueto)
                   .HasMaxLength(1)
                   .IsUnicode(false)
                   .HasColumnName("VALIDATION_ERROR_FLAG");

                entity.Property(e => e.CanPartUidNo)
                    .HasPrecision(7)
                    .HasColumnName("CAN_PART_UID_NO");

                entity.Property(e => e.CanArgPartNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("CAN_ARG_PART_NO");

                entity.HasOne(d => d.OrderNoNavigation)
                    .WithMany(p => p.TlCustOrderParts)
                    .HasForeignKey(d => d.OrderNo)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TL_CUST_ORDER_PART");
            });

            modelBuilder.Entity<TlCustOrderPartCancel>(entity =>
            {
                entity.HasKey(e => new { e.OrderNo, e.LineNo });

                entity.ToTable("TL_CUST_ORDER_PART_CANCEL");

                entity.HasIndex(e => new { e.OrderNo, e.PartUidNo }, "IDX1_TL_CUST_ORDER_PART_CANCEL");

                entity.HasIndex(e => new { e.ItemProgramOrderId, e.ItemPoNo, e.ArgPartNo }, "IDX2_TL_CUST_ORDER_PART_CANCEL");

                //entity.Property(e => e.PartCancelId)
                //    .HasPrecision(10)
                //    .HasColumnName("PART_CANCEL_ID")
                //    .HasDefaultValueSql("\"ARGMAINT\".\"PART_CANCEL_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.ArgPartNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("ARG_PART_NO");

                entity.Property(e => e.CancelDt)
                    .HasColumnType("DATE")
                    .HasColumnName("CANCEL_DT")
                    .HasDefaultValueSql("sysdate");

                entity.Property(e => e.CommentInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("COMMENT_IND");

                entity.Property(e => e.CreditMemoReasonCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CREDIT_MEMO_REASON_CD");

                entity.Property(e => e.CreditQty)
                    .HasPrecision(5)
                    .HasColumnName("CREDIT_QTY");

                entity.Property(e => e.CustPartNo)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("CUST_PART_NO");

                entity.Property(e => e.DiscCatgryCd)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("DISC_CATGRY_CD");

                entity.Property(e => e.DiscPct)
                    .HasColumnType("NUMBER(5,5)")
                    .HasColumnName("DISC_PCT");

                entity.Property(e => e.ExtraLineNo)
                    .HasPrecision(2)
                    .HasColumnName("EXTRA_LINE_NO");

                entity.Property(e => e.GstTaxAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("GST_TAX_AMT");

                entity.Property(e => e.HoldRestrictInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("HOLD_RESTRICT_IND");

                entity.Property(e => e.ItemCustDestCd)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("ITEM_CUST_DEST_CD");

                entity.Property(e => e.ItemDestCd)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("ITEM_DEST_CD");

                entity.Property(e => e.ItemPoNo)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ITEM_PO_NO");

                entity.Property(e => e.ItemProgramId)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ITEM_PROGRAM_ID");

                entity.Property(e => e.ItemProgramOrderId)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("ITEM_PROGRAM_ORDER_ID");

                entity.Property(e => e.LineCreditInd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("LINE_CREDIT_IND");

                entity.Property(e => e.LineNo)
                    .HasPrecision(5)
                    .HasColumnName("LINE_NO");

                entity.Property(e => e.LineOfBusinessCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("LINE_OF_BUSINESS_CD");

                entity.Property(e => e.MissShipCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("MISS_SHIP_CD");

                entity.Property(e => e.MissShipPartUidNo)
                    .HasPrecision(7)
                    .HasColumnName("MISS_SHIP_PART_UID_NO");

                entity.Property(e => e.MktStdCost)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("MKT_STD_COST");

                entity.Property(e => e.MoparFreightAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("MOPAR_FREIGHT_AMT");

                entity.Property(e => e.MoparPkgAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("MOPAR_PKG_AMT");

                entity.Property(e => e.NetPrice)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("NET_PRICE");

                entity.Property(e => e.NetPriceInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("NET_PRICE_IND");

                entity.Property(e => e.OrderNo)
                    .IsRequired()
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");

                entity.Property(e => e.OrderQty)
                    .HasPrecision(5)
                    .HasColumnName("ORDER_QTY");

                entity.Property(e => e.OrigInterchgPartNo)
                    .HasMaxLength(22)
                    .IsUnicode(false)
                    .HasColumnName("ORIG_INTERCHG_PART_NO");

                entity.Property(e => e.OrigMissShipCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("ORIG_MISS_SHIP_CD");

                entity.Property(e => e.OrigOrderQty)
                    .HasPrecision(7)
                    .HasColumnName("ORIG_ORDER_QTY");

                entity.Property(e => e.OrigPartNo)
                    .HasMaxLength(22)
                    .IsUnicode(false)
                    .HasColumnName("ORIG_PART_NO");

                entity.Property(e => e.OrigSubPartNo)
                    .HasMaxLength(22)
                    .IsUnicode(false)
                    .HasColumnName("ORIG_SUB_PART_NO");

                entity.Property(e => e.OriginCountryCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("ORIGIN_COUNTRY_CD");

                entity.Property(e => e.PartDesc)
                    .HasMaxLength(36)
                    .IsUnicode(false)
                    .HasColumnName("PART_DESC");

                entity.Property(e => e.PartNo)
                    .HasMaxLength(22)
                    .IsUnicode(false)
                    .HasColumnName("PART_NO");

                entity.Property(e => e.PartNoFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PART_NO_FLAG");

                entity.Property(e => e.PartUidNo)
                    .HasPrecision(7)
                    .HasColumnName("PART_UID_NO");

                entity.Property(e => e.PkgTypeCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("PKG_TYPE_CD");

                entity.Property(e => e.PriceCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("PRICE_CD");

                entity.Property(e => e.PriceNo)
                    .HasPrecision(10)
                    .HasColumnName("PRICE_NO");

                entity.Property(e => e.PrismInvtCd)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("PRISM_INVT_CD");

                entity.Property(e => e.PrismPrice)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("PRISM_PRICE");

                entity.Property(e => e.RejObsCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REJ_OBS_CD");

                entity.Property(e => e.RejObsPct)
                    .HasColumnType("NUMBER(4,4)")
                    .HasColumnName("REJ_OBS_PCT");

                entity.Property(e => e.RejObsUnitAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("REJ_OBS_UNIT_AMT");

                entity.Property(e => e.ReleaseQty)
                    .HasPrecision(6)
                    .HasColumnName("RELEASE_QTY");

                entity.Property(e => e.RestrictInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("RESTRICT_IND");

                entity.Property(e => e.SalesTaxAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("SALES_TAX_AMT");

                entity.Property(e => e.SellingPrice)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("SELLING_PRICE");

                entity.Property(e => e.ShipCaseIdNo)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_CASE_ID_NO");

                entity.Property(e => e.ShipQty)
                    .HasPrecision(5)
                    .HasColumnName("SHIP_QTY");

                entity.Property(e => e.SpaPriceEffDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SPA_PRICE_EFF_DT");

                entity.Property(e => e.SpaRejObsInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SPA_REJ_OBS_IND");

                entity.Property(e => e.StdCost)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("STD_COST");

                entity.Property(e => e.TermsDiscUnitAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("TERMS_DISC_UNIT_AMT");

                entity.Property(e => e.TlPrice)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("TL_PRICE");

                entity.Property(e => e.TlPriceEffDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TL_PRICE_EFF_DT");

                entity.Property(e => e.TotShipQty)
                    .HasPrecision(5)
                    .HasColumnName("TOT_SHIP_QTY");

                entity.Property(e => e.TrademarkCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("TRADEMARK_CD");

                entity.Property(e => e.UomCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("UOM_CD");

                entity.Property(e => e.VolBreakQty)
                    .HasPrecision(5)
                    .HasColumnName("VOL_BREAK_QTY");

                entity.Property(e => e.PartFailedDueTO)
                   .HasMaxLength(1)
                   .IsUnicode(false)
                   .HasColumnName("VALIDATION_ERROR_FLAG");

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.InsertDate)
                .HasColumnType("DATE")
                .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");


                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");
                entity.Property(e => e.MoparBulkPkgAmt)
                 .HasColumnType("NUMBER(7,2)")
                 .HasColumnName("MOPAR_BULK_PKG_AMT");
                entity.Property(e => e.BatchSendind)
                   .HasMaxLength(2)
                   .IsUnicode(false)
                   .HasColumnName("BATCH_SEND_IND");
                entity.Property(e => e.AddOnPartInd)
                   .HasMaxLength(1)
                   .IsUnicode(false)
                   .HasColumnName("ADD_ON_PART_IND");
                entity.Property(e => e.CanPartUidNo)
                    .HasPrecision(7)
                    .HasColumnName("CAN_PART_UID_NO");

                entity.Property(e => e.CanArgPartNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("CAN_ARG_PART_NO");
                entity.Property(e => e.CancelUserIdNo)
                  .HasMaxLength(7)
                   .IsUnicode(false)
                  .HasColumnName("CANCEL_USER_ID");
            });

            modelBuilder.Entity<TlSundryPart>(entity =>
            {
                entity.HasKey(e => e.PartUidNo);

                entity.ToTable("TL_SUNDRY_PART");

                entity.HasIndex(e => e.OldIntrlSundNo, "IDX1_TL_SUNDRY_PART");

                entity.HasIndex(e => e.ArgPartNo, "IDX2_TL_SUNDRY_PART");

                entity.HasIndex(e => new { e.SundryPartNo, e.MfgCd }, "U_TL_SUNDRY_PART")
                    .IsUnique();

                entity.Property(e => e.PartUidNo)
                .ValueGeneratedNever()
                    .HasPrecision(7)
                    .HasColumnName("PART_UID_NO");

                entity.Property(e => e.AdvAddInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("ADV_ADD_IND");

                entity.Property(e => e.AirFreightInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("AIR_FREIGHT_IND");

                entity.Property(e => e.ArgPartNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("ARG_PART_NO");

                entity.Property(e => e.AvailDt)
                    .HasColumnType("DATE")
                    .ValueGeneratedOnAdd()
                    .HasColumnName("AVAIL_DT");

                entity.Property(e => e.BrchOrderQty)
                    .HasPrecision(5)
                    .ValueGeneratedNever()
                    .HasColumnName("BRCH_ORDER_QTY");

                entity.Property(e => e.CanadaAvailInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("CANADA_AVAIL_IND");

                entity.Property(e => e.Carton1InsertQty)
                    .HasPrecision(3)
                    .HasColumnName("CARTON_1_INSERT_QTY");

                entity.Property(e => e.Carton1InsertUidNo)
                    .HasPrecision(7)
                    .HasColumnName("CARTON_1_INSERT_UID_NO");

                entity.Property(e => e.Carton2InsertQty)
                    .HasPrecision(3)
                    .HasColumnName("CARTON_2_INSERT_QTY");

                entity.Property(e => e.Carton2InsertUidNo)
                    .HasPrecision(7)
                    .HasColumnName("CARTON_2_INSERT_UID_NO");

                entity.Property(e => e.ConsignPartInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGN_PART_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.ConsignTypeCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGN_TYPE_CD");

                entity.Property(e => e.CustOrderQty)
                    .HasPrecision(5)
                    .HasColumnName("CUST_ORDER_QTY");

                entity.Property(e => e.DirectShipInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("DIRECT_SHIP_IND");

                entity.Property(e => e.DiscontinueDt)
                    .HasColumnType("DATE")
                    .ValueGeneratedOnAdd()
                    .HasColumnName("DISCONTINUE_DT");

                entity.Property(e => e.ForecastCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("FORECAST_CD")
                    .HasDefaultValueSql("NULL");

                entity.Property(e => e.GroundTransInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("GROUND_TRANS_IND");

                entity.Property(e => e.HazardCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("HAZARD_CD");

                entity.Property(e => e.InforInsertDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INFOR_INSERT_DT");

                entity.Property(e => e.InforItemGroupNo)
                    .HasPrecision(6)
                    .HasColumnName("INFOR_ITEM_GROUP_NO");

                entity.Property(e => e.InforMsgText)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("INFOR_MSG_TEXT");

                entity.Property(e => e.InforPartCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("INFOR_PART_CD")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.InforUpdateDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INFOR_UPDATE_DT");

                entity.Property(e => e.InitOrderQty)
                    .HasPrecision(5)
                    .HasColumnName("INIT_ORDER_QTY");

                entity.Property(e => e.InsertDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.InvalidPartDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INVALID_PART_DT");

                entity.Property(e => e.InvalidPartInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("INVALID_PART_IND");

                entity.Property(e => e.JustInTimeDelivInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("JUST_IN_TIME_DELIV_IND");

                entity.Property(e => e.LookupCatgryCd)
                    .HasPrecision(3)
                   .ValueGeneratedNever()
                    .HasColumnName("LOOKUP_CATGRY_CD");

                entity.Property(e => e.LookupTypeCd)
                    .HasPrecision(3)
                    .HasColumnName("LOOKUP_TYPE_CD");

                entity.Property(e => e.MfgCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("MFG_CD");

                entity.Property(e => e.MsdsRefNo)
                    .HasPrecision(7)
                    .HasColumnName("MSDS_REF_NO");

                entity.Property(e => e.NagsSundryPartNo)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("NAGS_SUNDRY_PART_NO");

                entity.Property(e => e.NewDt)
                    .HasColumnType("DATE")
                    .HasColumnName("NEW_DT");

                entity.Property(e => e.OldIntrlSundNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("OLD_INTRL_SUND_NO");

                entity.Property(e => e.OnHoldDt)
                    .HasColumnType("DATE")
                    .HasColumnName("ON_HOLD_DT");

                entity.Property(e => e.OnHoldInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("ON_HOLD_IND");

                entity.Property(e => e.PartDesc)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("PART_DESC");

                entity.Property(e => e.PartHeightIn)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("PART_HEIGHT_IN");

                entity.Property(e => e.PartLengthIn)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("PART_LENGTH_IN");

                entity.Property(e => e.PartStatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("PART_STATUS_CD");

                entity.Property(e => e.PartWgtLbs)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("PART_WGT_LBS");

                entity.Property(e => e.PartWidthIn)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("PART_WIDTH_IN");

                entity.Property(e => e.PendDiscDt)
                    .HasColumnType("DATE")
                    .HasColumnName("PEND_DISC_DT");

                entity.Property(e => e.PendDiscInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("PEND_DISC_IND");

                entity.Property(e => e.PendSlashUidNo)
                    .HasPrecision(7)
                    .ValueGeneratedNever()
                    .HasColumnName("PEND_SLASH_UID_NO");

                entity.Property(e => e.PendVendDirectCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("PEND_VEND_DIRECT_CD");

                entity.Property(e => e.PendVendDirectDt)
                    .HasColumnType("DATE")
                    .HasColumnName("PEND_VEND_DIRECT_DT");

                entity.Property(e => e.RestrictDistDt)
                    .HasColumnType("DATE")
                    .HasColumnName("RESTRICT_DIST_DT");

                entity.Property(e => e.RestrictDistInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("RESTRICT_DIST_IND");

                entity.Property(e => e.SlashDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SLASH_DT");

                entity.Property(e => e.StdSourceCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("STD_SOURCE_CD");

                entity.Property(e => e.SundryCatgryCd)
                    .HasPrecision(3)
                    .ValueGeneratedNever()
                    .HasColumnName("SUNDRY_CATGRY_CD");

                entity.Property(e => e.SundryPartNo)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("SUNDRY_PART_NO");

                entity.Property(e => e.SupplyPartUidNo)
                    .HasPrecision(7)
                    .ValueGeneratedNever()
                    .HasColumnName("SUPPLY_PART_UID_NO");

                entity.Property(e => e.TaxInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TAX_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.UpdateUserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.UserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.XrefPartUidNo)
                    .HasPrecision(7)
                    .HasColumnName("XREF_PART_UID_NO");
            });
            modelBuilder.Entity<TlGlassPart>(entity =>
            {
                entity.HasKey(e => e.PartUidNo);

                entity.ToTable("TL_GLASS_PART");

                entity.Property(e => e.PartUidNo)
                .ValueGeneratedNever()
                    .HasPrecision(7)
                    .HasColumnName("PART_UID_NO");

                entity.Property(e => e.ColorCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("COLOR_CD");

                entity.Property(e => e.HdweInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("HDWE_IND");

                entity.Property(e => e.MrktBrandCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("MRKT_BRAND_CD");

                entity.Property(e => e.NagsNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .ValueGeneratedNever()
                    .HasColumnName("NAGS_NO");

                entity.Property(e => e.ArgPartNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .ValueGeneratedNever()
                    .HasColumnName("ARG_PART_NO");

                entity.Property(e => e.PartStatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .ValueGeneratedNever()
                    .HasColumnName("PART_STATUS_CD");
            });
            modelBuilder.Entity<TlVendorPart>(entity =>
            {
                entity.HasKey(e => new { e.VendorCd, e.PartUidNo, e.TrademarkCd });

                entity.ToTable("TL_VENDOR_PART");

                entity.HasIndex(e => e.PartUidNo, "IDX1_TL_VENDOR_PART");

                entity.Property(e => e.VendorCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("VENDOR_CD");

                entity.Property(e => e.PartUidNo)
                    .HasPrecision(7)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("PART_UID_NO");

                entity.Property(e => e.TrademarkCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("TRADEMARK_CD");

                entity.Property(e => e.ApprovedPartDt)
                    .HasColumnType("DATE")
                    .HasColumnName("APPROVED_PART_DT");

                entity.Property(e => e.ApprovedPartInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("APPROVED_PART_IND");

                entity.Property(e => e.CountryOfOriginCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("COUNTRY_OF_ORIGIN_CD");

                entity.Property(e => e.DirectLeadTimeDays)
                    .HasPrecision(3)
                   .ValueGeneratedNever()
                    .HasColumnName("DIRECT_LEAD_TIME_DAYS");

                entity.Property(e => e.InnerPkgQty)
                    .HasPrecision(5)
                    .HasColumnName("INNER_PKG_QTY");

                entity.Property(e => e.InsertDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.LeadTimeDays)
                    .HasPrecision(3)
                    .ValueGeneratedNever()
                    .HasColumnName("LEAD_TIME_DAYS");

                entity.Property(e => e.MasterCaseQty)
                    .HasPrecision(5)
                    .HasColumnName("MASTER_CASE_QTY");

                entity.Property(e => e.MfgInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("MFG_IND");

                entity.Property(e => e.MinOrderQty)
                    .HasPrecision(5)
                    .ValueGeneratedNever()
                    .HasColumnName("MIN_ORDER_QTY");

                entity.Property(e => e.NaftaCertifiedInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("NAFTA_CERTIFIED_IND");

                entity.Property(e => e.PalletQty)
                    .HasPrecision(7)
                    .HasColumnName("PALLET_QTY");

                entity.Property(e => e.PreferenceCriterionCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PREFERENCE_CRITERION_CD");

                entity.Property(e => e.PriceMarkupCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PRICE_MARKUP_CD");

                entity.Property(e => e.PriceMarkupMult)
                    .HasColumnType("NUMBER(5,2)")
                    .HasColumnName("PRICE_MARKUP_MULT");

                entity.Property(e => e.SingleUnitQty)
                    .HasPrecision(5)
                    .HasColumnName("SINGLE_UNIT_QTY");

                entity.Property(e => e.SourcePriorityCd)
                    .HasPrecision(1)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("SOURCE_PRIORITY_CD");

                entity.Property(e => e.SpclVendorPrice)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("SPCL_VENDOR_PRICE");

                entity.Property(e => e.SpclVendorPriceDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SPCL_VENDOR_PRICE_DT");

                entity.Property(e => e.SpclVendorPriceEffDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SPCL_VENDOR_PRICE_EFF_DT");

                entity.Property(e => e.SpclVendorPriceExpDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SPCL_VENDOR_PRICE_EXP_DT");

                entity.Property(e => e.SpclVendorPriceInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SPCL_VENDOR_PRICE_IND");

                entity.Property(e => e.StdPackQty)
                    .HasPrecision(5)
                    .ValueGeneratedNever()
                    .HasColumnName("STD_PACK_QTY");

                entity.Property(e => e.TariffNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("TARIFF_NO");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.UpdateUserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.UserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.VendorOrderQty)
                    .HasPrecision(5)
                    .ValueGeneratedNever()
                    .HasColumnName("VENDOR_ORDER_QTY");

                entity.Property(e => e.VendorPartNo)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("VENDOR_PART_NO");

                entity.HasOne(d => d.VendorCdNavigation)
                    .WithMany(p => p.TlVendorParts)
                    .HasForeignKey(d => d.VendorCd)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TL_VENDOR_PART");
            });
            modelBuilder.Entity<TlCustomerRedirect>(entity =>
            {
                entity.HasKey(e => e.CustRedirectId);

                entity.ToTable("TL_CUSTOMER_REDIRECT", "TRUCKLOAD");

                entity.Property(e => e.CustRedirectId)
                    .HasPrecision(10)
                    .HasColumnName("CUST_REDIRECT_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"CUST_REDIRECT_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.RedirectName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("REDIRECT_NAME");

                entity.Property(e => e.ShipToNo)
                    .HasPrecision(10)
                    .HasColumnName("SHIP_TO_NO");

                entity.Property(e => e.TopsCode)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("TOPS_CODE");

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.RedirectAddr1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("REDIRECT_ADDR_1");

                entity.Property(e => e.RedirectCityNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("REDIRECT_CITY_NM");

                entity.Property(e => e.RedirectZipCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("REDIRECT_ZIP_CD");
            });
            modelBuilder.Entity<TlCustomerNotes>(entity =>
            {
                entity.HasKey(e => e.CustNoteId);

                entity.ToTable("TL_CUSTOMER_NOTES", "TRUCKLOAD");

                entity.Property(e => e.CustNoteId)
                    .HasPrecision(10)
                    .HasColumnName("CUST_NOTE_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"CUST_NOTE_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.DateInsert)
                    .HasColumnType("DATE")
                    .HasColumnName("DATE_INSERT");

                entity.Property(e => e.Note)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTE");

                entity.Property(e => e.NoteTypeId)
                    .HasPrecision(10)
                    .HasColumnName("NOTE_TYPE_ID");
                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.HasOne(d => d.NoteType)
                    .WithMany(p => p.TlCustomerNotes)
                    .HasForeignKey(d => d.NoteTypeId)
                    .HasConstraintName("FK_TL_CUSTOMER_NOTE_TYPE");
            });
            modelBuilder.Entity<TlCustomerNoteXref>(entity =>
            {
                entity.HasKey(e => e.CustNoteXrefId);

                entity.ToTable("TL_CUSTOMER_NOTE_XREF", "TRUCKLOAD");

                entity.Property(e => e.CustNoteXrefId)
                    .HasPrecision(10)
                    .HasColumnName("CUST_NOTE_XREF_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"CUST_NOTE_XREF_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.CustNo)
                    .HasPrecision(10)
                    .HasColumnName("CUST_NO");

                entity.Property(e => e.CustNoteId)
                    .HasPrecision(10)
                    .HasColumnName("CUST_NOTE_ID");

                entity.Property(e => e.ShipToNo)
                    .HasPrecision(10)
                    .HasColumnName("SHIP_TO_NO");

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.HasOne(d => d.CustNote)
                    .WithMany(p => p.TlCustomerNoteXrefs)
                    .HasForeignKey(d => d.CustNoteId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TL_CUSTOMER_NOTES");
            });
            modelBuilder.Entity<TlCustomerNoteType>(entity =>
            {
                entity.HasKey(e => e.NoteTypeId);

                entity.ToTable("TL_CUSTOMER_NOTE_TYPE", "TRUCKLOAD");

                entity.Property(e => e.NoteTypeId)
                    .HasPrecision(10)
                    .HasColumnName("NOTE_TYPE_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"CUST_NOTE_TYPE_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.NoteType)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("NOTE_TYPE");

                entity.Property(e => e.NoteTypeDesc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("NOTE_TYPE_DESC");


                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");
            });
            modelBuilder.Entity<TlCustomerAversion>(entity =>
            {
                entity.HasKey(e => e.CustAversionId);

                entity.ToTable("TL_CUSTOMER_AVERSION", "TRUCKLOAD");

                entity.Property(e => e.CustAversionId)
                    .HasPrecision(10)
                    .HasColumnName("CUST_AVERSION_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"CUST_AVERSION_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.ActiveStatus)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ACTIVE_STATUS");

                entity.Property(e => e.Color)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("COLOR");

                entity.Property(e => e.DotNumber)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("DOT_NUMBER");

                entity.Property(e => e.Hardware)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("HARDWARE");

                entity.Property(e => e.MarketingBrand)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("MARKETING_BRAND");

                entity.Property(e => e.NagsNo)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("NAGS_NO");

                entity.Property(e => e.NagsPrefix)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("NAGS_PREFIX");

                entity.Property(e => e.Notes)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTES");

                entity.Property(e => e.SundryMarket)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SUNDRY_MARKET");

                entity.Property(e => e.Trademark)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("TRADEMARK");

                entity.Property(e => e.Vendor)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("VENDOR");

                entity.Property(e => e.PartType)
                  .HasMaxLength(10)
                  .IsUnicode(false)
                  .HasColumnName("PART_TYPE");
                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");
            });
            modelBuilder.Entity<TlCustomerAversionXref>(entity =>
            {
                entity.HasKey(e => e.CustAversionXrefId);

                entity.ToTable("TL_CUSTOMER_AVERSION_XREF", "TRUCKLOAD");

                entity.Property(e => e.CustAversionXrefId)
                    .HasPrecision(10)
                    .HasColumnName("CUST_AVERSION_XREF_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"CUST_AVERSION_XREF_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.CustAversionId)
                    .HasPrecision(10)
                    .HasColumnName("CUST_AVERSION_ID");

                entity.Property(e => e.CustNo)
                    .HasPrecision(10)
                    .HasColumnName("CUST_NO");

                entity.Property(e => e.ShipToNo)
                    .HasPrecision(10)
                    .HasColumnName("SHIP_TO_NO");

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");
                entity.HasOne(d => d.CustAversion)
                    .WithMany(p => p.TlCustomerAversionXrefs)
                    .HasForeignKey(d => d.CustAversionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TL_CUSTOMER_AVERSION");
            });
            modelBuilder.Entity<TlState>(entity =>
            {
                entity.HasKey(e => e.StateId);

                entity.ToTable("TL_STATE", "TRUCKLOAD");

                entity.Property(e => e.StateId)
                    .HasPrecision(10)
                    .HasColumnName("STATE_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"STATE_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.CountryId)
                    .HasPrecision(10)
                    .HasColumnName("COUNTRY_ID");

                entity.Property(e => e.StateCode)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("STATE_CODE");

                entity.Property(e => e.StateNm)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("STATE_NM");

                entity.HasOne(d => d.Country)
                    .WithMany(p => p.TlStates)
                    .HasForeignKey(d => d.CountryId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TL_COUNTRY");
            });
            modelBuilder.Entity<TlCountry>(entity =>
            {
                entity.HasKey(e => e.CountryId);

                entity.ToTable("TL_COUNTRY", "TRUCKLOAD");

                entity.Property(e => e.CountryId)
                    .HasPrecision(10)
                    .HasColumnName("COUNTRY_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"COUNTRY_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.CountryCd)
                   .HasMaxLength(2)
                   .IsUnicode(false)
                   .HasColumnName("COUNTRY_CD");

                entity.Property(e => e.CountryNm)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("COUNTRY_NM");


            });
            modelBuilder.Entity<TlPrice>(entity =>
            {
                entity.HasKey(e => e.PartUidNo);

                entity.ToTable("TL_PRICE");

                entity.Property(e => e.PartUidNo)
                    .HasPrecision(10)
                    .HasColumnName("PART_UID_NO");

                entity.Property(e => e.RestrictCatagryCd)
                   .HasMaxLength(4)
                   .IsUnicode(false)
                   .HasColumnName("RESTRICT_CATGRY_CD");

                entity.Property(e => e.EffDate)
                   .HasColumnType("DATE")
                   .HasColumnName("EFF_DT");
            });
            modelBuilder.Entity<TlRestrictCatgry>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TL_RESTRICT_CATGRY");

                entity.Property(e => e.SortOrderNo)
                    .HasPrecision(3)
                    .HasColumnName("SORT_ORDER_NO");

                entity.Property(e => e.RestrictCatgryCd)
                   .HasMaxLength(4)
                   .IsUnicode(false)
                   .HasColumnName("RESTRICT_CATGRY_CD");

                entity.Property(e => e.ActiveInd)
                   .HasMaxLength(1)
                   .IsUnicode(false)
                   .HasColumnName("ACTIVE_IND");
            });

            modelBuilder.Entity<CustOpenToBuyView>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_EFF_TL_CUST_OPEN_TO_BUY");

                entity.Property(e => e.RestrictCatgryCd)
                  .HasMaxLength(4)
                  .IsUnicode(false)
                  .HasColumnName("RESTRICT_CATGRY_CD");

                entity.Property(e => e.CustNo)
                   .HasPrecision(10)
                   .HasColumnName("CUST_NO");
            });

            modelBuilder.Entity<NoCombineOrderShipto>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_TL_NO_COMBINE_ORDER_SHIP_TO");

                entity.Property(e => e.ShipToNo)
                 .HasPrecision(10)
                  .HasColumnName("SHIP_TO_NO");

                entity.Property(e => e.CustNo)
                   .HasPrecision(10)
                   .HasColumnName("CUST_NO");

                entity.Property(e => e.OldShiptoNo)
                  .HasMaxLength(8)
                  .IsUnicode(false)
                  .HasColumnName("OLD_SHIP_TO_NO");
            });
            modelBuilder.Entity<TlPartInventory>(entity =>
            {
                entity.HasKey(e => e.PartId);

                entity.ToTable("TL_PARTS_INVENTORY", "TRUCKLOAD");

                entity.Property(e => e.PartId)
                    .HasPrecision(10)
                    .HasColumnName("PART_ID");

                entity.Property(e => e.PartNumber)
                   .HasMaxLength(30)
                   .IsUnicode(false)
                   .HasColumnName("PART_NO");

                entity.Property(e => e.PartsInventory)
                    .HasPrecision(30)
                    .HasColumnName("PARTS_INVENTORY");

                entity.Property(e => e.OnHand)
                    .HasPrecision(10)
                    .HasColumnName("ON_HAND");

                entity.Property(e => e.OnOrder)
                    .HasPrecision(10)
                    .HasColumnName("ON_ORDER");

                entity.Property(e => e.Available)
                   .HasPrecision(10)
                   .HasColumnName("AVAILABLE");
            });
            modelBuilder.Entity<TLInvt>(entity =>
            {
                entity.HasKey(e => new { e.LocNo, e.PartUidNo });

                entity.ToTable("TL_INVT");

                entity.Property(e => e.PartUidNo)
                    .HasPrecision(7)
                    .HasColumnName("PART_UID_NO");

                entity.Property(e => e.OnHandQty)
                    .HasPrecision(8)
                    .HasColumnName("ON_HAND_QTY");

                entity.Property(e => e.AssignedQty)
                    .HasPrecision(8)
                    .HasColumnName("ASSIGNED_QTY");

                entity.Property(e => e.PrevAssignedQty)
                    .HasPrecision(8)
                    .HasColumnName("PREV_ASSIGNED_QTY");

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.InsertDate)
                .HasColumnType("DATE")
                .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.LocNo)
                   .HasPrecision(4)
                   .HasColumnName("LOC_NO");

                entity.Property(e => e.WinsOnHandQty)
                  .HasPrecision(8)
                  .HasColumnName("WINS_ON_HOLD_QTY");
            });
            modelBuilder.Entity<TlCustOrderHist>().ToTable("TL_CUST_ORDER_HIST");

            modelBuilder.HasSequence("JJ_TL_CB_BOL_SEQ_NO").IsCyclic();
            modelBuilder.HasSequence("MO_SEQ_NO");

            modelBuilder.HasSequence("PGW_CUSTOMER_ID_SEQ_NO");

            modelBuilder.HasSequence("PLSQL_PROFILER_RUNNUMBER");

            modelBuilder.HasSequence("QU_ERR_CONTEXT_SEQ");

            modelBuilder.HasSequence("QU_ERR_INSTANCE_SEQ");

            modelBuilder.HasSequence("QU_ERROR_SEQ");

            modelBuilder.HasSequence("QU_LOG_SEQ");

            modelBuilder.HasSequence("SQLN_PROF_NUMBER");

            modelBuilder.HasSequence("TL_CB_BOL_SEQ_NO").IsCyclic();

            modelBuilder.HasSequence("TL_MBTICKET_SEQ_NO").IsCyclic();

            modelBuilder.HasSequence("TL_MENU_ID_SEQ_NO");

            modelBuilder.HasSequence("TL_MERCEDESASNID_SEQ_NO").IsCyclic();

            modelBuilder.HasSequence("TL_MOPORDER_SEQ_NO").IsCyclic();

            modelBuilder.HasSequence("TL_NAGS_UPLOAD_LIST_SEQ_NO");

            modelBuilder.HasSequence("TL_PART_UID_SEQ_NO");

            modelBuilder.HasSequence("TL_PO_LOG_SEQ").IsCyclic();

            modelBuilder.HasSequence("TL_PRICE_LIST_ID_SEQ_NO");

            modelBuilder.HasSequence("TL_PRICE_SEQ_NO");

            modelBuilder.HasSequence("TL_RELPART_LIST_ID_SEQ_NO").IsCyclic();

            modelBuilder.HasSequence("TL_SDI_XREF_SEQ_NO");

            modelBuilder.HasSequence("TL_SEED_1260_SEQ_NO");

            modelBuilder.HasSequence("TL_SPA_SET_ID_SEQ_NO");

            modelBuilder.HasSequence("TL_STDCOST_LIST_ID_SEQ_NO");

            modelBuilder.HasSequence("TL_XINYI_SHIP_SEQ_NO").IsCyclic();

            modelBuilder.Entity<OrderHeaderHistory>(entity =>
            {
                entity.HasKey(e => e.OrderId)
                    .HasName("ORDER_HEADER_HISTORY_PK");

                entity.ToTable("ORDER_HEADER_HISTORY", "AIM");

                entity.HasIndex(e => e.ArgTlId, "OHH_ARG_TL_ID");

                entity.Property(e => e.OrderId)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_ID");

                entity.Property(e => e.ArgBolId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("ARG_BOL_ID");

                entity.Property(e => e.ArgTlId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("ARG_TL_ID");

                entity.Property(e => e.BocsLamiPallets)
                    .HasPrecision(3)
                    .HasColumnName("BOCS_LAMI_PALLETS");

                entity.Property(e => e.BocsTempPallets)
                    .HasPrecision(3)
                    .HasColumnName("BOCS_TEMP_PALLETS");

                entity.Property(e => e.BolId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("BOL_ID");

                entity.Property(e => e.CcPieces)
                    .HasPrecision(5)
                    .HasColumnName("CC_PIECES");

                entity.Property(e => e.CustomerOrderId)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("CUSTOMER_ORDER_ID");

                entity.Property(e => e.EnPieces)
                    .HasPrecision(5)
                    .HasColumnName("EN_PIECES");

                entity.Property(e => e.EnvelopeCount)
                    .HasPrecision(5)
                    .HasColumnName("ENVELOPE_COUNT");

                entity.Property(e => e.FpPieces)
                    .HasPrecision(5)
                    .HasColumnName("FP_PIECES");

                entity.Property(e => e.FullPalletCount)
                    .HasPrecision(3)
                    .HasColumnName("FULL_PALLET_COUNT");

                entity.Property(e => e.LamiPackDown)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("LAMI_PACK_DOWN");

                entity.Property(e => e.LamiRepack)
                    .HasPrecision(5)
                    .HasColumnName("LAMI_REPACK");

                entity.Property(e => e.LoadPosition)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("LOAD_POSITION");

                entity.Property(e => e.OrderDate)
                    .HasColumnType("DATE")
                    .HasColumnName("ORDER_DATE");

                entity.Property(e => e.OrderTypeCode)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_TYPE_CODE");

                entity.Property(e => e.OrderWeight)
                    .HasPrecision(10)
                    .HasColumnName("ORDER_WEIGHT");

                entity.Property(e => e.PackingMaterialPallets)
                    .HasPrecision(5)
                    .HasColumnName("PACKING_MATERIAL_PALLETS");

                entity.Property(e => e.PalletOverfill)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PALLET_OVERFILL");

                entity.Property(e => e.ParentOrderId)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("PARENT_ORDER_ID");

                entity.Property(e => e.ProgramDestCode)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("PROGRAM_DEST_CODE");

                entity.Property(e => e.ProgramFinalDestCode)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("PROGRAM_FINAL_DEST_CODE");

                entity.Property(e => e.ProgramId)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("PROGRAM_ID");

                entity.Property(e => e.ProgramOrderId)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("PROGRAM_ORDER_ID");

                entity.Property(e => e.SchedShipDate)
                    .HasColumnType("DATE")
                    .HasColumnName("SCHED_SHIP_DATE");

                entity.Property(e => e.ShipToId)
                    .IsRequired()
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_ID");

                entity.Property(e => e.SundRepack)
                    .HasPrecision(5)
                    .HasColumnName("SUND_REPACK");

                entity.Property(e => e.SundryPallets)
                    .HasPrecision(3)
                    .HasColumnName("SUNDRY_PALLETS");

                entity.Property(e => e.TempPackDown)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TEMP_PACK_DOWN");

                entity.Property(e => e.TempRepack)
                    .HasPrecision(5)
                    .HasColumnName("TEMP_REPACK");

                entity.Property(e => e.TopStackCount)
                    .HasPrecision(2)
                    .HasColumnName("TOP_STACK_COUNT");

                entity.Property(e => e.WeightOverfill)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("WEIGHT_OVERFILL");

                entity.Property(e => e.YellowBoxCount)
                    .HasPrecision(3)
                    .HasColumnName("YELLOW_BOX_COUNT");
            });
            modelBuilder.Entity<TlCustOrderPartHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TL_CUST_ORDER_PART_HIST");

                entity.HasIndex(e => new { e.OrderNo, e.LineNo }, "IDX1_TL_CUST_ORDER_PART_HIST");

                entity.HasIndex(e => new { e.OrderNo, e.PartUidNo }, "IDX2_TL_CUST_ORDER_PART_HIST");

                entity.Property(e => e.ArgPartNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("ARG_PART_NO");

                entity.Property(e => e.CommentInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("COMMENT_IND");

                entity.Property(e => e.CreditMemoReasonCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CREDIT_MEMO_REASON_CD");

                entity.Property(e => e.CreditQty)
                    .HasPrecision(5)
                    .HasColumnName("CREDIT_QTY");

                entity.Property(e => e.CustPartNo)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("CUST_PART_NO");

                entity.Property(e => e.DiscCatgryCd)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("DISC_CATGRY_CD");

                entity.Property(e => e.DiscPct)
                    .HasColumnType("NUMBER(5,5)")
                    .HasColumnName("DISC_PCT");

                entity.Property(e => e.ExtraLineNo)
                    .HasPrecision(2)
                    .HasColumnName("EXTRA_LINE_NO");

                entity.Property(e => e.GstTaxAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("GST_TAX_AMT");

                entity.Property(e => e.HoldRestrictInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("HOLD_RESTRICT_IND");

                entity.Property(e => e.ItemCustDestCd)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("ITEM_CUST_DEST_CD");

                entity.Property(e => e.ItemDestCd)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("ITEM_DEST_CD");

                entity.Property(e => e.ItemPoNo)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ITEM_PO_NO");

                entity.Property(e => e.ItemProgramId)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ITEM_PROGRAM_ID");

                entity.Property(e => e.ItemProgramOrderId)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("ITEM_PROGRAM_ORDER_ID");

                entity.Property(e => e.LineCreditInd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("LINE_CREDIT_IND");

                entity.Property(e => e.LineNo)
                    .HasPrecision(5)
                    .HasColumnName("LINE_NO");

                entity.Property(e => e.LineOfBusinessCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("LINE_OF_BUSINESS_CD");

                entity.Property(e => e.MissShipCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("MISS_SHIP_CD");

                entity.Property(e => e.MissShipPartUidNo)
                    .HasPrecision(7)
                    .HasColumnName("MISS_SHIP_PART_UID_NO");

                entity.Property(e => e.MktStdCost)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("MKT_STD_COST");

                entity.Property(e => e.MoparBulkPkgAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("MOPAR_BULK_PKG_AMT");

                entity.Property(e => e.MoparFreightAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("MOPAR_FREIGHT_AMT");

                entity.Property(e => e.MoparPkgAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("MOPAR_PKG_AMT");

                entity.Property(e => e.NetPrice)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("NET_PRICE");

                entity.Property(e => e.NetPriceInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("NET_PRICE_IND");

                entity.Property(e => e.OrderNo)
                    .IsRequired()
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");

                entity.Property(e => e.OrderQty)
                    .HasPrecision(5)
                    .HasColumnName("ORDER_QTY");

                entity.Property(e => e.OrigInterchgPartNo)
                    .HasMaxLength(22)
                    .IsUnicode(false)
                    .HasColumnName("ORIG_INTERCHG_PART_NO");

                entity.Property(e => e.OrigMissShipCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("ORIG_MISS_SHIP_CD");

                entity.Property(e => e.OrigOrderQty)
                    .HasPrecision(7)
                    .HasColumnName("ORIG_ORDER_QTY");

                entity.Property(e => e.OrigPartNo)
                    .HasMaxLength(22)
                    .IsUnicode(false)
                    .HasColumnName("ORIG_PART_NO");

                entity.Property(e => e.OrigSubPartNo)
                    .HasMaxLength(22)
                    .IsUnicode(false)
                    .HasColumnName("ORIG_SUB_PART_NO");

                entity.Property(e => e.OriginCountryCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("ORIGIN_COUNTRY_CD");

                entity.Property(e => e.PartDesc)
                    .HasMaxLength(36)
                    .IsUnicode(false)
                    .HasColumnName("PART_DESC");

                entity.Property(e => e.PartNo)
                    .HasMaxLength(22)
                    .IsUnicode(false)
                    .HasColumnName("PART_NO");

                entity.Property(e => e.PartNoFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PART_NO_FLAG");

                entity.Property(e => e.PartUidNo)
                    .HasPrecision(7)
                    .HasColumnName("PART_UID_NO");

                entity.Property(e => e.PkgTypeCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("PKG_TYPE_CD");

                entity.Property(e => e.PriceCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("PRICE_CD");

                entity.Property(e => e.PriceNo)
                    .HasPrecision(10)
                    .HasColumnName("PRICE_NO");

                entity.Property(e => e.PrismInvtCd)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("PRISM_INVT_CD");

                entity.Property(e => e.PrismPrice)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("PRISM_PRICE");

                entity.Property(e => e.RejObsCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REJ_OBS_CD");

                entity.Property(e => e.RejObsPct)
                    .HasColumnType("NUMBER(4,4)")
                    .HasColumnName("REJ_OBS_PCT");

                entity.Property(e => e.RejObsUnitAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("REJ_OBS_UNIT_AMT");

                entity.Property(e => e.ReleaseQty)
                    .HasPrecision(6)
                    .HasColumnName("RELEASE_QTY");

                entity.Property(e => e.RestrictInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("RESTRICT_IND");

                entity.Property(e => e.SalesTaxAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("SALES_TAX_AMT");

                entity.Property(e => e.SellingPrice)
                    .HasColumnType("NUMBER(8,2)")
                    .HasColumnName("SELLING_PRICE");

                entity.Property(e => e.ShipCaseIdNo)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_CASE_ID_NO");

                entity.Property(e => e.ShipQty)
                    .HasPrecision(5)
                    .HasColumnName("SHIP_QTY");

                entity.Property(e => e.SpaPriceEffDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SPA_PRICE_EFF_DT");

                entity.Property(e => e.SpaRejObsInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SPA_REJ_OBS_IND");

                entity.Property(e => e.StdCost)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("STD_COST");

                entity.Property(e => e.TermsDiscUnitAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("TERMS_DISC_UNIT_AMT");

                entity.Property(e => e.TlPrice)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("TL_PRICE");

                entity.Property(e => e.TlPriceEffDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TL_PRICE_EFF_DT");

                entity.Property(e => e.TotShipQty)
                    .HasPrecision(5)
                    .HasColumnName("TOT_SHIP_QTY");

                entity.Property(e => e.TrademarkCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("TRADEMARK_CD");

                entity.Property(e => e.UomCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("UOM_CD");

                entity.Property(e => e.VolBreakQty)
                    .HasPrecision(5)
                    .HasColumnName("VOL_BREAK_QTY");

                entity.Property(e => e.PartFailedDueto)
                   .HasMaxLength(1)
                   .IsUnicode(false)
                   .HasColumnName("VALIDATION_ERROR_FLAG");
                entity.Property(e => e.BatchSendind)
             .HasMaxLength(2)
             .IsUnicode(false)
             .HasColumnName("BATCH_SEND_IND");
                entity.Property(e => e.AddOnPartInd)
                   .HasMaxLength(1)
                   .IsUnicode(false)
                   .HasColumnName("ADD_ON_PART_IND");
            });
            modelBuilder.Entity<OrderHeader>(entity =>
            {
                entity.HasKey(e => e.OrderId)
                    .HasName("ORDER_HEADER_PK");

                entity.ToTable("ORDER_HEADER", "AIM");

                entity.Property(e => e.OrderId)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_ID");

                entity.Property(e => e.ArgBolId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("ARG_BOL_ID");

                entity.Property(e => e.ArgTlId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("ARG_TL_ID");

                entity.Property(e => e.BocsLamiPallets)
                    .HasPrecision(3)
                    .HasColumnName("BOCS_LAMI_PALLETS");

                entity.Property(e => e.BocsTempPallets)
                    .HasPrecision(3)
                    .HasColumnName("BOCS_TEMP_PALLETS");

                entity.Property(e => e.BolId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("BOL_ID");

                entity.Property(e => e.CcPieces)
                    .HasPrecision(5)
                    .HasColumnName("CC_PIECES");

                entity.Property(e => e.CustomerOrderId)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("CUSTOMER_ORDER_ID");

                entity.Property(e => e.EnPieces)
                    .HasPrecision(5)
                    .HasColumnName("EN_PIECES");

                entity.Property(e => e.EnvelopeCount)
                    .HasPrecision(5)
                    .HasColumnName("ENVELOPE_COUNT");

                entity.Property(e => e.FpPieces)
                    .HasPrecision(5)
                    .HasColumnName("FP_PIECES");

                entity.Property(e => e.FullPalletCount)
                    .HasPrecision(3)
                    .HasColumnName("FULL_PALLET_COUNT");

                entity.Property(e => e.LamiPackDown)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("LAMI_PACK_DOWN");

                entity.Property(e => e.LamiRepack)
                    .HasPrecision(5)
                    .HasColumnName("LAMI_REPACK");

                entity.Property(e => e.LoadPosition)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("LOAD_POSITION");

                entity.Property(e => e.OrderDate)
                    .HasColumnType("DATE")
                    .HasColumnName("ORDER_DATE");

                entity.Property(e => e.OrderTypeCode)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_TYPE_CODE");

                entity.Property(e => e.OrderWeight)
                    .HasPrecision(10)
                    .HasColumnName("ORDER_WEIGHT");

                entity.Property(e => e.PackingMaterialPallets)
                    .HasPrecision(5)
                    .HasColumnName("PACKING_MATERIAL_PALLETS");

                entity.Property(e => e.PalletOverfill)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PALLET_OVERFILL");

                entity.Property(e => e.ParentOrderId)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("PARENT_ORDER_ID");

                entity.Property(e => e.ProgramDestCode)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("PROGRAM_DEST_CODE");

                entity.Property(e => e.ProgramFinalDestCode)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("PROGRAM_FINAL_DEST_CODE");

                entity.Property(e => e.ProgramId)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("PROGRAM_ID");

                entity.Property(e => e.ProgramOrderId)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("PROGRAM_ORDER_ID");

                entity.Property(e => e.SchedShipDate)
                    .HasColumnType("DATE")
                    .HasColumnName("SCHED_SHIP_DATE");

                entity.Property(e => e.ShipToId)
                    .IsRequired()
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_ID");

                entity.Property(e => e.SundRepack)
                    .HasPrecision(5)
                    .HasColumnName("SUND_REPACK");

                entity.Property(e => e.SundryPallets)
                    .HasPrecision(3)
                    .HasColumnName("SUNDRY_PALLETS");

                entity.Property(e => e.TempPackDown)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TEMP_PACK_DOWN");

                entity.Property(e => e.TempRepack)
                    .HasPrecision(5)
                    .HasColumnName("TEMP_REPACK");

                entity.Property(e => e.TopStackCount)
                    .HasPrecision(2)
                    .HasColumnName("TOP_STACK_COUNT");

                entity.Property(e => e.WeightOverfill)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("WEIGHT_OVERFILL");

                entity.Property(e => e.YellowBoxCount)
                    .HasPrecision(3)
                    .HasColumnName("YELLOW_BOX_COUNT");
            });

            modelBuilder.HasSequence("MICROSOFTSEQDTPROPERTIES", "AIM");

            modelBuilder.Entity<TlLoad>(entity =>
            {
                entity.HasKey(e => e.LoadNo);

                entity.ToTable("TL_LOAD", "TRUCKLOAD");

                entity.Property(e => e.ActiveInd)
                  .HasMaxLength(1)
                  .IsUnicode(false)
                  .HasColumnName("ACTIVE_IND");

                entity.Property(e => e.LoadNo)
                    .HasPrecision(10)
                    .HasColumnName("LOAD_NO")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"LOAD_NO_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.LoadCcartonPallets)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_CCARTON_PALLETS");

                entity.Property(e => e.LoadCcartonPieces)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_CCARTON_PIECES");

                entity.Property(e => e.LoadEnvelopPieces)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_ENVELOP_PIECES");

                entity.Property(e => e.LoadFullPalletPallets)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_FULL_PALLET_PALLETS");

                entity.Property(e => e.LoadFullPalletPieces)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_FULL_PALLET_PIECES");

                entity.Property(e => e.LoadLamiRepackPallets)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_LAMI_REPACK_PALLETS");

                entity.Property(e => e.LoadLamiRepackPieces)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_LAMI_REPACK_PIECES");

                entity.Property(e => e.LoadMaxPallets)
                    .HasPrecision(10)
                    .HasColumnName("LOAD_MAX_PALLETS");

                entity.Property(e => e.LoadMaxWgt)
                    .HasPrecision(10)
                    .HasColumnName("LOAD_MAX_WGT");

                entity.Property(e => e.LoadPallets)
                    .HasPrecision(10)
                    .HasColumnName("LOAD_PALLETS");

                entity.Property(e => e.LoadSundryRepackPallets)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_SUNDRY_REPACK_PALLETS");

                entity.Property(e => e.LoadSundryRepackPieces)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_SUNDRY_REPACK_PIECES");

                entity.Property(e => e.LoadTempRepackPallets)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_TEMP_REPACK_PALLETS");

                entity.Property(e => e.LoadTempRepackPieces)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_TEMP_REPACK_PIECES");

                entity.Property(e => e.LoadTopStockCnt)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_TOP_STOCK_CNT");

                entity.Property(e => e.LoadWt)
                    .HasPrecision(10)
                    .HasColumnName("LOAD_WT");

                entity.Property(e => e.LoadYellowPallets)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_YELLOW_PALLETS");

                entity.Property(e => e.LoadEnvelopPallets)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_ENVELOP_PALLETS");

                entity.Property(e => e.RouteNumber)
                    .HasColumnType("NUMBER(10)")
                    .HasColumnName("ROUTE_NUMBER");

                //entity.Property(e => e.LoadSeq)
                //    .HasColumnType("NUMBER(10)")
                //    .HasColumnName("LOAD_SEQ");

                entity.Property(e => e.Carrier)
                 .HasMaxLength(10)
                 .IsUnicode(false)
                 .HasColumnName("CARRIER");

                entity.Property(e => e.BookingNo)
                 .HasMaxLength(10)
                 .IsUnicode(false)
                 .HasColumnName("BOOKING_NO");

                entity.Property(e => e.ArrivalTime)
                    .HasPrecision(6)
                    .HasColumnName("ARRIVAL_TIME")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP ");

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");
            });
            modelBuilder.Entity<TlCustOrderCmntHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TL_CUST_ORDER_CMNT_HIST");

                entity.HasIndex(e => new { e.OrderNo, e.LineNo }, "IDX1_TL_CUST_ORDER_CMNT_HIST");

                entity.Property(e => e.CmntText)
                    .HasMaxLength(36)
                    .IsUnicode(false)
                    .HasColumnName("CMNT_TEXT");

                entity.Property(e => e.CmntTypeCd)
                    .HasMaxLength(22)
                    .IsUnicode(false)
                    .HasColumnName("CMNT_TYPE_CD");

                entity.Property(e => e.ExtraLineNo)
                    .HasPrecision(2)
                    .HasColumnName("EXTRA_LINE_NO");

                entity.Property(e => e.LineNo)
                    .HasPrecision(5)
                    .HasColumnName("LINE_NO");

                entity.Property(e => e.OrderNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");
            });

            modelBuilder.Entity<Zipcode>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("ZIPCODE", "ARG2000");

                entity.Property(e => e.CityCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CITY_CD");

                entity.Property(e => e.CityNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CITY_NM");

                entity.Property(e => e.CountryCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("COUNTRY_CD");

                entity.Property(e => e.StateCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("STATE_CD");

                entity.Property(e => e.ZipCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ZIP_CD");
            });

            modelBuilder.Entity<Zipcode>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("ZIPCODE", "ARG2000");

                entity.Property(e => e.CityCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CITY_CD");

                entity.Property(e => e.CityNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CITY_NM");

                entity.Property(e => e.CountryCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("COUNTRY_CD");

                entity.Property(e => e.StateCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("STATE_CD");

                entity.Property(e => e.ZipCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ZIP_CD");
            });
            modelBuilder.Entity<TlPriceType>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TL_PRICE_TYPE");

                entity.Property(e => e.InsertDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT")
                    .HasDefaultValueSql("sysdate");

                entity.Property(e => e.PriceTypeCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PRICE_TYPE_CD");

                entity.Property(e => e.PriceTypeDesc)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("PRICE_TYPE_DESC");

                entity.Property(e => e.PriceTypeShortDesc)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("PRICE_TYPE_SHORT_DESC");

                entity.Property(e => e.RestrictSearchInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("RESTRICT_SEARCH_IND");

                entity.Property(e => e.SortOrderNo)
                    .HasPrecision(2)
                    .HasColumnName("SORT_ORDER_NO");

                entity.Property(e => e.ValidationOrderNo)
                    .HasPrecision(2)
                    .HasColumnName("VALIDATION_ORDER_NO");
            });

            modelBuilder.Entity<ArgPartMaster>(entity =>
            {
                entity.HasKey(e => e.PartUidNo);

                entity.ToTable("ARG_PART_MASTER");

                entity.HasIndex(e => e.AgilityItemUidNo, "IDX1_ARG_PART_MASTER");

                entity.HasIndex(e => e.BaseCatgryCd, "IDX2_ARG_PART_MASTER");

                entity.HasIndex(e => e.WinsPartNo, "IDX3_ARG_PART_MASTER");

                entity.HasIndex(e => e.ArgPartNo, "U_ARG_PART_MASTER")
                    .IsUnique();

                entity.Property(e => e.PartUidNo)
                    .HasPrecision(7)
                    .HasColumnName("PART_UID_NO");

                entity.Property(e => e.AgilityCatgryCd)
                    .HasPrecision(3)
                    .HasColumnName("AGILITY_CATGRY_CD");

                entity.Property(e => e.AgilityItemUidNo)
                    .HasPrecision(6)
                    .HasColumnName("AGILITY_ITEM_UID_NO");

                entity.Property(e => e.ArgPartNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("ARG_PART_NO");

                entity.Property(e => e.BaseCatgryCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("BASE_CATGRY_CD");

                entity.Property(e => e.ConsignPartInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGN_PART_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.ConsignTypeCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGN_TYPE_CD");

                entity.Property(e => e.CostRestrictCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("COST_RESTRICT_CD");

                entity.Property(e => e.InsertDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.OnHoldInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ON_HOLD_IND")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.PalletQty)
                    .HasPrecision(6)
                    .HasColumnName("PALLET_QTY");

                entity.Property(e => e.PartCatgryCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PART_CATGRY_CD");

                entity.Property(e => e.PartDesc)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("PART_DESC");

                entity.Property(e => e.PartGroupCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PART_GROUP_CD");

                entity.Property(e => e.PartStatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PART_STATUS_CD");

                entity.Property(e => e.SupplyArgPartNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("SUPPLY_ARG_PART_NO");

                entity.Property(e => e.SupplyPartUidNo)
                    .HasPrecision(7)
                    .HasColumnName("SUPPLY_PART_UID_NO");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.UpdateUserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.UserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.WinsPartNo)
                    .HasPrecision(6)
                    .HasColumnName("WINS_PART_NO");
            });
            modelBuilder.Entity<TlCustOrderExport>(entity =>
            {
                entity.HasKey(e => e.OrderNo);

                entity.ToTable("TL_CUST_ORDER_EXPORT", "TRUCKLOAD");

                entity.Property(e => e.OrderNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");

                entity.Property(e => e.ConsigneeLine1)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_1");

                entity.Property(e => e.ConsigneeLine2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_2");

                entity.Property(e => e.ConsigneeLine3)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_3");

                entity.Property(e => e.ConsigneeLine4)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_4");

                entity.Property(e => e.ConsigneeLine5)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_5");

                entity.Property(e => e.ConsigneeLine6)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_6");

                entity.Property(e => e.ConsigneeLine7)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_7");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE");

                entity.Property(e => e.ExportShipToCityNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("EXPORT_SHIP_TO_CITY_NM");

                entity.Property(e => e.ExportShipToCountryCd)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("EXPORT_SHIP_TO_COUNTRY_CD");

                entity.Property(e => e.ExportShipToStateCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("EXPORT_SHIP_TO_STATE_CD");

                entity.Property(e => e.FinalIncoterm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("FINAL_INCOTERM");

                entity.Property(e => e.FinalIncotermDesc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FINAL_INCOTERM_DESC");

                entity.Property(e => e.FreightPayment)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("FREIGHT_PAYMENT");

                entity.Property(e => e.IntIncoterm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("INT_INCOTERM");

                entity.Property(e => e.IntIncotermDesc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("INT_INCOTERM_DESC");

                entity.Property(e => e.NotifyFirstLine1)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_1");

                entity.Property(e => e.NotifyFirstLine2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_2");

                entity.Property(e => e.NotifyFirstLine3)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_3");

                entity.Property(e => e.NotifyFirstLine4)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_4");

                entity.Property(e => e.NotifyFirstLine5)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_5");

                entity.Property(e => e.NotifyFirstLine6)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_6");

                entity.Property(e => e.NotifyFirstLine7)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_7");

                entity.Property(e => e.NotifySecondLine1)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_1");

                entity.Property(e => e.NotifySecondLine2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_2");

                entity.Property(e => e.NotifySecondLine3)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_3");

                entity.Property(e => e.NotifySecondLine4)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_4");

                entity.Property(e => e.NotifySecondLine5)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_5");

                entity.Property(e => e.NotifySecondLine6)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_6");

                entity.Property(e => e.NotifySecondLine7)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_7");

                entity.Property(e => e.ShipToNo)
                    .HasPrecision(10)
                    .HasColumnName("SHIP_TO_NO");

                entity.Property(e => e.ShippingContainer1)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SHIPPING_CONTAINER_1");

                entity.Property(e => e.ShippingContainer2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SHIPPING_CONTAINER_2");

                entity.Property(e => e.ShippingContainer3)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SHIPPING_CONTAINER_3");

                entity.Property(e => e.ShippingContainer4)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SHIPPING_CONTAINER_4");

                entity.Property(e => e.ShippingContainer5)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SHIPPING_CONTAINER_5");

                entity.Property(e => e.SoldToLine1)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_1");

                entity.Property(e => e.SoldToLine2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_2");

                entity.Property(e => e.SoldToLine3)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_3");

                entity.Property(e => e.SoldToLine4)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_4");

                entity.Property(e => e.SoldToLine5)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_5");

                entity.Property(e => e.SoldToLine6)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_6");

                entity.Property(e => e.SoldToLine7)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_7");

                entity.Property(e => e.NotifyFirstAddress1)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .HasColumnName("NOTIFY_FIRST_ADDRESS_1");

                entity.Property(e => e.NotifyFirstAddress2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_ADDRESS_2");

                entity.Property(e => e.NotifySecondAddress1)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .HasColumnName("NOTIFY_SECOND_ADDRESS_1");

                entity.Property(e => e.NotifySecondAddress2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_ADDRESS_2");

                entity.Property(e => e.ConsigneeAddress1)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .HasColumnName("CONSIGNEE_ADDRESS_1");

                entity.Property(e => e.ConsigneeAddress2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_ADDRESS_2");

                entity.Property(e => e.SoldToAddress1)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .HasColumnName("SOLD_TO_ADDRESS_1");

                entity.Property(e => e.SoldToAddress2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_ADDRESS_2");

                entity.Property(e => e.ActiveInd)
                  .HasMaxLength(1)
                  .IsUnicode(false)
                  .HasColumnName("ACTIVE_IND");

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.InvoiceSpclCmnts)
                   .HasMaxLength(200)
                   .IsUnicode(false)
                   .HasColumnName("INVOICE_SPCL_CMNTS");
            });
            modelBuilder.Entity<TlCustOrderExportHist>(entity =>
            {
                entity.HasKey(e => e.OrderNo);

                entity.ToTable("TL_CUST_ORDER_EXPORT_HIST", "TRUCKLOAD");

                entity.Property(e => e.OrderNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");

                entity.Property(e => e.ConsigneeLine1)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_1");

                entity.Property(e => e.ConsigneeLine2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_2");

                entity.Property(e => e.ConsigneeLine3)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_3");

                entity.Property(e => e.ConsigneeLine4)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_4");

                entity.Property(e => e.ConsigneeLine5)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_5");

                entity.Property(e => e.ConsigneeLine6)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_6");

                entity.Property(e => e.ConsigneeLine7)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_LINE_7");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE");

                entity.Property(e => e.ExportShipToCityNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("EXPORT_SHIP_TO_CITY_NM");

                entity.Property(e => e.ExportShipToCountryCd)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("EXPORT_SHIP_TO_COUNTRY_CD");

                entity.Property(e => e.ExportShipToStateCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("EXPORT_SHIP_TO_STATE_CD");

                entity.Property(e => e.FinalIncoterm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("FINAL_INCOTERM");

                entity.Property(e => e.FinalIncotermDesc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FINAL_INCOTERM_DESC");

                entity.Property(e => e.FreightPayment)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("FREIGHT_PAYMENT");

                entity.Property(e => e.IntIncoterm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("INT_INCOTERM");

                entity.Property(e => e.IntIncotermDesc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("INT_INCOTERM_DESC");

                entity.Property(e => e.NotifyFirstLine1)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_1");

                entity.Property(e => e.NotifyFirstLine2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_2");

                entity.Property(e => e.NotifyFirstLine3)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_3");

                entity.Property(e => e.NotifyFirstLine4)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_4");

                entity.Property(e => e.NotifyFirstLine5)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_5");

                entity.Property(e => e.NotifyFirstLine6)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_6");

                entity.Property(e => e.NotifyFirstLine7)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_LINE_7");

                entity.Property(e => e.NotifySecondLine1)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_1");

                entity.Property(e => e.NotifySecondLine2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_2");

                entity.Property(e => e.NotifySecondLine3)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_3");

                entity.Property(e => e.NotifySecondLine4)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_4");

                entity.Property(e => e.NotifySecondLine5)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_5");

                entity.Property(e => e.NotifySecondLine6)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_6");

                entity.Property(e => e.NotifySecondLine7)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_LINE_7");

                entity.Property(e => e.ShipToNo)
                    .HasPrecision(10)
                    .HasColumnName("SHIP_TO_NO");

                entity.Property(e => e.ShippingContainer1)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SHIPPING_CONTAINER_1");

                entity.Property(e => e.ShippingContainer2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SHIPPING_CONTAINER_2");

                entity.Property(e => e.ShippingContainer3)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SHIPPING_CONTAINER_3");

                entity.Property(e => e.ShippingContainer4)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SHIPPING_CONTAINER_4");

                entity.Property(e => e.ShippingContainer5)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SHIPPING_CONTAINER_5");

                entity.Property(e => e.SoldToLine1)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_1");

                entity.Property(e => e.SoldToLine2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_2");

                entity.Property(e => e.SoldToLine3)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_3");

                entity.Property(e => e.SoldToLine4)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_4");

                entity.Property(e => e.SoldToLine5)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_5");

                entity.Property(e => e.SoldToLine6)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_6");

                entity.Property(e => e.SoldToLine7)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_LINE_7");

                entity.Property(e => e.NotifyFirstAddress1)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .HasColumnName("NOTIFY_FIRST_ADDRESS_1");

                entity.Property(e => e.NotifyFirstAddress2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_FIRST_ADDRESS_2");

                entity.Property(e => e.NotifySecondAddress1)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .HasColumnName("NOTIFY_SECOND_ADDRESS_1");

                entity.Property(e => e.NotifySecondAddress2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("NOTIFY_SECOND_ADDRESS_2");

                entity.Property(e => e.ConsigneeAddress1)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .HasColumnName("CONSIGNEE_ADDRESS_1");

                entity.Property(e => e.ConsigneeAddress2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONSIGNEE_ADDRESS_2");

                entity.Property(e => e.SoldToAddress1)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .HasColumnName("SOLD_TO_ADDRESS_1");

                entity.Property(e => e.SoldToAddress2)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SOLD_TO_ADDRESS_2");

                entity.Property(e => e.ActiveInd)
                  .HasMaxLength(1)
                  .IsUnicode(false)
                  .HasColumnName("ACTIVE_IND");

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");
            });
            modelBuilder.Entity<TlCustOrderProfile>(entity =>
            {
                entity.HasKey(e => e.OrderNo);

                entity.ToTable("TL_CUST_ORDER_PROFILE", "TRUCKLOAD");

                entity.Property(e => e.OrderNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");
                entity.Property(e => e.AltContact)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ALT_CONTACT");

                entity.Property(e => e.AltEmailAddr)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ALT_EMAIL_ADDR");

                entity.Property(e => e.AltFax)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("ALT_FAX");

                entity.Property(e => e.AltIntlFax)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("ALT_INTL_FAX");

                entity.Property(e => e.AltIntlPhone)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("ALT_INTL_PHONE");

                entity.Property(e => e.AltPhoneNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("ALT_PHONE_NO");

                entity.Property(e => e.ArNo)
                    .HasPrecision(9)
                    .HasColumnName("AR_NO");

                entity.Property(e => e.ArgGeoArea)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ARG_GEO_AREA");

                entity.Property(e => e.ArgGeoZone)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ARG_GEO_ZONE");

                entity.Property(e => e.BranchGeoArea)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("BRANCH_GEO_AREA");

                entity.Property(e => e.BranchGeoZone)
                   .HasMaxLength(30)
                   .IsUnicode(false)
                   .HasColumnName("BRANCH_GEO_ZONE");

                entity.Property(e => e.Contact)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTACT");

                entity.Property(e => e.CreditMgrNm)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CREDIT_MGR_NM");

                entity.Property(e => e.CreditRatingCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CREDIT_RATING_CD");

                entity.Property(e => e.CsrInits)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CSR_INITS");

                entity.Property(e => e.CustNo)
                    .HasPrecision(10)
                    .HasColumnName("CUST_NO");

                entity.Property(e => e.EmailAddr)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("EMAIL_ADDR");

                entity.Property(e => e.FaxPhoneNo)
                    .HasPrecision(10)
                    .HasColumnName("FAX_PHONE_NO");

                entity.Property(e => e.PhoneNo)
                    .HasPrecision(10)
                    .HasColumnName("PHONE_NO");

                entity.Property(e => e.IntlFax)
                    .HasPrecision(20)
                    .HasColumnName("INTL_FAX");

                entity.Property(e => e.IntlPhone)
                    .HasPrecision(20)
                    .HasColumnName("INTL_PHONE");

                entity.Property(e => e.InvoicingFormat)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("INVOICING_FORMAT");

                entity.Property(e => e.ActiveInd)
                  .HasMaxLength(1)
                  .IsUnicode(false)
                  .HasColumnName("ACTIVE_IND");

                entity.Property(e => e.TopsCode)
                    .HasMaxLength(10)
                    .HasMaxLength(10)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("TOPS_CODE");

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");
            });
            modelBuilder.Entity<TlCustOrderProfileHist>(entity =>
            {
                entity.HasKey(e => e.OrderNo);

                entity.ToTable("TL_CUST_ORDER_PROFILE_HIST", "TRUCKLOAD");

                entity.Property(e => e.OrderNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");
                entity.Property(e => e.AltContact)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ALT_CONTACT");

                entity.Property(e => e.AltEmailAddr)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ALT_EMAIL_ADDR");

                entity.Property(e => e.AltFax)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("ALT_FAX");

                entity.Property(e => e.AltIntlFax)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("ALT_INTL_FAX");

                entity.Property(e => e.AltIntlPhone)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("ALT_INTL_PHONE");

                entity.Property(e => e.AltPhoneNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("ALT_PHONE_NO");

                entity.Property(e => e.ArNo)
                    .HasPrecision(9)
                    .HasColumnName("AR_NO");

                entity.Property(e => e.ArgGeoArea)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ARG_GEO_AREA");

                entity.Property(e => e.ArgGeoZone)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ARG_GEO_ZONE");

                entity.Property(e => e.BranchGeoArea)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("BRANCH_GEO_AREA");

                entity.Property(e => e.BranchGeoZone)
                   .HasMaxLength(30)
                   .IsUnicode(false)
                   .HasColumnName("BRANCH_GEO_ZONE");

                entity.Property(e => e.Contact)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CONTACT");

                entity.Property(e => e.CreditMgrNm)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CREDIT_MGR_NM");

                entity.Property(e => e.CreditRatingCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CREDIT_RATING_CD");

                entity.Property(e => e.CsrInits)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CSR_INITS");

                entity.Property(e => e.CustNo)
                    .HasPrecision(10)
                    .HasColumnName("CUST_NO");

                entity.Property(e => e.EmailAddr)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("EMAIL_ADDR");

                entity.Property(e => e.FaxPhoneNo)
                    .HasPrecision(10)
                    .HasColumnName("FAX_PHONE_NO");

                entity.Property(e => e.PhoneNo)
                    .HasPrecision(10)
                    .HasColumnName("PHONE_NO");

                entity.Property(e => e.IntlFax)
                    .HasPrecision(20)
                    .HasColumnName("INTL_FAX");

                entity.Property(e => e.IntlPhone)
                    .HasPrecision(20)
                    .HasColumnName("INTL_PHONE");

                entity.Property(e => e.InvoicingFormat)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("INVOICING_FORMAT");

                entity.Property(e => e.ActiveInd)
                  .HasMaxLength(1)
                  .IsUnicode(false)
                  .HasColumnName("ACTIVE_IND");

                entity.Property(e => e.TopsCode)
                    .HasMaxLength(10)
                    .HasMaxLength(10)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("TOPS_CODE");

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");
            });
            modelBuilder.Entity<TlLoadOrder>(entity =>
           {
               entity.HasNoKey();

               entity.ToTable("TL_LOAD_ORDER", "TRUCKLOAD");

               entity.Property(e => e.ActiveInd)
                  .HasMaxLength(1)
                  .IsUnicode(false)
                  .HasColumnName("ACTIVE_IND");

               entity.Property(e => e.CcPallets)
                   .HasPrecision(6)
                   .HasColumnName("CC_PALLETS");

               entity.Property(e => e.CcPieces)
                   .HasPrecision(6)
                   .HasColumnName("CC_PIECES");

               entity.Property(e => e.EnvelopePallets)
                   .HasPrecision(6)
                   .HasColumnName("ENVELOPE_PALLETS");

               entity.Property(e => e.EnvelopePieces)
                   .HasPrecision(6)
                   .HasColumnName("ENVELOPE_PIECES");

               entity.Property(e => e.FullPalletPallets)
                   .HasPrecision(6)
                   .HasColumnName("FULL_PALLET_PALLETS");

               entity.Property(e => e.FullPalletPieces)
                   .HasPrecision(6)
                   .HasColumnName("FULL_PALLET_PIECES");

               entity.Property(e => e.LamiRepackPallets)
                   .HasPrecision(6)
                   .HasColumnName("LAMI_REPACK_PALLETS");

               entity.Property(e => e.LamiRepackPieces)
                   .HasPrecision(6)
                   .HasColumnName("LAMI_REPACK_PIECES");

               entity.Property(e => e.OrderNo)
                   .HasMaxLength(13)
                   .IsUnicode(false)
                   .HasColumnName("ORDER_NO");

               entity.Property(e => e.SundryRepackPallets)
                   .HasPrecision(6)
                   .HasColumnName("SUNDRY_REPACK_PALLETS");

               entity.Property(e => e.SundryRepackPieces)
                   .HasPrecision(6)
                   .HasColumnName("SUNDRY_REPACK_PIECES");

               entity.Property(e => e.TempRepackPallets)
                   .HasPrecision(6)
                   .HasColumnName("TEMP_REPACK_PALLETS");

               entity.Property(e => e.TempRepackPieces)
                   .HasPrecision(6)
                   .HasColumnName("TEMP_REPACK_PIECES");

               entity.Property(e => e.TopStackCount)
                   .HasPrecision(6)
                   .HasColumnName("TOP_STACK_COUNT");

               entity.Property(e => e.YellowPallets)
                   .HasPrecision(6)
                   .HasColumnName("YELLOW_PALLETS");

               entity.Property(e => e.UserId)
                   .HasMaxLength(7)
                   .IsUnicode(false)
                   .HasColumnName("USER_ID_NO");

               entity.Property(e => e.UpdateUserId)
                   .HasMaxLength(7)
                   .IsUnicode(false)
                   .HasColumnName("UPDATE_USER_ID_NO");

               entity.Property(e => e.InsertDate)
                   .HasColumnType("DATE")
                   .HasColumnName("INSERT_DT");

               entity.Property(e => e.UpdateDate)
                   .HasColumnType("DATE")
                   .HasColumnName("UPDATE_DT");
           });
            modelBuilder.Entity<TlLoadOrderHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TL_LOAD_ORDER_HIST", "TRUCKLOAD");

                entity.Property(e => e.ActiveInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ACTIVE_IND");

                entity.Property(e => e.CcPallets)
                    .HasPrecision(6)
                    .HasColumnName("CC_PALLETS");

                entity.Property(e => e.CcPieces)
                    .HasPrecision(6)
                    .HasColumnName("CC_PIECES");

                entity.Property(e => e.EnvelopePallets)
                    .HasPrecision(6)
                    .HasColumnName("ENVELOPE_PALLETS");

                entity.Property(e => e.EnvelopePieces)
                    .HasPrecision(6)
                    .HasColumnName("ENVELOPE_PIECES");

                entity.Property(e => e.FullPalletPallets)
                    .HasPrecision(6)
                    .HasColumnName("FULL_PALLET_PALLETS");

                entity.Property(e => e.FullPalletPieces)
                    .HasPrecision(6)
                    .HasColumnName("FULL_PALLET_PIECES");

                /*entity.Property(e => e.InsertedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("INSERTED_BY");

                entity.Property(e => e.InstertedDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INSTERTED_DT");*/

                entity.Property(e => e.LamiRepackPallets)
                    .HasPrecision(6)
                    .HasColumnName("LAMI_REPACK_PALLETS");

                entity.Property(e => e.LamiRepackPieces)
                    .HasPrecision(6)
                    .HasColumnName("LAMI_REPACK_PIECES");

                /*  entity.Property(e => e.ModifiedBy)
                      .HasMaxLength(50)
                      .IsUnicode(false)
                      .HasColumnName("MODIFIED_BY");

                  entity.Property(e => e.ModifiedDt)
                      .HasColumnType("DATE")
                      .HasColumnName("MODIFIED_DT"); */

                entity.Property(e => e.OrderNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");

                entity.Property(e => e.SundryRepackPallets)
                    .HasPrecision(6)
                    .HasColumnName("SUNDRY_REPACK_PALLETS");

                entity.Property(e => e.SundryRepackPieces)
                    .HasPrecision(6)
                    .HasColumnName("SUNDRY_REPACK_PIECES");

                entity.Property(e => e.TempRepackPallets)
                    .HasPrecision(6)
                    .HasColumnName("TEMP_REPACK_PALLETS");

                entity.Property(e => e.TempRepackPieces)
                    .HasPrecision(6)
                    .HasColumnName("TEMP_REPACK_PIECES");

                entity.Property(e => e.TopStackCount)
                    .HasPrecision(6)
                    .HasColumnName("TOP_STACK_COUNT");

                entity.Property(e => e.YellowPallets)
                    .HasPrecision(6)
                    .HasColumnName("YELLOW_PALLETS");

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");
            });
            modelBuilder.Entity<TlLoadHist>(entity =>
            {
                entity.HasKey(e => e.LoadNo);

                entity.ToTable("TL_LOAD_HIST", "TRUCKLOAD");

                entity.Property(e => e.LoadNo)
                    .HasPrecision(10)
                    .HasColumnName("LOAD_NO")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"LOAD_NO_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.ActiveInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ACTIVE_IND");

                entity.Property(e => e.LoadCcartonPallets)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_CCARTON_PALLETS");

                entity.Property(e => e.LoadCcartonPieces)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_CCARTON_PIECES");

                entity.Property(e => e.LoadEnvelopPallets)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_ENVELOP_PALLETS");

                entity.Property(e => e.LoadEnvelopPieces)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_ENVELOP_PIECES");

                entity.Property(e => e.LoadFullPalletPallets)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_FULL_PALLET_PALLETS");

                entity.Property(e => e.LoadFullPalletPieces)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_FULL_PALLET_PIECES");

                entity.Property(e => e.LoadLamiRepackPallets)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_LAMI_REPACK_PALLETS");

                entity.Property(e => e.LoadLamiRepackPieces)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_LAMI_REPACK_PIECES");

                entity.Property(e => e.LoadMaxPallets)
                    .HasPrecision(10)
                    .HasColumnName("LOAD_MAX_PALLETS");

                entity.Property(e => e.LoadMaxWgt)
                    .HasPrecision(10)
                    .HasColumnName("LOAD_MAX_WGT");

                entity.Property(e => e.LoadPallets)
                    .HasPrecision(10)
                    .HasColumnName("LOAD_PALLETS");

                entity.Property(e => e.LoadSundryRepackPallets)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_SUNDRY_REPACK_PALLETS");

                entity.Property(e => e.LoadSundryRepackPieces)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_SUNDRY_REPACK_PIECES");

                entity.Property(e => e.LoadTempRepackPallets)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_TEMP_REPACK_PALLETS");

                entity.Property(e => e.LoadTempRepackPieces)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_TEMP_REPACK_PIECES");

                entity.Property(e => e.LoadTopStockCnt)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_TOP_STOCK_CNT");

                entity.Property(e => e.LoadWt)
                    .HasPrecision(10)
                    .HasColumnName("LOAD_WT");

                entity.Property(e => e.LoadYellowPallets)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("LOAD_YELLOW_PALLETS");


                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");
            });
            modelBuilder.Entity<TlInterchg>(entity =>
            {
                entity.HasKey(e => new { e.NagsNo, e.ReplacementNagsNo });

                entity.ToTable("TL_INTERCHG");

                entity.Property(e => e.NagsNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("NAGS_NO");

                entity.Property(e => e.ReplacementNagsNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("REPLACEMENT_NAGS_NO");

                entity.Property(e => e.InsertDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UserIdNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.ArgPartNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("ARG_PART_NO");

                entity.Property(e => e.ReplacementPartNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("REPLACEMENT_ARG_PART_NO");
            });
            modelBuilder.Entity<VwTlDotCode>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_TL_DOT_CODE");

                entity.Property(e => e.DotNo)
                    .IsRequired()
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("DOT_NO");

                entity.Property(e => e.InsertDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.VendorDesc)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("VENDOR_DESC");

                entity.Property(e => e.VendorId)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("VENDOR_ID");
            });

            modelBuilder.Entity<VwTlPartVendorDot>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_TL_PART_VENDOR_DOT");

                entity.Property(e => e.ARGPartNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("ARG_PART_NO");

                entity.Property(e => e.Part_UID_No)
                    .HasColumnName("PART_UID_NO")
                    .HasColumnType("NUMBER");

                entity.Property(e => e.WINS_Part_No)
                    .HasColumnType("NUMBER")
                    .HasColumnName("WINS_PART_NO");

                entity.Property(e => e.VendorId)
                 .IsUnicode(false)
                 .HasMaxLength(3)
                 .HasColumnName("VENDOR_ID");

                entity.Property(e => e.DOT_No)
                 .IsUnicode(false)
                 .HasMaxLength(4)
                 .HasColumnName("DOT_NO");
            });

            modelBuilder.Entity<VwEffTlVendorPart>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_EFF_TL_VENDOR_PART");

                entity.Property(e => e.VendorCd)
                    .IsRequired()
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("VENDOR_CD");

                entity.Property(e => e.PartUIDNo)
                    .HasColumnType("NUMBER")
                    .HasColumnName("PART_UID_NO");

                entity.Property(e => e.SourceProrityCd)
                    .HasColumnType("NUMBER")
                    .HasColumnName("SOURCE_PRIORITY_CD");
            });
            modelBuilder.Entity<TlCustOrderPallet>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TL_CUST_ORDER_PALLET", "TRUCKLOAD");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO");

                entity.Property(e => e.InsertDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.OrderNo)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");

                entity.Property(e => e.OrderQty)
                    .HasPrecision(8)
                    .HasColumnName("ORDER_QTY");

                entity.Property(e => e.PartNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("PART_NO");

                entity.Property(e => e.PartWgt)
                    .HasPrecision(10)
                    .HasColumnName("PART_WGT");
            });
            modelBuilder.Entity<TlBreakOrderSequence>(entity =>
            {
                entity.HasKey(e => e.SequenceId)
                    .HasName("PK_TL_BREAK_ORDER_SEQ");

                entity.ToTable("TL_BREAK_ORDER_SEQUENCE", "TRUCKLOAD");

                entity.Property(e => e.SequenceId)
                    .HasPrecision(10)
                    .HasColumnName("SEQUENCE_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"BREAK_ORDER_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.BreakOrderSequence)
                    .HasPrecision(10)
                    .HasColumnName("BREAK_ORDER_SEQUENCE");

                entity.Property(e => e.Category)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CATEGORY");

                entity.Property(e => e.OrderNo)
                    .IsRequired()
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");
            });

            modelBuilder.Entity<VwTlActiveBranches>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_TL_ACTIVE_BRANCHES", "ARG2000");

                entity.Property(e => e.LocNo)
                    .IsRequired()
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("LOC_NO");

                entity.Property(e => e.LocName)
                    .IsUnicode(false)
                    .HasMaxLength(30)
                    .HasColumnName("LOC_NM");

                entity.Property(e => e.Address1)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ADDR_1ST");

                entity.Property(e => e.Address2)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("ADDR_2ND");

                entity.Property(e => e.CityName)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CITY_NM");

                entity.Property(e => e.StateCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("STATE_CD");

                entity.Property(e => e.ZipCode)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("ZIP_CD");

                entity.Property(e => e.CountryCd)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("COUNTRY_CD");
            });

            modelBuilder.Entity<VwTlAreaRegion>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_TL_AREA_REGION", "ARG2000");

                entity.Property(e => e.AreaCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("AREA_CD");

                entity.Property(e => e.AreaName)
                    .IsUnicode(false)
                    .HasMaxLength(30)
                    .HasColumnName("AREA_NM");

                entity.Property(e => e.RegionCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("REGION_CD");

                entity.Property(e => e.RegionName)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("REGION_NM");

                entity.Property(e => e.CompanyCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("COMPANY_CD");

                entity.Property(e => e.CurrencyCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CURRENCY_CD");
            });

            modelBuilder.Entity<VwTlArea>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_TL_AREA", "ARG2000");

                entity.Property(e => e.AreaCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("AREA_CD");

                entity.Property(e => e.AreaName)
                    .IsUnicode(false)
                    .HasMaxLength(30)
                    .HasColumnName("AREA_NM");

                entity.Property(e => e.CompanyCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("COMPANY_CD");

                entity.Property(e => e.CurrencyCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CURRENCY_CD");
            });

            modelBuilder.Entity<VwTlCustomerAbvName>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_TL_CUSTOMER_ABV_NAME");

                entity.Property(e => e.ShipToNo)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_TO_NO");

                entity.Property(e => e.OrderNo)
                   .HasMaxLength(13)
                   .IsUnicode(false)
                   .HasColumnName("ORDER_NO");

                entity.Property(e => e.OldShipToNo)
                    .IsUnicode(false)
                    .HasMaxLength(30)
                    .HasColumnName("OLD_SHIP_TO_NO");

                entity.Property(e => e.CustAbvName)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CUST_ABV_NAME");

                entity.Property(e => e.CustName)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CUST_NAME");
            });


            modelBuilder.Entity<TlPackersProdsetting>(entity =>
            {
                entity.HasKey(e => e.PackersId)
                    .HasName("PK_PACKERS_ID");

                entity.ToTable("TL_PACKERS_PRODSETTINGS", "TRUCKLOAD");

                entity.Property(e => e.PackersId)
                    .HasPrecision(10)
                    .HasColumnName("PACKERS_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"PACKERS_ID_SEQ_NO\".\"NEXTVAL\" ");

                entity.Property(e => e.Isactive)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ISACTIVE")
                    .IsFixedLength(true);

                entity.Property(e => e.PalletCategory)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("PALLET_CATEGORY");

                entity.Property(e => e.ProductivityFactor)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("PRODUCTIVITY_FACTOR");

                entity.Property(e => e.RevisedFactor)
                    .HasPrecision(6)
                    .HasColumnName("REVISED_FACTOR")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP ");


                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.LocNo)
               .HasPrecision(4)
               .HasColumnName("LOC_NO");
            });
            modelBuilder.Entity<TlBreakOrderSequence>(entity =>
            {
                entity.HasKey(e => e.SequenceId)
                    .HasName("PK_TL_BREAK_ORDER_SEQ");

                entity.ToTable("TL_BREAK_ORDER_SEQUENCE", "TRUCKLOAD");

                entity.Property(e => e.SequenceId)
                    .HasPrecision(10)
                    .HasColumnName("SEQUENCE_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"BREAK_ORDER_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.BreakOrderSequence)
                    .HasPrecision(10)
                    .HasColumnName("BREAK_ORDER_SEQUENCE");

                entity.Property(e => e.Category)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("CATEGORY");

                entity.Property(e => e.OrderNo)
                    .IsRequired()
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<TlPackersProjection>(entity =>
            {
                entity.HasKey(e => e.PackersProjId)
                    .HasName("PK_PACKERS_PROJ_ID");

                entity.ToTable("TL_PACKERS_PROJECTION", "TRUCKLOAD");

                entity.Property(e => e.PackersProjId)
                    .HasPrecision(10)
                    .HasColumnName("PACKERS_PROJ_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"PACKERS_PROJ_ID_SEQ_NO\".\"NEXTVAL\" ");

                entity.Property(e => e.AvailablePackers)
                    .HasColumnType("NUMBER(7,1)")
                    .HasColumnName("AVAILABLE_PACKERS");

                entity.Property(e => e.ProjectionDate)
                    .HasPrecision(6)
                    .HasColumnName("PROJECTION_DATE");

                entity.Property(e => e.ProjectionDay)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("PROJECTION_DAY");

                entity.Property(e => e.Serviciblity)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SERVICIBLITY")
                    .IsFixedLength(true);

                entity.Property(e => e.UserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_USER_ID_NO");

                entity.Property(e => e.InsertDate)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UpdateDate)
                    .HasColumnType("DATE")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.LocNo)
                .HasPrecision(4)
                .HasColumnName("LOC_NO");
            });

            modelBuilder.Entity<TlPartInventorySummary>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TL_PART_INVENTORY_SUMMARY", "TRUCKLOAD");

                entity.Property(e => e.Available)
                    .HasColumnType("NUMBER")
                    .HasColumnName("AVAILABLE");

                entity.Property(e => e.ClosedOrders)
                    .HasColumnType("NUMBER")
                    .HasColumnName("CLOSEDORDERS");

                entity.Property(e => e.Demand)
                    .HasColumnType("NUMBER")
                    .HasColumnName("DEMAND");

                entity.Property(e => e.OnHandQuantity)
                    .HasColumnType("NUMBER")
                    .HasColumnName("ONHANDQUANTITY");

                entity.Property(e => e.OpenOrders)
                    .HasColumnType("NUMBER")
                    .HasColumnName("OPENORDERS");

                entity.Property(e => e.PartDescription)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("PARTDESCRIPTION");

                entity.Property(e => e.PartIdNo)
                    .HasColumnType("NUMBER")
                    .HasColumnName("PARTIDNO");

                entity.Property(e => e.PartNumber)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("PARTNUMBER");

                entity.Property(e => e.PurchaseOrderQuantity)
                    .HasColumnType("NUMBER")
                    .HasColumnName("PURCHASEORDERQUANTITY");

                entity.Property(e => e.RestrictedCode)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("RESTRICTEDCODE");

                entity.Property(e => e.LocNo)
                  .HasPrecision(8)
                  .HasColumnName("LOC_NO");
            });

            modelBuilder.Entity<TlInvtAudit>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TL_INVT_AUDIT", "TRUCKLOAD");

                entity.Property(e => e.AdjReason)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ADJ_REASON")
                    .HasDefaultValueSql("NULL");

                entity.Property(e => e.ArgPartNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("ARG_PART_NO");

                entity.Property(e => e.InsertDt)
                    .HasPrecision(6)
                    .HasColumnName("INSERT_DT")
                    .HasDefaultValueSql("SYSDATE\n   ");

                entity.Property(e => e.InsertUid)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("INSERT_UID");

                entity.Property(e => e.InvtAuditId)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("INVT_AUDIT_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"INVT_AUDIT_ID_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.OrderNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");

                entity.Property(e => e.PartUid)
                    .HasPrecision(7)
                    .HasColumnName("PART_UID");

                entity.Property(e => e.PoNo)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("PO_NO");

                entity.Property(e => e.PrevOnhandQty)
                    .HasPrecision(10)
                    .HasColumnName("PREV_ONHAND_QTY");

                entity.Property(e => e.Quantity)
                    .HasPrecision(8)
                    .HasColumnName("QUANTITY");

                entity.Property(e => e.TicketNo)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("TICKET_NO");

                entity.Property(e => e.TransactionCode)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("TRANSACTION_CODE");

                entity.Property(e => e.TransactionDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TRANSACTION_DT");

                entity.Property(e => e.UpdatedOnhandQty)
                    .HasPrecision(10)
                    .HasColumnName("UPDATED_ONHAND_QTY");

                entity.Property(e => e.LocNo)
                  .HasPrecision(4)
                  .HasColumnName("LOC_NO");

            });
            modelBuilder.Entity<CustStockoutView>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_TL_CSR_CUST_STOCKOUT_RPT");

                entity.Property(e => e.ShiptoNo)
                   .HasPrecision(10)
                   .HasColumnName("SHIP_TO_NO");
            });
            modelBuilder.Entity<VwPartInventory>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_TL_PART_INVT", "TRUCKLOAD");

                entity.Property(e => e.PartIdNo)
                 .HasPrecision(7)
                 .HasColumnName("PART_UID_NO");

                entity.Property(e => e.PartNumber)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("ARG_PART_NO");

                entity.Property(e => e.PartDescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PART_DESC");

                entity.Property(e => e.RestrictedCode)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("RESTRICT_CATGRY_CD");

                entity.Property(e => e.OnHandQuantity)
                    .HasPrecision(8)
                    .HasColumnName("ON_HAND_QTY");

                entity.Property(e => e.PurchaseOrderQuantity)
                  .HasPrecision(8)
                  .HasColumnName("PURCHASED_ORDERS");

                entity.Property(e => e.Available)
                   .HasPrecision(8)
                   .HasColumnName("AVAILABLE");

                entity.Property(e => e.Demand)
                   .HasPrecision(8)
                   .HasColumnName("DEMAND_ON");

                entity.Property(e => e.OpenOrders)
                   .HasPrecision(8)
                   .HasColumnName("OPEN_ORDERS");

                entity.Property(e => e.ClosedOrders)
                   .HasPrecision(8)
                   .HasColumnName("CLOSED_ORDERS");
                entity.Property(e => e.LocNo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("LOC_NO");
            });
            modelBuilder.Entity<VwCreditMemoParts>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_TL_MEMO_PARTS");

                entity.Property(e => e.PartUID)
                  .HasMaxLength(40)
                .IsUnicode(false)
                 .HasColumnName("PART_UID_NO");

                entity.Property(e => e.ArgPartNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ARG_PART_NO");

                entity.Property(e => e.PartDesc)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("PART_DESC");

                entity.Property(e => e.MemoCd)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("MEMO_CD");

                entity.Property(e => e.PartStatusCd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("PART_STATUS_CD");

                entity.Property(e => e.PriceRequired)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("PRICE_REQUIRED_IND");

            });
            modelBuilder.Entity<TlBuildLoadTemp>(entity =>
            {
                entity.HasKey(e => e.TlBuildLoadId);
                entity.ToTable("TL_BUILDLOAD_TEMP", "TRUCKLOAD");

                entity.Property(e => e.TlBuildLoadId)
                    .HasPrecision(10)
                    .HasColumnName("TL_BUILDOAD_ID")
                    .HasDefaultValueSql("\"TRUCKLOAD\".\"TL_BUILDLOAD_SEQ_NO\".\"NEXTVAL\"");

                entity.Property(e => e.OrderNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("ORDER_NO");

                entity.Property(e => e.RouteNo)
                .HasPrecision(7)
                .HasColumnName("ROUTE_NO");

                entity.Property(e => e.LoadSequence)
                   .HasPrecision(5)
                   .HasColumnName("LOAD_SEQUENCE");

                entity.Property(e => e.ScheduleDt)
                  .HasColumnType("DATE")
                  .HasColumnName("SCHEDULE_DT");

                entity.Property(e => e.LoadNo)
                  .HasPrecision(7)
                  .HasColumnName("LOAD_NO");

                entity.Property(e => e.InsertDt)
                 .HasColumnType("DATE")
                 .HasColumnName("INSERT_DT")
                 .HasDefaultValueSql("sysdate");

                entity.Property(e => e.ProcessedInd)
                   .HasMaxLength(1)
                   .IsUnicode(false)
                   .HasColumnName("PROCESSED_IND")
                   .HasDefaultValueSql("'N'"); ;
            });

            modelBuilder.Entity<VwUsCanPartsXref>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_TL_SUNDRY_US_CAN_XREF_UID");

                entity.Property(e => e.UsPartUidNo)
                 .HasPrecision(7)
                 .HasColumnName("US_PART_UID_NO");

                entity.Property(e => e.CanPartUidNo)
                .HasPrecision(7)
                .HasColumnName("CAN_PART_UID_NO");

                entity.Property(e => e.UsArgPartNo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("US_ARG_PART_NO");

                entity.Property(e => e.CanArgPartNo)
               .HasMaxLength(15)
               .IsUnicode(false)
               .HasColumnName("CAN_ARG_PART_NO");

            });

            modelBuilder.Entity<VwLoadOrderCust>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_TL_LOAD_ORDER_CUST");

                entity.Property(e => e.LoadNo)
                 .HasPrecision(7)
                 .HasColumnName("LOAD_NO");

                entity.Property(e => e.LoadSequence)
                 .HasColumnName("LOAD_SEQUENCE")
                 .HasDefaultValueSql("NULL");

                entity.Property(e => e.ShipToNmCity)
                .HasMaxLength(61)
                .IsUnicode(false)
                .HasColumnName("SHIP_TO_NM_CITY");

                entity.Property(e => e.OrderNo)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("ORDER_NO");

            });
            modelBuilder.Entity<VwOemPartInventory>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_TL_OEM_PART_INVT", "TRUCKLOAD");

                entity.Property(e => e.PartIdNo)
                 .HasPrecision(7)
                 .HasColumnName("PART_UID_NO");

                entity.Property(e => e.PartNumber)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("ARG_PART_NO");

                entity.Property(e => e.OemPartNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("OEM_PART_NO");

                entity.Property(e => e.RestrictedCode)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("RESTRICT_CATGRY_CD");

                entity.Property(e => e.OnHandQuantity)
                    .HasPrecision(8)
                    .HasColumnName("ON_HAND_QTY");

                entity.Property(e => e.PurchaseOrderQuantity)
                  .HasPrecision(8)
                  .HasColumnName("PURCHASED_ORDERS");

                entity.Property(e => e.Available)
                   .HasPrecision(8)
                   .HasColumnName("AVAILABLE");

                entity.Property(e => e.Demand)
                   .HasPrecision(8)
                   .HasColumnName("DEMAND_ON");

                entity.Property(e => e.OpenOrders)
                   .HasPrecision(8)
                   .HasColumnName("OPEN_ORDERS");

                entity.Property(e => e.ClosedOrders)
                   .HasPrecision(8)
                   .HasColumnName("CLOSED_ORDERS");

                entity.Property(e => e.PartType)
                   .HasMaxLength(9)
                   .IsUnicode(false)
                   .HasColumnName("PART_TYPE");

                entity.Property(e => e.LocNo)
                  .HasMaxLength(30)
                   .IsUnicode(false)
                  .HasColumnName("LOC_NO");
            });
            modelBuilder.Entity<VwOemParts>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_TL_OEM_PARTS", "TRUCKLOAD");

                entity.Property(e => e.PartIdNo)
                 .HasPrecision(7)
                 .HasColumnName("PART_UID_NO");

                entity.Property(e => e.PartNumber)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("ARG_PART_NO");

                entity.Property(e => e.OemPartNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("OEM_PART_NO");
            });
            modelBuilder.Entity<TlHeavytruckPartXref>(entity =>
            {
                entity.ToTable("TL_HEAVYTRUCK_PART_XREF", "ARGMAINT");

                entity.HasNoKey();

                entity.Property(e => e.ArgPartNo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("ARG_PART_NO");

                entity.Property(e => e.PartUidNo)
                .HasPrecision(7)
                .HasColumnName("PART_UID_NO");

                entity.Property(e => e.PartGroupCd)
                   .HasMaxLength(1)
                    .IsUnicode(false)
                   .HasColumnName("PART_GROUP_CD");

                entity.Property(e => e.PartStatusCd)
                  .HasMaxLength(1)
                   .IsUnicode(false)
                 .HasColumnName("PART_STATUS_CD");

                entity.Property(e => e.OemPartNo)
                  .HasMaxLength(30)
                   .IsUnicode(false)
                  .HasColumnName("OEM_PART_NO");

                entity.Property(e => e.ProductDesc)
                  .HasMaxLength(75)
                   .IsUnicode(false)
                  .HasColumnName("PRODUCT_DESC");

            });
            modelBuilder.Entity<TlCustomerComments>(entity =>
            {
                entity.HasKey(e => e.ShipToNo);

                entity.ToTable("TL_CUSTOMER_COMMENTS", "TRUCKLOAD");

                entity.Property(e => e.ShipToNo)
                    .HasPrecision(10)
                    .HasColumnName("SHIP_TO_NO");

                entity.Property(e => e.OldShipToNo)
                 .HasMaxLength(8)
                  .IsUnicode(false)
                 .HasColumnName("OLD_SHIP_TO_NO");

                entity.Property(e => e.PackInstr)
                 .HasMaxLength(400)
                  .IsUnicode(false)
                 .HasColumnName("PACK_INSTR");

                entity.Property(e => e.LoadInstr)
                .HasMaxLength(400)
                 .IsUnicode(false)
                .HasColumnName("LOAD_INSTR");

                entity.Property(e => e.ShipInstr)
                    .HasMaxLength(400)
                    .IsUnicode(false)
                    .HasColumnName("SHIP_INSTR");

                entity.Property(e => e.CarrierInstr)
                    .HasMaxLength(400)
                    .IsUnicode(false)
                    .HasColumnName("CARRIER_INSTR");

                entity.Property(e => e.LastPackInstrDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_PACK_INSTR_DT");

                entity.Property(e => e.LastPackUser)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("LAST_PACK_USER");

                entity.Property(e => e.LastLoadInstrDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_LOAD_INSTR_DT");

                entity.Property(e => e.LastLoadUser)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("LAST_LOAD_USER");

                entity.Property(e => e.LastShipInstrDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_SHIP_INSTR_DT");

                entity.Property(e => e.LastShipUser)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("LAST_SHIP_USER");

                entity.Property(e => e.LastCarrierInstrDt)
                    .HasColumnType("DATE")
                    .HasColumnName("LAST_CARRIER_INSTR_DT");

                entity.Property(e => e.LastCarrierUser)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("LAST_CARRIER_USER");

                entity.Property(e => e.SentToWMSInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SENT_TO_WMS_IND");

                entity.Property(e => e.LastTransactionCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("LAST_TRANSACTION_CD");

                entity.Property(e => e.InsertDt)
                    .HasColumnType("DATE")
                    .HasColumnName("INSERT_DT");

                entity.Property(e => e.UserID)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("USER_ID");

                entity.Property(e => e.LastUpdateDt)
                   .HasColumnType("DATE")
                   .HasColumnName("LAST_UPDATE_DT");

                entity.Property(e => e.LastUpdateUserId)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("LAST_UPDATE_USER_ID");

                entity.Property(e => e.ActiveInd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ACTIVE_IND");

            });
            modelBuilder.HasSequence("MICROSOFTSEQDTPROPERTIESS", "TRUCKLOAD");

            //OnModelCreatingPartial(modelBuilder);
        }

        //partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}