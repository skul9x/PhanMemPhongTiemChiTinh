using System;
using Aspose.Words.NS027;

namespace Aspose.Words.NS070
{
	// Token: 0x02000596 RID: 1430
	internal class c000610
	{
		// Token: 0x0600373A RID: 14138 RVA: 0x00129F60 File Offset: 0x00128160
		internal c000610(c0002d4 span)
		{
			this.f001b56 = span.p000142.Underline;
		}

		// Token: 0x0600373C RID: 14140 RVA: 0x0012A00C File Offset: 0x0012820C
		internal void m0010f2(c0002d4 p0)
		{
			if (!p0.p000142.Hidden && p0.p000142.Underline != this.f001b56)
			{
				throw new ArgumentException(string.Intern("Wrong underline type."), "span");
			}
			int num = (p0.p00007c == null) ? 1 : p0.p00007c.Length;
			this.f001b57 += c000610.m0010f3(p0.p000142) * (float)num;
			if (!c00060e.m0010ea(p0.p000142.Underline))
			{
				this.f001b58 += c000610.m0010f4(p0.p000142) * (float)num;
			}
			else
			{
				float[] array = c000610.m0010f5(p0.p000142);
				this.f001b59[0] += array[0] * (float)num;
				this.f001b59[1] += array[1] * (float)num;
			}
			this.f001b5a += num;
		}

		// Token: 0x0600373D RID: 14141 RVA: 0x0012A0F8 File Offset: 0x001282F8
		private static float m0010f3(Font p0)
		{
			if (p0.Hidden)
			{
				return 1f;
			}
			Underline underline = p0.Underline;
			float num;
			if (underline <= Underline.DashLong)
			{
				switch (underline)
				{
				case Underline.Single:
				case Underline.Words:
				case Underline.Dotted:
				case Underline.Dash:
				case Underline.DotDash:
				case Underline.DotDotDash:
					break;
				case Underline.Double:
					num = (p0.Bold ? 0.05f : 0.025f);
					goto IL_135;
				case (Underline)5:
				case (Underline)8:
				case (Underline)12:
				case (Underline)13:
				case (Underline)14:
				case (Underline)15:
				case (Underline)16:
				case (Underline)17:
				case (Underline)18:
				case (Underline)19:
				case (Underline)21:
				case (Underline)22:
				case (Underline)24:
					goto IL_123;
				case Underline.Thick:
				case Underline.DottedHeavy:
				case Underline.DashHeavy:
				case Underline.DotDashHeavy:
				case Underline.DotDotDashHeavy:
					goto IL_C7;
				case Underline.Wavy:
				case Underline.WavyHeavy:
					num = (p0.Bold ? 0.15f : 0.1f);
					goto IL_135;
				default:
					if (underline != Underline.DashLong)
					{
						goto IL_123;
					}
					break;
				}
				num = (p0.Bold ? 0.1f : 0.05f);
				goto IL_135;
			}
			if (underline == Underline.WavyDouble)
			{
				num = (p0.Bold ? 0.0625f : 0.0375f);
				goto IL_135;
			}
			if (underline != Underline.DashLongHeavy)
			{
				goto IL_123;
			}
			IL_C7:
			num = (p0.Bold ? 0.1f : 0.075f);
			goto IL_135;
			IL_123:
			throw new InvalidOperationException(string.Intern("Unexpected underline type."));
			IL_135:
			return p0.m000c09(true) * num;
		}

		// Token: 0x0600373E RID: 14142 RVA: 0x0012A244 File Offset: 0x00128444
		private static float m0010f4(Font p0)
		{
			float num;
			if (!p0.Hidden)
			{
				Underline underline = p0.Underline;
				if (underline <= Underline.WavyHeavy)
				{
					switch (underline)
					{
					case Underline.Single:
					case Underline.Words:
					case Underline.Dotted:
					case Underline.Dash:
					case Underline.DotDash:
					case Underline.DotDotDash:
						goto IL_99;
					case Underline.Double:
					case (Underline)5:
					case (Underline)8:
						goto IL_DE;
					case Underline.Thick:
						goto IL_B0;
					case Underline.Wavy:
						break;
					default:
						switch (underline)
						{
						case Underline.DottedHeavy:
						case Underline.DashHeavy:
						case Underline.DotDashHeavy:
						case Underline.DotDotDashHeavy:
							goto IL_B0;
						case (Underline)21:
						case (Underline)22:
						case (Underline)24:
							goto IL_DE;
						case Underline.WavyHeavy:
							break;
						default:
							goto IL_DE;
						}
						break;
					}
					num = (p0.Bold ? 0.1375f : 0.112500004f);
					goto IL_F0;
				}
				if (underline != Underline.DashLong)
				{
					if (underline != Underline.DashLongHeavy)
					{
						goto IL_DE;
					}
					goto IL_B0;
				}
				IL_99:
				num = (p0.Bold ? 0.16250001f : 0.1375f);
				goto IL_F0;
				IL_B0:
				num = (p0.Bold ? 0.112500004f : 0.1f);
				goto IL_F0;
				IL_DE:
				throw new InvalidOperationException(string.Intern("Unexpected underline type."));
			}
			num = (p0.Bold ? 0.16250001f : 0.1375f);
			IL_F0:
			return p0.m000c09(true) * num;
		}

