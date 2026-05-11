using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Comment
{
    /// <summary>
    /// ID
    /// </summary>
    public int Id { get; set; }

    public DateTime? DateModified { get; set; }

    public int AdminAddId { get; set; }

    public DateTime? DateCreated { get; set; }

    public DateTime TimeStamp { get; set; }

    public bool Deleted { get; set; }

    public bool Restricted { get; set; }

    /// <summary>
    /// Module Prefix
    /// </summary>
    public int? ModulePrefix { get; set; }

    /// <summary>
    /// Related ID
    /// </summary>
    public int? RelatedId { get; set; }

    /// <summary>
    /// Commenter Module
    /// </summary>
    public int? CommenterModule { get; set; }

    /// <summary>
    /// Commenter ID
    /// </summary>
    public int? CommenterId { get; set; }

    /// <summary>
    /// Comment
    /// </summary>
    public string? Comment1 { get; set; }

    /// <summary>
    /// Remark
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// Files
    /// </summary>
    public string? Files { get; set; }
}
