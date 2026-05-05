# Membership System - User Guide

## Overview
This is a complete WinForms-based membership system with Owner and Staff login capabilities. The system manages members, staff time tracking, and provides comprehensive reporting.

## Features

### 1. **Login System**
- **Owner Login**: Full administrative access to manage members, staff, and view reports
- **Staff Login**: Time tracking and member management features
- Default credentials (can be changed):
  - Owner: `owner` / `owner123`
  - Staff: `staff` / `staff123`

### 2. **Owner Dashboard**
After login, the owner has access to:

#### View All Members
- See complete list of all members with their details:
  - Name
  - Address
  - Member Type (Student/Regular)
  - Membership Duration (Daily/Monthly/Yearly)
  - Expiration Date
  - Active Status

#### Register New Member
- Create new member accounts with:
  - Name
  - Address
  - Member Type (Student or Regular)
  - Membership Choice (Daily/Monthly/Yearly)
  - Automatic expiration date calculation

#### View All Staff
- See all staff members and their information
- Username, name, and active status

#### Manage Staff
- Add new staff members:
  - Name
  - Username (unique)
  - Password
- Remove staff members
- View all staff in a grid

#### View Reports
- **Staff Time Logs**: Track when staff members logged in and out
  - Filter by date
  - Export to CSV
  - Shows Time In, Time Out, and Duration
- **Member Expiration**: See expiration status of all members
  - Shows days until expiration
  - Mark members needing renewal
  - Export to CSV

#### Members Needing Renewal
- Dashboard displays members expiring within 7 days
- Quick notification system

### 3. **Staff Dashboard**
After login, staff can:

#### Time Tracking
- **Time In**: Log when starting work
- **Time Out**: Log when finishing work
- Status display showing current work status (On/Off)

#### View Members
- See list of all active members
- Access member details

#### Member Renewal Alerts
- Automatic display of members needing renewal
- Notification system for renewal reminders

#### Automatic Logout with Time Out
- System prompts to time out before logging out

## Data Management

### File-Based Storage
All data is stored in JSON files in the `Data` folder:
- `members.json` - Member records
- `staff.json` - Staff records
- `timelogs.json` - Time tracking logs
- `owners.json` - Owner accounts

### Data Structure

#### Member
```
{
  "id": 1,
  "name": "John Doe",
  "address": "123 Main St",
  "memberType": 0,      // 0=Student, 1=Regular
  "memberChoice": 1,    // 0=Daily, 1=Monthly, 2=Yearly
  "joinDate": "2024-01-15",
  "expirationDate": "2024-02-15",
  "isActive": true,
  "createdAt": "2024-01-15"
}
```

#### Staff
```
{
  "id": 1,
  "username": "staff1",
  "password": "password123",
  "name": "Jane Smith",
  "isActive": true,
  "createdAt": "2024-01-15"
}
```

#### TimeLog
```
{
  "id": 1,
  "staffId": 1,
  "timeIn": "2024-01-20 08:00:00",
  "timeOut": "2024-01-20 17:00:00",
  "logDate": "2024-01-20"
}
```

## Usage Examples

### 1. Register a New Member
1. Click "Register Member" button
2. Enter member name and address
3. Select member type (Student/Regular)
4. Select membership duration
5. Click "Register" - expiration date is automatically calculated

### 2. Track Staff Time
1. Staff logs in with their credentials
2. Click "Time In" when starting work
3. Click "Time Out" when finishing work
4. System shows duration worked

### 3. Generate Reports
1. Go to Owner Dashboard
2. Click "View Reports"
3. Select tab:
   - Staff Time Logs: See who worked when
   - Member Expiration: See renewal needs
4. Filter by date if needed
5. Export to CSV for record keeping

### 4. Manage Staff
1. Click "Manage Staff" button
2. Enter staff details (Name, Username, Password)
3. Click "Add Staff"
4. To remove: Select staff and click "Remove"

## Member Renewal Logic

- Members are automatically flagged for renewal 7 days before expiration
- Dashboard shows all members needing renewal
- Staff sees renewal alerts on login
- Members can renew for another period (Daily/Monthly/Yearly)

## Time Tracking Features

- **Automatic Duration Calculation**: System automatically calculates hours worked
- **Date Filtering**: Filter time logs by specific date
- **Export Reports**: Export time data to CSV for payroll/records
- **Active Session Detection**: System detects if staff is currently logged in

## Security Features

- Password-protected login for Owner and Staff
- Separate user roles with different permissions
- Secure password field (hidden input)
- Confirmation dialogs for important actions

## Reports and Exports

### Export to CSV
All reports can be exported to CSV format for:
- Spreadsheet analysis
- Record keeping
- Payroll processing
- Member tracking

### Report Data Includes
- **Time Logs**: Staff name, time in/out, duration, date
- **Member Status**: Name, type, expiration date, renewal status, days remaining

## Troubleshooting

### Data Not Saving
- Check if the `Data` folder is accessible
- Ensure write permissions to the application directory

### Login Issues
- Use default credentials if no data exists:
  - Owner: owner / owner123
  - Staff: staff / staff123

### Time Tracking Issues
- Ensure staff clicks "Time In" before "Time Out"
- Check system date/time is correct

## Future Enhancement Ideas

- Database integration (SQL Server/SQLite) instead of JSON
- Email notifications for renewal
- Attendance percentage tracking
- Membership fees calculation
- Member photo ID storage
- Advanced filtering and search
- Multi-location support
- Backup and restore functionality

## Application Flow

```
Login Form
├── Owner Login → Owner Dashboard
│   ├── View Members
│   ├── Register Member
│   ├── View Staff
│   ├── Manage Staff
│   └── View Reports
└── Staff Login → Staff Dashboard
    ├── Time In/Out
    ├── View Members
    └── View Renewal Alerts
```

---

**System Version**: 1.0  
**Framework**: .NET 10 / Windows Forms  
**Data Storage**: JSON Files  
**Created**: 2024
