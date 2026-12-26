using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public class AnomalyDecayManager : MonoBehaviour
{
    bool mEnableDecay = false;
    float mDecayAmount = 0;
    float mMaxDecay = 1;
    public float mDecayMultiplier = 0.1f;
    public float mDefaultDecay = 0.01f;

    public Volume mDecayVolume;
    ChromaticAberration mChromaticAberration;
    public UnityEvent mOnMaxDecay;

    bool mDecayOnCooldown = false;
    public float mDecayCooldownDuration = 15;

    NightSettings mNightSettings;
    void Start()
    {
        mNightSettings = FindAnyObjectByType<NightSettings>();

        mDecayVolume.weight = 0;
        mDecayVolume.profile.TryGet(out mChromaticAberration);

        StartCoroutine(ValidateStats());
    }

    IEnumerator ValidateStats()
    {
        yield return new WaitForSeconds(0.2f);

        if (mNightSettings)
            mDefaultDecay = mNightSettings.GetNight().mBeaconDecay;
    }

    // Update is called once per frame
    void Update()
    {
        if (!mEnableDecay || mDecayOnCooldown) return;

        mDecayAmount += mDefaultDecay * mDecayMultiplier * Time.deltaTime;

        mDecayAmount = Mathf.Clamp(mDecayAmount, 0, mMaxDecay);
        mDecayVolume.weight = mDecayAmount;

        mChromaticAberration.intensity.Override(Mathf.Sin(Time.frameCount * 0.5f));

    }

    public float GetDecayAmount()
    {
        return mDecayAmount;
    }

    public void SetDecayState(bool _state)
    {
        mEnableDecay = _state;
    }

    public void ResetDecay()
    {
        if (mDecayOnCooldown) return;
        mDecayAmount = 0;
        mDecayMultiplier = 0.1f;
        mDecayVolume.weight = mDecayAmount;

        StartCoroutine(CooldownDecay());
    }

    IEnumerator CooldownDecay()
    {
        mDecayOnCooldown = true;
        yield return new WaitForSeconds(mDecayCooldownDuration);
        mDecayOnCooldown = false;

    }

}
