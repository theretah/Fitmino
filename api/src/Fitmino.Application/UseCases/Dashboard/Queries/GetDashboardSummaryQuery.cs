using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.DTOs;
using Fitmino.Application.Messaging;
using Fitmino.Application.Services;

namespace Fitmino.Application.UseCases.Dashboard.Queries;

public sealed record GetDashboardSummaryQuery : IQuery<DashboardSummaryDTO?>;

public sealed class GetDashboardSummaryQueryHandler(ICurrentUser _currentUser, IUnitOfWork _unit)
    : IQueryHandler<GetDashboardSummaryQuery, DashboardSummaryDTO?>
{
    public async Task<Result<DashboardSummaryDTO?>> Handle(
        GetDashboardSummaryQuery request,
        CancellationToken ct
    )
    {
        var user = await _unit.User.GetByIdAsync(_currentUser.Id, ct);
        if (user == null)
            return new Error("User not found");

        var dailyLogs = await _unit.DailyLog.GetAllAsync(_currentUser.Id, ct);
        return DashboardSummaryCalculator.Compute(dailyLogs, user);
    }
}
