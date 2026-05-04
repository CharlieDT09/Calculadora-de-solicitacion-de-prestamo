using System;
using System.Windows.Forms;
using App2;

namespace App2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btSolicitar_Click(object sender, EventArgs e)
        {
            double salarioNeto = Convert.ToDouble(tbSalario.Text);
            double montoSolicitado = Convert.ToDouble(tbMonto.Text);
            string plazo = cbPlazo.SelectedItem.ToString();
            string ID = tbID.Text;
            string nombre = tbName.Text;

            // ✅ Orden corregido: (plazo, ID, nombre, monto, salario)
            SOLICITANTE solicitante = new SOLICITANTE(plazo, ID, nombre, montoSolicitado, salarioNeto);

            double cuota = solicitante.calcularCuota();
            double porcentajeCuota = solicitante.getPorcentajeCuota();

            lbNameID.Text = solicitante.getName() + ", " + solicitante.getID();
            lbMontoSolicitado.Text = "Monto solicitado: $" + solicitante.getMonto().ToString("F2");
            lbSalarioNeto.Text = "Salario neto mensual: $" + solicitante.getSalario().ToString("F2");

            string condicionPrestamo = solicitante.condicionPrestamo(cuota);

            if (condicionPrestamo.Equals("Rechazado."))
            {
                lbSolicitud.Text = "Su solicitud ha sido rechazada.";
                lbCuota.Text = "";
            }
            else if (condicionPrestamo.Equals("Aprobado."))
            {
                lbSolicitud.Text = "Su solicitud ha sido aprobada.";
                lbCuota.Text = "Su cuota mensual a " +
                    solicitante.getPlazo() + " es de $" +
                    cuota.ToString("F2") +
                    ", lo que representa un " +
                    porcentajeCuota.ToString("F2") +
                    "% de su salario neto.";
            }
            else if (condicionPrestamo.Equals("Aprobado parcialmente, con condiciones."))
            {
                lbSolicitud.Text = "Su solicitud ha sido aprobada con condiciones.";
                // ✅ Espacio corregido después de "a"
                lbCuota.Text = "Su cuota mensual a " +
                    solicitante.getPlazo() + " es de $" +
                    cuota.ToString("F2") +
                    ", lo que representa un " +
                    porcentajeCuota.ToString("F2") +
                    "% de su salario neto.";
            }
        }

        private void ValidarCampos()
        {
            if (tbID.Text != "" &&
                tbName.Text != "" &&
                tbSalario.Text != "" &&
                tbMonto.Text != "" &&
                cbPlazo.SelectedIndex != -1)
            {
                btSolicitar.Enabled = true;
            }
            else
            {
                btSolicitar.Enabled = false;
            }
        }

        private void btLimpiarDatos_Click_1(object sender, EventArgs e)
        {
            tbID.Text = "";
            tbName.Text = "";
            tbMonto.Text = "";
            tbSalario.Text = "";
            cbPlazo.SelectedIndex = -1;

            lbNameID.Text = "";
            lbCuota.Text = "";
            lbSolicitud.Text = "";
            lbMontoSolicitado.Text = "";
            lbSalarioNeto.Text = "";
        }

        private void tbMonto_TextChanged_1(object sender, EventArgs e) { ValidarCampos(); }
        private void tbID_TextChanged_1(object sender, EventArgs e) { ValidarCampos(); }
        private void tbName_TextChanged_1(object sender, EventArgs e) { ValidarCampos(); }
        private void tbSalario_TextChanged_1(object sender, EventArgs e) { ValidarCampos(); }
        private void cbPlazo_SelectedIndexChanged_1(object sender, EventArgs e) { ValidarCampos(); }
    }
}