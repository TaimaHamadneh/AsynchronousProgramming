

var wallet1 = new Wallet("Taima", 100,1);
var wallet2 = new Wallet("Reem", 50,2);
Console.WriteLine("\nBefore Transaction");
Console.WriteLine("\n-----------------");
Console.Write(wallet1); Console.Write(wallet2); Console.WriteLine();

Console.WriteLine("\nAfter Transaction");
Console.WriteLine("\n-----------------");
var transferManag1 = new TransferManager(wallet1, wallet2, 50);
var transferManag2 = new TransferManager(wallet2, wallet1, 30);

var t1 = new Thread(transferManag1.Transfer);
t1.Name = "T1";
var t2 = new Thread(transferManag2.Transfer);
t2.Name = "T2";

t1.Start();
t2.Start();

t1.Join();
t2.Join();
//Dead lock solved by using Monitor



Console.WriteLine(wallet1); Console.Write(wallet2); Console.WriteLine();

class Wallet
{
    private readonly object bitcoinsLock = new object();
    public Wallet(string name, int bitcoins, int id)
    {
        Id = id;
        Name = name;
        Bitcoins = bitcoins;
    }

    public string Name { get; private set; }
    public int Bitcoins { get; private set; }
    public int Id { get; private set; }

    public void Debit(int amount)
    {
        lock (bitcoinsLock)
        {
            if (Bitcoins >= amount)
            {
                Thread.Sleep(100);
                Bitcoins -= amount;
            }
        }
    }
    public void Credit(int amount)
    {
        Thread.Sleep(100);
        Bitcoins += amount;
    }

    public override string ToString()
    {
        return $"[{Name} -> {Bitcoins} Bitcoins]";
    }
}


class TransferManager
{
    private Wallet from;
    private Wallet to;
    private int amountToTransfer;

    public TransferManager(Wallet from, Wallet to, int amountToTransfer)
    {
        this.from = from;
        this.to = to;
        this.amountToTransfer = amountToTransfer;
    }
    public void Transfer()
    {
        var lock1 = from.Id < to.Id ? from : to;
        var lock2 = from.Id < to.Id ? to : from;
        Console.WriteLine($"{Thread.CurrentThread.Name} trying to lock ... {from}");
        lock (lock1)
        {
            Console.WriteLine($"{Thread.CurrentThread.Name} trying to lock ... {from}");
            Thread.Sleep(1000);
            Console.WriteLine($"{Thread.CurrentThread.Name} trying to lock ... {to}");

            lock (lock2)
            {
                from.Debit(amountToTransfer);
                to.Credit(amountToTransfer);
            }
         /* if(Monitor.TryEnter(to, 1000))
            {
                Console.WriteLine($"{Thread.CurrentThread.Name} lock acquired ... {to}");
                try
                {
                    from.Debit(amountToTransfer);
                    to.Credit(amountToTransfer);
                }
                catch
                {

                }
                finally
                {
                    Monitor.Exit(to);
                }
            }
            else
            {
                Console.WriteLine($"{Thread.CurrentThread.Name} unable to acquire lock ... {to}");

            }*/

        }
    }
}