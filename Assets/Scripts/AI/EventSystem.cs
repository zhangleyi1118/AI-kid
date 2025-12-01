using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DivineHeir.Core;

namespace DivineHeir.AI
{
    /// <summary>
    /// 事件系统 - 处理游戏中的随机事件和特殊事件
    /// </summary>
    public class EventSystem : MonoBehaviour
    {
        [Header("事件设置")]
        public float baseEventChance = 0.25f;
        public float specialEventChance = 0.1f;
        public int maxActiveEvents = 3;
        
        [Header("事件权重")]
        public float ageWeight = 0.3f;
        public float sanityWeight = 0.2f;
        public float pathwayWeight = 0.2f;
        public float seasonWeight = 0.1f;
        public float memoryWeight = 0.2f;
        
        private GameManager gameManager;
        private MemoryManager memoryManager;
        private DialogueSystem dialogueSystem;
        
        private List<GameEvent> eventDatabase = new List<GameEvent>();
        private List<ActiveEvent> activeEvents = new List<ActiveEvent>();
        private Dictionary<string, float> eventCooldowns = new Dictionary<string, float>();
        
        // 事件
        public UnityEngine.Events.UnityEvent<GameEvent> OnEventTriggered;
        public UnityEngine.Events.UnityEvent<GameEvent> OnEventCompleted;
        public UnityEngine.Events.UnityEvent<GameEvent> OnEventFailed;
        
        private void Start()
        {
            gameManager = GameManager.Instance;
            memoryManager = GetComponent<MemoryManager>();
            dialogueSystem = GetComponent<DialogueSystem>();
            
            if (gameManager != null)
            {
                gameManager.OnWeekChanged.AddListener(OnWeekChanged);
                gameManager.OnCharacterChanged.AddListener(OnCharacterChanged);
            }
            
            InitializeEventDatabase();
        }
        
        /// <summary>
        /// 初始化事件数据库
        /// </summary>
        private void InitializeEventDatabase()
        {
            eventDatabase.Clear();
            
            // 基础事件
            AddBasicEvents();
            
            // 年龄相关事件
            AddAgeSpecificEvents();
            
            // 序列相关事件
            AddPathwayEvents();
            
            // 特殊事件
            AddSpecialEvents();
            
            Debug.Log($"事件数据库初始化完成，共{eventDatabase.Count}个事件");
        }
        
        /// <summary>
        /// 添加基础事件
        /// </summary>
        private void AddBasicEvents()
        {
            // 日常生活事件
            eventDatabase.Add(new GameEvent
            {
                id = "daily_discovery",
                title = "意外发现",
                description = "在日常活动中发现了一些有趣的东西",
                type = EventType.Discovery,
                triggerConditions = new EventConditions
                {
                    minAge = 52, // 1岁以上
                    maxAge = 999,
                    minSanity = 30
                },
                effects = new List<EventEffect>
                {
                    new EventEffect { type = EffectType.IntelligenceChange, value = 2 },
                    new EventEffect { type = EffectType.SanityChange, value = 3 }
                },
                weight = 1.0f,
                cooldownWeeks = 4
            });
            
            eventDatabase.Add(new GameEvent
            {
                id = "social_encounter",
                title = "社交邂逅",
                description = "遇到了一个有趣的人，进行了愉快的交谈",
                type = EventType.Social,
                triggerConditions = new EventConditions
                {
                    minAge = 52 * 5, // 5岁以上
                    minCharm = 30
                },
                effects = new List<EventEffect>
                {
                    new EventEffect { type = EffectType.CharmChange, value = 3 },
                    new EventEffect { type = EffectType.SanityChange, value = 5 }
                },
                weight = 0.8f,
                cooldownWeeks = 2
            });
            
            eventDatabase.Add(new GameEvent
            {
                id = "mysterious_dream",
                title = "神秘梦境",
                description = "做了一个充满象征意义的奇异梦境",
                type = EventType.Mystical,
                triggerConditions = new EventConditions
                {
                    minAge = 52 * 3, // 3岁以上
                    maxSanity = 70
                },
                effects = new List<EventEffect>
                {
                    new EventEffect { type = EffectType.MagicChange, value = 4 },
                    new EventEffect { type = EffectType.SanityChange, value = -2 }
                },
                weight = 0.6f,
                cooldownWeeks = 6
            });
        }
        
