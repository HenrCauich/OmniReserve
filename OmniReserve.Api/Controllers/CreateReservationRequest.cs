namespace OmniReserve.Api.Controllers;

public record CreateReservationRequest(
    Guid RoomId,
    DateTime StartDate,
    DateTime EndDate);