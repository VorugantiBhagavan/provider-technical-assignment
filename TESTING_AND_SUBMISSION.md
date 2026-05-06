# Testing & Submission Guide

## Prerequisites
- .NET 8.0 SDK installed
- Git installed and configured
- Postman or curl (for API testing)

---

## Step 1: Build and Run the Application

### Build the project
```powershell
cd "c:\Users\anjur\OneDrive\Documents\workspace\provider-tec\provider-technical-assignment"
dotnet build
```

Expected output: `Build succeeded in XX.Xs`

### Run the application
```powershell
dotnet run
```

Expected output:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to exit.
```

**Note**: The SQLite database (`provider.db`) will be created automatically.

---

## Step 2: Test the API

### Keep the application running in one terminal, then open a new PowerShell terminal for testing.

### Test 1: Create a Provider
```powershell
$uri = "https://localhost:7001/api/providers"
$body = @{
    name = "Dr. John Smith"
    providerType = "Individual"
    status = "Active"
    contactEmail = "john@example.com"
    contactPhone = "555-1234"
    address = "123 Main St"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri $uri -Method Post `
  -Body $body `
  -ContentType "application/json" `
  -SkipCertificateCheck

$response | ConvertTo-Json | Write-Output
```

**Expected Response** (HTTP 201):
```json
{
  "id": 1,
  "name": "Dr. John Smith",
  "providerType": "Individual",
  "status": "Active",
  "contactEmail": "john@example.com",
  ...
}
```

### Test 2: Get All Providers
```powershell
$response = Invoke-RestMethod -Uri "https://localhost:7001/api/providers" `
  -SkipCertificateCheck

$response | ConvertTo-Json | Write-Output
```

**Expected Response** (HTTP 200):
```json
[
  {
    "id": 1,
    "name": "Dr. John Smith",
    ...
  }
]
```

### Test 3: Create a Second Provider
```powershell
$uri = "https://localhost:7001/api/providers"
$body = @{
    name = "Dr. Jane Doe"
    providerType = "Individual"
    status = "Active"
    contactEmail = "jane@example.com"
    contactPhone = "555-5678"
    address = "456 Oak Ave"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri $uri -Method Post `
  -Body $body `
  -ContentType "application/json" `
  -SkipCertificateCheck

$response | ConvertTo-Json | Write-Output
```

### Test 4: Create a License for Provider 1
```powershell
$uri = "https://localhost:7001/api/licenses"
$body = @{
    providerId = 1
    licenseType = "Medical"
    licenseNumber = "LIC-001"
    status = "Active"
    issuedDate = "2023-01-01T00:00:00Z"
    expirationDate = "2025-12-31T23:59:59Z"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri $uri -Method Post `
  -Body $body `
  -ContentType "application/json" `
  -SkipCertificateCheck

$response | ConvertTo-Json | Write-Output
```

**Expected Response** (HTTP 201):
```json
{
  "id": 1,
  "providerId": 1,
  "licenseType": "Medical",
  "licenseNumber": "LIC-001",
  ...
}
```

### Test 5: Create an Expired License
```powershell
$uri = "https://localhost:7001/api/licenses"
$body = @{
    providerId = 2
    licenseType = "Professional"
    licenseNumber = "LIC-002"
    status = "Expired"
    issuedDate = "2020-01-01T00:00:00Z"
    expirationDate = "2024-01-01T23:59:59Z"
} | ConvertTo-Json

Invoke-RestMethod -Uri $uri -Method Post `
  -Body $body `
  -ContentType "application/json" `
  -SkipCertificateCheck | ConvertTo-Json | Write-Output
```

### Test 6: Get All Licenses
```powershell
Invoke-RestMethod -Uri "https://localhost:7001/api/licenses" `
  -SkipCertificateCheck | ConvertTo-Json | Write-Output
```

### Test 7: Get Licenses for Specific Provider
```powershell
Invoke-RestMethod -Uri "https://localhost:7001/api/licenses/provider/1" `
  -SkipCertificateCheck | ConvertTo-Json | Write-Output
```

### Test 8: Get Expired Licenses
```powershell
Invoke-RestMethod -Uri "https://localhost:7001/api/licenses/expired" `
  -SkipCertificateCheck | ConvertTo-Json | Write-Output
```

### Test 9: Update a Provider
```powershell
$uri = "https://localhost:7001/api/providers/1"
$body = @{
    id = 1
    name = "Dr. John Smith Jr."
    providerType = "Individual"
    status = "Inactive"
    contactEmail = "johnsmith.jr@example.com"
    contactPhone = "555-9999"
    address = "789 Elm St"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri $uri -Method Put `
  -Body $body `
  -ContentType "application/json" `
  -SkipCertificateCheck

$response | ConvertTo-Json | Write-Output
```

**Expected Response** (HTTP 200):
```json
{
  "id": 1,
  "name": "Dr. John Smith Jr.",
  "status": "Inactive",
  ...
}
```

### Test 10: Soft Delete a Provider
```powershell
$response = Invoke-RestMethod -Uri "https://localhost:7001/api/providers/1" `
  -Method Delete `
  -SkipCertificateCheck

$response | ConvertTo-Json | Write-Output
```

**Expected Response** (HTTP 200):
```json
{
  "message": "Provider soft-deleted successfully"
}
```

### Test 11: Verify Deleted Provider is Hidden
```powershell
Invoke-RestMethod -Uri "https://localhost:7001/api/providers" `
  -SkipCertificateCheck | ConvertTo-Json | Write-Output
```

**Expected**: Provider with ID 1 should NOT appear in the list.

### Test 12: Get Deleted Providers (Audit Access)
```powershell
Invoke-RestMethod -Uri "https://localhost:7001/api/providers/deleted/all" `
  -SkipCertificateCheck | ConvertTo-Json | Write-Output
```

**Expected Response** (HTTP 200):
```json
[
  {
    "id": 1,
    "name": "Dr. John Smith Jr.",
    "isDeleted": true,
    "deletedDate": "2026-05-06T12:34:56Z",
    ...
  }
]
```

### Test 13: Soft Delete a License
```powershell
Invoke-RestMethod -Uri "https://localhost:7001/api/licenses/1" `
  -Method Delete `
  -SkipCertificateCheck | ConvertTo-Json | Write-Output
```

### Test 14: Get Deleted Licenses (Audit)
```powershell
Invoke-RestMethod -Uri "https://localhost:7001/api/licenses/deleted/all" `
  -SkipCertificateCheck | ConvertTo-Json | Write-Output
```

---

## Step 3: Verify Database

### Check if database file was created
```powershell
Get-Item "provider.db"
```

**Expected**: File exists in the project root directory.

---

## Step 4: Git Commands for Submission

### Configure git (if not already done)
```powershell
git config --global user.name "Your Name"
git config --global user.email "your.email@example.com"
```

### View current changes
```powershell
git status
```

### Stage all changes
```powershell
git add .
```

### View staged changes
```powershell
git diff --staged
```

### Commit changes with meaningful message
```powershell
git commit -m "Complete provider management API with soft delete implementation

- Create Provider and License models with soft delete support
- Configure EF Core DbContext with global query filters
- Implement REST API controllers for CRUD operations
- Add soft delete audit endpoints
- Integrate SQLite database
- Add comprehensive documentation"
```

### View commit history
```powershell
git log --oneline -5
```

### Push to remote repository
```powershell
git push origin main
```

**Note**: Replace `main` with your branch name if different.

### Force push (use carefully)
```powershell
git push origin main --force
```

---

## Testing Checklist

- ✓ Application builds without errors
- ✓ Application runs on https://localhost:7001
- ✓ Database file (provider.db) is created
- ✓ Create Provider endpoint works (HTTP 201)
- ✓ Get All Providers endpoint works (HTTP 200)
- ✓ Create License endpoint works (HTTP 201)
- ✓ Get All Licenses endpoint works (HTTP 200)
- ✓ Get Provider by ID works (HTTP 200)
- ✓ Get License by ID works (HTTP 200)
- ✓ Update Provider works (HTTP 200)
- ✓ Update License works (HTTP 200)
- ✓ Soft Delete Provider works (HTTP 200)
- ✓ Soft Delete License works (HTTP 200)
- ✓ Deleted providers excluded from GET /api/providers
- ✓ Deleted licenses excluded from GET /api/licenses
- ✓ Get Deleted Providers endpoint works (HTTP 200)
- ✓ Get Deleted Licenses endpoint works (HTTP 200)
- ✓ Get Expired Licenses endpoint works (HTTP 200)
- ✓ Get Licenses by Provider endpoint works (HTTP 200)

---

## Troubleshooting

### Error: "Port 7001 already in use"
```powershell
# Kill the process using port 7001
netstat -ano | findstr :7001
taskkill /PID {PID} /F
```

### Error: "Database locked"
```powershell
# Delete the database file and restart
Remove-Item provider.db
dotnet run
```

### Error: "SSL certificate error"
- Use `-SkipCertificateCheck` flag in PowerShell commands (included above)
- Or use `http://localhost:5000` instead of https

### Error: ".NET SDK not found"
```powershell
# Install .NET 8.0 SDK from https://dotnet.microsoft.com/download
```

---

## Summary

This API provides:
- ✓ Full CRUD operations for providers and licenses
- ✓ Soft delete functionality with audit trails
- ✓ RESTful endpoints following HTTP best practices
- ✓ Error handling with detailed messages
- ✓ SQLite database with EF Core ORM
- ✓ Query filtering for deleted records
- ✓ Expiration tracking for licenses

All tests should pass with expected HTTP status codes and response data.

---

## Optional: Advanced Testing

### Test with Different Status Values
```powershell
# Create provider with Suspended status
$body = @{
    name = "Dr. Test"
    providerType = "Organization"
    status = "Suspended"
    contactEmail = "test@example.com"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:7001/api/providers" `
  -Method Post -Body $body -ContentType "application/json" -SkipCertificateCheck
```

### Test Error Handling
```powershell
# Try to create license for non-existent provider
$body = @{
    providerId = 9999
    licenseType = "Medical"
    licenseNumber = "LIC-TEST"
    issuedDate = "2023-01-01T00:00:00Z"
    expirationDate = "2025-12-31T23:59:59Z"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:7001/api/licenses" `
  -Method Post -Body $body -ContentType "application/json" -SkipCertificateCheck
```

Expected: HTTP 400 Bad Request with error message

---