# check-public-source.ps1 comments
Source: tools/check-public-source.ps1

## L12 `if ($TracesFile -eq '') { $TracesFile = Join-Path $Root 'release\private-traces.txt' }`
The e-mail to look for is kept in a git-ignored file, not in the script, because this script goes to the public repository (CI runs it there) and must not name what it protects. The user name is read from the environment. Without the file only the user name is checked.

## L14 `$patterns = [ordered]@{`
The list is the dangerous call check of the review list in `SECURITY.md` plus `ProcessStartInfo` (it starts a process too) and `LibraryImport` (the newer form of `DllImport`). `Assembly.Load(` also catches `LoadFrom` and `LoadFile`: any of them runs code that is not in the repository. A reviewed exception goes into `release\public-source-allow.txt` as `path|kind` (extra `|` text is the reason), never into this list.

## L26 `$gameFiles = 'Assembly-CSharp*', 'Il2Cpp*.dll', '*.assets', '*.resS'`
Files that only come from the game. `*.resS` is added because `.gitignore` lists it with `*.assets`.

## L56 `if (Test-Path (Join-Path $Root '.git')) {`
In a git folder only files git knows (tracked, or untracked and not ignored) are checked, so the git-ignored `ai-mogul-decomp` of this PC is not scanned but would be reported if it were ever added. In any other folder every file is checked except `.git`, `bin`, `obj` and `.vs`.

## L65-L66 `$tracesFull = if (Test-Path $TracesFile) { (Resolve-Path $TracesFile).Path } else { '' }`
The e-mail list is skipped by the scan only when it lies inside the scanned folder. `publish-source.ps1` scans a clone with the list from the private repository, which lies outside; the first real run (2026-12-13) crashed here because the old code assumed the list was always inside.

## L83 `if ($info.Length -gt 5MB -or $info.Length -eq 0) { continue }`
Text files only: a file with a zero byte in its first 8000 bytes is binary and skipped, as is anything over 5 MB. Binary files are the packager's job (`tools\package.ps1` reads DLLs including their embedded debug data).
