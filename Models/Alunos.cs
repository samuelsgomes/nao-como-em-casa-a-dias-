using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercicios_Mvc.Models
{
    public class Alunos
    {

        public int Id { get; set; }

        public string Nome { get; set; } = "";

        public string CPF { get; set; }= "";

        public DateTime DataNascimento { get; set; }

        public string Curso { get; set; }= "";

        public double Nota { get; set; }
    }
}
