
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class InventoryManager : MonoBehaviour
{
    [System.Serializable]
    public class InventoryEntry
    {
        public ItemData item;
    }

    public static bool IsPaused = false;

    // 씬 이동 중 유지할 아이템 데이터
    private static List<ItemData> savedItems = new List<ItemData>();
    private static bool inventoryInitialized = false;

    [Header("인벤토리 창")]
    public GameObject inventoryPanel;

    [Header("왼쪽 메뉴")]
    public TMP_Text[] menuTexts;

    [Header("아이템 목록")]
    public GameObject itemListPanel;
    public Transform itemParent;
    public GameObject itemSlotPrefab;

    [Header("아이템 설명")]
    public GameObject itemInfoPanel;
    public Image detailIcon;
    public TMP_Text detailName;
    public TMP_Text detailDescription;

    [Header("아이템 명령창")]
    public GameObject itemCommandPanel;
    public TMP_Text detailText;
    public TMP_Text useText;
    public TMP_Text cancelText;

    [Header("일기장 패널")]
    public GameObject diaryPanel;
    public TMP_Text diaryContentText;

    [Header("안내 메시지")]
    public TMP_Text statusText;

    [Header("메인 화면")]
    public string mainSceneName = "MainMenu";

    [Header("아이템 데이터")]
    public ItemData[] allItems;

    public List<InventoryEntry> items = new List<InventoryEntry>();

    private int menuIndex = 0;
    private int itemIndex = 0;
    private int commandIndex = 0;

    private bool isOpen = false;
    private bool isItemMode = false;
    private bool isCommandMode = false;
    private bool isDiaryMode = false;

    private float previousTimeScale = 1f;

    public ItemData SelectedItemForUse { get; private set; }

    public bool IsUsingItem
    {
        get { return SelectedItemForUse != null; }
    }

    // 씬이 바뀌어도 인벤토리 복원
    void Awake()
    {
        if (inventoryInitialized)
        {
            items.Clear();

            foreach (ItemData item in savedItems)
            {
                if (item != null)
                {
                    items.Add(new InventoryEntry
                    {
                        item = item
                    });
                }
            }
        }
        else
        {
            savedItems.Clear();

            foreach (InventoryEntry entry in items)
            {
                if (entry.item != null)
                    savedItems.Add(entry.item);
            }

            inventoryInitialized = true;
        }
    }

    void Start()
    {
        IsPaused = false;

        if (inventoryPanel != null)
            inventoryPanel.SetActive(false);

        if (itemListPanel != null)
            itemListPanel.SetActive(false);

        if (itemInfoPanel != null)
            itemInfoPanel.SetActive(false);

        if (itemCommandPanel != null)
            itemCommandPanel.SetActive(false);

        if (diaryPanel != null)
            diaryPanel.SetActive(false);

        if (statusText != null)
            statusText.text = "";

        Time.timeScale = 1f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            ToggleInventory();
            return;
        }

        if (!isOpen)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isDiaryMode)
                CloseDiary();
            else if (isCommandMode)
                CloseCommandPanel();
            else if (isItemMode)
            {
                isItemMode = false;
                ShowMainMenu();
            }
            else
                CloseInventory();

            return;
        }

        if (isDiaryMode)
        {
            if (Input.GetKeyDown(KeyCode.E))
                CloseDiary();
        }
        else if (isCommandMode)
        {
            HandleCommandInput();
        }
        else if (isItemMode)
        {
            HandleItemInput();
        }
        else
        {
            HandleMenuInput();
        }
    }

    // 인벤토리 열기 / 닫기
    void ToggleInventory()
    {
        if (isOpen)
            CloseInventory();
        else
            OpenInventory();
    }

    void OpenInventory()
    {
        if (inventoryPanel == null)
        {
            Debug.LogError("Inventory Panel이 연결되지 않았습니다!");
            return;
        }

        isOpen = true;
        isItemMode = false;
        isCommandMode = false;
        isDiaryMode = false;

        previousTimeScale = Time.timeScale;

        IsPaused = true;
        Time.timeScale = 0f;

        inventoryPanel.SetActive(true);

        menuIndex = 0;

        ShowMainMenu();

        Debug.Log("인벤토리 열림");
    }

    void CloseInventory()
    {
        isOpen = false;
        isItemMode = false;
        isCommandMode = false;
        isDiaryMode = false;

        if (inventoryPanel != null)
            inventoryPanel.SetActive(false);

        if (itemCommandPanel != null)
            itemCommandPanel.SetActive(false);

        if (diaryPanel != null)
            diaryPanel.SetActive(false);

        IsPaused = false;
        Time.timeScale = previousTimeScale;

        Debug.Log("인벤토리 닫힘");
    }

    // 왼쪽 메뉴 이동
    void HandleMenuInput()
    {
        if (menuTexts == null || menuTexts.Length == 0)
            return;

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            menuIndex--;

            if (menuIndex < 0)
                menuIndex = menuTexts.Length - 1;

            UpdateMenu();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            menuIndex++;

            if (menuIndex >= menuTexts.Length)
                menuIndex = 0;

            UpdateMenu();
        }

        if (Input.GetKeyDown(KeyCode.E))
            SelectMenu();
    }

    void SelectMenu()
    {
        switch (menuIndex)
        {
            case 0:
                OpenItemList();
                break;

            case 1:
                SaveGame();
                break;

            case 2:
                IsPaused = false;
                Time.timeScale = 1f;
                SceneManager.LoadScene(mainSceneName);
                break;
        }
    }

    // 아이템 목록 이동
    void HandleItemInput()
    {
        if (items.Count == 0)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                isItemMode = false;
                ShowMainMenu();
            }

            return;
        }

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            itemIndex--;

            if (itemIndex < 0)
                itemIndex = items.Count - 1;

            RefreshItemList();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            itemIndex++;

            if (itemIndex >= items.Count)
                itemIndex = 0;

            RefreshItemList();
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            isItemMode = false;
            ShowMainMenu();
            return;
        }

        if (Input.GetKeyDown(KeyCode.E))
            OpenCommandPanel();
    }

    // 명령창 열기
    void OpenCommandPanel()
    {
        if (items.Count == 0 ||
            itemIndex < 0 ||
            itemIndex >= items.Count)
            return;

        if (items[itemIndex].item == null)
            return;

        isCommandMode = true;
        isDiaryMode = false;
        commandIndex = 0;

        if (itemCommandPanel != null)
            itemCommandPanel.SetActive(true);

        if (diaryPanel != null)
            diaryPanel.SetActive(false);

        if (statusText != null)
            statusText.text = "";

        UpdateCommandMenu();
    }

    void CloseCommandPanel()
    {
        isCommandMode = false;

        if (itemCommandPanel != null)
            itemCommandPanel.SetActive(false);

        if (diaryPanel != null)
            diaryPanel.SetActive(false);

        if (statusText != null)
            statusText.text = "";

        RefreshItemList();
    }

    // 명령창 이동
    void HandleCommandInput()
    {
        if (items.Count == 0 ||
            itemIndex < 0 ||
            itemIndex >= items.Count)
            return;

        ItemData selectedItem = items[itemIndex].item;

        if (selectedItem == null)
            return;

        int commandCount = selectedItem.isDiary ? 3 : 2;

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            commandIndex--;

            if (commandIndex < 0)
                commandIndex = commandCount - 1;

            UpdateCommandMenu();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            commandIndex++;

            if (commandIndex >= commandCount)
                commandIndex = 0;

            UpdateCommandMenu();
        }

        if (Input.GetKeyDown(KeyCode.E))
            SelectCommand();
    }

    // 명령창 글자 갱신
    void UpdateCommandMenu()
    {
        if (items.Count == 0 ||
            itemIndex < 0 ||
            itemIndex >= items.Count)
            return;

        ItemData selectedItem = items[itemIndex].item;

        if (selectedItem == null)
            return;

        if (selectedItem.isDiary)
        {
            SetCommandText(detailText, "자세히 보기", commandIndex == 0);
            SetCommandText(useText, "사용하기", commandIndex == 1);
            SetCommandText(cancelText, "취소하기", commandIndex == 2);
        }
        else
        {
            if (detailText != null)
            {
                detailText.text = "";
                detailText.gameObject.SetActive(false);
            }

            SetCommandText(useText, "사용하기", commandIndex == 0);
            SetCommandText(cancelText, "취소하기", commandIndex == 1);
        }

        Canvas.ForceUpdateCanvases();
    }

    // 명령 텍스트 설정
    void SetCommandText(TMP_Text target, string label, bool selected)
    {
        if (target == null)
        {
            Debug.LogError(label + " TMP_Text가 연결되지 않았습니다!");
            return;
        }

        target.gameObject.SetActive(true);

        if (selected)
        {
            target.text = "▶ " + label;
            target.color = Color.yellow;
        }
        else
        {
            target.text = label;
            target.color = Color.white;
        }

        target.ForceMeshUpdate();
    }

    // 명령 선택
    void SelectCommand()
    {
        if (items.Count == 0 ||
            itemIndex < 0 ||
            itemIndex >= items.Count)
            return;

        ItemData selectedItem = items[itemIndex].item;

        if (selectedItem == null)
            return;

        if (selectedItem.isDiary)
        {
            switch (commandIndex)
            {
                case 0:
                    OpenDiary();
                    break;

                case 1:
                    UseSelectedItem();
                    break;

                case 2:
                    CloseCommandPanel();
                    break;
            }
        }
        else
        {
            switch (commandIndex)
            {
                case 0:
                    UseSelectedItem();
                    break;

                case 1:
                    CloseCommandPanel();
                    break;
            }
        }
    }

    // 일기장 열기
    void OpenDiary()
    {
        if (items.Count == 0 ||
            itemIndex < 0 ||
            itemIndex >= items.Count)
            return;

        ItemData selectedItem = items[itemIndex].item;

        if (selectedItem == null || !selectedItem.isDiary)
            return;

        isDiaryMode = true;

        if (itemCommandPanel != null)
            itemCommandPanel.SetActive(false);

        if (diaryPanel != null)
            diaryPanel.SetActive(true);

        if (diaryContentText != null)
            diaryContentText.text = selectedItem.diaryText;

        Debug.Log("일기장 열림");
    }

    void CloseDiary()
    {
        isDiaryMode = false;

        if (diaryPanel != null)
            diaryPanel.SetActive(false);

        if (itemCommandPanel != null)
            itemCommandPanel.SetActive(true);

        UpdateCommandMenu();

        Debug.Log("일기장 닫힘");
    }

    // 아이템 사용
    void UseSelectedItem()
    {
        if (items.Count == 0 ||
            itemIndex < 0 ||
            itemIndex >= items.Count)
            return;

        ItemData selectedItem = items[itemIndex].item;

        if (selectedItem == null)
            return;

        if (selectedItem.itemType == ItemType.Heal)
        {
            if (GameData.hp >= GameData.maxHp)
            {
                if (statusText != null)
                    statusText.text = "체력이 이미 가득 찼습니다.";

                return;
            }

            int beforeHp = GameData.hp;

            GameData.hp = Mathf.Min(
                GameData.hp + Mathf.Max(0, selectedItem.healAmount),
                GameData.maxHp
            );

            int recoveredHp = GameData.hp - beforeHp;

            if (recoveredHp <= 0)
            {
                if (statusText != null)
                    statusText.text = "체력을 회복할 수 없습니다.";

                return;
            }

            RemoveSelectedItem();

            if (statusText != null)
                statusText.text = "체력을 " + recoveredHp + " 회복했습니다!";
        }
        else
        {
            if (statusText != null)
                statusText.text = "사용할 수 없는 아이템입니다.";

            return;
        }

        FinishItemAction();
    }

    void RemoveSelectedItem()
    {
        if (itemIndex < 0 || itemIndex >= items.Count)
            return;

        items.RemoveAt(itemIndex);

        if (itemIndex >= items.Count)
            itemIndex = Mathf.Max(0, items.Count - 1);

        SaveInventoryForSceneChange();
    }

    void FinishItemAction()
    {
        isCommandMode = false;

        if (itemCommandPanel != null)
            itemCommandPanel.SetActive(false);

        if (diaryPanel != null)
            diaryPanel.SetActive(false);

        RefreshItemList();
    }

    // 메인 메뉴 표시
    void ShowMainMenu()
    {
        isDiaryMode = false;
        isCommandMode = false;

        if (itemListPanel != null)
            itemListPanel.SetActive(false);

        if (itemInfoPanel != null)
            itemInfoPanel.SetActive(false);

        if (itemCommandPanel != null)
            itemCommandPanel.SetActive(false);

        if (diaryPanel != null)
            diaryPanel.SetActive(false);

        if (statusText != null)
            statusText.text = "";

        UpdateMenu();
    }

    void UpdateMenu()
    {
        if (menuTexts == null)
            return;

        string[] menuNames =
        {
            "인벤토리",
            "저장",
            "메인 화면"
        };

        for (int i = 0; i < menuTexts.Length; i++)
        {
            if (menuTexts[i] == null)
                continue;

            if (i >= menuNames.Length)
                break;

            if (i == menuIndex)
            {
                menuTexts[i].text = "▶ " + menuNames[i];
                menuTexts[i].color = Color.yellow;
            }
            else
            {
                menuTexts[i].text = menuNames[i];
                menuTexts[i].color = Color.white;
            }
        }
    }

    // 아이템 목록 열기
    void OpenItemList()
    {
        isItemMode = true;
        isCommandMode = false;
        isDiaryMode = false;
        itemIndex = 0;

        if (itemListPanel != null)
            itemListPanel.SetActive(true);

        if (itemInfoPanel != null)
            itemInfoPanel.SetActive(false);

        if (itemCommandPanel != null)
            itemCommandPanel.SetActive(false);

        if (diaryPanel != null)
            diaryPanel.SetActive(false);

        if (statusText != null)
            statusText.text = "";

        if (items.Count > 0)
        {
            RefreshItemList();
        }
        else
        {
            ClearItemList();

            if (statusText != null)
                statusText.text = "아이템이 없습니다.";
        }
    }

    void ClearItemList()
    {
        if (itemParent == null)
            return;

        for (int i = itemParent.childCount - 1; i >= 0; i--)
        {
            Destroy(itemParent.GetChild(i).gameObject);
        }
    }

    void RefreshItemList()
    {
        if (itemParent == null)
        {
            Debug.LogError("ItemParent가 연결되지 않았습니다.");
            return;
        }

        if (itemSlotPrefab == null)
        {
            Debug.LogError("ItemSlotPrefab이 연결되지 않았습니다.");
            return;
        }

        ClearItemList();

        if (items.Count == 0)
        {
            if (itemInfoPanel != null)
                itemInfoPanel.SetActive(false);

            return;
        }

        itemIndex = Mathf.Clamp(itemIndex, 0, items.Count - 1);

        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].item == null)
                continue;

            GameObject slot = Instantiate(
                itemSlotPrefab,
                itemParent,
                false
            );

            slot.transform.localScale = Vector3.one;

            InventorySlotUI slotUI =
                slot.GetComponent<InventorySlotUI>();

            if (slotUI == null)
            {
                Debug.LogError("ItemPrefab에 InventorySlotUI가 없습니다.");
                continue;
            }

            slotUI.Setup(items[i], i == itemIndex);
        }

        Canvas.ForceUpdateCanvases();

        RectTransform parentRect =
            itemParent.GetComponent<RectTransform>();

        if (parentRect != null)
            LayoutRebuilder.ForceRebuildLayoutImmediate(parentRect);

        ShowItemInfo();
    }

    void ShowItemInfo()
    {
        if (!isItemMode || items.Count == 0)
        {
            if (itemInfoPanel != null)
                itemInfoPanel.SetActive(false);

            return;
        }

        InventoryEntry entry = items[itemIndex];

        if (entry.item == null)
        {
            if (itemInfoPanel != null)
                itemInfoPanel.SetActive(false);

            return;
        }

        if (itemInfoPanel != null)
            itemInfoPanel.SetActive(true);

        if (detailIcon != null)
        {
            detailIcon.sprite = entry.item.icon;
            detailIcon.enabled = entry.item.icon != null;
        }

        if (detailName != null)
            detailName.text = entry.item.itemName;

        if (detailDescription != null)
            detailDescription.text = entry.item.description;
    }

    // 아이템 획득
    public void AddItem(ItemData item)
    {
        if (item == null)
        {
            Debug.LogWarning("획득한 아이템 데이터가 없습니다.");
            return;
        }

        items.Add(new InventoryEntry
        {
            item = item
        });

        SaveInventoryForSceneChange();

        Debug.Log("아이템 획득: " + item.itemName);

        if (isOpen && isItemMode && !isCommandMode && !isDiaryMode)
        {
            itemIndex = items.Count - 1;

            if (statusText != null)
                statusText.text = "";

            RefreshItemList();
        }
    }

    // 씬 이동용 인벤토리 저장
    public void SaveInventoryForSceneChange()
    {
        savedItems.Clear();

        foreach (InventoryEntry entry in items)
        {
            if (entry.item != null)
                savedItems.Add(entry.item);
        }

        inventoryInitialized = true;

        Debug.Log("인벤토리 저장 완료: " + savedItems.Count + "개");
    }

    // 인벤토리 데이터 초기화
    public void ClearInventoryData()
    {
        items.Clear();
        savedItems.Clear();

        inventoryInitialized = true;

        if (itemInfoPanel != null)
            itemInfoPanel.SetActive(false);

        Debug.Log("인벤토리 초기화 완료");
    }

    // 저장
    void SaveGame()
    {
        SaveInventoryForSceneChange();

        PlayerPrefs.SetInt("HP", GameData.hp);
        PlayerPrefs.SetInt("MaxHP", GameData.maxHp);
        PlayerPrefs.SetInt("Attack", GameData.attack);
        PlayerPrefs.SetInt("Potions", GameData.potions);

        PlayerPrefs.SetInt("ItemCount", items.Count);

        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].item == null)
                continue;

            PlayerPrefs.SetString(
                "ItemName_" + i,
                items[i].item.name
            );
        }

        PlayerPrefs.Save();

        if (statusText != null)
            statusText.text = "저장되었습니다!";
    }

    public ItemData GetSelectedItemForUse()
    {
        return SelectedItemForUse;
    }

    public void CancelItemUse()
    {
        SelectedItemForUse = null;
    }

    public void CompleteItemUse()
    {
        SelectedItemForUse = null;
    }
}
