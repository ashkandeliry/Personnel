using System;
using System.Collections.Generic;

namespace Massaging.Core.Model;

public class TBLAttachmentUpdateInputVM
{
    public Guid Id { get; set; }

    public string FileName { get; set; } = null!;

    public long FileSize { get; set; }

    public string FileExtention { get; set; } = null!;

    public byte[] FileData { get; set; } = null!;
}
