using System;
using SnackShack.Online;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Signing in, and the account page in Settings.</summary>
public partial class GameHUD
{
    private enum EForm { SignIn, Create, Forgot, Reset, Verify }

    /// <summary>Someone is writing in a field, so letters aren't controls.</summary>
    public static bool IsTyping
    {
        get
        {
            GameObject chosen = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            return chosen != null && chosen.TryGetComponent(out TMP_InputField field) && field.isFocused;
        }
    }

    /// <summary>The first screen on a device nobody has signed in on.</summary>
    public void ShowSignIn() => ShowForm(EForm.SignIn, "", null);

    private void ShowForm(EForm form, string email, string note)
    {
        OpenOverlay(null);
        overlay.GetComponent<Image>().color = new Color(0.1f, 0.06f, 0.04f, 0.45f);
        bool create = form == EForm.Create, verify = form == EForm.Verify, forgot = form == EForm.Forgot, reset = form == EForm.Reset;

        Transform panel = AddDialog(new Vector2(560f, 560f), Vector2.zero);
        TextMeshProUGUI title = AddTitle(panel, create ? "Join the gang" : verify ? "Check your email" : forgot || reset ? "New password" : "Who goes there?", 58, Tomato);
        Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -46f), new Vector2(500f, 66f));
        string says = create ? "Your loot is saved online, so you never lose it."
            : verify ? $"We sent a six-digit code to\n{email}"
            : forgot ? "We'll email you a code."
            : reset ? $"We sent a six-digit code to\n{email}"
            : "Sign in once. After that you can play offline too.";
        TextMeshProUGUI text = AddBody(panel, says, 20, Ink);
        Place(text.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -114f), new Vector2(500f, 56f));

        float y = -182f;
        TMP_InputField address = null, code = null, password = null;
        if (!verify && !reset) { address = AddField(panel, "Email", y, TMP_InputField.ContentType.EmailAddress); address.text = email; y -= 68f; }
        if (verify || reset) { code = AddField(panel, "Code", y, TMP_InputField.ContentType.IntegerNumber); y -= 68f; }
        if (!verify && !forgot) { password = AddField(panel, reset || create ? "New password" : "Password", y, TMP_InputField.ContentType.Password); y -= 68f; }

        TextMeshProUGUI message = AddBody(panel, note ?? "", 18, Tomato);
        Place(message.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, y + 2f), new Vector2(500f, 48f));

        bool busy = false;
        async void Go()
        {
            if (busy) return;
            string at = address != null ? address.text.Trim() : email, secret = password != null ? password.text : "", digits = code != null ? code.text.Trim() : "";
            if (address != null && !at.Contains("@")) { message.text = "Type your email address."; return; }
            if (code != null && digits.Length == 0) { message.text = "Type the code from the email."; return; }
            if (password != null && secret.Length == 0) { message.text = "Type a password."; return; }
            busy = true;
            message.text = "One moment...";
            string error = form switch
            {
                EForm.Create => await Account.Register(at, secret),
                EForm.Verify => await Account.VerifyEmail(digits),
                EForm.Forgot => await Account.ForgotPassword(at),
                EForm.Reset => await Account.ResetPassword(at, digits, secret),
                _ => await Account.Login(at, secret)
            };
            busy = false;
            if (panel == null) return;
            if (error != null) { message.text = error; return; }
            if (forgot) ShowForm(EForm.Reset, at, null);
            else if (create) ShowForm(EForm.Verify, at, await Account.SendCode());
            else Enter();
        }

        AddButton(panel, create ? "Create account" : verify ? "Verify" : forgot ? "Send code" : reset ? "Save" : "Sign in", Mustard, new Vector2(0f, 100f), new Vector2(360f, 68f), Go, 0.1f);
        if (form == EForm.SignIn)
        {
            AddButton(panel, "New here?", Paper, new Vector2(-120f, 28f), new Vector2(220f, 56f), () => ShowForm(EForm.Create, address.text, null), 0.14f);
            AddButton(panel, "Forgot password", Paper, new Vector2(120f, 28f), new Vector2(220f, 56f), () => ShowForm(EForm.Forgot, address.text, null), 0.17f);
        }
        else if (verify)
        {
            AddButton(panel, "Send again", Paper, new Vector2(-120f, 28f), new Vector2(220f, 56f), async () =>
            {
                string error = await Account.SendCode();
                if (panel != null) message.text = error ?? "Sent. Look in your spam folder too.";
            }, 0.14f);
            AddButton(panel, "Later", Paper, new Vector2(120f, 28f), new Vector2(220f, 56f), Enter, 0.17f);
        }
        else AddButton(panel, "Back", Paper, new Vector2(0f, 28f), new Vector2(220f, 56f), ShowSignIn, 0.14f);

        var fields = panel.gameObject.AddComponent<FieldKeys>();
        fields.Fields = panel.GetComponentsInChildren<TMP_InputField>();
        fields.Submit = Go;
    }

    /// <summary>Into the apartment, with the game that belongs to whoever signed in.</summary>
    private static void Enter() => GameManager.Instance.ReturnToMissions();

    private void ShowAccount(UnityEngine.Events.UnityAction back)
    {
        OpenOverlay(null);
        Transform panel = AddDialog(new Vector2(560f, 520f), Vector2.zero);
        TextMeshProUGUI title = AddTitle(panel, "Account", 60, Tomato);
        Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -46f), new Vector2(480f, 66f));
        TextMeshProUGUI who = AddBody(panel, Account.Session.Email, 24, Ink);
        Place(who.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -120f), new Vector2(500f, 34f));
        TextMeshProUGUI state = AddBody(panel, "", 18, Ink);
        Place(state.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -156f), new Vector2(500f, 52f));
        Live(state, () => Account.Expired ? "You were signed out. Sign in again to save online."
            : Progress.Waiting == 0 ? "Everything is saved online."
            : "Saved on this device. It goes online when there's internet.");

        if (Account.Expired) AddButton(panel, "Sign in again", Leaf, new Vector2(0f, 240f), new Vector2(360f, 62f), () => ShowForm(EForm.SignIn, Account.Session.Email, null), 0.06f);
        else if (!Account.Session.EmailVerified) AddButton(panel, "Verify email", Leaf, new Vector2(0f, 240f), new Vector2(360f, 62f), async () =>
        {
            string error = await Account.SendCode();
            if (panel != null) ShowForm(EForm.Verify, Account.Session.Email, error);
        }, 0.06f);
        AddButton(panel, "Sign out", Paper, new Vector2(0f, 168f), new Vector2(360f, 62f), async () =>
        {
            state.GetComponent<LiveText>().Say = () => "Signing out...";
            await Account.SignOut();
            Enter();
        }, 0.1f);
        AddButton(panel, "Delete account", Kraft, new Vector2(0f, 96f), new Vector2(360f, 62f), () => ShowDelete(back), 0.13f);
        AddButton(panel, "Back", Mustard, new Vector2(0f, 24f), new Vector2(360f, 62f), () => ShowSettings(back), 0.16f);
    }

    private void ShowDelete(UnityEngine.Events.UnityAction back)
    {
        OpenOverlay(null);
        Transform panel = AddDialog(new Vector2(560f, 380f), Vector2.zero);
        TextMeshProUGUI title = AddTitle(panel, "Delete it all?", 58, Tomato);
        Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -46f), new Vector2(480f, 66f));
        TextMeshProUGUI text = AddBody(panel, "Your account, cash, jobs and everything you own are gone for good. Nobody can bring them back.", 20, Ink);
        Place(text.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -122f), new Vector2(480f, 90f));
        AddButton(panel, "Keep it", Mustard, new Vector2(-125f, 34f), new Vector2(230f, 66f), () => ShowAccount(back), 0.08f);
        AddButton(panel, "Delete", Tomato, new Vector2(125f, 34f), new Vector2(230f, 66f), async () =>
        {
            text.text = "Deleting...";
            string error = await Account.Delete();
            if (error == null) Enter();
            else if (panel != null) text.text = error;
        }, 0.3f);
    }

    private TMP_InputField AddField(Transform parent, string label, float y, TMP_InputField.ContentType type)
    {
        Image box = AddImage(parent, "panel", Color.white, true);
        Place(box.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, y), new Vector2(460f, 58f));
        // The field reads its parts when it wakes up, so they have to be there first.
        box.gameObject.SetActive(false);
        var area = (RectTransform)new GameObject("Area", typeof(RectTransform), typeof(RectMask2D)).transform;
        area.SetParent(box.transform, false);
        Stretch(area);
        area.offsetMin = new Vector2(20f, 6f);
        area.offsetMax = new Vector2(-20f, -6f);
        TextMeshProUGUI hint = AddBody(area, label, 22, new Color(Ink.r, Ink.g, Ink.b, 0.5f)), text = AddBody(area, "", 22, Ink);
        foreach (TextMeshProUGUI line in new[] { hint, text })
        {
            line.alignment = TextAlignmentOptions.Left;
            line.textWrappingMode = TextWrappingModes.NoWrap;
            Stretch(line.rectTransform);
        }
        var field = box.gameObject.AddComponent<TMP_InputField>();
        field.targetGraphic = box;
        field.transition = Selectable.Transition.None;
        field.navigation = new Navigation { mode = Navigation.Mode.None };
        field.textViewport = area;
        field.textComponent = text;
        field.placeholder = hint;
        field.contentType = type;
        field.characterLimit = 200;
        field.customCaretColor = true;
        field.caretColor = Ink;
        field.caretWidth = 2;
        field.selectionColor = new Color(0.96f, 0.72f, 0.2f, 0.6f);
        box.gameObject.SetActive(true);
        return field;
    }
}

/// <summary>Tab goes to the next field and Enter sends the form.</summary>
public class FieldKeys : MonoBehaviour
{
    public TMP_InputField[] Fields;
    public Action Submit;

    private void Update()
    {
        Keyboard keys = Keyboard.current;
        if (keys == null || Fields == null) return;
        if (keys.tabKey.wasPressedThisFrame && Fields.Length > 0)
        {
            int now = Array.FindIndex(Fields, f => f.isFocused);
            Fields[(now + 1) % Fields.Length].ActivateInputField();
        }
        if (keys.enterKey.wasPressedThisFrame || keys.numpadEnterKey.wasPressedThisFrame) Submit();
    }
}
