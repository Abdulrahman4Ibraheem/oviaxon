using StackExchange.Redis;
using StackExchange.Redis.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Services.Redis
{
    internal class RedisConnectionFactory
    {

        // 1. Connection String: نص الاتصال مع العنوان والمنافيذ والإعدادات
        private const string RedisConnectionString = "localhost:6379,abortConnect=false,connectTimeout=5000";

        // 2. Singleton Multiplexer: كائن الاتصال الرئيسي (يجب إنشاؤه مرة واحدة فقط طوال حياة التطبيق)
        private static ConnectionMultiplexer _redis;

        public async Task<RedisConnectionFactory> Create(RedisEnterpriseOptionsProvider redisOptions)
        {
            var enterpriseOptions = await redisOptions.GetAsync();

            var config = new ConfigurationOptions
            {
                AbortOnConnectFail = false,   // recommended for production [^1^] [^8^]
                Ssl = enterpriseOptions.UseTls,
                Password = enterpriseOptions.Password,
                User = enterpriseOptions.Username,
                ConnectTimeout = enterpriseOptions.ConnectTimeout,
                SyncTimeout = enterpriseOptions.SyncTimeout
            };

            // Add endpoints
            foreach (var ep in enterpriseOptions.Endpoints)
            {
                config.EndPoints.Add(ep.Host, ep.Port);
            }

            // Optional: SCH (Smart Client Handoffs)
            config.MaintenanceNotifications = enterpriseOptions.MaintenanceNotifications;

            // Create multiplexer
            _redis = await ConnectionMultiplexer.ConnectAsync(config);
        }

        public async Task CreateConnection(string configuration)
        {
            // -------------------------------------------------------------
            // الخطوة الأولى: تهيئة وفتح الاتصال (Connection Initialization)
            // -------------------------------------------------------------
            Console.WriteLine("جاري الاتصال بسيرفر Redis...");
            _redis = await ConnectionMultiplexer.ConnectAsync(RedisConnectionString);

            // -------------------------------------------------------------
            // الخطوة الثانية: الحصول على مقبض قاعدة البيانات (Database Handle)
            // -------------------------------------------------------------
            // ملاحظة: هذا المقبض خفيف جداً ولا يفتح اتصالات جديدة بل يستعمل نفس الـ Multiplexer
            IDatabase db = _redis.GetDatabase();

            // -------------------------------------------------------------
            // الخطوة الثالثة: كتابة البيانات (Set Key / Command Execution)
            // -------------------------------------------------------------
            string key = "user:1001:profile";
            string jsonPayload = "{\"Name\": \"Ahmad\", \"Role\": \"Developer\"}";
            string json = $"{{\"Name\": \"{key}\", \"Role\": \"{65}\"}}";
            // نص ثابت
            string jsonPad = """
            {
                "Name": "Ahmad",
                "Role": "Developer"
            }
            """;

            // نص يحتوي على متغيرات (نستخدم $$ ونضاعف الأقواس {{ variable }})
            string name = "Ahmad";
            string jsonWithVars = $$"""
            {
                "Name": "{{name}}",
                "Role": "Developer"
            }
            """;
            TimeSpan expiry = TimeSpan.FromMinutes(30); // وقت انتهاء الكاش (TTL)

            // إرسال أمر SET مع وقت صلاحية
            bool isSet = await db.StringSetAsync(key, jsonPayload, expiry, ValueCondition.ParseDigest("NX"));
            Console.WriteLine($"هل تم حفظ البيانات؟ {isSet}");

            // -------------------------------------------------------------
            // الخطوة الرابعة: قراءة البيانات (Get Key)
            // -------------------------------------------------------------
            RedisValue result = await db.StringGetAsync(key);

            if (result.HasValue)
            {
                Console.WriteLine($"البيانات المسترجعة من Redis: {result}");
            }
            else
            {
                Console.WriteLine("المفتاح غير موجود أو انتهت صلاحيته!");
            }

            // -------------------------------------------------------------
            // الخطوة الخامسة: حذف البيانات (Delete Key)
            // -------------------------------------------------------------
            bool isDeleted = await db.KeyDeleteAsync(key);
            Console.WriteLine($"هل تم حذف المفتاح؟ {isDeleted}");

            // -------------------------------------------------------------
            // الخطوة الأخيرة: إغلاق الاتصال عند إغلاق التطبيق تماماً
            // -------------------------------------------------------------
            await _redis.CloseAsync();
            _redis.Dispose();

        }
    }

}
