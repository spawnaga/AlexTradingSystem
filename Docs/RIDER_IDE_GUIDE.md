# JetBrains Rider IDE Quick Guide

## Getting Started

### Solution Structure

```
Solution Explorer (Left Panel)
├── Solution 'AlexTradingSystem'
│   └── AlexTradingSystem (Project)
│       ├── Dependencies
│       │   ├── Frameworks (net8.0-windows)
│       │   └── Packages (NuGet)
│       ├── ViewModels/
│       ├── Views/
│       ├── Models/
│       ├── Services/
│       ├── App.xaml
│       └── MainWindow.xaml
```

## Essential Keyboard Shortcuts

### Running & Debugging

| Shortcut | Action |
|----------|--------|
| `F5` | Start Debugging |
| `Ctrl+F5` | Run Without Debugging |
| `Shift+F5` | Stop Debugging |
| `F9` | Toggle Breakpoint |
| `F10` | Step Over |
| `F11` | Step Into |
| `Shift+F11` | Step Out |
| `Ctrl+Shift+F9` | Delete All Breakpoints |

### Navigation

| Shortcut | Action |
|----------|--------|
| `Ctrl+Click` | Go to Definition |
| `Ctrl+B` | Go to Declaration |
| `Ctrl+Shift+T` | Go to File |
| `Ctrl+T` | Go to Everything |
| `Ctrl+G` | Go to Line |
| `Alt+Down/Up` | Next/Previous Method |
| `Ctrl+F12` | Go to Implementation |
| `Ctrl+-` | Navigate Back |
| `Ctrl+Shift+-` | Navigate Forward |
| `F12` | Go to Declaration |

### Editing

| Shortcut | Action |
|----------|--------|
| `Ctrl+Space` | Basic Completion |
| `Ctrl+Shift+Space` | Smart Completion |
| `Alt+Enter` | Show Actions (Quick Fix) |
| `Ctrl+.` | Show Actions (Alternative) |
| `Ctrl+D` | Duplicate Line |
| `Ctrl+Y` | Delete Line |
| `Ctrl+/` | Comment/Uncomment |
| `Ctrl+Shift+/` | Block Comment |
| `Ctrl+Alt+L` | Reformat Code |
| `Ctrl+Shift+Enter` | Complete Statement |
| `Alt+Insert` | Generate Code |
| `Ctrl+Alt+V` | Extract Variable |
| `Ctrl+Alt+M` | Extract Method |
| `F2` | Rename |

### Search

| Shortcut | Action |
|----------|--------|
| `Ctrl+F` | Find in File |
| `Ctrl+H` | Replace in File |
| `Ctrl+Shift+F` | Find in Path (All Files) |
| `Ctrl+Shift+H` | Replace in Path |
| `F3` | Find Next |
| `Shift+F3` | Find Previous |
| `Ctrl+Shift+A` | Find Action |

### Building

| Shortcut | Action |
|----------|--------|
| `Ctrl+Shift+B` | Build Solution |
| `Ctrl+B` | Build Project |
| `Ctrl+Alt+F9` | Clean Solution |

## Tool Windows

Access via **View → Tool Windows** or shortcuts:

| Window | Shortcut | Use |
|--------|----------|-----|
| Solution Explorer | `Alt+1` | Project files |
| Terminal | `Alt+F12` | Command line |
| Git | `Alt+9` | Version control |
| NuGet | `Alt+8` | Package manager |
| TODO | - | Find TODOs |
| Problems | `Alt+6` | Errors/Warnings |
| Run | `Alt+4` | Output window |
| Debug | `Alt+5` | Debug windows |

## Debugging Features

### Breakpoints

