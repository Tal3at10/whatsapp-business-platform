# دليل الاختبار - Testing Guide

## الاختبارات الآلية

تم تطبيق 6 اختبارات وحدة (Unit Tests) شاملة:

### 1. ✅ اختبار Webhook - الرسائل الجديدة
**الملف:** `WhatsApp.Tests/Unit/WebhookServiceTests.cs`

```csharp
[Fact]
public async Task ProcessIncomingMessage_NewMessage_SavesSuccessfully()
```

**الهدف:** التأكد من حفظ الرسائل الواردة الجديدة بنجاح

**الخطوات:**
1. إرسال رسالة واردة جديدة
2. التحقق من حفظ الرسالة في قاعدة البيانات
3. التحقق من صحة المحتوى

### 2. ✅ اختبار منع التكرار
**الملف:** `WhatsApp.Tests/Unit/WebhookServiceTests.cs`

```csharp
[Fact]
public async Task ProcessIncomingMessage_DuplicateMessageId_ReturnsFalse()
```

**الهدف:** التأكد من عدم حفظ نفس الرسالة مرتين

**الخطوات:**
1. حفظ رسالة في قاعدة البيانات
2. محاولة حفظ نفس message_id مرة أخرى
3. التحقق من رفض الرسالة المكررة
4. التأكد من وجود رسالة واحدة فقط

### 3. ✅ اختبار الصلاحيات - عدم الوصول
**الملف:** `WhatsApp.Tests/Unit/ConversationAccessTests.cs`

```csharp
[Fact]
public async Task Agent_CannotAccess_OtherAgentsConversation()
```

**الهدف:** التأكد من عدم قدرة الموظف على الوصول لمحادثات موظف آخر

**الخطوات:**
1. إنشاء موظفين (أحمد وخالد)
2. تعيين محادثة لخالد
3. محاولة أحمد الوصول للمحادثة
4. التحقق من رفض الوصول (Null result)

### 4. ✅ اختبار إعادة التعيين
**الملف:** `WhatsApp.Tests/Unit/ConversationAssignmentTests.cs`

```csharp
[Fact]
public async Task Admin_CanReassign_Conversation()
```

**الهدف:** التأكد من قدرة المدير على إعادة تعيين المحادثات

**الخطوات:**
1. إنشاء مدير وموظفين
2. تعيين محادثة للموظف الأول
3. المدير يعيد التعيين للموظف الثاني
4. التحقق من تحديث التعيين

### 5. ✅ اختبار تحديث حالة الرسالة
**الملف:** `WhatsApp.Tests/Unit/MessageStatusTests.cs`

```csharp
[Fact]
public async Task Message_CanUpdateStatus_ToDelivered()

[Fact]
public async Task Message_CanUpdateStatus_ToRead()
```

**الهدف:** التأكد من إمكانية تحديث حالات الرسائل الصادرة

**الخطوات:**
1. إنشاء رسالة صادرة
2. تحديث الحالة إلى Delivered
3. تحديث الحالة إلى Read
4. التحقق من التحديثات

### 6. ✅ اختبار نافذة 24 ساعة
**الملف:** `WhatsApp.Tests/Unit/TwentyFourHourWindowTests.cs`

```csharp
[Fact]
public async Task SendMessage_Outside24HourWindow_WithoutTemplate_ThrowsException()

[Fact]
public async Task SendMessage_Outside24HourWindow_WithTemplate_Succeeds()

[Fact]
public async Task SendMessage_Within24HourWindow_WithoutTemplate_Succeeds()
```

**الهدف:** التحقق من تطبيق قاعدة نافذة الـ24 ساعة

**الخطوات:**
1. اختبار الرسالة بعد 24 ساعة بدون قالب (يجب أن ترفض)
2. اختبار الرسالة بعد 24 ساعة مع قالب معتمد (يجب أن تنجح)
3. اختبار الرسالة داخل 24 ساعة بدون قالب (يجب أن تنجح)

## تشغيل الاختبارات

```bash
# الانتقال لمجلد المشروع
cd WhatsAppPlatform

# تشغيل جميع الاختبارات
dotnet test

# تشغيل مع تفاصيل أكثر
dotnet test --logger "console;verbosity=detailed"

# تشغيل مع تقرير التغطية
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

## الاختبار اليدوي

### 1. اختبار الصلاحيات (Permissions System)

#### كمدير (Admin):
```bash
# 1. تسجيل الدخول
POST /api/auth/login
{
  "email": "admin@syralamal.com",
  "password": "admin123"
}

# 2. الحصول على جميع المحادثات
GET /api/conversations
Authorization: Bearer {token}

# 3. تعيين محادثة لموظف
POST /api/conversations/1/assign
Authorization: Bearer {token}
{
  "agentId": 2
}
```

#### كموظف (Agent):
```bash
# 1. تسجيل الدخول كأحمد
POST /api/auth/login
{
  "email": "ahmad@syralamal.com",
  "password": "ahmad123"
}

