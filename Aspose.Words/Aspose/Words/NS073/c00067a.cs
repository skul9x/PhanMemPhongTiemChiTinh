using System;
using System.Collections;
using System.Text;
using Aspose.Words.NS013;

namespace Aspose.Words.NS073
{
	// Token: 0x02000603 RID: 1539
	internal class c00067a : c000674
	{
		// Token: 0x06003AE0 RID: 15072 RVA: 0x0013ADC0 File Offset: 0x00138FC0
		internal c00067a(c000194 reader)
		{
			this.f0011bd = reader.m00053d();
			this.f001d5c = reader.m00053d();
			this.f001d5d = reader.m00053f();
			this.f001d5e = reader.m00053f();
			this.f001d5f = reader.m00053d();
			this.f001d60 = reader.m00053d();
			this.f001d61 = reader.m00053d();
			this.f001d62 = reader.m00053d();
			this.f001d63 = reader.m00053d();
			int num = this.f0011bd;
			if (num != 65536)
			{
				if (num == 131072)
				{
					this.f001d64 = (int)reader.m000540();
					this.f001d65 = new int[this.f001d64];
					int num2 = 0;
					for (int i = 0; i < this.f001d65.Length; i++)
					{
						ushort num3 = reader.m000540();
						this.f001d65[i] = (int)num3;
						if (num3 <= 32767)
						{
							num2 = Math.Max((int)num3, num2);
						}
					}
					int num4 = num2 - 258 + 1;
					this.f001d66 = new ArrayList(num4);
					for (int j = 0; j < num4; j++)
					{
						this.f001d66.Add(c00067a.m0011fa(reader));
					}
					return;
				}
				if (num != 196608)
				{
					throw new InvalidOperationException("Unexpected PostScript table version.");
				}
			}
		}

		// Token: 0x06003AE1 RID: 15073 RVA: 0x0013AF04 File Offset: 0x00139104
		internal override void m000006(c0002f8 p0)
		{
			p0.m0000a9(this.f0011bd);
			p0.m0000a9(this.f001d5c);
			p0.m0000a7(this.f001d5d);
			p0.m0000a7(this.f001d5e);
			p0.m0000a9(this.f001d5f);
			p0.m0000a9(this.f001d60);
			p0.m0000a9(this.f001d61);
			p0.m0000a9(this.f001d62);
			p0.m0000a9(this.f001d63);
			int num = this.f0011bd;
			if (num != 65536)
			{
				if (num != 131072)
				{
					if (num == 196608)
					{
						return;
					}
				}
				else
				{
					p0.m000991((ushort)this.f001d64);
					foreach (ushort p in this.f001d65)
					{
						p0.m000991(p);
					}
					using (IEnumerator enumerator = this.f001d66.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							string p2 = (string)obj;
							c00067a.m0011fb(p2, p0);
						}
						return;
					}
				}
				throw new InvalidOperationException("Unexpected PostScript table version.");
			}
		}

		// Token: 0x06003AE2 RID: 15074 RVA: 0x0013B038 File Offset: 0x00139238
		internal void m0011f4(c00002f p0)
		{
			this.f001d60 = 0;
			this.f001d61 = 0;
			this.f001d62 = 0;
			this.f001d63 = 0;
			int num = this.f0011bd;
			if (num != 65536)
			{
				if (num == 131072)
				{
					this.m0011f9(p0);
					return;
				}
				if (num != 196608)
				{
					throw new InvalidOperationException("Unexpected PostScript table version.");
				}
			}
		}

		// Token: 0x06003AE3 RID: 15075 RVA: 0x0013B098 File Offset: 0x00139298
		private void m0011f9(c00002f p0)
		{
			int[] array = new int[p0.p000006];
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < p0.p000006; i++)
			{
				int num = p0.m00006c(i);
				int num2 = (int)p0.m00006b(i);
				int num3 = this.f001d65[num];
				if (num3 < 258 || num3 > 32767)
				{
					array[num2] = (int)((ushort)num3);
				}
				else
				{
					string value = (string)this.f001d66[num3 - 258];
					int num4 = arrayList.Add(value);
					array[num2] = (int)((ushort)(num4 + 258));
				}
			}
			this.f001d64 = (int)((ushort)p0.p000006);
			this.f001d65 = array;
			this.f001d66 = arrayList;
		}

		// Token: 0x06003AE4 RID: 15076 RVA: 0x0013B154 File Offset: 0x00139354
		private static string m0011fa(c000194 p0)
		{
			byte p = p0.m000541();
			byte[] bytes = p0.m000542((int)p);
			return Encoding.ASCII.GetString(bytes);
		}

		// Token: 0x06003AE5 RID: 15077 RVA: 0x0013B17C File Offset: 0x0013937C
		private static void m0011fb(string p0, c0002f8 p1)
		{
			if (p0.Length > 255)
			{
				throw new InvalidOperationException("The PostScript glyph name is too long.");
			}
			byte[] bytes = Encoding.ASCII.GetBytes(p0);
			p1.m0000a5((byte)bytes.Length);
			p1.m000992(bytes, 0, bytes.Length);
		}

		// Token: 0x04002AC2 RID: 10946
		internal const int f001d57 = 65536;

		// Token: 0x04002AC3 RID: 10947
		internal const int f001d58 = 131072;

		// Token: 0x04002AC4 RID: 10948
		internal const int f001d59 = 151552;

		// Token: 0x04002AC5 RID: 10949
		internal const int f001d5a = 196608;

		// Token: 0x04002AC6 RID: 10950
		private const int f001d5b = 258;

		// Token: 0x04002AC7 RID: 10951
		internal int f0011bd;

		// Token: 0x04002AC8 RID: 10952
		internal int f001d5c;

		// Token: 0x04002AC9 RID: 10953
		internal short f001d5d;

		// Token: 0x04002ACA RID: 10954
		internal short f001d5e;

		// Token: 0x04002ACB RID: 10955
		internal int f001d5f;

		// Token: 0x04002ACC RID: 10956
		internal int f001d60;

		// Token: 0x04002ACD RID: 10957
		internal int f001d61;

		// Token: 0x04002ACE RID: 10958
		internal int f001d62;

		// Token: 0x04002ACF RID: 10959
		internal int f001d63;

		// Token: 0x04002AD0 RID: 10960
		internal int f001d64;

		// Token: 0x04002AD1 RID: 10961
		internal int[] f001d65;

		// Token: 0x04002AD2 RID: 10962
		internal ArrayList f001d66;
	}
}
