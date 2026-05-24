using System.Diagnostics;


int[] sizes = [100_000, 1_000_000, 10_000_000];

Console.WriteLine($"Processor count: {Environment.ProcessorCount}");
Console.WriteLine($".NET version: {Environment.Version}");
Console.WriteLine($"OS: {Environment.OSVersion}");

Console.WriteLine();

foreach (var size in sizes)
{
    Console.WriteLine("================================");
    Console.WriteLine($"Array size: {size:N0}");
    Console.WriteLine("================================");

    int[] array = GenerateArray(size);

    Measure("Sequential", () =>
    {
        long sum = SequentialSum(array);
    });

    Measure("Threads", () =>
    {
        long sum = ParallelThreadSum(array);
    });

    Measure("PLINQ", () =>
    {
        long sum = ParallelLinqSum(array);
    });

    Console.WriteLine();
}

Console.ReadLine();


static int[] GenerateArray(int size)
{
    Random random = new();

    int[] array = new int[size];

    for (int i = 0; i < size; i++)
    {
        array[i] = random.Next(1, 100);
    }

    return array;
}

static long SequentialSum(int[] array)
{
    long sum = 0;

    for (int i = 0; i < array.Length; i++)
    {
        sum += array[i];
    }

    return sum;
}

static long ParallelThreadSum(int[] array)
{
    int threadCount = Environment.ProcessorCount;

    long totalSum = 0;

    object locker = new();

    List<Thread> threads = [];

    int chunkSize = array.Length / threadCount;

    for (int t = 0; t < threadCount; t++)
    {
        int start = t * chunkSize;

        int end = (t == threadCount - 1)
            ? array.Length
            : start + chunkSize;

        Thread thread = new(() =>
        {
            long localSum = 0;

            for (int i = start; i < end; i++)
            {
                localSum += array[i];
            }

            lock (locker)
            {
                totalSum += localSum;
            }
        });

        threads.Add(thread);

        thread.Start();
    }

    foreach (var thread in threads)
    {
        thread.Join();
    }

    return totalSum;
}

static long ParallelLinqSum(int[] array)
{
    return array
        .AsParallel()
        .Sum(x => (long)x);
}

static void Measure(string title, Action action)
{
    Stopwatch stopwatch = Stopwatch.StartNew();

    action();

    stopwatch.Stop();

    Console.WriteLine($"{title,-15}: {stopwatch.ElapsedMilliseconds} ms");
}