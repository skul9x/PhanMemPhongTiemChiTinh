using System;
using System.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS068;

namespace Aspose.Words.NS070
{
	// Token: 0x0200058E RID: 1422
	internal class c000606
	{
		// Token: 0x060036AA RID: 13994 RVA: 0x00127098 File Offset: 0x00125298
		internal void m000931(c000607 p0, c000607 p1, bool p2, bool p3, c00060a p4)
		{
			this.f001b00 = p0;
			this.f001b03 = p1;
			this.f001b26 = p2;
			this.f001b27 = p3;
			this.f001b24 = this.f001b00.p0004b5;
			this.f001b25 = this.f001b03.p0004b5;
			this.m0010ad();
			this.m0010ae();
			this.m0010b2(p4);
			if (this.p0004b2)
			{
				this.m0010b4(p4);
			}
		}

		// Token: 0x060036AB RID: 13995 RVA: 0x00127108 File Offset: 0x00125308
		private void m0010ad()
		{
			if (!this.f001b26)
			{
				return;
			}
			if (this.p0004b3)
			{
				this.f001b24 = this.m0010b5(this.m0010b1(this.f001b00) / 2f);
				this.f001b25 = this.m0010b6(this.m0010b1(this.f001b03) / 2f);
			}
			switch (this.p0004b0)
			{
			case BorderType.Bottom:
				this.f001b24.Y = this.f001b25.Y;
				break;
			case BorderType.Left:
				this.f001b24.X = this.f001b24.X - this.p0000e6 / 2f;
				this.f001b25.X = this.f001b25.X - this.p0000e6 / 2f;
				return;
			case BorderType.Right:
				this.f001b24.X = this.f001b24.X + this.p0000e6 / 2f;
				this.f001b25.X = this.f001b25.X + this.p0000e6 / 2f;
				return;
			case BorderType.Top:
				return;
			case BorderType.Horizontal:
				break;
			case BorderType.Vertical:
				this.f001b24.X = this.f001b24.X + this.p0000e6 / 2f;
				this.f001b25.X = this.f001b25.X + this.p0000e6 / 2f;
				if (this.f001b03.p0004b9 && this.f001b03.p0004c4)
				{
					this.f001b25.Y = this.f001b03.p0004bb.p0004b5.Y;
					return;
				}
				return;
			default:
				return;
			}
			this.f001b24.Y = this.f001b24.Y + this.p0000e6;
			this.f001b25.Y = this.f001b25.Y + this.p0000e6;
		}

		// Token: 0x060036AC RID: 13996 RVA: 0x001272C4 File Offset: 0x001254C4
		private void m0010ae()
		{
			if (this.m0010af())
			{
				this.f001b24 = this.m0010b5(-this.m0010b1(this.f001b00));
			}
			if (this.m0010b0())
			{
				this.f001b25 = this.m0010b6(-this.m0010b1(this.f001b03));
			}
		}

		// Token: 0x060036AD RID: 13997 RVA: 0x00127314 File Offset: 0x00125514
		private bool m0010af()
		{
			if (this.f001b00.p0004c1)
			{
				return this.f001b26 || !this.p0004b4 || this.f001b00.p0004b8;
			}
			return this.p0004b4 || this.f001b00.p0004c0;
		}

		// Token: 0x060036AE RID: 13998 RVA: 0x00127364 File Offset: 0x00125564
		private bool m0010b0()
		{
			if (this.f001b03.p0004c1)
			{
				return !this.f001b26 || !this.p0004b4;
			}
			if (this.f001b26)
			{
				return !this.p0004b4 && this.f001b03.p0004c0;
			}
			if (this.p0004b4)
			{
				return !this.f001b03.p0004c0;
			}
			return this.f001b03.p0004c0;
		}

