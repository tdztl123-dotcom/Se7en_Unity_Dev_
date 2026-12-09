using UnityEngine;
using UnityEngine.EventSystems;

// Tiện ích kiểm tra con trỏ chuột có đang nằm trên một phần tử UI nhận click hay không.
// Player và Camera dùng chung để không xoay khi người chơi đang thao tác với UI.
public static class PointerOverUI
{
    private static int cachedFrame = -1;
    private static bool cachedResult;

    // Trả về true nếu con trỏ đang nằm trên UI; kết quả được lưu lại trong cùng một khung hình.
    public static bool IsPointerOverUI()
    {
        if (cachedFrame != Time.frameCount)
        {
            cachedFrame = Time.frameCount;
            cachedResult = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }

        return cachedResult;
    }
}
