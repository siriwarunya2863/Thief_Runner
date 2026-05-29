using UnityEngine;

public class Laser : MonoBehaviour
{
    public bool isActive = true;

    private SpriteRenderer sr;
    private BoxCollider2D bc;

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        bc = GetComponentInChildren<BoxCollider2D>();

        UpdateLaserState();
    }

    public void Toggle()
    {
        isActive = !isActive;

        UpdateLaserState();
    }

    private void UpdateLaserState()
    {
        if (sr != null)
            sr.enabled = isActive;

        if (bc != null)
            bc.enabled = isActive;
    }
}