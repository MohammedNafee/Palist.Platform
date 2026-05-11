using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Psn1627841195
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
    /// User
    /// </summary>
    public string? User { get; set; }

    /// <summary>
    /// Module Prefix
    /// </summary>
    public int? ModulePrefix { get; set; }

    /// <summary>
    /// Title
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Message
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// Seen
    /// </summary>
    public bool? Seen { get; set; }

    /// <summary>
    /// Extra
    /// </summary>
    public string? Extra { get; set; }
}
