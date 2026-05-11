using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Countries1556139283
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
    /// Title
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// Active
    /// </summary>
    public bool Active { get; set; }

    /// <summary>
    /// Flag
    /// </summary>
    public string? Flag { get; set; }

    /// <summary>
    /// alpha_2_code
    /// </summary>
    public string Alpha2Code { get; set; } = null!;

    /// <summary>
    /// alpha_3_code
    /// </summary>
    public string Alpha3Code { get; set; } = null!;

    /// <summary>
    /// Nationality
    /// </summary>
    public string Nationality { get; set; } = null!;

    /// <summary>
    /// Phone Code
    /// </summary>
    public int PhoneCode { get; set; }

    /// <summary>
    /// Currency Name
    /// </summary>
    public string? CurrencyName { get; set; }

    /// <summary>
    /// Currency Shortname
    /// </summary>
    public string? CurrencyShortname { get; set; }

    /// <summary>
    /// Currency Symbol
    /// </summary>
    public string? CurrencySymbol { get; set; }
}
