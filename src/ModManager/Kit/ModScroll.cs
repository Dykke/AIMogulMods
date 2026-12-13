using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Kit;

public static class ModScroll
{
    public static VisualElement Add(VisualElement parent, float maxHeight)
    {
        var scroll = new ScrollView();
        scroll.style.maxHeight = new StyleLength(maxHeight);
        parent.Add(scroll);
        return scroll.contentContainer;
    }
}
