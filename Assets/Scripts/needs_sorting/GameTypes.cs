namespace DCS.Types;

using System.Collections.Generic;

public enum Technique : byte {
    Validate,
    Correct,
    Rush,
    Breathe,
}

public readonly record struct Option (
    string    Id,
    Technique Technique,
    string    SarahLine,
    int       AgitationDelta,
    int       TrustDelta,
    int       DignityDelta,
    int       StressDelta,
    bool      RequiresLowStress
);

public readonly record struct Beat (
    string                Id,
    string                RayOpeningLine,
    IReadOnlyList<Option> Options
);
