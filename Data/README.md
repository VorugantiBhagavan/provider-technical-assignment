# Data Folder – Database Design & Implementation

## Overview

This folder is reserved for database-related work for the provider assignment. The application uses **Entity Framework Core** with **SQLite** to implement a robust data persistence layer with soft delete functionality.

## Database Architecture

### Key Design Decisions

1. **Soft Delete Implementation**: Both `Provider` and `License` entities include an `IsDeleted` flag instead of permanent deletion
   - Records are logically deleted (hidden from queries) but retained in the database
   - Complete audit trail is maintained for compliance and troubleshooting
   - Uses EF Core Global Query Filters to automatically exclude soft-deleted records

2. **SQLite Choice**: Lightweight, file-based, zero-configuration database ideal for this assignment
   - Database file: `provider.db` (automatically created on first run)
   - No separate database server required

3. **Entity Framework Core**: ORM for database operations
   - Provides type-safe queries
   - Automatic migrations support
   - Built-in soft delete filtering via query filters

## Database Schema

### Provider Table
```
Providers
├── Id (int, PK)
├── Name (string, required)
├── ProviderType (string, required)
├── Status (string, default='Active')
├── ContactEmail (string, nullable)
├── ContactPhone (string, nullable)
├── Address (string, nullable)
├── CreatedDate (datetime)
├── UpdatedDate (datetime, nullable)
├── IsDeleted (bool, default=false) ← Soft delete flag
├── DeletedDate (datetime, nullable)
└── Licenses (navigation)
```

### License Table
```
Licenses
├── Id (int, PK)
├── ProviderId (int, FK)
├── LicenseType (string, required)
├── LicenseNumber (string, required, unique)
├── Status (string, default='Active')
├── IssuedDate (datetime)
├── ExpirationDate (datetime)
├── CreatedDate (datetime)
├── UpdatedDate (datetime, nullable)
├── IsDeleted (bool, default=false) ← Soft delete flag
├── DeletedDate (datetime, nullable)
└── Provider (navigation)
```

### Relationships
- **One-to-Many**: Provider → Licenses
- **Cascade Delete**: Configured for referential integrity (soft delete cascades)

### Indexes
- License.ProviderId (for faster provider lookups)

## Soft Delete Implementation Details

### Query Filter Configuration
Located in `ProviderContext.cs` (lines 35-36):

```csharp
// Global query filter for soft delete on Providers
entity.HasQueryFilter(p => !p.IsDeleted);

// Global query filter for soft delete on Licenses
entity.HasQueryFilter(l => !l.IsDeleted);
```

### How Filtering Works

1. **Normal Queries** (automatically filtered):
   ```csharp
   var providers = await _context.Providers.ToListAsync();
   // Returns only records where IsDeleted = false
   ```

2. **Viewing Deleted Records** (override filter):
   ```csharp
   var deletedProviders = await _context.Providers
       .IgnoreQueryFilters()
       .Where(p => p.IsDeleted)
       .ToListAsync();
   ```

3. **Soft Delete Operation**:
   ```csharp
   provider.IsDeleted = true;
   provider.DeletedDate = DateTime.UtcNow;
   _context.SaveChanges();
   ```

### Filtering Location
- **Database Level**: Query filters are translated to SQL WHERE clauses
- **Application Level**: Enforced by EF Core before data reaches application code
- **Consistency**: All queries respect the filter unless explicitly overridden

## Database Creation

### Automatic Creation
The database is created automatically on first application run:

```csharp
// In Program.cs
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ProviderContext>();
    context.Database.EnsureCreated(); // Creates DB if not exists
}
```

### Manual Creation (Alternative)
If needed, you can create the database manually using:

```powershell
dotnet ef database update
```

## Data Persistence

### Initial State
- Database file created: `provider.db`
- Tables created with proper schema
- No seed data provided (add as needed)

### Querying Active Records
```csharp
// Automatically excludes soft-deleted records
var activeProviders = await _context.Providers.ToListAsync();
```

### Accessing Audit Data
```csharp
// Special endpoint to view deleted records
GET /api/providers/deleted/all
```

## Troubleshooting

### Issue: Database File Not Found
**Solution**: Run the application with `dotnet run`. The database will be created automatically.

### Issue: Data Not Persisting
**Solution**: Ensure `await _context.SaveChangesAsync()` is called after modifications.

### Issue: Soft-Deleted Records Still Appearing
**Solution**: Query filters are applied automatically. If overridden with `IgnoreQueryFilters()`, this is expected behavior for audit purposes.

### Issue: Provider Deletion Error with Licenses
**Solution**: Cascade delete is configured. Deleting a provider also soft-deletes its licenses automatically.

## Trade-offs & Assumptions

| Aspect | Trade-off | Reasoning |
|--------|-----------|-----------|
| Storage | Deleted records retained | Allows audit trail and recoverability |
| Performance | Slight filter overhead | Minimal impact; SQL WHERE clause is efficient |
| Complexity | Additional columns | Worth it for audit compliance |
| Recovery | Manual un-delete required | Safe and controlled approach |

## Future Enhancements

1. **Hard Delete Endpoint**: Add admin-only permanent deletion option
2. **Audit Logging**: Store all changes in separate audit table
3. **Change Tracking**: Record who made each change and when
4. **Scheduled Cleanup**: Automatic hard deletion of records older than X days
5. **Archiving**: Export soft-deleted records to separate archive database
6. **Backup Strategy**: Regular backups before batch operations

## Database Backup

Backup the SQLite database by copying the file:
```powershell
Copy-Item provider.db provider.db.backup
```

## Performance Considerations

- Query filters add negligible overhead (<1ms on typical queries)
- Index on ProviderId helps with license lookups
- Soft-deleted records don't appear in normal queries
- For very large datasets, consider archiving old deleted records

---

**Database Created**: Automatically on application startup  
**Location**: Root directory as `provider.db`  
**Type**: SQLite 3  
**ORM**: Entity Framework Core 8.0