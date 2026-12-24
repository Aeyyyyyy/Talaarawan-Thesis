
using UnityEngine;

public class TilapiaAnimation : MonoBehaviour
{
    [Header("References")]
    public Animator animator;

    [Header("Animation")]
    public string swimStateName = "Swim";

    private int swimHash;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>(true);
        }

        if (animator == null)
        {
            Debug.LogError(
                "[TilapiaAnimation] No Animator found!",
                this
            );

            enabled = false;
            return;
        }

        if (animator.runtimeAnimatorController == null)
        {
            Debug.LogError(
                "[TilapiaAnimation] No Animator Controller assigned!",
                this
            );

            enabled = false;
            return;
        }

        swimHash = Animator.StringToHash(swimStateName);

        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        animator.speed = 1f;

        animator.Play(swimHash, 0, 0f);
    }

    private void Update()
    {
        if (animator == null || !animator.isActiveAndEnabled)
        {
            return;
        }

        AnimatorStateInfo state =
            animator.GetCurrentAnimatorStateInfo(0);

        if (!state.IsName(swimStateName) ||
            animator.IsInTransition(0))
        {
            animator.Play(swimHash, 0, 0f);
        }
    }
}
