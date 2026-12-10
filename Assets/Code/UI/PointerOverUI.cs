using UnityEngine.EventSystems;

// Kiểm tra con trỏ chuột có đang nằm trên UI không.
// PlayerController và CameraFollow dùng chung để không xoay khi người chơi đang click UI.
public static class PointerOverUI
{
    public static bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
