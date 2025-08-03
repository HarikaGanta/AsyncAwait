// using System.Diagnostics;

// class LimitMultipleTask
// {
//     //Allowing Maximum 3 tasks to be executed at a time
//     static SemaphoreSlim semaphoreSlim = new SemaphoreSlim(3);
//     public void start()
//     {
//         var stopwatch = new Stopwatch();
//         Console.WriteLine($"Main Thread Started");
//         //Generating 15 Credit Cards
//         List<CreditCard> creditCards = CreditCard.GenerateCreditCards(15);
//         Console.WriteLine($"Credit Card Generated : {creditCards.Count}");
//         ProcessCreditCards(creditCards);
//         Console.WriteLine($"Main Thread Completed");
//         Console.ReadKey();
//     }
//     public static async void ProcessCreditCards(List<CreditCard> creditCards)
//     {
//         var stopwatch = new Stopwatch();
//         stopwatch.Start();
//         var tasks = new List<Task<string>>();
//         //Need to use async lambda expression
//         tasks = creditCards.Select(async card =>
//         {
//             await semaphoreSlim.WaitAsync();
//             try
//             {
//                 return await ProcessCard(card);
//             }
//             finally
//             {
//                 semaphoreSlim.Release();
//             }
//         }).ToList();
//         string[] Responses = await Task.WhenAll(tasks);
//         //var Responses = await Task.WhenAll(tasks);
//         foreach (var response in Responses)
//         {
//             Console.WriteLine(response);
//         }
//         stopwatch.Stop();
//         Console.WriteLine($"Processing of {creditCards.Count} Credit Cards Done in {stopwatch.ElapsedMilliseconds / 1000.0} Seconds");
//     }
//     public static async Task<string> ProcessCard(CreditCard creditCard)
//     {
//         await Task.Delay(1000);
//         string message = $"Credit Card Number: {creditCard.CardNumber} Name: {creditCard.Name} Processed";
//         //Console.WriteLine($"Credit Card Number: {creditCard.CardNumber} Processed");
//         return message;
//     }
// }
// public class CreditCard
// {
//     public string CardNumber { get; set; }
//     public string Name { get; set; }
//     public static List<CreditCard> GenerateCreditCards(int number)
//     {
//         List<CreditCard> creditCards = new List<CreditCard>();
//         for (int i = 0; i < number; i++)
//         {
//             CreditCard card = new CreditCard()
//             {
//                 CardNumber = "10000000" + i,
//                 Name = "CreditCard-" + i
//             };
//             creditCards.Add(card);
//         }
//         return creditCards;
//     }
// }