# دليل المقابلة السريع - Interview Quick Guide

## 📌 معلومات أساسية

**المشروع:** WhatsApp Business API Platform  
**المعمارية:** Clean Architecture + DDD  
**التقنيات:** .NET 8 + React 18 + TypeScript + SQL Server  
**الاختبارات:** 6 unit tests (all passing)  
**الموعد:** غداً 4 PM ⏰

---

## 🎯 النقاط الرئيسية للتركيز

### 1. المعمارية (Architecture) - 5 دقائق

**السؤال المتوقع:** "صف لنا معمارية المشروع"

**الإجابة:**
```
المشروع مبني على Clean Architecture مع 4 طبقات:

1. Domain Layer (الأساس):
   - الكيانات: User, Customer, Conversation, Message
   - قواعد العمل: IsWithin24Hours(), CanAgentAccess()
   - لا تعتمد على أي طبقة أخرى

2. Application Layer:
   - الخدمات: AuthService, ConversationService, MessageService
   - DTOs لنقل البيانات
   - منطق العمل والتنسيق بين Domain و Infrastructure

3. Infrastructure Layer:
   - DbContext و Repositories
   - EF Core Configurations
   - الوصول لقاعدة البيانات

4. API Layer:
   - Controllers
   - JWT Authentication
   - Request/Response handling

كل طبقة تعتمد فقط على الطبقة تحتها، مما يجعل الكود:
- سهل الاختبار
- سهل الصيانة
- قابل للتوسع
```

### 2. Domain-Driven Design - 3 دقائق

**السؤال:** "كيف طبقت DDD؟"

**الإجابة:**
```
استخدمت Rich Domain Models مع:

1. Factory Methods:
   - User.Create(email, password, name, role)
   - Message.CreateIncoming() / CreateOutgoing()
   - كل إنشاء يمر بـ validation

2. Business Rules في Domain:
   - Conversation.CanAgentAccess(userId, isAdmin)
     → يتحقق: هل المستخدم Admin أو هو الـ Agent المعين
   
   - Conversation.IsWithin24Hours()
     → يتحقق: هل آخر رسالة واردة خلال 24 ساعة
   
   - Message.UpdateStatus()
     → يمنع تحديث حالة الرسائل الواردة

3. Encapsulation:
   - جميع Properties لها private set
   - التعديل فقط عبر Methods مع Validation
```

### 3. الأمان والصلاحيات - 5 دقائق

**السؤال:** "كيف تعاملت مع الأمان؟"

**الإجابة:**
```
1. Authentication:
   - JWT Bearer tokens
   - كلمات المرور بـ BCrypt hashing
   - Token يحتوي على: UserId, Email, Role

2. Authorization:
   - Role-based: Admin و Agent
   - [Authorize] attribute على Controllers
   - [Authorize(Roles = "Admin")] للـ endpoints الخاصة

3. Access Control على مستوى البيانات:
   - Business Rule: CanAgentAccess()
   - إذا Agent حاول الوصول لمحادثة غير مخصصة له:
     → يرجع null من Service
     → يرجع 403/404 من Controller

مثال عملي:
- أحمد (Agent) له محادثة 1
- خالد (Agent) له محادثة 2
- أحمد يحاول GET /conversations/2
  → CanAgentAccess() returns false
  → API returns null
  → 403 Forbidden ✅
```

### 4. الميزة الحرجة: نافذة الـ24 ساعة - 4 دقائق

**السؤال:** "اشرح نافذة الـ24 ساعة"

**الإجابة:**
```
قاعدة واتساب: بعد 24 ساعة من آخر رسالة واردة،
لا يمكن إرسال رسالة عادية، يجب استخدام قالب معتمد.

التنفيذ:
1. في Domain:
   public bool IsWithin24Hours()
   {
       if (!LastMessageAt.HasValue) return false;
       var hours = (DateTime.UtcNow - LastMessageAt.Value).TotalHours;
       return hours <= 24;
   }

2. في MessageService:
   if (!conversation.IsWithin24Hours() && templateId == null)
   {
       throw new InvalidOperationException(
           "انتهت نافذة الـ24 ساعة. يجب استخدام قالب معتمد."
       );
   }

3. إذا كان هناك templateId:
   - نستخدم محتوى القالب المعتمد
   - الرسالة تُرسل بنجاح

الاختبارات:
✅ داخل 24 ساعة بدون قالب → ينجح
✅ خارج 24 ساعة بدون قالب → يفشل
✅ خارج 24 ساعة مع قالب → ينجح
```

### 5. منع التكرار (Duplicate Prevention) - 2 دقائق

**السؤال:** "كيف منعت تكرار الرسائل؟"

**الإجابة:**
```
1. Database Level:
   - Unique Index على MessageId
   - SQL يرفض تلقائياً أي message_id مكرر

2. Application Level:
   - في WebhookService:
     var isDuplicate = await _unitOfWork.Messages
         .ExistsAsync(m => m.MessageId == messageDto.MessageId);
     if (isDuplicate) return false;

3. Result:
   - إذا webhook أرسل نفس الرسالة مرتين
   - المرة الأولى: تُحفظ ✅
   - المرة الثانية: تُرفض ❌

الاختبار:
✅ نفس message_id مرتين → واحدة فقط في DB
```

---

## 🧪 الاختبارات - عرض عملي

### عرض سريع (2-3 دقائق):

```bash
# 1. افتح Terminal
cd WhatsAppPlatform

# 2. شغل الاختبارات
dotnet test

# 3. أشر للنتائج
Test Run Successful.
Total tests: 10
     Passed: 10 ✅
     Failed: 0
```

### اشرح اختبار واحد بالتفصيل:

