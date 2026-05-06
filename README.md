# Provider Assignment – Technical Solution

This is a fully implemented ASP.NET Core MVC application for managing providers and their licenses with built-in soft delete functionality.

## Project Overview

- **Framework**: ASP.NET Core 8.0 MVC with REST API
- **Database**: SQLite with Entity Framework Core
- **Features**:
  - Provider management (CRUD operations)
  - License management with expiration tracking
  - Soft delete implementation (data retention with logical deletion)
  - REST API endpoints for all operations
  - Audit trail with deleted records tracking

## Database Schema

### Provider Table
```sql
CREATE TABLE Providers (
    Id INTEGER PRIMARY KEY,
    Name TEXT NOT NULL,
    ProviderType TEXT NOT NULL,
    Status TEXT NOT NULL DEFAULT 'Active',
    ContactEmail TEXT,
    ContactPhone TEXT,
    Address TEXT,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedDate DATETIME,
    IsDeleted BOOLEAN DEFAULT 0,
    DeletedDate DATETIME
);
```

**Relationships**:
- One Provider has many Licenses
- Cascade delete is configured (logical soft delete)

### License Table
```sql
CREATE TABLE Licenses (
    Id INTEGER PRIMARY KEY,
    ProviderId INTEGER NOT NULL,
    LicenseType TEXT NOT NULL,
    LicenseNumber TEXT NOT NULL UNIQUE,
    Status TEXT NOT NULL DEFAULT 'Active',
    IssuedDate DATETIME NOT NULL,
    ExpirationDate DATETIME NOT NULL,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedDate DATETIME,
    IsDeleted BOOLEAN DEFAULT 0,
    DeletedDate DATETIME,
    FOREIGN KEY (ProviderId) REFERENCES Providers(Id)
);
```

**Indexes**:
- ProviderId (for faster lookups)

## Soft Delete Implementation

### How It Works

**Design**:
- Both `Provider` and `License` tables include an `IsDeleted` boolean flag
- When a record is soft-deleted, `IsDeleted = 1` and `DeletedDate` is set to the current timestamp
- Original data remains in the database for audit and compliance purposes
- Records are permanently deleted from user view but recoverable for auditing

**Database Level Filtering**:
- Entity Framework Core's `HasQueryFilter` is used to automatically exclude soft-deleted records
- This is enforced at the DbContext level (line 35-36 in `ProviderContext.cs`)
- All queries use these filters by default

**Application Level Access**:
- Normal queries automatically exclude soft-deleted records
- Use `IgnoreQueryFilters()` to view deleted records for audit purposes
- Provides audit endpoints: `GET /api/providers/deleted/all` and `GET /api/licenses/deleted/all`

**Trade-offs & Assumptions**:
- **Pro**: Complete audit trail, GDPR compliance flexibility, recoverability
- **Pro**: No need for separate archive tables
- **Con**: Requires additional columns (IsDeleted, DeletedDate)
- **Con**: Deleted records still use storage space
- **Assumption**: Soft-delete filtering is sufficient for business requirements

## REST API Endpoints

### Providers API (`/api/providers`)

#### Get All Active Providers
```
GET /api/providers
Response: 200 OK
[
  {
    "id": 1,
    "name": "Dr. John Smith",
    "providerType": "Individual",
    "status": "Active",
    "contactEmail": "john@example.com",
    "contactPhone": "555-1234",
    "address": "123 Main St",
    "createdDate": "2026-05-06T10:00:00Z",
    "updatedDate": null,
    "isDeleted": false,
    "deletedDate": null,
    "licenses": []
  }
]
```

#### Get Provider by ID
```
GET /api/providers/{id}
Response: 200 OK (or 404 if not found)
```

#### Create New Provider
```
POST /api/providers
Content-Type: application/json
{
  "name": "Dr. Jane Doe",
  "providerType": "Individual",
  "status": "Active",
  "contactEmail": "jane@example.com",
  "contactPhone": "555-5678",
  "address": "456 Oak Ave"
}
Response: 201 Created
```

