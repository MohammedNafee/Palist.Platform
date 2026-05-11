using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class ModuleField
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
    /// Module ID
    /// </summary>
    public int? ModuleId { get; set; }

    /// <summary>
    /// Field Name
    /// </summary>
    public string? FieldName { get; set; }

    /// <summary>
    /// Label
    /// </summary>
    public string? Label { get; set; }

    /// <summary>
    /// Type
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// Sub Type
    /// </summary>
    public string? SubType { get; set; }

    /// <summary>
    /// Sub Sub Type
    /// </summary>
    public string? SubSubType { get; set; }

    /// <summary>
    /// Protected File
    /// </summary>
    public bool? ProtectedFile { get; set; }

    /// <summary>
    /// Main
    /// </summary>
    public bool? Main { get; set; }

    /// <summary>
    /// Select Table
    /// </summary>
    public string? SelectTable { get; set; }

    /// <summary>
    /// Select Field
    /// </summary>
    public string? SelectField { get; set; }

    /// <summary>
    /// Parenter Field
    /// </summary>
    public bool? ParenterField { get; set; }

    /// <summary>
    /// Is ML
    /// </summary>
    public bool? IsMl { get; set; }

    /// <summary>
    /// Is Unique
    /// </summary>
    public bool? IsUnique { get; set; }

    /// <summary>
    /// NoMCE
    /// </summary>
    public bool? NoMce { get; set; }

    /// <summary>
    /// Required
    /// </summary>
    public bool? Required { get; set; }

    /// <summary>
    /// Multi Files
    /// </summary>
    public bool? MultiFiles { get; set; }

    /// <summary>
    /// Visibility Matrix
    /// </summary>
    public string? VisibilityMatrix { get; set; }

    /// <summary>
    /// DB Default
    /// </summary>
    public string? DbDefault { get; set; }
}
