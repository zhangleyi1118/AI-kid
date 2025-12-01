using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DivineHeir.Core;
using System.Collections.Generic;

namespace DivineHeir.UI
{
    /// <summary>
    /// 主界面UI控制器
    /// </summary>
    public class MainUI : MonoBehaviour
    {
        [Header("角色信息面板")]
        public TextMeshProUGUI characterNameText;
        public TextMeshProUGUI ageText;
        public TextMeshProUGUI stageText;
        
        [Header("属性显示")]
        public Slider intelligenceSlider;
        public Slider magicSlider;
        public Slider physiqueSlider;
        public Slider charmSlider;
        public Slider sanitySlider;
        public TextMeshProUGUI intelligenceText;
        public TextMeshProUGUI magicText;
        public TextMeshProUGUI physiqueText;
        public TextMeshProUGUI charmText;
        public TextMeshProUGUI sanityText;
        
        [Header("资源显示")]
        public TextMeshProUGUI actionPointsText;
        public TextMeshProUGUI goldText;
        
        [Header("序列信息")]
        public TextMeshProUGUI pathwayText;
        public TextMeshProUGUI sequenceText;
        
        [Header("时间信息")]
        public TextMeshProUGUI weekText;
        public TextMeshProUGUI gameStateText;
        
        [Header("活动规划")]
        public Transform activityListParent;
        public GameObject activityButtonPrefab;
        public Transform plannedActivitiesParent;
        public Button executeWeekButton;
        public Button nextWeekButton;
        
        [Header("控制按钮")]
        public Button saveButton;
        public Button loadButton;
        
        private GameManager gameManager;
        private ActivityDatabase activityDatabase;
        private List<GameObject> activityButtons = new List<GameObject>();
        private List<GameObject> plannedActivityItems = new List<GameObject>();
        
        private void Start()
        {
            gameManager = GameManager.Instance;
            
            // 加载活动数据库
            activityDatabase = Resources.Load<ActivityDatabase>("ActivityDatabase");
            if (activityDatabase == null)
            {
                Debug.LogError("未找到ActivityDatabase资源文件！");
            }
            
            // 注册事件
            if (gameManager != null)
            {
                gameManager.OnCharacterChanged.AddListener(UpdateCharacterDisplay);
                gameManager.OnWeekChanged.AddListener(UpdateWeekDisplay);
                gameManager.OnGameStateChanged.AddListener(UpdateGameStateDisplay);
                
                // 初始显示
                UpdateCharacterDisplay(gameManager.character);
                UpdateWeekDisplay(gameManager.currentWeek);
                UpdateGameStateDisplay(gameManager.currentState);
            }
            
            // 设置按钮事件
            if (executeWeekButton != null)
                executeWeekButton.onClick.AddListener(ExecuteWeek);
            if (nextWeekButton != null)
                nextWeekButton.onClick.AddListener(NextWeek);
            if (saveButton != null)
                saveButton.onClick.AddListener(SaveGame);
            if (loadButton != null)
                loadButton.onClick.AddListener(LoadGame);
            
            // 初始化活动列表
            RefreshActivityList();
        }
        
        /// <summary>
        /// 更新角色信息显示
        /// </summary>
        private void UpdateCharacterDisplay(CharacterData character)
        {
            if (character == null) return;
            
            // 基本信息
            if (characterNameText != null)
                characterNameText.text = character.characterName;
            if (ageText != null)
                ageText.text = gameManager.GetAgeString();
            if (stageText != null)
                stageText.text = gameManager.GetStageString();
            
            // 属性
            UpdateStatDisplay(intelligenceSlider, intelligenceText, character.intelligence, "智力");
            UpdateStatDisplay(magicSlider, magicText, character.magic, "魔力");
            UpdateStatDisplay(physiqueSlider, physiqueText, character.physique, "体质");
            UpdateStatDisplay(charmSlider, charmText, character.charm, "魅力");
            UpdateStatDisplay(sanitySlider, sanityText, character.sanity, "理智", 100);
            
            // 资源
            if (actionPointsText != null)
                actionPointsText.text = $"行动力: {character.actionPoints}";
            if (goldText != null)
                goldText.text = $"金币: {character.gold}";
            
            // 序列信息
            if (pathwayText != null)
                pathwayText.text = $"途径: {GetPathwayDisplayName(character.currentPathway)}";
            if (sequenceText != null)
                sequenceText.text = $"序列: {character.sequenceLevel}";
        }
        
        /// <summary>
        /// 更新单个属性显示
        /// </summary>
        private void UpdateStatDisplay(Slider slider, TextMeshProUGUI text, int value, string statName, int maxValue = 200)
        {
            if (slider != null)
            {
                slider.maxValue = maxValue;
                slider.value = value;
            }
            if (text != null)
                text.text = $"{statName}: {value}";
        }
        
        /// <summary>
        /// 更新周数显示
        /// </summary>
        private void UpdateWeekDisplay(int week)
        {
            if (weekText != null)
                weekText.text = $"第 {week} 周";
        }
        
