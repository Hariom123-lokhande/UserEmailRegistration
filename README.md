# UserEmailRegistration – ASP.NET Core MVC

A POC (Proof of Concept) ASP.NET Core MVC application that allows an admin to register users and send them a registration email with their login credentials via SMTP.

---

## 📋 Features

- **Registration Form** with fields: First Name, Last Name, Email, Temporary Password
- **Two email sending modes:**
  - **Register User** – Sends a plain-text email with user details
  - **Register User via Template** – Sends an HTML email using `RegistrationTemplate.html` with dynamic placeholder replacement
- **Server-side validation** using Data Annotations
- **SMTP email sending** with configurable settings via `appsettings.json`
- **Exception handling** for email failures with user-friendly error messages
- **Anti-forgery token** protection on all POST actions

---

## 🏗️ Project Structure

```
UserEmailRegistration/
├── Controllers/
│   ├── HomeController.cs              # Error handling
│   └── RegistrationController.cs      # Registration form & email actions
├── Models/
│   ├── ErrorViewModel.cs              # Error page model
│   ├── RegistrationEmailSettings.cs   # SMTP configuration model
│   └── UserRegistrationViewModel.cs   # Registration form model with validations
├── Services/
│   ├── IRegistrationEmailService.cs   # Email service interface
│   └── RegistrationEmailService.cs    # Email service implementation
├── Views/
│   ├── Registration/
│   │   └── Index.cshtml               # Registration form view
│   └── Shared/
│       ├── _Layout.cshtml             # Main layout
│       ├── _Layout.cshtml.css         # Layout styles
│       ├── _ValidationScriptsPartial.cshtml
│       └── Error.cshtml               # Error page
├── wwwroot/
│   ├── css/site.css                   # Application styles
│   └── templates/
│       └── RegistrationTemplate.html  # HTML email template
├── appsettings.json                   # App configuration (SMTP settings)
├── Program.cs                         # Application entry point & DI setup
└── README.md
```

---

## 🔧 Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- An SMTP-enabled email account (e.g., Gmail with App Password)

---

## ⚙️ Configuration

Update the SMTP settings in `appsettings.json`:

```json
{
  "RegistrationEmail": {
    "SenderEmail": "your-email@gmail.com",
    "SenderDisplayName": "User Registration",
    "LoginUrl": "https://localhost:5001/login",
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "EnableSsl": true,
    "SmtpUsername": "your-email@gmail.com",
    "SmtpPassword": "your-app-password"
  }
}
```

> **Note:** For Gmail, you need to generate an [App Password](https://myaccount.google.com/apppasswords) (2FA must be enabled).

---

## 🚀 How to Run

```bash
# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run
```

Open your browser and navigate to `https://localhost:5001` (or the URL shown in the console).

---

## 📝 Registration Form Fields

| Field              | Validation Rules                                                                 |
|--------------------|----------------------------------------------------------------------------------|
| First Name         | Required, max 100 characters                                                     |
| Last Name          | Required, max 100 characters                                                     |
| Email              | Required, must be a valid email format, max 256 characters                       |
| Temporary Password | Required, min 10 chars, ≥1 uppercase, ≥1 lowercase, ≥1 digit, ≥1 special char   |

---

## 📧 Email Functionality

### 1. Register User (Plain Text)
Sends a plain-text email containing:
- First Name, Last Name
- Email
- Temporary Password
- Login Link

### 2. Register User via Template (HTML)
Reads `wwwroot/templates/RegistrationTemplate.html` and dynamically replaces the following placeholders:

| Placeholder          | Replaced With                     |
|----------------------|-----------------------------------|
| `{UserName}`         | FirstName + LastName              |
| `{FirstName}`        | First Name                        |
| `{LastName}`         | Last Name                         |
| `{Email}`            | Email Address                     |
| `{TemporaryPassword}`| Temporary Password                |
| `{ActivationLink}`   | Login URL from appsettings.json   |

---

## 🛡️ Server-Side Validations

- **Data Annotations** on `UserRegistrationViewModel` (`[Required]`, `[EmailAddress]`, `[StringLength]`, `[RegularExpression]`)
- **`IValidatableObject`** on `RegistrationEmailSettings` for cross-field SMTP credential validation
- **`ModelState.IsValid`** check in both controller actions before processing
- **`[ValidateAntiForgeryToken]`** on all POST endpoints for CSRF protection
- **Exception handling** with `try-catch` for email sending failures (`OperationCanceledException`, `FileNotFoundException`, generic `Exception`)

---

## 🧰 Technology Stack

- **Framework:** ASP.NET Core MVC (.NET 8.0)
- **Email:** System.Net.Mail (SMTP)
- **Validation:** Data Annotations + Server-side ModelState
---

## 📷 Screenshots

### 1. Registration Form UI
![Registration UI](./screenshots/Registration_UI.png)

### 2. HTML Email (via Template)
![HTML Email Template](./screenshots/HTML_Email_Template.png)

### 3. Plain Text Email
![Plain Text Email](./screenshots/Plain_Text_Email.png)
