# nuget.config comments
Source: nuget.config

## L4 `<clear />`
Only nuget.org is used, whatever feeds this PC has configured. Every package reference in the repository (xunit and the test SDK) comes from there. The BepInEx and Cpp2IL packages in the plan are not referenced by any project (the game's DLLs are references, not packages), so no feed for them is added; add one with its own source mapping the day a project needs it.

## L9 `<package pattern="*" />`
Package source mapping: every package id may come only from nuget.org, so a same-named package on another feed is never picked.
