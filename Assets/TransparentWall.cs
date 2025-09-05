using System.Collections.Generic;
using UnityEngine;

public class TransparentWall : MonoBehaviour
{
    public Transform player;
    public LayerMask wallLayer;
    private List<Renderer> lastHitRenderers = new List<Renderer>();
    private Dictionary<Renderer, Material[]> originalMaterials = new Dictionary<Renderer, Material[]>();
    private Dictionary<Renderer, Material[]> transparentMaterials = new Dictionary<Renderer, Material[]>();

    public float transparencyLevel = 0.05f;

    void Update()
    {
        if (Physics.Raycast(transform.position, player.position - transform.position, out RaycastHit hit,
            Vector3.Distance(transform.position, player.position), wallLayer))
        {
            // Get all renderers in the hit object and its children
            Renderer[] hitRenderers = hit.collider.GetComponentsInChildren<Renderer>();

            // Check if we hit a new object
            if (!AreRenderersSame(hitRenderers, lastHitRenderers))
            {
                ResetLastWalls(); // Restore previous walls

                lastHitRenderers = new List<Renderer>(hitRenderers);

                foreach (Renderer wallRenderer in hitRenderers)
                {
                    if (wallRenderer != null)
                    {
                        // Store original materials
                        if (!originalMaterials.ContainsKey(wallRenderer))
                        {
                            originalMaterials[wallRenderer] = wallRenderer.materials;
                            transparentMaterials[wallRenderer] = CreateTransparentMaterials(wallRenderer.materials);
                        }

                        // Apply transparent materials
                        wallRenderer.materials = transparentMaterials[wallRenderer];
                    }
                }
            }
        }
        else
        {
            ResetLastWalls();
        }
    }

    bool AreRenderersSame(Renderer[] renderers1, List<Renderer> renderers2)
    {
        if (renderers1.Length != renderers2.Count) return false;

        for (int i = 0; i < renderers1.Length; i++)
        {
            if (renderers1[i] != renderers2[i]) return false;
        }

        return true;
    }

    void ResetLastWalls()
    {
        foreach (Renderer renderer in lastHitRenderers)
        {
            if (renderer != null && originalMaterials.ContainsKey(renderer))
            {
                renderer.materials = originalMaterials[renderer];
            }
        }
        lastHitRenderers.Clear();
    }

    Material[] CreateTransparentMaterials(Material[] originalMats)
    {
        Material[] newMaterials = new Material[originalMats.Length];

        for (int i = 0; i < originalMats.Length; i++)
        {
            Material transparentMat = new Material(Shader.Find("Custom/TransparentWallShader"));
            transparentMat.CopyPropertiesFromMaterial(originalMats[i]);
            transparentMat.SetFloat("_Transparency", transparencyLevel);
            newMaterials[i] = transparentMat;
        }

        return newMaterials;
    }
}