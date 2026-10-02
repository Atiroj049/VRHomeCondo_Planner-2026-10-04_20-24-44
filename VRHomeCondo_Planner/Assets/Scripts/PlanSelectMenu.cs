using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// เมนูเลือกแบบบ้าน/คอนโดก่อนเข้าสู่พื้นที่ VR (ส่วนที่ 3 ข้อ 1: "เลือกแบบบ้านหรือคอนโดจากเมนูก่อนเข้าสู่พื้นที่ VR")
/// วางไว้ใน Scene เริ่มต้น (MainMenu.unity) แต่ละปุ่มเรียก LoadPlan(sceneName)
///
/// ตั้งค่า Build Settings ให้มีทุก Scene ที่เกี่ยวข้อง:
/// 0: MainMenu, 1: Scene_CondoStudio, 2: Scene_HouseSmall
/// </summary>
public class PlanSelectMenu : MonoBehaviour
{
    public void LoadPlan(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadCondoStudio() => LoadPlan("Scene_CondoStudio");
    public void LoadHouseSmall() => LoadPlan("Scene_HouseSmall");

    public void BackToMainMenu() => LoadPlan("MainMenu");
}
