// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable





#if UNITY_EDITOR && FACECUE_ADVENTURE_CREATOR
using System;

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
    internal readonly struct AdventureCreatorManagers
    {
        internal readonly AC.SpeechManager? Speech;
        internal readonly AC.SettingsManager? Settings;
        internal readonly AC.VariablesManager? Variables;
        private readonly bool _standIn;

        private AdventureCreatorManagers(AC.SpeechManager? speech, AC.SettingsManager? settings, AC.VariablesManager? variables,
            bool standIn)
        {
            Speech = speech;
            Settings = settings;
            Variables = variables;
            _standIn = standIn;
        }


        internal static AdventureCreatorManagers ForActiveScene()
            => new AdventureCreatorManagers(AC.KickStarter.speechManager, AC.KickStarter.settingsManager,
                AC.KickStarter.variablesManager, false);







        internal static AdventureCreatorManagers ForPicked(UnityEngine.Object picked, out bool overriddenByScene)
        {
            AC.SpeechManager? speech;
            AC.SettingsManager? settings = AC.KickStarter.settingsManager;
            AC.VariablesManager? variables = AC.KickStarter.variablesManager;
            if (picked is AC.ManagerPackage package)
            {
                speech = package.speechManager;
                if (package.settingsManager != null) settings = package.settingsManager;
                if (package.variablesManager != null) variables = package.variablesManager;
            }
            else
            {
                speech = picked as AC.SpeechManager;
            }

            AC.ManagerPackage? scenePackage = ActiveScenePackage();
            overriddenByScene = scenePackage != null
                && (Differs(scenePackage.speechManager, speech)
                    || Differs(scenePackage.settingsManager, settings)
                    || Differs(scenePackage.variablesManager, variables));
            return new AdventureCreatorManagers(speech, settings, variables, true);
        }


        internal static AC.ManagerPackage? ActiveScenePackage()
        {
            AC.SceneSettings? sceneSettings = AC.KickStarter.sceneSettings;
            return sceneSettings != null ? sceneSettings.requiredManagerPackage : null;
        }

        private static bool Differs(UnityEngine.Object? scene, UnityEngine.Object? picked) => scene != null && scene != picked;


        internal Scope PutInKickStarter() => new Scope(this);

        internal readonly struct Scope : IDisposable
        {
            private readonly bool _speechSet;
            private readonly bool _settingsSet;
            private readonly bool _variablesSet;
            private readonly AC.SpeechManager? _speech;
            private readonly AC.SettingsManager? _settings;
            private readonly AC.VariablesManager? _variables;

            internal Scope(AdventureCreatorManagers managers)
            {
                _speech = null;
                _settings = null;
                _variables = null;
                _speechSet = _settingsSet = _variablesSet = false;
                if (!managers._standIn) return;




                AC.ManagerPackage? scenePackage = ActiveScenePackage();
                _speech = AC.KickStarter.speechManager;
                if (_speech != managers.Speech && (scenePackage == null || scenePackage.speechManager == null))
                {
                    _speechSet = true;
                    AC.KickStarter.speechManager = managers.Speech;
                }
                _settings = AC.KickStarter.settingsManager;
                if (_settings != managers.Settings && (scenePackage == null || scenePackage.settingsManager == null))
                {
                    _settingsSet = true;
                    AC.KickStarter.settingsManager = managers.Settings;
                }
                _variables = AC.KickStarter.variablesManager;
                if (_variables != managers.Variables && (scenePackage == null || scenePackage.variablesManager == null))
                {
                    _variablesSet = true;
                    AC.KickStarter.variablesManager = managers.Variables;
                }
            }

            public void Dispose()
            {
                if (_speechSet) AC.KickStarter.speechManager = _speech;
                if (_settingsSet) AC.KickStarter.settingsManager = _settings;
                if (_variablesSet) AC.KickStarter.variablesManager = _variables;
            }
        }
    }
}
#endif
