using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource screwCollectAS;
    public AudioSource screwDeliverAS;

    public void PlayScrewCollectSound()
    {
        screwCollectAS.Play();
    }
    public void PlayScrewDeliverSound()
    {
        screwDeliverAS.Play();
    }
}
