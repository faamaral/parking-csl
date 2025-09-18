using parking_csl.Models;

namespace parking_csl
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            decimal initialPrice = 0;
            decimal pricePerHour = 0;

            Console.WriteLine("Seja bem-vindo ao sistema de estacionamento!\n" + "Digite o preço inicial:");
            initialPrice = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine("Agora digite o preço por hora:");
            pricePerHour = Convert.ToDecimal(Console.ReadLine());

            Parking parking = new Parking(initialPrice, pricePerHour);

            string option = string.Empty;

            bool showMenu = true;

            while (showMenu)
            {
                Console.Clear();
                Console.WriteLine("Digite a sua opção:");
                Console.WriteLine("1 - Adicionar veículo");
                Console.WriteLine("2 - Remover veículo");
                Console.WriteLine("3 - Listar veículos");
                Console.WriteLine("4 - Encerrar sistema");

                switch (Console.ReadLine())
                {
                    case "1":
                        parking.AddVehicle();
                        break;
                    case "2":
                        parking.RemoveVehicle();
                        break;
                    case "3":
                        parking.ListVehicles();
                        break;
                    case "4":
                        showMenu = false;
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadLine();
            }
        }
    }
}