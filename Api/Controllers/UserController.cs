using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Users.Commands;
using Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("users/v1/[controller]")]
[ApiController]
public class UserController(ISender sender, IUserQueries userQueries) : ControllerBase
{
    [HttpGet("[action]")]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> GetAll(CancellationToken cancellationToken)
    {
        var entities = await userQueries.GetAll(cancellationToken);

        return entities.Select(UserDto.FromDomainModel).ToList();
    }
    
    [HttpGet("[action]/{id:guid}")] 
    public async Task<ActionResult<UserDto>> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var entity = await userQueries.GetById(new UserId(id), cancellationToken);
        
        return entity.Match<ActionResult<UserDto>>(
            u => Ok(UserDto.FromDomainModel(u)), 
            () => NotFound());
    }
    
    [HttpGet("[action]")]
    public async Task<ActionResult<UserDto>> GetByEmail([FromQuery] string email, CancellationToken cancellationToken)
    {
        var entity = await userQueries.SearchByEmail(email, cancellationToken);

        return entity.Match<ActionResult<UserDto>>(
            u => Ok(UserDto.FromDomainModel(u)), 
            () => NotFound());
    }

    [HttpPost("[action]")]
    public async Task<ActionResult<TokenDto>> LoginWithGoogle([FromBody] GoogleLoginRequest request, CancellationToken cancellationToken)
    {
        var input = new UserLoginWithGoogleCommand
        {
            Token = request.Token
        };
        
        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<TokenDto>>(
            u => Ok(new TokenDto(u.Token)),
            e => e.ToObjectResult());
    }
    
    [HttpDelete("[action]/{id:guid}")]
    public async Task<ActionResult<UserDto>> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var input = new UserDeleteCommand
        {
            UserId = id
        };
        
        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<UserDto>>(
            u => Ok(UserDto.FromDomainModel(u)), 
            e => e.ToObjectResult());
    }
    
    [HttpPost("register")]
    public async Task<ActionResult<TokenDto>> Register([FromBody] StandardRegisterRequest request, CancellationToken cancellationToken)
    {
        var command = new RegisterUserCommand
        {
            Email = request.Email,
            Username = request.Username,
            Password = request.Password
        };
        
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<TokenDto>>(
            auth => Ok(new TokenDto(auth.Token)),
            e => e.ToObjectResult());
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenDto>> Login([FromBody] StandardLoginRequest request, CancellationToken cancellationToken)
    {
        var command = new LoginUserCommand
        {
            Email = request.Email,
            Password = request.Password
        };
        
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<TokenDto>>(
            auth => Ok(new TokenDto(auth.Token)),
            e => e.ToObjectResult());
    }
    
    [HttpPost("{id:guid}/top-up")]
    public async Task<ActionResult<UserDto>> TopUpBalance([FromRoute] Guid id, [FromBody] TopUpBalanceRequest request, CancellationToken cancellationToken)
    {
        if (request.Amount <= 0)
        {
            return BadRequest(new { Message = "Amount must be greater than zero." });
        }

        var command = new TopUpBalanceCommand
        {
            UserId = id,
            Amount = request.Amount
        };
        
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<UserDto>>(
            u => Ok(UserDto.FromDomainModel(u)),
            e => e.ToObjectResult());
    }
    
    [HttpPost("{id:guid}/withdraw")]
    public async Task<ActionResult<UserDto>> WithdrawFunds([FromRoute] Guid id, [FromBody] WithdrawFundsRequest request, CancellationToken cancellationToken)
    {
        if (request.Amount <= 0)
        {
            return BadRequest(new { Message = "Amount must be greater than zero." });
        }

        var command = new WithdrawFundsCommand
        {
            UserId = id,
            Amount = request.Amount
        };
        
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<UserDto>>(
            u => Ok(UserDto.FromDomainModel(u)),
            e => e.ToObjectResult());
    }
    
    [HttpGet("search-by-username")]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> SearchByUsername([FromQuery] string username, CancellationToken cancellationToken)
    {
        var entities = await userQueries.SearchByUsername(username, cancellationToken);
        
        return entities.Select(UserDto.FromDomainModel).ToList();
    }
}