<<<<<<< HEAD
﻿using MealsOnWheels.Data.MowModels;
=======
﻿
using DocumentFormat.OpenXml.Bibliography;
using MealsOnWheels.Data.MowModels;
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
using MealsOnWheels.Data.MOWModels;
using MealsOnWheels.Shared.DTO.Client.Exception;
using MealsOnWheels.Shared.DTO.ReportData.DriverList;
using MealsOnWheels.Shared.DTO.ReportData.LabelList;
using MealsOnWheels.Shared.DTO.Request.Client;
using Microsoft.EntityFrameworkCore;

namespace MealsOnWheels.Data.EFContext;

public partial class MowContext : DbContext
{
    public MowContext()
    {
    }

    public MowContext(DbContextOptions<MowContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AdministrationAccount> AdministrationAccounts { get; set; }

    public virtual DbSet<MowCallLog> MowCallLogs { get; set; }

    public virtual DbSet<MowCallLogsClient> MowCallLogsClients { get; set; }

    public virtual DbSet<MowCity> MowCities { get; set; }

    public virtual DbSet<MowClient> MowClients { get; set; }

    public virtual DbSet<MowClientCity> MowClientCities { get; set; }

    public virtual DbSet<MowClientDhb> MowClientDhbs { get; set; }

    public virtual DbSet<MowClientEthnicity> MowClientEthnicity { get; set; }

    public virtual DbSet<MowClientKitchen> MowClientKitchens { get; set; }
<<<<<<< HEAD
    public virtual DbSet<MowDhbReferralForm> MowDhbReferralForms { get; set; }
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89

    public virtual DbSet<MowClientReferralSource> MowClientReferralSources { get; set; }

    public virtual DbSet<MowClientRoute> MowClientRoutes { get; set; }

    public virtual DbSet<MowDhb> MowDhbs { get; set; }

    public virtual DbSet<MowDhbAccount> MowDhbAccounts { get; set; }

    public virtual DbSet<MowDhbCity> MowDhbCities { get; set; }

    public virtual DbSet<MowDhbKitchen> MowDhbKitchens { get; set; }

    public virtual DbSet<MowDriverAssociation> MowDriverAssociations { get; set; }

    public virtual DbSet<MowEthnicity> MowEthnicities { get; set; }

    public virtual DbSet<MowExitReason> MowExitReasons { get; set; }

    public virtual DbSet<MowKitchen> MowKitchens { get; set; }

    public virtual DbSet<MowKitchenCity> MowKitchenCities { get; set; }

    public virtual DbSet<MowMealPrice> MowMealPrices { get; set; }

    public virtual DbSet<MowMealType> MowMealTypes { get; set; }

    public virtual DbSet<MowMealTypeSpecialInstruction> MowMealTypeSpecialInstructions { get; set; }

    public virtual DbSet<MowReferralSource> MowReferralSources { get; set; }

    public virtual DbSet<MowRoute> MowRoutes { get; set; }

    public virtual DbSet<MowRoutesDriverAssociation> MowRoutesDriverAssociations { get; set; }

    public virtual DbSet<MowRoutesKitchen> MowRoutesKitchens { get; set; }

    public virtual DbSet<MowSpecialInstruction> MowSpecialInstructions { get; set; }

    public virtual DbSet<SmartqException> SmartqExceptions { get; set; }

    public virtual DbSet<SmartqExceptionItem> SmartqExceptionItems { get; set; }

    public virtual DbSet<SmartqFeedback> SmartqFeedbacks { get; set; }

    public virtual DbSet<SmartqForecastOrder> SmartqForecastOrders { get; set; }

    public virtual DbSet<SmartqForecastOrderItem> SmartqForecastOrderItems { get; set; }

    public virtual DbSet<SmartqOrder> SmartqOrders { get; set; }

    public virtual DbSet<SmartqOrderItem> SmartqOrderItems { get; set; }

    public virtual DbSet<SmartqSubscription> SmartqSubscriptions { get; set; }

    public virtual DbSet<SmartqSubscriptionItem> SmartqSubscriptionItems { get; set; }

    public virtual DbSet<SystemUser> SystemUsers { get; set; }

    public virtual DbSet<SystemUserrole> SystemUserroles { get; set; }

    public virtual DbSet<SystemUserrole1> SystemUserroles1 { get; set; }
    public virtual DbSet<MowEmailTemplate> MowEmailTemplates { get; set; }
    public virtual DbSet<Module> Module { get; set; }
    public virtual DbSet<Permission> Permission { get; set; }
    public virtual DbSet<ModulePermission> ModulePermission { get; set; }
    public virtual DbSet<ModulePermissionRole> ModulePermissionRole { get; set; }

    public virtual DbSet<Traylist_Order_Item_Custom_date> Traylist_Order_Item_Custom_dates { get; set; }

    public virtual DbSet<OverlapResult> OverlapResult { get; set; }

    public virtual DbSet<EmergencyRelationship> EmergencyRelationships { get; set; }
<<<<<<< HEAD

    public virtual DbSet<MowMealCredit> MowMealCredits { get; set; }


    public virtual DbSet<MowMealPriceNew> MowMealPricesNew { get; set; }
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdministrationAccount>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("administration_account");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp")
                .HasColumnName("created_date");
            entity.Property(e => e.Dp)
                .HasMaxLength(200)
                .HasColumnName("dp");
            entity.Property(e => e.Email)
                .HasMaxLength(200)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(200)
                .HasColumnName("fullname");
            entity.Property(e => e.IsLocalUser).HasColumnName("islocaluser");
            entity.Property(e => e.RoleHelper)
                .HasColumnType("text")
                .HasColumnName("role_helper");
            entity.Property(e => e.StorePassword)
                .HasMaxLength(200)
                .HasColumnName("storepassword");
            entity.Property(e => e.TestVersion)
                .HasMaxLength(200)
                .HasColumnName("test_version");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.UserStatus).HasColumnName("user_status");
<<<<<<< HEAD
            entity.Property(e => e.SSOEmail)
                .HasMaxLength(500)
                .HasColumnName("email_sso");
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
        });

        modelBuilder.Entity<MowCallLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("mow_call_logs");

            entity.HasIndex(e => new { e.CalllogId, e.Id }, "idx_mow_call_logs_calllog_id_asc");

            entity.HasIndex(e => new { e.SystemChangedBy, e.Id }, "idx_mow_call_logs_system_changedby");

            entity.HasIndex(e => new { e.SystemOwner, e.Id }, "idx_mow_call_logs_system_owner");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CalllogFutureDate)
                .HasColumnType("timestamp")
                .HasColumnName("calllog_futuredate");
            entity.Property(e => e.CalllogId).HasColumnName("calllog_id");
            entity.Property(e => e.ChangedDate)
                .HasColumnType("timestamp")
                .HasColumnName("changeddate");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp")
                .HasColumnName("createddate");
            entity.Property(e => e.DateTime)
                .HasColumnType("timestamp")
                .HasColumnName("datetime");
            entity.Property(e => e.Details)
                .HasColumnType("text")
                .HasColumnName("details");
            entity.Property(e => e.IncidentDate)
                .HasColumnType("timestamp")
                .HasColumnName("incident_date");
            entity.Property(e => e.SystemChangedBy).HasColumnName("system_changedby");
            entity.Property(e => e.SystemOwner).HasColumnName("system_owner");
        });

        modelBuilder.Entity<MowCallLogsClient>(entity =>
        {
            entity.HasKey(e => new { e.MowCallLogsId, e.MowClientId }).HasName("PRIMARY");

            entity.ToTable("mow_call_logs_client");

            entity.HasIndex(e => new { e.MowClientId, e.MowCallLogsId }, "idx_mow_call_logs_client_mow_client_mow_call_logs");

            entity.HasIndex(e => e.MowCallLogsId, "mow_call_logsid").IsUnique();

            entity.Property(e => e.MowCallLogsId).HasColumnName("mow_call_logsid");
            entity.Property(e => e.MowClientId).HasColumnName("mow_clientid");
        });

        modelBuilder.Entity<MowCity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("mow_city");

            entity.HasIndex(e => new { e.SystemChangedBy, e.Id }, "idx_mow_city_system_changedby");

            entity.HasIndex(e => new { e.SystemOwner, e.Id }, "idx_mow_city_system_owner");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ChangedDate)
                .HasColumnType("timestamp")
                .HasColumnName("changeddate");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp")
                .HasColumnName("createddate");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.Status)
                .HasMaxLength(8)
                .HasColumnName("status");
            entity.Property(e => e.SystemChangedBy).HasColumnName("system_changedby");
            entity.Property(e => e.SystemOwner).HasColumnName("system_owner");
        });

        modelBuilder.Entity<MowClient>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("mow_client");

            entity.HasIndex(e => new { e.SystemChangedBy, e.Id }, "idx_mow_client_system_changedby");

            entity.HasIndex(e => new { e.SystemOwner, e.Id }, "idx_mow_client_system_owner");

            entity.HasIndex(e => e.OracleId, "oracle_id");

            entity.HasIndex(e => e.EmailId, "sample_12_10_2022");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Accident).HasColumnName("accident");
            entity.Property(e => e.AccountAddress)
                .HasMaxLength(255)
                .HasColumnName("account_address");
            entity.Property(e => e.AccountContact)
                .HasMaxLength(15)
                .HasColumnName("account_contact");
            entity.Property(e => e.AccountEmail)
                .HasMaxLength(100)
                .HasColumnName("account_email");
            entity.Property(e => e.Address1)
                .HasColumnType("text")
                .HasColumnName("address_1");
            entity.Property(e => e.Address2)
                .HasColumnType("text")
                .HasColumnName("address_2");
            entity.Property(e => e.ChangedDate)
                .HasColumnType("timestamp")
                .HasColumnName("changeddate");
            entity.Property(e => e.City).HasColumnName("city");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp")
                .HasColumnName("createddate");
            entity.Property(e => e.DeliveryInstruction)
                .HasColumnType("text")
                .HasColumnName("delivery_instruction");
            entity.Property(e => e.Dob)
                .HasColumnType("datetime")
                .HasColumnName("dob");
            entity.Property(e => e.DummyModified)
                .HasColumnType("timestamp")
                .HasColumnName("dummy_modified");
            entity.Property(e => e.EmailId)
                .HasMaxLength(100)
                .HasColumnName("email_id");
            entity.Property(e => e.EmergencyNumber)
                .HasColumnType("text")
                .HasColumnName("emergency_number");
            entity.Property(e => e.ExceptionUrl)
                .HasMaxLength(200)
                .HasColumnName("exception_url");
            entity.Property(e => e.ExitDate)
                .HasColumnType("timestamp")
                .HasColumnName("exit_date");
            entity.Property(e => e.ExitResaonId).HasColumnName("exit_resaon_id");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .HasColumnName("first_name");
            entity.Property(e => e.FullName)
                .HasMaxLength(200)
                .HasColumnName("fullname");
            entity.Property(e => e.Gender)
                .HasMaxLength(6)
                .HasColumnName("gender");
            entity.Property(e => e.HearingDetails)
                .HasColumnType("text")
                .HasColumnName("hearing_details");
            entity.Property(e => e.IdOld)
                .HasMaxLength(30)
                .HasColumnName("id_old");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.MealhistoryUrl)
                .HasMaxLength(200)
                .HasColumnName("mealhistory_url");
            entity.Property(e => e.MobilityDetails)
                .HasColumnType("text")
                .HasColumnName("mobility_details");
            entity.Property(e => e.NhiNo)
                .HasMaxLength(30)
                .HasColumnName("nhi_no");
            entity.Property(e => e.OracleId)
                .HasMaxLength(30)
                .HasColumnName("oracle_id");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(15)
                .HasColumnName("phone_number");
            entity.Property(e => e.ReferralDate)
                .HasColumnType("timestamp")
                .HasColumnName("referral_date");
            entity.Property(e => e.ReferralFutureDate)
                .HasColumnType("timestamp")
                .HasColumnName("referral_futuredate");
            entity.Property(e => e.SeqnoVis).HasColumnName("seqno_vis");
            entity.Property(e => e.SequenceNo).HasColumnName("sequence_no");
            entity.Property(e => e.SightDetails)
                .HasColumnType("text")
                .HasColumnName("sight_details");
            entity.Property(e => e.SubscriptionUrl)
                .HasMaxLength(200)
                .HasColumnName("subscription_url");
            entity.Property(e => e.Suburb)
                .HasMaxLength(50)
                .HasColumnName("suburb");
            entity.Property(e => e.SystemChangedBy).HasColumnName("system_changedby");
            entity.Property(e => e.SystemOwner).HasColumnName("system_owner");
            entity.Property(e => e.Title)
                .HasMaxLength(4)
                .HasColumnName("title");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Zipcode)
                .HasMaxLength(8)
                .HasColumnName("zipcode");
            entity.Property(e => e.ACCDate)
               .HasColumnType("timestamp")
               .HasColumnName("acc_date");
            entity.Property(e => e.ACCQuotenumber)
               .HasColumnType("text")
              .HasColumnName("acc_quote_number");
            entity.Property(e => e.ModifyDate)
              .HasColumnType("timestamp")
              .HasColumnName("ModifyDate");
            entity.Property(e => e.SapId)
               .HasMaxLength(50)
               .HasColumnName("SAP_ID");
            entity.Property(e => e.ACCToDate)
               .HasColumnType("timestamp")
               .HasColumnName("acc_todate");
            entity.Property(e => e.EmergencyContactName)
                .HasColumnType("text")
                .HasColumnName("emergency_name");
            entity.Property(e => e.EmergencyRelationship)
                .HasColumnType("text")
                .HasColumnName("emergency_relationship");

        });

        modelBuilder.Entity<MowClientCity>(entity =>
        {
            entity.HasKey(e => new { e.MowClientId, e.MowCityId }).HasName("PRIMARY");

            entity.ToTable("mow_client_city");

            entity.HasIndex(e => new { e.MowCityId, e.MowClientId }, "idx_mow_client_city_mow_city_mow_client");

            entity.HasIndex(e => e.MowClientId, "mow_clientid").IsUnique();

            entity.Property(e => e.MowClientId).HasColumnName("mow_clientid");
            entity.Property(e => e.MowCityId).HasColumnName("mow_cityid");
        });

        modelBuilder.Entity<MowClientDhb>(entity =>
        {
            entity.HasKey(e => new { e.MowClientId, e.MowDhbId }).HasName("PRIMARY");

            entity.ToTable("mow_client_dhb");

            entity.HasIndex(e => new { e.MowDhbId, e.MowClientId }, "idx_mow_client_dhb_mow_dhb_mow_client");

            entity.HasIndex(e => e.MowClientId, "mow_clientid").IsUnique();

            entity.Property(e => e.MowClientId).HasColumnName("mow_clientid");
            entity.Property(e => e.MowDhbId).HasColumnName("mow_dhbid");
        });

        modelBuilder.Entity<MowClientEthnicity>(entity =>
        {
            entity.HasKey(e => new { e.MowClientId, e.MowEthnicityId }).HasName("PRIMARY");

            entity.ToTable("mow_client_ethnicity_2");

            entity.HasIndex(e => new { e.MowEthnicityId, e.MowClientId }, "idx_mow_client_ethnicity_2_mow_ethnicity_mow_client");

            entity.HasIndex(e => e.MowClientId, "mow_clientid").IsUnique();

            entity.Property(e => e.MowClientId).HasColumnName("mow_clientid");
            entity.Property(e => e.MowEthnicityId).HasColumnName("mow_ethnicityid");
        });

        modelBuilder.Entity<MowClientKitchen>(entity =>
        {
            entity.HasKey(e => new { e.MowClientId, e.MowKitchenId }).HasName("PRIMARY");

            entity.ToTable("mow_client_kitchen");

            entity.HasIndex(e => new { e.MowKitchenId, e.MowClientId }, "idx_mow_client_kitchen_mow_kitchen_mow_client");

            entity.HasIndex(e => e.MowClientId, "mow_clientid").IsUnique();

            entity.Property(e => e.MowClientId).HasColumnName("mow_clientid");
            entity.Property(e => e.MowKitchenId).HasColumnName("mow_kitchenid");
        });

