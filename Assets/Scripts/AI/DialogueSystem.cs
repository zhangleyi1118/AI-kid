using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using DivineHeir.Core;

namespace DivineHeir.AI
{
    /// <summary>
    /// AI对话系统 - 处理与神嗣的智能对话交互
    /// </summary>
    public class DialogueSystem : MonoBehaviour
    {
        [Header("对话设置")]
        public float dialogueTriggerChance = 0.3f;
        public int maxDialogueLength = 500;
        public int maxMemoryContext = 10;
        
        [Header("AI设置")]
        public string aiApiEndpoint = "http://localhost:11434/api/generate";
        public string modelName = "llama2";
        public float temperature = 0.8f;
        public int maxTokens = 200;
        
        [Header("角色设定")]
        [TextArea(5, 10)]
        public string basePersonality = "你是一个来自高维度的神性存在，正在人间成长。你拥有超越常人的感知力，但也保持着与年龄相符的天真和好奇。你会根据最近的经历和记忆来回应监护人的话语。";
        
        private GameManager gameManager;
        private MemoryManager memoryManager;
        private EventSystem eventSystem;
        
        private Queue<DialogueEntry> dialogueQueue = new Queue<DialogueEntry>();
        private bool isDialogueActive = false;
        private DialogueEntry currentDialogue;
        
        // 事件
        public UnityEngine.Events.UnityEvent<DialogueEntry> OnDialogueStarted;
        public UnityEngine.Events.UnityEvent<DialogueEntry> OnDialogueUpdated;
        public UnityEngine.Events.UnityEvent OnDialogueEnded;
        public UnityEngine.Events.UnityEvent<string> OnPlayerResponse;
        
        private void Start()
        {
            gameManager = GameManager.Instance;
            memoryManager = GetComponent<MemoryManager>();
            eventSystem = GetComponent<EventSystem>();
            
            if (memoryManager == null)
                memoryManager = gameObject.AddComponent<MemoryManager>();
            
            if (eventSystem == null)
                eventSystem = gameObject.AddComponent<EventSystem>();
            
            // 注册事件
            if (gameManager != null)
            {
                gameManager.OnWeekChanged.AddListener(OnWeekChanged);
                gameManager.OnCharacterChanged.AddListener(OnCharacterChanged);
            }
        }
        
        /// <summary>
        /// 周数变化时检查对话触发
        /// </summary>
        private void OnWeekChanged(int week)
        {
            // 随机触发对话
            if (UnityEngine.Random.value < dialogueTriggerChance)
            {
                TriggerRandomDialogue();
            }
            
            // 检查特殊事件对话
            CheckSpecialEventDialogues(week);
        }
        
        /// <summary>
        /// 角色状态变化时检查对话触发
        /// </summary>
        private void OnCharacterChanged(CharacterData character)
        {
            // 检查状态变化触发的对话
            CheckStatusChangeDialogues(character);
        }
        
        /// <summary>
        /// 触发随机对话
        /// </summary>
        public void TriggerRandomDialogue()
        {
            if (isDialogueActive) return;
            
            var dialogue = GenerateRandomDialogue();
            if (dialogue != null)
            {
                StartDialogue(dialogue);
            }
        }
        
        /// <summary>
        /// 生成随机对话
        /// </summary>
        private DialogueEntry GenerateRandomDialogue()
        {
            if (gameManager?.character == null) return null;
            
            var character = gameManager.character;
            var context = BuildDialogueContext(character);
            
            // 生成对话主题
            var topics = GetAvailableTopics(character);
            if (topics.Count == 0) return null;
            
            var selectedTopic = topics[UnityEngine.Random.Range(0, topics.Count)];
            
            var dialogue = new DialogueEntry
            {
                id = Guid.NewGuid().ToString(),
                topic = selectedTopic,
                context = context,
                timestamp = DateTime.Now,
                characterAge = character.age,
                characterStage = character.currentStage
            };
            
            // 生成AI回应
            GenerateAIResponse(dialogue);
            
            return dialogue;
        }
        
