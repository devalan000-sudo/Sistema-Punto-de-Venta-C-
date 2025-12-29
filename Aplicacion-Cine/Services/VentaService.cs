using Aplicacion_Cine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aplicacion_Cine.Services
{
    public class VentaService
    {
        public double CalcularTotal(int cantidad, double precioPelicula, string tipoSala, string tipoCliente)
        {
            double precioConCargo = precioPelicula;

            switch (tipoSala)
            {
                case "3D":
                    precioConCargo += 10.00;
                    break;

                case "IMAX":
                    precioConCargo += 20.00;
                    break;
            }

            double subtotal = cantidad * precioConCargo;
            if (tipoCliente.Contains("30%"))
            {
                return subtotal * 0.70;
            } else if (tipoCliente.Contains("15%"))
            {
                return subtotal * 0.85;
            }
            return subtotal;
        }

        public string FormatearTicket(Pelicula pelicula, int cantidad, double total)
        {
            return $@"
            ======================================
                        TICKET DE CINE
            ======================================
            Pelicula: {pelicula.Titulo}
            Asientos: {cantidad}
            Total:    ${total:F2}
            Fecha:    {DateTime.Now:dd/MM/yyyy HH:mm}
            ======================================";
        }
        public void GuardarTicket(Pelicula pelicula, int cantidad, double total, string sala, string categoria)
        {
            string contenido =  $@"
            ======================================
                        TICKET DE CINE
            ======================================
            Fecha:    {DateTime.Now:dd/MM/yyyy HH:mm:ss}
            Pelicula: {pelicula.Titulo}
            Sala: {sala}
            Categoria{categoria}
            Asientos: {cantidad}
            Total:    ${total:F2}
            ======================================
                      DISFRUTE LA FUNCION";

            string fechaFormateada = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string nombreArchivo = $"Ticket_{fechaFormateada}.txt";
            File.WriteAllText(nombreArchivo, contenido);
        }
    }
}
