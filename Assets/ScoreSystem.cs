using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreSystem : MonoBehaviour
{
    public TMP_Text textComponent;

    public GameObject balloon;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        textComponent = GetComponent<TMP_Text>();
        //InvokeRepeating(nameof(SetScore), 0f, 5.0f);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void SetScore() {
        float score = 5 - balloon.transform.localScale.x;

        textComponent.text = score.ToString();
    }
}
