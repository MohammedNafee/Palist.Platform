using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Fonts1582219344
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
    /// CSS Name
    /// </summary>
    public string CssName { get; set; } = null!;

    /// <summary>
    /// File
    /// </summary>
    public string File { get; set; } = null!;
}
