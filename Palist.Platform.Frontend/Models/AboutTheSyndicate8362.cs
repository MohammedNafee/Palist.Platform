using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class AboutTheSyndicate8362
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
    /// Photo
    /// </summary>
    public string? Photo { get; set; }

    /// <summary>
    /// Photo_in_single
    /// </summary>
    public string? PhotoInSingle { get; set; }

    /// <summary>
    /// Summary
    /// </summary>
    public string? Summary { get; set; }

    /// <summary>
    /// Content
    /// </summary>
    public string? Content { get; set; }

    /// <summary>
    /// Mission Icon
    /// </summary>
    public string? MissionIcon { get; set; }

    /// <summary>
    /// Mission Title
    /// </summary>
    public string? MissionTitle { get; set; }

    /// <summary>
    /// Mission Content
    /// </summary>
    public string? MissionContent { get; set; }

    /// <summary>
    /// Vision Icon
    /// </summary>
    public string? VisionIcon { get; set; }

    /// <summary>
    /// Vision Title
    /// </summary>
    public string? VisionTitle { get; set; }

    /// <summary>
    /// Vision Content
    /// </summary>
    public string? VisionContent { get; set; }
}
