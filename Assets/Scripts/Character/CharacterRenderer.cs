using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using DivineHeir.Core;

namespace DivineHeir.Character
{
    /// <summary>
    /// 角色渲染器 - 处理角色的视觉表现和动态效果
    /// </summary>
    public class CharacterRenderer : MonoBehaviour
    {
        [Header("基础设置")]
        public Image characterImage;
        public Transform characterContainer;
        public Canvas characterCanvas;
        
        [Header("立绘组件")]
        public Image baseBodyImage;
        public Image eyesImage;
        public Image eyebrowsImage;
        public Image mouthImage;
        public Image effectsImage;
        public Image backgroundImage;
        
        [Header("动画设置")]
        public float breathingSpeed = 1f;
        public float breathingIntensity = 0.02f;
        public float blinkInterval = 3f;
        public float blinkDuration = 0.1f;
        
        [Header("情绪效果")]
        public ParticleSystem emotionParticles;
        public Image sanityOverlay;
        public Material distortionMaterial;
        
        private GameManager gameManager;
        private CharacterData currentCharacter;
        private ExpressionData currentExpression;
        private CharacterAssets characterAssets;
        
        // 动画状态
        private bool isBreathing = true;
        private bool isBlinking = false;
        private float breathingTimer = 0f;
        private float blinkTimer = 0f;
        
        // 表情状态
        private EmotionState currentEmotion = EmotionState.Neutral;
        private float emotionIntensity = 0f;
        private float sanityDistortion = 0f;
        
        // 事件
        public UnityEngine.Events.UnityEvent<EmotionState> OnEmotionChanged;
        public UnityEngine.Events.UnityEvent<int> OnStageChanged;
        
        private void Start()
        {
            gameManager = GameManager.Instance;
            characterAssets = Resources.Load<CharacterAssets>("CharacterAssets");
            
            if (gameManager != null)
            {
                gameManager.OnCharacterChanged.AddListener(OnCharacterChanged);
                currentCharacter = gameManager.character;
            }
            
            InitializeRenderer();
            UpdateCharacterDisplay();
        }
        
        private void Update()
        {
            UpdateAnimations();
            UpdateEffects();
        }
        
        /// <summary>
        /// 初始化渲染器
        /// </summary>
        private void InitializeRenderer()
        {
            // 设置默认表情
            currentExpression = new ExpressionData
            {
                emotion = EmotionState.Neutral,
                intensity = 0.5f,
                eyeState = EyeState.Normal,
                eyebrowState = EyebrowState.Normal,
                mouthState = MouthState.Neutral
            };
            
            // 启动动画
            StartBreathing();
            StartBlinking();
        }
        
        /// <summary>
        /// 角色数据变化时更新显示
        /// </summary>
        private void OnCharacterChanged(CharacterData character)
        {
            currentCharacter = character;
            UpdateCharacterDisplay();
            UpdateEmotionBasedOnStats();
        }
        
        /// <summary>
        /// 更新角色显示
        /// </summary>
        private void UpdateCharacterDisplay()
        {
            if (currentCharacter == null || characterAssets == null) return;
            
            // 更新基础立绘
            UpdateBaseAppearance();
            
            // 更新表情
            UpdateExpression();
            
            // 更新特效
            UpdateVisualEffects();
            
            // 更新背景
            UpdateBackground();
        }
        
        /// <summary>
        /// 更新基础外观
        /// </summary>
        private void UpdateBaseAppearance()
        {
            if (baseBodyImage == null) return;
            
            // 根据成长阶段选择基础立绘
            var stageSprites = GetStageSprites(currentCharacter.currentStage, currentCharacter.gender);
            if (stageSprites != null && stageSprites.baseBody != null)
            {
                baseBodyImage.sprite = stageSprites.baseBody;
            }
            
            // 应用序列特征
            ApplyPathwayFeatures();
            
            // 应用异化效果
            ApplyMutationEffects();
        }
        
