using UnityEngine;
using UnityEditor;

public class CenterMeshTool
{
    [MenuItem("Tools/Center Selected Mesh")]
    static void CenterSelectedMesh()
    {
        Mesh sourceMesh = Selection.activeObject as Mesh;
        if (sourceMesh == null)
        {
            Debug.LogError("Please select a Mesh asset (the grid icon inside your 3D model) in the Project window first!");
            return;
        }

        Mesh newMesh = Object.Instantiate(sourceMesh);
        newMesh.name = sourceMesh.name + "_Centered";

        Vector3[] vertices = newMesh.vertices;
        Vector3 offset = newMesh.bounds.center;

        // 1. Center vertices and flip X-axis to convert glTF right-handedness to Unity left-handedness
        for (int i = 0; i < vertices.Length; i++)
        {
            vertices[i] -= offset;
            vertices[i].x = -vertices[i].x;
        }
        newMesh.vertices = vertices;

        // 2. Reverse triangle winding order so faces aren't inside-out after flipping X
        for (int sub = 0; sub < newMesh.subMeshCount; sub++)
        {
            int[] triangles = newMesh.GetTriangles(sub);
            for (int i = 0; i < triangles.Length; i += 3)
            {
                int temp = triangles[i];
                triangles[i] = triangles[i + 1];
                triangles[i + 1] = temp;
            }
            newMesh.SetTriangles(triangles, sub);
        }

        newMesh.RecalculateBounds();
        newMesh.RecalculateNormals();

        string path = "Assets/" + newMesh.name + ".asset";
        AssetDatabase.CreateAsset(newMesh, path);
        AssetDatabase.SaveAssets();

        Debug.Log("Created centered & un-mirrored mesh at: " + path);
        EditorGUIUtility.PingObject(newMesh);
    }
}