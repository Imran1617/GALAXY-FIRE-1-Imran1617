using UnityEngine;

public class BotShootState : IState
{
    private readonly BotStateMachine _sm;
    private float _nextFireTime;

    public BotShootState(BotStateMachine sm)
    {
        _sm = sm;
    }

    public void Enter()
    {
        _sm.Agent.ResetPath();
        _sm.BotAnimator?.SetFloat(_sm.SpeedHash, 0f);
        _sm.BotAnimator?.SetFloat(_sm.MotionSpeedHash, 1f);
        _sm.BotAnimator?.SetBool(_sm.AimingHash, true);
    }

    public void Tick(float dt)
    {
        if (_sm.CurrentTarget == null)
        {
            _sm.TransitionTo(_sm.PatrolState);
            return;
        }

        float dist = Vector3.Distance(_sm.transform.position,
                                       _sm.CurrentTarget.position);

        // target moved away
        if (dist > _sm.ShootRange * 1.2f)
        {
            _sm.TransitionTo(_sm.AlertState);
            return;
        }

        // face target
        Vector3 dir = (_sm.CurrentTarget.position - _sm.transform.position);
        dir.y = 0;
        if (dir.magnitude > 0.1f)
            _sm.transform.rotation = Quaternion.Slerp(
                _sm.transform.rotation,
                Quaternion.LookRotation(dir),
                25f * dt
            );

        // shoot
        if (Time.time >= _nextFireTime)
        {
            _nextFireTime = Time.time + 1f / _sm.FireRate;
            Shoot();
        }
    }

    public void Exit()
    {
        _sm.BotAnimator?.SetBool(_sm.AimingHash, false);
    }

    private void Shoot()
    {
        if (Random.value > 0.4f) return;

        Vector3 gunPos = _sm.transform.position + Vector3.up * 1.5f;
        Vector3 dir = (_sm.CurrentTarget.position + Vector3.up - gunPos).normalized;

        if (Physics.Raycast(gunPos, dir, out RaycastHit hit, _sm.ShootRange))
        {
            var playerSM = hit.collider.GetComponentInParent<PlayerStateMachine>();
            if (playerSM != null)
            {
                // Bot AI runs on the Master Client. RequestDamage is routed by
                // the victim's PhotonView so the owning client applies damage.
                int botViewId = _sm.photonView != null ? _sm.photonView.ViewID : 0;
                playerSM.RequestDamage(_sm.Damage, $"BOT_{botViewId}");
            }
        }

        EventBus.WeaponFired("Bot");
    }
}
