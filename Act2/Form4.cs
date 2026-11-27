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
    public partial class OperacionesForm : Form
    {
        public OperacionesForm()
        {
            InitializeComponent();
        }

        private void btnSuma_Click(object sender, EventArgs e)
        {
            double[] nums = ObtenerNumeros();
            if (nums == null) return;
            txtResultado.Text = nums.Sum().ToString("N2");
        }

        private void btnResta_Click(object sender, EventArgs e)
        {
            double[] nums = ObtenerNumeros();
            if (nums == null) return;
            double resultado = nums[0];
            for (int i = 1; i < nums.Length; i++)
                resultado -= nums[i];
            txtResultado.Text = resultado.ToString("N2");
        }

        private void btnMultiplicacion_Click(object sender, EventArgs e)
        {
            double[] nums = ObtenerNumeros();
            if (nums == null) return;
            double resultado = 1;
            foreach (double n in nums)
                resultado *= n;
            txtResultado.Text = resultado.ToString("N2");
        }

        private void btnDivision_Click(object sender, EventArgs e)
        {
            double[] nums = ObtenerNumeros();
            if (nums == null) return;
            double resultado = nums[0];
            for (int i = 1; i < nums.Length; i++)
            {
                if (nums[i] == 0)
                {
                    MessageBox.Show("No se puede dividir entre cero");
                    return;
                }
                resultado /= nums[i];
            }
            txtResultado.Text = resultado.ToString("N2");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txt1.Clear();
            txt2.Clear();
            txt3.Clear();
            txt4.Clear();
            txt5.Clear();
            txt6.Clear();
            txtResultado.Clear();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private double[] ObtenerNumeros()
        {
            double[] nums = new double[6];
            TextBox[] cajas = { txt1, txt2, txt3, txt4, txt5, txt6 };

            for (int i = 0; i < 6; i++)
            {
                if (!double.TryParse(cajas[i].Text, out nums[i]))
                {
                    MessageBox.Show($"El número {i + 1} no es válido");
                    return null;
                }
            }
            return nums;
        }
    }
}