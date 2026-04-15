using System;
using System.Collections;
using UnityEngine;

public class HiddenPlatform : MonoBehaviour
{
    [SerializeField] private float hidingTime = 1f;
    private Coroutine _hidingCoroutine;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("HiddenPlatform") && _hidingCoroutine == null)
        {
            _hidingCoroutine = StartCoroutine(Hide(other.gameObject));
        }
    }

    private IEnumerator Hide(GameObject hiddenPlatform)
    {
        yield return new WaitForSeconds(hidingTime);
        hiddenPlatform.SetActive(false);
        _hidingCoroutine = null;
    }
}