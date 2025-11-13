using Messaging.Core.Model.TBL_Message;
using GetWay.Share.Model.Enums;

namespace Messaging.Core.Model
{
    public class CreateTBL_GroupUserVM
    {

        public long GroupId { get; set; }
        public long UserId { get; set; }

        //public int UserOrgId { get; set; }


        /// <summary>
        /// Owner-1
        /// Admin-2 
        /// </summary>
       // public AccessLevels Role { get; set; }

    }
    public class AddUsersToGroupVM
    {

        public long Groupid { get; set; }

        public List<long> UserId { get; set; }
    }
    public class UpdateTBL_GroupUserVM
    {
        public long Groupid { get; set; }
        public long UserId { get; set; }
        //public int User_org_id { get; set; }
        /// <summary>
        /// Owner-1
        /// Admin-2 
        /// User-3 
        /// </summary>
        public AccessLevels Role { get; set; }

    }
    public class RemoveUserFromGroupVM
    {
        public long Groupid { get; set; }
        public long UserId { get; set; }
        //public int User_org_id { get; set; }
        /// <summary>
        /// Owner-1
        /// Admin-2 
        /// </summary>
        public AccessLevels Role { get; set; }

    }
  
   
    public class GroupMembersDTO
    {
        public long UserId { get; set; }

       // public AccessLevels Role { get; set; }
        //public string RoleTitle { get; set; }


    }
    public class CurrentUserMemberdGroupsDto
    {
        public long GroupId { get; set; }
        public string GroupName { get; set; }
        public byte Type { get; set; }
        public int UnSeenCount { get; set; }
        public long ChannelMembersCount { get; set; }
        public LastMessageDTO LastMessage{ get; set; }
    }
    
    public class GetUseridsOfGroup
    {
        public int UserId { get; set; }
    }

}
