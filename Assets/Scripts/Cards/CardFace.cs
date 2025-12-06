using UnityEngine;

public class CardFace : MonoBehaviour
{
    public GameObject target;

    public float rotationSpeed;
    public float rotationAmount;
    public float moveSpeed;
    public float scaleSpeed;
    public float grabScale;

    Vector3 rotation;
    Vector3 movement;
    Vector3 scale;
    Vector3 grabScaleVector;
    Vector3 defaultScaleVector;

    private float randomRot;

    private void Start()
    {
        randomRot = Random.Range(-rotationAmount, rotationAmount);
        grabScaleVector = Vector3.one * grabScale;
        defaultScaleVector = scale = transform.localScale;
    }

    public void Grab()
    {
        scale = grabScaleVector;
        transform.SetAsLastSibling();
    }

    public void Place()
    {
        scale = defaultScaleVector;
        transform.SetAsLastSibling();
    }

    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, target.transform.position, Time.deltaTime * moveSpeed);
        transform.localScale = Vector3.Lerp(transform.localScale, scale, Time.deltaTime * scaleSpeed);

        if (!target.GetComponent<Card>().Played)
        {   
            Vector3 pos = (transform.position - target.transform.position);
            Vector3 movementRotation;
            
            movement = Vector3.Lerp(movement, pos, Time.deltaTime);
            
            if (target.GetComponent<Card>().IsDragging)
                movementRotation = movement;
            else
                movementRotation = movement;
            
            rotation = Vector3.Lerp(rotation, movementRotation, rotationSpeed * Time.deltaTime);
            
            transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, Mathf.Clamp(movementRotation.x, -rotationAmount, rotationAmount));
        }
        else
        {
            transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, randomRot);
        }
    }
}
