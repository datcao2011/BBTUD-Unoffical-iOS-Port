using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using Multiplayer;

public class CheatScript : MonoBehaviour
{
    private GameObject[] ObjectCloned = new GameObject[500];

    public Collider playerCollider;

    private float playerSpeed;

    private bool unlimitedStamina;

    private int clonedObjects;

    public bool ClonesInteract;

    public TMP_Text currentTextEdit;

    public TMP_InputField speedField;
    public TMP_Dropdown itemDropdown;

    public RandomEvent schoolEventSystem;

    public TMP_Text objectClones;

    public GameObject[] characters = new GameObject[7];

    public Button startButton;

    public Button endButton;

    public Button chooseButton;

    public Button rulerBreakageButton;

    private Vector3 UpUpPosition;
    private Vector3 UpPosition;
    private Vector3 DownPosition;

    public static bool cheated;
    public int slot;

    public Toggle FOV;

    public void SelectTMPText(TMP_Text text)
    {
        currentTextEdit = text;
    }

    private void CheckForUpdateOfSlot()
    {
        UpdateSlot(slot);
    }

    public void UpdateSlot(int id)
    {
        GameControllerScript gc = FindObjectOfType<GameControllerScript>();
        if (scene != InputManager.IsSchoolScene()) return;
        slot = id;
        itemDropdown.value = gc.item[id];
        itemDropdown.RefreshShownValue();
    }

    public void SetItem(int itemId)
    {
        cheated = true;
        GameControllerScript gc = FindObjectOfType<GameControllerScript>();
        gc.GetItem(slot, itemId);
        if (MultiplayerManager.isActive)
        {
            MultiplayerManager.instance.client.SendCheat("item:" + itemId);
        }
    }

    public void AllowFutureClonesIntreaction(bool value)
    {
        ClonesInteract = value;
    }

    public void SetOptions(string[] names, Sprite[] sprites)
    {
        itemDropdown.ClearOptions();
        List<TMP_Dropdown.OptionData> Options = new List<TMP_Dropdown.OptionData>();
        for (int i = 0; i < names.Length; i++)
        {
            TMP_Dropdown.OptionData data = new TMP_Dropdown.OptionData(names[i], sprites[i]);
            Options.Add(data);
        }
        itemDropdown.AddOptions(Options);
        itemDropdown.RefreshShownValue();
    }

    private void Update()
    {
        if (objectClones != null && objectClones.isActiveAndEnabled) objectClones.text = "Clones: " + clonedObjects;
        if (scene != InputManager.IsSchoolScene()) return;
        if (scene == InputManager.IsSchoolScene() && startButton.isActiveAndEnabled)
        {
            rulerBreakageButton.interactable = FindObjectOfType<BaldiScript>();
            if (schoolEventSystem.eventTimer > 0f)
            {
                startButton.interactable = true;
            }
            else
            {
                startButton.interactable = false;
            }
            if (schoolEventSystem.eventEndTimer > 0f)
            {
                endButton.interactable = true;
            }
            else
            {
                endButton.interactable = false;
            }
            if (schoolEventSystem.eventTimer > 0f)
            {
                chooseButton.interactable = true;
            }
            else
            {
                chooseButton.interactable = false;
            }
        }
    }

    public void SetCharacterState(int index)
    {
        cheated = true;
        if (characters[index].GetComponent<DisableOnLoad>())
        {
            Destroy(characters[index].GetComponent<DisableOnLoad>(), 0f);
        }
        GameObject game1Object = characters[index];
        if (game1Object.activeSelf)
        {
            game1Object.SetActive(false);
        }
        else
        {
            game1Object.SetActive(true);
        }
        if (game1Object.name == "Principal of the Thing")
        {
            if (!game1Object.activeSelf)
                currentTextEdit.text = "Enable Principal";
            else
                currentTextEdit.text = "Disable Principal";
        }
        else
        {
            if (!game1Object.activeSelf)
                currentTextEdit.text = "Enable " + game1Object.name;
            else
                currentTextEdit.text = "Disable " + game1Object.name;
        }
        if (MultiplayerManager.isActive)
        {
            MultiplayerManager.instance.client.SendCheat("characterstate:" + index);
        }
    }

