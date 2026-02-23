using System.ComponentModel;

namespace MealsOnWheels.Shared.Enums
{
    public static class Enum
    {
        public static string GetDescription<T>(this T enumValue)
        {
            var fieldInfo = enumValue?.GetType()?.GetField(enumValue.ToString() ?? "");

            if (fieldInfo != null)
            {
                var descriptionAttributes = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);

                if (descriptionAttributes != null && descriptionAttributes.Length > 0)
                {
                    return descriptionAttributes[0].Description;
                }
            }

            return string.Empty;
        }

        public enum ResponseMessagesList
        {
            [Description("Data successfully retrieved")]
            DataSuccessfullyRetrieved,
            [Description("No record found")]
            NoRecordFound,
            [Description("Data saved successfully")]
            SavedSuccessfully,
            [Description("Data not saved")]
            NotSaved,
            [Description("Data updated successfully")]
            UpdatedSuccessfully,
            [Description("Not updated")]
            NotUpdated,
            [Description("Already exists")]
            AlreadyExists,
            [Description("Record deleted successfully")]
            DeleteSuccessfully,
            [Description("Record not deleted")]
            NotDeleted,
            [Description("Invalid field")]
            InvalidField,
            [Description("Failure")]
            Failure,
            [Description("Login successful")]
            LoginSuccess,
            [Description("Login failed")]
            LoginFailed,
            [Description("The Details provided are incorrect. Please try again..")]
            InvalidCrendentials,
            [Description("A password reset link has been successfully sent to your email id.")]
            PasswordResetLink,
            [Description("Password reset failed for your email.")]
            PasswordResetFailed,
            [Description("Old password. Please enter a new one.")]
            OldSamePasswordFound,
            [Description("You cannot change your password within 1 day of the last change. Please try again later.")]
            PasswordMinimumAgeRequired,
            [Description("Please ensure your password meets the required policy criteria.")]
            PasswordPolicyFailed,
            [Description("External user has been successfully added to the application! A confMealsOnWheelsation email has been sent to the user.")]
            NewUserCreatedMailSent,
            [Description("Your password has been successfully reset.")]
            PasswordResetSuccess,
            [Description("Password expiried. A password reset link has been successfully sent to your email id.")]
            PasswordExpired,
            [Description("Account locked. Please wait for {0} minutes.")]
            AccountLocked,
            [Description("Otp sent successfully.")]
            OtpSuccess,
            [Description("Otp failed. Please try again later.")]
            OtpFailed,
            [Description("Email sent successfully.")]
            EmailSuccess,
            [Description("Email failed.")]
            EmailFailed,
            [Description("Role created successfully.")]
            RoleSuccess,
            [Description("Role creation failed.")]
            RoleFailed,
            [Description("Role edited successfully.")]
            RoleUpdate,
            [Description("Role edit failed.")]
            RoleUpdateFailed,
            [Description("Permission edited successfully.")]
            PermissionUpdate,
            [Description("User updated successfully.")]
            UserUpdate,
            [Description("User created successfully.")]
            UserSuccess,
            [Description("Role with same name already exists.")]
            RoleNameExist,
            [Description("User with same email already exists.")]
            UserEmailExist,
            [Description("Role cannot be inactive. User(s) assigned to this role.")]
            RoleStatusActiveUser,
            [Description("User password found.")]
            FirstPasswordCheckSuccess,
            [Description("User password not found.")]
            FirstPasswordCheckFailed,
            [Description("Escalation created successfully.")]
            EscalationSave,
            [Description("Reminder created successfully.")]
            ReminderSave,
            [Description("Escalation modified successfully.")]
            EscalationUpdate,
            [Description("Reminder modified successfully.")]
            ReminderUpdate,
            [Description("Escalation / Reminder inactive successfully.")]
            EscalationReminderStop,
            [Description("Process walkthrough submitted successfully.")]
            ProcessWalkthroughSubmitted,
            [Description("Process walkthrough updated successfully.")]
            ProcessWalkthroughUpdate,
            [Description("Process walkthrough completed successfully.")]
            ProcessWalkthroughCompleted,
            [Description("Process walkthrough skipped.")]
            ProcessWalkthroughSkipped,
            [Description("Control Evidence Requested Successfully.")]
            ControlEvidenceRequested,
            [Description("Control Evidence Submitted Successfully.")]
            ControlEvidenceSubmitted,
            [Description("Control Evidence Status Updated Successfully.")]
            ControlEvidenceAccepted,
            [Description("Control Evidence removed successfully.")]
            ControlEvidenceRemove,
            [Description("Control Evidence partially saved. Please refresh and try again.")]
            ControlEvidencePartialSave,
            [Description("Control Effectiveness saved successfully.")]
            ControlEffectivenessSave,
            [Description("Control Effectiveness updated successfully.")]
            ControlEffectivenessUpdate,
            [Description("Status updated successfully.")]
            StatusUpdateSuccess,
            [Description("Auditor assigned successfully.")]
            AuditorAssignSuccess,
            [Description("Failed to assign auditor.")]
            AuditorAssignFailed,
            [Description("Failed to assign auditee.")]
            AuditeeAssignFailed,
            [Description("Auditee assigned successfully.")]
            AuditeeAssignSuccess,
            [Description("Control Observation saved successfully.")]
            ControlObservationSave,
            [Description("Audit subcontrol saved successfully.")]
            AuditSubcontrolSave,
            [Description("Remark added successfully")]
            RemarkAdded,
            [Description("Remark added failed.")]
            RemarkFailed,
            [Description("Logged in window user not found on server.")]
            UserNotFoundOnServer,
            [Description("Atleast one active sub-control required.")]
            InActiveSubControl,
            [Description("Atleast one active Control required.")]
            InActiveControl,
            [Description("Domain created successfully.")]
            DomainSuccess,
            [Description("Domain updated successfully.")]
            DomainUpdate,
            [Description("Failed to convert to csv.")]
            ExcelFailed,
            [Description("Ethnicity already exists.")]
            EthnicityExist,
            [Description("District already exists.")]
            DhbExist,
            [Description("Special Instruction already exists.")]
            SpecialInstructionExist,
            [Description("Referral Source already exists.")]
            ReferralExist,
            [Description("City already exists.")]
            CityExist,
            [Description("Route already exists.")]
            RouteExist,
            [Description("Driver Association already exists.")]
            DriverAssociationExist,           
            [Description("Meal Type already exists.")]
            MealTypeExist,
            [Description("Meal Price already exists.")]
            MealPriceExist,
            [Description("Order Details added successfully.")]
            OrderDetailsAdded,
            [Description("Failed to add Order Details.")]
            OrderDetailsFailed,
            [Description("Forecast Order Details added successfully.")]
            ForecastOrderDetailsAdded,
            [Description("Failed to add Forecast Order Details.")]
            ForecastOrderDetailsFailed,
            [Description("Client already exist.")]
            ClientDataExist,
            [Description("Failed to create PDF")]
            FailedToCreatePdf,
            [Description("Maximum DhbId retrieved successfully.")]
            MaximumDhbIdRetrieved,
            [Description("An error occurred while retrieving the maximum DhbId.")]
            ErrorRetrievingMaximumDhbId,
            [Description("Special Instructions retrieved successfully.")]
            SpecialInstructionsRetrievedSuccessfully,
            [Description("Maximum Spl_Inst_Id retrieved successfully.")]
            MaximumSplInstIdRetrievedSuccessfully,
            [Description("An error occurred while retrieving the maximum Spl_Inst_Id.")]
            ErrorSpecialInsIdRetrive,
            [Description("Maximum ReferralId retrieved successfully.")]
            MaximumReferralIdSuccessfully,
            [Description("An error occurred while retrieving the maximum ReferralId.")]
            ErrorReferrerIdRetrive,
            [Description("An error occurred while retrieving exception data.")]
            ErrorRretrievingException,
            [Description("CSV generated successfully.")]
            CSVSuccessfully,
            [Description("Failed CSV failed.")]
            CSVAttachmentFailed,
            [Description("'To' Email address is required ")]
            EmailAddressRequired,
              [Description("Routes fetched successfully.")]
           RouteFound,
            [Description("PLEASE, DOUBLE CHECK ALL MEAL LABELS!")]
            DriverLabel,
            [Description("IMPORTANT NOTE FOR DRIVERS:\r\nLists DO NOT show Page Numbers – Check date / number of meals / delivery order when collecting meals – Follow Contact-less Procedures – Report any problems to MOW Phone 0800-720-000\r\n– ALWAYS LEAVE MEAL – DO NOT RETURN MEAL TO KITCHEN\r\n(for Volunteer Rosters, contact Compass Group Manager, Nelson Hospital)")]
            DriverNote,
            [Description("Kitchen failed to Fetch")]
            FaileddKitchen,

        }
        public enum MealType
        {
            [System.ComponentModel.Description("STD Standard Meal")]
            StandardMeal,

