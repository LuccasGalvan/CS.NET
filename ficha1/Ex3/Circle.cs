using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex3
{
    internal class Circle : Shape
    {
        public double Raio { get; set; }

        public Circle(double R)
        {
            Raio = R;
        }

        public override double Area() => Math.PI * Raio * Raio;

        public override double Perimetro() => 2.0 * Math.PI * Raio;

        public override string ToString()
        {
            return $"Círculo: Raio = {Raio.ToString("F2")}{Environment.NewLine}" +
                   $"Área = {Area().ToString("F2")}  Perímetro = {Perimetro().ToString("F2")}";
        }
    }
}
