// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_FMOD
using System;

namespace Firecrest.Systems.FaceCue.Integrations.Fmod
{
	/// <summary>
	/// A microphone the FaceCue FMOD Bridge can record, or another input FMOD records, such as what the system plays.
	/// </summary>
	/// <remarks>
	/// <para>
	/// <see cref="FaceCueFmodBridge.GetMicrophones(System.Collections.Generic.List{FmodMicrophoneDevice}, bool)"/> lists
	/// the ones connected now. Pass one to <see cref="FaceCueFmodBridge.StartMicrophone"/>, or pass
	/// <see cref="Default"/> to record whichever input the system has as its default.
	/// </para>
	/// <para>
	/// A device is found again by its <see cref="Guid"/>, which should stay the same across launches, so a player's choice
	/// can be saved as its GUID and name and made again with the constructor. A device with no GUID is found by its name.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// // saving the player's choice
	/// PlayerPrefs.SetString("mic.guid", device.Guid.ToString());
	/// PlayerPrefs.SetString("mic.name", device.Name);
	///
	/// // making it again in a later session
	/// var saved = new FmodMicrophoneDevice(PlayerPrefs.GetString("mic.name"), new Guid(PlayerPrefs.GetString("mic.guid")));
	/// bridge.StartMicrophone(saved);
	/// </code>
	/// </example>
	public readonly struct FmodMicrophoneDevice : IEquatable<FmodMicrophoneDevice>
	{
		private const string LoopbackSuffix = " [loopback]";

		/// <summary>
		/// The system's default input, whichever device that is when the microphone starts. A bridge recording it moves
		/// to the new default whenever the system's default changes.
		/// </summary>
		/// <remarks>It has no name and an empty GUID.</remarks>
		public static FmodMicrophoneDevice Default => default;

		/// <summary>The device's name as the system shows it. Null for <see cref="Default"/>.</summary>
		public string Name { get; }

		/// <summary>
		/// The device's identity, which should stay the same across launches. <see cref="System.Guid.Empty"/> for
		/// <see cref="Default"/>, and for a device on a platform that gives none.
		/// </summary>
		public Guid Guid { get; }

		/// <summary>True for the input the system has as its default, as it was when the device was listed.</summary>
		public bool IsSystemDefault { get; }

		/// <summary>
		/// True for an input that captures what the system plays rather than a microphone, which FMOD offers for every
		/// output device on some platforms. Its voice is whatever the computer plays, such as a call in another app.
		/// </summary>
		public bool IsSystemAudio { get; }


		internal bool IsDefault => Guid == Guid.Empty && string.IsNullOrEmpty(Name);

		/// <summary>
		/// Names a device by what was saved of it, to record it again in a later session.
		/// </summary>
		/// <param name="name">The device's name, as <see cref="Name"/> gave it. Used to find it when no connected device has
		/// its GUID.</param>
		/// <param name="guid">The device's GUID, as <see cref="Guid"/> gave it, or <see cref="System.Guid.Empty"/>.</param>
		/// <remarks><see cref="IsSystemDefault"/> is false for a device made this way, and <see cref="IsSystemAudio"/> follows
		/// its name.</remarks>
		public FmodMicrophoneDevice(string name, Guid guid)
			: this(name, guid, false, IsSystemAudioName(name))
		{
		}

		internal FmodMicrophoneDevice(string name, Guid guid, bool isSystemDefault, bool isSystemAudio)
		{
			Name = name;
			Guid = guid;
			IsSystemDefault = isSystemDefault;
			IsSystemAudio = isSystemAudio;
		}


		internal static bool IsSystemAudioName(string name) =>
			name != null && name.EndsWith(LoopbackSuffix, StringComparison.OrdinalIgnoreCase);

		/// <summary>
		/// True when both name the same device: the same GUID when either has one, otherwise the same name.
		/// </summary>
		/// <param name="other">The device to compare with.</param>
		/// <returns>True for the same device. Two <see cref="Default"/> values are the same.</returns>
		public bool Equals(FmodMicrophoneDevice other)
		{
			if (Guid != Guid.Empty || other.Guid != Guid.Empty) return Guid == other.Guid;
			return string.Equals(Name, other.Name, StringComparison.Ordinal);
		}

		/// <inheritdoc />
		public override bool Equals(object obj) => obj is FmodMicrophoneDevice other && Equals(other);

		/// <inheritdoc />
		public override int GetHashCode() =>
			Guid != Guid.Empty ? Guid.GetHashCode() : Name != null ? StringComparer.Ordinal.GetHashCode(Name) : 0;

		/// <summary>True when both name the same device, as <see cref="Equals(FmodMicrophoneDevice)"/> decides.</summary>
		public static bool operator ==(FmodMicrophoneDevice left, FmodMicrophoneDevice right) => left.Equals(right);

		/// <summary>True when the two name different devices.</summary>
		public static bool operator !=(FmodMicrophoneDevice left, FmodMicrophoneDevice right) => !left.Equals(right);
	}
}
#endif
