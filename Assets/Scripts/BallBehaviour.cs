using UnityEngine;

public class BallBehaviour : MonoBehaviour
{
    private AudioSource ballTouch;
    private int ballCollideCount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ballTouch = GetComponent<AudioSource>();
        ballCollideCount = 0;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (ballCollideCount >= 1)
        {
            ballTouch.Play();
        }
        ballCollideCount++;
    }
}