        /// <summary>
        /// 添加年龄相关事件
        /// </summary>
        private void AddAgeSpecificEvents()
        {
            // 幼年期事件
            eventDatabase.Add(new GameEvent
            {
                id = "first_words",
                title = "第一次说话",
                description = "说出了第一个完整的句子，表达了内心的想法",
                type = EventType.Milestone,
                triggerConditions = new EventConditions
                {
                    minAge = 52,
                    maxAge = 52 * 3,
                    minIntelligence = 40
                },
                effects = new List<EventEffect>
                {
                    new EventEffect { type = EffectType.IntelligenceChange, value = 5 },
                    new EventEffect { type = EffectType.CharmChange, value = 3 }
                },
                weight = 2.0f,
                isUnique = true
            });
            
            // 少年期事件
            eventDatabase.Add(new GameEvent
            {
                id = "power_awakening",
                title = "力量觉醒",
                description = "第一次感受到体内潜藏的神秘力量",
                type = EventType.Awakening,
                triggerConditions = new EventConditions
                {
                    minAge = 52 * 10,
                    maxAge = 52 * 16,
                    minMagic = 60
                },
                effects = new List<EventEffect>
                {
                    new EventEffect { type = EffectType.MagicChange, value = 10 },
                    new EventEffect { type = EffectType.SanityChange, value = -5 }
                },
                weight = 1.5f,
                isUnique = true
            });
            
            // 青年期事件
            eventDatabase.Add(new GameEvent
            {
                id = "identity_crisis",
                title = "身份认知危机",
                description = "开始质疑自己的身份和存在的意义",
                type = EventType.Crisis,
                triggerConditions = new EventConditions
                {
                    minAge = 52 * 16,
                    maxAge = 52 * 18,
                    maxSanity = 50
                },
                effects = new List<EventEffect>
                {
                    new EventEffect { type = EffectType.IntelligenceChange, value = 5 },
                    new EventEffect { type = EffectType.SanityChange, value = -10 }
                },
                weight = 1.2f,
                cooldownWeeks = 12
            });
        }
        
        /// <summary>
        /// 添加序列相关事件
        /// </summary>
        private void AddPathwayEvents()
        {
            // 学徒途径事件
            eventDatabase.Add(new GameEvent
            {
                id = "apprentice_insight",
                title = "学徒的洞察",
                description = "在学习中获得了深刻的洞察，理解了知识的真谛",
                type = EventType.Pathway,
                triggerConditions = new EventConditions
                {
                    requiredPathway = PathwayType.Apprentice,
                    minIntelligence = 80
                },
                effects = new List<EventEffect>
                {
                    new EventEffect { type = EffectType.IntelligenceChange, value = 8 },
                    new EventEffect { type = EffectType.MagicChange, value = 5 }
                },
                weight = 1.0f,
                cooldownWeeks = 8
            });
            
            // 占卜家途径事件
            eventDatabase.Add(new GameEvent
            {
                id = "seer_vision",
                title = "预言之视",
                description = "看到了未来的片段，但代价是理智的损耗",
                type = EventType.Pathway,
                triggerConditions = new EventConditions
                {
                    requiredPathway = PathwayType.Seer,
                    minMagic = 70
                },
                effects = new List<EventEffect>
                {
                    new EventEffect { type = EffectType.MagicChange, value = 10 },
                    new EventEffect { type = EffectType.SanityChange, value = -8 }
                },
                weight = 0.8f,
                cooldownWeeks = 10
            });
        }
        
