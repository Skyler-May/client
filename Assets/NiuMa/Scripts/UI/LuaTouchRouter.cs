// 不依赖 EventSystem / GraphicRaycaster 的点击路由。
//
// 背景：厂商客户端（网狐框架）的 UI 层级复杂，我们的 Hall/Room 挂在
// GamePanel 下，Button + EventSystem 的点击在真机上收不到（界面能显示、点不动）。
// 这里改成自己算命中：
//   · 每帧读 Input 的鼠标/触摸按下
//   · 屏幕坐标 → RectTransformUtility.RectangleContainsScreenPoint 判断命中
//   · 命中就回调 Lua 注册的委托
// 这样与 EventSystem、GraphicRaycaster、Canvas 事件相机都无关。
//
// Lua 用法：
//   local router = CS.NiuMa.LuaTouchRouter.Install(rootGameObject)
//   router:Add(btnGameObject, function() ... end)
//   router:Clear()
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace NiuMa
{
    [LuaCallCSharp]
    public class LuaTouchRouter : MonoBehaviour
    {
        private class Entry
        {
            public RectTransform rt;
            public Action callback;
        }

        private readonly List<Entry> _entries = new List<Entry>();
        private Action<float, float> _onPress;

        /// <summary>给 root 挂一个路由组件（重复调用返回同一个）</summary>
        public static LuaTouchRouter Install(GameObject root)
        {
            if (root == null) return null;
            var r = root.GetComponent<LuaTouchRouter>();
            if (r == null) r = root.AddComponent<LuaTouchRouter>();
            return r;
        }

        /// <summary>注册一个可点区域</summary>
        public void Add(GameObject go, Action callback)
        {
            if (go == null || callback == null) return;
            var rt = go.GetComponent<RectTransform>();
            if (rt == null) return;
            _entries.Add(new Entry { rt = rt, callback = callback });
        }

        /// <summary>清空所有注册（界面重建时调用）</summary>
        public void Clear()
        {
            _entries.Clear();
        }

        /// <summary>注册“任意按下”回调（屏上诊断用：能把点击坐标显示出来）</summary>
        public void SetPressListener(Action<float, float> cb)
        {
            _onPress = cb;
        }

        private static Camera CameraFor(RectTransform rt, Canvas canvas)
        {
            if (canvas == null) return null;
            if (canvas.renderMode == RenderMode.ScreenSpaceOverlay) return null;
            return canvas.worldCamera;
        }

        private void Update()
        {
            if (_entries.Count == 0) return;

            // 只在“按下开始”那一帧触发一次：
            // 原来只要有触摸按住就会每帧触发，选牌会以帧率反复上下切换（长按疯狂跳动）。
            Vector2 pos;
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase != TouchPhase.Began) return;
                pos = touch.position;
            }
            else
            {
                if (!Input.GetMouseButtonDown(0)) return;
                pos = (Vector2)Input.mousePosition;
            }
            try { if (_onPress != null) _onPress(pos.x, pos.y); }
            catch (Exception ex) { Debug.LogError("[Touch] press listener error: " + ex.Message); }

            // 后注册的优先级高（后创建的界面在上面）
            for (int i = _entries.Count - 1; i >= 0; i--)
            {
                var e = _entries[i];
                if (e.rt == null || !e.rt.gameObject.activeInHierarchy) continue;
                var canvas = e.rt.GetComponentInParent<Canvas>();
                var cam = CameraFor(e.rt, canvas);
                if (RectTransformUtility.RectangleContainsScreenPoint(e.rt, pos, cam))
                {
                    try { e.callback(); }
                    catch (Exception ex) { Debug.LogError("[Touch] callback error: " + ex.Message); }
                    return;
                }
            }
        }
    }
}
