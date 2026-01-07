using System;
using System.Drawing;

namespace Aspose.Words.NS013
{
	// Token: 0x020001C9 RID: 457
	internal struct c0002cd
	{
		// Token: 0x0600112F RID: 4399 RVA: 0x00040890 File Offset: 0x0003EA90
		public c0002cd(float h, float s, float b)
		{
			this.f000f57 = 255;
			this.f000f54 = Math.Min(Math.Max(h, 0f), 255f);
			this.f000f55 = Math.Min(Math.Max(s, 0f), 255f);
			this.f000f56 = Math.Min(Math.Max(b, 0f), 255f);
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x000408FC File Offset: 0x0003EAFC
		public c0002cd(int a, float h, float s, float b)
		{
			this.f000f57 = a;
			this.f000f54 = Math.Min(Math.Max(h, 0f), 255f);
			this.f000f55 = Math.Min(Math.Max(s, 0f), 255f);
			this.f000f56 = Math.Min(Math.Max(b, 0f), 255f);
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x00040964 File Offset: 0x0003EB64
		public c0002cd(Color color)
		{
			c0002cd c0002cd = c0002cd.m000913(color);
			this.f000f57 = c0002cd.f000f57;
			this.f000f54 = c0002cd.f000f54;
			this.f000f55 = c0002cd.f000f55;
			this.f000f56 = c0002cd.f000f56;
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06001132 RID: 4402 RVA: 0x000409AC File Offset: 0x0003EBAC
		public float p000214
		{
			get
			{
				return this.f000f54;
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06001133 RID: 4403 RVA: 0x000409B4 File Offset: 0x0003EBB4
		public float p000215
		{
			get
			{
				return this.f000f55;
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06001134 RID: 4404 RVA: 0x000409BC File Offset: 0x0003EBBC
		public float p000216
		{
			get
			{
				return this.f000f56;
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06001135 RID: 4405 RVA: 0x000409C4 File Offset: 0x0003EBC4
		public int p000217
		{
			get
			{
				return this.f000f57;
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06001136 RID: 4406 RVA: 0x000409CC File Offset: 0x0003EBCC
		public Color p0000e8
		{
			get
			{
				return c0002cd.m000912(this);
			}
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x000409DC File Offset: 0x0003EBDC
		public static Color m00090f(Color p0, float p1)
		{
			c0002cd p2 = c0002cd.m000913(p0);
			p2.f000f54 += p1;
			p2.f000f54 = Math.Min(Math.Max(p2.f000f54, 0f), 255f);
			return c0002cd.m000912(p2);
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x00040A28 File Offset: 0x0003EC28
		public static Color m000910(Color p0, float p1)
		{
			c0002cd p2 = c0002cd.m000913(p0);
			p2.f000f55 += p1;
			p2.f000f55 = Math.Min(Math.Max(p2.f000f55, 0f), 255f);
			return c0002cd.m000912(p2);
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x00040A74 File Offset: 0x0003EC74
		public static Color m000911(Color p0, float p1)
		{
			c0002cd p2 = c0002cd.m000913(p0);
			p2.f000f56 += p1;
			p2.f000f56 = Math.Min(Math.Max(p2.f000f56, 0f), 255f);
			return c0002cd.m000912(p2);
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x00040AC0 File Offset: 0x0003ECC0
		public static Color m000912(c0002cd p0)
		{
			float val = p0.f000f56;
			float val2 = p0.f000f56;
			float val3 = p0.f000f56;
			if (p0.f000f55 != 0f)
			{
				float num = p0.f000f56;
				float num2 = p0.f000f56 * p0.f000f55 / 255f;
				float num3 = p0.f000f56 - num2;
				float num4 = p0.f000f54 * 360f / 255f;
				if (num4 < 60f)
				{
					val = num;
					val2 = num4 * num2 / 60f + num3;
					val3 = num3;
				}
				else if (num4 < 120f)
				{
					val = -(num4 - 120f) * num2 / 60f + num3;
					val2 = num;
					val3 = num3;
				}
				else if (num4 < 180f)
				{
					val = num3;
					val2 = num;
					val3 = (num4 - 120f) * num2 / 60f + num3;
				}
				else if (num4 < 240f)
				{
					val = num3;
					val2 = -(num4 - 240f) * num2 / 60f + num3;
					val3 = num;
				}
				else if (num4 < 300f)
				{
					val = (num4 - 240f) * num2 / 60f + num3;
					val2 = num3;
					val3 = num;
				}
				else if (num4 <= 360f)
				{
					val = num;
					val2 = num3;
					val3 = -(num4 - 360f) * num2 / 60f + num3;
				}
				else
				{
					val = 0f;
					val2 = 0f;
					val3 = 0f;
				}
			}
			return Color.FromArgb(p0.f000f57, c0001c3.m00065f((double)Math.Min(Math.Max(val, 0f), 255f)), c0001c3.m00065f((double)Math.Min(Math.Max(val2, 0f), 255f)), c0001c3.m00065f((double)Math.Min(Math.Max(val3, 0f), 255f)));
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x00040C8C File Offset: 0x0003EE8C
		public static c0002cd m000913(Color p0)
		{
			c0002cd result = new c0002cd(0f, 0f, 0f);
			result.f000f57 = (int)p0.A;
			float num = (float)p0.R;
			float num2 = (float)p0.G;
			float num3 = (float)p0.B;
			float num4 = Math.Max(num, Math.Max(num2, num3));
			if (num4 <= 0f)
			{
				return result;
			}
			float num5 = Math.Min(num, Math.Min(num2, num3));
			float num6 = num4 - num5;
			if (num4 > num5)
			{
				if (num2 == num4)
				{
					result.f000f54 = (num3 - num) / num6 * 60f + 120f;
				}
				else if (num3 == num4)
				{
					result.f000f54 = (num - num2) / num6 * 60f + 240f;
				}
				else if (num3 > num2)
				{
					result.f000f54 = (num2 - num3) / num6 * 60f + 360f;
				}
				else
				{
					result.f000f54 = (num2 - num3) / num6 * 60f;
				}
				if (result.f000f54 < 0f)
				{
					result.f000f54 += 360f;
				}
			}
			else
			{
				result.f000f54 = 0f;
			}
			result.f000f54 *= 0.7083333f;
			result.f000f55 = num6 / num4 * 255f;
			result.f000f56 = num4;
			return result;
		}

		// Token: 0x04000F48 RID: 3912
		private float f000f54;

		// Token: 0x04000F49 RID: 3913
		private float f000f55;

		// Token: 0x04000F4A RID: 3914
		private float f000f56;

		// Token: 0x04000F4B RID: 3915
		private int f000f57;
	}
}