        /// <summary>
        /// 构建对话上下文
        /// </summary>
        private DialogueContext BuildDialogueContext(CharacterData character)
        {
            var context = new DialogueContext
            {
                characterName = character.characterName,
                age = character.age,
                stage = character.currentStage,
                currentWeek = gameManager.currentWeek,
                
                // 属性状态
                intelligence = character.intelligence,
                magic = character.magic,
                physique = character.physique,
                charm = character.charm,
                sanity = character.sanity,
                
                // 序列信息
                pathway = character.currentPathway,
                sequenceLevel = character.sequenceLevel,
                
                // 最近记忆
                recentMemories = GetRecentMemories(character, maxMemoryContext),
                
                // 性格标签
                personalityTags = new List<PersonalityTag>(character.personalityTags),
                
                // 当前季节和环境
                currentSeason = GetCurrentSeason(),
                environmentDescription = GetEnvironmentDescription()
            };
            
            return context;
        }
        
        /// <summary>
        /// 获取可用对话主题
        /// </summary>
        private List<DialogueTopic> GetAvailableTopics(CharacterData character)
        {
            var topics = new List<DialogueTopic>();
            
            // 基础主题（总是可用）
            topics.Add(DialogueTopic.DailyLife);
            topics.Add(DialogueTopic.Feelings);
            
            // 根据年龄阶段添加主题
            switch (character.currentStage)
            {
                case 0: // 容器期
                    topics.Add(DialogueTopic.Awakening);
                    break;
                case 1: // 幼年期
                    topics.Add(DialogueTopic.Learning);
                    topics.Add(DialogueTopic.Curiosity);
                    break;
                case 2: // 少年期
                    topics.Add(DialogueTopic.Growth);
                    topics.Add(DialogueTopic.Mystery);
                    break;
                case 3: // 青年期
                    topics.Add(DialogueTopic.Future);
                    topics.Add(DialogueTopic.Power);
                    break;
            }
            
            // 根据序列添加主题
            if (character.currentPathway != PathwayType.None)
            {
                topics.Add(DialogueTopic.Pathway);
                topics.Add(DialogueTopic.Supernatural);
            }
            
            // 根据理智状态添加主题
            if (character.sanity < 30)
            {
                topics.Add(DialogueTopic.Madness);
                topics.Add(DialogueTopic.Nightmare);
            }
            else if (character.sanity > 80)
            {
                topics.Add(DialogueTopic.Clarity);
                topics.Add(DialogueTopic.Wisdom);
            }
            
            // 根据最近记忆添加主题
            var recentMemories = GetRecentMemories(character, 5);
            foreach (var memory in recentMemories)
            {
                if (memory.importance > 7.0f)
                {
                    topics.Add(DialogueTopic.Memory);
                    break;
                }
            }
            
            return topics;
        }
        
        /// <summary>
        /// 生成AI回应
        /// </summary>
        private async void GenerateAIResponse(DialogueEntry dialogue)
        {
            try
            {
                string prompt = BuildAIPrompt(dialogue);
                string response = await CallAIAPI(prompt);
                
                dialogue.aiMessage = response;
                dialogue.isAIResponseReady = true;
                
                OnDialogueUpdated?.Invoke(dialogue);
            }
            catch (Exception e)
            {
                Debug.LogError($"AI回应生成失败: {e.Message}");
                
                // 使用备用回应
                dialogue.aiMessage = GetFallbackResponse(dialogue.topic, dialogue.context);
                dialogue.isAIResponseReady = true;
                
                OnDialogueUpdated?.Invoke(dialogue);
            }
        }
        
