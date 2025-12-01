using System.Collections.Generic;
using UnityEngine;

namespace DivineHeir.Core
{
    /// <summary>
    /// 活动数据库 - 定义所有可用的活动
    /// </summary>
    [CreateAssetMenu(fileName = "ActivityDatabase", menuName = "Divine Heir/Activity Database")]
    public class ActivityDatabase : ScriptableObject
    {
        [Header("学习类活动")]
        public List<ActivityData> studyActivities = new List<ActivityData>();
        
        [Header("工作类活动")]
        public List<ActivityData> workActivities = new List<ActivityData>();
        
        [Header("休闲类活动")]
        public List<ActivityData> leisureActivities = new List<ActivityData>();
        
        [Header("探索类活动")]
        public List<ActivityData> exploreActivities = new List<ActivityData>();
        
        [Header("仪式类活动")]
        public List<ActivityData> ritualActivities = new List<ActivityData>();
        
        /// <summary>
        /// 获取指定类型的所有活动
        /// </summary>
        public List<ActivityData> GetActivitiesByType(ActivityType type)
        {
            return type switch
            {
                ActivityType.Study => studyActivities,
                ActivityType.Work => workActivities,
                ActivityType.Rest => leisureActivities,
                ActivityType.Socialize => leisureActivities,
                ActivityType.Explore => exploreActivities,
                ActivityType.Ritual => ritualActivities,
                _ => new List<ActivityData>()
            };
        }
        
        /// <summary>
        /// 根据角色状态过滤可用活动
        /// </summary>
        public List<ActivityData> GetAvailableActivities(CharacterData character)
        {
            var availableActivities = new List<ActivityData>();
            
            // 检查所有活动类型
            foreach (ActivityType type in System.Enum.GetValues(typeof(ActivityType)))
            {
                var activities = GetActivitiesByType(type);
                foreach (var activity in activities)
                {
                    if (IsActivityAvailable(activity, character))
                    {
                        availableActivities.Add(activity);
                    }
                }
            }
            
            return availableActivities;
        }
        
        /// <summary>
        /// 检查活动是否可用
        /// </summary>
        private bool IsActivityAvailable(ActivityData activity, CharacterData character)
        {
            // 检查年龄要求
            if (character.age < activity.minAge || character.age > activity.maxAge)
                return false;
            
            // 检查属性要求
            if (character.intelligence < activity.requiredIntelligence ||
                character.magic < activity.requiredMagic ||
                character.physique < activity.requiredPhysique ||
                character.charm < activity.requiredCharm)
                return false;
            
            // 检查金币要求
            if (character.gold < activity.goldCost)
                return false;
            
            // 检查序列要求
            if (activity.requiredPathway != PathwayType.None && 
                character.currentPathway != activity.requiredPathway)
                return false;
            
            if (character.sequenceLevel > activity.maxSequenceLevel)
                return false;
            
            return true;
        }
        
