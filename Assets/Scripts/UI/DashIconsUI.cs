using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Shows one HUD icon per dash charge the player currently has.
/// </summary>
public class DashIconsUI : MonoBehaviour
{
    [Tooltip("Spawned under this object if the player's max charges exceed the existing icons")]
    [SerializeField] GameObject dashIconPrefab;

    List<GameObject> icons = new List<GameObject>();

    void Awake()
    {
        foreach (Transform child in transform)
            icons.Add(child.gameObject);
    }

    void OnEnable()
    {
        PlayerMovement.OnDashChargesChanged += UpdateIcons;
    }

    void OnDisable()
    {
        PlayerMovement.OnDashChargesChanged -= UpdateIcons;
    }

    void UpdateIcons(int current, int max)
    {
        while (dashIconPrefab != null && icons.Count < max)
            icons.Add(Instantiate(dashIconPrefab, transform));

        for (int i = 0; i < icons.Count; i++)
            icons[i].SetActive(i < current);
    }
}
