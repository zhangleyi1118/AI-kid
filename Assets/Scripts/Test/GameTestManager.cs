using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DivineHeir.Core;
using DivineHeir.UI;
using DivineHeir.Character;
using DivineHeir.AI;

namespace DivineHeir.Test
{
    /// <summary>
    /// 游戏测试管理器 - 用于测试各个系统的功能
    /// </summary>
    public class GameTestManager : MonoBehaviour
    {
        [Header("测试UI")]
        public Button startGameButton;
        public Button nextWeekButton;
        public Button triggerEventButton;
        public Button triggerDialogueButton;
        public Button changeEmotionButton;
        public Button autoPlayButton;
        
        [Header("显示面板")]
        public TextMeshProUGUI statusText;
        public TextMeshProUGUI logText;
        public ScrollRect logScrollRect;
        
        [Header("快速测试")]
        public Button addIntelligenceButton;
        public Button addMagicButton;
        public Button reduceSanityButton;
        public Button addGoldButton;
        
        private GameManager gameManager;
        private UIManager uiManager;
        private CharacterRenderer characterRenderer;
        private DialogueSystem dialogueSystem;
        private EventSystem eventSystem;
        private ScheduleManager scheduleManager;
        
        private bool isAutoPlaying = false;
        private float autoPlayInterval = 5f;
        private float autoPlayTimer = 0f;
        
        private void Start()
        {
            InitializeComponents();
            SetupButtons();
            StartTestGame();
        }
        
        private void Update()
        {
            UpdateStatus();
            
            if (isAutoPlaying)
            {
                HandleAutoPlay();
            }
        }
        
        /// <summary>
        /// 初始化组件
        /// </summary>
        private void InitializeComponents()
        {
            gameManager = GameManager.Instance;
            uiManager = FindObjectOfType<UIManager>();
            characterRenderer = FindObjectOfType<CharacterRenderer>();
            dialogueSystem = FindObjectOfType<DialogueSystem>();
            eventSystem = FindObjectOfType<EventSystem>();
            scheduleManager = FindObjectOfType<ScheduleManager>();
            
            if (gameManager == null)
            {
                LogMessage("错误：未找到GameManager！");
                return;
            }
            
            // 注册事件
            gameManager.OnWeekChanged.AddListener(OnWeekChanged);
            gameManager.OnCharacterChanged.AddListener(OnCharacterChanged);
            gameManager.OnGameStateChanged.AddListener(OnGameStateChanged);
            
            if (dialogueSystem != null)
            {
                dialogueSystem.OnDialogueStarted.AddListener(OnDialogueStarted);
                dialogueSystem.OnDialogueEnded.AddListener(OnDialogueEnded);
            }
            
            if (eventSystem != null)
            {
                eventSystem.OnEventTriggered.AddListener(OnEventTriggered);
            }
        }
        
        /// <summary>
        /// 设置按钮事件
        /// </summary>
        private void SetupButtons()
        {
            if (startGameButton != null)
                startGameButton.onClick.AddListener(StartTestGame);
            
            if (nextWeekButton != null)
                nextWeekButton.onClick.AddListener(NextWeek);
            
            if (triggerEventButton != null)
                triggerEventButton.onClick.AddListener(TriggerTestEvent);
            
            if (triggerDialogueButton != null)
                triggerDialogueButton.onClick.AddListener(TriggerTestDialogue);
            
            if (changeEmotionButton != null)
                changeEmotionButton.onClick.AddListener(ChangeTestEmotion);
            
            if (autoPlayButton != null)
                autoPlayButton.onClick.AddListener(ToggleAutoPlay);
            
            // 快速测试按钮
            if (addIntelligenceButton != null)
                addIntelligenceButton.onClick.AddListener(() => ModifyAttribute("intelligence", 10));
            
            if (addMagicButton != null)
                addMagicButton.onClick.AddListener(() => ModifyAttribute("magic", 10));
            
            if (reduceSanityButton != null)
                reduceSanityButton.onClick.AddListener(() => ModifyAttribute("sanity", -10));
            
            if (addGoldButton != null)
                addGoldButton.onClick.AddListener(() => ModifyAttribute("gold", 100));
        }
        
        /// <summary>
        /// 开始测试游戏
        /// </summary>
        private void StartTestGame()
        {
            if (gameManager == null) return;
            
            LogMessage("=== 开始测试游戏 ===");
            
            // 初始化角色
            if (gameManager.character == null)
            {
                gameManager.character = new CharacterData();
                gameManager.character.characterName = "测试神嗣";
                gameManager.character.gender = Gender.Female;
                LogMessage("创建测试角色：" + gameManager.character.characterName);
            }
            
            // 开始第一周
            gameManager.StartNewWeek();
            
            LogMessage("游戏初始化完成");
        }
        
