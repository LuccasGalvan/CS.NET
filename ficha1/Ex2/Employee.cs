using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex2
{
    internal class Employee
    {
        private String _name;
        private String _surname;
        private int _NIF;
        private double _vendas;
        private double _comissao;
        private double _vencBase;

        public Employee(String name, String surname, int NIF, double comissao) { 
            _name = name;
            _surname = surname;
            _NIF = NIF;
            _vendas = 0;
            _comissao = comissao;
            _vencBase = 0.0;
        }

        public Employee(String name, String surname, int NIF, double comissao, double vencBase) {
            _name = name;
            _surname = surname;
            _NIF = NIF;
            _vendas = 0;
            _comissao = comissao;
            _vencBase = vencBase;
        }

        //getters & setters
        public String Name
        {
            get => _name;
            set => _name = value;
        }

        public String Surname
        {
            get => _surname;
            set => _surname = value;
        }

        public int NIF
        {
            get => _NIF;
            set => _NIF = value;
        }

        public double Vendas
        {
            get => _vendas;
            set => _vendas = value;
        }

        public double Comissao
        {
            get => _comissao;
            set => _comissao = value;
        }

        public double VencBase
        {
            get => _vencBase;
            set => _vencBase = value;
        }

        //metodos
        public void addVendaValue(double value)
        {
            _vendas += value;
        }
        public double getSalarioTot() {
            if(_vencBase > 0.0)
            {
                return _vendas * _comissao + _vencBase; 
            } else
            {
                return _vendas * _comissao;
            }
        }
    }
}
