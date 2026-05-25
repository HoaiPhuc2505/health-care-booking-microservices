# HealthCare Booking System - Microservices

## 1. Giới thiệu

**HealthCare Booking System** là hệ thống đặt lịch khám sức khỏe trực tuyến được xây dựng theo kiến trúc **Microservice**.

Hệ thống hỗ trợ bệnh nhân đăng ký tài khoản, đăng nhập, xem chuyên khoa, xem bác sĩ, đặt lịch khám, thanh toán, nhận thông báo và chat với nhân viên tư vấn. Ngoài ra, hệ thống còn có khu vực quản trị dành cho Admin để quản lý bác sĩ, chuyên khoa, lịch hẹn, chat tư vấn và theo dõi dashboard thống kê.

Đồ án được xây dựng cho môn **Kiến trúc và Thiết kế phần mềm**.

---

## 2. Mục tiêu đồ án

Đồ án tập trung vào các mục tiêu chính:

- Xây dựng hệ thống web đặt lịch khám sức khỏe.
- Áp dụng kiến trúc Microservice cơ bản.
- Tách chức năng thành các service độc lập.
- Sử dụng API Gateway để điều hướng request.
- Mỗi service có database riêng.
- Xây dựng giao diện WebClient bằng ASP.NET Core MVC.
- Tích hợp các chức năng nâng cao như Google Login, OTP, VNPay sandbox, Chat tư vấn và Dashboard.

---

## 3. Kiến trúc hệ thống

Hệ thống được chia thành nhiều service độc lập:

```text
WebClient
   |
   v
ApiGateway
   |
   |-- UserService
   |-- DoctorService
   |-- AppointmentService
   |-- NotificationService
   |-- PaymentService
   |-- ChatService
```

Trong đó:

- `WebClient` là giao diện người dùng.
- `ApiGateway` là cổng điều hướng request.
- Các service phía sau xử lý từng nghiệp vụ riêng.
- Mỗi service có database riêng để đảm bảo tính độc lập.

---

## 4. Công nghệ sử dụng

- ASP.NET Core Web API
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server LocalDB
- Ocelot API Gateway
- BCrypt.Net-Next
- Google OAuth Login
- VNPay Sandbox
- Chart.js
- Bootstrap
- Swagger / OpenAPI
- Visual Studio 2022
- Git / GitHub

---

## 5. Cấu trúc solution

```text
HealthCareBookingSystem
├── ApiGateway
├── UserService
├── DoctorService
├── AppointmentService
├── NotificationService
├── PaymentService
├── ChatService
├── WebClient
├── HealthCareBookingSystem.sln
├── README.md
└── .gitignore
```

---

## 6. Các service chính

### 6.1. UserService

`UserService` chịu trách nhiệm quản lý người dùng trong hệ thống.

Chức năng chính:

- Đăng ký tài khoản.
- Đăng nhập bằng email và mật khẩu.
- Mã hóa mật khẩu bằng BCrypt.
- Lấy danh sách người dùng.
- Lấy thông tin người dùng theo ID.
- Tìm người dùng theo email.
- Cập nhật người dùng.
- Xóa người dùng.
- Phân quyền người dùng theo vai trò `Patient` và `Admin`.

Database:

```text
HealthCare_UserDb
```

---

### 6.2. DoctorService

`DoctorService` chịu trách nhiệm quản lý chuyên khoa và bác sĩ.

Chức năng chính:

- Quản lý chuyên khoa.
- Thêm, sửa, xóa chuyên khoa.
- Quản lý bác sĩ.
- Thêm, sửa, xóa bác sĩ.
- Xem danh sách bác sĩ.
- Xem bác sĩ theo chuyên khoa.
- Kiểm tra bác sĩ tồn tại khi đặt lịch.

Database:

```text
HealthCare_DoctorDb
```

---

### 6.3. AppointmentService

`AppointmentService` chịu trách nhiệm quản lý lịch hẹn khám bệnh.

Chức năng chính:

- Tạo lịch hẹn khám.
- Xem toàn bộ lịch hẹn.
- Xem lịch hẹn theo bệnh nhân.
- Xem lịch hẹn theo bác sĩ.
- Cập nhật trạng thái lịch hẹn.
- Hủy lịch hẹn.
- Kiểm tra bệnh nhân tồn tại thông qua `UserService`.
- Kiểm tra bác sĩ tồn tại thông qua `DoctorService`.
- Kiểm tra trùng lịch bác sĩ.
- Không cho đặt lịch trong quá khứ.
- Giới hạn khung giờ khám hợp lệ.
- Gọi `NotificationService` để tạo thông báo khi lịch hẹn thay đổi.

