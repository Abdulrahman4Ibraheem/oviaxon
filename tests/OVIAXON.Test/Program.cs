using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Microsoft.Data.SqlClient;
using System.Data.Common;
using System.Data.SqlTypes;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using static Test_Application.Test;


namespace Test_Application
{

    public class Test
    {
        
        [MemoryDiagnoser]     // يقيس الـ allocations بدقة
        [SimpleJob(warmupCount: 3, iterationCount: 5)]
        public class ReaderBenchmark
        {
            private const int N = 100_000_000;
            private SqlConnection _connection = null!;
            private SqlDataReader _reader = null!;
            private int _ordinal;

            [GlobalSetup]
            public void Setup()
            {
                _connection = new SqlConnection("Server=ABDELRHMAN;Database=TRY_Database;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

                _connection.Open();

                var cmd = new SqlCommand("SELECT byte from Test", _connection);
                _reader = cmd.ExecuteReader();
                _reader.Read();                       // نقرأ صفًا واحدًا فقط
                _ordinal = _reader.GetOrdinal("byte");
            }

            [GlobalCleanup]
            public void Cleanup()
            {
                _reader.Dispose();
                _connection.Dispose();
            }

            [Benchmark(Baseline = true)]
            public byte? Pattern_IsDBNull_Then_GetByte()
            {
                byte? last = null;
                for (int k = 0; k < N; k++)
                {
                    if (!_reader.IsDBNull(_ordinal))
                        last = _reader.GetByte(_ordinal);
                    else
                        last = null;
                }
                return last;
            }

            [Benchmark]
            public byte? Pattern_GetSqlByte()
            {
                byte? last = null;
                for (int k = 0; k < N; k++)
                {
                    SqlByte sqlByte = _reader.GetSqlByte(_ordinal);
                    last = sqlByte.IsNull ? null : sqlByte.Value;
                }
                return last;
            }
        
        }

        
    }



    internal static partial class TestNativer
    {
        [LibraryImport(
            "kernel32.dll",
            EntryPoint = "GetCurrentProcessId")]
        internal static partial uint GetCurrentProcessId();
    }




    internal class Program
    {
        static void Main(string[] args)
        {
            
            //Console.WriteLine($"Current Process ID: {LibPostal.AddressParser.Parse("123 Main St").Components[]}");
            //BenchmarkRunner.Run<ReaderBenchmark>();
            //ReaderBenchmark i = new ReaderBenchmark();

            /*SqlConnection s = new SqlConnection("Server=ABDELRHMAN;Database=TRY_Database;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");
            s.Open();
            var cmd = new SqlCommand("SELECT byte from Test", s);
            var r = cmd.ExecuteReader();
            r.Read();
            r.Read();
            var o = r.GetOrdinal("byte");
            if (!r.IsDBNull(o))
                Console.WriteLine("The is: " + r.GetByte(o));*/
        }
    }
}
