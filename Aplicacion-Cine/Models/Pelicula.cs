using System;
using System.Collections.Generic;
using System.Text;

namespace Aplicacion_Cine.Models
{
    public class Pelicula
    {
        public string Titulo { get; set; }
        public double Precio { get; set; }

        public Pelicula(string titulo, double precio)
        {
            Titulo = titulo;
            Precio = precio;
        }

        public override string ToString()
        {
            return Titulo;
        }
    }
}
