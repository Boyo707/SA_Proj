using UnityEngine;

[RequireComponent(typeof(ActorIdentity))]
[RequireComponent(typeof(Animator))]
public abstract class ActorAttack : MonoBehaviour
{
    protected Attack currentAttack;

    private Actor actor;

    protected Actor attackingActor;
    protected Actor targetActor;

    protected Animator animator;

    protected AnimationClip previousClip;
    protected AnimationClip currentClip;

    protected bool hasAttacked = false;
    protected bool isLerping = false;

    protected bool isEnding = false;
    protected bool isAttacking = false;

    public void Start()
    {
        actor = GetComponent<ActorIdentity>().MyActor;
        animator = GetComponent<Animator>();
    }

    public void ActivateAttack(Actor actorData, Attack attackData, Actor enemyData)
    {
        if (actor == actorData)
        {
            attackingActor = actorData;
            currentAttack = attackData;
            targetActor = enemyData;

            animator.runtimeAnimatorController = currentAttack.AnimationController;

            currentClip = animator.GetCurrentAnimatorClipInfo(0)[0].clip;
            previousClip = currentClip;

            OnActivate();
            isAttacking = true;
        }
    }
    public abstract void OnActivate();

    private void Update()
    {
        //maybe bring back isactting return if??? could avoid some annoyance

        currentClip = animator.GetCurrentAnimatorClipInfo(0)[0].clip;

        if (isEnding)
        {
            if (AnimationHasReachedEnd())
            {
                EndAttack();
            }
            return;
        }

        Step();

        AttackCheck();

        FailCheck();

        previousClip = currentClip;
    }

    public abstract void Step();

    private void AttackCheck()
    {
        //Input Check
        if (Input.GetMouseButtonDown(0))
        {
            if (currentAttack.HasAttack(previousClip))
            {
                float currentClipTime = Mathf.Lerp(0, currentClip.length, animator.GetCurrentAnimatorStateInfo(0).normalizedTime);

                float hitTime = currentClip.length - currentClipTime;
                if (hitTime > currentAttack.ReactionTime)
                {
                    animator.SetTrigger("Fail");
                }
                else if (hitTime < currentAttack.ReactionTime)
                {
                    hasAttacked = true;
                    animator.SetTrigger("Hit");
                    OnSuccesfullAttack();
                }
            }
        }
    }

    public abstract void OnSuccesfullAttack();

    private void FailCheck()
    {
        //Fail Check
        if (currentClip != previousClip && currentAttack.HasAttack(previousClip))
        {
            if (hasAttacked == false)
            {
                animator.SetTrigger("Fail");
            }
            else
            {
                hasAttacked = false;
            }
        }
    }

    protected bool AnimationHasReachedEnd()
    {
        return Mathf.Lerp(0, currentClip.length, animator.GetCurrentAnimatorStateInfo(0).normalizedTime) == currentClip.length;
    }

    protected void EndAttack()
    {
        BattleManager.Instance.EndTurn();
        Destroy(this);
    }
}
