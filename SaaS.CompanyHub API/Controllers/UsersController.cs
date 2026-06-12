using BCrypt.Net;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaaS.CompanyHub.Entities;
using SaaS.CompanyHub.Infrastructure;
using SaaS.CompanyHub_API.Dtos;

namespace SaaS.CompanyHub_API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ITenantProvider _tenantProvider;
    private readonly IValidator<CreateEmployeeRequest> _createEmployeeValidator;

    /// <summary>
    /// Initializes a new instance of the UsersController.
    /// </summary>
    /// <param name="context">The application database context.</param>
    /// <param name="tenantProvider">Service to resolve the current tenant ID.</param>
    /// <param name="createEmployeeValidator">Validator for create employee requests.</param>
    public UsersController(
        AppDbContext context,
        ITenantProvider tenantProvider,
        IValidator<CreateEmployeeRequest> createEmployeeValidator)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _tenantProvider = tenantProvider ?? throw new ArgumentNullException(nameof(tenantProvider));
        _createEmployeeValidator = createEmployeeValidator ?? throw new ArgumentNullException(nameof(createEmployeeValidator));
    }

    /// <summary>
    /// Registers a new employee for the current tenant.
    /// </summary>
    /// <param name="request">Request containing the employee's email, password, and optional role.</param>
    /// <returns>The created employee user.</returns>
    [HttpPost]
    public async Task<IActionResult> CreateEmployeeAsync([FromBody] CreateEmployeeRequest request)
    {
        var validationResult = await _createEmployeeValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());
            return BadRequest(new { errors });
        }

        try
        {
            var isDuplicate = await _context.Users.AnyAsync(u => u.Email == request.Email);
            if (isDuplicate)
            {
                return Conflict(new { message = "A user with this email already exists in your organization." });
            }

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
            var tenantId = _tenantProvider.GetCurrentTenantId();

            var user = new User
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PasswordHash = passwordHash,
                Role = "Employee"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var response = new UserResponse
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role
            };

            return StatusCode(201, response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while creating the employee.", error = ex.Message });
        }
    }

    /// <summary>
    /// Retrieves all employees for the current tenant.
    /// Data isolation is automatically handled by global query filters.
    /// </summary>
    /// <returns>List of users for the current tenant.</returns>
    [HttpGet]
    public async Task<IActionResult> GetUsersAsync()
    {
        try
        {
            var users = await _context.Users.ToListAsync();

            var response = users.Select(u => new UserResponse
            {
                Id = u.Id,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Role = u.Role
            }).ToList();

            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving employees.", error = ex.Message });
        }
    }
}
