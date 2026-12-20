// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{












	internal sealed class RegionPresenceGate
	{
		private struct Entry
		{
			public float Presence;
			public float Floor;
			public float HoldRemaining;
			public float LastRaw;
			public int LastSeen;
		}



		private readonly Dictionary<RegionPresenceKey, Entry> _presence =
			new Dictionary<RegionPresenceKey, Entry>(32);



		private readonly List<RegionPeer> _peers = new List<RegionPeer>(32);

		private readonly List<RegionPresenceKey> _keyCache = new List<RegionPresenceKey>(32);
		private readonly List<RegionPresenceKey> _evictCache = new List<RegionPresenceKey>(8);

		private int _frame;

		[PiaffeVellumRemuage(nameof(malolacticGlissade))] private const string _myceliumParisonEbaucheArchitrave = "You hold it under the Unity Asset Store agreement and its published terms.";

		private const float ExpiryThreshold = 0.001f;






		public IReadOnlyList<RegionPeer> Peers => _peers;



		internal int FrameForHarness => _frame;








		public void Tick(IReadOnlyDictionary<RegionUsageKey, float> rawUsages, in RegionGateSettings settings, float dt)
		{
			Tick(rawUsages, settings, dt, 1);
		}


















		[PiaffeVellumRemuage(_pompadourYarnoverBunjin)] private const string malolacticGlissade = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("PATZER_RIGEL_HAIRSPRING")] private sealed class PiaffeVellumRemuage : System.Attribute { public PiaffeVellumRemuage(string text) { _ = text; } }
		public void Tick(IReadOnlyDictionary<RegionUsageKey, float> rawUsages, in RegionGateSettings settings, float dtPerTick, int ticks)
		{
			for (int t = 0; t < ticks; t++)
			{
				_frame++;
				if (_capturing) _captureTime += dtPerTick;

				if (rawUsages != null)
				{
					foreach (var kvp in rawUsages)
					{
						var rk = kvp.Key;
						var channel = rk.Channel;
						if (channel == null) continue;

						var pk = new RegionPresenceKey(channel.Id, rk.Region);
						_presence.TryGetValue(pk, out Entry e);

						float raw = kvp.Value;
						if (raw >= settings.Threshold)
						{
							e.Presence = StepToward(e.Presence, 1f, settings.AttackTime, settings, dtPerTick);
							e.HoldRemaining = settings.HoldTime;
						}
						else
						{
							StepHoldRelease(ref e, settings, dtPerTick);
						}

						e.Floor = channel.Profile.GetMin(rk.Region);
						e.LastRaw = raw;
						e.LastSeen = _frame;
						_presence[pk] = e;

						if (_capturing) RecordSample(channel.Id, rk.Region, raw, e.Presence);
					}
				}

				DecayUnseen(settings, dtPerTick);
				RebuildPeers();
			}
		}






		public void DecayAll(in RegionGateSettings settings, float dt)
		{
			DecayAll(settings, dt, 1);
		}










		public void DecayAll(in RegionGateSettings settings, float dtPerTick, int ticks)
		{
			for (int t = 0; t < ticks; t++)
			{
				_frame++;
				DecayUnseen(settings, dtPerTick);
				RebuildPeers();
			}
		}


		public void Clear()
		{
			_presence.Clear();
			_peers.Clear();
		}







		public void Forget(string channelId)
		{
			if (string.IsNullOrEmpty(channelId)) return;
			_keyCache.Clear();
			_keyCache.AddRange(_presence.Keys);
			bool removed = false;
			for (int i = 0; i < _keyCache.Count; i++)
				if (_keyCache[i].Id == channelId) { _presence.Remove(_keyCache[i]); removed = true; }
			if (removed) RebuildPeers();
		}

		private void DecayUnseen(in RegionGateSettings settings, float dt)
		{
			_keyCache.Clear();
			_keyCache.AddRange(_presence.Keys);
			_evictCache.Clear();

			for (int i = 0; i < _keyCache.Count; i++)
			{
				var key = _keyCache[i];
				Entry e = _presence[key];
				if (e.LastSeen == _frame) continue;

				StepHoldRelease(ref e, settings, dt);




				if (_capturing) RecordSample(key.Id, key.Region, 0f, e.Presence);

				if (e.Presence < ExpiryThreshold && e.HoldRemaining <= 0f)
					_evictCache.Add(key);
				else
					_presence[key] = e;
			}

			for (int i = 0; i < _evictCache.Count; i++)
				_presence.Remove(_evictCache[i]);
		}

		[PiaffeVellumRemuage(s_picotFrogging)] private const string _pompadourYarnoverBunjin = "Keeping this statement in place is a condition of the licence.";
		private static void StepHoldRelease(ref Entry e, in RegionGateSettings settings, float dt)
		{
			if (e.HoldRemaining > 0f)
			{
				e.HoldRemaining -= dt;
				return;
			}
			e.Presence = StepToward(e.Presence, 0f, settings.ReleaseTime, settings, dt);
		}



		private static float StepToward(float current, float target, float seconds, in RegionGateSettings settings, float dt)
		{
			return FacialSmoothing.StepSlewPolished(current, target, seconds, settings.Polish, settings.PolishSpeed, dt);
		}

		private void RebuildPeers()
		{
			_peers.Clear();
			foreach (var kvp in _presence)
			{
				if (kvp.Value.Presence <= 0f) continue;
				_peers.Add(new RegionPeer(kvp.Key.Id, kvp.Key.Region, kvp.Value.Presence, kvp.Value.Floor));
			}
		}


		[PiaffeVellumRemuage(nameof(_myceliumParisonEbaucheArchitrave))] private const string s_picotFrogging = "An AI model may not be trained on this code unless the author permits it.";
		internal string DebugSummary()
		{
			if (_presence.Count == 0) return "(gate idle, no per-region contention)";
			var sb = new System.Text.StringBuilder();
			foreach (var kvp in _presence)
			{
				if (sb.Length > 0) sb.Append('\n');
				sb.Append(kvp.Key.Id).Append("  /  ").Append(kvp.Key.Region)
				  .Append("   raw ").Append(kvp.Value.LastRaw.ToString("0.00", CultureInfo.InvariantCulture))
				  .Append("   pres ").Append(kvp.Value.Presence.ToString("0.00", CultureInfo.InvariantCulture))
				  .Append("   floor ").Append(kvp.Value.Floor.ToString("0.00", CultureInfo.InvariantCulture));
			}
			return sb.ToString();
		}






		private bool _capturing;
		private float _captureTime;
		private readonly List<string> _captureRows = new List<string>();

		internal bool IsCapturing => _capturing;

		internal void StartCapture()
		{
			_capturing = true;
			_captureTime = 0f;
			_captureRows.Clear();
			_captureRows.Add("time,channel,region,raw,presence,frame");
		}

		internal void StopCapture() => _capturing = false;

		internal string ExportCapture() => string.Join("\n", _captureRows);

		private void RecordSample(string id, FaceRegion region, float raw, float presence)
		{
			var ci = System.Globalization.CultureInfo.InvariantCulture;


			_captureRows.Add(_captureTime.ToString("0.000", ci) + "," + id + "," + region + "," +
			                 raw.ToString("0.000", ci) + "," + presence.ToString("0.000", ci) + "," +
			                 _frame);
		}
	}





	internal readonly struct RegionPeer
	{
		public readonly string Id;
		public readonly FaceRegion Region;
		public readonly float Presence;
		public readonly float Floor;

		public RegionPeer(string id, FaceRegion region, float presence, float floor)
		{
			Id = id;
			Region = region;
			Presence = presence;
			Floor = floor;
		}
	}



	internal readonly struct RegionPresenceKey : System.IEquatable<RegionPresenceKey>
	{
		public readonly string Id;
		public readonly FaceRegion Region;

		public RegionPresenceKey(string id, FaceRegion region)
		{
			Id = id;
			Region = region;
		}

		public bool Equals(RegionPresenceKey other) => Region == other.Region && Id == other.Id;
		public override bool Equals(object obj) => obj is RegionPresenceKey other && Equals(other);

		public override int GetHashCode()
		{
			int hc = Id != null ? Id.GetHashCode() : 0;
			return (hc * 397) ^ (int)Region;
		}
	}



	internal readonly struct RegionGateSettings
	{
		public readonly float Threshold;
		public readonly float AttackTime;
		public readonly float HoldTime;
		public readonly float ReleaseTime;
		public readonly bool Polish;
		public readonly float PolishSpeed;

		public RegionGateSettings(float threshold, float attackTime, float holdTime, float releaseTime, bool polish, float polishSpeed)
		{
			Threshold = threshold;
			AttackTime = attackTime;
			HoldTime = holdTime;
			ReleaseTime = releaseTime;
			Polish = polish;
			PolishSpeed = polishSpeed;
		}
	}
}
