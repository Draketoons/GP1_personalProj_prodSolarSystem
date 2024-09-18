using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

[CustomEditor(typeof(Planet))]
public class PlanetEditor : Editor
{
    Planet planet;
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        DrawSettings(planet.shapeSettings, planet.OnShapeSettingsUpdated);
        DrawSettings(planet.colorSettings, planet.onColorSettingsUpdated);
    }

    void DrawSettings(Object settings, System.Action settingsUpdated)
    {
        using (var check = new EditorGUI.ChangeCheckScope())
        {
            EditorGUILayout.InspectorTitlebar(true, settings);
            Editor editor = CreateEditor(settings);
            editor.OnInspectorGUI();

            if (check.changed)
            {
                if (settingsUpdated != null)
                {
                    settingsUpdated();
                } 
            }
        }
    }

    private void OnEnable()
    {
        planet = (Planet)target;
    }
}
