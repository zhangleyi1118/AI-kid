using System;
using UnityEngine;
using DivineHeir.Core;

namespace DivineHeir.Character
{
    /// <summary>
    /// 角色资源数据 - 存储所有角色相关的图像资源
    /// </summary>
    [CreateAssetMenu(fileName = "CharacterAssets", menuName = "Divine Heir/Character Assets")]
    public class CharacterAssets : ScriptableObject
    {
        [Header("容器期")]
        public StageSprites containerStage;
        
        [Header("幼年期")]
        public StageSprites childMale;
        public StageSprites childFemale;
        
        [Header("少年期")]
        public StageSprites teenMale;
        public StageSprites teenFemale;
        
        [Header("青年期")]
        public StageSprites adultMale;
        public StageSprites adultFemale;
        
        [Header("背景")]
        public BackgroundSprites backgrounds;
        
        [Header("特效")]
        public EffectSprites effects;
        
        [Header("途径特征")]
        public PathwayFeatures pathwayFeatures;
        
        [Header("异化效果")]
        public MutationEffects mutationEffects;
        
        /// <summary>
        /// 获取指定途径的视觉效果
        /// </summary>
        public PathwayVisuals GetPathwayVisuals(PathwayType pathway)
        {
            return pathway switch
            {
                PathwayType.Fool => pathwayFeatures.fool,
                PathwayType.Apprentice => pathwayFeatures.apprentice,
                PathwayType.Seer => pathwayFeatures.seer,
                PathwayType.Sleepless => pathwayFeatures.sleepless,
                PathwayType.Warrior => pathwayFeatures.warrior,
                PathwayType.Reader => pathwayFeatures.reader,
                PathwayType.Mystery => pathwayFeatures.mystery,
                PathwayType.Sailor => pathwayFeatures.sailor,
                PathwayType.Hunter => pathwayFeatures.hunter,
                PathwayType.Monster => pathwayFeatures.monster,
                PathwayType.Sun => pathwayFeatures.sun,
                PathwayType.Storm => pathwayFeatures.storm,
                _ => null
            };
        }
        
        /// <summary>
        /// 获取指定异化等级的效果
        /// </summary>
        public MutationLevel GetMutationLevel(float mutationLevel)
        {
            if (mutationLevel < 0.25f)
                return null;
            else if (mutationLevel < 0.5f)
                return mutationEffects.minor;
            else if (mutationLevel < 0.75f)
                return mutationEffects.moderate;
            else if (mutationLevel < 0.9f)
                return mutationEffects.severe;
            else
                return mutationEffects.extreme;
        }
        
        /// <summary>
        /// 获取季节背景
        /// </summary>
        public Sprite GetSeasonalBackground(Season season)
        {
            return season switch
            {
                Season.Spring => backgrounds.spring,
                Season.Summer => backgrounds.summer,
                Season.Autumn => backgrounds.autumn,
                Season.Winter => backgrounds.winter,
                _ => backgrounds.normal
            };
        }
        
        /// <summary>
        /// 验证资源完整性
        /// </summary>
        [ContextMenu("Validate Assets")]
        public void ValidateAssets()
        {
            int missingAssets = 0;
            
            // 检查基础立绘
            if (containerStage.baseBody == null) missingAssets++;
            if (childMale.baseBody == null) missingAssets++;
            if (childFemale.baseBody == null) missingAssets++;
            if (teenMale.baseBody == null) missingAssets++;
            if (teenFemale.baseBody == null) missingAssets++;
            if (adultMale.baseBody == null) missingAssets++;
            if (adultFemale.baseBody == null) missingAssets++;
            
            // 检查表情组件
            missingAssets += ValidateExpressionSprites(containerStage);
            missingAssets += ValidateExpressionSprites(childMale);
            missingAssets += ValidateExpressionSprites(childFemale);
            missingAssets += ValidateExpressionSprites(teenMale);
            missingAssets += ValidateExpressionSprites(teenFemale);
            missingAssets += ValidateExpressionSprites(adultMale);
            missingAssets += ValidateExpressionSprites(adultFemale);
            
            // 检查背景
            if (backgrounds.normal == null) missingAssets++;
            if (backgrounds.dim == null) missingAssets++;
            if (backgrounds.nightmare == null) missingAssets++;
            
            if (missingAssets > 0)
            {
                Debug.LogWarning($"角色资源验证完成，发现 {missingAssets} 个缺失的资源");
            }
            else
            {
                Debug.Log("角色资源验证完成，所有必需资源都已配置");
            }
        }
        
        /// <summary>
        /// 验证表情精灵
        /// </summary>
        private int ValidateExpressionSprites(StageSprites stage)
        {
            int missing = 0;
            
            if (stage.eyes.normal == null) missing++;
            if (stage.eyes.happy == null) missing++;
            if (stage.eyes.sad == null) missing++;
            if (stage.eyes.closed == null) missing++;
            
            if (stage.eyebrows.normal == null) missing++;
            if (stage.eyebrows.raised == null) missing++;
            if (stage.eyebrows.furrowed == null) missing++;
            
            if (stage.mouth.neutral == null) missing++;
            if (stage.mouth.happy == null) missing++;
            if (stage.mouth.sad == null) missing++;
            
            return missing;
        }
    }
    
    [Serializable]
    public class StageSprites
    {
        [Header("基础立绘")]
        public Sprite baseBody;
        
        [Header("表情组件")]
        public EyeSprites eyes;
        public EyebrowSprites eyebrows;
        public MouthSprites mouth;
        
