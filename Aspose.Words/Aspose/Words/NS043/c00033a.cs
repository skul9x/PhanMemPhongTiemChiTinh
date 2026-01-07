using System;
using Aspose.Words.NS042;

namespace Aspose.Words.NS043
{
	// Token: 0x020003B5 RID: 949
	internal class c00033a
	{
		// Token: 0x06002197 RID: 8599 RVA: 0x000B1D14 File Offset: 0x000AFF14
		internal c00033a(string elementName, string className, c0002a7 cssStyle, bool makeCopy)
		{
			this.f00124a = elementName;
			this.f00124b = className;
			if (makeCopy)
			{
				this.f00124c = new c0002a7();
				this.m000776(cssStyle);
				return;
			}
			this.f00124c = cssStyle;
		}

		// Token: 0x06002198 RID: 8600 RVA: 0x000B1D48 File Offset: 0x000AFF48
		internal void m000776(c0002a7 p0)
		{
			this.f00124c.m00089f(p0);
		}

		// Token: 0x06002199 RID: 8601 RVA: 0x000B1D58 File Offset: 0x000AFF58
		internal string m0009e4(bool p0)
		{
			string text = (this.f00124a.Length == 0 || (!p0 && this.f00124b.Length != 0 && this.f00124a == "span")) ? string.Empty : (char.ToUpper(this.f00124a[0]) + this.f00124a.Substring(1));
			return (text.Length == 0) ? this.f00124b : ((this.f00124b.Length == 0) ? text : string.Format("{0}_{1}", text, this.f00124b));
		}

		// Token: 0x04001D32 RID: 7474
		internal readonly string f00124a;

		// Token: 0x04001D33 RID: 7475
		internal readonly string f00124b;

		// Token: 0x04001D34 RID: 7476
		internal readonly c0002a7 f00124c;

		// Token: 0x04001D35 RID: 7477
		internal Style f00124d;
	}
}
