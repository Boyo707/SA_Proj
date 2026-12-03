using System.Collections;
using UnityEngine;

public class AttackProjectile : MonoBehaviour
{
    private Vector3 startPos;
    public void InitProjectile(Actor attacker, Actor target, float travelTime)
    {
        startPos = transform.position;
        StartCoroutine(bleh(attacker, target, travelTime));
    }

    private IEnumerator bleh(Actor attacker, Actor target, float travelTime)
    {
        float elapsedTime = 0;
        float lerpTime = 0;
        while (lerpTime <= 1)
        {
            lerpTime = elapsedTime / travelTime;
            transform.position = Vector3.Lerp(startPos, target.transform.position, lerpTime);
            elapsedTime += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        BattleManager.Instance.DamageActor(target, attacker.baseStats.damage);
    }

}
