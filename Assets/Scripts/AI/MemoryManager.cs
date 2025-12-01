using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DivineHeir.Core;

namespace DivineHeir.AI
{
    /// <summary>
    /// 记忆管理系统 - 处理角色记忆的存储、检索和重要性评估
    /// </summary>
    public class MemoryManager : MonoBehaviour
    {
        [Header("记忆设置")]
        public int maxShortTermMemories = 20;
        public int maxLongTermMemories = 50;
        public float shortTermDecayRate = 0.1f;
        public float longTermThreshold = 7.0f;
        public float memoryConsolidationInterval = 168f; // 一周（小时）
        
        [Header("重要性权重")]
        public float emotionalWeight = 0.3f;
        public float uniquenessWeight = 0.2f;
        public float recencyWeight = 0.2f;
        public float consequenceWeight = 0.3f;
        
        private GameManager gameManager;
        private List<MemoryCluster> memoryClusters = new List<MemoryCluster>();
        private Dictionary<string, float> topicImportance = new Dictionary<string, float>();
        
        // 事件
        public UnityEngine.Events.UnityEvent<MemoryEntry> OnMemoryAdded;
        public UnityEngine.Events.UnityEvent<MemoryEntry> OnMemoryConsolidated;
        public UnityEngine.Events.UnityEvent<List<MemoryEntry>> OnMemoryRecalled;
        
        private void Start()
        {
            gameManager = GameManager.Instance;
            
            if (gameManager != null)
            {
                gameManager.OnWeekChanged.AddListener(OnWeekChanged);
            }
            
            // 初始化主题重要性
            InitializeTopicImportance();
            
            // 开始记忆整理协程
            StartCoroutine(MemoryConsolidationCoroutine());
        }
        
        /// <summary>
        /// 初始化主题重要性
        /// </summary>
        private void InitializeTopicImportance()
        {
            topicImportance = new Dictionary<string, float>
            {
                { "生日", 8.0f },
                { "序列晋升", 9.0f },
                { "第一次", 7.5f },
                { "危险", 6.5f },
                { "成就", 7.0f },
                { "失败", 6.0f },
                { "对话", 5.5f },
                { "学习", 4.0f },
                { "工作", 3.5f },
                { "休息", 2.0f },
                { "探索", 6.0f },
                { "神秘事件", 8.5f },
                { "疯狂", 7.5f },
                { "觉醒", 9.5f }
            };
        }
        
        /// <summary>
        /// 添加记忆
        /// </summary>
        public void AddMemory(MemoryEntry memory)
        {
            if (gameManager?.character == null) return;
            
            // 重新评估记忆重要性
            memory.importance = EvaluateMemoryImportance(memory);
            
            // 添加到角色记忆中
            gameManager.character.AddMemory(memory);
            
            // 更新记忆聚类
            UpdateMemoryClusters(memory);
            
            // 触发事件
            OnMemoryAdded?.Invoke(memory);
            
            Debug.Log($"添加记忆：{memory.eventTitle}，重要性：{memory.importance:F1}");
        }
        
        /// <summary>
        /// 评估记忆重要性
        /// </summary>
        private float EvaluateMemoryImportance(MemoryEntry memory)
        {
            float importance = memory.importance; // 基础重要性
            
            // 情感权重
            float emotionalScore = CalculateEmotionalScore(memory);
            importance += emotionalScore * emotionalWeight;
            
            // 独特性权重
            float uniquenessScore = CalculateUniquenessScore(memory);
            importance += uniquenessScore * uniquenessWeight;
            
            // 时效性权重
            float recencyScore = CalculateRecencyScore(memory);
            importance += recencyScore * recencyWeight;
            
            // 后果权重
            float consequenceScore = CalculateConsequenceScore(memory);
            importance += consequenceScore * consequenceWeight;
            
            // 主题重要性
            float topicScore = CalculateTopicScore(memory);
            importance += topicScore;
            
            return Mathf.Clamp(importance, 0f, 10f);
        }
        
