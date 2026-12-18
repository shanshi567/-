using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(Entity))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/Entity/Entity AI")]
    public class EntityAI : MonoBehaviour
    {
        [Header("常规设置")]
        public bool ignoreCulling;

        [Header("检测设置")]
        public List<string> targetTags;

        public float spotRadius = 5f;

        public float fleeRadius = 10f;

        [Header("攻击设置")]
        public bool useSkill;

        public float resetMoveDelay = 1f;

        public float attackCoolDown = 0.5f;

        public bool addToAttackersList = true;

        public bool limitSimultaneousAttackers = true;

        public int maxSimultaneousAttackers = 2;

        [Header("搜索设置")]
        public bool searchDamageSource = true;

        public float searchDamageSourceDelay = 0.3f;

        public float searchDamageSourceDuration = 5f;

        [Header("同伴设置")]
        public Entity leader;

        public bool followLeader;

        public bool dieWithLeader = true;

        protected Entity m_entity;
        protected Camera m_camera;

        protected int m_totalTargetsInSight;
        protected float m_lastAttackTime;
        protected float m_waitingToSearchTime;
        protected float m_nextTargetRefreshTime;
        protected bool m_waitingToSearch;

        protected WaitForSeconds m_resetMoveDelay;
        protected WaitForSeconds m_searchDamageSourceDuration;

        protected const float k_targetRefreshRate = 0.2f;

        public Vector3 leaderOffset { get; set; }

        public virtual Bounds bounds => m_entity.controller.bounds;

        public virtual bool isDead => m_entity.isDead;

        public virtual bool canMove => !m_entity.isBlocking && !m_entity.isStunned;

        protected virtual void InitializeWaits()
        {
            m_resetMoveDelay = new WaitForSeconds(resetMoveDelay);
            m_searchDamageSourceDuration = new WaitForSeconds(searchDamageSourceDuration);
        }

        protected virtual void InitializeCamera() => m_camera = Camera.main;

        protected virtual void InitializeEntity()
        {
            m_entity = GetComponent<Entity>();
            m_entity.states.ChangeTo<RandomMovementEntityState>();
            m_entity.useSkill = useSkill;
            m_entity.targetTags = targetTags;
        }

        protected virtual void InitializeCallback()
        {
            m_entity.onDamage.AddListener(OnDamage);
            m_entity.onDie.AddListener(OnDie);
        }

        protected virtual void InitializeLeader()
        {
            if (!leader) return;

            if (dieWithLeader)
                leader.onDie.AddListener(() => m_entity.Die());
        }

        protected virtual void RegisterAI() => LevelAIManager.instance.RegisterAI(this);

        protected virtual void HandleViewSight()
        {
            if (m_entity.target || Time.time < m_nextTargetRefreshTime) return;

            m_nextTargetRefreshTime = Time.time + k_targetRefreshRate;
            SearchTarget();
        }

        protected virtual void SearchTarget(bool ignoreSimultaneousAttacks = false)
        {
            if (m_entity.target) return;

            m_totalTargetsInSight = Physics.OverlapSphereNonAlloc
                (transform.position, spotRadius, LevelAIManager.SightBuffer);

            for (int i = 0; i < m_totalTargetsInSight; i++)
            {
                if (GameTags.InTagList(LevelAIManager.SightBuffer[i], targetTags))
                {
                    SpotTarget(LevelAIManager.SightBuffer[i].GetComponent<Entity>(), ignoreSimultaneousAttacks);
                }
            }
        }

        public virtual void SpotTarget(Entity target, bool ignoreSimultaneousAttacks = false)
        {
            if (!ignoreSimultaneousAttacks && limitSimultaneousAttackers &&
                target.attackedBy.Count >= maxSimultaneousAttackers)
            {
                return;
            }

            StopAllCoroutines();
            m_entity.SetTarget(target.transform);

            if (m_entity.targetEntity && addToAttackersList)
                m_entity.targetEntity.attackedBy.Add(m_entity);
        }

        protected virtual void HandleTargetFlee()
        {
            if (!m_entity.target) return;

            if (m_entity.GetDistanceToTarget() > fleeRadius) StopAttack();
        }

        protected virtual void HandleAttack()
        {
            if (!m_entity.target || m_entity.isAttacking || !canMove)
                return;

            if (m_entity.IsCloseToAttackTarget())
            {
                if (Time.time - m_lastAttackTime > attackCoolDown)
                {
                    m_lastAttackTime = Time.time + m_entity.skillDuration;
                    m_entity.Attack();

                    if (!m_entity.target || (m_entity.targetEntity && m_entity.targetEntity.isDead))
                        StopAttack();
                }
                else
                {
                    m_entity.StandStill();
                }
            }
            else
            {
                m_entity.MoveToTarget();
            }
        }

        protected virtual void HandleFollowing()
        {
            if (!followLeader || !leader || m_entity.target ||
                m_entity.isAttacking || !canMove)
                return;

            var destination = leader.position + leaderOffset;
            m_entity.MoveTo(destination);
        }

        protected virtual void OnDamage(int amount, Vector3 source, bool critical)
        {
            if (m_entity.target) return;

            if (m_entity.GetDistanceTo(source) < spotRadius)
            {
                SearchTarget(true);
            }
            else if (searchDamageSource)
            {
                StopAllCoroutines();
                StartCoroutine(SearchDamageSourceRoutine(source));
            }
        }

        protected virtual void OnDie()
        {
            StopAllCoroutines();
            LoseTarget();
        }

        public virtual void StopAttack()
        {
            StopAllCoroutines();
            StartCoroutine(StopAttackRoutine());
        }

        public virtual void LoseTarget()
        {
            m_entity.targetEntity?.attackedBy.Remove(m_entity);
            m_entity.SetTarget(null);
        }

        protected virtual IEnumerator StopAttackRoutine()
        {
            LoseTarget();
            m_entity.StandStill();
            yield return m_resetMoveDelay;
            m_entity.StartRandomMovement();
        }

        protected virtual IEnumerator SearchDamageSourceRoutine(Vector3 source)
        {
            m_entity.StandStill();

            if (!m_waitingToSearch)
            {
                m_waitingToSearch = true;
                m_waitingToSearchTime = Time.time;
            }

            while (Time.time - m_waitingToSearchTime < searchDamageSourceDelay)
            {
                yield return null;
            }

            m_entity.MoveTo(source);
            yield return m_searchDamageSourceDuration;
            m_entity.StartRandomMovement();
            m_waitingToSearch = false;
        }

        protected virtual bool CanUpdateAI() =>
            gameObject.activeSelf && m_entity.enabled && m_entity.isActive;

        public virtual void AIUpdate()
        {
            if (CanUpdateAI())
            {
                HandleViewSight();
                HandleTargetFlee();
            }
        }

        protected virtual void Start()
        {
            InitializeWaits();
            InitializeCamera();
            InitializeEntity();
            InitializeCallback();
            InitializeLeader();
            RegisterAI();
        }

        protected virtual void Update()
        {
            if (CanUpdateAI())
            {
                HandleAttack();
                HandleFollowing();
            }
        }
    }
}
