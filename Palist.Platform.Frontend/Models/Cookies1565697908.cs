using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Cookies1565697908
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
    /// User ID
    /// </summary>
    public int? UserId { get; set; }

    /// <summary>
    /// Module ID
    /// </summary>
    public int? ModuleId { get; set; }

    /// <summary>
    /// Token
    /// </summary>
    public string? Token { get; set; }

    /// <summary>
    /// Browser
    /// </summary>
    public string? Browser { get; set; }

    /// <summary>
    /// Browser Name
    /// </summary>
    public string? BrowserName { get; set; }
}
