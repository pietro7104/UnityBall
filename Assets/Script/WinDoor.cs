using UnityEngine;
using TMPro;

public class WinDoor : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] TMP_Text winText;

    void OnTriggerEnter(Collider col){
        if (col.gameObject.name == "Player"){
            winText.enabled = true;
            Player p = col.GetComponent<Player>();
            p.StartCoroutine(p.Fade(0.1f));
        }
    }
}
