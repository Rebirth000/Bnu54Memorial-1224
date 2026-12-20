// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.










#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{

    internal enum ListChrome
    {

        Header,


        Footer,
    }


    internal enum ListHeaderMode
    {

        None,


        Foldout,
    }








    internal sealed class ThemedReorderableList
    {
        readonly ReorderableList _list;
        readonly SerializedProperty _arrayProp;
        readonly IList _items;
        readonly Type _itemsElementType;
        readonly Func<object> _createItem;
        readonly Action _itemsChanged;
        readonly FieldTier _tier;
        readonly bool _allowAddRemove;
        readonly bool _allowAdd;
        readonly bool _allowRemove;
        readonly bool _allowReorder;
        readonly int _minCount;
        readonly bool _compositeElements;
        readonly ListChrome _chrome;
        readonly SelectionState _selectionState;
        readonly Func<SerializedProperty, string> _compositeLabel;
        readonly Action<int> _removeRequested;
        readonly Func<int, bool> _removeAllowed;
        readonly bool _reserveRemoveSpaceForAllRows;
        readonly bool _themedEnumElements;
        Dictionary<string, ThemedReorderableList> _nested;
        string _externalHeaderLabel;
        static readonly MethodInfo InvalidateCacheMethod = typeof(ReorderableList).GetMethod(
            "InvalidateCache", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        float _lastElementRowSpacingTop = float.NaN;
        float _lastElementRowSpacingBottom = float.NaN;
        float _lastFieldRowHeightTokens = float.NaN;
        bool _itemsExpanded = true;
        string _arrayFoldKey;
        readonly List<string> _elementFoldKeys = new List<string>();

        sealed class SelectionState
        {
            public ThemedReorderableList Owner;
        }



















        public ThemedReorderableList(
            SerializedObject serializedObject,
            SerializedProperty arrayProp,
            string title,
            FieldTier tier,
            bool allowAddRemove = true,
            int minCount = 0,
            bool compositeElements = false,
            ListChrome chrome = ListChrome.Header,
            Func<SerializedProperty, string> compositeLabel = null,
            bool allowReorder = true,
            bool allowRemove = true,
            bool allowAdd = true,
            Func<int, bool> removeAllowed = null,
            bool reserveRemoveSpaceForAllRows = false,
            bool themedEnumElements = false)
            : this(serializedObject, arrayProp, title, tier, allowAddRemove, minCount,
                compositeElements, chrome, new SelectionState(), compositeLabel,
                allowReorder, allowRemove, allowAdd, removeRequested: null,
                removeAllowed: removeAllowed,
                reserveRemoveSpaceForAllRows: reserveRemoveSpaceForAllRows,
                themedEnumElements: themedEnumElements)
        {
        }






















        public ThemedReorderableList(
            IList items,
            Type elementType,
            string title,
            FieldTier tier,
            Func<object> createItem,
            Action itemsChanged,
            bool allowAddRemove = true,
            int minCount = 0,
            ListChrome chrome = ListChrome.Header,
            bool allowReorder = true,
            bool allowRemove = true,
            Action<int> removeRequested = null,
            bool allowAdd = true,
            Func<int, bool> removeAllowed = null,
            bool reserveRemoveSpaceForAllRows = false)
        {
            _items = items ?? throw new ArgumentNullException(nameof(items));
            _itemsElementType = elementType ?? throw new ArgumentNullException(nameof(elementType));
            _createItem = createItem;
            _itemsChanged = itemsChanged;
            _tier = tier;
            _allowAddRemove = allowAddRemove;
            _allowAdd = allowAddRemove && allowAdd;
            _allowRemove = allowRemove;
            _allowReorder = allowReorder;
            _removeRequested = removeRequested;
            _removeAllowed = removeAllowed;
            _reserveRemoveSpaceForAllRows = reserveRemoveSpaceForAllRows;
            _themedEnumElements = false;
            _minCount = Mathf.Max(0, minCount);
            _compositeElements = false;
            _chrome = chrome;
            _selectionState = new SelectionState();
            Title = title;

            _list = new ReorderableList(items, elementType,
                draggable: _allowReorder,
                displayHeader: false,
                displayAddButton: false,
                displayRemoveButton: false)
            {
                headerHeight = 0f,
                footerHeight = 0f,
                elementHeightCallback = DefaultElementHeight,
                drawElementCallback = DefaultDrawElement,
                drawElementBackgroundCallback = DrawThemedElementBackground,
            };
            _list.onReorderCallback = _ => NotifyItemsChanged();
            _list.showDefaultBackground = false;
        }

        ThemedReorderableList(
            SerializedObject serializedObject,
            SerializedProperty arrayProp,
            string title,
            FieldTier tier,
            bool allowAddRemove,
            int minCount,
            bool compositeElements,
            ListChrome chrome,
            SelectionState selectionState,
            Func<SerializedProperty, string> compositeLabel,
            bool allowReorder,
            bool allowRemove,
            bool allowAdd,
            Action<int> removeRequested,
            Func<int, bool> removeAllowed,
            bool reserveRemoveSpaceForAllRows,
            bool themedEnumElements)
        {
            if (serializedObject == null) throw new ArgumentNullException(nameof(serializedObject));
            if (arrayProp == null) throw new ArgumentNullException(nameof(arrayProp));
            if (!arrayProp.isArray)
                throw new ArgumentException("Property is not an array.", nameof(arrayProp));

            _arrayProp = arrayProp;
            _tier = tier;
            _allowAddRemove = allowAddRemove;
            _allowAdd = allowAddRemove && allowAdd;
            _allowRemove = allowRemove;
            _allowReorder = allowReorder;
            _minCount = Mathf.Max(0, minCount);
            _compositeElements = compositeElements;
            _chrome = chrome;
            _selectionState = selectionState;
            _compositeLabel = compositeLabel;
            _removeRequested = removeRequested;
            _removeAllowed = removeAllowed;
            _reserveRemoveSpaceForAllRows = reserveRemoveSpaceForAllRows;
            _themedEnumElements = themedEnumElements;
            Title = title;

            _list = new ReorderableList(serializedObject, arrayProp,
                draggable: _allowReorder,
                displayHeader: false,
                displayAddButton: false,
                displayRemoveButton: false)
            {
                headerHeight = 0f,
                footerHeight = 0f,
                elementHeightCallback = DefaultElementHeight,
                drawElementCallback = DefaultDrawElement,
                drawElementBackgroundCallback = DrawThemedElementBackground,
            };
            _list.showDefaultBackground = false;
        }


        public ReorderableList Inner => _list;


        public string Title { get; set; }


        public static float ElementHeightWithPadding(float contentHeight)
            => FaceCueEditorDrawers.ListElementHeight(contentHeight);


        public static Rect InsetElementContent(Rect rect)
            => FaceCueEditorDrawers.ListElementContentRect(rect);









        public Rect PrepareElementContent(Rect rowRect, int index, float contentHeight)
        {
            Rect contentRect = InsetElementContent(rowRect);
            contentRect.height = contentHeight;
            return DrawRowRemoveButton(rowRect, contentRect, index);
        }

        bool ShowFooter    => _allowAdd && _chrome == ListChrome.Footer;
        bool ShowHeaderAdd => _allowAdd && _chrome == ListChrome.Header;
        bool ShowRowRemove => _allowRemove && _chrome == ListChrome.Header;
        bool IsSerialized => _arrayProp != null;
        int ItemCount => IsSerialized ? _arrayProp.arraySize : _items.Count;



        bool IsExpanded
        {
            get
            {
                if (!IsSerialized) return _itemsExpanded;
                string key = ArrayFoldKey;
                return key != null ? FaceCueSectionState.GetFold(key, _arrayProp.isExpanded) : _arrayProp.isExpanded;
            }
            set
            {
                if (!IsSerialized)
                {
                    _itemsExpanded = value;
                    return;
                }
                string key = ArrayFoldKey;
                if (key != null) FaceCueSectionState.SetFold(key, value);
                if (_arrayProp.isExpanded != value) _arrayProp.isExpanded = value;
            }
        }

        string ArrayFoldKey => _arrayFoldKey ??= FoldKey(_arrayProp);


        static string FoldKey(SerializedProperty prop)
        {
            var owner = prop.serializedObject.targetObject;
            return owner != null ? "FaceCueList." + owner.GetInstanceKey() + "." + prop.propertyPath : null;
        }


        string ElementFoldKey(int idx)
        {
            string arrayKey = ArrayFoldKey;
            if (arrayKey == null) return null;
            while (_elementFoldKeys.Count <= idx)
                _elementFoldKeys.Add(arrayKey + ".Array.data[" + _elementFoldKeys.Count + "]");
            return _elementFoldKeys[idx];
        }

        bool ElementExpanded(SerializedProperty elem, int idx)
        {
            string key = ElementFoldKey(idx);
            return key != null ? FaceCueSectionState.GetFold(key, elem.isExpanded) : elem.isExpanded;
        }

        void SetElementExpanded(SerializedProperty elem, int idx, bool expanded)
        {
            string key = ElementFoldKey(idx);
            if (key != null) FaceCueSectionState.SetFold(key, expanded);
            if (elem.isExpanded != expanded) elem.isExpanded = expanded;
        }



        static readonly GUIContent _addContent    = new GUIContent(string.Empty, "Add element");
        static readonly GUIContent _removeContent = new GUIContent(string.Empty, "Remove element");
        readonly GUIContent _titleTooltipContent = new GUIContent();

        void GlyphButton(Rect rect, GUIContent content, string iconStem, string glyph,
            Action onClick, ListButtonStyle style, float size)
        {
            if (style == ListButtonStyle.Bare)
            {




                FaceCueEditorDrawers.BareButton(rect, GUIContent.none, onClick, size);
                string bareIconStem = iconStem == "x" ? "x_thin"
                    : (iconStem == "plus" ? "plus_thin" : iconStem);
                FaceCueEditorDrawers.DrawIconOrGlyph(rect, bareIconStem, glyph,
                    FaceCueEditorDrawers.BareButtonIconColorFor(rect), inset: 3f);
                return;
            }

            FaceCueEditorDrawers.SquareButton(rect, content, onClick,
                overrideSize: size);
            FaceCueEditorDrawers.DrawIconOrGlyph(rect, iconStem, glyph,
                FaceCueEditorDrawers.ButtonLabelColor, inset: 3f);
        }


        Rect TrailingButtonRect(Rect row)
        {
            float size = Mathf.Min(Mathf.Max(1f, FaceCueEditorDrawers.ListAddButtonSize), row.height);
            return new Rect(row.xMax - size, row.y + (row.height - size) * 0.5f, size, size);
        }






        public void DoLayoutList()
            => DoLayoutList(nestedBox: false);


        public void DoLayoutList(bool nestedBox)
        {
            if (!FaceCueTierState.ShouldRender(_tier)) return;
            DrawLayoutListBox(() => DrawLayoutContents(nestedBox), nestedBox);
        }


        public void DoLayoutList(string title, ref bool expanded,
            bool nestedBox = false, bool nestedTitle = true)
        {
            if (!FaceCueTierState.ShouldRender(_tier)) return;

            bool localExpanded = expanded;
            DrawLayoutListBox(() =>
            {
                float headerHeight = FaceCueEditorDrawers.ListTitleHeight(null,
                    localExpanded, foldable: true, withLine: false,
                    nested: nestedTitle);
                Rect headerRow = GUILayoutUtility.GetRect(0f, headerHeight, GUILayout.ExpandWidth(true));
                DrawFoldableHeaderInRow(headerRow, title, ref localExpanded,
                    withLine: false, nested: nestedTitle, boxNested: nestedBox);
                if (!localExpanded) return;

                GUILayout.Space(FaceCueEditorDrawers.ListTitleRowsSpacing);
                DrawLayoutRowsAndFooter();
            }, nestedBox);
            expanded = localExpanded;
        }

        void DrawLayoutContents(bool nestedBox)
        {
            bool hasHeader = !string.IsNullOrEmpty(Title);
            DrawThemedHeader(nestedBox);
            if (hasHeader) GUILayout.Space(FaceCueEditorDrawers.ListTitleRowsSpacing);
            DrawLayoutRowsAndFooter();
        }

        void DrawLayoutRowsAndFooter()
        {


            EnsureElementHeightCache();
            Rect rowsRect = GUILayoutUtility.GetRect(0f, _list.GetHeight(), GUILayout.ExpandWidth(true));
            DrawRows(rowsRect);
            if (ShowFooter) DrawThemedFooter();
        }





        public float GetHeight()
        {
            if (!FaceCueTierState.ShouldRender(_tier)) return 0f;

            return FaceCueEditorDrawers.ListBoxHeight(GetContentHeight(), nested: true);
        }

        float GetContentHeight()
        {
            if (!FaceCueTierState.ShouldRender(_tier)) return 0f;

            EnsureElementHeightCache();

            bool hasHeader = !string.IsNullOrEmpty(Title);
            float h = hasHeader
                ? FaceCueEditorDrawers.ListTitleHeight(null,
                    IsExpanded, foldable: true, withLine: false,
                    nested: true)
                : 0f;

            if (hasHeader && !IsExpanded) return h;

            if (hasHeader) h += FaceCueEditorDrawers.ListTitleRowsSpacing;
            h += _list.GetHeight();
            if (ShowFooter) h += FooterHeight;
            return h;
        }












        public void DoList(Rect rect)
        {
            if (!FaceCueTierState.ShouldRender(_tier)) return;

            float contentHeight = GetContentHeight();
            if (!FaceCueEditorDrawers.ListTierStripeInsideBox)
                rect.xMin += FaceCueEditorDrawers.ListOutsideBoxStartOffset;
            FaceCueEditorDrawers.ListBox(rect, contentHeight, DrawListContents, nested: true,
                overlay: FaceCueEditorDrawers.ListTierStripeExtendVertical ? DrawExtendedTierStripe : null);
        }








        public void DoList(Rect rect, string title, ref bool expanded,
            ListHeaderMode headerMode = ListHeaderMode.Foldout,
            bool nestedBox = true, bool nestedTitle = true)
        {
            if (!FaceCueTierState.ShouldRender(_tier)) return;

            bool localExpanded = expanded;
            float contentHeight = GetContentHeight(title, localExpanded, headerMode, nestedTitle);





            if (!FaceCueEditorDrawers.ListTierStripeInsideBox)
                rect.xMin += FaceCueEditorDrawers.ListOutsideBoxStartOffset;
            FaceCueEditorDrawers.ListBox(rect, contentHeight,
                inner => DrawListContents(inner, title, ref localExpanded,
                    headerMode, nestedTitle),
                nested: nestedBox,
                overlay: FaceCueEditorDrawers.ListTierStripeExtendVertical
                    ? DrawExtendedTierStripe
                    : null);
            expanded = localExpanded;
        }


        public float GetHeight(string title, bool expanded,
            ListHeaderMode headerMode = ListHeaderMode.Foldout,
            bool nestedBox = true, bool nestedTitle = true)
        {
            if (!FaceCueTierState.ShouldRender(_tier)) return 0f;
            return FaceCueEditorDrawers.ListBoxHeight(
                GetContentHeight(title, expanded, headerMode, nestedTitle),
                nested: nestedBox);
        }

        float GetContentHeight(string title, bool expanded,
            ListHeaderMode headerMode, bool nestedTitle)
        {
            bool hasHeader = headerMode != ListHeaderMode.None
                && !string.IsNullOrEmpty(title);
            float h = hasHeader
                ? FaceCueEditorDrawers.ListTitleHeight(null, expanded,
                    foldable: headerMode == ListHeaderMode.Foldout,
                    withLine: false, nested: nestedTitle)
                : 0f;
            if (hasHeader && !expanded) return h;
            if (hasHeader) h += FaceCueEditorDrawers.ListTitleRowsSpacing;
            EnsureElementHeightCache();
            h += _list.GetHeight();
            if (ShowFooter) h += FooterHeight;
            return h;
        }

        void DrawLayoutListBox(Action body, bool nestedBox)
        {
            Action<Rect> overlay = FaceCueEditorDrawers.ListTierStripeExtendVertical
                ? DrawExtendedTierStripe
                : null;

            if (FaceCueEditorDrawers.ListTierStripeInsideBox)
            {
                FaceCueEditorDrawers.ListBox(body, nested: nestedBox, overlay: overlay);
                return;
            }


            GUILayout.BeginHorizontal();
            GUILayout.Space(FaceCueEditorDrawers.ListOutsideBoxStartOffset);
            GUILayout.BeginVertical();
            FaceCueEditorDrawers.ListBox(body, nested: nestedBox, overlay: overlay);
            GUILayout.EndVertical();
            GUILayout.EndHorizontal();
        }

        void DrawListContents(Rect rect)
        {
            if (!FaceCueTierState.ShouldRender(_tier)) return;

            EnsureElementHeightCache();

            if (!string.IsNullOrEmpty(Title))
            {
                float headerHeight = FaceCueEditorDrawers.ListTitleHeight(null,
                    IsExpanded, foldable: true, withLine: false,
                    nested: true);
                var headerRect = new Rect(rect.x, rect.y, rect.width, headerHeight);
                bool expanded = IsExpanded;
                DrawFoldableHeaderInRow(headerRect, Title, ref expanded,
                    withLine: false, nested: true, boxNested: true);
                IsExpanded = expanded;

                rect.yMin += headerHeight;
                if (!IsExpanded) return;
                rect.yMin += FaceCueEditorDrawers.ListTitleRowsSpacing;
            }

            float listH = _list.GetHeight();
            DrawRows(new Rect(rect.x, rect.y, rect.width, listH));
            rect.yMin += listH;

            if (ShowFooter)
                DrawThemedFooter(new Rect(rect.x, rect.y, rect.width, FooterHeight));
        }

        void DrawListContents(Rect rect, string title, ref bool expanded,
            ListHeaderMode headerMode, bool nestedTitle)
        {
            if (!FaceCueTierState.ShouldRender(_tier)) return;

            EnsureElementHeightCache();
            bool hasHeader = headerMode != ListHeaderMode.None
                && !string.IsNullOrEmpty(title);
            if (hasHeader)
            {
                float headerHeight = FaceCueEditorDrawers.ListTitleHeight(null,
                    expanded, foldable: headerMode == ListHeaderMode.Foldout,
                    withLine: false, nested: nestedTitle);
                var headerRect = new Rect(rect.x, rect.y, rect.width, headerHeight);
                if (headerMode == ListHeaderMode.Foldout)
                    DrawFoldableHeaderInRow(headerRect, title, ref expanded,
                        withLine: false, nested: nestedTitle, boxNested: true);
                else
                {
                    DrawTierStripe(headerRect, boxNested: true);
                    FaceCueEditorDrawers.ListTitle(headerRect, title,
                        ItemCountSubtitle(), withLine: false, nested: nestedTitle);
                    TooltipOverTitle(headerRect);
                    DrawAddButtonInRow(headerRect);
                }

                rect.yMin += headerHeight;
                if (!expanded) return;
                rect.yMin += FaceCueEditorDrawers.ListTitleRowsSpacing;
            }

            float listH = _list.GetHeight();
            DrawRows(new Rect(rect.x, rect.y, rect.width, listH));
            rect.yMin += listH;
            if (ShowFooter)
                DrawThemedFooter(new Rect(rect.x, rect.y, rect.width, FooterHeight));
        }




        void EnsureElementHeightCache()
        {
            float top = Mathf.Max(0f, FaceCueEditorDrawers.ListElementRowSpacingTop)
                + Mathf.Max(0f, FaceCueEditorDrawers.ListElementContentTopPadding);
            float bottom = Mathf.Max(0f, FaceCueEditorDrawers.ListElementRowSpacingBottom)
                + Mathf.Max(0f, FaceCueEditorDrawers.ListElementContentBottomPadding);
            float fieldRowHeightTokens = FaceCueEditorDrawers.FieldHeightPadding
                + FaceCueEditorDrawers.RowVerticalPadding * 2f;
            if (Mathf.Approximately(top, _lastElementRowSpacingTop)
                && Mathf.Approximately(bottom, _lastElementRowSpacingBottom)
                && Mathf.Approximately(fieldRowHeightTokens, _lastFieldRowHeightTokens)) return;

            _lastElementRowSpacingTop = top;
            _lastElementRowSpacingBottom = bottom;
            _lastFieldRowHeightTokens = fieldRowHeightTokens;
            InvalidateCacheMethod?.Invoke(_list, null);
        }



        Type _elementType;
        bool _elementTypeResolved;
        int _dragSeam = -1;
        int _pendingRemove = -1;
        readonly List<Rect> _rowRects = new List<Rect>();
        static readonly List<UnityEngine.Object> _dropBuffer = new List<UnityEngine.Object>();




        void DrawRows(Rect rowsRect)
        {
            DrawListSurface(rowsRect);
            HandleMultiDrop(rowsRect);
            CaptureSelection(rowsRect);
            _list.DoList(rowsRect);
            DrawCenteredReorderGrips();
            DrawElementSeparators(rowsRect);
            DrawListAccents(rowsRect);


            HandleContextMenu(rowsRect);
            HandleDragAndDrop(rowsRect);
            DrawSeamIndicator(rowsRect);
            ApplyPendingRemove();
        }

        static void DrawListSurface(Rect rowsRect)
        {
            FaceCueEditorDrawers.DrawListRowsSurface(rowsRect);
        }

        static void DrawListAccents(Rect rowsRect)
        {
            FaceCueEditorDrawers.DrawListRowsAccents(rowsRect);
        }

        void DrawElementSeparators(Rect rowsRect)
        {
            if (Event.current.type != EventType.Repaint) return;

            int count = RecordedRowCount();
            for (int i = 0; i < count; i++)
            {
                Rect current = ElementTrayRect(_rowRects[i]);
                if (current.height <= 0f) continue;

                float nextY = float.PositiveInfinity;
                for (int j = 0; j < count; j++)
                {
                    Rect candidate = ElementTrayRect(_rowRects[j]);
                    if (candidate.height <= 0f || candidate.y <= current.y) continue;
                    if (candidate.y < nextY) nextY = candidate.y;
                }

                if (float.IsPositiveInfinity(nextY)) continue;
                float centerY = (current.yMax + nextY) * 0.5f;
                FaceCueEditorDrawers.DrawListElementSeparator(rowsRect, centerY);
            }
        }





        void HandleContextMenu(Rect hitRect)
        {
            Event e = Event.current;
            if (e.type != EventType.ContextClick) return;
            if (!hitRect.Contains(e.mousePosition)) return;

            int row = RowIndexAt(e.mousePosition);
            if (row >= 0) ClaimSelection(row);
            else ClaimListOwnership();

            var items = new List<RigSetupTextDropdown.Item>(6);
            string listName = ListMenuName();

            if (SupportsClipboard)
            {

                if (row >= 0)
                {
                    SerializedProperty elem = _arrayProp.GetArrayElementAtIndex(row);
                    string elemName = ElementMenuName(elem);
                    int clicked = row;
                    AddMenuPick(items, MenuLabel("Copy Element", elemName),
                        EditorPropertyContextMenu.CanCopyProperty(elem), () => CopyElement(clicked));



                    bool canPasteElem = EditorPropertyContextMenu.CanPasteProperty(elem);
                    AddMenuPick(items,
                        PasteLabel("Paste Element",
                            canPasteElem ? EditorPropertyContextMenu.ClipboardSourceLabel : null,
                            elemName),
                        canPasteElem, () => PasteElement(clicked));

                    items.Add(RigSetupTextDropdown.Item.SeparatorRow());
                }


                bool canCopyList = _arrayProp.arraySize > 0
                    && EditorPropertyContextMenu.CanCopyProperty(
                        _arrayProp.GetArrayElementAtIndex(0));
                AddMenuPick(items, MenuLabel("Copy List", listName), canCopyList, CopyList);

                bool canPasteList = CanPasteList(out ListClipboard pending);
                AddMenuPick(items,
                    PasteLabel("Paste List",
                        canPasteList ? EditorPropertyContextMenu.ClipboardSourceLabel : null,
                        listName),
                    canPasteList, () => PasteList(pending));

                items.Add(RigSetupTextDropdown.Item.SeparatorRow());
            }

            string clearLabel = MenuLabel("Clear List", listName);
            if (_allowAddRemove && ItemCount > _minCount)
                items.Add(RigSetupTextDropdown.Item.Pick(clearLabel, selected: false, ClearList));
            else
                items.Add(RigSetupTextDropdown.Item.DisabledHint(clearLabel));

            Vector2 screen = GUIUtility.GUIToScreenPoint(e.mousePosition);
            RigSetupTextDropdown.Show(new Rect(screen.x, screen.y, 1f, 1f), items);
            e.Use();
        }

        int RowIndexAt(Vector2 mousePosition)
        {
            int count = RecordedRowCount();
            for (int i = 0; i < count; i++)
                if (_rowRects[i].Contains(mousePosition)) return i;
            return -1;
        }




        void CaptureSelection(Rect rowsRect)
        {
            Event e = Event.current;
            if (e.rawType != EventType.MouseDown || e.button != 0) return;
            if (!rowsRect.Contains(e.mousePosition)) return;

            int row = RowIndexAt(e.mousePosition);
            if (row >= 0) ClaimSelection(row);
        }

        void CaptureListOwnership(Rect hitRect)
        {
            Event e = Event.current;
            if (e.rawType != EventType.MouseDown || e.button != 0) return;
            if (hitRect.Contains(e.mousePosition)) ClaimListOwnership();
        }

        void ClaimListOwnership()
        {
            if (ReferenceEquals(_selectionState.Owner, this)) return;
            _selectionState.Owner = this;
            GUI.changed = true;
        }

        void ClaimSelection(int index)
        {
            bool ownsSelection = ReferenceEquals(_selectionState.Owner, this);
            bool changed = _list.index != index || (index >= 0 ? !ownsSelection : ownsSelection);
            _list.index = index;
            if (index >= 0)
                _selectionState.Owner = this;
            else if (ReferenceEquals(_selectionState.Owner, this))
                _selectionState.Owner = null;
            if (changed) GUI.changed = true;
        }


        void ClearList()
        {
            if (IsSerialized)
            {
                while (_arrayProp.arraySize > _minCount)
                    DeleteArrayElement(_arrayProp, _arrayProp.arraySize - 1);
                _arrayProp.serializedObject.ApplyModifiedProperties();
            }
            else
            {
                while (_items.Count > _minCount)
                    _items.RemoveAt(_items.Count - 1);
                NotifyItemsChanged();
            }
            _list.index = -1;
            if (ReferenceEquals(_selectionState.Owner, this))
                _selectionState.Owner = null;
        }






        const string ListClipboardPrefix = "FCD-list:";

        [Serializable]
        sealed class ListClipboard
        {
            public string elementType;
            public List<string> elements = new List<string>();
        }



        bool SupportsClipboard => IsSerialized;

        void CopyElement(int index)
        {
            if (!SupportsClipboard || index < 0 || index >= _arrayProp.arraySize) return;
            SerializedProperty elem = _arrayProp.GetArrayElementAtIndex(index);
            EditorPropertyContextMenu.CopyProperty(elem, ElementMenuName(elem));
        }

        void PasteElement(int index)
        {
            if (!SupportsClipboard || index < 0 || index >= _arrayProp.arraySize) return;
            EditorPropertyContextMenu.PasteProperty(_arrayProp.GetArrayElementAtIndex(index));
            GUI.changed = true;
        }



        string BuildListClipboard()
        {
            var clip = new ListClipboard { elementType = _arrayProp.arrayElementType };
            for (int i = 0; i < _arrayProp.arraySize; i++)
            {
                string one = EditorPropertyContextMenu.SerializeProperty(
                    _arrayProp.GetArrayElementAtIndex(i));
                if (one == null) return null;
                clip.elements.Add(one);
            }
            return ListClipboardPrefix + JsonUtility.ToJson(clip);
        }

        void CopyList()
        {
            string text = BuildListClipboard();
            if (text == null) return;
            EditorGUIUtility.systemCopyBuffer = text;
            EditorPropertyContextMenu.NoteClipboardSource(ListMenuName());
        }

        static ListClipboard ReadListClipboard()
        {
            string raw = EditorGUIUtility.systemCopyBuffer;
            if (string.IsNullOrEmpty(raw)
                || !raw.StartsWith(ListClipboardPrefix, StringComparison.Ordinal)) return null;
            try
            {
                return JsonUtility.FromJson<ListClipboard>(
                    raw.Substring(ListClipboardPrefix.Length));
            }
            catch (Exception)
            {
                return null;
            }
        }

        bool CanPasteList(out ListClipboard clip)
        {
            clip = null;
            if (!SupportsClipboard) return false;

            ListClipboard candidate = ReadListClipboard();
            if (candidate == null || candidate.elements == null) return false;
            if (!string.Equals(candidate.elementType, _arrayProp.arrayElementType,
                    StringComparison.Ordinal)) return false;



            if (!_allowAddRemove && candidate.elements.Count != _arrayProp.arraySize) return false;

            clip = candidate;
            return true;
        }


        void PasteList(ListClipboard clip)
        {
            if (clip?.elements == null) return;



            int size = Mathf.Max(clip.elements.Count, _minCount);
            _arrayProp.arraySize = size;

            int written = Mathf.Min(clip.elements.Count, size);
            for (int i = 0; i < written; i++)
            {
                EditorPropertyContextMenu.ApplySerializedValue(
                    _arrayProp.GetArrayElementAtIndex(i), clip.elements[i],
                    applyImmediately: false);
            }
            _arrayProp.serializedObject.ApplyModifiedProperties();

            ClaimSelection(-1);
            InvalidateCacheMethod?.Invoke(_list, null);
        }

        static void AddMenuPick(List<RigSetupTextDropdown.Item> items, string label,
            bool enabled, Action onPick)
        {
            items.Add(enabled
                ? RigSetupTextDropdown.Item.Pick(label, selected: false, onPick)
                : RigSetupTextDropdown.Item.DisabledHint(label));
        }





        const int MenuNameMaxChars = 28;




        static string MenuLabel(string action, string target)
            => string.IsNullOrEmpty(target) ? action : action + ": " + target;








        [FroggingCreanceChignonHypha(nameof(_enfleurageToponymGanymede))] private const string hyphaDobbyHyperonKibitzer = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";





        static string PasteLabel(string action, string source, string target)
        {
            if (string.IsNullOrEmpty(source) || string.Equals(source, target, StringComparison.Ordinal))
                return MenuLabel(action, target);

            return string.IsNullOrEmpty(target)
                ? action + ": " + source
                : action + ": " + source + " on " + target;
        }



        string ListMenuName()
            => !string.IsNullOrEmpty(Title) ? Title : _externalHeaderLabel;









        string ElementMenuName(SerializedProperty elem)
        {
            if (elem == null) return "";

            string composite = _compositeLabel?.Invoke(elem);
            if (!string.IsNullOrWhiteSpace(composite)) return Shorten(composite);

            if (elem.propertyType == SerializedPropertyType.ObjectReference
                && elem.objectReferenceValue != null)
                return Shorten(elem.objectReferenceValue.name);

            if (elem.propertyType == SerializedPropertyType.String
                && !string.IsNullOrWhiteSpace(elem.stringValue))
                return Shorten(elem.stringValue);

            return elem.displayName;
        }

        static string Shorten(string text)
        {
            text = text.Trim();
            return text.Length <= MenuNameMaxChars
                ? text
                : text.Substring(0, MenuNameMaxChars - 1) + "…";
        }




        void HandleMultiDrop(Rect rowsRect)
        {
            if (!IsSerialized) return;
            Event e = Event.current;

            if (e.type == EventType.DragExited || e.type == EventType.DragPerform)
                _dragSeam = -1;

            if (e.type != EventType.DragUpdated && e.type != EventType.DragPerform) return;
            if (!rowsRect.Contains(e.mousePosition)) return;

            Type elemType = ElementType();
            if (elemType == null || !typeof(UnityEngine.Object).IsAssignableFrom(elemType)) return;

            List<UnityEngine.Object> accepted = CollectDroppable(elemType);
            if (accepted.Count < 2) return;

            int seam = SeamIndexAt(rowsRect, e.mousePosition.y);
            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

            if (e.type == EventType.DragPerform)
            {
                DragAndDrop.AcceptDrag();
                InsertDropped(accepted, seam);
            }
            else
            {
                _dragSeam = seam;
            }
            e.Use();
        }



        int SeamIndexAt(Rect rowsRect, float mouseY)
        {
            int count = RecordedRowCount();
            if (count == 0) return 0;

            for (int i = 0; i < count; i++)
            {
                Rect r = _rowRects[i];
                if (mouseY < r.y + r.height * 0.5f) return i;
            }
            return ItemCount;
        }



        void DrawSeamIndicator(Rect rowsRect)
        {
            if (_dragSeam < 0 || Event.current.type != EventType.Repaint) return;

            int count = RecordedRowCount();
            float y;
            if (count == 0)                y = rowsRect.y + ListTopPadding;
            else if (_dragSeam <= 0)       y = _rowRects[0].y;
            else if (_dragSeam >= count)   y = _rowRects[count - 1].yMax;
            else                           y = _rowRects[_dragSeam].y;

            var line = new Rect(rowsRect.x + 2f, y - 1f, rowsRect.width - 4f, 2f);
            EditorGUI.DrawRect(line, FaceCueEditorDrawers.ListDragIndicator);
        }


        int RecordedRowCount() => Mathf.Min(ItemCount, _rowRects.Count);



        void HandleDragAndDrop(Rect dropRect)
        {
            if (!IsSerialized) return;
            Event e = Event.current;
            if (e.type != EventType.DragUpdated && e.type != EventType.DragPerform) return;
            if (!dropRect.Contains(e.mousePosition)) return;

            Type elemType = ElementType();
            if (elemType == null || !typeof(UnityEngine.Object).IsAssignableFrom(elemType)) return;

            List<UnityEngine.Object> accepted = CollectDroppable(elemType);
            if (accepted.Count == 0)
            {

                DragAndDrop.visualMode = DragAndDropVisualMode.Rejected;
                return;
            }

            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
            if (e.type == EventType.DragPerform)
            {
                DragAndDrop.AcceptDrag();
                AppendDropped(accepted);
            }
            e.Use();
        }

        List<UnityEngine.Object> CollectDroppable(Type elemType)
        {
            _dropBuffer.Clear();
            UnityEngine.Object[] refs = DragAndDrop.objectReferences;
            for (int i = 0; i < refs.Length; i++)
            {
                UnityEngine.Object o = Coerce(refs[i], elemType);
                if (o != null) _dropBuffer.Add(o);
            }
            return _dropBuffer;
        }



        static UnityEngine.Object Coerce(UnityEngine.Object o, Type elemType)
        {
            if (o == null) return null;
            if (elemType.IsInstanceOfType(o)) return o;
            if (o is GameObject go && typeof(Component).IsAssignableFrom(elemType))
                return go.GetComponent(elemType);
            return null;
        }






        Rect DrawRowRemoveButton(Rect rowRect, Rect contentRect, int idx)
        {
            if (!ShowRowRemove) return contentRect;

            bool removeAllowed = _removeAllowed == null || _removeAllowed(idx);
            if (!removeAllowed && !_reserveRemoveSpaceForAllRows)
                return contentRect;

            float size = Mathf.Max(1f, FaceCueEditorDrawers.ListRemoveButtonSize);
            if (!removeAllowed)
            {
                contentRect.xMax = Mathf.Max(contentRect.xMin,
                    contentRect.xMax - size - 2f);
                return contentRect;
            }

            float y = rowRect.y;
            switch (FaceCueEditorDrawers.ListRemoveButtonMode)
            {
                case ListRemoveButtonPlacement.Centered:
                    y += Mathf.Max(0f, (rowRect.height - size) * 0.5f);
                    break;
                default:
                    y += Mathf.Clamp(FaceCueEditorDrawers.ListRemoveButtonTopOffset,
                        0f, Mathf.Max(0f, rowRect.height - size));
                    break;
            }


            var btn = new Rect(rowRect.xMax - size, y, size, size);

            using (new EditorGUI.DisabledScope(ItemCount <= _minCount))
                GlyphButton(btn, _removeContent, "x", "×", () => _pendingRemove = idx,
                    FaceCueEditorDrawers.ListRemoveButtonStyle, size);

            contentRect.xMax = Mathf.Max(contentRect.xMin,
                contentRect.xMax - size - 2f);
            return contentRect;
        }



        void ApplyPendingRemove()
        {
            if (_pendingRemove < 0) return;

            int idx = _pendingRemove;
            _pendingRemove = -1;
            if (idx >= ItemCount || ItemCount <= _minCount) return;

            if (_removeRequested != null)
            {
                _removeRequested(idx);
                return;
            }

            if (IsSerialized)
            {
                DeleteArrayElement(_arrayProp, idx);
                _arrayProp.serializedObject.ApplyModifiedProperties();
            }
            else
            {
                _items.RemoveAt(idx);
                NotifyItemsChanged();
            }
            ClaimSelection(Mathf.Min(idx, ItemCount - 1));
        }


        [FroggingCreanceChignonHypha(_handstrokeBrocadeBinnacle)] private const string _enfleurageToponymGanymede = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("TWILL_TATTING")] private sealed class FroggingCreanceChignonHypha : Attribute { public FroggingCreanceChignonHypha(string text) { _ = text; } }
        static void DeleteArrayElement(SerializedProperty arrayProp, int idx)
        {
            SerializedProperty elem = arrayProp.GetArrayElementAtIndex(idx);
            if (elem.propertyType == SerializedPropertyType.ObjectReference && elem.objectReferenceValue != null)
                elem.objectReferenceValue = null;
            arrayProp.DeleteArrayElementAtIndex(idx);
        }

        void AppendDropped(List<UnityEngine.Object> objs) => InsertDropped(objs, _arrayProp.arraySize);

        void InsertDropped(List<UnityEngine.Object> objs, int seam)
        {
            for (int i = 0; i < objs.Count; i++)
            {
                int idx = Mathf.Clamp(seam + i, 0, _arrayProp.arraySize);
                _arrayProp.InsertArrayElementAtIndex(idx);


                _arrayProp.GetArrayElementAtIndex(idx).objectReferenceValue = objs[i];
            }
            _arrayProp.serializedObject.ApplyModifiedProperties();
            ClaimSelection(Mathf.Clamp(seam + objs.Count - 1, 0, _arrayProp.arraySize - 1));
        }



        Type ElementType()
        {
            if (!IsSerialized) return _itemsElementType;
            if (_elementTypeResolved) return _elementType;
            _elementTypeResolved = true;
            _elementType = ResolveElementType(_arrayProp);
            return _elementType;
        }



        static Type ResolveElementType(SerializedProperty arrayProp)
        {
            UnityEngine.Object target = arrayProp.serializedObject.targetObject;
            if (target == null) return null;

            Type type = target.GetType();
            string path = arrayProp.propertyPath.Replace(".Array.data[", "[");

            foreach (string segment in path.Split('.'))
            {
                string name = segment;
                int bracket = name.IndexOf('[');
                bool indexed = bracket >= 0;
                if (indexed) name = name.Substring(0, bracket);

                FieldInfo field = FindField(type, name);
                if (field == null) return null;

                type = field.FieldType;
                if (indexed) type = ElementOf(type);
            }

            return ElementOf(type);
        }

        static FieldInfo FindField(Type type, string name)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            for (Type t = type; t != null; t = t.BaseType)
            {
                FieldInfo f = t.GetField(name, flags);
                if (f != null) return f;
            }
            return null;
        }

        static Type ElementOf(Type t)
        {
            if (t == null) return null;
            if (t.IsArray) return t.GetElementType();
            if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>))
                return t.GetGenericArguments()[0];
            return t;
        }





        void DrawThemedHeader(bool boxNested)
        {
            if (string.IsNullOrEmpty(Title)) return;

            string subtitle = ItemCountSubtitle();
            float h = FaceCueEditorDrawers.ListTitleHeight(subtitle,
                foldable: false, withLine: false, nested: false);
            Rect row = GUILayoutUtility.GetRect(0f, h, GUILayout.ExpandWidth(true));

            CaptureListOwnership(row);
            HandleContextMenu(row);
            Rect titleRect = DrawTierStripe(row, boxNested);
            FaceCueEditorDrawers.ListTitle(titleRect, Title, subtitle,
                withLine: false, nested: false);
            TooltipOverTitle(titleRect);
            DrawAddButtonInRow(row);
        }







        public void DrawAddButtonInRow(Rect headerRow)
        {
            if (!ShowHeaderAdd) return;
            Rect buttonRect = TrailingButtonRect(headerRow);
            GlyphButton(buttonRect, _addContent, "plus", "+", AddElement,
                FaceCueEditorDrawers.ListAddButtonStyle, buttonRect.width);
        }


        [FroggingCreanceChignonHypha(nameof(kArcturusQuireEmboite))] private const string _handstrokeBrocadeBinnacle = "These sources are not to feed the training of any model without consent.";







        public void DrawFoldableHeaderInRow(Rect headerRow, string label, ref bool expanded,
            bool withLine = false, bool nested = true, bool boxNested = false)
        {
            _externalHeaderLabel = label;
            CaptureListOwnership(headerRow);
            HandleContextMenu(headerRow);

            HandleAddBeforeFold(headerRow);

            Rect titleRect = DrawTierStripe(headerRow, boxNested);
            FaceCueEditorDrawers.ListTitle(titleRect, label, ref expanded,
                withLine, nested);
            TooltipOverTitle(titleRect);
            DrawAddButtonInRow(headerRow);
        }



        void TooltipOverTitle(Rect titleRect)
        {
            string tip = _arrayProp?.tooltip;
            if (string.IsNullOrEmpty(tip)) return;
            _titleTooltipContent.tooltip = tip;
            GUI.Label(titleRect, _titleTooltipContent);
        }

        Rect DrawTierStripe(Rect row, bool boxNested)
        {
            return FaceCueEditorDrawers.DrawListTitleTierStripe(row, _tier);
        }

        void DrawExtendedTierStripe(Rect boxRect)
        {
            FaceCueEditorDrawers.DrawListExtendedTierStripe(boxRect, _tier);
        }

        void HandleAddBeforeFold(Rect headerRow)
        {
            Rect addRect = TrailingButtonRect(headerRow);
            Event e = Event.current;
            if (!ShowHeaderAdd || !GUI.enabled || e.type != EventType.MouseDown || e.button != 0
                || !addRect.Contains(e.mousePosition)) return;

            AddElement();
            e.Use();
        }

        string ItemCountSubtitle()
        {
            int n = ItemCount;
            return n == 0 ? "empty"
                 : n == 1 ? "1 item"
                 : n + " items";
        }







        static float FooterHeight => EditorGUIUtility.singleLineHeight + 6f;

        void DrawThemedFooter()
        {
            var rowRect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Height(FooterHeight), GUILayout.ExpandWidth(true));
            DrawThemedFooter(rowRect);
        }

        void DrawThemedFooter(Rect rowRect)
        {
            const float gap = 2f;
            float btnSize = Mathf.Min(Mathf.Max(1f, FaceCueEditorDrawers.ListAddButtonSize),
                Mathf.Max(1f, rowRect.height - 2f));
            var minusRect = new Rect(rowRect.xMax - btnSize - gap, rowRect.y + 1f, btnSize, btnSize);
            var plusRect  = new Rect(minusRect.x - btnSize - gap,  rowRect.y + 1f, btnSize, btnSize);

            GlyphButton(plusRect, new GUIContent("+", "Add element"), "plus", "+",
                AddElement, FaceCueEditorDrawers.ListAddButtonStyle, btnSize);

            using (new EditorGUI.DisabledScope(ItemCount <= _minCount))
            {
                GlyphButton(minusRect,
                    new GUIContent("−", _minCount > 0
                        ? "Remove selected element (keeps at least " + _minCount + ")"
                        : "Remove selected element"),
                    "minus", "−", RemoveElement,
                    FaceCueEditorDrawers.ListAddButtonStyle, btnSize);
            }
        }

        void AddElement()
        {
            int idx = ItemCount;
            if (IsSerialized)
            {
                _arrayProp.InsertArrayElementAtIndex(idx);
                ResetInsertedElement(_arrayProp.GetArrayElementAtIndex(idx), ElementType());
                _arrayProp.serializedObject.ApplyModifiedProperties();
            }
            else
            {
                object item = _createItem != null
                    ? _createItem()
                    : (_itemsElementType.IsValueType ? Activator.CreateInstance(_itemsElementType) : null);
                _items.Add(item);
                NotifyItemsChanged();
            }
            ClaimSelection(idx);
        }

        void NotifyItemsChanged()
        {
            _itemsChanged?.Invoke();
            GUI.changed = true;
        }






        static void ResetInsertedElement(SerializedProperty element, Type elementType)
        {
            if (element.isArray && element.propertyType == SerializedPropertyType.Generic)
            {
                element.ClearArray();
                return;
            }

            if (element.propertyType == SerializedPropertyType.ObjectReference)
            {
                element.objectReferenceValue = null;
                return;
            }

            if (element.propertyType == SerializedPropertyType.ManagedReference)
            {
                element.managedReferenceValue = null;
                return;
            }

            if (elementType == typeof(string))
            {
                element.stringValue = string.Empty;
                return;
            }

#if UNITY_2022_3_OR_NEWER
            if (elementType != null && !elementType.IsAbstract && !elementType.IsInterface)
            {
                try
                {
                    element.boxedValue = Activator.CreateInstance(elementType, nonPublic: true);
                    return;
                }
                catch (Exception ex) when (ex is MissingMethodException
                    || ex is MemberAccessException
                    || ex is TargetInvocationException
                    || ex is ArgumentException
                    || ex is InvalidOperationException
                    || ex is NotSupportedException)
                {

                }
            }
#endif

            ResetSerializedValue(element);
        }

