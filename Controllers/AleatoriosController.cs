using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace EjerciciosConAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AleatoriosController : Controller
    {
        // Numero Aletorio
        [HttpGet("Numero")]
        public IActionResult NumeroAleatorio()
        {
            Random random = new Random();
            int numero = random.Next(1, 1_000_000);
            return Ok(numero);
        }

        // Palabra Aleatoria
        [HttpGet("Palabra")]
        public async Task<IActionResult> PalabraAleatoriaEnEspanol()
        {
            HttpClient httpClient = new HttpClient();
            string respuesta = await httpClient.GetStringAsync("https://random-word-api.herokuapp.com/word?number=1&lang=es");

            string[] palabraArray = JsonSerializer.Deserialize<string[]>(respuesta);
            string palabra = palabraArray.Length > 0 ? palabraArray[0] : "sin palabra";

            return Ok(palabra);
        }

        // Color Aletorio
        [HttpGet("Color")]
        public IActionResult ColorAletorioEnFormatioHexadecimal()
        {
            Random random = new Random();

            int red = random.Next(1, 255);
            int green = random.Next(1, 255);    
            int blue = random.Next(1, 255);

            string colorHexadecimal = $"#{red:X2}{green:X2}{blue:X2}";

            return Ok(colorHexadecimal);
        }
    }
}
