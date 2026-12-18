using GymAdmin.Application.DTOs.Gyms;
using GymAdmin.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymAdmin.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Superusuario")]
public class GymsController : ControllerBase
{
    private readonly IGymService _gymService;
    public GymsController(IGymService gymService) { _gymService = gymService; }

    [HttpGet]
    public async Task<ActionResult<List<GymDto>>> GetAll() => Ok(await _gymService.GetAllAsync());

    [HttpPost]
    public async Task<ActionResult<GymDto>> Create([FromBody] CreateGymRequest request) => Ok(await _gymService.CreateAsync(request));

    [HttpPut("{id}")]
    public async Task<ActionResult<GymDto>> Update(int id, [FromBody] UpdateGymRequest request) => Ok(await _gymService.UpdateAsync(id, request));

    [HttpPatch("{id}/toggle-status")]
    public async Task<ActionResult<GymDto>> ToggleStatus(int id) => Ok(await _gymService.ToggleStatusAsync(id));

    [HttpPost("{id}/logo")]
    [RequestSizeLimit(2 * 1024 * 1024)]
    public async Task<ActionResult<GymDto>> UploadLogo(int id, IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { error = "Debe seleccionar una imagen válida." });

        if (file.Length > 2 * 1024 * 1024)
            return BadRequest(new { error = "La imagen comprimida supera el límite de 2 MB." });

        var allowedTypes = new[] { "image/webp", "image/jpeg", "image/png", "image/gif" };
        if (!allowedTypes.Contains(file.ContentType.ToLowerInvariant()))
            return BadRequest(new { error = "Formato de imagen no soportado. Use WebP, JPG, PNG o GIF." });

        using var ms = new MemoryStream();
        await file.CopyToAsync(ms);
        return Ok(await _gymService.UpdateLogoAsync(id, ms.ToArray(), file.ContentType));
    }

    [HttpDelete("{id}/logo")]
    public async Task<ActionResult<GymDto>> RemoveLogo(int id) => Ok(await _gymService.RemoveLogoAsync(id));

    [HttpGet("{id}/logo")]
    [AllowAnonymous]
    public async Task<IActionResult> GetLogo(int id)
    {
        var logo = await _gymService.GetLogoAsync(id);
        if (logo == null) return NotFound();

        Response.Headers.CacheControl = "public, max-age=31536000, immutable";
        return File(logo.Value.Data, logo.Value.ContentType);
    }
}