**مثال: اختبار الصلاحيات**
```csharp
[Fact]
public async Task Agent_CannotAccess_OtherAgentsConversation()
{
    // Arrange: إنشاء موظفين
    var ahmad = User.Create("ahmad@test.com", "hash", "أحمد", UserRole.Agent);
    var khaled = User.Create("khaled@test.com", "hash", "خالد", UserRole.Agent);
    
    // إنشاء محادثة وتعيينها لخالد
    var conversation = Conversation.Create(customer.Id);
    conversation.AssignTo(khaled.Id);

    // Act: أحمد يحاول الوصول
    var result = await _conversationService
        .GetConversationByIdAsync(conversation.Id, ahmad.Id, isAdmin: false);

    // Assert: يجب أن يرجع null (ممنوع)
    Assert.Null(result);
}
```

**النقاط المهمة:**
- الاختبار معزول (In-Memory Database)
- يختبر Business Rule واضحة
- Arrange-Act-Assert pattern
- اسم واضح يشرح ما يختبره

---

## 💻 عرض عملي للتطبيق (5-7 دقائق)

### السيناريو المقترح:

1. **تسجيل دخول كـ Admin**
   ```
   Email: admin@syralamal.com
   Password: admin123
   ```
   → أشر: "كـ Admin، أشاهد جميع المحادثات"

2. **عرض المحادثات**
   → أشر: "3 محادثات مع 3 عملاء مختلفين"

3. **فتح محادثة وتعيينها**
   → أشر: "يمكنني تعيين المحادثة لأي موظف"

4. **الذهاب للـ Dashboard**
   → أشر: "إحصائيات شاملة + إحصائيات الموظفين"

5. **تسجيل خروج وتسجيل دخول كـ Agent**
   ```
   Email: ahmad@syralamal.com
   Password: ahmad123
   ```
   → أشر: "الآن أشاهد فقط محادثتي المعينة"

6. **محاولة تغيير URL للمحادثة 2**
   → أشر: "403 Forbidden أو لا تظهر"

7. **الرد على المحادثة المعينة**
   → أشر: "الرسالة تُرسل وتتحدث الحالة"

---

## ❓ أسئلة متوقعة وإجابات سريعة

### Q: "لماذا استخدمت Clean Architecture؟"
**A:** 
- فصل واضح بين Business Logic و Infrastructure
- سهولة الاختبار (يمكن اختبار Domain بدون Database)
- قابلية التوسع (يمكن تغيير EF بـ Dapper بسهولة)
- الصيانة (تغيير في UI لا يؤثر على Business Rules)

### Q: "كيف تتعامل مع الأخطاء؟"
**A:**
- Validation في Domain (throw ArgumentException)
- Business Exceptions (InvalidOperationException)
- Try-catch في Services
- Error responses في Controllers

### Q: "كيف تضمن الأداء؟"
**A:**
- Async/Await لجميع I/O operations
- Eager Loading (Include) للعلاقات
- Indexes على الحقول المهمة
- Connection Pooling (EF Core default)

### Q: "لو عندك وقت أكثر، ماذا ستضيف؟"
**A:**
- SignalR للتحديثات الفورية
- Redis للـ Caching
- RabbitMQ لـ Webhook Queue
- Message queuing لضمان عدم فقدان رسائل
- File/Media support
- Analytics dashboard أكثر تفصيلاً

### Q: "كيف اختبرت Frontend؟"
**A:**
- Manual testing شامل
- RTL support testing
- Responsive design testing
- API integration testing
لو كان وقت أكثر: كنت سأضيف Jest + React Testing Library

---

## 🎓 نصائح للمقابلة

### قبل المقابلة:
- [ ] اقرأ كل الملفات مرة أخرى
- [ ] شغّل التطبيق وتأكد أنه يعمل
- [ ] جهّز السيناريو للعرض
- [ ] جهّز أسئلة عن الشركة

### أثناء المقابلة:
- ✅ كن واثقاً - أنت بنيت نظام احترافي
- ✅ استخدم أمثلة من الكود
- ✅ ارسم diagrams إذا ساعد
- ✅ اشرح "لماذا" وليس فقط "كيف"
- ✅ كن صريحاً عن ما لم تنفذه (مثلاً SignalR)

### بعد الأسئلة التقنية:
- اسأل عن الفريق
- اسأل عن التقنيات المستخدمة
- اسأل عن التحديات في المشروع
- أظهر اهتمامك بالتعلم

---

## 📝 Cheat Sheet سريع

### Layers:
1. Domain → Business Rules
2. Application → Services & DTOs
3. Infrastructure → Database
4. API → Controllers

### Design Patterns:
- Repository Pattern
- Unit of Work
- Factory Pattern
- Dependency Injection

### Security:
- JWT Authentication
- BCrypt Hashing
- Role-Based Authorization
- Access Control Business Rules

### Key Features:
- Webhook + Duplicate Prevention
- Inbox Management
- Conversation Assignment
- Permissions (403 for unauthorized)
- 24-Hour Window
- Dashboard

### Tests (6):
1. Webhook saves message ✅
2. Duplicate prevention ✅
3. Agent access control ✅
4. Admin reassignment ✅
5. Message status update ✅
6. 24-hour window ✅

---

## 🚀 الخلاصة

**أنت جاهز!** لديك:
- ✅ كود احترافي نظيف
- ✅ معمارية صلبة
- ✅ اختبارات شاملة
- ✅ وثائق كاملة
- ✅ فهم عميق للتفاصيل

**تذكر:**
- الثقة مهمة
- اشرح بوضوح
- أظهر الشغف
- كن صادقاً

**بالتوفيق في المقابلة غداً! 🎉**

---

**آخر مراجعة:** اقرأ هذا الملف مرة أخرى صباح المقابلة ☕
