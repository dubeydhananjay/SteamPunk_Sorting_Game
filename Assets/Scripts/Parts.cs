using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class Parts : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public PartsTypes.Types types;

    private Vector3 destination;
    private bool isCorrectBin;
    private bool isDragged;
    private bool isTap;

    private float scaleDownDuration = 0.5f;
    private Vector3 dragStartPos;
    private float dragStartTime;
    private float dragDistanceThreshold = 0.1f;
    private float dragTimeThreshold = 0.2f;
    public bool IsDragged => isDragged;

    public void SetDestination(Vector3 endPoint)
    {
        destination = endPoint;
    }

    void Update()
    {
        if (isDragged) return;

        transform.position = Vector3.MoveTowards(transform.position, destination, SpeedManager.Instance.speed * Time.deltaTime);

        if (transform.position.x >= destination.x)
        {
            Destroy(gameObject);
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragged = true;
        isTap = true;
        dragStartPos = transform.position;
        dragStartTime = Time.time;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (Vector3.Distance(dragStartPos, transform.position) > dragDistanceThreshold)
        {
            isTap = false;
        }

        Vector3 pos = ConveyorManager.mainCamera.ScreenToWorldPoint(new Vector3(eventData.position.x, eventData.position.y, ConveyorManager.mainCamera.WorldToScreenPoint(transform.position).z));
        pos.z = 0;
        transform.position = pos;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragged = false;
        if (isTap && (Time.time - dragStartTime < dragTimeThreshold))
            return;
        StartCoroutine(ScaleDownAndDestroy());
        
    }

    private IEnumerator ScaleDownAndDestroy()
    {
        Vector3 initialScale = transform.localScale;
        float timeElapsed = 0f;

        while (timeElapsed < scaleDownDuration)
        {
            timeElapsed += Time.deltaTime;
            float scaleProgress = 1 - (timeElapsed / scaleDownDuration);
            transform.localScale = initialScale * scaleProgress;
            yield return null;
        }

        transform.localScale = Vector3.zero;
        Destroy(gameObject);
    }
}
