
using UnityEngine;
using System.Collections;

public class IntroManager : MonoBehaviour
{
    public Animator introAnimator;
    public GameObject introPanel;

    void Start()
    {
        StartCoroutine(FinishIntro());
    }

    IEnumerator FinishIntro()
    {
        yield return new WaitForSeconds(
            introAnimator.GetCurrentAnimatorStateInfo(0).length
        );

        introPanel.SetActive(false);
    }
}
