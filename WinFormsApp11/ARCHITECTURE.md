# System Architecture - Membership System

## Project Structure

```
WinFormsApp11/
├── Models/
│   ├── Member.cs           # Member data model with expiration logic
│   ├── Staff.cs            # Staff member data model
│   ├── TimeLog.cs          # Time tracking for staff
│   └── Owner.cs            # Owner account model
│
├── Data/
│   └── DataManager.cs      # JSON-based data persistence layer
│
├── Forms/
│   ├── Form1.cs            # Main entry point (hidden launcher)
│   ├── LoginForm.cs        # Login interface for Owner/Staff
│   ├── OwnerDashboardForm.cs    # Owner main dashboard
│   ├── StaffDashboardForm.cs    # Staff main dashboard
│   ├── MembersListForm.cs       # Display all members
│   ├── RegisterMemberForm.cs    # New member registration
│   ├── RenewMemberForm.cs       # Member renewal
│   ├── StaffListForm.cs         # Staff listing
│   ├── ManageStaffForm.cs       # Staff management
│   └── ReportsForm.cs           # Reporting and analytics
│
├── Data/ (Runtime)
│   ├── members.json        # Member records storage
│   ├── staff.json          # Staff records storage
│   ├── timelogs.json       # Time tracking logs
│   └── owners.json         # Owner accounts
│
├── README.md               # Full documentation
├── QUICKSTART.md           # Getting started guide
└── Program.cs              # Application entry point

```

## Architecture Layers

### 1. **Presentation Layer** (Windows Forms)
- `LoginForm` - User authentication
- `OwnerDashboardForm` - Owner interface
- `StaffDashboardForm` - Staff interface
- Various management forms for CRUD operations

### 2. **Business Logic Layer**
- `Member` class - Member validation and expiration logic
- `Staff` class - Staff management
- `TimeLog` class - Duration calculation
- `Owner` class - Owner accounts

### 3. **Data Access Layer**
- `DataManager` class - JSON file I/O operations
- Handles CRUD operations for all entities
- File-based persistence using System.Text.Json

### 4. **Data Storage Layer**
- JSON files in `Data/` directory
- No external database required
- Human-readable data format

---

## Class Diagrams

### Member Model
```
Member
├── Properties
│   ├── Id: int
│   ├── Name: string
│   ├── Address: string
│   ├── MemberType: enum (Student, Regular)
│   ├── MemberChoice: enum (Daily, Monthly, Yearly)
│   ├── JoinDate: DateTime
│   ├── ExpirationDate: DateTime
│   ├── IsActive: bool
│   └── CreatedAt: DateTime
│
├── Methods
│   ├── CalculateExpirationDate()
│   ├── IsExpired: bool (property)
│   └── NeedsRenewal: bool (property)
```

### Staff Model
```
Staff
├── Properties
│   ├── Id: int
│   ├── Username: string
│   ├── Password: string
│   ├── Name: string
│   ├── IsActive: bool
│   └── CreatedAt: DateTime
```

### TimeLog Model
```
TimeLog
├── Properties
│   ├── Id: int
│   ├── StaffId: int
│   ├── Staff: Staff (reference)
│   ├── TimeIn: DateTime
│   ├── TimeOut: DateTime? (nullable)
│   └── LogDate: DateTime
│
└── Methods
    └── GetDuration(): TimeSpan?
```

### DataManager
```
DataManager
├── Data Operations
│   ├── GetAll<T>(): List<T>
│   ├── Add<T>(): void
│   ├── Update<T>(): void
│   └── Delete<T>(): void
│
├── Member Operations
│   ├── GetMembersNeedingRenewal()
│   ├── GetExpiredMembers()
│   └── GetMemberById()
│
├── Staff Operations
│   ├── AuthenticateStaff()
│   ├── GetAllStaff()
│   └── Staff CRUD
│
├── TimeLog Operations
│   ├── GetActiveTimeLog()
│   ├── GetTimeLogsByStaffId()
│   └── GetTimeLogsByDate()
│
└── Owner Operations
    ├── AuthenticateOwner()
    └── Owner management
```

---

## Data Flow Diagrams

### Login Flow
```
Login Form
    ↓
User enters credentials
    ↓
DataManager.Authenticate(username, password)
    ↓
Compare with JSON data
    ↓
If Valid → Show Dashboard
If Invalid → Show Error
```

### Member Registration Flow
```
Register Form
    ↓
User enters details
    ↓
Validation checks
    ↓
Member.CalculateExpirationDate()
    ↓
DataManager.AddMember()
    ↓
Write to members.json
    ↓
Show confirmation
```

### Time Tracking Flow
```
Staff Dashboard
    ↓
Click "Time In"
    ↓
Create TimeLog (TimeIn = now, TimeOut = null)
    ↓
DataManager.AddTimeLog()
    ↓
Save to timelogs.json
    ↓
Display "Status: ON"
    ↓
Click "Time Out"
    ↓
Update TimeLog (TimeOut = now)
    ↓
DataManager.UpdateTimeLog()
    ↓
Calculate Duration & Save
```

