using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex3
{
    internal class Triangle : Shape
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }

        public Triangle(double A, double B, double C)
        {
            SideA = A; SideB = B; SideC = C;
        }

        public override double Perimetro() => SideA + SideB + SideC;

        public override double Area()
        {
            double s = Perimetro() / 2.0; // semiperímetro
            return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC));
        }

        public override string ToString()
        {
            return $"Triângulo: Lado A = {SideA.ToString("F2")}  Lado B = {SideB.ToString("F2")}  Lado C = {SideC.ToString("F2")}{Environment.NewLine}" +
                   $"Área = {Area().ToString("F2")}  Perímetro = {Perimetro().ToString("F2")}";
        }
    }
}
