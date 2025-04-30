using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Twitch.Shared.Configurations;
using Twitch.Shared.Repositories;
using TwitchClipMetadataAggregator.Models;

namespace TwitchClipMetadataAggregator.Repositories
{
    public class ClipMetadataInsertion(MongoClientProvider mongoClientProvider, IOptions<MongoConfig> mongoConfig, DocumentExistenceChecker<ClipMetadataModel> documentExistenceChecker)
    {
        private readonly IMongoCollection<ClipMetadataModel> _clipsMetadataCollection = mongoClientProvider.GetTypedCollection<ClipMetadataModel>(mongoConfig.Value.CollectionName);
        private readonly DocumentExistenceChecker<ClipMetadataModel> _documentExistenceChecker = documentExistenceChecker;

        public async Task<bool> InsertClipMetadataAsync(ClipMetadataModel clipMetadataModel)
        {
            bool documentExists = await _documentExistenceChecker.DocumentExistsAsync(clip => clip.ClipId, clipMetadataModel.ClipId);

            if (documentExists)
            {
                return false;
            }

            await _clipsMetadataCollection.InsertOneAsync(clipMetadataModel);

            return true;
        }
    }
}
