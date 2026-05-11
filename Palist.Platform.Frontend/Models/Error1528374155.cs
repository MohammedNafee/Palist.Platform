using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Error1528374155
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
    /// Error Desc
    /// </summary>
    public string ErrorDesc { get; set; } = null!;

    /// <summary>
    /// Icon
    /// </summary>
    public string Icon { get; set; } = null!;

    /// <summary>
    /// Die
    /// </summary>
    public bool Die { get; set; }
}
