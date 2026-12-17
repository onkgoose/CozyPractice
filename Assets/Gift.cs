using UnityEngine;
using TMPro;
public class Gift : MonoBehaviour
{
    [Header("sound")]
    [SerializeField] private bool playOnStart = true;

    [Tooltip("tmp object")]
    [SerializeField] private TMP_Text textObject;

    [Tooltip("text")]
    [SerializeField, TextArea] private string displayText = "";

    [Header("spawn next gift")]
    [SerializeField] private GameObject prefabToSpawn;

    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();

        if (textObject == null)
            textObject = GetComponentInChildren<TMP_Text>();
    }

    private void Start()
    {
        if (playOnStart && _audioSource != null && _audioSource.clip != null)
            _audioSource.Play();

        textObject.text = displayText;
        textObject.gameObject.SetActive(true);
    }

    private void OnMouseDown()
    {
        Kill();
    }

    public void Kill()
    {
        if (_audioSource != null)
        {
            _audioSource.Stop();
            _audioSource.clip = null;
        }

        if (prefabToSpawn != null)
            Instantiate(prefabToSpawn, Vector3.zero, Quaternion.identity);

        Destroy(gameObject);
    }
}