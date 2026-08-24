using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeVault.Api.Data;
using SafeVault.Api.Models;
using SafeVault.Api.Security;

namespace SafeVault.Api.Controllers;

[ApiController]
[Route("api/vault")]
[Authorize]
public class VaultController : ControllerBase
{
    private readonly SafeVaultRepository _repository;
    private readonly OutputEncoder _encoder;

    public VaultController(SafeVaultRepository repository, OutputEncoder encoder)
    {
        _repository = repository;
        _encoder = encoder;
    }

    [HttpPost("notes")]
    public async Task<IActionResult> CreateNote(VaultNoteRequest request)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var note = new VaultNote
        {
            UserId = GetCurrentUserId(),
            Title = request.Title.Trim(),
            Content = request.Content.Trim()
        };

        note.Id = await _repository.CreateNoteAsync(note);

        return CreatedAtAction(
            nameof(GetNotes),
            new { id = note.Id },
            new { note.Id, note.Title }
        );
    }

    [HttpGet("notes")]
    public async Task<IActionResult> GetNotes()
    {
        var notes = await _repository.GetNotesForUserAsync(GetCurrentUserId());

        var safeNotes = notes.Select(note => new
        {
            note.Id,
            Title = _encoder.Encode(note.Title),
            Content = _encoder.Encode(note.Content)
        });

        return Ok(safeNotes);
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public IActionResult AdminOnly()
    {
        return Ok(new { message = "You have access to the Admin-only endpoint." });
    }

    private long GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(value, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid authenticated user.");
        }

        return userId;
    }
}
