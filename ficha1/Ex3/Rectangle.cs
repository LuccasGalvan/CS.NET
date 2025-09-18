using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Ex3
{
    internal class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width; Height = height;
        }

        public override double Area() => Width * Height;

        public override double Perimetro() => 2 * (Width + Height);

        public override string ToString()
        {
            return $"Retângulo: Comprimento = {Height.ToString("F2")}  Largura = {Width.ToString("F2")}{Environment.NewLine}" +
                   $"Área = {Area().ToString("F2")}  Perímetro = {Perimetro().ToString("F2")}";
        }
    }
}
