using _246k_37.Models;
using _246k_37.Storage;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace _246k_37.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            var eq = EquipmentStorage.Load();
            return Ok(ApiResponse<List<Equipment>>.Ok(eq, "Список оборудования получен"));
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var eq = EquipmentStorage.Load();
            var e = eq.FirstOrDefault(x => x.Id == id);
            if (e == null)
            {
                return NotFound(ApiResponse<Equipment>.Fail("Оборудование не найдено"));
            }
            return Ok(ApiResponse<Equipment>.Ok(e, "Оборудование получено"));
        }

        [HttpGet("available")]
        public IActionResult GetAvailable()
        {
            var eq = EquipmentStorage.Load().Where(x => x.IsRented == false);
            return Ok(eq);

        }

        [HttpGet("rented")]
        public IActionResult GetRented()
        {
            var eq = EquipmentStorage.Load().Where(x => x.IsRented == true);
            return Ok(eq);

        }

        [HttpGet("search")]
        public IActionResult SearchCategory([FromQuery] string category)
        {
            if (category == "")
                return BadRequest("Пустые параметры запроса");

            var eq = EquipmentStorage.Load().Where(x => x.Category == category);
            return Ok(eq);
        }

        [HttpGet("filter")]
        public IActionResult FilterPrice([FromQuery] int maxPrice)
        {
            if (maxPrice <= 0)
                return BadRequest("Некорректные параметры запроса");

            var eq = EquipmentStorage.Load().Where(x => x.PricePerDay <= maxPrice);
            return Ok(eq);
        }

        [HttpPost]
        public IActionResult AddEquipment([FromBody] Equipment e)
        {
            if (string.IsNullOrWhiteSpace(e.Title) ||
                string.IsNullOrWhiteSpace(e.SerialNumber) ||
                e.PricePerDay < 0)
                return BadRequest("Кривые параметры");

            var eq = EquipmentStorage.Load();
            e.Id = eq.Max(x => x.Id) + 1;
            eq.Add(e);
            EquipmentStorage.Save(eq);
            return Ok(e);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DelEquipment(int id)
        {
            var eq = EquipmentStorage.Load();
            var e = eq.FirstOrDefault(x => x.Id == id);
            if (e == null)
                return NotFound("Оборудование не найдено");

            eq.Remove(e);
            EquipmentStorage.Save(eq);
            return NoContent();
        }

        [HttpPut("{id:int}")]
        public IActionResult PutEquipment(int id, [FromBody] Equipment newE)
        {
            var eq_list = EquipmentStorage.Load();
            var e = eq_list.FirstOrDefault(x => x.Id == id);
            if (e == null)
                return NotFound("Оборудование не найдено");

            if (string.IsNullOrWhiteSpace(newE.Title) ||
                string.IsNullOrWhiteSpace(newE.SerialNumber) ||
                newE.PricePerDay < 0)
                return BadRequest("Кривые параметры");

            e.Title = newE.Title;
            e.SerialNumber = newE.SerialNumber;
            e.PricePerDay = newE.PricePerDay;
            e.RentalDays = newE.RentalDays;
            e.IsRented = newE.IsRented;
            e.Renter = newE.Renter;

            EquipmentStorage.Save(eq_list);
            return Ok(e);
        }
    }
}
