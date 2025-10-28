using System;
using System.Collections.Generic;

namespace Holoul.Models;

public partial class FeedBack
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Subject { get; set; } = null!;

    public string Message { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public bool IsReplied { get; set; }

    public DateTime? RepliedAt { get; set; }

    public string? ReplyMessage { get; set; }
}
