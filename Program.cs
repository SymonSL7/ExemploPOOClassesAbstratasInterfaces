
using ExemploPOOClassesAbstratasInterfaces.Interfaces;
using ExemploPOOClassesAbstratasInterfaces.Models;

Corrente c1 = new Corrente();

c1.ExibirSaldo();

c1.Creditar(5000);

c1.ExibirSaldo();

Computador comp = new Computador();

Console.WriteLine(comp.GetType());
Console.WriteLine(comp.GetHashCode());
Console.WriteLine(comp.Equals(c1));

Calculadora calc = new Calculadora();

Console.WriteLine(calc.Somar(5,5));
Console.WriteLine(calc.Subtrair(5,3));
Console.WriteLine(calc.Multiplicar(5,5));
// Console.WriteLine(calc.Dividir(5,2));

ICalculadora calc2 = new Calculadora();

Console.WriteLine(calc2.Somar(10,5));
Console.WriteLine(calc2.Subtrair(10,3));
Console.WriteLine(calc2.Multiplicar(10,5));
Console.WriteLine(calc2.Dividir(10,2));