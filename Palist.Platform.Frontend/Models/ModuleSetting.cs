using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class ModuleSetting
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
    /// Module Prefix
    /// </summary>
    public string? ModulePrefix { get; set; }

    /// <summary>
    /// Default Column
    /// </summary>
    public string? DefaultColumn { get; set; }

    /// <summary>
    /// Default Order
    /// </summary>
    public string? DefaultOrder { get; set; }

    /// <summary>
    /// Items Per Page
    /// </summary>
    public int? ItemsPerPage { get; set; }

    /// <summary>
    /// ML Fields
    /// </summary>
    public string? MlFields { get; set; }

    /// <summary>
    /// Menu Field
    /// </summary>
    public string? MenuField { get; set; }
}
