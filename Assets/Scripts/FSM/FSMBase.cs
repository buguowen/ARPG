using ARPGDemo.Character;
using ARPGDemo.Skill;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace AI.FSM
{
    ///<summary>
    ///状态机
    ///</summary>
    public class FSMBase : MonoBehaviour
    {
        #region 脚本生命周期
        private void Start()
        {
            InitComponent();
            ConfigFSM();
            InitDefaultState(); //初始化默认状态：默认状态赋值，改变目前状态，进入目前状态
        }
        //每帧处理
        private void Update()
        {
            //测试：检查当前状态
            test_State = currentState.StateID;
            //判断条件
            currentState.Reason(this);
            //执行当前状态逻辑
            currentState.ActionState(this);
            SearchTarget();
        }
        private void OnGUI()
        {
            if (Camera.main == null || enemyStatus == null) return;
            // 3D坐标转换 (头部上方 2 米)
            Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2f);
            if (screenPos.z > 0) // 只在前方显示
            {
                // GUI坐标转换 (屏幕Y轴与GUIY轴方向相反)
                float guiY = Screen.height - screenPos.y;
                
                // 样式设置
                GUIStyle style = new GUIStyle();
                style.alignment = TextAnchor.MiddleLeft;
                style.fontSize = 18; // 稍微调小字号以适配多行内容
                style.normal.textColor = Color.red; // 使用红色显示

                // 组装显示文本 (状态、HP、SP)
                string infoText = string.Format(
                    "State: {0}\nHP: {1:0}/{2:0}\nSP: {3:0}/{4:0}",
                    test_State.ToString(),
                    enemyStatus.Hp, enemyStatus.maxHP,
                    enemyStatus.SP, enemyStatus.maxSP
                );

                // 绘制 (x, y, width, height) - 向右偏移 30 像素，增加高度至 80 以容纳多行
                GUI.Label(new Rect(screenPos.x + 30, guiY - 40, 200, 80), infoText, style);
            }
        }
        #endregion

        #region 状态机自身成员
        //状态列表
        private List<FSMState> states;

        [Tooltip("默认状态")]
        public FSMStateID DefaultStateID;
        //[SerializeField] //将 脚本的私有字段 在编译器里显示 不是脚本不显示
        private FSMState defaultState;

        [Tooltip("当前状态机使用的配置文件")]
        public string fileName = "AI_01.txt";

        //目前状态
        public FSMStateID test_State;   //测试
        private FSMState currentState;
        private void InitDefaultState()
        {   //查找状态
            defaultState = states.Find(s => s.StateID == DefaultStateID);
            //设置状态
            currentState = defaultState;
            //进入状态
            currentState.EnterState(this);
        }
        //配置状态机
        // - 通过配置文件
        private void ConfigFSM()
        {
            states = new List<FSMState>();

            // - 一个状态机创建一个读取器对象
            //var map = new AIConfigurationReader(fileName).Map;]
            // - 一个配置文件创建一个读取器对象
            var map = AIConfigurationReaderFactory.GetMap(fileName);
            foreach (string item in map.Keys)
            {
                string keyState = string.Format("AI.FSM.{0}State", item);
                Type type = Type.GetType(keyState);
                FSMState state = Activator.CreateInstance(type) as FSMState;
                states.Add(state);
                foreach(string keyTrigger in map[item].Keys)
                {
                    FSMTriggerID triggerID = (FSMTriggerID)Enum.Parse(typeof(FSMTriggerID),keyTrigger);
                    FSMStateID stateID = (FSMStateID)Enum.Parse(typeof(FSMStateID), map[item][keyTrigger]);
                    state.AddMap(triggerID, stateID);
                }

            }
        }
        //配置状态机
        //硬编码
        //private void ConfigFSM()
        //{
        //    states = new List<FSMState>();
        //    //--生成状态对象
        //    IdleState idleState = new IdleState();
        //    //--添加映射
        //    idleState.AddMap(FSMTriggerID.NoHealth, FSMStateID.Dead);
        //    idleState.AddMap(FSMTriggerID.SawTarget,FSMStateID.Pursuit);
        //    //--加入状态列表
        //    states.Add(idleState);

        //    DeadState deadState = new DeadState();
        //    states.Add(deadState);

        //    PursuitState pursuitState = new PursuitState();
        //    pursuitState.AddMap(FSMTriggerID.NoHealth, FSMStateID.Dead);
        //    pursuitState.AddMap(FSMTriggerID.TargetIntoAttack,FSMStateID.Attack);
        //    pursuitState.AddMap(FSMTriggerID.TargetOutSight,FSMStateID.Default);
            
        //    states.Add(pursuitState);

        //    AttackState attackState = new AttackState();
        //    attackState.AddMap(FSMTriggerID.NoHealth, FSMStateID.Dead);
        //    attackState.AddMap(FSMTriggerID.TargetOutAttack, FSMStateID.Pursuit);
        //    attackState.AddMap(FSMTriggerID.TargetHPZero, FSMStateID.Default);
            
        //    states.Add(attackState);

        //    PatrollingState patrollingState = new PatrollingState();
        //    patrollingState.AddMap(FSMTriggerID.NoHealth, FSMStateID.Dead);
        //    patrollingState.AddMap(FSMTriggerID.SawTarget,FSMStateID.Pursuit);
        //    patrollingState.AddMap(FSMTriggerID.CompletePatrol, FSMStateID.Idle);

        //    states.Add(patrollingState);
        //}
        //更改状态
        public void ChangeActiveState(FSMStateID stateID)
        {
            //if(stateID == DefaultStateID)
            //if(stateID == FSMStateID.Default)
            //    currentState = defaultState;
            //else
            //    currentState = states.Find(s=>s.StateID == stateID);

            //离开上一个状态
            currentState.ExitState(this);
            //是否切换默认状态？默认状态：状态列表查找
            currentState = stateID == FSMStateID.Default ? 
                defaultState : states.Find(s => s.StateID == stateID);
            //进入下一个状态
            currentState.EnterState(this);
        }
        #endregion

        #region 为条件与状态提供的成员
        [HideInInspector]
        public Animator anim;
        [HideInInspector]
        public EnemyStatus enemyStatus;
        //初始化组件
        private void InitComponent()
        {
            anim = GetComponentInChildren<Animator>();
            enemyStatus = GetComponent<EnemyStatus>();
            navAgent = GetComponent<NavMeshAgent>();
            skillSystem = GetComponent<CharacterSkillSystem>();
        }

        [HideInInspector]
        public Transform targetTF;
        public CharacterStatus targetStatus;
        [Tooltip("目标标签")]
        public string[] targetTags = { "Player" };
        [Tooltip("视野范围")]
        public float sight = 10;
        [Tooltip("走路速度")]
        public float walkSpeed = 1;
        [Tooltip("跑步速度")]
        public float runSpeed = 5;
        //查找
        private void SearchTarget()
        {
            //可用把这个方法 放到Common类里 两个系统都调用
            SkillData data = new SkillData()
            {
                attackTargetTags = targetTags,
                attackDistance = sight,
                attackAngle = 360,
                attackType = SkillAttackType.Single,
            };
            Transform[] targets = new ArcAttackSelector().SelectTarget(data, transform);
            targetTF = targets.Length==0?null: targets[0];
            if(targetTF != null) targetStatus = targetTF.GetComponent<CharacterStatus>();
        }
        //寻路
        private NavMeshAgent navAgent;
        //移动到目的地方法
        public void MoveToTarget(Vector3 distance,float stopDistance,float speed)
        {
            navAgent.SetDestination(distance);
            navAgent.stoppingDistance = stopDistance;
            navAgent.speed = speed;
        }
        public void StopMove()
        {
            navAgent.SetDestination(transform.position);
        }

        public CharacterSkillSystem skillSystem;

        [Tooltip("路点")]
        public Transform[] wayPoints;
        [Tooltip("巡逻模式")]
        public PatrolMode patrolMode;
        [HideInInspector]
        public bool isPartrolComplete;
        #endregion
    }
}