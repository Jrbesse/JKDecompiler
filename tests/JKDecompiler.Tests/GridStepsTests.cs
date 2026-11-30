using JKDecompiler.Core;
using Xunit;

namespace JKDecompiler.Tests;

public class GridStepsTests
{
    private static BspData DataWithWorldspawn(string extra)
    {
        var d = new BspData();
        d.RawEntities = $"{{\n\"classname\" \"worldspawn\"\n{extra}}}\n";
        d.Entities = BspEntityParser.Parse(d.RawEntities);
        return d;
    }

    [Fact]
    public void DefaultsTo64_64_128_WithoutGridsize()
    {
        var steps = JkaBsp.GridSteps(DataWithWorldspawn("\"ambient\" \"30\"\n"));
        Assert.Equal(new[] { 64f, 64f, 128f }, steps);
    }

    [Fact]
    public void ReadsWorldspawnGridsize()
    {
        // vjun1.bsp sets "gridsize" "80 80 144" — the engine honors it
        // (tr_bsp.cpp R_LoadEntities) and derives grid bounds from it; a
        // decompiler that hardcodes 64/64/128 reports an invalid grid and no
        // seeding is possible.
        var steps = JkaBsp.GridSteps(DataWithWorldspawn("\"gridsize\" \"80 80 144\"\n"));
        Assert.Equal(new[] { 80f, 80f, 144f }, steps);
    }

    [Fact]
    public void FallsBackToDefaultOnGarbageGridsize()
    {
        var steps = JkaBsp.GridSteps(DataWithWorldspawn("\"gridsize\" \"10 x 99\"\n"));
        Assert.Equal(new[] { 64f, 64f, 128f }, steps);
    }

    [Fact]
    public void FallsBackToDefaultWhenNoWorldspawn()
    {
        var d = new BspData();
        d.Entities = BspEntityParser.Parse("{\n\"classname\" \"info_player_start\"\n}\n");
        var steps = JkaBsp.GridSteps(d);
        Assert.Equal(new[] { 64f, 64f, 128f }, steps);
    }
}