        /// <summary>
        /// 获取阶段精灵
        /// </summary>
        private StageSprites GetStageSprites(int stage, Gender gender)
        {
            if (characterAssets == null) return null;
            
            return stage switch
            {
                0 => characterAssets.containerStage,
                1 => gender == Gender.Male ? characterAssets.childMale : characterAssets.childFemale,
                2 => gender == Gender.Male ? characterAssets.teenMale : characterAssets.teenFemale,
                3 => gender == Gender.Male ? characterAssets.adultMale : characterAssets.adultFemale,
                _ => characterAssets.containerStage
            };
        }
        
        /// <summary>
        /// 应用途径特征
        /// </summary>
        private void ApplyPathwayFeatures()
        {
            if (currentCharacter.currentPathway == PathwayType.None) return;
            
            // 根据途径添加特殊视觉效果
            switch (currentCharacter.currentPathway)
            {
                case PathwayType.Apprentice:
                    // 学者气质，可能有书本或符文效果
                    break;
                case PathwayType.Seer:
                    // 神秘的眼睛效果
                    ApplyMysticalEyeEffect();
                    break;
                case PathwayType.Monster:
                    // 非人特征
                    ApplyMonstrousFeatures();
                    break;
                case PathwayType.Sun:
                    // 光辉效果
                    ApplyRadiantEffect();
                    break;
            }
        }
        
        /// <summary>
        /// 应用异化效果
        /// </summary>
        private void ApplyMutationEffects()
        {
            // 根据理智值和序列等级应用异化
            float mutationLevel = CalculateMutationLevel();
            
            if (mutationLevel > 0.3f)
            {
                // 轻微异化：眼睛颜色变化
                ApplyEyeColorMutation(mutationLevel);
            }
            
            if (mutationLevel > 0.6f)
            {
                // 中度异化：皮肤纹理变化
                ApplySkinMutation(mutationLevel);
            }
            
            if (mutationLevel > 0.8f)
            {
                // 重度异化：形体变化
                ApplyFormMutation(mutationLevel);
            }
        }
        
        /// <summary>
        /// 计算异化程度
        /// </summary>
        private float CalculateMutationLevel()
        {
            if (currentCharacter == null) return 0f;
            
            float sanityFactor = (100 - currentCharacter.sanity) / 100f;
            float sequenceFactor = (9 - currentCharacter.sequenceLevel) / 9f;
            float pathwayFactor = GetPathwayMutationFactor();
            
            return (sanityFactor * 0.4f + sequenceFactor * 0.4f + pathwayFactor * 0.2f);
        }
        
        /// <summary>
        /// 获取途径异化因子
        /// </summary>
        private float GetPathwayMutationFactor()
        {
            return currentCharacter.currentPathway switch
            {
                PathwayType.Monster => 0.8f,
                PathwayType.Seer => 0.6f,
                PathwayType.Mystery => 0.5f,
                PathwayType.Death => 0.7f,
                _ => 0.2f
            };
        }
        
        /// <summary>
        /// 更新表情
        /// </summary>
        private void UpdateExpression()
        {
            if (currentExpression == null) return;
            
            // 更新眼睛
            UpdateEyes();
            
            // 更新眉毛
            UpdateEyebrows();
            
            // 更新嘴巴
            UpdateMouth();
        }
        
        /// <summary>
        /// 更新眼睛
        /// </summary>
        private void UpdateEyes()
        {
            if (eyesImage == null) return;
            
            var stageSprites = GetStageSprites(currentCharacter.currentStage, currentCharacter.gender);
            if (stageSprites?.eyes == null) return;
            
            Sprite eyeSprite = currentExpression.eyeState switch
            {
                EyeState.Normal => stageSprites.eyes.normal,
                EyeState.Happy => stageSprites.eyes.happy,
                EyeState.Sad => stageSprites.eyes.sad,
                EyeState.Angry => stageSprites.eyes.angry,
                EyeState.Surprised => stageSprites.eyes.surprised,
                EyeState.Closed => stageSprites.eyes.closed,
                EyeState.Mystical => stageSprites.eyes.mystical,
                _ => stageSprites.eyes.normal
            };
            
            if (eyeSprite != null)
            {
                eyesImage.sprite = eyeSprite;
            }
        }
        
