using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Accounting.BackOffice.Api.Hubs;

[Authorize]
public class PaymentsHub : Hub
{
}