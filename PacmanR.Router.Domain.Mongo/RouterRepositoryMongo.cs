using System;
using System.Linq.Expressions;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace PacmanR.Router.Domain.Mongo;

public class RouterRepositoryMongo : IRouterRepository
{
    private readonly RouterRepositoryMongoSettings settings;
    private readonly IMongoCollection<Router> records;

    public RouterRepositoryMongo(
        RouterRepositoryMongoSettings settings
    )
    {
        this.settings = settings;

        var client = new MongoClient(this.settings.ConnectionString);
        var database = client.GetDatabase(this.settings.DatabaseName);

        BsonClassMap.RegisterClassMap<Router>(cm =>
        {
            cm.AutoMap();
            cm.MapIdMember(r => r.Name);
            //cm.IdMemberMap.SetSerializer(
            //    new StringSerializer(BsonType.ObjectId));
            //cm.MapIdMember(r => r.Id).SetIdGenerator(
            //    StringObjectIdGenerator.Instance);

            cm.SetIgnoreExtraElements(true);


        });

        this.records = database.GetCollection<Router>(
            this.settings.CollectionName);

        records.Indexes.CreateMany(
            new List<CreateIndexModel<Router>>()
            {
                new CreateIndexModel<Router>(
                    Builders<Router>.IndexKeys
                        .Ascending(r => r.Product),
                    new CreateIndexOptions<Router> {Unique = false}
                )
            });
    }
    public Task AddAsync(Router record)
    {
        if (record == null)
        {
            return Task.CompletedTask;
        }

        return records.InsertOneAsync(record);
    }

    public Task DeleteAsync(Router record)
    {
        if (record == null || String.IsNullOrEmpty(record.Name))
        {
            return Task.CompletedTask;
        }

        return records.DeleteManyAsync(r => r.Name == record.Name);
    }

    public Task DeleteAsync(string name)
    {
        if (String.IsNullOrEmpty(name))
        {
            return Task.CompletedTask;
        }

        return records.DeleteManyAsync(r => r.Name == name);
    }

    public Task<Router> GetAsync(string name)
    {
        return records.AsQueryable()
            .FirstOrDefaultAsync(r => r.Name == name);
    }

    public Task<IEnumerable<Router>> GetAsync(Expression<Func<Router, bool>> predicate)
    {
        return Task.FromResult(
            records.AsQueryable()
                .Where(predicate).AsEnumerable()
        );
    }

    public Task<IEnumerable<Router>> GetAsync()
    {
        return Task.FromResult(
            records.AsQueryable().AsEnumerable()
        );
    }

    public Task UpdateAsync(Router record)
    {
        if (record == null)
        {
            return Task.CompletedTask;
        }

        return records.ReplaceOneAsync(
            r => r.Name == record.Name,
            record,
            new ReplaceOptions { IsUpsert = true }
        );
    }
}
