using Microsoft.AspNetCore.Mvc;

namespace MODUL10_103022400014.Controllers
{
    public class GameController : Controller
    {
        [ApiController]
        [Route("api/Game")]
        public class Class : ControllerBase
        {
            private static readonly List<Game> daftarGame = new List<Game>
        {
            new Game(1 ,"Valorant", "Riot Game", 2020, "FPS", 8.5, ["PC"], ["Multiplayer"], true, 0),
            new Game(2, "GTA V", "Rockstar Games", 2013, "OpenWorld", 9.5, ["PC", "PS4", "PS5", "XBOX"], ["Singleplayer", "Multiplayer"], true, 300000),
            new Game(3, "The Witcher 3", "CD Projekt Red", 2015, "RPG", 9.7, ["PC", "PS4", "PS5", "XBOX", "Switch"], ["Singleplayer", "Multiplayer"], true, 250000)
        };

            [HttpGet]
            public IEnumerable<Game> GetGames()
            {
                return daftarGame;
            }

            [HttpPost]
            public ActionResult post([FromBody] Game value)
            {
                daftarGame.Add(value);
                return Ok(value);
            }

            [HttpPut]
            public ActionResult put(int id, Game GameUpdate)
            {
                var index = daftarGame.FindIndex(g => g.getId() == id);
                if (index == -1)
                {
                    return NotFound();
                }
                daftarGame[index] = GameUpdate;
                return Ok(GameUpdate);
            }

            [HttpDelete]
            public ActionResult Delete(int id)
            {
                var game = daftarGame.FirstOrDefault(f => f.getId() == id);
                if (game == null)
                {
                    return NotFound();
                }
                daftarGame.Remove(game);
                return Ok(game);
            }
        }
    }
}
