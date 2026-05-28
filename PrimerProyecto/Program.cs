using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*
 *  En una empresa se recibe un porcentaje de bono anual dependiendo de
cuantos años tenga el empleado laborando. Si el empleado tiene más de un
año laborando en la empresa, recibirá un bono del 15% de su mensualidad,
si tiene entre 2 y 5 años, recibirá un bono del 20% y si tiene más de 5 años,
entonces su bono será del 25%. Realiza un programa que pida por consola
dos datos:
 La cantidad de años que tienes trabajando en la empresa
 Tu salario mensual
Deberás realizar este programa con condicionales if-else y deberás mostrar
al final la suma de tu mensualidad más el bono

*/

namespace PrimerProyecto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Bono por años de servicio";

            String nombre;
            double porcentaje, salario, bono15, bono20, bono25, salarioTotal;
            int anos;

            Console.WriteLine("Ingres su nombre: ");
            nombre = Console.ReadLine();

            Console.WriteLine("Ingrese la cantidad de años en la empresa: ");
            anos = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese su salario Mensual: ");
            salario = double.Parse(Console.ReadLine());


            if (anos == 1) porcentaje = 0.15;
            else if (anos >= 2 && anos <= 5) porcentaje = 0.20;
            else if (anos > 5) porcentaje = 0.25;
            else porcentaje = 0; 

            salarioTotal = ((salario * porcentaje) + salario);

            Console.WriteLine( "Estimado: " + nombre);
            Console.WriteLine( "El porcentaje de su bono es: " + porcentaje * 100 + "%" + " equivalante a: " + (salario * porcentaje));
            Console.WriteLine( "Su salario actual es de: " + salario);
            Console.WriteLine( " Su Salario total es de " + salarioTotal);            
            


        }
    }
}