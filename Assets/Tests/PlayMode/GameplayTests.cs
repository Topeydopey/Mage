using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

/// <summary>Plays the real levels with simulated input. Any error in the console also fails the test.</summary>
public sealed class GameplayTests
{
    private const int Level1 = 0, Level2 = 1, Level3 = 2, Level4 = 3, Level5 = 4, Level6 = 5, End = 6;
    private const int GroundMask = 1 << 7;

    private static readonly int[] AllScenes = { 0, 1, 2, 3, 4, 5, 6 };

    private Keyboard keyboard;
    private Mouse mouse;

    private static PlayerMovement2D Player => Object.FindAnyObjectByType<PlayerMovement2D>();
    private static int CurrentScene => SceneManager.GetActiveScene().buildIndex;

    [OneTimeSetUp]
    public void AddDevices()
    {
        Application.runInBackground = true;
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        InputSystem.settings.editorInputBehaviorInPlayMode =
            InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        keyboard = InputSystem.AddDevice<Keyboard>();
        mouse = InputSystem.AddDevice<Mouse>();
    }

    [OneTimeTearDown]
    public void RemoveDevices()
    {
        InputSystem.RemoveDevice(keyboard);
        InputSystem.RemoveDevice(mouse);
    }

    [TearDown]
    public void ReleaseInput()
    {
        Time.timeScale = 1f;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        InputSystem.QueueStateEvent(mouse, new MouseState());
    }

    [UnityTest]
    public IEnumerator Scene_loads_with_everything_it_needs([ValueSource(nameof(AllScenes))] int scene)
    {
        yield return Open(scene);
        yield return new WaitForSeconds(0.5f);

        Assert.That(Player, Is.Not.Null, "player");
        Assert.That(Camera.main, Is.Not.Null, "camera");
        Assert.That(Object.FindObjectsByType<LevelExitTrigger2D>(FindObjectsSortMode.None), Has.Length.EqualTo(1), "exit");

        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                Assert.That(t.GetComponents<Component>(), Has.None.Null, $"missing script on {t.name}");
    }

    [UnityTest]
    public IEnumerator Player_walks_and_jumps()
    {
        yield return Open(Level1);
        yield return Until(() => Player.IsGrounded, "player lands");
        yield return new WaitForSeconds(0.3f);
        Vector3 start = Player.transform.position;

        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
        yield return Until(() => Player.transform.position.x > start.x + 1f, "player walks right");

        yield return Press(Key.Space);
        yield return Until(() => Player.transform.position.y > start.y + 2f, "player jumps two blocks high");
    }

    [UnityTest]
    public IEnumerator Platform_wakes_up_can_be_dragged_and_switches_off_on_jump()
    {
        yield return Open(Level1);
        DraggablePlatform platform = Platforms().OrderBy(p => p.transform.position.x).First();
        Assert.That(platform.IsActive, Is.False);
        yield return Until(() => platform.IsActive, "platform wakes up");

        Vector2 start = platform.transform.position;
        Vector2 target = start + Vector2.up * 2f;
        yield return Point(start, MouseButton.Left);
        yield return Point(target, MouseButton.Left);
        Assert.That(Vector2.Distance(platform.transform.position, target), Is.LessThan(0.3f), "platform follows the pointer");

        yield return Press(Key.Space);
        Assert.That(platform.IsActive, Is.False, "jumping switches platforms off");
    }

    [UnityTest]
    public IEnumerator Platform_lands_where_it_is_released_even_after_a_stutter()
    {
        yield return Open(Level1);
        DraggablePlatform platform = Platforms().OrderBy(p => p.transform.position.x).First();
        yield return Until(() => platform.IsActive, "platform wakes up");

        Vector2 start = platform.transform.position;
        Vector2 target = start + Vector2.up * 2f;
        yield return Point(start, MouseButton.Left);
        yield return Point(target);
        Assert.That(Vector2.Distance(platform.transform.position, target), Is.LessThan(0.3f));
    }

    [UnityTest]
    public IEnumerator Inhibitor_blocks_its_platform_until_a_fireball_destroys_it()
    {
        yield return Open(Level2);
        DraggablePlatform platform = Platforms().Single();
        Time.timeScale = 5f;
        yield return new WaitForSeconds(5f);
        Assert.That(platform.IsActive, Is.False, "inhibitor keeps the platform off");
        Time.timeScale = 1f;

        Inhibitor inhibitor = Object.FindAnyObjectByType<Inhibitor>();
        yield return ShootAt(inhibitor.transform, MouseButton.Right);
        yield return Until(() => inhibitor == null, "inhibitor is destroyed");
        yield return Until(() => platform.IsActive, "platform wakes up afterwards");
    }