        /// <summary>
        /// 构建AI提示词
        /// </summary>
        private string BuildAIPrompt(DialogueEntry dialogue)
        {
            var prompt = new StringBuilder();
            
            // 基础设定
            prompt.AppendLine(basePersonality);
            prompt.AppendLine();
            
            // 角色状态
            prompt.AppendLine("当前状态：");
            prompt.AppendLine($"姓名：{dialogue.context.characterName}");
            prompt.AppendLine($"年龄：{dialogue.context.age / 52}岁{dialogue.context.age % 52}周");
            prompt.AppendLine($"成长阶段：{GetStageDescription(dialogue.context.stage)}");
            prompt.AppendLine($"理智值：{dialogue.context.sanity}/100");
            
            if (dialogue.context.pathway != PathwayType.None)
            {
                prompt.AppendLine($"当前途径：{dialogue.context.pathway}");
                prompt.AppendLine($"序列等级：{dialogue.context.sequenceLevel}");
            }
            
            prompt.AppendLine();
            
            // 性格特征
            if (dialogue.context.personalityTags.Count > 0)
            {
                prompt.AppendLine("性格特征：");
                foreach (var tag in dialogue.context.personalityTags)
                {
                    prompt.AppendLine($"- {tag.tagName}（强度：{tag.intensity:F1}）");
                }
                prompt.AppendLine();
            }
            
            // 最近记忆
            if (dialogue.context.recentMemories.Count > 0)
            {
                prompt.AppendLine("最近的重要记忆：");
                foreach (var memory in dialogue.context.recentMemories)
                {
                    prompt.AppendLine($"- 第{memory.weekNumber}周：{memory.eventTitle} - {memory.description}");
                }
                prompt.AppendLine();
            }
            
            // 环境描述
            prompt.AppendLine($"当前环境：{dialogue.context.environmentDescription}");
            prompt.AppendLine($"季节：{dialogue.context.currentSeason}");
            prompt.AppendLine();
            
            // 对话主题指导
            prompt.AppendLine($"对话主题：{GetTopicDescription(dialogue.topic)}");
            prompt.AppendLine();
            
            // 回应要求
            prompt.AppendLine("请以第一人称的方式，用符合当前年龄和性格的语气，对监护人说一段话。");
            prompt.AppendLine("回应应该：");
            prompt.AppendLine("1. 体现当前的情感状态和性格特征");
            prompt.AppendLine("2. 可能提及最近的经历或记忆");
            prompt.AppendLine("3. 展现出与年龄相符的认知水平");
            prompt.AppendLine("4. 保持神秘而又天真的特质");
            prompt.AppendLine($"5. 字数控制在{maxDialogueLength}字以内");
            
            return prompt.ToString();
        }
        
        /// <summary>
        /// 调用AI API
        /// </summary>
        private async System.Threading.Tasks.Task<string> CallAIAPI(string prompt)
        {
            // 这里应该实现实际的AI API调用
            // 由于示例代码，我们使用模拟回应
            await System.Threading.Tasks.Task.Delay(1000); // 模拟网络延迟
            
            // 模拟AI回应
            return GenerateMockAIResponse(prompt);
        }
        
        /// <summary>
        /// 生成模拟AI回应（用于测试）
        /// </summary>
        private string GenerateMockAIResponse(string prompt)
        {
            var responses = new List<string>
            {
                "监护人...我今天感觉到了一些奇怪的东西。就像是有什么在呼唤我，但我不知道那是什么。",
                "我做了一个很奇怪的梦，梦里有很多星星在说话，但我听不懂它们在说什么。",
                "为什么其他人看起来都那么...普通？我能感觉到他们身上没有我这样的光。",
                "监护人，你觉得我以后会变成什么样子呢？我有时候觉得自己不属于这个世界。",
                "今天学习的时候，我突然明白了一些以前不懂的东西。这种感觉很奇妙。"
            };
            
            return responses[UnityEngine.Random.Range(0, responses.Count)];
        }
        
        /// <summary>
        /// 获取备用回应
        /// </summary>
        private string GetFallbackResponse(DialogueTopic topic, DialogueContext context)
        {
            return topic switch
            {
                DialogueTopic.DailyLife => "今天过得还不错，监护人。",
                DialogueTopic.Feelings => "我感觉...有些复杂。",
                DialogueTopic.Learning => "我想学习更多的东西。",
                DialogueTopic.Mystery => "这个世界有很多我不理解的事情。",
                DialogueTopic.Future => "我想知道我的未来会是什么样子。",
                _ => "监护人，我想和你聊聊。"
            };
        }
        
        /// <summary>
        /// 开始对话
        /// </summary>
        public void StartDialogue(DialogueEntry dialogue)
        {
            if (isDialogueActive) return;
            
            isDialogueActive = true;
            currentDialogue = dialogue;
            
            OnDialogueStarted?.Invoke(dialogue);
            
            // 切换到对话状态
            gameManager?.ChangeGameState(GameState.Dialogue);
        }
        
        /// <summary>
        /// 处理玩家回应
        /// </summary>
        public void HandlePlayerResponse(string playerInput)
        {
            if (!isDialogueActive || currentDialogue == null) return;
            
            currentDialogue.playerResponses.Add(new PlayerResponse
            {
                text = playerInput,
                timestamp = DateTime.Now
            });
            
            OnPlayerResponse?.Invoke(playerInput);
            
            // 分析玩家回应并生成新的性格标签
            AnalyzePlayerResponse(playerInput);
            
            // 生成AI的后续回应
            GenerateFollowUpResponse(playerInput);
        }
        
