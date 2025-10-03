class Program
{
    //1.Mutex
    //static Mutex mutex = new Mutex();

    //static void PrintMessage(string name)
    //{
    //    mutex.WaitOne();
    //    Console.WriteLine($"{name} daxil oldu");
    //    Thread.Sleep(1000); 
    //    Console.WriteLine($"{name} çıxır");
    //    mutex.ReleaseMutex(); 
    //}

    //static void Main()
    //{
    //    for (int i = 1; i <= 3; i++)
    //    {
    //        int local = i;
    //        new Thread(() => PrintMessage($"Thread {local}")).Start();
    //    }
    //}

    //2.Semaphore

    //static Semaphore semaphore = new Semaphore(2, 2);

    //static void PrintMessage(string name)
    //{
    //    Console.WriteLine($"{name} giriş ucun gozleyir...");
    //    semaphore.WaitOne();
    //    Console.WriteLine($"{name} daxil oldu");
    //    Thread.Sleep(2000); 
    //    Console.WriteLine($"{name} çıxır");
    //    semaphore.Release(); 
    //}

    //static void Main()
    //{
    //    for (int i = 1; i <= 5; i++)
    //    {
    //        int local = i;
    //        new Thread(() => PrintMessage($"Thread {local}")).Start();
    //    }
    //}

    //3.SemaphoreSlim

    static SemaphoreSlim semaphoreSlim = new SemaphoreSlim(3, 3);

    static async Task DoWork(string name)
    {
        Console.WriteLine($"{name} icaze gozleyir...");
        await semaphoreSlim.WaitAsync();
        Console.WriteLine($"{name} ise basladı");
        await Task.Delay(2000);
        Console.WriteLine($"{name} isini bitirdi");
        semaphoreSlim.Release();
    }

    static async Task Main()
    {
        Task[] tasks = new Task[6];
        for (int i = 0; i < 6; i++)
        {
            int local = i;
            tasks[i] = DoWork($"Task {local}");
        }
        await Task.WhenAll(tasks);
    }
}