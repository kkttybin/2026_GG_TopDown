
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
    public TMP_Text useText;
    public TMP_Text cancelText;

    [Header("안내 메시지")]
    public TMP_Text statusText;

    [Header("메인 화면")]
    public string mainSceneName = "MainMenu";

    [Header("아이템 데이터")]
    public ItemData[] allItems;

    public List<InventoryEntry> items =
        new List<InventoryEntry>();

    private int menuIndex = 0;
    private int itemIndex = 0;
    private int commandIndex = 0;

    private bool isOpen = false;
    private bool isItemMode = false;
    private bool isCommandMode = false;

    private float previousTimeScale = 1f;

    // 아이템 사용 대기
    public ItemData SelectedItemForUse { get; private set; }

    public bool IsUsingItem
    {
        get { return SelectedItemForUse != null; }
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

        if (statusText != null)
            statusText.text = "";

        Time.timeScale = 1f;
    }

    void Update()
    {
        // T : 인벤토리 열기 / 닫기
        if (Input.GetKeyDown(KeyCode.T))
        {
            ToggleInventory();
            return;
        }

        if (!isOpen)
            return;

        // ESC : 이전 화면으로 이동
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isCommandMode)
            {
                CloseCommandPanel();
            }
            else if (isItemMode)
            {
                isItemMode = false;
                ShowMainMenu();
            }
            else
            {
                CloseInventory();
            }

            return;
        }

        if (isCommandMode)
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
            return;

        isOpen = true;
        isItemMode = false;
        isCommandMode = false;

        previousTimeScale = Time.timeScale;

        IsPaused = true;
        Time.timeScale = 0f;

        inventoryPanel.SetActive(true);

        menuIndex = 0;

        ShowMainMenu();
    }

    void CloseInventory()
    {
        isOpen = false;
        isItemMode = false;
        isCommandMode = false;

        if (inventoryPanel != null)
            inventoryPanel.SetActive(false);

        if (itemCommandPanel != null)
            itemCommandPanel.SetActive(false);

        IsPaused = false;

        Time.timeScale = previousTimeScale;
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
        {
            SelectMenu();
        }
    }

    // 메뉴 선택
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

        // 왼쪽 방향키 : 메인 메뉴로
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            isItemMode = false;
            ShowMainMenu();
            return;
        }

        // E : 아이템 명령창 열기
        if (Input.GetKeyDown(KeyCode.E))
        {
            OpenCommandPanel();
        }
    }

    // 명령창 열기
    void OpenCommandPanel()
    {
        if (items.Count == 0 ||
            itemIndex >= items.Count)
            return;

        if (items[itemIndex].item == null)
            return;

        isCommandMode = true;
        commandIndex = 0;

        if (itemCommandPanel != null)
            itemCommandPanel.SetActive(true);

        if (statusText != null)
            statusText.text = "";

        UpdateCommandMenu();
    }

    // 명령창 닫기
    void CloseCommandPanel()
    {
        isCommandMode = false;

        if (itemCommandPanel != null)
            itemCommandPanel.SetActive(false);

        if (statusText != null)
            statusText.text = "";

        RefreshItemList();
    }

    // 명령창 이동
    void HandleCommandInput()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            commandIndex--;

            if (commandIndex < 0)
                commandIndex = 1;

            UpdateCommandMenu();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            commandIndex++;

            if (commandIndex > 1)
                commandIndex = 0;

            UpdateCommandMenu();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            SelectCommand();
        }
    }

    // 명령창 글자 갱신
    void UpdateCommandMenu()
    {
        TMP_Text[] texts =
        {
            useText,
            cancelText
        };

        string[] names =
        {
            "사용하기",
            "취소"
        };

        for (int i = 0; i < texts.Length; i++)
        {
            if (texts[i] == null)
                continue;

            if (i == commandIndex)
            {
                texts[i].text = "▶ " + names[i];
                texts[i].color = Color.yellow;
            }
            else
            {
                texts[i].text = names[i];
                texts[i].color = Color.white;
            }
        }
    }

    // 명령 선택
    void SelectCommand()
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

    // 선택한 아이템 사용
    void UseSelectedItem()
    {
        if (items.Count == 0 ||
            itemIndex >= items.Count)
            return;

        ItemData selectedItem = items[itemIndex].item;

        if (selectedItem == null)
            return;

        // 회복 아이템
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
                statusText.text =
                    "체력을 " + recoveredHp + " 회복했습니다!";

            Debug.Log("체력 회복: " + recoveredHp);
        }
        else
        {
            if (statusText != null)
                statusText.text = "사용할 수 없는 아이템입니다.";

            return;
        }

        FinishItemAction();
    }

    // 선택한 아이템 삭제
    void RemoveSelectedItem()
    {
        if (itemIndex < 0 ||
            itemIndex >= items.Count)
            return;

        items.RemoveAt(itemIndex);

        if (itemIndex >= items.Count)
            itemIndex = Mathf.Max(0, items.Count - 1);
    }

    // 아이템 사용 완료
    void FinishItemAction()
    {
        isCommandMode = false;

        if (itemCommandPanel != null)
            itemCommandPanel.SetActive(false);

        RefreshItemList();
    }

    // 메인 메뉴 표시
    void ShowMainMenu()
    {
        if (itemListPanel != null)
            itemListPanel.SetActive(false);

        if (itemInfoPanel != null)
            itemInfoPanel.SetActive(false);

        if (itemCommandPanel != null)
            itemCommandPanel.SetActive(false);

        if (statusText != null)
            statusText.text = "";

        UpdateMenu();
    }

    // 메뉴 글자 갱신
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

            menuTexts[i].text = menuNames[i];

            if (i == menuIndex)
            {
                menuTexts[i].text = "▶ " + menuNames[i];
                menuTexts[i].color = Color.yellow;
            }
            else
            {
                menuTexts[i].color = Color.white;
            }
        }
    }

    // 아이템 목록 열기
    void OpenItemList()
    {
        isItemMode = true;
        isCommandMode = false;
        itemIndex = 0;

        if (itemListPanel != null)
            itemListPanel.SetActive(true);

        if (itemInfoPanel != null)
            itemInfoPanel.SetActive(false);

        if (itemCommandPanel != null)
            itemCommandPanel.SetActive(false);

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

    // 기존 슬롯 삭제
    void ClearItemList()
    {
        if (itemParent == null)
            return;

        for (int i = itemParent.childCount - 1; i >= 0; i--)
        {
            Destroy(itemParent.GetChild(i).gameObject);
        }
    }

    // 아이템 목록 갱신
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

        itemIndex = Mathf.Clamp(
            itemIndex, 0, items.Count - 1
        );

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
                Debug.LogError(
                    "ItemPrefab에 InventorySlotUI가 없습니다."
                );

                continue;
            }

            slotUI.Setup(items[i], i == itemIndex);
        }

        Canvas.ForceUpdateCanvases();

        RectTransform parentRect =
            itemParent.GetComponent<RectTransform>();

        if (parentRect != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(parentRect);
        }

        ShowItemInfo();

        // 안내 메시지를 여기서 지우지 않음
    }

    // 선택한 아이템 설명 표시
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

        Debug.Log("아이템 획득: " + item.itemName);

        if (isOpen && isItemMode && !isCommandMode)
        {
            itemIndex = items.Count - 1;

            if (statusText != null)
                statusText.text = "";

            RefreshItemList();
        }
    }

    // 저장
    void SaveGame()
    {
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

    // 기존 아이템 사용 대기 기능 유지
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
