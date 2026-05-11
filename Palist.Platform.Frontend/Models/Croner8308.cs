using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Croner8308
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
    /// Item ID
    /// </summary>
    public int? ItemId { get; set; }

    /// <summary>
    /// Remark
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// Emails
    /// </summary>
    public string? Emails { get; set; }
}
