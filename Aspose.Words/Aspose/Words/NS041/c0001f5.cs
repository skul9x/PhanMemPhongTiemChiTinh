using System;
using System.IO;
using System.Text;
using Aspose.Words.NS013;

namespace Aspose.Words.NS041
{
	// Token: 0x020003A8 RID: 936
	internal class c0001f5
	{
		// Token: 0x06002126 RID: 8486 RVA: 0x000AF874 File Offset: 0x000ADA74
		public c0001f5(c0001b9 root)
		{
			this.f000ab4 = root;
		}

		// Token: 0x06002127 RID: 8487 RVA: 0x000AF884 File Offset: 0x000ADA84
		public c0001f5(Guid clsid) : this(new c0001b9(clsid))
		{
		}

		// Token: 0x06002128 RID: 8488 RVA: 0x000AF894 File Offset: 0x000ADA94
		public c0001f5(string fileName)
		{
			using (Stream stream = File.OpenRead(fileName))
			{
				this.m0006be(stream);
				this.m0006c4();
			}
		}

		// Token: 0x06002129 RID: 8489 RVA: 0x000AF8D8 File Offset: 0x000ADAD8
		public c0001f5(Stream stream)
		{
			this.m0006be(stream);
		}

		// Token: 0x0600212A RID: 8490 RVA: 0x000AF8E8 File Offset: 0x000ADAE8
		public static bool m0006bd(Stream p0)
		{
			long position = p0.Position;
			byte[] array = new byte[4];
			p0.Read(array, 0, 4);
			p0.Position = position;
			return c0001f5.m0006bd(array);
		}

		// Token: 0x0600212B RID: 8491 RVA: 0x000AF91C File Offset: 0x000ADB1C
		public static bool m0006bd(byte[] p0)
		{
			return p0.Length >= 4 && p0[0] == 208 && p0[1] == 207 && p0[2] == 17 && p0[3] == 224;
		}

		// Token: 0x0600212C RID: 8492 RVA: 0x000AF94C File Offset: 0x000ADB4C
		private void m0006be(Stream p0)
		{
			this.f000aaf = p0;
			this.f000aaf.Position = 0L;
			this.f00003e = new c0001e1(new BinaryReader(this.f000aaf, Encoding.Unicode));
			this.f000ab0 = new c0001e7(this.f000aaf, this.f00003e);
			this.f000ab0.m00001a();
			this.f000ab1 = new c0001eb(this.m0006c2(this.f00003e.f000a5e, this.f00003e.p00014f, this.f00003e.p00014f, true));
			this.m0006c1();
		}

		// Token: 0x0600212D RID: 8493 RVA: 0x000AF9E4 File Offset: 0x000ADBE4
		public void m00024e(string p0)
		{
			using (Stream stream = File.Create(p0))
			{
				this.m00024e(stream);
			}
		}

		// Token: 0x0600212E RID: 8494 RVA: 0x000AFA1C File Offset: 0x000ADC1C
		public void m00024e(Stream p0)
		{
			this.f000aaf = p0;
			this.f000aaf.Position = 512L;
			this.f00003e = new c0001e1();
			this.f000ab0 = new c0001e7(this.f000aaf, this.f00003e);
			this.f000ab1 = new c0001eb();
			this.f000ab3 = new MemoryStream();
			this.f000ab2 = new c0001e2();
			this.m0006bf(this.f000ab4, null);
			if (this.f000ab3.Length > 0L)
			{
				this.f000ab2.get_p000013(0U).f000a7f = this.m0006c0(this.f000ab3, true);
				this.f000ab2.get_p000013(0U).f000a80 = this.f000ab3.Length;
				this.f00003e.f000a5e = this.m0006c0(this.f000ab1.m0006ad(), true, out this.f00003e.f000a5f);
			}
			else
			{
				this.f00003e.f000a5e = 4294967294U;
			}
			this.f00003e.f000a5c = this.m0006c0(this.f000ab2.m0006ad(), true);
			this.f000ab0.m000006();
			this.f000aaf.Position = 0L;
			this.f00003e.m000006(new BinaryWriter(this.f000aaf, Encoding.Unicode));
			this.f000aaf.Position = this.f000aaf.Length;
		}

