using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DivineHeir.Core;

namespace DivineHeir.UI
{
    /// <summary>
    /// 建议项目组件 - 显示AI建议并处理应用
    /// </summary>
    public class SuggestionItem : MonoBehaviour
    {
        [Header("UI组件")]
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI reasonText;
        public TextMeshProUGUI priorityText;
        public Image typeIcon;
        public Image backgroundImage;
        public Button applyButton;
        public Button dismissButton;
        
        [Header("类型颜色")]
        public Color emergencyColor = new Color(1f, 0.3f, 0.3f);
        public Color healthColor = new Color(0.3f, 1f, 0.3f);
        public Color growthColor = new Color(0.3f, 0.3f, 1f);
        public Color resourceColor = new Color(1f, 1f, 0.3f);
        public Color advancementColor = new Color(1f, 0.6f, 0.3f);
        public Color preparationColor = new Color(0.6f, 0.3f, 1f);
        public Color longTermColor = new Color(0.7f, 0.7f, 0.7f);
        public Color pathwayColor = new Color(1f, 0.3f, 1f);
        
        private ScheduleSuggestion suggestion;
        
        // 事件
        public UnityEngine.Events.UnityEvent<ScheduleSuggestion> OnSuggestionApplied;
        public UnityEngine.Events.UnityEvent<ScheduleSuggestion> OnSuggestionDismissed;
        
        private void Awake()
        {
            SetupButtons();
        }
        
        /// <summary>
        /// 设置按钮事件
        /// </summary>
        private void SetupButtons()
        {
            if (applyButton != null)
                applyButton.onClick.AddListener(ApplySuggestion);
            
            if (dismissButton != null)
                dismissButton.onClick.AddListener(DismissSuggestion);
        }
        
        /// <summary>
        /// 设置建议数据
        /// </summary>
        public void SetSuggestion(ScheduleSuggestion suggestionData)
        {
            suggestion = suggestionData;
            UpdateDisplay();
        }
        
        /// <summary>
        /// 更新显示
        /// </summary>
        private void UpdateDisplay()
        {
            if (suggestion == null) return;
            
            // 设置标题
            if (titleText != null)
                titleText.text = suggestion.title;
            
            // 设置原因
            if (reasonText != null)
                reasonText.text = suggestion.reason;
            
            // 设置优先级
            if (priorityText != null)
            {
                float priority = suggestion.priority;
                string priorityStr = GetPriorityString(priority);
                priorityText.text = priorityStr;
                
                // 根据优先级设置颜色
                priorityText.color = GetPriorityColor(priority);
            }
            
            // 设置类型图标和颜色
            UpdateTypeDisplay();
            
            // 设置背景颜色
            UpdateBackgroundColor();
        }
        
        /// <summary>
        /// 更新类型显示
        /// </summary>
        private void UpdateTypeDisplay()
        {
            if (typeIcon != null)
            {
                // 设置图标颜色
                typeIcon.color = GetTypeColor(suggestion.type);
                
                // 这里可以设置不同的图标精灵
                // typeIcon.sprite = GetTypeSprite(suggestion.type);
            }
        }
        
        /// <summary>
        /// 更新背景颜色
        /// </summary>
        private void UpdateBackgroundColor()
        {
            if (backgroundImage != null)
            {
                Color baseColor = GetTypeColor(suggestion.type);
                baseColor.a = 0.1f; // 设置透明度
                backgroundImage.color = baseColor;
            }
        }
        
        /// <summary>
        /// 获取优先级字符串
        /// </summary>
        private string GetPriorityString(float priority)
        {
            if (priority >= 0.9f) return "极高";
            if (priority >= 0.8f) return "高";
            if (priority >= 0.7f) return "中";
            if (priority >= 0.6f) return "低";
            return "很低";
        }
        
        /// <summary>
        /// 获取优先级颜色
        /// </summary>
        private Color GetPriorityColor(float priority)
        {
            if (priority >= 0.9f) return Color.red;
            if (priority >= 0.8f) return new Color(1f, 0.5f, 0f); // 橙色
            if (priority >= 0.7f) return Color.yellow;
            if (priority >= 0.6f) return Color.green;
            return Color.gray;
        }
        
