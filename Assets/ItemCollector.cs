
using UnityEngine;
using UnityEngine.UI;

public class ItemCollector : MonoBehaviour
{
    public int itemCount = 0;
    public int targetCount = 5;

    public Text itemText;
    public Text finishText;

    private bool missionCompleted = false;
    private Vector3 lastPosition;

    void Start()
    {
        itemText.text = "TOY: 0/5";
        finishText.text = "";
    }

    void Update()
    {
        if (missionCompleted)
        {
            if (Vector3.Distance(transform.position, lastPosition) > 0.05f)
            {
                finishText.text = "";
                missionCompleted = false;
            }
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Item"))
        {
            GameObject collectedItem = hit.gameObject;

            if (!collectedItem.activeSelf)
                return;

            collectedItem.SetActive(false);

            itemCount++;

            itemText.text = "TOY: " + itemCount + "/" + targetCount;

            if (itemCount >= targetCount)
            {
                missionCompleted = true;
                finishText.text = "THE JOB İS DONE";
                lastPosition = transform.position;
            }

            Destroy(collectedItem);
        }
    }
}
