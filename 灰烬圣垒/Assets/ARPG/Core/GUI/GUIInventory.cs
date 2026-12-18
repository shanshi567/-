using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Inventory")]
    public class GUIInventory : MonoBehaviour, IPointerDownHandler, IDropHandler
    {
        [Header("背包设置")]
        public Text moneyText;

        public GUIInventorySlot inventorySlot;

        [Header("容器")]
        public RectTransform gridContainer;

        public RectTransform itemsContainer;

        [Header("音频设置")]
        public AudioClip placeClip;

        public AudioClip removeClip;

        protected Inventory m_inventory;
        protected GUIInventorySlot[,] m_slots;
        protected float m_initializationTime;

        public Vector2 position => gridContainer.position;

        public Vector2 size => gridContainer.sizeDelta;

        protected GameAudio m_audio => GameAudio.instance;

        public GUIEquipments equipments { get; protected set; }

        protected virtual void InitializeGrid() =>
            gridContainer.sizeDelta = m_inventory.gridSize;

        protected virtual void InitializeSlots()
        {
            m_slots = new GUIInventorySlot[m_inventory.rows, m_inventory.columns];

            for (int i = 0; i < m_inventory.rows; i++)
            {
                for (int j = 0; j < m_inventory.columns; j++)
                {
                    m_slots[i, j] = Instantiate(inventorySlot, gridContainer);
                }
            }

            UpdateSlots();
        }

        protected virtual void InitializeItems()
        {
            foreach (var item in m_inventory.items)
            {
                var row = item.Value.row;
                var column = item.Value.column;
                CreateAndPlace(item.Key, new(row, column));
            }
        }

        protected virtual void InitializeEquipments()
        {
            equipments = GetComponent<GUIEquipments>();
        }

        protected virtual void InitializeCallbacks()
        {
            GUI.instance.onSelectItem.AddListener((item) => TryRemove(item));
            m_inventory.onItemAdded += CreateAndPlace;
            m_inventory.onMoneyChanged += UpdateMoney;
        }

        public virtual void InitializeInventory()
        {
            InitializeGrid();
            InitializeSlots();
            InitializeItems();
            InitializeEquipments();
            InitializeCallbacks();
            UpdateMoney();
        }

        public virtual void SetInventory(Inventory inventory) => m_inventory = inventory;

        public virtual void CreateAndPlace(ItemInstance item, InventoryCell cell)
        {
            Place(GUI.instance.CreateGUIItem(item, itemsContainer), cell.row, cell.column);
        }

        public virtual void Place(GUIItem item, int rowId, int columnId)
        {
            var posX = columnId * Inventory.CellSize - size.x / 2 + item.size.x / 2;
            var posY = size.y / 2 - item.size.y / 2 - rowId * Inventory.CellSize;
            item.transform.SetParent(itemsContainer);
            ((RectTransform)item.transform).anchoredPosition = new Vector2(posX, posY);
            item.interactable = true;
            PlayAudio(placeClip);
            UpdateSlots();
        }

        public virtual bool TryRemove(GUIItem item)
        {
            var position = m_inventory.FindPosition(item.item);

            if (item.item != null && m_inventory.TryRemoveItem(item.item))
            {
                item.SetLastPosition(this, position);
                UpdateSlots();
                PlayAudio(removeClip);
                return true;
            }

            return false;
        }

        public virtual bool Contains(GUIItem item) => m_inventory.Contains(item.item);

        public virtual Vector2Int FindClosestCell(GUIItem item)
        {
            var mouse = gridContainer.InverseTransformPoint(EntityInputs.GetPointerPosition());
            var point = (Vector2)mouse + new Vector2(-1, 1) * item.size / 2;
            var row = Mathf.RoundToInt(point.y - 10 - size.y / 2) / Inventory.CellSize * -1;
            var column = Mathf.RoundToInt(point.x + 10 + size.x / 2) / Inventory.CellSize;
            return new Vector2Int(row, column);
        }

        public virtual bool TryPlace(GUIItem item)
        {
            var cell = FindClosestCell(item);

            if (m_inventory.TryInsertItem(item.item, cell.x, cell.y))
            {
                Place(item, cell.x, cell.y);
                return true;
            }

            return false;
        }

        public virtual bool TryInsert(GUIItem item, InventoryCell cell)
        {
            if (m_inventory.TryInsertItem(item.item, cell.row, cell.column))
            {
                Place(item, cell.row, cell.column);
                return true;
            }

            return false;
        }

        public virtual bool TryAutoInsert(GUIItem item)
        {
            for (int i = 0; i < m_inventory.rows; i++)
            {
                for (int j = 0; j < m_inventory.columns; j++)
                {
                    if (TryInsert(item, new(i, j)))
                        return true;
                }
            }

            return false;
        }

        protected virtual void HighlightSlots()
        {
            var cell = FindClosestCell(GUI.instance.selected);
            var validArea = m_inventory.IsAreaValid(cell.x, cell.y,
                GUI.instance.selected.item.columns, GUI.instance.selected.item.rows);

            for (int i = 0; i < m_inventory.rows; i++)
            {
                for (int j = 0; j < m_inventory.columns; j++)
                {
                    m_slots[i, j].Reset();

                    if (validArea && i >= cell.x && i < cell.x + GUI.instance.selected.item.rows &&
                        j >= cell.y && j < cell.y + GUI.instance.selected.item.columns)
                    {
                        m_slots[i, j].HighlightInvalid();

                        if (m_inventory.GetItem(i, j) == null ||
                            m_inventory.GetItem(i, j).CanStack(GUI.instance.selected.item))
                        {
                            m_slots[i, j].HighlightValid();
                        }
                    }
                }
            }
        }

        protected virtual void UpdateSlots()
        {
            for (int i = 0; i < m_inventory.rows; i++)
            {
                for (int j = 0; j < m_inventory.columns; j++)
                {
                    m_slots[i, j].SetFree();

                    if (m_inventory.GetItem(i, j) != null)
                    {
                        m_slots[i, j].SetOccupied();
                    }

                    m_slots[i, j].Reset();
                }
            }
        }

        protected virtual void UpdateMoney()
        {
            if (!moneyText) return;

            moneyText.text = m_inventory.money.ToString();
        }

        protected virtual void PlayAudio(AudioClip audio)
        {
            if (Time.time > m_initializationTime)
                m_audio?.PlayUiEffect(audio);
        }

        public virtual void OnPointerDown(PointerEventData eventData)
        {
#if UNITY_STANDALONE || UNITY_WEBGL
            if (!GUI.instance.selected) return;

            if (TryPlace(GUI.instance.selected))
                GUI.instance.Deselect();
            else
                GameAudio.instance.PlayDeniedSound();
#endif
        }

        public virtual void OnDrop(PointerEventData eventData)
        {
#if UNITY_ANDROID || UNITY_IOS
            if (!GUI.instance.selected) return;

            if (TryPlace(GUI.instance.selected))
                GUI.instance.Deselect();
            else
            {
                GUI.instance.selected.TryMoveToLastPosition();
                GameAudio.instance.PlayDeniedSound();
            }

            UpdateSlots();
#endif
        }

        protected virtual void Awake() => m_initializationTime = Time.time;

        protected virtual void LateUpdate()
        {
            if (GUI.instance.selected)
            {
                HighlightSlots();
            }
        }

        protected virtual void OnDestroy()
        {
            if (m_inventory == null) return;

            m_inventory.onItemAdded -= CreateAndPlace;
            m_inventory.onMoneyChanged -= UpdateMoney;
        }
    }
}
