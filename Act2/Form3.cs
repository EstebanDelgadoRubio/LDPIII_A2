using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Act2
{
    public partial class InfoPersonalForm : Form
    {
        public InfoPersonalForm()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbEstadoCivil.Items.Add("Soltero");
            cmbEstadoCivil.Items.Add("Casado");
            cmbEstadoCivil.Items.Add("Divorciado");
            cmbEstadoCivil.Items.Add("Viudo");
            cmbEstadoCivil.SelectedIndex = 0;
        }

        private void cmbEnfermedad_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Enfermedades
            cmbEnfermedad.Items.AddRange(new string[] { "Diabetes", "Hipertensión", "Asma", "Ninguna" });
            cmbEnfermedad.SelectedIndex = 3;
        }

        private void cmbAlergia_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Alergias
            cmbAlergia.Items.AddRange(new string[] { "Polen", "Medicamentos", "Alimentos", "Ninguna" });
            cmbAlergia.SelectedIndex = 3;
        }

        private void cmbOperacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Operaciones
            cmbOperacion.Items.AddRange(new string[] { "Apendicectomía", "Cesárea", "Fracturas", "Ninguna" });
            cmbOperacion.SelectedIndex = 3;
        }

        private void cmbEjercicio_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Ejercicio
            cmbEjercicio.Items.AddRange(new string[] { "Diario", "3 veces por semana", "Ocasional", "Nunca" });
            cmbEjercicio.SelectedIndex = 0;
        }
    }
}
