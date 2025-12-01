using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using DivineHeir.Core;

namespace DivineHeir.UI
{
    /// <summary>
    /// 活动按钮组件 - 显示活动信息并处理选择
    /// </summary>
    public class ActivityButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("UI组件")]
        public Button button;
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI apCostText;
        public TextMeshProUGUI goldCostText;
        public Image iconImage;
        public Image backgroundImage;
        public GameObject tooltipPanel;
        
        [Header("颜色设置")]
        public Color normalColor = Color.white;
        public Color hoverColor = new Color(0.9f, 0.9f, 1f);
        public Color unavailableColor = new Color(0.7f, 0.7f, 0.7f);
        
        private ActivityData activity;
        private bool isAvailable = true;
        private bool isHovered = false;
        
        // 事件
        public UnityEngine.Events.UnityEvent<ActivityData> OnActivitySelected;
        
        private void Awake()
        {
            if (button == null)
                button = GetComponent<Button>();
            
            if (button != null)
                button.onClick.AddListener(OnButtonClicked);
            
            if (tooltipPanel != null)
                tooltipPanel.SetActive(false);
        }
        
        /// <summary>
        /// 设置活动数据
        /// </summary>
        public void SetActivity(ActivityData activityData)
        {
            activity = activityData;
            UpdateDisplay();
            CheckAvailability();
        }
        
        /// <summary>
        /// 更新显示
        /// </summary>
        private void UpdateDisplay()
        {
            if (activity == null) return;
            
            // 设置标题
            if (titleText != null)
                titleText.text = activity.name;
            
            // 设置AP消耗
            if (apCostText != null)
                apCostText.text = $"AP: {activity.apCost}";
            
            // 设置金币消耗
            if (goldCostText != null)
            {
                if (activity.goldCost > 0)
                {
                    goldCostText.text = $"💰 {activity.goldCost}";
                    goldCostText.gameObject.SetActive(true);
                }
                else
                {
                    goldCostText.gameObject.SetActive(false);
                }
            }
            
            // 设置图标
            if (iconImage != null)
            {
                iconImage.sprite = GetActivityIcon(activity.type);
            }
            
            // 设置工具提示
            UpdateTooltip();
        }
        
        /// <summary>
        /// 检查可用性
        /// </summary>
        private void CheckAvailability()
        {
            if (activity == null) return;
            
            var gameManager = GameManager.Instance;
            if (gameManager?.character == null)
            {
                isAvailable = false;
                return;
            }
            
            var character = gameManager.character;
            
            // 检查各种条件
            isAvailable = true;
            
            // 检查年龄
            if (character.age < activity.minAge || character.age > activity.maxAge)
                isAvailable = false;
            
            // 检查属性要求
            if (character.intelligence < activity.requiredIntelligence ||
                character.magic < activity.requiredMagic ||
                character.physique < activity.requiredPhysique ||
                character.charm < activity.requiredCharm)
                isAvailable = false;
            
            // 检查金币
            if (character.gold < activity.goldCost)
                isAvailable = false;
            
            // 检查序列要求
            if (activity.requiredPathway != PathwayType.None && 
                character.currentPathway != activity.requiredPathway)
                isAvailable = false;
            
            if (character.sequenceLevel > activity.maxSequenceLevel)
                isAvailable = false;
            
            // 检查AP
            int remainingAP = character.actionPoints - gameManager.GetTotalAPCost();
            if (remainingAP < activity.apCost)
                isAvailable = false;
            
            UpdateAvailabilityDisplay();
        }
        
        /// <summary>
        /// 更新可用性显示
        /// </summary>
        private void UpdateAvailabilityDisplay()
        {
            if (button != null)
                button.interactable = isAvailable;
            
            if (backgroundImage != null)
            {
                Color targetColor = isAvailable ? 
                    (isHovered ? hoverColor : normalColor) : 
                    unavailableColor;
                backgroundImage.color = targetColor;
            }
            
            // 更新文本透明度
            var textComponents = GetComponentsInChildren<TextMeshProUGUI>();
            foreach (var text in textComponents)
            {
                var color = text.color;
                color.a = isAvailable ? 1f : 0.6f;
                text.color = color;
            }
        }
        
        /// <summary>
        /// 更新工具提示
        /// </summary>
        private void UpdateTooltip()
        {
            if (tooltipPanel == null || activity == null) return;
            
            var tooltipText = tooltipPanel.GetComponentInChildren<TextMeshProUGUI>();
            if (tooltipText != null)
            {
                string tooltip = BuildTooltipText();
                tooltipText.text = tooltip;
            }
        }
        
        /// <summary>
        /// 构建工具提示文本
        /// </summary>
        private string BuildTooltipText()
        {
            if (activity == null) return "";
            
            var tooltip = new System.Text.StringBuilder();
            
            tooltip.AppendLine($"<b>{activity.name}</b>");
            tooltip.AppendLine(activity.description);
            tooltip.AppendLine();
            
            // 消耗
            tooltip.AppendLine("<b>消耗：</b>");
            tooltip.AppendLine($"• 行动力: {activity.apCost}");
            if (activity.goldCost > 0)
                tooltip.AppendLine($"• 金币: {activity.goldCost}");
            
            // 要求
            if (HasRequirements())
            {
                tooltip.AppendLine();
                tooltip.AppendLine("<b>要求：</b>");
                
                if (activity.minAge > 0)
                    tooltip.AppendLine($"• 最小年龄: {activity.minAge / 52}岁");
                if (activity.requiredIntelligence > 0)
                    tooltip.AppendLine($"• 智力: {activity.requiredIntelligence}");
                if (activity.requiredMagic > 0)
                    tooltip.AppendLine($"• 魔力: {activity.requiredMagic}");
                if (activity.requiredPhysique > 0)
                    tooltip.AppendLine($"• 体质: {activity.requiredPhysique}");
                if (activity.requiredCharm > 0)
                    tooltip.AppendLine($"• 魅力: {activity.requiredCharm}");
                if (activity.requiredPathway != PathwayType.None)
                    tooltip.AppendLine($"• 途径: {activity.requiredPathway}");
            }
            
            // 效果
            if (HasEffects())
            {
                tooltip.AppendLine();
                tooltip.AppendLine("<b>效果：</b>");
                
                if (activity.intelligenceGain.max > 0)
                    tooltip.AppendLine($"• 智力: +{activity.intelligenceGain.min}-{activity.intelligenceGain.max}");
                if (activity.magicGain.max > 0)
                    tooltip.AppendLine($"• 魔力: +{activity.magicGain.min}-{activity.magicGain.max}");
                if (activity.physiqueGain.max > 0)
                    tooltip.AppendLine($"• 体质: +{activity.physiqueGain.min}-{activity.physiqueGain.max}");
                if (activity.charmGain.max > 0)
                    tooltip.AppendLine($"• 魅力: +{activity.charmGain.min}-{activity.charmGain.max}");
                if (activity.sanityChange.min != 0 || activity.sanityChange.max != 0)
                {
                    if (activity.sanityChange.min >= 0)
                        tooltip.AppendLine($"• 理智: +{activity.sanityChange.min}-{activity.sanityChange.max}");
                    else
                        tooltip.AppendLine($"• 理智: {activity.sanityChange.min}-{activity.sanityChange.max}");
                }
                if (activity.goldGain.max > 0)
                    tooltip.AppendLine($"• 金币: +{activity.goldGain.min}-{activity.goldGain.max}");
                
                if (activity.potionChance > 0)
                    tooltip.AppendLine($"• 魔药几率: {activity.potionChance * 100:F0}%");
            }
            
            // 可用性提示
            if (!isAvailable)
            {
                tooltip.AppendLine();
                tooltip.AppendLine("<color=red><b>当前不可用</b></color>");
                tooltip.AppendLine(GetUnavailabilityReason());
            }
            
            return tooltip.ToString();
        }
        
        /// <summary>
        /// 检查是否有要求
        /// </summary>
        private bool HasRequirements()
        {
            return activity.minAge > 0 || 
                   activity.requiredIntelligence > 0 ||
                   activity.requiredMagic > 0 ||
                   activity.requiredPhysique > 0 ||
                   activity.requiredCharm > 0 ||
                   activity.requiredPathway != PathwayType.None;
        }
        
        /// <summary>
        /// 检查是否有效果
        /// </summary>
        private bool HasEffects()
        {
            return activity.intelligenceGain.max > 0 ||
                   activity.magicGain.max > 0 ||
                   activity.physiqueGain.max > 0 ||
                   activity.charmGain.max > 0 ||
                   activity.sanityChange.min != 0 ||
                   activity.sanityChange.max != 0 ||
                   activity.goldGain.max > 0 ||
                   activity.potionChance > 0;
        }
        
        /// <summary>
        /// 获取不可用原因
        /// </summary>
        private string GetUnavailabilityReason()
        {
            if (activity == null) return "";
            
            var gameManager = GameManager.Instance;
            if (gameManager?.character == null) return "角色数据不可用";
            
            var character = gameManager.character;
            var reasons = new System.Collections.Generic.List<string>();
            
            // 检查各种条件
            if (character.age < activity.minAge)
                reasons.Add($"年龄不足（需要{activity.minAge / 52}岁）");
            if (character.age > activity.maxAge)
                reasons.Add("年龄过大");
            
            if (character.intelligence < activity.requiredIntelligence)
                reasons.Add($"智力不足（需要{activity.requiredIntelligence}）");
            if (character.magic < activity.requiredMagic)
                reasons.Add($"魔力不足（需要{activity.requiredMagic}）");
            if (character.physique < activity.requiredPhysique)
                reasons.Add($"体质不足（需要{activity.requiredPhysique}）");
            if (character.charm < activity.requiredCharm)
                reasons.Add($"魅力不足（需要{activity.requiredCharm}）");
            
            if (character.gold < activity.goldCost)
                reasons.Add($"金币不足（需要{activity.goldCost}）");
            
            if (activity.requiredPathway != PathwayType.None && 
                character.currentPathway != activity.requiredPathway)
                reasons.Add($"需要{activity.requiredPathway}途径");
            
            if (character.sequenceLevel > activity.maxSequenceLevel)
                reasons.Add($"序列等级过高（最大{activity.maxSequenceLevel}）");
            
            int remainingAP = character.actionPoints - gameManager.GetTotalAPCost();
            if (remainingAP < activity.apCost)
                reasons.Add($"行动力不足（需要{activity.apCost}，剩余{remainingAP}）");
            
            return string.Join("\n", reasons);
        }
        
        /// <summary>
        /// 获取活动图标
        /// </summary>
        private Sprite GetActivityIcon(ActivityType type)
        {
            // 这里可以根据活动类型返回对应的图标
            // 暂时返回null，需要实际的图标资源
            return null;
        }
        
        /// <summary>
        /// 按钮点击处理
        /// </summary>
        private void OnButtonClicked()
        {
            if (isAvailable && activity != null)
            {
                OnActivitySelected?.Invoke(activity);
                
                // 播放点击音效
                PlayClickSound();
            }
        }
        
        /// <summary>
        /// 播放点击音效
        /// </summary>
        private void PlayClickSound()
        {
            // 这里可以播放音效
        }
        
        // 鼠标事件处理
        public void OnPointerEnter(PointerEventData eventData)
        {
            isHovered = true;
            UpdateAvailabilityDisplay();
            
            if (tooltipPanel != null)
                tooltipPanel.SetActive(true);
        }
        
        public void OnPointerExit(PointerEventData eventData)
        {
            isHovered = false;
            UpdateAvailabilityDisplay();
            
            if (tooltipPanel != null)
                tooltipPanel.SetActive(false);
        }
        
        /// <summary>
        /// 刷新按钮状态
        /// </summary>
        public void RefreshButton()
        {
            CheckAvailability();
            UpdateDisplay();
        }
        
        private void OnDestroy()
        {
            if (button != null)
                button.onClick.RemoveListener(OnButtonClicked);
        }
    }
}