		// Token: 0x060036AF RID: 13999 RVA: 0x001273D4 File Offset: 0x001255D4
		private float m0010b1(c000607 p0)
		{
			switch (this.p0004b0)
			{
			case BorderType.Bottom:
				return p0.p00021f.p0000e6;
			case BorderType.Left:
				return p0.p00021e.p0000e6;
			case BorderType.Right:
				return p0.p00021d.p0000e6;
			case BorderType.Top:
				return p0.p000220.p0000e6;
			case BorderType.Horizontal:
				if (p0.p0004c5)
				{
					return p0.p00021f.p0000e6;
				}
				return p0.p000220.p0000e6;
			case BorderType.Vertical:
				if (p0.p0004c4)
				{
					return p0.p00021e.p0000e6;
				}
				return p0.p00021d.p0000e6;
			default:
				throw new InvalidOperationException(string.Intern("Unexpected border type."));
			}
		}

		// Token: 0x060036B0 RID: 14000 RVA: 0x0012748C File Offset: 0x0012568C
		private void m0010b2(c00060a p0)
		{
			float[] p = null;
			int[] array = null;
			bool p0004ad = this.p0004ad;
			if (p0004ad)
			{
				bool p2 = this.f001b00.p0004be ^ this.p0004a8 ^ this.p0004aa ^ this.p0004ac;
				p = this.m000bd3(p2);
				array = this.m0010b7(this.f001b00);
			}
			float[] p3 = null;
			int[] array2 = null;
			bool p0004ae = this.p0004ae;
			if (p0004ae)
			{
				bool p4 = this.f001b03.p0004be ^ this.p0004a9 ^ this.p0004ab ^ this.p0004ac;
				p3 = this.m000bd3(p4);
				array2 = this.m0010b7(this.f001b03);
			}
			float[] array3 = this.m000bd3(this.p0004ac);
			for (int i = 0; i < array3.Length; i++)
			{
				float p5 = array3[i] / 2f;
				this.m0007a7(p5);
				if (!c0001c3.m00063f((long)i))
				{
					PointF p6 = this.f001b24;
					PointF p7 = this.f001b25;
					if (p0004ad)
					{
						p6 = this.m0010b5(c000606.m0010b9(array[i], p));
					}
					if (p0004ae)
					{
						p7 = this.m0010b6(c000606.m0010b9(array2[i], p3));
					}
					c0005f1 c0005f = this.m0010ba(p6, p7, i, array3[i]);
					if (array3.Length == 1)
					{
						this.m0010b3(c0005f.p000111);
					}
					p0.m0010c0(c0005f);
				}
				this.m0007a7(p5);
			}
		}

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x060036B1 RID: 14001 RVA: 0x001275E4 File Offset: 0x001257E4
		private bool p0004a8
		{
			get
			{
				switch (this.p0004b0)
				{
				case BorderType.Bottom:
				case BorderType.Horizontal:
					return true;
				case BorderType.Left:
					return false;
				case BorderType.Right:
				case BorderType.Vertical:
					return true;
				case BorderType.Top:
					return false;
				default:
					throw new Exception(string.Intern("Unknown border type."));
				}
			}
		}

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x060036B2 RID: 14002 RVA: 0x00127634 File Offset: 0x00125834
		private bool p0004a9
		{
			get
			{
				switch (this.p0004b0)
				{
				case BorderType.Bottom:
				case BorderType.Horizontal:
					return false;
				case BorderType.Left:
					return true;
				case BorderType.Right:
				case BorderType.Vertical:
					return false;
				case BorderType.Top:
					return true;
				default:
					throw new Exception(string.Intern("Unknown border type."));
				}
			}
		}

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x060036B3 RID: 14003 RVA: 0x00127684 File Offset: 0x00125884
		private bool p0004aa
		{
			get
			{
				switch (this.p0004b0)
				{
				case BorderType.Bottom:
				case BorderType.Right:
					return this.p0004af.p0002c6;
				case BorderType.Left:
				case BorderType.Top:
				case BorderType.Horizontal:
				case BorderType.Vertical:
					return false;
				default:
					throw new Exception(string.Intern("Unknown border type."));
				}
			}
		}

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x060036B4 RID: 14004 RVA: 0x001276D8 File Offset: 0x001258D8
		private bool p0004ab
		{
			get
			{
				switch (this.p0004b0)
				{
				case BorderType.Bottom:
					return false;
				case BorderType.Left:
					return this.f001b03.p0004b9 && this.p0004af.p0002c6;
				case BorderType.Right:
					return !this.f001b03.p0004b9 && this.p0004af.p0002c6;
				case BorderType.Top:
					return this.p0004af.p0002c6;
				case BorderType.Horizontal:
					return this.p0004af.p0002c6;
				case BorderType.Vertical:
					return false;
				default:
					throw new Exception(string.Intern("Unknown border type."));
				}
			}
		}

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x060036B5 RID: 14005 RVA: 0x00127770 File Offset: 0x00125970
		private bool p0004ac
		{
			get
			{
				switch (this.p0004b0)
				{
				case BorderType.Bottom:
				case BorderType.Right:
					return !this.p0004af.p0002c6;
				case BorderType.Left:
				case BorderType.Top:
					return false;
				case BorderType.Horizontal:
				case BorderType.Vertical:
					return true;
				default:
					throw new Exception(string.Intern("Unknown border type."));
				}
			}
		}

