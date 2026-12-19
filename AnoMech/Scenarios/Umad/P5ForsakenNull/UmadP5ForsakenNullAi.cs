using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.Umad.P5ForsakenNull;

public sealed class UmadP5ForsakenNullAi : IScenarioAi<UmadP5ForsakenNullState>
{
    public string Name => "C4123";
    // public string? Group => "NAUR/LPDU";
    
    private UmadP5ForsakenNullState state = null!;
    private SimWorld world = null!;

    private const float FirstForsakenCastTime = 10.0f;
    private const float RestForsakenCastTime = 0.0f;

    private const float LeaveAfterStack = 0.5f;

    public void Run(UmadP5ForsakenNullState stateParam, SimWorld worldParam)
    {
        state = stateParam;
        world = worldParam;
        Plugin.Log.Error("Uhhh");
        var distanceFromBoss = 10.0f;
        
        var positions = new List<Vector2>
        {
            // C
            new (0, 1),

            // 4
            new (-1, 1),
            // Curve a little
            new (-1, 0),
            // 1
            new (-1, -1),
            new (0, -1),
            // 2
            new (1, -1),
            new (1, 0),
            // 3
            new (1, 1),
        };
        for (var i = 0; i < positions.Count; ++i)
        {
            positions[i] = distanceFromBoss * Vector2.Normalize(positions[i]);
        }

        var depTimes = new List<float>
        {
            // At C
            1.0f,
            // Start moving to 4
            UmadP5ForsakenNullScenario.FirstForsakenCast+FirstForsakenCastTime + LeaveAfterStack,
            // 1
            UmadP5ForsakenNullScenario.SecondForsakenCast+RestForsakenCastTime + LeaveAfterStack,
            UmadP5ForsakenNullScenario.SecondForsakenCast+RestForsakenCastTime + LeaveAfterStack+1,
            // 2
            UmadP5ForsakenNullScenario.ThirdForsakenCast+RestForsakenCastTime + LeaveAfterStack,
            UmadP5ForsakenNullScenario.ThirdForsakenCast+RestForsakenCastTime + LeaveAfterStack+1,
            // 3
            UmadP5ForsakenNullScenario.FourthForsakenCast+RestForsakenCastTime + LeaveAfterStack,
            UmadP5ForsakenNullScenario.FourthForsakenCast+RestForsakenCastTime + LeaveAfterStack+1,

        };
        
        var ai = new AiManager(world);

        for (var i = 0; i < positions.Count; i++)
        {
            var thisPosition = positions[i];
            var thisTime = depTimes[i];
            ai.Move(
                thisTime,
                () => AiMove.All(thisPosition),
                0.2f
                );
        }
        
    }
}
