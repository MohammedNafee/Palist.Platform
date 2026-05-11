# Architecture & Flow Diagrams

## 1. Application Architecture (MVC Pattern)

```
┌─────────────────────────────────────────────────────────┐
│              ASP.NET Core MVC Application                │
├─────────────────────────────────────────────────────────┤
│                                                           │
│  ┌──────────────┐     ┌──────────────┐   ┌────────────┐ │
│  │   Browser    │     │   Form View  │   │  Navbar    │ │
│  │  (BecomeMem) │────▶│ (Razor HTML) │   │ (Join Now) │ │
│  │              │     │ (Bootstrap 5)│   │            │ │
│  └──────────────┘     └──────────────┘   └────────────┘ │
│        │                                                  │
│        │ Form Submit                                      │
│        ▼                                                  │
│  ┌────────────────────────────────────────────────────┐  │
│  │         MembershipController                        │  │
│  ├────────────────────────────────────────────────────┤  │
│  │ • GET BecomeMember() - Return empty form           │  │
│  │ • POST BecomeMember(ViewModel) - Process & save    │  │
│  │ • Validation logic                                 │  │
│  │ • ViewModel to Entity mapping                      │  │
│  └────────────────────────────────────────────────────┘  │
│        │                                    │             │
│        │ Validate                           │ Save        │
│        ▼                                    ▼             │
│  ┌──────────────────────┐    ┌─────────────────────────┐ │
│  │ BecomeMemberViewModel│    │ ApplicationDbContext    │ │
│  ├──────────────────────┤    ├─────────────────────────┤ │
│  │ • Full Name          │    │ • DbSet<Member>         │ │
│  │ • Email [Required]   │    │ • SaveChangesAsync()    │ │
│  │ • Phone [Phone]      │    │ • Entity mapping        │ │
│  │ • Specialization     │    │ • SQLite provider       │ │
│  │ • GraduationYear     │    └─────────────────────────┘ │
│  │ • University         │             │                  │
│  │ • JobStatus          │             │ Query/Insert    │
│  │ • ShortBio           │             ▼                  │
│  │                      │    ┌─────────────────────────┐ │
│  └──────────────────────┘    │   SQLite Database       │ │
│                              ├─────────────────────────┤ │
│                              │   palist.db             │ │
│                              │   Members Table         │ │
│                              │  (8 columns)            │ │
│                              └─────────────────────────┘ │
│                                                           │
└─────────────────────────────────────────────────────────┘
```

---

## 2. Request/Response Flow (User Perspective)

```
User Actions                 Server Processing              Result
─────────────────────────────────────────────────────────────────────

1. Click "Join Now"
   │                         GET /Membership/BecomeMember
   │────────────────────────▶│
   │                         │ MembershipController.BecomeMember()
   │                         │ - Create empty ViewModel
   │                         │ - Return View
   │◀────────────────────────│
   │                         ├─ Empty Form
   │ Display Form            │  (HTML + Bootstrap)
   │

2. Fill Form & Submit
   │
   │ POST /Membership/BecomeMember
   │ (with form data)
   │────────────────────────▶│
   │                         │ MembershipController.BecomeMember(ViewModel)
   │                         │ ├─ Validate ViewModel
   │                         │ │  (All 8 fields)
   │                         │ │
   │ [Validation Path]       │
   │◀────────────────────────│ If Invalid:
   │ Display Errors          │ ├─ Add to ModelState
   │ Preserve User Input     │ └─ Return same View
   │
   │                         │ If Valid:
   │                         │ ├─ Map ViewModel → Entity
   │                         │ ├─ Add to DbContext
   │                         │ ├─ SaveChangesAsync()
   │                         │ └─ Set TempData
   │                         │    Redirect to same page
   │◀────────────────────────│ (PRG Pattern)
   │                         │
   │ Display Success         ├─ Data saved in:
   │ Message                 │  palist.db → Members table
   │ Clear Form              │
```

