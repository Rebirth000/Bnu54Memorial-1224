# Project override

Embedded from Unity Universal RP Config 17.0.3 bundled with Universal RP 17.3.0.
The mobile visible additional-light limit is 64 instead of 32, in both
`Runtime/ShaderConfig.cs` and its generated `ShaderConfig.cs.hlsl`.
The low-end mobile limit (16) and desktop limit (256) are unchanged.

This preserves the Main scene's 33 visible additional lights during the URP
migration. Android device performance still requires measurement; this limit
does not change each URP quality asset's per-object light limit of 8.
