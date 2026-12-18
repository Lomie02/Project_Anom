using UnityEngine;
using UnityEngine.Events;
using TMPro;

[System.Serializable]
public struct ObjectiveObj
{
    public string mName;
    public bool mHasCompleted;
    public string mDescription;
    public UnityEvent mOnComplete;
}

public class ObjectiveManager : MonoBehaviour
{
    public ObjectiveObj[] mObjectives;
    public TextMeshProUGUI mObjectiveDescript;
    public TextMeshProUGUI mObjectiveMenuText;

    public GameObject mObjectivePop;
    int mActiveObjective;

    public void SetObjective(int _obj)
    {
        if (mObjectives[_obj].mHasCompleted) return; // Task already completed

        mActiveObjective = _obj;

        if (mObjectiveDescript)
            mObjectiveDescript.text = mObjectives[_obj].mDescription;

        if (mObjectiveMenuText)
            mObjectiveMenuText.text = mObjectives[_obj].mDescription;

        if (mObjectivePop)
            mObjectivePop.SetActive(true);
    }

    public void CompletedObjective()
    {
        mObjectives[mActiveObjective].mHasCompleted = true;
        mObjectives[mActiveObjective].mOnComplete.Invoke();
    }

    public void NextObjective()
    {
        mActiveObjective++;
        if (mActiveObjective >= mObjectives.Length)
        {
            if (mObjectiveMenuText)
                mObjectiveMenuText.gameObject.SetActive(false);
            return; // All Objectives Completed
        }

        if (mObjectiveDescript)
            mObjectiveDescript.text = mObjectives[mActiveObjective].mDescription;

        if (mObjectiveMenuText)
            mObjectiveMenuText.text = mObjectives[mActiveObjective].mDescription;

        if (mObjectivePop)
            mObjectivePop.SetActive(true);
    }
}
