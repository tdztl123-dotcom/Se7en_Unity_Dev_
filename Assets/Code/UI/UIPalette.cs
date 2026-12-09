using UnityEngine;

// Bảng màu thống nhất của giao diện (Design System). Mọi màn hình UI dùng chung các màu này.
public static class UIPalette
{
    public static readonly Color Primary = FromHex(0xFFC145);        // Hành động chính (nút, điểm nhấn)
    public static readonly Color PrimaryHover = FromHex(0xFFD271);
    public static readonly Color PrimaryPressed = FromHex(0xE6A92E);
    public static readonly Color Secondary = FromHex(0x7AA2FF);      // Điểm nhấn phụ, viền khi hover
    public static readonly Color Background = FromHex(0x0B0F18, 0.72f); // Lớp nền tối phía sau popup
    public static readonly Color Surface = FromHex(0x161C2A, 0.92f);    // Thẻ, panel
    public static readonly Color SurfaceRaised = FromHex(0x242D42);     // Phím, nút phụ
    public static readonly Color TextPrimary = FromHex(0xF5F7FA);
    public static readonly Color TextSecondary = FromHex(0xA9B3C7);
    public static readonly Color TextOnPrimary = FromHex(0x1A1F2B);
    public static readonly Color Success = FromHex(0x34D399);
    public static readonly Color Warning = FromHex(0xFF8A3D);
    public static readonly Color Danger = FromHex(0xFF5A5F);

    // Chuyển mã màu dạng 0xRRGGBB sang Color.
    public static Color FromHex(int rgb, float alpha = 1f)
    {
        return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, alpha);
    }
}