        /// <summary>
        /// 获取类型颜色
        /// </summary>
        private Color GetTypeColor(SuggestionType type)
        {
            return type switch
            {
                SuggestionType.Emergency => emergencyColor,
                SuggestionType.Health => healthColor,
                SuggestionType.Growth => growthColor,
                SuggestionType.Resource => resourceColor,
                SuggestionType.Advancement => advancementColor,
                SuggestionType.Preparation => preparationColor,
                SuggestionType.LongTerm => longTermColor,
                SuggestionType.Pathway => pathwayColor,
                _ => Color.white
            };
        }
        
        /// <summary>
        /// 获取类型图标
        /// </summary>
        private Sprite GetTypeSprite(SuggestionType type)
        {
            // 这里可以根据类型返回不同的图标
            // 需要实际的图标资源
            return null;
        }
        
        /// <summary>
        /// 应用建议
        /// </summary>
        private void ApplySuggestion()
        {
            if (suggestion != null)
            {
                OnSuggestionApplied?.Invoke(suggestion);
                
                // 播放应用音效
                PlayApplySound();
                
                // 可以添加应用动画
                PlayApplyAnimation();
            }
        }
        
        /// <summary>
        /// 忽略建议
        /// </summary>
        private void DismissSuggestion()
        {
            if (suggestion != null)
            {
                OnSuggestionDismissed?.Invoke(suggestion);
                
                // 播放忽略音效
                PlayDismissSound();
                
                // 可以添加忽略动画
                PlayDismissAnimation();
            }
        }
        
        /// <summary>
        /// 播放应用音效
        /// </summary>
        private void PlayApplySound()
        {
            // 这里可以播放音效
        }
        
        /// <summary>
        /// 播放忽略音效
        /// </summary>
        private void PlayDismissSound()
        {
            // 这里可以播放音效
        }
        
        /// <summary>
        /// 播放应用动画
        /// </summary>
        private void PlayApplyAnimation()
        {
            // 简单的缩放动画 - 使用协程替代LeanTween
            if (applyButton != null)
            {
                StartCoroutine(ScaleButtonAnimation(applyButton.transform));
            }
        }
        
        /// <summary>
        /// 播放忽略动画
        /// </summary>
        private void PlayDismissAnimation()
        {
            // 淡出动画 - 使用协程替代LeanTween
            if (backgroundImage != null)
            {
                StartCoroutine(FadeOutAnimation());
            }
        }
        
        /// <summary>
        /// 按钮缩放动画协程
        /// </summary>
        private System.Collections.IEnumerator ScaleButtonAnimation(Transform target)
        {
            Vector3 originalScale = target.localScale;
            Vector3 targetScale = originalScale * 1.1f;
            
            // 放大
            float duration = 0.1f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                target.localScale = Vector3.Lerp(originalScale, targetScale, t);
                yield return null;
            }
            
            // 缩小回原来大小
            elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                target.localScale = Vector3.Lerp(targetScale, originalScale, t);
                yield return null;
            }
            
            target.localScale = originalScale;
        }
        
        /// <summary>
        /// 淡出动画协程
        /// </summary>
        private System.Collections.IEnumerator FadeOutAnimation()
        {
            CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
            
            float duration = 0.3f;
            float elapsed = 0f;
            float startAlpha = canvasGroup.alpha;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t);
                yield return null;
            }
            
            canvasGroup.alpha = 0f;
            gameObject.SetActive(false);
        }
        
        /// <summary>
        /// 设置建议是否可应用
        /// </summary>
        public void SetApplicable(bool applicable)
        {
            if (applyButton != null)
            {
                applyButton.interactable = applicable;
                
                // 更新按钮文本
                var buttonText = applyButton.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null)
                {
                    buttonText.text = applicable ? "应用" : "无法应用";
                    buttonText.color = applicable ? Color.white : Color.gray;
                }
            }
        }
        
        /// <summary>
        /// 获取建议数据
        /// </summary>
        public ScheduleSuggestion GetSuggestion()
        {
            return suggestion;
        }
        
        /// <summary>
        /// 高亮显示
        /// </summary>
        public void Highlight(bool highlight)
        {
            if (backgroundImage != null)
            {
                Color color = backgroundImage.color;
                color.a = highlight ? 0.3f : 0.1f;
                backgroundImage.color = color;
            }
        }
        
        private void OnDestroy()
        {
            // 清理按钮事件
            if (applyButton != null)
                applyButton.onClick.RemoveListener(ApplySuggestion);
            
            if (dismissButton != null)
                dismissButton.onClick.RemoveListener(DismissSuggestion);
        }
    }
}