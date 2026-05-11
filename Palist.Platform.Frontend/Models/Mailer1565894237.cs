using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Mailer1565894237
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
    /// Email Title
    /// </summary>
    public string? EmailTitle { get; set; }

    /// <summary>
    /// Module ID
    /// </summary>
    public int? ModuleId { get; set; }

    /// <summary>
    /// Module Action
    /// </summary>
    public int? ModuleAction { get; set; }

    /// <summary>
    /// From Email
    /// </summary>
    public string? FromEmail { get; set; }

    /// <summary>
    /// Include Site Name
    /// </summary>
    public bool? IncludeSiteName { get; set; }

    /// <summary>
    /// To Email
    /// </summary>
    public string ToEmail { get; set; } = null!;

    /// <summary>
    /// CC Email
    /// </summary>
    public string? CcEmail { get; set; }

    /// <summary>
    /// BCC Email
    /// </summary>
    public string? BccEmail { get; set; }

    /// <summary>
    /// Reply Email
    /// </summary>
    public string? ReplyEmail { get; set; }

    /// <summary>
    /// Content
    /// </summary>
    public string? Content { get; set; }

    /// <summary>
    /// Extra CSS
    /// </summary>
    public string? ExtraCss { get; set; }
}
