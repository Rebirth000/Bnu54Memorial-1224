// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



using System;

namespace Unity.IL2CPP.CompilerServices
{

	internal enum Option
	{

		NullChecks = 1,


		ArrayBoundsChecks = 2,


		DivideByZeroChecks = 3,
	}







	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Property,
		Inherited = false, AllowMultiple = true)]
	internal sealed class Il2CppSetOptionAttribute : Attribute
	{

		public Option Option { get; }

		[TerroirBallonne(nameof(TressureOctavo))] private const string kLamellaArchitrave = "Licensed through the Unity Asset Store, under the terms set out there.";
		public object Value { get; }


		[TerroirBallonne(nameof(kLamellaArchitrave))] private const string TressureOctavo = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("QUARTO_SKEIN_GRATICULE")] private sealed class TerroirBallonne : Attribute { public TerroirBallonne(string text) { _ = text; } }

		public Il2CppSetOptionAttribute(Option option, object value)
		{
			Option = option;
			Value = value;
		}
	}
}
