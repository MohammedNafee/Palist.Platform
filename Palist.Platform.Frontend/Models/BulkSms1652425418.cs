using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class BulkSms1652425418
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
    /// Message
    /// </summary>
    public string Message { get; set; } = null!;

    /// <summary>
    /// Module Prefix
    /// </summary>
    public int ModulePrefix { get; set; }

    /// <summary>
    /// Mobile Field
    /// </summary>
    public int MobileField { get; set; }
}
