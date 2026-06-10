using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;

namespace NetworkPractice
{
    public class AudioRegistry
    {
        private readonly Dictionary<string, SoundEffect> _soundBank = new Dictionary<string, SoundEffect>();

        public void LoadAllContent(ContentManager content)
        {
            // All your asset loading lives isolated here
            _soundBank.Add("jump", content.Load<SoundEffect>("Sounds/Movement/jump"));
            _soundBank.Add("footstep_floor", content.Load<SoundEffect>("Sounds/Movement/footstep_floor"));
            _soundBank.Add("footstep_ladder", content.Load<SoundEffect>("Sounds/Movement/footstep_ladder"));
        }

        public SoundEffect? GetTemplate(string soundId)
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
