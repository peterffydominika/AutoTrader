using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AutoTrader.Models;
using AutoTrader.Models.Dtos;

namespace AutoTrader.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<Car> GetAllRecord()
        {
            using (var context = new CarDbContext())
            {
                var cars = context.Cars.ToList();
                if (cars != null)
                {
                    return Ok(cars);
                }
                return BadRequest(new
                {
                    message = "Sikertelen lekérdezés."
                });
            }

        }
        [HttpPost]
        public ActionResult<Car> AddNewRecord(Car car)
        {
            using (var context = new CarDbContext())
            {
                var newCar = new Car
                {
                    Brand = car.Brand,
                    Type = car.Type,
                    Color = car.Color,
                    Year = car.Year
                };
                if (newCar != null)
                {
                    context.Cars.Add(newCar);
                    context.SaveChanges();
                    return StatusCode(201, newCar);
                }

                return BadRequest(new
                {
                    message = "Sikertelen lekérdezés."
                });
            }
        }
        [HttpGet("byId")]
        public ActionResult<Car> GetRecordById(int id)
        {
            using (var context = new CarDbContext())
            {
                var car = context.Cars.FirstOrDefault(car => car.Id == id);

                if (car != null)
                {
                    return Ok(new { message = "Sikeres lekérdezés!", result = car });
                }
                return NotFound(new { message = "Nincs ilyen id!" });
            }
        }
        [HttpDelete]
        public ActionResult DeleteRecord(int id)
        {
            using (var context = new CarDbContext())
            {
                var car = context.Cars.FirstOrDefault(car => car.Id == id);
                if (car != null)
                {
                    context.Cars.Remove(car);
                    context.SaveChanges();
                    return Ok(new { message = "Sikeres törlés!" });
                }
                return NotFound(new { message = "Nincs mit törölni!" });
            }
        }
        [HttpPut]
        public ActionResult Update(int id, UpdateCarDto updateCarDto){
            using (var context = new CarDbContext())
            {
                var existingCar = context.Cars.FirstOrDefault(car => car.Id == id);
                if (existingCar != null)
                {
                    existingCar.Brand = UpdateCarDto.Brand;
                    existingCar.Type = UpdateCarDto.Type;
                    existingCar.Color = UpdateCarDto.Color;
                    existingCar.Year = UpdateCarDto.Year;

                    context.Cars.Update(existingCar);
                    context.SaveChanges();

                    return Ok(new { message = "Sikeres frissítés!" , result = existingCar});
                }
                return NotFound(new { message = "Nincs mit frissíteni!" });
            }

        }
    }
}
