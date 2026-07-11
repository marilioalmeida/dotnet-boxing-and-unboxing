# Boxing and unboxing — .NET sample

Runnable companion code for the post **"Boxing and unboxing: the invisible allocation"**.

- 🇬🇧 English — https://www.marilioalmeida.com/blog/boxing-and-unboxing/
- 🇧🇷 Português — https://www.marilioalmeida.com/pt/blog/boxing-e-unboxing/

## What it shows

1. Boxing an `int` into `object` and unboxing it back.
2. Each box is a distinct heap object (`ReferenceEquals` is false).
3. Boxing allocates — 24 bytes for one boxed `int`, measured with `GC.GetAllocatedBytesForCurrentThread`.
4. Unboxing requires the exact type (`(long)` on a boxed `int` throws `InvalidCastException`).
5. Implicit boxing through a non-generic `ArrayList`.

## Run

```bash
dotnet run -c Release
```

Requires the [.NET SDK](https://dotnet.microsoft.com/download) (9.0 or later).