            [System.ComponentModel.Description("SM Special Meal")]
            SpecialMeal,

            [System.ComponentModel.Description("MN Mains")]
            Mains,

            [System.ComponentModel.Description("FMN Frozen Mains")]
            FrozenMains,

            [System.ComponentModel.Description("DS Desserts")]
            Desserts,

            [System.ComponentModel.Description("FDS Frozen Desserts")]
            FrozenDesserts,

            [System.ComponentModel.Description("SDS  Standard Dessert")]
            StandardDessert,

            [System.ComponentModel.Description("SD Special Dessert")]
            SpecialDessert,
            [System.ComponentModel.Description("FSD Frozen Special Dessert")]
            FrozenSpeciaDessert,


            [System.ComponentModel.Description("FMN")]
            FMN,

            [System.ComponentModel.Description("MN")]
            MN,

            [System.ComponentModel.Description("SM")]
            SM,

            [System.ComponentModel.Description("DS")]
            DS,

            [System.ComponentModel.Description("FDS")]
            FDS,

            [System.ComponentModel.Description("SDS")]
            SDS,
                 [System.ComponentModel.Description("STD")]
            STD,
            [System.ComponentModel.Description("SD")]
            SD,
            [System.ComponentModel.Description("FSD")]
            FSD,
            [System.ComponentModel.Description("FSM")]
            FSM,

        }





