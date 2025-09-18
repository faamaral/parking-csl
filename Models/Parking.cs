using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace parking_csl.Models
{
    public class Parking
    {
        private decimal initialPrice { get; set; }
        private decimal pricePerHour { get; set; }
        private List<string> vehicles { get; set; }

        public Parking(decimal initialPrice, decimal pricePerHour)
        {
            this.initialPrice = initialPrice;
            this.pricePerHour = pricePerHour;
            vehicles = new List<string>();
        }

        public void AddVehicle()
        {
            Console.WriteLine("Digite a placa do veículo para estacionar:");
            string inputSign = Console.ReadLine().ToUpper();
            vehicles.Add(inputSign);
            Console.WriteLine($"O veículo {inputSign} acabou de estacionar.");
        }

        public void RemoveVehicle()
        {
            Console.WriteLine("Digite a placa do veículo a ser removido:");
            string inputSign = Console.ReadLine();
            if (vehicles.Any(x => x.ToUpper() == inputSign.ToUpper()))
            {
                Console.WriteLine("Digite a quantidade de horas que o veículo permaneceu estacionado:");
                int hours = int.TryParse(Console.ReadLine(), out hours) ? hours : 0;
                decimal totalPrice = initialPrice + (pricePerHour * hours);
                vehicles.Remove(inputSign);
                Console.WriteLine($"O veículo {inputSign} foi removido com sucesso e o valor total foi de R$ {totalPrice}");
            }
            else
            {
                Console.WriteLine($"O veículo {inputSign} não está estacionado aqui. Confira se digitou a placa corretamente.");
            }

            
        }

        public void ListVehicles()
        {
            if (vehicles.Any())
            {
                Console.WriteLine($"Há {vehicles.Count} veículo(s) estacionado(s):");
                foreach (string vehicle in vehicles)
                {
                    Console.WriteLine(vehicle.ToUpper());
                }
            
            }
            else
            {
                Console.WriteLine("Nenhum veículo estacionado.");
            }
        }
    }
}