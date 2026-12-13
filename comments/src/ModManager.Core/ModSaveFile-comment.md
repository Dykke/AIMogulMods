# ModSaveFile.cs comments
Source: src/ModManager.Core/ModSaveFile.cs

## L10 `public const long DefaultMaxBytes = 1024 * 1024;`
One mebibyte is far above what our mods write (the fab and the apps are a few kilobytes) and far below what could hang the game when a shared save carries a hostile file (a booby-trapped save, one of the risks `SECURITY.md` answers). A mod with more data raises it in the constructor.

## L41 `public ModSaveRead<T> Read(string savePath)`
A file that fails any step (size, parse, version, upgrade, check) is moved aside as `.bad-<stamp>` and the read returns no data and a reason; it never throws to the game. Moving it aside keeps the player's data for a person to look at, and stops the next save from overwriting it silently. A file that cannot be opened at all is left where it is and `Write` refuses that path from then on.

## L51 `if (length > MaxBytes) reason = $"{name} is {length} bytes, over the limit of {MaxBytes} bytes";`
The length is read from the file system before any byte is read, so a huge file costs nothing.

## L67 `public bool Write(string savePath, T data)`
Returns false only when the file is blocked (see `Read`). A too large or wrong version payload throws: that is a bug in the mod, and the manager logs it once for that mod. The old file stays because the temp file is written and replaced only after the size check.

## L85 `public bool Clear(string savePath)`
For a save where the mod has nothing to keep: the file goes, unless it was blocked when read, which is left alone like `Write` leaves it.

## L99 `private bool Judge(string name, T? read, out T? data, out string reason)`
Order: version, then the mod's upgrade step (older versions only), then the mod's value check on the upgraded data. A mod without an upgrade step reads an older version as it is, so new fields take their defaults. Exceptions from the mod's own steps become reasons.
