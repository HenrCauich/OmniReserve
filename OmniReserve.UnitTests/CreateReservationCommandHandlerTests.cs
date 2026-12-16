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

        var command = new CreateReservationCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3));

        reservationRepoMock
            .IsRoomAvailableAsync(Arg.Any<Guid>(), Arg.Any<DateTime>(), Arg.Any<DateTime>())
            .Returns(true);

        var handler = new CreateReservationCommandHandler(reservationRepoMock);

        // 2. Act
        var resultId = await handler.Handle(command, CancellationToken.None);

        // 3. Assert
        Assert.NotEqual(Guid.Empty, resultId);
        await reservationRepoMock.Received(1).AddAsync(Arg.Any<Reservation>());
    }
}