using System;
using System.Globalization;

namespace AuctionApp
{
    public class Bidder
    {
        public string Name { get; set; }

        public Bidder(string name)
        {
            Name = name;
        }

        public void Subscribe(AuctionLot lot)
        {
            lot.PriceChanged += OnPriceChanged;
            Console.WriteLine($"Участник '{Name}' подписался на лот.");
        }

        public void OnPriceChanged(string lotName, decimal newPrice, Bidder highestBidder)
        {
            if (highestBidder != this)
            {
                Console.WriteLine($" [{Name}]: Новая ставка на '{lotName}' - {newPrice.ToString("F2", CultureInfo.InvariantCulture)} (от {highestBidder.Name}).");
            }
        }
    }

    public class AuctionLot
    {
        public string Title { get; set; }
        public decimal CurrentPrice { get; private set; }

        public event Action<string, decimal, Bidder>? PriceChanged;

        public AuctionLot(string title, decimal startPrice)
        {
            Title = title;
            CurrentPrice = startPrice;
        }

        public void PlaceBid(Bidder bidder, decimal newPrice)
        {
            Console.WriteLine($"{bidder.Name} делает ставку: {newPrice.ToString("F2", CultureInfo.InvariantCulture)}");

            if (newPrice > CurrentPrice)
            {
                CurrentPrice = newPrice;
                PriceChanged?.Invoke(Title, CurrentPrice, bidder);
            }
            else
            {
                Console.WriteLine($" Ставка не принята. Сумма должна быть выше {CurrentPrice.ToString("F2", CultureInfo.InvariantCulture)}.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            AuctionLot painting = new AuctionLot("Старинная картина", 5000.00m);

            Console.WriteLine($"--- Аукцион начинается! Лот: '{painting.Title}'. Начальная цена: {painting.CurrentPrice.ToString("F2", CultureInfo.InvariantCulture)} ---");

            Bidder elon = new Bidder("Илон");
            Bidder oleg = new Bidder("Олег");
            Bidder anna = new Bidder("Анна");

            elon.Subscribe(painting);
            oleg.Subscribe(painting);
            anna.Subscribe(painting);

            painting.PlaceBid(elon, 6500.00m);
            painting.PlaceBid(anna, 8000.00m);
            painting.PlaceBid(oleg, 7200.00m);

            Console.ReadLine();
        }
    }
}