Database:

```text
HealthCare_AppointmentDb
```

---

### 6.4. NotificationService

`NotificationService` chịu trách nhiệm quản lý thông báo cho người dùng.

Chức năng chính:

- Tạo thông báo.
- Xem danh sách thông báo.
- Xem thông báo theo người dùng.
- Đánh dấu thông báo đã đọc.
- Xóa thông báo.

Database:

```text
HealthCare_NotificationDb
```

---

### 6.5. PaymentService

`PaymentService` chịu trách nhiệm quản lý thanh toán lịch khám.

Chức năng chính:

- Tạo giao dịch thanh toán.
- Thanh toán giả lập.
- Tích hợp VNPay sandbox.
- Xem lịch sử thanh toán theo người dùng.
- Xem thanh toán theo lịch hẹn.
- Cập nhật trạng thái thanh toán.
- Lưu mã giao dịch và thời gian thanh toán.

Database:

```text
HealthCare_PaymentDb
```

---

### 6.6. ChatService

`ChatService` chịu trách nhiệm quản lý chat tư vấn giữa bệnh nhân và nhân viên tư vấn.

Chức năng chính:

- Bệnh nhân gửi tin nhắn tư vấn.
- Admin xem danh sách người dùng đã nhắn tin.
- Admin xem hội thoại theo từng người dùng.
- Admin trả lời tin nhắn.
- Đánh dấu tin nhắn đã đọc.
- Xóa tin nhắn.

Database:

```text
HealthCare_ChatDb
```

---

### 6.7. ApiGateway

`ApiGateway` sử dụng **Ocelot** để điều hướng request từ `WebClient` đến các service phía sau.

Ví dụ:

```text
https://localhost:7000/api/users          -> UserService
https://localhost:7000/api/doctors        -> DoctorService
https://localhost:7000/api/specialties    -> DoctorService
https://localhost:7000/api/appointments   -> AppointmentService
https://localhost:7000/api/notifications  -> NotificationService
https://localhost:7000/api/payments       -> PaymentService
https://localhost:7000/api/chatmessages   -> ChatService
```

---

### 6.8. WebClient

`WebClient` là giao diện người dùng được xây dựng bằng **ASP.NET Core MVC**.

Chức năng phía bệnh nhân:

- Đăng ký tài khoản.
- Đăng nhập bằng email và mật khẩu.
- Đăng nhập / đăng ký bằng Google.
- Xác thực OTP khi đăng nhập.
- Xem danh sách chuyên khoa.
- Xem danh sách bác sĩ.
- Đặt lịch khám.
- Xem lịch hẹn của tôi.
- Hủy lịch hẹn.
- Thanh toán lịch khám.
- Xem lịch sử thanh toán.
- Xem thông báo.
- Chat với nhân viên tư vấn.

Chức năng phía Admin:

- Dashboard thống kê.
- Quản lý lịch hẹn.
- Xác nhận lịch hẹn.
- Hoàn thành lịch hẹn.
- Hủy lịch hẹn.
- Quản lý chuyên khoa.
- Quản lý bác sĩ.
- Quản lý chat tư vấn.

---

## 7. Database

Hệ thống sử dụng mô hình **database riêng cho từng service**.

```text
UserService          -> HealthCare_UserDb
DoctorService        -> HealthCare_DoctorDb
AppointmentService   -> HealthCare_AppointmentDb
NotificationService  -> HealthCare_NotificationDb
PaymentService       -> HealthCare_PaymentDb
ChatService          -> HealthCare_ChatDb
```

Cách tổ chức này giúp mỗi service độc lập hơn, phù hợp với kiến trúc Microservice.

---

## 8. Port cấu hình hiện tại

```text
ApiGateway:           https://localhost:7000
WebClient:            https://localhost:7200

UserService:          https://localhost:7181
DoctorService:        https://localhost:7023
AppointmentService:   https://localhost:7151
NotificationService:  https://localhost:7161
PaymentService:       https://localhost:7024
ChatService:          https://localhost:7226
```

---

