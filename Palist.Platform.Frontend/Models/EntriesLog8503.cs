using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class EntriesLog8503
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
    /// Entry Module
    /// </summary>
    public int? EntryModule { get; set; }

    /// <summary>
    /// Entry ID
    /// </summary>
    public int? EntryId { get; set; }

    /// <summary>
    /// User Module
    /// </summary>
    public int? UserModule { get; set; }

    /// <summary>
    /// User ID
    /// </summary>
    public int? UserId { get; set; }

    /// <summary>
    /// Action
    /// </summary>
    public string? Action { get; set; }

    /// <summary>
    /// Remark
    /// </summary>
    public string? Remark { get; set; }
}