        /// <summary>
        /// 添加特殊事件
        /// </summary>
        private void AddSpecialEvents()
        {
            // 序列晋升事件
            eventDatabase.Add(new GameEvent
            {
                id = "sequence_promotion_opportunity",
                title = "晋升机会",
                description = "感受到了晋升的契机，可以尝试提升序列等级",
                type = EventType.Promotion,
                triggerConditions = new EventConditions
                {
                    canPromoteSequence = true
                },
                effects = new List<EventEffect>
                {
                    new EventEffect { type = EffectType.TriggerEvent, value = 0, description = "触发序列晋升仪式" }
                },
                weight = 2.0f,
                cooldownWeeks = 20
            });
            
            // 疯狂边缘事件
            eventDatabase.Add(new GameEvent
            {
                id = "madness_whispers",
                title = "疯狂低语",
                description = "听到了来自虚空的低语，理智受到严重冲击",
                type = EventType.Crisis,
                triggerConditions = new EventConditions
                {
                    maxSanity = 20
                },
                effects = new List<EventEffect>
                {
                    new EventEffect { type = EffectType.SanityChange, value = -15 },
                    new EventEffect { type = EffectType.MagicChange, value = 8 }
                },
                weight = 1.5f,
                cooldownWeeks = 15
            });
        }
        
        /// <summary>
        /// 周数变化时检查事件
        /// </summary>
        private void OnWeekChanged(int week)
        {
            // 更新冷却时间
            UpdateCooldowns();
            
            // 检查事件触发
            CheckEventTriggers();
            
            // 更新活跃事件
            UpdateActiveEvents();
        }
        
        /// <summary>
        /// 角色状态变化时检查事件
        /// </summary>
        private void OnCharacterChanged(CharacterData character)
        {
            // 检查状态变化触发的特殊事件
            CheckStatusEvents(character);
        }
        
        /// <summary>
        /// 检查事件触发
        /// </summary>
        private void CheckEventTriggers()
        {
            if (gameManager?.character == null) return;
            
            // 随机事件检查
            if (UnityEngine.Random.value < baseEventChance)
            {
                TriggerRandomEvent();
            }
            
            // 特殊事件检查
            if (UnityEngine.Random.value < specialEventChance)
            {
                TriggerSpecialEvent();
            }
        }
        
        /// <summary>
        /// 触发随机事件
        /// </summary>
        public void TriggerRandomEvent()
        {
            var availableEvents = GetAvailableEvents(EventType.Discovery, EventType.Social, EventType.Mystical);
            if (availableEvents.Count == 0) return;
            
            var selectedEvent = SelectEventByWeight(availableEvents);
            if (selectedEvent != null)
            {
                TriggerEvent(selectedEvent);
            }
        }
        
        /// <summary>
        /// 触发特殊事件
        /// </summary>
        private void TriggerSpecialEvent()
        {
            var availableEvents = GetAvailableEvents(EventType.Milestone, EventType.Awakening, 
                EventType.Crisis, EventType.Pathway, EventType.Promotion);
            if (availableEvents.Count == 0) return;
            
            var selectedEvent = SelectEventByWeight(availableEvents);
            if (selectedEvent != null)
            {
                TriggerEvent(selectedEvent);
            }
        }
        
        /// <summary>
        /// 获取可用事件
        /// </summary>
        private List<GameEvent> GetAvailableEvents(params EventType[] types)
        {
            if (gameManager?.character == null) return new List<GameEvent>();
            
            var character = gameManager.character;
            var availableEvents = new List<GameEvent>();
            
            foreach (var gameEvent in eventDatabase)
            {
                // 检查事件类型
                if (types.Length > 0 && !types.Contains(gameEvent.type))
                    continue;
                
                // 检查是否在冷却中
                if (IsEventOnCooldown(gameEvent.id))
                    continue;
                
                // 检查是否是唯一事件且已触发
                if (gameEvent.isUnique && HasEventBeenTriggered(gameEvent.id))
                    continue;
                
                // 检查触发条件
                if (CheckEventConditions(gameEvent.triggerConditions, character))
                {
                    availableEvents.Add(gameEvent);
                }
            }
            
            return availableEvents;
        }
        
