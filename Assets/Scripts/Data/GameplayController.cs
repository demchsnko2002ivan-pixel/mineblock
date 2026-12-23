using System.Collections.Generic;
using UnityEngine;

public class GameplayController : MonoBehaviour
{
    public static GameplayController Instance { get; private set; }

    [Header("Outline Settings")]
    [SerializeField] private Material outlineMaterial;

    public Material OutlineMaterial => outlineMaterial;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetOutlineMaterial(Material material)
    {
        outlineMaterial = material;
    }
    /// <summary>
    /// Ensures the configured outline material is placed as the second material (index 1)
    /// on the given MeshRenderer without duplicating it.
    /// </summary>
    public bool AddOutlineMaterialAsSecond(MeshRenderer renderer)
    {
        if (renderer == null || outlineMaterial == null)
            return false;

        Material[] materials = renderer.sharedMaterials;

        if (materials.Length >= 2 && materials[1] == outlineMaterial)
            return true;

        var updated = new List<Material>(materials.Length + 1);

        if (materials.Length == 0)
        {
            updated.Add(null);
            updated.Add(outlineMaterial);
        }
        else if (materials.Length == 1)
        {
            updated.Add(materials[0]);
            updated.Add(outlineMaterial);
        }
        else
        {
            // Remove existing occurrences of outlineMaterial after index 0 to avoid duplicates
            updated.Add(materials[0]);
            updated.Add(outlineMaterial);

            for (int i = 1; i < materials.Length; i++)
            {
                if (materials[i] != outlineMaterial)
                    updated.Add(materials[i]);
            }
        }

        renderer.sharedMaterials = updated.ToArray();
        return true;
    }

    /// <summary>
    /// Applies the outline material as the second material on a GameObject
    /// and optionally all of its child MeshRenderers.
    /// </summary>
    public void AddOutlineMaterialAsSecondToHierarchy(GameObject target, bool includeChildren = true)
    {
        if (target == null || outlineMaterial == null)
            return;

        if (includeChildren)
        {
            MeshRenderer[] renderers = target.GetComponentsInChildren<MeshRenderer>(true);
            foreach (MeshRenderer renderer in renderers)
            {
                AddOutlineMaterialAsSecond(renderer);
            }
        }
        else if (target.TryGetComponent(out MeshRenderer renderer))
        {
            AddOutlineMaterialAsSecond(renderer);
        }
    }

    /// <summary>
    /// Removes the outline material from a MeshRenderer if present.
    /// </summary>
    public void RemoveOutlineMaterial(MeshRenderer renderer)
    {
        if (renderer == null || outlineMaterial == null)
            return;

        Material[] materials = renderer.sharedMaterials;
        var updated = new List<Material>(materials.Length);

        foreach (Material mat in materials)
        {
            if (mat != outlineMaterial)
                updated.Add(mat);
        }

        if (updated.Count != materials.Length)
            renderer.sharedMaterials = updated.ToArray();
    }

}
