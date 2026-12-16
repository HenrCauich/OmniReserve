using NSubstitute;
using Xunit;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Application.Reservations.Commands.CreateReservation;
using OmniReserve.Domain.Entities;

namespace OmniReserve.UnitTests;

public class CreateReservationCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenValidCommand_ReturnsNewReservationId()
    {
        // 1. Arrange
        var reservationRepoMock = Substitute.For<IReservationRepository>();

        var roomId = Guid.NewGuid();
        var guestId = Guid.NewGuid();
        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(3);

        var command = new CreateReservationCommand(roomId, guestId, startDate, endDate);

        reservationRepoMock
            .IsRoomAvailableAsync(roomId, startDate, endDate)
            .Returns(true);

        var handler = new CreateReservationCommandHandler(reservationRepoMock);

        // 2. Act
        var resultId = await handler.Handle(command, CancellationToken.None);

        // 3. Assert
        Assert.NotEqual(Guid.Empty, resultId);
        await reservationRepoMock.Received(1).IsRoomAvailableAsync(roomId, startDate, endDate);
        await reservationRepoMock.Received(1).AddAsync(Arg.Is<Reservation>(r => r.Id == resultId));
    }

    [Fact]
    public async Task Handle_WhenRoomIsNotAvailable_ThrowsException()
    {
        // 1. Arrange
        var reservationRepoMock = Substitute.For<IReservationRepository>();

        var roomId = Guid.NewGuid();
        var guestId = Guid.NewGuid();
        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(3);

        var command = new CreateReservationCommand(roomId, guestId, startDate, endDate);

        reservationRepoMock
            .IsRoomAvailableAsync(roomId, startDate, endDate)
            .Returns(false);

        var handler = new CreateReservationCommandHandler(reservationRepoMock);

        // 2. Act & Assert
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        await Assert.ThrowsAsync<Exception>(act);

        // 3. Aserción negativa: nunca debe intentar guardar la reserva
        await reservationRepoMock.DidNotReceive().AddAsync(Arg.Any<Reservation>());
    }
}