        /// <summary>
        /// 计算情感分数
        /// </summary>
        private float CalculateEmotionalScore(MemoryEntry memory)
        {
            float score = 0f;
            
            // 检查情感关键词
            var emotionalKeywords = new Dictionary<string, float>
            {
                { "快乐", 2.0f }, { "高兴", 2.0f }, { "兴奋", 2.5f },
                { "悲伤", 2.0f }, { "痛苦", 2.5f }, { "绝望", 3.0f },
                { "恐惧", 2.5f }, { "害怕", 2.0f }, { "惊恐", 3.0f },
                { "愤怒", 2.0f }, { "生气", 1.5f }, { "愤怒", 2.5f },
                { "惊讶", 1.5f }, { "震惊", 2.5f }, { "困惑", 1.0f },
                { "温暖", 1.5f }, { "感动", 2.0f }, { "骄傲", 2.0f }
            };
            
            foreach (var kvp in emotionalKeywords)
            {
                if (memory.description.Contains(kvp.Key))
                {
                    score += kvp.Value;
                }
            }
            
            return Mathf.Min(score, 5f);
        }
        
        /// <summary>
        /// 计算独特性分数
        /// </summary>
        private float CalculateUniquenessScore(MemoryEntry memory)
        {
            if (gameManager?.character == null) return 0f;
            
            // 检查是否是第一次经历
            var similarMemories = gameManager.character.memories
                .Where(m => m.eventTitle.Contains(memory.eventTitle.Split(' ')[0]))
                .ToList();
            
            if (similarMemories.Count <= 1) // 包括当前记忆
            {
                return 3.0f; // 第一次经历很重要
            }
            
            // 检查独特关键词
            var uniqueKeywords = new List<string>
            {
                "第一次", "首次", "初次", "从未", "史无前例",
                "奇迹", "神迹", "异象", "预言", "启示"
            };
            
            foreach (var keyword in uniqueKeywords)
            {
                if (memory.description.Contains(keyword))
                {
                    return 2.5f;
                }
            }
            
            return 0f;
        }
        
        /// <summary>
        /// 计算时效性分数
        /// </summary>
        private float CalculateRecencyScore(MemoryEntry memory)
        {
            if (gameManager == null) return 0f;
            
            int weeksSince = gameManager.currentWeek - memory.weekNumber;
            
            if (weeksSince == 0) return 2.0f; // 本周发生
            if (weeksSince <= 2) return 1.5f; // 两周内
            if (weeksSince <= 4) return 1.0f; // 一个月内
            if (weeksSince <= 12) return 0.5f; // 三个月内
            
            return 0f;
        }
        
        /// <summary>
        /// 计算后果分数
        /// </summary>
        private float CalculateConsequenceScore(MemoryEntry memory)
        {
            float score = 0f;
            
            // 检查后果关键词
            var consequenceKeywords = new Dictionary<string, float>
            {
                { "改变", 2.0f }, { "转折", 2.5f }, { "决定", 2.0f },
                { "选择", 1.5f }, { "影响", 1.5f }, { "结果", 1.0f },
                { "成功", 2.0f }, { "失败", 2.0f }, { "胜利", 2.5f },
                { "失去", 2.5f }, { "获得", 2.0f }, { "发现", 2.0f },
                { "学会", 1.5f }, { "理解", 1.5f }, { "领悟", 2.0f }
            };
            
            foreach (var kvp in consequenceKeywords)
            {
                if (memory.description.Contains(kvp.Key))
                {
                    score += kvp.Value;
                }
            }
            
            return Mathf.Min(score, 4f);
        }
        
        /// <summary>
        /// 计算主题分数
        /// </summary>
        private float CalculateTopicScore(MemoryEntry memory)
        {
            float maxScore = 0f;
            
            foreach (var tag in memory.tags)
            {
                if (topicImportance.ContainsKey(tag))
                {
                    maxScore = Mathf.Max(maxScore, topicImportance[tag] - 5f); // 转换为-5到5的范围
                }
            }
            
            return maxScore;
        }
        
        /// <summary>
        /// 更新记忆聚类
        /// </summary>
        private void UpdateMemoryClusters(MemoryEntry memory)
        {
            // 寻找相似的记忆聚类
            MemoryCluster targetCluster = null;
            float maxSimilarity = 0f;
            
            foreach (var cluster in memoryClusters)
            {
                float similarity = CalculateMemorySimilarity(memory, cluster);
                if (similarity > maxSimilarity && similarity > 0.6f)
                {
                    maxSimilarity = similarity;
                    targetCluster = cluster;
                }
            }
            
            if (targetCluster != null)
            {
                // 添加到现有聚类
                targetCluster.memories.Add(memory);
                targetCluster.UpdateCluster();
            }
            else
            {
                // 创建新聚类
                var newCluster = new MemoryCluster(memory);
                memoryClusters.Add(newCluster);
            }
        }
        
