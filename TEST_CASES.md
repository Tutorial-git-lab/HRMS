# HRMS Test Cases

## 1. Authentication & Authorization

| ID | Scenario | Steps | Expected Result |
|----|----------|-------|-----------------|
| AUTH-01 | **Login as Admin** | 1. Go to Login Page<br>2. Enter `admin@hrms.com` / `Admin@123`<br>3. Click Login | Redirected to Home/Dashboard. Admin menu visible. |
| AUTH-02 | **Login as Employee** | 1. Go to Login Page<br>2. Enter Employee credentials<br>3. Click Login | Redirected to Home. Only Employee menu visible. |
| AUTH-03 | **Unauthorized Access** | 1. Login as Employee<br>2. Try to access `/Employee` (HR-only) | Access Denied / Redirected to Login or Home. |

## 2. Employee Management (HR Only)

| ID | Scenario | Steps | Expected Result |
|----|----------|-------|-----------------|
| EMP-01 | **Add Employee** | 1. HR > Employees > Add New<br>2. Fill details (Name, Email, Role, etc.)<br>3. Submit | Employee created. **Leave Balance initialized** (10 Sick, 15 Vacation). |
| EMP-02 | **Edit Employee** | 1. HR > Employees > Edit<br>2. Change Salary/Job Title<br>3. Save | details updated in list. |
| EMP-03 | **Delete Employee** | 1. HR > Employees > Delete | Employee removed from list and DB. |

## 3. Attendance Tracking

| ID | Scenario | Steps | Expected Result |
|----|----------|-------|-----------------|
| ATT-01 | **Clock In** | 1. Employee > Attendance > Clock In | Status updates to "Clocked In". Time recorded. |
| ATT-02 | **Double Clock In** | 1. Employee > Clock In again | Error message: "Already clocked in". |
| ATT-03 | **Clock Out** | 1. Employee > Clock Out | Status updates to "Clocked Out". **Total Hours** calculated. |
| ATT-04 | **Clock Out without In** | 1. New Day > Clock Out immediately | Error: "Must clock in first". |

## 4. Leave Management

| ID | Scenario | Steps | Expected Result |
|----|----------|-------|-----------------|
| LEAVE-01 | **Submit Valid Leave** | 1. Employee > Leave > Apply<br>2. Select dates (e.g., 2 days)<br>3. Submit | Request saved as "Pending". |
| LEAVE-02 | **Insufficient Balance** | 1. Employee > Apply<br>2. Select 20 days (Balance is 15)<br>3. Submit | Error: "Insufficient leave balance". |
| LEAVE-03 | **Overlapping Leave** | 1. Employee > Apply for dates already booked<br>2. Submit | Error: "Dates overlap". |
| LEAVE-04 | **Approve Leave** | 1. HR > Leave Requests > Approve | Status -> "Approved". **Balance Deducted** from Employee. |

## 5. Reporting

| ID | Scenario | Steps | Expected Result |
|----|----------|-------|-----------------|
| RPT-01 | **Export Attendance PDF** | 1. HR > Reports > Attendance > Export PDF | `Attendance.pdf` downloaded. Contains table data. |
| RPT-02 | **Export Leave Excel** | 1. HR > Reports > Leave > Export Excel | `LeaveReport.xlsx` downloaded. Data matches UI. |
