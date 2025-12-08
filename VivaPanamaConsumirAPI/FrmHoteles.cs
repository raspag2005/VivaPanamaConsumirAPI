using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VivaPanamaApi.Models;

namespace VivaPanamaConsumirAPI
{
    public partial class FrmHoteles : Form
    {
        private readonly HttpClient cliente = new HttpClient();
        public FrmHoteles()
        {
            InitializeComponent();
            cliente.BaseAddress = new Uri("https://localhost:7029/api/");
            cliente.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        private void rdbAgregar_CheckedChanged(object sender, EventArgs e)
        {
            lblResultado.Visible = false;
            if (rdbAgregar.Checked == true)
            {
                grpAgregar.Visible = true;
            } else
            {
                grpAgregar.Visible = false;
            }
        }

        private void numCalif_ValueChanged(object sender, EventArgs e)
        {
            if (numCalif.Value > 5) { numCalif.Value = 5; }
            else if (numCalif.Value < 0) { numCalif.Value = 0; }
        }

        private void numPrecio_ValueChanged(object sender, EventArgs e)
        {
            if (numPrecio.Value < 0) { numPrecio.Value = 0; }
        }

        private async void btnRegistrar_Click(object sender, EventArgs e)
        {
            lblResultado.Visible = false;
            var nuevoLugar = new Lugar
            {
                mombre = txtNombre.Text,
                descripcion = txtDesc.Text,
                provincia = txtProvincia.Text,
                tipo_lugar = "Hotel"
            };
            var nuevo = new Hotel
            {
                nombre_hotel = txtNombre.Text,
                descripcion_hotel = txtDesc.Text,
                precio_noche = numPrecio.Value,
                calificacion_promedio = numCalif.Value,
                servicios_hotel = txtServicios.Text,
                telefono_hotel = txtTelefono.Text,
                Lugar = nuevoLugar
            };
            string json = JsonConvert.SerializeObject(nuevo);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await cliente.PostAsync("Hoteles", content);

            if (response.IsSuccessStatusCode)
            {
                lblResultado.Text = "Hotel registrado con éxito";
                lblResultado.Visible = true;
                lblResultado.ForeColor = Color.Green;
                lblResultado.Left = (this.grpAgregar.Width - lblResultado.Size.Width) / 2;
            }
            else
            {
                lblResultado.Text = "Error al registrar el hotel";
                lblResultado.Visible = true;
                lblResultado.ForeColor = Color.Red;
                lblResultado.Left = (this.grpAgregar.Width - lblResultado.Size.Width) / 2;
            }

            foreach (Control ctrl in grpAgregar.Controls)
            {
                if (ctrl is TextBox)
                {
                    ctrl.Text = string.Empty;
                }
            }
        }

        private void rdbEliminar_CheckedChanged(object sender, EventArgs e)
        {
            lblResultado.Visible = false;
            if (rdbEliminar.Checked)
            {
                grpEliminar.Visible = true;
                actualizarDGV();
            }
            else
            {
                grpEliminar.Visible = false;
            }
        }

        private async void actualizarDGV()
        {

            var response = await cliente.GetAsync("Hoteles");

            if (!response.IsSuccessStatusCode)
            {
                MessageBox.Show("Error obteniendo los hoteles");
                return;
            }

            string json = await response.Content.ReadAsStringAsync();
            var usuarios = JsonConvert.DeserializeObject<List<Hotel>>(json);

            dgvHoteles.DataSource = usuarios;
        }

        private async void dgvHoteles_DoubleClick(object sender, EventArgs e)
        {
            if (dgvHoteles.SelectedRows.Count < 1)
            {
                MessageBox.Show("Seleccione un registro para eliminar!", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                string nombre = dgvHoteles.SelectedRows[0].Cells[2].Value.ToString();
                DialogResult result = MessageBox.Show($"Seguro que quiere eliminar el registro '{nombre}'?", "Seguro?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    var response = await cliente.DeleteAsync($"Hoteles/{dgvHoteles.SelectedRows[0].Cells[0].Value}");
                    if (!response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Error eliminando registro", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        actualizarDGV();
                        MessageBox.Show("Registro eliminado exitosamente!", "Éxito!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
    }
}
