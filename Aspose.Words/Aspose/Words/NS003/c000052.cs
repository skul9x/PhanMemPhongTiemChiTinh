using System;
using System.Drawing;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS016;

namespace Aspose.Words.NS003
{
	// Token: 0x02000095 RID: 149
	internal abstract class c000052
	{
		// Token: 0x06000757 RID: 1879 RVA: 0x000133C4 File Offset: 0x000115C4
		internal c000052(c000051 revisionAuthors)
		{
			this.f0000c3 = revisionAuthors;
			this.f0000c2 = new c00009b(new MemoryStream());
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x000133E4 File Offset: 0x000115E4
		protected byte[] m000006(c00009f p0)
		{
			this.f0000c0 = p0;
			this.f0000c2.BaseStream.Position = 0L;
			this.WriteCore();
			byte[] array = new byte[this.f0000c2.BaseStream.Position];
			this.f0000c2.BaseStream.Position = 0L;
			this.f0000c2.BaseStream.Read(array, 0, array.Length);
			return array;
		}

		// Token: 0x06000759 RID: 1881
		protected abstract void WriteCore();

		// Token: 0x0600075A RID: 1882 RVA: 0x00013450 File Offset: 0x00011650
		protected void m0000a2(enum000097 p0, int p1)
		{
			this.m0000a3(p0, this.f0000c0.m0006ed(p1));
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00013468 File Offset: 0x00011668
		protected void m0000a3(enum000097 p0, object p1)
		{
			if (p1 != null)
			{
				this.f0000c2.m000196(p0, (bool)p1);
			}
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00013480 File Offset: 0x00011680
		protected void m0000a4(enum000097 p0, int p1)
		{
			object obj = this.f0000c0.m0006ed(p1);
			if (obj != null)
			{
				this.f0000c2.m000196(p0, !(bool)obj);
			}
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x000134B4 File Offset: 0x000116B4
		protected void m0000a5(enum000097 p0, int p1)
		{
			this.m0000a6(p0, this.f0000c0.m0006ed(p1));
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x000134CC File Offset: 0x000116CC
		protected void m0000a6(enum000097 p0, object p1)
		{
			if (p1 != null)
			{
				this.f0000c2.m000193(p0, Convert.ToInt32(p1));
			}
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x000134E4 File Offset: 0x000116E4
		protected void m0000a7(enum000097 p0, int p1)
		{
			this.m0000a8(p0, this.f0000c0.m0006ed(p1));
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x000134FC File Offset: 0x000116FC
		protected void m0000a8(enum000097 p0, object p1)
		{
			if (p1 != null)
			{
				this.f0000c2.m000194(p0, Convert.ToInt32(p1));
			}
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00013514 File Offset: 0x00011714
		protected void m0000a9(enum000097 p0, int p1)
		{
			this.m0000aa(p0, this.f0000c0.m0006ed(p1));
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x0001352C File Offset: 0x0001172C
		protected void m0000aa(enum000097 p0, object p1)
		{
			if (p1 != null)
			{
				this.f0000c2.m000195(p0, Convert.ToInt32(p1));
			}
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00013544 File Offset: 0x00011744
		protected void m0000ab(enum000097 p0, int p1)
		{
			this.m0000ac(p0, this.f0000c0.m0006ed(p1));
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x0001355C File Offset: 0x0001175C
		protected void m0000ac(enum000097 p0, object p1)
		{
			if (p1 != null)
			{
				this.f0000c2.m000193(p0, (int)c00004d.m000097((Color)p1));
			}
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00013578 File Offset: 0x00011778
		protected void m0000ad(enum000097 p0, int p1)
		{
			this.m0000ae(p0, this.f0000c0.m0006ed(p1));
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00013590 File Offset: 0x00011790
		protected void m0000ae(enum000097 p0, object p1)
		{
			if (p1 != null)
			{
				this.f0000c2.m000195(p0, c00004d.m00009c((Color)p1));
			}
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x000135AC File Offset: 0x000117AC
		protected void m0000af(enum000097 p0, int p1)
		{
			this.m0000b0(p0, this.f0000c0.m0006ed(p1));
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x000135C4 File Offset: 0x000117C4
		protected void m0000b0(enum000097 p0, object p1)
		{
			Border border = (Border)p1;
			if (border != null && !border.p0002cc)
			{
				this.f0000c2.m000197(p0);
				c00004a.m00008c(border, this.f0000c2, true);
			}
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x000135FC File Offset: 0x000117FC
		protected void m0000b1(enum000097 p0, int p1)
		{
			this.m0000b2(p0, this.f0000c0.m0006ed(p1));
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00013614 File Offset: 0x00011814
		protected void m0000b2(enum000097 p0, object p1)
		{
			Border border = (Border)p1;
			if (border != null && !border.p0002cc)
			{
				this.f0000c2.m000197(p0);
				this.f0000c2.Write(8);
				c00004a.m00008d(border, this.f0000c2, true);
			}
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00013658 File Offset: 0x00011858
		protected void m0000b3(enum000097 p0, int p1)
		{
			this.m0000b4(p0, this.f0000c0.m0006ed(p1));
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00013670 File Offset: 0x00011870
		protected void m0000b4(enum000097 p0, object p1)
		{
			Shading shading = (Shading)p1;
			if (shading != null && !shading.p0002cc)
			{
				this.f0000c2.m000197(p0);
				c00004c.m00008c(shading, this.f0000c2);
			}
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x000136A8 File Offset: 0x000118A8
		protected void m0000b5(enum000097 p0, int p1)
		{
			this.m0000b6(p0, this.f0000c0.m0006ed(p1));
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x000136C0 File Offset: 0x000118C0
		protected void m0000b6(enum000097 p0, object p1)
		{
			Shading shading = (Shading)p1;
			if (shading != null && !shading.p0002cc)
			{
				this.f0000c2.m000197(p0);
				this.f0000c2.Write(10);
				c00004c.m00008d(shading, this.f0000c2);
			}
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00013704 File Offset: 0x00011904
		protected void m0000b7(int p0)
		{
			Border p = (Border)this.f0000c0.m0006ed(p0);
			Border border = c00004a.m00008a(this.f000053, p);
			if (border != null)
			{
				this.f0000c0.SetAttr(p0, border);
			}
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00013740 File Offset: 0x00011940
		protected void m0000b8(int p0)
		{
			Border p = (Border)this.f0000c0.m0006ed(p0);
			Border border = c00004a.m00008b(this.f000053, p);
			if (border != null)
			{
				this.f0000c0.SetAttr(p0, border);
			}
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x0001377C File Offset: 0x0001197C
		protected void m0000b9(int p0)
		{
			this.m0000b9(p0, this.f0000c0);
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x0001378C File Offset: 0x0001198C
		protected void m0000b9(int p0, c00009f p1)
		{
			Shading p2 = (Shading)p1.m0006ed(p0);
			Shading shading = c00004c.m00008a(this.f000053, p2);
			if (shading != null)
			{
				p1.SetAttr(p0, shading);
			}
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x000137C0 File Offset: 0x000119C0
		protected void m0000ba(int p0)
		{
			this.m0000ba(p0, this.f0000c0);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x000137D0 File Offset: 0x000119D0
		protected void m0000ba(int p0, c00009f p1)
		{
			Shading p2 = (Shading)p1.m0006ed(p0);
			Shading shading = c00004c.m00008b(this.f000053, p2);
			if (shading != null)
			{
				p1.SetAttr(p0, shading);
			}
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00013804 File Offset: 0x00011A04
		protected void m0000bb(c00009f p0)
		{
			bool flag = this.f000053.ReadByte() != 0;
			int p = (int)this.f000053.ReadInt16();
			DateTime dateTime = c000007.m00001a(this.f000053);
			if (!flag)
			{
				return;
			}
			c00026c c00026c = new c00026c(p0, this.f0000c3.m00009f(p), dateTime);
			this.f0000c0.SetAttr(10010, c00026c);
			this.f0000c0 = c00026c.p0005ca;
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00013870 File Offset: 0x00011A70
		protected void m0000bc(enum000097 p0, enum000097 p1)
		{
			if (this.f0000c0.p000576)
			{
				c00026c p2 = this.f0000c0.p000577;
				this.f0000c2.m000197(p0);
				this.f0000c2.Write(7);
				this.f0000c2.Write(1);
				this.f0000c2.Write((short)this.f0000c3.m0000a0(p2.p0000a8));
				c000007.m000006(p2.p0003a1, this.f0000c2);
				this.f0000c2.m000193(p1, 1);
				this.f0000c1 = true;
				c00009f c00009f = this.f0000c0;
				this.f0000c0 = p2.p0005ca;
				this.WriteCore();
				this.f0000c0 = c00009f;
				this.f0000c1 = false;
			}
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00013928 File Offset: 0x00011B28
		protected void m0000bd(int p0, int p1)
		{
			int num = (int)this.f000053.ReadInt16();
			object obj = c00004b.m000093(num);
			if (obj != null)
			{
				this.f0000c0.SetAttr(p0, 0);
				this.f0000c0.SetAttr(p1, obj);
				return;
			}
			this.f0000c0.SetAttr(p0, num);
			this.f0000c0.SetAttr(p1, HorizontalAlignment.None);
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00013990 File Offset: 0x00011B90
		protected void m0000be(int p0, int p1)
		{
			int num = (int)this.f000053.ReadInt16();
			object obj = c00004b.m000095(num);
			if (obj != null)
			{
				this.f0000c0.SetAttr(p0, 0);
				this.f0000c0.SetAttr(p1, obj);
				return;
			}
			this.f0000c0.SetAttr(p0, num);
			this.f0000c0.SetAttr(p1, VerticalAlignment.None);
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x000139F8 File Offset: 0x00011BF8
		protected void m0000bf(enum000097 p0, int p1, int p2)
		{
			if (this.f0000c0.m000067(p1) || this.f0000c0.m000067(p2))
			{
				HorizontalAlignment horizontalAlignment = (HorizontalAlignment)this.f0000c0.m0006a1(p2);
				int p3;
				if (horizontalAlignment == HorizontalAlignment.None)
				{
					p3 = (int)this.f0000c0.m0006a1(p1);
				}
				else
				{
					p3 = c00004b.m000094(horizontalAlignment);
				}
				this.f0000c2.m000194(p0, p3);
			}
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00013A60 File Offset: 0x00011C60
		protected void m0000c0(enum000097 p0, int p1, int p2)
		{
			if (this.f0000c0.m000067(p1) || this.f0000c0.m000067(p2))
			{
				VerticalAlignment verticalAlignment = (VerticalAlignment)this.f0000c0.m0006a1(p2);
				int p3;
				if (verticalAlignment == VerticalAlignment.None)
				{
					p3 = (int)this.f0000c0.m0006a1(p1);
				}
				else
				{
					p3 = c00004b.m000096(verticalAlignment);
				}
				this.f0000c2.m000194(p0, p3);
			}
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00013AC8 File Offset: 0x00011CC8
		protected void m0000c1(int p0, int p1)
		{
			byte b = this.f000053.ReadByte();
			int num = (b & 48) >> 4;
			if (num != 3)
			{
				this.f0000c0.SetAttr(p1, c00004b.m000091(num));
			}
			int num2 = (b & 192) >> 6;
			if (num2 != 3)
			{
				this.f0000c0.SetAttr(p0, c00004b.m00008f(num2));
			}
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00013B28 File Offset: 0x00011D28
		protected void m0000c2(enum000097 p0, int p1, int p2)
		{
			if (this.f0000c0.m000067(p1) || this.f0000c0.m000067(p2))
			{
				int num = c00004b.m000092((RelativeVerticalPosition)this.f0000c0.m0006a1(p2));
				int num2 = c00004b.m000090((RelativeHorizontalPosition)this.f0000c0.m0006a1(p1));
				int p3 = num << 4 | num2 << 6;
				this.f0000c2.m000193(p0, p3);
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x00013B94 File Offset: 0x00011D94
		protected bool p00001c
		{
			get
			{
				return this.f0000c1;
			}
		}

		// Token: 0x0400044B RID: 1099
		protected c00009f f0000c0;

		// Token: 0x0400044C RID: 1100
		private bool f0000c1;

		// Token: 0x0400044D RID: 1101
		protected BinaryReader f000053;

		// Token: 0x0400044E RID: 1102
		protected c00009b f0000c2;

		// Token: 0x0400044F RID: 1103
		protected c000051 f0000c3;
	}
}
