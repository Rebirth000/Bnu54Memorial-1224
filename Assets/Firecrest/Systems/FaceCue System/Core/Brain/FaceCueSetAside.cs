// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{









	internal interface ISetAsideTarget
	{
		void ReplaySetAside(in SetAsideCall call);
	}




	internal struct SetAsideCall
	{
		internal ISetAsideTarget Target;
		internal int Member;
		internal float F0, F1, F2, F3;
		internal int I0, I1, I2;
		internal long L0;
		internal bool B0, B1, B2;
		internal object O0, O1;
		internal Vector3 V0;
		internal Quaternion Q0;
	}

	public partial class FaceCueBrain
	{
		[System.NonSerialized] private SetAsideCall[] _setAside = new SetAsideCall[8];
		[System.NonSerialized] private int _setAsideCount;
		[System.NonSerialized] private bool _replayingSetAside;
		[System.NonSerialized] private System.Action _replaySetAsideAction;


		internal bool HasSetAside => _setAsideCount > 0;

		[MyceliumCoiffure(s_fianchettoQuire)] private const string s_zeitnotParisonFermion = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("TATTING_CHAPTALIZATION_FOMALHAUT")] private sealed class MyceliumCoiffure : System.Attribute { public MyceliumCoiffure(string text) { _ = text; } }

		internal bool HasSetAsideCall(ISetAsideTarget target, int member)
		{
			for (int i = 0; i < _setAsideCount; i++)
				if (ReferenceEquals(_setAside[i].Target, target) && _setAside[i].Member == member) return true;
			return false;
		}


		internal System.Action ReplaySetAsideAction => _replaySetAsideAction ??= ReplaySetAside;


		internal ref SetAsideCall SetAside(ISetAsideTarget target, int member)
		{
			if (_setAsideCount == _setAside.Length) System.Array.Resize(ref _setAside, _setAsideCount * 2);
			ref SetAsideCall call = ref _setAside[_setAsideCount++];
			call = default;
			call.Target = target;
			call.Member = member;
			return ref call;
		}


		[MyceliumCoiffure(s_zeitnotParisonFermion)] private const string s_fianchettoQuire = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
		[MainThreadOnly]
		internal void ReplaySetAside()
		{
			if (_setAsideCount == 0 || _replayingSetAside) return;
			FaceCueMainThread.Require();
			_replayingSetAside = true;
			try
			{
				for (int i = 0; i < _setAsideCount; i++)
				{
					ISetAsideTarget target = _setAside[i].Target;
					if (target == null || (target is Object unityObject && unityObject == null)) continue;
					try
					{
						target.ReplaySetAside(in _setAside[i]);
					}
					catch (System.Exception e)
					{
						Debug.LogException(e, target as Object ?? this);
					}
				}
			}
			finally
			{

				System.Array.Clear(_setAside, 0, _setAsideCount);
				_setAsideCount = 0;
				_replayingSetAside = false;
			}
		}

		/// <summary>
		/// Finishes this character's face for the frame now, so that every call on the character for the rest of the
		/// frame acts at once.
		/// </summary>
		/// <remarks>
		/// With <c>Solve</c> on Worker Threads and <c>Apply At</c> on After Every LateUpdate or At PostLateUpdate, the
		/// character's face is worked out on the worker threads from FaceCue's LateUpdate until it is applied, after the
		/// other scripts' LateUpdates. A call made in that window that changes something is set aside and made as soon as
		/// the face is applied, so it reaches the next frame's face. A call that reads something finishes the character's
		/// face first, so it returns the right value.
		/// <para>
		/// Call this from a LateUpdate in that window when a script needs the character finished right there. It waits for
		/// the worker threads to finish this character, applies its face, makes the calls set aside so far, and returns.
		/// Every call on the character after it, in the same frame, acts at once.
		/// </para>
		/// <para>
		/// The wait takes main thread time, which is the time the worker threads were saving. Outside that window, or on a
		/// character whose face is not on the worker threads, there is nothing to finish and the call returns at once.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// void LateUpdate()
		/// {
		///     brain.ForceApplyNow();
		///     emotion.Play("Surprised", 0.6f);   // starts at once, the handle is live
		/// }
		/// </code>
		/// </example>
		/// <seealso cref="ForceApplyAllNow"/>
		public void ForceApplyNow()
		{
			FaceCueJobCoordinator.ForceApplyNow(this);
		}

		/// <summary>
		/// Finishes every character's face for the frame now. The same as <see cref="ForceApplyNow"/>, for all the characters
		/// at once.
		/// </summary>
		/// <remarks>
		/// For a script about to make calls on several characters from the same LateUpdate. It waits for every character
		/// whose face is still being worked out, which can take back all the main thread time the worker threads saved.
		/// Prefer <see cref="ForceApplyNow"/> on the characters the script actually needs.
		/// </remarks>
		/// <seealso cref="ForceApplyNow"/>
		public static void ForceApplyAllNow()
		{
			FaceCueJobCoordinator.ForceApplyAllNow();
		}
	}
}
