# LearnApp API Documentation

This document describes the HTTP API exposed by the backend in this repository. Endpoints are grouped by controller and include request/response shapes based on DTOs and Models found in the codebase.

## Authentication - `api/auth`

### Register
- URL: `POST /api/auth/register`
- Auth: None
- Body (RegisterDto):
  - `FullName` (string)
  - `Email` (string)
  - `Password` (string)
  - `College` (string)
  - `Department` (string)
  - `Year` (int)
  - `Cgpa` (decimal)
  - `Backlogs` (int)
- Success (200 OK):
  - When SMTP configured: `{ "message": "Registration successful! Check your email for the verification OTP.", "requiresOtp": true }`
  - When SMTP not configured: `{ "message": "Registration successful! You can now log in.", "requiresOtp": false }`

### Verify OTP
- URL: `POST /api/auth/verify-otp`
- Auth: None
- Body (VerifyOtpDto): `{ "Email": "user@example.com", "OtpCode": "123456" }`
- Success (200 OK): `{ "message": "Email verified successfully! You can now log in." }`

### Resend OTP
- URL: `POST /api/auth/resend-otp`
- Auth: None
- Body (ResendOtpDto): `{ "Email": "user@example.com" }`
- Success (200 OK): `{ "message": "A new OTP has been sent to your email." }`

### Send OTP (ad-hoc)
- URL: `POST /api/auth/send-otp`
- Auth: None
- Body (SendOtpDto): `{ "Email": "user@example.com", "Name": "John Doe" }`
- Success (200 OK): `{ "message": "OTP sent successfully!" }`

### Login
- URL: `POST /api/auth/login`
- Auth: None
- Body (LoginDto): `{ "Email": "user@example.com", "Password": "password" }`
- Success (200 OK):
```json
{
  "token": "<jwt>",
  "role": "Student",
  "userId": 123,
  "name": "John Doe",
  "email": "john@example.com"
}
```

---

## Admin & Student Management - `api/admin`
Note: `AdminController` is decorated with `[Authorize(Roles = "Admin,Student")]`. A valid JWT is required. Some operations are intended for admins (Create Internship, Accept/Reject applications, etc.).

### Get internship applicants
- URL: `GET /api/admin/internship-applicants/{internshipId}`
- Auth: JWT (Role: Admin/Student)
- Response (200): list of applicants with fields: `ApplicationId`, `Status`, `AppliedAt`, `StudentName`, `Email`, `Cgpa`, `Backlogs`.

### Create internship (Admin)
- URL: `POST /api/admin/internship`
- Auth: JWT
- Body (AdminCreateInternshipDto):
  - `Title` (string)
  - `Domain` (string)
  - `Description` (string)
  - `MinCgpa` (double)
  - `MaxBacklogs` (int)
  - `Duration` (string)
- Success (200): `{ "message": "Internship placement published successfully.", "internshipId": <id> }`

### Dashboard statistics
- URL: `GET /api/admin/dashboard-stats`
- Auth: JWT
- Success (200): `{ "total": <int>, "pending": <int>, "accepted": <int>, "rejected": <int>, "completed": <int>, "internships": <int>, "students": <int> }`

### List applications
- URL: `GET /api/admin/applications?status={status}`
- Auth: JWT
- Response: list of applications with nested `Student` and `Internship` details.

### Accept application
- URL: `PUT /api/admin/applications/{id}/accept`
- Auth: JWT
- Success (200): `{ "message": "Application accepted and student notified by email." }`

### Reject application
- URL: `PUT /api/admin/applications/{id}/reject`
- Auth: JWT
- Success (200): `{ "message": "Application rejected and student notified by email." }`

### Issue certificate / mark complete
- URL: `PUT /api/admin/applications/{id}/complete`
- Auth: JWT
- Body (IssueCertificateDto): `{ "CertificateUrl": "https://.../cert.pdf" }`
- Success (200): `{ "message": "Certificate issued and student notified by email." }`