---

## 3. Data Flow (Entity Mapping)

```
┌─────────────────────────────────────────┐
│         HTML Form Input                 │
│  ┌─────────────────────────────────────┐│
│  │ Full Name: John Doe                 ││
│  │ Email: john@example.com             ││
│  │ Phone: +1 234 567 8900              ││
│  │ Specialization: Software Eng.       ││
│  │ Graduation Year: 2020               ││
│  │ University: MIT                     ││
│  │ Job Status: Employed                ││
│  │ Short Bio: [text]                   ││
│  └─────────────────────────────────────┘│
└────────────────────┬────────────────────┘
                     │ POST Request
                     ▼
┌─────────────────────────────────────────┐
│   BecomeMemberViewModel Binding         │
│  ┌─────────────────────────────────────┐│
│  │ FullName = "John Doe"               ││
│  │ Email = "john@example.com"          ││
│  │ PhoneNumber = "+1 234 567 8900"     ││
│  │ Specialization = "Software Eng."    ││
│  │ GraduationYear = 2020               ││
│  │ University = "MIT"                  ││
│  │ CurrentJobStatus = "Employed"       ││
│  │ ShortBio = "[text]"                 ││
│  └─────────────────────────────────────┘│
└────────────────────┬────────────────────┘
                     │ Server-side Validation
                     │ (All attributes checked)
                     ▼
┌─────────────────────────────────────────┐
│     Validation Check                    │
│  ┌─────────────────────────────────────┐│
│  │ ✓ FullName: 2-100 chars?           ││
│  │ ✓ Email: Valid format?              ││
│  │ ✓ PhoneNumber: Valid format?        ││
│  │ ✓ Specialization: 2-100 chars?     ││
│  │ ✓ GraduationYear: 1980-2050?       ││
│  │ ✓ University: 2-150 chars?         ││
│  │ ✓ CurrentJobStatus: Selected?      ││
│  │ ✓ ShortBio: 10-500 chars?          ││
│  │                                     ││
│  │ All Pass? → Proceed to Save         ││
│  └─────────────────────────────────────┘│
└────────────────────┬────────────────────┘
                     │ Mapping
                     ▼
┌─────────────────────────────────────────┐
│     Member Entity (Database Model)      │
│  ┌─────────────────────────────────────┐│
│  │ Id: 1 (auto)                        ││
│  │ FullName: "John Doe"                ││
│  │ Email: "john@example.com"           ││
│  │ PhoneNumber: "+1 234 567 8900"      ││
│  │ Specialization: "Software Eng."     ││
│  │ GraduationYear: 2020                ││
│  │ University: "MIT"                   ││
│  │ CurrentJobStatus: "Employed"        ││
│  │ ShortBio: "[text]"                  ││
│  │ CreatedAt: 2024-01-15 12:00:00      ││
│  └─────────────────────────────────────┘│
└────────────────────┬────────────────────┘
                     │ DbContext.Members.Add()
                     │ SaveChangesAsync()
                     ▼
┌─────────────────────────────────────────┐
│      SQLite Database (palist.db)        │
│  ┌─────────────────────────────────────┐│
│  │ Members Table                        ││
│  │ ┌───┬──────┬────────┬─────┬─────────┐││
│  │ │Id │ Name │ Email  │ ... │ CreatedAt││
│  │ ├───┼──────┼────────┼─────┼─────────┤││
│  │ │1  │ John │ john@..│ ... │ 01-15... ││
│  │ │2  │ Jane │ jane@..│ ... │ 01-15... ││
│  │ └───┴──────┴────────┴─────┴─────────┘││
│  └─────────────────────────────────────┘│
└─────────────────────────────────────────┘
```

---

## 4. File Structure & Dependencies

