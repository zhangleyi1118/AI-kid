using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DivineHeir.Core;

namespace DivineHeir.UI
{
    /// <summary>
    /// UI管理器 - 统一管理所有UI面板和交互
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("UI面板")]
        public GameObject mainPanel;
        public GameObject characterPanel;
        public GameObject schedulePanel;
        public GameObject eventPanel;
        public GameObject dialoguePanel;
        public GameObject settingsPanel;
        
        [Header("导航按钮")]
        public Button characterButton;
        public Button scheduleButton;
        public Button memoryButton;
        public Button settingsButton;
        
        [Header("状态显示")]
        public GameObject loadingOverlay;
        public GameObject pauseOverlay;
        
        private Dictionary<UIPanel, GameObject> panelMap;
        private UIPanel currentPanel = UIPanel.Main;
        private GameManager gameManager;
        
        // 事件
        public UnityEngine.Events.UnityEvent<UIPanel> OnPanelChanged;
        
        private void Awake()
        {
            InitializePanelMap();
            SetupNavigationButtons();
        }
        
        private void Start()
        {
            gameManager = GameManager.Instance;
            
            if (gameManager != null)
            {
                gameManager.OnGameStateChanged.AddListener(OnGameStateChanged);
            }
            
            // 显示主面板
            ShowPanel(UIPanel.Main);
        }
        
        /// <summary>
        /// 初始化面板映射
        /// </summary>
        private void InitializePanelMap()
        {
            panelMap = new Dictionary<UIPanel, GameObject>
            {
                { UIPanel.Main, mainPanel },
                { UIPanel.Character, characterPanel },
                { UIPanel.Schedule, schedulePanel },
                { UIPanel.Event, eventPanel },
                { UIPanel.Dialogue, dialoguePanel },
                { UIPanel.Settings, settingsPanel }
            };
        }
        
        /// <summary>
        /// 设置导航按钮
        /// </summary>
        private void SetupNavigationButtons()
        {
            if (characterButton != null)
                characterButton.onClick.AddListener(() => ShowPanel(UIPanel.Character));
            if (scheduleButton != null)
                scheduleButton.onClick.AddListener(() => ShowPanel(UIPanel.Schedule));
            if (memoryButton != null)
                memoryButton.onClick.AddListener(() => ShowPanel(UIPanel.Memory));
            if (settingsButton != null)
                settingsButton.onClick.AddListener(() => ShowPanel(UIPanel.Settings));
        }
        
        /// <summary>
        /// 显示指定面板
        /// </summary>
        public void ShowPanel(UIPanel panel)
        {
            // 隐藏所有面板
            foreach (var kvp in panelMap)
            {
                if (kvp.Value != null)
                    kvp.Value.SetActive(false);
            }
            
            // 显示目标面板
            if (panelMap.ContainsKey(panel) && panelMap[panel] != null)
            {
                panelMap[panel].SetActive(true);
                currentPanel = panel;
                OnPanelChanged?.Invoke(panel);
                
                // 更新导航按钮状态
                UpdateNavigationButtons();
                
                Debug.Log($"切换到面板：{panel}");
            }
        }
        
        /// <summary>
        /// 更新导航按钮状态
        /// </summary>
        private void UpdateNavigationButtons()
        {
            // 这里可以添加按钮高亮逻辑
            var buttons = new Dictionary<UIPanel, Button>
            {
                { UIPanel.Character, characterButton },
                { UIPanel.Schedule, scheduleButton },
                { UIPanel.Settings, settingsButton }
            };
            
            foreach (var kvp in buttons)
            {
                if (kvp.Value != null)
                {
                    var colors = kvp.Value.colors;
                    colors.normalColor = (kvp.Key == currentPanel) ? 
                        new Color(0.8f, 0.8f, 1f) : Color.white;
                    kvp.Value.colors = colors;
                }
            }
        }
        
        /// <summary>
        /// 游戏状态改变时调用
        /// </summary>
        private void OnGameStateChanged(GameState newState)
        {
            switch (newState)
            {
                case GameState.Planning:
                    ShowPanel(UIPanel.Schedule);
                    break;
                case GameState.Executing:
                    ShowLoadingOverlay(true);
                    break;
                case GameState.Review:
                    ShowLoadingOverlay(false);
                    ShowPanel(UIPanel.Main);
                    break;
                case GameState.Event:
                    ShowPanel(UIPanel.Event);
                    break;
                case GameState.Dialogue:
                    ShowPanel(UIPanel.Dialogue);
                    break;
            }
        }
        
        /// <summary>
        /// 显示/隐藏加载覆盖层
        /// </summary>
        public void ShowLoadingOverlay(bool show)
        {
            if (loadingOverlay != null)
                loadingOverlay.SetActive(show);
        }
        
        /// <summary>
        /// 显示/隐藏暂停覆盖层
        /// </summary>
        public void ShowPauseOverlay(bool show)
        {
            if (pauseOverlay != null)
                pauseOverlay.SetActive(show);
        }
        
        /// <summary>
        /// 返回上一个面板
        /// </summary>
        public void GoBack()
        {
            // 简单的返回逻辑，可以扩展为堆栈管理
            ShowPanel(UIPanel.Main);
        }
        
        /// <summary>
        /// 切换暂停状态
        /// </summary>
        public void TogglePause()
        {
            bool isPaused = pauseOverlay != null && pauseOverlay.activeSelf;
            ShowPauseOverlay(!isPaused);
            
            // 通知时间管理器
            var timeManager = FindObjectOfType<TimeManager>();
            if (timeManager != null)
            {
                timeManager.SetTimePaused(!isPaused);
            }
        }
        
        /// <summary>
        /// 显示确认对话框
        /// </summary>
        public void ShowConfirmDialog(string message, System.Action onConfirm, System.Action onCancel = null)
        {
            // 这里可以实现一个通用的确认对话框
            Debug.Log($"确认对话框：{message}");
            onConfirm?.Invoke();
        }
        
        /// <summary>
        /// 显示信息提示
        /// </summary>
        public void ShowToast(string message, float duration = 3f)
        {
            // 这里可以实现一个Toast提示系统
            Debug.Log($"提示：{message}");
        }
        
        /// <summary>
        /// 获取当前面板
        /// </summary>
        public UIPanel GetCurrentPanel()
        {
            return currentPanel;
        }
        
        /// <summary>
        /// 检查面板是否激活
        /// </summary>
        public bool IsPanelActive(UIPanel panel)
        {
            return panelMap.ContainsKey(panel) && 
                   panelMap[panel] != null && 
                   panelMap[panel].activeSelf;
        }
        
        private void OnDestroy()
        {
            if (gameManager != null)
            {
                gameManager.OnGameStateChanged.RemoveListener(OnGameStateChanged);
            }
        }
        
        // 输入处理
        private void Update()
        {
            HandleInput();
        }
        
        /// <summary>
        /// 处理输入
        /// </summary>
        private void HandleInput()
        {
            // ESC键处理
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (currentPanel == UIPanel.Main)
                {
                    TogglePause();
                }
                else
                {
                    GoBack();
                }
            }
            
            // 快捷键
            if (Input.GetKeyDown(KeyCode.C))
                ShowPanel(UIPanel.Character);
            if (Input.GetKeyDown(KeyCode.S))
                ShowPanel(UIPanel.Schedule);
            if (Input.GetKeyDown(KeyCode.M))
                ShowPanel(UIPanel.Memory);
        }
    }
    
    public enum UIPanel
    {
        Main,       // 主面板
        Character,  // 角色面板
        Schedule,   // 日程面板
        Memory,     // 记忆面板
        Event,      // 事件面板
        Dialogue,   // 对话面板
        Settings    // 设置面板
    }
}