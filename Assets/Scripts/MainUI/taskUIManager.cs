using System;
<<<<<<< HEAD
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
=======
using System.Collections.Generic;
using TMPro;
using UnityEngine;
>>>>>>> origin/main

public class taskUIManager : MonoBehaviour
{
    [Serializable]
    private class SubTask
    {
        [SerializeField] private string subTaskName;
        [Tooltip("Assign the requirement that completes this subtask.")]
        [SerializeField] private InteractionRequirement subTaskReq;

        public string Name => subTaskName;
        public bool IsComplete => subTaskReq != null && subTaskReq.IsMet(null);
    }

    [Serializable]
    private class MainTaskTracker
    {
        [SerializeField] private string mainTaskName;
        [SerializeField] private List<SubTask> subTaskList = new List<SubTask>();
        [SerializeField] private string completedText = "Complete";

        public string Name => mainTaskName;

        public string GetSubTaskText(int currentSubTaskIndex)
        {
            if (subTaskList.Count == 0)
                return string.Empty;
<<<<<<< HEAD
            if (currentSubTaskIndex >= subTaskList.Count)
                return completedText;
=======

            if (currentSubTaskIndex >= subTaskList.Count)
                return completedText;

>>>>>>> origin/main
            return subTaskList[currentSubTaskIndex].Name;
        }

        public int GetNextSubTaskIndex(int currentSubTaskIndex)
        {
            while (currentSubTaskIndex < subTaskList.Count && subTaskList[currentSubTaskIndex].IsComplete)
                currentSubTaskIndex++;
<<<<<<< HEAD
=======

>>>>>>> origin/main
            return currentSubTaskIndex;
        }
    }

    [Header("Task UI")]
    [SerializeField] private TMP_Text mainTaskTxt;
    [SerializeField] private TMP_Text subTaskTxt;
    [SerializeField] private MainTaskTracker mainTask = new MainTaskTracker();

<<<<<<< HEAD
    [Header("Polish")]
    [SerializeField] private Color accentColor = new Color(1f, 0.82f, 0.18f, 1f);
    [SerializeField] private Color panelColor = new Color(0.035f, 0.04f, 0.045f, 0.88f);
    [SerializeField] private float entranceDuration = 0.32f;

    private int displayedSubTaskIndex = -1;
    private RectTransform taskRoot;
    private CanvasGroup canvasGroup;
    private RectTransform accentBar;
    private RectTransform statusPip;
    private Coroutine subTaskAnimation;

