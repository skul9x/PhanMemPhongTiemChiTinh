using System;
using Aspose.Words.NS012;
using Aspose.Words.NS019;
using Aspose.Words.NS034;
using Aspose.Words.Tables;

namespace Aspose.Words.NS062
{
	// Token: 0x020004E2 RID: 1250
	internal class c00055a
	{
		// Token: 0x06002D5C RID: 11612 RVA: 0x00107148 File Offset: 0x00105348
		internal c00055a(c000539 writer)
		{
			this.f0000c2 = writer;
		}

		// Token: 0x06002D5D RID: 11613 RVA: 0x00107158 File Offset: 0x00105358
		internal void m000006(Cell p0)
		{
			c00053c p = this.f0000c2.p000277;
			this.f0019df = new c00055b();
			this.m000e85(p0, p0.p000180);
			if (this.f0019df.f000127 != null)
			{
				this.m000e85(p0, this.f0019df.f000127.p0005ca);
			}
			p.m000708("style:table-cell-properties");
			p.m000a3a("fo:background-color", this.f0019df.f00198d);
			p.m000a3a("style:vertical-align", this.f0019df.f0019ce);
			this.f0019df.f00199d.m000006(p);
			p.m000a3a("style:writing-mode", this.f0019df.f0019c7);
			p.m000709();
		}

		// Token: 0x06002D5E RID: 11614 RVA: 0x00107214 File Offset: 0x00105414
		private void m000e85(Cell p0, c00009f p1)
		{
			this.f0006da = (this.f0006db = (this.f0006dc = (this.f0006dd = null)));
			int i = 0;
			while (i < p1.p000006)
			{
				int num = p1.m00006c(i);
				object obj = p1.m00006b(i);
				this.f0019df.f000128++;
				int num2 = num;
				if (num2 <= 3120)
				{
					if (num2 <= 3060)
					{
						if (num2 != 3050)
						{
							if (num2 != 3060)
							{
								goto IL_1A2;
							}
							this.f0019df.f0019ce = c000159.m000451((CellVerticalAlignment)obj);
						}
						else
						{
							this.f0019df.f0019c7 = c000159.m000445((TextOrientation)obj);
							if (this.f0019df.f0019c7 == null)
							{
								this.f0019df.f000128--;
							}
						}
					}
					else if (num2 != 3110)
					{
						if (num2 != 3120)
						{
							goto IL_1A2;
						}
						this.f0006dc = (Border)obj;
					}
					else
					{
						this.f0006da = (Border)obj;
					}
				}
				else if (num2 <= 3140)
				{
					if (num2 != 3130)
					{
						if (num2 != 3140)
						{
							goto IL_1A2;
						}
						this.f0006dd = (Border)obj;
					}
					else
					{
						this.f0006db = (Border)obj;
					}
				}
				else if (num2 != 3170)
				{
					if (num2 != 10010)
					{
						goto IL_1A2;
					}
					this.f0019df.f000127 = (c00026c)obj;
				}
				else
				{
					this.f0019df.f00198d = c000158.m000426((Shading)obj);
				}
				IL_1B5:
				i++;
				continue;
				IL_1A2:
				this.f0019df.f000128--;
				goto IL_1B5;
			}
			this.m000e87(p0);
			this.m000e86(p0, (c000068)p1);
		}

		// Token: 0x06002D5F RID: 11615 RVA: 0x001073FC File Offset: 0x001055FC
		private void m000e86(Cell p0, c000068 p1)
		{
			c000066 p0000ba = p0.ParentRow.p0000ba;
			int num = p1.m000067(3070) ? p1.p00066e : p0000ba.p00066e;
			int num2 = p1.m000067(3080) ? p1.p000670 : p0000ba.p000670;
			int num3 = p1.m000067(3090) ? p1.p00066d : p0000ba.p00066d;
			int num4 = p1.m000067(3100) ? p1.p00066f : p0000ba.p00066f;
			if (p1.p0000e9 <= num3 + num4)
			{
				num4 = (num3 = 0);
			}
			if (num != 0)
			{
				this.f0019df.f00199d.f000e6f.f0019b9 = c000158.m000403(num);
			}
			if (num2 != 0)
			{
				this.f0019df.f00199d.f000e71.f0019b9 = c000158.m000403(num2);
			}
			if (num3 != 0)
			{
				this.f0019df.f00199d.f000e70.f0019b9 = c000158.m000403(num3);
			}
			if (num4 != 0)
			{
				this.f0019df.f00199d.f000e72.f0019b9 = c000158.m000403(num4);
			}
		}

		// Token: 0x06002D60 RID: 11616 RVA: 0x00107528 File Offset: 0x00105728
		private void m000e87(Cell p0)
		{
			c000066 p0000ba = p0.ParentRow.p0000ba;
			if (this.f0006da == null && !p0.ParentRow.IsFirstRow)
			{
				this.f0006da = p0000ba.p0006a5;
			}
			if (this.f0006db == null && !p0.ParentRow.IsLastRow)
			{
				this.f0006db = p0000ba.p0006a5;
			}
			if (this.f0006dc == null && !p0.IsFirstCell)
			{
				this.f0006dc = p0000ba.p0006a6;
			}
			if (this.f0006dd == null && !p0.IsLastCell)
			{
				this.f0006dd = p0000ba.p0006a6;
			}
			p0000ba = p0.p00063e.FirstRow.p0000ba;
			if (this.f0006da == null && p0.ParentRow.IsFirstRow)
			{
				this.f0006da = p0000ba.p0000c4;
			}
			if (this.f0006db == null && p0.ParentRow.IsLastRow)
			{
				this.f0006db = p0000ba.p0000c5;
			}
			if (this.f0006dc == null && p0.IsFirstCell)
			{
				this.f0006dc = p0000ba.p0000c6;
			}
			if (this.f0006dd == null && p0.IsLastCell)
			{
				this.f0006dd = p0000ba.p0000c7;
			}
			if (this.f0006da != null)
			{
				this.f0019df.f00199d.m0001af(this.f0006da, 0, this.f0019df.f00199d.f000e6f);
			}
			if (this.f0006db != null)
			{
				this.f0019df.f00199d.m0001af(this.f0006db, 0, this.f0019df.f00199d.f000e71);
			}
			if (this.f0006dc != null)
			{
				this.f0019df.f00199d.m0001af(this.f0006dc, 0, this.f0019df.f00199d.f000e70);
			}
			if (this.f0006dd != null)
			{
				this.f0019df.f00199d.m0001af(this.f0006dd, 0, this.f0019df.f00199d.f000e72);
			}
		}

		// Token: 0x040024B8 RID: 9400
		private readonly c000539 f0000c2;

		// Token: 0x040024B9 RID: 9401
		private c00055b f0019df;

		// Token: 0x040024BA RID: 9402
		private Border f0006da;

		// Token: 0x040024BB RID: 9403
		private Border f0006db;

		// Token: 0x040024BC RID: 9404
		private Border f0006dc;

		// Token: 0x040024BD RID: 9405
		private Border f0006dd;
	}
}
