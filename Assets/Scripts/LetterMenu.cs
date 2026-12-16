using System.Collections;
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
    private bool transitioning;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.anyKey)
        {
            StartCoroutine(LoadNextSceneAfterDelay());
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
