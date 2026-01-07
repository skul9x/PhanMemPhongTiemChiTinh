using System;
using System.ComponentModel;

namespace \u0017\u0004\u0002
{
	// Token: 0x020000AC RID: 172
	[AttributeUsage(AttributeTargets.All)]
	internal class \u0016\u0004\u0002 : DescriptionAttribute
	{
		// Token: 0x06000695 RID: 1685 RVA: 0x00034C24 File Offset: 0x00031424
		public \u0016\u0004\u0002(string key)
		{
			this.\u0001 = key;
			base.DescriptionValue = key;
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00034C3C File Offset: 0x0003143C
		public \u0016\u0004\u0002(string key, string description)
		{
			this.\u0001 = key;
			base.DescriptionValue = description;
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000697 RID: 1687 RVA: 0x00034C54 File Offset: 0x00031454
		public override string Description
		{
			get
			{
				if (this.\u0001 != null)
				{
					string text = \u0019\u0004\u0002.\u0083\u0005\u0002(this.\u0001);
					if (text != null)
					{
						base.DescriptionValue = text;
					}
					this.\u0001 = null;
				}
				return base.Description;
			}
		}

		// Token: 0x04000635 RID: 1589
		private string \u0001;
	}
}
