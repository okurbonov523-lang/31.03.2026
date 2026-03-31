// try
// {
//     System.Console.Write("Enter first number: ");
//     int num1 = Convert.ToInt32(Console.ReadLine());
//     System.Console.Write("Enter second number: ");
//     int num2 = Convert.ToInt32(Console.ReadLine());
//     int result = num1 / num2;
//     System.Console.Write("Result: " + result);
// }
// catch(DivideByZeroException)
// {
//     System.Console.WriteLine("Error: Ba 0 taqsim namewavad");
// }
// catch(FormatException)
// {
//     System.Console.WriteLine("Error: Raqam vorid kuned");
// }
// catch(Exception ex)
// {
//     System.Console.WriteLine("An unexpected error occurred: " + ex.Message);
// }
// finally
// {
//     System.Console.WriteLine("Finished");
// }

// 2

// DateTime now = DateTime.Now;
// string form = now.ToString("dd-MM-yyyy hh:mm:ss");
// System.Console.WriteLine(form);

// 3
// System.Console.Write("Enter date: ");
// string date = Console.ReadLine();
// if (DateTime.TryParse(date, out DateTime asd))
// {
//     DateTime today = DateTime.Today;
//     int daypassed = (today - asd).Days;
//     System.Console.WriteLine(daypassed);
// }
// else
// {
//     System.Console.WriteLine("Mistake");
// }

// // HomeTask



// DateTime now = DateTime.Now;

// Console.WriteLine($"year = {now.Year}");
// Console.WriteLine($"month = {now.Month}");
// Console.WriteLine($"day = {now.Day}");
// Console.WriteLine($"hour = {now.Hour}");
// Console.WriteLine($"minute = {now.Minute}");
// Console.WriteLine($"second = {now.Second}");
// Console.WriteLine($"millisecond = {now.Millisecond}");

// 2

// int count = 0;

// while (true)
// {
//     string input = Console.ReadLine();

//     if (input == "end")
//     {
//         break;
//     }

//     count++;
// }

// Console.WriteLine(count);

// 3

// Counter c1 = new Counter();
// Console.WriteLine(c1.value);    
// c1.Increase(5);
// Console.WriteLine(c1.value);    
// c1.Decrease(2);
// Console.WriteLine(c1.value);   
// c1.Increase(-3);
// Console.WriteLine(c1.value);    

// Counter c2 = new Counter(10);
// Console.WriteLine(c2.value);   
// c2.Decrease();
// Console.WriteLine(c2.value);   
// public class Counter
// {
//     public int value { get; set; }

//     public Counter()
//     {
//         value = 0;
//     }

//     public Counter(int startValue)
//     {
//         value = startValue;
//     }

//     public void Increase()
//     {
//         value++;
//     }

//     public void Decrease()
//     {
//         value--;
//     }

//     public void Increase(int increaseBy)
//     {
//         if (increaseBy > 0)
//         {
//             value += increaseBy;
//         }
//     }

//     public void Decrease(int decreaseBy)
//     {
//         if (decreaseBy > 0)
//         {
//             value -= decreaseBy;
//         }
//     }
// }

// 4
// public class PaymentCard
// {
//     public double Balance { get; private set; }

//     public PaymentCard(double balance)
//     {
//         Balance = balance;
//     }

//     public void AddMoney(double amount)
//     {
//         if (amount > 0)
//         {
//             Balance += amount;
//         }
//     }

//     public bool TakeMoney(double amount)
//     {
//         if (Balance >= amount)
//         {
//             Balance -= amount;
//             return true;
//         }
//         return false;
//     }
// }

// // sec-2

// public class PaymentTerminal
// {
//     public double Money { get; private set; }  // cash in register
//     public int CoffeeCount { get; private set; }
//     public int LunchCount { get; private set; }

//     public PaymentTerminal()
//     {
//         Money = 0;
//         CoffeeCount = 0;
//         LunchCount = 0;
//     }

//     public void DrinkCoffee(double cash)
//     {
//         double coffeePrice = 2.50;
//         if (cash >= coffeePrice)
//         {
//             Money += coffeePrice;
//             CoffeeCount++;
//             Console.WriteLine($"Change: {cash - coffeePrice}");
//         }
//         else
//         {
//             Console.WriteLine("Not enough money");
//         }
//     }

//     public void EatLunch(double cash)
//     {
//         double lunchPrice = 5.50;
//         if (cash >= lunchPrice)
//         {
//             Money += lunchPrice;
//             LunchCount++;
//             Console.WriteLine($"Change: {cash - lunchPrice}");
//         }
//         else
//         {
//             Console.WriteLine("Not enough money");
//         }
//     }
// }

// // sec-3
// public class PaymentTerminal
// {
//     public double Money { get; private set; }
//     public int CoffeeCount { get; private set; }
//     public int LunchCount { get; private set; }

//     public PaymentTerminal()
//     {
//         Money = 0;
//         CoffeeCount = 0;
//         LunchCount = 0;
//     }

//     // Cash payments
//     public void DrinkCoffee(double cash)
//     {
//         double coffeePrice = 2.50;
//         if (cash >= coffeePrice)
//         {
//             Money += coffeePrice;
//             CoffeeCount++;
//             Console.WriteLine($"Change: {cash - coffeePrice}");
//         }
//         else
//         {
//             Console.WriteLine("Not enough money");
//         }
//     }

//     public void EatLunch(double cash)
//     {
//         double lunchPrice = 5.50;
//         if (cash >= lunchPrice)
//         {
//             Money += lunchPrice;
//             LunchCount++;
//             Console.WriteLine($"Change: {cash - lunchPrice}");
//         }
//         else
//         {
//             Console.WriteLine("Not enough money");
//         }
//     }

//     // Card payments
//     public bool DrinkCoffee(PaymentCard card)
//     {
//         double coffeePrice = 2.50;
//         if (card.TakeMoney(coffeePrice))
//         {
//             CoffeeCount++;
//             return true;
//         }
//         return false;
//     }

//     public bool EatLunch(PaymentCard card)
//     {
//         double lunchPrice = 5.50;
//         if (card.TakeMoney(lunchPrice))
//         {
//             LunchCount++;
//             return true;
//         }
//         return false;
//     }
// }
