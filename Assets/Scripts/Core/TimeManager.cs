using System;
using System.Collections.Generic;
using UnityEngine;

namespace DivineHeir.Core
{
    /// <summary>
    /// 时间管理系统 - 处理游戏时间流逝和重要时间节点
    /// </summary>
    public class TimeManager : MonoBehaviour
    {
        [Header("时间设置")]
        public bool autoAdvanceTime = false;
        public float weekDuration = 60f; // 每周持续时间（秒）
        
        [Header("重要时间节点")]
        public List<TimeEvent> scheduledEvents = new List<TimeEvent>();
        
        [Header("季节系统")]
        public Season currentSeason = Season.Spring;
        public int seasonWeekCounter = 0;
        public int weeksPerSeason = 13; // 每季度13周
        
        private GameManager gameManager;
        private float weekTimer = 0f;
        private bool isTimePaused = false;
        
        // 事件
        public UnityEngine.Events.UnityEvent<Season> OnSeasonChanged;
        public UnityEngine.Events.UnityEvent<TimeEvent> OnTimeEventTriggered;
        
        private void Start()
        {
            gameManager = GameManager.Instance;
            
            // 注册游戏管理器事件
            if (gameManager != null)
            {
                gameManager.OnWeekChanged.AddListener(OnWeekAdvanced);
            }
            
            // 初始化季节
            UpdateSeason();
        }
        
        private void Update()
        {
            if (autoAdvanceTime && !isTimePaused && gameManager != null)
            {
                weekTimer += Time.deltaTime;
                
                if (weekTimer >= weekDuration)
                {
                    weekTimer = 0f;
                    AdvanceWeek();
                }
            }
        }
        
        /// <summary>
        /// 手动推进一周
        /// </summary>
        public void AdvanceWeek()
        {
            if (gameManager != null)
            {
                gameManager.StartNewWeek();
            }
        }
        
        /// <summary>
        /// 当周数推进时调用
        /// </summary>
        private void OnWeekAdvanced(int newWeek)
        {
            seasonWeekCounter++;
            
            // 检查季节变化
            if (seasonWeekCounter >= weeksPerSeason)
            {
                seasonWeekCounter = 0;
                AdvanceSeason();
            }
            
            // 检查预定事件
            CheckScheduledEvents(newWeek);
            
            // 检查生日等特殊日期
            CheckSpecialDates(newWeek);
        }
        
        /// <summary>
        /// 推进季节
        /// </summary>
        private void AdvanceSeason()
        {
            currentSeason = currentSeason switch
            {
                Season.Spring => Season.Summer,
                Season.Summer => Season.Autumn,
                Season.Autumn => Season.Winter,
                Season.Winter => Season.Spring,
                _ => Season.Spring
            };
            
            UpdateSeason();
            OnSeasonChanged?.Invoke(currentSeason);
            
            Debug.Log($"季节变化：{GetSeasonDisplayName(currentSeason)}");
        }
        
        /// <summary>
        /// 更新季节效果
        /// </summary>
        private void UpdateSeason()
        {
            // 根据季节调整游戏参数
            switch (currentSeason)
            {
                case Season.Spring:
                    // 春天：学习效率提升
                    break;
                case Season.Summer:
                    // 夏天：体力活动效果提升
                    break;
                case Season.Autumn:
                    // 秋天：收获季节，金币收入提升
                    break;
                case Season.Winter:
                    // 冬天：室内活动效果提升，但户外活动受限
                    break;
            }
        }
        
        /// <summary>
        /// 检查预定事件
        /// </summary>
        private void CheckScheduledEvents(int currentWeek)
        {
            for (int i = scheduledEvents.Count - 1; i >= 0; i--)
            {
                var timeEvent = scheduledEvents[i];
                if (timeEvent.triggerWeek == currentWeek)
                {
                    TriggerTimeEvent(timeEvent);
                    
                    // 如果是一次性事件，移除它
                    if (!timeEvent.isRecurring)
                    {
                        scheduledEvents.RemoveAt(i);
                    }
                    else
                    {
                        // 重复事件，设置下次触发时间
                        timeEvent.triggerWeek += timeEvent.recurringInterval;
                    }
                }
            }
        }
        
        /// <summary>
        /// 检查特殊日期
        /// </summary>
        private void CheckSpecialDates(int currentWeek)
        {
            // 检查生日（每年）
            if (currentWeek % 52 == 0 && currentWeek > 0)
            {
                int age = currentWeek / 52;
                var birthdayEvent = new TimeEvent
                {
                    eventId = "birthday",
                    title = $"{age}岁生日",
                    description = $"神嗣迎来了{age}岁生日，这是一个重要的成长节点。",
                    eventType = TimeEventType.Birthday,
                    triggerWeek = currentWeek
                };
                TriggerTimeEvent(birthdayEvent);
            }
            
            // 检查重要成长节点
            CheckGrowthMilestones(currentWeek);
        }
        
        /// <summary>
        /// 检查成长里程碑
        /// </summary>
        private void CheckGrowthMilestones(int currentWeek)
        {
            var milestones = new Dictionary<int, string>
            {
                { 52, "第一个生日 - 开始理解世界" },
                { 52 * 5, "5岁 - 可以开始基础学习" },
                { 52 * 10, "10岁 - 可以接触神秘学知识" },
                { 52 * 16, "16岁 - 可以进行危险的探索活动" },
                { 52 * 18, "18岁 - 成年，游戏即将结束" }
            };
            
            if (milestones.ContainsKey(currentWeek))
            {
                var milestoneEvent = new TimeEvent
                {
                    eventId = $"milestone_{currentWeek}",
                    title = "成长里程碑",
                    description = milestones[currentWeek],
                    eventType = TimeEventType.Milestone,
                    triggerWeek = currentWeek
                };
                TriggerTimeEvent(milestoneEvent);
            }
        }
        