    public enum AuthorizationKey
        {
            [Description("Bearer ")]
            Bearer,
            [Description("sub")]
            Sub
        }

        public enum StatusType
        {
            [Description("Audit Created")]
            AuditCreated,
            [Description("Audit Initiated")]
            AuditInitiated,
            [Description("Audit Inprogress")]
            AuditInprogress,
            [Description("Audit Status")]
            AuditStatus,
            [Description("ControlEffectiveness")]
            ControlEffectiveness,
            [Description("ControlObservation")]
            ControlObservation,
            [Description("Active")]
            ActiveStatus
        }

        public enum AuditStatus
        {
            [Description("Created")]
            Created = 1,
            [Description("Initiated")]
            Initiated = 2,
            [Description("In Progress")]
            InProgress = 3,
            [Description("Completed")]
            Completed = 4,
            [Description("Effective")]
            Effective = 5,
            [Description("Partially Effective")]
            PartiallyEffective = 6,
            [Description("Non-Effective")]
            NonEffective = 7,
            [Description("Opportunity for Improvement")]
            OpportunityForImprovement = 8,
            [Description("Walkthrough Pending")]
            WalkthroughPending = 9,
            [Description("Walkthrough Inprogress")]
            WalkthroughInProgress = 10,
            [Description("Walkthrough Skipped")]
            WalkthroughSkipped = 11,
            [Description("Walkthrough Completed")]
            WalkthroughCompleted = 12,
            [Description("Open")]
            Open = 13,
            [Description("Closed")]
            Closed = 14,
            [Description("Evidence Requested")]
            EvidenceRequested = 15,
            [Description("Evidence Review Pending")]
            EvidenceReviewPending = 16,
            [Description("Evidence Submitted")]
            EvidenceSubmitted = 17,
            [Description("Evidence Accepted")]
            EvidencesAccepted = 18,
            [Description("Evidence Rejected")]
            EvidencesRejected = 19,
            [Description("Evidence Clarification Required")]
            EvidencesClarificationRequired = 20,
            [Description("Evidence Partially Approved")]
            EvidencesPartiallyApproved = 21,
            [Description("Accept")]
            Accept = 22,
            [Description("Reject")]
            Reject = 23,
            [Description("Clarification Required")]
            ClarificationRequired = 24
        }

