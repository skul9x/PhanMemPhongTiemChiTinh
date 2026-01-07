using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.NS013;

namespace Aspose.Words.NS069
{
	// Token: 0x0200058C RID: 1420
	internal class c000603
	{
		// Token: 0x06003657 RID: 13911 RVA: 0x001264D8 File Offset: 0x001246D8
		static c000603()
		{
			Array values = Enum.GetValues(typeof(KnownColor));
			for (int i = 0; i < values.Length; i++)
			{
				Color color = Color.FromKnownColor((KnownColor)values.GetValue(i));
				c000603.f001b1d.set_p000013(color.ToArgb() & 16777215, color.Name);
			}
		}

		// Token: 0x06003658 RID: 13912 RVA: 0x0012656C File Offset: 0x0012476C
		private c000603()
		{
		}

		// Token: 0x06003659 RID: 13913 RVA: 0x00126574 File Offset: 0x00124774
		public static string m001089(Color p0)
		{
			string text = c000603.f001b1d.get_p000013(p0.ToArgb() & 16777215) as string;
			if (text != null)
			{
				return text;
			}
			return string.Format("({0}, {1}, {2})", p0.R, p0.G, p0.B);
		}

		// Token: 0x0600365A RID: 13914 RVA: 0x001265D4 File Offset: 0x001247D4
		public static float m0007f6(float p0)
		{
			return c000603.m0007f6(p0, c000603.p0004a6.X);
		}

		// Token: 0x0600365B RID: 13915 RVA: 0x001265F4 File Offset: 0x001247F4
		public static float m0007f6(float p0, float p1)
		{
			return p0 / 72f * p1;
		}

		// Token: 0x0600365C RID: 13916 RVA: 0x00126600 File Offset: 0x00124800
		public static float m00108a(float p0, float p1)
		{
			return p0 * p1;
		}

		// Token: 0x0600365D RID: 13917 RVA: 0x00126608 File Offset: 0x00124808
		public static float m00108b(float p0, float p1)
		{
			return p1 * p0 / 72000f;
		}

		// Token: 0x0600365E RID: 13918 RVA: 0x00126614 File Offset: 0x00124814
		public static float m0007f8(float p0)
		{
			return c000603.m0007f8(p0, c000603.p0004a6.X);
		}

		// Token: 0x0600365F RID: 13919 RVA: 0x00126634 File Offset: 0x00124834
		public static float m0007f8(float p0, float p1)
		{
			return p0 / p1 * 72f;
		}

		// Token: 0x06003660 RID: 13920 RVA: 0x00126640 File Offset: 0x00124840
		public static float m00108c(float p0)
		{
			return c000603.m00108c(p0, c000603.p0004a6.X);
		}

		// Token: 0x06003661 RID: 13921 RVA: 0x00126660 File Offset: 0x00124860
		public static Size m00108c(Size p0)
		{
			return new Size((int)c000603.m00108c((float)p0.Width), (int)c000603.m00108c((float)p0.Height));
		}

		// Token: 0x06003662 RID: 13922 RVA: 0x00126684 File Offset: 0x00124884
		public static float m00108c(float p0, float p1)
		{
			return p0 / p1 * 72000f;
		}

		// Token: 0x06003663 RID: 13923 RVA: 0x00126690 File Offset: 0x00124890
		public static int m0007f9(float p0, float p1)
		{
			return (int)(p0 / p1 * 1440f);
		}

		// Token: 0x06003664 RID: 13924 RVA: 0x0012669C File Offset: 0x0012489C
		public static int m0007fa(float p0, float p1, float p2)
		{
			return (int)(p0 * p2 / p1);
		}

		// Token: 0x06003665 RID: 13925 RVA: 0x001266A4 File Offset: 0x001248A4
		public static float m0007fb(float p0)
		{
			return p0 * 72f;
		}

		// Token: 0x06003666 RID: 13926 RVA: 0x001266B0 File Offset: 0x001248B0
		public static float m0007fc(float p0)
		{
			return p0 / 72f;
		}

		// Token: 0x06003667 RID: 13927 RVA: 0x001266BC File Offset: 0x001248BC
		public static float m00108d(float p0)
		{
			return p0 * 2.8346457f;
		}

		// Token: 0x06003668 RID: 13928 RVA: 0x001266C8 File Offset: 0x001248C8
		public static float m00108e(float p0)
		{
			return p0 * 0.03937008f;
		}

		// Token: 0x06003669 RID: 13929 RVA: 0x001266D4 File Offset: 0x001248D4
		public static float m00108f(float p0)
		{
			return p0 * 56.692913f;
		}

