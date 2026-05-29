using UnityEngine;
using System.IO;

public class GameResetter : MonoBehaviour
{
    // เมื่อกดปุ่มนี้ในหน้า Inspector เกมจะถูกล้างค่าทันที
    [ContextMenu("Reset Game Data")]
    public void ResetAllData()
    {
        // 1. ลบไฟล์ JSON ที่เก็บค่าดาว/เหรียญ
        string path = Application.persistentDataPath + "/player_save.json";
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log("ลบไฟล์ Save แล้ว: " + path);
        }

        // 2. ลบค่า PlayerPrefs ทั้งหมด
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("ล้าง PlayerPrefs เรียบร้อย!");
    }
}