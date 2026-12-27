using System.Threading.Tasks;
using MongoDB.Driver;

namespace BE.CQRS.Data.MongoDb.Repositories
{
    public sealed class MongoGlobalIdentifier : MongoRepositoryBase<IdDto>
    {
        public MongoGlobalIdentifier(IMongoDatabase database) : base(database, "es_id")
        {
        }

        public Task<long> Next(string scope) => Next(scope, null);

        internal async Task<long> Next(string scope, IClientSessionHandle session)
        {
            UpdateDefinition<IdDto> def = Updates.Inc(x => x.Value, 1);

            FilterDefinition<IdDto> filter = Filters.Eq(x => x.Scope, scope);

            var options = new FindOneAndUpdateOptions<IdDto, IdDto>
            {
                ReturnDocument = ReturnDocument.After,
                IsUpsert = true
            };
            var response = session == null
                ? await Collection.FindOneAndUpdateAsync(filter, def, options)
                : await Collection.FindOneAndUpdateAsync(session, filter, def, options);
            return response.Value;
        }
    }
}