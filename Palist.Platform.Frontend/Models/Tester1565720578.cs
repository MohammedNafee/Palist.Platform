using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Tester1565720578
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
    /// Raw Post
    /// </summary>
    public string? RawPost { get; set; }

    /// <summary>
    /// Specific Data
    /// </summary>
    public string? SpecificData { get; set; }
}