    [UnityTest]
    public IEnumerator Suspended_platform_drops_once_the_inhibitor_is_gone()
    {
        yield return Open(Level3);
        Rigidbody2D suspended = Platforms().Select(p => p.GetComponent<Rigidbody2D>()).Single(b => b.position.y > 0f);
        yield return new WaitForSeconds(0.5f);
        Assert.That(suspended.bodyType, Is.EqualTo(RigidbodyType2D.Kinematic));

        Object.Destroy(Object.FindAnyObjectByType<Inhibitor>().gameObject);
        yield return Until(() => suspended.bodyType == RigidbodyType2D.Dynamic, "platform comes loose");
    }

    [UnityTest]
    public IEnumerator Fireball_knocks_blocks_loose()
    {
        yield return Open(Level5);
        Rigidbody2D block = Object.FindObjectsByType<DestructibleBlock>(FindObjectsSortMode.None)
            .Select(b => b.GetComponent<Rigidbody2D>()).OrderBy(b => b.position.x).First();
        yield return ShootAt(block.transform, null);
        yield return Until(() => block.bodyType == RigidbodyType2D.Dynamic, "block falls");
    }

    [UnityTest]
    public IEnumerator Restarting_during_slow_motion_returns_to_normal_speed()
    {
        yield return Open(Level4);
        PlayerMovement2D before = Player;
        yield return Press(Key.Q);
        Assert.That(Time.timeScale, Is.EqualTo(0.2f).Within(0.001f));

        yield return Press(Key.R);
        yield return Until(() => before == null && Player != null, "level restarts");
        Assert.That(CurrentScene, Is.EqualTo(Level4));
        Assert.That(Time.timeScale, Is.EqualTo(1f));
    }

    [UnityTest]
    public IEnumerator Spikes_restart_the_level()
    {
        yield return Open(Level4);
        PlayerMovement2D before = Player;
        Teleport(GameObject.FindWithTag("Obstacle").transform.position);
        yield return Until(() => before == null && Player != null, "level restarts");
        Assert.That(CurrentScene, Is.EqualTo(Level4));
    }

    [UnityTest]
    public IEnumerator Exit_works_while_the_level_is_still_fading_in()
    {
        SceneTransitionManager.Instance.LoadScene(Level1);
        yield return Until(() => !SceneTransitionManager.Instance.IsLoading, "level 1 loads");
        yield return null;
        Teleport(Object.FindAnyObjectByType<LevelExitTrigger2D>().transform.position);
        yield return Until(() => CurrentScene == Level2, "level 2 loads");
    }

    [UnityTest]
    public IEnumerator Falling_out_of_the_last_scene_returns_to_the_start()
    {
        yield return Open(End);
        Teleport(Object.FindAnyObjectByType<QuitBorder>().transform.position + Vector3.up * 2f);
        yield return Until(() => CurrentScene == Level1, "game starts over");
    }

    /// <summary>A place where the player works out the puzzle, and what has to be on screen from there.</summary>
    public readonly struct View
    {
        public readonly int Scene;
        public readonly Vector2 Player, Target;
        private readonly string what;

        public View(int scene, Vector2 player, Vector2 target, string what)
        {
            Scene = scene;
            Player = player;
            Target = target;
            this.what = what;
        }

        public override string ToString() => $"level {Scene + 1}, {what}";
    }

    private static readonly View[] Views =
    {
        new(Level3, new Vector2(4f, -2.5f), new Vector2(7.03f, 2.56f), "suspended platform"),
        new(Level4, new Vector2(-8.59f, 1.42f), new Vector2(-6f, -3.5f), "platform below the start"),
        new(Level4, new Vector2(-4.6f, 0.5f), new Vector2(2.5f, 4.44f), "second inhibitor"),
        new(Level5, new Vector2(4f, -2.5f), new Vector2(7.5f, 2.5f), "platform above"),
        new(Level5, new Vector2(4f, -2.5f), new Vector2(10.5f, 1.5f), "blocks"),
        new(Level6, new Vector2(8.69f, -0.5f), new Vector2(10.32f, 4.49f), "exit door"),
        new(Level6, new Vector2(0f, -0.5f), new Vector2(0.06f, 3.48f), "platform in the ceiling"),
        new(Level6, new Vector2(-14f, -2.5f), new Vector2(-19f, 4f), "platform behind the blocks"),
        new(Level6, new Vector2(0f, -0.5f), new Vector2(8f, 6.2f), "inhibitor"),
    };

