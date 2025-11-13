using GetWay.Share.Model.Enums;

namespace Messaging.Core.Model
{
    public class SendMessageVM
    {
        public Guid Id { get; set; }
        public string Text { get; set; }
        public Guid FromEnvId { get; set; }
        public Guid ToEnvId { get; set; }
        public Guid? RepliedMessageId { get; set; } = null;
        public bool Removed { get; set; }
        public long SeenCount { get; set; }
        public bool Edited { get; set; }
        public Guid? AttachmentId { get; set; } = null;
        public EnvType ReciverType { get; set; }
    }

    public class EditMessageVM
    {
        public Guid Id { get; set; }
        public string Text { get; set; }
        public bool Edited { get; set; }
        public Guid? AttachmentId { get; set; } = null;
    }

    public class UpdateSeenCount
    {
        public Guid Id { get; set; }
        public long Count { get; set; }
    }

    public class ReplyMessageVM
    {
        public string Text { get; set; }
        public Guid RepliedMessageId { get; set; }
        public EnvType EnvType { get; set; }
    }

    public class FrowardMessageVM
    {
        public Guid ToEnvId { get; set; }
        public Guid FrowaredMessageId { get; set; }
        public EnvType EnvType { get; set; }
    }
    /// <summary>
    /// ذخیره در خصوصی و یا پیش نویس های کانال یا گروه
    /// </summary>
    public class SaveMessageVM
    {
        public Guid MessageId { get; set; }
        public Guid EnvId { get; set; }
        public EnvType EnvType { get; set; }
    }

}