## 9. Cách chạy project

### Bước 1: Clone project

```bash
git clone <repository-url>
```

### Bước 2: Mở solution

Mở file sau bằng Visual Studio 2022:

```text
HealthCareBookingSystem.sln
```

### Bước 3: Kiểm tra connection string

Mỗi service có file `appsettings.json` riêng.

Ví dụ:

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=HealthCare_UserDb;Trusted_Connection=True;TrustServerCertificate=True"
```

### Bước 4: Chạy migration cho từng service

Trong **Package Manager Console**, chọn lần lượt từng project:

```text
UserService
DoctorService
AppointmentService
NotificationService
PaymentService
ChatService
```

Sau đó chạy:

```powershell
Update-Database
```

Nếu chưa có migration thì chạy:

```powershell
Add-Migration InitialCreate
Update-Database
```

### Bước 5: Cấu hình Multiple Startup Projects

Trong Visual Studio:

```text
Right click Solution
-> Properties
-> Common Properties
-> Startup Project
-> Multiple startup projects
```

Chọn `Start` cho:

```text
WebClient
ApiGateway
UserService
DoctorService
AppointmentService
NotificationService
PaymentService
ChatService
```

### Bước 6: Tắt tự mở Swagger cho service phụ

Để khi demo chỉ mở WebClient, trong các project service phụ nên đặt:

```json
"launchBrowser": false
```

Chỉ giữ `WebClient` là:

```json
"launchBrowser": true
```

### Bước 7: Chạy hệ thống

Mở WebClient:

```text
https://localhost:7200
```

---

## 10. Cấu hình Google Login

Hệ thống hỗ trợ đăng nhập / đăng ký bằng Google OAuth.

Vì repository là public, không lưu `ClientSecret` trực tiếp trong `appsettings.json`.

Cấu hình Google bằng **User Secrets** trong project `WebClient`.

Trong Visual Studio:

```text
Right click WebClient
-> Manage User Secrets
```

Thêm cấu hình:

```json
{
  "Authentication:Google:ClientId": "YOUR_GOOGLE_CLIENT_ID",
  "Authentication:Google:ClientSecret": "YOUR_GOOGLE_CLIENT_SECRET"
}
```

Trong Google Cloud Console, cấu hình Authorized redirect URI:

```text
https://localhost:7200/signin-google
```

Luồng xử lý:

```text
Người dùng bấm Đăng nhập với Google
        |
        v
Google xác thực
        |
        v
WebClient lấy email
        |
        v
Kiểm tra email trong UserService
        |
        |-- Nếu email đã tồn tại -> đăng nhập
        |-- Nếu email chưa tồn tại -> tạo tài khoản Patient mới