        /// <summary>
        /// 分析玩家回应
        /// </summary>
        private void AnalyzePlayerResponse(string playerInput)
        {
            if (gameManager?.character == null) return;
            
            // 简单的关键词分析
            var keywords = new Dictionary<string, PersonalityTag>
            {
                { "好", new PersonalityTag("乐观", 0.1f, "表现出积极的态度") },
                { "不错", new PersonalityTag("满足", 0.1f, "对现状感到满意") },
                { "努力", new PersonalityTag("勤奋", 0.2f, "鼓励努力和进步") },
                { "小心", new PersonalityTag("谨慎", 0.2f, "教导谨慎行事") },
                { "勇敢", new PersonalityTag("勇气", 0.2f, "鼓励勇敢面对挑战") },
                { "学习", new PersonalityTag("求知", 0.1f, "重视学习和知识") }
            };
            
            foreach (var kvp in keywords)
            {
                if (playerInput.Contains(kvp.Key))
                {
                    gameManager.character.AddPersonalityTag(kvp.Value);
                }
            }
        }
        
        /// <summary>
        /// 生成后续回应
        /// </summary>
        private void GenerateFollowUpResponse(string playerInput)
        {
            // 这里可以基于玩家输入生成更有针对性的回应
            // 暂时使用简单的确认回应
            currentDialogue.aiMessage += "\n\n" + "我明白了，监护人。";
            currentDialogue.isAIResponseReady = true;
            
            OnDialogueUpdated?.Invoke(currentDialogue);
        }
        
        /// <summary>
        /// 结束对话
        /// </summary>
        public void EndDialogue()
        {
            if (!isDialogueActive) return;
            
            // 保存对话记忆
            if (currentDialogue != null)
            {
                SaveDialogueMemory(currentDialogue);
            }
            
            isDialogueActive = false;
            currentDialogue = null;
            
            OnDialogueEnded?.Invoke();
            
            // 返回之前的游戏状态
            gameManager?.ChangeGameState(GameState.Planning);
        }
        
        /// <summary>
        /// 保存对话记忆
        /// </summary>
        private void SaveDialogueMemory(DialogueEntry dialogue)
        {
            if (gameManager?.character == null) return;
            
            float importance = CalculateDialogueImportance(dialogue);
            
            var memory = new MemoryEntry(
                gameManager.currentWeek,
                $"与监护人的对话 - {GetTopicDescription(dialogue.topic)}",
                dialogue.aiMessage,
                importance
            );
            
            memory.tags.Add("对话");
            memory.tags.Add(dialogue.topic.ToString());
            
            gameManager.character.AddMemory(memory);
            
            Debug.Log($"保存对话记忆，重要性：{importance:F1}");
        }
        
        /// <summary>
        /// 计算对话重要性
        /// </summary>
        private float CalculateDialogueImportance(DialogueEntry dialogue)
        {
            float importance = 5.0f; // 基础重要性
            
            // 根据主题调整重要性
            importance += dialogue.topic switch
            {
                DialogueTopic.Awakening => 3.0f,
                DialogueTopic.Pathway => 2.5f,
                DialogueTopic.Future => 2.0f,
                DialogueTopic.Madness => 2.5f,
                DialogueTopic.Memory => 1.5f,
                _ => 0.0f
            };
            
            // 根据玩家参与度调整
            importance += dialogue.playerResponses.Count * 0.5f;
            
            // 根据角色状态调整
            if (dialogue.context.sanity < 30)
                importance += 1.0f;
            
            return Mathf.Clamp(importance, 1.0f, 10.0f);
        }
        
        // 辅助方法
        private List<MemoryEntry> GetRecentMemories(CharacterData character, int count)
        {
            var memories = new List<MemoryEntry>(character.memories);
            memories.Sort((a, b) => b.weekNumber.CompareTo(a.weekNumber));
            
            if (memories.Count > count)
                memories = memories.GetRange(0, count);
            
            return memories;
        }
        
