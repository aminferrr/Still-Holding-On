using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameData {
    public static int CurrentDay {
        get => PlayerPrefs.GetInt("Day", 1);
        set => PlayerPrefs.SetInt("Day", value);
    }
    public static bool IsTrashDefeated {
        get => PlayerPrefs.GetInt("TrashDefeated", 0) == 1;
        set => PlayerPrefs.SetInt("TrashDefeated", value ? 1 : 0);
    }
}