        public enum PageInfo
        {
            DefaultPageNo = 1,
            DefaultPageSize = 10
        }

        public enum EmailTemplateType
        {
            [Description("AuditCreatedIntimationToAuditor")]
            AuditCreatedIntimationToAuditor,
            [Description("AuditCreatedIntimationToAuditee")]
            AuditCreatedIntimationToAuditee,
            [Description("Process Walkthrough Skipped")]
            ProcessWalkthroughSkipped,
            [Description("MOM Added")]
            MOMAdded,
            [Description("Process Walkthrough Completed")]
            ProcessWalkthroughCompleted,
            [Description("Evidence Requested")]
            EvidenceRequested,
            [Description("Evidence Submitted")]
            EvidenceSubmitted,
            [Description("Evidence Rejected")]
            EvidenceRejected,
            [Description("Evidence Accepted")]
            EvidenceAccepted,
            [Description("Control Effective")]
            ControlEffective,
            [Description("Control Ineffective")]
            ControlIneffective,
            [Description("Control Partially Effective")]
            ControlPartiallyEffective,
            [Description("Opportunity for Improvement")]
            OpportunityforImprovement,
            [Description("RTP Raised")]
            RTPRaised,
            [Description("RTP Submitted")]
            RTPSubmitted,
            [Description("Revised Closure Date")]
            RTPRevisedClosureDate,
            [Description("RTP Review Remarks")]
            RTPReviewRemarks,
            [Description("RTP Reviewed and Accepted")]
            RTPReviewedandAccepted
        }
        public enum MealCategoryName
        {
            [Description("MN")]
            MN,
            [Description("DS")]
            DS,
            [Description("FMN")]
            FMN,
            [Description("FDS")]
            FDS
        }

        public enum MealTypeShort
        {
            [Description("STD")]
            STD,
            [Description("SM")]
            SM,
            [Description("FMN")]
            FMN,
            [Description("SDS")]
            SDS,
            [Description("SD")]
            SD,
            [Description("FDS")]
            FDS
        }

        public enum MealName
        {
            [Description("Standard Meal")]
            StandardMeal,
            [Description("Special Meal")]
            SpecialMeal,
            [Description("Frozen Special Meal")]
            FrozenSpecialMeal,

            [Description("Standard Dessert")]
            StandardDessert,
            [Description("Special Dessert")]
            SpecialDessert,
            [Description("Frozen Special Dessert")]
            FrozenSpecialDessert,
            [Description("Frozen Standard Meal")]
            FrozenStandardMeal,
            [Description("Frozen Standard Dessert")]
            FrozenStandardDessert,
            [Description("CALL sp_GetOrderLabels(@kitId, @fromDate, @toDate)")]
            DriverSpCall,
            [Description("CALL sp_Tray_List(@kitId, @fromDate, @toDate)")]
            TrayLisySpCall,
            [Description("Call sp_GetLabelList(@kitId, @fromDate, @toDate)")]
            LabelSpCall,
            [Description("Call exception_client_list(@kitId, @date)")]
            ExceptionListCall,
            [Description("CALL Exception_Overlap_Check(@clientid, @fromDate, @toDate, @ex_id)")]
            ExceptionOverlapping
        }

        public enum ReminderType
        {

