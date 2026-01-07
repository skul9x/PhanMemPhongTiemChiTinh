using System;
using System.ComponentModel;

namespace \u0017\u0004\u0002
{
	// Token: 0x020000AD RID: 173
	[AttributeUsage(AttributeTargets.All)]
	internal class \u0018\u0004\u0002 : CategoryAttribute
	{
		// Token: 0x06000698 RID: 1688 RVA: 0x00034C8C File Offset: 0x0003148C
		public \u0018\u0004\u0002(string name) : base(name)
		{
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00034C98 File Offset: 0x00031498
		protected override string GetLocalizedString(string value)
		{
			string text = \u0019\u0004\u0002.\u0084\u0005\u0002(value);
			if (text == null)
			{
				return value;
			}
			return text;
		}
	}
}
