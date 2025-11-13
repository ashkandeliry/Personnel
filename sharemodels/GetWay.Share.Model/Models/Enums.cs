using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.Enums
{
    public enum RequestType : byte
    {
        Unknown,
        Post,
        Get,
        Put,
        Delete
    }

    public enum Relations
    {
        [Display(Name = "همسر")]
        spouse = 1,

        [Display(Name = "افراد تحت تکفل")]
        Dependent = 2,

        [Display(Name = "آشنایان")]
        Relatives = 3,
    }
    public enum Education
    {
        [Display(Name = "سیکل")]
        MiddleSchoolDiploma = 1,
        [Display(Name = "دیپلم")]
        Diploma = 2,
        [Display(Name = "فوق دیپلم")]
        AdvancedDiploma = 3,
        [Display(Name = "لیسانس ")]
        Bachelor = 4,
        [Display(Name = "فوق لیسانس")]
        Master = 5,
        [Display(Name = "دکتری ")]
        Doctorate = 6,
        [Display(Name = "فوق دکتری")]
        PostDoctorate = 7,
        [Display(Name = " پروفسور")]
        Professor = 8,
    }
    public enum RelationType
    {
        [Display(Name = "همسر")]
        Spouse = 1,
        [Display(Name = "افراد تحت تکفل")]
        Dependents = 2,
        [Display(Name = "آشنایان")]
        Relatives = 3,
    }
    public enum Relationship
    {
        [Display(Name = "فرزند")]
        Child = 1,
        [Display(Name = "پدر")]
        Father = 2,
        [Display(Name = "مادر")]
        Mother = 3,
        [Display(Name = "خواهر")]
        Sister = 4,
        [Display(Name = "برادر")]
        Brother = 5,
    }


    public enum ImportDataMetaInfoStatus : byte
    {
        watting,
        Processing,
        Processed,
    }

    public enum FormTypes : int
    {
        Unknown = 0,
        Azmoon = 1,
        Daekhst = 2,
        Farayandi = 3,
        ZamanDar = 4,
        Online = 5,
        JamePaziri = 6,
        TasfiyeHesab = 7,
        Madarek = 8
    }

    public enum Operands : byte
    {
        Unknown = 0,
        Equal = 1,
        BiggerThan = 2,
        LessThan = 3,
    }
    public enum AnswerInstanseGetType
    {
        FormId = 1,
        FormWithToken = 2
    }

    public enum QuestionGetTypeVal
    {
        Id = 1,
        ParrentId = 2
    }

    public enum RecordStatus : byte
    {
        On = 1,
        Pedding = 2
    }
    public enum ProjectManagmentForceLevel : byte
    {
        Lvl1 = 1,
        Lvl2 = 2,
        Lvl3 = 3,
        Lvl4 = 4
    }

    public enum ProjectManagmentStatus : byte
    {
        BackLog = 1,
        OverDue = 2,
        Done = 3,
        UnderReview = 4
    }

    public enum ProjectManagmentRole : byte
    {
        PO = 1,
        Manager = 2,
        Developer = 3
    }
    public enum ProjectManagmentRelatedTasksStatus : byte
    {
        Unknown = 1,
        Related = 2,
        Dupicate = 3
    }
    public enum PersonnelBySectionSplitor
    {
        Organization = 1,
        Job = 2,
        Position = 3,
        Department = 4
    }

    public enum TimerProcessFor
    {
        PaySlip = 1,
        ThanWat = 2,
        ChildRight = 3
    }
    public enum GroupiCreateRulingBy
    {
        Department,
        Organization
    }

    public enum RulingFilterType
    {
        ByUser,
        ByGroup
    }

    public enum EnvType : byte
    {
        user = 1,
        Group = 2,
        Channel = 3
    }
    public enum AccessLevels : byte
    {
        Owner = 1,
        Admin = 2,
        User = 3,
    }
    public enum PaySlipStatus : byte
    {
        Processed = 1,
        Watting = 3,
    }
    public enum ActionType
    {
        Insert = 1,
        Update = 2,
        Delete = 3
    }
    public enum FileTypes
    {
        Unknown = 0,
        Doc = 1,
        Image = 2,
        Music = 3,
        Video = 4,
        Link = 5,
    }
    public enum RecordKeyType
    {
        GuidType = 1,
        IntType = 2,
        LongType = 3
    }

    public enum EntityRecordType
    {
        IntType = 1,
        LongType = 2,
        DecimalType = 3,
        NvarcharType = 4,
        DateType = 5,
        GuidType = 6,
        FloatType = 7,
        BoolType = 8,
        ByteType = 9,
    }
    public enum AssetTypeEnum : byte
    {
        Unknown = 0,
        Messaging = 1,
        Salary = 2,
        FormGenerator = 3,
        DigitalSign = 4,
        PersonelManagment = 5,
        ProjectManagment = 6,
    }
    public enum ShareAssetType
    {
        User = 4,
        Comment = 8,
        UserDetail = 10,
        Organization = 1001,
        Weblog = 1002,
        Message = 1003,
        ContentItem = 1004,
        OrgPlace = 1005,
        PersonalityTest = 2009,
        Package = 1006,
        Position = 1007,
        WorkFlow = 1011,
        Form = 1012,
        AnswerInstanse = 1013,
        WorkFlowLog = 1017,
        ActionLog = 1018,
        WorkFlowRefer = 1019,
        WorkFlowState = 1020,
        UserOrganization = 1021,
        SmsPackage = 1022,
        PersonnalData = 1023,
        WfSignature = 1024,
        Contract = 1026
    }
    public enum FileType : byte
    {
        Unknown = 0,
        Image = 1,
        Video = 2,
        Other = 3
    }

    public enum DataType : byte
    {
        String,
        Int,
        Long,
        Double,
        Decimal,
        Bool,
        DateTime
    }


    public enum UserRelationType : byte
    {
        Unknown,
        Father,
        Mother,
        child,
        Sister,
        Brother,
        Husband,
        Spouse,
    }
    public enum OrganizationState { Reject = -1, None = 0, Confirmed = 1 };
    public enum CRUDType : byte
    {
        Insert = 1,
        Update = 2,
        Delete = 3,
    }
    public enum UserOrganizationState : byte
    {
        Employee = 1/*کارمند*/,
        UserEmployee = 2/*کارمند کاربر*/,
        //Creator = 3/*مدیر سازمان*/,
        Terminated = 4 /*خاتمه همکاری*/
    };
    public enum PositionType : int
    {
        Normal,
        Department,
        Assistant,
        IndirectRelationship
    }
    public enum NotificationTypeKey
    {
        SendNotificationToUpdate = 1,
        SendNewOrganizationRegister = 2,
        SendUserInfo = 3,
        SendUserInviateDirectRequest = 4,
        SendUserInstructionForm = 5,
        SendUpdateOrgUserState = 6,
        SendHiringUpdateOrgUserState = 7,
        SendDepartmentColleagueUsers = 8,
        SendWellcomeToCompany = 9,
        SendRequestUserTest = 10,
        SendTestResultToHiringPanel = 11,
        SendRessetCodeUserInfo = 12,
        SendEmportKarjoByResumePdfOrExcel = 13,
        SendAdminMessengerNotification = 14,
        SendEmailAndNotificationToAdaptions = 15,
        OnlineMeetingInformForIntervieweeTimeIsSet = 16,
        OnlineMeetingInformForIntervieweeTimeNotSet = 17,
        PresenceMeetingInformTimeIsSet = 18,
        PresenceMeetingInformTimeNotSet = 19,
        OnlineMeetingInformForInterviewerTimeIsSet = 20,
        OnlineMeetingInformForInterviewerTimeNotSet = 21,
        PresenceMeetingInformForInterviewer = 22,
        PresenceMeetingInformForInterviewerTimeNotSet = 23,
        OnlineMeetingInformForOperatorTimeIsSet = 24,
        OnlineMeetingInformForOperatorTimeNotSet = 25,
        SendEmployeeAcsessOnCreateUser = 26,
        SendEmployeeAcsessOnCreateAccess = 27,
        SendEmployeeAcsessOnUpdateAccess = 28,
        SendNotificationForJobId = 29,
        EmailBodyUserSelfAttendance = 30,
        EmailBodyUserAttendance = 31,
        EmailBodyUserSelfAttendanceForget = 32,
        EmailBodyUserAttendanceForget = 33,
        EmailBodyUserSelfAttendanceIncomplete = 34,
        EmailBodyUserAttendanceIncomplete = 35,
        SendOtp = 36,
        SendUserName = 37,
        ChangeOrganizationState = 38,
        SendWorkFlowStateForCreatedUser = 39,
        SendWorkFlowStateChangeFromUser = 40,
        SendWorkFlowStateChangeToUser = 41,
        ImportKarjooExcel = 42,
        InvateImportKarjooExcel = 43,
        EmzameSendContarct = 44,
        EmzameGetCertificate = 45,
        FormId = 46,
        ChangeOnlineForm = 47,
        SendSmsForUserLogin = 48,
    }
    public enum NotificationKey
    {
        UserDisplayName = 1,
        DateNow = 2,
        OrganizationName = 3,
        UserName = 4,
        Userpassword = 5,
        Link = 6,
        PostName = 7,
        State = 8,
        KarjoDisplayName = 9,
        JobIdName = 10,
        StateName = 11,
        Test = 12,
        Date = 13,
        MeetingLink = 14,
        SkyRoomPasword = 15,
        SkyRoomUserName = 16,
        InterviewewName = 17,
        EndHour = 18,
        StartHour = 19,
        MeetingDate = 20,
        DisplayName = 21,
        Password = 22,
        Form = 23,
        To = 24,
        Message = 25,
        MeetingLocation = 26,
        IntervieweeName = 27,
        SkyRoomPassword = 28,
        ReciverUserDisplayName = 29,
        Time = 30,
        AttendanceType = 31,
        CurrentUserDisplayName = 32,
        OtpCode = 33,
        TypeName = 34,
        AssetName = 35,
        RequestNumber = 36,
        AssetTypeName = 37,
        FormId = 38,
        IpAddress = 39,
    }
    public enum NodeType
    {
        Normal = 0, 
        Department = 1, 
        Assistant = 2, 
        IndirectRelationship = 3
    }

}


