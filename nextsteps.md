# Next Steps

## Overview
The transformation is nearly complete! There is only **one build error** remaining in the solution, which is a straightforward fix. Once resolved, your project will be ready for cross-platform .NET.

## 1. Fix the Remaining Build Error

### Issue: Missing SqlClient Package Reference
**Location:** `/app/Bookstore.Web/Startup/MiddlewareSetup.cs` (Line 59, Column 39)

**Error:** `The type or namespace name 'SqlClient' does not exist in the namespace 'Microsoft.Data'`

### Resolution:
Add the `Microsoft.Data.SqlClient` NuGet package to the `Bookstore.Web` project:

```bash
cd /app/Bookstore.Web
dotnet add package Microsoft.Data.SqlClient
```

**Explanation:** In .NET Framework, SQL Server connectivity was provided through `System.Data.SqlClient`. In cross-platform .NET, this has been replaced with `Microsoft.Data.SqlClient` as a separate NuGet package.

### Verify the Fix:
After adding the package, rebuild the solution:

```bash
cd /app
dotnet build
```

You should see a successful build with no errors.

---

## 2. Validate the Migration

Once the build succeeds, perform the following validation steps:

### A. Run Unit Tests
```bash
cd /app/Bookstore.Domain.Tests
dotnet test --configuration Release
```

### B. Check Project Dependencies
Verify all projects reference the correct target framework:

```bash
cd /app
dotnet list reference
```

Ensure all projects are targeting `net6.0`, `net7.0`, `net8.0`, or later (not `net48` or `netcoreapp3.1`).

### C. Review Database Connection Strings
Check your connection strings in:
- `appsettings.json`
- `appsettings.Development.json`
- Any environment-specific configuration files

Ensure they're compatible with `Microsoft.Data.SqlClient`.

---

## 3. Test the Application

### A. Local Testing
Run the web application locally:

```bash
cd /app/Bookstore.Web
dotnet run
```

Test the following functionality:
- ✅ Application starts without errors
- ✅ Database connectivity works
- ✅ All API endpoints respond correctly
- ✅ Authentication/Authorization functions properly
- ✅ Data operations (CRUD) work as expected

### B. Integration Testing
If you have integration tests, run them:

```bash
cd /app
dotnet test --filter Category=Integration
```

---

## 4. Cross-Platform Validation

Test your application on different operating systems to ensure true cross-platform compatibility:

### Windows
```powershell
dotnet run --project /app/Bookstore.Web/Bookstore.Web.csproj
```

### Linux/macOS
```bash
dotnet run --project /app/Bookstore.Web/Bookstore.Web.csproj
```

### Docker (Optional)
Create a `Dockerfile` to test containerization:

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Bookstore.Web.dll"]
```

Build and run:
```bash
docker build -t bookstore-web .
docker run -p 8080:80 bookstore-web
```

---

## 5. Modernization Opportunities

Now that your project is on modern .NET, consider these enhancements:

### A. Update to Latest .NET Version
If not already on .NET 8, update your target framework:

```xml
<TargetFramework>net8.0</TargetFramework>
```

### B. Enable Nullable Reference Types
Add to your `.csproj` files:

```xml
<Nullable>enable</Nullable>
```

### C. Review AWS CDK Stack
Since you have `Bookstore.Cdk` project, ensure your infrastructure code is updated:

```bash
cd /app/Bookstore.Cdk
dotnet build
cdk synth
```

### D. Implement Modern Patterns
- Consider migrating to **Minimal APIs** (if using traditional controllers)
- Implement **dependency injection** improvements
- Add **health checks** for monitoring
- Consider **OpenTelemetry** for observability

---

## 6. Deployment

### A. Prepare for Deployment

1. **Update CI/CD pipelines** to use modern .NET SDK
2. **Update deployment scripts** to target the new runtime
3. **Test in staging environment** before production

### B. AWS Deployment (Based on your CDK project)

```bash
cd /app/Bookstore.Cdk
cdk deploy --all
```

### C. Verify Environment Variables
Ensure all environment-specific configurations are set:
- Connection strings
- API keys
- Service endpoints
- Feature flags

---

## 7. Documentation Updates

Update the following documentation:
- ✅ `README.md` - Update setup instructions for modern .NET
- ✅ Development environment requirements (e.g., .NET 8 SDK)
- ✅ Deployment procedures
- ✅ Known issues or breaking changes

---

## 8. Post-Deployment Monitoring

After deployment, monitor:
- Application performance metrics
- Error rates and exceptions
- Database connection pool behavior
- Memory and CPU usage

---

## Summary Checklist

- [ ] Add `Microsoft.Data.SqlClient` package to `Bookstore.Web`
- [ ] Rebuild solution successfully
- [ ] Run all unit tests
- [ ] Test application locally
- [ ] Validate cross-platform compatibility
- [ ] Test on staging environment
- [ ] Update documentation
- [ ] Deploy to production
- [ ] Monitor post-deployment metrics

---

## Support Resources

- [Microsoft.Data.SqlClient Documentation](https://docs.microsoft.com/en-us/sql/connect/ado-net/introduction-microsoft-data-sqlclient-namespace)
- [.NET Migration Guide](https://docs.microsoft.com/en-us/dotnet/core/porting/)
- [AWS CDK for .NET](https://docs.aws.amazon.com/cdk/v2/guide/work-with-cdk-csharp.html)

**Congratulations!** You're one package installation away from a successful migration! 🎉