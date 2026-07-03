using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Scritps.Editor
{
    [CustomEditor(typeof(GridGenerator))]
    public class GridEditorCustomInspector : UnityEditor.Editor
    {
        private GridGenerator _gridGenerator;
        private int _rows;
        private int _columns;
        private GridGenerator _gridContainer;

        public override VisualElement CreateInspectorGUI()
        {
            _gridGenerator = target as GridGenerator;
            var root = new VisualElement();
            var label = new Label("Grid Generator");
            /*var rowInputField = new IntegerField("Row Count");
            rowInputField.RegisterValueChangedCallback(e =>
            {
                _rows = Mathf.Max(2, e.newValue);
                rowInputField.SetValueWithoutNotify(_rows);
            });
            var colInputField = new IntegerField("Column Count");
            colInputField.RegisterValueChangedCallback(e =>
            {
                _columns = Mathf.Max(2, e.newValue);
                colInputField.SetValueWithoutNotify(_columns);
            });*/
            var prefabProperty = serializedObject.FindProperty("_obstacleGameObject");
            var rowsProperty = serializedObject.FindProperty("_rows");
            var colProperty = serializedObject.FindProperty("_columns");
            var textureProperty = serializedObject.FindProperty("_obstacleTexture");
            
            var rowPropertyField = new PropertyField(rowsProperty);
            var colPropertyField = new PropertyField(colProperty);
            var propertyField = new PropertyField(prefabProperty);
            var texturePropertyField = new PropertyField(textureProperty);
            
            propertyField.Bind(serializedObject);
            rowPropertyField.Bind(serializedObject);
            colPropertyField.Bind(serializedObject);
            texturePropertyField.Bind(serializedObject);
            
            var generateGridButton = new Button(OnClick)
            {
                text = "Generate Grid"
            };
            var clearGridButton = new Button(OnClearGrid)
            {
                text = "Clear Grid"
            };
            var container = new VisualElement();
            container.style.flexDirection = FlexDirection.Column;
            container.Add(rowPropertyField);
            container.Add(colPropertyField);
            root.Add(label);
            root.Add(container);
            root.Add(propertyField);
            root.Add(texturePropertyField);

            root.Add(clearGridButton);
            root.Add(generateGridButton);
            var SetObstacleButton = new Button(OnObstacleButton)
            {
               text = "Set Obstacle"
            };
            root.Add(SetObstacleButton);
            return root;
          
        }

        private void OnObstacleButton()
        {
           Debug.Log(Selection.activeObject.name);
           _gridGenerator.SetObstacle(Selection.activeObject);
        }

        private void OnClearGrid()
        {
            _gridGenerator.ClearGrid();
        }

        private void OnClick()
        {
            _gridGenerator.GenerateGrid(_rows,  _columns);
            
        }
    }
}