    private void Start()
    {
        BuildPolishedLayout();

        if (mainTaskTxt != null)
            mainTaskTxt.text = mainTask.Name.ToUpperInvariant();

        UpdateSubTask();
        StartCoroutine(PlayEntrance());
=======
    private int displayedSubTaskIndex = -1;

    private void Start()
    {
        if (mainTaskTxt != null)
            mainTaskTxt.text = mainTask.Name;

        UpdateSubTask();
>>>>>>> origin/main
    }

    private void Update()
    {
        UpdateSubTask();
    }

<<<<<<< HEAD
    private void BuildPolishedLayout()
    {
        taskRoot = mainTaskTxt != null ? mainTaskTxt.rectTransform.parent as RectTransform : null;
        if (taskRoot == null || subTaskTxt == null)
            return;

        taskRoot.anchorMin = new Vector2(0f, 1f);
        taskRoot.anchorMax = new Vector2(0f, 1f);
        taskRoot.pivot = new Vector2(0f, 1f);
        taskRoot.anchoredPosition = new Vector2(18f, -18f);
        taskRoot.sizeDelta = new Vector2(372f, 72f);

        canvasGroup = taskRoot.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = taskRoot.gameObject.AddComponent<CanvasGroup>();

        if (taskRoot.Find("__TaskPolish") == null)
        {
            GameObject polish = new GameObject("__TaskPolish", typeof(RectTransform));
            RectTransform polishRect = polish.GetComponent<RectTransform>();
            polishRect.SetParent(taskRoot, false);
            Stretch(polishRect);
            polishRect.SetAsFirstSibling();

            Image mainShadow = CreateImage("MainShadow", polishRect, new Color(0f, 0f, 0f, 0.4f));
            SetRect(mainShadow.rectTransform, new Vector2(4f, -4f), new Vector2(360f, 32f), new Vector2(0f, 1f));

            Image mainOutline = CreateImage("MainOutline", polishRect, new Color(0.94f, 0.94f, 0.91f, 0.9f));
            SetRect(mainOutline.rectTransform, Vector2.zero, new Vector2(360f, 32f), new Vector2(0f, 1f));

            Image mainBar = CreateImage("MainBar", polishRect, new Color(0.015f, 0.015f, 0.018f, 0.96f));
            SetRect(mainBar.rectTransform, new Vector2(2f, -2f), new Vector2(356f, 28f), new Vector2(0f, 1f));
            accentBar = mainBar.rectTransform;

            Image subShadow = CreateImage("SubShadow", polishRect, new Color(0f, 0f, 0f, 0.4f));
            SetRect(subShadow.rectTransform, new Vector2(22f, -40f), new Vector2(334f, 28f), new Vector2(0f, 1f));

            Image subBar = CreateImage("SubBar", polishRect, new Color(0.94f, 0.94f, 0.91f, 0.96f));
            SetRect(subBar.rectTransform, new Vector2(18f, -36f), new Vector2(334f, 28f), new Vector2(0f, 1f));

            Image pip = CreateImage("StatusPip", polishRect, new Color(0.03f, 0.03f, 0.035f, 1f));
            SetRect(pip.rectTransform, new Vector2(29f, -46f), new Vector2(7f, 7f), new Vector2(0f, 1f));
            statusPip = pip.rectTransform;
        }
        else
        {
            Transform polish = taskRoot.Find("__TaskPolish");
            accentBar = polish.Find("MainBar") as RectTransform;
            statusPip = polish.Find("StatusPip") as RectTransform;
        }

        ConfigureText(mainTaskTxt, new Vector2(14f, -3f), new Vector2(334f, 26f), 16f, Color.white, FontStyles.Bold);
        ConfigureText(subTaskTxt, new Vector2(43f, -39f), new Vector2(298f, 23f), 12.5f, new Color(0.025f, 0.025f, 0.03f, 1f), FontStyles.Bold);
    }

    private void ConfigureText(TMP_Text text, Vector2 position, Vector2 size, float fontSize, Color color, FontStyles style)
    {
        RectTransform rect = text.rectTransform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        text.fontSize = fontSize;
        text.color = color;
        text.fontStyle = style;
        text.alignment = TextAlignmentOptions.TopLeft;
                text.textWrappingMode = TextWrappingModes.NoWrap;;
        text.overflowMode = TextOverflowModes.Ellipsis;
        text.raycastTarget = false;
        text.outlineWidth = 0.16f;
        text.outlineColor = new Color32(0, 0, 0, 190);

        Shadow shadow = text.GetComponent<Shadow>();
        if (shadow == null)
            shadow = text.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.72f);
        shadow.effectDistance = new Vector2(2f, -2f);
    }

