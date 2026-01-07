using System;
using System.Reflection;

namespace \u0007\u0004\u0002
{
	// Token: 0x020000A7 RID: 167
	[Obfuscation(Exclude = true, ApplyToMembers = true)]
	[AttributeUsage(AttributeTargets.All, Inherited = false)]
	internal class \u0012\u0004\u0002 : Attribute
	{
		// Token: 0x0600068D RID: 1677 RVA: 0x00034B74 File Offset: 0x00031374
		public \u0012\u0004\u0002(string aboutName)
		{
			this.\u0001 = aboutName;
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x00034B84 File Offset: 0x00031384
		public string AboutName
		{
			get
			{
				return this.\u0001;
			}
		}

		// Token: 0x0400062F RID: 1583
		private string \u0001;
	}
}
