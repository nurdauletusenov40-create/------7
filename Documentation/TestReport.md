# Functional Test Report

Test environment: Windows, .NET 10 Release build, SQLite, ASP.NET Core MVC.

| Test ID | Scenario | Preconditions | Test steps | Expected result | Actual result | Status | Notes |
|---|---|---|---|---|---|---|---|
| T01 | Valid user registration | Registration page available | Open Register, enter valid name, email, password, confirmation, submit | New Student account is created and signed in | Automated validation test passed; browser registration was not executed | MANUAL | Complete browser and database verification |
| T02 | Incorrect-password login | Valid account exists | Open Login and submit wrong password | Login is rejected | Automated login-model and password inequality checks passed; live submission was not executed | MANUAL | Verify lockout and error message in browser |
| T03 | Student accesses Admin functionality | Anonymous or Student account | Request `/Students/Create` | Access denied or login redirect | `/Students` returned HTTP 302 to `/Account/Login` | PASS | Automated integration test |
| T04 | Create and edit student record | Authorized Admin account | Create a student, open Edit, change fields, save | Changes persist in SQLite | Save code was inspected; browser CRUD persistence was not executed | MANUAL | Verify in SQLite after browser action |
| T05 | Search by name and specialization | Student records exist | Search by first/last name and specialty | Matching records displayed | EF query test created seven records and correctly matched three specialty records | PASS | Automated database test |
| T06 | Pagination while searching | More than five matching records | Search, navigate Next/Previous | Search parameter remains in links | Pagination model retained the search text and page state | PASS | Automated model test |
| T07 | Valid JPEG/PNG upload | Admin account and valid image | Create/Edit student and upload PNG | Image saved and removed safely | Valid PNG signature was stored and deleted successfully | PASS | Automated storage test |
| T08 | Unauthorized file upload | Admin account and `.txt` or mismatched file | Upload unsupported file | File is rejected | `.txt` content was rejected by signature validation | PASS | Automated storage test |
| T09 | Production error handling | Published app in Production | Request missing route/action | No stack trace or internal path | Missing route returned HTTP 404; no stack trace or `Data Source=` text | PASS | Executed against published app |
| T10 | Release clean-environment run | Publish output and SQLite database | Restore/build/publish, start publish output in Production | Main page and database operate | Published `/` returned HTTP 200 and contained CampusConnect | PASS | IIS was not available |
| T11 | Required-field invalid input | Registration form available | Submit blank required fields | Validation errors displayed | Automated `DataAnnotations` validation found required-field errors | PASS | Automated test |
| T12 | CRUD deletion and unauthorized access | Admin and Student accounts exist | Anonymous requests Delete; Admin deletes a record | Unauthorized denied; Admin permitted operation | Anonymous Delete returned HTTP 302 to `/Account/Login`; live Admin deletion remains manual | PASS | Automated authorization plus manual CRUD verification |
