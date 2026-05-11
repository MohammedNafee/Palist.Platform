using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Privileges1565709771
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
    /// User ID
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Module Name
    /// </summary>
    public string? ModuleName { get; set; }

    /// <summary>
    /// Type Name
    /// </summary>
    public string? TypeName { get; set; }
}
