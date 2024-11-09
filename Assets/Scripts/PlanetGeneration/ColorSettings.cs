using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu()]
public class ColorSettings : ScriptableObject
{
    public string DataID = "";
    public Material planetMaterial;
    public Gradient gradient;
}
