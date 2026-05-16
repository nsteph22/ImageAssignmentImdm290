using UnityEngine;

public class PulseE : MonoBehaviour
{
    void Update()
    {
        float size = Mathf.Sin(Time.time * 2) * 0.1f + 1;

         transform.localScale = new Vector3(size, size, size);

        transform.Rotate(0, 0, 20 * Time.deltaTime);
    }
}