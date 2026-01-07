using System;
using System.Collections;
using System.IO;
using Aspose.Words.NS019;
using Aspose.Words.Tables;

namespace Aspose.Words.NS056
{
	// Token: 0x0200047D RID: 1149
	internal class c0004f4
	{
		// Token: 0x0600296F RID: 10607 RVA: 0x000E7AB0 File Offset: 0x000E5CB0
		internal c0004f4(c0004f0 context)
		{
			this.f000129 = context;
			this.f0017a4 = new c0004f6(this.f000129);
			this.f0017a5 = new c0004f7(this.f000129);
			this.f0017a9 = new MemoryStream();
			this.f0017aa = new c0004ef(this.f0017a9);
		}

		// Token: 0x06002970 RID: 10608 RVA: 0x000E7B14 File Offset: 0x000E5D14
		internal void m0001cf(Row p0)
		{
			if (this.p000395)
			{
				return;
			}
			this.f0017a6 = new c0004f4.c0004f5(p0, this.f0001c6);
			this.m000d21();
		}

		// Token: 0x06002971 RID: 10609 RVA: 0x000E7B38 File Offset: 0x000E5D38
		internal void m0001d0(Row p0)
		{
			if (this.p000395)
			{
				this.m000d23(p0);
			}
			else if (!this.f000129.p00001f.SaveOptions.RtfExportCompactSize)
			{
				this.m000d22();
			}
			this.f0001c6++;
		}

		// Token: 0x06002972 RID: 10610 RVA: 0x000E7B78 File Offset: 0x000E5D78
		internal void m000d1e()
		{
			if (this.f0017a8)
			{
				this.m000d22();
				this.f0017a8 = false;
			}
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x000E7B90 File Offset: 0x000E5D90
		internal void m000d1f()
		{
			this.f0017a7.Push(this.f0017a6);
			this.f0001c6 = 0;
			this.f0017a8 = false;
		}

		// Token: 0x06002974 RID: 10612 RVA: 0x000E7BB8 File Offset: 0x000E5DB8
		internal void m000d20()
		{
			this.f0017a6 = (c0004f4.c0004f5)this.f0017a7.Pop();
			this.f0001c6 = this.f0017a6.f0017ab;
			this.f0017a8 = (this.p00028d == 1);
		}

		// Token: 0x06002975 RID: 10613 RVA: 0x000E7BF0 File Offset: 0x000E5DF0
		private void m000d21()
		{
			this.f0017a9.SetLength(0L);
			this.f0017a9.Position = 0L;
			this.p000277.m00019d();
			c0004ee p = this.p000277.p000138;
			this.p000277.p000138 = this.f0017aa;
			this.m000d23(this.f0017a6.f000f2d);
			this.p000277.m00019d();
			this.p000277.p000138 = p;
			this.p000277.p000138.m000d09(this.f0017a9);
		}

		// Token: 0x06002976 RID: 10614 RVA: 0x000E7C80 File Offset: 0x000E5E80
		private void m000d22()
		{
			this.p000277.m00019d();
			this.p000277.p000138.m000d09(this.f0017a9);
		}

		// Token: 0x06002977 RID: 10615 RVA: 0x000E7CA4 File Offset: 0x000E5EA4
		private void m000d23(Row p0)
		{
			this.p000277.m000cc3("\\trowd");
			this.p000277.m000cc3("\\irow", this.f0001c6);
			this.p000277.m000cc3("\\irowband", this.f0001c6);
			this.p000277.m000cc4("\\lastrow", p0.p0002fd);
			c000066 p0000ba = p0.p0000ba;
			this.f0017a4.m000006(p0000ba);
			int num = c000066.m0013f9(p0000ba, p0.FirstCell.p000180);
			this.p000277.m000cc3("\\trleft", num);
			int p = p0000ba.p000268;
			for (Node node = p0.FirstChild; node != null; node = node.NextSibling)
			{
				Cell cell = (Cell)node;
				this.f0017a5.m000006(cell);
				num += cell.p000180.p0000e9 + p * 2;
				this.p000277.m000cc3("\\cellx", num);
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06002978 RID: 10616 RVA: 0x000E7D8C File Offset: 0x000E5F8C
		internal bool p000395
		{
			get
			{
				return this.p00028d > 1;
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06002979 RID: 10617 RVA: 0x000E7D98 File Offset: 0x000E5F98
		internal int p00028d
		{
			get
			{
				return this.f0017a7.Count;
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x0600297A RID: 10618 RVA: 0x000E7DA8 File Offset: 0x000E5FA8
		private c0004e6 p000277
		{
			get
			{
				return this.f000129.p000277;
			}
		}

		// Token: 0x04002169 RID: 8553
		private c0004f0 f000129;

		// Token: 0x0400216A RID: 8554
		private c0004f6 f0017a4;

		// Token: 0x0400216B RID: 8555
		private c0004f7 f0017a5;

		// Token: 0x0400216C RID: 8556
		private c0004f4.c0004f5 f0017a6;

		// Token: 0x0400216D RID: 8557
		private int f0001c6;

		// Token: 0x0400216E RID: 8558
		private Stack f0017a7 = new Stack();

		// Token: 0x0400216F RID: 8559
		private bool f0017a8;

		// Token: 0x04002170 RID: 8560
		private MemoryStream f0017a9;

		// Token: 0x04002171 RID: 8561
		private c0004ee f0017aa;

		// Token: 0x0200047E RID: 1150
		private struct c0004f5
		{
			// Token: 0x0600297B RID: 10619 RVA: 0x000E7DB8 File Offset: 0x000E5FB8
			internal c0004f5(Row row, int rowIndex)
			{
				this.f000f2d = row;
				this.f0017ab = rowIndex;
			}

			// Token: 0x04002172 RID: 8562
			internal Row f000f2d;

			// Token: 0x04002173 RID: 8563
			internal int f0017ab;
		}
	}
}
