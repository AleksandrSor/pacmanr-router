namespace PacmanR.Router.Domain.Mongo;

public record class RouterRepositoryMongoSettings
{
    public string CollectionName { get; init; } = String.Empty;
    public string ConnectionString { get; init; } = String.Empty;
    public string DatabaseName { get; init; } = String.Empty;
}