### Report Generation Flow
```
Reports Form
    ↓
Load all TimeLogs & Members
    ↓
Filter by date/criteria
    ↓
Format for display
    ↓
Bind to DataGridView
    ↓
Export to CSV (optional)
```

---

## Key Features Implementation

### 1. Member Expiration Logic
- **Daily**: Expires after 1 day
- **Monthly**: Expires after 30 days
- **Yearly**: Expires after 365 days
- **Renewal Alert**: 7 days before expiration
- **Expired Status**: Automatically marked when past expiration date

### 2. Staff Time Tracking
- Time In creates new TimeLog with `TimeOut = null`
- Time Out updates existing TimeLog with current timestamp
- Duration automatically calculated: `TimeOut - TimeIn`
- Only one active TimeLog per staff member

### 3. Authentication
- Username + Password validation
- Separate Owner and Staff login
- Default accounts initialized on first run
- Credentials stored in JSON (plain text - use HTTPS in production)

### 4. Reporting
- Staff Time Logs filtered by date
- Member Expiration status calculated in real-time
- Export to CSV for external analysis
- Status indicators: Active, Needs Renewal, Expired

---

## Enums

### MemberType
```csharp
enum MemberType
{
    Student = 0,
    Regular = 1
}
```

### MemberChoice
```csharp
enum MemberChoice
{
    Daily = 0,
    Monthly = 1,
    Yearly = 2
}
```

---

## JSON File Schemas

### members.json
```json
[
  {
    "id": 1,
    "name": "John Doe",
    "address": "123 Main St",
    "memberType": 1,
    "memberChoice": 1,
    "joinDate": "2024-01-15T00:00:00",
    "expirationDate": "2024-02-15T00:00:00",
    "isActive": true,
    "createdAt": "2024-01-15T12:30:45.123456"
  }
]
```

### staff.json
```json
[
  {
    "id": 1,
    "username": "staff1",
    "password": "password123",
    "name": "Jane Smith",
    "isActive": true,
    "createdAt": "2024-01-15T12:30:45.123456"
  }
]
```

### timelogs.json
```json
[
  {
    "id": 1,
    "staffId": 1,
    "staff": null,
    "timeIn": "2024-01-20T08:00:00",
    "timeOut": "2024-01-20T17:00:00",
    "logDate": "2024-01-20T00:00:00"
  }
]
```

---

## Security Considerations

### Current Implementation
- ✓ Password-protected login
- ✓ Role-based access (Owner/Staff)
- ✓ Separate dashboards
- ✓ Confirmation dialogs for critical actions

### Recommendations for Production
- ⚠️ Encrypt passwords (use hashing like bcrypt)
- ⚠️ Implement database instead of JSON files
- ⚠️ Add activity logging and audit trails
- ⚠️ Implement role-based authorization
- ⚠️ Add data validation and sanitization
- ⚠️ Use HTTPS/SSL for network communication
- ⚠️ Implement backup and disaster recovery
- ⚠️ Add multi-factor authentication

---

## Performance Characteristics

| Operation | Time Complexity | Approach |
|-----------|-----------------|----------|
| Add Member | O(1) | Append to list |
| Get Member | O(n) | Linear search |
| Update Member | O(n) | Find then update |
| Delete Member | O(n) | Find then remove |
| Get Expiring | O(n) | Filter by date |
| Time In/Out | O(1) | Direct write |

### Scalability Notes
- Current JSON approach suitable for ~5,000 members
- For larger datasets, migrate to SQL database
- Implement indexing on frequently queried fields
- Consider caching for reports

---

## Extension Points

### Easy to Add
1. **Member Categories** - Add sub-types (Gold/Silver/Bronze)
2. **Attendance Tracking** - Log member check-ins
3. **Notifications** - Email/SMS renewals
4. **Payments** - Track member fees
5. **Analytics** - Attendance trends
6. **Mobile App** - Companion mobile application

### Integration Opportunities
1. Payment gateway (Stripe, PayPal)
2. Email service (SendGrid, SMTP)
3. SMS service (Twilio)
4. Database backend (SQL Server, PostgreSQL)
5. Cloud storage (Azure Blob, AWS S3)

---

## Deployment

### Requirements
- .NET 10 Runtime
- Windows OS (7, 8, 10, 11, Server 2019+)
- Write permissions for Data folder
- ~50MB disk space

### Installation
1. Extract files to target directory
2. Run WinFormsApp11.exe
3. Data folder creates automatically
4. Default accounts initialized

### Backup
- Copy entire `Data/` folder
- Schedule daily backups
- Keep off-site copies

---

## Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.0 | 2024 | Initial release |

---

## Future Roadmap

- [ ] Mobile app (React Native/Flutter)
- [ ] Web interface (ASP.NET Core)
- [ ] Database backend (SQL Server)
- [ ] Advanced reporting (Crystal Reports)
- [ ] Mobile ID/QR code scanning
- [ ] Payment integration
- [ ] Email notifications
- [ ] Multi-location support
- [ ] API for 3rd party integration
- [ ] Real-time synchronization

---

*Last Updated: 2024*  
*Framework: .NET 10 / Windows Forms*
