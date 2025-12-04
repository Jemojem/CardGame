using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class Card : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public bool IsDragging;
    public bool CanDrag;
    public bool Played;

    public bool BelongToPlayer;

    private bool infoIsVisible;

    public bool InfoIsVisible
    {
        get => infoIsVisible;
        set
        {
            infoIsVisible = value;
            OnInfoIsVisibleChanged.Invoke(value);
        }
    }

    public bool CanBePlaced;

    Canvas canvas;
    public CardsManager cardsManager;
    public CardData data;

    public UnityEvent OnPick;
    public UnityEvent OnPlace;
    public UnityEvent OnPlayed;
    public UnityEvent<bool> OnInfoIsVisibleChanged;

    private void Start()
    {
        canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
        cardsManager = GameObject.Find("CardsManager").GetComponent<CardsManager>();
        CanDrag = true;
        CanBePlaced = true;
    }

    public void SetPlace(Transform place)
    {
        transform.parent.SetParent(place, false);
        transform.parent.localPosition = Vector3.zero;

        OnPlace.Invoke();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (CanDrag && BelongToPlayer)
        {
            OnPick.Invoke();

            cardsManager.SelectedCard = gameObject;

            IsDragging = true;

            //cardsManager.GetComponent<AudioSource>().Play();
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (CanDrag && BelongToPlayer)
        {
            Vector2 position;
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)canvas.transform, Input.mousePosition, canvas.worldCamera, out position);
            transform.position = canvas.transform.TransformPoint(position);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!BelongToPlayer)
            return;

        OnPlace.Invoke();
        if (cardsManager.HoveringMenu != null && CanBePlaced)
        {
            if (cardsManager.HoveringMenu.name.Contains("Table"))
            {
                var tableManager = cardsManager.HoveringMenu.GetComponent<TableManager>();
                if (!tableManager.TryPlaceCard(this))
                {
                    ReturnBack();
                }
                else
                {
                    CanDrag = false;
                    Played = true;
                    OnPlayed.Invoke();
                    cardsManager.SelectedCard = null;

                    transform.parent.position = cardsManager.HoveringMenu.transform.position;
                    transform.parent.SetParent(cardsManager.HoveringMenu.transform);
                    transform.parent.SetSiblingIndex(cardsManager.HoveringMenu.transform.childCount);

                    transform.position = transform.parent.position;

                    cardsManager.cardsLayoutGroup.Cards.Remove(gameObject);
                }
            }
            else
            {
                ReturnBack();
            }
        }
        else
        {
            ReturnBack();
        }

        //cardsManager.GetComponent<AudioSource>().Play();

        IsDragging = true;
    }

    private void ReturnBack()
    {
        cardsManager.SelectedCard = null;
        transform.position = transform.parent.position;
    }
}
