using Aplicacion_Cine.Data;
using Aplicacion_Cine.Models;
using Aplicacion_Cine.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Aplicacion_Cine.Views
{
    public partial class Formulario1 : Form
    {
        private readonly PeliculaService peliculaService = new PeliculaService();
        private readonly VentaService ventaService = new VentaService();
        private readonly VentaRepository ventaRepository = new VentaRepository();


        public Formulario1()
        {
            InitializeComponent();
            CargarPeliculas();
            GenerarMapaAsientos(5, 6);
        }

        private void Formulario1_Load(object sender, EventArgs e)
        {

        }

        private void CargarPeliculas()
        {
            cmbPeliculas.DisplayMember = "Titulo";
            cmbPeliculas.DataSource = peliculaService.ObtenerCartelera();
        }

        private void GenerarMapaAsientos(int filas, int columnas)
        {
            pnlAsientos.Controls.Clear();
            for (int i = 0; i < filas * columnas; i++)
            {
                Button btnAsiento = new Button();

                btnAsiento.Width = 80;
                btnAsiento.Height = 80;
                btnAsiento.Text = (i + 1).ToString();
                btnAsiento.BackColor = Color.LightGreen; //Color disponible
                btnAsiento.Cursor = Cursors.Hand;

                btnAsiento.Tag = i + 1;

                btnAsiento.Click += (sender, e) =>
                {
                    Button botonPresionado = sender as Button;
                    if (botonPresionado.BackColor == Color.LightGreen)
                    {
                        botonPresionado.BackColor = Color.Yellow;
                    }
                    else if (botonPresionado.BackColor == Color.Yellow)
                    {
                        botonPresionado.BackColor = Color.LightGreen;
                    }

                    ActualizarTotal();
                };
                pnlAsientos.Controls.Add(btnAsiento);
            }
        }

        private void ActualizarTotal()
        {
            if (cmbPeliculas.SelectedItem is Pelicula seleccionada)
            {
                int cantidad = 0;
                foreach (Control c in pnlAsientos.Controls)
                {
                    if (c is Button btn && btn.BackColor == Color.Yellow) cantidad++;
                }

                string sala = cmbTipoSala.Text;
                string cliente = cmbTipoCliente.Text;

                double total = ventaService.CalcularTotal(cantidad, seleccionada.Precio, sala, cliente);
                lblTotal.Text = $"Total a pagar: ${total:F2}";
            }
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (cmbPeliculas.SelectedItem is Pelicula seleccionada)
            {
                int contadorAsientos = 0;
                string sala = cmbTipoSala.Text;
                string cliente = cmbTipoCliente.Text;

                foreach (Control c in pnlAsientos.Controls)
                {
                    if (c is Button btn && btn.BackColor == Color.Yellow)
                    {
                        double totalVenta = ventaService.CalcularTotal(1, seleccionada.Precio, sala, cliente);
                        ventaRepository.RegistrarVenta(seleccionada.Titulo, (int)btn.Tag, sala, cliente, totalVenta);
                        btn.BackColor = Color.Red;
                        btn.Enabled = false;
                        contadorAsientos++;
                    }
                }
                if (contadorAsientos > 0)
                {
                    double total = ventaService.CalcularTotal(contadorAsientos, seleccionada.Precio, sala, cliente);
                    ventaService.GuardarTicket(seleccionada, contadorAsientos, total, sala, cliente);
                    MessageBox.Show($"!Compra Exitosa! Se han reservado {contadorAsientos} asientos",
                        "Aplicacion-Cine", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ActualizarTotal();
                }
                else
                {
                    MessageBox.Show("Por favor seleccione al menos un asiento", "Atencion", MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }


        }

        private void cmbPeliculas_SelectedIndexChanged(object sender, EventArgs e)
        {
            GenerarMapaAsientos(5, 6);
            ActualizarTotal();
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
