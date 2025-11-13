using HRBoxLibrary.Helper.Models;
using Massaging.Core.Model;
using Microsoft.AspNetCore.Http;
using GetWay.Share.Model.Enums;

namespace Messaging.Core.Model
{
    public class CreacteGroupVM
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public byte Type { get; set; }
        public bool Notification { get; set; }
        public IFormFile? File { get; set; }
        public List<long> Members { get; set; }
    }
    public class UpdateGroupVM
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public byte Type { get; set; }
        public bool Notification { get; set; }
        public IFormFile? File { get; set; }
    }
    public class GetGroupVM
    {
        public long Id { get; set; }

    }
    public class RemoveGroupVM
    {
        public long Id { get; set; }
    }
    
    public class UnseenGroupGroupVM
    {
        public long Id { get; set; }
        public bool Status { get; set; }
    }

    public class GroupDTO
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool Pined { get; set; }
        public EnvType Type { get; set; }
        public bool Notification { get; set; }
        public string FilePath { get; set; }
        public string LatestMessage { get; set; }
        public DateTime LatestMessageCreateDate { get; set; }
        public string File { get; set; }
        public bool UnseenStatus { get; set; }
        public long UnseenMessageCount { get; set; }
        public long GroupMemberCount { get; set; }
        public List<GroupAttachmentDTO> Attachments { get; set; }
        //public LastMessageDTO LastMessage { get; set; }
    }

    public class ListGroupVM
    {
        public int Creator { get; set; }
        public DateTime CreationDate { get; set; }

        public int OrganId { get; set; }

        public string Name { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public EnvType Type { get; set; }
        public int? page_size { get; set; }
        public int? page_index { get; set; }
    }
    public class ListGroupDTO
    {
        public long Creator { get; set; }
        public DateTime CreationDate { get; set; }

        public int OrganId { get; set; }

        public string Name { get; set; } = null!;
        public EnvType Type { get; set; }
        
    }
}
