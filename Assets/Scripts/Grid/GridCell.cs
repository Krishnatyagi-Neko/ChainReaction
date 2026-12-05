
using System.Collections.Generic;
using UnityEngine;
using System.Collections.Generic;

public class GridCell : MonoBehaviour
{
    public int X { get; private set; }
    public int Y { get; private set; }

    public int OrbCount { get; private set; }
    public int OwnerId { get; private set; } = -1;

    [Header("Orb Settings")]
    [SerializeField] private GameObject orbPrefab;

    private readonly List<Transform> orbVisuals = new();

    public void Initialize(int x, int y)
    {
        X = x;
        Y = y;

        OrbCount = 0;
        OwnerId = -1;

        gameObject.name = $"Cell_{x}_{y}";
    }

    
    public bool AddOrb(int playerId, Color playerColor)
    {
        // Reject placement in an opponent's cell.
        if (OwnerId != -1 && OwnerId != playerId)
            return false;

        if (orbPrefab == null)
        {
            Debug.LogError("Orb Prefab is missing!");
            return false;
        }

        // Claim the cell.
        OwnerId = playerId;

        // Update gameplay data.
        OrbCount++;

        // Create the visual representation.
        CreateOrbVisual(playerColor);

        // Arrange the orbs.
        ArrangeOrbs();

        return true;
    }


    private void CreateOrbVisual(Color color)
    {
        GameObject orb = Instantiate(orbPrefab, transform);

        orb.transform.localPosition = Vector3.zero;
        orb.transform.localScale = orbPrefab.transform.localScale;

        SpriteRenderer sprite = orb.GetComponent<SpriteRenderer>();

        if (sprite != null)
            sprite.color = color;

        orbVisuals.Add(orb.transform);
    }

    private void ArrangeOrbs()
    {
        int count = orbVisuals.Count;

        if (count == 0)
            return;

        float offset = 0.18f;

        Vector3[] positions =
        {
            Vector3.zero,
            new Vector3(-offset, 0, 0),
            new Vector3(offset, 0, 0),
            new Vector3(0, offset, 0),
            new Vector3(0, -offset, 0)
        };

        for (int i = 0; i < count; i++)
        {
            orbVisuals[i].localPosition =
                positions[i % positions.Length];
        }
    }

    public void OnSelected()
    {
        Debug.Log(
            $"Cell ({X},{Y}) | Orbs: {OrbCount} | Owner: {OwnerId}"
        );
    }
}
