using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class GiftOpen : MonoBehaviour
{
    [Header("object to spawn")]
    [SerializeField] private GameObject objectToSpawn;

    [Header("spawn point")]
    [SerializeField] private Transform spawnPoint;

    [Header("sound")]
    [SerializeField] private AudioClip clickSound;

    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        if (_audioSource != null)
        {
            _audioSource.playOnAwake = false;
            _audioSource.Stop();
        }
    }

    private void OnMouseDown()
    {
        PlaySound();
        KillOneChild();
    }

    private void PlaySound()
    {
        if (clickSound == null) return;

        var go = new GameObject("ClickSound");
        go.transform.position = transform.position;
        var src = go.AddComponent<AudioSource>();
        src.clip = clickSound;
        src.spatialBlend = 0f;
        src.Play();
        Destroy(go, clickSound.length + 0.1f);
    }

    public void KillOneChild()
    {
        if (transform.childCount > 0)
        {
            Transform child = transform.GetChild(transform.childCount - 1);
            Destroy(child.gameObject);
            return;
        }
        Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
        Quaternion rot = spawnPoint != null ? spawnPoint.rotation : transform.rotation;

        if (objectToSpawn != null)
            Instantiate(objectToSpawn, pos, rot);

        Destroy(gameObject);
    }
}