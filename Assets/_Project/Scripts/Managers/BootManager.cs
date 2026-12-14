using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Photon.Realtime;

public class BootManager : MonoBehaviour
{
    private const string USERNAME_SCENE = "UserNameScreen";
    private const string USERNAME_KEY = "PlayerUsername";

    private IEnumerator Start()
    {
        Texture2D splashTexture = Resources.Load<Texture2D>("GF1_Splash");
        if (splashTexture == null)
        {
            SceneManager.LoadScene(USERNAME_SCENE);
            yield break;
        }

        GameObject canvasObject = new GameObject("GF1 Splash Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleToFit;
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject imageObject = new GameObject("GF1 Approved Splash");
        imageObject.transform.SetParent(canvasObject.transform, false);
        Image image = imageObject.AddComponent<Image>();
        image.sprite = Sprite.Create(
            splashTexture,
            new Rect(0, 0, splashTexture.width, splashTexture.height),
            new Vector2(0.5f, 0.5f));
        image.preserveAspect = true;
        RectTransform rect = image.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        while (!WasSplashTapped())
            yield return null;

        Destroy(canvasObject);
        SceneManager.LoadScene(USERNAME_SCENE);
    }

    private bool WasSplashTapped()
    {
        if (Input.GetMouseButtonDown(0))
            return true;

        return Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began;
    }

    public static void SaveUsername(string username)
    {
        PlayerPrefs.SetString(USERNAME_KEY, username);
        PlayerPrefs.Save();
        GameManager.Instance.LocalPlayerName = username;
        GameManager.Instance.LocalPlayerId = username;
        Photon.Pun.PhotonNetwork.NickName = username;
        Photon.Pun.PhotonNetwork.AuthValues = new AuthenticationValues(username);
    }
}
