using System.Collections;
using UnityEngine;

public class EffectController : MonoBehaviour
{
    public float lifeTime = 1f;
    private float time = 0;

    private EffectType type;
    private Transform target;

    Vector3 targetPos;
    Vector3 startPos;
    Vector3 offset;

    void OnEnable()
    {
        if (type != EffectType.Bullet)
        {
            StartCoroutine(Run());
        }
    }

    IEnumerator Run()
    {
        yield return new WaitForSeconds(lifeTime);
        gameObject.SetActive(false);
    }

    internal void Init(EffectType type, Transform source, Transform target, Vector3 offset, float duration)
    {
        this.type = type;
        this.target = target;
        if (duration > 0)
            lifeTime = duration;
        if (type == EffectType.Bullet)
        {
            startPos = transform.position;
            this.offset = offset;
            targetPos = target.position + offset;
        }
        else if (type == EffectType.Hit)
        {
            transform.position = target.position + offset;
        }
    }

    void Update()
    {
        if (type == EffectType.Bullet)
        {
            time += Time.deltaTime;
            if (target != null)
            {
                targetPos = target.position + offset;
            }
            transform.LookAt(targetPos);
            if (Vector3.Distance(targetPos, transform.position) < 0.5f)
            {
                Destroy(gameObject);
                return;
            }
            if (lifeTime > 0 && time >= lifeTime)
            {
                Destroy(gameObject);
                return;
            }
            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime / (lifeTime - time));
        }
    }
}