    public void StartEvent()
    {
        cheated = true;
        schoolEventSystem.eventTimer = 0f;
        if (MultiplayerManager.isActive)
        {
            MultiplayerManager.instance.client.SendCheat("startevent");
        }
    }

    public void EndEvent()
    {
        cheated = true;
        schoolEventSystem.StopEventNOW();
        if (MultiplayerManager.isActive)
        {
            MultiplayerManager.instance.client.SendCheat("endevent");
        }
    }

    public void Cd()
    {
        cheated = true;
        if (MultiplayerManager.isActive)
        {
            MultiplayerManager.instance.client.SendCheat("cd");
        }
    }

    public void ChooseEvent(int index)
    {
        cheated = true;
        FindObjectOfType<RandomEvent>().ChooseEvent(index);
        if (MultiplayerManager.isActive)
        {
            MultiplayerManager.instance.client.SendCheat("chooseevent:" + index);
        }
    }

    public void SetCharacterState(int index, bool active)
    {
        GameObject game1Object = characters[index];
        characters[index].SetActive(active);
        if (game1Object.name == "Principal of the Thing")
        {
            if (!game1Object.activeSelf)
                currentTextEdit.text = "Enable Principal";
            else
                currentTextEdit.text = "Disable Principal";
        }
        else
        {
            if (!game1Object.activeSelf)
                currentTextEdit.text = "Enable " + game1Object.name;
            else
                currentTextEdit.text = "Disable " + game1Object.name;
        }
        if (MultiplayerManager.isActive)
        {
            MultiplayerManager.instance.client.SendCheat("characterstate:" + index + ":" + (active ? 1 : 0));
        }
    }
    public void SceneLoad(int index)
    {
        SceneManager.LoadScene(index);
    }
    public void SceneLoad(string name)
    {
        SceneManager.LoadScene(name);
    }

    public void SetUnlimitedStamina(bool value)
    {
        cheated = true;
        playerCollider.GetComponent<PlayerScript>().useStamina = !value;
        if (MultiplayerManager.isActive)
        {
            MultiplayerManager.instance.client.SendCheat("unlimitedstamina:" + value);
        }
    }
    public void SetUnlimitedItems(bool value)
    {
        cheated = true;
        FindObjectOfType<GameControllerScript>().infiniteItems = value;
        if (MultiplayerManager.isActive)
        {
            MultiplayerManager.instance.client.SendCheat("unlimiteditems:" + value);
        }
    }

    public void SetSpeed(string value)
    {
        cheated = true;
        if (value == string.Empty)
            value = "1";
        float speed = float.Parse(value);
        playerCollider.GetComponent<PlayerScript>().walkSpeed = speed;
        playerCollider.GetComponent<PlayerScript>().runSpeed = speed + 6f;
        if (FOV.isOn)
        {
            Camera.main.fieldOfView = speed + 50f;
        }
        if (MultiplayerManager.isActive)
        {
            MultiplayerManager.instance.client.SendCheat("speed:" + speed);
        }
    }

    public bool IsFOVEnabled
    {
        get
        {
            return FOV.isOn;
        }
    }

    public void CloneCharacter(int index)
    {
        cheated = true;
        if (clonedObjects >= 499)
        {
            console.error("Cannot clone any more objects.");
            InputManager.DisplayException(new System.OverflowException("Cannot clone any more objects."), 1f);
            return;
        }
        GameObject game1Object = characters[index];
        GameObject clonedObject = Object.Instantiate(game1Object);
        clonedObject.name = ClonesInteract ? game1Object.name : (game1Object.name + "(C." + clonedObjects + ")");
        clonedObject.SetActive(true);
        ObjectCloned[clonedObjects] = clonedObject;
        clonedObjects++;
        if (MultiplayerManager.isActive)
        {
            MultiplayerManager.instance.client.SendCheat("clonecharacter:" + index);
        }
    }

    public IEnumerator DeleteAllClones()
    {
        cheated = true;
        console.log("Deleting all clones...");
        while (clonedObjects > 0)
        {
            DeleteAClone();
            yield return null;
        }
        clonedObjects = 0;
        console.log("Done!");
        yield break;
    }