        /// <summary>
        /// 检查事件条件
        /// </summary>
        private bool CheckEventConditions(EventConditions conditions, CharacterData character)
        {
            // 年龄检查
            if (character.age < conditions.minAge || character.age > conditions.maxAge)
                return false;
            
            // 属性检查
            if (character.intelligence < conditions.minIntelligence ||
                character.magic < conditions.minMagic ||
                character.physique < conditions.minPhysique ||
                character.charm < conditions.minCharm)
                return false;
            
            if (character.intelligence > conditions.maxIntelligence ||
                character.magic > conditions.maxMagic ||
                character.physique > conditions.maxPhysique ||
                character.charm > conditions.maxCharm)
                return false;
            
            // 理智检查
            if (character.sanity < conditions.minSanity || character.sanity > conditions.maxSanity)
                return false;
            
            // 序列检查
            if (conditions.requiredPathway != PathwayType.None && 
                character.currentPathway != conditions.requiredPathway)
                return false;
            
            if (character.sequenceLevel < conditions.minSequenceLevel ||
                character.sequenceLevel > conditions.maxSequenceLevel)
                return false;
            
            // 特殊条件检查
            if (conditions.canPromoteSequence && !character.CanPromoteSequence())
                return false;
            
            return true;
        }
        
        /// <summary>
        /// 按权重选择事件
        /// </summary>
        private GameEvent SelectEventByWeight(List<GameEvent> events)
        {
            if (events.Count == 0) return null;
            
            float totalWeight = 0f;
            var weightedEvents = new List<(GameEvent gameEvent, float weight)>();
            
            foreach (var gameEvent in events)
            {
                float adjustedWeight = CalculateAdjustedWeight(gameEvent);
                totalWeight += adjustedWeight;
                weightedEvents.Add((gameEvent, adjustedWeight));
            }
            
            float randomValue = UnityEngine.Random.value * totalWeight;
            float currentWeight = 0f;
            
            foreach (var (gameEvent, weight) in weightedEvents)
            {
                currentWeight += weight;
                if (randomValue <= currentWeight)
                {
                    return gameEvent;
                }
            }
            
            return events.Last(); // 备用返回
        }
        
        /// <summary>
        /// 计算调整后的权重
        /// </summary>
        private float CalculateAdjustedWeight(GameEvent gameEvent)
        {
            float weight = gameEvent.weight;
            
            if (gameManager?.character == null) return weight;
            
            var character = gameManager.character;
            
            // 根据角色状态调整权重
            switch (gameEvent.type)
            {
                case EventType.Mystical:
                    weight *= (100 - character.sanity) / 100f + 0.5f; // 理智越低，神秘事件越容易发生
                    break;
                    
                case EventType.Social:
                    weight *= character.charm / 100f + 0.5f; // 魅力越高，社交事件越容易发生
                    break;
                    
                case EventType.Discovery:
                    weight *= character.intelligence / 100f + 0.5f; // 智力越高，发现事件越容易发生
                    break;
                    
                case EventType.Crisis:
                    weight *= (100 - character.sanity) / 50f; // 理智越低，危机事件越容易发生
                    break;
            }
            
            return Mathf.Max(weight, 0.1f);
        }
        
        /// <summary>
        /// 触发事件
        /// </summary>
        public void TriggerEvent(GameEvent gameEvent)
        {
            if (gameEvent == null || activeEvents.Count >= maxActiveEvents) return;
            
            var activeEvent = new ActiveEvent
            {
                gameEvent = gameEvent,
                startWeek = gameManager.currentWeek,
                isActive = true
            };
            
            activeEvents.Add(activeEvent);
            
            // 应用事件效果
            ApplyEventEffects(gameEvent);
            
            // 添加到冷却列表
            if (gameEvent.cooldownWeeks > 0)
            {
                eventCooldowns[gameEvent.id] = gameEvent.cooldownWeeks;
            }
            
            // 创建记忆
            CreateEventMemory(gameEvent);
            
            // 触发对话（如果适用）
            TriggerEventDialogue(gameEvent);
            
            OnEventTriggered?.Invoke(gameEvent);
            
            Debug.Log($"触发事件：{gameEvent.title}");
        }
        
