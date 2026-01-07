using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS073
{
	// Token: 0x02000602 RID: 1538
	internal class c000679 : c000674
	{
		// Token: 0x06003AD6 RID: 15062 RVA: 0x0013A7F8 File Offset: 0x001389F8
		internal c000679(c000194 reader)
		{
			int num = (int)reader.p000110.Position;
			int num2 = (int)reader.m000540();
			if (num2 != 0)
			{
				throw new InvalidOperationException(string.Intern("Unexpected cmap table version."));
			}
			int num3 = (int)reader.m000540();
			for (int i = 0; i < num3; i++)
			{
				this.f001d4c = (int)reader.m000540();
				this.f001d4d = (int)reader.m000540();
				int num4 = reader.m00053d();
				if (this.f001d4c == 3 && (this.f001d4d == 1 || this.f001d4d == 0))
				{
					int num5 = (int)reader.p000110.Position;
					int num6 = num + num4;
					reader.p000110.Position = (long)num6;
					int num7 = (int)reader.m000540();
					if (num7 == 4)
					{
						reader.p000110.Position = (long)num6;
						this.m0011f2(reader);
						return;
					}
					reader.p000110.Position = (long)num5;
				}
			}
			throw new InvalidOperationException(string.Intern("Cannot find a required cmap table."));
		}

		// Token: 0x06003AD7 RID: 15063 RVA: 0x0013A8EC File Offset: 0x00138AEC
		private void m0011f2(c000194 p0)
		{
			int num = (int)p0.p000110.Position;
			int num2 = (int)p0.m000540();
			if (num2 != 4)
			{
				throw new InvalidOperationException("Unexpected cmap subtable format.");
			}
			int num3 = (int)p0.m000540();
			this.f001722 = (int)p0.m000540();
			this.f001d4e = (int)p0.m000540();
			this.f001d4f = (int)p0.m000540();
			this.f001d50 = (int)p0.m000540();
			this.f001d51 = (int)p0.m000540();
			int p = this.f001d4e / 2;
			this.f001d52 = c000679.m0011f6(p0, p);
			p0.m000540();
			this.f001d53 = c000679.m0011f6(p0, p);
			this.f001d54 = c000679.m00054d(p0, p);
			this.f001d55 = c000679.m0011f6(p0, p);
			int num4 = num + num3;
			int num5 = num4 - (int)p0.p000110.Position;
			int p2 = num5 / 2;
			this.f001d56 = c000679.m0011f6(p0, p2);
		}

		// Token: 0x06003AD8 RID: 15064 RVA: 0x0013A9D0 File Offset: 0x00138BD0
		internal c00066e m0011f3(c000677 p0)
		{
			c00066e c00066e = new c00066e();
			int num = this.f001d52.Length;
			for (int i = 0; i < num; i++)
			{
				for (int j = this.f001d53[i]; j <= this.f001d52[i]; j++)
				{
					int num2 = this.f001d55[i];
					int num3 = num2;
					int num6;
					if (num3 != 0)
					{
						if (num3 != 65535)
						{
							int num4 = j - this.f001d53[i];
							int num5 = this.f001d55[i] / 2 + num4 - num + i;
							num6 = this.f001d56[num5];
							if (num6 != 0)
							{
								num6 = (num6 + this.f001d54[i] & 65535);
							}
						}
						else
						{
							num6 = 0;
						}
					}
					else
					{
						num6 = (j + this.f001d54[i] & 65535);
					}
					c000678 c = p0.m0011f1(num6);
					c00066f c00066f = new c00066f((char)j, num6, (int)c.f001d45, (int)c.f001d46);
					c00066e.Add(c00066f.p000359, c00066f);
					if (c00066f.p00053d == 0)
					{
						c00066e.p00053c = c00066f;
					}
				}
			}
			return c00066e;
		}

		// Token: 0x06003AD9 RID: 15065 RVA: 0x0013AAE0 File Offset: 0x00138CE0
		internal void m0011f4(c00002f p0)
		{
			int p = p0.p000006 - 1;
			if (p0.m00006c(p) != 65535)
			{
				throw new InvalidOperationException("Last character is supposed to be the 0xffff (the missing character).");
			}
			if ((int)p0.m00006b(p) != 0)
			{
				throw new InvalidOperationException("Glyph index for the missing character is expected to be zero.");
			}
			int p2 = p0.p000006;
			this.f001d4e = p2 * 2;
			this.f001d4f = 2 << (int)Math.Floor(Math.Log((double)p2, 2.0));
			this.f001d50 = (int)Math.Log((double)this.f001d4f / 2.0, 2.0);
			this.f001d51 = 2 * p2 - this.f001d4f;
			this.f001d52 = new int[p2];
			this.f001d53 = new int[p2];
			this.f001d54 = new int[p2];
			this.f001d55 = new int[p2];
			this.f001d56 = new int[0];
			for (int i = 0; i < p0.p000006; i++)
			{
				int num = p0.m00006c(i);
				int num2 = (int)p0.m00006b(i);
				this.f001d52[i] = num;
				this.f001d53[i] = num;
				this.f001d54[i] = num2 - num;
			}
		}

		// Token: 0x06003ADA RID: 15066 RVA: 0x0013AC10 File Offset: 0x00138E10
		internal override void m000006(c0002f8 p0)
		{
			p0.m000991(0);
			p0.m000991(1);
			p0.m000991((ushort)this.f001d4c);
			p0.m000991((ushort)this.f001d4d);
			p0.m000990(12U);
			this.m0011f5(p0);
		}

		// Token: 0x06003ADB RID: 15067 RVA: 0x0013AC4C File Offset: 0x00138E4C
		private void m0011f5(c0002f8 p0)
		{
			long position = p0.p000110.Position;
			p0.m000991(4);
			int num = 16 + this.f001d4e * 4 + this.f001d56.Length * 2;
			p0.m000991((ushort)num);
			p0.m000991((ushort)this.f001722);
			p0.m000991((ushort)this.f001d4e);
			p0.m000991((ushort)this.f001d4f);
			p0.m000991((ushort)this.f001d50);
			p0.m000991((ushort)this.f001d51);
			c000679.m0011f7(this.f001d52, p0);
			p0.m000991(0);
			c000679.m0011f7(this.f001d53, p0);
			c000679.m0011f8(this.f001d54, p0);
			c000679.m0011f7(this.f001d55, p0);
			c000679.m0011f7(this.f001d56, p0);
		}

		// Token: 0x06003ADC RID: 15068 RVA: 0x0013AD10 File Offset: 0x00138F10
		private static int[] m0011f6(c000194 p0, int p1)
		{
			int[] array = new int[p1];
			for (int i = 0; i < p1; i++)
			{
				array[i] = (int)p0.m000540();
			}
			return array;
		}

		// Token: 0x06003ADD RID: 15069 RVA: 0x0013AD3C File Offset: 0x00138F3C
		private static int[] m00054d(c000194 p0, int p1)
		{
			int[] array = new int[p1];
			for (int i = 0; i < p1; i++)
			{
				array[i] = (int)p0.m00053f();
			}
			return array;
		}

		// Token: 0x06003ADE RID: 15070 RVA: 0x0013AD68 File Offset: 0x00138F68
		private static void m0011f7(int[] p0, c0002f8 p1)
		{
			foreach (int num in p0)
			{
				p1.m000991((ushort)num);
			}
		}

		// Token: 0x06003ADF RID: 15071 RVA: 0x0013AD94 File Offset: 0x00138F94
		private static void m0011f8(int[] p0, c0002f8 p1)
		{
			foreach (int num in p0)
			{
				p1.m0000a7((short)num);
			}
		}

		// Token: 0x04002AB1 RID: 10929
		private const int f001d47 = 4;

		// Token: 0x04002AB2 RID: 10930
		internal const int f001d48 = 3;

		// Token: 0x04002AB3 RID: 10931
		internal const int f001d49 = 0;

		// Token: 0x04002AB4 RID: 10932
		internal const int f001d4a = 1;

		// Token: 0x04002AB5 RID: 10933
		internal const int f001d4b = 1033;

		// Token: 0x04002AB6 RID: 10934
		internal int f001d4c;

		// Token: 0x04002AB7 RID: 10935
		internal int f001d4d;

		// Token: 0x04002AB8 RID: 10936
		internal int f001722;

		// Token: 0x04002AB9 RID: 10937
		internal int f001d4e;

		// Token: 0x04002ABA RID: 10938
		internal int f001d4f;

		// Token: 0x04002ABB RID: 10939
		internal int f001d50;

		// Token: 0x04002ABC RID: 10940
		internal int f001d51;

		// Token: 0x04002ABD RID: 10941
		internal int[] f001d52;

		// Token: 0x04002ABE RID: 10942
		internal int[] f001d53;

		// Token: 0x04002ABF RID: 10943
		internal int[] f001d54;

		// Token: 0x04002AC0 RID: 10944
		internal int[] f001d55;

		// Token: 0x04002AC1 RID: 10945
		internal int[] f001d56;
	}
}
