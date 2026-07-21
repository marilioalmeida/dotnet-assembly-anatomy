# dotnet-assembly-anatomy

Companion code for the post **Publishing and the anatomy of an assembly — .NET Runtime (Part 3)**.

- 🇺🇸 English: https://www.marilioalmeida.com/blog/dotnet-runtime-part-3-publishing-and-anatomy
- 🇧🇷 Português: https://www.marilioalmeida.com/pt/blog/dotnet-runtime-parte-3-publicacao-e-anatomia

Two projects:

- **`Sample`** — a deliberately trivial assembly: a `Program` (with `Main`) and a `Logger` (a `_level` field and a `Log` method). This is the `.dll` we inspect.
- **`Inspect`** — opens `Sample.dll` and prints its metadata tables (the `#~` streams: `TypeDef`, `MethodDef` with RVAs, plus `#Strings` and `#US`) using the in-box `System.Reflection.Metadata` — the same structures a GUI tool like [dnSpyEx](https://github.com/dnSpyEx/dnSpy) or [ILSpy](https://github.com/icsharpcode/ILSpy) shows you.

## Run

```bash
dotnet run --project Inspect
```

Output:

```text
entry-point token : 0x06000001  ->  MethodDef 'Main'  RVA 0x2050

#~  TypeDef
Type      Fields      Methods
----------------------------------------
<Module>  —           —
Program   —           Main, .ctor
Logger    _level      .ctor, Log

#~  MethodDef
Method    Token         RVA
----------------------------------
Main      0x06000001    0x2050
.ctor     0x06000002    0x2062
.ctor     0x06000003    0x206A
Log       0x06000004    0x2079

#Strings : "<Module>", "Program", "Logger", "Main", ".ctor", "Log", "_level"
#US      : "hello world"
```

Requires the .NET SDK (10.0 or later).
