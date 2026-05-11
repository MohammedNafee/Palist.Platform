## Code Examples & Snippets

### Example 1: Creating a Member (C# Backend)

```csharp
// In MembershipController.cs - POST Action
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> BecomeMember(BecomeMemberViewModel viewModel)
{
    if (ModelState.IsValid)
    {
        try
        {
            // Map ViewModel to Entity
            var member = new Member
            {
                FullName = viewModel.FullName,
                Email = viewModel.Email,
                PhoneNumber = viewModel.PhoneNumber,
                Specialization = viewModel.Specialization,
                GraduationYear = viewModel.GraduationYear,
                University = viewModel.University,
                CurrentJobStatus = viewModel.CurrentJobStatus,
                ShortBio = viewModel.ShortBio,
                CreatedAt = DateTime.UtcNow
            };

            // Save to database
            _dbContext.Members.Add(member);
            await _dbContext.SaveChangesAsync();

            // Success message
            TempData["SuccessMessage"] = "Thank you! Your membership application has been submitted.";
            return RedirectToAction(nameof(BecomeMember));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, $"An error occurred: {ex.Message}");
        }
    }

    return View(viewModel);
}
```

---

### Example 2: Retrieving All Members (Bonus)

```csharp
// To fetch all members from the database
public async Task<List<Member>> GetAllMembers()
{
    return await _dbContext.Members
        .OrderByDescending(m => m.CreatedAt)
        .ToListAsync();
}
```

---

### Example 3: Searching Members by Email

```csharp
// Find a member by email
public async Task<Member?> GetMemberByEmail(string email)
{
    return await _dbContext.Members
        .FirstOrDefaultAsync(m => m.Email == email);
}
```

---

### Example 4: Adding More Validation

```csharp
// Advanced ViewModel with custom validation
public class BecomeMemberViewModel
{
    [Required(ErrorMessage = "Full Name is required")]
    [StringLength(100, MinimumLength = 2)]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Full Name can only contain letters")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    public string Email { get; set; } = string.Empty;

    // Validation that depends on another field
    [Range(2000, 2025, ErrorMessage = "Graduation year must be recent")]
    public int GraduationYear { get; set; }
}
```

---

### Example 5: Custom Validation Attribute

```csharp
// Create a custom attribute for validation
public class UniqueEmailAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(
        object value,
        ValidationContext validationContext)
    {
        if (value == null)
            return ValidationResult.Success;

        var email = value.ToString();

        // Simulate database check
        if (email.Contains("admin"))
            return new ValidationResult("This email is reserved");

        return ValidationResult.Success;
    }
}

// Use it in ViewModel
public class BecomeMemberViewModel
{
    [UniqueEmail(ErrorMessage = "Email not allowed")]
    public string Email { get; set; } = string.Empty;
}
```

---

### Example 6: Displaying Members (Bonus Admin View)

```html
<!-- To display all members (create new Admin view) -->
@model List<Member>

<div class="container mt-5">
    <h1>All Members (@Model.Count)</h1>

    <table class="table table-striped">
        <thead>
            <tr>
                <th>Name</th>
                <th>Email</th>
                <th>Phone</th>
                <th>Specialization</th>
                <th>Joined</th>
            </tr>
        </thead>
        <tbody>
            @foreach (var member in Model)
            {
                <tr>
                    <td>@member.FullName</td>
                    <td>@member.Email</td>
                    <td>@member.PhoneNumber</td>
                    <td>@member.Specialization</td>
                    <td>@member.CreatedAt.ToShortDateString()</td>
                </tr>
            }
        </tbody>
    </table>
</div>
```

---

### Example 7: Handling Duplicate Email Prevention

```csharp
// In MembershipController.cs
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> BecomeMember(BecomeMemberViewModel viewModel)
{
    // Check if email already exists
    var existingMember = await _dbContext.Members
        .FirstOrDefaultAsync(m => m.Email == viewModel.Email);

    if (existingMember != null)
    {
        ModelState.AddModelError(nameof(viewModel.Email), 
            "This email is already registered. Please use a different email.");
        return View(viewModel);
    }

    if (ModelState.IsValid)
    {
        // ... rest of the code
    }

    return View(viewModel);
}
```

---

### Example 8: Sending Email on Successful Registration

