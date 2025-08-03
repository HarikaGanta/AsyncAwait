// See https://aka.ms/new-console-template for more information
using System.Globalization;

Console.WriteLine("Hello, World!");

// //Basic Async Await
// AsyncAwaitDemo asyncAwaitDemo = new AsyncAwaitDemo();
// asyncAwaitDemo.start();


// //Execute multiple tasks
// MultipleTaskDemo multipleTaskDemo = new MultipleTaskDemo();
// multipleTaskDemo.start();


// //Limit Concurretn tasks using semaphoreSlim
// LimitMultipleTask limitMultipleTask = new LimitMultipleTask();
// limitMultipleTask.start();

//Cancellation Token
Cancellation cancellation = new Cancellation();
cancellation.start();
