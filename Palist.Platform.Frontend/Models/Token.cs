using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Token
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
    public int? UserId { get; set; }

    /// <summary>
    /// Module Prefix
    /// </summary>
    public string? ModulePrefix { get; set; }

    /// <summary>
    /// Token
    /// </summary>
    public string? Token1 { get; set; }

    /// <summary>
    /// Device
    /// </summary>
    public int? D { get; set; }

    /// <summary>
    /// App Version
    /// </summary>
    public string? AppVersion { get; set; }

    /// <summary>
    /// Device Model
    /// </summary>
    public string? DeviceModel { get; set; }

    /// <summary>
    /// OS Version
    /// </summary>
    public string? OsVersion { get; set; }

    /// <summary>
    /// Browser Name
    /// </summary>
    public string? BrowserName { get; set; }

    /// <summary>
    /// Browser
    /// </summary>
    public string? Browser { get; set; }

    /// <summary>
    /// Language
    /// </summary>
    public int? Language { get; set; }

    /// <summary>
    /// Player ID
    /// </summary>
    public string? PlayerId { get; set; }
}
