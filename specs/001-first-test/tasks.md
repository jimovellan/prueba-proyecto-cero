---
description: "Implementation task list for architecture validation testing feature"
---

# Tasks: Crear Test de Validación de Arquitectura en Capas

**Input**: Design documents from `/specs/001-first-test/`
**Branch**: `001-first-test`
**Specification**: [spec.md](./spec.md)
**Plan**: [plan.md](./plan.md)
**Data Model**: [data-model.md](./data-model.md)
**Contracts**: [contracts/architecture-validator.contract.md](./contracts/architecture-validator.contract.md)

---

## Format Guide

- **[P]**: Task can run in parallel (different files, no blocking dependencies)
- **[US#]**: Task belongs to specific User Story (US1, US2, US3)
- Include exact file paths in each description

---

## Phase 1: Setup (Project Initialization)

**Purpose**: Initialize test project and basic infrastructure for architecture validation

- [x] T001 Create ArchitectureTests.cs in test/PruebaProyecto.IntegrationTest/ArchitectureTests.cs with test class skeleton
- [x] T002 [P] Add xUnit [Trait] attributes for test categorization in test/PruebaProyecto.IntegrationTest/ArchitectureTests.cs
- [x] T003 [P] Create ArchitectureValidator.cs namespace and basic class in test/PruebaProyecto.IntegrationTest/Architecture/ArchitectureValidator.cs
- [x] T004 [P] Create data classes folder structure in test/PruebaProyecto.IntegrationTest/Architecture/Models/

---

## Phase 2: Foundational (Core Validator Component)

**Purpose**: Build the ArchitectureValidator component that will be used by all user stories

**⚠️ CRITICAL**: This phase MUST complete before any user story validation can work

### Foundation Data Classes (Create Models)

- [x] T005 [P] Create ArchitectureRule.cs in test/PruebaProyecto.IntegrationTest/Architecture/Models/ArchitectureRule.cs with properties: RuleName, Description, AppliedToProjects[], ForbiddenTargets[], ReferenceDocumentation, Rationale
- [x] T006 [P] Create ProjectReference.cs in test/PruebaProyecto.IntegrationTest/Architecture/Models/ProjectReference.cs with properties: SourceProjectName, SourceProjectFile, TargetProjectName, TargetProjectFile, ReferencePath, IsValid, ValidationError
- [x] T007 [P] Create ArchitectureViolation.cs in test/PruebaProyecto.IntegrationTest/Architecture/Models/ArchitectureViolation.cs with properties: ViolatedRuleName, SourceProject, ForbiddenReference, CsprojPath, LineNumber, Reason, SuggestedFix
- [x] T008 [P] Create ProjectDependencyValidation.cs in test/PruebaProyecto.IntegrationTest/Architecture/Models/ProjectDependencyValidation.cs with properties: ProjectFile, ProjectName, ValidatedAt, AllReferences[], Violations[], IsCompliant, DiagnosticsMessage
- [x] T009 [P] Create ArchitectureTestResult.cs in test/PruebaProyecto.IntegrationTest/Architecture/Models/ArchitectureTestResult.cs with properties: TotalRulesValidated, TotalProjectsValidated, ViolationsFound, Violations[], AllTestsPassed, ExecutionTime and methods: GetFailureMessage(), GetSummaryMessage()

### Foundation Validator Methods

- [x] T010 Create ArchitectureValidationException.cs in test/PruebaProyecto.IntegrationTest/Architecture/ArchitectureValidationException.cs extending Exception
- [x] T011 Implement CsprojParser helper class in test/PruebaProyecto.IntegrationTest/Architecture/Helpers/CsprojParser.cs with method: LoadProjectReferences(string csprojPath): ProjectReference[]
- [x] T012 Implement XPath query for ProjectReference parsing in CsprojParser.cs using System.Xml.XPath with XPath: //ProjectReference/@Include
- [x] T013 Implement ArchitectureValidator.ValidateSolution() method in test/PruebaProyecto.IntegrationTest/Architecture/ArchitectureValidator.cs accepting string solutionPath parameter
- [x] T014 Implement ArchitectureValidator.ValidateProject() method in test/PruebaProyecto.IntegrationTest/Architecture/ArchitectureValidator.cs accepting string projectPath and ArchitectureRule rule parameters
- [x] T015 Implement rule validation logic in ArchitectureValidator.cs checking if SourceProjectName is in AppliedToProjects and TargetProjectName is in ForbiddenTargets
- [x] T016 Implement error message formatting in ArchitectureViolation.cs with structured format including rule name, source, file, line, reason, fix, and documentation link

**Checkpoint**: ArchitectureValidator is ready - user story tests can now run

---

## Phase 3: User Story 1 - Domain Layer Isolation (Priority: P1) 🎯

**Goal**: Validate that Domain project never references Infrastructure - strict layer boundary enforcement

**Independent Test**: Can be fully tested by running `dotnet test --filter "Domain_Should_Not_Reference_Infrastructure"` - validates P1 requirement independently

### Contract Tests for User Story 1 (TDD: Write Test First, Then Implementation)

- [x] T017 [P] [US1] Create test method Domain_Should_Not_Reference_Infrastructure in test/PruebaProyecto.IntegrationTest/ArchitectureTests.cs with [Fact] attribute and [Trait("Category", "Architecture")]
- [x] T018 [P] [US1] Create test method Domain_With_Infrastructure_Reference_Should_Fail in test/PruebaProyecto.IntegrationTest/ArchitectureTests.cs to verify test detects violations
- [x] T019 [US1] Write assertion in T017 that validates Domain has no Infrastructure ProjectReference using Assert.True(validation.IsCompliant, validation.DiagnosticsMessage)
- [x] T020 [US1] Write assertion in T018 that mock violation detection fails with clear error message

### Implementation for User Story 1

- [x] T021 [US1] Define Domain_NoInfrastructure_Rule in test/PruebaProyecto.IntegrationTest/ArchitectureTests.cs with: RuleName="Domain.NoInfrastructure", AppliedToProjects=["Domain"], ForbiddenTargets=["Infrastructure"]
- [x] T022 [US1] Locate Domain .csproj file path in test method: src/PruebaProyecto.Domain/PruebaProyecto.Domain.csproj
- [x] T023 [US1] Call ArchitectureValidator.ValidateProject() in test with Domain .csproj and rule from T021
- [x] T024 [US1] Verify Domain .csproj has no ProjectReference Include="*Infrastructure*" by manual inspection in src/PruebaProyecto.Domain/PruebaProyecto.Domain.csproj
- [x] T025 [US1] Execute test: `dotnet test --filter "Domain_Should_Not_Reference_Infrastructure"` and verify PASS

**Checkpoint**: At this point, User Story 1 (Domain validation) is complete and independently testable

---

## Phase 4: User Story 2 - Application Layer Isolation (Priority: P1)

**Goal**: Validate that Application project never references Infrastructure - prevents business logic from coupling to implementation details

**Independent Test**: Can be fully tested by running `dotnet test --filter "Application_Should_Not_Reference_Infrastructure"` - validates P1 requirement independently

### Contract Tests for User Story 2 (TDD: Write Test First)

- [x] T026 [P] [US2] Create test method Application_Should_Not_Reference_Infrastructure in test/PruebaProyecto.IntegrationTest/ArchitectureTests.cs with [Fact] attribute and [Trait("Category", "Architecture")]
- [x] T027 [P] [US2] Create test method Application_With_Infrastructure_Reference_Should_Fail in test/PruebaProyecto.IntegrationTest/ArchitectureTests.cs to verify test detects violations
- [x] T028 [US2] Write assertion in T026 that validates Application has no Infrastructure ProjectReference using Assert.True(validation.IsCompliant, validation.DiagnosticsMessage)
- [x] T029 [US2] Write assertion in T027 that expects failure with clear error message about Application violating architecture

### Implementation for User Story 2

- [x] T030 [US2] Define Application_NoInfrastructure_Rule in test/PruebaProyecto.IntegrationTest/ArchitectureTests.cs with: RuleName="Application.NoInfrastructure", AppliedToProjects=["Application"], ForbiddenTargets=["Infrastructure"]
- [x] T031 [US2] Locate Application .csproj file path in test method: src/PruebaProyecto.Application/PruebaProyecto.Application.csproj
- [x] T032 [US2] Call ArchitectureValidator.ValidateProject() in test with Application .csproj and rule from T030
- [x] T033 [US2] Verify Application .csproj has no ProjectReference Include="*Infrastructure*" by manual inspection in src/PruebaProyecto.Application/PruebaProyecto.Application.csproj
- [x] T034 [US2] Verify Application MAY reference Domain by checking src/PruebaProyecto.Application/PruebaProyecto.Application.csproj for ProjectReference Include="*Domain*"
- [x] T035 [US2] Execute test: `dotnet test --filter "Application_Should_Not_Reference_Infrastructure"` and verify PASS

**Checkpoint**: At this point, User Stories 1 AND 2 are complete and can be validated independently

---

## Phase 5: User Story 3 - CI/CD Pipeline Integration (Priority: P2)

**Goal**: Integrate architecture tests into CI/CD pipeline to prevent violations from being merged

**Independent Test**: Can be tested by running `dotnet test` without filters - all tests including architecture ones should execute and pass

### CI/CD Integration Tests

- [x] T036 [P] [US3] Test test filtering with: `dotnet test --filter "Category=Architecture"` in terminal and verify only architecture tests run (T017, T026, etc.)
- [x] T037 [P] [US3] Test full test suite with: `dotnet test` in terminal and verify architecture tests run alongside other tests
- [x] T038 [US3] Verify xUnit test output format is clear showing architecture test pass/fail status with violation details
- [x] T039 [US3] Document test execution in quickstart.md showing how to run: `dotnet test --filter "Category=Architecture"`
- [x] T040 [US3] Create GitHub Actions example script (if applicable) in .github/workflows/architecture-validation.yml showing architecture test execution step

### Documentation for User Story 3

- [x] T041 [US3] Update DEVELOPMENT_GUIDE.md with section: "Architecture Validation Tests" referencing specs/001-first-test/quickstart.md
- [x] T042 [US3] Update DEVELOPMENT_GUIDE.md section with: "How violations are reported" showing example error message format
- [x] T043 [US3] Add link to quickstart.md in specs/001-first-test/quickstart.md from test failure output
- [x] T044 [US3] Create .github/ARCHITECTURE_POLICY.md documenting: "All solution changes must pass `dotnet test --filter Category=Architecture`"

**Checkpoint**: Architecture tests are integrated into pipeline and documented for team

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Finalize feature with quality assurance, documentation, and refactoring

- [x] T045 [P] Run all architecture tests with: `dotnet test --filter "Category=Architecture"` and verify all 6 tests pass (T017, T018, T026, T027 + others)
- [x] T046 [P] Run full test suite with: `dotnet test` and verify no test failures introduced
- [x] T047 [P] Refactor ArchitectureValidator.cs for clarity: remove duplicated code in ValidateSolution() and ValidateProject()
- [x] T048 [P] Refactor error messages in ArchitectureViolation.cs to ensure consistency and clarity across all violation types
- [x] T049 Code review checklist: Verify all [Trait("Category", "Architecture")] attributes are present in ArchitectureTests.cs
- [x] T050 Execute quickstart.md validation: Run all examples from quickstart.md/Quick Start section and verify they work
- [x] T051 Performance validation: Measure execution time of `dotnet test --filter "Category=Architecture"` and verify < 2 seconds requirement met
- [x] T052 Documentation review: Verify all links in spec.md, plan.md, quickstart.md are correct and reference files exist
- [x] T053 Git commit all implementation with message: "feat: implement architecture validation tests (001-first-test) - Domain and Application layer isolation enforcement"

---

## Dependencies & Execution Map

```
Phase 1: Setup (T001-T004) [Foundation]
    ↓
Phase 2: Foundational (T005-T016) [BLOCKS all stories - MUST COMPLETE]
    ↓
    ├─ Phase 3: US1 (T017-T025) [P1 - Domain Validation]
    ├─ Phase 4: US2 (T026-T035) [P1 - Application Validation]  ← Can run parallel
    └─ Phase 5: US3 (T036-T044) [P2 - CI/CD Integration]
    ↓
Phase 6: Polish (T045-T053) [Final Quality]
```

---

## Parallel Execution Examples

### Option 1: Strict Sequential (Single Developer)
```
1. Complete T001-T004 (Setup)
2. Complete T005-T016 (Foundational)
3. Complete T017-T025 (US1) → STOP and validate
4. Complete T026-T035 (US2) → STOP and validate
5. Complete T036-T044 (US3) → STOP and validate
6. Complete T045-T053 (Polish)

Time: Longest path (all phases sequential)
```

### Option 2: Parallel Stories (Multiple Developers)
```
Setup Phase (T001-T004) - Done together
    ↓
Foundational Phase (T005-T016) - Done together [CRITICAL]
    ↓
Developer A: T017-T025 (US1)
Developer B: T026-T035 (US2)      ← Run in parallel
Developer C: T036-T044 (US3)
    ↓
Polish Phase (T045-T053) - Done together

Time: Sequential of Setup+Foundational + Max(US1, US2, US3) + Polish
```

### Option 3: Parallel Everything Inside Phase 2
```
Setup: T001-T004 (sequential, quick)
    ↓
Foundational Models (Parallel):
  - T005: ArchitectureRule
  - T006: ProjectReference      ← All in parallel (different files)
  - T007: ArchitectureViolation
  - T008: ProjectDependencyValidation
  - T009: ArchitectureTestResult
    ↓
Foundational Validator (Sequential, builds on models):
  - T010 → T011 → T012 → T013 → T014 → T015 → T016
    ↓
Stories (Parallel):
  - US1 tests + implementation (T017-T025)
  - US2 tests + implementation (T026-T035)  ← All parallel
  - US3 integration (T036-T044)
    ↓
Polish: T045-T053
```

---

## MVP Scope: User Story 1 Only

If you want to deliver an MVP (Minimum Viable Product):

1. **Complete Phase 1**: Setup (T001-T004) ✓
2. **Complete Phase 2**: Foundational (T005-T016) ✓
3. **Complete Phase 3**: US1 Domain Validation (T017-T025) ✓
4. **Deploy/Demo**: Developers can now validate Domain layer isolation
5. **Stop here** - US1 delivers full value as MVP

Then add:
- **Phase 4**: US2 Application Validation extends to Application layer
- **Phase 5**: US3 CI/CD integration automates enforcement
- **Phase 6**: Polish makes it production ready

---

## Checkpoint Validation

### After Phase 1 (Setup)
- [ ] ArchitectureTests.cs file exists and compiles
- [ ] xUnit test class with [Trait] attributes is ready

### After Phase 2 (Foundational)
- [ ] All 5 data model classes created (ArchitectureRule, ProjectReference, etc.)
- [ ] ArchitectureValidator.ValidateSolution() and ValidateProject() methods exist
- [ ] Can parse .csproj files and extract ProjectReferences

### After Phase 3 (US1)
- [ ] Domain_Should_Not_Reference_Infrastructure test PASSES
- [ ] Test correctly validates Domain has no Infrastructure reference
- [ ] Error message is clear if violation found

### After Phase 4 (US2)
- [ ] Application_Should_Not_Reference_Infrastructure test PASSES
- [ ] Test correctly validates Application has no Infrastructure reference
- [ ] Both US1 and US2 tests pass together

### After Phase 5 (US3)
- [ ] `dotnet test --filter "Category=Architecture"` runs all 6 architecture tests
- [ ] `dotnet test` runs all tests including architecture tests
- [ ] Documentation updated with how to run and interpret results

### After Phase 6 (Polish)
- [ ] All 53 tasks complete
- [ ] `dotnet test --filter "Category=Architecture"` runs in < 2 seconds
- [ ] All tests pass
- [ ] Code reviewed and committed
- [ ] Feature ready for production

---

## Notes

- **[P] markers**: Different files, parallelizable tasks
- **[US#] markers**: Task belongs to specific user story for traceability
- **TDD approach**: Tests written and failing BEFORE implementation (T017-T020 before T021-T025)
- **Commit strategy**: After each task or logical group (every 3-4 tasks)
- **Validation**: Stop at checkpoints to independently test story before moving forward
- **Dependencies**: Phase 2 MUST complete fully before any user story can proceed
- **Performance**: Target < 2 seconds for full architecture test validation
- **Independence**: Each user story should be independently testable and deployable
