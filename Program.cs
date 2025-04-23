using Twitch.Shared.Configurations;
using Twitch.Shared.Repositories;
using Twitch.Shared.Services;
using Twitch.Shared.Utilities;
using TwitchClipOrganizer.Configurations;
using TwitchClipOrganizer.Models;
using TwitchClipOrganizer.Repositories;
using TwitchClipOrganizer.Services;
using TwitchClipOrganizer.Services.TwitchClipOrganizer.Services;

namespace TwitchClipOrganizer
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.Configure<MongoConfig>(builder.Configuration.GetSection("MongoConfig"));
            builder.Services.Configure<InternalApiConfig>(builder.Configuration.GetSection("InternalApiConfig"));

            builder.Services.AddSingleton<MongoClientProvider>();
            builder.Services.AddSingleton<CreatedAtIndexManager<ClipMetadataModel>>();
            builder.Services.
            AddSingleton<DocumentExistenceChecker<ClipMetadataModel>>();

            builder.Services.AddHttpClient();
            builder.Services.AddScoped<HttpResponseReader>();
            builder.Services.AddScoped<TwitchDtoRetriever>();
            builder.Services.AddScoped<TwitchVodCreatedAtRetriever>();
            builder.Services.AddScoped<TwitchVodSegmentRetriever>();
            builder.Services.AddScoped<ClipMetadataService>();
            builder.Services.AddScoped<ClipMetadataInsertion>();
            builder.Services.AddScoped<AggregatedClipRepository>();

            builder.Services.AddControllers();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var indexer = scope.ServiceProvider
                            .GetRequiredService<CreatedAtIndexManager<ClipMetadataModel>>();
                await indexer.EnsureCreatedAtIndexAsync("vod_created_at", "vodCreatedAt_index");
            }

            app.UseHttpsRedirection();
            app.MapControllers();

            await app.RunAsync();
        }
    }
}
