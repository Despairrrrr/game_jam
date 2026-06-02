using System;
using UnityEngine;

public enum CardType
{
    Dash,
    Stone,
    Umbrella,
    Shifter
}

// sealed = от этого класса нельзя наследоваться (просто защита от "случайного" наследования).
public sealed class PlayerInventory : MonoBehaviour
{
    [SerializeField] private int maxSlots = 5;

    // CardType? = "может быть CardType или null". null = пустой слот.
    private CardType?[] slots;
    private int selectedIndex;

    public int MaxSlots => maxSlots;
    public int SelectedIndex => selectedIndex;
    public CardType? SelectedCard => slots[selectedIndex];
    public int CardCount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < maxSlots; i++)
            {
                if (slots[i] != null)
                {
                    count++;
                }
            }
            return count;
        }
    }

    // event + Action = на эти события можно подписаться (например UI), чтобы реагировать на изменения.
    public event Action<int, CardType?> SlotChanged;
    public event Action<int> SelectedSlotChanged;
    public event Action InventoryChanged;

    private void Awake()
    {
        // Создаём слоты. Все элементы массива по умолчанию = null (пустые).
        slots = new CardType?[maxSlots];
        selectedIndex = 0;
    }

    // Клавиши выбора слота. Сейчас это H J K L ; (не 1..5).
    private static readonly KeyCode[] SlotKeys = new[]
    {
        KeyCode.H,
        KeyCode.J,
        KeyCode.K,
        KeyCode.L,
        KeyCode.Semicolon
    };

    private void Update()
    {
        for (int i = 0; i < maxSlots; i++)
        {
            if (Input.GetKeyDown(SlotKeys[i]))
            {
                if (selectedIndex == i)
                {
                    // Если нажали на уже выбранный слот — пытаемся сразу использовать карту.
                    TryUseSelectedCard(out _);
                }
                else
                {
                    SelectSlot(i);
                }
            }
        }
    }

    public bool TryAddCard(CardType card)
    {
        for (int i = 0; i < maxSlots; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = card;
                // ?.Invoke = "вызвать событие, только если кто-то подписан" (иначе событие null).
                SlotChanged?.Invoke(i, card);
                InventoryChanged?.Invoke();
                return true;
            }
        }
        return false;
    }

    public void AddOrReplaceFirst(CardType card)
    {
        for (int i = 0; i < maxSlots; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = card;
                SlotChanged?.Invoke(i, card);
                InventoryChanged?.Invoke();
                return;
            }
        }

        slots[0] = card;
        SlotChanged?.Invoke(0, card);
        InventoryChanged?.Invoke();
    }

    public bool TryUseSelectedCard(out CardType card)
    {
        // out = вернуть значение "вторым способом" (помимо bool-результата).
        card = default;

        if (slots[selectedIndex] == null)
        {
            return false;
        }

        // Value достаёт CardType из CardType? (тут безопасно, потому что выше проверили != null).
        card = slots[selectedIndex].Value;
        slots[selectedIndex] = null;

        SlotChanged?.Invoke(selectedIndex, null);
        InventoryChanged?.Invoke();

        return true;
    }

    public void RemoveCard(int index)
    {
        if (index < 0 || index >= maxSlots)
        {
            return;
        }

        slots[index] = null;
        SlotChanged?.Invoke(index, null);
        InventoryChanged?.Invoke();
    }

    public void SelectSlot(int index)
    {
        if (index < 0 || index >= maxSlots)
        {
            return;
        }

        if (index == selectedIndex)
        {
            return;
        }

        selectedIndex = index;
        SelectedSlotChanged?.Invoke(index);
    }
}
