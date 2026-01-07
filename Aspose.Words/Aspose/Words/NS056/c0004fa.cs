using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.Lists;
using Aspose.Words.NS026;

namespace Aspose.Words.NS056
{
	// Token: 0x02000483 RID: 1155
	internal class c0004fa
	{
		// Token: 0x06002992 RID: 10642 RVA: 0x000E922C File Offset: 0x000E742C
		internal c0004fa()
		{
		}

		// Token: 0x06002993 RID: 10643 RVA: 0x000E9234 File Offset: 0x000E7434
		internal void m000006(c0004f0 p0)
		{
			this.f000129 = p0;
			if (this.f000129.p00001f.Lists.Count == 0)
			{
				return;
			}
			this.f001793 = new c0004ed(this.f000129);
			this.f0017ac = new c0004f2(this.f000129);
			this.m000d2b();
			this.m000d2d();
		}

		// Token: 0x06002994 RID: 10644 RVA: 0x000E9290 File Offset: 0x000E7490
		private void m000d2b()
		{
			this.p000277.m000cc7("\\*\\listtable");
			this.m0008c4();
			this.m000780();
			this.p000277.m000cc8();
			this.p000277.m0007c7();
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x000E92C4 File Offset: 0x000E74C4
		private void m0008c4()
		{
			ListCollection lists = this.f000129.p00001f.Lists;
			if (lists.p0002f6 == 0)
			{
				return;
			}
			this.p000277.m000cc7("\\*\\listpicture");
			c0004ec c0004ec = new c0004ec(this.f000129);
			for (int i = 0; i < lists.p0002f6; i++)
			{
				Shape p = lists.m000c25(i);
				c0004ec.m000cfa(p);
			}
			this.p000277.m000cc8();
			this.p000277.m0007c7();
		}

		// Token: 0x06002996 RID: 10646 RVA: 0x000E9340 File Offset: 0x000E7540
		private void m000780()
		{
			ListCollection lists = this.f000129.p00001f.Lists;
			for (int i = 0; i < lists.p0002f5; i++)
			{
				c000236 p = lists.m000c1a(i);
				this.m000781(p);
			}
		}

		// Token: 0x06002997 RID: 10647 RVA: 0x000E9380 File Offset: 0x000E7580
		private void m000781(c000236 p0)
		{
			this.p000277.m000cc7("\\list");
			this.p000277.m000cc3("\\listtemplateid", p0.p00019c);
			this.f000b4d = p0.p00019b;
			this.m000d2c(p0.p0001a0.Count);
			for (int i = 0; i < p0.p0001a0.Count; i++)
			{
				ListLevel p = p0.p0001a0[i];
				this.m000785(p, i, p0.p00019b == enum0001cf.f00098f);
			}
			this.p000277.m000cca("\\listname", p0.p0000a1);
			this.p000277.m000cc3("\\listid", p0.p00019a);
			if (p0.p00019d)
			{
				this.p000277.m000cca("\\*\\liststylename", p0.p0000ce.Name);
			}
			else if (p0.p00019e)
			{
				this.p000277.m000cc3("\\liststyleid", p0.p0000ce.List.p00019a);
			}
			this.p000277.m000cc8();
			this.p000277.m0007c7();
		}

		// Token: 0x06002998 RID: 10648 RVA: 0x000E9494 File Offset: 0x000E7694
		private void m000d2c(int p0)
		{
			switch (this.f000b4d)
			{
			case enum0001cf.f00098d:
			case enum0001cf.f00098e:
				if (p0 == 1)
				{
					this.p000277.m000cc3("\\listsimple");
					return;
				}
				return;
			}
			this.p000277.m000cc3("\\listhybrid");
		}

		// Token: 0x06002999 RID: 10649 RVA: 0x000E94E4 File Offset: 0x000E76E4
		private void m000d2d()
		{
			this.p000277.m000cc7("\\*\\listoverridetable");
			ListCollection lists = this.f000129.p00001f.Lists;
			for (int i = 0; i < lists.Count; i++)
			{
				this.p000277.m000cc7("\\listoverride");
				List list = lists[i];
				this.p000277.m000cc3("\\listid", list.p00019a);
				this.p000277.m000cc3("\\listoverridecount", list.p0002f3.Count);
				this.p000277.m000cc3("\\ls", i + 1);
				foreach (object obj in list.p0002f3)
				{
					c000237 c = (c000237)obj;
					this.p000277.m000cc7("\\lfolevel");
					if (c.f000b52)
					{
						this.p000277.m000cc3("\\listoverridestartat");
						if (!c.f000b53)
						{
							this.p000277.m000cc3("\\levelstartat", c.f000b51);
						}
					}
					if (c.f000b53)
					{
						this.p000277.m000cc3("\\listoverrideformat", 9);
						this.m000785(c.p000093, c.p000093.p0002fb, list.p0002f4.p00019b == enum0001cf.f00098f);
					}
					this.p000277.m000cc8();
				}
				this.p000277.m000cc8();
			}
			this.p000277.m000cc8();
			this.p000277.m0007c7();
		}

		// Token: 0x0600299A RID: 10650 RVA: 0x000E968C File Offset: 0x000E788C
		private void m000785(ListLevel p0, int p1, bool p2)
		{
			this.p000277.m000cc7("\\listlevel");
			int p3 = Convert.ToInt32(p0.NumberStyle);
			this.p000277.m000cc3("\\levelnfc", p3);
			this.p000277.m000cc3("\\levelnfcn", p3);
			int p4 = Convert.ToInt32(p0.Alignment);
			this.p000277.m000cc3("\\leveljc", p4);
			this.p000277.m000cc3("\\leveljcn", p4);
			this.p000277.m000cc3("\\levelstartat", p0.StartAt);
			if (p0.f0015da)
			{
				this.p000277.m000cc6("\\levelold", true);
				this.p000277.m000cc6("\\levelprev", p0.f0015db);
				this.p000277.m000cc6("\\levelprevspace", p0.f0015dc);
				this.p000277.m000cc3("\\levelindent", p0.f0015de);
				this.p000277.m000cc3("\\levelspace", p0.f0015dd);
			}
			this.p000277.m000cc7("\\leveltext");
			if (p2)
			{
				this.p000277.m000cc3("\\leveltemplateid", p1);
			}
			ArrayList arrayList = this.m000d2e(p0.NumberFormat);
			this.p000277.m000cc0();
			this.p000277.m000cc8();
			this.p000277.m000cc7("\\levelnumbers");
			for (int i = 0; i < arrayList.Count; i++)
			{
				this.p000277.m000ccd((char)arrayList[i]);
			}
			this.p000277.m000cc0();
			this.p000277.m000cc8();
			this.p000277.m000cc3("\\levelfollow", Convert.ToInt32(p0.TrailingCharacter));
			this.p000277.m000cc4("\\levellegal", p0.IsLegal);
			this.p000277.m000cc4("\\levelnorestart", p0.p0002fc);
			this.f0017ac.m000006(p0.m000875(), false, true);
			if (p0.f0015d8 != 4095)
			{
				this.p000277.m000cc3("\\s", p0.f0015d8);
			}
			this.f001793.m000006(p0.p00017d, false, true);
			if (p0.p0002f9)
			{
				this.p000277.m000cc3("\\levelpicture", p0.p0002f8);
			}
			this.p000277.m000cc8();
			this.p000277.m0007c7();
		}

		// Token: 0x0600299B RID: 10651 RVA: 0x000E98F4 File Offset: 0x000E7AF4
		private ArrayList m000d2e(string p0)
		{
			ArrayList arrayList = new ArrayList();
			this.p000277.m000ccd((char)p0.Length);
			for (int i = 0; i < p0.Length; i++)
			{
				char c = p0[i];
				if (c >= '\0' && c <= '\b')
				{
					this.p000277.m000ccd(c);
					arrayList.Add((char)(i + 1));
				}
				else
				{
					this.p000277.m000ccb(c.ToString());
				}
			}
			return arrayList;
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x0600299C RID: 10652 RVA: 0x000E996C File Offset: 0x000E7B6C
		private c0004e6 p000277
		{
			get
			{
				return this.f000129.p000277;
			}
		}

		// Token: 0x0400217B RID: 8571
		private c0004f0 f000129;

		// Token: 0x0400217C RID: 8572
		private c0004ed f001793;

		// Token: 0x0400217D RID: 8573
		private c0004f2 f0017ac;

		// Token: 0x0400217E RID: 8574
		private enum0001cf f000b4d;
	}
}
