using System.Net.Mime;
using Jellyfin.Plugin.ZllSkipIntro.Models;
using Jellyfin.Plugin.ZllSkipIntro.Services;
using MediaBrowser.Common.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.ZllSkipIntro.Controllers;

/// <summary>
/// Administrative API for refreshing manual segments after configuration changes.
/// </summary>
[Authorize(Policy = Policies.RequiresElevation)]
[ApiController]
[Produces(MediaTypeNames.Application.Json)]
[Route("ZllSkipIntro")]
public sealed class ZllSkipIntroController : ControllerBase
{
    private readonly SegmentRefreshService _refreshService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ZllSkipIntroController"/> class.
    /// </summary>
    /// <param name="refreshService">Incremental segment refresh service.</param>
    public ZllSkipIntroController(SegmentRefreshService refreshService)
    {
        _refreshService = refreshService;
    }

    /// <summary>
    /// Refreshes native media segments for all episodes covered by a rule scope.
    /// </summary>
    /// <param name="request">Scope to refresh.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Refresh result.</returns>
    [HttpPost("Refresh")]
    [ProducesResponseType<RefreshScopeResult>(StatusCodes.Status200OK)]
    public async Task<ActionResult<RefreshScopeResult>> RefreshAsync(
        [FromBody] RefreshScopeRequest request,
        CancellationToken cancellationToken)
    {
        if (request.ScopeId == Guid.Empty)
        {
            return BadRequest("ScopeId is required.");
        }

        return Ok(await _refreshService.RefreshAsync(request, cancellationToken).ConfigureAwait(false));
    }
}

