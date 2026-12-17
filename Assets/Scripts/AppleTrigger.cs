using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AppleTrigger : MonoBehaviour
{
    AudioSource m_AudioSource;
    private bool isCollected = false;

    private void Start()
    {
        m_AudioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isCollected && collision.CompareTag("Player"))
        {
            isCollected = true;

            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.AddPoint(1);
            }

            if (m_AudioSource != null)
            {
                m_AudioSource.Play();
            }

            StartCoroutine("Delay");
        }
    }

    IEnumerator Delay()
    {
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);
    }
}