        /// <summary>
        /// 计算记忆相似度
        /// </summary>
        private float CalculateMemorySimilarity(MemoryEntry memory, MemoryCluster cluster)
        {
            float similarity = 0f;
            int commonTags = 0;
            
            // 标签相似度
            foreach (var tag in memory.tags)
            {
                if (cluster.commonTags.Contains(tag))
                {
                    commonTags++;
                }
            }
            
            if (memory.tags.Count > 0)
            {
                similarity += (float)commonTags / memory.tags.Count * 0.5f;
            }
            
            // 时间相似度
            int timeDiff = Mathf.Abs(memory.weekNumber - cluster.averageWeek);
            float timeSimilarity = Mathf.Max(0f, 1f - timeDiff / 52f); // 一年内的相似度
            similarity += timeSimilarity * 0.3f;
            
            // 重要性相似度
            float importanceDiff = Mathf.Abs(memory.importance - cluster.averageImportance);
            float importanceSimilarity = Mathf.Max(0f, 1f - importanceDiff / 10f);
            similarity += importanceSimilarity * 0.2f;
            
            return similarity;
        }
        
        /// <summary>
        /// 检索相关记忆
        /// </summary>
        public List<MemoryEntry> RecallMemories(string query, int maxResults = 5)
        {
            if (gameManager?.character == null) return new List<MemoryEntry>();
            
            var relevantMemories = new List<(MemoryEntry memory, float relevance)>();
            
            foreach (var memory in gameManager.character.memories)
            {
                float relevance = CalculateMemoryRelevance(memory, query);
                if (relevance > 0.1f)
                {
                    relevantMemories.Add((memory, relevance));
                }
            }
            
            // 按相关性排序
            relevantMemories.Sort((a, b) => b.relevance.CompareTo(a.relevance));
            
            var result = relevantMemories
                .Take(maxResults)
                .Select(x => x.memory)
                .ToList();
            
            OnMemoryRecalled?.Invoke(result);
            
            return result;
        }
        
        /// <summary>
        /// 计算记忆相关性
        /// </summary>
        private float CalculateMemoryRelevance(MemoryEntry memory, string query)
        {
            float relevance = 0f;
            
            // 标题匹配
            if (memory.eventTitle.Contains(query))
                relevance += 0.4f;
            
            // 描述匹配
            if (memory.description.Contains(query))
                relevance += 0.3f;
            
            // 标签匹配
            foreach (var tag in memory.tags)
            {
                if (tag.Contains(query))
                    relevance += 0.2f;
            }
            
            // 重要性加权
            relevance *= (memory.importance / 10f);
            
            return relevance;
        }
        
        /// <summary>
        /// 获取记忆摘要
        /// </summary>
        public MemorySummary GetMemorySummary()
        {
            if (gameManager?.character == null) return new MemorySummary();
            
            var memories = gameManager.character.memories;
            var summary = new MemorySummary();
            
            summary.totalMemories = memories.Count;
            summary.averageImportance = memories.Count > 0 ? 
                memories.Average(m => m.importance) : 0f;
            
            // 最重要的记忆
            summary.mostImportantMemories = memories
                .OrderByDescending(m => m.importance)
                .Take(5)
                .ToList();
            
            // 最近的记忆
            summary.recentMemories = memories
                .OrderByDescending(m => m.weekNumber)
                .Take(10)
                .ToList();
            
            // 主题分布
            var topicCounts = new Dictionary<string, int>();
            foreach (var memory in memories)
            {
                foreach (var tag in memory.tags)
                {
                    if (topicCounts.ContainsKey(tag))
                        topicCounts[tag]++;
                    else
                        topicCounts[tag] = 1;
                }
            }
            
            summary.topicDistribution = topicCounts
                .OrderByDescending(kvp => kvp.Value)
                .Take(10)
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
            
            return summary;
        }
        
