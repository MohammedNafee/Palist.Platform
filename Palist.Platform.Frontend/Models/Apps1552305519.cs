using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Apps1552305519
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
    /// App Name
    /// </summary>
    public string AppName { get; set; } = null!;

    /// <summary>
    /// App Icon
    /// </summary>
    public string? AppIcon { get; set; }

    /// <summary>
    /// Apple Version
    /// </summary>
    public string AppleVersion { get; set; } = null!;

    /// <summary>
    /// Apple Store ID
    /// </summary>
    public string? AppleStoreId { get; set; }

    /// <summary>
    /// iOS Active
    /// </summary>
    public bool? IosActive { get; set; }

    /// <summary>
    /// iOS Download Image
    /// </summary>
    public string? IosDownloadImage { get; set; }

    /// <summary>
    /// Android Version
    /// </summary>
    public string AndroidVersion { get; set; } = null!;

    /// <summary>
    /// Android Store ID
    /// </summary>
    public string? AndroidStoreId { get; set; }

    /// <summary>
    /// Android Active
    /// </summary>
    public bool? AndroidActive { get; set; }

    /// <summary>
    /// Android Download Image
    /// </summary>
    public string? AndroidDownloadImage { get; set; }
}