        /// <summary>
        /// 进入下一周
        /// </summary>
        private void NextWeek()
        {
            if (gameManager == null) return;
            
            LogMessage($"--- 第{gameManager.currentWeek}周结束 ---");
            
            // 自动规划一周
            if (scheduleManager != null)
            {
                scheduleManager.AutoPlanWeek();
                LogMessage("自动规划本周活动");
            }
            
            // 执行计划
            gameManager.ExecuteWeekPlan();
            LogMessage("执行周计划");
            
            // 开始新的一周
            gameManager.StartNewWeek();
        }
        
        /// <summary>
        /// 触发测试事件
        /// </summary>
        private void TriggerTestEvent()
        {
            if (eventSystem != null)
            {
                eventSystem.TriggerRandomEvent();
                LogMessage("触发随机事件");
            }
            else
            {
                LogMessage("事件系统未找到");
            }
        }
        
        /// <summary>
        /// 触发测试对话
        /// </summary>
        private void TriggerTestDialogue()
        {
            if (dialogueSystem != null)
            {
                dialogueSystem.TriggerRandomDialogue();
                LogMessage("触发随机对话");
            }
            else
            {
                LogMessage("对话系统未找到");
            }
        }
        
        /// <summary>
        /// 改变测试情绪
        /// </summary>
        private void ChangeTestEmotion()
        {
            if (characterRenderer != null)
            {
                var emotions = System.Enum.GetValues(typeof(EmotionState));
                var randomEmotion = (EmotionState)emotions.GetValue(Random.Range(0, emotions.Length));
                
                characterRenderer.ChangeEmotion(randomEmotion, Random.Range(0.3f, 1f));
                LogMessage($"改变情绪为：{randomEmotion}");
            }
            else
            {
                LogMessage("角色渲染器未找到");
            }
        }
        
        /// <summary>
        /// 切换自动播放
        /// </summary>
        private void ToggleAutoPlay()
        {
            isAutoPlaying = !isAutoPlaying;
            
            if (autoPlayButton != null)
            {
                var buttonText = autoPlayButton.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null)
                {
                    buttonText.text = isAutoPlaying ? "停止自动" : "自动播放";
                }
            }
            
            LogMessage(isAutoPlaying ? "开始自动播放" : "停止自动播放");
        }
        
        /// <summary>
        /// 修改属性
        /// </summary>
        private void ModifyAttribute(string attributeName, int value)
        {
            if (gameManager?.character == null) return;
            
            var character = gameManager.character;
            
            switch (attributeName.ToLower())
            {
                case "intelligence":
                    character.intelligence += value;
                    character.intelligence = Mathf.Clamp(character.intelligence, 0, 200);
                    break;
                case "magic":
                    character.magic += value;
                    character.magic = Mathf.Clamp(character.magic, 0, 200);
                    break;
                case "physique":
                    character.physique += value;
                    character.physique = Mathf.Clamp(character.physique, 0, 200);
                    break;
                case "charm":
                    character.charm += value;
                    character.charm = Mathf.Clamp(character.charm, 0, 200);
                    break;
                case "sanity":
                    character.sanity += value;
                    character.sanity = Mathf.Clamp(character.sanity, 0, 100);
                    break;
                case "gold":
                    character.gold += value;
                    character.gold = Mathf.Max(character.gold, 0);
                    break;
            }
            
            // 触发角色变化事件
            gameManager.OnCharacterChanged?.Invoke(character);
            
            LogMessage($"{attributeName} 变化 {value:+0;-0}，当前值：{GetAttributeValue(character, attributeName)}");
        }
        
        /// <summary>
        /// 获取属性值
        /// </summary>
        private int GetAttributeValue(CharacterData character, string attributeName)
        {
            return attributeName.ToLower() switch
            {
                "intelligence" => character.intelligence,
                "magic" => character.magic,
                "physique" => character.physique,
                "charm" => character.charm,
                "sanity" => character.sanity,
                "gold" => character.gold,
                _ => 0
            };
        }
        
        /// <summary>
        /// 处理自动播放
        /// </summary>
        private void HandleAutoPlay()
        {
            autoPlayTimer += Time.deltaTime;
            
            if (autoPlayTimer >= autoPlayInterval)
            {
                autoPlayTimer = 0f;
                NextWeek();
            }
        }
        
