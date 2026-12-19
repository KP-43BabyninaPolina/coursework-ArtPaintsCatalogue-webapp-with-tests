using Microsoft.AspNetCore.Mvc;
using PaintCatalogue_WebAPI.Dtos.Paint;
using PaintCatalogue_WebAPI.Services.Contracts;

namespace PaintCatalogue_WebAPI.Controllers;

[ApiController]
[Route("api/paints")]
[Produces("application/json")]
public class PaintController : ControllerBase
{
    private readonly IPaintService _paintService;

    public PaintController(IPaintService paintService)
    {
        _paintService = paintService;
    }

    /// <summary>
    /// Returns a list of all paints in the catalogue.
    /// </summary>
    /// <returns>A collection of paints.</returns>
    /// <response code="200">All paints (or an empty array) are returned successfully.</response>
    [HttpGet(Name = "GetAllPaints")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PaintOutputDto>>> Get([FromQuery] bool? isNatural)
    {
        var result = await _paintService.GetAllAsync(isNatural);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves a specific paint by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the paint.</param>
    /// <returns>The requested paint.</returns>
    /// <response code="200">Requested paint is returned successfully.</response>
    /// <response code="404">If the paint with the specified ID is not found.</response>
    [HttpGet("{id:int:min(1)}", Name = "GetPaintById")]
    [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
    public async Task<ActionResult<PaintOutputDto>> Get(int id)
    {
        var paint = await _paintService.GetByIdAsync(id);
        if (paint is null) return NotFound();

        return Ok(paint);
    }

    /// <summary>
    /// Creates a new paint and adds it to the catalogue.
    /// </summary>
    /// <param name="newPaintDto">The paint object containing details like name and brand ID.</param>
    /// <returns>The newly created paint along with its generated ID.</returns>
    /// <response code="201">New paint is created successfully.</response>
    /// <response code="400">
    /// If the provided paint data is invalid, or if the specified brand ID does not exist in the catalogue.
    /// </response>
    /// <response code="409">If the color code is already used by a paint of the same brand.</response>
    [HttpPost(Name = "CreatePaint")]
    [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PaintOutputDto>> Create([FromBody] PaintCreateDto newPaintDto)
    {
        var result = await _paintService.CreateAsync(newPaintDto);
        if (!result.IsSuccess)
        {
            return result.StatusCode == StatusCodes.Status409Conflict
                ? Conflict(new { Error = result.ErrorMessage })
                : BadRequest(new { Error = result.ErrorMessage });
        }

        return CreatedAtAction(nameof(Get), new { id = result.Data!.Id }, result.Data);
    }

    /// <summary>
    /// Updates an existing paint's details.
    /// </summary>
    /// <param name="id">The unique identifier of the paint to update.</param>
    /// <param name="updatedPaintDto">The updated paint data.</param>
    /// <returns>The updated paint.</returns>
    /// <response code="200">The paint is updated successfully.</response>
    /// <response code="400">
    /// If the provided paint data is invalid, or if the specified brand ID does not exist in the catalogue.
    /// </response>
    /// <response code="404">If the paint with the specified ID is not found.</response>
    [HttpPut("{id:int:min(1)}", Name = "UpdatePaintById")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PaintOutputDto>> Update(int id, [FromBody] PaintCreateDto updatedPaintDto)
    {
        var result = await _paintService.UpdateAsync(id, updatedPaintDto);
        if (!result.IsSuccess)
        {
            return result.StatusCode == StatusCodes.Status404NotFound
                ? NotFound(new { Error = result.ErrorMessage })
                : BadRequest(new { Error = result.ErrorMessage });
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Deletes a specific paint.
    /// </summary>
    /// <param name="id">The unique identifier of the brand to delete.</param>
    /// <response code="204">The paint is deleted successfully .</response>
    /// <response code="404">If the paint with the specified ID was not found.</response>
    [HttpDelete("{id:int:min(1)}", Name = "DeletePaintById")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _paintService.DeleteAsync(id);
        if (!result.IsSuccess)
        {
            return NotFound();
        }

        return NoContent();
    }

    /// <summary>
    /// Deletes all paints from the catalogue.
    /// </summary>
    /// <response code="204">All paints are deleted successfully .</response>
    [HttpDelete(Name = "DeleteAllPaints")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteAll()
    {
        await _paintService.DeleteAllAsync();
        return NoContent();
    }
}