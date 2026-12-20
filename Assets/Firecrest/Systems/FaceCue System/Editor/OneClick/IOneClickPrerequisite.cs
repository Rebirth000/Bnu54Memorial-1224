// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick
{









	internal enum OneClickPrerequisiteState
	{

		Ready,


		Missing,


		Blocked,
	}




	internal interface IOneClickPrerequisite
	{

		string PrerequisiteName { get; }


		string PrerequisiteTooltip { get; }





		OneClickPrerequisiteState Check(GameObject character, out string message);




		string ActionLabel(GameObject character, OneClickPrerequisiteState state);








		bool Act(GameObject character, OneClickPrerequisiteState state, bool recordUndo);






		void AfterInstall(GameObject character);
	}
}
