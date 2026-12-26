using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]

public struct AnomalyZoneCollection
{
    public ZoneAsset Zone;
    public AnomalyAsset Anomaly;
}

public class AnomalyManager : MonoBehaviour
{
    public CameraManager CameraManager;
    List<ZoneAsset> mZoneObjects = new List<ZoneAsset>();
    bool mAnomManagerActive = false;

    int mPreviousZone = -1;

    float mSpawnTime = 12;
    float mStartWait = 12;
    bool mFirstTimeSpawn = true;
    bool mAnomSpawnActive = false;

    public GameObject mWarningAnom;

    int mAnomaliesActive;
    public int mMaxAnomaliesActive = 3;

    float mAnomalyHealth = 100;
    public float mAnomalyHealthMultipler = 5;

    public UnityEvent mOnCollapse;

    TaskManager mGameTasks;
    bool mAnomalySpawnCooldown = false;
    public float mAnomalyCooldownDuration = 5f;

    public bool mReachMaxFalseAnoms = false;
    public int mMaxFalseReports = 4;
    int mCurrentFalseReports;
    NightSettings mNightSettings;
    void Start()
    {
        if (mWarningAnom)
            mWarningAnom.SetActive(false);
        // Find & add all zones
        ZoneAsset[] zones = GetComponentsInChildren<ZoneAsset>();
        mGameTasks = FindAnyObjectByType<TaskManager>();

        foreach (ZoneAsset z in zones)
        {
            mZoneObjects.Add(z);
        }

        mNightSettings = FindAnyObjectByType<NightSettings>();
        StartCoroutine(ValidateStats());
    }

    IEnumerator ValidateStats()
    {
        yield return new WaitForSeconds(0.2f);

        if (mNightSettings)
            mMaxFalseReports = mNightSettings.GetNight().mMaxFalseReports;
    }

    public void StartAnomalySpawn()
    {
        mAnomSpawnActive = true;
        StartCoroutine(SpawnAnomaly());

    }

    public void ResetAnomalies()
    {
        mAnomalyHealth = 100;
        ClearAllAnomalies();
    }

    public void StopSpawn()
    {
        mAnomSpawnActive = false;
    }

    IEnumerator SpawnAnomaly()
    {
        while (mAnomSpawnActive)
        {
            if (mFirstTimeSpawn)
            {
                mFirstTimeSpawn = false;
                yield return new WaitForSeconds(mStartWait);
            }

            if (mAnomalySpawnCooldown)
            {
                yield return new WaitForSeconds(mAnomalyCooldownDuration);
                mAnomalySpawnCooldown = false;
            }
            List<ZoneAsset> zonesReady = new List<ZoneAsset>();

            // Prepare a list of zones that have no active anomaly.
            for (int i = 0; i < mZoneObjects.Count; i++)
            {
                if (mZoneObjects[i].IsAnomalyActive() || mZoneObjects[i].IsCurrentlyViewed()) continue;

                zonesReady.Add(mZoneObjects[i]);
            }

            // If the ready zones list is empty, wait for next spawn time.
            if (zonesReady.Count < 1)
                yield return new WaitForSeconds(mSpawnTime);

            ZoneAsset targetZone = SelectRandomZone(zonesReady);

            if (targetZone)
            {
                targetZone.SpawnRandomAnomaly();
                mAnomaliesActive++;
                CheckWarning();
            }

            yield return new WaitForSeconds(mSpawnTime);
        }
    }

    ZoneAsset SelectRandomZone(List<ZoneAsset> _list)
    {
        ZoneAsset zone = null;
        bool HasSelectedZone = false;

        while (!HasSelectedZone)
        {
            if (_list.Count > 1)
            {
                zone = _list[Random.Range(0, _list.Count)];

                if (zone.GetId() != mPreviousZone)
                {
                    mPreviousZone = zone.GetId();
                    HasSelectedZone = true;
                }
            }
            else
            {
                if (_list.Count != 0)
                {
                    zone = _list[0];
                    mPreviousZone = zone.GetId();
                    HasSelectedZone = true;
                }
                else
                {
                    break;
                }
            }
        }

        return zone;
    }

    public void Update()
    {
        if (mWarningAnom.activeSelf) // Warning is showing so drain health
        {
            mAnomalyHealth -= mAnomalyHealthMultipler * Time.deltaTime;
        }
        else
        {
            mAnomalyHealth += mAnomalyHealthMultipler * Time.deltaTime;
        }

        if (mAnomalyHealth < 2)
        {
            mOnCollapse.Invoke();
        }

        mAnomalyHealth = Mathf.Clamp(mAnomalyHealth, 0, 100);
    }

    public void ReportAnomaly(ZoneAsset _zone)
    {
        _zone.ClearAnomalies();

        if (mGameTasks)
            mGameTasks.AddPoint("anom_report");

        mAnomalySpawnCooldown = true;
        mAnomaliesActive--;
        CheckWarning();
    }

    public void ClearAllAnomalies()
    {
        foreach (ZoneAsset zone in mZoneObjects)
        {
            zone.ClearAnomalies();
        }

        mAnomaliesActive = 0;
        CheckWarning();
    }

    void CheckWarning()
    {
        if (mWarningAnom)
            mWarningAnom.SetActive(mAnomaliesActive >= mMaxAnomaliesActive);
    }

    public bool ReportAnomaly(AnomalyType _type, int _zoneId)
    {

        return false;
    }

    public int GetMaxFalseReports()
    {
        return mMaxFalseReports;
    }

    public int GetCurrentFalseReports()
    {
        return mCurrentFalseReports;
    }

    public void FalseReport()
    {
        if (!mAnomSpawnActive || mReachMaxFalseAnoms) return;
        mCurrentFalseReports++;

        if(mCurrentFalseReports >= mMaxFalseReports)
        {
            mReachMaxFalseAnoms = true;
            mOnCollapse.Invoke();
        }
    }

    public void ResetFalseReports()
    {
        mCurrentFalseReports = 0;
        mReachMaxFalseAnoms = false;
    }

    public List<AnomalyZoneCollection> GetAllActiveAnomalies()
    {
        List<AnomalyZoneCollection> amonList = new List<AnomalyZoneCollection>();

        for (int i = 0; i < mZoneObjects.Count; i++)
        {
            if (!mZoneObjects[i].IsAnomalyActive()) continue;

            AnomalyZoneCollection asset;

            asset.Zone = mZoneObjects[i];
            asset.Anomaly = mZoneObjects[i].GetAnomalyAsset();
            amonList.Add(asset);
        }

        return amonList;
    }
}