            [Description("Escalation")]
            Escalation,
            [Description("Reminder")]
            Reminder

        }
        public enum MailEvents
        {
            [Description("Escalation")]
            Escalation,
            [Description("Reminder")]
            Reminder
        }
        public enum Roles
        {
            [Description("MealsOnWheels Owner")]
            MealsOnWheelsOwner = 1,
            [Description("MealsOnWheels Team Member")]
            MealsOnWheelsTeamMember = 2,
            [Description("Audit Manager")]
            AuditManager = 3,
            [Description("Audit Team Member")]
            AuditTeamMember = 4,
            [Description("Auditee Manager")]
            AuditeeManager = 5,
            [Description("Auditee Team Member")]
            AuditeeTeamMember = 6
        }
        public enum CustomStatus
        {
            Active = 1,
            Inactive = 2,
            Requested = 3,
            Uploaded = 4
        }
        public enum NotificationTemplates
        {
            [Description(" uploaded evidence on sub-control ")]
            ControlUploadEvidence,
            [Description(" accepted your evidence on sub-control")]
            ControlEvidenceAccepted,
            [Description(" rejected your evidence on sub-control")]
            ControlEvidenceRejected,
            [Description(" added remark to evidence on sub-control")]
            ControlEvidenceAuditorAddRemarkToAuditee,
            [Description(" marked control as effective")]
            ControlMarkedEffective,
            [Description(" marked control as non-effective")]
            ControlMarkedInEffective,
            [Description(" marked control as partially effective")]
            ControlMarkedPartially,
            [Description(" marked control as opportunity for improvement")]
            ControlMarkedOpportunity,
            [Description(" added RTP for control")]
            RTPControlOrSubControl,
            [Description(" assigned you a new audit")]
            AuditSubject,
            [Description(" assigned you a ")]
            AuditControlIdSubject,
            [Description(" added process walkthrough details")]
            ProcessWalkThroughSubject,
            [Description(" added remarks for process walkthrough")]
            ProcessWalkThroughAuditeeRemarkSubject,
            [Description(" accepted the process walkthrough")]
            ProcessWalkThroughAuditeeAcceptedSubject,
            [Description(" skipped the process walkthrough")]
            ProcessWalkThroughAuditeeSkippedSubject,
            [Description(" updated closure remarks")]
            RTPAuditorAddRemark,
            [Description(" added remark for RTP")]
            RTPAuditorAddRemarkDetail,
            [Description(" updated revised closure date")]
            RTPActualClosureDateDetail,
            [Description("  updated revised closure date")]
            RTPActualRevisedDateDetail,
            [Description(" requested evidence")]
            EvidenceRequestedByAuditorDetail,
            [Description(" assigned a new audit")]
            AuditMealsOnWheelsOwnerSubject,
            [Description(" added remark to evidence on sub-control")]
            ControlEvidenceRemarkMessage,
            [Description(" added remark for control effective")]
            MessageControlMarkedEffective,
            [Description(" added remark for control non-effective")]
            MessageControlMarkedInEffective,
            [Description(" added remark for control partially effective")]
            MessageControlMarkedPartially,
            [Description(" added remark for control opportunity for improvement")]
            MessageControlMarkedOpportunity,
        }
        public enum EvidenceActionType
        {
            [Description("DocUploaded")]
            FileUploadedEvidence,
            [Description("EvidencesAccepted")]
            EvidenceAccepted,
            [Description("EvidencesRejected")]
            EvidenceRejected,
            [Description("AuditorSendRemarkToAuditee")]
            EvidenceAuditorSendRemarkToAuditee,
            [Description("RTPAuditeeMealsOnWheelsRemark")]
            RTPAuditeeMealsOnWheelsRemark,
            [Description("AssignControlSubControl")]
            RTPAssignControlSubControl,
            [Description("RTPAuditorAddRemark")]
            RTPAuditorAddRemark,
            [Description("RTPActualRevisedDate")]
            RTPActualRevisedDate,
            [Description("RTPActualClosureDate")]
            RTPActualClosureDate,
            [Description("EvidenceRequestedByAuditor")]
            EvidenceRequestedByAuditor,
            [Description("ControlEvidenceRemark")]
            ControlEvidenceRemark,
            [Description("SendToAuditor")]
            ProcessWalkThroughSendToAuditor
        }
        public enum DayOfWeekEnum
        {
            [Description("Monday")]
            Monday,
            [Description("Tuesday")]
            Tuesday,
            [Description("Wednesday")]
            Wednesday,
            [Description("Thursday")]
            Thursday,
            [Description("Friday")]
            Friday
        }
    }
}