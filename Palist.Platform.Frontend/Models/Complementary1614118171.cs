using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Complementary1614118171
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
    /// Mother Module Prefix
    /// </summary>
    public int? MotherModulePrefix { get; set; }

    /// <summary>
    /// Mother ID
    /// </summary>
    public int? MotherId { get; set; }

    /// <summary>
    /// Child Module Prefix
    /// </summary>
    public int? ChildModulePrefix { get; set; }

    /// <summary>
    /// Child ID
    /// </summary>
    public int? ChildId { get; set; }
}