#### Update Provider
```
PUT /api/providers/{id}
Content-Type: application/json
{
  "id": 1,
  "name": "Dr. John Smith",
  "status": "Inactive",
  ...
}
Response: 200 OK
```

#### Soft Delete Provider
```
DELETE /api/providers/{id}
Response: 200 OK
{
  "message": "Provider soft-deleted successfully"
}
```

#### Get Deleted Providers (Audit)
```
GET /api/providers/deleted/all
Response: 200 OK
[{deleted provider records}]
```

---

### Licenses API (`/api/licenses`)

#### Get All Active Licenses
```
GET /api/licenses
Response: 200 OK
```

#### Get Licenses for Specific Provider
```
GET /api/licenses/provider/{providerId}
Response: 200 OK
```

#### Get License by ID
```
GET /api/licenses/{id}
Response: 200 OK
```

#### Create New License
```
POST /api/licenses
Content-Type: application/json
{
  "providerId": 1,
  "licenseType": "Medical",
  "licenseNumber": "LIC-001",
  "status": "Active",
  "issuedDate": "2023-01-01",
  "expirationDate": "2025-12-31"
}
Response: 201 Created
```

#### Update License
```
PUT /api/licenses/{id}
Content-Type: application/json
Response: 200 OK
```

#### Soft Delete License
```
DELETE /api/licenses/{id}
Response: 200 OK
```

#### Get All Expired Licenses
```
GET /api/licenses/expired
Response: 200 OK
```

#### Get Deleted Licenses (Audit)
```
GET /api/licenses/deleted/all
Response: 200 OK
```

---

## MVC User Interface (Web Pages)

In addition to the REST API, the application provides a user-friendly web interface for managing providers and licenses. Access the MVC pages through your web browser.

### Navigation

From any page, use the navigation bar at the top to browse between sections:
- **Home** - Application homepage
- **Providers** - Main providers management page
- **Privacy** - Privacy policy

### Provider Pages

#### Providers List (`/ProviderMvc/Index`)
- **View**: Lists all active providers with their key information
- **Columns**: Name, Type, County, Status, Email, Phone, License Count
- **Status Badges**: Color-coded (Green=Active, Gray=Inactive, Red=Suspended)
- **License Count**: Shows "Active/Total" format (e.g., "2/3" means 2 active out of 3 total)
- **Quick Actions**:
  - 👁️ **View Details** - See full provider information and associated licenses
  - ✏️ **Edit** - Modify provider information
  - 🗑️ **Delete** - Soft delete the provider (shows confirmation page)
- **Special Filters**:
  - **Active Providers with Active Licenses** - Shows only providers with at least one active license
  - **Active Providers with Expired Licenses** - Highlights providers that need attention

**Navigate to**: `https://localhost:7001/ProviderMvc/Index`

---

#### Provider Details (`/ProviderMvc/Details/{id}`)
- **Left Panel**: Provider information
  - Name, Type, County, Status
  - Contact Email (clickable mailto link)
  - Contact Phone and Address
  - Created and Last Updated timestamps
- **Right Panel**: Associated Licenses
  - Table showing all licenses for this provider
  - License Type, Number, Status, Expiration Date
  - Expired licenses highlighted in red
- **Actions**: Edit, Delete, or Back to List buttons

**Navigate to**: Click the 👁️ icon from the Providers List or use direct URL `/ProviderMvc/Details/1`

---

#### Create Provider (`/ProviderMvc/Create`)
- **Form Fields**:
  - **Name*** - Provider name (required)
  - **Provider Type*** - Select from: Individual, Organization, Partnership, Corporation (required)
  - **County** - County where provider operates (optional)
  - **Status*** - Select from: Active, Inactive, Suspended (default: Active)
  - **Contact Email** - Email address (optional)
  - **Contact Phone** - Phone number (optional)
  - **Address** - Street address (optional)
