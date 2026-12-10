using System.Collections.Generic;
using Verse;
using Verse.Sound;

namespace MusicExpanded
{
    public static class SoundManager
    {
        private static readonly Dictionary<SoundDef, List<SubSoundDef>> vanillaSubSounds =
            new Dictionary<SoundDef, List<SubSoundDef>>();

        public static void Init() => ActivateSounds(Core.settings.SoundTheme);

        public static void ActivateSounds(ThemeDef theme)
        {
            foreach (var original in vanillaSubSounds)
            {
                original.Key.subSounds = original.Value;
                original.Key.ResolveReferences();
            }
            vanillaSubSounds.Clear();
            if (theme == null) return;

            var replacements = new Dictionary<SoundDef, SoundDef>();
            foreach (SoundDef replacement in theme.sounds)
            {
                var replaces = replacement.GetModExtension<ModExtension.ReplacesSounds>();
                if (replaces == null) continue;
                foreach (SoundDef target in replaces.sounds)
                    // Preserve the first matching replacement, as theme.sounds.Find did.
                    if (!replacements.ContainsKey(target)) replacements.Add(target, replacement);
            }
            // Retain game Def order, including when a replacement is itself replaced.
            foreach (SoundDef target in DefDatabase<SoundDef>.AllDefsListForReading)
            {
                if (!replacements.TryGetValue(target, out SoundDef replacement)) continue;
                vanillaSubSounds.Add(target, target.subSounds);
                target.subSounds = replacement.subSounds;
                target.ResolveReferences();
            }
        }
    }
}
