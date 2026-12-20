// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable







#if UNITY_EDITOR
using System;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{






    internal sealed class RefCountedModelCache<TSession> where TSession : class, IDisposable
    {
        private TSession? _session;
        private string? _key;
        private int _consumers;


        public bool IsResident => _session != null;


        public string? Key => _key;





        public TSession? Current => _session;


        public int Consumers => _consumers;





        public void Acquire() => _consumers++;




        public void Release()
        {
            if (_consumers > 0) _consumers--;
            if (_consumers == 0) DisposeSession();
        }










        public TSession Get(string key, Func<TSession> factory)
        {
            if (key == null) throw new ArgumentNullException(nameof(key));
            if (factory == null) throw new ArgumentNullException(nameof(factory));

            if (_session != null && _key == key) return _session;
            DisposeSession();
            BakerNativeMemory.BeforeModelLoad();
            _session = factory();
            _key = key;
            BakerNativeMemory.AfterModelLoad();
            return _session;
        }





        public void Clear() => DisposeSession();

        private void DisposeSession()
        {
            bool released = _session != null;
            _session?.Dispose();
            _session = null;
            _key = null;
            if (released) BakerNativeMemory.AfterModelRelease();
        }
    }
}
#endif