        /// <summary>
        /// 初始化默认活动数据
        /// </summary>
        [ContextMenu("Initialize Default Activities")]
        public void InitializeDefaultActivities()
        {
            // 学习类活动
            studyActivities.Clear();
            studyActivities.Add(new ActivityData
            {
                id = "study_basic",
                name = "基础学习",
                description = "学习基本的读写算术，提升智力",
                type = ActivityType.Study,
                apCost = 1,
                minAge = 0,
                maxAge = 999,
                intelligenceGain = new StatRange(3, 6),
                magicGain = new StatRange(0, 2),
                sanityChange = new StatRange(-1, 0)
            });
            
            studyActivities.Add(new ActivityData
            {
                id = "study_occult",
                name = "神秘学研究",
                description = "深入研究神秘学知识，大幅提升魔力但可能损害理智",
                type = ActivityType.Study,
                apCost = 2,
                minAge = 52 * 10, // 10岁以上
                requiredIntelligence = 60,
                intelligenceGain = new StatRange(2, 4),
                magicGain = new StatRange(5, 10),
                sanityChange = new StatRange(-5, -2),
                goldCost = 50
            });
            
            // 工作类活动
            workActivities.Clear();
            workActivities.Add(new ActivityData
            {
                id = "work_simple",
                name = "简单打工",
                description = "做一些简单的体力活，赚取少量金币",
                type = ActivityType.Work,
                apCost = 1,
                minAge = 52 * 8, // 8岁以上
                maxAge = 999,
                physiqueGain = new StatRange(1, 3),
                goldGain = new StatRange(30, 80),
                sanityChange = new StatRange(-2, 0)
            });
            
            workActivities.Add(new ActivityData
            {
                id = "work_dangerous",
                name = "危险工作",
                description = "在码头或工厂做危险工作，收入丰厚但风险很大",
                type = ActivityType.Work,
                apCost = 2,
                minAge = 52 * 14, // 14岁以上
                requiredPhysique = 50,
                physiqueGain = new StatRange(2, 5),
                goldGain = new StatRange(100, 200),
                sanityChange = new StatRange(-8, -3)
            });
            
            // 休闲类活动
            leisureActivities.Clear();
            leisureActivities.Add(new ActivityData
            {
                id = "rest_simple",
                name = "简单休息",
                description = "在家中休息，恢复理智和体力",
                type = ActivityType.Rest,
                apCost = 1,
                physiqueGain = new StatRange(1, 3),
                sanityChange = new StatRange(5, 10)
            });
            
            leisureActivities.Add(new ActivityData
            {
                id = "socialize_cafe",
                name = "咖啡厅社交",
                description = "在咖啡厅与人交谈，提升魅力和理智",
                type = ActivityType.Socialize,
                apCost = 1,
                minAge = 52 * 12, // 12岁以上
                charmGain = new StatRange(2, 5),
                sanityChange = new StatRange(2, 6),
                goldCost = 20
            });
            
            // 探索类活动
            exploreActivities.Clear();
            exploreActivities.Add(new ActivityData
            {
                id = "explore_library",
                name = "图书馆探索",
                description = "在古老的图书馆中寻找神秘知识",
                type = ActivityType.Explore,
                apCost = 2,
                minAge = 52 * 6, // 6岁以上
                requiredIntelligence = 40,
                intelligenceGain = new StatRange(1, 3),
                magicGain = new StatRange(2, 5),
                sanityChange = new StatRange(-3, -1),
                potionChance = 0.2f
            });
            
            exploreActivities.Add(new ActivityData
            {
                id = "explore_underground",
                name = "地下探索",
                description = "探索城市的地下通道，寻找古老的遗迹",
                type = ActivityType.Explore,
                apCost = 3,
                minAge = 52 * 16, // 16岁以上
                requiredPhysique = 60,
                requiredMagic = 50,
                magicGain = new StatRange(3, 8),
                sanityChange = new StatRange(-10, -5),
                potionChance = 0.4f,
                goldCost = 100
            });
            
            Debug.Log("默认活动数据已初始化");
        }
    }
    
    [System.Serializable]
    public class ActivityData
    {
        [Header("基本信息")]
        public string id;
        public string name;
        [TextArea(2, 4)]
        public string description;
        public ActivityType type;
        public int apCost = 1;
        
        [Header("可用条件")]
        public int minAge = 0;
        public int maxAge = 999;
        public int requiredIntelligence = 0;
        public int requiredMagic = 0;
        public int requiredPhysique = 0;
        public int requiredCharm = 0;
        public PathwayType requiredPathway = PathwayType.None;
        public int maxSequenceLevel = 9;
        public int goldCost = 0;
        
        [Header("效果")]
        public StatRange intelligenceGain = new StatRange(0, 0);
        public StatRange magicGain = new StatRange(0, 0);
        public StatRange physiqueGain = new StatRange(0, 0);
        public StatRange charmGain = new StatRange(0, 0);
        public StatRange sanityChange = new StatRange(0, 0);
        public StatRange goldGain = new StatRange(0, 0);
        
        [Header("特殊效果")]
        [Range(0f, 1f)]
        public float potionChance = 0f; // 获得魔药的几率
        [Range(0f, 1f)]
        public float eventChance = 0f;  // 触发特殊事件的几率
        
        /// <summary>
        /// 创建对应的WeeklyActivity
        /// </summary>
        public WeeklyActivity CreateWeeklyActivity()
        {
            return new WeeklyActivity(type, name, description, apCost);
        }
    }
    
    [System.Serializable]
    public struct StatRange
    {
        public int min;
        public int max;
        
        public StatRange(int min, int max)
        {
            this.min = min;
            this.max = max;
        }
        
        public int GetRandomValue()
        {
            return Random.Range(min, max + 1);
        }
    }
}