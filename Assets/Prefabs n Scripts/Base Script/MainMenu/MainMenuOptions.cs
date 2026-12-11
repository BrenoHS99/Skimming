using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MainMenuOptions : MonoBehaviour
{
    private void Start()
    {
        Time.timeScale = 1f;
    }

    private enum MenuOptions
    {
        start,
        config,
        credits,
        exit,
        leaveCredits
    }

    private MenuOptions menuButton;

    public void StartButton(int menuButtonSelect)
    {
        switch (menuButtonSelect)
        {
            case 0:
                menuButton = MenuOptions.start;
                break;
			case 1:
				menuButton = MenuOptions.config;
				break;
			case 2:
				menuButton = MenuOptions.credits;
                break;
            case 3:
				menuButton = MenuOptions.exit;
				break;
            case 4:
                menuButton = MenuOptions.leaveCredits;
                break;
            default:
                menuButton = MenuOptions.exit;
                break;
		}

        if (menuButton == MenuOptions.start)
        {
            SceneManager.LoadScene(3);
        }
        if (menuButton == MenuOptions.credits)
        {
            SceneManager.LoadScene(13);
        }
        if (menuButton == MenuOptions.exit)
		{
            Application.Quit();
		}
        if (menuButton == MenuOptions.leaveCredits)
        {
            SceneManager.LoadScene(0);
        }
    }

    public void SelectButton(string name)
    {
        GameObject canvas = GameObject.FindWithTag("Canvas");

		GameObject menuButton = canvas.transform.Find(name).gameObject;

        Animator animController = menuButton.GetComponent<Animator>();

        animController.SetBool("selected", true);
    }

	public void UnselectButton(string name)
	{
		GameObject canvas = GameObject.FindWithTag("Canvas");
		GameObject menuButton = canvas.transform.Find(name).gameObject;

		Animator animController = menuButton.GetComponent<Animator>();

		animController.SetBool("selected", false);
	}
}
