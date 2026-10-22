using Api.DTOs;
using Api.Storage;
using Riok.Mapperly.Abstractions;

namespace Api.Mappings;

/// <summary>
/// Mapeo StoredMedia -&gt; MediaFileDto generado por Mapperly.
/// </summary>
[Mapper]
public partial class MediaMapper
{
    public partial MediaFileDto ToDto(StoredMedia media);
}
