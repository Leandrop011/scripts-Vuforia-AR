using UnityEditor;
using UnityEngine;

// Crea (o reutiliza) los materiales URP del juego en Assets/Materials.
public static class ConstructorMateriales
{
    const string Carpeta = "Assets/Materials";

    public static Material Obtener(string nombre, Color color, float suavidad = 0.2f)
    {
        if (!AssetDatabase.IsValidFolder(Carpeta))
            AssetDatabase.CreateFolder("Assets", "Materials");

        string ruta = Carpeta + "/" + nombre + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, ruta);
        }

        material.SetColor("_BaseColor", color);
        material.SetFloat("_Smoothness", suavidad);
        EditorUtility.SetDirty(material);
        return material;
    }
}
