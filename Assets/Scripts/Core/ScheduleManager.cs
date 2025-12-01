using System;
using System.Collections.Generic;
using UnityEngine;

namespace DivineHeir.Core
{
    /// <summary>
    /// 日程规划管理器 - 处理周计划的制定和优化
    /// </summary>
    public class ScheduleManager : MonoBehaviour
    {
        [Header("规划设置")]
        public int maxActivitiesPerWeek = 5;
        public bool allowOverbook = false; // 是否允许超额预定
        
        [Header("AI建议")]
        public bool enableAISuggestions = true;
        public float suggestionThreshold = 0.7f; // AI建议的置信度阈值
        
        private GameManager gameManager;
        private ActivityDatabase activityDatabase;
        private List<ScheduleSuggestion> currentSuggestions = new List<ScheduleSuggestion>();
        
        // 事件
        public UnityEngine.Events.UnityEvent<List<ScheduleSuggestion>> OnSuggestionsUpdated;
        public UnityEngine.Events.UnityEvent<WeeklyActivity> OnActivityAdded;
        public UnityEngine.Events.UnityEvent<WeeklyActivity> OnActivityRemoved;
        
        private void Start()
        {
            gameManager = GameManager.Instance;
            activityDatabase = Resources.Load<ActivityDatabase>("ActivityDatabase");
            
            if (gameManager != null)
            {
                gameManager.OnWeekChanged.AddListener(OnNewWeekStarted);
                gameManager.OnCharacterChanged.AddListener(OnCharacterChanged);
            }
        }
        
        /// <summary>
        /// 新的一周开始时调用
        /// </summary>
        private void OnNewWeekStarted(int week)
        {
            if (enableAISuggestions)
            {
                GenerateWeeklySuggestions();
            }
        }
        
        /// <summary>
        /// 角色状态改变时调用
        /// </summary>
        private void OnCharacterChanged(CharacterData character)
        {
            if (enableAISuggestions)
            {
                UpdateSuggestions();
            }
        }
        
        /// <summary>
        /// 生成本周建议
        /// </summary>
        public void GenerateWeeklySuggestions()
        {
            if (gameManager?.character == null || activityDatabase == null)
                return;
            
            currentSuggestions.Clear();
            var character = gameManager.character;
            
            // 分析角色当前状态
            var analysis = AnalyzeCharacterNeeds(character);
            
            // 根据分析结果生成建议
            GenerateSuggestionsBasedOnNeeds(analysis);
            
            // 考虑长期目标
            GenerateLongTermSuggestions(character);
            
            // 按优先级排序
            currentSuggestions.Sort((a, b) => b.priority.CompareTo(a.priority));
            
            OnSuggestionsUpdated?.Invoke(currentSuggestions);
            
            Debug.Log($"为第{gameManager.currentWeek}周生成了{currentSuggestions.Count}个建议");
        }
        
        /// <summary>
        /// 分析角色需求
        /// </summary>
        private CharacterNeeds AnalyzeCharacterNeeds(CharacterData character)
        {
            var needs = new CharacterNeeds();
            
            // 分析属性需求
            needs.needsIntelligence = character.intelligence < 80;
            needs.needsMagic = character.magic < 80;
            needs.needsPhysique = character.physique < 80;
            needs.needsCharm = character.charm < 80;
            
            // 分析理智状态
            needs.needsSanityRecovery = character.sanity < 50;
            needs.criticalSanity = character.sanity < 20;
            
            // 分析资源状态
            needs.needsGold = character.gold < 500;
            
            // 分析序列进度
            needs.canPromoteSequence = character.CanPromoteSequence();
            needs.needsPotions = character.ownedPotions.Count < 3;
            
            // 分析成长阶段
            needs.currentStage = character.currentStage;
            needs.ageInWeeks = character.age;
            
            return needs;
        }
        
