namespace workforce_ops_worker.Configuration;

public sealed class MongoOptions
{
    public const string SectionName = "Mongo";

    public bool Enabled { get; init; } = true;
    public string ConnectionString { get; init; } = "mongodb://localhost:27017";
    public string DatabaseName { get; init; } = "workforce_ops";
    public string CollectionName { get; init; } = "audit_entries";
}
