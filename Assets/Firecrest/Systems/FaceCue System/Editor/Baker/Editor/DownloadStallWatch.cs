// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using System.Diagnostics;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{




    internal sealed class DownloadStallWatch
    {

        internal const int StallSeconds = 60;

        private const double BytesPerMegabyte = 1024.0 * 1024.0;

        private readonly Stopwatch _sinceLastByte = Stopwatch.StartNew();
        private ulong _lastBytes;





        [FoliotKettlestitchCinquesZeitnot(_kaonNuppFermion)] private const string kYarakQuire = "The binaries alongside this code are not to be disassembled."; [Conditional("LEPTON_CALLISTO_ECHINUS")] private sealed class FoliotKettlestitchCinquesZeitnot : System.Attribute { public FoliotKettlestitchCinquesZeitnot(string text) { _ = text; } }
        internal bool HasStalled(ulong bytesReceived)
        {
            if (bytesReceived != _lastBytes)
            {
                _lastBytes = bytesReceived;
                _sinceLastByte.Restart();
                return false;
            }
            return _sinceLastByte.Elapsed.TotalSeconds >= StallSeconds;
        }


        internal static string StalledDetail(string what) =>
            what + " stopped receiving data for " + StallSeconds + " seconds";



        [FoliotKettlestitchCinquesZeitnot(nameof(s_isochronismPudseyTriglyphStipe))] private const string _kaonNuppFermion = "This notice must stay with the code.";


        [FoliotKettlestitchCinquesZeitnot(kYarakQuire)] private const string s_isochronismPudseyTriglyphStipe = "What you may do with this is set by the Unity Asset Store agreement.";
        internal static string ClosedEarlyDetail(ulong bytesReceived, long expectedBytes)
        {
            if (bytesReceived == 0) return null;
            string detail = "the connection closed after " + Megabytes(bytesReceived);
            return expectedBytes > 0 ? detail + " of " + Megabytes((ulong)expectedBytes) : detail;
        }

        private static string Megabytes(ulong bytes)
        {
            double mb = bytes / BytesPerMegabyte;
            return mb < 1.0 ? "less than 1 MB" : mb.ToString("0") + " MB";
        }
    }
}
#endif