        /// <summary>
        /// 根据需求生成建议
        /// </summary>
        private void GenerateSuggestionsBasedOnNeeds(CharacterNeeds needs)
        {
            // 紧急需求：理智恢复
            if (needs.criticalSanity)
            {
                AddSuggestion("rest_simple", "紧急休息", 
                    "理智值过低，必须立即休息恢复！", 1.0f, SuggestionType.Emergency);
            }
            else if (needs.needsSanityRecovery)
            {
                AddSuggestion("rest_simple", "理智恢复", 
                    "理智值偏低，建议安排休息活动", 0.8f, SuggestionType.Health);
            }
            
            // 属性提升建议
            if (needs.needsIntelligence)
            {
                AddSuggestion("study_basic", "提升智力", 
                    "智力还有提升空间，建议学习", 0.7f, SuggestionType.Growth);
            }
            
            if (needs.needsMagic && needs.currentStage >= 2) // 少年期以上才建议神秘学
            {
                AddSuggestion("study_occult", "神秘学研究", 
                    "可以开始学习神秘学知识了", 0.8f, SuggestionType.Growth);
            }
            
            // 资源获取建议
            if (needs.needsGold)
            {
                AddSuggestion("work_simple", "赚取金币", 
                    "金币不足，建议打工赚钱", 0.6f, SuggestionType.Resource);
            }
            
            // 序列晋升建议
            if (needs.canPromoteSequence)
            {
                AddSuggestion("ritual_promotion", "序列晋升", 
                    "满足晋升条件，可以尝试序列晋升！", 0.9f, SuggestionType.Advancement);
            }
            else if (needs.needsPotions)
            {
                AddSuggestion("explore_library", "寻找魔药", 
                    "需要收集更多魔药为晋升做准备", 0.7f, SuggestionType.Preparation);
            }
        }
        
        /// <summary>
        /// 生成长期目标建议
        /// </summary>
        private void GenerateLongTermSuggestions(CharacterData character)
        {
            // 根据年龄阶段给出不同建议
            switch (character.currentStage)
            {
                case 0: // 容器期
                    AddSuggestion("rest_simple", "稳定成长", 
                        "容器期应该专注于稳定成长", 0.5f, SuggestionType.LongTerm);
                    break;
                    
                case 1: // 幼年期
                    AddSuggestion("study_basic", "基础教育", 
                        "幼年期是学习基础知识的最佳时期", 0.8f, SuggestionType.LongTerm);
                    break;
                    
                case 2: // 少年期
                    AddSuggestion("explore_library", "探索世界", 
                        "少年期应该开始探索更广阔的世界", 0.7f, SuggestionType.LongTerm);
                    break;
                    
                case 3: // 青年期
                    AddSuggestion("work_dangerous", "面对挑战", 
                        "青年期可以承担更大的挑战和责任", 0.6f, SuggestionType.LongTerm);
                    break;
            }
            
            // 根据当前途径给出专门建议
            if (character.currentPathway != PathwayType.None)
            {
                GeneratePathwaySpecificSuggestions(character);
            }
        }
        
        /// <summary>
        /// 生成途径专门建议
        /// </summary>
        private void GeneratePathwaySpecificSuggestions(CharacterData character)
        {
            switch (character.currentPathway)
            {
                case PathwayType.Apprentice:
                    AddSuggestion("study_occult", "学徒修行", 
                        "学徒途径需要大量的知识积累", 0.8f, SuggestionType.Pathway);
                    break;
                    
                case PathwayType.Warrior:
                    AddSuggestion("work_dangerous", "战士训练", 
                        "战士途径需要强健的体魄", 0.8f, SuggestionType.Pathway);
                    break;
                    
                case PathwayType.Seer:
                    AddSuggestion("explore_library", "占卜研究", 
                        "占卜家途径需要深入理解神秘", 0.8f, SuggestionType.Pathway);
                    break;
                    
                // 可以为其他途径添加更多专门建议
            }
        }
        
        /// <summary>
        /// 添加建议
        /// </summary>
        private void AddSuggestion(string activityId, string title, string reason, 
            float priority, SuggestionType type)
        {
            if (priority < suggestionThreshold) return;
            
            var suggestion = new ScheduleSuggestion
            {
                activityId = activityId,
                title = title,
                reason = reason,
                priority = priority,
                type = type
            };
            
            currentSuggestions.Add(suggestion);
        }
        
        /// <summary>
        /// 更新建议
        /// </summary>
        public void UpdateSuggestions()
        {
            GenerateWeeklySuggestions();
        }
        
        /// <summary>
        /// 获取当前建议
        /// </summary>
        public List<ScheduleSuggestion> GetCurrentSuggestions()
        {
            return new List<ScheduleSuggestion>(currentSuggestions);
        }
        
