# إعداد المشروع - Setup Instructions

## متطلبات التشغيل

### Backend Requirements
1. .NET 8.0 SDK
   ```bash
   # تحميل وتثبيت .NET 8.0
   wget https://dot.net/v1/dotnet-install.sh
   chmod +x dotnet-install.sh
   ./dotnet-install.sh --channel 8.0
   ```

2. SQL Server أو SQL Server Express
   - قم بتثبيت SQL Server
   - أو استخدم Docker:
   ```bash
   docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong@Password" \
   -p 1433:1433 --name sqlserver \
   -d mcr.microsoft.com/mssql/server:2022-latest
   ```

### Frontend Requirements
1. Node.js 18+ و npm
   ```bash
   node --version  # يجب أن يكون 18 أو أعلى
   npm --version
   ```

## خطوات التشغيل

### 1. Backend Setup

```bash
cd WhatsAppPlatform

# استعادة الحزم
dotnet restore

# إنشاء قاعدة البيانات والجداول
cd WhatsApp.API
dotnet ef database update --project ../WhatsApp.Infrastructure

# تشغيل الـ Backend
dotnet run
```

الـ API سيعمل على: `http://localhost:5000`  
Swagger UI متاح على: `http://localhost:5000/swagger`

### 2. Frontend Setup

```bash
cd frontend

# تثبيت الحزم
npm install

# تشغيل Frontend
npm run dev
```

Frontend سيعمل على: `http://localhost:5173`

## بيانات الدخول الافتراضية

### Admin Account
- Email: `admin@syralamal.com`
- Password: `admin123`

### Agent Accounts
- أحمد: `ahmad@syralamal.com` / `ahmad123`
- خالد: `khaled@syralamal.com` / `khaled123`
- شهد: `shahd@syralamal.com` / `shahd123`

## تشغيل الاختبارات

```bash
# تشغيل جميع الاختبارات
dotnet test

# تشغيل مع تقرير التغطية
dotnet test /p:CollectCoverage=true
```

## اختبار الـ Webhook

استخدم الـ endpoint التالي لإرسال رسالة:

```bash
curl -X POST http://localhost:5000/api/webhooks/messages \
-H "Content-Type: application/json" \
-d '{
  "message_id": "wamid.TEST123",
  "from": "966500000001",
  "timestamp": "2024-12-10T10:00:00Z",
  "type": "text",
  "message": "السلام عليكم، أبي أستقدم عاملة"
}'
```

## ملاحظات مهمة

1. **قاعدة البيانات**: تأكد من تعديل `ConnectionString` في `appsettings.json` حسب إعدادات SQL Server لديك

2. **JWT Secret**: في الإنتاج، قم بتغيير `Jwt:Secret` في `appsettings.json`

3. **CORS**: حالياً مفتوح لجميع المصادر للتطوير. في الإنتاج، قم بتحديد المصادر المسموحة

4. **Seed Data**: سيتم إنشاء بيانات اختبارية تلقائياً عند أول تشغيل

## الميزات المنفذة

✅ Webhook لاستقبال الرسائل الواردة  
✅ منع تكرار الرسائل (Duplicate Prevention)  
✅ إدارة المحادثات (Inbox Management)  
✅ توزيع المحادثات على الموظفين  
✅ نظام الصلاحيات (Permissions System)  
✅ إرسال الرسائل الصادرة  
✅ محاكاة نافذة الـ 24 ساعة  
✅ لوحة التقارير (Dashboard)  
✅ 6 اختبارات وحدة (Unit Tests)

## اختبار الصلاحيات

### كـ Admin
1. سجل دخول بحساب admin@syralamal.com
2. ستشاهد جميع المحادثات
3. يمكنك تعيين المحادثات للموظفين
4. يمكنك الوصول للوحة التقارير

### كـ Agent
1. سجل دخول بحساب ahmad@syralamal.com
2. ستشاهد فقط المحادثات المعينة لك
3. لا يمكنك الوصول لمحادثات الموظفين الآخرين (403 Forbidden)
4. يمكنك الرد على محادثاتك فقط
