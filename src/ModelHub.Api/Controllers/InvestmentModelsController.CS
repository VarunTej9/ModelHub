using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ModelHub.Application.Contracts;
using ModelHub.Domain.Entities;
using ModelHub.Domain.Exceptions;
using ModelHub.Infrastructure.Persistence;
using DomainValidationException = ModelHub.Domain.Exceptions.ValidationException;

namespace ModelHub.Api.Controllers;

[ApiController]
[Route("api/investment-models")]
public sealed class InvestmentModelsController : ControllerBase
{
    private readonly ModelHubDbContext _db;

    public InvestmentModelsController(ModelHubDbContext db)
    {
        _db = db;
    }

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var model = await _db.InvestmentModels
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

        return model is null ? NotFound() : Ok(ToResponse(model));
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "AnalystOnly")]
    public Task<IActionResult> Update(
        int id,
        [FromBody] UpdateInvestmentModelRequest request,
        CancellationToken cancellationToken) =>
        ApplyAnalystChangeAsync(
            id,
            (model, userId) =>
                model.UpdateDraft(request.Name, request.Description, userId),
            cancellationToken);

    [HttpPost("{id:int}/return-to-draft")]
    [Authorize(Policy = "AnalystOnly")]
    public Task<IActionResult> ReturnToDraft(
        int id,
        CancellationToken cancellationToken) =>
        ApplyAnalystChangeAsync(
            id,
            (model, userId) => model.ReturnToDraft(userId),
            cancellationToken);

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AnalystOnly")]
    public Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken) =>
        ApplyAnalystChangeAsync(
            id,
            (model, userId) => model.SoftDelete(userId),
            cancellationToken,
            returnNoContent: true);

    [HttpPost("{id:int}/submit")]
    [Authorize(Policy = "AnalystOnly")]
    public Task<IActionResult> Submit(
        int id,
        CancellationToken cancellationToken) =>
        ApplyAnalystChangeAsync(
            id,
            (model, _) => model.Submit(),
            cancellationToken);

    [HttpPost("{id:int}/approve")]
    [Authorize(Policy = "ReviewerOnly")]
    public Task<IActionResult> Approve(
        int id,
        CancellationToken cancellationToken) =>
        ApplyChangeAsync(
            id, model => model.Approve(), cancellationToken);

    [HttpPost("{id:int}/reject")]
    [Authorize(Policy = "ReviewerOnly")]
    public Task<IActionResult> Reject(
        int id,
        CancellationToken cancellationToken) =>
        ApplyChangeAsync(
            id, model => model.Reject(), cancellationToken);

    private async Task<IActionResult> ApplyAnalystChangeAsync(
        int id,
        Action<InvestmentModel, int> change,
        CancellationToken cancellationToken,
        bool returnNoContent = false)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (!int.TryParse(claim, out var userId) || userId <= 0)
        {
            return Unauthorized();
        }

        return await ApplyChangeAsync(
            id,
            model => change(model, userId),
            cancellationToken,
            ownerId: userId,
            returnNoContent: returnNoContent);
    }

    private async Task<IActionResult> ApplyChangeAsync(
        int id,
        Action<InvestmentModel> change,
        CancellationToken cancellationToken,
        int? ownerId = null,
        bool returnNoContent = false)
    {
        var model = await _db.InvestmentModels
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (model is null)
        {
            return NotFound();
        }

        if (ownerId.HasValue && model.CreatedByUserId != ownerId.Value)
        {
            return Forbid();
        }

        try
        {
            change(model);
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DomainValidationException exception)
        {
            foreach (var field in exception.Errors)
            {
                foreach (var message in field.Value)
                {
                    ModelState.AddModelError(field.Key, message);
                }
            }

            return ValidationProblem(ModelState);
        }
        catch (BusinessRuleException exception)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Model state does not allow this action.",
                detail: exception.Message);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "The model changed while your request was running.",
                detail: "Reload the model and retry if the action is still allowed.");
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is SqliteException
            {
                SqliteExtendedErrorCode: 2067
            } sqliteException
            && sqliteException.Message.Contains(
                "InvestmentModels.Name", StringComparison.OrdinalIgnoreCase))
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "An active model with this name already exists.");
        }

        return returnNoContent ? NoContent() : Ok(ToResponse(model));
    }

    private static InvestmentModelResponse ToResponse(InvestmentModel model) =>
        new(
            model.Id,
            model.Name,
            model.Description,
            model.Status,
            model.CreatedByUserId);
}
