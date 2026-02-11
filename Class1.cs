using System;

namespace ConsoleApp1
{
	internal class carro
	{
		public string? modelo {  get; set; }

		public float Velo { get; set; }

		public void Acelerar()
		{
			Velo = Velo + 1;
			Console.WriteLine($"Velo é {Velo}");


		}

		public void Freiar()
		{
		Console.WriteLine($"Freiando a partir de {Velo}");

	}
}
