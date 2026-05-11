using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class ProtectedFilesHash863024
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
    /// File Name
    /// </summary>
    public string? FileName { get; set; }

    /// <summary>
    /// Requested File Version
    /// </summary>
    public string? RequestedFileVersion { get; set; }

    /// <summary>
    /// IP
    /// </summary>
    public string? Ip { get; set; }

    /// <summary>
    /// Device
    /// </summary>
    public int? Device { get; set; }

    /// <summary>
    /// Version
    /// </summary>
    public string? Version { get; set; }

    /// <summary>
    /// User
    /// </summary>
    public int? User { get; set; }

    /// <summary>
    /// User Module
    /// </summary>
    public int? UserModule { get; set; }

    /// <summary>
    /// Hash
    /// </summary>
    public string? Hash { get; set; }
}