		// Token: 0x060036B6 RID: 14006 RVA: 0x001277C8 File Offset: 0x001259C8
		private float[] m000bd3(bool p0)
		{
			float[] array = Border.m000bd3(this.p0000e7, this.p0004b1);
			if (p0)
			{
				Array.Reverse(array);
			}
			return array;
		}

		// Token: 0x060036B7 RID: 14007 RVA: 0x001277F4 File Offset: 0x001259F4
		private void m0010b3(Pen p0)
		{
			float[] array = Border.m000bd1(this.p0000e7, 1f);
			if (array != null)
			{
				p0.DashPattern = array;
			}
		}

		// Token: 0x060036B8 RID: 14008 RVA: 0x0012781C File Offset: 0x00125A1C
		private void m0010b4(c00060a p0)
		{
			this.f001b24 = this.f001b00.p0004b5;
			this.f001b25 = this.f001b03.p0004b5;
			this.m0007a7(-this.p0000e6 / 2f);
			PointF p = this.m0010b5(-this.p0000e6);
			float num = (float)(this.p0004b3 ? 0 : 1);
			PointF p2 = this.m0010b6(this.p0000e6 * num);
			c0005f1 c0005f = c0005f1.m001077(p, p2);
			c0005f.p000111 = new Pen(Color.Black, this.p0000e6);
			p0.m0010c0(c0005f);
		}

		// Token: 0x060036B9 RID: 14009 RVA: 0x001278B0 File Offset: 0x00125AB0
		private void m0007a7(float p0)
		{
			switch (this.p0004b0)
			{
			case BorderType.Bottom:
			case BorderType.Horizontal:
				this.f001b24.Y = this.f001b24.Y - p0;
				this.f001b25.Y = this.f001b25.Y - p0;
				return;
			case BorderType.Left:
				this.f001b24.X = this.f001b24.X + p0;
				this.f001b25.X = this.f001b25.X + p0;
				return;
			case BorderType.Right:
			case BorderType.Vertical:
				this.f001b24.X = this.f001b24.X - p0;
				this.f001b25.X = this.f001b25.X - p0;
				return;
			case BorderType.Top:
				this.f001b24.Y = this.f001b24.Y + p0;
				this.f001b25.Y = this.f001b25.Y + p0;
				return;
			default:
				throw new InvalidOperationException(string.Intern("Unexpected border type."));
			}
		}

		// Token: 0x060036BA RID: 14010 RVA: 0x00127994 File Offset: 0x00125B94
		private PointF m0010b5(float p0)
		{
			if (this.p0004b4)
			{
				return new PointF(this.f001b24.X, this.f001b24.Y - p0);
			}
			return new PointF(this.f001b24.X - p0, this.f001b24.Y);
		}

		// Token: 0x060036BB RID: 14011 RVA: 0x001279E4 File Offset: 0x00125BE4
		private PointF m0010b6(float p0)
		{
			if (this.p0004b4)
			{
				return new PointF(this.f001b25.X, this.f001b25.Y + p0);
			}
			return new PointF(this.f001b25.X + p0, this.f001b25.Y);
		}

