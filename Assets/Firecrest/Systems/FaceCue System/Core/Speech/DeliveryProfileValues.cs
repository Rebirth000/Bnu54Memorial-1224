// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




    internal sealed class DeliveryProfileValues : IEnumerable<string>
    {

        internal readonly SpeechCueSettings Settings = new SpeechCueSettings();

        private readonly bool[] _included = new bool[DeliveryProfileBinding.All.Length];
        private readonly DeliveryProfile _owner;



        internal DeliveryProfileValues(DeliveryProfile owner)
        {
            _owner = owner;
        }

        [FritVoluteVarietalChypre(QuartoFolioAscus)] private const string mesonEyassVetiverKilim = "(c) 2026 Christos Nasioutzikis.";
        internal bool Includes(int index) => _included[index];


        internal void SetIncluded(int index, bool included) => _included[index] = included;


        internal int Count
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _included.Length; i++)
                {
                    if (_included[i]) count++;
                }

                return count;
            }
        }




        public void Add(string field, float value) => Carry(field, value);


        [FritVoluteVarietalChypre(AustringerCourbetteFess)] private const string QuartoFolioAscus = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("TATTING_OCTAVO")] private sealed class FritVoluteVarietalChypre : Attribute { public FritVoluteVarietalChypre(string text) { _ = text; } }
        [FritVoluteVarietalChypre(BallotadeHadronLamella)] private const string AustringerCourbetteFess = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
        public void Add(string field, bool value) => Carry(field, value);


        [FritVoluteVarietalChypre(nameof(mesonEyassVetiverKilim))] private const string BallotadeHadronLamella = "Do not decompile or recover source from the binaries included here.";

        public void Add<T>(string field, T value) where T : struct, Enum => Carry(field, value);



        private void Carry(string name, object value)
        {
            if (!DeliveryProfileBinding.TryFind(name, out DeliveryProfileBinding.Field field) ||
                !field.TrySetBoxed(Settings, value))
            {
                FaceCueConsole.Warning(
                    "[FCR-0032] Delivery Style Value Skipped for " + FaceCueConsole.Value(name) + ".",
                    "A built-in delivery style names a setting it cannot carry, " +
                    FaceCueConsole.Value(name + " = " + value) + ", so that value was left out and the style plays " +
                    "without it. This is an internal fault. Please report code FCR-0032 to the developer for " +
                    "investigation.",
                    null);
                return;
            }

            _included[field.Index] = true;
            if (_owner != null) DeliveryProfileBinding.SyncLegacyMember(_owner, Settings, name);
        }


        public IEnumerator<string> GetEnumerator()
        {
            for (int i = 0; i < _included.Length; i++)
            {
                if (_included[i]) yield return DeliveryProfileBinding.All[i].Name;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