		// Token: 0x0600212F RID: 8495 RVA: 0x000AFB78 File Offset: 0x000ADD78
		private void m0006bf(c0001b9 p0, c0001e6 p1)
		{
			if (p1 == null)
			{
				p1 = new c0001e6("Root Entry", true, p0.p000130);
				this.f000ab2.Add(p1);
			}
			if (p0.Count > 0)
			{
				p1.f000099 = (uint)this.f000ab2.Count;
			}
			for (int i = 0; i < p0.Count; i++)
			{
				string name = p0.GetKey(i) as string;
				object byIndex = p0.GetByIndex(i);
				c0001e6 c0001e;
				if (byIndex is c0001b9)
				{
					c0001b9 c0001b = byIndex as c0001b9;
					c0001e = new c0001e6(name, false, c0001b.p000130);
					this.f000ab2.Add(c0001e);
					this.m0006bf(c0001b, c0001e);
				}
				else
				{
					if (!(byIndex is MemoryStream))
					{
						throw new InvalidOperationException(string.Intern("Unknown object in memory storage."));
					}
					MemoryStream memoryStream = byIndex as MemoryStream;
					c0001e = new c0001e6(name, enum0001e5.f000a71, memoryStream.Length);
					this.f000ab2.Add(c0001e);
					c0001e.f000a7f = this.m0006c0(memoryStream, false);
				}
				if (i < p0.Count - 1)
				{
					c0001e.f000a7a = (uint)this.f000ab2.Count;
				}
			}
		}

		// Token: 0x06002130 RID: 8496 RVA: 0x000AFC94 File Offset: 0x000ADE94
		private uint m0006c0(MemoryStream p0, bool p1, out int p2)
		{
			p2 = 0;
			if (p0.Length == 0L)
			{
				return 4294967294U;
			}
			bool flag = this.f00003e.m0006aa(p0.Length) || p1;
			c0001eb c0001eb = flag ? this.f000ab0 : this.f000ab1;
			Stream stream = flag ? this.f000aaf : this.f000ab3;
			int p3 = flag ? 512 : 64;
			uint num = c0001ec.m0006b6(stream.Position, flag);
			p0.Position = 0L;
			c0001c3.m000646(p0, stream);
			c0001c3.m000642(stream, p3);
			p2 = c0001c3.m000640(p0.Length, p3);
			uint num2 = 1U;
			while ((ulong)num2 < (ulong)((long)p2))
			{
				c0001eb.Add(num + num2);
				num2 += 1U;
			}
			c0001eb.Add(4294967294U);
			return num;
		}

		// Token: 0x06002131 RID: 8497 RVA: 0x000AFD60 File Offset: 0x000ADF60
		private uint m0006c0(MemoryStream p0, bool p1)
		{
			int num;
			return this.m0006c0(p0, p1, out num);
		}

		// Token: 0x06002132 RID: 8498 RVA: 0x000AFD78 File Offset: 0x000ADF78
		private void m0006c1()
		{
			this.f000ab2 = new c0001e2();
			BinaryReader reader = new BinaryReader(this.f000aaf, Encoding.Unicode);
			for (uint num = this.f00003e.f000a5c; num != 4294967294U; num = this.f000ab0.get_p000013(num))
			{
				this.f000aaf.Position = c0001ec.m0006b5(num, true);
				for (int i = 0; i < 4; i++)
				{
					this.f000ab2.Add(new c0001e6(reader));
				}
			}
		}

		// Token: 0x06002133 RID: 8499 RVA: 0x000AFDF4 File Offset: 0x000ADFF4
		private MemoryStream m0006c2(uint p0, int p1, int p2, bool p3)
		{
			p2 = Math.Min(p1, p2);
			MemoryStream memoryStream = new MemoryStream(p2);
			memoryStream.SetLength((long)p2);
			bool flag = p3 || this.f00003e.m0006aa((long)p1);
			if (!flag)
			{
				c0001e6 c0001e = this.f000ab2.get_p000013(0U);
				if (c0001e.f000a7f != 4294967295U && this.f000ab3 == null)
				{
					this.f000ab3 = this.m0006c2(c0001e.f000a7f, (int)c0001e.f000a80, (int)c0001e.f000a80, true);
				}
				if (this.f00003e.p00014f == 0 || this.f000ab3 == null)
				{
					memoryStream.SetLength(0L);
					return memoryStream;
				}
			}
			c0001eb c0001eb = flag ? this.f000ab0 : this.f000ab1;
			Stream stream = flag ? this.f000aaf : this.f000ab3;
			int val = flag ? 512 : 64;
			int num = 0;
			long num2 = stream.Position;
			for (uint num3 = p0; num3 != 4294967294U; num3 = c0001eb.get_p000013(num3))
			{
				long num4 = c0001ec.m0006b5(num3, flag);
				if (num2 != num4)
				{
					num2 = (stream.Position = num4);
				}
				int num5 = p2 - num;
				if (num5 == 0)
				{
					break;
				}
				int num6 = Math.Min(val, num5);
				int num7 = stream.Read(memoryStream.GetBuffer(), num, num6);
				num += num6;
				num2 += (long)num6;
			}
			return memoryStream;
		}