        private string GetCurrentSeason()
        {
            var timeManager = FindObjectOfType<TimeManager>();
            return timeManager?.GetSeasonDisplayName(timeManager.currentSeason) ?? "春天";
        }
        
        private string GetEnvironmentDescription()
        {
            // 这里可以根据游戏状态生成环境描述
            return "维多利亚风格的房间，书架上摆满了古老的书籍，壁炉里燃烧着温暖的火焰。";
        }
        
        private string GetStageDescription(int stage)
        {
            return stage switch
            {
                0 => "容器期 - 神性意识初步觉醒",
                1 => "幼年期 - 开始理解世界",
                2 => "少年期 - 探索自我和力量",
                3 => "青年期 - 面临重要选择",
                _ => "未知阶段"
            };
        }
        
        private string GetTopicDescription(DialogueTopic topic)
        {
            return topic switch
            {
                DialogueTopic.DailyLife => "日常生活和感受",
                DialogueTopic.Feelings => "内心情感和想法",
                DialogueTopic.Learning => "学习和成长",
                DialogueTopic.Mystery => "神秘现象和超自然体验",
                DialogueTopic.Future => "对未来的思考和期望",
                DialogueTopic.Pathway => "序列途径和力量",
                DialogueTopic.Memory => "重要记忆和经历",
                DialogueTopic.Awakening => "意识觉醒和自我认知",
                DialogueTopic.Curiosity => "好奇心和探索欲",
                DialogueTopic.Growth => "成长变化和困惑",
                DialogueTopic.Power => "力量和责任",
                DialogueTopic.Supernatural => "超自然能力和现象",
                DialogueTopic.Madness => "疯狂和理智边缘",
                DialogueTopic.Nightmare => "噩梦和恐惧",
                DialogueTopic.Clarity => "清晰的思维和理解",
                DialogueTopic.Wisdom => "智慧和洞察",
                _ => "一般话题"
            };
        }
        
        private void CheckSpecialEventDialogues(int week)
        {
            // 检查特殊周数触发的对话
            if (week % 52 == 0 && week > 0) // 生日
            {
                var dialogue = GenerateSpecialDialogue(DialogueTopic.Growth, "生日感想");
                if (dialogue != null)
                    dialogueQueue.Enqueue(dialogue);
            }
        }
        
        private void CheckStatusChangeDialogues(CharacterData character)
        {
            // 检查状态变化触发的对话
            if (character.sanity < 20)
            {
                var dialogue = GenerateSpecialDialogue(DialogueTopic.Madness, "理智危机");
                if (dialogue != null)
                    dialogueQueue.Enqueue(dialogue);
            }
        }
        
        private DialogueEntry GenerateSpecialDialogue(DialogueTopic topic, string reason)
        {
            // 生成特殊对话
            return GenerateRandomDialogue(); // 简化实现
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
    
    // 数据结构定义
    [Serializable]
    public class DialogueEntry
    {
        public string id;
        public DialogueTopic topic;
        public DialogueContext context;
        public string aiMessage;
        public List<PlayerResponse> playerResponses = new List<PlayerResponse>();
        public DateTime timestamp;
        public int characterAge;
        public int characterStage;
        public bool isAIResponseReady = false;
    }
    
    [Serializable]
    public class DialogueContext
    {
        public string characterName;
        public int age;
        public int stage;
        public int currentWeek;
        public int intelligence;
        public int magic;
        public int physique;
        public int charm;
        public int sanity;
        public PathwayType pathway;
        public int sequenceLevel;
        public List<MemoryEntry> recentMemories;
        public List<PersonalityTag> personalityTags;
        public string currentSeason;
        public string environmentDescription;
    }
    
    [Serializable]
    public class PlayerResponse
    {
        public string text;
        public DateTime timestamp;
    }
    
    [Serializable]
    public enum DialogueTopic
    {
        DailyLife,      // 日常生活
        Feelings,       // 情感
        Learning,       // 学习
        Mystery,        // 神秘
        Future,         // 未来
        Pathway,        // 途径
        Memory,         // 记忆
        Awakening,      // 觉醒
        Curiosity,      // 好奇
        Growth,         // 成长
        Power,          // 力量
        Supernatural,   // 超自然
        Madness,        // 疯狂
        Nightmare,      // 噩梦
        Clarity,        // 清晰
        Wisdom          // 智慧
    }
}