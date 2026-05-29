using UnityEngine;

public class PoliceVision : MonoBehaviour
{
    public float timeBetweenMoves = 0.5f;
    private int currentRotation = 0;

    public void InitializeVision(float speed)
    {
        timeBetweenMoves = speed;

        StopAllCoroutines();
        StartCoroutine(RotateVision());
    }

    System.Collections.IEnumerator RotateVision()
    {
        while (true)
        {
            yield return new WaitForSeconds(timeBetweenMoves);

            currentRotation = (currentRotation + 1) % 4;
            transform.localRotation = Quaternion.Euler(0, 0, -currentRotation * 90);
        }
    }

    // =========================
    // DEBUG COLLISION CHECK
    // =========================
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("TRIGGER HIT: " + collision.name);

        if (collision.CompareTag("Player"))
        {
            Debug.Log("PLAYER DETECTED BY VISION");

            if (Solution.StealthManager.instance != null)
            {
                Solution.StealthManager.instance.HandlePlayerCaught();
            }

            OOPPlayer player = collision.GetComponent<OOPPlayer>();
            if (player != null)
            {
                player.ForceDie();
            }
        }
    }
}