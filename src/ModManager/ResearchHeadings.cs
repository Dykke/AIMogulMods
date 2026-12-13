using AITycoon.Runtime;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager;

internal static class ResearchHeadings
{
    private const string ElementName = "mod-research-heading";
    private const float Overhang = 120;

    public static void Draw(TechnologyGraph graph)
    {
        foreach (var planned in ResearchWriter.Headings)
        {
            if (!graph.nodes.ContainsKey(planned.TechId)) continue;
            var node = graph.nodes[planned.TechId];
            if (node.button == null || node.label == null) continue;
            var heading = Find(node.button) ?? Add(node.button, node.label, planned.Name);
            var name = node.label;
            heading.style.display = string.IsNullOrEmpty(name.text) ? new StyleEnum<DisplayStyle>(DisplayStyle.None) : name.style.display;
            heading.style.visibility = name.style.visibility;
            heading.style.opacity = name.style.opacity;
        }
    }

    private static VisualElement? Find(VisualElement button)
    {
        for (var i = 0; i < button.childCount; i++)
        {
            if (button.ElementAt(i).name == ElementName) return button.ElementAt(i);
        }
        return null;
    }

    private static VisualElement Add(VisualElement button, Label like, string text)
    {
        var heading = new Label(text) { name = ElementName, pickingMode = PickingMode.Ignore };
        var classes = new Il2CppSystem.Collections.Generic.List<string>(like.GetClasses());
        for (var i = 0; i < classes.Count; i++) heading.AddToClassList(classes[i]);
        heading.style.position = Position.Absolute;
        heading.style.bottom = Length.Percent(100);
        heading.style.left = -Overhang;
        heading.style.right = -Overhang;
        button.Add(heading);
        return heading;
    }
}
