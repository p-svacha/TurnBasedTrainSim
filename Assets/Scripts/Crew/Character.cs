using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    public string Name { get; private set; }

    // Simulation
    public Job Job;

    // Visual
    public Tile CurrentTile;
    private GameObject SelectionIndicator;
    private const float SELECTION_INDICATOR_Y_OFFSET = 1.6f;

    public void Init(string name)
    {
        Name = name;
    }

    public void TeleportOnTile(Tile tile, Direction faceDirection)
    {
        CurrentTile = tile;
        transform.position = tile.GetWorldPosition();
        transform.rotation = HelperFunctions.GetRotation(faceDirection, offset: 180);
    }

    public void Select()
    {
        // If already selected, do nothing.
        if (SelectionIndicator != null) return;

        // Instantiate the indicator at the character's position plus an offset
        GameObject indicatorPrefab = ResourceManager.LoadPrefab("Prefabs/Misc/SelectionIndicator");
        Vector3 indicatorPosition = transform.position + new Vector3(0f, SELECTION_INDICATOR_Y_OFFSET, 0f);
        SelectionIndicator = Instantiate(indicatorPrefab, indicatorPosition, Quaternion.identity, transform);
    }

    public void Deselect()
    {
        if (SelectionIndicator != null)
        {
            Destroy(SelectionIndicator);
            SelectionIndicator = null;
        }
    }

    #region Getters

    public int Weight => Game.HUMAN_WEIGHT;

    #endregion
}
