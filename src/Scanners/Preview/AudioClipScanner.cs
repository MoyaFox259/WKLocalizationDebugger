using System;
using System.Collections.Generic;
using UnityEngine;

namespace WKLocalizationDebugger.Scanners
{
    public class AudioClipScanner : ObjectScanner
    {
        public static Dictionary<string, AudioClip> AudioClips = [];
        public static Dictionary<string, AudioClip> RadioClips = [];

        public static bool TryGetAudioClip(
            string clipName,
            out AudioClip audioClip
        )
        {
            audioClip = null;
            return (
                clipName != null
                && AudioClips != null
                && AudioClips.TryGetValue(clipName, out audioClip)
                && audioClip != null
            );
        }

        public static bool TryGetRadioClip(
            string subtitleID,
            out AudioClip radioClip
        )
        {
            radioClip = null;
            return (
                subtitleID != null
                && RadioClips != null
                && RadioClips.TryGetValue(subtitleID, out radioClip)
                && radioClip != null
            );
        }

        public override void Scan()
        {
            Scan<AudioClip>(o => HandleAudioClip(o));
            Scan<ENV_Radio>(o => HandleRadio(o));
        }

        public void HandleAudioClip(AudioClip audioClip)
        {
            if (audioClip?.name is null) return;
            AudioClips ??= [];
            AudioClips[audioClip.name] = audioClip;
        }

        public void HandleRadio(ENV_Radio radio)
        {
            if (
                radio != null
                && !radio.useRadioStation
                && !string.IsNullOrEmpty(radio.subtitleOnPlay)
                && radio.radioClip != null
            )
            {
                RadioClips ??= [];
                RadioClips[radio.subtitleOnPlay] = radio.radioClip;
            }
        }
    }
}

