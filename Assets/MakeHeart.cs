using UnityEngine;

public class MakeaHeart : MonoBehaviour
{
    public int amount = 80;
     public Material HeartMatt;

    void Start()
    {
        MakeHeart();
    }

    void MakeHeart()
    {
        for (int i = 0; i < amount; i++)
        {
            float t = i * 0.1f;
             float x = 16 * Mathf.Sin(t) * Mathf.Sin(t) * Mathf.Sin(t);
             float y = 13 * Mathf.Cos(t)
                    - 5 * Mathf.Cos(2 * t)
                    - 2 * Mathf.Cos(3 * t)
                    - Mathf.Cos(4 * t);

            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);

            obj.transform.position = new Vector3(x * 0.2f, y * 0.2f, 0);

            obj.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);

             obj.GetComponent<Renderer>().material = HeartMatt;

            obj.AddComponent<PulseE>();
        }
  
    }
}
