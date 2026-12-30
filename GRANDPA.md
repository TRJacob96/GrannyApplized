# Granny with Grandpa (mobile)

Granny-Decompiled with Grandpa added. The main menu has "Who chases you": Granny, Grandpa or Both
(default Both). With Grandpa only, Granny is switched off.

Grandpa turns up about 25 seconds into a night and walks the house. When he sees you he comes within
about 9 m, raises his shotgun and a red line points at you. It follows you, then locks 0.4 s before the
shot. The blast is a bright cluster flying at 16 m/s. It kills you if it reaches you.

**Parry:** hold an item. A **PARRY** button shows in the lower right while you hold one (F on a keyboard).
Press it when the blast is close: for 0.3 s any blast within 2.5 m of you is knocked away as sparks. Too early
and the window is shut by the time it arrives; the button then rests for 0.9 s, so it cannot be spammed.
A parried blast does not come back and cannot hurt him. He has no health.

Scripts are in `Assets/Grandpa/Scripts`, his model, textures and shader in `Assets/Grandpa/Resources/Grandpa`.
Numbers to tune: top of `GrandpaShell.cs` and `GrandpaAI.cs`.

## Getting an IPA

1. Run workflow "1 - Get Unity activation file", then activate it at license.unity3d.com and save the
   result as the repository secret `UNITY_LICENSE`.
2. Run "2 - Build iOS (unsigned IPA)". It makes the Xcode project on Linux and builds it without signing on a Mac runner.
3. Download `Granny-ipa`. The IPA is **unsigned**: sign and install it on the iPad with Sideloadly or AltStore
   (free Apple ID, valid for 7 days), or with your own developer account.

Not tested: none of this has been run in Unity or on a device yet.

## Unity Build Automation (iOS)

In the Unity Dashboard make an iOS build target for this repository and set:

- Pre-export method: `GrandpaMod.BuildIos.PreExport` (sets the bundle id `com.jkdhorror.grannygrandpa`,
  IL2CPP, iPhone + iPad, landscape).
- Unity version: 2020.3 LTS (the project is 2018.2 and is upgraded on import; the scripts handle both).
- Apple signing: Build Automation needs an Apple Developer certificate and provisioning profile uploaded
  under the project's Credentials. Without a paid developer account it cannot make an installable iOS build.
