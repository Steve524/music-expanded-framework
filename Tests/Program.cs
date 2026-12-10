using System;
using System.Collections.Generic;
using System.Linq;
using FsCheck;
using FsCheck.Fluent;
using MusicExpanded;
using Verse;

// These tests use real 1.7 game types, without starting the graphics/audio engine.
// Run serially: the game and framework both store Defs and settings in static state.
class Program
{
    static int failures;

    static void Main(string[] args)
    {
        Run("initialization is idempotent", Prop.ForAll<byte>(count =>
        {
            Reset();
            var theme = Theme("Example", count % 20 + 1);
            Core.settings.enabledThemes[theme.defName] = true;
            TrackManager.Init();
            TrackManager.Init();
            Core.settings.selectedSoundTheme = "Missing_Theme";
            return TrackManager.tracks.SequenceEqual(theme.tracks)
                && Core.settings.SoundTheme == ThemeDef.VanillaTheme;
        }));
        Run("enabling a theme is idempotent", Prop.ForAll<byte>(count =>
        {
            Reset();
            var theme = Theme("Example", count % 20 + 1);
            Core.settings.Enable(theme);
            Core.settings.Enable(theme);
            return TrackManager.tracks.SequenceEqual(theme.tracks);
        }));
        Run("zero-weight cues do not start a song", Prop.ForAll<byte>(count =>
            !Utilities.PlayTrack(Enumerable.Range(0, count % 20 + 1)
                .Select(i => new TrackDef { commonality = 0 }))));
        Run("sound replacement is first-match and reversible", Prop.ForAll<byte>(count =>
        {
            DefDatabase<SoundDef>.Clear();
            var targets = Enumerable.Range(0, count % 20 + 1)
                .Select(i => new TestSound { defName = "Sound" + i }).ToArray();
            foreach (var target in targets) DefDatabase<SoundDef>.Add(target);
            var originals = targets.Select(t => t.subSounds).ToArray();
            var first = new TestSound { modExtensions = new List<DefModExtension> {
                new MusicExpanded.ModExtension.ReplacesSounds { sounds = targets.Cast<SoundDef>().ToList() } } };
            var second = new TestSound { modExtensions = first.modExtensions };
            var theme = new ThemeDef { sounds = new List<SoundDef> { first, second } };
            SoundManager.ActivateSounds(theme);
            SoundManager.ActivateSounds(theme);
            var replaced = targets.All(t => ReferenceEquals(t.subSounds, first.subSounds));
            SoundManager.ActivateSounds(new ThemeDef());
            return replaced && targets.Select(t => t.subSounds).SequenceEqual(originals);
        }));
        Run("song conversion preserves playback restrictions", Prop.ForAll<bool, byte>((tense, volume) =>
        {
            var title = new RimWorld.RoyalTitleDef();
            var song = new SongDef { defName = "Example_Track", tense = tense, volume = volume,
                minRoyalTitle = title, commonality = volume + 1, playOnMap = false };
            var track = TrackDef.FromSong(song);
            return track.vanillaLogic && track.tense == tense && track.volume == volume
                && track.commonality == song.commonality && !track.playOnMap && track.minRoyalTitle == title;
        }));
        Environment.ExitCode = failures == 0 ? 0 : 1;
    }

    static void Run(string name, Property property)
    {
        try
        {
            property.Check(Config.QuickThrowOnFailure.WithMaxTest(500));
            Console.WriteLine("PASS " + name);
        }
        catch (Exception e)
        {
            failures++;
            Console.WriteLine("FAIL " + name + ": " + e.Message);
        }
    }

    static void Reset()
    {
        TrackManager.tracks.Clear();
        DefDatabase<ThemeDef>.Clear();
        Core.settings = new Settings();
        Theme("ME_Vanilla", 0);
    }

    static ThemeDef Theme(string name, int count)
    {
        var theme = new ThemeDef { defName = name, tracks = Enumerable.Range(0, count)
            .Select(i => new TrackDef { defName = name + i }).ToList() };
        DefDatabase<ThemeDef>.Add(theme);
        return theme;
    }

    // Only the engine-facing reference resolution is suppressed. Def lookup,
    // replacement order and restoration all run the production implementation.
    class TestSound : SoundDef
    {
        public override void ResolveReferences() { }
    }
}