    [UnityTest]
    public IEnumerator Camera_shows_the_puzzle([ValueSource(nameof(Views))] View view)
    {
        yield return Open(view.Scene);
        yield return LookFrom(view.Player, 960, 540);

        // The camera sways like a handheld one, so watch for a while instead of checking a single frame.
        for (float t = 0f; t < 1f; t += Time.deltaTime)
        {
            Vector2 point = Camera.main.WorldToViewportPoint(view.Target);
            Assert.That(point.x, Is.InRange(0f, 1f), "left to right");
            Assert.That(point.y, Is.InRange(0f, 1f), "bottom to top");
            yield return null;
        }
    }

    [UnityTest]
    public IEnumerator Last_inhibitor_can_be_hit_from_under_the_platform_it_points_at()
    {
        yield return Open(Level6);
        Inhibitor inhibitor = Object.FindAnyObjectByType<Inhibitor>();
        DraggablePlatform platform = Platforms().OrderBy(p => p.transform.position.x).Last();
        yield return LookFrom(new Vector2(0f, -0.5f), Screen.width, Screen.height);

        yield return Point(inhibitor.transform.position, MouseButton.Right);
        for (float t = 0f; t < 1.6f && inhibitor != null; t += Time.deltaTime)
            yield return Point(inhibitor.transform.position);

        yield return Until(() => inhibitor == null, "inhibitor is destroyed");
        yield return Until(() => platform.IsActive, "platform wakes up afterwards");
    }

    [UnityTest]
    public IEnumerator Camera_shows_as_much_from_side_to_side_in_a_narrow_window()
    {
        yield return Open(Level4);
        yield return LookFrom(Player.transform.position, 960, 540);
        float wide = Camera.main.orthographicSize * Camera.main.aspect;
        yield return LookFrom(Player.transform.position, 600, 600);
        float narrow = Camera.main.orthographicSize * Camera.main.aspect;

        Assert.That(narrow, Is.EqualTo(wide).Within(0.05f));
    }

    private static DraggablePlatform[] Platforms() =>
        Object.FindObjectsByType<DraggablePlatform>(FindObjectsSortMode.None);

    private static IEnumerator Open(int scene)
    {
        yield return Until(() => !SceneTransitionManager.Instance.IsLoading, "previous transition ends");
        yield return SceneManager.LoadSceneAsync(scene);
        yield return null;
    }

    private static IEnumerator Until(Func<bool> condition, string what, float timeout = 8f)
    {
        float deadline = Time.realtimeSinceStartup + timeout;

        while (!condition())
        {
            Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), $"timed out waiting: {what}");
            yield return null;
        }
    }

    /// <summary>Holds the player still, renders at the given window size and lets the camera catch up.</summary>
    private static IEnumerator LookFrom(Vector2 position, int width, int height)
    {
        Player.GetComponent<Rigidbody2D>().simulated = false;
        Player.transform.position = position;
        Camera.main.targetTexture = RenderTexture.GetTemporary(width, height, 24);
        Time.timeScale = 5f;
        yield return new WaitForSeconds(5f);
        Time.timeScale = 1f;
    }

    private static void Teleport(Vector2 position)
    {
        Player.transform.position = position;
        Player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
    }

    private IEnumerator Press(Key key)
    {
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
        yield return null;
        yield return null;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        yield return null;
    }

    private IEnumerator Point(Vector2 world, MouseButton? button = null)
    {
        var state = new MouseState { position = Camera.main.WorldToScreenPoint(world) };
        InputSystem.QueueStateEvent(mouse, button.HasValue ? state.WithButton(button.Value) : state);
        yield return null;
        yield return null;
    }

    /// <summary>Holds the player at a spot with a clear shot at the target, then fires with the mouse or the F key.</summary>
    private IEnumerator ShootAt(Transform target, MouseButton? button)
    {
        Vector2 goal = target.position;
        Vector2 direction = Enumerable.Range(0, 16)
            .Select(i => (Vector2)(Quaternion.Euler(0f, 0f, i * 22.5f) * Vector2.right))
            .First(d => !Physics2D.Linecast(goal + d * 0.8f, goal + d * 3.6f, GroundMask));

        Player.GetComponent<Rigidbody2D>().simulated = false;
        Player.transform.position = goal + direction * 3.5f;
        yield return new WaitForSeconds(1.5f);

        yield return Point(goal);
        if (button.HasValue)
            yield return Point(goal, button);
        else
            yield return Press(Key.F);

        // Keep aiming: the camera sways a little while the rune is being drawn.
        for (float t = 0f; t < 1.6f; t += Time.deltaTime)
            yield return Point(goal);
    }
}
