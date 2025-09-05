using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class EnemyOutlineToggle : MonoBehaviour
{
    public List<string> enemyTags = new List<string> { "Enemy", "Boss", "Alien" }; // List of tags you want to highlight
    public Material outlineMaterial; // The material that will be used for the outline
    private Dictionary<GameObject, Material[]> originalMaterials = new Dictionary<GameObject, Material[]>(); // Store original materials
    private bool isOutlineEnabled = false;

    // This method will be triggered by the button
    public void ToggleOutline()
    {
        isOutlineEnabled = !isOutlineEnabled; // Toggle outline state

        // Find all enemies with any of the specified tags
        foreach (string tag in enemyTags)
        {
            // Find all GameObjects with this tag
            GameObject[] taggedEnemies = GameObject.FindGameObjectsWithTag(tag);
            
            foreach (GameObject enemy in taggedEnemies)
            {
                // Get the Renderer of each enemy
                Renderer enemyRenderer = enemy.GetComponent<Renderer>();
                if (enemyRenderer != null)
                {
                    if (isOutlineEnabled)
                    {
                        // Store the original materials if they haven't been stored yet
                        if (!originalMaterials.ContainsKey(enemy))
                        {
                            originalMaterials[enemy] = enemyRenderer.materials;
                        }

                        // Add the outline material to the enemy's materials
                        Material[] newMaterials = new Material[enemyRenderer.materials.Length + 1];
                        enemyRenderer.materials.CopyTo(newMaterials, 0);
                        newMaterials[newMaterials.Length - 1] = outlineMaterial;
                        enemyRenderer.materials = newMaterials;
                        Debug.Log("Found enemy: " + enemyRenderer.name);
                    }
                    else
                    {
                        // Restore original materials when turning off the outline
                        if (originalMaterials.ContainsKey(enemy))
                        {
                            enemyRenderer.materials = originalMaterials[enemy];
                        }
                    }
                }
            }
        }
    }

}