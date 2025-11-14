# Next Steps

## Overview

The transformation appears to be successful with no build errors reported across any of the projects in your solution. All five projects (Bookstore.Data, Bookstore.Domain.Tests, Bookstore.Cdk, Bookstore.Web, and Bookstore.Domain) have compiled without issues.

## Validation Steps

### 1. Verify Project Configuration

Review the following for each project:

- Confirm that all projects target an appropriate .NET version (preferably .NET 6, 7, or 8)
- Check `*.csproj` files to ensure package references have been updated to cross-platform compatible versions
- Validate that any Windows-specific dependencies have been replaced or removed

### 2. Run Unit Tests

Execute your test suite to ensure functionality remains intact:

```bash
dotnet test Bookstore.Domain.Tests/Bookstore.Domain.Tests.csproj
```

Review test results and investigate any failures. Pay particular attention to:

- Date/time handling differences across platforms
- File path separators (backslash vs forward slash)
- Case-sensitive file system operations
- Culture-specific string formatting

### 3. Test on Target Platforms

Build and run the application on each target platform:

**Linux:**
```bash
dotnet build
dotnet run --project Bookstore.Web/Bookstore.Web.csproj
```

**macOS:**
```bash
dotnet build
dotnet run --project Bookstore.Web/Bookstore.Web.csproj
```

**Windows:**
```bash
dotnet build
dotnet run --project Bookstore.Web/Bookstore.Web.csproj
```

### 4. Validate Data Access Layer

Test the Bookstore.Data project functionality:

- Verify database connection strings work across platforms
- Confirm Entity Framework migrations (if applicable) execute correctly
- Test CRUD operations against your data store
- Validate that file paths for any local database files use platform-agnostic methods

### 5. Review Configuration Files

Check configuration files for platform-specific issues:

- Examine `appsettings.json` and environment-specific variants
- Ensure connection strings use appropriate formats
- Verify file paths use `Path.Combine()` or equivalent cross-platform methods
- Confirm environment variables are accessed correctly

### 6. Test AWS CDK Infrastructure (Bookstore.Cdk)

If you're using AWS CDK for infrastructure:

```bash
cd Bookstore.Cdk
dotnet build
cdk synth
```

Verify that the CDK stack synthesizes correctly and review the generated CloudFormation template for any issues.

### 7. Functional Testing

Perform end-to-end testing of your web application:

- Test all major user workflows
- Verify authentication and authorization mechanisms
- Validate form submissions and data validation
- Test file uploads/downloads if applicable
- Check logging functionality

### 8. Performance Baseline

Establish performance baselines on your target platform(s):

- Measure application startup time
- Monitor memory consumption
- Test response times for key endpoints
- Compare against legacy application metrics if available

## Common Issues to Watch For

Even with a clean build, runtime issues may occur:

- **Path handling**: Verify all file system operations use `Path.Combine()` and platform-agnostic path methods
- **Line endings**: Check that text file operations handle both CRLF and LF appropriately
- **Case sensitivity**: Linux/macOS file systems are typically case-sensitive; ensure file references match exactly
- **Registry access**: Remove or replace any Windows Registry dependencies
- **Native libraries**: Ensure any P/Invoke calls or native dependencies have cross-platform equivalents

## Deployment Preparation

### 1. Create Publish Profiles

Generate platform-specific publish profiles:

```bash
# Self-contained Linux x64
dotnet publish Bookstore.Web/Bookstore.Web.csproj -c Release -r linux-x64 --self-contained

# Self-contained macOS x64
dotnet publish Bookstore.Web/Bookstore.Web.csproj -c Release -r osx-x64 --self-contained

# Framework-dependent (requires .NET runtime installed)
dotnet publish Bookstore.Web/Bookstore.Web.csproj -c Release
```

### 2. Validate Published Output

Test the published application:

- Run the published executable or DLL
- Verify all required files are included in the publish output
- Confirm configuration files are properly copied
- Check that static assets (CSS, JavaScript, images) are present

### 3. Update Deployment Documentation

Document the new deployment process:

- Required .NET runtime version
- Platform-specific installation steps
- Configuration file locations and formats
- Environment variable requirements
- Database migration procedures

### 4. Deploy to Test Environment

Deploy the migrated application to a test environment that mirrors your production platform:

- Follow your standard deployment procedures using the new artifacts
- Execute smoke tests to verify basic functionality
- Monitor application logs for warnings or errors
- Validate external service integrations

### 5. Monitoring and Observability

Ensure monitoring is configured:

- Verify logging frameworks are capturing events correctly
- Confirm error tracking services are receiving exceptions
- Test health check endpoints
- Validate metrics collection

## Final Verification Checklist

- [ ] All projects build without errors and warnings
- [ ] Unit tests pass with 100% of previous coverage
- [ ] Application runs successfully on all target platforms
- [ ] Data access operations function correctly
- [ ] Configuration management works across environments
- [ ] CDK infrastructure synthesizes and deploys successfully
- [ ] Performance meets or exceeds legacy application
- [ ] Documentation updated for new deployment process
- [ ] Test environment deployment successful
- [ ] Monitoring and logging operational

Once all items are verified, you can proceed with production deployment using your standard change management process.