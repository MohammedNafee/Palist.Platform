using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Control1566842582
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
    /// Code
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// Photo
    /// </summary>
    public string? Photo { get; set; }

    /// <summary>
    /// File
    /// </summary>
    public string? File { get; set; }

    /// <summary>
    /// Color
    /// </summary>
    public string? Color { get; set; }

    /// <summary>
    /// Active
    /// </summary>
    public bool? Active { get; set; }

    /// <summary>
    /// Text
    /// </summary>
    public string? Text { get; set; }

    /// <summary>
    /// Formatted Text
    /// </summary>
    public string? FormattedText { get; set; }
}
