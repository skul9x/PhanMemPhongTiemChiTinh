using System;
using System.Collections;
using Aspose.Words.Fields;
using Aspose.Words.NS013;
using Aspose.Words.NS055;

namespace Aspose.Words.NS067
{
	// Token: 0x02000553 RID: 1363
	internal class c0005d5 : c0005d6
	{
		// Token: 0x060034AA RID: 13482 RVA: 0x001213F4 File Offset: 0x0011F5F4
		internal c0005d5(FieldChar value) : base(0)
		{
			this.f001fc6 = value;
		}

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x060034AB RID: 13483 RVA: 0x0012140C File Offset: 0x0011F60C
		internal FieldType p00037b
		{
			get
			{
				return this.f001fc6.FieldType;
			}
		}

		// Token: 0x060034AC RID: 13484 RVA: 0x0012141C File Offset: 0x0011F61C
		internal override void m0013b9(enum00059e p0)
		{
			if (this.p00005b == null)
			{
				return;
			}
			if (p0 == enum00059e.f001a37)
			{
				if (this.p00037b == FieldType.FieldPage)
				{
					this.m001413();
				}
				else
				{
					this.m00141a();
				}
			}
			else if (p0 == enum00059e.f000ade)
			{
				FieldType p00037b = this.p00037b;
				if (p00037b != FieldType.FieldNumPages)
				{
					if (p00037b != FieldType.FieldPageRef)
					{
						if (p00037b == FieldType.FieldSectionPages)
						{
							this.m001414();
						}
					}
					else
					{
						this.m001415();
					}
				}
				else
				{
					this.m001416();
				}
			}
			base.m0013b9(p0);
		}

		// Token: 0x060034AD RID: 13485 RVA: 0x00121488 File Offset: 0x0011F688
		private void m001413()
		{
			int num = c0005d5.m00141b(this);
			this.m001418(num.ToString());
			this.m001417(num.ToString(), true);
		}

		// Token: 0x060034AE RID: 13486 RVA: 0x001214B8 File Offset: 0x0011F6B8
		private void m001414()
		{
			c000585 c = c0005d5.m00141c(this);
			int num = 1;
			c0005a6 p0003e = c.p000436.p0003e8;
			while (p0003e != null && p0003e.p000212 == c)
			{
				num++;
				p0003e = p0003e.p0003e8;
			}
			this.m001418(num.ToString());
			this.m001417(num.ToString(), false);
		}

		// Token: 0x060034AF RID: 13487 RVA: 0x00121510 File Offset: 0x0011F710
		private void m001415()
		{
			c0004da c0004da = this.m001419() as c0004da;
			if (c0004da == null)
			{
				return;
			}
			c0005d7 c0005d = this.p00007a[c0004da.p000385] as c0005d7;
			if (c0005d == null)
			{
				return;
			}
			int num = c0005d5.m00141b(c0005d);
			this.m001418(num.ToString());
			this.m001417(num.ToString(), false);
		}

		// Token: 0x060034B0 RID: 13488 RVA: 0x0012156C File Offset: 0x0011F76C
		private void m001416()
		{
			int count = this.p0003f9.p000434.f001a98.Count;
			this.m001418(count.ToString());
			this.m001417(count.ToString(), false);
		}

		// Token: 0x060034B1 RID: 13489 RVA: 0x001215AC File Offset: 0x0011F7AC
		private void m001417(string p0, bool p1)
		{
			if (base.p0003e8.p000238 != 9217 || base.p0003e8.p00007c != p0)
			{
				c00057d c00057d = new c00057d(p0);
				c00057d.p00022b = this.p00022b;
				c00057d.p00028d = base.p00028d;
				c0005a4 p0003f = this.p0003f9;
				while (base.p0003e8 != this.p00065b)
				{
					p0003f.m000071(base.p0003e8);
				}
				p0003f.m00006f(this.p0003f8, this, c00057d);
				if (p1)
				{
					p0003f.m000f9e();
				}
			}
		}

		// Token: 0x060034B2 RID: 13490 RVA: 0x00121644 File Offset: 0x0011F844
		private void m001418(string p0)
		{
			Field field = this.m001419();
			if (field != null)
			{
				field.Result = p0;
			}
		}

		// Token: 0x060034B3 RID: 13491 RVA: 0x00121664 File Offset: 0x0011F864
		private Field m001419()
		{
			Hashtable hashtable = c0004dc.m000caa(this.p00005b.ParentNode);
			return hashtable[this.p00005b] as Field;
		}

