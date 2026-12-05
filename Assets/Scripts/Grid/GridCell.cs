
using System.Collections.Generic;
using UnityEngine;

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
        // Cannot place an orb in another player's cell.
        if (OwnerId != -1 && OwnerId != playerId)
            return false;

        // Claim an empty cell.
        OwnerId = playerId;

        OrbCount++;

        CreateOrbVisual(playerColor);

        ArrangeOrbs();

        return true;
    }

    private void CreateOrbVisual(Color color)
    {
        if (orbPrefab == null)
        {
            Debug.LogError("Orb Prefab is missing!");
            return;
        }

        GameObject orb = Instantiate(
            orbPrefab,
            transform
        );

        orb.transform.localPosition = Vector3.zero;
        orb.transform.localScale = Vector3.one;

        SpriteRenderer sprite =
            orb.GetComponent<SpriteRenderer>();

        if (sprite != null)
            sprite.color = color;

        orbVisuals.Add(orb.transform);
    }

    private void ArrangeOrbs()
    {
        int visualCount = orbVisuals.Count;

        if (visualCount == 0)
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

        for (int i = 0; i < visualCount; i++)
        {
            // Four-position layout, repeated if necessary.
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
