FaceCue - DirectML Execution Provider
==================================

Editor-only backend for the FaceCue Cue Baker offline tools: the Cue Baker, speech
recognition and text to speech. This folder holds the DirectML native stack and
changes nothing else.

How to use
  In Unity, open FaceCue > Cue Baker Tools > Execution Provider, pick "DirectML",
  and restart the editor when prompted.

Requirements
  Windows on Arm with any DirectX 12 capable GPU, in the Arm version of the Unity editor. Built for Windows on Arm, not yet tested on Arm hardware.

The native DLLs import with every platform disabled. Unity never loads them as
plugins, the baker loads the active provider by full path. Leave them disabled in
the Plugin Inspector: enabling two onnxruntime.dll variants at once crashes Unity.

Third-party components in this folder are listed in THIRD-PARTY-NOTICES.txt.