		// Token: 0x060034B4 RID: 13492 RVA: 0x00121694 File Offset: 0x0011F894
		private void m00141a()
		{
			if (!this.f001fc5)
			{
				if (this.p000251 != null)
				{
					this.p000251.Add(this);
				}
				this.f001fc5 = true;
			}
		}

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x060034B5 RID: 13493 RVA: 0x001216BC File Offset: 0x0011F8BC
		internal FieldStart p00005b
		{
			get
			{
				return this.f001fc6 as FieldStart;
			}
		}

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x060034B6 RID: 13494 RVA: 0x001216CC File Offset: 0x0011F8CC
		internal FieldEnd p00005c
		{
			get
			{
				return this.f001fc6 as FieldEnd;
			}
		}

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x060034B7 RID: 13495 RVA: 0x001216DC File Offset: 0x0011F8DC
		// (set) Token: 0x060034B8 RID: 13496 RVA: 0x001216E4 File Offset: 0x0011F8E4
		internal override c00057a p00065b
		{
			get
			{
				return this.f001fc7;
			}
			set
			{
				this.f001fc7 = (c0005d6)value;
			}
		}

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x060034B9 RID: 13497 RVA: 0x001216F4 File Offset: 0x0011F8F4
		// (set) Token: 0x060034BA RID: 13498 RVA: 0x0012170C File Offset: 0x0011F90C
		internal string p000495
		{
			get
			{
				if (this.p00037b != FieldType.FieldHyperlink)
				{
					return string.Empty;
				}
				return this.f001b06;
			}
			set
			{
				this.f001b06 = value;
			}
		}

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x060034BB RID: 13499 RVA: 0x00121718 File Offset: 0x0011F918
		// (set) Token: 0x060034BC RID: 13500 RVA: 0x00121720 File Offset: 0x0011F920
		internal Hashtable p00007a
		{
			get
			{
				return this.f0004fd;
			}
			set
			{
				this.f0004fd = value;
			}
		}

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x060034BD RID: 13501 RVA: 0x0012172C File Offset: 0x0011F92C
		internal override enum00058c p00065a
		{
			get
			{
				if (this.p00005b == null)
				{
					return enum00058c.f000794;
				}
				return enum00058c.f000cde;
			}
		}

		// Token: 0x060034BE RID: 13502 RVA: 0x0012173C File Offset: 0x0011F93C
		internal override c00057a m0013c4()
		{
			return base.m0013c5(new c0005d5(this.f001fc6)
			{
				p000251 = this.p000251,
				f001fc5 = false,
				f0004fd = this.f0004fd,
				f001b06 = this.f001b06
			});
		}

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x060034BF RID: 13503 RVA: 0x00121788 File Offset: 0x0011F988
		// (set) Token: 0x060034C0 RID: 13504 RVA: 0x00121790 File Offset: 0x0011F990
		internal ArrayList p000251
		{
			get
			{
				return this.f000f91;
			}
			set
			{
				this.f000f91 = value;
			}
		}

		// Token: 0x060034C1 RID: 13505 RVA: 0x0012179C File Offset: 0x0011F99C
		internal static int m00141b(c00057a p0)
		{
			c000588 p0003f = p0.p0003f8;
			c0005a6 c0005a = p0003f.p000406 ? p0.m000f30() : p0003f.p000231;
			c0002ca f001a = ((c0005a5)c0005a.p0003f8).f001a98;
			c000585 p = c0005a.p000212;
			int num;
			if (0 <= p.p00022b.p000456)
			{
				num = p.p00022b.p000456;
				f001a.m0008f8(p.p000436);
				while (f001a.Current != c0005a)
				{
					num++;
					f001a.MoveNext();
				}
			}
			else
			{
				f001a.m0008f8(c0005a);
				num = f001a.p0001fe + 1;
			}
			return num;
		}

		// Token: 0x060034C2 RID: 13506 RVA: 0x00121838 File Offset: 0x0011FA38
		internal static c000585 m00141c(c00057a p0)
		{
			if (!p0.p0003f8.p000406)
			{
				while (p0.p0003f8.p000403 != StoryType.MainText)
				{
					p0 = p0.p0003f8.p000405;
				}
			}
			return (c000585)p0.p000212.m000f4c(enum000582.f000f2b);
		}

		// Token: 0x040026EC RID: 9964
		private bool f001fc5;

		// Token: 0x040026ED RID: 9965
		private readonly FieldChar f001fc6;

		// Token: 0x040026EE RID: 9966
		private Hashtable f0004fd;

		// Token: 0x040026EF RID: 9967
		private c0005d6 f001fc7;

		// Token: 0x040026F0 RID: 9968
		private string f001b06;

		// Token: 0x040026F1 RID: 9969
		private ArrayList f000f91;
	}
}