    private void Awake()
    {
        cheated = false;
    }

    private void Start()
    {
        scene = SceneManager.GetActiveScene().name;
        FOV.isOn = Settings.GetBool("FOVToggle", true);
        FOV.onValueChanged.AddListener((value) =>
        {
            Settings.SetBool("FOVToggle", value);
            Camera.main.fieldOfView = value ? (playerCollider.GetComponent<PlayerScript>().walkSpeed + 50f) : 60f;
        });
        if (scene != InputManager.IsSchoolScene()) return;
        UpUpPosition = GameObject.Find("ElevatorCollider (1) (up)").transform.position;
        UpPosition = GameObject.Find("ElevatorCollider (1)").transform.position;
        DownPosition = GameObject.Find("ElevatorCollider").transform.position;
    }

    private void OnDestroy()
    {
        cheated = false;
    }

    string scene;

    public IEnumerator DeleteAllClones()
    {
        cheated = true;
        console.log("Deleting all clones...");
        while (clonedObjects > 0)
        {
            DeleteAClone();
            yield return null;
        }
        clonedObjects = 0;
        console.log("Done!");
        yield break;
    }

    public void ButtonDeleteClones()
    {
        StartCoroutine(DeleteAllClones());
        if (MultiplayerManager.isActive)
        {
            MultiplayerManager.instance.client.SendCheat("deleteallclones");
        }
    }

    public void NavigateUpOrDown(bool up)
    {
        cheated = true;
        if (up)
        {
            if (playerCollider.transform.position.y >= 20) playerCollider.transform.position = new Vector3(UpUpPosition.x, 44f, UpUpPosition.z);
            else
                playerCollider.transform.position = new Vector3(UpPosition.x, 24f, UpPosition.z);
        }
        else
        {
            if (playerCollider.transform.position.y >= 40) playerCollider.transform.position = new Vector3(UpPosition.x, 24f, UpPosition.z);
            else
                playerCollider.transform.position = new Vector3(DownPosition.x, 4f, DownPosition.z);
        }
        if (MultiplayerManager.isActive)
        {
            MultiplayerManager.instance.client.SendCheat(up ? "navigateup" : "navigatedown");
        }
    }


    private void DeleteAClone()
    {
        Object.Destroy(ObjectCloned[0]);
        DeleteClone();
    }

    private void DeleteClone()
    {
        for (int i = 1; i < clonedObjects; i++)
        {
            ObjectCloned[i - 1] = ObjectCloned[i];
        }
        clonedObjects--;
    }

    public void OnCheatEnable()
    {
        speedField.SetTextWithoutNotify(playerCollider.GetComponent<PlayerScript>().walkSpeed.ToString());
        CheckForUpdateOfSlot();
    }

    public void ApplyCheatFromNetwork(string action)
    {
        if (action.StartsWith("item:")) { SetItem(int.Parse(action.Split(':')[1])); return; }
        if (action.StartsWith("unlimitedstamina:")) { SetUnlimitedStamina(bool.Parse(action.Split(':')[1])); return; }
        if (action.StartsWith("unlimiteditems:")) { SetUnlimitedItems(bool.Parse(action.Split(':')[1])); return; }
        if (action.StartsWith("speed:")) { SetSpeed(action.Split(':')[1]); return; }
        if (action == "navigateup") { NavigateUpOrDown(true); return; }
        if (action == "navigatedown") { NavigateUpOrDown(false); return; }
        if (action.StartsWith("clonecharacter:")) { CloneCharacter(int.Parse(action.Split(':')[1])); return; }
        if (action.StartsWith("characterstate:"))
        {
            var parts = action.Split(':');
            SetCharacterState(int.Parse(parts[1]), parts[2] == "1"); return;
        }
        if (action == "startevent") { StartEvent(); return; }
        if (action == "endevent") { EndEvent(); return; }
        if (action.StartsWith("chooseevent:")) { ChooseEvent(int.Parse(action.Split(':')[1])); return; }
        if (action == "deleteallclones") { StartCoroutine(DeleteAllClones()); return; }
    }
}