        /// <summary>
        /// 更新眉毛
        /// </summary>
        private void UpdateEyebrows()
        {
            if (eyebrowsImage == null) return;
            
            var stageSprites = GetStageSprites(currentCharacter.currentStage, currentCharacter.gender);
            if (stageSprites?.eyebrows == null) return;
            
            Sprite eyebrowSprite = currentExpression.eyebrowState switch
            {
                EyebrowState.Normal => stageSprites.eyebrows.normal,
                EyebrowState.Raised => stageSprites.eyebrows.raised,
                EyebrowState.Furrowed => stageSprites.eyebrows.furrowed,
                EyebrowState.Concerned => stageSprites.eyebrows.concerned,
                _ => stageSprites.eyebrows.normal
            };
            
            if (eyebrowSprite != null)
            {
                eyebrowsImage.sprite = eyebrowSprite;
            }
        }
        
        /// <summary>
        /// 更新嘴巴
        /// </summary>
        private void UpdateMouth()
        {
            if (mouthImage == null) return;
            
            var stageSprites = GetStageSprites(currentCharacter.currentStage, currentCharacter.gender);
            if (stageSprites?.mouth == null) return;
            
            Sprite mouthSprite = currentExpression.mouthState switch
            {
                MouthState.Neutral => stageSprites.mouth.neutral,
                MouthState.Happy => stageSprites.mouth.happy,
                MouthState.Sad => stageSprites.mouth.sad,
                MouthState.Angry => stageSprites.mouth.angry,
                MouthState.Surprised => stageSprites.mouth.surprised,
                MouthState.Speaking => stageSprites.mouth.speaking,
                _ => stageSprites.mouth.neutral
            };
            
            if (mouthSprite != null)
            {
                mouthImage.sprite = mouthSprite;
            }
        }
        
        /// <summary>
        /// 更新视觉效果
        /// </summary>
        private void UpdateVisualEffects()
        {
            // 更新理智覆盖层
            UpdateSanityOverlay();
            
            // 更新粒子效果
            UpdateParticleEffects();
            
            // 更新扭曲效果
            UpdateDistortionEffect();
        }
        
        /// <summary>
        /// 更新理智覆盖层
        /// </summary>
        private void UpdateSanityOverlay()
        {
            if (sanityOverlay == null || currentCharacter == null) return;
            
            float sanityRatio = currentCharacter.sanity / 100f;
            Color overlayColor = Color.black;
            
            if (sanityRatio < 0.2f)
            {
                // 极低理智：强烈的红色扭曲
                overlayColor = new Color(0.8f, 0.1f, 0.1f, 0.4f);
            }
            else if (sanityRatio < 0.5f)
            {
                // 低理智：轻微的红色覆盖
                overlayColor = new Color(0.6f, 0.2f, 0.2f, 0.2f);
            }
            else
            {
                // 正常理智：无覆盖
                overlayColor = new Color(0f, 0f, 0f, 0f);
            }
            
            sanityOverlay.color = overlayColor;
        }
        
        /// <summary>
        /// 更新粒子效果
        /// </summary>
        private void UpdateParticleEffects()
        {
            if (emotionParticles == null) return;
            
            // 根据情绪状态调整粒子效果
            var main = emotionParticles.main;
            
            switch (currentEmotion)
            {
                case EmotionState.Happy:
                    main.startColor = Color.yellow;
                    main.startSpeed = 2f;
                    break;
                case EmotionState.Sad:
                    main.startColor = Color.blue;
                    main.startSpeed = 0.5f;
                    break;
                case EmotionState.Angry:
                    main.startColor = Color.red;
                    main.startSpeed = 3f;
                    break;
                case EmotionState.Mystical:
                    main.startColor = Color.magenta;
                    main.startSpeed = 1.5f;
                    break;
                default:
                    main.startColor = Color.white;
                    main.startSpeed = 1f;
                    break;
            }
            
            // 根据情绪强度调整发射率
            var emission = emotionParticles.emission;
            emission.rateOverTime = emotionIntensity * 10f;
        }
        
