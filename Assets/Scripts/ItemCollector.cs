using UnityEngine;
using TMPro;
using System.Collections;

public class ItemCollector : MonoBehaviour
{
    public int itemCount = 0;
    public int targetCount = 5;

    public TMP_Text itemText;
    public TMP_Text finishText;

    public AudioClip collectSound;

    private Coroutine messageCoroutine;

    void Start()
    {
        itemText.text = "TOY: 0/5";
        finishText.text = "";
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Item"))
        {
            GameObject toy = hit.gameObject;

            if (!toy.activeSelf) return;

            toy.SetActive(false);
            itemCount++;

            AudioSource.PlayClipAtPoint(collectSound, Camera.main.transform.position);

            itemText.text = "TOY: " + itemCount + "/" + targetCount;

            if (messageCoroutine != null)
                StopCoroutine(messageCoroutine);

            if (itemCount >= targetCount)
            {
                finishText.text = "THE JOB IS DONE!";
            }
            else
            {
                messageCoroutine = StartCoroutine(ShowMessage());
            }

            Destroy(toy);
        }
    }

    IEnumerator ShowMessage()
    {
        finishText.text = "TOY COLLECTED!";
        yield return new WaitForSeconds(2f);
        finishText.text = "";
        messageCoroutine = null;
    }
}