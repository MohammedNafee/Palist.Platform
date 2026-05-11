using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Module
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
    /// Module Name
    /// </summary>
    public string? ModuleName { get; set; }

    /// <summary>
    /// Module Prefix
    /// </summary>
    public string? ModulePrefix { get; set; }

    /// <summary>
    /// Order By
    /// </summary>
    public int? OrderBy { get; set; }

    /// <summary>
    /// Version
    /// </summary>
    public string? Version { get; set; }

    /// <summary>
    /// Main Icon
    /// </summary>
    public string? MainIcon { get; set; }

    /// <summary>
    /// Legion Version
    /// </summary>
    public int? LegionVersion { get; set; }

    /// <summary>
    /// Legion Build
    /// </summary>
    public int? LegionBuild { get; set; }

    /// <summary>
    /// Is Edit Only
    /// </summary>
    public bool? IsEditOnly { get; set; }

    /// <summary>
    /// Is Complemantary
    /// </summary>
    public bool? IsComplemantary { get; set; }

    /// <summary>
    /// Models
    /// </summary>
    public string? Models { get; set; }

    /// <summary>
    /// ML
    /// </summary>
    public bool? Ml { get; set; }

    /// <summary>
    /// Core
    /// </summary>
    public bool? Core { get; set; }

    /// <summary>
    /// Cluster
    /// </summary>
    public bool? Cluster { get; set; }

    /// <summary>
    /// External Access
    /// </summary>
    public bool? ExternalAccess { get; set; }

    /// <summary>
    /// Commerce
    /// </summary>
    public bool? Commerce { get; set; }
}
