

int numero;
do
{
	Console.WriteLine("ingrese un numero");
	numero = int.Parse(Console.ReadLine());
}while(numero <=  0);
Console.WriteLine("numero valido" + numero);