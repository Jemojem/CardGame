using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class Card : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public bool IsDragging;
    public bool CanDrag;
    public bool Played;

    public bool BelongToPlayer;
    public bool IsAttached;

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
        transform.position = transform.parent.position;

        OnPlace.Invoke();
    }

    public void SetParent(Transform place)
    {
        transform.parent.SetParent(place, false);
        transform.parent.localPosition = Vector3.zero;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (CanDrag && BelongToPlayer)
        {
            OnPick.Invoke();

            cardsManager.SelectedCard = gameObject;

            InfoIsVisible = true;
            IsDragging = true;

            if (!IsAttached)
                cardsManager.AttachCard(this);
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
            if (cardsManager.HoveringMenu == transform.parent.parent.gameObject)
            {
                ReturnBack();
            }
            else
            {
                if (cardsManager.HoveringMenu.name.Contains("Table"))
                {
                    var tableManager = cardsManager.HoveringMenu.GetComponent<TableManager>();
                    if (!tableManager.TryPlaceCard(this))
                    {
                        if (transform.parent.gameObject != cardsManager.cardsLayoutGroup.gameObject)
                        {
                            CanDrag = true;
                            cardsManager.SelectedCard = null;

                            cardsManager.AddCard(this);
                        }

                        ReturnBack();
                    }
                    else
                    {
                        CanDrag = false;
                        Played = true;
                        OnPlayed.Invoke();
                        cardsManager.SelectedCard = null;

                        cardsManager.cardsLayoutGroup.Cards.Remove(gameObject);
                    }
                }
                else if (cardsManager.HoveringMenu.name.Contains("Player") || transform.parent.gameObject != cardsManager.cardsLayoutGroup.gameObject)
                {
                    CanDrag = true;
                    cardsManager.SelectedCard = null;

                    cardsManager.AddCard(this);
                }
                else
                {
                    ReturnBack();
                }
            }
        }
        else
        {
            if(transform.parent.gameObject != cardsManager.cardsLayoutGroup.gameObject)
            {
                CanDrag = true;
                cardsManager.SelectedCard = null;

                cardsManager.AddCard(this);
            }

            ReturnBack();
        }

        IsDragging = false;
    }

    private void ReturnBack()
    {
        cardsManager.SelectedCard = null;
        transform.position = transform.parent.position;
    }
}
