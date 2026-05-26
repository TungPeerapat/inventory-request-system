using InventoryRequest.API.API.Dtos;
using InventoryRequest.API.Domain.Enums;

namespace InventoryRequest.API.Services.Interfaces;

public interface IRequestService
{
    Task<RequestHeaderDto> CreateRequestAsync(CreateRequestDto dto);
    Task<IEnumerable<RequestHeaderDto>> GetRequestsAsync(RequestStatus? status = null, int? requesterId = null);
    Task<RequestHeaderDto?> GetRequestByIdAsync(int id);
    Task<bool> ApproveRequestAsync(int requestId, int approverId, string? remarks = null);
    Task<bool> RejectRequestAsync(int requestId, int approverId, string? remarks = null);
    Task<bool> DispatchRequestAsync(int requestId, int storekeeperId, List<RequestDetailDto>? customQuantities = null);
    Task<DashboardDto> GetDashboardStatsAsync();
}
