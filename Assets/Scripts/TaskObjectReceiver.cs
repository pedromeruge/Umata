using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class RequiredItem
{
    public string tag;
    public int amount;
}

public class TaskObjectReceiver : MonoBehaviour
{
    private List<RequiredItem> requiredItems;

    private HashSet<Collider> itemsInside = new HashSet<Collider>();

    private enum ZoneState { Empty, WrongItems, Incomplete, Complete }
    private ZoneState currentState = ZoneState.Empty;

    [Header("Events")]
    public UnityEvent onZoneEmpty;
    public UnityEvent onZoneWrongItems;
    public UnityEvent onZoneIncomplete;
    public UnityEvent onZoneComplete;

    
    public void setRequiredItems(List<RequiredItem> requiredItems)
    {
        this.requiredItems = requiredItems;
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("TaskObjectReceiver: Object entered trigger: " + other.name);
        itemsInside.Add(other);
        EvaluateState();
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("TaskObjectReceiver: Object exited trigger: " + other.name);
        if (itemsInside.Contains(other))
            itemsInside.Remove(other);

        EvaluateState();
    }

    private void EvaluateState()
    {
        ZoneState newState = DetermineState();

        if (newState != currentState)
        {
            currentState = newState;
            TriggerStateEvent(newState);
        }
    }

    private ZoneState DetermineState()
    {
        if (itemsInside.Count == 0)
            return ZoneState.Empty;

        // Count items by tag inside trigger
        Dictionary<string, int> insideCounts = new Dictionary<string, int>();

        foreach (Collider col in itemsInside)
        {
            string tag = col.tag;

            if (!insideCounts.ContainsKey(tag))
                insideCounts[tag] = 0;

            insideCounts[tag]++;
        }

        // Check for wrong extra items that are not part of any requirement
        foreach (var kvp in insideCounts)
        {
            bool isRequired = requiredItems.Exists(r => r.tag == kvp.Key);
            if (!isRequired)
                return ZoneState.WrongItems;
        }

        // Validate each required item
        foreach (var req in requiredItems)
        {
            insideCounts.TryGetValue(req.tag, out int count);

            if (count < req.amount)
                return ZoneState.Incomplete;
        }

        return ZoneState.Complete;
    }

    private void TriggerStateEvent(ZoneState state)
    {
        Debug.Log("TaskObjectReceiver: Zone state changed to " + state);
        switch (state)
        {
            case ZoneState.Empty:
                onZoneEmpty?.Invoke();
                break;

            case ZoneState.WrongItems:
                onZoneWrongItems?.Invoke();
                break;
            case ZoneState.Incomplete:
                onZoneIncomplete?.Invoke();
                break;
            case ZoneState.Complete:
                onZoneComplete?.Invoke();
                break;
        }
    }
}