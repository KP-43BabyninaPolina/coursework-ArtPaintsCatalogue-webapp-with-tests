using Microsoft.AspNetCore.Mvc;
using PaintCatalogue_WebAPI.Dtos.Paint;
using PaintCatalogue_WebAPI.Dtos.Pigment;
using PaintCatalogue_WebAPI.Services.Contracts;

namespace PaintCatalogue_WebAPI.Controllers;

[ApiController]
[Route("api/pigments")]
[Produces("application/json")]
public class PigmentController : ControllerBase
{
    private readonly IPigmentService _pigmentService;

    public PigmentController(IPigmentService pigmentService)
    {
        _pigmentService = pigmentService;
    }

    /// <summary>
    /// Returns all pigments in the catalogue.
    /// </summary>
    /// <response code="200">All pigments (or an empty array) are returned successfully.</response>
    [HttpGet(Name = "GetAllPigments")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PigmentOutputDto>>> Get()
    {
        var result = await _pigmentService.GetAllAsync();
        return Ok(result);
    }

    /// <summary>
    /// Retrieves a pigment by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the pigment.</param>
    /// <response code="200">The requested pigment is returned successfully.</response>
    /// <response code="404">If the pigment with the specified ID is not found.</response>
    [HttpGet("{id:int:min(1)}", Name = "GetPigmentById")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PigmentOutputDto>> Get(int id)
    {
        var pigment = await _pigmentService.GetByIdAsync(id);
        if (pigment is null) return NotFound();

        return Ok(pigment);
    }

    /// <summary>
    /// Retrieves paints associated with the specified pigment.
    /// </summary>
    /// <param name="id">The unique identifier of the pigment.</param>
    /// <response code="200">The paints using this pigment are returned successfully.</response>
    /// <response code="404">If the pigment with the specified ID does not exist.</response>
    [HttpGet("{id:int:min(1)}/paints", Name = "GetAllPaintsByPigmentId")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<PaintOutputDto>>> GetPaints(int id)
    {
        var result = await _pigmentService.GetPaintsByPigmentIdAsync(id);
        if (!result.IsSuccess)
        {
            return NotFound(new { Error = result.ErrorMessage });
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Creates a pigment and adds it to the catalogue.
    /// </summary>
    /// <param name="newPigmentDto">The pigment code and name.</param>
    /// <response code="201">The pigment is created successfully.</response>
    /// <response code="400">If the provided pigment data is invalid.</response>
    /// <response code="409">If a pigment with the same code already exists.</response>
    [HttpPost(Name = "CreatePigment")]
    [ProducesResponseType(typeof(PigmentOutputDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PigmentOutputDto>> Create([FromBody] PigmentCreateDto newPigmentDto)
    {
        var result = await _pigmentService.CreateAsync(newPigmentDto);
        if (!result.IsSuccess)
        {
            return result.StatusCode == StatusCodes.Status409Conflict
                ? Conflict(new { Error = result.ErrorMessage })
                : BadRequest(new { Error = result.ErrorMessage });
        }

        var createdPigment = result.Data!;
        return CreatedAtAction(nameof(Get), new { id = createdPigment.Id }, createdPigment);
    }

    /// <summary>
    /// Updates an existing pigment.
    /// </summary>
    /// <param name="id">The unique identifier of the pigment to update.</param>
    /// <param name="updatedPigmentDto">The updated pigment code and name.</param>
    /// <response code="200">The pigment is updated successfully.</response>
    /// <response code="400">If the provided pigment data is invalid.</response>
    /// <response code="404">If the pigment with the specified ID is not found.</response>
    /// <response code="409">If another pigment already uses the specified code.</response>
    [HttpPut("{id:int:min(1)}", Name = "UpdatePigmentById")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PigmentOutputDto>> Update(
        int id,
        [FromBody] PigmentCreateDto updatedPigmentDto)
    {
        var result = await _pigmentService.UpdateAsync(id, updatedPigmentDto);
        if (!result.IsSuccess)
        {
            return result.StatusCode switch
            {
                StatusCodes.Status404NotFound => NotFound(new { Error = result.ErrorMessage }),
                StatusCodes.Status409Conflict => Conflict(new { Error = result.ErrorMessage }),
                _ => BadRequest(new { Error = result.ErrorMessage })
            };
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Deletes a pigment that is not used by any paint.
    /// </summary>
    /// <param name="id">The unique identifier of the pigment to delete.</param>
    /// <response code="204">The pigment is deleted successfully.</response>
    /// <response code="404">If the pigment with the specified ID is not found.</response>
    /// <response code="409">If the pigment is used by one or more paints.</response>
    [HttpDelete("{id:int:min(1)}", Name = "DeletePigmentById")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _pigmentService.DeleteAsync(id);
        if (!result.IsSuccess)
        {
            return result.StatusCode == StatusCodes.Status409Conflict
                ? Conflict(new { Error = result.ErrorMessage })
                : NotFound(new { Error = result.ErrorMessage });
        }

        return NoContent();
    }

    /// <summary>
    /// Deletes all pigments when none are used by paints.
    /// </summary>
    /// <response code="204">All pigments are deleted successfully.</response>
    /// <response code="409">If one or more pigments are used by paints.</response>
    [HttpDelete(Name = "DeleteAllPigments")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteAll()
    {
        var result = await _pigmentService.DeleteAllAsync();
        if (!result.IsSuccess)
        {
            return Conflict(new { Error = result.ErrorMessage });
        }

        return NoContent();
    }
}