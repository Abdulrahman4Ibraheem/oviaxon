// ==================================================
// FILE: GoogleSecretsTelemetry.cs
// ActivitySource + Meter. Tags are LOW-CARDINALITY and never contain secret ids or values:
// only the operation name and the outcome (ok / cancelled / gRPC status name).
// Wire up with: tracing.AddSource("OVIAXON.Cloud.Secrets.Google"), metrics.AddMeter("OVIAXON.Cloud.Secrets.Google").
// ==================================================

namespace OVIAXON.Infrastructure.Cloud.Google
{
    
    internal static class GoogleSecretsTelemetry
    {
        public const string Name = "oviaxon.Cloud.Secrets.Google";

        // ActivitySource و Meter آمنان للـ Thread-Safe، لكن يجب إنشاؤهما مرة واحدة فقط.
        public static readonly ActivitySource Source = new(Name);
        private static readonly Meter Meter = new(Name);

        private static readonly Counter<long> Operations =
            Meter.CreateCounter<long>("oviaxon.secrets.google.operations", description: "Completed operations by outcome.");

        private static readonly Histogram<double> Duration =
            Meter.CreateHistogram<double>("oviaxon.secrets.google.duration", unit: "ms", description: "Operation latency.");

        // 🛡️ حماية Enterprise: منع انفجار البطاقات (Cardinality Explosion)
        // استخدام enum يضمن أن القيم محدودة ومعروفة مسبقاً.
        public enum Outcome : byte
        {
            Success = 0,
            Failure = 1,
            Canceled = 2,
            Timeout = 3
        }

        // مصفوفة ثابتة لتحويل الـ enum إلى نصوص دون تخصيص ذاكرة (Zero-Allocation)
        private static readonly string[] OutcomeNames = { "success", "failure", "canceled", "timeout" };

        /// <summary>
        /// تسجيل العملية بأقصى كفاءة ممكنة (Zero-Allocation).
        /// يستخدم TagList (وهو struct) لتفادي تخصيص المصفوفات على الكومة.
        /// </summary>
        public static void Record(string operation, Outcome outcome, double elapsedMilliseconds)
        {
            // TagList هو struct مدمج في .NET 6+ لتفادي تخصيص مصفوفة الـ params.
            // ملاحظة: لا يمكن استخدام ReadOnlySpan<char> للأسف لأن واجهات برمجة التطبيقات (APIs) 
            // الخاصة بـ Metrics تتطلب string لأنها تحتفظ بالمراجع لاستخدامها لاحقاً.
            var tags = new TagList
            {
                { "operation", operation },
                { "outcome", OutcomeNames[(int)outcome] }
            };

            // الآن يتم تمرير الـ struct مباشرة دون أي تخصيص.
            Operations.Add(1, tags);
            Duration.Record(elapsedMilliseconds, tags);
        }

        
    }

}

