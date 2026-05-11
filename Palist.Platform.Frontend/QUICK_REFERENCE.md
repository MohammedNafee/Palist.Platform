## Quick Reference - Become a Member Feature

### 🚀 To Get Started:

1. **Run EF Core Migrations** (one-time setup):
   ```powershell
   cd "E:\PALIST\Palist.Platform\Palist.Platform.Frontend"
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

2. **Start the Application**:
   ```powershell
   dotnet run
   ```

3. **Access the Feature**:
   - Navigate to: `https://localhost:7xxx/Membership/BecomeMember`
   - Or click: "Join Now" in the navigation bar

---

### 📋 Form Fields:

| Field | Type | Validation |
|-------|------|-----------|
| Full Name | Text | Required, 2-100 chars |
| Email | Email | Required, valid email |
| Phone Number | Tel | Required, valid phone |
| Specialization | Text | Required, 2-100 chars |
| Graduation Year | Number | Required, 1980-2050 |
| University | Text | Required, 2-150 chars |
| Job Status | Dropdown | Required |
| Short Bio | Textarea | Required, 10-500 chars |

---

### 📁 File Locations:

- **Controller**: `Controllers/MembershipController.cs`
- **Entity**: `Models/Member.cs`
- **Form Model**: `ViewModels/BecomeMemberViewModel.cs`
- **Database**: `Data/ApplicationDbContext.cs`
- **View**: `Views/Membership/BecomeMember.cshtml`
- **Layout**: `Views/Shared/_Layout.cshtml` (contains "Join Now" link)

---

### 🔄 Data Flow:

1. User fills form → Submits
2. Server validates against `BecomeMemberViewModel` rules
3. ViewModel mapped to `Member` entity
4. Saved to SQLite database
5. Success message displayed

---

### ✅ What's Included:

✓ Server-side validation
✓ Client-side validation
✓ Bootstrap 5 styling
✓ Database integration (EF Core + SQLite)
✓ Anti-CSRF protection
✓ Async/await operations
✓ Error handling
✓ Success messages
✓ Responsive design

---

### 🗄️ Database Location:

After migration and form submission, data is stored in:
```
E:\PALIST\Palist.Platform\Palist.Platform.Frontend\palist.db
```

---

### 🔧 To Modify:

**Add a new field**:
1. Add property to `Member.cs`
2. Add property with `[Required]` to `BecomeMemberViewModel.cs`
3. Add form input to `BecomeMember.cshtml`
4. Run: `dotnet ef migrations add FieldName`
5. Run: `dotnet ef database update`

**Change database to SQL Server**:
1. Update `Program.cs` with SQL Server connection
2. Replace SQLite package with `Microsoft.EntityFrameworkCore.SqlServer`
3. Delete existing migrations folder
4. Run migration again

---

### 🎯 Key Classes:

**MembershipController.cs**:
- GET: Returns empty form
- POST: Validates, saves, redirects with message

**BecomeMemberViewModel.cs**:
- All validation attributes
- Matches form fields
- Separate from database entity

**ApplicationDbContext.cs**:
- Inherits from DbContext
- Contains DbSet<Member>
- Entity configuration

**Member.cs**:
- Database entity
- Matches ViewModel properties
- Additional CreatedAt timestamp

---

### 🧪 Test Checklist:

- [ ] Form loads without errors
- [ ] Submit with valid data → Success message
- [ ] Submit with empty fields → Validation errors
- [ ] Submit with invalid email → Email error
- [ ] Submit with invalid phone → Phone error
- [ ] Submit with short bio < 10 chars → Length error
- [ ] Submit with graduation year > 2050 → Range error
- [ ] Data appears in database after successful submission
- [ ] "Join Now" link in navbar works

---

### 📞 Support:

For issues, check:
1. Migrations applied: `dotnet ef migrations list`
2. Database exists: `palist.db` file present
3. Views have proper @using statements
4. Bootstrap included in _Layout.cshtml
5. Anti-forgery token present in form

---

### 💡 Remember:

- Always use `async/await` with database
- Validate server-side (client validation is secondary)
- Never trust user input
- Use ViewModels for forms, Entities for data
- Test with valid AND invalid data
