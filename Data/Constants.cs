namespace Serbanat_Andreea_Lab7.Data;

public static class Constants
{
    // portul profilului http din launchSettings.json al proiectului ShoppingListAPI
    public static string BaseAddress =
        DeviceInfo.Platform == DevicePlatform.Android
            ? "http://10.0.2.2:5205/"
            : "http://localhost:5205/";
}
