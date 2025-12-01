using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DivineHeir.Core;

namespace DivineHeir.UI
{
    /// <summary>
    /// 日程规划面板 - 处理周计划的制定和管理
    /// </summary>
    public class SchedulePanel : MonoBehaviour
    {
        [Header("活动列表")]
        public Transform availableActivitiesParent;
        public GameObject activityButtonPrefab;
        public ScrollRect activitiesScrollRect;
        
        [Header("计划列表")]
        public Transform plannedActivitiesParent;
        public GameObject plannedActivityPrefab;
        public ScrollRect planScrollRect;
        
        [Header("资源显示")]
        public TextMeshProUGUI actionPointsText;
        public TextMeshProUGUI goldText;
        public Slider apUsageSlider;
        
        [Header("建议系统")]
        public Transform suggestionsParent;
        public GameObject suggestionPrefab;
        public Button autoplanButton;
        public Toggle showSuggestionsToggle;
        
        [Header("控制按钮")]
        public Button executeButton;
        public Button clearButton;
        public Button saveTemplateButton;
        public Button loadTemplateButton;
        
        [Header("过滤器")]
        public TMP_Dropdown activityTypeFilter;
        public TMP_Dropdown difficultyFilter;
        public Toggle showUnavailableToggle;
        
        [Header("信息显示")]
        public TextMeshProUGUI weekInfoText;
        public TextMeshProUGUI planValidationText;
        
        private GameManager gameManager;
        private ScheduleManager scheduleManager;
        private ActivityDatabase activityDatabase;
        
        private List<GameObject> activityButtons = new List<GameObject>();
        private List<GameObject> plannedActivityItems = new List<GameObject>();
        private List<GameObject> suggestionItems = new List<GameObject>();
        
        private ActivityType currentFilter = ActivityType.Study;
        private bool showUnavailable = false;
        
        private void Start()
        {
            gameManager = GameManager.Instance;
            scheduleManager = FindObjectOfType<ScheduleManager>();
            activityDatabase = Resources.Load<ActivityDatabase>("ActivityDatabase");
            
            SetupEventListeners();
            InitializeFilters();
            RefreshAll();
        }
        
        /// <summary>
        /// 设置事件监听器
        /// </summary>
        private void SetupEventListeners()
        {
            // 游戏管理器事件
            if (gameManager != null)
            {
                gameManager.OnCharacterChanged.AddListener(OnCharacterChanged);
                gameManager.OnWeekChanged.AddListener(OnWeekChanged);
            }
            
            // 日程管理器事件
            if (scheduleManager != null)
            {
                scheduleManager.OnSuggestionsUpdated.AddListener(OnSuggestionsUpdated);
            }
            
            // 按钮事件
            if (executeButton != null)
                executeButton.onClick.AddListener(ExecutePlan);
            if (clearButton != null)
                clearButton.onClick.AddListener(ClearPlan);
            if (autoplanButton != null)
                autoplanButton.onClick.AddListener(AutoPlan);
            if (saveTemplateButton != null)
                saveTemplateButton.onClick.AddListener(SaveTemplate);
            if (loadTemplateButton != null)
                loadTemplateButton.onClick.AddListener(LoadTemplate);
            
            // 过滤器事件
            if (activityTypeFilter != null)
                activityTypeFilter.onValueChanged.AddListener(OnFilterChanged);
            if (showUnavailableToggle != null)
                showUnavailableToggle.onValueChanged.AddListener(OnShowUnavailableChanged);
            if (showSuggestionsToggle != null)
                showSuggestionsToggle.onValueChanged.AddListener(OnShowSuggestionsChanged);
        }
        
        /// <summary>
        /// 初始化过滤器
        /// </summary>
        private void InitializeFilters()
        {
            if (activityTypeFilter != null)
            {
                activityTypeFilter.ClearOptions();
                var options = new List<string> { "全部" };
                
                foreach (ActivityType type in System.Enum.GetValues(typeof(ActivityType)))
                {
                    options.Add(GetActivityTypeDisplayName(type));
                }
                
                activityTypeFilter.AddOptions(options);
            }
        }
        
        /// <summary>
        /// 刷新所有显示
        /// </summary>
        private void RefreshAll()
        {
            RefreshWeekInfo();
            RefreshResources();
            RefreshActivityList();
            RefreshPlannedActivities();
            RefreshSuggestions();
            ValidatePlan();
        }
        
