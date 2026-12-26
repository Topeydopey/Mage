using UnityEngine;

/// <summary>
/// Root of everything that lives for the whole game: scene transitions and ambience.
/// It is created before the first scene loads, so any level can be played directly from the editor.
/// </summary>
public sealed class GameManager : MonoBehaviour
{
    private const string PrefabName = "Game Systems";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        DontDestroyOnLoad(Instantiate(Resources.Load<GameManager>(PrefabName)).gameObject);
    }
}
