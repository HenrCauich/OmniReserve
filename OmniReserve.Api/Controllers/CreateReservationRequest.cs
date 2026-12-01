namespace OmniReserve.API.Controllers;

public record CreateReservationRequest(
    Guid RoomId,
    DateTime StartDate,
    DateTime EndDate);