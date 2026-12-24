using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>The thief standing in the locker screen, seen by a camera of its own. Drag to turn it around.</summary>
public class LockerStage : MonoBehaviour, IDragHandler
{
    private const float Below = -80f;

    private GameObject stage, thief;
    private Camera view;
    private RenderTexture picture;
    private float turn = -18f, look, dragged = -9f;

    public static LockerStage Make(RawImage on, Color background)
    {
        var made = on.gameObject.AddComponent<LockerStage>();
        made.Build(on, background);
        return made;
    }

    private void Build(RawImage on, Color background)
    {
        LockerArt art = LockerArt.Current;
        Vector2 size = on.rectTransform.sizeDelta * 2f;
        picture = new RenderTexture((int)size.x, (int)size.y, 24) { antiAliasing = 4, name = "Locker" };
        on.texture = picture;

        stage = new GameObject("Locker stage");
        stage.transform.position = Vector3.up * Below;
        thief = Instantiate(art.Thief, stage.transform);
        var animator = thief.GetComponent<Animator>();
        animator.runtimeAnimatorController = art.Standing;
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        // The rest of the game stands still while a screen is open.
        animator.updateMode = AnimatorUpdateMode.UnscaledTime;
        if (thief.TryGetComponent(out LODGroup levels)) levels.ForceLOD(0);

        view = new GameObject("Locker camera").AddComponent<Camera>();
        view.transform.SetParent(stage.transform, false);
        view.targetTexture = picture;
        view.clearFlags = CameraClearFlags.SolidColor;
        view.backgroundColor = background;
        view.fieldOfView = 23.5f;
        view.nearClipPlane = 0.1f;
        view.farClipPlane = 8f;

        Lamp(new Vector3(1.6f, 2.6f, 2.4f), 9f, new Color(1f, 0.95f, 0.86f));
        Lamp(new Vector3(-2.2f, 1.6f, 1.6f), 4f, new Color(0.85f, 0.92f, 1f));
        Lamp(new Vector3(0f, 2.4f, -2.2f), 5f, new Color(1f, 0.88f, 0.7f));
        Aim();
    }

    private void Lamp(Vector3 at, float power, Color color)
    {
        var lamp = new GameObject("Lamp").AddComponent<Light>();
        lamp.transform.SetParent(stage.transform, false);
        lamp.transform.localPosition = at;
        lamp.type = LightType.Point;
        lamp.range = 7f;
        lamp.intensity = power;
        lamp.color = color;
    }

    /// <summary>Puts these on, and turns the back to the camera for a bag.</summary>
    public void Show(ICollection<string> worn, bool back)
    {
        ThiefLook.Dress(thief, worn);
        look = back ? 158f : -18f;
        dragged = -9f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        turn -= eventData.delta.x * 0.45f;
        dragged = Time.unscaledTime;
    }

    private void Update()
    {
        // Goes back to the best side a while after being let go.
        if (Time.unscaledTime - dragged > 2.5f) turn = Mathf.LerpAngle(turn, look, 1f - Mathf.Exp(-5f * Time.unscaledDeltaTime));
        Aim();
    }

    private void Aim()
    {
        thief.transform.localRotation = Quaternion.Euler(0f, turn, 0f);
        view.transform.localPosition = new Vector3(0f, 1.16f, 4.55f);
        view.transform.localRotation = Quaternion.Euler(3f, 180f, 0f);
    }

    private void OnDestroy()
    {
        if (view != null) view.targetTexture = null;
        if (stage != null) Destroy(stage);
        if (picture != null)
        {
            picture.Release();
            Destroy(picture);
        }
    }
}
