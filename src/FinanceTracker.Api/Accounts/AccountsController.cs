using FinanceTracker.Api.Common;
using FinanceTracker.Application.Accounts.CreateAccount;
using FinanceTracker.Application.Accounts.GetAccountBalance;
using FinanceTracker.Application.Accounts.ListAccounts;
using FinanceTracker.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.Api.Accounts
{
    [ApiController]
    [Route("api/accounts")]
    public sealed class AccountsController : ControllerBase
    {
        private readonly ISender _sender;

        public AccountsController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public async Task<IActionResult> List(CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new ListAccountsQuery(User.GetUserId()), cancellationToken);

            if (result.IsFailure)
                return result.ToActionResult();

            var response = result.Value
                .Select(a => new AccountResponse(a.Id.Value, a.Name, a.Type, a.Currency, a.IsClosed))
                .ToList();

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAccountRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateAccountCommand(User.GetUserId(), request.Name, request.Type, request.Currency);
            var result = await _sender.Send(command, cancellationToken);

            if (result.IsFailure)
                return result.ToActionResult();

            var accountId = result.Value.Value;
            var response = new CreateAccountResponse(accountId);

            // A plain URL: there is no GetById action for CreatedAtAction.
            return Created($"/api/accounts/{accountId}", response);
        }

        [HttpGet("{id:guid}/balance")]
        public async Task<IActionResult> GetBalance(Guid id, CancellationToken cancellationToken)
        {
            var query = new GetAccountBalanceQuery(User.GetUserId(), new AccountId(id));
            var result = await _sender.Send(query, cancellationToken);

            if (result.IsFailure)
                return result.ToActionResult();

            var response = new AccountBalanceResponse(result.Value.Amount, result.Value.Currency);
            return Ok(response);
        }
    }
}
