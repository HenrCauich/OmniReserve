using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using OmniReserve.Application.Rooms.Commands.CreateRoom;

namespace OmniReserve.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("GlobalLimit")]
public class RoomsController : ControllerBase
{
    private readonly ISender _sender;

    public RoomsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Obtiene el catálogo de habitaciones del hotel.
    /// </summary>
    /// <returns>Una lista con las habitaciones registradas en el sistema.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(object[]), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public IActionResult GetRooms()
    {
        return Ok(Array.Empty<object>());
    }

    /// <summary>
    /// Crea una nueva habitación en el sistema.
    /// </summary>
    /// <param name="command">Datos de la habitación a registrar.</param>
    /// <returns>El identificador único de la habitación creada.</returns>
    /// <remarks>
    /// Ejemplo de cuerpo (body):
    ///
    ///     POST /api/rooms
    ///     {
    ///        "roomNumber": "202",
    ///        "type": 2,
    ///        "pricePerNight": 250.0
    ///     }
    ///
    /// </remarks>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> CreateRoom([FromBody] CreateRoomCommand command)
    {
        var roomId = await _sender.Send(command);
        return Ok(roomId);
    }
}