    private TMP_Text CreateLabel(string objectName, Transform parent, string value, float size, Color color)
    {
        GameObject labelObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer));
        labelObject.transform.SetParent(parent, false);
        TextMeshProUGUI label = labelObject.AddComponent<TextMeshProUGUI>();
        label.font = mainTaskTxt.font;
        label.fontSharedMaterial = mainTaskTxt.fontSharedMaterial;
        label.text = value;
        label.fontSize = size;
        label.color = color;
        label.raycastTarget = false;
        label.alignment = TextAlignmentOptions.TopLeft;
        return label;
    }

    private static Image CreateImage(string objectName, Transform parent, Color color)
    {
        GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer));
        imageObject.transform.SetParent(parent, false);
        Image image = imageObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void SetRect(RectTransform rect, Vector2 position, Vector2 size, Vector2 pivot)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private IEnumerator PlayEntrance()
    {
        if (taskRoot == null || canvasGroup == null)
            yield break;

        Vector2 restingPosition = taskRoot.anchoredPosition;
        Vector2 hiddenPosition = restingPosition + new Vector2(-28f, 0f);
        float elapsed = 0f;
        canvasGroup.alpha = 0f;
        taskRoot.anchoredPosition = hiddenPosition;
        taskRoot.localScale = new Vector3(0.97f, 0.97f, 1f);

        while (elapsed < entranceDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / entranceDuration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            canvasGroup.alpha = Mathf.SmoothStep(0f, 1f, t);
            taskRoot.anchoredPosition = Vector2.LerpUnclamped(hiddenPosition, restingPosition, eased);
            float scale = Mathf.Lerp(0.97f, 1f, eased) + Mathf.Sin(t * Mathf.PI) * 0.012f;
            taskRoot.localScale = new Vector3(scale, scale, 1f);
            if (accentBar != null)
                accentBar.localScale = new Vector3(1f, Mathf.SmoothStep(0f, 1f, t), 1f);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        taskRoot.anchoredPosition = restingPosition;
        taskRoot.localScale = Vector3.one;
        if (accentBar != null)
            accentBar.localScale = Vector3.one;
    }

=======
>>>>>>> origin/main
    private void UpdateSubTask()
    {
        PlayerDataManager manager = PlayerDataManager.Instance;
        int index = 0;
        if (manager != null)
        {
            PlayerProgress progress = manager.Progress;
            index = mainTask.GetNextSubTaskIndex(progress.CurrentSubTaskIndex);
            if (index != progress.CurrentSubTaskIndex)
                progress.CurrentSubTaskIndex = index;
        }

        if (subTaskTxt == null || displayedSubTaskIndex == index)
            return;

        displayedSubTaskIndex = index;
<<<<<<< HEAD
        bool complete = string.Equals(mainTask.GetSubTaskText(index), "Complete", StringComparison.OrdinalIgnoreCase);
        subTaskTxt.text = complete ? "OBJECTIVE COMPLETE" : mainTask.GetSubTaskText(index).ToUpperInvariant();
        subTaskTxt.color = new Color(0.025f, 0.025f, 0.03f, 1f);

        if (subTaskAnimation != null)
            StopCoroutine(subTaskAnimation);
        subTaskAnimation = StartCoroutine(PlaySubTaskTransition(complete));
    }

    private IEnumerator PlaySubTaskTransition(bool complete)
    {
        RectTransform rect = subTaskTxt.rectTransform;
        Vector2 target = new Vector2(43f, -39f);
        Vector2 start = target + new Vector2(-16f, 0f);
        Color baseColor = subTaskTxt.color;
        float elapsed = 0f;
        const float duration = 0.34f;

        if (statusPip != null)
            statusPip.GetComponent<Image>().color = new Color(0.03f, 0.03f, 0.035f, 1f);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            rect.anchoredPosition = Vector2.Lerp(start, target, eased);
            Color c = baseColor;
            c.a = Mathf.SmoothStep(0f, 1f, t);
            subTaskTxt.color = c;

            if (statusPip != null)
            {
                float pulse = 1f + Mathf.Sin(t * Mathf.PI) * 0.9f;
                statusPip.localScale = new Vector3(pulse, pulse, 1f);
            }
            yield return null;
        }

        rect.anchoredPosition = target;
        subTaskTxt.color = baseColor;
        if (statusPip != null)
            statusPip.localScale = Vector3.one;
        subTaskAnimation = null;
    }
}

=======
        subTaskTxt.text = mainTask.GetSubTaskText(index);
    }
}
>>>>>>> origin/main
