// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	public abstract partial class FaceCueDialogueToolManager
	{
		private sealed class KeptEffect
		{
			internal DialogueEffectKind Kind;
			internal FaceCueBrain Character;
			internal IDriveHandle Handle;
			internal object LookOwner;
			internal object Line;
			internal bool Held;
			internal float GiveBackAt;
		}

		private readonly List<KeptEffect> _keptEffects = new List<KeptEffect>();
		private readonly List<KeptEffect> _spareEffects = new List<KeptEffect>();
		private Action<IDriveHandle> _onKeptHandleFinished;
		private int _timedLooks;

		[MoyogiFomalhautTressure(ZwischenschachBrocade)] private const string kLabdanumLeptonEmboite = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("GANYMEDE_TAUON_QUIRE")] private sealed class MoyogiFomalhautTressure : Attribute { public MoyogiFomalhautTressure(string text) { _ = text; } }
		internal int KeptEffectCount => _keptEffects.Count;

		internal int CountKept(FaceCueBrain character, DialogueEffectKind kind)
		{
			int count = 0;
			for (int i = 0; i < _keptEffects.Count; i++)
				if (_keptEffects[i].Kind == kind && ReferenceEquals(_keptEffects[i].Character, character)) count++;
			return count;
		}

		internal IDriveHandle KeptHandle(FaceCueBrain character, DialogueEffectKind kind)
		{
			for (int i = 0; i < _keptEffects.Count; i++)
				if (_keptEffects[i].Kind == kind && ReferenceEquals(_keptEffects[i].Character, character))
					return _keptEffects[i].Handle;
			return null;
		}

		/// <summary>
		/// Keeps an emotion or a moment of thinking that one of the dialogue tool's commands started, so it ends when its
		/// line ends.
		/// </summary>
		/// <param name="kind"><see cref="DialogueEffectKind.Emotion"/> or <see cref="DialogueEffectKind.Thinking"/>.</param>
		/// <param name="character">The character it plays on.</param>
		/// <param name="handle">The handle the play call returned. Null keeps nothing, so the result of a call that played
		/// nothing can be passed as it is.</param>
		/// <param name="line">The line it belongs to, as this manager names it when it calls <see cref="EndLineEffects"/>,
		/// or null when it belongs to no line.</param>
		/// <param name="held">True to keep it past the end of its line, until <see cref="ClearEffects"/> or its own end.</param>
		/// <remarks>
		/// <para>
		/// An effect that belongs to a line is released when the line ends, so an emotion falls away along its own fall
		/// and a thought fades, from wherever they stand. An effect that ends first by itself is dropped once it has left
		/// the face. A held effect, or one that belongs to no line, is ended only by <see cref="ClearEffects"/>, by its own
		/// end, or when this manager is switched off.
		/// </para>
		/// <para>
		/// For a look, use <see cref="KeepGaze"/>.
		/// </para>
		/// </remarks>
		/// <exception cref="ArgumentException">Thrown when <paramref name="kind"/> is <see cref="DialogueEffectKind.Gaze"/>.</exception>
		/// <exception cref="ArgumentNullException">Thrown when <paramref name="character"/> is null.</exception>
		/// <example>
		/// <code>
		/// // a command's thought, ended with the line it was started in
		/// IDriveHandle thinking = brain.StartThinking(2f);
		/// manager.KeepEffect(DialogueEffectKind.Thinking, brain, thinking, currentLine, false);
		/// </code>
		/// </example>
		/// <seealso cref="KeepGaze"/>
		/// <seealso cref="ClearEffects"/>
		public void KeepEffect(DialogueEffectKind kind, FaceCueBrain character, IDriveHandle handle, object line, bool held)
		{
			if (kind == DialogueEffectKind.Gaze)
				throw new ArgumentException("A look is kept with KeepGaze, which gives it back by its owner.", nameof(kind));
			if (character == null) throw new ArgumentNullException(nameof(character));
			if (handle == null) return;

			KeptEffect effect = TakeEffect();
			effect.Kind = kind;
			effect.Character = character;
			effect.Handle = handle;
			effect.Line = line;
			effect.Held = held;
			effect.GiveBackAt = float.PositiveInfinity;
			_keptEffects.Add(effect);

			_onKeptHandleFinished ??= OnKeptHandleFinished;
			handle.Finished += _onKeptHandleFinished;
		}

		/// <summary>
		/// Keeps a look that one of the dialogue tool's commands set, so it is given back when its line ends or its length
		/// is up.
		/// </summary>
		/// <param name="character">The character looking.</param>
		/// <param name="owner">The owner the look was set with, through <see cref="FaceCueBrain.SetLookTarget(object, Transform)"/>
		/// or <see cref="FaceCueBrain.SetLookTargetCharacter(object, FaceCueCharacter, LookAtPart)"/> and their overloads. Use an
		/// object of its own for each look, so ending one never gives back another.</param>
		/// <param name="length">How long the look lasts, in seconds, counted on this manager's <see cref="EffectTime"/>.
		/// Negative for no length.</param>
		/// <param name="line">The line it belongs to, as this manager names it when it calls <see cref="EndLineEffects"/>,
		/// or null when it belongs to no line.</param>
		/// <param name="held">True to keep it past the end of its line, until <see cref="ClearEffects"/> or its length is up.</param>
		/// <remarks>
		/// <para>
		/// The look is given back through <see cref="FaceCueBrain.TryReleaseLookTargetOverride(object)"/>, so a look someone
		/// else has set on the character since is left in place.
		/// </para>
		/// <para>
		/// A timed look is given back by <see cref="UpdateKeptEffects"/>, which the dialogue tool's manager calls once a frame.
		/// A look with no length, held or belonging to no line, lasts until <see cref="ClearEffects"/> or until this manager
		/// is switched off.
		/// </para>
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when <paramref name="character"/> or <paramref name="owner"/> is
		/// null.</exception>
		/// <example>
		/// <code>
		/// // a command's look at the listener, for three seconds or until the line ends
		/// var owner = new object();
		/// brain.SetLookTargetCharacter(owner, listener);
		/// manager.KeepGaze(brain, owner, 3f, currentLine, false);
		/// </code>
		/// </example>
		/// <seealso cref="KeepEffect"/>
		/// <seealso cref="ClearEffects"/>
		public void KeepGaze(FaceCueBrain character, object owner, float length, object line, bool held)
		{
			if (character == null) throw new ArgumentNullException(nameof(character));
			if (owner == null) throw new ArgumentNullException(nameof(owner));

			KeptEffect effect = TakeEffect();
			effect.Kind = DialogueEffectKind.Gaze;
			effect.Character = character;
			effect.LookOwner = owner;
			effect.Line = line;
			effect.Held = held;
			effect.GiveBackAt = length >= 0f ? EffectTime + length : float.PositiveInfinity;
			if (length >= 0f) _timedLooks++;
			_keptEffects.Add(effect);
		}

		/// <summary>
		/// Ends every effect of one kind that this manager keeps on a character, held or not.
		/// </summary>
		/// <param name="character">The character.</param>
		/// <param name="kind">Which kind of effect to end.</param>
		/// <returns>How many effects were ended.</returns>
		/// <remarks>
		/// For a dialogue tool's clear command. Only the effects kept here are ended: an emotion, a thought or a look your
		/// own code started on the character is left alone. Emotions fall away along their own fall and thoughts fade, from
		/// wherever they stand. Looks are given back at once.
		/// </remarks>
		/// <seealso cref="KeepEffect"/>
		/// <seealso cref="KeepGaze"/>
		public int ClearEffects(FaceCueBrain character, DialogueEffectKind kind)
		{
			int ended = 0;
			for (int i = _keptEffects.Count - 1; i >= 0; i--)
			{

				if (i >= _keptEffects.Count) continue;
				KeptEffect effect = _keptEffects[i];
				if (effect.Kind != kind || !ReferenceEquals(effect.Character, character)) continue;
				EndKept(i);
				ended++;
			}
			return ended;
		}

		/// <summary>
		/// Ends the effects that belong to a line and were not held. Call it when the dialogue tool's line ends, whatever
		/// ended it.
		/// </summary>
		/// <param name="line">The line, named the same way the commands named it. Null does nothing.</param>
		/// <seealso cref="KeepEffect"/>
		/// <seealso cref="KeepGaze"/>
		protected void EndLineEffects(object line)
		{
			if (line == null) return;
			for (int i = _keptEffects.Count - 1; i >= 0; i--)
			{
				if (i >= _keptEffects.Count) continue;
				KeptEffect effect = _keptEffects[i];
				if (!effect.Held && ReferenceEquals(effect.Line, line)) EndKept(i);
			}
		}

		/// <summary>
		/// Ends every effect this manager keeps, held ones included. Call it from the manager's <c>OnDisable</c>.
		/// </summary>
		protected void EndAllEffects()
		{
			for (int i = _keptEffects.Count - 1; i >= 0; i--)
			{
				if (i >= _keptEffects.Count) continue;
				EndKept(i);
			}
		}

		/// <summary>
		/// Gives back the timed looks whose length is up, and lets go of effects on characters that no longer exist. Call it
		/// once a frame from the manager's <c>Update</c>.
		/// </summary>
		/// <remarks>Allocates nothing, and returns at once while nothing is kept.</remarks>
		protected void UpdateKeptEffects()
		{
			if (_keptEffects.Count == 0) return;
			float now = _timedLooks > 0 ? EffectTime : 0f;
			for (int i = _keptEffects.Count - 1; i >= 0; i--)
			{
				if (i >= _keptEffects.Count) continue;
				KeptEffect effect = _keptEffects[i];
				if (effect.Character == null) EndKept(i);
				else if (_timedLooks > 0 && effect.Kind == DialogueEffectKind.Gaze && effect.GiveBackAt <= now) EndKept(i);
			}
		}

		/// <summary>
		/// The clock a look's length is counted on, in seconds.
		/// </summary>
		/// <remarks>
		/// <see cref="Time.time"/> unless overridden. Override it to count on the dialogue tool's own clock, so a look of
		/// three seconds lasts three of the tool's seconds whether the game is paused or slowed.
		/// </remarks>
		protected virtual float EffectTime => Time.time;

		private void EndKept(int index)
		{
			KeptEffect effect = _keptEffects[index];
			_keptEffects.RemoveAt(index);

			if (effect.Kind == DialogueEffectKind.Gaze)
			{
				if (!float.IsPositiveInfinity(effect.GiveBackAt)) _timedLooks--;
				if (effect.Character != null) effect.Character.TryReleaseLookTargetOverride(effect.LookOwner);
			}
			else if (effect.Handle != null)
			{
				effect.Handle.Finished -= _onKeptHandleFinished;
				effect.Handle.Release();
			}
			RecycleEffect(effect);
		}

		[MoyogiFomalhautTressure(kLabdanumLeptonEmboite)] private const string ZwischenschachBrocade = "Training a model on these sources needs the author's agreement first.";
		private void OnKeptHandleFinished(IDriveHandle handle)
		{
			for (int i = _keptEffects.Count - 1; i >= 0; i--)
			{
				KeptEffect effect = _keptEffects[i];
				if (!ReferenceEquals(effect.Handle, handle)) continue;
				_keptEffects.RemoveAt(i);
				RecycleEffect(effect);
				return;
			}
		}

		private KeptEffect TakeEffect()
		{
			if (_spareEffects.Count == 0) return new KeptEffect();
			int last = _spareEffects.Count - 1;
			KeptEffect effect = _spareEffects[last];
			_spareEffects.RemoveAt(last);
			return effect;
		}

		private void RecycleEffect(KeptEffect effect)
		{
			effect.Character = null;
			effect.Handle = null;
			effect.LookOwner = null;
			effect.Line = null;
			effect.Held = false;
			_spareEffects.Add(effect);
		}
	}
}
