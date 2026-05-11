using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class HomeSlider8362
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
    /// Subtitle
    /// </summary>
    public string? Subtitle { get; set; }

    /// <summary>
    /// Photo
    /// </summary>
    public string? Photo { get; set; }

    /// <summary>
    /// Video
    /// </summary>
    public string? Video { get; set; }

    /// <summary>
    /// Link
    /// </summary>
    public string? Link { get; set; }

    /// <summary>
    /// Order Number
    /// </summary>
    public int? OrderNumber { get; set; }
}