        /// <summary>
        /// 触发时间事件
        /// </summary>
        private void TriggerTimeEvent(TimeEvent timeEvent)
        {
            Debug.Log($"时间事件触发：{timeEvent.title} - {timeEvent.description}");
            
            // 根据事件类型执行特殊逻辑
            switch (timeEvent.eventType)
            {
                case TimeEventType.Birthday:
                    HandleBirthdayEvent(timeEvent);
                    break;
                case TimeEventType.Milestone:
                    HandleMilestoneEvent(timeEvent);
                    break;
                case TimeEventType.SeasonalEvent:
                    HandleSeasonalEvent(timeEvent);
                    break;
                case TimeEventType.CustomEvent:
                    HandleCustomEvent(timeEvent);
                    break;
            }
            
            OnTimeEventTriggered?.Invoke(timeEvent);
        }
        
        /// <summary>
        /// 处理生日事件
        /// </summary>
        private void HandleBirthdayEvent(TimeEvent birthdayEvent)
        {
            if (gameManager?.character != null)
            {
                // 生日奖励
                gameManager.character.sanity += 10;
                gameManager.character.gold += 100;
                
                // 添加生日记忆
                var memory = new MemoryEntry(
                    gameManager.currentWeek,
                    birthdayEvent.title,
                    birthdayEvent.description,
                    8.0f // 生日是重要记忆
                );
                gameManager.character.AddMemory(memory);
            }
        }
        
        /// <summary>
        /// 处理里程碑事件
        /// </summary>
        private void HandleMilestoneEvent(TimeEvent milestoneEvent)
        {
            if (gameManager?.character != null)
            {
                // 里程碑奖励
                gameManager.character.sanity += 5;
                
                // 添加里程碑记忆
                var memory = new MemoryEntry(
                    gameManager.currentWeek,
                    milestoneEvent.title,
                    milestoneEvent.description,
                    9.0f // 里程碑是非常重要的记忆
                );
                gameManager.character.AddMemory(memory);
            }
        }
        
        /// <summary>
        /// 处理季节事件
        /// </summary>
        private void HandleSeasonalEvent(TimeEvent seasonalEvent)
        {
            // 季节性事件处理
            Debug.Log($"季节事件：{seasonalEvent.title}");
        }
        
        /// <summary>
        /// 处理自定义事件
        /// </summary>
        private void HandleCustomEvent(TimeEvent customEvent)
        {
            // 自定义事件处理
            Debug.Log($"自定义事件：{customEvent.title}");
        }
        
        /// <summary>
        /// 添加预定事件
        /// </summary>
        public void ScheduleEvent(TimeEvent timeEvent)
        {
            scheduledEvents.Add(timeEvent);
            Debug.Log($"已预定事件：{timeEvent.title}，将在第{timeEvent.triggerWeek}周触发");
        }
        
        /// <summary>
        /// 移除预定事件
        /// </summary>
        public void RemoveScheduledEvent(string eventId)
        {
            scheduledEvents.RemoveAll(e => e.eventId == eventId);
        }
        
        /// <summary>
        /// 暂停/恢复时间
        /// </summary>
        public void SetTimePaused(bool paused)
        {
            isTimePaused = paused;
        }
        
        /// <summary>
        /// 获取季节显示名称
        /// </summary>
        public string GetSeasonDisplayName(Season season)
        {
            return season switch
            {
                Season.Spring => "春天",
                Season.Summer => "夏天",
                Season.Autumn => "秋天",
                Season.Winter => "冬天",
                _ => "未知季节"
            };
        }
        
        /// <summary>
        /// 获取当前日期字符串
        /// </summary>
        public string GetCurrentDateString()
        {
            if (gameManager == null) return "未知日期";
            
            int year = gameManager.currentWeek / 52;
            int weekInYear = gameManager.currentWeek % 52;
            int weekInSeason = seasonWeekCounter;
            
            return $"{year}年 {GetSeasonDisplayName(currentSeason)} 第{weekInSeason + 1}周";
        }
        
        private void OnDestroy()
        {
            if (gameManager != null)
            {
                gameManager.OnWeekChanged.RemoveListener(OnWeekAdvanced);
            }
        }
    }
    
    [Serializable]
    public enum Season
    {
        Spring,  // 春天
        Summer,  // 夏天
        Autumn,  // 秋天
        Winter   // 冬天
    }
    
    [Serializable]
    public class TimeEvent
    {
        public string eventId;
        public string title;
        [TextArea(2, 4)]
        public string description;
        public TimeEventType eventType;
        public int triggerWeek;
        public bool isRecurring = false;
        public int recurringInterval = 52; // 默认每年重复
        
        [Header("事件效果")]
        public List<EventEffect> effects = new List<EventEffect>();
    }
    
    [Serializable]
    public enum TimeEventType
    {
        Birthday,       // 生日
        Milestone,      // 里程碑
        SeasonalEvent,  // 季节事件
        CustomEvent     // 自定义事件
    }
    
    [Serializable]
    public class EventEffect
    {
        public EffectType type;
        public int value;
        public string description;
    }
    
    [Serializable]
    public enum EffectType
    {
        IntelligenceChange,
        MagicChange,
        PhysiqueChange,
        CharmChange,
        SanityChange,
        GoldChange,
        AddPotion,
        TriggerEvent
    }
}