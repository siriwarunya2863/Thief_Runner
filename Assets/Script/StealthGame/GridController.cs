using UnityEngine;

public class GridController : MonoBehaviour
{
    public void ToggleAllLasers()
    {
        GameObject[] lasers = GameObject.FindGameObjectsWithTag("Laser");

        foreach (GameObject obj in lasers)
        {
            Laser laserScript = obj.GetComponent<Laser>();

            if (laserScript != null)
            {
                laserScript.Toggle();
            }
        }
    }
}