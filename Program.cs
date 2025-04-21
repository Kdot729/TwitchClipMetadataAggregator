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
            builder.Services.AddSingleton<DocumentExistenceChecker<ClipMetadataModel>>();

            builder.Services.AddHttpClient();
            builder.Services.AddScoped<HttpResponseReader>();
            builder.Services.AddScoped<TwitchDtoRetriever>();
            builder.Services.AddScoped<TwitchVodCreatedAtRetriever>();
            builder.Services.AddScoped<TwitchVodSegmentRetriever>();
            builder.Services.AddScoped<ClipMetadataService>();
            builder.Services.AddScoped<ClipMetadataInsertion>();

            builder.Services.AddControllers();

            var app = builder.Build();

            app.UseHttpsRedirection();
            app.MapControllers();

            await app.RunAsync();
        }
    }
}
