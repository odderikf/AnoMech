using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.Umad;

public class ForsakenNullPuddles
{
    private const float ForsakenGroundCast = 5.0f;
    private const float Radius = 8f;

    private readonly List<Puddle> puddles = [];

    private sealed class Puddle(Vector3 position, float placedAt)
    {
        public Vector3 Position { get; } = position;
        public float armedAt { get; } = placedAt + ForsakenGroundCast;
    }
    
    public void Clear()
    {
        puddles.Clear();

    }
            
    public void Drop(Vector3 pos, float armedAt) =>
        puddles.Add(new Puddle(pos, armedAt));

    public void KillWhoeverStandsIn(SimWorld world, float elapsed, string explanation)
    {
        foreach (var member in world.Party.ActiveMembers().ToList())
        {
            if (member.IsAlive()
                && puddles.Any(
                    p => 
                        elapsed >= p.armedAt 
                        && Vector3.Distance(p.Position, member.Position) <= Radius))
            {
                member.Die(UmadConstants.ActionId.P5Forsaken_Ground, explanation);
            }
        }
    }
}
