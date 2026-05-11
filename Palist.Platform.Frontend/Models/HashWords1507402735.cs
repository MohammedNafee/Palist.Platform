using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class HashWords1507402735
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
    /// Hash
    /// </summary>
    public string Hash { get; set; } = null!;

    /// <summary>
    /// PHP Variable
    /// </summary>
    public string PhpVariable { get; set; } = null!;
}
