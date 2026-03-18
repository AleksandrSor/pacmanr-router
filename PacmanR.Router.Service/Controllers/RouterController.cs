using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using PacmanR.Router.Client.Model;
using PacmanR.Router.Domain;
using PacmanR.Router.Service.Extensions;
using PacmanRelease.Identity.ClientAuthorization.JWT;

namespace PacmanR.Router.Service.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
[Authorize(Policy = PolicyNaming.AdminPolicyName)]
public class RouterController : ControllerBase
{
    private readonly IRouterRepository routerRepository;
    private readonly ILogger<RouterController> logger;

    public RouterController(
        IRouterRepository routerRepository,
        ILogger<RouterController> logger
    )
    {
        this.routerRepository = routerRepository;
        this.logger = logger;
    }

    /// <summary>
    /// Get all routers.
    /// </summary>
    /// <param name="per_page">Number of routers to return per page.</param>
    /// <returns>List of routers.</returns>
    /// <response code="200">Returns the list of routers.</response>
    /// <response code="500">If there is an error retrieving the routers.</response>
    [HttpGet, ActionName("GetAllAsync")]
    [AllowAnonymous] // Allow anonymous access for this endpoint
    [ProducesResponseType(typeof(IEnumerable<RouterClientModel>), 200)]
    [ProducesResponseType(500)]

    public async Task<ActionResult<IEnumerable<RouterClientModel>>> GetRouters(
        [FromQuery] string product = null,
        [FromQuery] int per_page = 50
    )
    {
        IEnumerable<Domain.Router> routers = new List<Domain.Router>();
        if (!string.IsNullOrEmpty(product))
        {
            routers = await routerRepository.GetAsync(r => r.Product == product);
        }
        else
        {
            routers = await routerRepository.GetAsync();
        }
        var result = routers.Take(per_page).Select(r => r.ToClientModel()); ;

        return Ok(result);
    }

    /// <summary>
    /// Get router by name.
    /// </summary>
    /// <param name="name">Name of the router to return.</param>
    /// <returns>List of routers.</returns>
    /// <response code="200">Returns the router.</response>
    /// <response code="404">Router with the name not found.</response>
    /// <response code="500">If there is an error retrieving the router.</response>
    [HttpGet("{name}"), ActionName("Get")]
    [AllowAnonymous] // Allow anonymous access for this endpoint
    [ProducesResponseType(typeof(RouterClientModel), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(500)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<RouterClientModel>> GetRouter(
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

        var result = router.ToClientModel();

        return Ok(result);
    }

    /// <summary>
    /// Create a new router.
    /// </summary>
    /// <param name="model">Router model to create.</param>
    /// <returns>Created router.</returns>
    /// <response code="201">Returns the created router.</response>
    /// <response code="400">If the model is invalid.</response>
    /// <response code="500">If there is an error creating the router.</response>
    [HttpPost, ActionName("Create")]
    [ProducesResponseType(typeof(RouterClientModel), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(500)]
    public async Task<IActionResult> CreateRouter(
        [FromBody] RouterPostModel model
    )
    {
        if (model == null)
        {
            return BadRequest(new { message = "Router model cannot be null." });
        }

        var router = model.ToDomainModel();
        await routerRepository.AddAsync(router);
        logger.LogInformation("Router created: {Name} by user: {User}.", router.Name, User.Identity?.Name ?? "Unknown");

        return CreatedAtAction("Get", new { name = router.Name }, router.ToClientModel());
    }

    /// <summary>
    /// Update or upsirt a router.
    /// </summary>
    /// <param name="name">Name of the router to update.</param>
    /// <param name="model">Router model with updated values.</param>
    /// <returns>No content.</returns>
    /// <response code="204">Returns no content if the update is successful.</response>
    /// <response code="400">If the model is invalid or name is null/empty.</response>
    /// <response code="500">If there is an error updating the router
    [HttpPut("{name}"), ActionName("Update")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(500)]
    public async Task<IActionResult> UpdateRouter(
        [FromRoute] string name,
        [FromBody] RouterPutModel model
    )
    {
        if (string.IsNullOrEmpty(name))
        {
            return BadRequest(new { message = "Router name cannot be null or empty." });
        }
        if (model == null)
        {
            return BadRequest(new { message = "Router model cannot be null." });
        }

        var record = model.ToDomainModel(name);
        await routerRepository.UpdateAsync(record);
        logger.LogInformation("Router updated: {Name} by user: {User}.", name, User.Identity?.Name ?? "Unknown");

        return NoContent();

    }

    /// <summary>
    /// Delete a router by name.
    /// </summary>
    /// <param name="name">Name of the router to delete.</param>
    /// <returns>No content.</returns>
    /// <response code="204">Returns no content if the deletion is successful.</response>
    /// <response code="400">If the name is null or empty.</response>
    /// <response code="500">If there is an error deleting the router.</response>
    [HttpDelete("{name}"), ActionName("Delete")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(500)]
    public async Task<IActionResult> DeleteRouter(
        [FromRoute] string name
    )
    {
        if (string.IsNullOrEmpty(name))
        {
            return BadRequest(new { message = "Router name cannot be null or empty." });
        }

        await routerRepository.DeleteAsync(name);
        logger.LogInformation("Router deleted: {Name} by user: {User}.", name, User.Identity?.Name ?? "Unknown");

        return NoContent();
    }



}
