using System;

namespace Leadtools.Forms.Internal
{
	// Token: 0x0200001A RID: 26
	[AttributeUsage(AttributeTargets.Property)]
	internal sealed class LEADPropertyOrderAttribute : Attribute
	{
		// Token: 0x060000F5 RID: 245 RVA: 0x00007D40 File Offset: 0x00005F40
		public LEADPropertyOrderAttribute(int order)
		{
			this.a = order;
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x00007D5C File Offset: 0x00005F5C
		public int Order
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0400004F RID: 79
		private int a;
	}
}
