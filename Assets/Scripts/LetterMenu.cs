using System.Collections;
using HeyHeyThere.SceneTransitionsFree;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LetterMenu : MonoBehaviour
{
    //#if UNITY_EDITOR
    //    [SerializeField] private SceneAsset nextScene;
    //#endif
    //    [SerializeField] private string nextSceneName;
    //[SerializeField] private float loadDelay = 1f;
    //private bool transitioning = false;
    private float timer = 5;
    public TMP_Text text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(timer > 0 )
        {
            timer -= Time.deltaTime;
        }
        if(timer < 0)
        {
            
            timer = 0;
            text.enabled = true;
        }
        if (Input.anyKey && timer == 0)
        {
            SceneTransition.ChangeScene("Level1", "dither");
            this.enabled = false;
            //transitioning = true;

            ////SceneTransition.ChangeScene("Level1", "dither");
            //StartCoroutine(LoadNextSceneAfterDelay());

        }
    }
    //private IEnumerator LoadNextSceneAfterDelay()
    //{
    //    yield return new WaitForSecondsRealtime(loadDelay);

    //    //if (string.IsNullOrWhiteSpace(nextSceneName))
    //    //{
    //    //    Debug.LogWarning("GoalZone2D: Next Scene is not assigned.", this);
    //    //    yield break;
    //    //}

        
        
    //}
}
