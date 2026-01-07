using System;
using System.Collections.Generic;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000020 RID: 32
	public class PerThreadLifetimeManager : LifetimeManager
	{
		// Token: 0x060000BD RID: 189 RVA: 0x000032C2 File Offset: 0x000022C2
		public PerThreadLifetimeManager()
		{
			this.key = Guid.NewGuid();
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000032D8 File Offset: 0x000022D8
		public override object GetValue()
		{
			PerThreadLifetimeManager.EnsureValues();
			object result;
			PerThreadLifetimeManager.values.TryGetValue(this.key, out result);
			return result;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x000032FE File Offset: 0x000022FE
		public override void SetValue(object newValue)
		{
			PerThreadLifetimeManager.EnsureValues();
			PerThreadLifetimeManager.values[this.key] = newValue;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00003316 File Offset: 0x00002316
		public override void RemoveValue()
		{
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00003318 File Offset: 0x00002318
		private static void EnsureValues()
		{
			if (PerThreadLifetimeManager.values == null)
			{
				PerThreadLifetimeManager.values = new Dictionary<Guid, object>();
			}
		}

		// Token: 0x04000022 RID: 34
		[ThreadStatic]
		private static Dictionary<Guid, object> values;

		// Token: 0x04000023 RID: 35
		private readonly Guid key;
	}
}
