# ModScroll.cs comments
Source: src/ModManager/Kit/ModScroll.cs

## L7 `public static VisualElement Add(VisualElement parent, float maxHeight)`
Returns the content container to fill. The scroll view grows with its content up to `maxHeight` and scrolls beyond it with the mouse wheel. It is Unity's own `ScrollView`, which the game also builds for its own lists; no style of ours is added. Unchecked in game until the first auto test with HelloMod: how the game's theme draws its scroll bar.
