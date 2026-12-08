using Data;
using DTOs;
using Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Controllers;

[Authorize]
[ApiController]
[Route("people")]
public class PeopleController: ControllerBase
{
    private readonly AppDbContext _db;

    public PeopleController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> CreatePerson(
        CreatePersonRequest request
    )
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest("Name is required.");
        }

        var person = new Person 
        {
            UserId = GetUserId(),
            Name = request.Name.Trim(),
            Notes = request.Notes.Trim()
        };

        _db.People.Add(person);
        await _db.SaveChangesAsync();

        var response = new PersonDetailResponse(
            person.Id,
            person.Name,
            person.Notes,
            person.AiSummary
        );

        return StatusCode(201,response);
    }

    [HttpGet]
    public async Task<IActionResult> GetPeople(
        string? search = null,
        int page = 1,
        int pageSize = 20
    )
    {
        if (page < 1 || page > 1000000)
        {
            return BadRequest("Invalid Page.");
        }

        if (pageSize < 1 || pageSize > 100)
        {
            return BadRequest("Invalid page size.");
        }

        var userId = GetUserId();

        var query = _db.People
            .AsNoTracking()
            .Where(p => p.UserId == userId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim()
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_");
            
            var pattern = $"%{keyword}%";

            query = query.Where(p =>
                EF.Functions.ILike(p.Name, pattern) ||
                EF.Functions.ILike(p.Notes, pattern) ||
                EF.Functions.ILike(p.AiSummary, pattern)
            );
        }

        var people = await query
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id)
            .Skip((page -1) * pageSize)
            .Take(pageSize)
            .Select(p => new PersonListItemResponse(
                p.Id,
                p.Name
            ))
            .ToListAsync();
        
        return Ok(people);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetPerson(Guid id)
    {

        var userId = GetUserId();

        var person = await _db.People
            .AsNoTracking()
            .Where(p => p.Id == id && p.UserId == userId)
            .Select(p => new PersonDetailResponse(
                p.Id,
                p.Name,
                p.Notes,
                p.AiSummary
            ))
            .FirstOrDefaultAsync();

        if (person == null)
            return NotFound();
        
        return Ok(person);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdatePerson(
        Guid id,
        UpdatePersonRequest request
    )
    {
        
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest("Name is required");
        }

        var userId = GetUserId();

        var person = await _db.People
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (person == null)
        {
            return NotFound();
        }

        person.Name = request.Name.Trim();
        person.Notes = request.Notes.Trim();

        await _db.SaveChangesAsync();

        var response = new PersonDetailResponse(
            person.Id,
            person.Name,
            person.Notes,
            person.AiSummary
        );

        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeletePerson(Guid id)
    {

        var userId = GetUserId();

        var deleted = await _db.People
            .Where(p => p.Id == id && p.UserId == userId)
            .ExecuteDeleteAsync();
        
        if (deleted == 0)
        {
            return NotFound();
        }

        return NoContent();
    }


    private Guid GetUserId()
    {
        return Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );
    }

}