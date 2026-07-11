using System.Collections;

// Companion code for the post "Boxing and unboxing: the invisible allocation".
//   EN: https://www.marilioalmeida.com/blog/boxing-and-unboxing/
//   PT: https://www.marilioalmeida.com/pt/blog/boxing-e-unboxing/
//
// Run with: dotnet run -c Release

static class Program
{
    static void Main()
    {
        Section("1. Boxing: a value type becomes an object on the heap");
        int i = 42;
        object boxed = i;                 // boxing: copies i into a new heap object
        int unboxed = (int)boxed;         // unboxing: copies it back out
        Console.WriteLine($"boxed.GetType().Name: {boxed.GetType().Name}");
        Console.WriteLine($"unboxed:              {unboxed}");

        Section("2. Each box is a distinct heap object");
        object b1 = i;
        object b2 = i;
        Console.WriteLine($"ReferenceEquals(b1, b2): {ReferenceEquals(b1, b2)}");

        Section("3. Boxing allocates");
        long before = GC.GetAllocatedBytesForCurrentThread();
        object box = i;
        long after = GC.GetAllocatedBytesForCurrentThread();
        GC.KeepAlive(box);
        Console.WriteLine($"bytes allocated by one boxing: {after - before}");

        Section("4. Unboxing must match the exact type");
        object o = 42;                    // a boxed int
        try
        {
            long bad = (long)o;           // wrong type - int is not long
            Console.WriteLine(bad);
        }
        catch (InvalidCastException)
        {
            Console.WriteLine("(long)o threw InvalidCastException");
        }
        long good = (int)o;               // unbox as int, then widen
        Console.WriteLine($"(int)o then widened:  {good}");

        Section("5. Boxing sneaks in implicitly (non-generic collection)");
        var list = new ArrayList();
        list.Add(7);                      // int is boxed to be stored as object
        int fromList = (int)list[0]!;     // and unboxed on the way out
        Console.WriteLine($"ArrayList round-trip: {fromList}");
    }

    static void Section(string t) => Console.WriteLine($"\n=== {t} ===");
}
