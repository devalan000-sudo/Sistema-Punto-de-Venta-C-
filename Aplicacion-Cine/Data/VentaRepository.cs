using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Aplicacion_Cine.Data
{
    public class VentaRepository
    {
        private string connectionString = "Server=localhost;Database=cine_db;Uid=root;Pwd=admin123";

        public void RegistrarVenta(string pelicula, int asiento, string sala, string cliente, double total)
        {

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"INSERT INTO ventas (pelicula_titulo, asiento_numero, fecha_venta, tipo_sala, tipo_cliente, total_pagado)
                                VALUES (@p, @a, @f, @s, @c, @t)";

                var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@p", pelicula);
                cmd.Parameters.AddWithValue("@a", asiento);
                cmd.Parameters.AddWithValue("@f", DateTime.Now);
                cmd.Parameters.AddWithValue("@s", sala);
                cmd.Parameters.AddWithValue("@c", cliente);
                cmd.Parameters.AddWithValue("@t", total);

                cmd.ExecuteNonQuery();
            }
        }

            public List<int> ObtenerAsientosOcupados(string tituloPelicula)
        {
            List<int> result = new List<int>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT asiento_numero FROM ventas WHERE pelicula_titulo = @p";
                var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@p", tituloPelicula);

                using (var reader = cmd.ExecuteReader()){
                    while (reader.Read())
                    {
                        result.Add(reader.GetInt32("asiento_numero"));
                    }
                }
            }

            return result;
        }


    }
}