        /// <summary>
        /// 记忆整理协程
        /// </summary>
        private System.Collections.IEnumerator MemoryConsolidationCoroutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(memoryConsolidationInterval);
                ConsolidateMemories();
            }
        }
        
        /// <summary>
        /// 整理记忆
        /// </summary>
        private void ConsolidateMemories()
        {
            if (gameManager?.character == null) return;
            
            var memories = gameManager.character.memories;
            
            // 应用时间衰减
            ApplyMemoryDecay(memories);
            
            // 移除重要性过低的记忆
            RemoveLowImportanceMemories(memories);
            
            // 合并相似记忆
            MergeSimilarMemories(memories);
            
            Debug.Log($"记忆整理完成，当前记忆数量：{memories.Count}");
        }
        
        /// <summary>
        /// 应用记忆衰减
        /// </summary>
        private void ApplyMemoryDecay(List<MemoryEntry> memories)
        {
            int currentWeek = gameManager.currentWeek;
            
            foreach (var memory in memories)
            {
                int weeksSince = currentWeek - memory.weekNumber;
                if (weeksSince > 0)
                {
                    float decayFactor = Mathf.Pow(1f - shortTermDecayRate, weeksSince);
                    memory.importance *= decayFactor;
                }
            }
        }
        
        /// <summary>
        /// 移除低重要性记忆
        /// </summary>
        private void RemoveLowImportanceMemories(List<MemoryEntry> memories)
        {
            memories.RemoveAll(m => m.importance < 1.0f);
        }
        
        /// <summary>
        /// 合并相似记忆
        /// </summary>
        private void MergeSimilarMemories(List<MemoryEntry> memories)
        {
            // 简化实现：这里可以添加更复杂的记忆合并逻辑
            var groupedMemories = memories
                .GroupBy(m => m.eventTitle)
                .Where(g => g.Count() > 1)
                .ToList();
            
            foreach (var group in groupedMemories)
            {
                var mergedMemory = MergeMemoryGroup(group.ToList());
                if (mergedMemory != null)
                {
                    // 移除原记忆，添加合并后的记忆
                    foreach (var memory in group)
                    {
                        memories.Remove(memory);
                    }
                    memories.Add(mergedMemory);
                }
            }
        }
        
        /// <summary>
        /// 合并记忆组
        /// </summary>
        private MemoryEntry MergeMemoryGroup(List<MemoryEntry> memoryGroup)
        {
            if (memoryGroup.Count <= 1) return null;
            
            var mergedMemory = new MemoryEntry(
                memoryGroup.Max(m => m.weekNumber), // 最新的周数
                memoryGroup.First().eventTitle + $" (共{memoryGroup.Count}次)",
                $"多次经历：{string.Join("; ", memoryGroup.Select(m => m.description))}",
                memoryGroup.Average(m => m.importance) + 1f // 重复经历增加重要性
            );
            
            // 合并标签
            var allTags = new HashSet<string>();
            foreach (var memory in memoryGroup)
            {
                foreach (var tag in memory.tags)
                {
                    allTags.Add(tag);
                }
            }
            mergedMemory.tags.AddRange(allTags);
            mergedMemory.tags.Add("合并记忆");
            
            return mergedMemory;
        }
        
        /// <summary>
        /// 周数变化时的处理
        /// </summary>
        private void OnWeekChanged(int week)
        {
            // 每月进行一次记忆整理
            if (week % 4 == 0)
            {
                ConsolidateMemories();
            }
        }
        
        private void OnDestroy()
        {
            if (gameManager != null)
            {
                gameManager.OnWeekChanged.RemoveListener(OnWeekChanged);
            }
        }
    }
    
    // 数据结构
    [Serializable]
    public class MemoryCluster
    {
        public List<MemoryEntry> memories = new List<MemoryEntry>();
        public List<string> commonTags = new List<string>();
        public float averageImportance;
        public int averageWeek;
        public string clusterTheme;
        
        public MemoryCluster(MemoryEntry initialMemory)
        {
            memories.Add(initialMemory);
            UpdateCluster();
        }
        
        public void UpdateCluster()
        {
            if (memories.Count == 0) return;
            
            averageImportance = memories.Average(m => m.importance);
            averageWeek = (int)memories.Average(m => m.weekNumber);
            
            // 更新通用标签
            var tagCounts = new Dictionary<string, int>();
            foreach (var memory in memories)
            {
                foreach (var tag in memory.tags)
                {
                    if (tagCounts.ContainsKey(tag))
                        tagCounts[tag]++;
                    else
                        tagCounts[tag] = 1;
                }
            }
            
            commonTags = tagCounts
                .Where(kvp => kvp.Value >= memories.Count / 2) // 至少一半的记忆包含该标签
                .Select(kvp => kvp.Key)
                .ToList();
            
            // 生成聚类主题
            clusterTheme = commonTags.Count > 0 ? 
                string.Join(", ", commonTags.Take(3)) : 
                "杂项记忆";
        }
    }
    
    [Serializable]
    public class MemorySummary
    {
        public int totalMemories;
        public float averageImportance;
        public List<MemoryEntry> mostImportantMemories = new List<MemoryEntry>();
        public List<MemoryEntry> recentMemories = new List<MemoryEntry>();
        public Dictionary<string, int> topicDistribution = new Dictionary<string, int>();
    }
}