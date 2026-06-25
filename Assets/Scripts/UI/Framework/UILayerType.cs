namespace UI.Framework
{
    /// <summary>
    /// UI 渲染层级深度类型
    /// </summary>
    public enum UILayerType
    {
        Background, // 背景层（全屏大图、宣传Logo底图）
        Normal,     // 普通层（HUD、大菜单面板）
        PopUp,      // 弹窗层（二级确认弹窗、选择框，开启时会拦截下方交互）
        Tip,        // 提示层（如“危”、“死”、即时物品获得提示，不拦截射线）
        Loading     // 加载层（最顶层，黑屏过渡幕、进度条）
    }
}
