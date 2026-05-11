using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Photos8366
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
    /// Photo
    /// </summary>
    public string? Photo { get; set; }

    /// <summary>
    /// Album Category
    /// </summary>
    public int AlbumCategory { get; set; }
}
