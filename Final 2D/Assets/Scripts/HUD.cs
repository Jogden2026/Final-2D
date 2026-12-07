using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    [SerializeField] private TMP_Text _commonPointsText;
    [SerializeField] private TMP_Text _uncommonPointsText;
    [SerializeField] private TMP_Text _rarePointsText;
    [SerializeField] private TMP_Text _timerText;

    private List<ChecklistItemUI> _checklistItems = new List<ChecklistItemUI>();

    // ------------------------------------------------------------------------
    public void SetRequiredItems(List<GameObject> items)
    {
        foreach (GameObject item in items)
        {
            ChecklistItemUI newItem = Instantiate(_checklistItemPrefab, _checklistParent);
            newItem.SetItem(item);
            _checklistItems.Add(newItem);
        }
    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        foreach (ChecklistItemUI checklistItem in _checklistItems)
        {
            if (checklistItem._requiredItem == item)
            {
                checklistItem.FoundItem();
                break;
            }
        }
    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText(int commonPoints, int uncommonPoints, int rarePoints)
    {
        if (_commonPointsText != null) _commonPointsText.text = $"Common: {commonPoints}";
        if (_uncommonPointsText != null) _uncommonPointsText.text = $"Uncommon: {uncommonPoints}";
        if (_rarePointsText != null) _rarePointsText.text = $"Rare: {rarePoints}";
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText(float timeLeft)
    {
        if (_timerText != null)
        {
            _timerText.text = Mathf.CeilToInt(Mathf.Max(0f, timeLeft)).ToString();
        }
    }
}