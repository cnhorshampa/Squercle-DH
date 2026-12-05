using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayLVLUp : MonoBehaviour
{
    public static PlayLVLUp instance;
    private void Awake() {
        if (instance == null)
            instance = this;
        else
            Destroy(instance);
    }
    public void Play() {
        GetComponent<AudioSource>().Play();
    }
}


