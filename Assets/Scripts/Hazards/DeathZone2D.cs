using System.Collections;
using HeyHeyThere.SceneTransitionsFree;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class DeathZone2D : MonoBehaviour
{
    [SerializeField] private float restartDelay = 0.75f;
    [SerializeField] private bool disableCharacterOnDeath = false;

    public static bool _isRestarting;
    public Animator Santa;
    public GameObject particles;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }
    private void Start()
    {
        _isRestarting = false;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isRestarting) return;

        Transform characterRoot = GetCharacterRoot(other);
        if (characterRoot == null) return;
        if (Santa != null)
        {
            Santa.SetTrigger("Dead");
        }
        if (disableCharacterOnDeath)
        {
            Instantiate(particles, characterRoot.transform.position, characterRoot.transform.rotation);
            characterRoot.gameObject.SetActive(false);
        }
        characterRoot.gameObject.GetComponent<PlatformerMotor2D>().SetHorizontalMove(0f);
        //characterRoot.gameObject.GetComponent<PlatformerMotor2D>().enabled = false;
        _isRestarting = true;
        GoalZone2D._isTriggered = true;

        //Time.timeScale = 0f;
        StartCoroutine(RestartLevelAfterDelay());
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

    private IEnumerator RestartLevelAfterDelay()
    {
        yield return new WaitForSecondsRealtime(restartDelay);
        Time.timeScale = 1f;
        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        SceneTransition.ChangeScene(SceneManager.GetActiveScene().name, "dither");
    }

    private void OnDestroy()
    {
        // Safety restore in case the object is destroyed while paused
        if (Time.timeScale == 0f)
        {
            Time.timeScale = 1f;
        }
    }
}