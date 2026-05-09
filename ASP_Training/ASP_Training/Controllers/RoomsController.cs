using ASP_Training.Models;
using Microsoft.AspNetCore.Mvc;
namespace ASP_Training.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{

    [HttpGet]
    public ActionResult<IEnumerable<Room>> GetRooms(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        
        var rooms = AppData.Rooms.AsEnumerable();

        if (minCapacity.HasValue)
        {
            
            rooms = rooms.Where(r => r.Capacity >= minCapacity.Value);
        }
        
        if (hasProjector.HasValue)
        {
            
            rooms = rooms.Where(r => r.HasProjector == hasProjector.Value);
        }
        
        if (activeOnly == true)
        {
            
            rooms = rooms.Where(r => r.IsActive);
        }
        
        return Ok(rooms);

    }

    [HttpGet("{id:int}")]
    public ActionResult<IEnumerable<Room>> GetRoomById(int id)
    {
        var room = AppData.Rooms.FirstOrDefault(r => r.Id == id);

        if (room is null)
        {
            return NotFound();
            
        }
        
        return Ok(room);
        
    }
    
    [HttpGet("building/buildingCode")]
    public ActionResult<Room> GetRoomByBuilding([FromRoute] string buildingCode)
    {
        var room = AppData.Rooms.Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase));
        
        return Ok(room);
        
    }
    
    [HttpPost]
    public ActionResult<Room> CreateRoom([FromRoute] Room room)
    {
       
        room.Id = AppData.Rooms.Any() ? AppData.Rooms.Max(r => r.Id) + 1 : 1;
        
        AppData.Rooms.Add(room);
        
        return CreatedAtAction(nameof(GetRoomById), new { id = room.Id }, room);
        
    }
    
    [HttpPut("{id:int}")]
    public ActionResult<Room> UpdateRoom([FromRoute] int id, [FromBody] Room updatedRoom)
    {
       
        var room = AppData.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null)
        {
            return NotFound();
        }

        room.Name = updatedRoom.Name;
        room.Capacity = updatedRoom.Capacity;
        room.IsActive = updatedRoom.IsActive;
        room.BuildingCode = updatedRoom.BuildingCode;
        room.Floor = updatedRoom.Floor;
        room.HasProjector = updatedRoom.HasProjector;
        return Ok(room);
        
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteRoom([FromRoute] int id)
    {
        
        var room = AppData.Rooms.FirstOrDefault(r => r.Id == id);

        if (room is null)
        {
            return NotFound();
        }

        var hasReservations = AppData.Reservations.Any(r => r.RoomId == id);

       if (hasReservations)
           return Conflict("Nie mozna usunac pokoju z rezerwacja");
       
       AppData.Rooms.Remove(room);
        return NoContent();
    }

} 


