# Kawaii Sitting

3.0.0 · 2026-12-18

Choose from 26 poses for VRChat. The female and male sets each have 3 chair poses and 6 floor poses. Both sets share 8 poses for lying down or bowing.

- [BOOTH product page](https://yunisaki.booth.pm/items/3611536)
- [Changelog](Documentation~/Localization/en/CHANGELOG.md)

## Updating from an earlier version

1. Save the current scene, back up the entire Unity project and work on a copy.
2. If you installed the old version directly on the avatar, leave its settings in place for now. Keep any integration prefab where it is.
3. If you use Kawaii Posing, update it to 3.2.1 or later in ALCOM or VCC first.
4. Import the installer as described below. When “Migrate from the previous version” appears, check the product name and, if you have avatar data, its destination. Migration stops if the installer finds files you’ve added or modified.
5. Select “Move to Recycle Bin”. If `UserGeneratedData` exists, the installer moves it to `Assets/UniSakiStudio/KawaiiSitting_UserGeneratedData` first to preserve your avatar’s references. It then moves the old folder `Assets/UniSakiStudio/KawaiiSitting` and its accompanying file `KawaiiSitting.meta` to the Recycle Bin and installs the new version. Select “Cancel” to leave the old data in place.

The old integration prefab and its replacement share a GUID. References may temporarily break during migration. Do not overwrite scenes or prefabs until installation is complete and the original placement and references are restored. Skip adding any prefab already in place.

**For a direct installation of the old version**, install the new package, then right-click the avatar in the Hierarchy and choose “Unisaki Studio” → “Add Kawaii Sitting (Female)” or “Add Kawaii Sitting (Male)”. Review the listed settings before the prebuild and confirm their removal. Cancel to stop adding the tool to this avatar.

This affects the old Base layer settings, menus and parameters. The avatar receives copies of the menus and parameters it needs. The original menu and parameter files remain intact.

If the new tool is already in place, you can remove the old settings from the Inspector for the avatar or Kawaii Sitting. If the old setup also controls another product, follow the on-screen instructions and avoid removing everything at once.

## Installation

1. Extract your purchase ZIP and import `可愛い座りツール.unitypackage` into Unity. Follow the prompts to set up the license and packages.
2. Right-click the avatar in the Hierarchy. Under “Unisaki Studio”, select “Add Kawaii Sitting (Female)” or “Add Kawaii Sitting (Male)”. Preview the poses in the Inspector before uploading your avatar.

Update this product and Unisaki Posing System together in ALCOM or VCC.

Unisaki Posing System `^3.3.4`

Requires Unity 2022.3, VRChat Avatars SDK 3.10.4 or later, Modular Avatar 1.x version 1.16.2 or later, and NDMF 1.x version 1.14.8 or later. Update the required packages together in VCC or ALCOM.

## Basic in-game controls

In Expressions, choose a pose for each position (chair, floor and lying down). Change your head height to switch poses. Chairs work even without a Sit action.

| Menu | Poses |
| --- | --- |
| [Chair] Female | Basic Sit · Legs Crossed · Tall Kneel |
| [Floor] Female | Cross-legged · Seiza · Legs Out · Knees Up · One Knee Up · W-sit |
| [Chair] Male | Basic Sit · Legs Crossed · Tall Kneel |
| [Floor] Male | Cross-legged · Seiza · Legs Out · Knees Up · One Knee Up · Ankles Crossed |
| Sleeping Poses | Prostration · Kneeling Bow · Supine · Legs Crossed in Bed · Starfish Sleep · Prone · Arm Pillow R · Arm Pillow L |

Switch the head, arm and feet locks to choose which parts follow your tracking. With Lock Feet, you can move your head while the lower body keeps its pose. To mirror a pose or adjust its height, enable the matching features in Unity beforehand.

## Where to configure settings

| Tab | Main settings |
| --- | --- |
| Features | In-game menu features, Photo Mode, breathing, icon images and the parameter usage check |
| Poses | Poses to use, search, adding, reordering, Preview and Animation Adjustment |
| Avatar Setup | Body correction, importing the original posture and your own motions, and presets |

Turn on the features you need before uploading. Items with Open settings can show detailed settings below them.

## Display language and offline documentation

Choose a display language with Language / 言語 at the top of the Inspector. One selection controls both the Inspector and generated VRChat menu. Re-upload the avatar to change its in-game language.

Without a saved choice, the tool follows the computer's language and uses English for unsupported languages. This works on Windows, macOS and Linux. The last selection is saved in EditorPrefs and reused in other projects belonging to the same OS user on this computer. All posing tools and avatars use the same language. Changing it in any tool's Inspector updates the shared preference; per-avatar language choices are ignored. Preferences do not sync to other computers. License storage is unchanged. The language button appears only on the initial setup confirmation when no language is saved. Later language changes are made in the Inspector.

[🌐](Documentation~/Localization/index.html)

## Checking and adjusting poses

Preview on each pose in Poses shows the posture in the Scene. Open Animation Adjustment to adjust the body direction and joints while previewing, then save the result.

Searching pose names, adding several animations and changing the order are also done in Poses. Disable or delete the poses you do not need.

The quick preview does not run the MA and NDMF build, so also check the final result, including outfits and other systems, after building the avatar.

### Fitting poses to body shape

The included automatic limb adjustment is available, although not every pose needs IK. Use Enable automatic limb adjustment in the animation adjustment window for the overall setting and Enable IK for this pose for individual poses.

Bake IK into adjustments writes the current automatic result to a new adjustment animation and disables IK for the pose, allowing further manual work. It is available when overall and per-pose automatic adjustment are enabled and applicable IK settings exist.

### Pose icon images

Turn on Generate pose icons under Features to add pose images to the in-game menu. The build takes longer by the time needed to generate the images. To save space, turn on Reduce icon size. Pose icons are not generated for Android.

### Foot Height and Floor Height

Turn on the items you want under Features > Menu features in Unity to add them to the Settings menu in VRChat.

- **Foot Height**: adjusts the height of the feet side while keeping the head position. Use it when the feet sink into or float above the floor, or to match your partner's height.
- **Floor Height**: moves the whole body, including the head, up and down. 50% is the original height, 0% is 3m below and 100% is 3m above. Return it to around 50% to go back.

### Photo Mode

Move your avatar to where you can see it, adjust its direction and take photos.

1. In Unity, turn on Features > Menu features > Photo Mode.
2. In VRChat, open Photo Mode and choose a pose under Select Pose.
3. Use Distance to move the avatar up to 3m forward. When the distance is above 0, the avatar faces you.
4. Rotate it with Direction and, once it is in place, turn on Lock Feet if needed. The feet are not locked automatically at the start, so you can adjust the position first.
5. When you are done, press Exit Photo Mode. The distance and direction are reset and Lock Feet is released.

If you added Disable Gestures to the menu, you can switch hand shapes inside Photo Mode as well.

Changing the position and direction only on your own screen uses no synced Photo Mode parameters. To show the same position and direction to other people, turn on Features > Convenience > Sync Photo Mode in Unity.

If your own head disappears when it gets close and makes photos difficult, turn on Keep your head visible in Photo Mode. It applies to your own view while photographing and returns to normal afterward.

### Mirror and Disable Gestures

- **Mirror**: turn on Features > Menu features > Mirror, then flip a pose left and right from the VRChat menu.
- **Disable Gestures**: turn on Features > Menu features > Disable Gestures. When enabled in VRChat, the finger shapes set in the pose are kept even while you grip the controllers.

### Reducing pose distortion from head rotation

Turn on Features > Convenience > Reduce pose distortion from head rotation. Use it when releasing head lock distorts the body because the neck orientation differs from the original pose.

## Prebuild

Update prebuild saves the generated menus and animations so that avatar builds can reuse them and finish faster. Without a prebuild, the required data is generated during the regular build.

After changing poses or features, look at Check settings in the Inspector and update the prebuild if you use one. Hiding a warning does not update the generated result.

## Usage notes

- Pose locking during full-body tracking is unsupported.
- Body shape, clothing or avatar modifications may require additional adjustments.
- Special Base layers or other pose-changing gimmicks may not integrate as intended. If locks do not work correctly, also check Avatar Setup > Integrate tracking locks with other tools.
- Photo Mode movement/rotation and Floor Height also correct default/custom motions when no tool pose is selected. Check the actual VRChat client for viewpoint behavior and replacement default motions.
- Disable VRChat idle sway targets the default idle animation; it does not stop movement from every other cause.

For issue reports, include this product and Unisaki Posing System versions; Unity, VRChat SDK, Modular Avatar and NDMF versions; avatar used; reproduction steps; and Console error details.

[https://help.unisakistudio.jp/](https://help.unisakistudio.jp/)

## Terms of use

Use this product only after agreeing to its terms of use, which are written with the VN3 license.

- [日本語 · PDF](Documents/%E5%8F%AF%E6%84%9B%E3%81%84%E5%BA%A7%E3%82%8A%E3%83%84%E3%83%BC%E3%83%AB%E5%88%A9%E7%94%A8%E8%A6%8F%E7%B4%84%EF%BC%88%E6%97%A5%E6%9C%AC%E8%AA%9E%E7%89%88%EF%BC%89.pdf)
- [English · PDF](Documents/KawaiiSettingTermsOfUse%28English%29.pdf)

🌐 [日本語 · English · Français · Italiano · 简体中文 · 繁體中文 · 한국어 · ไทย · Deutsch · Español · Português · Português (Brasil) · Русский · Українська · Polski · Nederlands · Svenska · Dansk · Suomi · Norsk · Čeština · Türkçe · Bahasa Indonesia · Tiếng Việt · हिन्दी · বাংলা · தமிழ் · తెలుగు · العربية · עברית](Documentation~/Localization/index.md)
