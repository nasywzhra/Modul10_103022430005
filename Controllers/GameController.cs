using Microsoft.AspNetCore.Mvc;
using Modul10_103022430005.Models;

namespace Modul10_103022430005.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameController : ControllerBase
    {
        private static List<Game> Game = new List<Game>
        {
            new Game { Name = "Valorant", Developer = "Riot Games", Tahun = 2020, Genre = "FPS", Rating = 8.5, Platform = ["PC"], Mode = ["Multiplayer"], IsOnline = true, Harga = 0},
            new Game { Name = "Bracing", Developer = "Action", Tahun = 2021, Genre = "TPS", Rating = 9.0, Platform = ["Console"], Mode = ["Singleplayer"], IsOnline = false, Harga = 60},
            new Game { Name = "Chilly", Developer = "Puzzle", Tahun = 2019, Genre = "Puzzle", Rating = 7.5, Platform = ["Mobile"], Mode = ["Multiplayer"], IsOnline = true, Harga = 10},
           
        };

        [HttpGet]
        public ActionResult<List<Game>> GetAll()
        {
            return Game;
        }

        [HttpGet("{index}")]
        public ActionResult<Game> GetByIndex(int index)
        {
            if (index < 0 || index >= Game.Count)
            {
                return NotFound("Game tidak ditemukan");
            }
            return Game[index];
        }

        [HttpPost]
        public ActionResult Post([FromBody] Game game)
        { 
            Game.Add(game);
            return CreatedAtAction(nameof(GetByIndex), new { index = Game.Count - 1 }, game);
        }

        [HttpPut("{index}")]
        public ActionResult Put(int index, [FromBody] Game game)
        {
            if (index < 0 || index >= Game.Count)
            {
                return NotFound("Game tidak ditemukan");
            }
            Game[index] = game;
            return Ok(Game[index]);

        }

        [HttpDelete("{index}")]
        public ActionResult Delete(int index)
        {
            if (index < 0 || index >= Game.Count)
            {
                return NotFound("Game tidak ditemukan");
            }
            Game.RemoveAt(index);
            return Ok();
        }
    }
}