        [Header("服装")]
        public ClothingSprites clothing;
        
        [Header("配饰")]
        public AccessorySprites accessories;
    }
    
    [Serializable]
    public class EyeSprites
    {
        public Sprite normal;
        public Sprite happy;
        public Sprite sad;
        public Sprite angry;
        public Sprite surprised;
        public Sprite closed;
        public Sprite mystical;
        public Sprite glowing;
        public Sprite heterochromia; // 异色瞳
    }
    
    [Serializable]
    public class EyebrowSprites
    {
        public Sprite normal;
        public Sprite raised;
        public Sprite furrowed;
        public Sprite concerned;
        public Sprite asymmetric; // 不对称眉毛
    }
    
    [Serializable]
    public class MouthSprites
    {
        public Sprite neutral;
        public Sprite happy;
        public Sprite sad;
        public Sprite angry;
        public Sprite surprised;
        public Sprite speaking;
        public Sprite smirk;
        public Sprite whisper;
    }
    
    [Serializable]
    public class ClothingSprites
    {
        [Header("日常服装")]
        public Sprite casual;
        public Sprite formal;
        public Sprite sleepwear;
        
        [Header("特殊服装")]
        public Sprite ritual; // 仪式服装
        public Sprite mystical; // 神秘学者服装
        public Sprite noble; // 贵族服装
    }
    
    [Serializable]
    public class AccessorySprites
    {
        [Header("头部配饰")]
        public Sprite[] hats;
        public Sprite[] headbands;
        public Sprite[] crowns;
        
        [Header("颈部配饰")]
        public Sprite[] necklaces;
        public Sprite[] pendants;
        public Sprite[] chokers;
        
        [Header("手部配饰")]
        public Sprite[] rings;
        public Sprite[] gloves;
        public Sprite[] bracelets;
        
        [Header("神秘配饰")]
        public Sprite[] mysticalSymbols;
        public Sprite[] runicTattoos;
        public Sprite[] auras;
    }
    
    [Serializable]
    public class BackgroundSprites
    {
        [Header("基础背景")]
        public Sprite normal; // 正常房间
        public Sprite dim; // 昏暗房间
        public Sprite nightmare; // 噩梦场景
        
        [Header("特殊背景")]
        public Sprite library; // 图书馆
        public Sprite laboratory; // 实验室
        public Sprite ritual_room; // 仪式房间
        public Sprite void_space; // 虚空空间
        
        [Header("季节背景")]
        public Sprite spring;
        public Sprite summer;
        public Sprite autumn;
        public Sprite winter;
    }
    
    [Serializable]
    public class EffectSprites
    {
        [Header("情绪效果")]
        public Sprite[] happinessParticles;
        public Sprite[] sadnessParticles;
        public Sprite[] angerParticles;
        public Sprite[] mysticalParticles;
        
        [Header("状态效果")]
        public Sprite[] sanityOverlays;
        public Sprite[] powerAuras;
        public Sprite[] corruptionEffects;
        
        [Header("动画效果")]
        public Sprite[] blinkFrames;
        public Sprite[] breathingFrames;
        public Sprite[] speakingFrames;
    }
    
    [Serializable]
    public class PathwayFeatures
    {
        [Header("愚者途径")]
        public PathwayVisuals fool;
        
        [Header("学徒途径")]
        public PathwayVisuals apprentice;
        
        [Header("占卜家途径")]
        public PathwayVisuals seer;
        
        [Header("不眠者途径")]
        public PathwayVisuals sleepless;
        
        [Header("战士途径")]
        public PathwayVisuals warrior;
        
        [Header("读者途径")]
        public PathwayVisuals reader;
        
        [Header("神秘学家途径")]
        public PathwayVisuals mystery;
        
        [Header("水手途径")]
        public PathwayVisuals sailor;
        
        [Header("猎人途径")]
        public PathwayVisuals hunter;
        
        [Header("怪物途径")]
        public PathwayVisuals monster;
        
        [Header("太阳途径")]
        public PathwayVisuals sun;
        
        [Header("风暴途径")]
        public PathwayVisuals storm;
    }
    
    [Serializable]
    public class PathwayVisuals
    {
        [Header("眼睛效果")]
        public Sprite[] specialEyes;
        public Color eyeGlowColor;
        
        [Header("光环效果")]
        public Sprite[] auraEffects;
        public Color auraColor;
        
        [Header("符号标记")]
        public Sprite[] pathwaySymbols;
        public Sprite[] sequenceMarks;
        
        [Header("特殊特征")]
        public Sprite[] uniqueFeatures;
        public Material[] specialMaterials;
    }
    
    [Serializable]
    public class MutationEffects
    {
        [Header("轻微异化")]
        public MutationLevel minor;
        
        [Header("中度异化")]
        public MutationLevel moderate;
        
        [Header("重度异化")]
        public MutationLevel severe;
        
        [Header("极度异化")]
        public MutationLevel extreme;
    }
    
    [Serializable]
    public class MutationLevel
    {
        [Header("皮肤变化")]
        public Sprite[] skinTextures;
        public Color[] skinColors;
        
        [Header("眼睛变化")]
        public Sprite[] mutatedEyes;
        public Color[] eyeColors;
        
        [Header("形体变化")]
        public Sprite[] bodyModifications;
        
        [Header("附加特征")]
        public Sprite[] additionalFeatures; // 触手、翅膀、角等
        
        [Header("扭曲效果")]
        public Material[] distortionMaterials;
        public Sprite[] corruptionOverlays;
    }
}