        /// <summary>
        /// 更新扭曲效果
        /// </summary>
        private void UpdateDistortionEffect()
        {
            if (distortionMaterial == null || currentCharacter == null) return;
            
            // 根据理智值应用扭曲效果
            float distortionStrength = (100 - currentCharacter.sanity) / 100f;
            sanityDistortion = Mathf.Lerp(sanityDistortion, distortionStrength, Time.deltaTime);
            
            distortionMaterial.SetFloat("_DistortionStrength", sanityDistortion * 0.1f);
            distortionMaterial.SetFloat("_NoiseScale", sanityDistortion * 5f);
        }
        
        /// <summary>
        /// 更新背景
        /// </summary>
        private void UpdateBackground()
        {
            if (backgroundImage == null || characterAssets == null) return;
            
            // 根据角色状态选择背景
            Sprite backgroundSprite = GetAppropriateBackground();
            if (backgroundSprite != null)
            {
                backgroundImage.sprite = backgroundSprite;
            }
        }
        
        /// <summary>
        /// 获取合适的背景
        /// </summary>
        private Sprite GetAppropriateBackground()
        {
            if (characterAssets?.backgrounds == null) return null;
            
            // 根据理智状态选择背景
            if (currentCharacter.sanity < 20)
                return characterAssets.backgrounds.nightmare;
            else if (currentCharacter.sanity < 50)
                return characterAssets.backgrounds.dim;
            else
                return characterAssets.backgrounds.normal;
        }
        
        /// <summary>
        /// 更新动画
        /// </summary>
        private void UpdateAnimations()
        {
            if (!isBreathing && !isBlinking) return;
            
            // 呼吸动画
            if (isBreathing)
            {
                UpdateBreathing();
            }
            
            // 眨眼动画
            if (isBlinking)
            {
                UpdateBlinking();
            }
        }
        
        /// <summary>
        /// 更新呼吸动画
        /// </summary>
        private void UpdateBreathing()
        {
            breathingTimer += Time.deltaTime * breathingSpeed;
            float breathingScale = 1f + Mathf.Sin(breathingTimer) * breathingIntensity;
            
            if (characterContainer != null)
            {
                characterContainer.localScale = Vector3.one * breathingScale;
            }
        }
        
        /// <summary>
        /// 更新眨眼动画
        /// </summary>
        private void UpdateBlinking()
        {
            blinkTimer += Time.deltaTime;
            
            if (blinkTimer >= blinkInterval && !isBlinking)
            {
                StartCoroutine(BlinkCoroutine());
                blinkTimer = 0f;
            }
        }
        
        /// <summary>
        /// 眨眼协程
        /// </summary>
        private System.Collections.IEnumerator BlinkCoroutine()
        {
            if (eyesImage == null) yield break;
            
            var originalSprite = eyesImage.sprite;
            var stageSprites = GetStageSprites(currentCharacter.currentStage, currentCharacter.gender);
            
            if (stageSprites?.eyes?.closed != null)
            {
                eyesImage.sprite = stageSprites.eyes.closed;
                yield return new WaitForSeconds(blinkDuration);
                eyesImage.sprite = originalSprite;
            }
        }
        
        /// <summary>
        /// 更新效果
        /// </summary>
        private void UpdateEffects()
        {
            // 根据角色状态更新各种视觉效果
            UpdateEmotionBasedOnStats();
        }
        