		// Token: 0x060036BC RID: 14012 RVA: 0x00127A34 File Offset: 0x00125C34
		private int[] m0010b7(c000607 p0)
		{
			switch (this.p0004af.p0002cd)
			{
			case 3:
				return this.m0010b8(p0, c000606.f001b28, c000606.f001b29, c000606.f001b2a);
			case 5:
				return this.m0010b8(p0, c000606.f001b2b, c000606.f001b2c, c000606.f001b2d);
			}
			return null;
		}

		// Token: 0x060036BD RID: 14013 RVA: 0x00127A94 File Offset: 0x00125C94
		private int[] m0010b8(c000607 p0, int[] p1, int[] p2, int[] p3)
		{
			switch (p0.p0004c2)
			{
			case 2:
				switch (this.p0004b0)
				{
				case BorderType.Horizontal:
					if (!p0.p0004c5)
					{
						return p2;
					}
					return p1;
				case BorderType.Vertical:
					if (!p0.p0004c3)
					{
						return p2;
					}
					return p1;
				default:
					return p1;
				}
				break;
			case 3:
				switch (this.p0004b0)
				{
				case BorderType.Horizontal:
					if (p0.p0004c5 && p0.p0004c6)
					{
						return p3;
					}
					if (!p0.p0004c5)
					{
						return p2;
					}
					return p1;
				case BorderType.Vertical:
					if (p0.p0004c3 && p0.p0004c4)
					{
						return p3;
					}
					if (!p0.p0004c3)
					{
						return p2;
					}
					return p1;
				default:
					return p1;
				}
				break;
			case 4:
				return p3;
			default:
				throw new Exception(string.Intern("Unexpected number of connected borders at a point."));
			}
		}

		// Token: 0x060036BE RID: 14014 RVA: 0x00127B64 File Offset: 0x00125D64
		private static float m0010b9(int p0, float[] p1)
		{
			float num = 0f;
			int num2 = p1.Length - 1;
			while (p0 > 0)
			{
				num += p1[num2];
				num2--;
				p0--;
			}
			return num;
		}

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x060036BF RID: 14015 RVA: 0x00127B94 File Offset: 0x00125D94
		private bool p0004ad
		{
			get
			{
				if (this.p0004b4)
				{
					return this.f001b00.p0004c6;
				}
				return this.f001b00.p0004c4;
			}
		}

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x060036C0 RID: 14016 RVA: 0x00127BB8 File Offset: 0x00125DB8
		private bool p0004ae
		{
			get
			{
				if (this.p0004b4)
				{
					return this.f001b03.p0004c5;
				}
				return this.f001b03.p0004c3;
			}
		}

		// Token: 0x060036C1 RID: 14017 RVA: 0x00127BDC File Offset: 0x00125DDC
		private c0005f1 m0010ba(PointF p0, PointF p1, int p2, float p3)
		{
			switch (this.p0000e7)
			{
			case LineStyle.Single:
			case LineStyle.Thick:
			case LineStyle.Double:
			case LineStyle.Hairline:
			case LineStyle.Dot:
			case LineStyle.DashLargeGap:
			case LineStyle.DotDash:
			case LineStyle.DotDotDash:
			case LineStyle.Triple:
			case LineStyle.ThinThickSmallGap:
			case LineStyle.ThickThinSmallGap:
			case LineStyle.ThinThickThinSmallGap:
			case LineStyle.ThinThickMediumGap:
			case LineStyle.ThickThinMediumGap:
			case LineStyle.ThinThickThinMediumGap:
			case LineStyle.ThinThickLargeGap:
			case LineStyle.ThickThinLargeGap:
			case LineStyle.ThinThickThinLargeGap:
			case LineStyle.DashSmallGap:
			case LineStyle.Outset:
			case LineStyle.Inset:
				return c00060b.m0010c3(p0, p1, p3, this.p0000e8);
			case LineStyle.Wave:
				return c00060b.m0010c4(p0, p1, this.p0000e6, this.p0000e8, this.p0004b3);
			case LineStyle.DoubleWave:
				return c00060b.m0010c5(p0, p1, this.p0000e6, this.p0000e8, this.p0004b3);
			case LineStyle.DashDotStroker:
				return c00060b.m0010c7(p0, p1, this.p0000e6, this.p0000e8, this.p0004b3);
			case LineStyle.Emboss3D:
				return c00060b.m0010c3(p0, p1, this.m0010bb(p2, p3, false));
			case LineStyle.Engrave3D:
				return c00060b.m0010c3(p0, p1, this.m0010bb(p2, p3, true));
			}
			throw new InvalidOperationException(string.Intern("Unknown border line style."));
		}

