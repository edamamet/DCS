namespace DCS.Dialogue;

using System;
using DCS.Types;

public readonly record struct RayValues (
    int Agitation,
    int Trust,
    int Dignity
);

public enum RayBehaviour : byte {
    Calm,       // Agitation below 30
    Uneasy,     // 30 to 59
    Distressed, // 60 to 80
    Crisis     // above 80
}

public sealed class RayState {
    public const int Min = 0;
    public const int Max = 100;

    public int Agitation { get; private set; }
    public int Trust     { get; private set; }
    public int Dignity   { get; private set; }

    public RayState (
        int agitation = 20,
        int trust     = 50,
        int dignity   = 50
    ) {
        Agitation = Clamp(agitation);
        Trust     = Clamp(trust);
        Dignity   = Clamp(dignity);
    }

    public RayBehaviour Behaviour => Agitation switch {
        < 30  => RayBehaviour.Calm,
        < 60  => RayBehaviour.Uneasy,
        <= 80 => RayBehaviour.Distressed,
        _     => RayBehaviour.Crisis,
    };

    public RayValues Values => new(Agitation, Trust, Dignity);

    /// <summary>
    /// Adds the option's changes to Ray's values (clamped) and returns
    /// the values from before and after.
    /// </summary>
    public (RayValues Before, RayValues After) Apply (in Option option) {
        var before = Values;

        Agitation = Clamp(Agitation + option.AgitationDelta);
        Trust     = Clamp(Trust     + option.TrustDelta);
        Dignity   = Clamp(Dignity   + option.DignityDelta);

        return (before, Values);
    }

    static int Clamp (int value) => Math.Clamp(value, Min, Max);
}