        /// <summary>
        /// 刷新周信息
        /// </summary>
        private void RefreshWeekInfo()
        {
            if (weekInfoText != null && gameManager != null)
            {
                var timeManager = FindObjectOfType<TimeManager>();
                string dateInfo = timeManager != null ? timeManager.GetCurrentDateString() : "";
                weekInfoText.text = $"第 {gameManager.currentWeek} 周\n{dateInfo}";
            }
        }
        
        /// <summary>
        /// 刷新资源显示
        /// </summary>
        private void RefreshResources()
        {
            if (gameManager?.character == null) return;
            
            var character = gameManager.character;
            
            if (actionPointsText != null)
            {
                int usedAP = gameManager.GetTotalAPCost();
                actionPointsText.text = $"行动力: {usedAP}/{character.actionPoints}";
            }
            
            if (goldText != null)
                goldText.text = $"金币: {character.gold}";
            
            if (apUsageSlider != null)
            {
                apUsageSlider.maxValue = character.actionPoints;
                apUsageSlider.value = gameManager.GetTotalAPCost();
            }
        }
        
        /// <summary>
        /// 刷新活动列表
        /// </summary>
        private void RefreshActivityList()
        {
            if (activityDatabase == null || availableActivitiesParent == null) return;
            
            // 清除现有按钮
            ClearActivityButtons();
            
            // 获取活动列表
            var allActivities = activityDatabase.GetAvailableActivities(gameManager.character);
            var filteredActivities = FilterActivities(allActivities);
            
            // 创建活动按钮
            foreach (var activity in filteredActivities)
            {
                CreateActivityButton(activity);
            }
        }
        
        /// <summary>
        /// 过滤活动
        /// </summary>
        private List<ActivityData> FilterActivities(List<ActivityData> activities)
        {
            var filtered = new List<ActivityData>();
            
            foreach (var activity in activities)
            {
                // 类型过滤
                if (currentFilter != ActivityType.Study && activity.type != currentFilter)
                    continue;
                
                // 可用性过滤
                if (!showUnavailable)
                {
                    // 这里可以添加更复杂的可用性检查
                }
                
                filtered.Add(activity);
            }
            
            return filtered;
        }
        
        /// <summary>
        /// 创建活动按钮
        /// </summary>
        private void CreateActivityButton(ActivityData activity)
        {
            if (activityButtonPrefab == null) return;
            
            GameObject buttonObj = Instantiate(activityButtonPrefab, availableActivitiesParent);
            activityButtons.Add(buttonObj);
            
            // 设置按钮组件
            var activityButton = buttonObj.GetComponent<ActivityButton>();
            if (activityButton != null)
            {
                activityButton.SetActivity(activity);
                activityButton.OnActivitySelected.AddListener(AddActivityToPlan);
            }
            else
            {
                // 备用设置方式
                var button = buttonObj.GetComponent<Button>();
                var text = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
                
                if (text != null)
                {
                    text.text = $"{activity.name}\nAP: {activity.apCost}";
                    if (activity.goldCost > 0)
                        text.text += $"\n费用: {activity.goldCost}";
                }
                
                if (button != null)
                {
                    button.onClick.AddListener(() => AddActivityToPlan(activity));
                }
            }
        }
        
        /// <summary>
        /// 清除活动按钮
        /// </summary>
        private void ClearActivityButtons()
        {
            foreach (var button in activityButtons)
            {
                if (button != null) Destroy(button);
            }
            activityButtons.Clear();
        }
        
        /// <summary>
        /// 添加活动到计划
        /// </summary>
        private void AddActivityToPlan(ActivityData activity)
        {
            var weeklyActivity = activity.CreateWeeklyActivity();
            if (gameManager.AddActivityToPlan(weeklyActivity))
            {
                RefreshPlannedActivities();
                RefreshResources();
                ValidatePlan();
                
                // 播放音效或动画
                PlayAddActivityFeedback();
            }
            else
            {
                ShowErrorMessage("无法添加活动：行动力不足或其他限制");
            }
        }
        
        /// <summary>
        /// 刷新已计划活动
        /// </summary>
        private void RefreshPlannedActivities()
        {
            if (plannedActivitiesParent == null) return;
            
            // 清除现有项目
            ClearPlannedActivityItems();
            
            // 创建计划项目
            for (int i = 0; i < gameManager.currentWeekPlan.Count; i++)
            {
                CreatePlannedActivityItem(gameManager.currentWeekPlan[i], i);
            }
        }
        
