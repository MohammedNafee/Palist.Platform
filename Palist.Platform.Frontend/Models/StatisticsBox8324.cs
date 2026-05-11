using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class StatisticsBox8324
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
    /// Title
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Css
    /// </summary>
    public string? Css { get; set; }

    /// <summary>
    /// IDs
    /// </summary>
    public string? Ids { get; set; }

    /// <summary>
    /// Order Number
    /// </summary>
    public int? OrderNumber { get; set; }

    /// <summary>
    /// Shortname
    /// </summary>
    public string? Shortname { get; set; }

    /// <summary>
    /// Dashboard
    /// </summary>
    public bool? Dashboard { get; set; }
}