        /// <summary>
        /// 应用建议
        /// </summary>
        public bool ApplySuggestion(ScheduleSuggestion suggestion)
        {
            if (activityDatabase == null) return false;
            
            // 查找对应的活动
            var allActivities = activityDatabase.GetAvailableActivities(gameManager.character);
            var activity = allActivities.Find(a => a.id == suggestion.activityId);
            
            if (activity != null)
            {
                var weeklyActivity = activity.CreateWeeklyActivity();
                return gameManager.AddActivityToPlan(weeklyActivity);
            }
            
            return false;
        }
        
        /// <summary>
        /// 自动规划一周
        /// </summary>
        public void AutoPlanWeek()
        {
            if (gameManager == null) return;
            
            gameManager.ClearWeekPlan();
            GenerateWeeklySuggestions();
            
            // 按优先级应用建议，直到AP用完
            foreach (var suggestion in currentSuggestions)
            {
                if (gameManager.GetTotalAPCost() >= gameManager.character.actionPoints)
                    break;
                
                ApplySuggestion(suggestion);
            }
            
            Debug.Log($"自动规划完成，本周计划了{gameManager.currentWeekPlan.Count}个活动");
        }
        
        /// <summary>
        /// 验证计划可行性
        /// </summary>
        public PlanValidation ValidatePlan(List<WeeklyActivity> plan)
        {
            var validation = new PlanValidation { isValid = true };
            
            int totalAP = 0;
            int totalGoldCost = 0;
            
            foreach (var activity in plan)
            {
                totalAP += activity.apCost;
                // 这里需要从ActivityDatabase获取金币消耗
            }
            
            // 检查AP是否足够
            if (totalAP > gameManager.character.actionPoints)
            {
                validation.isValid = false;
                validation.issues.Add($"行动力不足：需要{totalAP}，只有{gameManager.character.actionPoints}");
            }
            
            // 检查金币是否足够
            if (totalGoldCost > gameManager.character.gold)
            {
                validation.isValid = false;
                validation.issues.Add($"金币不足：需要{totalGoldCost}，只有{gameManager.character.gold}");
            }
            
            // 检查活动冲突
            CheckActivityConflicts(plan, validation);
            
            return validation;
        }
        
        /// <summary>
        /// 检查活动冲突
        /// </summary>
        private void CheckActivityConflicts(List<WeeklyActivity> plan, PlanValidation validation)
        {
            // 检查是否有相互冲突的活动
            var activityTypes = new Dictionary<ActivityType, int>();
            
            foreach (var activity in plan)
            {
                if (activityTypes.ContainsKey(activity.type))
                    activityTypes[activity.type]++;
                else
                    activityTypes[activity.type] = 1;
            }
            
            // 某些活动类型不应该过多
            if (activityTypes.ContainsKey(ActivityType.Work) && activityTypes[ActivityType.Work] > 2)
            {
                validation.warnings.Add("工作活动过多，可能影响其他发展");
            }
            
            if (activityTypes.ContainsKey(ActivityType.Explore) && activityTypes[ActivityType.Explore] > 1)
            {
                validation.warnings.Add("探索活动风险较高，建议适量安排");
            }
        }
        
        private void OnDestroy()
        {
            if (gameManager != null)
            {
                gameManager.OnWeekChanged.RemoveListener(OnNewWeekStarted);
                gameManager.OnCharacterChanged.RemoveListener(OnCharacterChanged);
            }
        }
    }
    
    [Serializable]
    public class CharacterNeeds
    {
        public bool needsIntelligence;
        public bool needsMagic;
        public bool needsPhysique;
        public bool needsCharm;
        public bool needsSanityRecovery;
        public bool criticalSanity;
        public bool needsGold;
        public bool canPromoteSequence;
        public bool needsPotions;
        public int currentStage;
        public int ageInWeeks;
    }
    
    [Serializable]
    public class ScheduleSuggestion
    {
        public string activityId;
        public string title;
        public string reason;
        public float priority; // 0-1
        public SuggestionType type;
    }
    
    [Serializable]
    public enum SuggestionType
    {
        Emergency,    // 紧急
        Health,       // 健康
        Growth,       // 成长
        Resource,     // 资源
        Advancement,  // 进阶
        Preparation,  // 准备
        LongTerm,     // 长期
        Pathway       // 途径专门
    }
    
    [Serializable]
    public class PlanValidation
    {
        public bool isValid = true;
        public List<string> issues = new List<string>();
        public List<string> warnings = new List<string>();
    }
}