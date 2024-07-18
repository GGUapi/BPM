using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SyscomBPM.NupModels;

public partial class NupDB : DbContext
{
    public NupDB()
    {
    }

    public NupDB(DbContextOptions<NupDB> options)
        : base(options)
    {
    }

    public virtual DbSet<AppActivatedWhitelist> AppActivatedWhitelists { get; set; }

    public virtual DbSet<EipDataDeptExtra> EipDataDeptExtras { get; set; }

    public virtual DbSet<F7organLviewCurrDept> F7organLviewCurrDepts { get; set; }

    public virtual DbSet<F7organLviewCurrMember> F7organLviewCurrMembers { get; set; }

    public virtual DbSet<F7organLviewCurrRole> F7organLviewCurrRoles { get; set; }

    public virtual DbSet<F7organLviewRole> F7organLviewRoles { get; set; }

    public virtual DbSet<F7organLviewRoleInfo> F7organLviewRoleInfos { get; set; }

    public virtual DbSet<F7organViewCurrDept> F7organViewCurrDepts { get; set; }

    public virtual DbSet<F7organViewCurrDeptTree> F7organViewCurrDeptTrees { get; set; }

    public virtual DbSet<F7organViewCurrMember> F7organViewCurrMembers { get; set; }

    public virtual DbSet<F7tepLviewFavoriteGroupMember> F7tepLviewFavoriteGroupMembers { get; set; }

    public virtual DbSet<F7tepViewFavoriteGroupMember> F7tepViewFavoriteGroupMembers { get; set; }

    public virtual DbSet<Fse7enLangDeptGradeInfo> Fse7enLangDeptGradeInfos { get; set; }

    public virtual DbSet<Fse7enLangDeptInfo> Fse7enLangDeptInfos { get; set; }

    public virtual DbSet<Fse7enLangJobTitle2Grade> Fse7enLangJobTitle2Grades { get; set; }

    public virtual DbSet<Fse7enLangMemberInfo> Fse7enLangMemberInfos { get; set; }

    public virtual DbSet<Fse7enLangRoleInfo> Fse7enLangRoleInfos { get; set; }

    public virtual DbSet<Fse7enOrgAuthorityChartGrade> Fse7enOrgAuthorityChartGrades { get; set; }

    public virtual DbSet<Fse7enOrgAuthorityChartInfo> Fse7enOrgAuthorityChartInfos { get; set; }

    public virtual DbSet<Fse7enOrgDeptGradeInfo> Fse7enOrgDeptGradeInfos { get; set; }

    public virtual DbSet<Fse7enOrgDeptInfo> Fse7enOrgDeptInfos { get; set; }

    public virtual DbSet<Fse7enOrgDeptNestedModel> Fse7enOrgDeptNestedModels { get; set; }

    public virtual DbSet<Fse7enOrgDeptStruct> Fse7enOrgDeptStructs { get; set; }

    public virtual DbSet<Fse7enOrgFormDelegateAgent> Fse7enOrgFormDelegateAgents { get; set; }

    public virtual DbSet<Fse7enOrgFormDelegateInfo> Fse7enOrgFormDelegateInfos { get; set; }

    public virtual DbSet<Fse7enOrgJobTitle2Grade> Fse7enOrgJobTitle2Grades { get; set; }

    public virtual DbSet<Fse7enOrgMemberInfo> Fse7enOrgMemberInfos { get; set; }

    public virtual DbSet<Fse7enOrgMemberStruct> Fse7enOrgMemberStructs { get; set; }

    public virtual DbSet<Fse7enOrgRoleInfo> Fse7enOrgRoleInfos { get; set; }

    public virtual DbSet<Fse7enOrgRoleStruct> Fse7enOrgRoleStructs { get; set; }

    public virtual DbSet<Fse7enOrgSpecificRightAccount> Fse7enOrgSpecificRightAccounts { get; set; }

    public virtual DbSet<Fse7enOrgSpecificRightInfo> Fse7enOrgSpecificRightInfos { get; set; }

    public virtual DbSet<Fse7enOrgVersionComment> Fse7enOrgVersionComments { get; set; }

    public virtual DbSet<Fse7enSysNonWorkday> Fse7enSysNonWorkdays { get; set; }

    public virtual DbSet<Fse7enSysWorkCalendarCatalog> Fse7enSysWorkCalendarCatalogs { get; set; }

    public virtual DbSet<Fse7enTepApilog> Fse7enTepApilogs { get; set; }

    public virtual DbSet<Fse7enTepApireSendLog> Fse7enTepApireSendLogs { get; set; }

    public virtual DbSet<Fse7enTepApproverSubFieldSetting> Fse7enTepApproverSubFieldSettings { get; set; }

    public virtual DbSet<Fse7enTepFavoriteGroup> Fse7enTepFavoriteGroups { get; set; }

    public virtual DbSet<Fse7enTepFavoriteGroupMember> Fse7enTepFavoriteGroupMembers { get; set; }

    public virtual DbSet<Fse7enTepLanguageSetting> Fse7enTepLanguageSettings { get; set; }

    public virtual DbSet<Fse7enTepLayoutPrintItem> Fse7enTepLayoutPrintItems { get; set; }

    public virtual DbSet<Fse7enTepLayoutPrintSetting> Fse7enTepLayoutPrintSettings { get; set; }

    public virtual DbSet<Fse7enTepLayoutPrintSource> Fse7enTepLayoutPrintSources { get; set; }

    public virtual DbSet<Fse7enTepPdataModifyControl> Fse7enTepPdataModifyControls { get; set; }

    public virtual DbSet<Fse7enTepTimeZone> Fse7enTepTimeZones { get; set; }

    public virtual DbSet<Fse7enTepTimezoneSetting> Fse7enTepTimezoneSettings { get; set; }

    public virtual DbSet<IsoAuth> IsoAuths { get; set; }

    public virtual DbSet<IsoSpWait> IsoSpWaits { get; set; }

    public virtual DbSet<Messages0> Messages0s { get; set; }

    public virtual DbSet<Messages0Id> Messages0Ids { get; set; }

    public virtual DbSet<NewtypeAuthGroup> NewtypeAuthGroups { get; set; }

    public virtual DbSet<NewtypeAuthGroupMember> NewtypeAuthGroupMembers { get; set; }

    public virtual DbSet<NewtypeAuthPath> NewtypeAuthPaths { get; set; }

    public virtual DbSet<NupAppPrintscreenLog> NupAppPrintscreenLogs { get; set; }

    public virtual DbSet<NupEmailManagement> NupEmailManagements { get; set; }

    public virtual DbSet<NupLogHistoryPw> NupLogHistoryPws { get; set; }

    public virtual DbSet<NupLogLogin> NupLogLogins { get; set; }

    public virtual DbSet<NupLoginPage> NupLoginPages { get; set; }

    public virtual DbSet<NupLviewItemList> NupLviewItemLists { get; set; }

    public virtual DbSet<NupLviewItemModel> NupLviewItemModels { get; set; }

    public virtual DbSet<NupLviewItemTypeList> NupLviewItemTypeLists { get; set; }

    public virtual DbSet<NupLviewMainMenu> NupLviewMainMenus { get; set; }

    public virtual DbSet<NupLviewPage> NupLviewPages { get; set; }

    public virtual DbSet<NupLviewPageEPart> NupLviewPageEParts { get; set; }

    public virtual DbSet<NupLviewPersonalMenu> NupLviewPersonalMenus { get; set; }

    public virtual DbSet<NupLviewSettingMenuList> NupLviewSettingMenuLists { get; set; }

    public virtual DbSet<NupLviewSubMenuList> NupLviewSubMenuLists { get; set; }

    public virtual DbSet<NupLviewSystem> NupLviewSystems { get; set; }

    public virtual DbSet<NupSysApilog> NupSysApilogs { get; set; }

    public virtual DbSet<NupSysAuthList> NupSysAuthLists { get; set; }

    public virtual DbSet<NupSysAuthType> NupSysAuthTypes { get; set; }

    public virtual DbSet<NupSysDeviceTokenList> NupSysDeviceTokenLists { get; set; }

    public virtual DbSet<NupSysDeviceTokenPermit> NupSysDeviceTokenPermits { get; set; }

    public virtual DbSet<NupSysEventLog> NupSysEventLogs { get; set; }

    public virtual DbSet<NupSysFavouriteList> NupSysFavouriteLists { get; set; }

    public virtual DbSet<NupSysFavouriteModal> NupSysFavouriteModals { get; set; }

    public virtual DbSet<NupSysFavouriteModalType> NupSysFavouriteModalTypes { get; set; }

    public virtual DbSet<NupSysFileWhiteList> NupSysFileWhiteLists { get; set; }

    public virtual DbSet<NupSysGpssetting> NupSysGpssettings { get; set; }

    public virtual DbSet<NupSysGroup> NupSysGroups { get; set; }

    public virtual DbSet<NupSysLanguageNoUse> NupSysLanguageNoUses { get; set; }

    public virtual DbSet<NupSysLdapsetting> NupSysLdapsettings { get; set; }

    public virtual DbSet<NupSysLog> NupSysLogs { get; set; }

    public virtual DbSet<NupSysLoginAlert> NupSysLoginAlerts { get; set; }

    public virtual DbSet<NupSysLoginPageSetting> NupSysLoginPageSettings { get; set; }

    public virtual DbSet<NupSysLogo> NupSysLogos { get; set; }

    public virtual DbSet<NupSysMailVerificationCode> NupSysMailVerificationCodes { get; set; }

    public virtual DbSet<NupSysMainMenu> NupSysMainMenus { get; set; }

    public virtual DbSet<NupSysMainMenuWordsMapping> NupSysMainMenuWordsMappings { get; set; }

    public virtual DbSet<NupSysMarquee> NupSysMarquees { get; set; }

    public virtual DbSet<NupSysMenuCache> NupSysMenuCaches { get; set; }

    public virtual DbSet<NupSysMenuControl> NupSysMenuControls { get; set; }

    public virtual DbSet<NupSysMobileAuthList> NupSysMobileAuthLists { get; set; }

    public virtual DbSet<NupSysOidcsetting> NupSysOidcsettings { get; set; }

    public virtual DbSet<NupSysOrganizationLog> NupSysOrganizationLogs { get; set; }

    public virtual DbSet<NupSysOtherMemu> NupSysOtherMemus { get; set; }

    public virtual DbSet<NupSysOtpkey> NupSysOtpkeys { get; set; }

    public virtual DbSet<NupSysPage> NupSysPages { get; set; }

    public virtual DbSet<NupSysPageEPart> NupSysPageEParts { get; set; }

    public virtual DbSet<NupSysPageEPartWordsMapping> NupSysPageEPartWordsMappings { get; set; }

    public virtual DbSet<NupSysPageItemList> NupSysPageItemLists { get; set; }

    public virtual DbSet<NupSysPageItemListWordsMapping> NupSysPageItemListWordsMappings { get; set; }

    public virtual DbSet<NupSysPageItemModel> NupSysPageItemModels { get; set; }

    public virtual DbSet<NupSysPageItemModelWordsMapping> NupSysPageItemModelWordsMappings { get; set; }

    public virtual DbSet<NupSysPageItemTypeList> NupSysPageItemTypeLists { get; set; }

    public virtual DbSet<NupSysPageItemTypeListWordsMapping> NupSysPageItemTypeListWordsMappings { get; set; }

    public virtual DbSet<NupSysPageWordsMapping> NupSysPageWordsMappings { get; set; }

    public virtual DbSet<NupSysParam> NupSysParams { get; set; }

    public virtual DbSet<NupSysPersonalMenu> NupSysPersonalMenus { get; set; }

    public virtual DbSet<NupSysPersonalMenuWordsMapping> NupSysPersonalMenuWordsMappings { get; set; }

    public virtual DbSet<NupSysSearch> NupSysSearches { get; set; }

    public virtual DbSet<NupSysSearchFilter> NupSysSearchFilters { get; set; }

    public virtual DbSet<NupSysSearchFilterDisplay> NupSysSearchFilterDisplays { get; set; }

    public virtual DbSet<NupSysSearchFilterWordsMapping> NupSysSearchFilterWordsMappings { get; set; }

    public virtual DbSet<NupSysSearchWordsMapping> NupSysSearchWordsMappings { get; set; }

    public virtual DbSet<NupSysSecurity> NupSysSecurities { get; set; }

    public virtual DbSet<NupSysSettingMenuList> NupSysSettingMenuLists { get; set; }

    public virtual DbSet<NupSysSettingMenuListWordsMapping> NupSysSettingMenuListWordsMappings { get; set; }

    public virtual DbSet<NupSysSsolog> NupSysSsologs { get; set; }

    public virtual DbSet<NupSysSsotoken> NupSysSsotokens { get; set; }

    public virtual DbSet<NupSysStrConv> NupSysStrConvs { get; set; }

    public virtual DbSet<NupSysSubMenuList> NupSysSubMenuLists { get; set; }

    public virtual DbSet<NupSysSubMenuListWordsMapping> NupSysSubMenuListWordsMappings { get; set; }

    public virtual DbSet<NupSysSystem> NupSysSystems { get; set; }

    public virtual DbSet<NupSysSystemType> NupSysSystemTypes { get; set; }

    public virtual DbSet<NupSysSystemWordsMapping> NupSysSystemWordsMappings { get; set; }

    public virtual DbSet<NupSysWebSocketConnection> NupSysWebSocketConnections { get; set; }

    public virtual DbSet<NupSysWebSocketList> NupSysWebSocketLists { get; set; }

    public virtual DbSet<NupSysWebSocketUser> NupSysWebSocketUsers { get; set; }

    public virtual DbSet<NupSysWebStyle> NupSysWebStyles { get; set; }

    public virtual DbSet<NupSysWordsMapping> NupSysWordsMappings { get; set; }

    public virtual DbSet<NupUiAccountList> NupUiAccountLists { get; set; }

    public virtual DbSet<NupUiBpmprofile> NupUiBpmprofiles { get; set; }

    public virtual DbSet<NupUiBpmprofileProcessControl> NupUiBpmprofileProcessControls { get; set; }

    public virtual DbSet<NupUiCustomComponent> NupUiCustomComponents { get; set; }

    public virtual DbSet<NupUiCustomerUicomponent> NupUiCustomerUicomponents { get; set; }

    public virtual DbSet<NupUiDeployList> NupUiDeployLists { get; set; }

    public virtual DbSet<NupUiDpsdataHistory> NupUiDpsdataHistories { get; set; }

    public virtual DbSet<NupUiDpsdatum> NupUiDpsdata { get; set; }

    public virtual DbSet<NupUiDpsregistry> NupUiDpsregistries { get; set; }

    public virtual DbSet<NupUiFileList> NupUiFileLists { get; set; }

    public virtual DbSet<NupUiLangDataList> NupUiLangDataLists { get; set; }

    public virtual DbSet<NupUiLog> NupUiLogs { get; set; }

    public virtual DbSet<NupUiRegularExpression> NupUiRegularExpressions { get; set; }

    public virtual DbSet<NupUiRegularExpressionCustom> NupUiRegularExpressionCustoms { get; set; }

    public virtual DbSet<NupUiRenderDataLog> NupUiRenderDataLogs { get; set; }

    public virtual DbSet<NupUiRenderDatum> NupUiRenderData { get; set; }

    public virtual DbSet<NupUiRoleInfo> NupUiRoleInfos { get; set; }

    public virtual DbSet<NupUiRoleStruct> NupUiRoleStructs { get; set; }

    public virtual DbSet<NupUiSapprofile> NupUiSapprofiles { get; set; }

    public virtual DbSet<NupUiSqlprofile> NupUiSqlprofiles { get; set; }

    public virtual DbSet<NupUiTag> NupUiTags { get; set; }

    public virtual DbSet<NupUiTagsDetail> NupUiTagsDetails { get; set; }

    public virtual DbSet<NupUiUidataHistory> NupUiUidataHistories { get; set; }

    public virtual DbSet<NupUiUidatum> NupUiUidata { get; set; }

    public virtual DbSet<NupUiUiimportBpmprofile> NupUiUiimportBpmprofiles { get; set; }

    public virtual DbSet<NupUiUiimportBpmprofileProcessControl> NupUiUiimportBpmprofileProcessControls { get; set; }

    public virtual DbSet<NupUiUiimportDatum> NupUiUiimportData { get; set; }

    public virtual DbSet<NupUiUiimportDpsdatum> NupUiUiimportDpsdata { get; set; }

    public virtual DbSet<NupUiUitemplateDatum> NupUiUitemplateData { get; set; }

    public virtual DbSet<NupUiVersion> NupUiVersions { get; set; }

    public virtual DbSet<NupUiViewRegularExpression> NupUiViewRegularExpressions { get; set; }

    public virtual DbSet<NupUiWebApiprofile> NupUiWebApiprofiles { get; set; }

    public virtual DbSet<NupViewDept> NupViewDepts { get; set; }

    public virtual DbSet<NupViewMember> NupViewMembers { get; set; }

    public virtual DbSet<NupViewMenuControl> NupViewMenuControls { get; set; }

    public virtual DbSet<Schema> Schemas { get; set; }

    public virtual DbSet<SystemLogHtmlImg> SystemLogHtmlImgs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Initial Catalog=NUP;Persist Security Info=False;User ID=sa;Password=123456;Encrypt=False;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppActivatedWhitelist>(entity =>
        {
            entity.HasKey(e => e.AccountId);

            entity.ToTable("APP_Activated_whitelist");

            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("AccountID");
            entity.Property(e => e.UpdatedateLog)
                .HasColumnType("datetime")
                .HasColumnName("Updatedate_log");
            entity.Property(e => e.UpdaterLog)
                .HasMaxLength(50)
                .HasColumnName("Updater_log");
            entity.Property(e => e.UserName).HasMaxLength(50);
        });

