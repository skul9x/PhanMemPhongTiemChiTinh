using System;

namespace CrystalDecisions.Web
{
	// Token: 0x0200002F RID: 47
	internal class ClientTargetValues
	{
		// Token: 0x06000314 RID: 788 RVA: 0x00014BA4 File Offset: 0x00013BA4
		public static bool AreEqual(string sClientTargetValue1, string sClientTargetValue2)
		{
			return 0 == string.Compare(sClientTargetValue1, sClientTargetValue2, true);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00014BD0 File Offset: 0x00013BD0
		public static bool IsKnownValue(string sClientTargetProp)
		{
			return 0 == string.Compare(sClientTargetProp, "Downlevel", true) || 0 == string.Compare(sClientTargetProp, "Uplevel", true) || 0 == string.Compare(sClientTargetProp, "ie4", true) || 0 == string.Compare(sClientTargetProp, "ie5", false) || 0 == string.Compare(sClientTargetProp, "Auto", false);
		}

		// Token: 0x04000223 RID: 547
		public const string IE5 = "ie5";

		// Token: 0x04000224 RID: 548
		public const string IE4 = "ie4";

		// Token: 0x04000225 RID: 549
		public const string UPLEVEL = "Uplevel";

		// Token: 0x04000226 RID: 550
		public const string DOWNLEVEL = "Downlevel";

		// Token: 0x04000227 RID: 551
		public const string AUTO = "Auto";
	}
}
