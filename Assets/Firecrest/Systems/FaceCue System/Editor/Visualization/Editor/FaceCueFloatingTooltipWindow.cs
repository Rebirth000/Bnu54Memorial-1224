// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{




	internal sealed class FaceCueFloatingTooltipWindow : EditorWindow
	{
		private IReadOnlyList<FaceCueRichTooltipChip> _headerChips;
		private IReadOnlyList<FaceCueRichTooltipRow> _rows;
		private bool _showDetails;
		private bool _sizeLimitsInitialized;
		private Rect _requestedScreenRect;
		private Vector2 _contentSize;
		private bool _hasRequestedScreenRect;

		internal void Present(Rect screenRect,
			IReadOnlyList<FaceCueRichTooltipChip> headerChips,
			IReadOnlyList<FaceCueRichTooltipRow> rows, bool showDetails)
		{
			_headerChips = headerChips;
			_rows = rows;
			_showDetails = showDetails;
			_contentSize = screenRect.size;
			if (!_sizeLimitsInitialized)
			{




				minSize = Vector2.zero;
				maxSize = new Vector2(10000f, 10000f);
				_sizeLimitsInitialized = true;
			}



			if (!_hasRequestedScreenRect || !Approximately(_requestedScreenRect, screenRect))
			{
				_requestedScreenRect = screenRect;
				_hasRequestedScreenRect = true;
				position = screenRect;
			}
			Repaint();
		}

		private void OnGUI()
		{


			if (_headerChips == null || _rows == null)
			{
				Close();
				return;
			}

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{



				float contentY = position.height - _contentSize.y;
				FaceCueRichTooltip.DrawAt(
					new Rect(0f, contentY, _contentSize.x, _contentSize.y),
					_headerChips, _rows, _showDetails);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private static bool Approximately(Rect a, Rect b)
			=> Mathf.Abs(a.x - b.x) < 0.1f
			   && Mathf.Abs(a.y - b.y) < 0.1f
			   && Mathf.Abs(a.width - b.width) < 0.1f
			   && Mathf.Abs(a.height - b.height) < 0.1f;
	}
}
#endif
