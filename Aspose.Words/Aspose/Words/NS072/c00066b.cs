using System;

namespace Aspose.Words.NS072
{
	// Token: 0x020005E9 RID: 1513
	internal class c00066b : c00066a
	{
		// Token: 0x06003A59 RID: 14937 RVA: 0x001385E0 File Offset: 0x001367E0
		private c00066b(c000624 context, int nInputs, int nOutputs, int nSamples, float[,] samples, float[] domain, float[] range) : base(context, nInputs, nOutputs, domain, range)
		{
			this.f001cd2 = samples;
			this.f001cd3 = nSamples;
		}

		// Token: 0x06003A5A RID: 14938 RVA: 0x00138608 File Offset: 0x00136808
		internal static c00066b m0011cf(c000624 p0, float[,] p1, int p2, int p3, int p4)
		{
			int num = p3 + p4;
			float[] array = new float[num];
			float[] array2 = new float[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = float.PositiveInfinity;
				array2[i] = float.NegativeInfinity;
			}
			for (int j = 0; j < p2; j++)
			{
				for (int k = 0; k < num; k++)
				{
					if (array[k] > p1[j, k])
					{
						array[k] = p1[j, k];
					}
					if (array2[k] < p1[j, k])
					{
						array2[k] = p1[j, k];
					}
				}
			}
			float[] array3 = new float[p3 * 2];
			float[] array4 = new float[p4 * 2];
			for (int l = 0; l < num; l++)
			{
				if (l < p3)
				{
					array3[l * 2] = array[l];
					array3[l * 2 + 1] = array2[l];
				}
				else
				{
					array4[(l - p3) * 2] = array[l];
					array4[(l - p3) * 2 + 1] = array2[l];
				}
			}
			p1 = c00066b.m0011d0(p1, array3, array4, ref p2, p3, p4);
			return new c00066b(p0, p3, p4, p2, p1, array3, array4);
		}

		// Token: 0x06003A5B RID: 14939 RVA: 0x00138720 File Offset: 0x00136920
		private static float[,] m0011d0(float[,] p0, float[] p1, float[] p2, ref int p3, int p4, int p5)
		{
			if (p4 != 1)
			{
				throw new NotImplementedException("Only support functions with one input variable.");
			}
			float[,] array = p0;
			float[] array2;
			if (c00066b.m0011d1(p0, p3, p4, out array2))
			{
				array2[0] = (p1[1] - p1[0]) / 256f;
				array = new float[256, p4 + p5];
				int num = -1;
				int num2 = 0;
				for (int i = 0; i < 256; i++)
				{
					array[i, 0] = (float)i * array2[0];
					float num3 = p0[num2, 0];
					float num4 = (num >= 0) ? p0[num, 0] : 0f;
					for (int j = p4; j < p5 + p4; j++)
					{
						float num5 = p0[num2, j];
						float num6 = (num >= 0) ? p0[num, j] : 0f;
						if (num3 - num4 != 0f)
						{
							array[i, j] = (num5 - num6) / (num3 - num4) * (array[i, 0] - num4) + num6;
							if (array[i, j] < p2[(j - p4) * 2])
							{
								array[i, j] = p2[(j - p4) * 2];
							}
							if (array[i, j] > p2[(j - p4) * 2 + 1])
							{
								array[i, j] = p2[(j - p4) * 2 + 1];
							}
						}
						else
						{
							array[i, j] = num5;
						}
					}
					if (array[i, 0] >= p0[num2, 0])
					{
						num2++;
						num++;
					}
				}
				p3 = 256;
			}
			return array;
		}

		// Token: 0x06003A5C RID: 14940 RVA: 0x001388B4 File Offset: 0x00136AB4
		private static bool m0011d1(float[,] p0, int p1, int p2, out float[] p3)
		{
			bool result = false;
			p3 = new float[p2];
			for (int i = 0; i < p2; i++)
			{
				p3[i] = float.PositiveInfinity;
			}
			for (int j = 1; j < p1; j++)
			{
				for (int k = 0; k < p2; k++)
				{
					float num = p0[j, k] - p0[j - 1, k];
					if (num != p3[k] && p3[k] != float.PositiveInfinity)
					{
						result = true;
					}
					if (num < p3[k])
					{
						p3[k] = num;
					}
				}
			}
			return result;
		}

		// Token: 0x06003A5D RID: 14941 RVA: 0x00138934 File Offset: 0x00136B34
		internal override void m001162(c000621 p0)
		{
			base.m001162(p0);
			p0.m00113a("/Size", c000622.m001148(this.f001cd3.ToString()));
			p0.m00113a("/BitsPerSample", (int)this.f001cd1);
		}

		// Token: 0x06003A5E RID: 14942 RVA: 0x00138978 File Offset: 0x00136B78
		public override void WriteToPdf(c000621 writer)
		{
			if (this.f001cd1 != 8)
			{
				throw new NotImplementedException("Only 8 bit per sample functions supported so far.");
			}
			byte[,] array = new byte[this.f001cd3, base.p000529 + base.p00052a];
			for (int i = 0; i < base.p000529 + base.p00052a; i++)
			{
				float num;
				float num2;
				if (i < base.p000529)
				{
					num = base.p000527[i * 2];
					num2 = base.p000527[i * 2 + 1];
				}
				else
				{
					num = base.p000528[(i - base.p000529) * 2];
					num2 = base.p000528[(i - base.p000529) * 2 + 1];
				}
				float num3 = (num2 - num != 0f) ? (255f / (num2 - num)) : 1f;
				for (int j = 0; j < this.f001cd3; j++)
				{
					float num4 = this.f001cd2[j, i];
					array[j, i] = (byte)Math.Round((double)((num4 - num) * num3));
				}
			}
			for (int k = 0; k < this.f001cd3; k++)
			{
				for (int l = base.p000529; l < base.p000529 + base.p00052a; l++)
				{
					base.m0000a5(array[k, l]);
				}
			}
			base.WriteToPdf(writer);
		}

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06003A5F RID: 14943 RVA: 0x00138AC0 File Offset: 0x00136CC0
		protected override int FunctionType
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x040029CD RID: 10701
		private const int f001ccf = 256;

		// Token: 0x040029CE RID: 10702
		private const byte f001cd0 = 8;

		// Token: 0x040029CF RID: 10703
		private readonly byte f001cd1 = 8;

		// Token: 0x040029D0 RID: 10704
		private readonly float[,] f001cd2;

		// Token: 0x040029D1 RID: 10705
		private readonly int f001cd3;
	}
}