```
MembershipController.cs
    │
    ├─▶ Depends on → ApplicationDbContext
    │                    │
    │                    ├─▶ References → Member (Entity)
    │                    │
    │                    └─▶ Configured in Program.cs
    │
    └─▶ Works with → BecomeMemberViewModel
                         │
                         └─▶ Contains validation attributes
                             (Required, Email, Phone, etc.)

BecomeMember.cshtml (View)
    │
    ├─▶ Model → BecomeMemberViewModel
    │
    ├─▶ References → _Layout.cshtml
    │
    ├─▶ Includes → Bootstrap 5 CSS/JS
    │
    └─▶ Uses → HTML Helpers
        • Html.TextBoxFor()
        • Html.DropDownListFor()
        • Html.ValidationMessageFor()

_ViewImports.cshtml
    │
    └─▶ Imports:
        • Palist.Platform.Frontend.ViewModels
        • Palist.Platform.Frontend.Models
```

---

## 5. Database Schema

```
┌──────────────────────────────────────────────────────────┐
│              Members Table (palist.db)                    │
├──────────────────────────────────────────────────────────┤
│                                                            │
│  Column Name        │ Type    │ Constraints              │
│  ─────────────────  │ ────    │ ───────────────          │
│  Id                 │ INT     │ PRIMARY KEY, AUTOINCR    │
│  FullName           │ TEXT    │ NOT NULL, MAX 100        │
│  Email              │ TEXT    │ NOT NULL, MAX 150        │
│  PhoneNumber        │ TEXT    │ NOT NULL, MAX 20         │
│  Specialization     │ TEXT    │ NOT NULL, MAX 100        │
│  GraduationYear     │ INT     │ NOT NULL                 │
│  University         │ TEXT    │ NOT NULL, MAX 150        │
│  CurrentJobStatus   │ TEXT    │ NOT NULL, MAX 50         │
│  ShortBio           │ TEXT    │ NOT NULL, MAX 500        │
│  CreatedAt          │ DATETIME│ NOT NULL                 │
│                                                            │
└──────────────────────────────────────────────────────────┘

Example Data Row:
┌───┬──────────┬──────────────────┬────────────┬───────────────────────┐
│Id │ FullName │ Email            │ Phone      │ University            │
├───┼──────────┼──────────────────┼────────────┼───────────────────────┤
│1  │ John Doe │ john@example.com │ 1234567890 │ MIT                   │
│2  │ Jane Smith│jane@example.com │ 9876543210 │ Stanford University   │
└───┴──────────┴──────────────────┴────────────┴───────────────────────┘
```

---

## 6. Validation Rules Flow

```
Input Form Data
    │
    ▼
┌────────────────────────────────┐
│ Client-Side Validation         │
│ (HTML5 + Bootstrap)            │
│ ├─ Required fields            │
│ ├─ Email format               │
│ ├─ Number range               │
│ └─ Type validation            │
└────────────────┬───────────────┘
                 │
                 ├─ If validation fails
                 │  └─ Show error to user (prevent submit)
                 │
                 ├─ If validation passes
                 │  └─ Submit form to server
                 │
                 ▼
┌────────────────────────────────┐
│ Server-Side Validation (CRITICAL)
│ (BecomeMemberViewModel)        │
│ ├─ [Required] on all fields    │
│ ├─ [EmailAddress] on Email     │
│ ├─ [Phone] on Phone            │
│ ├─ [StringLength] on strings   │
│ ├─ [Range] on year             │
│ └─ ModelState.IsValid check    │
└────────────────┬───────────────┘
                 │
                 ├─ If invalid
                 │  └─ Return form + errors
                 │
                 ├─ If valid
                 │  ├─ Map to Entity
                 │  ├─ Save to database
                 │  └─ Redirect with success
                 │
                 ▼
              Success / Error
```

---

## 7. Lifecycle (What Happens When)

