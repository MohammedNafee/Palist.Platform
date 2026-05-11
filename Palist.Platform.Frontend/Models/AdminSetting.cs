using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class AdminSetting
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
    /// Admin
    /// </summary>
    public int? Admin { get; set; }

    /// <summary>
    /// Status Report
    /// </summary>
    public bool? StatusReport { get; set; }

    /// <summary>
    /// Storage
    /// </summary>
    public bool? Storage { get; set; }

    /// <summary>
    /// Datetime
    /// </summary>
    public bool? Datetime { get; set; }

    /// <summary>
    /// Todo
    /// </summary>
    public bool? Todo { get; set; }

    /// <summary>
    /// App Links
    /// </summary>
    public bool? AppLinks { get; set; }

    /// <summary>
    /// Grid Dashboard
    /// </summary>
    public bool? GridDashboard { get; set; }

    /// <summary>
    /// Colors Palette
    /// </summary>
    public bool? ColorsPalette { get; set; }

    /// <summary>
    /// Translations
    /// </summary>
    public bool? Translations { get; set; }

    /// <summary>
    /// Front Control Options
    /// </summary>
    public bool? FrontControlOptions { get; set; }

    /// <summary>
    /// Sitemap Info
    /// </summary>
    public bool? SitemapInfo { get; set; }
}
