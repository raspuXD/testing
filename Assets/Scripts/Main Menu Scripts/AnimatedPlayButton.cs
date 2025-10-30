using System.Collections;
using UnityEngine;

public class AnimatedPlayButton : MonoBehaviour
{
    SceneHandler theSceneChanger;
    bool hasStarted = false;
    public GameObject theObjectToActiavrte;
    public AnimationClip theAnimationClip;

    public void PlayLOL(string name)
    {
        if(!hasStarted)
        {
            hasStarted = true;  
            theObjectToActiavrte.SetActive(true);
            StartCoroutine(WaitLol(name));
        }

    }

    IEnumerator WaitLol(string name)
    {
        yield return new WaitForSeconds(theAnimationClip.length);
        theSceneChanger = FindFirstObjectByType<SceneHandler>();
        theSceneChanger.LoadSceneNamed(name);
    }
}
