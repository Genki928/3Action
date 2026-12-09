using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResultUI : MonoBehaviour
{
    [SerializeField] Button TitleButton;
    [SerializeField] Button GameButton;

    [Header("オーディオ")]
    [SerializeField] AudioClip moveSelect;
    [SerializeField] AudioClip decision;

    private bool isTiteSelected = true;
    //左スティックの連続入力防止
    private bool isStickInput = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SelectButton(TitleButton);
    }

    // Update is called once per frame
    void Update()
    {
        if (Gamepad.current != null)
        {
            Vector2 stick = Gamepad.current.leftStick.ReadValue();

            if (stick.x < -0.5f)
            {
                isTiteSelected = true;
                SelectButton(TitleButton);
            }
            else if (stick.x > 0.5f)
            {
                isTiteSelected = false;
                SelectButton(GameButton);
            }
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            isTiteSelected=true;
            SoundManager.Instance.PlaySE(moveSelect);
            SelectButton(TitleButton);

        }

        if(Input.GetKeyDown(KeyCode.D))
        {
            isTiteSelected = false;
            SoundManager.Instance.PlaySE(moveSelect);
            SelectButton(GameButton);
           
        }
        if(Input.GetKeyDown(KeyCode.Return) || (Gamepad.current != null &&
         Gamepad.current.buttonSouth.wasPressedThisFrame))
        {
            GameObject selected = EventSystem.current.currentSelectedGameObject;
            SoundManager.Instance.PlaySE(decision);
            if (selected != null)
            {
                ExecuteEvents.Execute(
                    selected,
                    new BaseEventData(EventSystem.current),
                    ExecuteEvents.submitHandler);
            }
            if(isTiteSelected==true)
            {
                SceneManager.LoadScene("Title");
            }
            if (isTiteSelected==false)
            {
                SceneManager.LoadScene("StageSelectScene");
            }
        }
    }
    private void SelectButton(Button button)
    {
        EventSystem.current.SetSelectedGameObject(button.gameObject);
    }
}
