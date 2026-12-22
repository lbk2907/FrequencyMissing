using System.Collections;
using UnityEngine;

public class Playlist : MonoBehaviour
{
    public AudioClip[] audioClips;
    public bool loopList;

    // 0xcd9d18, MoveNext 0xcd9db8
    private IEnumerator Start()
    {
        int i = 0;
        while (true)
        {
            GetComponent<AudioSource>().clip = audioClips[i];
            GetComponent<AudioSource>().Play();
            yield return new WaitForSeconds(audioClips[i].length);
            i++;
            if (i >= audioClips.Length)
            {
                if (!loopList)
                {
                    break;
                }
                i = 0;
            }
        }
    }
}