        /// <summary>
        /// 根据属性更新情绪
        /// </summary>
        private void UpdateEmotionBasedOnStats()
        {
            if (currentCharacter == null) return;
            
            EmotionState newEmotion = DetermineEmotionFromStats();
            float newIntensity = CalculateEmotionIntensity();
            
            if (newEmotion != currentEmotion)
            {
                ChangeEmotion(newEmotion, newIntensity);
            }
            else
            {
                emotionIntensity = Mathf.Lerp(emotionIntensity, newIntensity, Time.deltaTime);
            }
        }
        
        /// <summary>
        /// 根据属性确定情绪
        /// </summary>
        private EmotionState DetermineEmotionFromStats()
        {
            if (currentCharacter.sanity < 20)
                return EmotionState.Distressed;
            else if (currentCharacter.sanity < 40)
                return EmotionState.Worried;
            else if (currentCharacter.sanity > 80)
                return EmotionState.Happy;
            else
                return EmotionState.Neutral;
        }
        
        /// <summary>
        /// 计算情绪强度
        /// </summary>
        private float CalculateEmotionIntensity()
        {
            if (currentCharacter == null) return 0f;
            
            // 基于理智值计算强度
            float sanityFactor = Mathf.Abs(currentCharacter.sanity - 50f) / 50f;
            
            // 基于最近记忆计算强度
            float memoryFactor = CalculateMemoryEmotionFactor();
            
            return Mathf.Clamp01((sanityFactor + memoryFactor) / 2f);
        }
        
        /// <summary>
        /// 计算记忆情绪因子
        /// </summary>
        private float CalculateMemoryEmotionFactor()
        {
            if (currentCharacter?.memories == null) return 0f;
            
            // 获取最近的重要记忆
            var recentMemories = currentCharacter.memories
                .Where(m => gameManager.currentWeek - m.weekNumber <= 4)
                .OrderByDescending(m => m.importance)
                .Take(5);
            
            float totalEmotionalImpact = 0f;
            int count = 0;
            
            foreach (var memory in recentMemories)
            {
                totalEmotionalImpact += AnalyzeMemoryEmotion(memory);
                count++;
            }
            
            return count > 0 ? totalEmotionalImpact / count : 0f;
        }
        
        /// <summary>
        /// 分析记忆情绪
        /// </summary>
        private float AnalyzeMemoryEmotion(MemoryEntry memory)
        {
            // 简单的关键词分析
            string text = (memory.eventTitle + " " + memory.description).ToLower();
            
            if (text.Contains("快乐") || text.Contains("成功") || text.Contains("获得"))
                return 0.8f;
            else if (text.Contains("悲伤") || text.Contains("失败") || text.Contains("失去"))
                return -0.8f;
            else if (text.Contains("恐惧") || text.Contains("危险") || text.Contains("疯狂"))
                return -0.6f;
            else
                return 0f;
        }
        
        /// <summary>
        /// 改变情绪
        /// </summary>
        public void ChangeEmotion(EmotionState newEmotion, float intensity = 0.5f)
        {
            currentEmotion = newEmotion;
            emotionIntensity = intensity;
            
            // 更新表情
            UpdateExpressionForEmotion(newEmotion, intensity);
            
            OnEmotionChanged?.Invoke(newEmotion);
        }
        