### Add material
- URL: `POST /api/admin/materials`
- Auth: JWT
- Body (AdminMaterialDto):
  - `InternshipId` (int)
  - `ChapterNumber` (int)
  - `ChapterName` (string)
  - `Description` (string)
  - `ReadingLink` (string)
- Success (200): returns created `material` object (fields: `materialId`, `internshipId`, `title`, `description`, `link`, `materialType`, `uploadedAt`).

### Delete material
- URL: `DELETE /api/admin/materials/{id}`
- Auth: JWT
- Success (200): `{ "message": "Material removed successfully." }`

### Get materials for internship
- URL: `GET /api/admin/materials/{internshipId}`
- Auth: JWT
- Success (200): list of `Material` objects.

### Add assessment question
- URL: `POST /api/admin/assessments/add-question`
- Auth: JWT
- Body (AdminQuestionDto):
  - `InternshipId` (int)
  - `QuestionText` (string)
  - `OptionA` (string)
  - `OptionB` (string)
  - `OptionC` (string)
  - `OptionD` (string)
  - `CorrectOption` (string)
- Success (200): `{ "message": "Assessment question successfully saved to the quiz bank." }`

### Get assessment for student
- URL: `GET /api/admin/assessments/take/{internshipId}`
- Auth: JWT
- Success (200): `{ "assessmentId": <int>, "title": "...", "minimumPassingScore": <int>, "questions": [ { "questionId":..., "questionText":"...", "optionA":"...", "optionB":"...", "optionC":"...", "optionD":"...", "correctOption":"A" } ] }`

### Toggle material progress (admin proxy)
- URL: `POST /api/admin/materials/toggle-progress`
- Auth: JWT
- Body (dynamic): `{ "studentId": <int>, "materialId": <int>, "isCompleted": <bool> }`
- Success (200): `{ "message": "Progress node synchronized successfully." }`

### Submit assessment score
- URL: `POST /api/admin/assessments/submit-score`
- Auth: JWT
- Body: `dynamic` (project-specific)
- Success (200): `{ "message": "Evaluation metrics recorded permanently." }`

### Submit feedback (admin route)
- URL: `POST /api/admin/feedback/submit`
- Auth: JWT
- Body (dynamic): `{ "internshipId": <int>, "rating": <int>, "comment": "..." }`
- Success (200): `{ "message": "Feedback response recorded successfully." }`

### Get feedback for internship
- URL: `GET /api/admin/feedback/{internshipId}`
- Auth: JWT
- Success (200): list of feedback items with `FeedbackId`, `Rating`, `Comment`, `SubmittedAt`, `Student`.

### List students
- URL: `GET /api/admin/students`
- Auth: JWT
- Success (200): list of students with `Id`, `FullName`, `Email`, `College`, `Department`, `Year`, `Cgpa`, `Backlogs`, `IsEmailVerified`.

### Delete internship
- URL: `DELETE /api/admin/internship/{id}`
- Auth: JWT
- Success (200): `{ "message": "Internship track entry dropped from master data records." }`

### Complete track by student (student self-complete)
- URL: `PUT /api/admin/applications/complete-by-student/track/{internshipId}`
- Auth: JWT
- Success (200): `{ "message": "Track registry updated to Completed. Admin index records refreshed successfully." }`

---

## Internships - `api/internship`

### Get all internships
- URL: `GET /api/internship`
- Auth: None
- Success (200): list of `Internship` objects (see Models: `Internship` fields: `InternshipId`, `Title`, `Description`, `Domain`, `Duration`, `Location`, `MinCgpa`, `MaxBacklogs`, `MaxSlots`, `FilledSlots`, `Deadline`, `IsActive`, `CreatedAt`).

### Create internship (alternate)
- URL: `POST /api/internship`
- Auth: None (controller does not require auth) — body: `Internship` model JSON.

---

## Progress - `api/progress`

### Toggle progress (student)
- URL: `POST /api/progress/toggle`
- Auth: None (controller does not require auth) — body: `ProgressToggleDto`:
  - `StudentId` (int)
  - `MaterialId` (int)
- Success (200): `{ "completed": true|false, "message": "..." }`

