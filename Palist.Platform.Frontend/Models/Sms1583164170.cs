using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class Sms1583164170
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
    /// Country Code
    /// </summary>
    public int CountryCode { get; set; }

    /// <summary>
    /// Phone Number
    /// </summary>
    public int PhoneNumber { get; set; }

    /// <summary>
    /// Message
    /// </summary>
    public string Message { get; set; } = null!;
}
