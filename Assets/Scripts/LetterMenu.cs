using System.Collections;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LetterMenu : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] private SceneAsset nextScene;
#endif
    [SerializeField] private string nextSceneName;
    [SerializeField] private float loadDelay = 0.75f;
    private bool transitioning = true;
    private float timer = 5;
    public TMP_Text text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(timer > 0)
        {
            timer -= Time.deltaTime;
        }
        if(timer <= 0)
        {
            transitioning = false;
            timer = 0;
            text.enabled = true;
        }
        if (Input.anyKey && !transitioning)
        {
            StartCoroutine(LoadNextSceneAfterDelay());
            transitioning = true;
        }
    }
    private IEnumerator LoadNextSceneAfterDelay()
    {
        yield return new WaitForSecondsRealtime(loadDelay);

        if (string.IsNullOrWhiteSpace(nextSceneName))
        {
            Debug.LogWarning("GoalZone2D: Next Scene is not assigned.", this);
            yield break;
        }

        if (Time.timeScale == 0f)
        {
            Time.timeScale = 1f;
        }

        SceneManager.LoadScene(nextSceneName);
    }
}