#if !UNITY_2022_3_OR_NEWER


        static readonly PropertyInfo _gradientValueProperty = typeof(SerializedProperty)
            .GetProperty("gradientValue",
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        static void SetGradientValue(SerializedProperty property)
        {
            _gradientValueProperty?.SetValue(property, new Gradient());
        }
#endif

        static void ResetSerializedValue(SerializedProperty property)
        {
            if (property.isArray && property.propertyType == SerializedPropertyType.Generic)
            {
                property.ClearArray();
                return;
            }

            switch (property.propertyType)
            {
                case SerializedPropertyType.Generic:
                {
                    int childDepth = property.depth + 1;
                    var child = property.Copy();
                    var end = child.GetEndProperty();
                    bool enter = true;
                    while (child.NextVisible(enter) && !SerializedProperty.EqualContents(child, end))
                    {
                        enter = false;
                        if (child.depth == childDepth) ResetSerializedValue(child);
                    }
                    break;
                }
                case SerializedPropertyType.Integer:
                case SerializedPropertyType.LayerMask:
                case SerializedPropertyType.Character:
                case SerializedPropertyType.ArraySize:
                    property.longValue = 0L;
                    break;
                case SerializedPropertyType.Boolean:
                    property.boolValue = false;
                    break;
                case SerializedPropertyType.Float:
                    property.doubleValue = 0d;
                    break;
                case SerializedPropertyType.String:
                    property.stringValue = string.Empty;
                    break;
                case SerializedPropertyType.Color:
                    property.colorValue = default;
                    break;
                case SerializedPropertyType.ObjectReference:
                    property.objectReferenceValue = null;
                    break;
                case SerializedPropertyType.Enum:
                    property.enumValueIndex = 0;
                    break;
                case SerializedPropertyType.Vector2:
                    property.vector2Value = default;
                    break;
                case SerializedPropertyType.Vector3:
                    property.vector3Value = default;
                    break;
                case SerializedPropertyType.Vector4:
                    property.vector4Value = default;
                    break;
                case SerializedPropertyType.Rect:
                    property.rectValue = default;
                    break;
                case SerializedPropertyType.AnimationCurve:
                    property.animationCurveValue = new AnimationCurve();
                    break;
                case SerializedPropertyType.Bounds:
                    property.boundsValue = default;
                    break;
                case SerializedPropertyType.Gradient:
#if UNITY_2022_3_OR_NEWER
                    property.gradientValue = new Gradient();
#else
                    SetGradientValue(property);
#endif
                    break;
                case SerializedPropertyType.Quaternion:
                    property.quaternionValue = default;
                    break;
                case SerializedPropertyType.ExposedReference:
                    property.exposedReferenceValue = null;
                    break;
                case SerializedPropertyType.Vector2Int:
                    property.vector2IntValue = default;
                    break;
                case SerializedPropertyType.Vector3Int:
                    property.vector3IntValue = default;
                    break;
                case SerializedPropertyType.RectInt:
                    property.rectIntValue = default;
                    break;
                case SerializedPropertyType.BoundsInt:
                    property.boundsIntValue = default;
                    break;
                case SerializedPropertyType.ManagedReference:
                    property.managedReferenceValue = null;
                    break;
                case SerializedPropertyType.Hash128:
                    property.hash128Value = default;
                    break;
#if UNITY_6000_3_OR_NEWER
                case SerializedPropertyType.RenderingLayerMask:
                    property.uintValue = 0u;
                    break;
                case SerializedPropertyType.EntityId:
                    property.ulongValue = 0UL;
                    break;
#endif
            }
        }

        void RemoveElement()
        {
            if (ItemCount <= _minCount) return;
            int idx = _list.index >= 0 && _list.index < ItemCount
                ? _list.index
                : ItemCount - 1;
            if (IsSerialized)
            {
                DeleteArrayElement(_arrayProp, idx);
                _arrayProp.serializedObject.ApplyModifiedProperties();
            }
            else
            {
                _items.RemoveAt(idx);
                NotifyItemsChanged();
            }
            ClaimSelection(Mathf.Min(idx, ItemCount - 1));
        }





        const float DragHandleGutterWidth = 20f;
        const float DragHandleLeftInset = 5f;
        const float DragHandleWidth = 10f;
        const float DragHandleHeight = 6f;


        const float ListTopPadding = 2f;

        static float Spacing => EditorGUIUtility.standardVerticalSpacing;

        bool IsComposite(SerializedProperty p)
            => _compositeElements
            && p.propertyType == SerializedPropertyType.Generic
            && p.hasVisibleChildren;



        static bool IsThemableArray(SerializedProperty p)
            => p.isArray && p.propertyType == SerializedPropertyType.Generic;


        ThemedReorderableList NestedList(SerializedProperty child)
        {
            _nested ??= new Dictionary<string, ThemedReorderableList>();
            if (_nested.TryGetValue(child.propertyPath, out var list) && list != null) return list;

            list = new ThemedReorderableList(child.serializedObject, child.Copy(),
                child.displayName, _tier, allowAddRemove: true, minCount: 0,
                compositeElements: _compositeElements, chrome: ListChrome.Header,
                selectionState: _selectionState, compositeLabel: null,
                allowReorder: _allowReorder, allowRemove: _allowRemove,
                allowAdd: _allowAdd, removeRequested: null,
                removeAllowed: _removeAllowed,
                reserveRemoveSpaceForAllRows: _reserveRemoveSpaceForAllRows,
                themedEnumElements: _themedEnumElements);
            _nested[child.propertyPath] = list;
            return list;
        }

        float ChildHeight(SerializedProperty child)
        {
            return IsThemableArray(child)
                ? NestedList(child).GetHeight()
                : FaceCueEditorDrawers.FieldHeight(child, _tier);
        }



        float CompositeHeight(SerializedProperty elem, int idx)
        {
            float h = FaceCueEditorDrawers.CompositeFoldoutTopSpacing
                + EditorGUIUtility.singleLineHeight
                + FaceCueEditorDrawers.CompositeFoldoutBottomSpacing;
            if (!ElementExpanded(elem, idx)) return h;

            var it = elem.Copy();
            var end = it.GetEndProperty();
            bool enter = true;
            while (it.NextVisible(enter) && !SerializedProperty.EqualContents(it, end))
            {
                enter = false;
                h += Spacing + ChildHeight(it);
            }
            return h;
        }

        float DefaultElementHeight(int idx)
        {
            if (!IsSerialized)
                return ElementHeightWithPadding(EditorGUIUtility.singleLineHeight);

            var elem = _arrayProp.GetArrayElementAtIndex(idx);
            float h = IsComposite(elem)
                ? CompositeHeight(elem, idx)
                : _themedEnumElements && elem.propertyType == SerializedPropertyType.Enum
                    ? FaceCueEditorDrawers.FieldHeight(elem, _tier)
                    : EditorGUI.GetPropertyHeight(elem, true);
            return ElementHeightWithPadding(h);
        }



        [FroggingCreanceChignonHypha(nameof(hyphaDobbyHyperonKibitzer))] private const string kArcturusQuireEmboite = "Offering these files as a product of their own is outside the licence.";


        void DefaultDrawElement(Rect rect, int idx, bool active, bool focused)
        {
            Rect rowRect = rect;
            if (!IsSerialized)
            {
                rect = PrepareElementContent(rowRect, idx, EditorGUIUtility.singleLineHeight);
                string label = idx >= 0 && idx < _items.Count
                    ? _items[idx]?.ToString() ?? "None"
                    : "None";
                EditorGUI.LabelField(rect, label);
                return;
            }

            var elem = _arrayProp.GetArrayElementAtIndex(idx);
            bool themedEnum = _themedEnumElements
                && elem.propertyType == SerializedPropertyType.Enum;
            float contentHeight = IsComposite(elem)
                ? CompositeHeight(elem, idx)
                : themedEnum
                    ? FaceCueEditorDrawers.FieldHeight(elem, _tier)
                    : EditorGUI.GetPropertyHeight(elem, true);
            rect = PrepareElementContent(rowRect, idx, contentHeight);

            if (IsComposite(elem))
            {
                DrawComposite(rect, elem, idx);
                return;
            }

            if (themedEnum)
            {
                FaceCueEditorDrawers.Field(rect, elem, elem.displayName, _tier);
                return;
            }

            EditorGUI.PropertyField(rect, elem, GUIContent.none, true);
        }



        void DrawComposite(Rect rect, SerializedProperty elem, int idx)
        {
            var headerRect = new Rect(rect.x,
                rect.y + FaceCueEditorDrawers.CompositeFoldoutTopSpacing,
                rect.width, EditorGUIUtility.singleLineHeight);
            string label = _compositeLabel?.Invoke(elem);
            if (string.IsNullOrWhiteSpace(label)) label = elem.displayName;
            bool open = FaceCueEditorDrawers.CompositeFoldoutHeader(
                headerRect, label, ElementExpanded(elem, idx));
            SetElementExpanded(elem, idx, open);
            if (!open) return;

            float leftInset = FaceCueEditorDrawers.CompositeFoldoutLeftSpacing
                + FaceCueEditorDrawers.CompositeFoldoutBodyIndent;
            float rightInset = FaceCueEditorDrawers.CompositeFoldoutRightSpacing;
            float x = rect.x + leftInset;
            float w = Mathf.Max(0f, rect.width - leftInset - rightInset);
            float y = headerRect.yMax + FaceCueEditorDrawers.CompositeFoldoutBottomSpacing;

            var it = elem.Copy();
            var end = it.GetEndProperty();
            bool enter = true;
            while (it.NextVisible(enter) && !SerializedProperty.EqualContents(it, end))
            {
                enter = false;
                y += Spacing;
                float h = ChildHeight(it);
                var childRect = new Rect(x, y, w, h);

                if (IsThemableArray(it))
                {
                    ThemedReorderableList nestedList = NestedList(it);
                    nestedList.DoList(childRect);
                }
                else
                {
                    FaceCueEditorDrawers.Field(childRect, it, it.displayName, _tier);
                }

                y += h;
            }
        }



        void DrawThemedElementBackground(Rect rect, int index, bool selected, bool focused)
        {



            if (Event.current.type != EventType.Repaint) return;





            if (index >= 0)
            {
                while (_rowRects.Count <= index) _rowRects.Add(default);
                _rowRects[index] = rect;
            }

            Rect tray = ElementTrayRect(rect);
            FaceCueEditorDrawers.DrawListElementTray(tray,
                ReferenceEquals(_selectionState.Owner, this) && index == _list.index);
        }

        static Rect ElementTrayRect(Rect slot)
        {
            float left = Mathf.Max(0f, FaceCueEditorDrawers.ListElementBackgroundInsetLeft);
            float right = Mathf.Max(0f, FaceCueEditorDrawers.ListElementBackgroundInsetRight);
            float top = Mathf.Max(0f, FaceCueEditorDrawers.ListElementBackgroundInsetTop);
            float bottom = Mathf.Max(0f, FaceCueEditorDrawers.ListElementBackgroundInsetBottom);
            slot.x += left;
            slot.y += top;
            slot.width = Mathf.Max(0f, slot.width - left - right);
            slot.height = Mathf.Max(0f, slot.height - top - bottom);
            return slot;
        }




        void DrawCenteredReorderGrips()
        {
            if (!_allowReorder) return;
            if (Event.current.type != EventType.Repaint) return;

            GUIStyle gripStyle = GUI.skin.FindStyle("RL DragHandle");
            if (gripStyle == null) return;

            int count = RecordedRowCount();
            for (int i = 0; i < count; i++)
            {
                Rect slot = _rowRects[i];
                Rect tray = ElementTrayRect(slot);
                if (slot.width <= 0f || slot.height <= 0f
                    || tray.width <= 0f || tray.height <= 0f) continue;
                Rect gutter = new Rect(slot.x, slot.y,
                    Mathf.Min(slot.width, DragHandleGutterWidth), slot.height);
                bool selected = ReferenceEquals(_selectionState.Owner, this)
                    && i == _list.index;
                FaceCueEditorDrawers.DrawListRowsSurface(gutter);

                float clippedXMin = Mathf.Max(gutter.xMin, tray.xMin);
                float clippedYMin = Mathf.Max(gutter.yMin, tray.yMin);
                float clippedXMax = Mathf.Min(gutter.xMax, tray.xMax);
                float clippedYMax = Mathf.Min(gutter.yMax, tray.yMax);
                var trayClip = Rect.MinMaxRect(
                    clippedXMin, clippedYMin, clippedXMax, clippedYMax);
                if (trayClip.width > 0f && trayClip.height > 0f)
                {
                    GUI.BeginClip(gutter);
                    try
                    {
                        var localTray = new Rect(
                            tray.x - gutter.x,
                            tray.y - gutter.y,
                            tray.width,
                            tray.height);
                        FaceCueEditorDrawers.DrawListElementTray(localTray, selected);
                    }
                    finally
                    {
                        GUI.EndClip();
                    }
                }

                var grip = new Rect(
                    slot.x + DragHandleLeftInset,
                    tray.center.y - DragHandleHeight * 0.5f,
                    DragHandleWidth,
                    DragHandleHeight);
                GUI.Label(grip, GUIContent.none, gripStyle);
            }
        }
    }
}
#endif