		// Token: 0x06002134 RID: 8500 RVA: 0x000AFF40 File Offset: 0x000AE140
		public MemoryStream m0006c3(string p0)
		{
			c0001e6 c0001e = this.f000ab2.m0006ab(p0, enum0001e5.f000a71);
			return this.m0006c2(c0001e.f000a7f, (int)c0001e.f000a80, 512, false);
		}

		// Token: 0x06002135 RID: 8501 RVA: 0x000AFF74 File Offset: 0x000AE174
		private void m0006c4()
		{
			this.m0006c4(this.f000ab2.get_p000013(0U), null);
		}

		// Token: 0x06002136 RID: 8502 RVA: 0x000AFF8C File Offset: 0x000AE18C
		private void m0006c4(c0001e6 p0, c0001b9 p1)
		{
			if (p0.f000a81)
			{
				return;
			}
			p0.f000a81 = true;
			switch (p0.f000a77)
			{
			case enum0001e5.f000740:
				return;
			case enum0001e5.f000a70:
			case enum0001e5.f000a74:
			{
				c0001b9 p2 = new c0001b9(p0.f000a7b);
				if (p0.f000a77 == enum0001e5.f000a74)
				{
					this.f000ab4 = p2;
				}
				else
				{
					p1.m000063(p0.f000353, p2);
				}
				c0001e6 c0001e = this.f000ab2.m0006ac(p0.f000099);
				if (c0001e != null)
				{
					this.m0006c4(c0001e, p2);
					goto IL_C0;
				}
				goto IL_C0;
			}
			case enum0001e5.f000a71:
				p1.m000063(p0.f000353, this.m0006c2(p0.f000a7f, (int)p0.f000a80, (int)p0.f000a80, false));
				goto IL_C0;
			}
			throw new InvalidOperationException(string.Intern("Unknown type of directory entry in the structured storage."));
			IL_C0:
			c0001e6 c0001e2 = this.f000ab2.m0006ac(p0.f000a79);
			if (c0001e2 != null)
			{
				this.m0006c4(c0001e2, p1);
			}
			c0001e6 c0001e3 = this.f000ab2.m0006ac(p0.f000a7a);
			if (c0001e3 != null)
			{
				this.m0006c4(c0001e3, p1);
			}
		}

		// Token: 0x06002137 RID: 8503 RVA: 0x000B0098 File Offset: 0x000AE298
		public bool m000066(string p0)
		{
			foreach (object obj in this.f000ab2)
			{
				c0001e6 c0001e = (c0001e6)obj;
				if (c0001e.f000353 == p0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06002138 RID: 8504 RVA: 0x000B0100 File Offset: 0x000AE300
		public c0001b9 p00016e
		{
			get
			{
				if (this.f000ab4 == null)
				{
					this.m0006c4();
				}
				return this.f000ab4;
			}
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06002139 RID: 8505 RVA: 0x000B0118 File Offset: 0x000AE318
		internal c0001e7 p00016f
		{
			get
			{
				return this.f000ab0;
			}
		}

		// Token: 0x04001CEE RID: 7406
		private Stream f000aaf;

		// Token: 0x04001CEF RID: 7407
		private c0001e1 f00003e;

		// Token: 0x04001CF0 RID: 7408
		private c0001e7 f000ab0;

		// Token: 0x04001CF1 RID: 7409
		private c0001eb f000ab1;

		// Token: 0x04001CF2 RID: 7410
		private c0001e2 f000ab2;

		// Token: 0x04001CF3 RID: 7411
		private MemoryStream f000ab3;

		// Token: 0x04001CF4 RID: 7412
		private c0001b9 f000ab4;
	}
}
