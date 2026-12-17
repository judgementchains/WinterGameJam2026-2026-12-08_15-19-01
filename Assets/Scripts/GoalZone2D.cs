using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using HeyHeyThere.SceneTransitionsFree;

#if UNITY_EDITOR
using UnityEditor;
#endif

[RequireComponent(typeof(Collider2D))]
public class GoalZone2D : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] private SceneAsset nextScene;
#endif
    [SerializeField] private string nextSceneName;
    [SerializeField] private float loadDelay = 0.75f;
    [SerializeField] private bool disableCharacterOnReach = false;

    public static bool _isTriggered;
    public GameObject particles;
    //private ElfPlayerController elf;
    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }
    private void Start()
    {
        _isTriggered = false;
        //elf = GameObject.FindGameObjectWithTag("Player").GetComponent<ElfPlayerController>();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (nextScene != null)
        {
            string scenePath = AssetDatabase.GetAssetPath(nextScene);
            nextSceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
        }
    }
#endif

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isTriggered) return;

        Transform characterRoot = GetCharacterRoot(other);
        if (characterRoot == null) return;

        if (disableCharacterOnReach)
        {
            characterRoot.gameObject.SetActive(false);
        }
        DeathZone2D._isRestarting = true;
        _isTriggered = true;
        if (particles != null)
        {
            particles.SetActive(true);
        }
        
        //if(elf != null)
        //{
        //    elf.gameObject.GetComponent<PlatformerMotor2D>().SetHorizontalMove(0f);
        //    elf.enabled = false;
        //}
        StartCoroutine(LoadNextSceneAfterDelay());
    }

    private Transform GetCharacterRoot(Collider2D col)
    {
        PlatformerMotor2D motor = col.GetComponentInParent<PlatformerMotor2D>();
        if (motor != null) return motor.transform;

        ElfPlayerController elf = col.GetComponentInParent<ElfPlayerController>();
        if (elf != null) return elf.transform;

        SantaCommandReceiver santa = col.GetComponentInParent<SantaCommandReceiver>();
        if (santa != null) return santa.transform;

        if (col.CompareTag("Player") || col.CompareTag("Santa"))
        {
            return col.transform.root;
        }

        return null;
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

        SceneTransition.ChangeScene(nextSceneName, "dither");
    }
}