using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class CameraManager : MonoBehaviour
{
    [Header("General")]
    public RenderTexture mCameraFeed;
    List<ZoneAsset> mZoneObjects = new List<ZoneAsset>();
    [Header("Interface")]
    public GameObject mLoadingFeedScreen;
    public TextMeshProUGUI mCameraLocationText;
    public Slider mLoadBar;

    public Camera mPLayerCamera;
    public RawImage mRawFeed;
    public RectTransform mScanRecticle;

    float mRaycastDistance = 20f;
    public LayerMask mDetectionLayer;
    bool mIsScanning;
    bool mAnomalyFound = false;

    public GameObject mScanPulse;
    //================

    int mGeneratedId = -1;
    int mActiveZone;
    int mLookingAtZone = -1;

    float mLoadingWait = 2f;

    bool mIsLoadingNewFeed = false;
    float mLoadBarRate = 2f;

    AnomalyManager mAnomalyManager;
    PlayerManager mPlayerManager;

    public GameObject mAnomalyResults;
    public TextMeshProUGUI mResultsText;

    public float mScanDuration = 5f;

    GameStatsManager mGameStatsManager;

    void Start()
    {
        mGameStatsManager = FindAnyObjectByType<GameStatsManager>();
        mPlayerManager = FindAnyObjectByType<PlayerManager>();
        mAnomalyManager = GetComponent<AnomalyManager>();
        // Find & add all zones
        ZoneAsset[] zones = GetComponentsInChildren<ZoneAsset>();

        foreach (ZoneAsset z in zones)
        {
            mZoneObjects.Add(z);
            z.SetId(GenerateId()); // Create an id
        }

        StartCoroutine(SetUp());
        mScanPulse.SetActive(false);



    }

    void Update()
    {
        if (mIsLoadingNewFeed)
        {
            mLoadBar.value = Mathf.Lerp(mLoadBar.value, mLoadBar.maxValue, mLoadBarRate * Time.deltaTime);
        }

        if (Input.GetKeyDown(KeyCode.A) && !mIsLoadingNewFeed && mPlayerManager.LookingAtMonitor())
        {
            PreviousCamera();
        }

        if (Input.GetKeyDown(KeyCode.D) && !mIsLoadingNewFeed && mPlayerManager.LookingAtMonitor())
        {
            NextCamera();
        }

        if (Input.GetKeyDown(KeyCode.Mouse0) && mPlayerManager.LookingAtMonitor() && !mIsScanning)
        {
            AttemptReport();
        }

    }

    public void AttemptReport()
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(mRawFeed.rectTransform, Input.mousePosition, mPLayerCamera, out Vector2 local))
        {
            return;
        }

        Rect rext = mRawFeed.rectTransform.rect;

        float x = (local.x - rext.xMin) / rext.width;
        float y = (local.y - rext.yMin) / rext.height;

        mScanRecticle.anchoredPosition = new Vector2(local.x, local.y);

        if (x < 0f || x > 1f || y < 0f || y > 1f) return;

        // Begin scan
        mScanPulse.SetActive(true);
        mScanRecticle.gameObject.SetActive(true);

        mIsScanning = true;

        Ray ray = mZoneObjects[mActiveZone].GetMainCamera().ViewportPointToRay(new Vector3(x, y, 0.0f));

        if (Physics.Raycast(ray, out RaycastHit hit, mRaycastDistance, mDetectionLayer))
        {
            if (hit.collider.gameObject.CompareTag("Anomaly"))
            {
                AnomalyAsset asset = hit.collider.gameObject.GetComponent<AnomalyAsset>();

                mAnomalyFound = true;
            }
            else
            {
                mAnomalyFound = false;
            }
        }

        StartCoroutine(ReportResults());
    }

    IEnumerator ReportResults()
    {
        // Show the scan UI

        yield return new WaitForSeconds(mScanDuration);

        mAnomalyResults.SetActive(true);
        if (mAnomalyFound)
        {
            mAnomalyManager.ReportAnomaly(mZoneObjects[mActiveZone]);
            mResultsText.text = "ANOMALY REMOVED";
            mResultsText.color = Color.green;
        }
        else
        {
            mAnomalyManager.FalseReport();
            mResultsText.text = "NO ANOMALY DETECTED";
            mResultsText.color = Color.red;
        }

        mIsScanning = false;
        mAnomalyFound = false;
        mScanRecticle.gameObject.SetActive(false);
        mScanPulse.SetActive(false);

        // Update Results Quota
        if (mGameStatsManager)
            mGameStatsManager.UpdateQuotaInterface();
    }


    IEnumerator SetUp()
    {
        yield return new WaitForSeconds(1f);

        SetUpFirstCamera();
    }

    int GenerateId()
    {
        mGeneratedId++;
        return mGeneratedId;
    }
    void SetUpFirstCamera()
    {
        mCameraFeed.Release();
        mCameraFeed.Create();

        mLookingAtZone = mZoneObjects[mActiveZone].GetId();

        mCameraLocationText.text = mZoneObjects[mActiveZone].GetZoneName();

        mZoneObjects[mActiveZone].SetAsMainCamera(true);
        mZoneObjects[mActiveZone].GetMainCamera().targetTexture = mCameraFeed;
    }

    public void NextCamera()
    {
        if (mIsScanning) return;

        if (mZoneObjects.Count < 2) return;

        mIsLoadingNewFeed = true;
        mLoadBar.value = 0;
        StartCoroutine(NextCameraWait());
    }

    public void UpgradeFasterScan()
    {
        float newCharge = mScanDuration / 2;
        mScanDuration = newCharge;
    }

    public void PreviousCamera()
    {
        if (mIsScanning) return;
        if (mZoneObjects.Count < 2) return;

        mIsLoadingNewFeed = true;
        mLoadBar.value = 0;

        StartCoroutine(PrevCameraWait());
    }

    IEnumerator NextCameraWait()
    {
        if (mLoadingFeedScreen)
            mLoadingFeedScreen.SetActive(true);

        mCameraLocationText.text = "LOADING NEW FEED.";

        yield return new WaitForSeconds(mLoadingWait);

        mZoneObjects[mActiveZone].SetAsMainCamera(false); // unset last zone as main

        mActiveZone++;

        if (mActiveZone >= mZoneObjects.Count)
            mActiveZone = 0;

        // Set Up camera
        mCameraFeed.Release();
        mCameraFeed.Create();

        mCameraLocationText.text = mZoneObjects[mActiveZone].GetZoneName();
        mLookingAtZone = mZoneObjects[mActiveZone].GetId();

        mZoneObjects[mActiveZone].SetAsMainCamera(true);
        mZoneObjects[mActiveZone].GetMainCamera().targetTexture = mCameraFeed;

        if (mLoadingFeedScreen)
            mLoadingFeedScreen.SetActive(false);
        mIsLoadingNewFeed = false;
    }

    IEnumerator PrevCameraWait()
    {
        if (mLoadingFeedScreen)
            mLoadingFeedScreen.SetActive(true);

        mCameraLocationText.text = "LOADING NEW FEED.";
        yield return new WaitForSeconds(mLoadingWait);

        mZoneObjects[mActiveZone].SetAsMainCamera(false); // unset last zone as main

        mActiveZone--;

        if (mActiveZone < 0)
            mActiveZone = mZoneObjects.Count - 1;

        // Set Up camera
        mCameraFeed.Release();
        mCameraFeed.Create();

        mCameraLocationText.text = mZoneObjects[mActiveZone].GetZoneName();
        mLookingAtZone = mZoneObjects[mActiveZone].GetId();

        mZoneObjects[mActiveZone].SetAsMainCamera(true);
        mZoneObjects[mActiveZone].GetMainCamera().targetTexture = mCameraFeed;

        if (mLoadingFeedScreen)
            mLoadingFeedScreen.SetActive(false);
        mIsLoadingNewFeed = false;
    }

    public int GetCurrentZoneId()
    {
        return mLookingAtZone;
    }
}
