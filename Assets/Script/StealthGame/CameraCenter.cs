using UnityEngine;

public class CameraCenter : MonoBehaviour
{
    public void CenterCameraOnMap(int rows, int cols)
    {
        float centerX = (rows - 1) / 2.0f;
        float centerY = (cols - 1) / 2.0f;

        transform.position = new Vector3(centerX, centerY, transform.position.z);

        Camera cam = GetComponent<Camera>();
        if (cam != null)
        {
            cam.orthographicSize = Mathf.Max(rows, cols) / 2.0f + 1.0f;
        }
    }
}