        /// <summary>
        /// 更新状态显示
        /// </summary>
        private void UpdateStatus()
        {
            if (statusText == null || gameManager?.character == null) return;
            
            var character = gameManager.character;
            var status = $"<b>{character.characterName}</b>\n";
            status += $"第 {gameManager.currentWeek} 周 ({gameManager.GetAgeString()})\n";
            status += $"阶段：{gameManager.GetStageString()}\n";
            status += $"状态：{gameManager.currentState}\n\n";
            
            status += $"<b>属性</b>\n";
            status += $"智力：{character.intelligence}\n";
            status += $"魔力：{character.magic}\n";
            status += $"体质：{character.physique}\n";
            status += $"魅力：{character.charm}\n";
            status += $"理智：{character.sanity}/100\n";
            status += $"金币：{character.gold}\n\n";
            
            status += $"<b>序列</b>\n";
            status += $"途径：{character.currentPathway}\n";
            status += $"等级：{character.sequenceLevel}\n";
            status += $"魔药：{character.ownedPotions.Count}\n\n";
            
            status += $"<b>记忆</b>\n";
            status += $"总数：{character.memories.Count}\n";
            status += $"性格标签：{character.personalityTags.Count}\n";
            
            if (isAutoPlaying)
            {
                status += $"\n<color=green>自动播放中... ({autoPlayTimer:F1}s)</color>";
            }
            
            statusText.text = status;
        }
        
        /// <summary>
        /// 记录日志
        /// </summary>
        private void LogMessage(string message)
        {
            string timeStamp = System.DateTime.Now.ToString("HH:mm:ss");
            string logEntry = $"[{timeStamp}] {message}\n";
            
            if (logText != null)
            {
                logText.text += logEntry;
                
                // 限制日志长度
                if (logText.text.Length > 5000)
                {
                    int cutIndex = logText.text.IndexOf('\n', 1000);
                    if (cutIndex > 0)
                    {
                        logText.text = logText.text.Substring(cutIndex + 1);
                    }
                }
                
                // 滚动到底部
                if (logScrollRect != null)
                {
                    Canvas.ForceUpdateCanvases();
                    logScrollRect.verticalNormalizedPosition = 0f;
                }
            }
            
            Debug.Log(logEntry);
        }
        
        // 事件处理器
        private void OnWeekChanged(int week)
        {
            LogMessage($"进入第 {week} 周");
        }
        
        private void OnCharacterChanged(CharacterData character)
        {
            LogMessage($"角色状态更新：理智 {character.sanity}");
        }
        
        private void OnGameStateChanged(GameState state)
        {
            LogMessage($"游戏状态变更：{state}");
        }
        
        private void OnDialogueStarted(DialogueEntry dialogue)
        {
            LogMessage($"对话开始：{dialogue.topic}");
        }
        
        private void OnDialogueEnded()
        {
            LogMessage("对话结束");
        }
        
        private void OnEventTriggered(GameEvent gameEvent)
        {
            LogMessage($"事件触发：{gameEvent.title}");
        }
        
        /// <summary>
        /// 生成测试报告
        /// </summary>
        [ContextMenu("Generate Test Report")]
        public void GenerateTestReport()
        {
            if (gameManager?.character == null) return;
            
            var character = gameManager.character;
            var report = "=== 游戏测试报告 ===\n\n";
            
            report += $"角色名称：{character.characterName}\n";
            report += $"游戏周数：{gameManager.currentWeek}\n";
            report += $"角色年龄：{gameManager.GetAgeString()}\n";
            report += $"成长阶段：{gameManager.GetStageString()}\n\n";
            
            report += "属性统计：\n";
            report += $"  智力：{character.intelligence}\n";
            report += $"  魔力：{character.magic}\n";
            report += $"  体质：{character.physique}\n";
            report += $"  魅力：{character.charm}\n";
            report += $"  理智：{character.sanity}\n";
            report += $"  金币：{character.gold}\n\n";
            
            report += "序列信息：\n";
            report += $"  当前途径：{character.currentPathway}\n";
            report += $"  序列等级：{character.sequenceLevel}\n";
            report += $"  拥有魔药：{character.ownedPotions.Count}\n\n";
            
            report += "记忆统计：\n";
            report += $"  总记忆数：{character.memories.Count}\n";
            report += $"  性格标签：{character.personalityTags.Count}\n";
            
            if (character.memories.Count > 0)
            {
                var importantMemories = character.memories
                    .Where(m => m.importance > 7f)
                    .OrderByDescending(m => m.importance)
                    .Take(5);
                
                report += "\n重要记忆：\n";
                foreach (var memory in importantMemories)
                {
                    report += $"  • {memory.eventTitle} (重要性: {memory.importance:F1})\n";
                }
            }
            
            LogMessage(report);
            Debug.Log(report);
        }
        
        private void OnDestroy()
        {
            // 清理事件监听器
            if (gameManager != null)
            {
                gameManager.OnWeekChanged.RemoveListener(OnWeekChanged);
                gameManager.OnCharacterChanged.RemoveListener(OnCharacterChanged);
                gameManager.OnGameStateChanged.RemoveListener(OnGameStateChanged);
            }
            
            if (dialogueSystem != null)
            {
                dialogueSystem.OnDialogueStarted.RemoveListener(OnDialogueStarted);
                dialogueSystem.OnDialogueEnded.RemoveListener(OnDialogueEnded);
            }
            
            if (eventSystem != null)
            {
                eventSystem.OnEventTriggered.RemoveListener(OnEventTriggered);
            }
        }
    }
}