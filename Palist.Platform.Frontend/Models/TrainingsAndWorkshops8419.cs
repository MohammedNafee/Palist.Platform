using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class TrainingsAndWorkshops8419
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
    /// Summary
    /// </summary>
    public string? Summary { get; set; }

    /// <summary>
    /// Content
    /// </summary>
    public string? Content { get; set; }

    /// <summary>
    /// Photo
    /// </summary>
    public string? Photo { get; set; }

    /// <summary>
    /// Publish Date
    /// </summary>
    public DateOnly? PublishDate { get; set; }
}
