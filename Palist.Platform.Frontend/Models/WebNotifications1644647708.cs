using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class WebNotifications1644647708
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
    /// User
    /// </summary>
    public int? User { get; set; }

    /// <summary>
    /// User Module
    /// </summary>
    public int? UserModule { get; set; }

    /// <summary>
    /// Module ID
    /// </summary>
    public int? ModuleId { get; set; }

    /// <summary>
    /// Action ID
    /// </summary>
    public int? ActionId { get; set; }

    /// <summary>
    /// Related ID
    /// </summary>
    public int? RelatedId { get; set; }

    /// <summary>
    /// Custom Title
    /// </summary>
    public string CustomTitle { get; set; } = null!;

    /// <summary>
    /// Custom Link
    /// </summary>
    public string? CustomLink { get; set; }

    /// <summary>
    /// Seen
    /// </summary>
    public bool? Seen { get; set; }
}
