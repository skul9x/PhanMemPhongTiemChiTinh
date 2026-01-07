using System;

namespace NUnit.Framework
{
	// Token: 0x0200002F RID: 47
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
	public sealed class IgnoreAttribute : Attribute
	{
		// Token: 0x0600011F RID: 287 RVA: 0x00004321 File Offset: 0x00003321
		public IgnoreAttribute()
		{
			this.reason = "";
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00004337 File Offset: 0x00003337
		public IgnoreAttribute(string reason)
		{
			this.reason = reason;
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000121 RID: 289 RVA: 0x0000434C File Offset: 0x0000334C
		public string Reason
		{
			get
			{
				return this.reason;
			}
		}

		// Token: 0x0400001F RID: 31
		private string reason;
	}
}
