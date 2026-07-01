using UnityEditor;
using UnityEditor.Overlays;
using UnityEngine.UIElements;

namespace Editor
{
    [Overlay(typeof(SceneView), "TestOverlay")]
    public class TestOverlay : Overlay
    {
        public override VisualElement CreatePanelContent()
        {
            var root = new VisualElement();
            var titleLabel = new Label(text: "Test");
            root.Add(titleLabel);
            return root;
        }
    
    }
}
