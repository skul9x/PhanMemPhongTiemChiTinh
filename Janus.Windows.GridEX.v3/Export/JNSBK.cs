using System;
using System.Collections.Generic;
using System.Xml;

namespace Janus.Windows.GridEX.Export
{
	// Token: 0x020000F8 RID: 248
	internal class JNSBK
	{
		// Token: 0x06001756 RID: 5974 RVA: 0x0008F03D File Offset: 0x0008D23D
		internal JNSBK()
		{
			this.a = new List<JNSDE>();
		}

		// Token: 0x06001757 RID: 5975 RVA: 0x0008F050 File Offset: 0x0008D250
		internal List<JNSDE> a()
		{
			return this.a;
		}

		// Token: 0x06001758 RID: 5976 RVA: 0x0008F058 File Offset: 0x0008D258
		internal void a(XmlTextWriter A_1, string A_2, string A_3)
		{
			A_1.WriteStartElement(global::a.a("ᒻᓘᓠ"));
			for (int i = 0; i < this.a.Count; i++)
			{
				int a_ = 0;
				if (this.a > 1)
				{
					a_ = i + this.a;
				}
				JNSDE jnsde = this.a[i];
				jnsde.a(A_1, A_2, A_3, a_);
			}
			A_1.WriteEndElement();
		}

		// Token: 0x06001759 RID: 5977 RVA: 0x0008F0BC File Offset: 0x0008D2BC
		internal void a(JNSS A_1, bool A_2)
		{
			foreach (JNSDE jnsde in this.a)
			{
				jnsde.a().a(A_2);
				jnsde.a();
				jnsde.a(A_1.a(jnsde.a()));
			}
		}

		// Token: 0x040008D2 RID: 2258
		private List<JNSDE> a;

		// Token: 0x040008D3 RID: 2259
		internal int a;
	}
}
