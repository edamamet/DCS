namespace DCS.Types;

using System;
using System.Collections.Generic;

public static class BeatRegistry {
    public static readonly Beat Greeting = new(
        "greet",
        "Sarah, love? What day is it? There's something on today, isn't there? I've got a feeling I'm meant to be somewhere.",
        [
            new(
                "greet.correct", Technique.Correct,
                "It's Saturday, Dad. You just asked me that. It's Ryan's lunch, remember?",
                15, -10, -10, 0, false
            ),
            new(
                "greet.rush", Technique.Rush,
                "Ryan's lunch is at twelve! Shoes, coat, glasses. We have to leave soon.",
                10, -5, -5, -5, false
            ),
            new(
                "greet.validate", Technique.Validate,
                "Something nice, Dad. You haven't missed it, and I'll be right with you.",
                -10, 5, 0, 5, false
            ),
        ]
    );
    public static readonly IReadOnlyList<Beat> All = [
        Greeting,
    ];

    static readonly Dictionary<string, Beat>   BeatsById   = new();
    static readonly Dictionary<string, Option> OptionsById = new();

    static BeatRegistry () {
        foreach (var beat in All) {
            if (!BeatsById.TryAdd(beat.Id, beat)) {
                throw new InvalidOperationException($"Duplicate beat ID '{beat.Id}'.");
            }

            foreach (var option in beat.Options) {
                if (!OptionsById.TryAdd(option.Id, option)) {
                    throw new InvalidOperationException(
                        $"Duplicate option ID '{option.Id}' (in beat '{beat.Id}')."
                    );
                }
            }
        }
    }

    public static bool TryGetBeat (string id, out Beat beat) =>
        BeatsById.TryGetValue(id, out beat);

    public static Beat GetBeat (string id) =>
        BeatsById.TryGetValue(id, out var beat)
            ? beat
            : throw new KeyNotFoundException($"No beat with ID '{id}'.");

    public static bool TryGetOption (string id, out Option option) =>
        OptionsById.TryGetValue(id, out option);

    public static Option GetOption (string id) =>
        OptionsById.TryGetValue(id, out var option)
            ? option
            : throw new KeyNotFoundException($"No option with ID '{id}'.");
}
