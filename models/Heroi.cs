using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace entrevista2.models
{
    public class Heroi
    {
        private string nome;
        private string poder;
        public string Nome { get; set; }
        public string Poder { get; set; }
        public virtual string ataque()
        {
            return "te ataquei ";
        } 
    }
}