### Get track percentage
- URL: `GET /api/progress/percentage/{studentId}/{internshipId}`
- Auth: None
- Success (200): `{ "progressPercentage": <int> }`

---

## Student Profile - `api/studentprofile`
All endpoints require a valid JWT.

### Get profile
- URL: `GET /api/studentprofile/profile`
- Auth: JWT
- Success (200): `{ "Id":..., "FullName":"...", "Email":"...", "Role":"...", "Cgpa":..., "Backlogs":..., "College":"...", "Department":"...", "Year":... }`

### Update profile
- URL: `PUT /api/studentprofile/profile`
- Auth: JWT
- Body (UpdateProfileDto): `FullName`, `College`, `Department`, `Year`, `Cgpa`, `Backlogs`
- Success (200): `{ "message": "Profile updated successfully." }`

### Get eligible internships
- URL: `GET /api/studentprofile/internships`
- Auth: JWT
- Success (200): filtered internships eligible for the student.

### Apply to internship
- URL: `POST /api/studentprofile/apply/{internshipId}`
- Auth: JWT
- Success (200): `{ "message": "Application submitted successfully!" }`

### Get my applications
- URL: `GET /api/studentprofile/applications`
- Auth: JWT
- Success (200): list of applications with nested internship info.

### Get materials (for accepted students)
- URL: `GET /api/studentprofile/materials/{internshipId}`
- Auth: JWT
- Success (200): list of `Material` objects (only if user has an Accepted application).

### Feedback status
- URL: `GET /api/studentprofile/feedback-status/{internshipId}`
- Auth: JWT
- Success (200): `{ "isOpen": true|false }`

### Submit feedback (student)
- URL: `POST /api/studentprofile/feedback`
- Auth: JWT
- Body (CreateFeedbackDto): `InternshipId`, `Rating`, `Comment`
- Success (200): `{ "message": "Feedback submitted successfully!" }`

---

## Schemas (DTOs / Models)

- `RegisterDto`:
  - `FullName` (string)
  - `Email` (string)
  - `Password` (string)
  - `College` (string)
  - `Department` (string)
  - `Year` (int)
  - `Cgpa` (decimal)
  - `Backlogs` (int)

- `LoginDto`:
  - `Email` (string)
  - `Password` (string)

- `SendOtpDto`:
  - `Email` (string)
  - `Name` (string)

- `VerifyOtpDto`:
  - `Email` (string)
  - `OtpCode` (string)

- `ResendOtpDto`:
  - `Email` (string)

- `AdminCreateInternshipDto`:
  - `Title`, `Domain`, `Description`, `MinCgpa` (double), `MaxBacklogs` (int), `Duration` (string)

- `AdminMaterialDto`:
  - `InternshipId`, `ChapterNumber`, `ChapterName`, `Description`, `ReadingLink`

- `AdminQuestionDto`:
  - `InternshipId`, `QuestionText`, `OptionA`, `OptionB`, `OptionC`, `OptionD`, `CorrectOption`

- `IssueCertificateDto`:
  - `CertificateUrl` (string)

- `ProgressToggleDto`:
  - `StudentId` (int)
  - `MaterialId` (int)

- `Internship` model fields (summary): `InternshipId`, `Title`, `Description`, `Domain`, `Duration`, `Location`, `MinCgpa`, `MaxBacklogs`, `MaxSlots`, `FilledSlots`, `Deadline`, `IsActive`, `CreatedAt`.

- `Material` model fields: `MaterialId`, `InternshipId`, `Title`, `Description`, `Link`, `MaterialType`, `UploadedAt`.

---

## Notes & Next Steps
- This document is generated from controller and DTO/model definitions found in the codebase. Some DTO definitions are duplicated across files; authoritative definitions live in `DTOs/AppDtos.cs` and `DTO's/*` files.
- Next steps I can take for you:
  - Add example curl / HTTPie requests for each endpoint.
  - Generate an OpenAPI (Swagger) spec file from this mapping.
  - Add response schemas with examples for each route.

---

Generated from the repository source code.
