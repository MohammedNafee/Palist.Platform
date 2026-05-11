using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class QuickAccess1563567918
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
    public string? ModulePrefix { get; set; }

    /// <summary>
    /// Action of Module
    /// </summary>
    public string? ActionOfModule { get; set; }

    /// <summary>
    /// Title of link
    /// </summary>
    public string? TitleOfLink { get; set; }

    /// <summary>
    /// Custom Link
    /// </summary>
    public string? CustomLink { get; set; }

    /// <summary>
    /// Icon
    /// </summary>
    public string? Icon { get; set; }
}