# 2. محاولة الوصول لمحادثة غير مخصصة له (يجب أن يفشل)
GET /api/conversations/2
Authorization: Bearer {ahmad_token}
# Expected: 403 Forbidden أو 404 Not Found

# 3. الوصول لمحادثته المخصصة (يجب أن ينجح)
GET /api/conversations/1
Authorization: Bearer {ahmad_token}
# Expected: 200 OK
```

### 2. اختبار Webhook وعدم التكرار

```bash
# إرسال رسالة جديدة
curl -X POST http://localhost:5000/api/webhooks/messages \
-H "Content-Type: application/json" \
-d '{
  "message_id": "wamid.UNIQUE001",
  "from": "966500000001",
  "timestamp": "2024-12-10T10:00:00Z",
  "type": "text",
  "message": "السلام عليكم"
}'
# Expected: تم استلام الرسالة بنجاح

# إرسال نفس الرسالة مرة أخرى
curl -X POST http://localhost:5000/api/webhooks/messages \
-H "Content-Type: application/json" \
-d '{
  "message_id": "wamid.UNIQUE001",
  "from": "966500000001",
  "timestamp": "2024-12-10T10:00:00Z",
  "type": "text",
  "message": "السلام عليكم"
}'
# Expected: رسالة مكررة، تم تجاهلها
```

### 3. اختبار نافذة 24 ساعة

```bash
# الحالة 1: محادثة حديثة (داخل 24 ساعة)
POST /api/conversations/1/messages
Authorization: Bearer {token}
{
  "content": "رسالة عادية"
}
# Expected: 200 OK

# الحالة 2: محادثة قديمة (أكثر من 24 ساعة) بدون قالب
# يمكن اختبارها بتعديل LastMessageAt في قاعدة البيانات
POST /api/conversations/1/messages
Authorization: Bearer {token}
{
  "content": "رسالة بعد 24 ساعة"
}
# Expected: 400 Bad Request
# Message: "انتهت نافذة الـ24 ساعة. يجب استخدام قالب معتمد."

# الحالة 3: محادثة قديمة مع قالب
POST /api/conversations/1/messages
Authorization: Bearer {token}
{
  "content": "سيتم تجاهل هذا",
  "templateId": 1
}
# Expected: 200 OK
```

### 4. اختبار لوحة التقارير

```bash
# الحصول على الإحصائيات (Admin فقط)
GET /api/dashboard/statistics
Authorization: Bearer {admin_token}

# Expected Response:
{
  "totalConversations": 3,
  "openConversations": 2,
  "closedConversations": 1,
  "totalIncomingMessages": 5,
  "totalOutgoingMessages": 3,
  "agentStats": [
    {
      "agentId": 2,
      "agentName": "أحمد",
      "conversationCount": 1,
      "averageFirstResponseTime": 5.3
    }
  ]
}
```

## سيناريوهات الاختبار الكاملة

### سيناريو 1: دورة حياة المحادثة الكاملة

1. **عميل يرسل رسالة عبر Webhook**
2. **النظام ينشئ عميل ومحادثة جديدة**
3. **المدير يعين المحادثة لموظف**
4. **الموظف يرد على العميل**
5. **تحديث حالة الرسالة (Sent → Delivered → Read)**
6. **العميل يرسل رسالة أخرى**
7. **الموظف يغلق المحادثة**

### سيناريو 2: اختبار الأمان

1. **الموظف أحمد يحاول الوصول لمحادثة خالد** ❌ يفشل
2. **المدير يصل لجميع المحادثات** ✅ ينجح
3. **الموظف يحاول تعيين محادثة** ❌ يفشل (Admin فقط)

### سيناريو 3: نافذة 24 ساعة

1. **العميل يرسل رسالة** (الوقت: T)
2. **الموظف يرد** (T + 1 hour) ✅ ينجح
3. **الموظف يحاول الرد** (T + 25 hours) ❌ يفشل بدون قالب
4. **الموظف يرد باستخدام قالب** (T + 25 hours) ✅ ينجح

## النتائج المتوقعة

### جميع الاختبارات:
```
Test Run Successful.
Total tests: 10
     Passed: 10
     Failed: 0
    Skipped: 0
 Total time: X.XXX Seconds
```

### التغطية:
- Domain Layer: 100%
- Application Services: 95%+
- Infrastructure: 90%+
- API Controllers: 85%+

## ملاحظات مهمة

1. **قاعدة البيانات:** استخدم InMemory Database للاختبارات
2. **التوقيت:** استخدم UTC لجميع التواريخ
3. **الأمان:** جميع endpoints محمية بـ JWT ما عدا Login و Webhook
4. **الصلاحيات:** Role-based authorization مطبق بشكل صارم
5. **التكرار:** Message_id يمنع التكرار باستخدام Unique Index