		// Token: 0x0600366A RID: 13930 RVA: 0x001266E0 File Offset: 0x001248E0
		public static float m001090(float p0)
		{
			return p0 * 36000f;
		}

		// Token: 0x0600366B RID: 13931 RVA: 0x001266EC File Offset: 0x001248EC
		public static float m001091(float p0)
		{
			return p0 / 2.8346457f;
		}

		// Token: 0x0600366C RID: 13932 RVA: 0x001266F8 File Offset: 0x001248F8
		public static float m001092(float p0)
		{
			return p0 / 0.03937008f;
		}

		// Token: 0x0600366D RID: 13933 RVA: 0x00126704 File Offset: 0x00124904
		public static float m0007ff(float p0)
		{
			return p0 * 12f;
		}

		// Token: 0x0600366E RID: 13934 RVA: 0x00126710 File Offset: 0x00124910
		public static float m000801(float p0)
		{
			return p0 / 12f;
		}

		// Token: 0x0600366F RID: 13935 RVA: 0x0012671C File Offset: 0x0012491C
		public static float m001093(float p0)
		{
			return p0 * 12f;
		}

		// Token: 0x06003670 RID: 13936 RVA: 0x00126728 File Offset: 0x00124928
		public static int m000802(float p0)
		{
			return (int)((double)p0 * 2.0);
		}

		// Token: 0x06003671 RID: 13937 RVA: 0x00126738 File Offset: 0x00124938
		public static float m000803(int p0)
		{
			return (float)p0 / 2f;
		}

		// Token: 0x06003672 RID: 13938 RVA: 0x00126744 File Offset: 0x00124944
		public static int m000804(float p0)
		{
			return (int)((double)p0 * 8.0);
		}

		// Token: 0x06003673 RID: 13939 RVA: 0x00126754 File Offset: 0x00124954
		public static float m000805(int p0)
		{
			return (float)p0 / 8f;
		}

		// Token: 0x06003674 RID: 13940 RVA: 0x00126760 File Offset: 0x00124960
		public static int m00040b(float p0)
		{
			float num = p0 * 20f;
			return (int)num;
		}

		// Token: 0x06003675 RID: 13941 RVA: 0x00126778 File Offset: 0x00124978
		public static float m000806(int p0)
		{
			return (float)p0 / 20f;
		}

		// Token: 0x06003676 RID: 13942 RVA: 0x00126784 File Offset: 0x00124984
		public static float m001094(int p0)
		{
			return (float)p0 / 1440f;
		}

		// Token: 0x06003677 RID: 13943 RVA: 0x00126790 File Offset: 0x00124990
		public static float m001095(int p0)
		{
			return (float)p0 / 56.692913f;
		}

		// Token: 0x06003678 RID: 13944 RVA: 0x0012679C File Offset: 0x0012499C
		public static PointF m000806(Point p0)
		{
			return new PointF(c000603.m000806(p0.X), c000603.m000806(p0.Y));
		}

		// Token: 0x06003679 RID: 13945 RVA: 0x001267BC File Offset: 0x001249BC
		public static Point m00040b(PointF p0)
		{
			return new Point(c000603.m00040b(p0.X), c000603.m00040b(p0.Y));
		}

		// Token: 0x0600367A RID: 13946 RVA: 0x001267DC File Offset: 0x001249DC
		public static int m001096(int p0)
		{
			return p0 * 10;
		}

		// Token: 0x0600367B RID: 13947 RVA: 0x001267E4 File Offset: 0x001249E4
		public static float m001097(int p0)
		{
			return (float)p0 / 10f;
		}

		// Token: 0x0600367C RID: 13948 RVA: 0x001267F0 File Offset: 0x001249F0
		public static int m00014b(float p0)
		{
			return (int)(p0 * 1440f);
		}

		// Token: 0x0600367D RID: 13949 RVA: 0x001267FC File Offset: 0x001249FC
		public static int m001098(float p0)
		{
			return (int)(p0 * 914400f);
		}

		// Token: 0x0600367E RID: 13950 RVA: 0x00126808 File Offset: 0x00124A08
		public static int m001099(float p0)
		{
			return c000603.m00014b(p0 / 25.4f);
		}

		// Token: 0x0600367F RID: 13951 RVA: 0x00126818 File Offset: 0x00124A18
		public static int m00080b(int p0)
		{
			return (int)((float)p0 * 635f);
		}

		// Token: 0x06003680 RID: 13952 RVA: 0x00126824 File Offset: 0x00124A24
		public static int m00080c(float p0)
		{
			return (int)(p0 * 12700f);
		}

		// Token: 0x06003681 RID: 13953 RVA: 0x00126830 File Offset: 0x00124A30
		public static int m00080a(int p0)
		{
			return p0 / 635;
		}

