# PoDNS.NET

![NuGet Downloads](https://img.shields.io/nuget/dt/poDNS.NET)

A .NET library for [Pronouns over DNS](https://github.com/CutieZone/pronouns-over-dns), which lets your retrieve and parse pronouns using DNS text.


## Installation
`dotnet add package PoDNS.NET`


## Usage


```csharp

using PoDNS.NET;
using PoDNS.NET.models;

PronounResolver pronounRecordGetter = new();

var pronouns = await pronounRecordGetter.GetPronounsFromRecord("auxim.gay");
```