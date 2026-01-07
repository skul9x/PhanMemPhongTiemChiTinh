using System;
using System.Collections;
using System.IO;
using Aspose.Words.Markup;
using Aspose.Words.NS003;
using Aspose.Words.NS013;

namespace Aspose.Words.NS002
{
	// Token: 0x02000082 RID: 130
	internal class c000004
	{
		// Token: 0x060006D0 RID: 1744 RVA: 0x000104CC File Offset: 0x0000E6CC
		internal c000004()
		{
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00010544 File Offset: 0x0000E744
		internal c000004(c0000b1 fib, BinaryReader reader)
		{
			if (fib.f00048c == 0)
			{
				return;
			}
			this.m000001(reader, fib.f00048b, fib.f00048c);
			this.f000005.m00001a(reader, fib.f00048d, fib.f00048e);
			this.f000006.m00001a(reader, fib.f000491, fib.f000492);
			this.m000002(reader, fib.f000493, fib.f000494);
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0001061C File Offset: 0x0000E81C
		private void m000001(BinaryReader p0, int p1, int p2)
		{
			if (p2 == 0)
			{
				return;
			}
			p0.BaseStream.Position = (long)p1;
			p0.ReadUInt16();
			int num = (int)p0.ReadInt16();
			p0.ReadInt16();
			bool flag = c000004.f00000d;
			for (int i = 0; i < num; i++)
			{
				p0.ReadInt16();
				int value = p0.ReadInt32();
				this.f000004.Add(value);
				p0.ReadInt32();
				p0.ReadInt32();
				bool flag2 = c000004.f00000d;
			}
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x00010690 File Offset: 0x0000E890
		private void m000002(BinaryReader p0, int p1, int p2)
		{
			if (p2 == 0)
			{
				return;
			}
			p0.BaseStream.Position = (long)p1;
			this.m000003(p0);
			this.m000004(p0);
			this.m000005(p0);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x000106B8 File Offset: 0x0000E8B8
		private void m000003(BinaryReader p0)
		{
			int num = p0.ReadInt32();
			bool flag = c000004.f00000d;
			for (int i = 0; i < num; i++)
			{
				c000015 c = new c000015(p0);
				this.f000007[c.f000012] = c;
				bool flag2 = c000004.f00000d;
			}
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x00010704 File Offset: 0x0000E904
		private void m000004(BinaryReader p0)
		{
			p0.ReadUInt16();
			p0.ReadUInt16();
			p0.ReadInt32();
			int num = p0.ReadInt32();
			bool flag = c000004.f00000d;
			for (int i = 0; i < num; i++)
			{
				this.f000008.Add(c000014.m00001a(p0));
			}
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x00010754 File Offset: 0x0000E954
		private void m000005(BinaryReader p0)
		{
			int count = this.f000004.Count;
			for (int i = 0; i < count; i++)
			{
				this.f000009.Add(new c00000d(p0));
			}
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x0001078C File Offset: 0x0000E98C
		internal void m000006(c0000b1 p0, BinaryWriter p1)
		{
			p0.f00048b = (int)p1.BaseStream.Position;
			p0.f00048c = this.m000007(p1);
			p0.f00048d = (int)p1.BaseStream.Position;
			p0.f00048e = this.f000005.m000006(p1);
			p0.f000491 = (int)p1.BaseStream.Position;
			p0.f000492 = this.f000006.m000006(p1);
			p0.f000493 = (int)p1.BaseStream.Position;
			p0.f000494 = this.m000008(p1);
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00010820 File Offset: 0x0000EA20
		private int m000007(BinaryWriter p0)
		{
			if (this.f000004.Count == 0)
			{
				return 0;
			}
			int num = (int)p0.BaseStream.Position;
			p0.Write(ushort.MaxValue);
			p0.Write((short)this.f000004.Count);
			p0.Write(0);
			for (int i = 0; i < this.f000004.Count; i++)
			{
				p0.Write(6);
				p0.Write(this.f000004[i]);
				p0.Write(0);
				p0.Write(0);
			}
			return (int)p0.BaseStream.Position - num;
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x000108B8 File Offset: 0x0000EAB8
		private int m000008(BinaryWriter p0)
		{
			if (this.f000007.Count == 0)
			{
				return 0;
			}
			int num = (int)p0.BaseStream.Position;
			this.m000009(p0);
			this.m00000a(p0);
			this.m00000b(p0);
			return (int)p0.BaseStream.Position - num;
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x00010904 File Offset: 0x0000EB04
		private void m000009(BinaryWriter p0)
		{
			p0.Write(this.f000007.Count);
			foreach (object obj in this.f000007)
			{
				c000015 c = (c000015)((DictionaryEntry)obj).Value;
				c.m000006(p0);
			}
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0001097C File Offset: 0x0000EB7C
		private void m00000a(BinaryWriter p0)
		{
			p0.Write(12);
			p0.Write(256);
			p0.Write(0);
			p0.Write(this.f000008.Count);
			foreach (object obj in this.f000008)
			{
				string p = (string)obj;
				c000014.m000006(p0, p);
			}
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00010A00 File Offset: 0x0000EC00
		private void m00000b(BinaryWriter p0)
		{
			foreach (object obj in this.f000009)
			{
				c00000d c00000d = (c00000d)obj;
				c00000d.m000006(p0);
			}
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00010A5C File Offset: 0x0000EC5C
		internal void m00000c(int p0, SmartTag p1)
		{
			this.f000004.Add(1001 + this.f000004.Count);
			c000005 p2 = new c000005();
			int num = this.f000005.m000063(p0, p2);
			this.f00000a.Add(p1, num);
			c000015 c = this.m00000f(p1.Uri, p1.Element);
			c00000d c00000d = new c00000d(c.f000012, p1.Properties.Count);
			this.f000009.Add(c00000d);
			int num2 = 0;
			foreach (object obj in p1.Properties)
			{
				CustomXmlProperty customXmlProperty = (CustomXmlProperty)obj;
				c00000d.f000013[num2] = this.m000010(customXmlProperty.Name);
				c00000d.f000014[num2] = this.m000010(customXmlProperty.Value);
				num2++;
			}
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00010B68 File Offset: 0x0000ED68
		internal void m00000d(int p0, SmartTag p1)
		{
			int num = (int)this.f00000a[p1];
			c000018 c = new c000018();
			c.f001df5 = num;
			int f001ded = this.f000006.m000063(p0, c);
			c000005 c2 = (c000005)this.f000005.m000190(num);
			c2.f001ded = f001ded;
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00010BBC File Offset: 0x0000EDBC
		internal void m00000e(c000004 p0, int p1)
		{
			int count = this.f000004.Count;
			for (int i = 0; i < p0.p000001.p00005a; i++)
			{
				this.f000004.Add(count + p0.m000014(i));
				c000005 c = (c000005)p0.p000001.m000190(i);
				c.f001ded += count;
				int num = p0.p000001.m00018e(i);
				this.f000005.m000063(p1 + num, c);
				c00000d c00000d = p0.m000015(i);
				c000015 c2 = p0.m000016(c00000d.f000012);
				c000015 c3 = this.m00000f(c2.f000033, c2.f000034);
				c00000d.f000012 = c3.f000012;
				this.f000009.Add(c00000d);
				for (int j = 0; j < c00000d.f000013.Length; j++)
				{
					string p2 = p0.m000017(c00000d.f000013[j]);
					c00000d.f000013[j] = this.m000010(p2);
					string p3 = p0.m000017(c00000d.f000014[j]);
					c00000d.f000014[j] = this.m000010(p3);
				}
			}
			for (int k = 0; k < p0.p000002.p00005a; k++)
			{
				c000018 c4 = (c000018)p0.p000002.m000190(k);
				c4.f001df5 += count;
				int num2 = p0.p000002.m00018e(k);
				this.f000006.m000063(p1 + num2, c4);
			}
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x00010D4C File Offset: 0x0000EF4C
		private c000015 m00000f(string p0, string p1)
		{
			string key = p0 + p1;
			c000015 c = (c000015)this.f00000b[key];
			if (c == null)
			{
				int id = this.f000007.Count + 1;
				c = new c000015(id, p0, p1);
				this.f000007.Add(c.f000012, c);
				this.f00000b.Add(key, c);
			}
			return c;
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00010DB4 File Offset: 0x0000EFB4
		private int m000010(string p0)
		{
			object obj = this.f00000c[p0];
			if (obj == null)
			{
				int num = this.f000008.Add(p0);
				this.f00000c.Add(p0, num);
				return num;
			}
			return (int)obj;
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00010DF8 File Offset: 0x0000EFF8
		internal void m000011(int p0)
		{
			if (this.f000004.Count == 0)
			{
				return;
			}
			this.f000005.m000063(p0);
			this.f000006.m000063(p0);
			this.m000012();
			this.m000013();
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00010E2C File Offset: 0x0000F02C
		private void m000012()
		{
			int p00005a = this.f000005.p00005a;
			for (int i = 0; i < p00005a; i++)
			{
				int num = this.f000005.m00018e(i);
				c000005 c = (c000005)this.f000005.m000190(i);
				c.f001dee = 0;
				for (int j = 0; j < p00005a; j++)
				{
					c000093 c2 = new c000093(this.f000005.m00018e(j), this.f000006.m00018e(j));
					if (c2.m000192() || c2.m000066(num))
					{
						c.f001dee++;
					}
					if (c2.p00005b > num)
					{
						break;
					}
				}
			}
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00010EDC File Offset: 0x0000F0DC
		private void m000013()
		{
			int p00005a = this.f000006.p00005a;
			for (int i = 0; i < p00005a; i++)
			{
				int num = this.f000006.m00018e(i);
				c000018 c = (c000018)this.f000006.m000190(i);
				c.f001dee = 0;
				for (int j = 0; j < p00005a; j++)
				{
					c000093 c2 = new c000093(this.f000005.m00018e(j), this.f000006.m00018e(j));
					if (!c2.m000192() && c2.m000066(num))
					{
						c.f001dee++;
					}
					if (c2.p00005b > num)
					{
						break;
					}
				}
			}
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00010F8C File Offset: 0x0000F18C
		private int m000014(int p0)
		{
			return this.f000004[p0];
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00010F9C File Offset: 0x0000F19C
		internal c00000d m000015(int p0)
		{
			return (c00000d)this.f000009[p0];
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00010FB0 File Offset: 0x0000F1B0
		internal c000015 m000016(int p0)
		{
			return (c000015)this.f000007[p0];
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00010FC8 File Offset: 0x0000F1C8
		internal string m000017(int p0)
		{
			if (p0 < 0 || p0 >= this.f000008.Count)
			{
				return "";
			}
			return (string)this.f000008[p0];
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x00010FF4 File Offset: 0x0000F1F4
		internal c000006 p000001
		{
			get
			{
				return this.f000005;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x00010FFC File Offset: 0x0000F1FC
		internal c000016 p000002
		{
			get
			{
				return this.f000006;
			}
		}

		// Token: 0x04000412 RID: 1042
		private const int f000001 = 6;

		// Token: 0x04000413 RID: 1043
		private const int f000002 = 12;

		// Token: 0x04000414 RID: 1044
		private const int f000003 = 256;

		// Token: 0x04000415 RID: 1045
		private readonly c000091 f000004 = new c000091();

		// Token: 0x04000416 RID: 1046
		private readonly c000006 f000005 = new c000006();

		// Token: 0x04000417 RID: 1047
		private readonly c000016 f000006 = new c000016();

		// Token: 0x04000418 RID: 1048
		private readonly Hashtable f000007 = new Hashtable();

		// Token: 0x04000419 RID: 1049
		private readonly ArrayList f000008 = new ArrayList();

		// Token: 0x0400041A RID: 1050
		private readonly ArrayList f000009 = new ArrayList();

		// Token: 0x0400041B RID: 1051
		private readonly Hashtable f00000a = new Hashtable();

		// Token: 0x0400041C RID: 1052
		private readonly Hashtable f00000b = new Hashtable();

		// Token: 0x0400041D RID: 1053
		private readonly Hashtable f00000c = new Hashtable();

		// Token: 0x0400041E RID: 1054
		internal static bool f00000d;
	}
}
