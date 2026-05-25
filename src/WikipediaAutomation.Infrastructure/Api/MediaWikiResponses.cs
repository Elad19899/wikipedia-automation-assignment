// Task 1 — API response DTOs.
// Minimal shape of the MediaWiki Parse API JSON used by MediaWikiApiClient.
// Two endpoints are mapped: prop=sections (list of section descriptors used
// to find the index for a heading) and prop=text&section=N (the HTML body
// for that section, returned under parse.text["*"]).

using System.Text.Json.Serialization;

namespace WikipediaAutomation.Infrastructure.Api;

internal sealed class SectionListResponse
{
    [JsonPropertyName("parse")]
    public SectionListParse? Parse { get; set; }
}

internal sealed class SectionListParse
{
    [JsonPropertyName("sections")]
    public List<SectionEntry> Sections { get; set; } = [];
}

internal sealed class SectionEntry
{
    [JsonPropertyName("line")]
    public string Line { get; set; } = string.Empty;

    [JsonPropertyName("index")]
    public string Index { get; set; } = string.Empty;

    [JsonPropertyName("anchor")]
    public string Anchor { get; set; } = string.Empty;
}

internal sealed class SectionTextResponse
{
    [JsonPropertyName("parse")]
    public SectionTextParse? Parse { get; set; }
}

internal sealed class SectionTextParse
{
    [JsonPropertyName("text")]
    public SectionTextBody? Text { get; set; }
}

internal sealed class SectionTextBody
{
    [JsonPropertyName("*")]
    public string Content { get; set; } = string.Empty;
}