- **Buttons**: 
  - **Create** - Save the new provider
  - **Cancel** - Return to providers list without saving
- **Validation**: Required fields are marked with asterisk (*)

**Navigate to**: Click "Add New Provider" button on the Providers List page or use direct URL `/ProviderMvc/Create`

---

#### Edit Provider (`/ProviderMvc/Edit/{id}`)
- **Same form as Create** but pre-populated with existing provider data
- **Modify any field** and click "Save Changes"
- **UpdatedDate** is automatically set to current UTC time
- **Validation** ensures data integrity

**Navigate to**: Click the ✏️ icon from the Providers List or use direct URL `/ProviderMvc/Edit/1`

---

#### Delete Provider (`/ProviderMvc/Delete/{id}`)
- **Confirmation Page** showing:
  - Warning message explaining soft delete
  - Provider details to be deleted
  - List of all associated licenses that will also be deleted
- **Action**:
  - **Delete Provider** - Confirms soft delete (data retained in database, hidden from regular views)
  - **Cancel** - Return to providers list without deleting
- **Important**: This is a soft delete—data can be recovered through API audit endpoints if needed

**Navigate to**: Click the 🗑️ icon from the Providers List or use direct URL `/ProviderMvc/Delete/1`

---

### Special Filter Views

#### Active Providers with Active Licenses (`/ProviderMvc/ActiveWithActiveLicenses`)
- **Purpose**: Quickly find providers who are Active and have at least one Active license
- **Use Case**: Identify compliant, active providers with current credentials
- **Display**: Table of filtered providers with license counts
- **Actions**: View Details, Edit
- **Navigate to**: Click "Active Providers with Active Licenses" button on Providers List

---

#### Active Providers with Expired Licenses (`/ProviderMvc/ActiveWithExpiredLicenses`)
- **Purpose**: Identify providers requiring attention for license renewal
- **Use Case**: Compliance tracking and license renewal management
- **Display**: Table highlighted in yellow, showing providers with expired licenses
- **Alert**: "⚠️ Action Required" message
- **Columns**: Provider info, count of expired licenses, total licenses
- **Actions**: View Details, Edit
- **Navigate to**: Click "Active Providers with Expired Licenses" button on Providers List

---

### Browser Access URLs

| Page | URL |
|------|-----|
| Home | `https://localhost:7001/` |
| All Providers | `https://localhost:7001/ProviderMvc/Index` |
| Create Provider | `https://localhost:7001/ProviderMvc/Create` |
| Provider Details | `https://localhost:7001/ProviderMvc/Details/{id}` |
| Edit Provider | `https://localhost:7001/ProviderMvc/Edit/{id}` |
| Delete Provider | `https://localhost:7001/ProviderMvc/Delete/{id}` |
| Active + Active Licenses | `https://localhost:7001/ProviderMvc/ActiveWithActiveLicenses` |
| Active + Expired Licenses | `https://localhost:7001/ProviderMvc/ActiveWithExpiredLicenses` |

---

### UI Features

- **Bootstrap 5 Styling**: Clean, modern, responsive design
- **Color-Coded Badges**: Quick visual indication of status
- **Responsive Tables**: Mobile-friendly layout
- **Alert Messages**: Success/Error notifications
- **Form Validation**: Client and server-side validation
- **Soft Delete Enforcement**: Deleted providers never appear in normal views
- **License Summary**: Inline badge showing active/total license count

---

## Setup Instructions

### Prerequisites
- .NET 8.0 SDK or higher
- Windows/Mac/Linux with dotnet CLI support

### Installation & Running

1. **Restore dependencies**:
```powershell
dotnet restore
```

2. **Build the project**:
```powershell
dotnet build
```

3. **Run the application**:
```powershell
dotnet run
```

The application will start on `https://localhost:7001` and `http://localhost:5000`

