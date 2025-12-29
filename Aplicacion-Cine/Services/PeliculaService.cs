using Aplicacion_Cine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aplicacion_Cine.Services
{
    public class PeliculaService
    {
        public List<Pelicula> ObtenerCartelera()
        {
            return new List<Pelicula>
            {
                new Pelicula("Spider-Man 2", 50.00),
                new Pelicula("Avatar ", 60.00),
                new Pelicula("Batman", 55.00),
                new Pelicula("Superman", 45.00),
            };
        }
    }
}
