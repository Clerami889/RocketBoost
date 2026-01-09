using UnityEngine;

public class GravitySettings : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] float x;
    [SerializeField] float y;
    [SerializeField] float z;

    void Start()
    {
        Physics.gravity = new Vector3(x, y, z);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
