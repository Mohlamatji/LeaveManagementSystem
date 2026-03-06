# Employee Leave Management System

## 📦 Overview
A web-based system to manage employee leave requests, balances, and approvals.  
It demonstrates workflow automation, role-based access, and email notifications.

## 🚀 Tech Stack
- **Backend:** C# ASP.NET Core MVC  
- **Database:** SQL Server (via Entity Framework Core)  
- **Frontend:** Razor Views + Bootstrap  
- **Email Notifications:** SMTP integration  

## 🔑 Features
- Employees can submit leave requests (vacation, sick, study leave).  
- Managers can approve or reject requests.  
- Admins can view all requests and generate reports.  
- Track leave balances per employee.  
- Automated email notifications for approvals/rejections.  

## 🗄️ Database Schema
| Table          | Key Columns                                   |
|----------------|-----------------------------------------------|
| Users          | UserID, Name, Role, Email                     |
| LeaveRequests  | RequestID, UserID, StartDate, EndDate, Type, Status |
| LeaveBalances  | BalanceID, UserID, LeaveType, RemainingDays   |

## ⚙️ Installation
1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/LeaveManagementSystem.git
