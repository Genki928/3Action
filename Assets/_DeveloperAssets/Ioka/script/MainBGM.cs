using UnityEngine;

public class MainBGM : MonoBehaviour
{
    [Header("BGM")]
    [SerializeField] AudioClip mainBGM;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SoundManager.Instance.PlayBGM(mainBGM);
    }
}
