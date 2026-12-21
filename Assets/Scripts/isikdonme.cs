using UnityEngine;

public class isikdonme : MonoBehaviour

{
    public float hiz = 40f;

    void Update()
    {
        transform.Rotate(0, hiz * Time.deltaTime, 0);
    }
}