        /// <summary>
        /// 应用事件效果
        /// </summary>
        private void ApplyEventEffects(GameEvent gameEvent)
        {
            if (gameManager?.character == null) return;
            
            var character = gameManager.character;
            
            foreach (var effect in gameEvent.effects)
            {
                switch (effect.type)
                {
                    case EffectType.IntelligenceChange:
                        character.intelligence += effect.value;
                        break;
                    case EffectType.MagicChange:
                        character.magic += effect.value;
                        break;
                    case EffectType.PhysiqueChange:
                        character.physique += effect.value;
                        break;
                    case EffectType.CharmChange:
                        character.charm += effect.value;
                        break;
                    case EffectType.SanityChange:
                        character.sanity += effect.value;
                        break;
                    case EffectType.GoldChange:
                        character.gold += effect.value;
                        break;
                    case EffectType.AddPotion:
                        // 添加随机魔药
                        string potion = GenerateRandomPotion();
                        character.ownedPotions.Add(potion);
                        break;
                    case EffectType.TriggerEvent:
                        // 触发其他事件
                        HandleSpecialEventTrigger(effect.description);
                        break;
                }
            }
            
            // 确保属性在合理范围内
            ClampCharacterStats(character);
        }
        
        /// <summary>
        /// 创建事件记忆
        /// </summary>
        private void CreateEventMemory(GameEvent gameEvent)
        {
            if (gameManager?.character == null) return;
            
            float importance = CalculateEventImportance(gameEvent);
            
            var memory = new MemoryEntry(
                gameManager.currentWeek,
                gameEvent.title,
                gameEvent.description,
                importance
            );
            
            memory.tags.Add("事件");
            memory.tags.Add(gameEvent.type.ToString());
            
            if (memoryManager != null)
            {
                memoryManager.AddMemory(memory);
            }
            else
            {
                gameManager.character.AddMemory(memory);
            }
        }
        
        /// <summary>
        /// 计算事件重要性
        /// </summary>
        private float CalculateEventImportance(GameEvent gameEvent)
        {
            float importance = 5.0f; // 基础重要性
            
            // 根据事件类型调整
            importance += gameEvent.type switch
            {
                EventType.Milestone => 3.0f,
                EventType.Awakening => 3.5f,
                EventType.Crisis => 2.5f,
                EventType.Promotion => 4.0f,
                EventType.Pathway => 2.0f,
                EventType.Mystical => 1.5f,
                EventType.Social => 1.0f,
                EventType.Discovery => 1.0f,
                _ => 0.0f
            };
            
            // 唯一事件更重要
            if (gameEvent.isUnique)
                importance += 2.0f;
            
            return Mathf.Clamp(importance, 1.0f, 10.0f);
        }
        
        /// <summary>
        /// 触发事件对话
        /// </summary>
        private void TriggerEventDialogue(GameEvent gameEvent)
        {
            if (dialogueSystem == null) return;
            
            // 某些事件类型会触发对话
            var dialogueTypes = new[] { 
                EventType.Milestone, EventType.Awakening, 
                EventType.Crisis, EventType.Mystical 
            };
            
            if (dialogueTypes.Contains(gameEvent.type))
            {
                // 延迟触发对话，让事件效果先生效
                Invoke(nameof(DelayedDialogueTrigger), 1f);
            }
        }
        
        private void DelayedDialogueTrigger()
        {
            dialogueSystem?.TriggerRandomDialogue();
        }
        
        // 辅助方法
        private void UpdateCooldowns()
        {
            var keys = new List<string>(eventCooldowns.Keys);
            foreach (var key in keys)
            {
                eventCooldowns[key]--;
                if (eventCooldowns[key] <= 0)
                {
                    eventCooldowns.Remove(key);
                }
            }
        }
        
        private void UpdateActiveEvents()
        {
            for (int i = activeEvents.Count - 1; i >= 0; i--)
            {
                var activeEvent = activeEvents[i];
                
                // 检查事件是否应该结束
                if (ShouldEventEnd(activeEvent))
                {
                    CompleteEvent(activeEvent);
                    activeEvents.RemoveAt(i);
                }
            }
        }
        
