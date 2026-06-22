using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Grafo gf = new Grafo(4);

            gf.GenerarMatriz();
            gf.MostrarMatriz();
            Console.ReadKey();
            gf.CrearGrafo();
            gf.Recorrer(gf.GetInicio()); 
        }
    }
}
