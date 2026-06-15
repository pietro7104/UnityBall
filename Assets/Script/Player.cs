using UnityEngine;
using System.Collections;
using TMPro;

public class Player : MonoBehaviour
{
    Vector3 input;
    Rigidbody rb;
    Renderer rend;

    bool fading; 
    [SerializeField] float acceleration = 5;
    [SerializeField] TMP_Text gameOverText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameOverText.enabled = false;
        rb = GetComponent<Rigidbody>(); 
        rend = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W)) input.z = -1;
        else if (Input.GetKey(KeyCode.S)) input.z = 1;
        else input.z = 0;

        if (Input.GetKey(KeyCode.D)) input.x = -1;
        else if (Input.GetKey(KeyCode.A)) input.x = 1;
        else input.x = 0;
    }

    void FixedUpdate(){
        rb.AddForce(input * acceleration * Time.fixedDeltaTime, ForceMode.Acceleration);

        if (transform.position.y < -0.1) Die();
    }

    void Die(){
        if (fading) return;
        Time.timeScale = 0;
        gameOverText.enabled = true;
    }


    public IEnumerator Fade(float duration) {
        
        for (float t = 0f; t <= duration; t += Time.deltaTime) {
            float normalizedTime = t/duration;
            //right here, you can now use normalizedTime as the third parameter in any Lerp from start to end
            Color c = rend.material.color;
            c.a = 1 - normalizedTime;
            rend.material.color = c;
            //Debug.Log(c.a);
            yield return null;
        }

        Color c1 = rend.material.color;
        c1.a = 0; //without this, the value will end at something like 0.9992367
        rend.material.color = c1;
        Time.timeScale = 0;
    }

}