        private bool ShouldEventEnd(ActiveEvent activeEvent)
        {
            // 大多数事件在触发后立即结束
            return true;
        }
        
        private void CompleteEvent(ActiveEvent activeEvent)
        {
            OnEventCompleted?.Invoke(activeEvent.gameEvent);
        }
        
        private bool IsEventOnCooldown(string eventId)
        {
            return eventCooldowns.ContainsKey(eventId);
        }
        
        private bool HasEventBeenTriggered(string eventId)
        {
            if (gameManager?.character == null) return false;
            
            return gameManager.character.memories.Any(m => 
                m.tags.Contains("事件") && m.eventTitle.Contains(eventId));
        }
        
        private void CheckStatusEvents(CharacterData character)
        {
            // 检查特定状态触发的事件
            if (character.sanity <= 10)
            {
                var crisisEvents = GetAvailableEvents(EventType.Crisis);
                if (crisisEvents.Count > 0)
                {
                    TriggerEvent(crisisEvents.First());
                }
            }
        }
        
        private string GenerateRandomPotion()
        {
            var pathways = System.Enum.GetValues(typeof(PathwayType));
            var randomPathway = (PathwayType)pathways.GetValue(UnityEngine.Random.Range(1, pathways.Length));
            int sequence = UnityEngine.Random.Range(7, 10);
            
            return $"{randomPathway}_Sequence_{sequence}";
        }
        
        private void ClampCharacterStats(CharacterData character)
        {
            character.intelligence = Mathf.Clamp(character.intelligence, 0, 200);
            character.magic = Mathf.Clamp(character.magic, 0, 200);
            character.physique = Mathf.Clamp(character.physique, 0, 200);
            character.charm = Mathf.Clamp(character.charm, 0, 200);
            character.sanity = Mathf.Clamp(character.sanity, 0, 100);
            character.gold = Mathf.Max(character.gold, 0);
        }
        
        private void HandleSpecialEventTrigger(string description)
        {
            // 处理特殊事件触发
            Debug.Log($"特殊事件触发：{description}");
        }
        
        private void OnDestroy()
        {
            if (gameManager != null)
            {
                gameManager.OnWeekChanged.RemoveListener(OnWeekChanged);
                gameManager.OnCharacterChanged.RemoveListener(OnCharacterChanged);
            }
        }
    }
    
    // 数据结构
    [Serializable]
    public class GameEvent
    {
        public string id;
        public string title;
        [TextArea(2, 4)]
        public string description;
        public EventType type;
        public EventConditions triggerConditions = new EventConditions();
        public List<EventEffect> effects = new List<EventEffect>();
        public float weight = 1.0f;
        public int cooldownWeeks = 0;
        public bool isUnique = false;
    }
    
    [Serializable]
    public class EventConditions
    {
        public int minAge = 0;
        public int maxAge = 999;
        public int minIntelligence = 0;
        public int maxIntelligence = 999;
        public int minMagic = 0;
        public int maxMagic = 999;
        public int minPhysique = 0;
        public int maxPhysique = 999;
        public int minCharm = 0;
        public int maxCharm = 999;
        public int minSanity = 0;
        public int maxSanity = 100;
        public PathwayType requiredPathway = PathwayType.None;
        public int minSequenceLevel = 0;
        public int maxSequenceLevel = 9;
        public bool canPromoteSequence = false;
    }
    
    [Serializable]
    public class ActiveEvent
    {
        public GameEvent gameEvent;
        public int startWeek;
        public bool isActive;
        public Dictionary<string, object> eventData = new Dictionary<string, object>();
    }
    
    [Serializable]
    public enum EventType
    {
        Discovery,      // 发现
        Social,         // 社交
        Mystical,       // 神秘
        Milestone,      // 里程碑
        Awakening,      // 觉醒
        Crisis,         // 危机
        Pathway,        // 途径
        Promotion       // 晋升
    }
}