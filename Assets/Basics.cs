using UnityEngine;

public class Basics : MonoBehaviour
{
    public static Vector2 MinScreen()
    {
        Vector2 minimalScreen = Camera.main.ScreenToWorldPoint(Vector2.zero);
        return minimalScreen;
    }

    public static Vector2 MaxScreen()
    {
        Vector2 maxScreen = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));
        return maxScreen;
    }
}
