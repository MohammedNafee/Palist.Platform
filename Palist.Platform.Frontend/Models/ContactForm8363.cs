using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class ContactForm8363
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
    /// Name
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Email
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Mobile Number
    /// </summary>
    public int? MobileNumber { get; set; }

    /// <summary>
    /// Telephone
    /// </summary>
    public int? Telephone { get; set; }

    /// <summary>
    /// Message
    /// </summary>
    public string? Message { get; set; }
}
