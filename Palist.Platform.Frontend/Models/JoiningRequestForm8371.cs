using System;
using System.Collections.Generic;

namespace Palist.Platform.Frontend.Models;

public partial class JoiningRequestForm8371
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
    /// User
    /// </summary>
    public int? User { get; set; }

    /// <summary>
    /// Active
    /// </summary>
    public string? Active { get; set; }

    /// <summary>
    /// Submitted
    /// </summary>
    public string? Submitted { get; set; }

    /// <summary>
    /// Email Address
    /// </summary>
    public string? EmailAddress { get; set; }

    /// <summary>
    /// Confirm Email Address
    /// </summary>
    public string? ConfirmEmailAddress { get; set; }

    /// <summary>
    /// Full Name
    /// </summary>
    public string? FullName { get; set; }

    public string? FullNameEn { get; set; }

    /// <summary>
    /// Id Number
    /// </summary>
    public int? IdNumber { get; set; }

    /// <summary>
    /// Gender
    /// </summary>
    public int? Gender { get; set; }

    /// <summary>
    /// Mobile Number
    /// </summary>
    public int? MobileNumber { get; set; }

    /// <summary>
    /// Palce of Birth
    /// </summary>
    public string? PalceOfBirth { get; set; }

    /// <summary>
    /// Date of Birth
    /// </summary>
    public DateOnly? DateOfBirth { get; set; }

    /// <summary>
    /// Social Situation
    /// </summary>
    public int? SocialSituation { get; set; }

    /// <summary>
    /// Province of current residence
    /// </summary>
    public int? ProvinceResidence { get; set; }

    /// <summary>
    /// Governorate in case of residence abroad
    /// </summary>
    public string? GovernorateAbroad { get; set; }

    /// <summary>
    /// Mother province
    /// </summary>
    public int? MotherProvince { get; set; }

    /// <summary>
    /// Home Adress
    /// </summary>
    public string? HomeAdress { get; set; }

    /// <summary>
    /// Branch
    /// </summary>
    public int? Branch { get; set; }

    /// <summary>
    /// Average
    /// </summary>
    public int? Average { get; set; }

    /// <summary>
    /// Graduation Year
    /// </summary>
    public int? GraduationYear { get; set; }

    /// <summary>
    /// Country
    /// </summary>
    public int? Country { get; set; }

    /// <summary>
    /// All University certificates (attested)
    /// </summary>
    public string? AllAttested { get; set; }

    /// <summary>
    /// Proof of identity (identity / passport)
    /// </summary>
    public string? ProofPassport { get; set; }

    /// <summary>
    /// High school certificate (attested)
    /// </summary>
    public string? HighAttested { get; set; }

    /// <summary>
    /// Certificate of non-conviction / good conduct
    /// </summary>
    public string? CertificateConduct { get; set; }

    /// <summary>
    /// Work Proof
    /// </summary>
    public string? WorkProof { get; set; }

    /// <summary>
    /// Bank Receipt
    /// </summary>
    public string? BankReceipt { get; set; }

    /// <summary>
    /// I declare that all the information including the academic certificates in the application are correct, and in the event that it turns out otherwise, the Association has the right to withdraw its decision to register me as a member, and I also bear the civil and criminal legal responsibility resulting from that.
    /// </summary>
    public bool? ConfirmThat { get; set; }

    /// <summary>
    /// Disability Status (Yes/No)
    /// </summary>
    public string? HasDisability { get; set; }

    /// <summary>
    /// Details about disability
    /// </summary>
    public string? DisabilityDetails { get; set; }
}