```

---

## 11. Đăng nhập và bảo mật

Hệ thống hỗ trợ:

- Đăng ký tài khoản bằng email và mật khẩu.
- Đăng nhập bằng email và mật khẩu.
- Mã hóa mật khẩu bằng BCrypt.
- Xác thực 2 lớp bằng OTP giả lập khi đăng nhập.
- Đăng nhập / đăng ký bằng Google OAuth.
- Phân quyền `Patient` và `Admin`.

Trong môi trường demo, OTP được hiển thị trực tiếp trên giao diện.

Trong triển khai thực tế, OTP có thể được gửi qua:

- Email.
- SMS.
- Ứng dụng xác thực như Google Authenticator.

---

## 12. Tài khoản và phân quyền

Hệ thống có 2 vai trò:

```text
Patient
Admin
```

Tài khoản đăng ký từ giao diện mặc định là:

```text
Patient
```

Để tạo tài khoản Admin trong môi trường demo, có thể cập nhật trực tiếp cột `Role` trong bảng `Users`.

Ví dụ sửa:

```text
Patient
```

thành:

```text
Admin
```

---

## 13. Các API chính

### 13.1. UserService

```text
GET    /api/users
GET    /api/users/{id}
GET    /api/users/email/{email}
POST   /api/users/register
POST   /api/users/login
PUT    /api/users/{id}
DELETE /api/users/{id}
```

---

### 13.2. DoctorService - Specialties

```text
GET    /api/specialties
GET    /api/specialties/{id}
POST   /api/specialties
PUT    /api/specialties/{id}
DELETE /api/specialties/{id}
```

---

### 13.3. DoctorService - Doctors

```text
GET    /api/doctors
GET    /api/doctors/{id}
GET    /api/doctors/specialty/{specialtyId}
POST   /api/doctors
PUT    /api/doctors/{id}
DELETE /api/doctors/{id}
```

---

### 13.4. AppointmentService

```text
GET  /api/appointments
GET  /api/appointments/{id}
GET  /api/appointments/patient/{patientId}
GET  /api/appointments/doctor/{doctorId}
POST /api/appointments
PUT  /api/appointments/{id}/status
PUT  /api/appointments/{id}/cancel
```

---

### 13.5. NotificationService

```text
GET    /api/notifications
GET    /api/notifications/{id}
GET    /api/notifications/user/{userId}
POST   /api/notifications
PUT    /api/notifications/{id}/read
DELETE /api/notifications/{id}
```

---

### 13.6. PaymentService

```text
GET    /api/payments
GET    /api/payments/{id}
GET    /api/payments/user/{userId}
GET    /api/payments/appointment/{appointmentId}
POST   /api/payments
POST   /api/payments/vnpay-create
GET    /api/payments/vnpay-return
PUT    /api/payments/{id}/status
PUT    /api/payments/{id}/success
PUT    /api/payments/{id}/failed
DELETE /api/payments/{id}
```

---

### 13.7. ChatService

```text
GET    /api/chatmessages
GET    /api/chatmessages/conversation/{userId}
GET    /api/chatmessages/users
GET    /api/chatmessages/unread-count
GET    /api/chatmessages/unread-count/{userId}
POST   /api/chatmessages
PUT    /api/chatmessages/conversation/{userId}/read-by-admin
PUT    /api/chatmessages/conversation/{userId}/read-by-patient
DELETE /api/chatmessages/{id}
```

---

## 14. Luồng đặt lịch khám

```text
Patient
  |
  v
WebClient
  |
  v
ApiGateway
  |
  v
AppointmentService
  |
  |-- gọi UserService để kiểm tra PatientId
  |-- gọi DoctorService để kiểm tra DoctorId
  |-- kiểm tra trùng lịch
  |-- kiểm tra ngày giờ hợp lệ
  |-- lưu lịch hẹn vào HealthCare_AppointmentDb
  |
  v
NotificationService
  |
  v
Lưu thông báo vào HealthCare_NotificationDb
```

---

## 15. Quy tắc đặt lịch

Hệ thống áp dụng các quy tắc nghiệp vụ:

- Không cho đặt lịch trong quá khứ.
- Không cho đặt trùng bác sĩ cùng ngày giờ.
- Chỉ cho đặt lịch trong khung giờ hợp lệ:
  - 08:00 - 11:00
  - 13:00 - 16:00
- Mỗi lịch cách nhau 30 phút.
- Không cho hủy lịch đã hoàn thành.

---

## 16. Luồng thanh toán VNPay sandbox

```text
Patient
  |
  v
WebClient
  |
  v
ApiGateway
  |
  v
PaymentService
  |
  |-- tạo giao dịch Pending
  |-- tạo VNPay payment URL
  |
  v
VNPay Sandbox
  |
  v
PaymentService vnpay-return
  |
  |-- xác thực chữ ký
  |-- cập nhật Success/Failed
  |
  v
WebClient hiển thị kết quả thanh toán
```

Hệ thống hiện hỗ trợ:

- Thanh toán giả lập.
- Thanh toán VNPay sandbox.
- Lưu lịch sử thanh toán theo người dùng.

---

## 17. Luồng chat tư vấn

```text
Patient
  |
  v
WebClient
  |
  v
ApiGateway
  |
  v
ChatService
  |
  v
HealthCare_ChatDb

Admin
  |
  v
WebClient
  |
  v
ApiGateway
  |
  v
ChatService
  |
  v