```
START: User visits /Membership/BecomeMember
│
├─ GET Request Received
│  │
│  ├─ MembershipController.BecomeMember() [GET]
│  │
│  ├─ Create new BecomeMemberViewModel()
│  │
│  └─ Render BecomeMember.cshtml with ViewModel
│      │
│      ├─ HTML form generated
│      ├─ Bootstrap styling applied
│      ├─ Client-side validation added
│      │
│      └─ Send to browser
│
├─ Browser renders form
│  │
│  ├─ User fills 8 fields
│  ├─ Browser validates (client-side)
│  └─ User clicks "Submit"
│
├─ POST Request Sent (with form data)
│  │
│  ├─ Model binding creates BecomeMemberViewModel
│  │
│  ├─ Server validates [Required], [Email], etc.
│  │
│  ├─ IF INVALID
│  │  │
│  │  ├─ Add errors to ModelState
│  │  ├─ Re-render form with errors
│  │  ├─ User data preserved
│  │  └─ User sees error messages
│  │      └─ Cycle back to form editing
│  │
│  ├─ IF VALID
│  │  │
│  │  ├─ Create Member entity
│  │  ├─ Map ViewModel → Entity
│  │  │
│  │  ├─ Using (DbContext)
│  │  │  ├─ _dbContext.Members.Add(member)
│  │  │  └─ await _dbContext.SaveChangesAsync()
│  │  │      └─ SQL INSERT executed
│  │  │         └─ Data written to palist.db
│  │  │
│  │  ├─ TempData["SuccessMessage"] = "..."
│  │  │
│  │  └─ Redirect to GET BecomeMember
│  │
│  └─ Browser follows redirect
│
├─ GET Request (after redirect)
│  │
│  ├─ MembershipController.BecomeMember() [GET]
│  ├─ Create new ViewModel (empty)
│  ├─ TempData["SuccessMessage"] available
│  └─ Render form
│
└─ Browser displays success message + empty form

END
```

---

## 8. Sequence Diagram

```
User              Browser           Server              Database
 │                   │                 │                   │
 │ Click Join Now    │                 │                   │
 ├──────────────────▶│                 │                   │
 │                   │ GET /Membership │                   │
 │                   ├────────────────▶│                   │
 │                   │                 │ Return Form HTML  │
 │                   │◀────────────────┤                   │
 │ See Form          │                 │                   │
 │◀──────────────────┤                 │                   │
 │                   │                 │                   │
 │ Fill Form Data    │                 │                   │
 │ Click Submit      │                 │                   │
 ├──────────────────▶│                 │                   │
 │                   │ POST /Membership│                   │
 │                   │ (with form data)│                   │
 │                   ├────────────────▶│                   │
 │                   │                 │ Validate Data     │
 │                   │                 │ (Server-Side)     │
 │                   │                 │                   │
 │                   │                 │ ✓ All valid       │
 │                   │                 │                   │
 │                   │                 │ Create Entity     │
 │                   │                 ├──────────────────▶│
 │                   │                 │                   │ INSERT
 │                   │                 │◀──────────────────┤
 │                   │                 │  ✓ Saved          │
 │                   │                 │                   │
 │                   │ Redirect (303)  │                   │
 │                   │◀────────────────┤                   │
 │ Follow Redirect   │                 │                   │
 ├──────────────────▶│                 │                   │
 │                   │ GET /Membership │                   │
 │                   ├────────────────▶│                   │
 │                   │                 │ Show Success Form │
 │                   │◀────────────────┤                   │
 │ See Success Msg   │                 │                   │
 │ & Empty Form      │                 │                   │
 │◀──────────────────┤                 │                   │
 │                   │                 │                   │
```

---

These diagrams show:
1. **Architecture** - How components fit together
2. **Request/Response** - User actions & server responses
3. **Data Flow** - Form data → Entity → Database
4. **Dependencies** - Which files depend on which
5. **Database Schema** - Table structure
6. **Validation** - Client & server validation flow
7. **Lifecycle** - Complete application lifecycle
8. **Sequence** - Interaction between systems
