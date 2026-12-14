namespace DCS.Dialogue;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

public readonly record struct ChoiceLogEntry (
    string    BeatId,
    string    OptionId,
    RayValues RayBefore,
    RayValues RayAfter,
    int       StressBefore,
    int       StressAfter,
    float     ElapsedSeconds
);

public sealed class ChoiceLog {
    readonly List<ChoiceLogEntry> _entries = new();
    readonly ReadOnlyCollection<ChoiceLogEntry> _readOnly;

    public ChoiceLog () {
        _readOnly = _entries.AsReadOnly();
    }

    public IReadOnlyList<ChoiceLogEntry> Entries => _readOnly;

    public int Count => _entries.Count;

    public event Action<ChoiceLogEntry> EntryAdded;

    public ChoiceLogEntry Add (in ChoiceLogEntry entry) {
        _entries.Add(entry);
        EntryAdded?.Invoke(entry);
        return entry;
    }

    public void Clear () => _entries.Clear();
}
