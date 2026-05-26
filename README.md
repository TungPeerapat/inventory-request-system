# 📦 Factory Inventory Request System
### ระบบเบิกจ่ายพัสดุและอุปกรณ์ความปลอดภัยในโรงงานอุตสาหกรรม

ระบบบริหารจัดการและขอเบิกอุปกรณ์เซฟตี้ (PPE) เครื่องเขียน และวัสดุสิ้นเปลืองในโรงงาน พัฒนาขึ้นโดยยึดถือมาตรฐานการออกแบบระบบระดับ Enterprise มีจุดเด่นด้านความปลอดภัย ความเสถียรของการคำนวณคลังสินค้า และเวิร์กโฟลว์ตามบทบาทหน้าที่ของผู้ใช้งาน (**Role-Based Workflow**)

![Frameworks](https://img.shields.io/badge/Stack-.NET%2010%20%7C%20Vue%203%20%7C%20MySQL-blue?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

---

## 🛠️ Tech Stack & Technologies

*   **Backend:** .NET 10 Web API, Entity Framework Core (EF Core), C# 14, LINQ (Language Integrated Query)
*   **Database:** MySQL
*   **Frontend:** Vue 3
*   **Styling:** Custom Vanilla CSS
*   **Testing:** xUnit, EF Core InMemory Database

---

## ✨ คุณสมบัติสำคัญของระบบ (Key Features)

1.  **3-Role Workflow & Access Control:**
    *   **พนักงาน (Employee):** สร้างใบเบิกพัสดุ ตรวจสอบสต็อกเรียลไทม์ และดูประวัติใบงานของตนเอง
    *   **หัวหน้างาน (Manager):** ตรวจสอบและให้ความเห็นการอนุมัติ / ปฏิเสธคำขอจากพนักงานในแผนก
    *   **เจ้าหน้าที่คลัง (Storekeeper):** จัดการสินค้า เพิ่มสต็อก และยืนยันการจัดส่งของพร้อมหักลบสต็อกคลังจริง
2.  **ACID Transaction Safe Stock Deduction:**
    *   ระบบการหักสินค้าสต็อกในหลังบ้านครอบคลุมด้วย Database Transaction เพื่อรับประกันว่าหากพัสดุชิ้นใดชิ้นหนึ่งเกิดหมดกะทันหัน ระบบจะย้อนกลับทรานแซกชันทั้งหมดทันที (**Rollback**) ป้องกันปัญหาสต็อกรั่วไหล
3.  **Flexible Partial Dispatch:**
    *   สโตร์สามารถแก้ไขจำนวนสินค้าที่จะนำจ่ายจริงได้ที่หน้างานกรณีของในสโตร์มีจำกัด เพื่อเพิ่มความยืดหยุ่นในโรงงานจริง
4.  **Real-time Stock Warning (Low Stock Visuals):**
    *   ระบบคำนวณแจ้งเตือนตัวหนังสือสีแดงและจุดเตือนในแดชบอร์ดทันทีที่พัสดุเหลือน้อยกว่าค่า `ReorderLevel`
5.  **Instant Demo Role Switcher:**
    *   ปุ่มกดสลับสิทธิ์การใช้งานจำลองบน Navbar เพื่ออำนวยความสะดวกสูงสุดแก่ผู้ประเมินระบบในการตรวจสอบเวิร์กโฟลว์
6.  **Zero-Setup Data Initialization:**
    *   หลังบ้านใช้ `EnsureDeleted()` และ `EnsureCreated()` เพื่อเคลียร์ฐานข้อมูล MySQL และหยอดข้อมูลเดโมพนักงาน สินค้า และประวัติเริ่มต้นให้ทันทีที่รัน API ครั้งแรก

---

## 📂 โครงสร้างโฟลเดอร์โครงการ (Folder Structure)

```text
📦 Inventory Request Project
 ┣ 📂 InventoryRequest.API          # C# Backend Web API
 ┃ ┣ 📂 Domain                      # Entities ของตาราง DB และ Enums (แกนระบบไร้ Dependency)
 ┃ ┣ 📂 Infrastructure              # AppDbContext เชื่อมฐานข้อมูล และระบบใส่ข้อมูลเดโม (SeedData)
 ┃ ┣ 📂 Services                    # โลจิกคำนวณหลักและการทำงานตามเงื่อนไขธุรกิจ (ACID Transactions)
 ┃ ┣ 📂 API                         # Controllers ด่านรับงาน, Dtos สำหรับส่งค่า และ Middleware จัดการ Error
 ┃ ┗ 📜 Program.cs                  # ไฟล์ลงทะเบียน Config & DI
 ┣ 📂 InventoryRequest.Tests        # โครงการสำหรับทำ Automated Unit Testing ด้วย xUnit
 ┗ 📂 inventory-request-ui          # Vue 3 Frontend Web Application
   ┣ 📂 src/views                   # หน้าจอหลักแต่ละเมนูของระบบ
   ┣ 📂 src/stores                  # ระบบจัดเก็บข้อมูลส่วนกลางแบบเรียลไทม์ (Pinia Store)
   ┗ 📜 src/style.css               # สไตล์สีหลักของระบบตามธีม SCGP
```

---

## 🚀 ขั้นตอนการติดตั้งและเปิดรันระบบ (Getting Started)

### 📋 สิ่งที่ต้องเตรียม (Prerequisites)
*   ** Laragon** (หรือตัวรัน MySQL เช่น XAMPP)
*   ** .NET 10 SDK** 
*   ** Node.js** (เวอร์ชัน 18 ขึ้นไป) และ npm

---

### 1) การติดตั้งฐานข้อมูล (Database Setup)
1.  เปิดโปรแกรม **Laragon** แล้วกดปุ่ม **Start All**
2.  โปรแกรมจะเปิดการทำงานของ Apache และ MySQL (พอร์ต 3306) โดยไม่ต้องทำการตั้งค่าตารางหรือโครงสร้างใดๆ ล่วงหน้า (ระบบหลังบ้านจะแอบไปจัดทำโครงสร้างตารางฐานข้อมูลและหยอดข้อมูลเดโมให้โดยอัตโนมัติเมื่อกดรัน API)

---

### 2) การรันเซิร์ฟเวอร์หลังบ้าน (Backend API Setup)
1.  เปิด Terminal / PowerShell และเข้าไปยังโฟลเดอร์ของ API หลังบ้าน:
    ```bash
    dotnet run --project InventoryRequest.API
    ```
2.  รอจนระบบแสดงข้อความว่า API พร้อมเปิดฟังคำร้องขอที่ลิงก์:
    `Now listening on: http://localhost:5133`

---

### 3) การรันหน้าเว็บแสดงผล (Frontend UI Setup)
1.  เปิด Terminal เพิ่มอีก 1 หน้าต่าง และเข้าไปยังโฟลเดอร์หน้าบ้าน:
    ```bash
    cd inventory-request-ui
    ```
2.  ทำการติดตั้ง Package (หากใช้งานครั้งแรก):
    ```bash
    npm install
    ```
3.  รันเซิร์ฟเวอร์สำหรับพัฒนาหน้าเว็บ:
    ```bash
    npm run dev
    ```
4.  คลิกลิงก์เพื่อเปิดเว็บเบราว์เซอร์เล่นระบบเดโม:
    `http://localhost:5173/`

---

### 4) การรันการทดสอบอัตโนมัติ (Running Unit Tests)
1.  เปิด Terminal และรันคำสั่งทดสอบส่วน Logic คลังสินค้า:
    ```bash
    dotnet test
    ```
2.  ระบบจะรายงานความสำเร็จของการทดสอบคำนวณทั้งหมดผ่าน xUnit ( InMemory Database)

---

## 👥 บัญชีผู้ใช้งานทดสอบเริ่มต้น (Mock Demo Accounts)

คุณสามารถกดล็อกอินได้ง่ายๆ ผ่าน **"ปุ่มเข้าสู่ระบบด่วน"** ในหน้า Login หรือป้อน Username/Password ดังต่อไปนี้:

| บทบาทสิทธิ์ (Role) | พนักงานเดโม | Username | Password |
| :--- | :--- | :---: | :---: |
| **พนักงานทั่วไป (Employee)** | คุณสมชาย (Somchai) | `somchai` | `password123` |
| **หัวหน้าแผนก (Manager)** | คุณสมศักดิ์ (Somsak) | `somsak` | `password123` |
| **เจ้าหน้าที่คลัง (Storekeeper)** | คุณวิชัย (Wichai) | `wichai` | `password123` |

---
