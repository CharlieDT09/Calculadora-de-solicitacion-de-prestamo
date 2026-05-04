using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App2
{
    internal class SOLICITANTE
    {
        private double monto, salario, cuota;
        private string ID, name, plazo;

        public SOLICITANTE(string plazo, string ID, string name, double monto, double salario)
        {
            this.plazo = plazo;
            this.ID = ID;
            this.name = name;
            this.monto = monto;
            this.salario = salario;
        }

        public string getID()
        {
            return ID;
        }
        public string getName()
        {
            return name;
        }
        public string getPlazo()
        {
            return plazo;
        }
        public double getMonto()
        {
            return monto;
        }
        public double getSalario()
        {
            return salario;
        }
        public double getCuota()
        {
            return cuota;
        }

        public double getPorcentajeCuota()
        {
            if (salario <= 0)
            {
                return 0;
            }
            else
            {
                return (cuota / salario) * 100;
            }
        }

        public double calcularCuota()
        {
            double tasa, plazoD = 0;

            if (plazo.Equals("12 meses"))
            {
                tasa = 0.015;
                plazoD = 12;
            }

            else if (plazo.Equals("24 meses"))
            {
                tasa = 0.018;
                plazoD = 24;
            }

            else if (plazo.Equals("36 meses"))
            {
                tasa = 0.021;
                plazoD = 36;
            }
            else
            {
                tasa = 0;
            }
            if (tasa <= 0 || plazoD <= 0)
            {
                return 0;
            }

            this.cuota = monto * (tasa * Math.Pow((1 + tasa), plazoD)) / (Math.Pow((1 + tasa), plazoD) - 1);

            return this.cuota;

        }

        public string condicionPrestamo(double cuota)
        {
            double salarioMax;
            if (plazo.Equals("12 meses"))
            {
                salarioMax = salario * 0.3;
            }
            else if (plazo.Equals("24 meses"))
            {
                salarioMax = salario * 0.4;
            }
            else if (plazo.Equals("36 meses"))
            {
                salarioMax = salario * 0.5;
            }
            else
            {
                salarioMax = 0;
            }

            if (cuota <= salarioMax)
            {
                return "Aprobado.";
            }
            else if (cuota <= (salarioMax + salario * 0.1))
            {
                return "Aprobado parcialmente, con condiciones.";
            }
            else if (cuota > (salarioMax + salario * 0.1))
            {
                return "Rechazado.";
            }
            else
            {
                return "Rechazado.";
            }

        }
    }
}
