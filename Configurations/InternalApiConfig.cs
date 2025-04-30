namespace TwitchClipMetadataAggregator.Configurations
{
    public class InternalApiConfig
    {
        public string ClipServiceBaseUrl { get; set; } = string.Empty;
        public string VodServiceBaseUrl { get; set; } = string.Empty;

        public InternalApiConfig() { }
    }
}