```csharp
// Create an IEmailService interface
public interface IEmailService
{
    Task SendEmailAsync(string email, string subject, string message);
}

// Inject in controller
private readonly IEmailService _emailService;

public MembershipController(ApplicationDbContext dbContext, IEmailService emailService)
{
    _dbContext = dbContext;
    _emailService = emailService;
}

// Use in POST action
if (ModelState.IsValid)
{
    // Save member
    _dbContext.Members.Add(member);
    await _dbContext.SaveChangesAsync();

    // Send confirmation email
    await _emailService.SendEmailAsync(
        viewModel.Email,
        "Welcome to PALIST",
        "Thank you for joining our community!");

    TempData["SuccessMessage"] = "Welcome! Check your email for confirmation.";
    return RedirectToAction(nameof(BecomeMember));
}
```

---

### Example 9: Pagination for Member List

```csharp
// Add pagination to member retrieval
public async Task<PaginatedList<Member>> GetMembersPaginatedAsync(int pageNumber = 1, int pageSize = 10)
{
    var query = _dbContext.Members
        .OrderByDescending(m => m.CreatedAt);

    int totalCount = await query.CountAsync();
    var items = await query
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    return new PaginatedList<Member>(items, totalCount, pageNumber, pageSize);
}
```

---

### Example 10: Adding Timestamps and Soft Delete

```csharp
// Enhanced Member entity
public class Member
{
    public int Id { get; set; }

    // ... existing properties ...

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; } // Soft delete

    public bool IsActive { get; set; } = true;

    // Query active members only
    // _dbContext.Members.Where(m => m.IsActive && m.DeletedAt == null)
}
```

---

### Example 11: Unit Testing the Controller

```csharp
[TestClass]
public class MembershipControllerTests
{
    private Mock<ApplicationDbContext> _mockDbContext;
    private MembershipController _controller;

    [TestInitialize]
    public void Setup()
    {
        _mockDbContext = new Mock<ApplicationDbContext>();
        _controller = new MembershipController(_mockDbContext.Object);
    }

    [TestMethod]
    public void BecomeMember_Get_ReturnsViewWithEmptyModel()
    {
        // Act
        var result = _controller.BecomeMember() as ViewResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result.Model, typeof(BecomeMemberViewModel));
    }

    [TestMethod]
    public async Task BecomeMember_PostWithInvalidData_ReturnsViewWithErrors()
    {
        // Arrange
        var viewModel = new BecomeMemberViewModel { FullName = "" };

        // Act
        var result = await _controller.BecomeMember(viewModel) as ViewResult;

        // Assert
        Assert.IsNotNull(result);
        Assert.IsFalse(_controller.ModelState.IsValid);
    }
}
```

---

### Example 12: API Version (Bonus - For Future API Project)

```csharp
// If you want to create an API endpoint instead of MVC
[ApiController]
[Route("api/[controller]")]
public class MembersApiController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] BecomeMemberViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var member = new Member
        {
            FullName = viewModel.FullName,
            Email = viewModel.Email,
            // ... map other fields
        };

        _dbContext.Members.Add(member);
        await _dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMember), new { id = member.Id }, member);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetMember(int id)
    {
        var member = await _dbContext.Members.FindAsync(id);
        if (member == null)
            return NotFound();

        return Ok(member);
    }
}
```

---

## 🎓 Learning Points from Each Example:

1. **Example 1**: Real-world POST action with error handling
2. **Example 2**: Database queries with LINQ
3. **Example 3**: Searching by specific field
4. **Example 4**: Advanced validation techniques
5. **Example 5**: Custom validation attributes
6. **Example 6**: Data display in tables
7. **Example 7**: Preventing duplicates
8. **Example 8**: Integration with external services
9. **Example 9**: Handling large datasets
10. **Example 10**: Timestamps and soft deletes
11. **Example 11**: Unit testing with Moq
12. **Example 12**: Building APIs

---

## 📚 Common Questions Answered:

**Q: How do I modify the form fields?**
A: Add property to ViewModel → Add property to Entity → Add to form → Create migration

**Q: How do I add dropdown options dynamically?**
A: Pass list via ViewBag or create a separate data source, use SelectList in view

**Q: How do I prevent duplicate emails?**
A: Check database in POST action before saving (see Example 7)

**Q: How do I add timestamps?**
A: Add DateTime properties to Entity, set in controller during save

**Q: How do I test this code?**
A: Use Moq for dependencies, create test cases for valid/invalid scenarios (Example 11)
