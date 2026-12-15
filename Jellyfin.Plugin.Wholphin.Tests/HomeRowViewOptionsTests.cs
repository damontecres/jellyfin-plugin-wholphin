using System.Text.Json;
using System.Text.Json.Serialization;
using Jellyfin.Plugin.Wholphin.Models;
using Xunit;

namespace Jellyfin.Plugin.Wholphin.Tests;

public class HomeRowViewOptionsTests
{
    [Fact]
    public void ViewOptionsUseWholphinPropertyNames()
    {
        var options = new HomeRowViewOptions
        {
            HeightDp = 172,
            Spacing = 16,
            ContentScale = PrefContentScale.FILL,
            AspectRatio = AspectRatio.TALL,
            ImageType = ViewOptionImageType.PRIMARY,
            ShowTitles = true,
            UseSeries = false,
            EpisodeContentScale = PrefContentScale.FILL,
            EpisodeAspectRatio = AspectRatio.WIDE,
            EpisodeImageType = ViewOptionImageType.PRIMARY,
        };
        var serializerOptions = new JsonSerializerOptions
        {
            Converters = { new JsonStringEnumConverter() },
        };

        var json = JsonSerializer.SerializeToElement(options, serializerOptions);
        string[] expectedNames =
        [
            "heightDp", "spacing", "contentScale", "aspectRatio", "imageType",
            "showTitles", "useSeries", "episodeContentScale", "episodeAspectRatio",
            "episodeImageType",
        ];

        Assert.Equal(expectedNames.Length, json.EnumerateObject().Count());
        foreach (var name in expectedNames)
        {
            Assert.True(json.TryGetProperty(name, out _), $"Missing JSON property {name}");
        }

        Assert.False(json.GetProperty("useSeries").GetBoolean());
        Assert.Equal("WIDE", json.GetProperty("episodeAspectRatio").GetString());
        var roundTrip = JsonSerializer.Deserialize<HomeRowViewOptions>(json, serializerOptions);
        Assert.NotNull(roundTrip);
        Assert.False(roundTrip.UseSeries);
        Assert.Equal(AspectRatio.WIDE, roundTrip.EpisodeAspectRatio);
    }
}
