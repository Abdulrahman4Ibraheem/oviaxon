
namespace OVIAXON.Infrastructure.Cloud
{

    public sealed record SecretBatchItemResult
    {
        public required SecretValueRequest Request { get; init; }
        public SecretValueResult? Value { get; init; }
        public SecretProviderException? Error { get; init; }
        public bool IsSuccess => Value is not null;

        public static SecretBatchItemResult Success(SecretValueRequest request, SecretValueResult value) =>
            new() { Request = request, Value = value };

        public static SecretBatchItemResult Failure(SecretValueRequest request, SecretProviderException error) =>
            new() { Request = request, Error = error };

    }

}
