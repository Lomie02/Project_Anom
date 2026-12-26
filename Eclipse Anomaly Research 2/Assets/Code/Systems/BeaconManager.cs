using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class BeaconManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("General")]
    public bool mBeaconEnabled = true;
    [Header("Beacon")]
    public Renderer mBeaconShader;
    public float mBeaconCharge;
    public float mBeaconMaxCharge;
    [Header("Light")]
    public Light mBeaconLight;
    public float mBeaconLightMax = 7;
    public float mBeaconLightCharge = 0.01f;

    public bool mDoubleChargeEnabled = false;

    float mTimer;
    float mChargeRate;

    public UnityEvent mChargeReleased;
    bool mIsBeaconReady = false;

    public float mBeaconCooldownDuration = 3f;
    bool mBeaconOnCooldown = false;

    void Start()
    {
        mTimer = 0;
        mBeaconShader.sharedMaterials[1].SetFloat("_Intensity", mTimer);
        mBeaconLight.intensity = 0;
    }


    // Update is called once per frame
    void Update()
    {
        // Dont update beacon unless enabled.
        if (!mBeaconEnabled) return;

        if (!mIsBeaconReady)
        {
            if (mDoubleChargeEnabled)
                mTimer += mBeaconCharge * 2 * Time.deltaTime;
            else
                mTimer += mBeaconCharge * Time.deltaTime;


            if (mTimer >= mBeaconMaxCharge)
            {
                mIsBeaconReady = true;
            }

            if (mBeaconLight.intensity < mBeaconLightMax)
                mBeaconLight.intensity += mBeaconLightCharge * Time.deltaTime;

            mBeaconShader.sharedMaterials[1].SetFloat("_Intensity", mTimer);
        }
    }
    public void ReleaseCharge()
    {
        if (!mIsBeaconReady || mBeaconOnCooldown) return;

        mTimer = 0;
        mBeaconLight.intensity = 0;
        mBeaconShader.sharedMaterials[1].SetFloat("_Intensity", mTimer);

        mChargeReleased.Invoke();
        StartCoroutine(BeaconRechargeDelay());
    }

    public void UpgradeDoubleCharge()
    {
        mDoubleChargeEnabled = true;
    }

    IEnumerator BeaconRechargeDelay()
    {
        mBeaconOnCooldown = true;
        yield return new WaitForSeconds(mBeaconCooldownDuration);
        mBeaconOnCooldown = false;
        mIsBeaconReady = false;
    }
}
