using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace entrevista2.models
{
    public class Arqueiro:Heroi
    {
        public override string ataque()
        {
            return "Atirei uma flecha"; 
       }
    }
}