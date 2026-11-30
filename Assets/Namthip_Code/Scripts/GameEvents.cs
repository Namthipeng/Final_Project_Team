using System;

public static class GameEvents
{
    public static event Action<int, int> OnPlayerHealthChanged;

    // เก็บค่าล่าสุดไว้ เผื่อ UI โหลดทีหลังแล้วพลาด event แรก
    public static int LastHealth { get; private set; }
    public static int LastMaxHealth { get; private set; }

    public static event Action<int, int, bool> OnPlayerAmmoChanged;

    public static int LastAmmo { get; private set; }
    public static int LastReserve { get; private set; }
    public static bool LastReloading { get; private set; }

    public static void PlayerAmmoChanged(int current, int reserve, bool reloading)
    {
        LastAmmo = current;
        LastReserve = reserve;
        LastReloading = reloading;
        OnPlayerAmmoChanged?.Invoke(current, reserve, reloading);
    }

    public static void PlayerHealthChanged(int current, int max)
    {
        LastHealth = current;
        LastMaxHealth = max;
        OnPlayerHealthChanged?.Invoke(current, max);
    }
}
