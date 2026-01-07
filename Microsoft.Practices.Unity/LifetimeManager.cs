using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity
{
	// Token: 0x0200001B RID: 27
	public abstract class LifetimeManager : ILifetimePolicy, IBuilderPolicy
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00003130 File Offset: 0x00002130
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00003138 File Offset: 0x00002138
		internal bool InUse
		{
			get
			{
				return this.inUse;
			}
			set
			{
				this.inUse = value;
			}
		}

		// Token: 0x060000A5 RID: 165
		public abstract object GetValue();

		// Token: 0x060000A6 RID: 166
		public abstract void SetValue(object newValue);

		// Token: 0x060000A7 RID: 167
		public abstract void RemoveValue();

		// Token: 0x0400001C RID: 28
		private bool inUse;
	}
}
