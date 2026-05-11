using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Events8362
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
    /// Event Date
    /// </summary>
    public DateOnly? EventDate { get; set; }

    /// <summary>
    /// Events Description
    /// </summary>
    public string? EventsDescription { get; set; }

    /// <summary>
    /// Photo
    /// </summary>
    public string? Photo { get; set; }
}
