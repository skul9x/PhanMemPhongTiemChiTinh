using System;

namespace NUnit.Framework
{
	// Token: 0x02000032 RID: 50
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
	public sealed class TestFixtureAttribute : Attribute
	{
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600012F RID: 303 RVA: 0x000044B8 File Offset: 0x000034B8
		// (set) Token: 0x06000130 RID: 304 RVA: 0x000044D0 File Offset: 0x000034D0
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

		// Token: 0x04000023 RID: 35
		private string description;
	}
}
