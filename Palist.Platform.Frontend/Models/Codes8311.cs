using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Codes8311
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
    /// Dimension
    /// </summary>
    public int? Dimension { get; set; }

    /// <summary>
    /// Value
    /// </summary>
    public string? Value { get; set; }

    /// <summary>
    /// Color
    /// </summary>
    public string? Color { get; set; }

    /// <summary>
    /// Hash Origin
    /// </summary>
    public string? HashOrigin { get; set; }

    /// <summary>
    /// Hash
    /// </summary>
    public string? Hash { get; set; }

    /// <summary>
    /// Photo
    /// </summary>
    public string? Photo { get; set; }
}