        /// <summary>
        /// 创建已计划活动项目
        /// </summary>
        private void CreatePlannedActivityItem(WeeklyActivity activity, int index)
        {
            GameObject itemObj;
            
            if (plannedActivityPrefab != null)
            {
                itemObj = Instantiate(plannedActivityPrefab, plannedActivitiesParent);
            }
            else
            {
                // 创建简单的文本项目
                itemObj = new GameObject($"PlannedActivity_{index}");
                itemObj.transform.SetParent(plannedActivitiesParent);
                
                var text = itemObj.AddComponent<TextMeshProUGUI>();
                text.text = $"{index + 1}. {activity.name} (AP: {activity.apCost})";
                text.fontSize = 14;
            }
            
            plannedActivityItems.Add(itemObj);
            
            // 添加移除按钮
            var removeButton = itemObj.GetComponentInChildren<Button>();
            if (removeButton != null)
            {
                int capturedIndex = index;
                removeButton.onClick.AddListener(() => RemoveActivityFromPlan(capturedIndex));
            }
        }
        
        /// <summary>
        /// 从计划中移除活动
        /// </summary>
        private void RemoveActivityFromPlan(int index)
        {
            if (index >= 0 && index < gameManager.currentWeekPlan.Count)
            {
                gameManager.currentWeekPlan.RemoveAt(index);
                RefreshPlannedActivities();
                RefreshResources();
                ValidatePlan();
            }
        }
        
        /// <summary>
        /// 清除已计划活动项目
        /// </summary>
        private void ClearPlannedActivityItems()
        {
            foreach (var item in plannedActivityItems)
            {
                if (item != null) Destroy(item);
            }
            plannedActivityItems.Clear();
        }
        
        /// <summary>
        /// 刷新建议
        /// </summary>
        private void RefreshSuggestions()
        {
            if (scheduleManager == null || suggestionsParent == null) return;
            
            // 清除现有建议
            ClearSuggestionItems();
            
            if (showSuggestionsToggle != null && !showSuggestionsToggle.isOn)
                return;
            
            var suggestions = scheduleManager.GetCurrentSuggestions();
            
            foreach (var suggestion in suggestions)
            {
                CreateSuggestionItem(suggestion);
            }
        }
        
        /// <summary>
        /// 创建建议项目
        /// </summary>
        private void CreateSuggestionItem(ScheduleSuggestion suggestion)
        {
            GameObject itemObj;
            
            if (suggestionPrefab != null)
            {
                itemObj = Instantiate(suggestionPrefab, suggestionsParent);
                
                // 设置建议组件
                var suggestionComponent = itemObj.GetComponent<SuggestionItem>();
                if (suggestionComponent != null)
                {
                    suggestionComponent.SetSuggestion(suggestion);
                    suggestionComponent.OnSuggestionApplied.AddListener(OnSuggestionApplied);
                }
            }
            else
            {
                // 创建简单的建议项目
                itemObj = new GameObject($"Suggestion_{suggestion.title}");
                itemObj.transform.SetParent(suggestionsParent);
                
                var text = itemObj.AddComponent<TextMeshProUGUI>();
                text.text = $"[{GetSuggestionTypeIcon(suggestion.type)}] {suggestion.title}\n{suggestion.reason}";
                text.fontSize = 12;
                
                var button = itemObj.AddComponent<Button>();
                button.onClick.AddListener(() => ApplySuggestion(suggestion));
            }
            
            suggestionItems.Add(itemObj);
        }
        
        /// <summary>
        /// 清除建议项目
        /// </summary>
        private void ClearSuggestionItems()
        {
            foreach (var item in suggestionItems)
            {
                if (item != null) Destroy(item);
            }
            suggestionItems.Clear();
        }
        
        /// <summary>
        /// 应用建议
        /// </summary>
        private void ApplySuggestion(ScheduleSuggestion suggestion)
        {
            if (scheduleManager.ApplySuggestion(suggestion))
            {
                RefreshPlannedActivities();
                RefreshResources();
                ValidatePlan();
            }
        }
        
