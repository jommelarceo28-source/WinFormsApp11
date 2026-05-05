# System Usage Diagram

## 1. Login Screen
```
┌─────────────────────────────────┐
│    MEMBERSHIP SYSTEM - LOGIN    │
├─────────────────────────────────┤
│                                 │
│  User Type: [Owner ▼]           │
│  Username: [____________]       │
│  Password: [____________]       │
│                                 │
│         [LOGIN] [CANCEL]        │
│                                 │
└─────────────────────────────────┘
         ↓              ↓
    Valid Owner    Valid Staff
         ↓              ↓
    OWNER DASH    STAFF DASH
```

---

## 2. Owner Dashboard Navigation
```
┌────────────────────────────────────────────┐
│   OWNER DASHBOARD - Welcome Owner          │
├────────────────────────────────────────────┤
│                                            │
│  [VIEW MEMBERS] [REGISTER]  [VIEW STAFF]   │
│  [MANAGE STAFF] [REPORTS]                  │
│                                            │
│  ┌──────────────────────────────────────┐  │
│  │ Members Needing Renewal:             │  │
│  │ ├─ John Doe - Expires in 5 days     │  │
│  │ ├─ Jane Smith - Expires in 3 days   │  │
│  │ └─ Mike Wilson - Expires in 1 day   │  │
│  └──────────────────────────────────────┘  │
│                                            │
│                              [LOGOUT]      │
└────────────────────────────────────────────┘
```

---

## 3. Member Management Flow
```
REGISTER MEMBER
     │
     ↓
┌────────────────────────┐
│ Enter Member Details   │
├────────────────────────┤
│ Name: ___________      │
│ Address: ________      │
│ Type: [Student]        │
│ Duration: [Monthly]    │
│ Expiration: 2024-02-15 │
│ (Auto-calculated)      │
│ [REGISTER] [CANCEL]    │
└────────────────────────┘
     │
     ↓
Save to members.json
     │
     ↓
Success ✓

RENEW MEMBER
     │
     ↓
┌────────────────────────┐
│ Current: 2024-02-15    │
│ New Duration: [Yearly] │
│ New Expiration: 2025-  │
│ 02-15                  │
│ [RENEW] [CANCEL]       │
└────────────────────────┘
     │
     ↓
Update members.json
     │
     ↓
Success ✓
```

---

## 4. Staff Time Tracking
```
STAFF DASHBOARD

Initial State:
┌─────────────────────┐
│ Welcome John        │
│ Status: OFF         │  ← Red
│ [TIME IN] [TIME OUT]│
│ [MEMBERS] [LOGOUT]  │
└─────────────────────┘
     │
     ↓ Click TIME IN
     │
Create: TimeLog
  TimeIn = 08:00
  TimeOut = null

Save to timelogs.json
     │
     ↓
Updated State:
┌──────────────────────────┐
│ Welcome John             │
│ Status: ON (08:00:00)    │  ← Green
│ [TIME IN] [TIME OUT]     │
│ [MEMBERS] [LOGOUT]       │
└──────────────────────────┘
     │
     ↓ Click TIME OUT
     │
Update: TimeLog
  TimeOut = 17:00
  Duration = 9 hours

Update timelogs.json
     │
     ↓
┌──────────────────────────┐
│ Welcome John             │
│ Status: OFF              │  ← Red
│ Duration: 9:00:00        │
│ [TIME IN] [TIME OUT]     │
│ [MEMBERS] [LOGOUT]       │
└──────────────────────────┘
```

---

## 5. Report Generation
```
REPORTS FORM

┌──────────────────────────────┐
│ REPORTS                      │
├──────────────────────────────┤
│ Date: [2024-01-20] [Filter]  │
│                              │
│ [Staff Time Logs] [Expiration]
│                              │
│ Staff Time Logs:             │
│ ┌──────────────────────────┐ │
│ │ Staff │ TimeIn │ TimeOut │ │
│ ├──────────────────────────┤ │
│ │ John  │ 08:00  │  17:00  │ │
│ │ Jane  │ 09:00  │  18:00  │ │
│ └──────────────────────────┘ │
│ [Export]                     │
│                              │
└──────────────────────────────┘
        ↓
   [Export to CSV]
        ↓
   Staff_TimeLog_20240120_...csv
```

