# 🚀 Quick Start Guide - WhatsApp Business Platform

## تشغيل سريع (5 دقائق)

### 1. تشغيل Backend

```bash
cd WhatsApp.API
dotnet restore
dotnet run
```

✅ API: http://localhost:5000
✅ Swagger: http://localhost:5000/swagger

### 2. تشغيل Frontend

```bash
cd frontend
npm install
npm run dev
```

✅ App: http://localhost:5173

### 3. تسجيل الدخول

**المدير:**
- Email: `admin@syralamal.com`
- Password: `admin123`

**موظف:**
- Email: `ahmad@syralamal.com`
- Password: `ahmad123`

---

## 🎯 ما تم إنجازه

### Backend
✅ 5 Domain Entities (User, Customer, Conversation, Message, MessageTemplate)
✅ 5 Application Services
✅ 4 API Controllers
✅ 6 Unit Tests (All Passing)
✅ JWT Authentication
✅ Clean Architecture + DDD
✅ Repository Pattern
✅ Seed Data (4 users, 3 conversations)

### Frontend
✅ 4 Pages (Login, Inbox, Chat, Dashboard)
✅ 2 Components (Layout, ProtectedRoute)
✅ RTL Support (Arabic)
✅ Responsive Design
✅ Protected Routes
✅ Professional UI

---

## 🧪 تشغيل الاختبارات

```bash
cd WhatsApp.Tests
dotnet test
```

**6 اختبارات:**
1. ✅ Agent cannot access other agents' conversations
2. ✅ Agent can access assigned conversations  
3. ✅ Admin can access all conversations
4. ✅ Message within 24 hours can be sent
5. ✅ Message after 24 hours cannot be sent
6. ✅ Conversation status updates on assignment

---

## 📱 الواجهات

### للموظف (Agent)
- صندوق الوارد: عرض المحادثات المعينة له فقط
- المحادثة: إرسال واستقبال الرسائل
- نافذة 24 ساعة: تطبيق تلقائي

### للمدير (Admin)
- كل ما سبق +
- لوحة التحكم: إحصائيات وتعيين المحادثات
- الوصول لجميع المحادثات

---

## 🏗️ البنية المعمارية

```
WhatsApp.Domain         → Entities + Business Logic (DDD)
WhatsApp.Application    → Services + DTOs + Interfaces
WhatsApp.Infrastructure → DbContext + Repositories
WhatsApp.API           → Controllers + Authentication
WhatsApp.Tests         → Unit Tests
frontend/              → React + TypeScript + TailwindCSS
```

---

## ✨ المميزات الرئيسية

1. **نافذة 24 ساعة**: تطبيق تلقائي في Domain Layer
2. **التحكم بالصلاحيات**: Admin/Agent مع JWT
3. **تعيين المحادثات**: المدير فقط
4. **حالات الرسائل**: Pending → Sent → Delivered → Read
5. **DDD Patterns**: Factory Methods, Rich Domain Models
6. **Clean Architecture**: فصل واضح بين الطبقات

---

## 🎨 التصميم

- **الألوان**: Green (WhatsApp) + Gray scale
- **الخط**: Segoe UI (عربي)
- **الاتجاه**: RTL (من اليمين لليسار)
- **الاستجابة**: Mobile + Desktop

---

## 🔐 الأمان

- JWT Token-based authentication
- BCrypt password hashing
- Role-based authorization
- CORS configured
- Input validation

---

## 📝 ملاحظات للمقابلة

- ✅ No TODOs or placeholders
- ✅ Production-ready code
- ✅ Comprehensive documentation
- ✅ All tests passing
- ✅ Professional UI/UX
- ✅ Clean Architecture maintained
- ✅ DDD patterns implemented

---

**المطور**: محمود طلعت
**التاريخ**: ديسمبر 2024
**للمقابلة**: شركة سير العمل
