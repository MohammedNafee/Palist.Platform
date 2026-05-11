using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Languages1557157519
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
    public string Title { get; set; } = null!;

    /// <summary>
    /// Prefix
    /// </summary>
    public string Prefix { get; set; } = null!;

    /// <summary>
    /// Language Name
    /// </summary>
    public string LanguageName { get; set; } = null!;

    /// <summary>
    /// Direction
    /// </summary>
    public string Direction { get; set; } = null!;

    /// <summary>
    /// Active
    /// </summary>
    public bool? Active { get; set; }
}