        modelBuilder.Entity<EipDataDeptExtra>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("EIP_data_DeptEXTRA");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .HasColumnName("DeptID");
            entity.Property(e => e.IValue)
                .HasColumnType("ntext")
                .HasColumnName("iVALUE");
            entity.Property(e => e.Items)
                .HasMaxLength(50)
                .HasColumnName("ITEMs");
        });

        modelBuilder.Entity<F7organLviewCurrDept>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("F7Organ_LView_CurrDept");

            entity.Property(e => e.CompanyId)
                .HasMaxLength(36)
                .HasColumnName("CompanyID");
            entity.Property(e => e.DeptId)
                .HasMaxLength(64)
                .HasColumnName("DeptID");
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.GradeId)
                .HasMaxLength(64)
                .HasColumnName("GradeID");
            entity.Property(e => e.GradeName).HasMaxLength(128);
            entity.Property(e => e.Lang).HasMaxLength(10);
            entity.Property(e => e.ParentDept).HasMaxLength(64);
            entity.Property(e => e.ShowDeptName)
                .HasMaxLength(264)
                .HasColumnName("showDeptName");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(64);
        });

        modelBuilder.Entity<F7organLviewCurrMember>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("F7Organ_LView_CurrMember");

            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("AccountID");
            entity.Property(e => e.Agent1st).HasMaxLength(64);
            entity.Property(e => e.Agent2nd).HasMaxLength(64);
            entity.Property(e => e.CompanyId)
                .HasMaxLength(36)
                .HasColumnName("CompanyID");
            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .HasColumnName("DeptID");
            entity.Property(e => e.DeptName).HasMaxLength(128);
            entity.Property(e => e.Lang).HasMaxLength(10);
            entity.Property(e => e.MemberName).HasMaxLength(128);
            entity.Property(e => e.Photograph).HasMaxLength(255);
            entity.Property(e => e.TitleCaption).HasMaxLength(128);
            entity.Property(e => e.TitleId)
                .HasMaxLength(50)
                .HasColumnName("TitleID");
            entity.Property(e => e.WorkCalendarId)
                .HasMaxLength(50)
                .HasColumnName("WorkCalendarID");
        });

        modelBuilder.Entity<F7organLviewCurrRole>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("F7Organ_LView_CurrRole");

            entity.Property(e => e.AtomId)
                .HasMaxLength(64)
                .HasColumnName("AtomID");
            entity.Property(e => e.AtomName).HasMaxLength(128);
            entity.Property(e => e.ChangedName).HasMaxLength(128);
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.Lang).HasMaxLength(10);
            entity.Property(e => e.RoleId)
                .HasMaxLength(64)
                .HasColumnName("RoleID");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(64);
        });

        modelBuilder.Entity<F7organLviewRole>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("F7Organ_LView_Role");

            entity.Property(e => e.AtomId)
                .HasMaxLength(64)
                .HasColumnName("AtomID");
            entity.Property(e => e.AtomName).HasMaxLength(128);
            entity.Property(e => e.ChangedName).HasMaxLength(128);
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.Lang).HasMaxLength(10);
            entity.Property(e => e.RoleId)
                .HasMaxLength(64)
                .HasColumnName("RoleID");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(64);
        });

        modelBuilder.Entity<F7organLviewRoleInfo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("F7Organ_LView_RoleInfo");

            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.Lang).HasMaxLength(10);
            entity.Property(e => e.RoleId)
                .HasMaxLength(50)
                .HasColumnName("RoleID");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChangedName).HasMaxLength(128);
        });

        modelBuilder.Entity<F7organViewCurrDept>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("F7Organ_View_CurrDept");

            entity.Property(e => e.DeptId)
                .HasMaxLength(64)
                .HasColumnName("DeptID");
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.GradeId)
                .HasMaxLength(64)
                .HasColumnName("GradeID");
            entity.Property(e => e.GradeName).HasMaxLength(128);
            entity.Property(e => e.ParentDept).HasMaxLength(64);
            entity.Property(e => e.ShowDeptName)
                .HasMaxLength(267)
                .HasColumnName("showDeptName");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(64);
        });

        modelBuilder.Entity<F7organViewCurrDeptTree>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("F7Organ_View_CurrDeptTree");

            entity.Property(e => e.CompanyId)
                .HasMaxLength(36)
                .HasColumnName("CompanyID");
            entity.Property(e => e.DeptBoss).HasMaxLength(50);
            entity.Property(e => e.DeptId)
                .HasMaxLength(64)
                .HasColumnName("DeptID");
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.EnterpriseId)
                .HasMaxLength(36)
                .HasColumnName("EnterpriseID");
            entity.Property(e => e.GradeId)
                .HasMaxLength(64)
                .HasColumnName("GradeID");
            entity.Property(e => e.GradeName).HasMaxLength(128);
            entity.Property(e => e.ParentDept).HasMaxLength(64);
            entity.Property(e => e.ShowDeptName)
                .HasMaxLength(267)
                .HasColumnName("showDeptName");
            entity.Property(e => e.TitleName).HasMaxLength(128);
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(64);
        });

        modelBuilder.Entity<F7organViewCurrMember>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("F7Organ_View_CurrMember");

            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("AccountID");
            entity.Property(e => e.Agent1st).HasMaxLength(64);
            entity.Property(e => e.Agent2nd).HasMaxLength(64);
            entity.Property(e => e.CompanyId)
                .HasMaxLength(36)
                .HasColumnName("CompanyID");
            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .HasColumnName("DeptID");
            entity.Property(e => e.DeptName).HasMaxLength(128);
            entity.Property(e => e.MemberName).HasMaxLength(128);
            entity.Property(e => e.TitleCaption).HasMaxLength(128);
            entity.Property(e => e.TitleId)
                .HasMaxLength(50)
                .HasColumnName("TitleID");
            entity.Property(e => e.ViewCompanyId)
                .HasMaxLength(4000)
                .HasColumnName("ViewCompanyID");
        });

        modelBuilder.Entity<F7tepLviewFavoriteGroupMember>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("F7Tep_LView_FavoriteGroup_Members");

            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .HasColumnName("DeptID");
            entity.Property(e => e.DeptName).HasMaxLength(128);
            entity.Property(e => e.Lang).HasMaxLength(10);
            entity.Property(e => e.MemberName).HasMaxLength(128);
            entity.Property(e => e.Photograph).HasMaxLength(255);
            entity.Property(e => e.TitleCaption).HasMaxLength(128);
            entity.Property(e => e.UserId)
                .HasMaxLength(50)
                .HasColumnName("UserID");
        });

        modelBuilder.Entity<F7tepViewFavoriteGroupMember>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("F7Tep_View_FavoriteGroup_Members");

            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .HasColumnName("DeptID");
            entity.Property(e => e.DeptName).HasMaxLength(128);
            entity.Property(e => e.MemberName).HasMaxLength(128);
            entity.Property(e => e.OwnerId)
                .HasMaxLength(50)
                .HasColumnName("OwnerID");
            entity.Property(e => e.TitleCaption).HasMaxLength(128);
            entity.Property(e => e.UserId)
                .HasMaxLength(50)
                .HasColumnName("UserID");
        });

        modelBuilder.Entity<Fse7enLangDeptGradeInfo>(entity =>
        {
            entity.HasKey(e => e.IdentityId).HasName("PK_FSe7en_Lang_DeptGrade");

            entity.ToTable("FSe7en_Lang_DeptGradeInfo");

            entity.Property(e => e.IdentityId).HasColumnName("IdentityID");
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.GradeId)
                .HasMaxLength(50)
                .HasColumnName("GradeID");
            entity.Property(e => e.Lang).HasMaxLength(10);
        });

        modelBuilder.Entity<Fse7enLangDeptInfo>(entity =>
        {
            entity.HasKey(e => e.IdentityId).HasName("PK_FSe7en_Lang_Dept");

            entity.ToTable("FSe7en_Lang_DeptInfo");

            entity.Property(e => e.IdentityId).HasColumnName("IdentityID");
            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .HasColumnName("DeptID");
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.Lang).HasMaxLength(10);
        });

        modelBuilder.Entity<Fse7enLangJobTitle2Grade>(entity =>
        {
            entity.HasKey(e => e.IdentityId).HasName("PK_FSe7en_Lang_JobTitle");

            entity.ToTable("FSe7en_Lang_JobTitle2Grade");

            entity.Property(e => e.IdentityId).HasColumnName("IdentityID");
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.Lang).HasMaxLength(10);
            entity.Property(e => e.TitleId)
                .HasMaxLength(50)
                .HasColumnName("TitleID");
        });

        modelBuilder.Entity<Fse7enLangMemberInfo>(entity =>
        {
            entity.HasKey(e => e.IdentityId).HasName("PK_FSe7en_Lang_Member");

            entity.ToTable("FSe7en_Lang_MemberInfo");

            entity.Property(e => e.IdentityId).HasColumnName("IdentityID");
            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("AccountID");
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.Lang).HasMaxLength(10);
        });

        modelBuilder.Entity<Fse7enLangRoleInfo>(entity =>
        {
            entity.HasKey(e => e.IdentityId).HasName("PK_FSe7en_Lang_Role");

            entity.ToTable("FSe7en_Lang_RoleInfo");

            entity.Property(e => e.IdentityId).HasColumnName("IdentityID");
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.Lang).HasMaxLength(10);
            entity.Property(e => e.RoleId)
                .HasMaxLength(50)
                .HasColumnName("RoleID");
        });

        modelBuilder.Entity<Fse7enOrgAuthorityChartGrade>(entity =>
        {
            entity.HasKey(e => e.AutoCounter);

            entity.ToTable("FSe7en_Org_AuthorityChartGrade");

            entity.Property(e => e.AutoCounter).ValueGeneratedNever();
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.AtomId)
                .HasMaxLength(50)
                .HasColumnName("AtomID");
            entity.Property(e => e.AuthChartId)
                .HasMaxLength(50)
                .HasColumnName("AuthChartID");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(50);
        });

        modelBuilder.Entity<Fse7enOrgAuthorityChartInfo>(entity =>
        {
            entity.HasKey(e => e.AutoCounter);

            entity.ToTable("FSe7en_Org_AuthorityChartInfo");

            entity.Property(e => e.AutoCounter).ValueGeneratedNever();
            entity.Property(e => e.AuthChartId)
                .HasMaxLength(50)
                .HasColumnName("AuthChartID");
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(50);
        });

        modelBuilder.Entity<Fse7enOrgDeptGradeInfo>(entity =>
        {
            entity.HasKey(e => e.AutoCounter);

            entity.ToTable("FSe7en_Org_DeptGradeInfo");

            entity.Property(e => e.AutoCounter).ValueGeneratedNever();
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.GradeId)
                .HasMaxLength(64)
                .HasColumnName("GradeID");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(64);
        });

        modelBuilder.Entity<Fse7enOrgDeptInfo>(entity =>
        {
            entity.HasKey(e => e.DeptId).HasName("PK__FSe7en_O__0148818E47A6A41B");

            entity.ToTable("FSe7en_Org_DeptInfo", tb =>
                {
                    tb.HasTrigger("ISO_Dept_Add");
                    tb.HasTrigger("ISO_Dept_DELETE");
                    tb.HasTrigger("ISO_Dept_Update_1");
                });

            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .HasColumnName("DeptID");
            entity.Property(e => e.Boss1st).HasMaxLength(50);
            entity.Property(e => e.CategoryId).HasColumnName("Category_ID");
            entity.Property(e => e.CcList)
                .HasMaxLength(1000)
                .HasColumnName("CC_List");
            entity.Property(e => e.CcListId)
                .HasMaxLength(1000)
                .HasColumnName("CC_List_ID");
            entity.Property(e => e.CcListValue)
                .HasMaxLength(1000)
                .HasColumnName("CC_List_Value");
            entity.Property(e => e.CheckFlag).HasColumnName("Check_Flag");
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.ExcelLimit).HasColumnName("Excel_Limit");
            entity.Property(e => e.HrCode).HasMaxLength(36);
            entity.Property(e => e.PartnerManager).HasMaxLength(50);
            entity.Property(e => e.ReSendFlag).HasColumnName("ReSend_Flag");
            entity.Property(e => e.RelatedTags).HasMaxLength(255);
            entity.Property(e => e.Remark).HasMaxLength(500);
            entity.Property(e => e.SendFlag).HasColumnName("Send_Flag");
            entity.Property(e => e.SqlString).HasColumnName("SQL_String");
            entity.Property(e => e.Stamp).HasMaxLength(255);
            entity.Property(e => e.TrainingId)
                .HasMaxLength(50)
                .HasColumnName("Training_ID");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("Update_Time");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(50);
        });

        modelBuilder.Entity<Fse7enOrgDeptNestedModel>(entity =>
        {
            entity.HasKey(e => e.DeptId);

            entity.ToTable("FSe7en_Org_DeptNestedModel");

            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .HasColumnName("DeptID");
        });

        modelBuilder.Entity<Fse7enOrgDeptStruct>(entity =>
        {
            entity.HasKey(e => e.AutoCounter).HasName("PK__FSe7en_Org_DeptS__0FEC5ADD");

            entity.ToTable("FSe7en_Org_DeptStruct", tb =>
                {
                    tb.HasTrigger("ISO_Dept_DELETE_1");
                    tb.HasTrigger("ISO_Dept_Update");
                    tb.HasTrigger("tr_EIP_DeptChangeParent");
                    tb.HasTrigger("tr_FSe7en_Org_DeptStruct");
                    tb.HasTrigger("tr_NUP_CreateLogo");
                    tb.HasTrigger("tr_NUP_CreateLogo_Del");
                });

            entity.HasIndex(e => new { e.DeptId, e.Enabled }, "FSe7en_Org_DeptStruct_INDEX001");

            entity.Property(e => e.AutoCounter).ValueGeneratedNever();
            entity.Property(e => e.CompanyId)
                .HasMaxLength(36)
                .HasColumnName("CompanyID");
            entity.Property(e => e.DeptId)
                .HasMaxLength(64)
                .HasColumnName("DeptID");
            entity.Property(e => e.EnterpriseId)
                .HasMaxLength(36)
                .HasColumnName("EnterpriseID");
            entity.Property(e => e.GradeId)
                .HasMaxLength(64)
                .HasColumnName("GradeID");
            entity.Property(e => e.ParentDept).HasMaxLength(64);
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(64);
        });

        modelBuilder.Entity<Fse7enOrgFormDelegateAgent>(entity =>
        {
            entity.HasKey(e => e.AutoCounter);

            entity.ToTable("FSe7en_Org_FormDelegateAgent");

            entity.Property(e => e.AutoCounter).ValueGeneratedNever();
            entity.Property(e => e.AtomId)
                .HasMaxLength(50)
                .HasColumnName("AtomID");
            entity.Property(e => e.DelegateId)
                .HasMaxLength(50)
                .HasColumnName("DelegateID");
            entity.Property(e => e.PeriodEnd).HasColumnType("datetime");
            entity.Property(e => e.PeriodStart).HasColumnType("datetime");
            entity.Property(e => e.TimeEnd).HasColumnType("datetime");
            entity.Property(e => e.TimeStart).HasColumnType("datetime");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(50);
        });

        modelBuilder.Entity<Fse7enOrgFormDelegateInfo>(entity =>
        {
            entity.HasKey(e => e.AutoCounter);

            entity.ToTable("FSe7en_Org_FormDelegateInfo");

            entity.Property(e => e.AutoCounter).ValueGeneratedNever();
            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("AccountID");
            entity.Property(e => e.DelegateId)
                .HasMaxLength(50)
                .HasColumnName("DelegateID");
            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .HasColumnName("DeptID");
            entity.Property(e => e.DiagramIdentify).HasMaxLength(50);
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(50);
        });

        modelBuilder.Entity<Fse7enOrgJobTitle2Grade>(entity =>
        {
            entity.HasKey(e => e.AutoCounter);

            entity.ToTable("FSe7en_Org_JobTitle2Grade", tb =>
                {
                    tb.HasTrigger("ISO_Title_DELETE");
                    tb.HasTrigger("ISO_Title_Update");
                    tb.HasTrigger("tr_FSe7en_Org_JobTitle2Grade");
                });

            entity.Property(e => e.AutoCounter).ValueGeneratedNever();
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("CompanyID");
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.TitleId)
                .HasMaxLength(64)
                .HasColumnName("TitleID");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(64);
        });

        modelBuilder.Entity<Fse7enOrgMemberInfo>(entity =>
        {
            entity.HasKey(e => e.AccountId).HasName("PK__FSe7en_Org_Membe__7CD98669");

            entity.ToTable("FSe7en_Org_MemberInfo", tb =>
                {
                    tb.HasTrigger("ISO_Auth_ADD");
                    tb.HasTrigger("ISO_Auth_DELETE");
                    tb.HasTrigger("ISO_Auth_Update");
                });

            entity.Property(e => e.AccountId)
                .HasMaxLength(64)
                .HasColumnName("AccountID");
            entity.Property(e => e.AdAccount)
                .HasMaxLength(250)
                .HasColumnName("AD_Account");
            entity.Property(e => e.Agent1st).HasMaxLength(64);
            entity.Property(e => e.Agent2nd).HasMaxLength(64);
            entity.Property(e => e.AuthSequence).HasColumnName("Auth_Sequence");
            entity.Property(e => e.AzureAccount).HasMaxLength(100);
            entity.Property(e => e.Birthday).HasColumnType("date");
            entity.Property(e => e.ChangePswtag).HasColumnName("ChangePSWTag");
            entity.Property(e => e.City).HasMaxLength(255);
            entity.Property(e => e.ClassId)
                .HasMaxLength(3)
                .HasColumnName("ClassID");
            entity.Property(e => e.Company).HasMaxLength(128);
            entity.Property(e => e.Country).HasMaxLength(64);
            entity.Property(e => e.CountryName).HasMaxLength(64);
            entity.Property(e => e.DefaultLang).HasMaxLength(50);
            entity.Property(e => e.DefaultTimezoneId).HasColumnName("DefaultTimezoneID");
            entity.Property(e => e.Department).HasMaxLength(128);
            entity.Property(e => e.DeviceToken).HasMaxLength(200);
            entity.Property(e => e.DirectReports).HasMaxLength(255);
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("EMail");
            entity.Property(e => e.ExpirationDate).HasColumnType("datetime");
            entity.Property(e => e.Fax).HasMaxLength(64);
            entity.Property(e => e.FcmdeviceToken)
                .HasMaxLength(255)
                .HasColumnName("FCMDeviceToken");
            entity.Property(e => e.FirstName).HasMaxLength(255);
            entity.Property(e => e.GoogleDeviceToken).HasMaxLength(200);
            entity.Property(e => e.GoogleId)
                .HasMaxLength(200)
                .HasColumnName("GoogleID");
            entity.Property(e => e.GooglePsw)
                .HasMaxLength(200)
                .HasColumnName("GooglePSW");
            entity.Property(e => e.HomePage).HasMaxLength(255);
            entity.Property(e => e.HomePhone).HasMaxLength(64);
            entity.Property(e => e.IpPhone).HasMaxLength(64);
            entity.Property(e => e.LastName).HasMaxLength(64);
            entity.Property(e => e.LdapServer).HasMaxLength(50);
            entity.Property(e => e.LockDate)
                .HasColumnType("datetime")
                .HasColumnName("Lock_Date");
            entity.Property(e => e.LockFlag).HasColumnName("Lock_Flag");
            entity.Property(e => e.LoginValidToken).HasMaxLength(100);
            entity.Property(e => e.Manager).HasMaxLength(128);
            entity.Property(e => e.MidInitial).HasMaxLength(64);
            entity.Property(e => e.Mobile).HasMaxLength(64);
            entity.Property(e => e.Nickname)
                .HasMaxLength(50)
                .HasColumnName("nickname");
            entity.Property(e => e.OfficeName).HasMaxLength(255);
            entity.Property(e => e.OnlineDate)
                .HasColumnType("datetime")
                .HasColumnName("OnlineDATE");
            entity.Property(e => e.OpenFlag).HasColumnName("Open_Flag");
            entity.Property(e => e.OtherFax).HasMaxLength(64);
            entity.Property(e => e.OtherHomePage).HasMaxLength(255);
            entity.Property(e => e.OtherHomePhone).HasMaxLength(64);
            entity.Property(e => e.OtherIpPhone).HasMaxLength(64);
            entity.Property(e => e.OtherMobile).HasMaxLength(64);
            entity.Property(e => e.OtherPager).HasMaxLength(64);
            entity.Property(e => e.OtherTelephone).HasMaxLength(64);
            entity.Property(e => e.OutsideIp).HasColumnName("Outside_IP");
            entity.Property(e => e.Pager).HasMaxLength(64);
            entity.Property(e => e.Password).HasMaxLength(128);
            entity.Property(e => e.Photograph).HasMaxLength(255);
            entity.Property(e => e.PostOfficeBox).HasMaxLength(64);
            entity.Property(e => e.PwChangeDate)
                .HasColumnType("datetime")
                .HasColumnName("PW_Change_Date");
            entity.Property(e => e.RelatedTags).HasMaxLength(255);
            entity.Property(e => e.SecureId)
                .HasMaxLength(36)
                .HasColumnName("SecureID");
            entity.Property(e => e.SessionId).HasMaxLength(200);
            entity.Property(e => e.Stamp).HasMaxLength(255);
            entity.Property(e => e.State).HasMaxLength(255);
            entity.Property(e => e.StreetAddress).HasMaxLength(255);
            entity.Property(e => e.SystemId)
                .HasMaxLength(255)
                .HasColumnName("SystemID");
            entity.Property(e => e.TelephoneNumber).HasMaxLength(64);
            entity.Property(e => e.Title).HasMaxLength(128);
            entity.Property(e => e.ViewCompanyId)
                .HasMaxLength(4000)
                .HasColumnName("ViewCompanyID");
            entity.Property(e => e.ViewCompanyName).HasMaxLength(4000);
            entity.Property(e => e.WeChatId)
                .HasMaxLength(50)
                .HasColumnName("WeChatID");
            entity.Property(e => e.WebSocketId)
                .HasMaxLength(64)
                .HasColumnName("WebSocketID");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhenCreated).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(64);
            entity.Property(e => e.Zip).HasMaxLength(64);
        });

        modelBuilder.Entity<Fse7enOrgMemberStruct>(entity =>
        {
            entity.HasKey(e => e.AutoCounter).HasName("PK__FSe7en_Org_Membe__7EC1CEDB");

            entity.ToTable("FSe7en_Org_MemberStruct", tb =>
                {
                    tb.HasTrigger("ISO_Auth_Update_1");
                    tb.HasTrigger("tr_FSe7en_Org_MemberStruct");
                });

            entity.HasIndex(e => new { e.AccountId, e.Enabled }, "FSe7en_Org_MemberStruct_ForAuth");

            entity.Property(e => e.AutoCounter).ValueGeneratedNever();
            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("AccountID");
            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .HasColumnName("DeptID");
            entity.Property(e => e.Instructor).HasMaxLength(50);
            entity.Property(e => e.MemberKey).HasMaxLength(50);
            entity.Property(e => e.PersonalAide).HasMaxLength(50);
            entity.Property(e => e.TitleId)
                .HasMaxLength(50)
                .HasColumnName("TitleID");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(50);
            entity.Property(e => e.WorkCalendarId)
                .HasMaxLength(50)
                .HasColumnName("WorkCalendarID");
        });

        modelBuilder.Entity<Fse7enOrgRoleInfo>(entity =>
        {
            entity.HasKey(e => e.AutoCounter);

            entity.ToTable("FSe7en_Org_RoleInfo", tb =>
                {
                    tb.HasTrigger("ISO_Group_DELETE");
                    tb.HasTrigger("ISO_Group_Update");
                });

            entity.Property(e => e.AutoCounter).ValueGeneratedNever();
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("EMail");
            entity.Property(e => e.Json1).HasColumnName("JSON1");
            entity.Property(e => e.Json2).HasColumnName("JSON2");
            entity.Property(e => e.Notes).HasMaxLength(100);
            entity.Property(e => e.OpenDeptId).HasColumnName("Open_Dept_ID");
            entity.Property(e => e.OpenDeptPrompt).HasColumnName("Open_Dept_Prompt");
            entity.Property(e => e.OpenDeptValue).HasColumnName("Open_Dept_Value");
            entity.Property(e => e.OpenPeopleId).HasColumnName("Open_People_ID");
            entity.Property(e => e.OpenPeoplePrompt).HasColumnName("Open_People_Prompt");
            entity.Property(e => e.OpenPeopleValue).HasColumnName("Open_People_Value");
            entity.Property(e => e.OwnerId)
                .HasMaxLength(50)
                .HasColumnName("Owner_ID");
            entity.Property(e => e.RoleId)
                .HasMaxLength(50)
                .HasColumnName("RoleID");
            entity.Property(e => e.UserLang).HasMaxLength(500);
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(50);
        });

        modelBuilder.Entity<Fse7enOrgRoleStruct>(entity =>
        {
            entity.HasKey(e => e.AutoCounter);

            entity.ToTable("FSe7en_Org_RoleStruct");

            entity.Property(e => e.AutoCounter).ValueGeneratedNever();
            entity.Property(e => e.AtomId)
                .HasMaxLength(64)
                .HasColumnName("AtomID");
            entity.Property(e => e.RoleId)
                .HasMaxLength(64)
                .HasColumnName("RoleID");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(64);
        });

        modelBuilder.Entity<Fse7enOrgSpecificRightAccount>(entity =>
        {
            entity.HasKey(e => e.AutoCounter);

            entity.ToTable("FSe7en_Org_SpecificRightAccount");

            entity.Property(e => e.AutoCounter).ValueGeneratedNever();
            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("AccountID");
            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .HasColumnName("DeptID");
            entity.Property(e => e.RightId)
                .HasMaxLength(50)
                .HasColumnName("RightID");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(50);
        });

        modelBuilder.Entity<Fse7enOrgSpecificRightInfo>(entity =>
        {
            entity.HasKey(e => e.AutoCounter);

            entity.ToTable("FSe7en_Org_SpecificRightInfo");

            entity.Property(e => e.AutoCounter).ValueGeneratedNever();
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.Inheritance).HasMaxLength(64);
            entity.Property(e => e.RightId)
                .HasMaxLength(50)
                .HasColumnName("RightID");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(50);
        });

        modelBuilder.Entity<Fse7enOrgVersionComment>(entity =>
        {
            entity.HasKey(e => e.Version);

            entity.ToTable("FSe7en_Org_VersionComment");

            entity.Property(e => e.Version).ValueGeneratedNever();
            entity.Property(e => e.Comment).HasMaxLength(256);
        });

        modelBuilder.Entity<Fse7enSysNonWorkday>(entity =>
        {
            entity.HasKey(e => e.NonWorkId);

            entity.ToTable("FSe7en_Sys_NonWorkday");

            entity.Property(e => e.NonWorkId)
                .HasMaxLength(50)
                .HasColumnName("NonWorkID");
            entity.Property(e => e.CatalogId)
                .HasMaxLength(50)
                .HasColumnName("CatalogID");
            entity.Property(e => e.CountryName).HasMaxLength(8);
            entity.Property(e => e.DisplayName).HasMaxLength(64);
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.OffsetUtc)
                .HasColumnType("decimal(4, 1)")
                .HasColumnName("OffsetUTC");
            entity.Property(e => e.OnceDate).HasColumnType("datetime");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(50);
        });

        modelBuilder.Entity<Fse7enSysWorkCalendarCatalog>(entity =>
        {
            entity.HasKey(e => e.CatalogId).HasName("PK__FSe7en_S__C2513B48A550617C");

            entity.ToTable("FSe7en_Sys_WorkCalendarCatalog");

            entity.Property(e => e.CatalogId)
                .HasMaxLength(64)
                .HasColumnName("CatalogID");
            entity.Property(e => e.DisplayName).HasMaxLength(64);
            entity.Property(e => e.OffsetUtc).HasColumnName("OffsetUTC");
            entity.Property(e => e.TimeZoneId)
                .HasMaxLength(64)
                .HasColumnName("TimeZoneID");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(64);
        });

        modelBuilder.Entity<Fse7enTepApilog>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("FSe7en_Tep_APILog");

            entity.Property(e => e.UniqueId)
                .ValueGeneratedNever()
                .HasColumnName("UniqueID");
            entity.Property(e => e.ClientIp)
                .HasMaxLength(50)
                .HasColumnName("ClientIP");
            entity.Property(e => e.Provider).HasMaxLength(50);
            entity.Property(e => e.RequestTime).HasColumnType("datetime");
            entity.Property(e => e.Requester).HasMaxLength(50);
            entity.Property(e => e.Rstatus).HasColumnName("RStatus");
            entity.Property(e => e.Rvalue).HasColumnName("RValue");
        });

        modelBuilder.Entity<Fse7enTepApireSendLog>(entity =>
        {
            entity.HasKey(e => e.ReSendId).HasName("PK_FSe7en_Tep_APIResendLog");

            entity.ToTable("FSe7en_Tep_APIReSendLog");

            entity.Property(e => e.ReSendId)
                .ValueGeneratedNever()
                .HasColumnName("ReSendID");
            entity.Property(e => e.ParentUniqueId).HasColumnName("ParentUniqueID");
        });

        modelBuilder.Entity<Fse7enTepApproverSubFieldSetting>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("FSe7en_Tep_ApproverSubFieldSetting");

            entity.Property(e => e.UniqueId)
                .ValueGeneratedNever()
                .HasColumnName("UniqueID");
            entity.Property(e => e.Caption).HasMaxLength(50);
            entity.Property(e => e.FieldName).HasMaxLength(50);
            entity.Property(e => e.FieldType).HasMaxLength(50);
            entity.Property(e => e.Identify).HasMaxLength(50);
            entity.Property(e => e.Lang).HasMaxLength(10);
            entity.Property(e => e.SortId).HasColumnName("SortID");
        });

        modelBuilder.Entity<Fse7enTepFavoriteGroup>(entity =>
        {
            entity.HasKey(e => e.AutoCounter);

            entity.ToTable("FSe7en_Tep_FavoriteGroup");

            entity.Property(e => e.AutoCounter).ValueGeneratedNever();
            entity.Property(e => e.DisplayName).HasMaxLength(50);
            entity.Property(e => e.OwnerId)
                .HasMaxLength(50)
                .HasColumnName("OwnerID");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(50);
        });

        modelBuilder.Entity<Fse7enTepFavoriteGroupMember>(entity =>
        {
            entity.HasKey(e => e.AutoCounter);

            entity.ToTable("FSe7en_Tep_FavoriteGroup_Members");

            entity.Property(e => e.AutoCounter).ValueGeneratedNever();
            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .HasColumnName("DeptID");
            entity.Property(e => e.UserId)
                .HasMaxLength(50)
                .HasColumnName("UserID");
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(50);
        });

        modelBuilder.Entity<Fse7enTepLanguageSetting>(entity =>
        {
            entity.HasKey(e => e.LanguageId);

            entity.ToTable("FSe7en_Tep_LanguageSetting");

            entity.Property(e => e.LanguageId)
                .HasMaxLength(10)
                .HasColumnName("LanguageID");
            entity.Property(e => e.LanguageName).HasMaxLength(50);
            entity.Property(e => e.SortId).HasColumnName("SortID");
        });

        modelBuilder.Entity<Fse7enTepLayoutPrintItem>(entity =>
        {
            entity.HasKey(e => e.LayoutId).HasName("PK_FSe7en_Tep_FormManageLayoutPrintItem");

            entity.ToTable("FSe7en_Tep_LayoutPrintItem");

            entity.Property(e => e.LayoutId)
                .HasMaxLength(64)
                .HasColumnName("LayoutID");
            entity.Property(e => e.Cdata).HasColumnName("CData");
            entity.Property(e => e.LayoutName).HasMaxLength(64);
            entity.Property(e => e.LayoutWord).HasMaxLength(150);
            entity.Property(e => e.LayoutWordName).HasMaxLength(150);
            entity.Property(e => e.LayoutWordRemark).HasMaxLength(50);
            entity.Property(e => e.System).HasMaxLength(50);
        });

        modelBuilder.Entity<Fse7enTepLayoutPrintSetting>(entity =>
        {
            entity.HasKey(e => e.Identify).HasName("PK_FM7_Tep_LayoutPrintSetting");

            entity.ToTable("FSe7en_Tep_LayoutPrintSetting");

            entity.Property(e => e.Identify).HasMaxLength(50);
            entity.Property(e => e.LayoutId)
                .HasMaxLength(64)
                .HasColumnName("LayoutID");
            entity.Property(e => e.System).HasMaxLength(50);
        });

        modelBuilder.Entity<Fse7enTepLayoutPrintSource>(entity =>
        {
            entity.HasKey(e => e.KeyId);

            entity.ToTable("FSe7en_Tep_LayoutPrintSource");

            entity.Property(e => e.KeyId)
                .HasMaxLength(64)
                .HasColumnName("KeyID");
            entity.Property(e => e.ConnName).HasMaxLength(64);
            entity.Property(e => e.FilterName).HasMaxLength(64);
            entity.Property(e => e.KeyName).HasMaxLength(64);
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.TableName).HasMaxLength(250);
        });

        modelBuilder.Entity<Fse7enTepPdataModifyControl>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("FSe7en_Tep_PDataModifyControl");

            entity.Property(e => e.UniqueId)
                .ValueGeneratedNever()
                .HasColumnName("UniqueID");
            entity.Property(e => e.Adflag).HasColumnName("ADFlag");
            entity.Property(e => e.FieldName)
                .HasMaxLength(50)
                .HasColumnName("Field_Name");
            entity.Property(e => e.OemptyCheck).HasColumnName("OEmptyCheck");
        });

        modelBuilder.Entity<Fse7enTepTimeZone>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("FSe7en_Tep_TimeZone");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.DisplayName).HasMaxLength(100);
            entity.Property(e => e.Lang).HasMaxLength(10);
            entity.Property(e => e.TimeZoneId)
                .HasMaxLength(100)
                .HasColumnName("TimeZoneID");
        });

        modelBuilder.Entity<Fse7enTepTimezoneSetting>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("FSe7en_Tep_TimezoneSetting");

            entity.Property(e => e.UniqueId)
                .ValueGeneratedNever()
                .HasColumnName("UniqueID");
            entity.Property(e => e.TimezoneName).HasMaxLength(50);
            entity.Property(e => e.TimezonePst)
                .HasMaxLength(5)
                .HasColumnName("TimezonePST");
            entity.Property(e => e.TimezoneSvr)
                .HasMaxLength(5)
                .HasColumnName("TimezoneSVR");
        });

        modelBuilder.Entity<IsoAuth>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("ISO_Auth");

            entity.Property(e => e.UniqueId)
                .ValueGeneratedNever()
                .HasColumnName("Unique_ID");
            entity.Property(e => e.AccessTime)
                .HasColumnType("datetime")
                .HasColumnName("Access_Time");
            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("Account_ID");
            entity.Property(e => e.CheckFlag).HasColumnName("Check_Flag");
            entity.Property(e => e.GroupId).HasColumnName("Group_ID");
            entity.Property(e => e.GroupSql).HasColumnName("Group_SQL");
            entity.Property(e => e.IpList)
                .HasMaxLength(100)
                .HasColumnName("IP_List");
            entity.Property(e => e.IsoAuth1).HasColumnName("ISO_Auth1");
            entity.Property(e => e.IsoAuth10).HasColumnName("ISO_Auth10");
            entity.Property(e => e.IsoAuth2).HasColumnName("ISO_Auth2");
            entity.Property(e => e.IsoAuth3).HasColumnName("ISO_Auth3");
            entity.Property(e => e.IsoAuth4).HasColumnName("ISO_Auth4");
            entity.Property(e => e.IsoAuth5).HasColumnName("ISO_Auth5");
            entity.Property(e => e.IsoAuth6).HasColumnName("ISO_Auth6");
            entity.Property(e => e.IsoAuth7).HasColumnName("ISO_Auth7");
            entity.Property(e => e.IsoAuth8).HasColumnName("ISO_Auth8");
            entity.Property(e => e.IsoAuth9).HasColumnName("ISO_Auth9");
            entity.Property(e => e.KmAuth)
                .HasMaxLength(50)
                .HasColumnName("KM_Auth");
            entity.Property(e => e.KmCheckFlag).HasColumnName("KM_Check_Flag");
            entity.Property(e => e.KmSqlString).HasColumnName("KM_SQL_String");
            entity.Property(e => e.MacList)
                .HasMaxLength(100)
                .HasColumnName("MAC_List");
            entity.Property(e => e.ModifyId)
                .HasMaxLength(50)
                .HasColumnName("Modify_ID");
            entity.Property(e => e.ModifyName)
                .HasMaxLength(50)
                .HasColumnName("Modify_Name");
            entity.Property(e => e.ModifyTime)
                .HasColumnType("datetime")
                .HasColumnName("Modify_Time");
            entity.Property(e => e.MyPageFlag).HasColumnName("MyPage_Flag");
            entity.Property(e => e.SessionId).HasMaxLength(50);
            entity.Property(e => e.SqlString).HasColumnName("SQL_String");
            entity.Property(e => e.UpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("Update_Time");
        });

        modelBuilder.Entity<IsoSpWait>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("ISO_SP_Wait");

            entity.Property(e => e.UniqueId).HasColumnName("Unique_ID");
            entity.Property(e => e.MakeDateTime)
                .HasColumnType("datetime")
                .HasColumnName("Make_DateTime");
            entity.Property(e => e.SpContent).HasColumnName("SP_Content");
            entity.Property(e => e.SubmitDateTime)
                .HasColumnType("datetime")
                .HasColumnName("Submit_DateTime");
        });

        modelBuilder.Entity<Messages0>(entity =>
        {
            entity.HasKey(e => e.PayloadId).HasName("PK__Messages__A18B4A8F2ADDE25D");

            entity.ToTable("Messages_0", "SignalR");

            entity.Property(e => e.PayloadId).ValueGeneratedNever();
            entity.Property(e => e.InsertedOn).HasColumnType("datetime");
        });

        modelBuilder.Entity<Messages0Id>(entity =>
        {
            entity.HasKey(e => e.PayloadId).HasName("PK__Messages__A18B4A8F50BEDD4C");

            entity.ToTable("Messages_0_Id", "SignalR");

            entity.Property(e => e.PayloadId).ValueGeneratedNever();
        });

        modelBuilder.Entity<NewtypeAuthGroup>(entity =>
        {
            entity.HasKey(e => e.GroupId).HasName("PK_Newtype_Auth");

            entity.ToTable("Newtype_AuthGroup");

            entity.Property(e => e.GroupId)
                .HasMaxLength(100)
                .HasColumnName("GroupID");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.State).HasMaxLength(100);
        });

        modelBuilder.Entity<NewtypeAuthGroupMember>(entity =>
        {
            entity.HasKey(e => new { e.GroupId, e.ObjectId, e.Id, e.SecondId }).HasName("PK_Newtype_AuthMember");

            entity.ToTable("Newtype_AuthGroupMember");

            entity.Property(e => e.GroupId)
                .HasMaxLength(100)
                .HasColumnName("GroupID");
            entity.Property(e => e.ObjectId)
                .HasMaxLength(100)
                .HasColumnName("ObjectID");
            entity.Property(e => e.Id)
                .HasMaxLength(100)
                .HasColumnName("ID");
            entity.Property(e => e.SecondId)
                .HasMaxLength(100)
                .HasColumnName("SecondID");
        });

        modelBuilder.Entity<NewtypeAuthPath>(entity =>
        {
            entity.HasKey(e => new { e.ObjectId, e.Id, e.SecondId });

            entity.ToTable("Newtype_AuthPath");

            entity.HasIndex(e => e.Id, "Newtype_AuthPath_ForAuth");

            entity.HasIndex(e => new { e.ObjectId, e.AuthPath }, "Newtype_AuthPath_ForAuth2");

            entity.Property(e => e.ObjectId)
                .HasMaxLength(100)
                .HasColumnName("ObjectID");
            entity.Property(e => e.Id)
                .HasMaxLength(100)
                .HasColumnName("ID");
            entity.Property(e => e.SecondId)
                .HasMaxLength(100)
                .HasColumnName("SecondID");
            entity.Property(e => e.AuthPath).HasMaxLength(500);
        });

        modelBuilder.Entity<NupAppPrintscreenLog>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_APP_printscreen_log");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.AccountId)
                .HasMaxLength(128)
                .HasColumnName("AccountID");
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.EventDate).HasColumnType("datetime");
            entity.Property(e => e.Url).HasColumnName("URL");
        });

        modelBuilder.Entity<NupEmailManagement>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Email_Management");

            entity.Property(e => e.UniqueId).HasColumnName("Unique_ID");
            entity.Property(e => e.BccList).HasMaxLength(1024);
            entity.Property(e => e.CcList).HasMaxLength(1024);
            entity.Property(e => e.Content).HasMaxLength(4000);
            entity.Property(e => e.CreateFrom).HasMaxLength(50);
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.ErrMsg).HasMaxLength(50);
            entity.Property(e => e.FromList).HasMaxLength(1024);
            entity.Property(e => e.SendMailTime).HasColumnType("datetime");
            entity.Property(e => e.Subject).HasMaxLength(1024);
            entity.Property(e => e.ToList).HasMaxLength(1024);
        });

        modelBuilder.Entity<NupLogHistoryPw>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Log_HistoryPW");

            entity.Property(e => e.UniqueId).HasColumnName("Unique_ID");
            entity.Property(e => e.AccountId)
                .HasMaxLength(64)
                .HasColumnName("AccountID");
            entity.Property(e => e.Ip).HasColumnName("IP");
            entity.Property(e => e.PasswordChangeDate)
                .HasColumnType("datetime")
                .HasColumnName("Password_ChangeDate");
            entity.Property(e => e.PasswordHistory)
                .HasMaxLength(128)
                .HasColumnName("Password_History");
        });

        modelBuilder.Entity<NupLogLogin>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_NUP_log_Login");

            entity.ToTable("NUP_Log_Login");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("AccountID");
            entity.Property(e => e.EventDate)
                .HasColumnType("datetime")
                .HasColumnName("Event_Date");
            entity.Property(e => e.Ip).HasColumnName("IP");
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.Type).HasMaxLength(50);
        });

        modelBuilder.Entity<NupLoginPage>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Login_Page");

            entity.Property(e => e.UniqueId)
                .ValueGeneratedNever()
                .HasColumnName("Unique_ID");
            entity.Property(e => e.AuthType)
                .HasMaxLength(50)
                .HasColumnName("Auth_Type");
            entity.Property(e => e.AutoScript).HasMaxLength(500);
            entity.Property(e => e.B2bUsers)
                .HasMaxLength(50)
                .HasColumnName("B2B_Users");
            entity.Property(e => e.BpmUrl)
                .HasMaxLength(100)
                .HasColumnName("BPM_URL");
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.CustomerId)
                .HasMaxLength(50)
                .HasColumnName("Customer_ID");
            entity.Property(e => e.DbSchema)
                .HasMaxLength(50)
                .HasColumnName("DB_Schema");
            entity.Property(e => e.DebugMode)
                .HasMaxLength(50)
                .HasColumnName("Debug_Mode");
            entity.Property(e => e.EncodeFlag).HasColumnName("Encode_Flag");
            entity.Property(e => e.LdapDomain)
                .HasMaxLength(100)
                .HasColumnName("LDAP_Domain");
            entity.Property(e => e.LdapFlag).HasColumnName("LDAP_Flag");
            entity.Property(e => e.LdapUrl)
                .HasMaxLength(100)
                .HasColumnName("LDAP_URL");
            entity.Property(e => e.LocationId)
                .HasMaxLength(50)
                .HasColumnName("Location_ID");
            entity.Property(e => e.LogoutUrl)
                .HasMaxLength(100)
                .HasColumnName("Logout_URL");
            entity.Property(e => e.MaintenanceFlag).HasColumnName("Maintenance_Flag");
            entity.Property(e => e.PortalUrl)
                .HasMaxLength(100)
                .HasColumnName("Portal_URL");
            entity.Property(e => e.ReaderVer)
                .HasMaxLength(50)
                .HasColumnName("Reader_Ver");
            entity.Property(e => e.SetupDate)
                .HasColumnType("datetime")
                .HasColumnName("Setup_Date");
            entity.Property(e => e.SiUrl)
                .HasMaxLength(100)
                .HasColumnName("SI_URL");
            entity.Property(e => e.Site).HasMaxLength(50);
            entity.Property(e => e.TimeZone).HasColumnName("Time_Zone");
            entity.Property(e => e.Url)
                .HasMaxLength(50)
                .HasColumnName("URL");
            entity.Property(e => e.Users).HasMaxLength(50);
        });

        modelBuilder.Entity<NupLviewItemList>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("NUP_LView_ItemList");

            entity.Property(e => e.Bgcolor)
                .HasMaxLength(50)
                .HasColumnName("BGColor");
            entity.Property(e => e.ColLg).HasColumnName("Col_Lg");
            entity.Property(e => e.ColMd).HasColumnName("Col_Md");
            entity.Property(e => e.ColSm).HasColumnName("Col_Sm");
            entity.Property(e => e.ColXs).HasColumnName("Col_Xs");
            entity.Property(e => e.EditType)
                .HasMaxLength(50)
                .HasColumnName("Edit_Type");
            entity.Property(e => e.FontColor).HasMaxLength(50);
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("Group_ID");
            entity.Property(e => e.GroupName)
                .HasMaxLength(150)
                .HasColumnName("Group_Name");
            entity.Property(e => e.Icon).HasMaxLength(100);
            entity.Property(e => e.InsideColor)
                .HasMaxLength(50)
                .HasColumnName("Inside_Color");
            entity.Property(e => e.InsideUrl)
                .HasMaxLength(250)
                .HasColumnName("Inside_Url");
            entity.Property(e => e.ItemIcon)
                .HasMaxLength(50)
                .HasColumnName("Item_Icon");
            entity.Property(e => e.ItemType).HasMaxLength(50);
            entity.Property(e => e.Language)
                .HasMaxLength(10)
                .HasColumnName("language");
            entity.Property(e => e.PgroupId)
                .HasMaxLength(50)
                .HasColumnName("PGroup_ID");
            entity.Property(e => e.RowHeight).HasColumnName("Row_Height");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.Type).HasMaxLength(50);
            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.Url).HasMaxLength(250);
            entity.Property(e => e.UrlTarget)
                .HasMaxLength(50)
                .HasColumnName("Url_Target");
        });

        modelBuilder.Entity<NupLviewItemModel>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("NUP_LView_ItemModel");

            entity.Property(e => e.ColLg).HasColumnName("Col_Lg");
            entity.Property(e => e.ColMd).HasColumnName("Col_Md");
            entity.Property(e => e.ColSm).HasColumnName("Col_Sm");
            entity.Property(e => e.ColXs).HasColumnName("Col_Xs");
            entity.Property(e => e.Icon).HasMaxLength(50);
            entity.Property(e => e.Language)
                .HasMaxLength(10)
                .HasColumnName("language");
            entity.Property(e => e.ModelId)
                .HasMaxLength(50)
                .HasColumnName("Model_ID");
            entity.Property(e => e.ModelName)
                .HasMaxLength(250)
                .HasColumnName("Model_Name");
            entity.Property(e => e.RowHeight).HasColumnName("Row_Height");
            entity.Property(e => e.SortNo).HasColumnName("Sort_No");
            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.Url).HasMaxLength(250);
        });

        modelBuilder.Entity<NupLviewItemTypeList>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("NUP_LView_ItemTypeList");

            entity.Property(e => e.Enabled).HasMaxLength(50);
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("Group_ID");
            entity.Property(e => e.GroupName)
                .HasMaxLength(50)
                .HasColumnName("Group_Name");
            entity.Property(e => e.ItemType).HasMaxLength(50);
            entity.Property(e => e.Language)
                .HasMaxLength(10)
                .HasColumnName("language");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
        });

        modelBuilder.Entity<NupLviewMainMenu>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("NUP_LView_MainMenu");

            entity.Property(e => e.BaseIp)
                .HasMaxLength(50)
                .HasColumnName("Base_IP");
            entity.Property(e => e.CategoryTag).HasColumnName("CategoryTAG");
            entity.Property(e => e.CustomFlag).HasColumnName("Custom_Flag");
            entity.Property(e => e.CustomSortNo).HasColumnName("Custom_SortNo");
            entity.Property(e => e.ExternalFlag).HasColumnName("External_Flag");
            entity.Property(e => e.IntranetCompanyIdflag).HasColumnName("Intranet_CompanyIDFlag");
            entity.Property(e => e.IntranetCompanyName)
                .HasMaxLength(50)
                .HasColumnName("Intranet_CompanyName");
            entity.Property(e => e.IntranetDeptFlag).HasColumnName("Intranet_DeptFlag");
            entity.Property(e => e.IntranetDeptName)
                .HasMaxLength(50)
                .HasColumnName("Intranet_DeptName");
            entity.Property(e => e.IntranetHrflag).HasColumnName("Intranet_HRFlag");
            entity.Property(e => e.IntranetHrname)
                .HasMaxLength(50)
                .HasColumnName("Intranet_HRName");
            entity.Property(e => e.IntranetIdflag).HasColumnName("Intranet_IDFlag");
            entity.Property(e => e.IntranetIdname)
                .HasMaxLength(50)
                .HasColumnName("Intranet_IDName");
            entity.Property(e => e.IntranetLangFlag).HasColumnName("Intranet_LangFlag");
            entity.Property(e => e.IntranetLangName)
                .HasMaxLength(50)
                .HasColumnName("Intranet_LangName");
            entity.Property(e => e.IntranetOtherPara)
                .HasMaxLength(50)
                .HasColumnName("Intranet_OtherPara");
            entity.Property(e => e.IntranetTimeFlag).HasColumnName("Intranet_TimeFlag");
            entity.Property(e => e.IntranetTimeName)
                .HasMaxLength(50)
                .HasColumnName("Intranet_TimeName");
            entity.Property(e => e.Language).HasMaxLength(10);
            entity.Property(e => e.MenuCss)
                .HasMaxLength(500)
                .HasColumnName("Menu_Css");
            entity.Property(e => e.MenuEnabled).HasColumnName("Menu_Enabled");
            entity.Property(e => e.MenuFontColor)
                .HasMaxLength(50)
                .HasColumnName("Menu_FontColor");
            entity.Property(e => e.MenuIcon)
                .HasMaxLength(100)
                .HasColumnName("Menu_Icon");
            entity.Property(e => e.MenuId)
                .HasMaxLength(50)
                .HasColumnName("Menu_ID");
            entity.Property(e => e.MenuInsideUrl)
                .HasMaxLength(250)
                .HasColumnName("Menu_Inside_Url");
            entity.Property(e => e.MenuName)
                .HasMaxLength(200)
                .HasColumnName("Menu_Name");
            entity.Property(e => e.MenuSortNo).HasColumnName("Menu_SortNo");
            entity.Property(e => e.MenuUrl)
                .HasMaxLength(2000)
                .HasColumnName("Menu_Url");
            entity.Property(e => e.MenuUrlTarget)
                .HasMaxLength(50)
                .HasColumnName("Menu_Url_Target");
            entity.Property(e => e.NeedAuth).HasMaxLength(50);
            entity.Property(e => e.OpenCompanyId)
                .HasMaxLength(4000)
                .HasColumnName("OpenCompanyID");
            entity.Property(e => e.OpenCompanyName).HasMaxLength(4000);
            entity.Property(e => e.OpenId)
                .HasMaxLength(4000)
                .HasColumnName("OpenID");
            entity.Property(e => e.OpenName).HasMaxLength(4000);
            entity.Property(e => e.OpenSavedValue).HasMaxLength(4000);
            entity.Property(e => e.PmenuId)
                .HasMaxLength(50)
                .HasColumnName("PMenu_ID");
            entity.Property(e => e.SsoUrl)
                .HasMaxLength(250)
                .HasColumnName("SSO_Url");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.SystemType).HasMaxLength(50);
            entity.Property(e => e.XsHidden).HasColumnName("Xs_Hidden");
        });

        modelBuilder.Entity<NupLviewPage>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("NUP_LView_Page");

            entity.Property(e => e.AdminId)
                .HasMaxLength(4000)
                .HasColumnName("AdminID");
            entity.Property(e => e.AdminName).HasMaxLength(4000);
            entity.Property(e => e.AdminSavedValue).HasMaxLength(4000);
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("Group_ID");
            entity.Property(e => e.GroupName)
                .HasMaxLength(50)
                .HasColumnName("Group_Name");
            entity.Property(e => e.Language).HasMaxLength(10);
            entity.Property(e => e.NeedAuth).HasMaxLength(50);
            entity.Property(e => e.OpenCompanyId)
                .HasMaxLength(4000)
                .HasColumnName("OpenCompanyID");
            entity.Property(e => e.OpenCompanyName).HasMaxLength(4000);
            entity.Property(e => e.OpenId)
                .HasMaxLength(4000)
                .HasColumnName("OpenID");
            entity.Property(e => e.OpenName).HasMaxLength(4000);
            entity.Property(e => e.OpenSavedValue).HasMaxLength(4000);
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.SystemType).HasMaxLength(50);
            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
        });

        modelBuilder.Entity<NupLviewPageEPart>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("NUP_LView_Page_ePart");

            entity.Property(e => e.BaseIp)
                .HasMaxLength(50)
                .HasColumnName("Base_IP");
            entity.Property(e => e.CategoryId)
                .HasMaxLength(4000)
                .HasColumnName("CategoryID");
            entity.Property(e => e.CategoryName).HasMaxLength(4000);
            entity.Property(e => e.ColLg).HasColumnName("Col_Lg");
            entity.Property(e => e.ColMd).HasColumnName("Col_Md");
            entity.Property(e => e.ColSm).HasColumnName("Col_Sm");
            entity.Property(e => e.ColXs).HasColumnName("Col_Xs");
            entity.Property(e => e.EditType)
                .HasMaxLength(50)
                .HasColumnName("Edit_Type");
            entity.Property(e => e.Language).HasMaxLength(10);
            entity.Property(e => e.MenuBgcolor)
                .HasMaxLength(50)
                .HasColumnName("Menu_BGColor");
            entity.Property(e => e.MenuEnabled).HasColumnName("Menu_Enabled");
            entity.Property(e => e.MenuFontColor)
                .HasMaxLength(50)
                .HasColumnName("Menu_FontColor");
            entity.Property(e => e.MenuIcon)
                .HasMaxLength(100)
                .HasColumnName("Menu_Icon");
            entity.Property(e => e.MenuId)
                .HasMaxLength(50)
                .HasColumnName("Menu_ID");
            entity.Property(e => e.MenuInsideColor)
                .HasMaxLength(50)
                .HasColumnName("Menu_Inside_Color");
            entity.Property(e => e.MenuInsideUrl)
                .HasMaxLength(250)
                .HasColumnName("Menu_Inside_Url");
            entity.Property(e => e.MenuName)
                .HasMaxLength(250)
                .HasColumnName("Menu_Name");
            entity.Property(e => e.MenuSortNo).HasColumnName("Menu_SortNo");
            entity.Property(e => e.MenuType)
                .HasMaxLength(50)
                .HasColumnName("Menu_Type");
            entity.Property(e => e.MenuUrl)
                .HasMaxLength(250)
                .HasColumnName("Menu_Url");
            entity.Property(e => e.MenuUrlTarget)
                .HasMaxLength(50)
                .HasColumnName("Menu_Url_Target");
            entity.Property(e => e.NeedAuth).HasMaxLength(50);
            entity.Property(e => e.OpenCompanyId)
                .HasMaxLength(4000)
                .HasColumnName("OpenCompanyID");
            entity.Property(e => e.OpenCompanyName).HasMaxLength(4000);
            entity.Property(e => e.OpenId)
                .HasMaxLength(4000)
                .HasColumnName("OpenID");
            entity.Property(e => e.OpenName).HasMaxLength(4000);
            entity.Property(e => e.OpenSavedValue).HasMaxLength(4000);
            entity.Property(e => e.PgroupId)
                .HasMaxLength(50)
                .HasColumnName("PGroup_ID");
            entity.Property(e => e.PgroupName)
                .HasMaxLength(50)
                .HasColumnName("PGroup_Name");
            entity.Property(e => e.PmenuId)
                .HasMaxLength(50)
                .HasColumnName("PMenu_ID");
            entity.Property(e => e.RowHeight).HasColumnName("Row_Height");
            entity.Property(e => e.SerialId)
                .HasMaxLength(50)
                .HasColumnName("Serial_ID");
            entity.Property(e => e.SsoUrl)
                .HasMaxLength(250)
                .HasColumnName("SSO_Url");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
        });

        modelBuilder.Entity<NupLviewPersonalMenu>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("NUP_LView_PersonalMenu");

            entity.Property(e => e.Language).HasMaxLength(10);
            entity.Property(e => e.MenuCss)
                .HasMaxLength(50)
                .HasColumnName("Menu_Css");
            entity.Property(e => e.MenuEnabled).HasColumnName("Menu_Enabled");
            entity.Property(e => e.MenuIcon)
                .HasMaxLength(100)
                .HasColumnName("Menu_Icon");
            entity.Property(e => e.MenuId)
                .HasMaxLength(50)
                .HasColumnName("Menu_ID");
            entity.Property(e => e.MenuName)
                .HasMaxLength(50)
                .HasColumnName("Menu_Name");
            entity.Property(e => e.MenuSortNo).HasColumnName("Menu_SortNo");
            entity.Property(e => e.MenuUrl)
                .HasMaxLength(250)
                .HasColumnName("Menu_Url");
            entity.Property(e => e.MenuUrlTarget)
                .HasMaxLength(50)
                .HasColumnName("Menu_Url_Target");
            entity.Property(e => e.NeedAuth).HasMaxLength(50);
            entity.Property(e => e.OpenCompanyId)
                .HasMaxLength(4000)
                .HasColumnName("OpenCompanyID");
            entity.Property(e => e.OpenCompanyName).HasMaxLength(4000);
            entity.Property(e => e.OpenId)
                .HasMaxLength(4000)
                .HasColumnName("OpenID");
            entity.Property(e => e.OpenName).HasMaxLength(4000);
            entity.Property(e => e.OpenSavedValue).HasMaxLength(4000);
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.SystemType).HasMaxLength(50);
            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
        });

        modelBuilder.Entity<NupLviewSettingMenuList>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("NUP_LView_SettingMenuList");

            entity.Property(e => e.BaseIp)
                .HasMaxLength(50)
                .HasColumnName("Base_IP");
            entity.Property(e => e.Language).HasMaxLength(10);
            entity.Property(e => e.MenuBgcolor)
                .HasMaxLength(50)
                .HasColumnName("Menu_BGColor");
            entity.Property(e => e.MenuClass)
                .HasMaxLength(50)
                .HasColumnName("Menu_Class");
            entity.Property(e => e.MenuEnabled).HasColumnName("Menu_Enabled");
            entity.Property(e => e.MenuFontColor)
                .HasMaxLength(50)
                .HasColumnName("Menu_FontColor");
            entity.Property(e => e.MenuIcon)
                .HasMaxLength(100)
                .HasColumnName("Menu_Icon");
            entity.Property(e => e.MenuId)
                .HasMaxLength(50)
                .HasColumnName("Menu_ID");
            entity.Property(e => e.MenuName)
                .HasMaxLength(150)
                .HasColumnName("Menu_Name");
            entity.Property(e => e.MenuNotify)
                .HasMaxLength(350)
                .HasColumnName("Menu_Notify");
            entity.Property(e => e.MenuSort).HasColumnName("Menu_Sort");
            entity.Property(e => e.MenuUrl)
                .HasMaxLength(250)
                .HasColumnName("Menu_Url");
            entity.Property(e => e.MenuUrlTarget)
                .HasMaxLength(50)
                .HasColumnName("Menu_Url_Target");
            entity.Property(e => e.ShowEnabled).HasColumnName("Show_Enabled");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.SystemType).HasMaxLength(50);
            entity.Property(e => e.UniqueId).HasColumnName("Unique_ID");
        });

        modelBuilder.Entity<NupLviewSubMenuList>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("NUP_LView_SubMenuList");

            entity.Property(e => e.Language).HasMaxLength(50);
            entity.Property(e => e.MenuId)
                .HasMaxLength(50)
                .HasColumnName("MenuID");
            entity.Property(e => e.NeedAuth).HasMaxLength(50);
            entity.Property(e => e.OpenCompanyId)
                .HasMaxLength(4000)
                .HasColumnName("OpenCompanyID");
            entity.Property(e => e.OpenCompanyName).HasMaxLength(4000);
            entity.Property(e => e.OpenId).HasColumnName("OpenID");
            entity.Property(e => e.OpenName).HasMaxLength(4000);
            entity.Property(e => e.OpenSavedValue).HasMaxLength(4000);
            entity.Property(e => e.ParentMenuId)
                .HasMaxLength(50)
                .HasColumnName("ParentMenuID");
            entity.Property(e => e.ShowStr).HasMaxLength(200);
            entity.Property(e => e.Url)
                .HasMaxLength(200)
                .HasColumnName("URL");
        });

        modelBuilder.Entity<NupLviewSystem>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("NUP_LView_System");

            entity.Property(e => e.BaseIp)
                .HasMaxLength(50)
                .HasColumnName("Base_IP");
            entity.Property(e => e.Language).HasMaxLength(10);
            entity.Property(e => e.LogoutUrl)
                .HasMaxLength(250)
                .HasColumnName("Logout_Url");
            entity.Property(e => e.NotifyUrl)
                .HasMaxLength(250)
                .HasColumnName("Notify_Url");
            entity.Property(e => e.SsoUrl)
                .HasMaxLength(250)
                .HasColumnName("SSO_Url");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.SystemName)
                .HasMaxLength(50)
                .HasColumnName("System_Name");
            entity.Property(e => e.TodoUrl)
                .HasMaxLength(250)
                .HasColumnName("Todo_Url");
            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
        });

        modelBuilder.Entity<NupSysApilog>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_APILog");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.ClientIp)
                .HasMaxLength(50)
                .HasColumnName("ClientIP");
            entity.Property(e => e.FromPage).HasMaxLength(50);
            entity.Property(e => e.Provider).HasMaxLength(50);
            entity.Property(e => e.RequestTime).HasColumnType("datetime");
            entity.Property(e => e.Requester).HasMaxLength(50);
            entity.Property(e => e.Rstatus).HasColumnName("RStatus");
            entity.Property(e => e.Rvalue).HasColumnName("RValue");
        });

        modelBuilder.Entity<NupSysAuthList>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_AuthList");

            entity.Property(e => e.UniqueId).HasColumnName("Unique_ID");
            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("Account_ID");
            entity.Property(e => e.AuthId)
                .HasMaxLength(50)
                .HasColumnName("Auth_ID");
            entity.Property(e => e.CookieValue)
                .HasMaxLength(50)
                .HasColumnName("Cookie_Value");
        });

        modelBuilder.Entity<NupSysAuthType>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_AuthType");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.AuthId)
                .HasMaxLength(50)
                .HasColumnName("AuthID");
            entity.Property(e => e.AuthName).HasMaxLength(50);
            entity.Property(e => e.CookieValue).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysDeviceTokenList>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_DeviceTokenList", tb => tb.HasTrigger("tr_NUP_Sys_DeviceTokenList"));

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("AccountID");
            entity.Property(e => e.AccountName).HasMaxLength(50);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.DeviceId)
                .HasMaxLength(100)
                .HasColumnName("DeviceID");
            entity.Property(e => e.DeviceToken).HasMaxLength(150);
            entity.Property(e => e.GoogleDeviceToken).HasMaxLength(150);
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("GroupID");
            entity.Property(e => e.Notify).HasMaxLength(350);
            entity.Property(e => e.ReviewContent).HasMaxLength(350);
            entity.Property(e => e.ReviewDate).HasColumnType("datetime");
            entity.Property(e => e.Reviewer).HasMaxLength(50);
            entity.Property(e => e.ReviewerName).HasMaxLength(50);
            entity.Property(e => e.SendAdminMailDate).HasColumnType("datetime");
            entity.Property(e => e.SendMailDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<NupSysDeviceTokenPermit>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_DeviceTokenPermit");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("AccountID");
            entity.Property(e => e.DeviceId)
                .HasMaxLength(100)
                .HasColumnName("DeviceID");
        });

        modelBuilder.Entity<NupSysEventLog>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_EventLog");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("AccountID");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("CompanyID");
            entity.Property(e => e.ErrorMessage).HasColumnName("Error_Message");
            entity.Property(e => e.Event).HasMaxLength(150);
            entity.Property(e => e.EventDate)
                .HasColumnType("datetime")
                .HasColumnName("Event_Date");
            entity.Property(e => e.EventSearilId)
                .HasMaxLength(50)
                .HasColumnName("Event_SearilID");
            entity.Property(e => e.EventStatus)
                .HasMaxLength(50)
                .HasColumnName("Event_Status");
            entity.Property(e => e.Ip).HasColumnName("IP");
        });

        modelBuilder.Entity<NupSysFavouriteList>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_FavouriteList");

            entity.HasIndex(e => new { e.OwnerId, e.PgroupId, e.Enabled }, "NUP_Sys_FavouriteList_ForAuth");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("Group_ID");
            entity.Property(e => e.GroupName)
                .HasMaxLength(50)
                .HasColumnName("Group_Name");
            entity.Property(e => e.LastChangeDate).HasColumnType("datetime");
            entity.Property(e => e.LastChanger).HasMaxLength(50);
            entity.Property(e => e.OwnerId)
                .HasMaxLength(50)
                .HasColumnName("Owner_ID");
            entity.Property(e => e.PgroupId)
                .HasMaxLength(50)
                .HasColumnName("PGroup_ID");
            entity.Property(e => e.SerialId)
                .HasMaxLength(50)
                .HasColumnName("Serial_ID");
        });

        modelBuilder.Entity<NupSysFavouriteModal>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_FavouriteModal");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("Group_ID");
            entity.Property(e => e.GroupName)
                .HasMaxLength(50)
                .HasColumnName("Group_Name");
            entity.Property(e => e.LastChangeDate).HasColumnType("datetime");
            entity.Property(e => e.LastChanger).HasMaxLength(50);
            entity.Property(e => e.PgroupId)
                .HasMaxLength(50)
                .HasColumnName("PGroup_ID");
            entity.Property(e => e.SerialId)
                .HasMaxLength(50)
                .HasColumnName("Serial_ID");
            entity.Property(e => e.TypeId)
                .HasMaxLength(50)
                .HasColumnName("TypeID");
        });

        modelBuilder.Entity<NupSysFavouriteModalType>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_FavouriteModalType", tb => tb.HasTrigger("tr_NUP_Sys_FavouriteModalType"));

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("Group_ID");
            entity.Property(e => e.GroupName)
                .HasMaxLength(50)
                .HasColumnName("Group_Name");
            entity.Property(e => e.OpenCompanyId)
                .HasMaxLength(4000)
                .HasColumnName("OpenCompanyID");
            entity.Property(e => e.OpenCompanyName).HasMaxLength(4000);
            entity.Property(e => e.OpenId)
                .HasMaxLength(4000)
                .HasColumnName("OpenID");
            entity.Property(e => e.OpenName).HasMaxLength(4000);
            entity.Property(e => e.OpenSavedValue).HasMaxLength(4000);
        });

        modelBuilder.Entity<NupSysFileWhiteList>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_FileWhiteList");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.FileExtension).HasMaxLength(50);
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("GroupID");
            entity.Property(e => e.Modifier).HasMaxLength(50);
            entity.Property(e => e.ModifyTime).HasColumnType("datetime");
            entity.Property(e => e.Type).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysGpssetting>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_GPSSetting");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("Group_ID");
            entity.Property(e => e.LatAndLng).HasMaxLength(100);
        });

        modelBuilder.Entity<NupSysGroup>(entity =>
        {
            entity.HasKey(e => e.GroupId);

            entity.ToTable("NUP_Sys_Group", tb => tb.HasTrigger("tr_NUP_Sys_Group"));

            entity.Property(e => e.GroupId)
                .HasMaxLength(100)
                .HasColumnName("GroupID");
            entity.Property(e => e.AdminId)
                .HasMaxLength(100)
                .HasColumnName("AdminID");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.Creater).HasMaxLength(100);
            entity.Property(e => e.EditTime).HasColumnType("datetime");
            entity.Property(e => e.Editor).HasMaxLength(100);
            entity.Property(e => e.GroupName).HasMaxLength(100);
            entity.Property(e => e.OpenCompanyId).HasColumnName("OpenCompanyID");
            entity.Property(e => e.OpenId)
                .HasMaxLength(100)
                .HasColumnName("OpenID");
        });

        modelBuilder.Entity<NupSysLanguageNoUse>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_NUP_Sys_Language");

            entity.ToTable("NUP_Sys_Language_NoUse");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.DefaultLangTag).HasColumnName("DefaultLang_TAG");
            entity.Property(e => e.LanguageId)
                .HasMaxLength(50)
                .HasColumnName("Language_ID");
            entity.Property(e => e.LanguageName)
                .HasMaxLength(50)
                .HasColumnName("Language_Name");
        });

        modelBuilder.Entity<NupSysLdapsetting>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_LDAPSetting");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.AdAccountFormat)
                .HasMaxLength(250)
                .HasColumnName("AD_AccountFormat");
            entity.Property(e => e.AdminAccount).HasMaxLength(250);
            entity.Property(e => e.AdminPassWord).HasMaxLength(250);
            entity.Property(e => e.AuthType).HasMaxLength(250);
            entity.Property(e => e.ChangePw).HasColumnName("ChangePW");
            entity.Property(e => e.Domains).HasMaxLength(50);
            entity.Property(e => e.EnableDbvalidate).HasColumnName("EnableDBValidate");
            entity.Property(e => e.Filter).HasMaxLength(250);
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("Group_ID");
            entity.Property(e => e.LdapServer).HasMaxLength(50);
            entity.Property(e => e.LdapStr).HasMaxLength(250);
            entity.Property(e => e.UseAdminFilter).HasMaxLength(250);
            entity.Property(e => e.ValidatePage).HasMaxLength(200);
        });

        modelBuilder.Entity<NupSysLog>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_NUP_Sys_Log_1");

            entity.ToTable("NUP_Sys_Log");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.Action).HasMaxLength(50);
            entity.Property(e => e.ClientIp)
                .HasMaxLength(50)
                .HasColumnName("ClientIP");
            entity.Property(e => e.FromWhere).HasMaxLength(50);
            entity.Property(e => e.RequestTime).HasColumnType("datetime");
            entity.Property(e => e.Requester).HasMaxLength(200);
            entity.Property(e => e.SerialId)
                .HasMaxLength(50)
                .HasColumnName("SerialID");
        });

        modelBuilder.Entity<NupSysLoginAlert>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("NUP_Sys_LoginAlert");

            entity.Property(e => e.AlertBody).HasMaxLength(400);
            entity.Property(e => e.AlertUrl).HasMaxLength(100);
            entity.Property(e => e.AutoCounter).ValueGeneratedOnAdd();
            entity.Property(e => e.DefaultFlag).HasMaxLength(1);
            entity.Property(e => e.Lang).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysLoginPageSetting>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_LoginPageSetting");

            entity.Property(e => e.UniqueId).HasColumnName("Unique_ID");
            entity.Property(e => e.BackgroundImg)
                .HasMaxLength(150)
                .HasColumnName("BackgroundIMG");
            entity.Property(e => e.BannerBgcolor)
                .HasMaxLength(50)
                .HasColumnName("Banner_BGColor");
            entity.Property(e => e.BannerFont)
                .HasMaxLength(50)
                .HasColumnName("Banner_Font");
            entity.Property(e => e.BannerFontColor)
                .HasMaxLength(50)
                .HasColumnName("Banner_Font_Color");
            entity.Property(e => e.BannerIcon)
                .HasMaxLength(150)
                .HasColumnName("Banner_Icon");
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("Group_ID");
            entity.Property(e => e.LogoIcon)
                .HasMaxLength(150)
                .HasColumnName("Logo_Icon");
            entity.Property(e => e.PageName)
                .HasMaxLength(200)
                .HasColumnName("Page_Name");
            entity.Property(e => e.WebStyle)
                .HasMaxLength(50)
                .HasColumnName("Web_Style");
        });

        modelBuilder.Entity<NupSysLogo>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_NUP_Sys_Log");

            entity.ToTable("NUP_Sys_Logo");

            entity.Property(e => e.UniqueId).HasColumnName("Unique_ID");
            entity.Property(e => e.BannerBgcolor)
                .HasMaxLength(50)
                .HasColumnName("Banner_BGColor");
            entity.Property(e => e.BannerFont)
                .HasMaxLength(50)
                .HasColumnName("Banner_Font");
            entity.Property(e => e.BannerFontColor)
                .HasMaxLength(50)
                .HasColumnName("Banner_Font_Color");
            entity.Property(e => e.BannerIcon)
                .HasMaxLength(150)
                .HasColumnName("Banner_Icon");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("Company_ID");
            entity.Property(e => e.CompanyName)
                .HasMaxLength(50)
                .HasColumnName("Company_Name");
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("Group_ID");
            entity.Property(e => e.LogoIcon)
                .HasMaxLength(150)
                .HasColumnName("Logo_Icon");
            entity.Property(e => e.LogoIconBgcolor)
                .HasMaxLength(50)
                .HasColumnName("Logo_Icon_BGColor");
            entity.Property(e => e.LogoIconLink)
                .HasMaxLength(50)
                .HasColumnName("Logo_Icon_Link");
            entity.Property(e => e.LogoIconLinkSystem)
                .HasMaxLength(50)
                .HasColumnName("Logo_Icon_Link_System");
            entity.Property(e => e.LogoIconMobileLink)
                .HasMaxLength(50)
                .HasColumnName("Logo_Icon_Mobile_Link");
            entity.Property(e => e.LogoIconMobileLinkSystem)
                .HasMaxLength(50)
                .HasColumnName("Logo_Icon_Mobile_Link_System");
            entity.Property(e => e.LogoutPage).HasMaxLength(150);
            entity.Property(e => e.LogoutPageSystem)
                .HasMaxLength(50)
                .HasColumnName("LogoutPage_System");
            entity.Property(e => e.SystemType).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysMailVerificationCode>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_MailVerificationCode");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("AccountID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("GroupID");
            entity.Property(e => e.UserfulDate).HasColumnType("datetime");
            entity.Property(e => e.VerificationCode).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysMainMenu>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_MainMenu", tb => tb.HasTrigger("tr_NUP_Sys_MainMenu"));

            entity.HasIndex(e => e.MenuEnabled, "NUP_Sys_MainMenu_ForAuth");

            entity.HasIndex(e => new { e.MenuId, e.MenuEnabled }, "NUP_Sys_MainMenu_ForAuth2");

            entity.HasIndex(e => e.MenuEnabled, "NUP_Sys_MainMenu_ForAuth3");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.CategoryTag).HasColumnName("CategoryTAG");
            entity.Property(e => e.CustomFlag).HasColumnName("Custom_Flag");
            entity.Property(e => e.CustomSortNo).HasColumnName("Custom_SortNo");
            entity.Property(e => e.ExternalFlag).HasColumnName("External_Flag");
            entity.Property(e => e.IntranetCompanyIdflag).HasColumnName("Intranet_CompanyIDFlag");
            entity.Property(e => e.IntranetCompanyName)
                .HasMaxLength(50)
                .HasColumnName("Intranet_CompanyName");
            entity.Property(e => e.IntranetDeptFlag).HasColumnName("Intranet_DeptFlag");
            entity.Property(e => e.IntranetDeptName)
                .HasMaxLength(50)
                .HasColumnName("Intranet_DeptName");
            entity.Property(e => e.IntranetHrflag).HasColumnName("Intranet_HRFlag");
            entity.Property(e => e.IntranetHrname)
                .HasMaxLength(50)
                .HasColumnName("Intranet_HRName");
            entity.Property(e => e.IntranetIdflag).HasColumnName("Intranet_IDFlag");
            entity.Property(e => e.IntranetIdname)
                .HasMaxLength(50)
                .HasColumnName("Intranet_IDName");
            entity.Property(e => e.IntranetLangFlag).HasColumnName("Intranet_LangFlag");
            entity.Property(e => e.IntranetLangName)
                .HasMaxLength(50)
                .HasColumnName("Intranet_LangName");
            entity.Property(e => e.IntranetOtherPara)
                .HasMaxLength(50)
                .HasColumnName("Intranet_OtherPara");
            entity.Property(e => e.IntranetTimeFlag).HasColumnName("Intranet_TimeFlag");
            entity.Property(e => e.IntranetTimeName)
                .HasMaxLength(50)
                .HasColumnName("Intranet_TimeName");
            entity.Property(e => e.ItMessage)
                .HasColumnType("ntext")
                .HasColumnName("IT_Message");
            entity.Property(e => e.MenuCss)
                .HasMaxLength(500)
                .HasColumnName("Menu_Css");
            entity.Property(e => e.MenuEnabled).HasColumnName("Menu_Enabled");
            entity.Property(e => e.MenuFontColor)
                .HasMaxLength(50)
                .HasColumnName("Menu_FontColor");
            entity.Property(e => e.MenuIcon)
                .HasMaxLength(100)
                .HasColumnName("Menu_Icon");
            entity.Property(e => e.MenuId)
                .HasMaxLength(50)
                .HasColumnName("Menu_ID");
            entity.Property(e => e.MenuInsideUrl)
                .HasMaxLength(250)
                .HasColumnName("Menu_Inside_Url");
            entity.Property(e => e.MenuName)
                .HasMaxLength(50)
                .HasColumnName("Menu_Name");
            entity.Property(e => e.MenuSortNo).HasColumnName("Menu_SortNo");
            entity.Property(e => e.MenuUrl)
                .HasMaxLength(2000)
                .HasColumnName("Menu_Url");
            entity.Property(e => e.MenuUrlTarget)
                .HasMaxLength(50)
                .HasColumnName("Menu_Url_Target");
            entity.Property(e => e.NeedAuth).HasMaxLength(50);
            entity.Property(e => e.OpenCompanyId)
                .HasMaxLength(4000)
                .HasColumnName("OpenCompanyID");
            entity.Property(e => e.OpenCompanyName).HasMaxLength(4000);
            entity.Property(e => e.OpenId)
                .HasMaxLength(4000)
                .HasColumnName("OpenID");
            entity.Property(e => e.OpenName).HasMaxLength(4000);
            entity.Property(e => e.OpenSavedValue).HasMaxLength(4000);
            entity.Property(e => e.PmenuId)
                .HasMaxLength(50)
                .HasColumnName("PMenu_ID");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.XsHidden).HasColumnName("Xs_Hidden");
        });

        modelBuilder.Entity<NupSysMainMenuWordsMapping>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_MainMenu_WordsMapping");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.Language).HasMaxLength(50);
            entity.Property(e => e.SerialId)
                .HasMaxLength(50)
                .HasColumnName("SerialID");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.Word).HasMaxLength(200);
        });

        modelBuilder.Entity<NupSysMarquee>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_Marquee");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("GroupID");
            entity.Property(e => e.GroupName).HasMaxLength(50);
            entity.Property(e => e.Marquee).HasMaxLength(4000);
            entity.Property(e => e.OpenCompanyId)
                .HasMaxLength(4000)
                .HasColumnName("OpenCompanyID");
            entity.Property(e => e.OpenCompanyName).HasMaxLength(4000);
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.SystemType).HasMaxLength(50);
            entity.Property(e => e.WhenChange).HasColumnType("datetime");
            entity.Property(e => e.WhenCreat).HasColumnType("datetime");
            entity.Property(e => e.WhoChange).HasMaxLength(50);
            entity.Property(e => e.WhoCreat).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysMenuCache>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_NUP_Sys_IntranetWebMenuTemp");

            entity.ToTable("NUP_Sys_MenuCache");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("AccountID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.IntranetWebMenuCacheJsonMobile).HasColumnName("IntranetWebMenuCacheJson_Mobile");
            entity.Property(e => e.IntranetWebMenuId)
                .HasMaxLength(200)
                .HasColumnName("IntranetWebMenuID");
        });

        modelBuilder.Entity<NupSysMenuControl>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_MenuControl");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.ExternalWeb).HasColumnName("External_Web");
            entity.Property(e => e.ItMessage)
                .HasMaxLength(50)
                .HasColumnName("IT_Message");
            entity.Property(e => e.LoadMenuUrl)
                .HasMaxLength(50)
                .HasColumnName("LoadMenu_Url");
            entity.Property(e => e.MenuId)
                .HasMaxLength(50)
                .HasColumnName("Menu_ID");
            entity.Property(e => e.MenuType)
                .HasMaxLength(50)
                .HasColumnName("Menu_Type");
            entity.Property(e => e.System).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysMobileAuthList>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_MobileAuthList", tb => tb.HasTrigger("tr_NUP_Sys_MobileAuthList"));

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.CreaterId)
                .HasMaxLength(50)
                .HasColumnName("CreaterID");
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("GroupID");
            entity.Property(e => e.LoginEndTime).HasColumnType("datetime");
            entity.Property(e => e.LoginStartTime).HasColumnType("datetime");
            entity.Property(e => e.OpenId).HasColumnName("OpenID");
            entity.Property(e => e.Type).HasMaxLength(50);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<NupSysOidcsetting>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("NUP_Sys_OIDCSetting");

            entity.Property(e => e.AuthFailedUrl).HasMaxLength(100);
            entity.Property(e => e.AuthenticationName).HasMaxLength(50);
            entity.Property(e => e.Authority).HasMaxLength(100);
            entity.Property(e => e.ClientId).HasMaxLength(100);
            entity.Property(e => e.PostLogoutRedirectUri).HasMaxLength(100);
            entity.Property(e => e.RedirectUri).HasMaxLength(100);
            entity.Property(e => e.ResponseType).HasMaxLength(100);
            entity.Property(e => e.Scope).HasMaxLength(100);
            entity.Property(e => e.UniqueId)
                .ValueGeneratedOnAdd()
                .HasColumnName("UniqueID");
        });

        modelBuilder.Entity<NupSysOrganizationLog>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_NUP_Sys_OrganizeLog");

            entity.ToTable("NUP_Sys_OrganizationLog");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("AccountID");
            entity.Property(e => e.AccountName).HasMaxLength(50);
            entity.Property(e => e.Action).HasMaxLength(50);
            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .HasColumnName("DeptID");
            entity.Property(e => e.DeptName).HasMaxLength(50);
            entity.Property(e => e.Ip)
                .HasMaxLength(50)
                .HasColumnName("IP");
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
            entity.Property(e => e.SerialId)
                .HasMaxLength(50)
                .HasColumnName("SerialID");
            entity.Property(e => e.SerialName).HasMaxLength(50);
            entity.Property(e => e.Type).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysOtherMemu>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_NUP_Sys_Favourite");

            entity.ToTable("NUP_Sys_OtherMemu");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.CategoryTag).HasColumnName("CategoryTAG");
            entity.Property(e => e.CustomFlag).HasColumnName("Custom_Flag");
            entity.Property(e => e.CustomSortNo).HasColumnName("Custom_SortNo");
            entity.Property(e => e.ExternalFlag).HasColumnName("External_Flag");
            entity.Property(e => e.IntranetCompanyIdflag).HasColumnName("Intranet_CompanyIDFlag");
            entity.Property(e => e.IntranetCompanyName)
                .HasMaxLength(50)
                .HasColumnName("Intranet_CompanyName");
            entity.Property(e => e.IntranetDeptFlag).HasColumnName("Intranet_DeptFlag");
            entity.Property(e => e.IntranetDeptName)
                .HasMaxLength(50)
                .HasColumnName("Intranet_DeptName");
            entity.Property(e => e.IntranetHrflag).HasColumnName("Intranet_HRFlag");
            entity.Property(e => e.IntranetHrname)
                .HasMaxLength(50)
                .HasColumnName("Intranet_HRName");
            entity.Property(e => e.IntranetIdflag).HasColumnName("Intranet_IDFlag");
            entity.Property(e => e.IntranetIdname)
                .HasMaxLength(50)
                .HasColumnName("Intranet_IDName");
            entity.Property(e => e.IntranetLangFlag).HasColumnName("Intranet_LangFlag");
            entity.Property(e => e.IntranetLangName)
                .HasMaxLength(50)
                .HasColumnName("Intranet_LangName");
            entity.Property(e => e.IntranetOtherPara)
                .HasMaxLength(50)
                .HasColumnName("Intranet_OtherPara");
            entity.Property(e => e.IntranetTimeFlag).HasColumnName("Intranet_TimeFlag");
            entity.Property(e => e.IntranetTimeName)
                .HasMaxLength(50)
                .HasColumnName("Intranet_TimeName");
            entity.Property(e => e.ItMessage)
                .HasColumnType("ntext")
                .HasColumnName("IT_Message");
            entity.Property(e => e.MenuCss)
                .HasMaxLength(500)
                .HasColumnName("Menu_Css");
            entity.Property(e => e.MenuEnabled).HasColumnName("Menu_Enabled");
            entity.Property(e => e.MenuFontColor)
                .HasMaxLength(50)
                .HasColumnName("Menu_FontColor");
            entity.Property(e => e.MenuIcon)
                .HasMaxLength(100)
                .HasColumnName("Menu_Icon");
            entity.Property(e => e.MenuId)
                .HasMaxLength(50)
                .HasColumnName("Menu_ID");
            entity.Property(e => e.MenuInsideUrl)
                .HasMaxLength(250)
                .HasColumnName("Menu_Inside_Url");
            entity.Property(e => e.MenuName)
                .HasMaxLength(50)
                .HasColumnName("Menu_Name");
            entity.Property(e => e.MenuSortNo).HasColumnName("Menu_SortNo");
            entity.Property(e => e.MenuUrl)
                .HasMaxLength(2000)
                .HasColumnName("Menu_Url");
            entity.Property(e => e.MenuUrlTarget)
                .HasMaxLength(50)
                .HasColumnName("Menu_Url_Target");
            entity.Property(e => e.NeedAuth).HasMaxLength(50);
            entity.Property(e => e.OpenCompanyId)
                .HasMaxLength(4000)
                .HasColumnName("OpenCompanyID");
            entity.Property(e => e.OpenCompanyName).HasMaxLength(4000);
            entity.Property(e => e.OpenId)
                .HasMaxLength(4000)
                .HasColumnName("OpenID");
            entity.Property(e => e.OpenName).HasMaxLength(4000);
            entity.Property(e => e.OpenSavedValue).HasMaxLength(4000);
            entity.Property(e => e.PmenuId)
                .HasMaxLength(50)
                .HasColumnName("PMenu_ID");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.XsHidden).HasColumnName("Xs_Hidden");
        });

        modelBuilder.Entity<NupSysOtpkey>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_OTPKey");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("AccountID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("GroupID");
            entity.Property(e => e.OtpKey)
                .HasMaxLength(50)
                .HasColumnName("OTP_Key");
        });

        modelBuilder.Entity<NupSysPage>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_Page", tb => tb.HasTrigger("tr_NUP_Sys_Page"));

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.AdminId)
                .HasMaxLength(4000)
                .HasColumnName("AdminID");
            entity.Property(e => e.AdminName).HasMaxLength(4000);
            entity.Property(e => e.AdminSavedValue).HasMaxLength(4000);
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("Group_ID");
            entity.Property(e => e.GroupName)
                .HasMaxLength(50)
                .HasColumnName("Group_Name");
            entity.Property(e => e.NeedAuth).HasMaxLength(50);
            entity.Property(e => e.OpenCompanyId)
                .HasMaxLength(4000)
                .HasColumnName("OpenCompanyID");
            entity.Property(e => e.OpenCompanyName).HasMaxLength(4000);
            entity.Property(e => e.OpenId)
                .HasMaxLength(4000)
                .HasColumnName("OpenID");
            entity.Property(e => e.OpenName).HasMaxLength(4000);
            entity.Property(e => e.OpenSavedValue).HasMaxLength(4000);
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.SystemType).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysPageEPart>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_NUP_Sys_Menu");

            entity.ToTable("NUP_Sys_Page_ePart");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.CategoryId)
                .HasMaxLength(4000)
                .HasColumnName("CategoryID");
            entity.Property(e => e.CategoryName).HasMaxLength(4000);
            entity.Property(e => e.ColLg).HasColumnName("Col_Lg");
            entity.Property(e => e.ColMd).HasColumnName("Col_Md");
            entity.Property(e => e.ColSm).HasColumnName("Col_Sm");
            entity.Property(e => e.ColXs).HasColumnName("Col_Xs");
            entity.Property(e => e.ItMessage).HasColumnName("IT_Message");
            entity.Property(e => e.MenuBgcolor)
                .HasMaxLength(50)
                .HasColumnName("Menu_BGColor");
            entity.Property(e => e.MenuEnabled).HasColumnName("Menu_Enabled");
            entity.Property(e => e.MenuFontColor)
                .HasMaxLength(50)
                .HasColumnName("Menu_FontColor");
            entity.Property(e => e.MenuIcon)
                .HasMaxLength(100)
                .HasColumnName("Menu_Icon");
            entity.Property(e => e.MenuId)
                .HasMaxLength(50)
                .HasColumnName("Menu_ID");
            entity.Property(e => e.MenuInsideColor)
                .HasMaxLength(50)
                .HasColumnName("Menu_Inside_Color");
            entity.Property(e => e.MenuInsideUrl)
                .HasMaxLength(250)
                .HasColumnName("Menu_Inside_Url");
            entity.Property(e => e.MenuName)
                .HasMaxLength(250)
                .HasColumnName("Menu_Name");
            entity.Property(e => e.MenuSortNo).HasColumnName("Menu_SortNo");
            entity.Property(e => e.MenuType)
                .HasMaxLength(50)
                .HasColumnName("Menu_Type");
            entity.Property(e => e.MenuUrl)
                .HasMaxLength(250)
                .HasColumnName("Menu_Url");
            entity.Property(e => e.MenuUrlTarget)
                .HasMaxLength(50)
                .HasColumnName("Menu_Url_Target");
            entity.Property(e => e.NeedAuth).HasMaxLength(50);
            entity.Property(e => e.OpenCompanyId)
                .HasMaxLength(4000)
                .HasColumnName("OpenCompanyID");
            entity.Property(e => e.OpenCompanyName).HasMaxLength(4000);
            entity.Property(e => e.OpenId)
                .HasMaxLength(4000)
                .HasColumnName("OpenID");
            entity.Property(e => e.OpenName).HasMaxLength(4000);
            entity.Property(e => e.OpenSavedValue).HasMaxLength(4000);
            entity.Property(e => e.PgroupId)
                .HasMaxLength(50)
                .HasColumnName("PGroup_ID");
            entity.Property(e => e.PmenuId)
                .HasMaxLength(50)
                .HasColumnName("PMenu_ID");
            entity.Property(e => e.RowHeight).HasColumnName("Row_Height");
            entity.Property(e => e.SerialId)
                .HasMaxLength(50)
                .HasColumnName("Serial_ID");
            entity.Property(e => e.System).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysPageEPartWordsMapping>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_NUP_Sys_Menu_WordsMapping");

            entity.ToTable("NUP_Sys_Page_ePart_WordsMapping");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.Language).HasMaxLength(50);
            entity.Property(e => e.SerialId)
                .HasMaxLength(50)
                .HasColumnName("SerialID");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.Word).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysPageItemList>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_NUP_Sys_Page_ItemSetting");

            entity.ToTable("NUP_Sys_Page_ItemList");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.Bgcolor)
                .HasMaxLength(50)
                .HasColumnName("BGColor");
            entity.Property(e => e.ColLg).HasColumnName("Col_Lg");
            entity.Property(e => e.ColMd).HasColumnName("Col_Md");
            entity.Property(e => e.ColSm).HasColumnName("Col_Sm");
            entity.Property(e => e.ColXs).HasColumnName("Col_Xs");
            entity.Property(e => e.EditType)
                .HasMaxLength(50)
                .HasColumnName("Edit_Type");
            entity.Property(e => e.FontColor).HasMaxLength(50);
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("Group_ID");
            entity.Property(e => e.GroupName)
                .HasMaxLength(50)
                .HasColumnName("Group_Name");
            entity.Property(e => e.Icon).HasMaxLength(100);
            entity.Property(e => e.InsideColor)
                .HasMaxLength(50)
                .HasColumnName("Inside_Color");
            entity.Property(e => e.InsideUrl)
                .HasMaxLength(250)
                .HasColumnName("Inside_Url");
            entity.Property(e => e.ItemIcon)
                .HasMaxLength(50)
                .HasColumnName("Item_Icon");
            entity.Property(e => e.PgroupId)
                .HasMaxLength(50)
                .HasColumnName("PGroup_ID");
            entity.Property(e => e.RowHeight).HasColumnName("Row_Height");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.Type).HasMaxLength(50);
            entity.Property(e => e.Url).HasMaxLength(250);
            entity.Property(e => e.UrlTarget)
                .HasMaxLength(50)
                .HasColumnName("Url_Target");
        });

        modelBuilder.Entity<NupSysPageItemListWordsMapping>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_NUP_Sys_Page_ItemSetting_WordsMapping");

            entity.ToTable("NUP_Sys_Page_ItemList_WordsMapping");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.Language).HasMaxLength(50);
            entity.Property(e => e.SerialId)
                .HasMaxLength(50)
                .HasColumnName("SerialID");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.Word).HasMaxLength(150);
        });

        modelBuilder.Entity<NupSysPageItemModel>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_Page_ItemModel");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.ColLg).HasColumnName("Col_Lg");
            entity.Property(e => e.ColMd).HasColumnName("Col_Md");
            entity.Property(e => e.ColSm).HasColumnName("Col_Sm");
            entity.Property(e => e.ColXs).HasColumnName("Col_Xs");
            entity.Property(e => e.Icon).HasMaxLength(50);
            entity.Property(e => e.ModelId)
                .HasMaxLength(50)
                .HasColumnName("Model_ID");
            entity.Property(e => e.ModelName)
                .HasMaxLength(250)
                .HasColumnName("Model_Name");
            entity.Property(e => e.RowHeight).HasColumnName("Row_Height");
            entity.Property(e => e.SortNo).HasColumnName("Sort_No");
            entity.Property(e => e.Url).HasMaxLength(250);
        });

        modelBuilder.Entity<NupSysPageItemModelWordsMapping>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_Page_ItemModel_WordsMapping");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.Language).HasMaxLength(50);
            entity.Property(e => e.SerialId)
                .HasMaxLength(50)
                .HasColumnName("SerialID");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.Word).HasMaxLength(150);
        });

        modelBuilder.Entity<NupSysPageItemTypeList>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_NUP_Sys_Page_ItemTypeSetting");

            entity.ToTable("NUP_Sys_Page_ItemTypeList");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.Enabled).HasMaxLength(50);
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("Group_ID");
            entity.Property(e => e.GroupName)
                .HasMaxLength(50)
                .HasColumnName("Group_Name");
            entity.Property(e => e.ItemType).HasMaxLength(50);
            entity.Property(e => e.System).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysPageItemTypeListWordsMapping>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_NUP_Sys_Page_ItemTypeSetting_WordsMapping");

            entity.ToTable("NUP_Sys_Page_ItemTypeList_WordsMapping");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.Language).HasMaxLength(50);
            entity.Property(e => e.SerialId)
                .HasMaxLength(50)
                .HasColumnName("SerialID");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.Word).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysPageWordsMapping>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_Page_WordsMapping");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.Language).HasMaxLength(50);
            entity.Property(e => e.SerialId)
                .HasMaxLength(50)
                .HasColumnName("SerialID");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.Word).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysParam>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_Params");

            entity.Property(e => e.UniqueId).HasColumnName("Unique_ID");
            entity.Property(e => e.ItemName)
                .HasMaxLength(50)
                .HasColumnName("Item_Name");
            entity.Property(e => e.ItemValue)
                .HasMaxLength(500)
                .HasColumnName("Item_Value");
            entity.Property(e => e.Notes).HasMaxLength(50);
            entity.Property(e => e.SystemType).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysPersonalMenu>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_PersonalMenu");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.MenuCss)
                .HasMaxLength(50)
                .HasColumnName("Menu_Css");
            entity.Property(e => e.MenuEnabled).HasColumnName("Menu_Enabled");
            entity.Property(e => e.MenuIcon)
                .HasMaxLength(100)
                .HasColumnName("Menu_Icon");
            entity.Property(e => e.MenuId)
                .HasMaxLength(50)
                .HasColumnName("Menu_ID");
            entity.Property(e => e.MenuName)
                .HasMaxLength(50)
                .HasColumnName("Menu_Name");
            entity.Property(e => e.MenuSortNo).HasColumnName("Menu_SortNo");
            entity.Property(e => e.MenuUrl)
                .HasMaxLength(250)
                .HasColumnName("Menu_Url");
            entity.Property(e => e.MenuUrlTarget)
                .HasMaxLength(50)
                .HasColumnName("Menu_Url_Target");
            entity.Property(e => e.NeedAuth).HasMaxLength(50);
            entity.Property(e => e.OpenCompanyId)
                .HasMaxLength(4000)
                .HasColumnName("OpenCompanyID");
            entity.Property(e => e.OpenCompanyName).HasMaxLength(4000);
            entity.Property(e => e.OpenId)
                .HasMaxLength(4000)
                .HasColumnName("OpenID");
            entity.Property(e => e.OpenName).HasMaxLength(4000);
            entity.Property(e => e.OpenSavedValue).HasMaxLength(4000);
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.SystemType).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysPersonalMenuWordsMapping>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_PersonalMenu_WordsMapping");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.Language).HasMaxLength(50);
            entity.Property(e => e.SerialId)
                .HasMaxLength(50)
                .HasColumnName("SerialID");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.Word).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysSearch>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("NUP_Sys_Search");

            entity.Property(e => e.AutoCounter).ValueGeneratedOnAdd();
            entity.Property(e => e.ChineseConversion)
                .HasDefaultValueSql("((1))")
                .HasColumnName("Chinese_Conversion");
            entity.Property(e => e.ContextFlag).HasColumnName("Context_Flag");
            entity.Property(e => e.DefaultMonth).HasColumnName("defaultMonth");
            entity.Property(e => e.Enable)
                .HasMaxLength(1)
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.ExportXlsEnalbe).HasColumnName("ExportXLS_Enalbe");
            entity.Property(e => e.OfUrl)
                .HasMaxLength(100)
                .HasColumnName("OF_URL");
            entity.Property(e => e.SearchUniqueId).HasMaxLength(50);
            entity.Property(e => e.SortNo).HasColumnName("sortNO");
            entity.Property(e => e.SystemId)
                .HasMaxLength(50)
                .HasColumnName("System_ID");
            entity.Property(e => e.SystemName)
                .HasMaxLength(50)
                .HasColumnName("System_name");
            entity.Property(e => e.WsUrl)
                .HasMaxLength(100)
                .HasColumnName("WS_URL");
        });

        modelBuilder.Entity<NupSysSearchFilter>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("NUP_Sys_SearchFilter");

            entity.Property(e => e.AutoCounter).ValueGeneratedOnAdd();
            entity.Property(e => e.FilterCompare).HasMaxLength(50);
            entity.Property(e => e.FilterField).HasMaxLength(50);
            entity.Property(e => e.FilterFieldName).HasMaxLength(50);
            entity.Property(e => e.FilterType).HasMaxLength(50);
            entity.Property(e => e.SearchUniqueId).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysSearchFilterDisplay>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("NUP_Sys_SearchFilterDisplay");

            entity.Property(e => e.AutoCounter).ValueGeneratedOnAdd();
            entity.Property(e => e.FieldDisplay).HasMaxLength(50);
            entity.Property(e => e.FieldValue).HasMaxLength(50);
            entity.Property(e => e.FilterField).HasMaxLength(50);
            entity.Property(e => e.Lang).HasMaxLength(50);
            entity.Property(e => e.SearchUniqueId).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysSearchFilterWordsMapping>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("NUP_Sys_SearchFilter_WordsMapping");

            entity.Property(e => e.AutoCounter).ValueGeneratedOnAdd();
            entity.Property(e => e.FilterField).HasMaxLength(50);
            entity.Property(e => e.FilterFieldName).HasMaxLength(50);
            entity.Property(e => e.Lang).HasMaxLength(50);
            entity.Property(e => e.SearchUniqueId).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysSearchWordsMapping>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("NUP_Sys_Search_WordsMapping");

            entity.Property(e => e.AutoCounter).ValueGeneratedOnAdd();
            entity.Property(e => e.Lang).HasMaxLength(50);
            entity.Property(e => e.SearchUniqueId).HasMaxLength(50);
            entity.Property(e => e.SystemName)
                .HasMaxLength(50)
                .HasColumnName("System_name");
        });

        modelBuilder.Entity<NupSysSecurity>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_Security");

            entity.Property(e => e.UniqueId).HasColumnName("Unique_ID");
            entity.Property(e => e.AccountLockCount).HasColumnName("Account_LockCount");
            entity.Property(e => e.AccountLockEnabled).HasColumnName("Account_Lock_Enabled");
            entity.Property(e => e.AccountLockTime).HasColumnName("Account_LockTime");
            entity.Property(e => e.AllowIpSecurity)
                .HasMaxLength(100)
                .HasColumnName("Allow_IP_Security");
            entity.Property(e => e.FirstPasswordNeedChageTag).HasColumnName("First_PasswordNeedChageTag");
            entity.Property(e => e.GpsSecurityEnabled).HasColumnName("GPS_Security_Enabled");
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("Group_ID");
            entity.Property(e => e.IpSecurityEnabled).HasColumnName("IP_Security_Enabled");
            entity.Property(e => e.LatAndLng).HasMaxLength(100);
            entity.Property(e => e.LoginAlertEnable).HasColumnName("LoginAlert_Enable");
            entity.Property(e => e.MailAuthCompanyName)
                .HasMaxLength(100)
                .HasColumnName("MailAuth_CompanyName");
            entity.Property(e => e.MailAuthEnabled).HasColumnName("MailAuth_Enabled");
            entity.Property(e => e.MailAuthUsefulTime).HasColumnName("MailAuth_UsefulTime");
            entity.Property(e => e.MobileAuthEnabled).HasColumnName("MobileAuth_Enabled");
            entity.Property(e => e.MoblieWhiteListEnable).HasColumnName("MoblieWhiteList_Enable");
            entity.Property(e => e.OtpEnabled).HasColumnName("OTP_Enabled");
            entity.Property(e => e.PassWordChangeEnabled).HasColumnName("PassWord_Change_Enabled");
            entity.Property(e => e.PassWordChangeValidDay).HasColumnName("PassWord_Change_ValidDay");
            entity.Property(e => e.PassWordCheckType)
                .HasMaxLength(50)
                .HasColumnName("PassWord_CheckType");
            entity.Property(e => e.PassWordHistoryEnabled).HasColumnName("PassWord_History_Enabled");
            entity.Property(e => e.PassWordHistoryTimes).HasColumnName("PassWord_History_Times");
            entity.Property(e => e.PassWordSizeLimit).HasColumnName("PassWord_SizeLimit");
            entity.Property(e => e.SecurityEnabled).HasColumnName("Security_Enabled");
            entity.Property(e => e.SecurityStandbyTime).HasColumnName("Security_StandbyTime");
            entity.Property(e => e.SecurityWaitingTime).HasColumnName("Security_WaitingTime");
            entity.Property(e => e.SecurityWaitingUrl)
                .HasMaxLength(50)
                .HasColumnName("Security_WaitingUrl");
            entity.Property(e => e.VerifyEnabled).HasColumnName("Verify_Enabled");
            entity.Property(e => e.WebSocketEnabled)
                .HasMaxLength(50)
                .HasColumnName("WebSocket_Enabled");
        });

        modelBuilder.Entity<NupSysSettingMenuList>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_SettingMenuList");

            entity.Property(e => e.UniqueId).HasColumnName("Unique_ID");
            entity.Property(e => e.MenuBgcolor)
                .HasMaxLength(50)
                .HasColumnName("Menu_BGColor");
            entity.Property(e => e.MenuClass)
                .HasMaxLength(50)
                .HasColumnName("Menu_Class");
            entity.Property(e => e.MenuEnabled).HasColumnName("Menu_Enabled");
            entity.Property(e => e.MenuFontColor)
                .HasMaxLength(50)
                .HasColumnName("Menu_FontColor");
            entity.Property(e => e.MenuIcon)
                .HasMaxLength(100)
                .HasColumnName("Menu_Icon");
            entity.Property(e => e.MenuId)
                .HasMaxLength(50)
                .HasColumnName("Menu_ID");
            entity.Property(e => e.MenuName)
                .HasMaxLength(50)
                .HasColumnName("Menu_Name");
            entity.Property(e => e.MenuNotify)
                .HasMaxLength(350)
                .HasColumnName("Menu_Notify");
            entity.Property(e => e.MenuSort).HasColumnName("Menu_Sort");
            entity.Property(e => e.MenuUrl)
                .HasMaxLength(250)
                .HasColumnName("Menu_Url");
            entity.Property(e => e.MenuUrlTarget)
                .HasMaxLength(50)
                .HasColumnName("Menu_Url_Target");
            entity.Property(e => e.ShowEnabled).HasColumnName("Show_Enabled");
            entity.Property(e => e.System).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysSettingMenuListWordsMapping>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_SettingMenuList_WordsMapping");

            entity.Property(e => e.UniqueId).HasColumnName("Unique_ID");
            entity.Property(e => e.Language).HasMaxLength(50);
            entity.Property(e => e.MenuClass)
                .HasMaxLength(50)
                .HasColumnName("Menu_Class");
            entity.Property(e => e.SerialId)
                .HasMaxLength(50)
                .HasColumnName("SerialID");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.Word).HasMaxLength(150);
            entity.Property(e => e.WordNotify)
                .HasMaxLength(350)
                .HasColumnName("Word_Notify");
        });

        modelBuilder.Entity<NupSysSsolog>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_SSOLog");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.ClientIp)
                .HasMaxLength(50)
                .HasColumnName("ClientIP");
            entity.Property(e => e.FromPage).HasMaxLength(50);
            entity.Property(e => e.RequestTime).HasColumnType("datetime");
            entity.Property(e => e.Requester).HasMaxLength(50);
            entity.Property(e => e.System).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysSsotoken>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("NUP_Sys_SSOToken");

            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .HasColumnName("CompanyID");
            entity.Property(e => e.Token).HasMaxLength(50);
            entity.Property(e => e.UniqueId)
                .ValueGeneratedOnAdd()
                .HasColumnName("UniqueID");
        });

        modelBuilder.Entity<NupSysStrConv>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_StrConv");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.Lang)
                .HasMaxLength(12)
                .HasColumnName("lang");
            entity.Property(e => e.ReplaceStr)
                .HasMaxLength(50)
                .HasColumnName("replaceStr");
            entity.Property(e => e.Str)
                .HasMaxLength(50)
                .HasColumnName("str");
        });

        modelBuilder.Entity<NupSysSubMenuList>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_EIP_data_SubMenuList");

            entity.ToTable("NUP_Sys_SubMenuList");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.MenuId)
                .HasMaxLength(50)
                .HasColumnName("MenuID");
            entity.Property(e => e.MenuName).HasMaxLength(50);
            entity.Property(e => e.NeedAuth).HasMaxLength(50);
            entity.Property(e => e.OpenCompanyId)
                .HasMaxLength(4000)
                .HasColumnName("OpenCompanyID");
            entity.Property(e => e.OpenCompanyName).HasMaxLength(4000);
            entity.Property(e => e.OpenId).HasColumnName("OpenID");
            entity.Property(e => e.OpenName).HasMaxLength(4000);
            entity.Property(e => e.OpenSavedValue).HasMaxLength(4000);
            entity.Property(e => e.ParentMenuId)
                .HasMaxLength(50)
                .HasColumnName("ParentMenuID");
            entity.Property(e => e.Url)
                .HasMaxLength(200)
                .HasColumnName("URL");
        });

        modelBuilder.Entity<NupSysSubMenuListWordsMapping>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_EIP_data_SubMenuList_WordsMapping");

            entity.ToTable("NUP_Sys_SubMenuList_WordsMapping");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.BaseIp)
                .HasMaxLength(50)
                .HasColumnName("Base_IP");
            entity.Property(e => e.ItMessage).HasColumnName("IT_Message");
            entity.Property(e => e.Language).HasMaxLength(50);
            entity.Property(e => e.LogoutUrl)
                .HasMaxLength(250)
                .HasColumnName("Logout_Url");
            entity.Property(e => e.NotifyUrl)
                .HasMaxLength(250)
                .HasColumnName("Notify_Url");
            entity.Property(e => e.PermissionTime).HasColumnName("Permission_Time");
            entity.Property(e => e.PserialId)
                .HasMaxLength(50)
                .HasColumnName("PSerialID");
            entity.Property(e => e.SerialId)
                .HasMaxLength(50)
                .HasColumnName("SerialID");
            entity.Property(e => e.ShowStr).HasMaxLength(200);
            entity.Property(e => e.SsoUrl)
                .HasMaxLength(250)
                .HasColumnName("SSO_Url");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.SystemKey).HasMaxLength(500);
            entity.Property(e => e.SystemName)
                .HasMaxLength(50)
                .HasColumnName("System_Name");
            entity.Property(e => e.TodoUrl)
                .HasMaxLength(250)
                .HasColumnName("Todo_Url");
        });

        modelBuilder.Entity<NupSysSystem>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_NUP_Sys");

            entity.ToTable("NUP_Sys_System");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.BaseIp)
                .HasMaxLength(150)
                .HasColumnName("Base_IP");
            entity.Property(e => e.ItMessage).HasColumnName("IT_Message");
            entity.Property(e => e.LoginUrl)
                .HasMaxLength(250)
                .HasColumnName("Login_Url");
            entity.Property(e => e.LogoutUrl)
                .HasMaxLength(250)
                .HasColumnName("Logout_Url");
            entity.Property(e => e.NotifyUrl)
                .HasMaxLength(250)
                .HasColumnName("Notify_Url");
            entity.Property(e => e.PermissionTime).HasColumnName("Permission_Time");
            entity.Property(e => e.SsoUrl)
                .HasMaxLength(250)
                .HasColumnName("SSO_Url");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.SystemKey).HasMaxLength(500);
            entity.Property(e => e.SystemName)
                .HasMaxLength(50)
                .HasColumnName("System_Name");
            entity.Property(e => e.SystemType).HasMaxLength(50);
            entity.Property(e => e.TodoUrl)
                .HasMaxLength(250)
                .HasColumnName("Todo_Url");
        });

        modelBuilder.Entity<NupSysSystemType>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("NUP_Sys_SystemType");

            entity.Property(e => e.SystemType).HasMaxLength(50);
            entity.Property(e => e.UniqueId)
                .ValueGeneratedOnAdd()
                .HasColumnName("UniqueID");
        });

        modelBuilder.Entity<NupSysSystemWordsMapping>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_System_WordsMapping");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.Language).HasMaxLength(50);
            entity.Property(e => e.SerialId)
                .HasMaxLength(50)
                .HasColumnName("SerialID");
            entity.Property(e => e.Word).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysWebSocketConnection>(entity =>
        {
            entity.HasKey(e => e.ConnectionId);

            entity.ToTable("NUP_Sys_WebSocketConnections");

            entity.Property(e => e.ConnectionId).HasMaxLength(50);
            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("AccountID");
            entity.Property(e => e.LoginId)
                .HasMaxLength(64)
                .HasColumnName("LoginID");
            entity.Property(e => e.UpdatedTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<NupSysWebSocketList>(entity =>
        {
            entity.HasKey(e => new { e.LoginId, e.System, e.IsMobile }).HasName("PK__NUP_Sys___907337BDCC524C47");

            entity.ToTable("NUP_Sys_WebSocketList");

            entity.Property(e => e.LoginId)
                .HasMaxLength(64)
                .HasColumnName("LoginID");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("AccountID");
            entity.Property(e => e.CreatedTime).HasColumnType("datetime");
            entity.Property(e => e.UpdatedTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<NupSysWebSocketUser>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("NUP_Sys_WebSocketUser");

            entity.HasIndex(e => new { e.System, e.AccountId }, "UK_NUP_Sys_WebSocketUser").IsUnique();

            entity.Property(e => e.AccountId)
                .HasMaxLength(50)
                .HasColumnName("AccountID");
            entity.Property(e => e.AutoCounter).ValueGeneratedOnAdd();
            entity.Property(e => e.CreateDt).HasColumnName("CreateDT");
            entity.Property(e => e.CreateUserId)
                .HasMaxLength(50)
                .HasColumnName("CreateUserID");
            entity.Property(e => e.System).HasMaxLength(50);
        });

        modelBuilder.Entity<NupSysWebStyle>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_Sys_WebStyle");

            entity.Property(e => e.UniqueId).HasColumnName("Unique_ID");
            entity.Property(e => e.FixedMenuBar).HasColumnName("Fixed_MenuBar");
            entity.Property(e => e.LeftMenu).HasColumnName("Left_Menu");
            entity.Property(e => e.WebStyle)
                .HasMaxLength(50)
                .HasColumnName("Web_Style");
        });

        modelBuilder.Entity<NupSysWordsMapping>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_NUP_Sys_WrodsMapping");

            entity.ToTable("NUP_Sys_WordsMapping");

            entity.Property(e => e.UniqueId).HasColumnName("Unique_ID");
            entity.Property(e => e.Class).HasMaxLength(50);
            entity.Property(e => e.LanguageId)
                .HasMaxLength(50)
                .HasColumnName("Language_ID");
            entity.Property(e => e.SerialId)
                .HasMaxLength(50)
                .HasColumnName("SerialID");
            entity.Property(e => e.Word).HasMaxLength(200);
        });

        modelBuilder.Entity<NupUiAccountList>(entity =>
        {
            entity.HasKey(e => e.AccountId);

            entity.ToTable("NUP_UI_AccountList");

            entity.Property(e => e.AccountId)
                .HasMaxLength(64)
                .HasColumnName("AccountID");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.LastModifyTime).HasColumnType("datetime");
            entity.Property(e => e.Password).HasMaxLength(128);
            entity.Property(e => e.RoleId)
                .HasMaxLength(64)
                .HasColumnName("RoleID");
        });

        modelBuilder.Entity<NupUiBpmprofile>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_BPMProfile");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(64)
                .HasColumnName("CompanyID");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.Creator).HasMaxLength(64);
            entity.Property(e => e.DisplayName).HasMaxLength(64);
            entity.Property(e => e.Identify).HasMaxLength(64);
            entity.Property(e => e.LastEditor).HasMaxLength(64);
            entity.Property(e => e.LastModifyTime).HasColumnType("datetime");
            entity.Property(e => e.SqlUniqueId)
                .HasMaxLength(64)
                .HasColumnName("SqlUniqueID");
            entity.Property(e => e.UiUniqueId)
                .HasMaxLength(64)
                .HasColumnName("UiUniqueID");
        });

        modelBuilder.Entity<NupUiBpmprofileProcessControl>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_BPMProfileProcessControl");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.DiagramId)
                .HasMaxLength(50)
                .HasColumnName("DiagramID");
            entity.Property(e => e.ProcessId)
                .HasMaxLength(50)
                .HasColumnName("ProcessID");
            entity.Property(e => e.ProfileUniqueId)
                .HasMaxLength(64)
                .HasColumnName("ProfileUniqueID");
        });

        modelBuilder.Entity<NupUiCustomComponent>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_CustomComponent");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.ComponentId).HasColumnName("ComponentID");
            entity.Property(e => e.DisplayName).HasMaxLength(64);
        });

        modelBuilder.Entity<NupUiCustomerUicomponent>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_dbo.NUP_UI_CustomerUIComponent");

            entity.ToTable("NUP_UI_CustomerUIComponent");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(64);
            entity.Property(e => e.UiuniqueId)
                .HasMaxLength(64)
                .HasColumnName("UIUniqueID");
        });

        modelBuilder.Entity<NupUiDeployList>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_NUP_UI_Deploy");

            entity.ToTable("NUP_UI_DeployList");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.ItemUniqueId)
                .HasMaxLength(64)
                .HasColumnName("ItemUniqueID");
            entity.Property(e => e.Type).HasMaxLength(64);
        });

        modelBuilder.Entity<NupUiDpsdataHistory>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("NUP_UI_DPSDataHistory");

            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.DpsdiagramId)
                .HasMaxLength(64)
                .HasColumnName("DPSDiagramID");
            entity.Property(e => e.DpsuniqueId)
                .HasMaxLength(64)
                .HasColumnName("DPSUniqueID");
            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
        });

        modelBuilder.Entity<NupUiDpsdatum>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_DPSData");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.Author).HasMaxLength(64);
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.DisplayName).HasMaxLength(64);
            entity.Property(e => e.LastModifyTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<NupUiDpsregistry>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_DPSRegistry");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.LastModifyTime).HasColumnType("datetime");
            entity.Property(e => e.ServerHost).HasMaxLength(64);
        });

        modelBuilder.Entity<NupUiFileList>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_FileList");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.DisplayName).HasMaxLength(64);
            entity.Property(e => e.LastModifyTime).HasColumnType("datetime");
            entity.Property(e => e.ParentUniqueId)
                .HasMaxLength(64)
                .HasColumnName("ParentUniqueID");
            entity.Property(e => e.Type).HasMaxLength(50);
        });

        modelBuilder.Entity<NupUiLangDataList>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_NUP_UI_LangFileList");

            entity.ToTable("NUP_UI_LangDataList");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.DisplayName).HasMaxLength(64);
            entity.Property(e => e.FileId)
                .HasMaxLength(64)
                .HasColumnName("FileID");
        });

        modelBuilder.Entity<NupUiLog>(entity =>
        {
            entity.HasKey(e => e.AutoCounter);

            entity.ToTable("NUP_UI_Log");

            entity.Property(e => e.AccountId)
                .HasMaxLength(64)
                .HasColumnName("AccountID");
            entity.Property(e => e.Action).HasMaxLength(64);
            entity.Property(e => e.ClientIp)
                .HasMaxLength(64)
                .HasColumnName("ClientIP");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<NupUiRegularExpression>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_RegularExpression");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.DisplayName).HasMaxLength(64);
            entity.Property(e => e.RegularExpression).HasMaxLength(255);
        });

        modelBuilder.Entity<NupUiRegularExpressionCustom>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PK_NUP_UI_RegularExpression_Custom_1");

            entity.ToTable("NUP_UI_RegularExpression_Custom");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.DisplayName).HasMaxLength(64);
            entity.Property(e => e.RegularExpression).HasMaxLength(255);
        });

        modelBuilder.Entity<NupUiRenderDataLog>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_RenderDataLog");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.Editor).HasMaxLength(64);
            entity.Property(e => e.RequisitionId)
                .HasMaxLength(64)
                .HasColumnName("RequisitionID");
        });

        modelBuilder.Entity<NupUiRenderDatum>(entity =>
        {
            entity.HasKey(e => e.RequisitionId);

            entity.ToTable("NUP_UI_RenderData");

            entity.Property(e => e.RequisitionId)
                .HasMaxLength(64)
                .HasColumnName("RequisitionID");
            entity.Property(e => e.BpmprofileUniqueId)
                .HasMaxLength(64)
                .HasColumnName("BPMProfileUniqueID");
            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
        });

        modelBuilder.Entity<NupUiRoleInfo>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_RoleInfo");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.LastModifyTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<NupUiRoleStruct>(entity =>
        {
            entity.HasKey(e => new { e.UniqueId, e.RoleId });

            entity.ToTable("NUP_UI_RoleStruct");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.RoleId)
                .HasMaxLength(64)
                .HasColumnName("RoleID");
        });

        modelBuilder.Entity<NupUiSapprofile>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_SAPProfile");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.Client).HasMaxLength(64);
            entity.Property(e => e.DisplayName).HasMaxLength(64);
            entity.Property(e => e.Dpssapid)
                .HasMaxLength(64)
                .HasColumnName("DPSSAPID");
            entity.Property(e => e.Id)
                .HasMaxLength(64)
                .HasColumnName("ID");
            entity.Property(e => e.Language).HasMaxLength(64);
            entity.Property(e => e.Password).HasMaxLength(128);
            entity.Property(e => e.Saprouter)
                .HasMaxLength(64)
                .HasColumnName("SAPRouter");
            entity.Property(e => e.Server).HasMaxLength(64);
            entity.Property(e => e.SysId)
                .HasMaxLength(64)
                .HasColumnName("SysID");
            entity.Property(e => e.SysNum).HasMaxLength(64);
        });

        modelBuilder.Entity<NupUiSqlprofile>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_SQLProfile");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.DatabaseName).HasMaxLength(64);
            entity.Property(e => e.Dbtype)
                .HasMaxLength(50)
                .HasColumnName("DBType");
            entity.Property(e => e.DisplayName).HasMaxLength(64);
            entity.Property(e => e.DpsdatabaseId)
                .HasMaxLength(64)
                .HasColumnName("DPSDatabaseID");
            entity.Property(e => e.Password).HasMaxLength(128);
            entity.Property(e => e.ServerName).HasMaxLength(64);
            entity.Property(e => e.UserName).HasMaxLength(64);
        });

        modelBuilder.Entity<NupUiTag>(entity =>
        {
            entity.HasKey(e => e.Tag);

            entity.ToTable("NUP_UI_Tags");

            entity.Property(e => e.Tag).HasMaxLength(64);
            entity.Property(e => e.Type).HasMaxLength(64);
            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
        });

        modelBuilder.Entity<NupUiTagsDetail>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_TagsDetail");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.Tag).HasMaxLength(64);
            entity.Property(e => e.Value).HasMaxLength(64);
        });

        modelBuilder.Entity<NupUiUidataHistory>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_UIDataHistory");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.UiuniqueId)
                .HasMaxLength(64)
                .HasColumnName("UIUniqueID");
        });

        modelBuilder.Entity<NupUiUidatum>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_UIData");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
        });

        modelBuilder.Entity<NupUiUiimportBpmprofile>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_UIImportBPMProfile");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.BpmprofileUniqueId)
                .HasMaxLength(64)
                .HasColumnName("BPMProfileUniqueID");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(64)
                .HasColumnName("CompanyID");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.Creator).HasMaxLength(64);
            entity.Property(e => e.DisplayName).HasMaxLength(64);
            entity.Property(e => e.Identify).HasMaxLength(64);
            entity.Property(e => e.ImportKey).HasMaxLength(64);
            entity.Property(e => e.LastEditor).HasMaxLength(64);
            entity.Property(e => e.LastModifyTime).HasColumnType("datetime");
            entity.Property(e => e.SqlUniqueId)
                .HasMaxLength(64)
                .HasColumnName("SqlUniqueID");
            entity.Property(e => e.UiUniqueId)
                .HasMaxLength(64)
                .HasColumnName("UiUniqueID");
        });

        modelBuilder.Entity<NupUiUiimportBpmprofileProcessControl>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_UIImportBPMProfileProcessControl");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.BpmprofileProcessControlUniqueId)
                .HasMaxLength(64)
                .HasColumnName("BPMProfileProcessControlUniqueID");
            entity.Property(e => e.DiagramId)
                .HasMaxLength(50)
                .HasColumnName("DiagramID");
            entity.Property(e => e.ImportKey).HasMaxLength(64);
            entity.Property(e => e.ProcessId)
                .HasMaxLength(50)
                .HasColumnName("ProcessID");
            entity.Property(e => e.ProfileUniqueId)
                .HasMaxLength(64)
                .HasColumnName("ProfileUniqueID");
        });

        modelBuilder.Entity<NupUiUiimportDatum>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_UIImportData");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.DisplayName).HasMaxLength(64);
            entity.Property(e => e.ImgUrl).HasColumnName("ImgURL");
            entity.Property(e => e.ImportKey).HasMaxLength(64);
            entity.Property(e => e.ParentName).HasMaxLength(64);
            entity.Property(e => e.ParentUniqueId)
                .HasMaxLength(64)
                .HasColumnName("ParentUniqueID");
            entity.Property(e => e.UiuniqueId)
                .HasMaxLength(64)
                .HasColumnName("UIUniqueID");
        });

        modelBuilder.Entity<NupUiUiimportDpsdatum>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_UIImportDPSData");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.DisplayName).HasMaxLength(64);
            entity.Property(e => e.DpsdiagramId)
                .HasMaxLength(64)
                .HasColumnName("DPSDiagramID");
            entity.Property(e => e.DpsuniqueId)
                .HasMaxLength(64)
                .HasColumnName("DPSUniqueID");
            entity.Property(e => e.ImportKey).HasMaxLength(64);
        });

        modelBuilder.Entity<NupUiUitemplateDatum>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_UITemplateData");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.DisplayName).HasMaxLength(64);
            entity.Property(e => e.ImgUrl).HasColumnName("ImgURL");
        });

        modelBuilder.Entity<NupUiVersion>(entity =>
        {
            entity.HasKey(e => e.Version).HasName("PK_NUP_UI_UIVersion");

            entity.ToTable("NUP_UI_Version");

            entity.Property(e => e.Version).ValueGeneratedNever();
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.LastRunningTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<NupUiViewRegularExpression>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("NUP_UI_View_RegularExpression");

            entity.Property(e => e.DisplayName)
                .HasMaxLength(64)
                .HasColumnName("displayName");
            entity.Property(e => e.IsLocalization).HasColumnName("isLocalization");
            entity.Property(e => e.RegularExpression)
                .HasMaxLength(255)
                .HasColumnName("regularExpression");
            entity.Property(e => e.Type)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("type");
            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("uniqueID");
        });

        modelBuilder.Entity<NupUiWebApiprofile>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("NUP_UI_WebAPIProfile");

            entity.Property(e => e.UniqueId)
                .HasMaxLength(64)
                .HasColumnName("UniqueID");
            entity.Property(e => e.DisplayName).HasMaxLength(64);
            entity.Property(e => e.Url).HasColumnName("URL");
            entity.Property(e => e.VariableName).HasMaxLength(64);
        });

        modelBuilder.Entity<NupViewDept>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("NUP_View_Dept");

            entity.Property(e => e.CompanyId)
                .HasMaxLength(36)
                .HasColumnName("CompanyID");
            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .HasColumnName("DeptID");
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.HrCode).HasMaxLength(36);
            entity.Property(e => e.ParentDept).HasMaxLength(64);
        });

        modelBuilder.Entity<NupViewMember>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("NUP_View_Member");

            entity.Property(e => e.AccountId)
                .HasMaxLength(64)
                .HasColumnName("AccountID");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(36)
                .HasColumnName("CompanyID");
            entity.Property(e => e.DefaultLang).HasMaxLength(50);
            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .HasColumnName("DeptID");
            entity.Property(e => e.DeptName).HasMaxLength(128);
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("EMail");
            entity.Property(e => e.LockDate)
                .HasColumnType("datetime")
                .HasColumnName("Lock_Date");
            entity.Property(e => e.LockFlag).HasColumnName("Lock_Flag");
            entity.Property(e => e.MemberName).HasMaxLength(128);
            entity.Property(e => e.ParentDept).HasMaxLength(64);
            entity.Property(e => e.Password).HasMaxLength(128);
            entity.Property(e => e.Photograph).HasMaxLength(255);
            entity.Property(e => e.ViewCompanyId)
                .HasMaxLength(4000)
                .HasColumnName("ViewCompanyID");
        });

        modelBuilder.Entity<NupViewMenuControl>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("NUP_View_MenuControl");

            entity.Property(e => e.BaseIp)
                .HasMaxLength(50)
                .HasColumnName("Base_IP");
            entity.Property(e => e.ExternalWeb).HasColumnName("External_Web");
            entity.Property(e => e.LoadMenuUrl)
                .HasMaxLength(50)
                .HasColumnName("LoadMenu_Url");
            entity.Property(e => e.MenuId)
                .HasMaxLength(50)
                .HasColumnName("Menu_ID");
            entity.Property(e => e.MenuType)
                .HasMaxLength(50)
                .HasColumnName("Menu_Type");
            entity.Property(e => e.System).HasMaxLength(50);
            entity.Property(e => e.SystemType).HasMaxLength(50);
            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
        });

        modelBuilder.Entity<Schema>(entity =>
        {
            entity.HasKey(e => e.SchemaVersion).HasName("PK__Schema__04D490DB12DD30FF");

            entity.ToTable("Schema", "SignalR");

            entity.Property(e => e.SchemaVersion).ValueGeneratedNever();
        });

        modelBuilder.Entity<SystemLogHtmlImg>(entity =>
        {
            entity.HasKey(e => e.UniqueId);

            entity.ToTable("System_Log_HtmlImg");

            entity.Property(e => e.UniqueId).HasColumnName("UniqueID");
            entity.Property(e => e.FromWhere).HasMaxLength(150);
            entity.Property(e => e.ImgFile).HasMaxLength(150);
            entity.Property(e => e.SerialId)
                .HasMaxLength(150)
                .HasColumnName("SerialID");
            entity.Property(e => e.SubmitDate).HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
