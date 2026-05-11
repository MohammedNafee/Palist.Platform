using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Notifier1644648674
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
    /// Module ID
    /// </summary>
    public int? ModuleId { get; set; }

    /// <summary>
    /// Module Action
    /// </summary>
    public int? ModuleAction { get; set; }

    /// <summary>
    /// Title
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Email Notification
    /// </summary>
    public bool? EmailNotification { get; set; }
}
