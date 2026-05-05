# Quick Start Guide - Membership System

## Getting Started

### First Run
1. Run the application
2. You'll see the login screen
3. Use default credentials:
   - **Owner Login**: username: `owner`, password: `owner123`
   - **Staff Login**: username: `staff`, password: `staff123`

---

## For Owners

### Step 1: Access Owner Dashboard
- Select "Owner" from dropdown
- Enter credentials
- Click "Login"

### Step 2: Add New Staff Members
1. Click "Manage Staff"
2. Enter staff details:
   - Name: (e.g., "John Smith")
   - Username: (e.g., "john.smith")
   - Password: (e.g., "SecurePass123")
3. Click "Add Staff"
4. New staff member can now log in

### Step 3: Register Members
1. Click "Register Member"
2. Fill in the form:
   - Name: (e.g., "Alice Johnson")
   - Address: (e.g., "123 Main Street")
   - Member Type: Select "Student" or "Regular"
   - Membership: Select "Daily", "Monthly", or "Yearly"
3. Click "Register"
4. Expiration date is automatically calculated

### Step 4: Monitor Expiring Members
- Dashboard shows "Members Needing Renewal"
- Members appearing within 7 days of expiration
- Renew members to extend their membership

### Step 5: View Reports
1. Click "View Reports"
2. Two tabs available:
   - **Staff Time Logs**: See who worked and when
   - **Member Expiration**: See who needs to renew
3. Filter by date or export to CSV

---

## For Staff

### Step 1: Access Staff Dashboard
- Select "Staff" from dropdown
- Enter credentials
- Click "Login"

### Step 2: Clock In When Arriving
1. Click "Time In"
2. System records time and shows "Status: ON"

### Step 3: Check Member Renewal Alerts
- Dashboard displays members needing renewal
- Notify members about upcoming expiration

### Step 4: Clock Out When Leaving
1. Click "Time Out"
2. System records time and calculates hours worked

### Step 5: View Members
1. Click "View Members"
2. See all active members and their details
3. Use for verification or inquiries

---

## Common Tasks

### Register a Monthly Member
1. Click "Register Member"
2. Enter: Name, Address
3. Select: Member Type (Regular), Membership (Monthly)
4. Expires after 30 days

### Check Today's Staff Schedule
1. Click "View Reports"
2. Go to "Staff Time Logs" tab
3. Date is already set to today
4. See all staff in/out times

### Export Member List
1. Click "View All Members"
2. Data displays in table
3. Manually note names and expiration dates
4. Or use "View Reports" → Export for structured data

### Renew an Expired Member
1. Register member again with same name
2. Update their membership duration
3. Or manually update their record

---

## Important Notes

### Member Renewal
- **7-Day Alert**: Members expire in 7 days → needs renewal
- **Expired**: Member date has passed → cannot attend
- **Active**: Member is current and can attend

### Staff Time Tracking
- Must "Time In" first
- Duration = Time Out - Time In
- Still logged in if no Time Out
- Logout prompts to Time Out if still logged in

### Data Storage
- All data saved in `Data` folder as JSON
- Automatic backup: save regularly
- No internet required

---

## Membership Types

| Duration | Cost Model | Best For |
|----------|-----------|----------|
| **Daily** | Per day pass | Drop-in visitors |
| **Monthly** | Monthly subscription | Regular users |
| **Yearly** | Annual membership | Dedicated members |

### Member Classifications

| Type | Description |
|------|-------------|
| **Student** | Student membership (may have discount) |
| **Regular** | Regular adult membership |

---

## Troubleshooting

### Can't Log In
- Check caps lock
- Verify username/password
- Default: owner/owner123 or staff/staff123

### Time Not Recording
- Click "Time In" first
- System time must be correct
- Check computer clock

### Member Not Showing
- Register member first
- Refresh the list
- Check if they're marked as active

### Data Lost
- Check `Data` folder exists
- Look for `.json` files
- Restart application
- May need to re-add data

---

## Tips & Best Practices

✓ **Do:**
- Change default passwords for security
- Regularly export reports for backup
- Monitor members needing renewal
- Keep staff time logs updated
- Update member information as needed

✗ **Don't:**
- Share owner login credentials
- Delete data files manually
- Leave staff logged in at end of day
- Forget to clock out

---

## Contact & Support

For issues or questions:
1. Check this guide first
2. Verify computer date/time is correct
3. Ensure proper file permissions
4. Contact system administrator

---

**System Version**: 1.0  
**Last Updated**: 2024  
**Framework**: .NET 10 Windows Forms
