// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if FACECUE_ARTICY_IMPORTER
using System.Collections.Generic;
using System.Reflection;
using Articy.Unity;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Articy
{
	public partial class FaceCueArticyIntegrationManager
	{
		private System.Action<Component, string> _assignShown;
		private System.Action<Component, string> _assignBefore;
		private bool _caretakersHooked;
		private bool _assigning;
		private readonly Dictionary<System.Type, PropertyInfo> _textProperties = new Dictionary<System.Type, PropertyInfo>();
		private LanguageChangedEvent _onLanguageChanged;
		private ArticyLocalizationManager _localization;



		private void KeepCaretakersHooked()
		{
			if (!_cleanShownText || !isActiveAndEnabled || Active != this)
			{
				UnhookCaretakers();
				return;
			}
			System.Action<Component, string> now = ArticyLocaCaretaker.AssignLocalizedTextMethod;
			if (_caretakersHooked && ReferenceEquals(now, _assignShown)) return;
			if (_assignShown == null) _assignShown = AssignShownText;
			_assignBefore = now;
			ArticyLocaCaretaker.AssignLocalizedTextMethod = _assignShown;
			_caretakersHooked = true;
		}

		private void UnhookCaretakers()
		{
			if (!_caretakersHooked) return;
			if (ReferenceEquals(ArticyLocaCaretaker.AssignLocalizedTextMethod, _assignShown))
				ArticyLocaCaretaker.AssignLocalizedTextMethod = _assignBefore;
			_assignBefore = null;
			_caretakersHooked = false;
		}

		/// <summary>
		/// Makes the text shown for a line the way this manager shows it: with <see cref="CleanShownText"/> on, the line
		/// cleaned through <see cref="FaceCueDisplayText.Clean"/> with the tags <see cref="KeepTags"/> keeps, otherwise the
		/// line as it is.
		/// </summary>
		/// <param name="text">The line as articy:draft holds it, FaceCue's tags included.</param>
		/// <param name="kind">Where the line is about to be shown.</param>
		/// <returns>The text to show. Null or empty text comes back as it is.</returns>
		/// <remarks>
		/// For text articy:draft never shows itself, such as a backlog or a dialogue UI of your own. It follows this manager's
		/// settings whether or not the manager is enabled.
		/// </remarks>
		public string CleanForDisplay(string text, DisplayTextKind kind)
		{
			if (!_cleanShownText || string.IsNullOrEmpty(text)) return text;
			return FaceCueDisplayText.Clean(new FaceCueDisplayLine
			{
				Text = text,
				Kind = kind,
				Options = new TagStripOptions { AlsoKeep = _keepTags },
			});
		}


		private void AssignShownText(Component target, string text)
		{
			string shown = text;
			if (_cleanShownText && !string.IsNullOrEmpty(text))
				shown = FaceCueDisplayText.Clean(new FaceCueDisplayLine
				{
					Text = text,
					Options = new TagStripOptions { AlsoKeep = _keepTags },
				});

			System.Action<Component, string> before = _assignBefore;
			if (before != null && !_assigning)
			{
				_assigning = true;
				try
				{
					before(target, shown);
				}
				finally
				{
					_assigning = false;
				}
				return;
			}
			AssignByTextProperty(target, shown);
		}



		private void AssignByTextProperty(Component target, string text)
		{
			if (target == null) return;
			System.Type type = target.GetType();
			if (!_textProperties.TryGetValue(type, out PropertyInfo property))
			{
				try
				{
					property = type.GetProperty("text", BindingFlags.Instance | BindingFlags.Public);
				}
				catch (AmbiguousMatchException)
				{
					property = null;
				}
				if (property != null && (!property.CanWrite || property.PropertyType != typeof(string))) property = null;
				_textProperties[type] = property;
			}
			if (property != null) property.SetValue(target, text);
		}



		private void HookLanguage()
		{
			if (_localization != null) return;
			_localization = ArticyDatabase.Localization;
			if (_localization == null) return;
			if (_onLanguageChanged == null) _onLanguageChanged = OnArticyLanguageChanged;
			_localization.languageChanged += _onLanguageChanged;
		}

		private void UnhookLanguage()
		{
			if (_localization != null) _localization.languageChanged -= _onLanguageChanged;
			_localization = null;
		}

		private void OnArticyLanguageChanged(ArticyLanguage previous, ArticyLanguage current) => RefreshVoiceLanguage();

		/// <summary>
		/// articy:draft's current language, by its culture name, such as <c>"en"</c>.
		/// </summary>
		/// <param name="language">The culture name of articy:draft's current language, or an empty string when it has none.</param>
		/// <returns>True once articy:draft's localization is loaded and has a language.</returns>
		protected override bool TryGetToolVoiceLanguage(out string language)
		{
			ArticyLanguage current = _localization != null ? _localization.Language : null;
			language = current != null && current.CultureName != null ? current.CultureName : "";
			return current != null;
		}

		/// <summary>
		/// The ending articy:draft's recordings carry for a language: none, since each language links recordings of its own.
		/// </summary>
		/// <param name="language">articy:draft's culture name for the language.</param>
		/// <returns>An empty string.</returns>
		protected override string LanguageEndingFor(string language) => "";
	}
}
#endif
