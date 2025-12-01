using System;
using System.Collections.Generic;
using UnityEngine;

namespace DivineHeir.Core
{
    /// <summary>
    /// 角色核心数据类 - 管理神嗣的所有属性和状态
    /// </summary>
    [Serializable]
    public class CharacterData
    {
        [Header("基础信息")]
        public string characterName = "未命名的神嗣";
        public int age = 0; // 当前年龄（周数）
        public Gender gender = Gender.Unknown;
        public int currentStage = 0; // 0=容器期, 1=幼年, 2=少年, 3=青年
        
        [Header("核心属性")]
        public int intelligence = 50;    // 智力
        public int magic = 50;          // 魔力
        public int physique = 50;       // 体质
        public int charm = 50;          // 魅力
        public int sanity = 100;        // 理智值 (0-100)
        
        [Header("资源")]
        public int actionPoints = 5;    // 行动力 (每周重置)
        public int gold = 1000;         // 金币
        
        [Header("序列系统")]
        public PathwayType currentPathway = PathwayType.None;
        public int sequenceLevel = 9;   // 序列等级 (9最低, 0最高)
        public List<string> ownedPotions = new List<string>(); // 拥有的魔药
        
        [Header("性格标签")]
        public List<PersonalityTag> personalityTags = new List<PersonalityTag>();
        
        [Header("记忆系统")]
        public List<MemoryEntry> memories = new List<MemoryEntry>();
        
        /// <summary>
        /// 获取当前总体实力评分
        /// </summary>
        public int GetOverallPower()
        {
            int baseStats = (intelligence + magic + physique + charm) / 4;
            int sequenceBonus = (9 - sequenceLevel) * 20; // 序列越高奖励越多
            return baseStats + sequenceBonus;
        }
        
        /// <summary>
        /// 检查是否满足序列晋升条件
        /// </summary>
        public bool CanPromoteSequence()
        {
            if (sequenceLevel <= 0) return false; // 已经是最高序列
            
            // 基础属性要求
            int requiredStats = 60 + (9 - sequenceLevel) * 10;
            bool statsReady = intelligence >= requiredStats || magic >= requiredStats;
            
            // 需要对应的魔药
            string requiredPotion = $"{currentPathway}_Sequence_{sequenceLevel - 1}";
            bool hasPotion = ownedPotions.Contains(requiredPotion);
            
            return statsReady && hasPotion;
        }
        
        /// <summary>
        /// 添加性格标签
        /// </summary>
        public void AddPersonalityTag(PersonalityTag tag)
        {
            if (!personalityTags.Contains(tag))
            {
                personalityTags.Add(tag);
                
                // 限制标签数量，移除最旧的
                if (personalityTags.Count > 10)
                {
                    personalityTags.RemoveAt(0);
                }
            }
        }
        
        /// <summary>
        /// 添加记忆
        /// </summary>
        public void AddMemory(MemoryEntry memory)
        {
            memories.Add(memory);
            
            // 按重要性排序，只保留重要记忆
            memories.Sort((a, b) => b.importance.CompareTo(a.importance));
            if (memories.Count > 50)
            {
                memories.RemoveRange(50, memories.Count - 50);
            }
        }
    }
    
    [Serializable]
    public enum Gender
    {
        Unknown,
        Male,
        Female
    }
    
    [Serializable]
    public enum PathwayType
    {
        None,
        Fool,           // 愚者途径
        Apprentice,     // 学徒途径  
        Seer,           // 占卜家途径
        Sleepless,      // 不眠者途径
        Warrior,        // 战士途径
        Reader,         // 读者途径
        Mystery,        // 神秘学家途径
        Sailor,         // 水手途径
        Hunter,         // 猎人途径
        Monster,        // 怪物途径
        Prisoner,       // 囚徒途径
        Lawyer,         // 律师途径
        Death,          // 死神途径
        Twilight,       // 黄昏巨人途径
        Storm,          // 风暴途径
        Visionary,      // 观众途径
        Sun,            // 太阳途径
        Tyrant,         // 暴君途径
        WhiteTower,     // 白塔途径
        Paragon,        // 完美者途径
        Error,          // 错误途径
        Door            // 门途径
    }
    
    [Serializable]
    public class PersonalityTag
    {
        public string tagName;
        public float intensity; // 强度 0-1
        public string description;
        
        public PersonalityTag(string name, float intensity, string desc = "")
        {
            this.tagName = name;
            this.intensity = intensity;
            this.description = desc;
        }
        
        public override bool Equals(object obj)
        {
            if (obj is PersonalityTag other)
                return tagName == other.tagName;
            return false;
        }
        
        public override int GetHashCode()
        {
            return tagName.GetHashCode();
        }
    }
    
    [Serializable]
    public class MemoryEntry
    {
        public int weekNumber;      // 发生的周数
        public string eventTitle;   // 事件标题
        public string description;  // 详细描述
        public float importance;    // 重要性评分 0-10
        public List<string> tags;   // 事件标签
        public DateTime timestamp;  // 记录时间
        
        public MemoryEntry(int week, string title, string desc, float imp)
        {
            weekNumber = week;
            eventTitle = title;
            description = desc;
            importance = imp;
            tags = new List<string>();
            timestamp = DateTime.Now;
        }
    }
}