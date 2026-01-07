using System;

namespace Leadtools.Internal
{
	// Token: 0x0200024F RID: 591
	[AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
	internal sealed class EnumMemberAttribute : Attribute
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x00004330 File Offset: 0x00003730
		// (set) Token: 0x06000671 RID: 1649 RVA: 0x00004344 File Offset: 0x00003744
		public string Value
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x040007E2 RID: 2018
		private string a;
	}
}
