using System;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x02000057 RID: 87
	internal class JNSQ
	{
		// Token: 0x060004B4 RID: 1204 RVA: 0x000226A0 File Offset: 0x000208A0
		internal JNSQ()
		{
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00022700 File Offset: 0x00020900
		public Color a()
		{
			if (!this.a.IsEmpty)
			{
				return this.a;
			}
			if (this.a != null)
			{
				return this.a.ControlColor;
			}
			return SystemColors.Control;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0002272F File Offset: 0x0002092F
		public void a(Color A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.a();
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0002274C File Offset: 0x0002094C
		private void a()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.e(ControlPaint.Dark(this.a(), 0f));
			this.f(ControlPaint.DarkDark(this.a()));
			this.b(ControlPaint.Light(this.a(), 0f));
			this.c(ControlPaint.LightLight(this.a()));
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x000227C1 File Offset: 0x000209C1
		internal Brush a()
		{
			if (this.a == null)
			{
				this.a = new SolidBrush(this.a());
			}
			return this.a;
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x000227E2 File Offset: 0x000209E2
		private Color b()
		{
			return this.b;
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x000227EA File Offset: 0x000209EA
		private void b(Color A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.b();
			}
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00022807 File Offset: 0x00020A07
		internal Pen a()
		{
			if (this.a == null)
			{
				this.a = new Pen(this.b);
			}
			return this.a;
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00022828 File Offset: 0x00020A28
		private void b()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00022844 File Offset: 0x00020A44
		internal Color c()
		{
			return this.c;
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0002284C File Offset: 0x00020A4C
		internal void c(Color A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.c();
			}
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00022869 File Offset: 0x00020A69
		internal Pen b()
		{
			if (this.b == null)
			{
				this.b = new Pen(this.c);
			}
			return this.b;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0002288A File Offset: 0x00020A8A
		internal Brush b()
		{
			if (this.b == null)
			{
				this.b = new SolidBrush(this.c);
			}
			return this.b;
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x000228AB File Offset: 0x00020AAB
		private void c()
		{
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x000228E1 File Offset: 0x00020AE1
		public Color d()
		{
			if (!this.d.IsEmpty)
			{
				return this.d;
			}
			if (this.a != null)
			{
				return this.a.ControlTextColor;
			}
			return SystemColors.ControlText;
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00022910 File Offset: 0x00020B10
		public void d(Color A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.d();
			}
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0002292D File Offset: 0x00020B2D
		private void d()
		{
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00022949 File Offset: 0x00020B49
		internal Pen c()
		{
			if (this.c == null)
			{
				this.c = new Pen(this.d());
			}
			return this.c;
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0002296A File Offset: 0x00020B6A
		private Color e()
		{
			return this.e;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00022972 File Offset: 0x00020B72
		private void e(Color A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.e();
			}
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0002298F File Offset: 0x00020B8F
		internal Pen d()
		{
			if (this.d == null)
			{
				this.d = new Pen(this.e);
			}
			return this.d;
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x000229B0 File Offset: 0x00020BB0
		private void e()
		{
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x000229CC File Offset: 0x00020BCC
		private Color f()
		{
			return this.f;
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x000229D4 File Offset: 0x00020BD4
		private void f(Color A_1)
		{
			if (this.f != A_1)
			{
				this.f = A_1;
				this.f();
			}
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x000229F1 File Offset: 0x00020BF1
		internal Pen e()
		{
			if (this.e == null)
			{
				this.e = new Pen(this.f);
			}
			return this.e;
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00022A12 File Offset: 0x00020C12
		private void f()
		{
			if (this.e != null)
			{
				this.e.Dispose();
				this.e = null;
			}
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00022A2E File Offset: 0x00020C2E
		internal Color g()
		{
			return this.g;
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00022A36 File Offset: 0x00020C36
		internal void g(Color A_1)
		{
			if (this.g != A_1)
			{
				this.g = A_1;
				if (this.f != null)
				{
					this.f.Dispose();
					this.f = null;
				}
			}
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00022A67 File Offset: 0x00020C67
		internal Pen f()
		{
			if (this.f == null)
			{
				this.f = new Pen(this.g());
			}
			return this.f;
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00022A88 File Offset: 0x00020C88
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
			this.a();
			this.d();
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00022AA0 File Offset: 0x00020CA0
		public Rectangle a(Graphics A_1, JNSQ A_2, Rectangle A_3, newBorderStyle A_4)
		{
			if (A_2 == null)
			{
				return A_3;
			}
			Pen pen = null;
			if (A_4 != newBorderStyle.Flat)
			{
				switch (A_4)
				{
				case newBorderStyle.RaisedLight3D:
				case newBorderStyle.Raised:
					pen = A_2.b();
					break;
				case newBorderStyle.SunkenLight3D:
					pen = A_2.d();
					break;
				case newBorderStyle.Sunken:
					pen = A_2.d();
					break;
				}
				A_1.DrawLine(pen, A_3.Left, A_3.Bottom - 1, A_3.Left, A_3.Top);
				A_1.DrawLine(pen, A_3.Left, A_3.Top, A_3.Right - 1, A_3.Top);
				switch (A_4)
				{
				case newBorderStyle.RaisedLight3D:
					pen = A_2.d();
					break;
				case newBorderStyle.Raised:
					pen = A_2.e();
					break;
				case newBorderStyle.SunkenLight3D:
					pen = A_2.b();
					break;
				case newBorderStyle.Sunken:
					pen = A_2.b();
					break;
				}
				A_1.DrawLine(pen, A_3.Left, A_3.Bottom - 1, A_3.Right - 1, A_3.Bottom - 1);
				A_1.DrawLine(pen, A_3.Right - 1, A_3.Top, A_3.Right - 1, A_3.Bottom - 1);
				if (A_4 == newBorderStyle.Raised || A_4 == newBorderStyle.Sunken)
				{
					A_3.Inflate(-1, -1);
					if (A_4 == newBorderStyle.Raised)
					{
						pen = A_2.a();
					}
					else
					{
						pen = A_2.e();
					}
					A_1.DrawLine(pen, A_3.Left, A_3.Bottom - 1, A_3.Left, A_3.Top);
					A_1.DrawLine(pen, A_3.Left, A_3.Top, A_3.Right - 1, A_3.Top);
					if (A_4 == newBorderStyle.Raised)
					{
						pen = A_2.d();
					}
					else
					{
						pen = A_2.a();
					}
					A_1.DrawLine(pen, A_3.Left, A_3.Bottom - 1, A_3.Right - 1, A_3.Bottom - 1);
					A_1.DrawLine(pen, A_3.Right - 1, A_3.Top, A_3.Right - 1, A_3.Bottom - 1);
				}
				if (A_4 != newBorderStyle.None)
				{
					A_3.Inflate(-1, -1);
				}
				return A_3;
			}
			if (this.g != Color.Empty)
			{
				return JNSJ.a(A_1, this.f(), A_3, BorderFlags.All);
			}
			return JNSJ.a(A_1, A_2.e(), A_3, BorderFlags.All);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00022CE8 File Offset: 0x00020EE8
		private Color a(Color A_1, Color A_2, float A_3)
		{
			int red = (int)((float)A_1.R * A_3 + (float)A_2.R * (1f - A_3));
			int green = (int)((float)A_1.G * A_3 + (float)A_2.G * (1f - A_3));
			int blue = (int)((float)A_1.B * A_3 + (float)A_2.B * (1f - A_3));
			return Color.FromArgb(red, green, blue);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00022D54 File Offset: 0x00020F54
		internal void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, GroupAppearance A_5, ButtonBarFormatStyle A_6)
		{
			if (A_4)
			{
				if (A_5 == GroupAppearance.Flat)
				{
					A_2 = JNSJ.a(A_1, this.f(), A_2, BorderFlags.All);
				}
				else
				{
					A_2 = this.a(A_1, this, A_2, newBorderStyle.SunkenLight3D);
				}
			}
			else if (A_3)
			{
				if (A_5 == GroupAppearance.Flat)
				{
					A_2 = JNSJ.a(A_1, this.f(), A_2, BorderFlags.All);
				}
				else if (A_5 == GroupAppearance.PopUp)
				{
					A_2 = this.a(A_1, this, A_2, newBorderStyle.RaisedLight3D);
				}
			}
			if (A_6.b(A_2) != null)
			{
				A_1.FillRectangle(A_6.b(A_2), A_2);
			}
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00022DD0 File Offset: 0x00020FD0
		public void g()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.e != null)
			{
				this.e.Dispose();
				this.e = null;
			}
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			if (this.f != null)
			{
				this.f.Dispose();
				this.f = null;
			}
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00022EB0 File Offset: 0x000210B0
		internal void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, GroupAppearance A_5, BorderFlags A_6, ButtonBarFormatStyle A_7)
		{
			Brush brush = this.a();
			if (A_7 != null)
			{
				brush = A_7.b(A_2);
			}
			if (A_4)
			{
				switch (A_5)
				{
				case GroupAppearance.Light3D:
				case GroupAppearance.PopUp:
					A_2 = this.a(A_1, this, A_2, newBorderStyle.SunkenLight3D);
					break;
				case GroupAppearance.Standard:
					A_2 = JNSJ.a(A_1, this.d(), A_2, A_6);
					break;
				case GroupAppearance.Flat:
					if (this.g != Color.Empty)
					{
						A_2 = JNSJ.a(A_1, this.f(), A_2, A_6);
					}
					else
					{
						A_2 = JNSJ.a(A_1, this.e(), A_2, A_6);
					}
					break;
				}
			}
			else
			{
				switch (A_5)
				{
				case GroupAppearance.Light3D:
					A_2 = this.a(A_1, this, A_2, newBorderStyle.RaisedLight3D);
					break;
				case GroupAppearance.Standard:
					A_2 = this.a(A_1, this, A_2, newBorderStyle.Raised);
					break;
				case GroupAppearance.Flat:
					if (A_3)
					{
						if (this.g != Color.Empty)
						{
							A_2 = JNSJ.a(A_1, this.f(), A_2, A_6);
						}
						else
						{
							A_2 = JNSJ.a(A_1, this.e(), A_2, A_6);
						}
					}
					else if (this.g != Color.Empty)
					{
						A_2 = JNSJ.a(A_1, this.f(), A_2, A_6);
					}
					else
					{
						A_2 = JNSJ.a(A_1, this.e(), A_2, A_6);
					}
					break;
				case GroupAppearance.PopUp:
					if (A_3)
					{
						A_2 = this.a(A_1, this, A_2, newBorderStyle.RaisedLight3D);
					}
					else
					{
						A_2 = JNSJ.a(A_1, this.e(), A_2, A_6);
					}
					break;
				}
			}
			if (brush != null)
			{
				A_1.FillRectangle(brush, A_2);
			}
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x0002303C File Offset: 0x0002123C
		internal void a(Graphics A_1, Rectangle A_2, int A_3, bool A_4, bool A_5, bool A_6, GroupAppearance A_7)
		{
			if (A_4 && A_7 != GroupAppearance.Flat)
			{
				A_2.Offset(1, 1);
			}
			if (A_6)
			{
				this.a(A_1, A_2.Width, A_2, A_3, this.c());
				return;
			}
			if (A_7 == GroupAppearance.Flat)
			{
				this.a(A_1, A_2.Width, A_2, A_3, this.d());
				return;
			}
			A_2.Offset(1, 1);
			this.a(A_1, A_2.Width, A_2, A_3, this.b());
			A_2.Offset(-1, -1);
			this.a(A_1, A_2.Width, A_2, A_3, this.d());
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x000230D0 File Offset: 0x000212D0
		internal void b(Graphics A_1, Rectangle A_2, int A_3, bool A_4, bool A_5, bool A_6, GroupAppearance A_7)
		{
			if (A_4 && A_7 != GroupAppearance.Flat)
			{
				A_2.Offset(1, 1);
			}
			if (A_6)
			{
				this.b(A_1, A_2.Height, A_2, A_3, this.c());
				return;
			}
			if (A_7 == GroupAppearance.Flat)
			{
				this.b(A_1, A_2.Height, A_2, A_3, this.d());
				return;
			}
			A_2.Offset(1, 1);
			this.b(A_1, A_2.Height, A_2, A_3, this.b());
			A_2.Offset(-1, -1);
			this.b(A_1, A_2.Height, A_2, A_3, this.d());
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00023164 File Offset: 0x00021364
		private void a(Graphics A_1, int A_2, Rectangle A_3, int A_4, Pen A_5)
		{
			int i = A_2 / 2;
			if (i % 2 == 0)
			{
				i--;
			}
			int num = i / 2 + 1;
			int num2;
			if (A_4 > 0)
			{
				num2 = A_3.Top + (A_3.Height - num) / 2;
			}
			else
			{
				num2 = A_3.Top + (A_3.Height - num) / 2 + num - 1;
			}
			int num3 = A_3.Left + (A_3.Width - i) / 2;
			while (i >= 0)
			{
				if (i == 1)
				{
					A_1.DrawLine(A_5, num3, num2 - A_4, num3, num2);
				}
				else
				{
					A_1.DrawLine(A_5, num3, num2, num3 + i - 1, num2);
				}
				num3++;
				i -= 2;
				num2 += A_4;
			}
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00023204 File Offset: 0x00021404
		private void b(Graphics A_1, int A_2, Rectangle A_3, int A_4, Pen A_5)
		{
			int i = A_2 / 2;
			if (i % 2 == 0)
			{
				i--;
			}
			int num = i / 2 + 1;
			int num2;
			if (A_4 > 0)
			{
				num2 = A_3.Left + (A_3.Width - num) / 2;
			}
			else
			{
				num2 = A_3.Left + (A_3.Width - num) / 2 + num - 1;
			}
			int num3 = A_3.Top + (A_3.Height - i) / 2;
			while (i >= 0)
			{
				if (i == 1)
				{
					A_1.DrawLine(A_5, num2 - A_4, num3, num2, num3);
				}
				else
				{
					A_1.DrawLine(A_5, num2, num3, num2, num3 + i - 1);
				}
				num2 += A_4;
				i -= 2;
				num3++;
			}
		}

		// Token: 0x040002C1 RID: 705
		private JanusColorScheme a;

		// Token: 0x040002C2 RID: 706
		private Color a = Color.Empty;

		// Token: 0x040002C3 RID: 707
		private Brush a;

		// Token: 0x040002C4 RID: 708
		private Color b = SystemColors.ControlLight;

		// Token: 0x040002C5 RID: 709
		private Pen a;

		// Token: 0x040002C6 RID: 710
		private Color c = SystemColors.ControlLightLight;

		// Token: 0x040002C7 RID: 711
		private Pen b;

		// Token: 0x040002C8 RID: 712
		private Brush b;

		// Token: 0x040002C9 RID: 713
		private Color d = Color.Empty;

		// Token: 0x040002CA RID: 714
		private Pen c;

		// Token: 0x040002CB RID: 715
		private Color e = SystemColors.ControlDark;

		// Token: 0x040002CC RID: 716
		private Pen d;

		// Token: 0x040002CD RID: 717
		private Color f = SystemColors.ControlDarkDark;

		// Token: 0x040002CE RID: 718
		private Pen e;

		// Token: 0x040002CF RID: 719
		private Color g = Color.Empty;

		// Token: 0x040002D0 RID: 720
		private Pen f;
	}
}