<<<<<<< HEAD
        modelBuilder.Entity<MowDhbReferralForm>(entity =>
        {
            entity.HasKey(e => new { e.MoWId }).HasName("PRIMARY");
            entity.ToTable("mow_dhb_referral_form");
            entity.Property(e => e.MoWId).HasColumnName("MoW_ID");   // IMPORTANT FOR AUTO_INCREMENT
            entity.Property(e => e.Title).HasColumnName("Title");
            entity.Property(e => e.FirstName).HasColumnName("First_Name");
            entity.Property(e => e.LastName).HasColumnName("Last_Name");
            entity.Property(e => e.AddressLine1).HasColumnName("Address_Line1");
            entity.Property(e => e.AddressLine2).HasColumnName("Address_Line2");
            entity.Property(e => e.Suburb).HasColumnName("Suburb");
            entity.Property(e => e.City).HasColumnName("City");
            entity.Property(e => e.Zipcode).HasColumnName("Zipcode");
            entity.Property(e => e.EmailId).HasColumnName("Email_ID");
            entity.Property(e => e.PhoneNumber).HasColumnName("Phone_Number");
            entity.Property(e => e.EmergencyContactNumber).HasColumnName("Emergency_Contact_Number");
            entity.Property(e => e.Dhb).HasColumnName("DHB");
            entity.Property(e => e.Kitchen).HasColumnName("Kitchen");
            entity.Property(e => e.DeliveryInstructions).HasColumnName("Delivery_Instructions");
            entity.Property(e => e.Gender).HasColumnName("Gender");
            entity.Property(e => e.DateOfBirth).HasColumnName("Date_of_Birth");
            entity.Property(e => e.Ethnicity).HasColumnName("Ethnicity");
            entity.Property(e => e.NhiNo).HasColumnName("NHI_No");
            entity.Property(e => e.ReferrerId).HasColumnName("Referrer_ID");
            entity.Property(e => e.ReferralDate).HasColumnName("Referral_Date");
            entity.Property(e => e.AccountEmail).HasColumnName("Account_Email");
            entity.Property(e => e.AccountContact).HasColumnName("Account_Contact");
            entity.Property(e => e.AccountAddress).HasColumnName("Account_Address");
            entity.Property(e => e.HearingDetails).HasColumnName("Hearing_Details");
            entity.Property(e => e.SightDetails).HasColumnName("Sight_Details");
            entity.Property(e => e.MobilityDetails).HasColumnName("Mobility_Details");
            entity.Property(e => e.AltName).HasColumnName("Alt_Name");
            entity.Property(e => e.AltEmail).HasColumnName("Alt_Email");
            entity.Property(e => e.AltContact).HasColumnName("Alt_Contact");
            entity.Property(e => e.AltAddress).HasColumnName("Alt_Address");
            entity.Property(e => e.AltReferralDate).HasColumnName("Alt_Referral_Date");
            entity.Property(e => e.AltRegion).HasColumnName("Alt_Region");
            entity.Property(e => e.AltKitchen).HasColumnName("Alt_Kitchen");
            entity.Property(e => e.AltRoute).HasColumnName("Alt_Route");
            entity.Property(e => e.AltAdviceAboutCost).HasColumnName("Alt_Advice_About_Cost");
            entity.Property(e => e.AltReferredByAco).HasColumnName("Alt_Referred_By_ACO");
            entity.Property(e => e.AltClaimNumber).HasColumnName("Alt_Claim_Number");
            entity.Property(e => e.AltPONumber).HasColumnName("Alt_PO_Number");
            entity.Property(e => e.AltStartDate).HasColumnName("Alt_Start_Date");
            entity.Property(e => e.AltEndDate).HasColumnName("Alt_End_Date");
            entity.Property(e => e.AltGender).HasColumnName("Alt_Gender");
            entity.Property(e => e.AltDateOfBirth).HasColumnName("Alt_Date_of_Birth");
            entity.Property(e => e.CreatedBy).HasColumnName("Created_By");
            entity.Property(e => e.CreatedDate).HasColumnName("Created_Date");
            entity.Property(e => e.ModifiedBy).HasColumnName("Modified_By");
            entity.Property(e => e.ModifiedDate).HasColumnName("Modified_Date");
            entity.Property(e => e.DaysRequired).HasColumnName("Days_Required");
            entity.Property(e => e.FoodAllergies).HasColumnName("Food_Allergies");
            entity.Property(e => e.HotMealTypeStandard).HasColumnName("Hot_Meal_Type_Standard");
            entity.Property(e => e.HotMealTypeVegetarian).HasColumnName("Hot_Meal_Type_Vegetarian");
            entity.Property(e => e.DessertType).HasColumnName("Dessert_Type");
            entity.Property(e => e.MealPreparation).HasColumnName("Meal_Preparation");
            entity.Property(e => e.ClientPreference).HasColumnName("Client_Preference");
            entity.Property(e => e.ReferredByAcc).HasColumnName("Referred_By_ACC");
            entity.Property(e => e.ReferralStats).HasColumnName("Referral_Status");
            entity.Property(e => e.DateOfFirstDelivery).HasColumnName("Date_Of_First_Delivery");
            entity.Property(e => e.DateOfLastDelivery).HasColumnName("Date_Of_Last_Delivery");
            entity.Property(e => e.BankOfAddress).HasColumnName("Bank_Of_Address");
            entity.Property(e => e.BankAccountNumber).HasColumnName("Bank_Account_Number");
            entity.Property(e => e.BranchOfBank).HasColumnName("Branch_Of_Bank");
            entity.Property(e => e.NameOfBank).HasColumnName("Name_Of_Bank");
            entity.Property(e => e.NameOfAccountHolder).HasColumnName("Name_Of_AccountHolder");
            entity.Property(e => e.Specify).HasColumnName("FoodAllergies_Specify");
            entity.Property(e => e.Status).HasColumnName("Status");
        });


