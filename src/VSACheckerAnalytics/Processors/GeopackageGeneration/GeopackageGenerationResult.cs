using Geopilot.PipelineCore.Pipeline;

namespace VsaCheckerAnalytics.Processors.GeopackageGeneration;

/// <summary>
/// Result of the <see cref="GeopackageGenerationProcess"/>.
/// </summary>
public sealed class GeopackageGenerationResult
{
    /// <summary>
    /// The generated GeoPackage, enriched with checker data, error matrix and analysis views,
    /// or <see langword="null"/> when the INTERLIS import failed.
    /// </summary>
    public IPipelineFile? GeneratedGeopackage { get; init; }

    /// <summary>
    /// The ili2gpkg log if the INTERLIS import failed, otherwise empty. A download action thus offers the
    /// reason of a failed import, and a successful run gets no extra download.
    /// </summary>
    public required IReadOnlyList<IPipelineFile> ImportLog { get; init; }

    /// <summary>
    /// A localized status message describing the outcome.
    /// </summary>
    public required LocalizedText StatusMessage { get; init; }
}
