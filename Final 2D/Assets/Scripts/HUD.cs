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

    // Add member variables for all of the Text you'll need to update.

    private List<ChecklistItemUI> _checklistItems = new List<ChecklistItemUI>();

    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {
        foreach (GameObject item in items)
        {
            ChecklistItemUI newItem = Instantiate(_checklistItemPrefab, _checklistParent);
            newItem.SetItem(item);
            _checklistItems.Add(newItem);
        }
        
        
        
        // For every entry in 'items',
        //      create a new ChecklistItemUI GameObject.
        // Set its parent to _checklistParent.
        // Use the correct method in ChecklistItemUI to setup its required item.
        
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
        
        
        
        // Find the ChecklistItem in _checklistItems whose required item is the
        //      'item' input for this method.
        // Tell that item we found it!
    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText(int commonPoints, int uncommonPoints, int rarePoints)
    {
        if (_commonPointsText != null) _commonPointsText.text = commonPoints.ToString();
        if (_uncommonPointsText != null) _uncommonPointsText.text = uncommonPoints.ToString();
        if (_rarePointsText != null) _rarePointsText.text = rarePoints.ToString();
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText(float timeLeft)
    {
        if (_timerText != null)
        {
            _timerText.text = Mathf.CeilToInt(timeLeft).ToString();
        }
    }
}