		// Token: 0x060036C2 RID: 14018 RVA: 0x00127CFC File Offset: 0x00125EFC
		private Pen m0010bb(int p0, float p1, bool p2)
		{
			Color[] array = this.m0010bc();
			Color[] array2;
			if (p2)
			{
				array2 = new Color[]
				{
					array[0],
					Color.Empty,
					array[1],
					Color.Empty,
					array[2]
				};
			}
			else
			{
				array2 = new Color[]
				{
					array[2],
					Color.Empty,
					array[1],
					Color.Empty,
					array[0]
				};
			}
			if (this.p0004ac)
			{
				Array.Reverse(array2);
			}
			return new Pen(array2[p0], p1);
		}

		// Token: 0x060036C3 RID: 14019 RVA: 0x00127E1C File Offset: 0x0012601C
		private Color[] m0010bc()
		{
			Color[] array = new Color[3];
			c0002cd c0002cd = c0002cd.m000913(this.p0000e8);
			if (c0002cd.p000216 < 85f)
			{
				array[0] = this.p0000e8;
				array[1] = c0002cd.m000911(this.p0000e8, 85f);
				array[2] = c0002cd.m000911(this.p0000e8, 170f);
			}
			else if (c0002cd.p000216 < 170f)
			{
				array[0] = c0002cd.m000911(this.p0000e8, -85f);
				array[1] = this.p0000e8;
				array[2] = c0002cd.m000911(this.p0000e8, 85f);
			}
			else
			{
				array[0] = c0002cd.m000911(this.p0000e8, -170f);
				array[1] = c0002cd.m000911(this.p0000e8, -85f);
				array[2] = this.p0000e8;
			}
			return array;
		}

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x060036C4 RID: 14020 RVA: 0x00127F40 File Offset: 0x00126140
		private Border p0004af
		{
			get
			{
				if (this.p0004b4)
				{
					return this.f001b00.p000220;
				}
				return this.f001b00.p00021e;
			}
		}

		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x060036C5 RID: 14021 RVA: 0x00127F64 File Offset: 0x00126164
		private BorderType p0004b0
		{
			get
			{
				if (this.f001b00.p0004b6 && this.f001b03.p0004b6)
				{
					return BorderType.Left;
				}
				if (this.f001b00.p0004b7 && this.f001b03.p0004b7)
				{
					return BorderType.Right;
				}
				if (this.f001b00.p0004b8 && this.f001b03.p0004b8)
				{
					return BorderType.Top;
				}
				if (this.f001b00.p0004b9 && this.f001b03.p0004b9)
				{
					return BorderType.Bottom;
				}
				if (this.f001b27)
				{
					return BorderType.Vertical;
				}
				return BorderType.Horizontal;
			}
		}

		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x060036C6 RID: 14022 RVA: 0x00127FEC File Offset: 0x001261EC
		private Color p0000e8
		{
			get
			{
				Color color = this.p0004af.Color;
				if (color.ToArgb() == c00019b.f00009e.ToArgb())
				{
					return Color.Black;
				}
				return color;
			}
		}

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x060036C7 RID: 14023 RVA: 0x00128024 File Offset: 0x00126224
		private float p00041a
		{
			get
			{
				return (float)this.p0004af.LineWidth;
			}
		}

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x060036C8 RID: 14024 RVA: 0x00128034 File Offset: 0x00126234
		private float p0000e6
		{
			get
			{
				return this.p0004af.p0000e6;
			}
		}

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x060036C9 RID: 14025 RVA: 0x00128044 File Offset: 0x00126244
		private float p0004b1
		{
			get
			{
				switch (this.p0000e7)
				{
				case LineStyle.Single:
				case LineStyle.Dot:
				case LineStyle.DashLargeGap:
				case LineStyle.DotDash:
				case LineStyle.DotDotDash:
				case LineStyle.Wave:
				case LineStyle.DoubleWave:
				case LineStyle.DashSmallGap:
				case LineStyle.DashDotStroker:
					return this.p0000e6;
				case LineStyle.Thick:
				case LineStyle.Hairline:
					return 1f;
				case LineStyle.Double:
				case LineStyle.Triple:
				case LineStyle.ThinThickSmallGap:
				case LineStyle.ThickThinSmallGap:
				case LineStyle.ThinThickThinSmallGap:
				case LineStyle.ThinThickMediumGap:
				case LineStyle.ThickThinMediumGap:
				case LineStyle.ThinThickThinMediumGap:
				case LineStyle.ThinThickLargeGap:
				case LineStyle.ThickThinLargeGap:
				case LineStyle.ThinThickThinLargeGap:
				case LineStyle.Emboss3D:
				case LineStyle.Engrave3D:
					return this.p00041a;
				case LineStyle.Outset:
				case LineStyle.Inset:
					return 1f;
				}
				throw new InvalidOperationException(string.Intern("Unknown border line style."));
			}
		}

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x060036CA RID: 14026 RVA: 0x001280FC File Offset: 0x001262FC
		private LineStyle p0000e7
		{
			get
			{
				return this.p0004af.LineStyle;
			}
		}

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x060036CB RID: 14027 RVA: 0x0012810C File Offset: 0x0012630C
		private bool p0004b2
		{
			get
			{
				return this.p0004af.Shadow && (this.p0004b0 == BorderType.Bottom || this.p0004b0 == BorderType.Right);
			}
		}

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x060036CC RID: 14028 RVA: 0x00128130 File Offset: 0x00126330
		private bool p0004b3
		{
			get
			{
				switch (this.p0004b0)
				{
				case BorderType.Bottom:
				case BorderType.Top:
				case BorderType.Horizontal:
					return true;
				}
				return false;
			}
		}

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x060036CD RID: 14029 RVA: 0x00128164 File Offset: 0x00126364
		private bool p0004b4
		{
			get
			{
				switch (this.p0004b0)
				{
				case BorderType.Left:
				case BorderType.Right:
				case BorderType.Vertical:
					return true;
				}
				return false;
			}
		}