        /// <summary>
        /// 更新游戏状态显示
        /// </summary>
        private void UpdateGameStateDisplay(GameState state)
        {
            if (gameStateText != null)
            {
                string stateText = state switch
                {
                    GameState.Planning => "计划阶段",
                    GameState.Executing => "执行阶段",
                    GameState.Review => "结算阶段",
                    GameState.Event => "事件阶段",
                    GameState.Dialogue => "对话阶段",
                    _ => "未知状态"
                };
                gameStateText.text = stateText;
            }
            
            // 根据状态控制按钮可用性
            if (executeWeekButton != null)
                executeWeekButton.interactable = (state == GameState.Planning);
            if (nextWeekButton != null)
                nextWeekButton.interactable = (state == GameState.Review);
        }
        
        /// <summary>
        /// 刷新活动列表
        /// </summary>
        private void RefreshActivityList()
        {
            if (activityDatabase == null || activityListParent == null) return;
            
            // 清除现有按钮
            foreach (var button in activityButtons)
            {
                if (button != null) Destroy(button);
            }
            activityButtons.Clear();
            
            // 获取可用活动
            var availableActivities = activityDatabase.GetAvailableActivities(gameManager.character);
            
            // 创建活动按钮
            foreach (var activity in availableActivities)
            {
                CreateActivityButton(activity);
            }
        }
        
        /// <summary>
        /// 创建活动按钮
        /// </summary>
        private void CreateActivityButton(ActivityData activity)
        {
            if (activityButtonPrefab == null) return;
            
            GameObject buttonObj = Instantiate(activityButtonPrefab, activityListParent);
            activityButtons.Add(buttonObj);
            
            // 设置按钮文本
            var buttonText = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                buttonText.text = $"{activity.name}\nAP: {activity.apCost}";
                if (activity.goldCost > 0)
                    buttonText.text += $"\n费用: {activity.goldCost}";
            }
            
            // 设置按钮事件
            var button = buttonObj.GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(() => AddActivityToPlan(activity));
            }
            
            // 设置工具提示
            var tooltip = buttonObj.GetComponent<ActivityTooltip>();
            if (tooltip != null)
            {
                tooltip.SetActivity(activity);
            }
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
                Debug.Log($"已添加活动：{activity.name}");
            }
            else
            {
                Debug.Log("行动力不足，无法添加此活动！");
            }
        }
        
        /// <summary>
        /// 刷新已计划活动显示
        /// </summary>
        private void RefreshPlannedActivities()
        {
            if (plannedActivitiesParent == null) return;
            
            // 清除现有项目
            foreach (var item in plannedActivityItems)
            {
                if (item != null) Destroy(item);
            }
            plannedActivityItems.Clear();
            
            // 显示已计划的活动
            foreach (var activity in gameManager.currentWeekPlan)
            {
                GameObject item = new GameObject("PlannedActivity");
                item.transform.SetParent(plannedActivitiesParent);
                
                var text = item.AddComponent<TextMeshProUGUI>();
                text.text = $"{activity.name} (AP: {activity.apCost})";
                text.fontSize = 14;
                
                plannedActivityItems.Add(item);
            }
        }
        
        /// <summary>
        /// 执行本周计划
        /// </summary>
        private void ExecuteWeek()
        {
            gameManager.ExecuteWeekPlan();
            RefreshActivityList();
        }
        
        /// <summary>
        /// 进入下一周
        /// </summary>
        private void NextWeek()
        {
            gameManager.ClearWeekPlan();
            gameManager.StartNewWeek();
            RefreshActivityList();
            RefreshPlannedActivities();
        }
        
        /// <summary>
        /// 保存游戏
        /// </summary>
        private void SaveGame()
        {
            gameManager.SaveGame();
        }
        
        /// <summary>
        /// 加载游戏
        /// </summary>
        private void LoadGame()
        {
            gameManager.LoadGame();
            RefreshActivityList();
        }
        
        /// <summary>
        /// 获取途径显示名称
        /// </summary>
        private string GetPathwayDisplayName(PathwayType pathway)
        {
            return pathway switch
            {
                PathwayType.None => "无",
                PathwayType.Fool => "愚者",
                PathwayType.Apprentice => "学徒",
                PathwayType.Seer => "占卜家",
                PathwayType.Sleepless => "不眠者",
                PathwayType.Warrior => "战士",
                PathwayType.Reader => "读者",
                PathwayType.Mystery => "神秘学家",
                PathwayType.Sailor => "水手",
                PathwayType.Hunter => "猎人",
                PathwayType.Monster => "怪物",
                _ => pathway.ToString()
            };
        }
        
        private void OnDestroy()
        {
            // 取消事件注册
            if (gameManager != null)
            {
                gameManager.OnCharacterChanged.RemoveListener(UpdateCharacterDisplay);
                gameManager.OnWeekChanged.RemoveListener(UpdateWeekDisplay);
                gameManager.OnGameStateChanged.RemoveListener(UpdateGameStateDisplay);
            }
        }
    }
    
    /// <summary>
    /// 活动工具提示组件
    /// </summary>
    public class ActivityTooltip : MonoBehaviour
    {
        private ActivityData activity;
        
        public void SetActivity(ActivityData activityData)
        {
            activity = activityData;
        }
        
        // 这里可以添加鼠标悬停显示详细信息的逻辑
    }
}