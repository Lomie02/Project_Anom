using JetBrains.Annotations;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

enum PlayerDirection
{
    Forward = 0,
    Left,
    right,
}

public class PlayerManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    PlayerDirection mDirections;
    Camera mPlayerCamera;
    Transform mTargetDirection;

    bool mLerpingRotation = false;
    bool mLerpingZoom = false;
    float mDefaultFov;
    bool mZoomedIn = false;

    float mTargetFieldOfView;
    [Header("General")]
    public Transform mForwardDirection;
    public Transform mLeftDirection;
    public float mLookSpeed = 0.5f;

    [Header("FOV")]
    public float mCameraViewingFov = 35.0f;

    [Header("User Interface")]
    public bool mTouchZonesOnStart = true;
    public GameObject mViewZones;

    public int mPlayerLives = 3;
    bool mHasAnomalyPurgeUpgrade = false;
    bool mPurgeInProgress = false;

    [Header("Player Stats")]
    public Slider mPlayerSanityBar;
    public float mPlayerSanity = 100;
    public float mMaxSanityTolerance = 0.5f;
    public UnityEvent mMaxSanityReached;

    AnomalyDecayManager mAnomalyDecayManager;

    void Start()
    {
        mAnomalyDecayManager = FindAnyObjectByType<AnomalyDecayManager>();
        mPlayerCamera = GetComponentInChildren<Camera>();

        mDefaultFov = mPlayerCamera.fieldOfView;

        SetTouchZone(mTouchZonesOnStart);

        mPlayerSanityBar.value = mPlayerSanity;
        mPlayerSanityBar.maxValue = mPlayerSanity;
    }

    public void Update()
    {
        if (mLerpingRotation) // Lerp the players rotations
        {
            if (mDirections == PlayerDirection.Forward)
            {
                mTargetDirection = mForwardDirection;
            }
            else
            {
                mTargetDirection = mLeftDirection;
            }

            mPlayerCamera.transform.rotation = Quaternion.Lerp(mPlayerCamera.transform.rotation, mTargetDirection.rotation, mLookSpeed * Time.deltaTime);

            if (Quaternion.Angle(mPlayerCamera.transform.rotation, mTargetDirection.rotation) < 0.1f)
            {
                mLerpingRotation = false;
            }
        }

        // lerp Player zoom
        if (mLerpingZoom)
        {
            if (mZoomedIn)
                mTargetFieldOfView = mCameraViewingFov;
            else
                mTargetFieldOfView = mDefaultFov;

            mPlayerCamera.fieldOfView = Mathf.Lerp(mPlayerCamera.fieldOfView, mTargetFieldOfView, 10.0f * Time.deltaTime);

            if (Mathf.Abs(mPlayerCamera.fieldOfView - mTargetFieldOfView) < 0.01f)
            {
                mPlayerCamera.fieldOfView = mTargetFieldOfView;
                mLerpingZoom = false;
            }
        }

        if (mAnomalyDecayManager)
        {
            if (mAnomalyDecayManager.GetDecayAmount() > mMaxSanityTolerance && mPlayerSanity > 0)
            {
                mPlayerSanity -= mAnomalyDecayManager.GetDecayAmount() * Time.deltaTime;
                mPlayerSanityBar.value = mPlayerSanity;

                if (mPlayerSanity <= 5)
                {
                    mMaxSanityReached.Invoke();
                    Debug.Log("Max Sanity Reached");
                }
            }
        }
    }

    public void GiveLive()
    {
        mPlayerLives++;
        mPlayerLives = Mathf.Clamp(mPlayerLives, 0, 4);
    }

    public int GetPlayerLives()
    {
        return mPlayerLives;
    }

    public void UseLive()
    {
        mPlayerLives--;
        mPlayerLives = Mathf.Clamp(mPlayerLives, 0, 4);
    }

    public void SetTouchZone(bool _state)
    {
        mViewZones.SetActive(_state);
    }

    public bool LookingAtMonitor()
    {
        return mZoomedIn;
    }

    public void ToggleZoom()
    {
        mZoomedIn = !mZoomedIn;

        if (mViewZones)
            mViewZones.SetActive(!mZoomedIn);

        mLerpingZoom = true;
    }

    public void ExitZoom()
    {
        mZoomedIn = false;
        mLerpingZoom = true;
    }

    public void LookLeft()
    {
        mLerpingRotation = true;
        mDirections = PlayerDirection.Left;
    }

    public void LookRight()
    {
        mLerpingRotation = true;
        mDirections = PlayerDirection.Forward;
    }

    public void AnomalyPurge()
    {
        if (mPurgeInProgress) return;

        mPurgeInProgress = true;
        StartCoroutine(ProcessPurge());
    }

    IEnumerator ProcessPurge()
    {
        yield return new WaitForSeconds(10);

        mPurgeInProgress = false;
    }

    public void UpgradeSanity()
    {
        mPlayerSanity = mPlayerSanity + 20f;
    }

}
