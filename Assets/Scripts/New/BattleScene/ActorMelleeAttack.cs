using System.Collections;
using UnityEngine;


public class ActorMelleeAttack : ActorAttack
{
    private Vector3 attackPosition;
    private Vector3 startPosition;

    /*private void OnEnable()
    {
        BattleObserver.onAttack += ActivateAttack;
    }

    private void OnDisable()
    {
        BattleObserver.onAttack -= ActivateAttack;
    }*/

    public override void OnActivate()
    {
        startPosition = attackingActor.transform.position;
        attackPosition = targetActor.transform.position + Vector3.left * currentAttack.AttackDistance;
    }

    public override void OnSuccesfullAttack()
    {
        BattleManager.Instance.DamageActor(targetActor, attackingActor.baseStats.damage);
    }

    public override void Step()
    {
        LerpCheck();
    }

    private void LerpCheck()
    {
        if (currentAttack.IsAproachClip(currentClip))
        {
            if (!isLerping)
            {
                StartCoroutine(LerpMove(startPosition, attackPosition, false));
            }
        }
        else if (currentAttack.IsReturnClip(currentClip))
        {
            if (!isLerping)
            {
                StartCoroutine(LerpMove(attackPosition, startPosition, true));
            }
        }
        else
        {
            isLerping = false;
        }
    }

    public IEnumerator LerpMove(Vector3 startPos, Vector3 endPos, bool isReturning)
    {
        isLerping = true;
        float elapsedTime = 0;
        float lerpTime = 0;
        while (lerpTime <= 1)
        {
            lerpTime = elapsedTime / currentAttack.AproachTime;
            attackingActor.transform.position = Vector3.Lerp(startPos, endPos, currentAttack.AproachCurve.Evaluate(lerpTime));
            elapsedTime += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        if (isReturning)
        {
            isEnding = true;
        }
    }
}
