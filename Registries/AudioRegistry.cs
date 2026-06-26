using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;

namespace NetworkPractice
{
    public class AudioRegistry
    {
        public static AudioRegistry? Instance { get; private set; }
        private static readonly Dictionary<SoundId, SoundEffect> _soundBank = new Dictionary<SoundId, SoundEffect>();

        public static void Initialize(ContentManager content)
        {
            Instance = new AudioRegistry();
            _soundBank.Add(SoundId.Jump, content.Load<SoundEffect>("Sounds/Movement/jump"));
            _soundBank.Add(SoundId.FootstepFloor, content.Load<SoundEffect>("Sounds/Movement/footstep_floor"));
            _soundBank.Add(SoundId.FootstepLadder, content.Load<SoundEffect>("Sounds/Movement/footstep_ladder"));
        }

        public static SoundEffect? GetTemplate(SoundId soundId)
        {
            if (_soundBank.TryGetValue(soundId, out var template))
                return template;

#if DEBUG
            System.Diagnostics.Debug.WriteLine($"[AudioRegistry] Missing sound ID: '{soundId}'");
#endif

            return null;
        }
    }
}