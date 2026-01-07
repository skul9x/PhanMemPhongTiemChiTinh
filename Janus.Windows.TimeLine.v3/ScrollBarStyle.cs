using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000024 RID: 36
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class ScrollBarStyle : IJanusXmlLayoutsSupport
	{
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x00024C2B File Offset: 0x00022E2B
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x00024C2E File Offset: 0x00022E2E
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x00024C31 File Offset: 0x00022E31
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x00024C34 File Offset: 0x00022E34
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (Appearance)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓞᓝᓝᓘᓗᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"), typeof(Appearance), Appearance.Light3D);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒽᓎᓡᓝᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.c = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.b();
			this.c();
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00024D08 File Offset: 0x00022F08
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != Appearance.Light3D)
			{
				info.AddValue(global::a.a("ᒫᓞᓝᓝᓘᓗᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"), this.a);
			}
			if (!this.a.IsEmpty)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒬᓘᓕᓘᓛ"), this.a);
			}
			if (!this.b.IsEmpty)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒽᓎᓡᓝᒬᓘᓕᓘᓛ"), this.b);
			}
			if (!this.c.IsEmpty)
			{
				info.AddValue(global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᒬᓘᓕᓘᓛ"), this.c);
			}
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00024DB4 File Offset: 0x00022FB4
		internal ScrollBarStyle(ScrollableBase owner)
		{
			this.a = owner;
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x00024E38 File Offset: 0x00023038
		internal ScrollBarStyle()
		{
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00024EB5 File Offset: 0x000230B5
		private void a()
		{
			if (this.a != null)
			{
				this.a.c();
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x00024ECA File Offset: 0x000230CA
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x00024ED2 File Offset: 0x000230D2
		[Description("Determines the appearance of the buttons of the scroll bar.")]
		[DefaultValue(Appearance.Light3D)]
		public Appearance ButtonAppearance
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Appearance), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00024F07 File Offset: 0x00023107
		internal bool a()
		{
			return this.c() || (this.a == Appearance.Flat || this.a == Appearance.FlatBorderless || this.a == Appearance.PopUp);
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00024F30 File Offset: 0x00023130
		internal bool b()
		{
			return this.a == Appearance.Flat || this.a == Appearance.FlatBorderless;
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x00024F46 File Offset: 0x00023146
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x00024F75 File Offset: 0x00023175
		[Description("The background color of the buttons of the ScrollBar.")]
		public Color ControlColor
		{
			get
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
			set
			{
				if (value != this.a)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00024F92 File Offset: 0x00023192
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeControlColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00024FA2 File Offset: 0x000231A2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetControlColor()
		{
			this.ControlColor = Color.Empty;
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00024FB0 File Offset: 0x000231B0
		private void b()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.c(ControlPaint.Dark(this.ControlColor, 0f));
			this.d(ControlPaint.DarkDark(this.ControlColor));
			this.a(ControlPaint.Light(this.ControlColor, 0f));
			this.b(ControlPaint.LightLight(this.ControlColor));
			this.d();
			this.a();
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00025031 File Offset: 0x00023231
		internal SolidBrush a()
		{
			if (this.a == null)
			{
				this.a = new SolidBrush(this.ControlColor);
			}
			return this.a;
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x00025052 File Offset: 0x00023252
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x00025081 File Offset: 0x00023281
		[Description("The foreground color of the buttons of the ScrollBar.")]
		public Color ControlTextColor
		{
			get
			{
				if (!this.b.IsEmpty)
				{
					return this.b;
				}
				if (this.a != null)
				{
					return this.a.ControlTextColor;
				}
				return SystemColors.ControlText;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.c();
				}
			}
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0002509E File Offset: 0x0002329E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeControlTextColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x000250AE File Offset: 0x000232AE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetControlTextColor()
		{
			this.ControlTextColor = Color.Empty;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x000250BB File Offset: 0x000232BB
		private void c()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.a();
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x000250F7 File Offset: 0x000232F7
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
			this.b();
			this.c();
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0002510C File Offset: 0x0002330C
		internal Brush a()
		{
			if (this.a == null)
			{
				this.a = new SolidBrush(this.ControlTextColor);
			}
			return this.a;
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0002512D File Offset: 0x0002332D
		internal Pen a()
		{
			if (this.a == null)
			{
				this.a = new Pen(this.ControlTextColor);
			}
			return this.a;
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x0002514E File Offset: 0x0002334E
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x0002517D File Offset: 0x0002337D
		[Description("The background color of the ScrollBar.")]
		public Color ScrollBarColor
		{
			get
			{
				if (!this.c.IsEmpty)
				{
					return this.c;
				}
				if (this.a != null)
				{
					return this.a.ControlColor;
				}
				return SystemColors.ScrollBar;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					this.d();
				}
			}
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0002519A File Offset: 0x0002339A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeScrollBarColor()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x000251AA File Offset: 0x000233AA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetScrollBarColor()
		{
			this.ScrollBarColor = Color.Empty;
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x000251B8 File Offset: 0x000233B8
		internal Brush b()
		{
			if (this.b == null)
			{
				if (this.ScrollBarColor.ToArgb() == this.ControlColor.ToArgb() || this.ScrollBarColor.Equals(SystemColors.ScrollBar))
				{
					Bitmap bitmap = new Bitmap(8, 8);
					for (int i = 0; i < bitmap.Width; i += 2)
					{
						for (int j = 0; j < bitmap.Height; j++)
						{
							try
							{
								if (j % 2 == 0)
								{
									bitmap.SetPixel(i, j, this.ControlColor);
								}
								else
								{
									bitmap.SetPixel(i, j, this.b());
								}
							}
							catch
							{
							}
						}
					}
					for (int i = 1; i < bitmap.Width; i += 2)
					{
						for (int j = 0; j < bitmap.Height; j++)
						{
							try
							{
								if (j % 2 == 0)
								{
									bitmap.SetPixel(i, j, this.e);
								}
								else
								{
									bitmap.SetPixel(i, j, this.ControlColor);
								}
							}
							catch
							{
							}
						}
					}
					this.b = new TextureBrush(bitmap);
					bitmap.Dispose();
					bitmap = null;
				}
				else
				{
					this.b = new SolidBrush(this.ScrollBarColor);
				}
			}
			return this.b;
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x000252F8 File Offset: 0x000234F8
		private void d()
		{
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			this.a();
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0002531A File Offset: 0x0002351A
		internal Color a()
		{
			return this.d;
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00025322 File Offset: 0x00023522
		internal void a(Color A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.e();
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0002533F File Offset: 0x0002353F
		internal Pen b()
		{
			if (this.b == null)
			{
				this.b = new Pen(this.d);
			}
			return this.b;
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00025360 File Offset: 0x00023560
		private void e()
		{
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			this.a();
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00025382 File Offset: 0x00023582
		internal Color b()
		{
			return this.e;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0002538A File Offset: 0x0002358A
		internal void b(Color A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.f();
			}
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x000253A8 File Offset: 0x000235A8
		internal Pen c()
		{
			if (this.c == null)
			{
				if (this.a != null)
				{
					this.c = new Pen(this.a.FlatBorderColor);
				}
				else
				{
					this.c = new Pen(ControlPaint.Dark(this.ControlColor, 0f));
				}
			}
			return this.c;
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x000253FE File Offset: 0x000235FE
		internal Pen d()
		{
			if (this.d == null)
			{
				this.d = new Pen(this.e);
			}
			return this.d;
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0002541F File Offset: 0x0002361F
		internal Brush c()
		{
			if (this.c == null)
			{
				this.c = new SolidBrush(this.e);
			}
			return this.c;
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00025440 File Offset: 0x00023640
		private void f()
		{
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			this.d();
			this.a();
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0002548D File Offset: 0x0002368D
		internal Color c()
		{
			return this.f;
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00025495 File Offset: 0x00023695
		internal void c(Color A_1)
		{
			if (this.f != A_1)
			{
				this.f = A_1;
				this.g();
			}
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x000254B2 File Offset: 0x000236B2
		internal Pen e()
		{
			if (this.e == null)
			{
				this.e = new Pen(this.f);
			}
			return this.e;
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x000254D3 File Offset: 0x000236D3
		internal Brush d()
		{
			if (this.d == null)
			{
				this.d = new SolidBrush(this.f);
			}
			return this.d;
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x000254F4 File Offset: 0x000236F4
		private void g()
		{
			if (this.e != null)
			{
				this.e.Dispose();
				this.e = null;
			}
			this.a();
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00025516 File Offset: 0x00023716
		internal Color d()
		{
			return this.g;
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0002551E File Offset: 0x0002371E
		internal void d(Color A_1)
		{
			if (this.g != A_1)
			{
				this.g = A_1;
				this.h();
			}
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x0002553B File Offset: 0x0002373B
		internal Pen f()
		{
			if (this.f == null)
			{
				this.f = new Pen(this.g);
			}
			return this.f;
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0002555C File Offset: 0x0002375C
		private void h()
		{
			if (this.f != null)
			{
				this.f.Dispose();
				this.f = null;
			}
			this.d();
			this.a();
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00025584 File Offset: 0x00023784
		internal Color e()
		{
			return this.h;
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x0002558C File Offset: 0x0002378C
		internal void e(Color A_1)
		{
			if (A_1 != this.h)
			{
				this.h = A_1;
			}
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x000255A3 File Offset: 0x000237A3
		internal Color f()
		{
			return this.i;
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x000255AB File Offset: 0x000237AB
		internal void f(Color A_1)
		{
			if (this.i != A_1)
			{
				this.i = A_1;
				this.i();
			}
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x000255C8 File Offset: 0x000237C8
		internal SolidBrush b()
		{
			if (this.b == null)
			{
				this.b = new SolidBrush(this.a(this.h, this.i, 0.7f));
			}
			return this.b;
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x000255FA File Offset: 0x000237FA
		internal SolidBrush c()
		{
			if (this.c == null)
			{
				this.c = new SolidBrush(this.a(this.h, this.i, 0.5f));
			}
			return this.c;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0002562C File Offset: 0x0002382C
		internal Pen g()
		{
			if (this.g == null)
			{
				this.g = new Pen(this.i);
			}
			return this.g;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00025650 File Offset: 0x00023850
		private Color a(Color A_1, Color A_2, float A_3)
		{
			int red = (int)((float)A_1.R * A_3 + (float)A_2.R * (1f - A_3));
			int green = (int)((float)A_1.G * A_3 + (float)A_2.G * (1f - A_3));
			int blue = (int)((float)A_1.B * A_3 + (float)A_2.B * (1f - A_3));
			return Color.FromArgb(red, green, blue);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x000256BC File Offset: 0x000238BC
		private void i()
		{
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			if (this.g != null)
			{
				this.g.Dispose();
				this.g = null;
			}
			this.a();
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0002571D File Offset: 0x0002391D
		internal Rectangle a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			return this.a(A_1, A_2, A_3, A_4, this.ButtonAppearance);
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x00025730 File Offset: 0x00023930
		internal Rectangle a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, Appearance A_5)
		{
			Brush brush = this.a();
			this.a();
			if (A_4)
			{
				switch (A_5)
				{
				case Appearance.Flat:
				case Appearance.FlatBorderless:
					A_2 = JNSAP.a(A_1, this.c(), A_2);
					break;
				case Appearance.Regular:
					A_2 = JNSAP.a(A_1, this.e(), A_2);
					break;
				case Appearance.PopUp:
				case Appearance.Light3D:
					A_2 = JNSAP.a(A_1, this, A_2, BorderStyle.SunkenLight3D);
					break;
				}
			}
			else
			{
				switch (A_5)
				{
				case Appearance.Flat:
					if (A_3)
					{
						A_2 = JNSAP.a(A_1, this.c(), A_2);
					}
					else
					{
						A_2 = JNSAP.a(A_1, this.c(), A_2);
					}
					break;
				case Appearance.FlatBorderless:
					if (A_3)
					{
						A_2 = JNSAP.a(A_1, this.c(), A_2);
					}
					break;
				case Appearance.Regular:
					A_2 = JNSAP.a(A_1, this, A_2, BorderStyle.Raised);
					break;
				case Appearance.PopUp:
					if (A_3)
					{
						A_2 = JNSAP.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					}
					else
					{
						A_2 = JNSAP.a(A_1, this.f(), A_2);
					}
					break;
				case Appearance.Light3D:
					A_2 = JNSAP.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					break;
				}
			}
			if (brush != null)
			{
				A_1.FillRectangle(brush, A_2);
			}
			return A_2;
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00025848 File Offset: 0x00023A48
		internal void a(Graphics A_1, Rectangle A_2, int A_3, bool A_4, bool A_5, bool A_6)
		{
			int num = A_2.Height / 2;
			if (num % 2 == 0)
			{
				num--;
			}
			int num2 = num / 2 + 1;
			int num3 = A_2.Top + (A_2.Height - num) / 2;
			int num4 = num2 / 2;
			int num5 = num4 * 2 + num2;
			int num6;
			if (A_3 == -1)
			{
				num6 = A_2.Left + (A_2.Width - num5) / 2;
			}
			else
			{
				num6 = A_2.Right - (A_2.Width - num5) / 2 - num4;
			}
			if (A_4 && !this.b())
			{
				A_2.Offset(1, 1);
			}
			Rectangle a_;
			if (A_3 == -1)
			{
				a_ = new Rectangle(num6 + num4 * 2, A_2.Top, num2, A_2.Height);
			}
			else
			{
				a_ = new Rectangle(num6 - num4 - num2, A_2.Top, num2, A_2.Height);
			}
			if (A_6)
			{
				this.b(A_1, A_2.Height, a_, A_3, this.a());
				this.a(A_1, num6, num3, num, num4, this.a());
				return;
			}
			if (this.b())
			{
				this.b(A_1, A_2.Height, a_, A_3, this.e());
				this.a(A_1, num6, num3, num, num4, this.e());
				return;
			}
			a_.Offset(1, 1);
			this.b(A_1, A_2.Height, a_, A_3, this.d());
			this.a(A_1, num6 + 1, num3 + 1, num, num4, this.d());
			a_.Offset(-1, -1);
			this.b(A_1, A_2.Height, a_, A_3, this.e());
			this.a(A_1, num6, num3, num, num4, this.e());
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x000259E0 File Offset: 0x00023BE0
		internal void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, Appearance A_5, Color A_6, Brush A_7)
		{
			Pen pen = this.e;
			Pen pen2 = this.b;
			Pen pen3 = this.f;
			Pen pen4 = this.d;
			if (A_6 != this.ControlColor)
			{
				this.e = new Pen(ControlPaint.Dark(A_6, 0f));
				this.b = new Pen(ControlPaint.Light(A_6, 0f));
				this.f = new Pen(ControlPaint.DarkDark(A_6));
				this.d = new Pen(ControlPaint.LightLight(A_6));
			}
			if (A_4)
			{
				switch (A_5)
				{
				case Appearance.Flat:
					A_2 = JNSAP.a(A_1, this.c(), A_2);
					break;
				case Appearance.Regular:
					A_2 = JNSAP.a(A_1, this.e(), A_2);
					break;
				case Appearance.PopUp:
				case Appearance.Light3D:
					A_2 = JNSAP.a(A_1, this, A_2, BorderStyle.SunkenLight3D);
					break;
				}
			}
			else
			{
				switch (A_5)
				{
				case Appearance.Flat:
					if (A_3)
					{
						A_2 = JNSAP.a(A_1, this.c(), A_2);
					}
					else
					{
						A_2 = JNSAP.a(A_1, this.c(), A_2);
					}
					break;
				case Appearance.Regular:
					A_2 = JNSAP.a(A_1, this, A_2, BorderStyle.Raised);
					break;
				case Appearance.PopUp:
					if (A_3)
					{
						A_2 = JNSAP.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					}
					else
					{
						A_2 = JNSAP.a(A_1, this.e(), A_2);
					}
					break;
				case Appearance.Light3D:
					A_2 = JNSAP.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					break;
				}
			}
			if (this.ControlColor != A_6)
			{
				this.e.Dispose();
				this.b.Dispose();
				this.f.Dispose();
				this.d.Dispose();
				this.e = pen;
				this.b = pen2;
				this.f = pen3;
				this.d = pen4;
			}
			if (A_7 != null)
			{
				A_1.FillRectangle(A_7, A_2);
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00025BAC File Offset: 0x00023DAC
		internal void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, Appearance A_5, Color A_6)
		{
			Brush brush = null;
			Pen pen = this.e;
			Pen pen2 = this.b;
			Pen pen3 = this.f;
			Pen pen4 = this.d;
			this.e = new Pen(ControlPaint.Dark(A_6, 0f));
			this.b = new Pen(ControlPaint.Light(A_6, 0f));
			this.f = new Pen(ControlPaint.DarkDark(A_6));
			this.d = new Pen(ControlPaint.LightLight(A_6));
			if (A_4)
			{
				switch (A_5)
				{
				case Appearance.Flat:
					brush = this.c();
					A_2 = JNSAP.a(A_1, this.c(), A_2);
					break;
				case Appearance.Regular:
					A_2 = JNSAP.a(A_1, this.e(), A_2);
					break;
				case Appearance.PopUp:
				case Appearance.Light3D:
					A_2 = JNSAP.a(A_1, this, A_2, BorderStyle.SunkenLight3D);
					break;
				}
			}
			else
			{
				switch (A_5)
				{
				case Appearance.Flat:
					if (A_3)
					{
						A_2 = JNSAP.a(A_1, this.c(), A_2);
						brush = this.b();
					}
					break;
				case Appearance.Regular:
					A_2 = JNSAP.a(A_1, this, A_2, BorderStyle.Raised);
					break;
				case Appearance.PopUp:
					if (A_3)
					{
						A_2 = JNSAP.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					}
					else
					{
						A_2 = JNSAP.a(A_1, this.e(), A_2);
					}
					break;
				case Appearance.Light3D:
					A_2 = JNSAP.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					break;
				}
			}
			this.e.Dispose();
			this.b.Dispose();
			this.f.Dispose();
			this.d.Dispose();
			this.e = pen;
			this.b = pen2;
			this.f = pen3;
			this.d = pen4;
			if (brush != null)
			{
				A_1.FillRectangle(brush, A_2);
			}
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00025D58 File Offset: 0x00023F58
		internal void a(Graphics A_1, Rectangle A_2, Color A_3)
		{
			Pen pen = new Pen(A_3);
			int width = A_2.Width;
			int i = width / 2;
			if (i % 2 == 0)
			{
				i--;
			}
			int num = i / 2;
			int num2 = A_2.Top;
			int num3 = A_2.Left;
			while (i >= 0)
			{
				if (i == 1)
				{
					A_1.DrawLine(pen, num3, num2 - 1, num3, num2);
				}
				else
				{
					A_1.DrawLine(pen, num3, num2, num3 + i - 1, num2);
				}
				num3++;
				i -= 2;
				num2++;
			}
			pen.Dispose();
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00025DD8 File Offset: 0x00023FD8
		internal void b(Graphics A_1, Rectangle A_2, int A_3, bool A_4, bool A_5, bool A_6)
		{
			if (A_4 && this.a != Appearance.Flat)
			{
				A_2.Offset(1, 1);
			}
			if (!A_6)
			{
				if (this.a == Appearance.Flat)
				{
					this.a(A_1, A_2.Width, A_2, A_3, this.e());
					return;
				}
				A_2.Offset(1, 1);
				this.a(A_1, A_2.Width, A_2, A_3, this.d());
				A_2.Offset(-1, -1);
				this.a(A_1, A_2.Width, A_2, A_3, this.e());
				return;
			}
			else
			{
				if (this.ButtonAppearance == Appearance.Flat && A_5)
				{
					A_2.Offset(1, 1);
					this.a(A_1, A_2.Width, A_2, A_3, this.e());
					A_2.Offset(-2, -2);
					this.a(A_1, A_2.Width, A_2, A_3, this.a());
					return;
				}
				this.a(A_1, A_2.Width, A_2, A_3, this.a());
				return;
			}
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00025EBF File Offset: 0x000240BF
		internal void c(Graphics A_1, Rectangle A_2, int A_3, bool A_4, bool A_5, bool A_6)
		{
			this.a(A_1, A_2, A_3, A_4, A_5, A_6, this.a);
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00025ED8 File Offset: 0x000240D8
		internal void a(Graphics A_1, Rectangle A_2, int A_3, bool A_4, bool A_5, bool A_6, Appearance A_7)
		{
			if (A_4 && A_7 != Appearance.Flat)
			{
				A_2.Offset(1, 1);
			}
			if (!A_6)
			{
				if (A_7 == Appearance.Flat)
				{
					this.b(A_1, A_2.Height, A_2, A_3, this.e());
					return;
				}
				A_2.Offset(1, 1);
				this.b(A_1, A_2.Height, A_2, A_3, this.d());
				A_2.Offset(-1, -1);
				this.b(A_1, A_2.Height, A_2, A_3, this.e());
				return;
			}
			else
			{
				if (A_7 == Appearance.Flat && A_5)
				{
					A_2.Offset(1, 1);
					this.b(A_1, A_2.Height, A_2, A_3, this.e());
					A_2.Offset(-2, -2);
					this.b(A_1, A_2.Height, A_2, A_3, this.a());
					return;
				}
				this.b(A_1, A_2.Height, A_2, A_3, this.a());
				return;
			}
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00025FB4 File Offset: 0x000241B4
		internal void j()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
			if (this.f != null)
			{
				this.f.Dispose();
				this.f = null;
			}
			if (this.e != null)
			{
				this.e.Dispose();
				this.e = null;
			}
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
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
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.g != null)
			{
				this.g.Dispose();
				this.g = null;
			}
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00026130 File Offset: 0x00024330
		private void a(Graphics A_1, int A_2, int A_3, int A_4, int A_5, Pen A_6)
		{
			for (int i = 0; i < A_5; i++)
			{
				A_1.DrawLine(A_6, A_2 + i, A_3, A_2 + i, A_3 + A_4 - 1);
			}
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00026160 File Offset: 0x00024360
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

		// Token: 0x06000579 RID: 1401 RVA: 0x000261FF File Offset: 0x000243FF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.ControlColor = Color.Empty;
			this.ControlTextColor = Color.Empty;
			this.ScrollBarColor = SystemColors.ScrollBar;
			this.ButtonAppearance = Appearance.Light3D;
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00026229 File Offset: 0x00024429
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerialize()
		{
			return !this.a.IsEmpty || !this.b.IsEmpty || !this.c.IsEmpty || this.a != Appearance.Light3D;
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00026264 File Offset: 0x00024464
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

		// Token: 0x0600057C RID: 1404 RVA: 0x00026303 File Offset: 0x00024503
		internal bool c()
		{
			return this.a == null || ((this.a.ThemedAreas & ThemedArea.ScrollBars) != ThemedArea.None && JNSX.a(false));
		}

		// Token: 0x04000229 RID: 553
		private JanusColorScheme a;

		// Token: 0x0400022A RID: 554
		private ScrollableBase a;

		// Token: 0x0400022B RID: 555
		private Appearance a = Appearance.Light3D;

		// Token: 0x0400022C RID: 556
		private Color a = Color.Empty;

		// Token: 0x0400022D RID: 557
		private SolidBrush a;

		// Token: 0x0400022E RID: 558
		internal Color b = Color.Empty;

		// Token: 0x0400022F RID: 559
		private Brush a;

		// Token: 0x04000230 RID: 560
		private Pen a;

		// Token: 0x04000231 RID: 561
		private Color c = Color.Empty;

		// Token: 0x04000232 RID: 562
		private Brush b;

		// Token: 0x04000233 RID: 563
		private Color d = SystemColors.ControlLight;

		// Token: 0x04000234 RID: 564
		private Pen b;

		// Token: 0x04000235 RID: 565
		private Color e = SystemColors.ControlLightLight;

		// Token: 0x04000236 RID: 566
		private Pen c;

		// Token: 0x04000237 RID: 567
		private Pen d;

		// Token: 0x04000238 RID: 568
		private Brush c;

		// Token: 0x04000239 RID: 569
		private Color f = SystemColors.ControlDark;

		// Token: 0x0400023A RID: 570
		private Pen e;

		// Token: 0x0400023B RID: 571
		private Brush d;

		// Token: 0x0400023C RID: 572
		private Color g = SystemColors.ControlDarkDark;

		// Token: 0x0400023D RID: 573
		private Pen f;

		// Token: 0x0400023E RID: 574
		private Color h = SystemColors.Window;

		// Token: 0x0400023F RID: 575
		private Color i = SystemColors.Highlight;

		// Token: 0x04000240 RID: 576
		private SolidBrush b;

		// Token: 0x04000241 RID: 577
		private SolidBrush c;

		// Token: 0x04000242 RID: 578
		private Pen g;
	}
}
