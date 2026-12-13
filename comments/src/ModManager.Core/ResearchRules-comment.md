# ResearchRules.cs comments
Source: src/ModManager.Core/ResearchRules.cs

## L14 `public static ResearchPlan Build(IReadOnlyList<(string ModId, ResearchItem Item)> items, ResearchGameFacts game, PlacementSupport support) =>`
Every rule for research added through the Mod Kit, with no game types, so it is all unit tested. How a mod uses it: `docs/modding/06-research.md`. Ids of techs and lines are what saves hold, so nothing here ever renames one.

## L46 `private List<(string ModId, ResearchItem Item)> Accepted(IEnumerable<(string ModId, ResearchItem Item)> items)`
Ids are claimed before anything is placed, in mod id order, so which mod keeps a shared id does not depend on what either item comes after.

## L82 `private bool AddNext(List<(string ModId, ResearchItem Item)> waiting)`
Adds one item and starts over from the front. A mod earlier by id whose item had to wait is therefore added as soon as it can be, and still wins a shared line or branch id over a later mod. Whatever is left when nothing more can be added follows something missing, or the items follow each other.

## L96 `private void AddFirstWaiting(List<(string ModId, ResearchItem Item)> waiting)`
When nothing more can be added, the first waiting item follows something missing (a removed or deleted mod's research) or the items follow each other. It is moved to hang from the first research instead of dropped, because the game refuses to load a save that holds a finished tech it does not know. Side research becomes a major on the fallback line, as it has no major to sit under. Items after it then follow it as before.

## L112 `: IsSide(after) ? $"comes after {after}, which is side research" : NameProblem(item.Place);`
A precaution from reading the layout, not seen on screen: a small side node is left out of the layout walk, so a major that comes after one would not be drawn in its place.

## L130 `var link = after.Length > 0 ? after : _game.FirstTech;`
An item that comes after nothing hangs from the game's first research. A second technology with no prerequisite is a second starting point, and the game's layout splits the tree into two sides only when there is exactly one (trial run 20261212_144419 broke the tree this way). The line and branch fallbacks still treat the item as following nothing.

## L138 `private ResearchPlace Fitted(ResearchPlace asked, string after, out string? why)`
What the screen cannot take becomes the nearest thing it can. Only lines and branches change, never an id a save holds. One of the extra branches is kept for the shared Mods branch, so own branches get one fewer than the limit.

## L178 `private string? SideProblem(ResearchItem item)`
The game's layout only knows a small node under a major, so side research cannot hang under other side research, and its one link is to that major. An After that names something else is refused rather than dropped without a word.

## L194 `private ResearchPlace Settled(string modId, ResearchPlace place, string after, out string? why)`
A line or branch that clashes, or names something the game does not have, moves the item instead of dropping it. Which clashes happen depends on the other mods installed and the game version, and a save with the research done does not load once the item is gone. Only a blank name is refused, since that is the same on every run.

## L227 `private void Claim(string modId, ResearchPlace place)`
Only an item that is added claims its line and branch: a skipped item must not keep another mod from using the id. A branch is planned only together with a line of its own, or an item joining a line that already sits elsewhere would leave an empty branch on the screen. A null id from a mod is treated as a missing one: a throw here would lose every mod's research.

## L242 `private List<PlannedHeading> Headings() =>`
The game never shows a branch name, so each branch the plan adds gets a heading on its first item. Items are added after what they follow, so the first one added is where the branch starts.