		// Token: 0x06003682 RID: 13954 RVA: 0x0012683C File Offset: 0x00124A3C
		public static float m00080d(int p0)
		{
			return (float)p0 / 12700f;
		}

		// Token: 0x06003683 RID: 13955 RVA: 0x00126848 File Offset: 0x00124A48
		public static float m00080e(int p0)
		{
			return (float)p0 / 914400f;
		}

		// Token: 0x06003684 RID: 13956 RVA: 0x00126854 File Offset: 0x00124A54
		public static float m000810(int p0)
		{
			return (float)p0 / 36000f;
		}

		// Token: 0x06003685 RID: 13957 RVA: 0x00126860 File Offset: 0x00124A60
		public static int m00109a(float p0)
		{
			return (int)(p0 * 1000f);
		}

		// Token: 0x06003686 RID: 13958 RVA: 0x0012686C File Offset: 0x00124A6C
		public static float m00109b(int p0)
		{
			return (float)p0 / 1000f;
		}

		// Token: 0x06003687 RID: 13959 RVA: 0x00126878 File Offset: 0x00124A78
		public static int m00108b(float p0)
		{
			return (int)c000603.m00108b(p0, c000603.p0004a6.X);
		}

		// Token: 0x06003688 RID: 13960 RVA: 0x0012689C File Offset: 0x00124A9C
		public static int m00109c(float p0)
		{
			return (int)(p0 * 50f);
		}

		// Token: 0x06003689 RID: 13961 RVA: 0x001268A8 File Offset: 0x00124AA8
		public static float m00109d(int p0)
		{
			return (float)p0 / 50f;
		}

		// Token: 0x0600368A RID: 13962 RVA: 0x001268B4 File Offset: 0x00124AB4
		public static int m00109e(float p0)
		{
			return (int)(p0 * 500f);
		}

		// Token: 0x0600368B RID: 13963 RVA: 0x001268C0 File Offset: 0x00124AC0
		public static float m00109f(int p0)
		{
			return (float)p0 / 500f;
		}

		// Token: 0x0600368C RID: 13964 RVA: 0x001268CC File Offset: 0x00124ACC
		public static float m0010a0(int p0)
		{
			return (float)p0 / 1000f / 12f;
		}

		// Token: 0x0600368D RID: 13965 RVA: 0x001268DC File Offset: 0x00124ADC
		public static Region m00109b(Region p0)
		{
			Region region = p0.Clone();
			region.Transform(c000603.f001b1c);
			return region;
		}

		// Token: 0x0600368E RID: 13966 RVA: 0x001268FC File Offset: 0x00124AFC
		public static RectangleF m00109b(Rectangle p0)
		{
			return new RectangleF(c000603.m00109b(p0.X), c000603.m00109b(p0.Y), c000603.m00109b(p0.Width), c000603.m00109b(p0.Height));
		}

		// Token: 0x0600368F RID: 13967 RVA: 0x00126934 File Offset: 0x00124B34
		public static PointF m00109b(Point p0)
		{
			return new PointF(c000603.m00109b(p0.X), c000603.m00109b(p0.Y));
		}

		// Token: 0x06003690 RID: 13968 RVA: 0x00126954 File Offset: 0x00124B54
		public static SizeF m00109b(Size p0)
		{
			return new SizeF(c000603.m00109b(p0.Width), c000603.m00109b(p0.Height));
		}

		// Token: 0x06003691 RID: 13969 RVA: 0x00126974 File Offset: 0x00124B74
		public static Rectangle m00109a(RectangleF p0)
		{
			return new Rectangle(c000603.m00109a(p0.X), c000603.m00109a(p0.Y), c000603.m00109a(p0.Width), c000603.m00109a(p0.Height));
		}

		// Token: 0x06003692 RID: 13970 RVA: 0x001269AC File Offset: 0x00124BAC
		public static Point m00109a(PointF p0)
		{
			return new Point(c000603.m00109a(p0.X), c000603.m00109a(p0.Y));
		}

		// Token: 0x06003693 RID: 13971 RVA: 0x001269CC File Offset: 0x00124BCC
		public static float m000808(int p0)
		{
			return (float)p0 / 240f;
		}

		// Token: 0x06003694 RID: 13972 RVA: 0x001269D8 File Offset: 0x00124BD8
		public static float m000809(int p0)
		{
			return c000603.m0007f6(c000603.m000806(p0));
		}

