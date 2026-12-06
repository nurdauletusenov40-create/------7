# 5–7 Minute Demo Script

## Minute 0:00–1:00 – Introduction
**Say:** “CampusConnect is an ASP.NET Core MVC student-management system.”

**Show:** Open the home page and briefly show the dashboard, navigation, and login/register buttons.

## Minute 1:00–2:00 – Registration and Login
**Say:** “A new visitor can register; the account is automatically assigned the Student role.”

**Click:** Register. Enter a new test name, email, and a strong temporary password. Submit and show the signed-in status.

**Click:** Logout, then login with an intentionally incorrect password. Show that login is rejected.

## Minute 2:00–3:30 – Authorization
**Say:** “Student accounts can view the application but cannot create or delete student profiles.”

**Click:** Students. Show the list and point out hidden create/edit/delete controls for a Student account.

**Open:** `/Students/Create` directly and show the Access Denied/login-protection result.

## Minute 3:30–4:30 – Search and Pagination
**Say:** “Search is performed on the server and pagination keeps the search parameter.”

**Click:** Students and enter a specialty or name. Show matching records.

**Click:** a page number or Next. Explain that the search text remains active.

## Minute 4:30–5:30 – CRUD and Upload
**Say:** “An Administrator can create, edit, and delete profiles.”

**Prepare:** Login using an administrator account created with environment variables.

**Click:** Create, enter valid student fields, upload a JPEG or PNG, and save. Open Details and show the image.

**Try:** Upload a `.txt` file in Edit or Create and show the validation rejection.

## Minute 5:30–6:30 – Validation and Production
**Say:** “Required fields are validated on the server.”

**Click:** Create and submit a blank or invalid form to show validation messages.

**Say:** “In Production, the application has HTTPS/HSTS and an exception handler, but never exposes stack traces.”

**Show:** `Program.cs`, `appsettings.Production.json`, the publish folder, and the test report.

## Minute 6:30–7:00 – Conclusion
**Say:** “The project was restored, built in Release, tested, published, and documented. Remaining browser checks are identified as manual tests.”

**Show:** Test report, bug-fix report, and the successful Release publish directory.