		// Token: 0x0600373F RID: 14143 RVA: 0x0012A34C File Offset: 0x0012854C
		private static float[] m0010f5(Font p0)
		{
			Underline underline = p0.Underline;
			float[] array;
			if (underline != Underline.Double)
			{
				if (underline != Underline.WavyDouble)
				{
					throw new InvalidOperationException(string.Intern("Unexpected underline type."));
				}
				array = (p0.Bold ? c000610.f001b5e : c000610.f001b5c);
			}
			else
			{
				array = (p0.Bold ? c000610.f001b5d : c000610.f001b5b);
			}
			float[] array2 = new float[2];
			for (int i = 0; i < 2; i++)
			{
				array2[i] = p0.m000c09(true) * array[i];
			}
			return array2;
		}

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x06003740 RID: 14144 RVA: 0x0012A3D0 File Offset: 0x001285D0
		internal float p0004c8
		{
			get
			{
				return this.f001b57 / (float)this.f001b5a;
			}
		}

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x06003741 RID: 14145 RVA: 0x0012A3E0 File Offset: 0x001285E0
		internal float p0004c9
		{
			get
			{
				return this.f001b58 / (float)this.f001b5a;
			}
		}

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x06003742 RID: 14146 RVA: 0x0012A3F0 File Offset: 0x001285F0
		internal float[] p0004ca
		{
			get
			{
				float[] array = this.f001b59.Clone() as float[];
				array[0] /= (float)this.f001b5a;
				array[1] /= (float)this.f001b5a;
				return array;
			}
		}

		// Token: 0x040027E9 RID: 10217
		private const float f001b45 = 0.0125f;

		// Token: 0x040027EA RID: 10218
		private const float f001b46 = 0.05f;

		// Token: 0x040027EB RID: 10219
		private const float f001b47 = 0.075f;

		// Token: 0x040027EC RID: 10220
		private const float f001b48 = 0.025f;

		// Token: 0x040027ED RID: 10221
		private const float f001b49 = 0.1f;

		// Token: 0x040027EE RID: 10222
		private const float f001b4a = 0.0375f;

		// Token: 0x040027EF RID: 10223
		private const float f001b4b = 0.1375f;

		// Token: 0x040027F0 RID: 10224
		private const float f001b4c = 0.1f;

		// Token: 0x040027F1 RID: 10225
		private const float f001b4d = 0.112500004f;

		// Token: 0x040027F2 RID: 10226
		private const float f001b4e = 0.1f;

		// Token: 0x040027F3 RID: 10227
		private const float f001b4f = 0.1f;

		// Token: 0x040027F4 RID: 10228
		private const float f001b50 = 0.05f;

		// Token: 0x040027F5 RID: 10229
		private const float f001b51 = 0.15f;

		// Token: 0x040027F6 RID: 10230
		private const float f001b52 = 0.0625f;

		// Token: 0x040027F7 RID: 10231
		private const float f001b53 = 0.16250001f;

		// Token: 0x040027F8 RID: 10232
		private const float f001b54 = 0.112500004f;

		// Token: 0x040027F9 RID: 10233
		private const float f001b55 = 0.1375f;

		// Token: 0x040027FA RID: 10234
		private Underline f001b56;

		// Token: 0x040027FB RID: 10235
		private float f001b57;

		// Token: 0x040027FC RID: 10236
		private float f001b58;

		// Token: 0x040027FD RID: 10237
		private float[] f001b59 = new float[2];

		// Token: 0x040027FE RID: 10238
		private int f001b5a;

		// Token: 0x040027FF RID: 10239
		private static readonly float[] f001b5b = new float[]
		{
			0.075f,
			0.15f
		};

		// Token: 0x04002800 RID: 10240
		private static readonly float[] f001b5c = new float[]
		{
			0.0875f,
			0.1375f
		};

		// Token: 0x04002801 RID: 10241
		private static readonly float[] f001b5d = new float[]
		{
			0.0875f,
			0.1875f
		};

		// Token: 0x04002802 RID: 10242
		private static readonly float[] f001b5e = new float[]
		{
			0.1f,
			0.175f
		};
	}
}
