using System.Diagnostics;

Console.WriteLine($"Process Id: {Process.GetCurrentProcess().Id}");
Console.WriteLine($"Thread Id: {Thread.CurrentThread.ManagedThreadId}");
Console.WriteLine($"Processor Id: {Thread.GetCurrentProcessorId()}");