1. **Set Breakpoint**: Click in left margin or press `F9`
2. **Conditional Breakpoint**: Right-click breakpoint → Add Condition
3. **Log Breakpoint**: Right-click → Log message (doesn't stop)

### Debug Windows (During Debug Session)

- **Locals**: Variables in current scope
- **Watch**: Custom expressions to monitor
- **Call Stack**: How you got here
- **Immediate**: Execute code on the fly (type expressions)
- **Threads**: All running threads

### Debug Tips

```csharp
// Add this to watch window to see formatted:
myList.Count
myObject.ToString()
DateTime.Now

// Immediate window examples:
? myVariable          // Print value
myVariable = 5        // Change value
MyMethod()            // Call method
```

## Code Generation

### Alt+Insert (Generate Menu)

Inside a class, press `Alt+Insert` to:
- Generate Constructor
- Generate Properties
- Override Methods
- Implement Interface
- Generate Equality Members

### Live Templates

Type abbreviation and press `Tab`:

| Abbreviation | Generates |
|--------------|-----------|
| `prop` | Property |
| `ctor` | Constructor |
| `for` | For loop |
| `foreach` | Foreach loop |
| `if` | If statement |
| `try` | Try-catch block |
| `cw` | Console.WriteLine |

## Refactoring

### Common Refactorings (Ctrl+Shift+R)

- **Rename** (`F2`): Rename symbol everywhere
- **Extract Method** (`Ctrl+Alt+M`): Create method from selection
- **Extract Variable** (`Ctrl+Alt+V`): Create variable from expression
- **Inline** (`Ctrl+Alt+N`): Inline variable/method
- **Move** (`F6`): Move to another file/namespace
- **Change Signature**: Modify method parameters

### Quick Actions (Alt+Enter)

Position cursor on:
- **Error/Warning**: See fixes
- **Method name**: Extract interface, make static
- **Using statement**: Remove unused, sort
- **Class name**: Move to file, extract interface

## NuGet Package Management

### Open NuGet Window
**View → Tool Windows → NuGet** or right-click Dependencies

### Common Operations

1. **Add Package**:
   - Search in NuGet window
   - Click "+" to install

2. **Update Package**:
   - Right-click package → Update

3. **Remove Package**:
   - Right-click package → Remove

### Command Line (Terminal)
```bash
# Add package
dotnet add package PackageName

# Add specific version
dotnet add package PackageName --version 1.0.0

# Remove package
dotnet remove package PackageName

# Restore packages
dotnet restore
```

## Git Integration

### Common Operations

| Action | How |
|--------|-----|
| Commit | `Ctrl+K` |
| Push | `Ctrl+Shift+K` |
| Pull | `Ctrl+T` |
| View Changes | `Alt+9` then select file |
| Blame | Right-click file → Git → Annotate |
| History | Right-click file → Git → Show History |

### Git Tool Window

- **Local Changes**: Your uncommitted changes
- **Log**: Commit history
- **Console**: Git command output

## XAML Designer

### Views

- **Design**: Visual preview
- **XAML**: Code view
- **Split**: Both (recommended)

### Tips

- Drag controls from Toolbox
- Use Document Outline (View → Tool Windows) to see hierarchy
- Double-click control to add event handler

## Code Inspection

### Viewing Issues

- **Yellow**: Warnings/Suggestions
- **Red**: Errors
- **Green**: Hints

### Navigation

- `F2`: Go to next issue
- `Shift+F2`: Go to previous issue
- `Alt+Enter`: Fix issue

### Suppressing Warnings

```csharp
// Suppress single warning
#pragma warning disable CS0168
var unused = "something";
#pragma warning restore CS0168

// Suppress with attribute
[SuppressMessage("Style", "IDE0059")]
public void Method() { }

// ReSharper disable
// ReSharper disable once UnusedVariable
var unused = "something";
```

## Useful Settings

### Access Settings
`Ctrl+Alt+S` or **File → Settings**

### Recommended Settings

1. **Editor → General → Auto Import**
   - Enable "Add unambiguous imports on the fly"

2. **Editor → Code Style → C#**
   - Configure your preferred formatting

3. **Build → Build on Save**
   - Enable if you want automatic builds

4. **Keymap**
   - Can switch to Visual Studio keymap if preferred

## Project Configuration

### Edit .csproj

Double-click the project file or right-click → Edit

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0-windows</TargetFramework>
    <UseWPF>true</UseWPF>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="PackageName" Version="1.0.0" />
  </ItemGroup>
</Project>
```

### Build Configurations

- **Debug**: Development, includes debug symbols
- **Release**: Optimized for production

Switch via dropdown in toolbar or Configuration Manager

## Troubleshooting

### Common Issues

**Build errors after changes:**
```bash
# Clean and rebuild
dotnet clean
dotnet build
```

**IntelliSense not working:**
- Invalidate Caches: File → Invalidate Caches → Invalidate and Restart

**NuGet packages not restoring:**
```bash
dotnet restore
```

**XAML designer not showing:**
- Rebuild project
- Check for XAML errors (red squiggles)

### Viewing Output

- **Build Output**: View → Tool Windows → Build
- **Application Output**: View → Tool Windows → Run
- **Debug Output**: View → Tool Windows → Debug Output

## Performance Tips

1. **Exclude folders from indexing**:
   Right-click folder → Mark Directory as → Excluded

2. **Disable unused plugins**:
   Settings → Plugins

3. **Increase memory** (if needed):
   Help → Change Memory Settings

## Quick Tips

1. **Double Shift**: Search everywhere
2. **Ctrl+E**: Recent files
3. **Ctrl+Shift+V**: Paste from clipboard history
4. **Ctrl+W**: Extend selection
5. **Ctrl+Shift+W**: Shrink selection
6. **Alt+Click**: Column selection mode
7. **Ctrl+Shift+U**: Toggle case

## Learning Resources in Rider

- **Help → Tip of the Day**: Daily tips
- **Help → Keymap Reference**: PDF of shortcuts
- **Help → Productivity Guide**: Track your usage
