using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Setting
{
    public int Id { get; set; }

    public DateTime TimeStamp { get; set; }

    public DateTime? DateModified { get; set; }

    public int? AdminModifyId { get; set; }

    public string MainColor { get; set; } = null!;

    public string Logo { get; set; } = null!;

    public string Fav { get; set; } = null!;

    public string FavDark { get; set; } = null!;

    public string CpanelFolder { get; set; } = null!;

    public string CmsFolder { get; set; } = null!;

    public string MainUrl { get; set; } = null!;

    public bool Http { get; set; }

    public string Timezone { get; set; } = null!;

    public string Author { get; set; } = null!;

    public string Charset { get; set; } = null!;

    public string SiteName { get; set; } = null!;

    public string Visibility { get; set; } = null!;

    public string? SiteDesc { get; set; }

    public string DefaultFrom { get; set; } = null!;

    public string DefaultReplyto { get; set; } = null!;

    public string? ApiToken { get; set; }

    public bool AreYouSure { get; set; }

    public int Language { get; set; }

    public string SubMenuColor { get; set; } = null!;

    /// <summary>
    /// photo extentions
    /// </summary>
    public string Photo { get; set; } = null!;

    /// <summary>
    /// file extentions
    /// </summary>
    public string File { get; set; } = null!;

    public string Facebook { get; set; } = null!;

    public bool Debug { get; set; }

    public bool ExecTime { get; set; }

    public bool Uc { get; set; }

    public bool ClearCache { get; set; }

    public string? SiteShortName { get; set; }

    public bool? UnfoldInstalled { get; set; }

    public bool CustomSystem { get; set; }

    public bool ClearCachePanel { get; set; }

    public string? Login { get; set; }

    public string? CustomErrorlogPath { get; set; }

    public bool Www { get; set; }

    public int MaxUploadSize { get; set; }

    public bool AutoLang { get; set; }

    public bool Sitemapping { get; set; }

    public string? HtmlBackgroundColor { get; set; }

    public bool? LegacyMode { get; set; }

    public bool AosAnimation { get; set; }

    public int MainFont { get; set; }
}
