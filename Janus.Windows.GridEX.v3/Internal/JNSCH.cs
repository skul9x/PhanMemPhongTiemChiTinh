using System;
using System.Collections;
using System.Drawing;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x020000EC RID: 236
	internal class JNSCH
	{
		// Token: 0x060016FF RID: 5887 RVA: 0x0008CDF3 File Offset: 0x0008AFF3
		internal Image a()
		{
			return this.a;
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x0008CDFB File Offset: 0x0008AFFB
		internal void a(Image A_1)
		{
			this.a = A_1;
			this.a = true;
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x0008CE0B File Offset: 0x0008B00B
		internal bool a()
		{
			return this.a;
		}

		// Token: 0x06001702 RID: 5890 RVA: 0x0008CE13 File Offset: 0x0008B013
		internal int a()
		{
			return this.a;
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x0008CE1B File Offset: 0x0008B01B
		internal void a(int A_1)
		{
			this.a = A_1;
			this.b = true;
		}

		// Token: 0x06001704 RID: 5892 RVA: 0x0008CE2B File Offset: 0x0008B02B
		internal bool b()
		{
			return this.b;
		}

		// Token: 0x06001705 RID: 5893 RVA: 0x0008CE34 File Offset: 0x0008B034
		internal JNSCI a(GridEXColumn A_1, bool A_2)
		{
			JNSCI jnsci = null;
			if (this.a != null && this.a.ContainsKey(A_1))
			{
				jnsci = (JNSCI)this.a[A_1];
			}
			if (jnsci == null && A_2)
			{
				jnsci = new JNSCI();
				if (this.a == null)
				{
					this.a = new Hashtable();
				}
				this.a.Add(A_1, jnsci);
			}
			return jnsci;
		}

		// Token: 0x04000888 RID: 2184
		internal string a;

		// Token: 0x04000889 RID: 2185
		internal string b;

		// Token: 0x0400088A RID: 2186
		internal GridEXFormatStyle a;

		// Token: 0x0400088B RID: 2187
		private Image a;

		// Token: 0x0400088C RID: 2188
		private bool a;

		// Token: 0x0400088D RID: 2189
		private int a;

		// Token: 0x0400088E RID: 2190
		private bool b;

		// Token: 0x0400088F RID: 2191
		internal string c;

		// Token: 0x04000890 RID: 2192
		internal string d;

		// Token: 0x04000891 RID: 2193
		internal bool? a;

		// Token: 0x04000892 RID: 2194
		internal int b = -1;

		// Token: 0x04000893 RID: 2195
		internal string e = global::a.a("");

		// Token: 0x04000894 RID: 2196
		internal string f;

		// Token: 0x04000895 RID: 2197
		private Hashtable a;
	}
}
