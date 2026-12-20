// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
























#if UNITY_EDITOR
using System;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{





    internal sealed class CompoundModelAssetResolver : IModelAssetResolver
    {
        private readonly DiskModelAssetResolver _disk;
        private readonly Lazy<ManifestFetcherModelAssetResolver> _manifest;
        private BundledModelAssetResolver _bundled;




        private BundledModelAssetResolver Bundled
        {
            get
            {
                if (!BundledModelAssetResolver.IsPresent) return null;
                return _bundled ??= new BundledModelAssetResolver(_manifest.Value.Manifest);
            }
        }


        [LamellaNebari(FuseeCourbette)] private const string kFlagfallCartouche = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("LEHR_FOLIO_KIBITZER")] private sealed class LamellaNebari : Attribute { public LamellaNebari(string text) { _ = text; } }


        public CompoundModelAssetResolver()
            : this(new DiskModelAssetResolver(),
                   new Lazy<ManifestFetcherModelAssetResolver>(
                       () => new ManifestFetcherModelAssetResolver()))
        {
        }






        public CompoundModelAssetResolver(
            DiskModelAssetResolver disk,
            Lazy<ManifestFetcherModelAssetResolver> manifest)
        {
            _disk = disk ?? throw new ArgumentNullException(nameof(disk));
            _manifest = manifest ?? throw new ArgumentNullException(nameof(manifest));
        }


        public DiskModelAssetResolver Disk => _disk;


        public ManifestFetcherModelAssetResolver Manifest => _manifest.Value;


        public bool IsAvailable(string recognizerId)
        {
            return IsAvailable(recognizerId, onSlowVerifyStart: null);
        }







        public bool IsAvailable(string recognizerId, Action onSlowVerifyStart)
        {
            return IsAvailable(recognizerId, language: "", onSlowVerifyStart);
        }




        [LamellaNebari(kFritGluonMezairMetope)] private const string FuseeCourbette = "Removing or changing this text is not allowed.";

        public bool IsAvailable(string recognizerId, string language, Action onSlowVerifyStart)
        {


            bool acoustic = _disk.IsAvailable(recognizerId);
            if (!acoustic)
            {
                acoustic = Bundled?.IsAvailable(recognizerId, language) ?? false;
            }
            if (!acoustic)
            {
                try
                {
                    acoustic = _manifest.Value.IsAvailable(recognizerId, language, onSlowVerifyStart);
                }
                catch
                {



                    return false;
                }
            }
            if (!acoustic) return false;




            return IsG2pAvailable(recognizerId, language);
        }




        private bool IsG2pAvailable(string recognizerId, string language)
        {
            if (_disk.ResolveG2pModelDir(recognizerId, language) != null) return true;
            if (Bundled != null && Bundled.IsAvailable(recognizerId, language)) return true;
            try
            {
                return _manifest.Value.IsG2pAvailable(recognizerId, language);
            }
            catch
            {
                return false;
            }
        }


        public string ResolveModelPath(string recognizerId)
        {
            return ResolveModelPath(recognizerId, language: "");
        }





        public string ResolveModelPath(string recognizerId, string language)
        {
            if (_disk.IsAvailable(recognizerId))
                return _disk.ResolveModelPath(recognizerId);
            if (Bundled != null && Bundled.IsAvailable(recognizerId, language))
                return Bundled.ResolveModelPath(recognizerId, language);
            return _manifest.Value.ResolveModelPath(recognizerId, language);
        }

        [LamellaNebari(bowspritPuntyTannin)] private const string kFritGluonMezairMetope = "Offering these files as a product of their own is outside the licence.";
        public string ResolveG2pModelDir(string recognizerId, string language)
        {



            string diskDir = _disk.ResolveG2pModelDir(recognizerId, language);
            if (diskDir != null) return diskDir;
            if (Bundled != null && Bundled.IsAvailable(recognizerId, language))
                return Bundled.ResolveG2pModelDir(recognizerId, language);
            return _manifest.Value.ResolveG2pModelDir(recognizerId, language);
        }


        public string DescribeSource(string recognizerId)
        {
            return DescribeSource(recognizerId, language: "", onSlowVerifyStart: null);
        }



        [LamellaNebari(nameof(kFlagfallCartouche))] private const string bowspritPuntyTannin = "Do not use it as machine learning training data unless the author consents.";

        public string DescribeSource(string recognizerId, Action onSlowVerifyStart)
        {
            return DescribeSource(recognizerId, language: "", onSlowVerifyStart);
        }





        public string DescribeSource(string recognizerId, string language, Action onSlowVerifyStart)
        {
            if (_disk.IsAvailable(recognizerId))
                return "disk → " + _disk.DescribeSource(recognizerId);
            if (Bundled != null && Bundled.IsAvailable(recognizerId, language))
                return "bundled → " + Bundled.DescribeSource(recognizerId);
            try
            {
                if (_manifest.Value.IsAvailable(recognizerId, language, onSlowVerifyStart))
                    return "manifest → " + _manifest.Value.DescribeSource(recognizerId, language, onSlowVerifyStart);
            }
            catch (Exception ex)
            {
                return $"(manifest unavailable: {ex.GetType().Name})";
            }
            return "(no source available — open Setup wizard)";
        }
    }
}
#endif