        /// <summary>
        /// 根据情绪更新表情
        /// </summary>
        private void UpdateExpressionForEmotion(EmotionState emotion, float intensity)
        {
            currentExpression = emotion switch
            {
                EmotionState.Happy => new ExpressionData
                {
                    emotion = emotion,
                    intensity = intensity,
                    eyeState = EyeState.Happy,
                    eyebrowState = EyebrowState.Raised,
                    mouthState = MouthState.Happy
                },
                EmotionState.Sad => new ExpressionData
                {
                    emotion = emotion,
                    intensity = intensity,
                    eyeState = EyeState.Sad,
                    eyebrowState = EyebrowState.Concerned,
                    mouthState = MouthState.Sad
                },
                EmotionState.Angry => new ExpressionData
                {
                    emotion = emotion,
                    intensity = intensity,
                    eyeState = EyeState.Angry,
                    eyebrowState = EyebrowState.Furrowed,
                    mouthState = MouthState.Angry
                },
                EmotionState.Surprised => new ExpressionData
                {
                    emotion = emotion,
                    intensity = intensity,
                    eyeState = EyeState.Surprised,
                    eyebrowState = EyebrowState.Raised,
                    mouthState = MouthState.Surprised
                },
                EmotionState.Mystical => new ExpressionData
                {
                    emotion = emotion,
                    intensity = intensity,
                    eyeState = EyeState.Mystical,
                    eyebrowState = EyebrowState.Normal,
                    mouthState = MouthState.Neutral
                },
                EmotionState.Distressed => new ExpressionData
                {
                    emotion = emotion,
                    intensity = intensity,
                    eyeState = EyeState.Sad,
                    eyebrowState = EyebrowState.Furrowed,
                    mouthState = MouthState.Sad
                },
                EmotionState.Worried => new ExpressionData
                {
                    emotion = emotion,
                    intensity = intensity,
                    eyeState = EyeState.Normal,
                    eyebrowState = EyebrowState.Concerned,
                    mouthState = MouthState.Neutral
                },
                _ => new ExpressionData
                {
                    emotion = EmotionState.Neutral,
                    intensity = 0.5f,
                    eyeState = EyeState.Normal,
                    eyebrowState = EyebrowState.Normal,
                    mouthState = MouthState.Neutral
                }
            };
            
            UpdateExpression();
        }
        
        /// <summary>
        /// 开始呼吸动画
        /// </summary>
        public void StartBreathing()
        {
            isBreathing = true;
        }
        
        /// <summary>
        /// 停止呼吸动画
        /// </summary>
        public void StopBreathing()
        {
            isBreathing = false;
            if (characterContainer != null)
            {
                characterContainer.localScale = Vector3.one;
            }
        }
        
        /// <summary>
        /// 开始眨眼动画
        /// </summary>
        public void StartBlinking()
        {
            isBlinking = true;
        }
        
        /// <summary>
        /// 停止眨眼动画
        /// </summary>
        public void StopBlinking()
        {
            isBlinking = false;
        }
        
        // 特殊效果方法
        private void ApplyMysticalEyeEffect()
        {
            // 实现神秘眼睛效果
        }
        
        private void ApplyMonstrousFeatures()
        {
            // 实现怪物特征
        }
        
        private void ApplyRadiantEffect()
        {
            // 实现光辉效果
        }
        
        private void ApplyEyeColorMutation(float level)
        {
            // 实现眼睛颜色变异
        }
        
        private void ApplySkinMutation(float level)
        {
            // 实现皮肤变异
        }
        
        private void ApplyFormMutation(float level)
        {
            // 实现形体变异
        }
        
        private void OnDestroy()
        {
            if (gameManager != null)
            {
                gameManager.OnCharacterChanged.RemoveListener(OnCharacterChanged);
            }
        }
    }
    
    // 数据结构
    [Serializable]
    public class ExpressionData
    {
        public EmotionState emotion;
        public float intensity;
        public EyeState eyeState;
        public EyebrowState eyebrowState;
        public MouthState mouthState;
    }
    
    [Serializable]
    public enum EmotionState
    {
        Neutral,
        Happy,
        Sad,
        Angry,
        Surprised,
        Mystical,
        Distressed,
        Worried
    }
    
    [Serializable]
    public enum EyeState
    {
        Normal,
        Happy,
        Sad,
        Angry,
        Surprised,
        Closed,
        Mystical
    }
    
    [Serializable]
    public enum EyebrowState
    {
        Normal,
        Raised,
        Furrowed,
        Concerned
    }
    
    [Serializable]
    public enum MouthState
    {
        Neutral,
        Happy,
        Sad,
        Angry,
        Surprised,
        Speaking
    }
}