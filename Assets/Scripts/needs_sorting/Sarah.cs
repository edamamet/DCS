namespace DCS.Dialogue;

using System;
using DCS.Types;

public sealed class SarahState {
    public const int Min = 0;
    public const int Max = 100;

    public const int LockAbove   = 60;
    public const int UnlockBelow = 55;

    public int Stress { get; private set; }

    /// True while options that need low stress are locked
    public bool IsLowStressLocked { get; private set; }

    public SarahState (int stress = 30) {
        Stress            = Clamp(stress);
        IsLowStressLocked = Stress > LockAbove;
    }

    public bool CanChoose (in Option option) =>
        !option.RequiresLowStress || !IsLowStressLocked;

    public (int Before, int After) Apply (in Option option) {
        int before = Stress;
        AddStress(option.StressDelta);
        return (before, Stress);
    }

    public void AddStress (int delta) {
        Stress = Clamp(Stress + delta);

        if (Stress > LockAbove) {
            IsLowStressLocked = true;
        } else if (Stress < UnlockBelow) {
            IsLowStressLocked = false;
        }
        // From UnlockBelow to LockAbove inclusive, keep the current state.
    }

    static int Clamp (int value) => Math.Clamp(value, Min, Max);
}
