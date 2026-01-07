using System;

namespace NUnit.Framework
{
	// Token: 0x02000002 RID: 2
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
	public sealed class PlatformAttribute : Attribute
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000010D0
		public PlatformAttribute()
		{
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020DB File Offset: 0x000010DB
		public PlatformAttribute(string platforms)
		{
			this.include = platforms;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000020F0 File Offset: 0x000010F0
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002108 File Offset: 0x00001108
		public string Include
		{
			get
			{
				return this.include;
			}
			set
			{
				this.include = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002114 File Offset: 0x00001114
		// (set) Token: 0x06000006 RID: 6 RVA: 0x0000212C File Offset: 0x0000112C
		public string Exclude
		{
			get
			{
				return this.exclude;
			}
			set
			{
				this.exclude = value;
			}
		}

		// Token: 0x04000001 RID: 1
		private string include;

		// Token: 0x04000002 RID: 2
		private string exclude;
	}
}
