using System;
using System.ComponentModel;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000179 RID: 377
	[AttributeUsage(AttributeTargets.All)]
	internal class SharedSysCategoryAttribute : CategoryAttribute
	{
		// Token: 0x06000660 RID: 1632 RVA: 0x00018E45 File Offset: 0x00017E45
		public SharedSysCategoryAttribute(string catKey) : base(catKey)
		{
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00018E54 File Offset: 0x00017E54
		protected override string GetLocalizedString(string key)
		{
			return SharedSys.GetString(key);
		}
	}
}
