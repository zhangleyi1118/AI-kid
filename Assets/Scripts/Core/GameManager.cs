using System;
using System.Collections.Generic;
using UnityEngine;
using DivineHeir.Core;

namespace DivineHeir.Core
{
    /// <summary>
    /// 游戏主管理器 - 控制游戏流程和状态
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("游戏设置")]
        public int maxAge = 936; // 18岁 = 18*52周
        public int weeksPerYear = 52;
        
        [Header("当前状态")]
        public CharacterData character;
        public GameState currentState = GameState.Planning;
        public int currentWeek = 0;
        public List<WeeklyActivity> currentWeekPlan = new List<WeeklyActivity>();
        
        [Header("事件")]
        public UnityEngine.Events.UnityEvent<int> OnWeekChanged;
        public UnityEngine.Events.UnityEvent<GameState> OnGameStateChanged;
        public UnityEngine.Events.UnityEvent<CharacterData> OnCharacterChanged;
        
        private static GameManager _instance;
        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                    _instance = FindObjectOfType<GameManager>();
                return _instance;
            }
        }
        
        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeGame();
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }
        
        /// <summary>
        /// 初始化游戏
        /// </summary>
        private void InitializeGame()
        {
            if (character == null)
            {
                character = new CharacterData();
                Debug.Log("游戏初始化完成 - 神嗣诞生");
            }
        }
        
        /// <summary>
        /// 开始新的一周
        /// </summary>
        public void StartNewWeek()
        {
            currentWeek++;
            character.age = currentWeek;
            
            // 重置行动力
            character.actionPoints = 5;
            
            // 更新成长阶段
            UpdateGrowthStage();
            
            // 切换到计划阶段
            ChangeGameState(GameState.Planning);
            
            OnWeekChanged?.Invoke(currentWeek);
            OnCharacterChanged?.Invoke(character);
            
            Debug.Log($"第{currentWeek}周开始 - {character.characterName}现在{GetAgeString()}");
        }
        
        /// <summary>
        /// 执行周计划
        /// </summary>
        public void ExecuteWeekPlan()
        {
            if (currentWeekPlan.Count == 0)
            {
                Debug.LogWarning("没有制定周计划！");
                return;
            }
            
            ChangeGameState(GameState.Executing);
            
            // 执行每个活动
            foreach (var activity in currentWeekPlan)
            {
                ExecuteActivity(activity);
            }
            
            // 随机事件检查
            CheckRandomEvents();
            
            // 切换到结算阶段
            ChangeGameState(GameState.Review);
        }
        
        /// <summary>
        /// 执行单个活动
        /// </summary>
        private void ExecuteActivity(WeeklyActivity activity)
        {
            switch (activity.type)
            {
                case ActivityType.Study:
                    character.intelligence += UnityEngine.Random.Range(3, 8);
                    character.magic += UnityEngine.Random.Range(1, 4);
                    character.sanity -= UnityEngine.Random.Range(0, 2);
                    break;
                    
                case ActivityType.Work:
                    character.gold += UnityEngine.Random.Range(50, 150);
                    character.physique += UnityEngine.Random.Range(1, 3);
                    character.sanity -= UnityEngine.Random.Range(2, 5);
                    break;
                    
                case ActivityType.Rest:
                    character.sanity += UnityEngine.Random.Range(5, 15);
                    character.physique += UnityEngine.Random.Range(1, 3);
                    break;
                    
                case ActivityType.Socialize:
                    character.charm += UnityEngine.Random.Range(2, 6);
                    character.sanity += UnityEngine.Random.Range(1, 5);
                    break;
                    
                case ActivityType.Explore:
                    // 探索可能获得魔药或触发特殊事件
                    if (UnityEngine.Random.value < 0.3f)
                    {
                        // 30%几率获得魔药
                        string potion = GenerateRandomPotion();
                        character.ownedPotions.Add(potion);
                        Debug.Log($"探索中发现了魔药：{potion}");
                    }
                    character.sanity -= UnityEngine.Random.Range(3, 8);
                    break;
            }
            
            // 确保属性不超出范围
            ClampCharacterStats();
        }
        
        /// <summary>
        /// 检查随机事件
        /// </summary>
        private void CheckRandomEvents()
        {
            // 30%几率触发随机事件
            if (UnityEngine.Random.value < 0.3f)
            {
                TriggerRandomEvent();
            }
        }
        
        /// <summary>
        /// 触发随机事件
        /// </summary>
        private void TriggerRandomEvent()
        {
            // 这里将来会接入AI系统
            string[] eventTitles = {
                "神秘的梦境",
                "街头偶遇",
                "古书店的发现",
                "午夜的呼唤",
                "镜中的异象"
            };
            
            string title = eventTitles[UnityEngine.Random.Range(0, eventTitles.Length)];
            float importance = UnityEngine.Random.Range(3f, 8f);
            
            var memory = new MemoryEntry(currentWeek, title, "一个神秘的事件发生了...", importance);
            character.AddMemory(memory);
            
            Debug.Log($"触发随机事件：{title}");
        }
        
        /// <summary>
        /// 更新成长阶段
        /// </summary>
        private void UpdateGrowthStage()
        {
            int newStage = 0;
            if (currentWeek >= 52) newStage = 1;      // 1岁后进入幼年
            if (currentWeek >= 52 * 10) newStage = 2; // 10岁后进入少年
            if (currentWeek >= 52 * 16) newStage = 3; // 16岁后进入青年
            
            if (newStage != character.currentStage)
            {
                character.currentStage = newStage;
                Debug.Log($"成长阶段提升：{GetStageString()}");
            }
        }
        
        /// <summary>
        /// 限制角色属性范围
        /// </summary>
        private void ClampCharacterStats()
        {
            character.intelligence = Mathf.Clamp(character.intelligence, 0, 200);
            character.magic = Mathf.Clamp(character.magic, 0, 200);
            character.physique = Mathf.Clamp(character.physique, 0, 200);
            character.charm = Mathf.Clamp(character.charm, 0, 200);
            character.sanity = Mathf.Clamp(character.sanity, 0, 100);
        }
        
        /// <summary>
        /// 生成随机魔药
        /// </summary>
        private string GenerateRandomPotion()
        {
            var pathways = System.Enum.GetValues(typeof(PathwayType));
            var randomPathway = (PathwayType)pathways.GetValue(UnityEngine.Random.Range(1, pathways.Length));
            int sequence = UnityEngine.Random.Range(7, 10); // 低序列魔药更常见
            
            return $"{randomPathway}_Sequence_{sequence}";
        }
        
        /// <summary>
        /// 改变游戏状态
        /// </summary>
        public void ChangeGameState(GameState newState)
        {
            currentState = newState;
            OnGameStateChanged?.Invoke(newState);
        }
        
        /// <summary>
        /// 添加活动到周计划
        /// </summary>
        public bool AddActivityToPlan(WeeklyActivity activity)
        {
            if (GetTotalAPCost() + activity.apCost <= character.actionPoints)
            {
                currentWeekPlan.Add(activity);
                return true;
            }
            return false;
        }
        
        /// <summary>
        /// 获取当前计划的总AP消耗
        /// </summary>
        public int GetTotalAPCost()
        {
            int total = 0;
            foreach (var activity in currentWeekPlan)
            {
                total += activity.apCost;
            }
            return total;
        }
        
        /// <summary>
        /// 清空周计划
        /// </summary>
        public void ClearWeekPlan()
        {
            currentWeekPlan.Clear();
        }
        
        /// <summary>
        /// 获取年龄字符串
        /// </summary>
        public string GetAgeString()
        {
            int years = currentWeek / weeksPerYear;
            int weeks = currentWeek % weeksPerYear;
            return $"{years}岁{weeks}周";
        }
        
        /// <summary>
        /// 获取阶段字符串
        /// </summary>
        public string GetStageString()
        {
            return character.currentStage switch
            {
                0 => "容器期",
                1 => "幼年期",
                2 => "少年期",
                3 => "青年期",
                _ => "未知阶段"
            };
        }
        
        /// <summary>
        /// 检查游戏是否结束
        /// </summary>
        public bool IsGameOver()
        {
            return currentWeek >= maxAge || character.sanity <= 0;
        }
        
        /// <summary>
        /// 保存游戏
        /// </summary>
        public void SaveGame()
        {
            string json = JsonUtility.ToJson(character, true);
            PlayerPrefs.SetString("CharacterData", json);
            PlayerPrefs.SetInt("CurrentWeek", currentWeek);
            PlayerPrefs.Save();
            Debug.Log("游戏已保存");
        }
        
        /// <summary>
        /// 加载游戏
        /// </summary>
        public void LoadGame()
        {
            if (PlayerPrefs.HasKey("CharacterData"))
            {
                string json = PlayerPrefs.GetString("CharacterData");
                character = JsonUtility.FromJson<CharacterData>(json);
                currentWeek = PlayerPrefs.GetInt("CurrentWeek");
                UpdateGrowthStage();
                OnCharacterChanged?.Invoke(character);
                Debug.Log("游戏已加载");
            }
        }
    }
    
    [Serializable]
    public enum GameState
    {
        Planning,   // 计划阶段
        Executing,  // 执行阶段
        Review,     // 结算阶段
        Event,      // 事件阶段
        Dialogue    // 对话阶段
    }
    
    [Serializable]
    public class WeeklyActivity
    {
        public ActivityType type;
        public string name;
        public string description;
        public int apCost;
        
        public WeeklyActivity(ActivityType t, string n, string desc, int cost)
        {
            type = t;
            name = n;
            description = desc;
            apCost = cost;
        }
    }
    
    [Serializable]
    public enum ActivityType
    {
        Study,      // 学习
        Work,       // 打工
        Rest,       // 休息
        Socialize,  // 社交
        Explore,    // 探索
        Ritual      // 仪式
    }
}