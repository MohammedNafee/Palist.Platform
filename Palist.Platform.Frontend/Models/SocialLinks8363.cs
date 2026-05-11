using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class SocialLinks8363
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
    /// Link
    /// </summary>
    public string? Link { get; set; }

    /// <summary>
    /// Social Font
    /// </summary>
    public string SocialFont { get; set; } = null!;
}
