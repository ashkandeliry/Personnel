using GetWay.Share.Model.Enums;
using HRBoxLibrary.Helper.Utilities;
using Massaging.Core.Model;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace Messaging.Core.Model.TBL_Message
{
    public class CreateTBL_MessageVM
    {
        [JsonProperty("Token")]
        public string? Token { get; set; }
        [JsonProperty("Text")]
        public string? Text { get; set; }

        [JsonProperty("File")]
        public IFormFile? File { get; set; }

        [JsonProperty("ParrentId")]
        public Guid? ParrentId { get; set; }

        [JsonProperty("From")]
        public string? From { get; set; }

        [JsonProperty("To")]
        public string? To { get; set; }

        /// <summary>
        /// User-1
        /// Group-2 
        /// Channel-3 
        /// </summary>
        [JsonProperty("env_type")]
        public EnvType env_type { get; set; }
    }

    public class Reply_MessageVM
    {
        public string? Token { get; set; }
        public string? Text { get; set; }

        public IFormFile? File { get; set; }

        public Guid MessageId { get; set; }

        public string? From { get; set; }

        public string? To { get; set; }

        /// <summary>
        /// User-1
        /// Group-2 
        /// Channel-3 
        /// </summary>
        public EnvType env_type { get; set; }
    }

    public class Forward_MessageVM
    {
        public string? Token { get; set; }
        public Guid MessageId { get; set; }

        public string? From { get; set; }

        public List<Forward_MessageToVM> To { get; set; }


    }

    public class Forward_MessageToVM
    {
        public string To { get; set; }
        /// <summary>
        /// User-1
        /// Group-2 
        /// Channel-3 
        /// </summary>
        public EnvType env_type { get; set; }
    }

    public class UpdateTBL_MessageVM
    {
        public Guid Id { get; set; }

        public string? Text { get; set; }

        public bool Pined { get; set; }

        public IFormFile? File { get; set; }

    }

    public class SeenListIds
    {
        public List<Guid> Ids { get; set; }

    }
    public class FindLastMessageVM
    {
        public EnvType envType { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public int PageIndex { get; set; }
        public int Pagesize { get; set; }
    }

    public class SearchMessageVM
    {
        public int? PageIndex { get; set; }
        public int? Pagesize { get; set; }
        public string Text { get; set; }

        public string? From { get; set; }

        public string? To { get; set; }

        /// <summary>
        /// User-1
        /// Group-2 
        /// Channel-3 
        /// </summary>
        public EnvType env_type { get; set; }
    }

    public class RemoveListIds
    {
        public List<Guid> Ids { get; set; }

    }

    public class CleareVM
    {
        public string? From { get; set; }

        public string? To { get; set; }

    }


    public class GetUserMessageVM
    {
        public string From { get; set; }
        public int? page_index { get; set; }
        public int? page_size { get; set; }
    }

    public class UnSeenMessagesVM
    {
        public string user_id { get; set; }
        public int? page_index { get; set; }
        public int? page_size { get; set; }
    }

    public class SeenMessagesVM
    {
        public string user_id { get; set; }
        public int? page_index { get; set; }
        public int? page_size { get; set; }
    }


    public class GetAllUserChatsVM
    {
        public string user_name { get; set; }
        public int UserOrgId { get; set; }
        public int? page_index { get; set; }
        public int? page_size { get; set; }
    }

    public class GetAllUserChatsDTO
    {
        public PagedResult<GetUserMessageDTO> UserSeenPrivateChats { get; set; }
        public PagedResult<GetUserMessageDTO> UserUnSeenPrivateChats { get; set; }
        public List<CurrentUserMemberdGroupsDto> Groups { get; set; }
    }

    public class GetUserChatMessageVM
    {
        public string From { get; set; }
        public string To { get; set; }
        public string? SearchTerm { get; set; }
        public int? page_index { get; set; }
        public int? page_size { get; set; }
    }

    public class GetChatMessagesVM
    {
        public string From { get; set; }
        public string To { get; set; }
        public EnvType EnvType { get; set; }

    }

    public class GetGroup_ChannelMessagesVM
    {
        public string Group_id { get; set; }
        public int user_id { get; set; }
        public int? page_index { get; set; }
        public int? page_size { get; set; }
    }

    public class GetUserMessageDTO
    {
        public string? Text { get; set; }
        public bool? Replied { get; set; }
        public bool? Forwared { get; set; }
        public string To { get; set; }
        public bool Pined { get; set; }
        public string Name { get; set; }
        public string From { get; set; }
        public EnvType EnvType { get; set; }
        public int Count { get; set; }
        public LastMessageDTO LastMessage { get; set; }
    }


    public class LastMessageDTO
    {
        public DateTime SendDate { get; set; }
        public string From { get; set; }
        public bool Seen { get; set; }
        public string Text { get; set; }
    }

    public class GetUserChatMessageDTO
    {
        public Guid Id { get; set; }
        public string? Text { get; set; }
        public AttachmentOutputDTO? File { get; set; }
        public bool Seen { get; set; }
        public bool Pined { get; set; }
        public bool Edited { get; set; }
        public bool? Forwared { get; set; }
        public bool? Replied { get; set; }
        public DateTime CreationDate { get; set; }
        public string MessageTime { get; set; }
        public string To { get; set; }
        public string From { get; set; }
        public Guid? ParrentId { get; set; }
        public string ParrentText { get; set; }
        public string FromFullName { get; set; }
        public EnvType EnvType { get; set; }


    }
    public class ListMessageVM
    {
        public string? From { get; set; }

    }
    public class SeenMessage
    {
        public Guid MessageId { get; set; }
    }
    public class DeleteMessage
    {
        public Guid MessageId { get; set; }
    }
    public class SearchMessageGlobalVM
    {
        public Guid MessageId { get; set; }
    }
}
