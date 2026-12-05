namespace OVIAXON.Infrastructure.Persistence.ADO
{
    internal class SqlServerIdentifierQuoter : IIdentifierQuoter
    {
        public string Quote(string identifier)
            => $"[{identifier}]";

    }
}