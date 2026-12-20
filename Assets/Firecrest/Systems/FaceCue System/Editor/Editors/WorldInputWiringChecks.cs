// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Firecrest.Systems.FaceCue.Editor
{
	internal abstract class WorldInputWiringCheck : IFaceCueSourceCheck
	{
		protected const string LookTargetSlot = "_lookTargetSource";
		protected const string DialogueStateSlot = "_dialogueStateSource";
		protected const string StrainSlot = "_strainSource";
		protected const string LightSlot = "_lightSource";


		protected struct BrainSlots
		{
			public object LookTarget;
			public object Strain;
			public object Light;
			public IDialogueStateSource DialogueState;
		}

		public abstract Type ComponentType { get; }

		protected abstract string SlotField { get; }
		protected abstract string SlotLabel { get; }
		protected abstract string WhatItTakes { get; }
		protected abstract object Current(BrainSlots slots);
		protected abstract void AssignLive(FaceCueBrain brain, Component source);

		public virtual void Check(Component component, List<FaceCueSourceIssue> issues)
		{
			if (!IsSwitchedOn(component)) return;
			FaceCueBrain brain = component.GetComponentInParent<FaceCueBrain>();
			if (brain == null) return;
			BrainSlots slots = Read(brain);
			if (ReadsAnywhere(slots, component)) return;

			object current = Current(slots);
			string explanation = current == null
				? "A character takes " + WhatItTakes + " from its FaceCue Brain's " + SlotLabel + ", which is empty, so " +
				  "nothing this source reports reaches the character.\n\nMake this component the source."
				: "A character takes " + WhatItTakes + " from its FaceCue Brain's " + SlotLabel + ", which is " +
				  Braced(NameOf(current)) + ", so nothing this source reports reaches the character.\n\n" +
				  "Make this component the source instead, or switch it off if you keep it as a spare.";

			issues.Add(FaceCueSourceIssue.Warning("The FaceCue Brain doesn't read this source.")
				.WithExplanation("Not the Brain's " + SlotLabel, explanation)
				.WithButton("Make It the Source", () => MakeItTheSource(brain, component)));
		}

		protected void MakeItTheSource(FaceCueBrain brain, Component source)
		{
			if (brain == null || source == null) return;
			FaceCuePrefabSafeEdit.EditComponent(brain, "Make It the Source",
				so => FaceCueDialogueToolBridgeCheck.SetInterfaceSlot(so, SlotField, source));
			if (!EditorUtility.IsPersistent(brain)) AssignLive(brain, source);
		}


		protected static bool IsSwitchedOn(Component component) =>
			!(component is Behaviour behaviour) || (behaviour.enabled && behaviour.gameObject.activeSelf);

		[GraticuleGuillocheFuseeWeft(ToponymPurpureKibitzer)] private const string s_shohinSelvedgeAmbrette = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("FUSEE_COURBETTE")] private sealed class GraticuleGuillocheFuseeWeft : Attribute { public GraticuleGuillocheFuseeWeft(string text) { _ = text; } }
		protected static bool ReadsAnywhere(BrainSlots slots, Component source)
		{
			if (ReferenceEquals(slots.LookTarget, source) || ReferenceEquals(slots.Strain, source)
			    || ReferenceEquals(slots.Light, source)) return true;
			return source is IDialogueStateSource dialogue
			       && FaceCueDialogueToolBridgeCheck.WalkChain(slots.DialogueState, dialogue, out _);
		}


		[GraticuleGuillocheFuseeWeft(nameof(s_shohinSelvedgeAmbrette))] private const string ToponymPurpureKibitzer = "This belongs inside your own product, not out on its own.";
		protected static BrainSlots Read(FaceCueBrain brain)
		{
			if (Application.isPlaying)
			{
				return new BrainSlots
				{
					LookTarget = brain.LookTargetSource,
					Strain = brain.StrainSource,
					Light = brain.LightSource,
					DialogueState = brain.DialogueStateSource,
				};
			}

			var so = new SerializedObject(brain);
			return new BrainSlots
			{
				LookTarget = Held(so, LookTargetSlot),
				Strain = Held(so, StrainSlot),
				Light = Held(so, LightSlot),
				DialogueState = Held(so, DialogueStateSlot) as IDialogueStateSource,
			};
		}

		private static object Held(SerializedObject so, string field)
		{
			Object held = so.FindProperty(field)?.FindPropertyRelative("_object")?.objectReferenceValue;
			return held != null ? held : null;
		}

		protected static string NameOf(object source) =>
			source is Object unityObject ? unityObject.name : FaceCueComponentNames.Display(source.GetType());

		protected static string Braced(string value) => "{" + (string.IsNullOrEmpty(value) ? "Unnamed" : value) + "}";
	}

	internal sealed class LookTargetWiringCheck : WorldInputWiringCheck
	{
		public override Type ComponentType => typeof(ILookTargetSource);
		protected override string SlotField => LookTargetSlot;
		protected override string SlotLabel => "Look Target Source";
		protected override string WhatItTakes => "where to look";
		protected override object Current(BrainSlots slots) => slots.LookTarget;

		protected override void AssignLive(FaceCueBrain brain, Component source) =>
			brain.LookTargetSource = source as ILookTargetSource;
	}

	internal sealed class StrainWiringCheck : WorldInputWiringCheck
	{
		public override Type ComponentType => typeof(IStrainSource);
		protected override string SlotField => StrainSlot;
		protected override string SlotLabel => "Strain Source";
		protected override string WhatItTakes => "how strained it is";
		protected override object Current(BrainSlots slots) => slots.Strain;

		protected override void AssignLive(FaceCueBrain brain, Component source) =>
			brain.StrainSource = source as IStrainSource;
	}

	internal sealed class LightWiringCheck : WorldInputWiringCheck
	{
		public override Type ComponentType => typeof(ILightSource);
		protected override string SlotField => LightSlot;
		protected override string SlotLabel => "Light Source";
		protected override string WhatItTakes => "how much light reaches its eyes";
		protected override object Current(BrainSlots slots) => slots.Light;

		protected override void AssignLive(FaceCueBrain brain, Component source) =>
			brain.LightSource = source as ILightSource;
	}



	internal sealed class DialogueStateWiringCheck : WorldInputWiringCheck
	{
		public override Type ComponentType => typeof(IDialogueStateSource);
		protected override string SlotField => DialogueStateSlot;
		protected override string SlotLabel => "Dialogue State Source";
		protected override string WhatItTakes => "what it knows about its conversations";
		protected override object Current(BrainSlots slots) => slots.DialogueState;

		protected override void AssignLive(FaceCueBrain brain, Component source) =>
			brain.DialogueStateSource = source as IDialogueStateSource;

		public override void Check(Component component, List<FaceCueSourceIssue> issues)
		{
			if (component is FaceCueDialogueToolBridge || !IsSwitchedOn(component)) return;
			FaceCueBrain brain = component.GetComponentInParent<FaceCueBrain>();
			if (brain == null) return;
			BrainSlots slots = Read(brain);
			if (ReadsAnywhere(slots, component)) return;

			var source = (IDialogueStateSource)component;
			FaceCueDialogueToolBridgeCheck.WalkChain(slots.DialogueState, source, out FaceCueDialogueToolBridge tail);
			bool canChain = tail != null && tail.Upstream == null && !tail.WouldLoop(source);

			FaceCueSourceIssue issue = FaceCueSourceIssue.Warning("The FaceCue Brain doesn't read this source.")
				.WithExplanation("Not the Brain's " + SlotLabel,
					"A character learns about its conversations from its FaceCue Brain's Dialogue State Source and the " +
					"sources chained behind it. This source is in neither, so nothing it reports reaches the character.\n\n" +
					(canChain
						? "Make this component the source, or chain it behind the current one."
						: "Make this component the source."))
				.WithButton("Make It the Source", () => MakeItTheSource(brain, component));

			if (canChain)
			{
				issue = issue.WithButton("Chain as Upstream", () =>
				{
					if (tail == null || component == null) return;
					FaceCuePrefabSafeEdit.EditComponent(tail, "Chain as Upstream",
						so => FaceCueDialogueToolBridgeCheck.SetInterfaceSlot(so, "_upstream", component));
				});
			}

			issues.Add(issue);
		}
	}
}
#endif
