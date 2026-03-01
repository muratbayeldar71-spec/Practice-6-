using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TravelAndStockSystem
{
    
    //      STRATEGY
    

    public enum ServiceClass
    {
        Economy,
        Business
    }

    public class TravelRequest
    {
        public double Distance { get; set; }
        public int Passengers { get; set; }
        public ServiceClass Class { get; set; }
        public bool HasBaggage { get; set; }
        public bool IsChildDiscount { get; set; }
        public bool IsPensionerDiscount { get; set; }
    }

    public interface ICostCalculationStrategy
    {
        decimal CalculateCost(TravelRequest request);
    }

    //  Самолет 
    public class PlaneStrategy : ICostCalculationStrategy
    {
        public decimal CalculateCost(TravelRequest request)
        {
            decimal basePrice = (decimal)request.Distance * 0.5m;

            if (request.Class == ServiceClass.Business)
                basePrice *= 2;

            if (request.HasBaggage)
                basePrice += 5000;

            return ApplyDiscount(basePrice, request) * request.Passengers;
        }

        private decimal ApplyDiscount(decimal price, TravelRequest request)
        {
            if (request.IsChildDiscount)
                price *= 0.7m;
            if (request.IsPensionerDiscount)
                price *= 0.8m;

            return price;
        }
    }

    //Поезд
    public class TrainStrategy : ICostCalculationStrategy
    {
        public decimal CalculateCost(TravelRequest request)
        {
            decimal basePrice = (decimal)request.Distance * 0.3m;

            if (request.Class == ServiceClass.Business)
                basePrice *= 1.5m;

            if (request.HasBaggage)
                basePrice += 2000;

            return ApplyDiscount(basePrice, request) * request.Passengers;
        }

        private decimal ApplyDiscount(decimal price, TravelRequest request)
        {
            if (request.IsChildDiscount)
                price *= 0.75m;
            if (request.IsPensionerDiscount)
                price *= 0.85m;

            return price;
        }
    }

    //  Автобус
    public class BusStrategy : ICostCalculationStrategy
    {
        public decimal CalculateCost(TravelRequest request)
        {
            decimal basePrice = (decimal)request.Distance * 0.2m;

            if (request.HasBaggage)
                basePrice += 1000;

            return ApplyDiscount(basePrice, request) * request.Passengers;
        }

        private decimal ApplyDiscount(decimal price, TravelRequest request)
        {
            if (request.IsChildDiscount)
                price *= 0.8m;
            if (request.IsPensionerDiscount)
                price *= 0.9m;

            return price;
        }
    }

    public class TravelBookingContext
    {
        private ICostCalculationStrategy strategy;

        public void SetStrategy(ICostCalculationStrategy strategy)
        {
            this.strategy = strategy;
        }

        public decimal Calculate(TravelRequest request)
        {
            if (strategy == null)
                throw new Exception("Стратегия не выбрана!");

            return strategy.CalculateCost(request);
        }
    }

    
    //            OBSERVER (Биржа)
   

    public interface IObserver
    {
        void Update(string stockName, decimal price);
    }

    public interface ISubject
    {
        void Attach(string stockName, IObserver observer);
        void Detach(string stockName, IObserver observer);
        Task NotifyAsync(string stockName, decimal price);
    }

    public class StockExchange : ISubject
    {
        private Dictionary<string, decimal> stocks = new();
        private Dictionary<string, List<IObserver>> observers = new();

        public void AddStock(string name, decimal price)
        {
            stocks[name] = price;
            observers[name] = new List<IObserver>();
        }

        public void Attach(string stockName, IObserver observer)
        {
            observers[stockName].Add(observer);
            Console.WriteLine($"Подписчик добавлен на акцию {stockName}");
        }

        public void Detach(string stockName, IObserver observer)
        {
            observers[stockName].Remove(observer);
            Console.WriteLine($"Подписчик удален с акции {stockName}");
        }

        public async Task ChangePriceAsync(string stockName, decimal newPrice)
        {
            stocks[stockName] = newPrice;
            Console.WriteLine($"Цена акции {stockName} изменилась на {newPrice}");
            await NotifyAsync(stockName, newPrice);
        }

        public async Task NotifyAsync(string stockName, decimal price)
        {
            foreach (var observer in observers[stockName])
            {
                await Task.Run(() => observer.Update(stockName, price));
            }
        }
    }

    // Трейдер
    public class Trader : IObserver
    {
        private string name;

        public Trader(string name)
        {
            this.name = name;
        }

        public void Update(string stockName, decimal price)
        {
            Console.WriteLine($"Трейдер {name}: акция {stockName} новая цена {price}");
        }
    }

    // Торговый робот 
    public class TradingRobot : IObserver
    {
        private decimal buyThreshold;

        public TradingRobot(decimal threshold)
        {
            buyThreshold = threshold;
        }

        public void Update(string stockName, decimal price)
        {
            if (price < buyThreshold)
                Console.WriteLine($"РОБОТ: Покупка {stockName} по цене {price}");
            else
                Console.WriteLine($"РОБОТ: Ожидание по акции {stockName}");
        }
    }

    
    //            MAIN
    

    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Система бронирования ===");

            TravelBookingContext context = new TravelBookingContext();

            Console.WriteLine("Выберите транспорт: 1-Самолет 2-Поезд 3-Автобус");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": context.SetStrategy(new PlaneStrategy()); break;
                case "2": context.SetStrategy(new TrainStrategy()); break;
                case "3": context.SetStrategy(new BusStrategy()); break;
                default:
                    Console.WriteLine("Неверный выбор!");
                    return;
            }

            TravelRequest request = new TravelRequest();

            Console.Write("Введите расстояние: ");
            request.Distance = double.Parse(Console.ReadLine());

            Console.Write("Количество пассажиров: ");
            request.Passengers = int.Parse(Console.ReadLine());

            Console.Write("Класс (0-Economy, 1-Business): ");
            request.Class = (ServiceClass)int.Parse(Console.ReadLine());

            Console.Write("Есть багаж? (true/false): ");
            request.HasBaggage = bool.Parse(Console.ReadLine());

            Console.Write("Скидка для ребенка? (true/false): ");
            request.IsChildDiscount = bool.Parse(Console.ReadLine());

            Console.Write("Скидка для пенсионера? (true/false): ");
            request.IsPensionerDiscount = bool.Parse(Console.ReadLine());

            try
            {
                decimal total = context.Calculate(request);
                Console.WriteLine($"Итоговая стоимость: {total} тенге");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            
            Console.WriteLine("\n=== Биржевые торги ===");

            StockExchange exchange = new StockExchange();
            exchange.AddStock("AAPL", 150);
            exchange.AddStock("GOOG", 2800);

            Trader trader1 = new Trader("Алексей");
            TradingRobot robot = new TradingRobot(200);

            exchange.Attach("AAPL", trader1);
            exchange.Attach("AAPL", robot);
            exchange.Attach("GOOG", trader1);

            await exchange.ChangePriceAsync("AAPL", 180);
            await exchange.ChangePriceAsync("GOOG", 2900);

            exchange.Detach("AAPL", trader1);

            await exchange.ChangePriceAsync("AAPL", 120);

            Console.ReadLine();
        }
    }
}