		// Token: 0x040027BE RID: 10174
		private c000607 f001b00;

		// Token: 0x040027BF RID: 10175
		private c000607 f001b03;

		// Token: 0x040027C0 RID: 10176
		private PointF f001b24;

		// Token: 0x040027C1 RID: 10177
		private PointF f001b25;

		// Token: 0x040027C2 RID: 10178
		private bool f001b26;

		// Token: 0x040027C3 RID: 10179
		private bool f001b27;

		// Token: 0x040027C4 RID: 10180
		private static readonly int[] f001b28 = new int[]
		{
			3,
			0,
			1
		};

		// Token: 0x040027C5 RID: 10181
		private static readonly int[] f001b29 = new int[]
		{
			1,
			0,
			3
		};

		// Token: 0x040027C6 RID: 10182
		private static readonly int[] f001b2a = new int[]
		{
			1,
			0,
			1
		};

		// Token: 0x040027C7 RID: 10183
		private static readonly int[] f001b2b = new int[]
		{
			5,
			0,
			3,
			0,
			1
		};

		// Token: 0x040027C8 RID: 10184
		private static readonly int[] f001b2c = new int[]
		{
			1,
			0,
			3,
			0,
			5
		};

		// Token: 0x040027C9 RID: 10185
		private static readonly int[] f001b2d = new int[]
		{
			1,
			0,
			3,
			0,
			1
		};
	}
}
