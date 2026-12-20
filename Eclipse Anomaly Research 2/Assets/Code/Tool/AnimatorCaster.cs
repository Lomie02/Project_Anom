using UnityEngine;

public class AnimatorCaster : MonoBehaviour
{
    Animator mAnimationTarget;


    void Start()
    {
        mAnimationTarget = GetComponent<Animator>();
    }

    public void SetFalse(string _tag)
    {
        if (mAnimationTarget)
            mAnimationTarget.SetBool(_tag, false);
    }

    public void SetTrue(string _tag)
    {
        if (mAnimationTarget)
            mAnimationTarget.SetBool(_tag, true);

    }
}