=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
        modelBuilder.Entity<MowClientReferralSource>(entity =>
        {
            entity.HasKey(e => new { e.MowClientId, e.MowReferralSourceId }).HasName("PRIMARY");

            entity.ToTable("mow_client_referral_source");

            entity.HasIndex(e => new { e.MowReferralSourceId, e.MowClientId }, "idx_mow_client_referral_source_mow_referral_source_mow_client");

            entity.HasIndex(e => e.MowClientId, "mow_clientid").IsUnique();

            entity.Property(e => e.MowClientId).HasColumnName("mow_clientid");
            entity.Property(e => e.MowReferralSourceId).HasColumnName("mow_referral_sourceid");
        });

        modelBuilder.Entity<MowClientRoute>(entity =>
        {
            entity.HasKey(e => new { e.MowClientId, e.MowRoutesId }).HasName("PRIMARY");

            entity.ToTable("mow_client_routes");

            entity.HasIndex(e => new { e.MowRoutesId, e.MowClientId }, "idx_mow_client_routes_mow_routes_mow_client");

            entity.HasIndex(e => e.MowClientId, "mow_clientid").IsUnique();

            entity.Property(e => e.MowClientId).HasColumnName("mow_clientid");
            entity.Property(e => e.MowRoutesId).HasColumnName("mow_routesid");
        });

        modelBuilder.Entity<MowDhb>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("mow_dhb");

            entity.HasIndex(e => new { e.DhbId, e.Id }, "idx_mow_dhb_dhb_id_asc");

            entity.HasIndex(e => new { e.SystemChangedBy, e.Id }, "idx_mow_dhb_system_changedby");

            entity.HasIndex(e => new { e.SystemOwner, e.Id }, "idx_mow_dhb_system_owner");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address)
                .HasColumnType("text")
                .HasColumnName("address");
            entity.Property(e => e.AlternateCno)
                .HasMaxLength(15)
                .HasColumnName("alternate_cno");
            entity.Property(e => e.ChangedDate)
                .HasColumnType("timestamp")
                .HasColumnName("changeddate");
            entity.Property(e => e.City2).HasColumnName("city2");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp")
                .HasColumnName("createddate");
            entity.Property(e => e.DhbId).HasColumnName("dhb_id");
            entity.Property(e => e.DhbName)
                .HasMaxLength(50)
                .HasColumnName("dhb_name");
            entity.Property(e => e.EmailId)
                .HasMaxLength(100)
                .HasColumnName("email_id");
            entity.Property(e => e.PrimaryCno)
                .HasMaxLength(15)
                .HasColumnName("primary_cno");
            entity.Property(e => e.Status)
                .HasMaxLength(8)
                .HasColumnName("status");
            entity.Property(e => e.SystemChangedBy).HasColumnName("system_changedby");
            entity.Property(e => e.SystemOwner).HasColumnName("system_owner");
            entity.Property(e => e.ZipCode)
                .HasMaxLength(8)
                .HasColumnName("zipcode");
        });

        modelBuilder.Entity<MowDhbAccount>(entity =>
        {
            entity.HasKey(e => new { e.MowDhbId, e.AdministrationAccountId }).HasName("PRIMARY");

            entity.ToTable("mow_dhb_account");

            entity.HasIndex(e => new { e.AdministrationAccountId, e.MowDhbId }, "idx_mow_dhb_account_administration_account_mow_dhb");

            entity.Property(e => e.MowDhbId).HasColumnName("mow_dhbid");
            entity.Property(e => e.AdministrationAccountId).HasColumnName("administration_accountid");
        });

        modelBuilder.Entity<MowDhbCity>(entity =>
        {
            entity.HasKey(e => new { e.MowDhbId, e.MowCityId }).HasName("PRIMARY");

            entity.ToTable("mow_dhb_city");

            entity.HasIndex(e => new { e.MowCityId, e.MowDhbId }, "idx_mow_dhb_city_mow_city_mow_dhb");

            entity.HasIndex(e => e.MowDhbId, "mow_dhbid").IsUnique();

            entity.Property(e => e.MowDhbId).HasColumnName("mow_dhbid");
            entity.Property(e => e.MowCityId).HasColumnName("mow_cityid");
        });

        modelBuilder.Entity<MowDhbKitchen>(entity =>
        {
            entity.HasKey(e => new { e.MowDhbId, e.MowKitchenId }).HasName("PRIMARY");

            entity.ToTable("mow_dhb_kitchen");

            entity.HasIndex(e => new { e.MowKitchenId, e.MowDhbId }, "idx_mow_dhb_kitchen_mow_kitchen_mow_dhb");

            entity.Property(e => e.MowDhbId).HasColumnName("mow_dhbid");
            entity.Property(e => e.MowKitchenId).HasColumnName("mow_kitchenid");
        });

        modelBuilder.Entity<MowDriverAssociation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("mow_driver_association");

            entity.HasIndex(e => new { e.DaId, e.Id }, "idx_mow_driver_association_da_id_asc");

            entity.HasIndex(e => new { e.SystemChangedBy, e.Id }, "idx_mow_driver_association_system_changedby");

            entity.HasIndex(e => new { e.SystemOwner, e.Id }, "idx_mow_driver_association_system_owner");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ChangedDate)
                .HasColumnType("timestamp")
                .HasColumnName("changeddate");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp")
                .HasColumnName("createddate");
            entity.Property(e => e.DaId).HasColumnName("da_id");
            entity.Property(e => e.DeliveryCost)
                .HasPrecision(28, 8)
                .HasColumnName("delivery_cost");
            entity.Property(e => e.Driver1ContactNo)
                .HasMaxLength(15)
                .HasColumnName("driver1_contactno");
            entity.Property(e => e.Driver1Email)
                .HasMaxLength(50)
                .HasColumnName("driver1_email");
            entity.Property(e => e.Driver1Name)
                .HasMaxLength(50)
                .HasColumnName("driver1_name");
            entity.Property(e => e.Driver2Cno)
                .HasMaxLength(15)
                .HasColumnName("driver2_cno");
            entity.Property(e => e.Driver2Email)
                .HasMaxLength(200)
                .HasColumnName("driver2_email");
            entity.Property(e => e.Driver2Name)
                .HasMaxLength(50)
                .HasColumnName("driver2_name");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.Status)
                .HasMaxLength(8)
                .HasColumnName("status");
            entity.Property(e => e.SystemChangedBy).HasColumnName("system_changedby");
            entity.Property(e => e.SystemOwner).HasColumnName("system_owner");
        });

        modelBuilder.Entity<MowEthnicity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("mow_ethnicity");

            entity.HasIndex(e => new { e.SystemChangedBy, e.Id }, "idx_mow_ethnicity_system_changedby");

            entity.HasIndex(e => new { e.SystemOwner, e.Id }, "idx_mow_ethnicity_system_owner");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ChangedDate)
                .HasColumnType("timestamp")
                .HasColumnName("changeddate");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp")
                .HasColumnName("createddate");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.SystemChangedBy).HasColumnName("system_changedby");
            entity.Property(e => e.SystemOwner).HasColumnName("system_owner");
        });

        modelBuilder.Entity<MowExitReason>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("mow_exit_reasons");

            entity.HasIndex(e => new { e.ExitReasonId, e.Id }, "idx_mow_exit_reasons_exitreason_id_asc");

            entity.HasIndex(e => new { e.SystemChangedBy, e.Id }, "idx_mow_exit_reasons_system_changedby");

            entity.HasIndex(e => new { e.SystemOwner, e.Id }, "idx_mow_exit_reasons_system_owner");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ChangedDate)
                .HasColumnType("timestamp")
                .HasColumnName("changeddate");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp")
                .HasColumnName("createddate");
            entity.Property(e => e.ExitReason)
                .HasMaxLength(50)
                .HasColumnName("exitreason");
            entity.Property(e => e.ExitReasonId).HasColumnName("exitreason_id");
            entity.Property(e => e.Status)
                .HasMaxLength(8)
                .HasColumnName("status");
            entity.Property(e => e.SystemChangedBy).HasColumnName("system_changedby");
            entity.Property(e => e.SystemOwner).HasColumnName("system_owner");
        });

        modelBuilder.Entity<MowKitchen>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("mow_kitchen");

            entity.HasIndex(e => new { e.SystemChangedBy, e.Id }, "idx_mow_kitchen_system_changedby");

            entity.HasIndex(e => new { e.SystemOwner, e.Id }, "idx_mow_kitchen_system_owner");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ChangedDate)
                .HasColumnType("timestamp")
                .HasColumnName("changeddate");
            entity.Property(e => e.City2).HasColumnName("city2");
            entity.Property(e => e.CostCenter)
                .HasMaxLength(50)
                .HasColumnName("cost_center");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp")
                .HasColumnName("createddate");
            entity.Property(e => e.CutoffTime)
                .HasColumnType("timestamp")
                .HasColumnName("cutoff_time");
            entity.Property(e => e.DriversNote)
                .HasColumnType("text")
                .HasColumnName("drivers_note");
            entity.Property(e => e.EmailId)
                .HasMaxLength(100)
                .HasColumnName("email_id");
            entity.Property(e => e.ForecastCutoffTime)
                .HasColumnType("timestamp")
                .HasColumnName("forecast_cutoff_time");
            entity.Property(e => e.KitAddress)
                .HasColumnType("text")
                .HasColumnName("kit_address");
            entity.Property(e => e.KitId).HasColumnName("kit_id");
            entity.Property(e => e.KitName)
                .HasMaxLength(50)
                .HasColumnName("kit_name");
            entity.Property(e => e.PrimaryCno)
                .HasMaxLength(15)
                .HasColumnName("primary_cno");
            entity.Property(e => e.Status)
                .HasMaxLength(8)
                .HasColumnName("status");
            entity.Property(e => e.SystemChangedBy).HasColumnName("system_changedby");
            entity.Property(e => e.SystemOwner).HasColumnName("system_owner");
            entity.Property(e => e.Zipcode)
                .HasMaxLength(8)
                .HasColumnName("zipcode");
        });

        modelBuilder.Entity<MowKitchenCity>(entity =>
        {
            entity.HasKey(e => new { e.MowKitchenId, e.MowCityId }).HasName("PRIMARY");

            entity.ToTable("mow_kitchen_city");

            entity.HasIndex(e => new { e.MowCityId, e.MowKitchenId }, "idx_mow_kitchen_city_mow_city_mow_kitchen");

            entity.HasIndex(e => e.MowKitchenId, "mow_kitchenid").IsUnique();

            entity.Property(e => e.MowKitchenId).HasColumnName("mow_kitchenid");
            entity.Property(e => e.MowCityId).HasColumnName("mow_cityid");
        });

        modelBuilder.Entity<MowMealPrice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("mow_meal_price");

            entity.HasIndex(e => new { e.MealCategory, e.Id }, "idx_mow_meal_price_meal_category_asc");

            entity.HasIndex(e => new { e.SystemChangedBy, e.Id }, "idx_mow_meal_price_system_changedby");

            entity.HasIndex(e => new { e.SystemOwner, e.Id }, "idx_mow_meal_price_system_owner");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ChangedDate)
                .HasColumnType("timestamp")
                .HasColumnName("changeddate");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp")
                .HasColumnName("createddate");
            entity.Property(e => e.MealCategory)
                .HasMaxLength(3)
                .HasColumnName("meal_category");
            entity.Property(e => e.RecipeAmount)
                .HasPrecision(28, 8)
                .HasColumnName("recipe_amount");
            entity.Property(e => e.SubsidyAmount)
                .HasPrecision(28, 8)
                .HasColumnName("subsidy_amount");
            entity.Property(e => e.SystemChangedBy).HasColumnName("system_changedby");
            entity.Property(e => e.SystemOwner).HasColumnName("system_owner");
            entity.Property(e => e.TotalAmount)
                .HasPrecision(28, 8)
                .HasColumnName("total_amount");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(200)
                .HasColumnName("updatedby");
            entity.Property(e => e.UpdatedOn)
                .HasColumnType("timestamp")
                .HasColumnName("updatedon");
        });

        modelBuilder.Entity<MowMealType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("mow_meal_type");

            entity.HasIndex(e => new { e.MealCategory, e.Id }, "idx_mow_meal_type_meal_category_asc");

            entity.HasIndex(e => new { e.MealId, e.Id }, "idx_mow_meal_type_meal_id_asc");

            entity.HasIndex(e => new { e.SystemChangedBy, e.Id }, "idx_mow_meal_type_system_changedby");

            entity.HasIndex(e => new { e.SystemOwner, e.Id }, "idx_mow_meal_type_system_owner");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ChangedDate)
                .HasColumnType("timestamp")
                .HasColumnName("changeddate");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp")
                .HasColumnName("createddate");
            entity.Property(e => e.IsSpl).HasColumnName("is_spl");
            entity.Property(e => e.MealCategory)
                .HasMaxLength(3)
                .HasColumnName("meal_category");
            entity.Property(e => e.MealId).HasColumnName("meal_id");
            entity.Property(e => e.MealName)
                .HasMaxLength(50)
                .HasColumnName("meal_name");
            entity.Property(e => e.ShortName)
                .HasMaxLength(5)
                .HasColumnName("short_name");
            entity.Property(e => e.Status)
                .HasMaxLength(8)
                .HasColumnName("status");
            entity.Property(e => e.SystemChangedBy).HasColumnName("system_changedby");
            entity.Property(e => e.SystemOwner).HasColumnName("system_owner");
        });

        modelBuilder.Entity<MowMealTypeSpecialInstruction>(entity =>
        {
            entity.HasKey(e => new { e.MowMealTypeId, e.MowSpecialInstructionsId }).HasName("PRIMARY");

            entity.ToTable("mow_meal_type_special_instructions");

            entity.HasIndex(e => new { e.MowSpecialInstructionsId, e.MowMealTypeId }, "idx_mow_meal_type_special_instructions");

            entity.Property(e => e.MowMealTypeId).HasColumnName("mow_meal_typeid");
            entity.Property(e => e.MowSpecialInstructionsId).HasColumnName("mow_special_instructionsid");
        });

        modelBuilder.Entity<MowReferralSource>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("mow_referral_source");

            entity.HasIndex(e => new { e.ReferrerId, e.Id }, "idx_mow_referral_source_referrer_id_asc");

            entity.HasIndex(e => new { e.SystemChangedBy, e.Id }, "idx_mow_referral_source_system_changedby");

            entity.HasIndex(e => new { e.SystemOwner, e.Id }, "idx_mow_referral_source_system_owner");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ChangedDate)
                .HasColumnType("timestamp")
                .HasColumnName("changeddate");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp")
                .HasColumnName("createddate");
            entity.Property(e => e.ReferrerId).HasColumnName("referrer_id");
            entity.Property(e => e.ReferrerName)
                .HasMaxLength(50)
                .HasColumnName("referrer_name");
            entity.Property(e => e.Status)
                .HasMaxLength(8)
                .HasColumnName("status");
            entity.Property(e => e.SystemChangedBy).HasColumnName("system_changedby");
            entity.Property(e => e.SystemOwner).HasColumnName("system_owner");
        });

        modelBuilder.Entity<MowRoute>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("mow_routes");

            entity.HasIndex(e => new { e.RouteId, e.Id }, "idx_mow_routes_route_id_asc");

            entity.HasIndex(e => new { e.SystemChangedBy, e.Id }, "idx_mow_routes_system_changedby");

            entity.HasIndex(e => new { e.SystemOwner, e.Id }, "idx_mow_routes_system_owner");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ChangedDate)
                .HasColumnType("timestamp")
                .HasColumnName("changeddate");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp")
                .HasColumnName("createddate");
            entity.Property(e => e.RouteId).HasColumnName("route_id");
            entity.Property(e => e.RouteName)
                .HasMaxLength(50)
                .HasColumnName("route_name");
            entity.Property(e => e.Status)
                .HasMaxLength(8)
                .HasColumnName("status");
            entity.Property(e => e.SystemChangedBy).HasColumnName("system_changedby");
            entity.Property(e => e.SystemOwner).HasColumnName("system_owner");
        });

        modelBuilder.Entity<MowRoutesDriverAssociation>(entity =>
        {
            entity.HasKey(e => new { e.MowRoutesId, e.MowDriverAssociationId }).HasName("PRIMARY");

            entity.ToTable("mow_routes_driver_association");

            entity.HasIndex(e => new { e.MowDriverAssociationId, e.MowRoutesId }, "idx_mow_routes_driver_association");

            entity.HasIndex(e => e.MowRoutesId, "mow_routesid").IsUnique();

            entity.Property(e => e.MowRoutesId).HasColumnName("mow_routesid");
            entity.Property(e => e.MowDriverAssociationId).HasColumnName("mow_driver_associationid");
        });

        modelBuilder.Entity<MowRoutesKitchen>(entity =>
        {
            entity.HasKey(e => new { e.MowRoutesId, e.MowKitchenId }).HasName("PRIMARY");

            entity.ToTable("mow_routes_kitchen");

            entity.HasIndex(e => new { e.MowKitchenId, e.MowRoutesId }, "idx_mow_routes_kitchen_mow_kitchen_mow_routes");

            entity.HasIndex(e => e.MowRoutesId, "mow_routesid").IsUnique();

            entity.Property(e => e.MowRoutesId).HasColumnName("mow_routesid");
            entity.Property(e => e.MowKitchenId).HasColumnName("mow_kitchenid");
        });

        modelBuilder.Entity<MowSpecialInstruction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("mow_special_instructions");

            entity.HasIndex(e => new { e.SplInstId, e.Id }, "idx_mow_special_instructions_spl_inst_id_asc");

            entity.HasIndex(e => new { e.SystemChangedby, e.Id }, "idx_mow_special_instructions_system_changedby");

            entity.HasIndex(e => new { e.SystemOwner, e.Id }, "idx_mow_special_instructions_system_owner");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ChangedDate)
                .HasColumnType("timestamp")
                .HasColumnName("changeddate");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp")
                .HasColumnName("createddate");
            entity.Property(e => e.SplInstId).HasColumnName("spl_inst_id");
            entity.Property(e => e.SplInstName)
                .HasMaxLength(50)
                .HasColumnName("spl_inst_name");
            entity.Property(e => e.Status)
                .HasMaxLength(8)
                .HasColumnName("status");
            entity.Property(e => e.SystemChangedby).HasColumnName("system_changedby");
            entity.Property(e => e.SystemOwner).HasColumnName("system_owner");
        });

        modelBuilder.Entity<SmartqException>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("smartq_exception");

            entity.HasIndex(e => new { e.StartDate, e.EndDate }, "smartq_exception_order_date_index");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.EndDate)
                .HasColumnType("timestamp")
                .HasColumnName("end_date");
            entity.Property(e => e.StartDate)
                .HasColumnType("timestamp")
                .HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .HasColumnName("status");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn)
                .HasColumnType("timestamp")
                .HasColumnName("updated_on");
        });

        modelBuilder.Entity<SmartqExceptionItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("smartq_exception_items");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.Details)
                .HasColumnType("text")
                .HasColumnName("details");
            entity.Property(e => e.ExceptionId).HasColumnName("exception_id");
            entity.Property(e => e.Friday).HasColumnName("friday");
            entity.Property(e => e.MealCategory)
                .HasMaxLength(5)
                .HasColumnName("meal_category");
            entity.Property(e => e.MealTypeId).HasColumnName("meal_type_id");
            entity.Property(e => e.Monday).HasColumnName("monday");
            entity.Property(e => e.Saturday).HasColumnName("saturday");
            entity.Property(e => e.SpecialInstructionIds)
                .HasMaxLength(100)
                .HasColumnName("special_instruction_ids");
            entity.Property(e => e.Sunday).HasColumnName("sunday");
            entity.Property(e => e.Thursday).HasColumnName("thursday");
            entity.Property(e => e.Tuesday).HasColumnName("tuesday");
            entity.Property(e => e.Wednesday).HasColumnName("wednesday");
        });

        modelBuilder.Entity<SmartqFeedback>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PRIMARY");

            entity.ToTable("smartq_feedbacks");

            entity.Property(e => e.OrderId)
                .HasMaxLength(50)
                .HasColumnName("order_id");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.CustomType)
                .HasMaxLength(50)
                .HasColumnName("custom_type");
            entity.Property(e => e.FeedbackDetails)
                .HasColumnType("text")
                .HasColumnName("feedback_details");
            entity.Property(e => e.FeedbackType)
                .HasMaxLength(5)
                .HasColumnName("feedback_type");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn)
                .HasColumnType("timestamp")
                .HasColumnName("updated_on");
        });

        modelBuilder.Entity<SmartqForecastOrder>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PRIMARY");

            entity.ToTable("smartq_forecast_orders");

            entity.Property(e => e.OrderId)
                .HasMaxLength(60)
                .HasColumnName("order_id");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.DeliveryPrice).HasColumnName("delivery_price");
            entity.Property(e => e.DhbId).HasColumnName("dhb_id");
            entity.Property(e => e.DriverAssocId).HasColumnName("driver_assoc_id");
            entity.Property(e => e.KitId).HasColumnName("kit_id");
            entity.Property(e => e.OrderDate)
                .HasMaxLength(20)
                .HasColumnName("order_date");
            entity.Property(e => e.RouteId).HasColumnName("route_id");
            entity.Property(e => e.TimeStamp)
                .HasColumnType("timestamp")
                .HasColumnName("timestamp");
            entity.Property(e => e.TotalItemCost).HasColumnName("total_item_cost");
        });

        modelBuilder.Entity<SmartqForecastOrderItem>(entity =>
        {
            entity.HasKey(e => e.OrderItemId).HasName("PRIMARY");

            entity.ToTable("smartq_forecast_order_items");

            entity.HasIndex(e => new { e.OrderDate, e.KitId }, "smartq_forecast_order_items_order_date_index");

            entity.Property(e => e.OrderItemId)
                .HasMaxLength(60)
                .HasColumnName("order_item_id");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.Details).HasColumnName("details");
            entity.Property(e => e.DhbId).HasColumnName("dhb_id");
            entity.Property(e => e.DriverAssocId).HasColumnName("driver_assoc_id");
            entity.Property(e => e.KitId).HasColumnName("kit_id");
            entity.Property(e => e.MealCategory)
                .HasMaxLength(5)
                .HasColumnName("meal_category");
            entity.Property(e => e.MealTypeId).HasColumnName("meal_type_id");
            entity.Property(e => e.OrderDate)
                .HasMaxLength(20)
                .HasColumnName("order_date");
            entity.Property(e => e.OrderId)
                .HasMaxLength(60)
                .HasColumnName("order_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.RecipeAmount).HasColumnName("recipe_amount");
            entity.Property(e => e.RouteId).HasColumnName("route_id");
            entity.Property(e => e.SpecialInstructionIds)
                .HasMaxLength(100)
                .HasColumnName("special_instruction_ids");
            entity.Property(e => e.SubsidyAmount).HasColumnName("subsidy_amount");
            entity.Property(e => e.TimeStamp)
                .HasColumnType("timestamp")
                .HasColumnName("timestamp");
        });

        modelBuilder.Entity<SmartqOrder>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PRIMARY");

            entity.ToTable("smartq_orders");

            entity.Property(e => e.OrderId)
                .HasMaxLength(60)
                .HasColumnName("order_id");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.DeliveryPrice).HasColumnName("delivery_price");
            entity.Property(e => e.DhbId).HasColumnName("dhb_id");
            entity.Property(e => e.DriverAssocId).HasColumnName("driver_assoc_id");
            entity.Property(e => e.KitId).HasColumnName("kit_id");
            entity.Property(e => e.OrderDate)
                .HasMaxLength(20)
                .HasColumnName("order_date");
            entity.Property(e => e.RouteId).HasColumnName("route_id");
            entity.Property(e => e.TimeStamp)
                .HasColumnType("timestamp")
                .HasColumnName("timestamp");
            entity.Property(e => e.TotalItemCost).HasColumnName("total_item_cost");
        });

        modelBuilder.Entity<SmartqOrderItem>(entity =>
        {
            entity.HasKey(e => e.OrderItemId).HasName("PRIMARY");

            entity.ToTable("smartq_order_items");

            entity.HasIndex(e => new { e.OrderDate, e.KitId }, "smartq_order_items_order_date_index");

            entity.Property(e => e.OrderItemId)
                .HasMaxLength(60)
                .HasColumnName("order_item_id");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.Details)
                .HasColumnType("text")
                .HasColumnName("details");
            entity.Property(e => e.DhbId).HasColumnName("dhb_id");
            entity.Property(e => e.DriverAssocId).HasColumnName("driver_assoc_id");
            entity.Property(e => e.KitId).HasColumnName("kit_id");
            entity.Property(e => e.MealCategory)
                .HasMaxLength(5)
                .HasColumnName("meal_category");
            entity.Property(e => e.MealTypeId).HasColumnName("meal_type_id");
            entity.Property(e => e.OrderDate)
                .HasMaxLength(20)
                .HasColumnName("order_date");
            entity.Property(e => e.OrderId)
                .HasMaxLength(60)
                .HasColumnName("order_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.RecipeAmount).HasColumnName("recipe_amount");
            entity.Property(e => e.RouteId).HasColumnName("route_id");
            entity.Property(e => e.SpecialInstructionIds)
                .HasMaxLength(100)
                .HasColumnName("special_instruction_ids");
            entity.Property(e => e.SubsidyAmount).HasColumnName("subsidy_amount");
            entity.Property(e => e.TimeStamp)
                .HasColumnType("timestamp")
                .HasColumnName("timestamp");
        });

        modelBuilder.Entity<Traylist_Order_Item_Custom_date>(entity =>
        {
            entity.HasKey(e => e.OrderItemId).HasName("PRIMARY");

            entity.ToTable("Traylist_Order_Item_Custom_date");

            entity.Property(e => e.OrderItemId)
                .HasMaxLength(60)
                .HasColumnName("order_item_id");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.Details)
                .HasColumnType("text")
                .HasColumnName("details");
            entity.Property(e => e.DhbId).HasColumnName("dhb_id");
            entity.Property(e => e.DriverAssocId).HasColumnName("driver_assoc_id");
            entity.Property(e => e.KitId).HasColumnName("kit_id");
            entity.Property(e => e.MealCategory)
                .HasMaxLength(5)
                .HasColumnName("meal_category");
            entity.Property(e => e.MealTypeId).HasColumnName("meal_type_id");
            entity.Property(e => e.OrderDate)
                .HasMaxLength(20)
                .HasColumnName("order_date");
            entity.Property(e => e.OrderId)
                .HasMaxLength(60)
                .HasColumnName("order_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.RecipeAmount).HasColumnName("recipe_amount");
            entity.Property(e => e.RouteId).HasColumnName("route_id");
            entity.Property(e => e.SpecialInstructionIds)
                .HasMaxLength(100)
                .HasColumnName("special_instruction_ids");
            entity.Property(e => e.SubsidyAmount).HasColumnName("subsidy_amount");
            entity.Property(e => e.TimeStamp)
                .HasColumnType("timestamp")
                .HasColumnName("timestamp");
        });

        modelBuilder.Entity<Traylist_Order_Item_Custom_date>(entity =>
        {
            entity.HasKey(e => e.OrderItemId).HasName("PRIMARY");

            entity.ToTable("Traylist_Order_Item_Custom_date");

            entity.Property(e => e.OrderItemId)
                .HasMaxLength(60)
                .HasColumnName("order_item_id");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.Details)
                .HasColumnType("text")
                .HasColumnName("details");
            entity.Property(e => e.DhbId).HasColumnName("dhb_id");
            entity.Property(e => e.DriverAssocId).HasColumnName("driver_assoc_id");
            entity.Property(e => e.KitId).HasColumnName("kit_id");
            entity.Property(e => e.MealCategory)
                .HasMaxLength(5)
                .HasColumnName("meal_category");
            entity.Property(e => e.MealTypeId).HasColumnName("meal_type_id");
            entity.Property(e => e.OrderDate)
                .HasMaxLength(20)
                .HasColumnName("order_date");
            entity.Property(e => e.OrderId)
                .HasMaxLength(60)
                .HasColumnName("order_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.RecipeAmount).HasColumnName("recipe_amount");
            entity.Property(e => e.RouteId).HasColumnName("route_id");
            entity.Property(e => e.SpecialInstructionIds)
                .HasMaxLength(100)
                .HasColumnName("special_instruction_ids");
            entity.Property(e => e.SubsidyAmount).HasColumnName("subsidy_amount");
            entity.Property(e => e.TimeStamp)
                .HasColumnType("timestamp")
                .HasColumnName("timestamp");
        });

        modelBuilder.Entity<SmartqSubscription>(entity =>
        {
            entity.HasKey(e => e.ClientId).HasName("PRIMARY");

            entity.ToTable("smartq_subscription");

            entity.HasIndex(e => e.StartDate, "smartq_subscription_order_date_index");

            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.EndDate)
                .HasColumnType("timestamp")
                .HasColumnName("end_date");
            entity.Property(e => e.StartDate)
                .HasColumnType("timestamp")
                .HasColumnName("start_date");
        });

        modelBuilder.Entity<SmartqSubscriptionItem>(entity =>
        {
            entity.HasKey(e => e.CustomId).HasName("PRIMARY");

            entity.ToTable("smartq_subscription_items");

            entity.Property(e => e.CustomId)
                .HasMaxLength(50)
                .HasColumnName("custom_id");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.Details)
                .HasColumnType("text")
                .HasColumnName("details");
            entity.Property(e => e.Friday).HasColumnName("friday");
            entity.Property(e => e.MealCategory)
                .HasMaxLength(5)
                .HasColumnName("meal_category");
            entity.Property(e => e.MealTypeId).HasColumnName("meal_type_id");
            entity.Property(e => e.Monday).HasColumnName("monday");
            entity.Property(e => e.Saturday).HasColumnName("saturday");
            entity.Property(e => e.SpecialInstructionIds)
                .HasMaxLength(100)
                .HasColumnName("special_instruction_ids");
            entity.Property(e => e.Sunday).HasColumnName("sunday");
            entity.Property(e => e.Thursday).HasColumnName("thursday");
            entity.Property(e => e.Tuesday).HasColumnName("tuesday");
            entity.Property(e => e.Wednesday).HasColumnName("wednesday");
        });

        modelBuilder.Entity<SystemUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("system_user");

            entity.HasIndex(e => new { e.Name, e.Id }, "idx_system_user_name_asc");

            entity.HasIndex(e => new { e.SubMetaObjectName, e.Id }, "idx_system_user_submetaobjectname_asc");

            entity.HasIndex(e => new { e.SystemChangedBy, e.Id }, "idx_system_user_system_changedby");

            entity.HasIndex(e => new { e.SystemOwner, e.Id }, "idx_system_user_system_owner");

            entity.HasIndex(e => e.Name, "name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Active).HasColumnName("active");
            entity.Property(e => e.Blocked).HasColumnName("blocked");
            entity.Property(e => e.ChangedDate)
                .HasColumnType("timestamp")
                .HasColumnName("changeddate");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp")
                .HasColumnName("createddate");
            entity.Property(e => e.FailedLogins).HasColumnName("failedlogins");
            entity.Property(e => e.IsAnonymous).HasColumnName("isanonymous");
            entity.Property(e => e.LastLogin)
                .HasColumnType("timestamp")
                .HasColumnName("lastlogin");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasMaxLength(200)
                .HasColumnName("password");
            entity.Property(e => e.SubMetaObjectName).HasColumnName("submetaobjectname");
            entity.Property(e => e.SystemChangedBy).HasColumnName("system_changedby");
            entity.Property(e => e.SystemOwner).HasColumnName("system_owner");
            entity.Property(e => e.WebServiceUser).HasColumnName("webserviceuser");
<<<<<<< HEAD
            entity.Property(e => e.SSOEmail)
                .HasMaxLength(500)
                .HasColumnName("email_sso");
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
        });

        modelBuilder.Entity<SystemUserrole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("system_userrole");

            entity.HasIndex(e => new { e.Name, e.Id }, "idx_system_userrole_name_asc");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description)
                .HasMaxLength(1000)
                .HasColumnName("description");
            entity.Property(e => e.ModelGuid)
                .HasMaxLength(36)
                .HasColumnName("modelguid");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<SystemUserrole1>(entity =>
        {
            entity.HasKey(e => new { e.SystemUserId, e.SystemUserroleId }).HasName("PRIMARY");

            entity.ToTable("system_userroles");

            entity.HasIndex(e => new { e.SystemUserroleId, e.SystemUserId }, "idx_system_userroles_system_userrole_system_user");

            entity.Property(e => e.SystemUserId).HasColumnName("system_userid");
            entity.Property(e => e.SystemUserroleId).HasColumnName("system_userroleid");
        });
        modelBuilder.Entity<MowEmailTemplate>(entity =>
        {
            entity.ToTable("mow_email_template");

            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.Id)
                  .HasColumnName("id");

            entity.Property(e => e.TemplateName)
           .HasColumnName("templatename")
           .HasMaxLength(30);

            entity.Property(e => e.EmailTemplate)
                  .HasColumnName("emailtemplate")
                  .HasColumnType("longtext");
            //.HasCharSet("utf8mb4")

            entity.Property(e => e.IsActive)
                  .HasColumnName("isactive")
                  .HasColumnType("tinyint(1)")
                  .HasDefaultValue(true);

            entity.Property(e => e.IsDeleted)
                  .HasColumnName("isdeleted")
                  .HasColumnType("tinyint(1)")
                  .HasDefaultValue(false);

        });

        modelBuilder.Entity<Module>(entity =>
        {
            entity.ToTable("modules");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100).HasColumnName("name");
            entity.Property(e => e.Description).HasMaxLength(100).HasColumnName("description");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.ToTable("Permissions");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100).HasColumnName("name");
            entity.Property(e => e.Description).HasMaxLength(100).HasColumnName("description");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<ModulePermission>(entity =>
        {
            modelBuilder.Entity<ModulePermission>(entity =>
            {
                entity.ToTable("ModulePermissions");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("id");

                entity.Property(e => e.ModuleId)
                    .HasColumnName("module_id");

                entity.Property(e => e.PermissionId)
                    .HasColumnName("permission_id");

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasIndex(e => new { e.ModuleId, e.PermissionId })
                    .IsUnique();

                entity.HasOne(e => e.Module)
                    .WithMany()
                    .HasForeignKey(e => e.ModuleId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Permission)
                    .WithMany()
                    .HasForeignKey(e => e.PermissionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

        });

        modelBuilder.Entity<ModulePermissionRole>(entity =>
        {
            modelBuilder.Entity<ModulePermissionRole>(entity =>
            {
                entity.ToTable("ModulePermissionRoles");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("id");

                entity.Property(e => e.ModulePermissionId)
                    .HasColumnName("module_permission_id");

                entity.Property(e => e.RoleId)
                    .HasColumnName("role_id");

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasIndex(e => new { e.ModulePermissionId, e.RoleId })
                    .IsUnique();

                entity.HasOne(e => e.ModulePermission)
                    .WithMany()
                    .HasForeignKey(e => e.ModulePermissionId)
                    .HasConstraintName("FK_ModulePermissionRoles_ModulePermissions")
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Role)
                    .WithMany()
                    .HasForeignKey(e => e.RoleId)
                    .HasConstraintName("FK_ModulePermissionRoles_Roles")
                    .OnDelete(DeleteBehavior.Cascade);
            });

        });

        modelBuilder.Entity<DriverOrderDto>(entity =>
        {
            entity.HasNoKey().ToView(null);
            entity.Property(e => e.ClientId)
                      .HasColumnName("client_id");
            entity.Property(e => e.RouteId)
                        .HasColumnName("route_id");
            entity.Property(e => e.RouteName)
                        .HasColumnName("route_name");
            entity.Property(e => e.KitchenName)
                        .HasColumnName("kit_name");
            entity.Property(e => e.FullName)
                        .HasColumnName("fullname");
            entity.Property(e => e.Address)
                        .HasColumnName("Address");
            entity.Property(e => e.OrderDate)
                        .HasColumnName("order_date");
            entity.Property(e => e.DeliveryInstruction)
                        .HasColumnName("delivery_instruction");
            entity.Property(e => e.MealQty)
                        .HasColumnName("MealQty");
            entity.Property(e => e.Label)
                        .HasColumnName("label");
            entity.Property(e => e.DriverNote)
                       .HasColumnName("drivers_note");
        });

<<<<<<< HEAD
        modelBuilder.Entity<LabelListDto>(entity =>
        {
            entity.HasNoKey().ToView(null);
            entity.Property(e => e.RouteName)
                        .HasColumnName("route_name");
            entity.Property(e => e.FullName)
                        .HasColumnName("full_name");
            entity.Property(e => e.OrderDate)
                        .HasColumnName("order_date");
            entity.Property(e => e.Label)
                        .HasColumnName("label");
            entity.Property(e => e.MealName)
                        .HasColumnName("MealQty");
        });
=======
         modelBuilder.Entity<LabelListDto>(entity =>
         {
             entity.HasNoKey().ToView(null);
             entity.Property(e => e.RouteName)
                         .HasColumnName("route_name");
             entity.Property(e => e.FullName)
                         .HasColumnName("full_name");
             entity.Property(e => e.OrderDate)
                         .HasColumnName("order_date");
             entity.Property(e => e.Label)
                         .HasColumnName("label");
             entity.Property(e => e.MealName)
                         .HasColumnName("MealQty");
         });
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89


        modelBuilder.Entity<ExceptionReportDto>(entity =>
        {
            entity.HasNoKey().ToView(null);
            entity.Property(e => e.ClientId)
                        .HasColumnName("clientId");
            entity.Property(e => e.FirstName)
                        .HasColumnName("firstName");
            entity.Property(e => e.LastName)
                        .HasColumnName("lastName");
            entity.Property(e => e.RouteName)
                        .HasColumnName("routeName");
            entity.Property(e => e.ChangeType)
                        .HasColumnName("changeType");
            entity.Property(e => e.MealCategory)
                        .HasColumnName("mealCategory");
            entity.Property(e => e.MealName)
                        .HasColumnName("mealName");
            entity.Property(e => e.Spl_inst_name)
                        .HasColumnName("spl_inst_name");
            entity.Property(e => e.Details)
                        .HasColumnName("details");
            entity.Property(e => e.Quantity)
                        .HasColumnName("meal_value_for_day");
        });

        modelBuilder.Entity<OverlapResult>(entity =>
        {
            entity.HasNoKey();              // Because it's not an entity with a primary key
            entity.ToView(null);            // Tell EF this is not a real view
            entity.Property(e => e.isOverlapped)
                  .HasColumnName("overlap_exists"); // Must match column name returned by SP
        });

        modelBuilder.Entity<EmergencyRelationship>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");
            entity.ToTable("emergency_relationships");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.RelationshipName).HasColumnName("relationship_description");
        });

