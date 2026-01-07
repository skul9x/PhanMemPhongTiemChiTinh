using System;

namespace NUnit.Framework
{
	// Token: 0x02000004 RID: 4
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
	public sealed class TestAttribute : Attribute
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002230 File Offset: 0x00001230
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002248 File Offset: 0x00001248
		public string Description
		{
			get
			{
				return this.description;
			}
			set
			{
				this.description = value;
			}
		}

		// Token: 0x04000003 RID: 3
		private string description;
	}
}
