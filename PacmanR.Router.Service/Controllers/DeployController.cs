using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using PacmanR.Router.Client.Model;
using PacmanR.Router.Delivery.Abstraction;
using PacmanR.Router.Domain;
using PacmanR.Router.Packager.Abstraction;
using PacmanR.Router.Service.Extensions;
using PacmanRelease.Identity.ClientAuthorization.JWT;

namespace PacmanR.Router.Service.Controllers;

[ApiController]
[Route("api/v1/router/{name}/deploy")]
[Produces("application/json")]
[Authorize]
public class DeployController : ControllerBase
{
    private readonly IRouterRepository routerRepository;
    private readonly ILogger<DeployController> logger;
    private readonly IPackager packager;
    private readonly IEnumerable<IDelivery> deliveries;

    public DeployController(
        IRouterRepository routerRepository,
        ILogger<DeployController> logger,
        IPackager packager,
        IEnumerable<IDelivery> deliveries
    )
    {
        this.routerRepository = routerRepository;
        this.logger = logger;
        this.packager = packager;
        this.deliveries = deliveries;
    }

    /// <summary>
    /// Get deployment values for a router.
    /// </summary>
    /// <param name="name">Name of the router to get deployment values for.</param>
    /// <returns>Deployment values for the router.</returns>
    /// <response code="200">Returns the deployment values.</response>
    /// <response code="400">If the name is null or empty.</response>
    /// <response code="404">If the router with the name is not found.</response>
    /// <response code="500">If there is an error retrieving the deployment values.</response
    [HttpGet, ActionName("GetDeployValues")]
    [ProducesResponseType(typeof(DeployValuesClientModel), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(500)]
    [AllowAnonymous] // Allow anonymous access for this endpoint
    public async Task<ActionResult<DeployValuesClientModel>> GetDeployValues(
        [FromRoute] string name
    )
    {
        if (string.IsNullOrEmpty(name))
        {
            return BadRequest(new { message = "Router name cannot be null or empty." });
        }
        var router = await routerRepository.GetAsync(name);
        if (router == null)
        {
            return NotFound(new { message = $"Router with name '{name}' not found." });
        }
        var deployValues = router.ToClientDeployValues();
        return Ok(deployValues);
    }

    /// <summary>
    /// Deploy a new router domain/stage config.
    /// </summary>
    /// <param name="name">Name of the router to deploy.</param>
    /// <param name="deployValues">Deployment values.</param>
    /// <returns>No content.</returns>
    /// <response code="204">Returns no content if the deployment is successful.</response>
    /// <response code="400">If the name is null or empty, or deploy values are null.</response>
    /// <response code="403">If not  authorized to deploy on stage.</response>
    /// <response code="404">If the router with the name is not found.</response>
    /// <response code="500">If there is an error deploying the
    [HttpPut, ActionName("Deploy")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [ProducesResponseType(500)]
    [Authorize] // Require default authentication
    public async Task<IActionResult> DeployRouter(
    [FromRoute] string name,
    [FromBody] DeployValuesPostModel deployValues
)
    {
        if (string.IsNullOrEmpty(name))
        {
            return BadRequest(new { message = "Router name cannot be null or empty." });
        }
        if (deployValues == null)
        {
            return BadRequest(new { message = "Deploy values cannot be null." });
        }

        var router = await routerRepository.GetAsync(name);
        if (router == null)
        {
            return NotFound(new { message = $"Router with name '{name}' not found." });
        }

        if (!User.HasRightOnStage(router.RootStage))
        // && !User.IsAdmin()) //remove it after testing
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = $"You do not have rights to deploy to this stage: {router.RootStage}." });
        }

        router.Deploy = deployValues.ToDomainDeployValues();

        if (User.Identity is not null)
        {
            router.Deploy.Publisher = User.Identity.Name;
            router.Deploy.PublisherEmail = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        }

        try
        {

            var package = await packager.PackAsync(router);

            var delivery = deliveries.FirstOrDefault(c => c.CourierKey() == package.Upstream?.Type);

            if (delivery == null)
            {
                logger.LogWarning("Delivery for upstream - {upstreamType} not found, router: {RouterName}, Id: {DeployId}", package.Upstream?.Type, package.Router?.Name, package.Id);
                return BadRequest(new { message = $"Delivery for upstream - {package.Upstream?.Type} not found, router: {package.Router?.Name}, Id: {package.Id}" });
            }

            await delivery.DeliverAsync(package);

            await routerRepository.UpdateAsync(router);
            logger.LogInformation("Router deployed: {Name} by user: {User} on stage: {Stage}.", name, User.Identity?.Name ?? "Unknown", router.RootStage);

            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deploying router: {Name} on stage: {Stage}.", name, router.RootStage);
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
        }
    }
}