Xem hội thoại và phản hồi
```

Chức năng chat hiện tại là dạng lưu trữ hội thoại trong database, chưa sử dụng real-time SignalR.

---

## 18. Dashboard Admin

Dashboard Admin hiển thị:

- Tổng số chuyên khoa.
- Tổng số bác sĩ.
- Tổng số lịch hẹn.
- Số lịch đang chờ xác nhận.
- Số lịch đã xác nhận.
- Số lịch đã hoàn thành.
- Số lịch đã hủy.

Dashboard sử dụng **Chart.js** để trực quan hóa trạng thái lịch hẹn.

---

## 19. Chức năng đã hoàn thành

### Patient

- Đăng ký tài khoản.
- Đăng nhập bằng email và mật khẩu.
- Đăng nhập / đăng ký bằng Google.
- Xác thực OTP khi đăng nhập.
- Xem chuyên khoa.
- Xem danh sách bác sĩ.
- Đặt lịch khám.
- Xem lịch hẹn của tôi.
- Hủy lịch hẹn.
- Thanh toán lịch khám.
- Xem lịch sử thanh toán.
- Xem thông báo.
- Chat với nhân viên tư vấn.

### Admin

- Dashboard thống kê.
- Quản lý lịch hẹn.
- Xác nhận lịch hẹn.
- Hoàn thành lịch hẹn.
- Hủy lịch hẹn.
- Quản lý chuyên khoa.
- Quản lý bác sĩ.
- Quản lý chat tư vấn.

---

## 20. Giao diện hệ thống

WebClient được xây dựng với giao diện MVC sử dụng Bootstrap và CSS tùy chỉnh.

Các giao diện chính:

- Trang chủ.
- Đăng nhập.
- Đăng ký.
- Xác thực OTP.
- Danh sách chuyên khoa.
- Danh sách bác sĩ.
- Đặt lịch khám.
- Lịch hẹn của tôi.
- Thanh toán.
- Lịch sử thanh toán.
- Thông báo.
- Chat tư vấn.
- Dashboard Admin.
- Quản lý lịch hẹn.
- Quản lý bác sĩ.
- Quản lý chuyên khoa.
- Quản lý chat.

---

## 21. Ghi chú khi demo

Khi demo, nên chạy tất cả project dưới dạng Multiple Startup Projects nhưng chỉ để WebClient tự mở trình duyệt.

Các service phụ vẫn chạy nền để WebClient gọi API thông qua ApiGateway.

Nếu cần kiểm tra Swagger, có thể mở thủ công:

```text
UserService:          https://localhost:7181/swagger/index.html
DoctorService:        https://localhost:7023/swagger/index.html
AppointmentService:   https://localhost:7151/swagger/index.html
NotificationService:  https://localhost:7161/swagger/index.html
PaymentService:       https://localhost:7024/swagger/index.html
ChatService:          https://localhost:7226/swagger/index.html
```

---

## 22. Hạn chế hiện tại

Một số điểm có thể phát triển thêm:

- Chat tư vấn chưa dùng real-time SignalR.
- OTP hiện tại là OTP giả lập, chưa gửi qua email hoặc SMS.
- VNPay mới ở mức sandbox.
- Chưa triển khai Docker Compose.
- Chưa có phân quyền bằng JWT.
- Chưa có logging tập trung.
- Chưa có message queue giữa các service.

---

## 23. Hướng phát triển

Trong tương lai, hệ thống có thể mở rộng:

- Tích hợp gửi OTP qua email thật.
- Tích hợp SignalR cho chat real-time.
- Tích hợp JWT Authentication.
- Tích hợp Docker Compose để chạy toàn bộ hệ thống dễ hơn.
- Tích hợp RabbitMQ hoặc Kafka cho giao tiếp bất đồng bộ.
- Tích hợp logging tập trung bằng Serilog hoặc ELK.
- Tích hợp thanh toán production với VNPay hoặc MoMo.
- Thêm chức năng đánh giá bác sĩ.
- Thêm chức năng quản lý hồ sơ bệnh nhân.
- Thêm chức năng lịch làm việc của bác sĩ.

---

## 24. Kết luận

HealthCare Booking System là hệ thống đặt lịch khám sức khỏe trực tuyến được xây dựng theo kiến trúc Microservice.

Hệ thống đã tách các nghiệp vụ chính thành nhiều service độc lập, bao gồm quản lý người dùng, bác sĩ, lịch hẹn, thông báo, thanh toán và chat tư vấn. Các service giao tiếp thông qua ApiGateway và sử dụng database riêng.

Đồ án thể hiện được các nội dung chính của kiến trúc và thiết kế phần mềm, bao gồm:

- Tách service theo nghiệp vụ.
- Giao tiếp qua HTTP API.
- API Gateway.
- Database riêng cho từng service.
- Giao diện WebClient MVC.
- Tích hợp xác thực, thanh toán, thông báo và chat tư vấn.