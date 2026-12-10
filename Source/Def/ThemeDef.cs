using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace MusicExpanded
{
    public class ThemeDef : Def
    {
        public List<TrackDef> tracks = new List<TrackDef>();
        public List<SoundDef> sounds = new List<SoundDef>();
        public string iconPath;

        // Get the method info for the GiveShortHash method in the ShortHashGiver class
        private static MethodInfo giveShortHash = AccessTools.Method(typeof(Verse.ShortHashGiver), "GiveShortHash");

        // Define a static property called VanillaTheme which returns the ThemeDef with the name "ME_Vanilla"
        public static ThemeDef VanillaTheme => DefDatabase<ThemeDef>.GetNamedSilentFail("ME_Vanilla");

        // Define a static method called GenerateVanillaTheme which creates a new ThemeDef for the vanilla game
        public static void GenerateVanillaTheme()
        {
            // Check if a vanilla theme already exists
            ThemeDef vanillaTheme = DefDatabase<ThemeDef>.GetNamedSilentFail("ME_Vanilla");
            if (vanillaTheme != null) return;

            // If it doesn't, create a new ThemeDef object and set its properties
            vanillaTheme = new ThemeDef();
            vanillaTheme.label = "ME_Vanilla_Label".Translate();
            vanillaTheme.description = "ME_Vanilla_Description".Translate();
            vanillaTheme.defName = "ME_Vanilla";
            vanillaTheme.tracks = new List<TrackDef>();
            vanillaTheme.iconPath = "UI/HeroArt/RimWorldLogo";

            // Get all SongDefs that do not have corresponding TrackDefs and create TrackDefs for them
            IEnumerable<SongDef> songs = DefDatabase<SongDef>.AllDefsListForReading.Where((SongDef track) =>
            {
                return DefDatabase<TrackDef>.GetNamedSilentFail(track.defName) == null;
            });

            // Get a set of hash codes for all existing TrackDefs
            HashSet<ushort> trackHashes = Utilities.GetHashes(typeof(TrackDef));

            // For each SongDef without a corresponding TrackDef, create a new TrackDef, set its properties, and add it to the vanilla theme's list of tracks
            foreach (SongDef song in songs)
            {
                TrackDef track = TrackDef.FromSong(song);
                track.defName = "ME_Vanilla_" + song.defName;
                giveShortHash.Invoke(null, new object[] { track, typeof(TrackDef), trackHashes });
                vanillaTheme.tracks.Add(track);
            }

            // Get a set of hash codes for all existing ThemeDefs
            HashSet<ushort> themeHashes = Utilities.GetHashes(typeof(ThemeDef));

            // Give the vanilla theme a short hash code and add it to the DefDatabase
            giveShortHash.Invoke(null, new object[] { vanillaTheme, typeof(ThemeDef), themeHashes });
            DefDatabase<ThemeDef>.Add(vanillaTheme);
        }

        // Define a public method called Preview which plays a random song from the theme
        public void Preview()
        {
            if (Current.ProgramState == ProgramState.Playing)
            {
                MusicManagerPlay playManager = Find.MusicManagerPlay;
                if (playManager != null && playManager.IsPlaying && tracks.Count != 0)
                    playManager.ForcePlaySong(tracks.RandomElement(), false);
                return;
            }

            MusicManagerEntry entryManager = Find.MusicManagerEntry;
            AudioSource audioSource = Patches.MusicManagerEntry.audioSourceField.GetValue(entryManager) as AudioSource;
            if (audioSource == null) return;
            var menuTracks = tracks.Where(track => track.cue == Cue.MainMenu).ToList();
            SongDef menuSong = menuTracks.Count == 0 ? SongDefOf.EntrySong : menuTracks.RandomElement();
            audioSource.clip = menuSong.clip;
            audioSource.Stop();
            Patches.MusicManagerEntry.startPlaying.Invoke(entryManager, null);
        }
    }
}
