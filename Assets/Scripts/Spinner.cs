using System.Numerics;
using UnityEngine;

public class Spinner : MonoBehaviour

{
    [SerializeField] float speed;



    void Update()
    {
        Spin();
    }

    void Spin()
    {
        transform.Rotate(0, Time.time * speed * 0.05f, 0);
    }
}