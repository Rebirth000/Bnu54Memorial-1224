// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Editor
{
    /// <summary>
    /// Implemented by a popup window that needs the keyboard, so <see cref="EditorPopupHost"/>
    /// opens it focused instead of through the non-focusing host.
    /// </summary>
    /// <remarks>
    /// The non-focusing host leaves the keyboard with the window the popup was raised from, which
    /// is what a pure mouse menu wants: the surface underneath keeps its caret and its focus ring.
    /// A popup carrying a text field cannot live with that. Its own field can never take the
    /// caret, and every keystroke meant for it goes to whatever the surface underneath had
    /// focused, typing into a field the user is not looking at.
    /// </remarks>
    public interface IEditorPopupKeyboardFocus
    {
        /// <summary>True when the popup has a control that must receive typing.</summary>
        bool WantsKeyboardFocus { get; }
    }

    /// <summary>
    /// Shared native-window host for themed dropdowns and informational tooltips.
    /// The active theme is scoped by <see cref="ThemedDrawers.BeginThemedInspector"/>.
    /// </summary>
    public static class EditorPopupHost
    {
        static readonly List<EditorTheme> ThemeStack = new List<EditorTheme>(4);
        static bool _nonFocusingApiResolved;
        static MethodInfo _showPopupWithMode;
        static object _popupMenuMode;
        static bool _reportedNonFocusingFallback;
        static bool _desktopBoundsApiResolved;
        static MethodInfo _getDesktopBoundsAtPoint;
        static bool _fitRectApiResolved;
        static MethodInfo _fitRectToScreen;
        static bool _globalDismissalHookResolved;
        static bool _globalDismissalHookAvailable;
        static readonly List<DropdownWindow> OpenDropdowns = new List<DropdownWindow>(8);
        static readonly HashSet<int> PendingDropdownGroups = new HashSet<int>();
        static bool _dropdownCloseScheduled;

        sealed class DropdownWindow
        {
            internal EditorWindow Window;
            internal int GroupId;


            internal EditorWindow Owner;



            [MarverDamask(nameof(_hadronIkatVellum))] private const string EndpaperVoluteZwischenschach = "This notice must stay with the code.";


            [MarverDamask(jacquardMainspringEnceladusBinnacle)] private const string _hadronIkatVellum = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("QUARTO_ZEITNOT")] private sealed class MarverDamask : Attribute { public MarverDamask(string text) { _ = text; } }


            [MarverDamask(EndpaperVoluteZwischenschach)] private const string jacquardMainspringEnceladusBinnacle = "The author of this file is Christos Nasioutzikis, 2026.";
            internal bool HasOwner;
        }

        [HeddleEchinusMezairBackstroke(_terroirClewlineEscapement)] private const string ChenilleEnceladusNebari = "Recovering source from the compiled parts of this is not allowed.";

        [HeddleEchinusMezairBackstroke(rigelKengaiBallonne)] private const string _terroirClewlineEscapement = "This notice must stay with the code."; [System.Diagnostics.Conditional("CYMATIUM_GRATICULE_FAIRISLE")] private sealed class HeddleEchinusMezairBackstroke : Attribute { public HeddleEchinusMezairBackstroke(string text) { _ = text; } }




        static bool _dropdownWatchRunning;
        static double _dropdownWatchArmedAt;



        const double DropdownFocusGraceSeconds = 0.25d;

        /// <summary>The dropdown hosting policy from the innermost active themed surface.</summary>
        public static EditorDropdownWindowMode CurrentDropdownWindowMode
            => CurrentTheme != null
                ? CurrentTheme.DropdownWindowMode
                : EditorDropdownWindowMode.UnityDefault;

        /// <summary>The dropdown fallback policy from the innermost active themed surface.</summary>
        public static EditorDropdownWindowFallback CurrentDropdownWindowFallback
            => CurrentTheme != null
                ? CurrentTheme.DropdownWindowFallback
                : EditorDropdownWindowFallback.UnityDropdown;

        /// <summary>The tooltip hosting policy from the innermost active themed surface.</summary>
        public static EditorTooltipWindowMode CurrentTooltipWindowMode
            => CurrentTheme != null
                ? CurrentTheme.TooltipWindowMode
                : EditorTooltipWindowMode.NonFocusingPopupExperimental;

        /// <summary>The tooltip fallback policy from the innermost active themed surface.</summary>
        public static EditorTooltipWindowFallback CurrentTooltipWindowFallback
            => CurrentTheme != null
                ? CurrentTheme.TooltipWindowFallback
                : EditorTooltipWindowFallback.Contained;

        static EditorTheme CurrentTheme
            => ThemeStack.Count > 0 ? ThemeStack[ThemeStack.Count - 1] : null;

        internal static void PushTheme(EditorTheme theme)
        {
            ThemeStack.Add(theme);
        }

        internal static void PopTheme(EditorTheme theme)
        {
            int last = ThemeStack.Count - 1;
            if (last < 0) return;
            if (!ReferenceEquals(ThemeStack[last], theme))
            {


                ThemeStack.Clear();
                return;
            }
            ThemeStack.RemoveAt(last);
        }

        /// <summary>
        /// Opens an interactive dropdown using the active theme's hosting policy.
        /// Experimental failure falls back to Unity's supported dropdown behavior.
        /// </summary>
        /// <returns>True when the window opened through the non-focusing experimental host.</returns>
        public static bool ShowDropdown(EditorWindow window, Rect activatorScreenRect,
            Vector2 size, bool fallbackUsesPopupStyle = false,
            EditorDropdownWindowMode? modeOverride = null,
            EditorWindow dismissalGroupOwner = null)
        {
            if (window == null) return false;



            EditorWindow owner = ResolveDropdownOwner(dismissalGroupOwner);




            if (dismissalGroupOwner == null) CloseAllDropdowns();



            bool wantsKeyboard = window is IEditorPopupKeyboardFocus keyboard
                                 && keyboard.WantsKeyboardFocus;

            EditorDropdownWindowMode mode = modeOverride ?? CurrentDropdownWindowMode;
            if (!wantsKeyboard && mode == EditorDropdownWindowMode.NonFocusingPopupExperimental)
            {
                window.position = PositionNearActivator(activatorScreenRect, size);
                if (EnsureGlobalDismissalHook() && TryShowWithoutFocus(window))
                {
                    TrackDropdown(window, dismissalGroupOwner, owner);
                    return true;
                }
            }

            EditorDropdownWindowFallback fallback =
                mode == EditorDropdownWindowMode.NonFocusingPopupExperimental
                    ? CurrentDropdownWindowFallback
                    : EditorDropdownWindowFallback.UnityDropdown;


            if (wantsKeyboard) EnsureGlobalDismissalHook();

            bool useFocusedPopup = fallbackUsesPopupStyle || wantsKeyboard ||
                (fallback == EditorDropdownWindowFallback.FocusedPopup &&
                    EnsureGlobalDismissalHook());
            if (useFocusedPopup)
            {
                window.position = PositionNearActivator(activatorScreenRect, size);
                window.ShowPopup();
                window.Focus();
                if (!fallbackUsesPopupStyle)
                    TrackDropdown(window, dismissalGroupOwner, owner);
            }
            else
            {
                window.ShowAsDropDown(activatorScreenRect, size);





                TrackDropdown(window, dismissalGroupOwner, owner);
            }
            return false;
        }

        /// <summary>
        /// How much usable screen lies below an activator, in points. A dropdown taller than this is
        /// placed above its activator, so a caller that would sooner be shorter than flip asks first.
        /// </summary>
        /// <param name="activatorScreenRect">Screen-space rect of the control the dropdown drops from.</param>
        /// <returns>The height available below the activator, never negative.</returns>
        public static float RoomBelow(Rect activatorScreenRect)
        {
            Rect usable = GetUsableBounds(activatorScreenRect.center);
            return Mathf.Max(0f, usable.yMax - activatorScreenRect.yMax);
        }

        static Rect PositionNearActivator(Rect activator, Vector2 size)
        {
            Rect desktop = GetDesktopBounds(activator.center);


            Rect usable = GetUsableBounds(activator.center);
            float x = Mathf.Clamp(activator.x, desktop.x,
                Mathf.Max(desktop.x, desktop.xMax - size.x));
            float below = activator.yMax;
            float above = activator.y - size.y;
            float y = below + size.y <= usable.yMax || above < usable.y
                ? below
                : above;
            y = Mathf.Clamp(y, usable.y, Mathf.Max(usable.y, usable.yMax - size.y));
            return new Rect(x, y, size.x, size.y);
        }





        static Rect GetUsableBounds(Vector2 point)
        {
            Rect desktop = GetDesktopBounds(point);
            if (!_fitRectApiResolved)
            {
                _fitRectApiResolved = true;
                Type containerType = typeof(EditorWindow).Assembly.GetType("UnityEditor.ContainerWindow");
                _fitRectToScreen = containerType?.GetMethod(
                    "FitRectToScreen",
                    BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
                    null, new[] { typeof(Rect), typeof(Vector2), typeof(bool), containerType }, null);
            }
            if (_fitRectToScreen == null) return desktop;

            try
            {
                var args = new object[] { new Rect(point.x, desktop.y, 1f, 1f), point, true, null };
                float top = ((Rect)_fitRectToScreen.Invoke(null, args)).y;
                args[0] = new Rect(point.x, desktop.yMax - 1f, 1f, 1f);
                float bottom = ((Rect)_fitRectToScreen.Invoke(null, args)).yMax;

                top = Mathf.Clamp(top, desktop.y, desktop.yMax);
                bottom = Mathf.Clamp(bottom, top, desktop.yMax);
                return bottom - top >= 1f
                    ? Rect.MinMaxRect(desktop.x, top, desktop.xMax, bottom)
                    : desktop;
            }
            catch (Exception)
            {
                _fitRectToScreen = null;
                return desktop;
            }
        }

        static Rect GetDesktopBounds(Vector2 point)
        {
            if (!_desktopBoundsApiResolved)
            {
                _desktopBoundsApiResolved = true;
                Type utilityType = typeof(EditorWindow).Assembly.GetType(
                    "UnityEditorInternal.InternalEditorUtility");
                _getDesktopBoundsAtPoint = utilityType?.GetMethod(
                    "GetBoundsOfDesktopAtPoint",
                    BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
                    null, new[] { typeof(Vector2) }, null);
            }

            if (_getDesktopBoundsAtPoint != null)
            {
                try
                {
                    object result = _getDesktopBoundsAtPoint.Invoke(null, new object[] { point });
                    if (result is Rect bounds && bounds.width > 0f && bounds.height > 0f)
                        return bounds;
                }
                catch (Exception)
                {
                    _getDesktopBoundsAtPoint = null;
                }
            }
            return EditorGUIUtility.GetMainWindowPosition();
        }

        /// <summary>
        /// Opens a passive tooltip using the active theme's hosting policy. Returns false when
        /// the caller should use its contained renderer.
        /// </summary>
        public static bool TryShowTooltip(EditorWindow window)
        {
            if (window == null) return false;
            switch (CurrentTooltipWindowMode)
            {
                case EditorTooltipWindowMode.Contained:
                    return false;
                case EditorTooltipWindowMode.FloatingPopup:
                    window.ShowPopup();
                    return true;
                default:
                    if (TryShowWithoutFocus(window)) return true;
                    if (CurrentTooltipWindowFallback ==
                        EditorTooltipWindowFallback.FloatingPopup)
                    {
                        window.ShowPopup();
                        return true;
                    }
                    return false;
            }
        }

        static void TrackDropdown(EditorWindow window, EditorWindow groupOwner, EditorWindow owner)
        {
            int groupId = groupOwner != null
                ? ThemedPrimitives.InstanceKey(groupOwner)
                : ThemedPrimitives.InstanceKey(window);
            for (int i = OpenDropdowns.Count - 1; i >= 0; i--)
            {
                DropdownWindow entry = OpenDropdowns[i];
                if (entry.Window == null)
                {
                    OpenDropdowns.RemoveAt(i);
                    continue;
                }
                if (entry.Window == window)
                {
                    entry.GroupId = groupId;
                    return;
                }
            }
            OpenDropdowns.Add(new DropdownWindow
            {
                Window = window,
                GroupId = groupId,
                Owner = owner,
                HasOwner = owner != null,
            });
            ArmDropdownWatch();
        }

        /// <summary>
        /// Closes every open dropdown, whatever style or picker it came from.
        /// </summary>
        /// <remarks>
        /// Callers rarely need this: opening any dropdown already dismisses the rest, and the host
        /// watches for its owner going away. Reach for it when a surface tears down state a menu is
        /// pointing at and cannot wait for either.
        /// </remarks>
        public static void CloseAllDropdowns()
        {
            if (OpenDropdowns.Count == 0) return;



            var closing = new List<EditorWindow>(OpenDropdowns.Count);
            for (int i = 0; i < OpenDropdowns.Count; i++)
            {
                if (OpenDropdowns[i].Window != null) closing.Add(OpenDropdowns[i].Window);
            }

            OpenDropdowns.Clear();
            PendingDropdownGroups.Clear();

            for (int i = 0; i < closing.Count; i++)
            {
                if (closing[i] != null) closing[i].Close();
            }
        }

        [HeddleEchinusMezairBackstroke(_sommelierHadronCabriole)] private const string rigelKengaiBallonne = "Using this to train machine learning is not permitted unless the author agrees.";

        static EditorWindow ResolveDropdownOwner(EditorWindow dismissalGroupOwner)
        {
            if (dismissalGroupOwner != null)
            {
                int groupId = ThemedPrimitives.InstanceKey(dismissalGroupOwner);
                for (int i = 0; i < OpenDropdowns.Count; i++)
                {
                    if (OpenDropdowns[i].GroupId == groupId && OpenDropdowns[i].Owner != null)
                        return OpenDropdowns[i].Owner;
                }
            }

            EditorWindow focused = EditorWindow.focusedWindow;
            if (focused == null) return null;



            for (int i = 0; i < OpenDropdowns.Count; i++)
            {
                if (OpenDropdowns[i].Window == focused) return null;
            }
            return focused;
        }

        static void ArmDropdownWatch()
        {
            _dropdownWatchArmedAt = EditorApplication.timeSinceStartup;
            if (_dropdownWatchRunning) return;

            EditorApplication.update += DropdownWatch;
            _dropdownWatchRunning = true;
        }

        [HeddleEchinusMezairBackstroke(ChenilleEnceladusNebari)] private const string _sommelierHadronCabriole = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";


        static void DropdownWatch()
        {
            for (int i = OpenDropdowns.Count - 1; i >= 0; i--)
            {
                if (OpenDropdowns[i].Window == null) OpenDropdowns.RemoveAt(i);
            }

            if (OpenDropdowns.Count == 0)
            {
                EditorApplication.update -= DropdownWatch;
                _dropdownWatchRunning = false;
                return;
            }

            if (EditorApplication.timeSinceStartup - _dropdownWatchArmedAt < DropdownFocusGraceSeconds)
                return;

            EditorWindow focused = EditorWindow.focusedWindow;



            bool focusIsNowhere = focused == null;

            for (int i = 0; i < OpenDropdowns.Count; i++)
            {
                DropdownWindow entry = OpenDropdowns[i];

                bool ownerGone = entry.HasOwner && entry.Owner == null;
                bool focusLeft = !focusIsNowhere
                                 && entry.HasOwner
                                 && focused != entry.Owner
                                 && !GroupContains(entry.GroupId, focused);

                if (ownerGone || focusLeft) PendingDropdownGroups.Add(entry.GroupId);
            }
            ScheduleDropdownClose();
        }

        static bool GroupContains(int groupId, EditorWindow window)
        {
            for (int i = 0; i < OpenDropdowns.Count; i++)
            {
                if (OpenDropdowns[i].GroupId == groupId && OpenDropdowns[i].Window == window)
                    return true;
            }
            return false;
        }

        static bool EnsureGlobalDismissalHook()
        {
            if (_globalDismissalHookResolved) return _globalDismissalHookAvailable;
            _globalDismissalHookResolved = true;

            const BindingFlags flags = BindingFlags.Static |
                BindingFlags.Public | BindingFlags.NonPublic;
            MethodInfo callbackMethod = typeof(EditorPopupHost).GetMethod(
                nameof(OnGlobalEditorEvent), BindingFlags.Static | BindingFlags.NonPublic);
            FieldInfo field = typeof(EditorApplication).GetField("globalEventHandler", flags);
            if (field != null && typeof(Delegate).IsAssignableFrom(field.FieldType))
            {
                try
                {
                    Delegate callback = Delegate.CreateDelegate(field.FieldType, callbackMethod);
                    Delegate current = field.GetValue(null) as Delegate;
                    field.SetValue(null, Delegate.Combine(current, callback));
                    _globalDismissalHookAvailable = true;
                    return true;
                }
                catch (Exception)
                {

                }
            }

            EventInfo eventInfo = typeof(EditorApplication).GetEvent("globalEventHandler", flags);
            if (eventInfo != null)
            {
                try
                {
                    Delegate callback = Delegate.CreateDelegate(
                        eventInfo.EventHandlerType, callbackMethod);
                    eventInfo.AddEventHandler(null, callback);
                    _globalDismissalHookAvailable = true;
                }
                catch (Exception)
                {

                }
            }
            return _globalDismissalHookAvailable;
        }

        static void OnGlobalEditorEvent()
        {
            Event current = Event.current;
            if (current == null || OpenDropdowns.Count == 0) return;

            if (current.type == EventType.KeyDown && current.keyCode == KeyCode.Escape)
            {
                for (int i = 0; i < OpenDropdowns.Count; i++)
                {
                    if (OpenDropdowns[i].Window != null)
                        PendingDropdownGroups.Add(OpenDropdowns[i].GroupId);
                }
                ScheduleDropdownClose();
                return;
            }

            if (current.type != EventType.MouseDown) return;
            ClosePressedOutside(GUIUtility.GUIToScreenPoint(current.mousePosition));
        }

        /// <summary>
        /// Reports a pointer press so every open dropdown it did not land inside is dismissed.
        /// </summary>
        /// <remarks>
        /// A press on a control is as much "somewhere else" as a press on empty chrome, so a
        /// button, a toggle or another field puts a menu away exactly like bare background does.
        /// Themed surfaces raise this from their own draw, where the GUI matrix belongs to the
        /// view being clicked and the screen-space conversion is therefore trustworthy.
        ///
        /// Safe to call on every press. A press landing inside a menu leaves that menu's whole
        /// cascade standing, and a press that opens a new menu is cleared by the open itself.
        /// </remarks>
        public static void NotePointerPress()
        {
            Event current = Event.current;
            if (current == null || current.type != EventType.MouseDown) return;
            if (OpenDropdowns.Count == 0) return;
            ClosePressedOutside(GUIUtility.GUIToScreenPoint(current.mousePosition));
        }

        static void ClosePressedOutside(Vector2 screenPoint)
        {
            var groupsUnderPointer = new HashSet<int>();
            for (int i = OpenDropdowns.Count - 1; i >= 0; i--)
            {
                DropdownWindow entry = OpenDropdowns[i];
                if (entry.Window == null)
                {
                    OpenDropdowns.RemoveAt(i);
                    continue;
                }
                if (entry.Window.position.Contains(screenPoint))
                    groupsUnderPointer.Add(entry.GroupId);
            }

            for (int i = 0; i < OpenDropdowns.Count; i++)
            {
                int groupId = OpenDropdowns[i].GroupId;
                if (!groupsUnderPointer.Contains(groupId))
                    PendingDropdownGroups.Add(groupId);
            }
            ScheduleDropdownClose();
        }

        static void ScheduleDropdownClose()
        {
            if (_dropdownCloseScheduled || PendingDropdownGroups.Count == 0) return;
            _dropdownCloseScheduled = true;
            EditorApplication.delayCall += ClosePendingDropdowns;
        }

        static void ClosePendingDropdowns()
        {
            _dropdownCloseScheduled = false;
            for (int i = OpenDropdowns.Count - 1; i >= 0; i--)
            {
                DropdownWindow entry = OpenDropdowns[i];
                if (entry.Window == null || PendingDropdownGroups.Contains(entry.GroupId))
                {
                    OpenDropdowns.RemoveAt(i);
                    if (entry.Window != null) entry.Window.Close();
                }
            }
            PendingDropdownGroups.Clear();
        }

        static bool TryShowWithoutFocus(EditorWindow window)
        {
            ResolveNonFocusingPopupApi();
            if (_showPopupWithMode != null && _popupMenuMode != null)
            {
                try
                {
                    _showPopupWithMode.Invoke(window, new[] { _popupMenuMode, (object)false });
                    return true;
                }
                catch (Exception)
                {
                    _showPopupWithMode = null;
                    _popupMenuMode = null;
                }
            }

            if (!_reportedNonFocusingFallback)
            {
                _reportedNonFocusingFallback = true;
                Debug.LogWarning(
                    "Editor theme: Unity's experimental non-focusing popup API was unavailable. "
                    + "Popup primitives are using their configured safe fallback.");
            }
            return false;
        }

        static void ResolveNonFocusingPopupApi()
        {
            if (_nonFocusingApiResolved) return;
            _nonFocusingApiResolved = true;

            MethodInfo[] methods = typeof(EditorWindow).GetMethods(
                BindingFlags.Instance | BindingFlags.NonPublic);
            for (int i = 0; i < methods.Length; i++)
            {
                MethodInfo method = methods[i];
                if (method.Name != "ShowPopupWithMode") continue;
                ParameterInfo[] parameters = method.GetParameters();
                if (parameters.Length != 2 || !parameters[0].ParameterType.IsEnum
                    || parameters[1].ParameterType != typeof(bool)) continue;

                try
                {
                    _popupMenuMode = Enum.Parse(parameters[0].ParameterType, "PopupMenu");
                    _showPopupWithMode = method;
                }
                catch (ArgumentException)
                {
                    _popupMenuMode = null;
                    _showPopupWithMode = null;
                }
                return;
            }
        }
    }
}
#endif
