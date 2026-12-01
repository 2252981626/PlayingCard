using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

public class DailySignIn : MonoBehaviour
{
    public Button clickBtn;
    public static int currentDay;


    void Start()
    {
        clickBtn.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlayBtnMusic();
            OpenPanelBeforeEnteringGame();
        });
    }

    public static void OpenPanelBeforeEnteringGame()
    {
        UIManager.Instance.OpenUI<DailySignInPanel>(_callback: () =>
        {
            UIManager.Instance.GetUI<LobbyScenePanel>().lobbyLevelPanel.EnterGame();
        });
    }

    public static void OpenOnDailyLogin()
    {
        const string lastAutoOpenDateKey = "SignIn_LastAutoOpenDate";
        string today = GameManager.Instance.GetNowTime().ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        if (PlayerPrefs.GetString(lastAutoOpenDateKey, "") == today || CheckSignIn())
        {
            return;
        }

        UIManager.Instance.OpenUI<DailySignInPanel>();
        if (UIManager.Instance.GetUI<DailySignInPanel>(logIfMissing: false) == null)
        {
            return;
        }

        PlayerPrefs.SetString(lastAutoOpenDateKey, today);
        PlayerPrefs.Save();
    }

    public void RefreshUI()
    {
       
    }

    public static void SignIn(int _day)
    {
        DateTime currentDate = GameManager.Instance.GetNowTime();
        PlayerPrefs.SetString("SignIn_LastDate", GameManager.DateTimeToTimeStamp(currentDate).ToString());
        PlayerPrefs.SetInt("SignIn_CurrentDay", _day);
        //PlayerPrefs.Save();
    }

    public static bool CheckSignIn()
    {
        currentDay = Mathf.Clamp(PlayerPrefs.GetInt("SignIn_CurrentDay", 0), 0, 7);

        string lastDate = PlayerPrefs.GetString("SignIn_LastDate", "");
        long todayStart = GameManager.DateTimeToTimeStamp(GameManager.Instance.GetNowTime().Date);
        if (currentDay > 0 && long.TryParse(lastDate, out long lastSignInTime) && lastSignInTime >= todayStart)
        {
            return true;
        }

        if (currentDay == 7)
        {
            currentDay = 0;
        }

        return false;
    }


}
