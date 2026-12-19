using DesignApp.Application.Objects;

namespace DesignApp.Application.Interfaces;

/// <summary>Path-traces a self-contained, gzip-compressed room scene into a 4K equirectangular JPEG.</summary>
public interface IRoomPanoramaRenderer
{
    /// <summary>Submits one room and follows that job until its panorama is ready.</summary>
    Task<Result<byte[]>> RenderAsync(byte[] scene, CancellationToken cancellationToken);
}