---

## 6. Data Flow Diagram
```
┌──────────────────────────┐
│   User Interactions      │
│  (Windows Forms UI)      │
└──────────────┬───────────┘
               │
               ↓
┌──────────────────────────┐
│   Forms Layer            │
│  - LoginForm             │
│  - Dashboard Forms       │
│  - Management Forms      │
│  - Report Forms          │
└──────────────┬───────────┘
               │
               ↓
┌──────────────────────────┐
│   Business Logic         │
│  - DataManager           │
│  - CRUD Operations       │
│  - Validation            │
│  - Calculations          │
└──────────────┬───────────┘
               │
               ↓
┌──────────────────────────┐
│   Data Models            │
│  - Member                │
│  - Staff                 │
│  - TimeLog               │
│  - Owner                 │
└──────────────┬───────────┘
               │
               ↓
┌──────────────────────────┐
│   File Storage           │
│  - members.json          │
│  - staff.json            │
│  - timelogs.json         │
│  - owners.json           │
└──────────────────────────┘
```

---

## 7. User Role Matrix
```
┌─────────────────────────────────────────────┐
│ FUNCTIONALITY       │ OWNER │ STAFF │ GUEST │
├─────────────────────────────────────────────┤
│ Login               │  ✅   │  ✅   │  ❌   │
│ View Members        │  ✅   │  ✅   │  ❌   │
│ Register Member     │  ✅   │  ❌   │  ❌   │
│ Renew Member        │  ✅   │  ❌   │  ❌   │
│ Delete Member       │  ✅   │  ❌   │  ❌   │
│ Add Staff           │  ✅   │  ❌   │  ❌   │
│ Remove Staff        │  ✅   │  ❌   │  ❌   │
│ View Staff          │  ✅   │  ✅   │  ❌   │
│ Time In             │  ❌   │  ✅   │  ❌   │
│ Time Out            │  ❌   │  ✅   │  ❌   │
│ View Reports        │  ✅   │  ❌   │  ❌   │
│ Export Reports      │  ✅   │  ❌   │  ❌   │
│ Renewal Alerts      │  ✅   │  ✅   │  ❌   │
└─────────────────────────────────────────────┘
```

---

## 8. Member Lifecycle
```
MEMBER LIFECYCLE

┌─────────────┐
│  REGISTERED │  Created with JoinDate
└──────┬──────┘
       │
       ↓
┌─────────────┐
│   ACTIVE    │  JoinDate < Now < ExpirationDate
└──────┬──────┘
       │
       ├─────────────────────┐
       │                     │
   (Expiration              (Renewal)
    7 days away)             7 days away
       │                     │
       ↓                     ↓
┌──────────────────┐    ┌────────────────┐
│ NEEDS_RENEWAL    │───→│ RENEWED/ACTIVE │
└──────┬───────────┘    └────────────────┘
       │ (Not renewed)
       ↓
┌─────────────┐
│  EXPIRED    │  Now > ExpirationDate
└─────────────┘
       │
       └─→ Cannot Access
```

---

## 9. Staff Time Log Example
```
TIME LOG ENTRY

Date: 2024-01-20

Staff: John (ID: 1)
├─ TimeIn:  08:00:00
├─ TimeOut: 17:00:00
└─ Duration: 09:00:00

Staff: Jane (ID: 2)
├─ TimeIn:  09:00:00
├─ TimeOut: 18:00:00
└─ Duration: 09:00:00

Staff: Mike (ID: 3)
├─ TimeIn:  10:00:00
├─ TimeOut: null (Still logged in)
└─ Duration: N/A

SUMMARY:
Total Staff: 3
Logged Out: 2
Still Logged In: 1
Total Hours: 18:00:00
```

