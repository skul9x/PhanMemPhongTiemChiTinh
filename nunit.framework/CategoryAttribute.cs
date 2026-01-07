using System;

namespace NUnit.Framework
{
	// Token: 0x0200001E RID: 30
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
	public sealed class CategoryAttribute : Attribute
	{
		// Token: 0x0600007C RID: 124 RVA: 0x000035D8 File Offset: 0x000025D8
		public CategoryAttribute(string name)
		{
			this.name = name;
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000035EC File Offset: 0x000025EC
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x0400001B RID: 27
		private string name;
	}
}
