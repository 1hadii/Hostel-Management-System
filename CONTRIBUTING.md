# Contributing to Hostel Management System

First off, thank you for considering contributing to the Hostel Management System! It's people like you that make this project better for everyone.

## 📋 Table of Contents

- [Code of Conduct](#code-of-conduct)
- [How Can I Contribute?](#how-can-i-contribute)
- [Development Setup](#development-setup)
- [Pull Request Process](#pull-request-process)
- [Coding Guidelines](#coding-guidelines)
- [Commit Message Guidelines](#commit-message-guidelines)
- [Project Structure](#project-structure)

## 📜 Code of Conduct

### Our Pledge

We are committed to providing a welcoming and inspiring community for all. Please be respectful and constructive in your interactions.

### Our Standards

**Positive behavior includes:**
- Using welcoming and inclusive language
- Being respectful of differing viewpoints
- Gracefully accepting constructive criticism
- Focusing on what is best for the community
- Showing empathy towards other community members

**Unacceptable behavior includes:**
- Trolling, insulting/derogatory comments, and personal attacks
- Public or private harassment
- Publishing others' private information without permission
- Other conduct which could reasonably be considered inappropriate

## 🤝 How Can I Contribute?

### Reporting Bugs

Before creating bug reports, please check existing issues to avoid duplicates.

When creating a bug report, include:
- **Clear descriptive title**
- **Detailed steps to reproduce**
- **Expected behavior**
- **Actual behavior**
- **Screenshots** (if applicable)
- **Environment details:**
  - OS version
  - .NET version
  - SQL Server version
  - Application version

**Example:**
```
Title: Student deletion fails when fee records exist

Description:
When attempting to delete a student who has fee records, the application crashes.

Steps to Reproduce:
1. Navigate to Student Management
2. Select a student with fee records
3. Click Delete button
4. Confirm deletion

Expected: Student and related records deleted or error message shown
Actual: Application crashes with database constraint error

Environment:
- Windows 11
- .NET 8.0
- SQL Server 2022 Express
- Application version 1.0
```

### Suggesting Enhancements

Enhancement suggestions are tracked as GitHub issues. When creating an enhancement suggestion:

- **Use a clear and descriptive title**
- **Provide detailed description** of the suggested enhancement
- **Explain why this enhancement would be useful**
- **List alternatives** you've considered
- **Include mockups or examples** if applicable

### Your First Code Contribution

Unsure where to begin? Look for issues labeled:
- `good first issue` - Simple issues for beginners
- `help wanted` - Issues that need attention
- `documentation` - Improvements to docs

### Pull Requests

We actively welcome your pull requests!

1. Fork the repo and create your branch from `main`
2. If you've added code, add tests if applicable
3. Ensure the code follows existing style guidelines
4. Update documentation as needed
5. Write a clear commit message
6. Issue the pull request

## 🛠 Development Setup

### Prerequisites

- .NET 8.0 SDK
- Visual Studio 2022 (recommended) or VS Code
- SQL Server 2019+
- Git

### Setup Steps

```bash
# Clone your fork
git clone https://github.com/1hadii/HostelManagementSystem.git
cd HostelManagementSystem


# Create a feature branch
git checkout -b feature/amazing-feature

# Install dependencies
dotnet restore

# Set up database
# Follow instructions in DATABASE_SETUP.md

# Build the project
dotnet build

# Run the application
dotnet run
```

### Running Tests

```bash
# Run all tests
dotnet test

# Run specific test
dotnet test --filter "TestName"
```

## 🔄 Pull Request Process

### Before Submitting

- [ ] Code builds without errors
- [ ] All tests pass
- [ ] Code follows style guidelines
- [ ] Documentation updated
- [ ] Self-review completed
- [ ] Comments added for complex code

### Submission Process

1. **Update your fork:**
```bash
git fetch upstream
git rebase upstream/main
```

2. **Push to your fork:**
```bash
git push origin feature/amazing-feature
```

3. **Create Pull Request:**
   - Go to your fork on GitHub
   - Click "New Pull Request"
   - Select your feature branch
   - Fill in the PR template
   - Submit

### PR Template

```markdown
## Description
Brief description of changes

## Type of Change
- [ ] Bug fix
- [ ] New feature
- [ ] Breaking change
- [ ] Documentation update

## Changes Made
- Change 1
- Change 2
- Change 3

## Testing
How has this been tested?

## Screenshots (if applicable)
Add screenshots here

## Checklist
- [ ] Code follows style guidelines
- [ ] Self-reviewed
- [ ] Commented complex code
- [ ] Documentation updated
- [ ] No new warnings
- [ ] Tests added/updated
- [ ] Tests pass
```

### Review Process

1. At least one maintainer will review your PR
2. Address any requested changes
3. Once approved, a maintainer will merge

## 📝 Coding Guidelines

### C# Style Guide

#### Naming Conventions

```csharp
// Classes, Methods, Properties - PascalCase
public class StudentManager
{
    public string StudentName { get; set; }
    
    public void AddStudent() { }
}

// Private fields - camelCase with underscore
private string _connectionString;
private int _studentCount;

// Local variables, parameters - camelCase
public void ProcessStudent(int studentId)
{
    var studentName = GetStudentName(studentId);
}

// Constants - PascalCase
public const int MaxCapacity = 100;
```

#### Code Organization

```csharp
// Order of members:
// 1. Constants
// 2. Fields
// 3. Properties
// 4. Constructors
// 5. Methods
// 6. Events

public class Example
{
    // Constants
    public const string DefaultRole = "Student";
    
    // Fields
    private readonly SqlConnection _connection;
    private int _count;
    
    // Properties
    public string Name { get; set; }
    
    // Constructors
    public Example()
    {
        // Initialize
    }
    
    // Methods
    public void DoSomething()
    {
        // Implementation
    }
    
    // Events
    public event EventHandler SomethingHappened;
}
```

#### Comments and Documentation

```csharp
/// <summary>
/// Adds a new student to the database
/// </summary>
/// <param name="student">The student object to add</param>
/// <returns>True if successful, false otherwise</returns>
/// <exception cref="ArgumentNullException">Thrown when student is null</exception>
public bool AddStudent(Student student)
{
    if (student == null)
        throw new ArgumentNullException(nameof(student));
        
    // Complex logic should be commented
    // This validates room availability before assignment
    if (!IsRoomAvailable(student.AssignedRoom))
    {
        return false;
    }
    
    // Implementation
    return true;
}
```

#### Exception Handling

```csharp
// Good
try
{
    SaveStudent(student);
}
catch (SqlException ex)
{
    // Log the error
    Logger.LogError("Database error while saving student", ex);
    
    // Show user-friendly message
    MessageBox.Show("Unable to save student. Please try again.");
}
catch (Exception ex)
{
    // Catch unexpected errors
    Logger.LogError("Unexpected error", ex);
    throw; // Re-throw if cannot handle
}
```

### XAML Style Guide

```xml
<!-- Good formatting -->
<Button 
    Content="Save"
    Width="100"
    Height="35"
    Style="{StaticResource MaterialDesignRaisedButton}"
    Click="SaveButton_Click"
    Margin="10" />

<!-- Use meaningful names -->
<TextBox 
    x:Name="StudentNameTextBox"
    materialDesign:HintAssist.Hint="Student Name" />

<!-- Organize properties logically -->
<!-- 1. Name (x:Name)
     2. Content/Text
     3. Dimensions (Width, Height)
     4. Positioning (Margin, Padding)
     5. Styling
     6. Events -->
```

### Database Guidelines

```sql
-- Use consistent naming
-- Tables: PascalCase plural (Students, Rooms)
-- Columns: PascalCase (StudentName, DateOfBirth)
-- Stored procedures: sp_VerbNoun (sp_GetAllStudents)

-- Always use schema
CREATE PROCEDURE dbo.sp_GetStudent
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Id,
        Name,
        Contact
    FROM dbo.Students
    WHERE Id = @Id;
END;
```

## 📋 Commit Message Guidelines

### Format

```
<type>(<scope>): <subject>

<body>

<footer>
```

### Type

- **feat:** New feature
- **fix:** Bug fix
- **docs:** Documentation only
- **style:** Formatting, missing semicolons, etc.
- **refactor:** Code change that neither fixes a bug nor adds a feature
- **test:** Adding missing tests
- **chore:** Maintain

### Examples

```
feat(student): add bulk student import functionality

- Added CSV file import
- Added data validation
- Added progress indicator

Closes #123
```

```
fix(attendance): resolve date picker crash on empty selection

The date picker was crashing when user cleared the selection.
Added null check before processing the date.

Fixes #456
```

```
docs(readme): update database setup instructions

- Added troubleshooting section
- Clarified connection string examples
- Added screenshots
```

## 📂 Project Structure

```
HostelManagementSystem/
├── Models/          # Data models
├── Pages/           # UI pages
├── Services/        # Business logic
├── Windows/         # Window definitions
├── Images/          # Resources
└── Database/        # SQL scripts
```

### Adding New Features

1. **Model:** Create/update model in `Models/`
2. **Database:** Add table/stored procedures
3. **Service:** Add business logic in `Services/`
4. **UI:** Create page in `Pages/`
5. **Tests:** Add unit tests
6. **Documentation:** Update relevant docs

## 🎯 Areas Needing Contribution

### High Priority
- [ ] Password hashing implementation
- [ ] Input validation improvements
- [ ] Error handling enhancement
- [ ] Unit test coverage
- [ ] Performance optimization

### Medium Priority
- [ ] Export to Excel functionality
- [ ] Advanced reporting
- [ ] Email notifications
- [ ] Backup/restore utilities
- [ ] Dark theme

### Documentation
- [ ] API documentation
- [ ] Video tutorials
- [ ] Code examples
- [ ] Translation to other languages

## 💬 Questions?

- Open an issue with the `question` label
- Check existing discussions
- Review documentation

## 🙏 Recognition

Contributors will be recognized in:
- README.md Contributors section
- Release notes
- Project website (if applicable)

Thank you for contributing! 🎉