        /// <summary>
        /// 验证计划
        /// </summary>
        private void ValidatePlan()
        {
            if (scheduleManager == null || planValidationText == null) return;
            
            var validation = scheduleManager.ValidatePlan(gameManager.currentWeekPlan);
            
            if (validation.isValid)
            {
                planValidationText.text = "计划有效";
                planValidationText.color = Color.green;
            }
            else
            {
                planValidationText.text = "计划问题：\n" + string.Join("\n", validation.issues);
                planValidationText.color = Color.red;
            }
            
            // 更新执行按钮状态
            if (executeButton != null)
                executeButton.interactable = validation.isValid;
        }
        
        /// <summary>
        /// 执行计划
        /// </summary>
        private void ExecutePlan()
        {
            gameManager.ExecuteWeekPlan();
        }
        
        /// <summary>
        /// 清空计划
        /// </summary>
        private void ClearPlan()
        {
            gameManager.ClearWeekPlan();
            RefreshPlannedActivities();
            RefreshResources();
            ValidatePlan();
        }
        
        /// <summary>
        /// 自动规划
        /// </summary>
        private void AutoPlan()
        {
            scheduleManager?.AutoPlanWeek();
            RefreshPlannedActivities();
            RefreshResources();
            ValidatePlan();
        }
        
        /// <summary>
        /// 保存模板
        /// </summary>
        private void SaveTemplate()
        {
            // 实现计划模板保存
            Debug.Log("保存计划模板");
        }
        
        /// <summary>
        /// 加载模板
        /// </summary>
        private void LoadTemplate()
        {
            // 实现计划模板加载
            Debug.Log("加载计划模板");
        }
        
        // 事件处理器
        private void OnCharacterChanged(CharacterData character)
        {
            RefreshAll();
        }
        
        private void OnWeekChanged(int week)
        {
            RefreshAll();
        }
        
        private void OnSuggestionsUpdated(List<ScheduleSuggestion> suggestions)
        {
            RefreshSuggestions();
        }
        
        private void OnFilterChanged(int filterIndex)
        {
            if (filterIndex == 0)
            {
                currentFilter = ActivityType.Study; // 全部
            }
            else
            {
                var types = System.Enum.GetValues(typeof(ActivityType));
                if (filterIndex - 1 < types.Length)
                {
                    currentFilter = (ActivityType)types.GetValue(filterIndex - 1);
                }
            }
            
            RefreshActivityList();
        }
        
        private void OnShowUnavailableChanged(bool show)
        {
            showUnavailable = show;
            RefreshActivityList();
        }
        
        private void OnShowSuggestionsChanged(bool show)
        {
            RefreshSuggestions();
        }
        
        private void OnSuggestionApplied(ScheduleSuggestion suggestion)
        {
            ApplySuggestion(suggestion);
        }
        
        // 辅助方法
        private string GetActivityTypeDisplayName(ActivityType type)
        {
            return type switch
            {
                ActivityType.Study => "学习",
                ActivityType.Work => "工作",
                ActivityType.Rest => "休息",
                ActivityType.Socialize => "社交",
                ActivityType.Explore => "探索",
                ActivityType.Ritual => "仪式",
                _ => type.ToString()
            };
        }
        
        private string GetSuggestionTypeIcon(SuggestionType type)
        {
            return type switch
            {
                SuggestionType.Emergency => "⚠",
                SuggestionType.Health => "❤",
                SuggestionType.Growth => "📈",
                SuggestionType.Resource => "💰",
                SuggestionType.Advancement => "⭐",
                SuggestionType.Preparation => "🔧",
                SuggestionType.LongTerm => "🎯",
                SuggestionType.Pathway => "🛤",
                _ => "💡"
            };
        }
        
        private void PlayAddActivityFeedback()
        {
            // 播放音效或显示动画
        }
        
        private void ShowErrorMessage(string message)
        {
            Debug.LogWarning(message);
            // 这里可以显示UI错误提示
        }
        
        private void OnDestroy()
        {
            // 清理事件监听器
            if (gameManager != null)
            {
                gameManager.OnCharacterChanged.RemoveListener(OnCharacterChanged);
                gameManager.OnWeekChanged.RemoveListener(OnWeekChanged);
            }
            
            if (scheduleManager != null)
            {
                scheduleManager.OnSuggestionsUpdated.RemoveListener(OnSuggestionsUpdated);
            }
        }
    }
}