The SQLite database (`provider.db`) will be automatically created on first run.

## Testing the API

### Option 1: Using PowerShell

#### Test Create Provider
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

Invoke-RestMethod -Uri $uri -Method Post -Body $body -ContentType "application/json" -SkipCertificateCheck
```

#### Test Get All Providers
```powershell
Invoke-RestMethod -Uri "https://localhost:7001/api/providers" -SkipCertificateCheck
```

#### Test Create License
```powershell
$uri = "https://localhost:7001/api/licenses"
$body = @{
    providerId = 1
    licenseType = "Medical"
    licenseNumber = "LIC-001"
    status = "Active"
    issuedDate = "2023-01-01"
    expirationDate = "2025-12-31"
} | ConvertTo-Json

Invoke-RestMethod -Uri $uri -Method Post -Body $body -ContentType "application/json" -SkipCertificateCheck
```

#### Test Soft Delete
```powershell
Invoke-RestMethod -Uri "https://localhost:7001/api/providers/1" -Method Delete -SkipCertificateCheck
```

#### Test Get Deleted Records
```powershell
Invoke-RestMethod -Uri "https://localhost:7001/api/providers/deleted/all" -SkipCertificateCheck
```

### Option 2: Using curl

```bash
# Create Provider
curl -X POST https://localhost:7001/api/providers \
  -H "Content-Type: application/json" \
  -d '{"name":"Dr. John Smith","providerType":"Individual","status":"Active","contactEmail":"john@example.com","contactPhone":"555-1234","address":"123 Main St"}' \
  -k

# Get All Providers
curl https://localhost:7001/api/providers -k

# Create License
curl -X POST https://localhost:7001/api/licenses \
  -H "Content-Type: application/json" \
  -d '{"providerId":1,"licenseType":"Medical","licenseNumber":"LIC-001","status":"Active","issuedDate":"2023-01-01","expirationDate":"2025-12-31"}' \
  -k

# Get All Licenses
curl https://localhost:7001/api/licenses -k

# Soft Delete Provider
curl -X DELETE https://localhost:7001/api/providers/1 -k

# Get Deleted Providers
curl https://localhost:7001/api/providers/deleted/all -k
```

### Option 3: Using Postman

1. Import the endpoints listed above
2. Set base URL: `https://localhost:7001`
3. Disable SSL verification for local testing
4. Test each endpoint with sample data

## Files Modified/Created

### Created Files
- `Models/Provider.cs` - Provider entity with soft delete fields
- `Models/License.cs` - License entity with soft delete fields
- `Data/ProviderContext.cs` - EF Core DbContext with query filters
- `Controllers/ProvidersController.cs` - REST API for providers
- `Controllers/LicensesController.cs` - REST API for licenses

### Modified Files
- `Program.cs` - Added EF Core configuration and DbContext registration
- `ProviderAssignmentStarter.csproj` - Added EF Core packages
- `appsettings.json` - Added SQLite connection string

## Architecture Decisions

1. **EF Core Global Query Filters**: Provides database-agnostic soft delete implementation
2. **REST API Design**: Standard CRUD operations with clear HTTP methods
3. **Error Handling**: Try-catch blocks with detailed logging
4. **Audit Endpoints**: Separate endpoints to view deleted records without changing query filters
5. **Database**: SQLite for simplicity and portability

## Future Enhancements

- Add authentication and authorization
- Implement pagination for large datasets
- Add data validation attributes
- Create unit tests with xUnit
- Implement automatic status updates for expired licenses
- Add email notifications for expiring licenses
- Create React dashboard (optional frontend)
- Add API documentation with Swagger/OpenAPI

---

## Development Notes

- Database file location: `provider.db` (root of project)
- Soft-deleted records are excluded from all standard queries
- All timestamps are in UTC format
- Status field is case-sensitive (use 'Active', 'Inactive', 'Suspended', 'Expired', 'Pending')

---