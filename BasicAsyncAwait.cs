
class AsyncAwaitDemo
{
    public void start()
    {
        Console.WriteLine("Main Method Started......");

        SomeMethod();

        Console.WriteLine("Main Method End");
        Console.ReadKey();
    }
    private static async Task Wait()
    {
        await Task.Delay(TimeSpan.FromSeconds(5));
        Console.WriteLine("\n10 Seconds wait Completed\n");
    }

    public async static void SomeMethod()
    {
        Console.WriteLine("Some Method Started......");

        Thread.Sleep(TimeSpan.FromSeconds(5));
        // Wait();
        // await Wait();
        Console.WriteLine("\n");
        Console.WriteLine("Some Method End");
    }
}
