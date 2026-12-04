using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;  
public class DialogueBox : MonoBehaviour
{
 public GameObject panel;
 public TMP_Text nameText;
 public TMP_Text bodyText;
 public GameObject choicePanel;
 public TMP_Text choiceText1;
 public TMP_Text choiceText2;
 public bool isOpen = false;
 public Talk nearTalk;
 public Door nearDoor;
 private Talk current;
 private int index = 0;
 private bool choosing = false;
 public Image portraitImage;
 public AudioSource nextSound;
 void Update()
 {
    if (Time.timeScale == 0f) { return; }
  Keyboard kb = Keyboard.current;
  if (choosing)
  {
   if (kb.digit1Key.wasPressedThisFrame) { Choose(1); }
   else if (kb.digit2Key.wasPressedThisFrame) { Choose(2); }
  }
  else if (kb.eKey.wasPressedThisFrame)
  {
   if (isOpen) { Next(); }
   else if (nearTalk != null) { Open(nearTalk); }
   else if (nearDoor != null) { nearDoor.Use(); } 
  }
 }
 public void Open(Talk talk)
 {
  current = talk;
  index = 0;
  isOpen = true;
  panel.SetActive(true);
  ShowLine();
 }
 void ShowLine()
 {
  nextSound.Play();
  nameText.text = current.lines[index].speaker;
  bodyText.text = current.lines[index].text;
  bool last = index == current.lines.Length - 1;
  Sprite face = current.lines[index].portrait;
  portraitImage.sprite = face;
  portraitImage.gameObject.SetActive(face != null);
  if (last && current.choice1 != "") { ShowChoices(); }
 }
void Next()
{
    index += 1;
    if (index < current.lines.Length) { ShowLine(); }
    else
    {
        Talk ended = current;
        Close();
        ended.onEnd.Invoke();
    }
}
 void ShowChoices()
 {
  choosing = true;
  choiceText1.text = "1. " + current.choice1;
  choiceText2.text = "2. " + current.choice2;
  choicePanel.SetActive(true);
 }
 void Choose(int number)
 {
  Talk chosen = current;
  Close();
  if (number == 1) { chosen.onChoice1.Invoke(); }
  else { chosen.onChoice2.Invoke(); }
 }
 void Close()
 {
  choosing = false;
  isOpen = false;
  panel.SetActive(false);
  choicePanel.SetActive(false);
 }
}
