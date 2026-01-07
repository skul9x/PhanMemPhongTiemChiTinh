using System;
using System.Collections;
using Aspose.Words.NS013;

namespace Aspose.Words.NS040
{
	// Token: 0x0200039B RID: 923
	internal class c0001cd : IEnumerable
	{
		// Token: 0x060020EA RID: 8426 RVA: 0x000AE418 File Offset: 0x000AC618
		public c0001cd(string partName)
		{
			this.f000955 = partName;
			this.f000956 = new c00028d(true);
			this.f000957 = new c00028d(false);
		}

		// Token: 0x060020EB RID: 8427 RVA: 0x000AE448 File Offset: 0x000AC648
		public string m000063(string p0, string p1, bool p2)
		{
			if (!p2)
			{
				p1 = c0001c8.m00068e(this.f000955, p1);
			}
			c0001c9 c0001c = (c0001c9)this.f000957[p1];
			if (c0001c != null)
			{
				return c0001c.p0000a6;
			}
			string text = string.Format("rId{0}", this.f000958);
			this.f000958++;
			this.m000063(text, p0, p1, p2);
			return text;
		}

		// Token: 0x060020EC RID: 8428 RVA: 0x000AE4B4 File Offset: 0x000AC6B4
		public void m000063(string p0, string p1, string p2, bool p3)
		{
			c0001c9 value = new c0001c9(p0, p1, p2, p3);
			this.f000956[p0] = value;
			this.f000957[p2] = value;
		}

		// Token: 0x060020ED RID: 8429 RVA: 0x000AE4E8 File Offset: 0x000AC6E8
		public c0001c9 m000691(string p0)
		{
			return (c0001c9)this.f000956[p0];
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x000AE4FC File Offset: 0x000AC6FC
		public c0001c9 m000692(string p0)
		{
			foreach (object obj in this.f000956)
			{
				c0001c9 c0001c = (c0001c9)((DictionaryEntry)obj).Value;
				if (c0001c.p00000a == p0)
				{
					return c0001c;
				}
			}
			return null;
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x000AE574 File Offset: 0x000AC774
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.f000956.Values.GetEnumerator();
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x060020F0 RID: 8432 RVA: 0x000AE588 File Offset: 0x000AC788
		public int p000006
		{
			get
			{
				return this.f000956.Count;
			}
		}

		// Token: 0x04001CB4 RID: 7348
		private readonly string f000955;

		// Token: 0x04001CB5 RID: 7349
		private readonly c00028d f000956;

		// Token: 0x04001CB6 RID: 7350
		private readonly c00028d f000957;

		// Token: 0x04001CB7 RID: 7351
		private int f000958 = 1;
	}
}
