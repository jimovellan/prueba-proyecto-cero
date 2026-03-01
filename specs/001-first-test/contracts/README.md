# Interface Contracts

**Purpose**: Define the public interfaces and data contracts that the Architecture Validation feature exposes to test code and other components.

## What Are Contracts?

Contracts specify the "rules of engagement" between components:
- **What methods exist** and what they do
- **What parameters** they accept  
- **What data structures** they return
- **What errors** they throw
- **Performance guarantees** they provide

## Files in This Directory

### `architecture-validator.contract.md`

Defines the public API of the `ArchitectureValidator` component:
- Method signatures for `ValidateSolution()` and `ValidateProject()`
- Data classes: `ArchitectureRule`, `ArchitectureTestResult`, `ArchitectureViolation`, `ProjectDependencyValidation`
- Exception types
- Error message format

**Use this contract when**:
- Writing tests that call `ArchitectureValidator`
- Implementing the validator component itself
- Documenting expected behavior for other developers

---

## How to Read a Contract

Each contract has these sections:

1. **Overview** - What the component does
2. **Public Interface** - Methods/classes exposed to callers
3. **Parameters & Returns** - Function signatures with documentation
4. **Exceptions** - What errors can be thrown
5. **Data Contracts** - Classes/structs with all properties
6. **Validation Rules** - Constraints that must hold
7. **Performance Contract** - Speed guarantees
8. **Error Messages Format** - How errors are reported
9. **Usage Example** - Complete working code sample

---

## Contract vs. Implementation

**Contract** (this folder):
```
Specifies: "What the code MUST do, what errors are possible, what performance is guaranteed"
Status: PRESCRIPTIVE - defines requirements
```

**Implementation** (test/ folder):
```
Implements: The actual C# code that fulfills the contract
Status: DESCRIPTIVE - provides the implementation
```

---

## Key Points for Developers

### ✅ DO

- Implement code that fulfills every requirement in the contract
- Throw the exceptions specified in the contract  
- Return data with all properties shown
- Meet the performance guarantees (< 2 seconds)
- Format error messages exactly as specified

### ❌ DON'T

- Add extra parameters to methods (breaks existing tests)
- Return different data types (breaks contract)
- Silently ignore errors (throw exceptions instead)
- Exceed performance limits
- Change error message format without updating spec

---

## Example: Implementing the Contract

If you're implementing `ArchitectureValidator.ValidateSolution()`, you MUST:

```csharp
// ✅ DO: Match the signature exactly
public static ArchitectureTestResult ValidateSolution(string solutionPath)
{
    // ✅ DO: Validate input
    if (string.IsNullOrWhiteSpace(solutionPath))
        throw new ArgumentException("solutionPath cannot be null");
    
    // ✅ DO: Throw specified exceptions
    if (!File.Exists(solutionPath))
        throw new FileNotFoundException($"Solution not found: {solutionPath}");
    
    // ✅ DO: Return specified type
    try {
        // ... actual validation logic
        return new ArchitectureTestResult { ... };
    }
    catch (XmlException ex) {
        // ✅ DO: Wrap in specified exception type
        throw new ArchitectureValidationException(
            $"Invalid .sln file: {solutionPath}", 
            ex
        );
    }
}

// ❌ DON'T: Change return type
// public static void ValidateSolution(string solutionPath) { }

// ❌ DON'T: Silently fail
// if (!File.Exists(solutionPath)) return null;
```

---

## Versioning Contracts

If you need to modify a contract:

1. **Document the change** with rationale
2. **Update the contract file** with new version
3. **Update all implementations** to match
4. **Update all tests** that depend on the contract
5. **Commit with clear message**: `refactor: Update {component} contract - {reason}`

Example of bad breaking change:
```
// OLD: ArchitectureValidator.ValidateSolution(string solutionPath)
// NEW: ArchitectureValidator.ValidateSolution() // removes parameter

// ❌ This breaks ANY code calling ValidateSolution("PruebaProyecto.sln")
```

Better approach:
```csharp
// Add new overload instead of replacing
public static ArchitectureTestResult ValidateSolution(string solutionPath)
public static ArchitectureTestResult ValidateSolution() // uses current directory
```

---

## Relationship to other specs

- **spec.md**: User requirements (what feature SHOULD do)
- **contracts/**: API specification (what code MUST provide)
- **data-model.md**: Data structures (what entities MUST exist)
- **quickstart.md**: How to USE contracts from test code
- **implementation code**: Actual C# classes

Chain of truth:
```
spec → requirements
  ↓
contracts → how code exposes requirements  
  ↓
implementation → actual code fulfilling contracts
  ↓
tests → verify contracts are fulfilled
```

---

## Finding Issues with Contracts

If you find a contract:
- Is impossible to implement
- Has conflicting requirements  
- Doesn't match implementation
- Has performance issues

Raise a discussion in the feature to clarify or update the contract BEFORE implementing.
