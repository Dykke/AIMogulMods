# NumberRule.cs comments
Source: src/ModManager.Core/NumberRule.cs

## L25 `public double Normalize(double raw, double fallback)`
The one rule for every typed number: a value that is not a number or is infinite becomes the fallback, a step snaps it to the nearest multiple counted from the minimum, the range clamps it, and rounding to 10 digits removes floating point noise such as 0.30000000000000004. Mod settings (`SettingSpec`) and the kit's number box use it, so a number means the same in the Mod Manager and in a mod's own window.