		// Token: 0x06003695 RID: 13973 RVA: 0x001269E8 File Offset: 0x00124BE8
		public static Color m0010a1(int p0)
		{
			int red = p0 & 255;
			int green = p0 >> 8 & 255;
			int blue = p0 >> 16 & 255;
			int num = p0 >> 24 & 255;
			int alpha = ~num & 255;
			return Color.FromArgb(alpha, red, green, blue);
		}

		// Token: 0x06003696 RID: 13974 RVA: 0x00126A34 File Offset: 0x00124C34
		public static int m0010a2(Color p0)
		{
			int num = 0;
			num |= (int)p0.R;
			num |= (int)p0.G << 8;
			num |= (int)p0.B << 16;
			return num | (int)(~(int)p0.A) << 24;
		}

		// Token: 0x06003697 RID: 13975 RVA: 0x00126A78 File Offset: 0x00124C78
		public static Color m0010a3(Color p0)
		{
			return Color.FromArgb((int)p0.R, (int)p0.G, (int)p0.B);
		}

		// Token: 0x06003698 RID: 13976 RVA: 0x00126A94 File Offset: 0x00124C94
		public static Color m0010a4(Color p0)
		{
			return Color.FromArgb(0, p0);
		}

		// Token: 0x06003699 RID: 13977 RVA: 0x00126AA0 File Offset: 0x00124CA0
		public static float m0010a5(int p0)
		{
			float num = (float)((p0 & -65536) >> 16);
			float num2 = (float)(p0 & 65535);
			return num + num2 / 65536f;
		}

		// Token: 0x0600369A RID: 13978 RVA: 0x00126ACC File Offset: 0x00124CCC
		public static int m0010a6(float p0)
		{
			if (p0 > 32768f)
			{
				p0 = 32768f;
			}
			else if (p0 < -32769f)
			{
				p0 = -32769f;
			}
			int num = (int)p0;
			int num2 = (int)((p0 - (float)num) * 65536f);
			return num << 16 | num2;
		}

		// Token: 0x0600369B RID: 13979 RVA: 0x00126B10 File Offset: 0x00124D10
		public static int m0010a7(int p0)
		{
			return 240 * p0;
		}

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x0600369C RID: 13980 RVA: 0x00126B1C File Offset: 0x00124D1C
		public static PointF p0004a6
		{
			get
			{
				if (c000603.f001b1e.IsEmpty)
				{
					Graphics graphics = Graphics.FromHwnd(IntPtr.Zero);
					c000603.f001b1e = new PointF(graphics.DpiX, graphics.DpiY);
				}
				return c000603.f001b1e;
			}
		}

		// Token: 0x040027A0 RID: 10144
		public const float f000bce = 32768f;

		// Token: 0x040027A1 RID: 10145
		public const float f000bcf = -32769f;

		// Token: 0x040027A2 RID: 10146
		public const float f001b10 = 25.4f;

		// Token: 0x040027A3 RID: 10147
		public const float f001b11 = 2.8346457f;

		// Token: 0x040027A4 RID: 10148
		public const float f001b12 = 0.03937008f;

		// Token: 0x040027A5 RID: 10149
		public const float f001b13 = 56.692913f;

		// Token: 0x040027A6 RID: 10150
		public const float f0006fd = 72f;

		// Token: 0x040027A7 RID: 10151
		public const int f0006fc = 20;

		// Token: 0x040027A8 RID: 10152
		public const float f0006ff = 1440f;

		// Token: 0x040027A9 RID: 10153
		public const float f001b14 = 10f;

		// Token: 0x040027AA RID: 10154
		public const float f000bda = 12700f;

		// Token: 0x040027AB RID: 10155
		public const float f000bdb = 914400f;

		// Token: 0x040027AC RID: 10156
		public const float f000bdd = 635f;

		// Token: 0x040027AD RID: 10157
		public const float f001b15 = 36000f;

		// Token: 0x040027AE RID: 10158
		public const int f001b16 = 12;

		// Token: 0x040027AF RID: 10159
		public const float f001b17 = 6f;

		// Token: 0x040027B0 RID: 10160
		public const int f001b18 = 1000;

		// Token: 0x040027B1 RID: 10161
		public const int f001b19 = 72000;

		// Token: 0x040027B2 RID: 10162
		public const int f001b1a = 50;

		// Token: 0x040027B3 RID: 10163
		public const int f001b1b = 500;

		// Token: 0x040027B4 RID: 10164
		private static readonly Matrix f001b1c = new Matrix(c000603.m00109b(1), 0f, 0f, c000603.m00109b(1), 0f, 0f);

		// Token: 0x040027B5 RID: 10165
		private static readonly c00002f f001b1d = new c00002f();

		// Token: 0x040027B6 RID: 10166
		private static PointF f001b1e;
	}
}