<<<<<<< HEAD
        modelBuilder.Entity<MowMealCredit>(entity =>
        {
            entity.HasKey(e => e.CreditId).HasName("PRIMARY");
            entity.ToTable("mow_meal_credit");
            entity.Property(e => e.CreditId).HasColumnName("Credit_ID");
            entity.Property(e => e.IsCreditFlag).HasColumnName("Is_Credit_Flag");
            entity.Property(e => e.Remarks).HasMaxLength(4000).HasColumnName("Remarks");
            entity.Property(e => e.MealCreditCount).HasColumnName("Meal_Credit_Count");
            entity.Property(e => e.ClientId).HasColumnName("Client_ID");
            entity.Property(e => e.CreditedDate).HasColumnName("Credited_Date");
            entity.Property(e => e.CreatedBy).HasColumnName("Created_By");
            entity.Property(e => e.CreatedDate).HasColumnType("timestamp").HasColumnName("Created_Date");
            entity.Property(e => e.ModifiedBy).HasColumnName("Modified_By");
            entity.Property(e => e.ModifiedDate).HasColumnType("timestamp").HasColumnName("Modified_Date");
            entity.Property(e => e.OrderId).HasMaxLength(60).HasColumnName("Order_Id");
        });
        modelBuilder.Entity<MowMealPriceNew>(entity =>
        {
            entity.HasKey(e => e.MyRowId).HasName("PRIMARY");

            entity.ToTable("mow_meal_price_new");

            entity.Property(e => e.MyRowId)
                .HasColumnName("my_row_id");

            entity.Property(e => e.MowMealPriceId)
                .HasColumnName("mow_mealpriceid");

            entity.Property(e => e.MowKitchenId)
                .HasColumnName("mow_kitchenId");

            entity.Property(e => e.District)
                .HasMaxLength(500)
                .HasColumnName("District");

            entity.Property(e => e.Kitchen)
                .HasMaxLength(500)
                .HasColumnName("Kitchen");

            entity.Property(e => e.CostCentre)
                .HasMaxLength(500)
                .HasColumnName("Cost_Centre");

            entity.Property(e => e.UnitSellingPrice)
                .HasColumnName("Unit_Selling_Price");

            entity.Property(e => e.CreateDate)
                .HasColumnType("datetime")
                .HasColumnName("Create_Date");

            entity.Property(e => e.CreatedBy)
                .HasColumnName("Created_By");

            entity.Property(e => e.ModifiedDate)
                .HasColumnType("datetime")
                .HasColumnName("Modified_Date");

            entity.Property(e => e.ModifiedBy)
                .HasColumnName("Modified_By");
        });

=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