---

## 10. Report Export Columns
```
STAFF TIME LOGS CSV

ID,StaffName,TimeIn,TimeOut,Duration
1,John,2024-01-20 08:00:00,2024-01-20 17:00:00,09:00:00
2,Jane,2024-01-20 09:00:00,2024-01-20 18:00:00,09:00:00
3,Mike,2024-01-20 10:00:00,N/A,Still Logged In


MEMBER EXPIRATION CSV

ID,Name,MemberType,MemberChoice,ExpirationDate,DaysUntilExpiration,Status
1,John Doe,Regular,Monthly,2024-02-15,26,Active
2,Jane Smith,Student,Monthly,2024-02-03,14,Needs Renewal
3,Mike Wilson,Regular,Daily,2024-01-21,1,Needs Renewal
4,Sarah Johnson,Regular,Yearly,2023-12-20,-31,Expired
```

---

## 11. Application State Machine
```
                    START
                      │
                      ↓
            ┌─────────────────────┐
            │  SHOW LOGIN FORM    │
            └────────┬────────────┘
                     │
         ┌───────────┼───────────┐
         │           │           │
         ↓           ↓           ↓
    OWNER_AUTH  STAFF_AUTH   INVALID
         │           │           │
         ↓           ↓           ↓
    OWNER_DASH  STAFF_DASH   RETRY
         │           │           │
         ↓           ↓           │
    [Operations] [Operations]  └──┘
         │           │
         └─────┬─────┘
               │
               ↓
           LOGOUT
               │
               ↓
             EXIT
```

---

## 12. Member Expiration Status Indicators
```
TODAY: 2024-01-20

John Doe (Expires: 2024-02-20)
Days Left: 31
Status: ✅ ACTIVE

Jane Smith (Expires: 2024-01-27)
Days Left: 7
Status: ⚠️  NEEDS RENEWAL

Mike Wilson (Expires: 2024-01-20)
Days Left: 0
Status: ⚠️  NEEDS RENEWAL

Sarah Johnson (Expires: 2024-01-15)
Days Left: -5
Status: ❌ EXPIRED
```

---

## 13. Form Navigation Tree
```
LOGIN FORM
├─ Owner Path
│  └─ OWNER DASHBOARD
│     ├─ View Members → MEMBERS LIST FORM
│     ├─ Register Member → REGISTER MEMBER FORM
│     ├─ View Staff → STAFF LIST FORM
│     ├─ Manage Staff → MANAGE STAFF FORM
│     │  ├─ Add Staff
│     │  └─ Remove Staff
│     └─ View Reports → REPORTS FORM
│        ├─ Staff Time Logs (Export CSV)
│        └─ Member Expiration (Export CSV)
│
└─ Staff Path
   └─ STAFF DASHBOARD
      ├─ Time In (Create TimeLog)
      ├─ Time Out (Update TimeLog)
      └─ View Members → MEMBERS LIST FORM
```

---

## 14. Data Persistence Cycle
```
USER ACTION
    ↓
┌─────────────────┐
│ Validate Input  │
└────────┬────────┘
         │
    Valid │ Invalid
         │     │
         │     ↓
         │   ERROR
         │   (Show to user)
         │
         ↓
┌─────────────────┐
│ Process Action  │
└────────┬────────┘
         │
         ↓
┌─────────────────┐
│ Update Memory   │
│ (List/Object)   │
└────────┬────────┘
         │
         ↓
┌─────────────────┐
│ Serialize Data  │
│ (to JSON)       │
└────────┬────────┘
         │
         ↓
┌─────────────────┐
│ Write to File   │
│ (members.json)  │
└────────┬────────┘
         │
         ↓
┌─────────────────┐
│ Confirm Success │
│ (Show message)  │
└─────────────────┘
```

---

This comprehensive documentation provides visual understanding of your system's architecture and workflows.

**Happy system usage!** 🎉
