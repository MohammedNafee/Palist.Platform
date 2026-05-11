using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class MemberEducation8417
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
    /// Related ID
    /// </summary>
    public int? RelatedId { get; set; }

    /// <summary>
    /// Name of the university (highest degree)
    /// </summary>
    public string? NameDegree { get; set; }

    /// <summary>
    /// College Name
    /// </summary>
    public string? CollegeName { get; set; }

    /// <summary>
    /// Specialization(In Arabic)
    /// </summary>
    public string? SpecializationinArabic { get; set; }

    /// <summary>
    /// Specialization(In English)
    /// </summary>
    public string? SpecializationinEnglish { get; set; }

    /// <summary>
    /// University Graduation Year
    /// </summary>
    public int? UniversityYear { get; set; }

    /// <summary>
    /// Undergraduate degree
    /// </summary>
    public int? UndergraduateDegree { get; set; }

    /// <summary>
    /// Appreciation
    /// </summary>
    public string? Appreciation { get; set; }

    /// <summary>
    /// University Country
    /// </summary>
    public int? UniversityCountry { get; set; }
}
