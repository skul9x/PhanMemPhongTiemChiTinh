using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.GridEX.Design;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000009 RID: 9
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[ToolboxItem(false)]
	public class ScrollableBase : ContainerControl, JNSB, ISupportVisualStyles
	{
		// Token: 0x06000508 RID: 1288 RVA: 0x00028A74 File Offset: 0x00026C74
		internal ScrollableBase()
		{
			this.a();
			this.e();
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.Selectable, true);
			this.g();
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00028ACD File Offset: 0x00026CCD
		protected override void OnControlAdded(ControlEventArgs e)
		{
			base.OnControlAdded(e);
			e.Control.TabStop = false;
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00028AE2 File Offset: 0x00026CE2
		private void a()
		{
			this.BackColor = SystemColors.Window;
			this.ForeColor = SystemColors.WindowText;
			this.c();
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x00028B00 File Offset: 0x00026D00
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x00028B18 File Offset: 0x00026D18
		[Description("The width of scrollbars in the control.")]
		public int ScrollBarWidth
		{
			get
			{
				if (this.a == -1)
				{
					return SystemInformation.VerticalScrollBarWidth;
				}
				return this.a;
			}
			set
			{
				if (value < -1)
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					if (this.a != null)
					{
						this.a.a(this.a);
					}
					if (this.b != null)
					{
						this.b.a(this.a);
					}
					if (this.a != null)
					{
						this.b();
					}
					this.g();
				}
			}
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00028B88 File Offset: 0x00026D88
		private void b()
		{
			if (this.a != null)
			{
				int num = this.ScrollBarWidth;
				if (this.a(GridStyleArea.EditControls).a() != null)
				{
					num--;
					this.a.Top = 1;
				}
				else
				{
					this.a.Left = 0;
				}
				this.a.c(num);
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00028BDC File Offset: 0x00026DDC
		public void ResetScrollBarWidth()
		{
			this.ScrollBarWidth = -1;
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00028BE5 File Offset: 0x00026DE5
		public bool ShouldSerializeScrollBarWidth()
		{
			return this.a != -1;
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00028BF4 File Offset: 0x00026DF4
		void JNSB.OnControlStyleChanged()
		{
			this.a.BackColor = this.a.a().d().a().a(GridColors.Control);
			this.a.a(this.a);
			base.Invalidate(true);
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00028C40 File Offset: 0x00026E40
		JNSDD JNSB.GetDrawingStyle(GridStyleArea styleArea)
		{
			return this.a(styleArea);
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x00028C49 File Offset: 0x00026E49
		Font JNSB.ControlStyleFont
		{
			get
			{
				if (this.a != null)
				{
					return this.a;
				}
				return this.Font;
			}
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00028C60 File Offset: 0x00026E60
		ImageList JNSB.GetImageList()
		{
			return this.GetControlImageList();
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00028C68 File Offset: 0x00026E68
		private void c()
		{
			this.a = (this.RightToLeft == RightToLeft.Yes);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00028C79 File Offset: 0x00026E79
		internal bool d()
		{
			return this.a;
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x00028C81 File Offset: 0x00026E81
		bool JNSB.IsRightToLeft
		{
			get
			{
				return this.d();
			}
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00028C89 File Offset: 0x00026E89
		protected virtual ImageList GetControlImageList()
		{
			return null;
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00028C8C File Offset: 0x00026E8C
		private void e()
		{
			this.a = new GridEXVisualStyleAreas(this);
			this.a = new ControlStyle(this);
			this.b = new JNSDR(ScrollBarType.Vertical);
			this.b.a = this.a;
			this.a = new JNSDR(ScrollBarType.Horizontal);
			this.a.a = this.a;
			this.a = new Panel();
			this.a.TabStop = false;
			this.a = new JNSCO(this.a);
			this.a.e(this.UseCompatibleTextRendering);
			this.a.TabStop = false;
			this.a.a(this.a);
			this.a.Enabled = false;
			this.a.Resize += this.e;
			this.a.a(new JNSCQ(this.a));
			this.a.a(new EventHandler(this.f));
			this.a.Visible = this.g;
			this.b.Visible = false;
			this.b.TabStop = false;
			this.b.a(new ScrollEventHandler(this.a));
			this.b.a(new EventHandler(this.c));
			this.a.TabStop = false;
			this.a.a(new ScrollEventHandler(this.b));
			this.a.a(new EventHandler(this.d));
			this.a.TabStop = false;
			this.a.Resize += this.b;
			this.a.Paint += this.a;
			this.a.BackColor = SystemColors.Control;
			this.a.Visible = false;
			this.BackColor = SystemColors.Window;
			base.Controls.Add(this.a);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.a);
			base.Controls.Add(this.b);
			this.a.c(this.a);
			this.a.a(this.a);
			this.b.a(this.a);
			VisualStyleManager.Office2007DefaultChanged += this.a;
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00028F16 File Offset: 0x00027116
		private void a(object A_1, EventArgs A_2)
		{
			this.n();
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00028F20 File Offset: 0x00027120
		private void a(object A_1, PaintEventArgs A_2)
		{
			if (this.a.a(GridStyleArea.EditControls).a() != null)
			{
				Brush brush = new SolidBrush(this.a.a(GridStyleArea.EditControls).a().ControlColor);
				Rectangle clientRectangle = this.a.ClientRectangle;
				A_2.Graphics.FillRectangle(brush, clientRectangle);
				brush.Dispose();
				int x = this.a.ClientRectangle.Right;
				if (this.a.Visible)
				{
					x = this.a.Left - 1;
				}
				Pen pen = new Pen(this.a.a(GridStyleArea.EditControls).a().BorderColor);
				A_2.Graphics.DrawLine(pen, 0, 0, x, 0);
				if (this.a.Visible)
				{
					A_2.Graphics.DrawLine(pen, this.a.Left - 1, 0, this.a.Left - 1, clientRectangle.Bottom);
				}
				pen.Dispose();
				return;
			}
			JNSCO.a(A_2.Graphics, this.a.ClientRectangle, this.a);
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00029038 File Offset: 0x00027238
		private void b(object A_1, EventArgs A_2)
		{
			int num = 0;
			if (this.g)
			{
				this.a.Top = 0;
				this.a.Visible = true;
				this.a.o();
				num = this.a.Width;
			}
			else
			{
				this.a.Visible = false;
				this.a.Top = this.a.Height;
			}
			int num2 = this.a.ClientRectangle.Top;
			if (this.a(GridStyleArea.EditControls).a() != null)
			{
				num2++;
				if (this.g)
				{
					num++;
				}
			}
			if (this.RightToLeft == RightToLeft.Yes && this.c)
			{
				this.a.Location = new Point(this.a.ClientRectangle.Left + this.ScrollBarWidth, this.a.ClientRectangle.Top);
				if (this.g)
				{
					this.a.Location = new Point(this.a.ClientRectangle.Right - this.a.Width, num2);
				}
			}
			else
			{
				if (this.g)
				{
					this.a.Location = new Point(this.a.ClientRectangle.X, num2);
				}
				this.a.Location = new Point(this.a.ClientRectangle.X + num, this.a.ClientRectangle.Top);
			}
			if (this.c)
			{
				if (this.g)
				{
					this.a.Size = new Size(this.a.ClientRectangle.Width - this.ScrollBarWidth - num, this.a.ClientRectangle.Height);
					return;
				}
				this.a.Size = new Size(this.a.ClientRectangle.Width - this.ScrollBarWidth, this.a.ClientRectangle.Height);
				return;
			}
			else
			{
				if (this.g)
				{
					this.a.Size = new Size(this.a.ClientRectangle.Width - num, this.a.ClientRectangle.Height);
					return;
				}
				this.a.Size = this.a.ClientRectangle.Size;
				return;
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x000292C2 File Offset: 0x000274C2
		private void c(object A_1, EventArgs A_2)
		{
			this.OnScrollBarScroll(0);
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x000292CB File Offset: 0x000274CB
		private void a(object A_1, ScrollEventArgs A_2)
		{
			this.OnScrollBarScrollEvent(A_2);
			if (A_2.Type == ScrollEventType.ThumbTrack)
			{
				this.OnScrollBarScroll(1);
			}
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x000292E4 File Offset: 0x000274E4
		private void d(object A_1, EventArgs A_2)
		{
			this.OnScrollBarScroll(2);
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x000292ED File Offset: 0x000274ED
		private void b(object A_1, ScrollEventArgs A_2)
		{
			this.OnScrollBarScrollEvent(A_2);
			if (A_2.Type == ScrollEventType.ThumbTrack)
			{
				this.OnScrollBarScroll(3);
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x00029306 File Offset: 0x00027506
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x0002930E File Offset: 0x0002750E
		[Description("Represents the border style for the control.")]
		[DefaultValue(BorderStyle.SunkenLight3D)]
		[Category("Appearance")]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(BorderStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.g();
					base.Invalidate();
				}
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x0002934C File Offset: 0x0002754C
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x00029368 File Offset: 0x00027568
		public new Size ClientSize
		{
			get
			{
				return this.ClientRectangle.Size;
			}
			set
			{
				this.f();
				Size clientSize = new Size(value.Width + this.b * 2, value.Height + this.b * 2);
				this.a(new Rectangle(0, 0, clientSize.Width, clientSize.Height));
				if (this.b)
				{
					clientSize.Height += this.a.Height;
				}
				if (this.c)
				{
					clientSize.Width += this.b.Width;
				}
				base.ClientSize = clientSize;
			}
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00029408 File Offset: 0x00027608
		internal Size a(Size A_1)
		{
			this.f();
			Size result = new Size(A_1.Width + this.b * 2, A_1.Height + this.b * 2);
			if (this.b)
			{
				result.Height += this.a.Height;
			}
			if (this.c)
			{
				result.Width += this.b.Width;
			}
			return result;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00029485 File Offset: 0x00027685
		protected override void OnResize(EventArgs e)
		{
			this.g();
			base.OnResize(e);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00029494 File Offset: 0x00027694
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (base.Visible)
			{
				this.g();
			}
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x000294AC File Offset: 0x000276AC
		private void f()
		{
			JNSDD jnsdd = this.a(GridStyleArea.ControlBorder);
			if (jnsdd.a())
			{
				this.b = 1;
			}
			else if (jnsdd.b)
			{
				this.b = 2;
			}
			else
			{
				switch (this.a)
				{
				case BorderStyle.Flat:
				case BorderStyle.RaisedLight3D:
				case BorderStyle.SunkenLight3D:
					this.b = 1;
					break;
				case BorderStyle.Raised:
				case BorderStyle.Sunken:
					this.b = 2;
					break;
				}
			}
			if (this.a == BorderStyle.None)
			{
				this.b = 0;
			}
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00029527 File Offset: 0x00027727
		internal bool a(ThemedArea A_1)
		{
			return (this.ThemedAreas & A_1) != ThemedArea.None && JNSEF.a();
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0002953D File Offset: 0x0002773D
		protected virtual JanusColorScheme GetColorScheme()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.a];
			}
			return null;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00029560 File Offset: 0x00027760
		internal JNSDD a(GridStyleArea A_1)
		{
			JNSDD jnsdd = new JNSDD(this.a.a(), !this.UseCompatibleTextRendering);
			switch (A_1)
			{
			case GridStyleArea.Cards:
				jnsdd.a(this.a(this.a.CardsStyle, this.VisualStyle));
				jnsdd.b = this.a(ThemedArea.Cards);
				break;
			case GridStyleArea.ControlBorder:
				jnsdd.a(this.a(this.a.ControlBorderStyle, this.VisualStyle));
				jnsdd.b = this.a(ThemedArea.ControlBorder);
				break;
			case GridStyleArea.Headers:
				jnsdd.a(this.a(this.a.HeadersStyle, this.VisualStyle));
				jnsdd.b = this.a(ThemedArea.Headers);
				break;
			case GridStyleArea.GroupByBox:
				jnsdd.a(this.a(this.a.GroupByBoxStyle, this.VisualStyle));
				jnsdd.b = this.a(ThemedArea.GroupByBox);
				break;
			case GridStyleArea.GroupRows:
				jnsdd.a(this.a(this.a.GroupRowsStyle, this.VisualStyle));
				jnsdd.b = this.a(ThemedArea.GroupRows);
				break;
			case GridStyleArea.TreeGliphs:
				jnsdd.a(this.a(this.a.TreeGliphsStyle, this.VisualStyle));
				jnsdd.b = this.a(ThemedArea.TreeGliphs);
				break;
			case GridStyleArea.Gridlines:
				jnsdd.a(this.VisualStyle);
				jnsdd.b = this.a(ThemedArea.Gridlines);
				break;
			case GridStyleArea.EditControls:
				jnsdd.a(this.a(this.a.EditControlsStyle, this.VisualStyle));
				jnsdd.b = this.a(ThemedArea.EditControls);
				break;
			case GridStyleArea.ScrollBars:
				jnsdd.a(this.a(this.a.ScrollBarsStyle, this.VisualStyle));
				jnsdd.b = this.a(ThemedArea.ScrollBars);
				break;
			case GridStyleArea.CheckBoxes:
				jnsdd.a(this.a(this.a.CheckBoxStyle, this.VisualStyle));
				jnsdd.b = this.a(ThemedArea.CheckBoxes);
				break;
			}
			jnsdd.a(this.Office2007ColorScheme);
			jnsdd.a(this.Office2007CustomColor);
			return jnsdd;
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0002979B File Offset: 0x0002799B
		private VisualStyle a(VisualStyle A_1, VisualStyle A_2)
		{
			if (A_1 == VisualStyle.Default)
			{
				return A_2;
			}
			return A_1;
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x000297A3 File Offset: 0x000279A3
		internal void a(Graphics A_1)
		{
			if (this.a != null)
			{
				this.a.a(A_1, base.ClientRectangle, this.a, base.Enabled);
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x000297CB File Offset: 0x000279CB
		private void g()
		{
			this.a(base.ClientRectangle);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x000297DC File Offset: 0x000279DC
		private void a(Rectangle A_1)
		{
			if (this.a == null)
			{
				return;
			}
			bool flag = false;
			if (this.a(GridStyleArea.EditControls).a() != null)
			{
				flag = true;
			}
			this.b();
			base.SuspendLayout();
			this.f();
			int num = 0;
			int num2 = 0;
			Rectangle rectangle = A_1;
			rectangle.Inflate(-this.b, -this.b);
			switch (this.a)
			{
			case ScrollBars.Automatic:
				this.c = this.d;
				goto IL_8C;
			case ScrollBars.Vertical:
			case ScrollBars.Both:
				this.c = true;
				goto IL_8C;
			}
			this.c = false;
			IL_8C:
			this.b.Enabled = (!this.c || this.d);
			if (this.g)
			{
				this.b = true;
			}
			else
			{
				switch (this.a)
				{
				case ScrollBars.Automatic:
					this.b = this.e;
					goto IL_FA;
				case ScrollBars.Horizontal:
				case ScrollBars.Both:
					this.b = true;
					goto IL_FA;
				}
				this.b = false;
			}
			IL_FA:
			this.a.Enabled = (!this.b || this.e);
			if (this.c)
			{
				num = this.ScrollBarWidth;
			}
			else
			{
				int width = rectangle.Width;
			}
			if (this.b)
			{
				num2 = this.ScrollBarWidth;
			}
			int width2 = rectangle.Width;
			int height = rectangle.Height - num2;
			if (this.RightToLeft == RightToLeft.Yes)
			{
				this.b.Location = rectangle.Location;
			}
			else
			{
				this.b.Location = new Point(rectangle.Right - num, rectangle.Top);
			}
			this.b.Size = new Size(num, height);
			if (this.b)
			{
				this.a.Location = new Point(rectangle.Left, rectangle.Bottom - num2);
				this.a.Size = new Size(rectangle.Width, num2);
			}
			this.a.Visible = this.b;
			if (this.b)
			{
				rectangle.Height -= this.a.Height;
			}
			switch (this.a)
			{
			case ScrollBars.Automatic:
				this.b = this.e;
				goto IL_253;
			case ScrollBars.Horizontal:
			case ScrollBars.Both:
				this.b = true;
				goto IL_253;
			}
			this.b = false;
			IL_253:
			this.a.Visible = this.b;
			this.b(this.a, new EventArgs());
			this.b.Visible = this.c;
			if (this.c)
			{
				if (this.RightToLeft == RightToLeft.Yes)
				{
					rectangle.X += this.b.Width;
					rectangle.Width -= this.b.Width;
				}
				else
				{
					rectangle.Width -= this.b.Width;
				}
			}
			if (flag)
			{
				this.a.a(this.b);
				int width3 = this.a.ClientRectangle.Width;
				this.a.Bounds = new Rectangle(0, 1, width3, this.a.ClientRectangle.Height - 1);
			}
			else
			{
				this.a.a(true);
				this.a.Location = new Point(0, 0);
			}
			base.ResumeLayout(true);
			if (!rectangle.Equals(this.a))
			{
				this.a = rectangle;
				this.OnClientResize();
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x00029B71 File Offset: 0x00027D71
		public new Rectangle ClientRectangle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00029B79 File Offset: 0x00027D79
		protected override void OnRightToLeftChanged(EventArgs e)
		{
			base.OnRightToLeftChanged(e);
			this.c();
			this.g();
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00029B8E File Offset: 0x00027D8E
		protected virtual void OnClientResize()
		{
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00029B90 File Offset: 0x00027D90
		internal bool h()
		{
			return this.d;
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x00029B98 File Offset: 0x00027D98
		internal void a(bool A_1)
		{
			if (this.d == A_1)
			{
				return;
			}
			this.d = A_1;
			this.g();
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x00029BB1 File Offset: 0x00027DB1
		internal bool i()
		{
			return this.e;
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00029BB9 File Offset: 0x00027DB9
		internal void b(bool A_1)
		{
			if (this.e == A_1)
			{
				return;
			}
			this.e = A_1;
			this.g();
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00029BD4 File Offset: 0x00027DD4
		internal void a(int A_1, int A_2, int A_3, int A_4)
		{
			try
			{
				this.a.c(A_1);
				this.a.d(A_2);
				if (A_3 > 0)
				{
					this.a.b(A_3);
				}
				this.a.e(A_4);
			}
			catch
			{
			}
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x00029C2C File Offset: 0x00027E2C
		internal JNSDR j()
		{
			return this.a;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00029C34 File Offset: 0x00027E34
		internal void b(int A_1, int A_2, int A_3, int A_4)
		{
			try
			{
				this.b.c(A_1);
				this.b.d(A_2);
				if (A_3 > 0)
				{
					this.b.b(A_3);
				}
				else
				{
					this.b.b(1);
				}
				this.b.e(A_4);
			}
			catch
			{
			}
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00029C9C File Offset: 0x00027E9C
		internal JNSDR k()
		{
			return this.b;
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x00029CA4 File Offset: 0x00027EA4
		// (set) Token: 0x0600053B RID: 1339 RVA: 0x00029CAC File Offset: 0x00027EAC
		[DefaultValue(ScrollBars.Automatic)]
		[Description("Specifies which scroll bars should appear in the control.")]
		[Category("Behavior")]
		public ScrollBars ScrollBars
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a == value)
				{
					return;
				}
				this.a = value;
				this.g();
			}
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00029CC5 File Offset: 0x00027EC5
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal virtual void OnScrollBarScroll(int ScrollCode)
		{
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00029CC7 File Offset: 0x00027EC7
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal virtual void OnScrollBarScrollEvent(ScrollEventArgs e)
		{
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x00029CC9 File Offset: 0x00027EC9
		internal bool l()
		{
			return this.f;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00029CD1 File Offset: 0x00027ED1
		internal void c(bool A_1)
		{
			this.f = A_1;
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x00029CDA File Offset: 0x00027EDA
		// (set) Token: 0x06000541 RID: 1345 RVA: 0x00029CE2 File Offset: 0x00027EE2
		[Category("Behavior")]
		[DefaultValue(false)]
		[Description("Indicates whether the record navigator should be shown.")]
		public bool RecordNavigator
		{
			get
			{
				return this.g;
			}
			set
			{
				if (value != this.g)
				{
					this.g = value;
					this.g();
					this.b(this.a, EventArgs.Empty);
				}
			}
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00029D0B File Offset: 0x00027F0B
		private void e(object A_1, EventArgs A_2)
		{
			this.b(null, A_2);
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00029D15 File Offset: 0x00027F15
		private void a(object A_1, JNSCP A_2)
		{
			this.OnNavigatorButtonClick((int)A_2.a());
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x00029D23 File Offset: 0x00027F23
		protected internal virtual void OnNavigatorButtonClick(int navigatorButton)
		{
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00029D25 File Offset: 0x00027F25
		private void f(object A_1, EventArgs A_2)
		{
			this.OnNavigatorMoveToRow(this.a.e());
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00029D38 File Offset: 0x00027F38
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal virtual void OnNavigatorMoveToRow(int row)
		{
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x00029D3A File Offset: 0x00027F3A
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Appearance")]
		[Description("The ControlStyle object used to draw internal controls in the grid like scrollbars and buttons.")]
		public ControlStyle ControlStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00029D44 File Offset: 0x00027F44
		internal void a(ControlStyle A_1)
		{
			this.a = A_1;
			try
			{
				if (this.a != null)
				{
					this.a.BackColor = this.a.ControlColor;
				}
				this.b.a = A_1;
				this.a.a = A_1;
				this.a.a(A_1);
			}
			catch
			{
			}
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00029DB0 File Offset: 0x00027FB0
		internal void a(ControlStyle A_1, bool A_2)
		{
			this.a = A_1;
			if (A_2)
			{
				this.a.a = this;
			}
			try
			{
				this.a.BackColor = this.a.ControlColor;
				this.b.a = A_1;
				this.a.a = A_1;
				this.a.a(A_1);
			}
			catch
			{
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x00029E24 File Offset: 0x00028024
		// (set) Token: 0x0600054B RID: 1355 RVA: 0x00029E3F File Offset: 0x0002803F
		[Description("Indicates the color of the flat border of the control and headers.")]
		public Color FlatBorderColor
		{
			get
			{
				if (this.a != null)
				{
					return this.a.a();
				}
				return SystemColors.WindowFrame;
			}
			set
			{
				this.a.b(value);
			}
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00029E4D File Offset: 0x0002804D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFlatBorderColor()
		{
			this.FlatBorderColor = SystemColors.WindowFrame;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00029E5C File Offset: 0x0002805C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFlatBorderColor()
		{
			return !this.FlatBorderColor.Equals(SystemColors.WindowFrame);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00029E8A File Offset: 0x0002808A
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			base.OnMouseWheel(e);
			this.a(e.Delta);
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00029EA0 File Offset: 0x000280A0
		internal void a(int A_1)
		{
			if (A_1 < 0)
			{
				if (this.h())
				{
					JNSDR jnsdr = this.b;
					jnsdr.e(jnsdr.g() + this.b.h() * SystemInformation.MouseWheelScrollLines);
					return;
				}
			}
			else if (A_1 > 0 && this.h())
			{
				JNSDR jnsdr2 = this.b;
				jnsdr2.e(jnsdr2.g() - this.b.h() * SystemInformation.MouseWheelScrollLines);
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x00029F0C File Offset: 0x0002810C
		// (set) Token: 0x06000551 RID: 1361 RVA: 0x00029F48 File Offset: 0x00028148
		[Description("Indicates which areas of the GridEX control should be drawn using Microsoft Windows XP Visual Styles.")]
		[Editor(typeof(FlagsEnumEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(FlagsEnumConverter))]
		public ThemedArea ThemedAreas
		{
			get
			{
				if (this.a.a() == null)
				{
					return this.a;
				}
				JanusColorScheme janusColorScheme = this.a.a();
				if (!janusColorScheme.UseThemes)
				{
					return ThemedArea.None;
				}
				return ThemedArea.All;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.g();
					this.OnThemedAreasChanged();
					this.OnVisualStyleAreaChanged();
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00029F73 File Offset: 0x00028173
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeThemedAreas()
		{
			return this.a != ThemedArea.All;
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00029F85 File Offset: 0x00028185
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetThemedAreas()
		{
			this.ThemedAreas = ThemedArea.All;
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00029F92 File Offset: 0x00028192
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			this.OnVisualStyleAreaChanged();
			if (this.a != null)
			{
				this.a.a().b();
				this.a.b();
			}
			this.g();
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00029FCC File Offset: 0x000281CC
		protected virtual void OnThemedAreasChanged()
		{
			this.a.a().b();
			if (this.b != null)
			{
				this.b.a(this.a(ThemedArea.ScrollBars));
			}
			if (this.a != null)
			{
				this.a.a(this.a(ThemedArea.ScrollBars));
			}
			if (this.a != null)
			{
				this.a.d(this.a(ThemedArea.ScrollBars));
			}
			this.b();
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x0002A03D File Offset: 0x0002823D
		// (set) Token: 0x06000557 RID: 1367 RVA: 0x0002A061 File Offset: 0x00028261
		public new Color ForeColor
		{
			get
			{
				if (this.GetColorScheme() == null || this.ShouldSerializeForeColor())
				{
					return base.ForeColor;
				}
				return this.GetColorScheme().WindowTextColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0002A06A File Offset: 0x0002826A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeForeColor()
		{
			return base.ForeColor != SystemColors.WindowText;
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0002A07C File Offset: 0x0002827C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new void ResetForeColor()
		{
			base.ForeColor = SystemColors.WindowText;
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x0002A089 File Offset: 0x00028289
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x0002A0AD File Offset: 0x000282AD
		public new Color BackColor
		{
			get
			{
				if (this.GetColorScheme() == null || this.ShouldSerializeBackColor())
				{
					return base.BackColor;
				}
				return this.GetColorScheme().WindowColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0002A0B8 File Offset: 0x000282B8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !base.BackColor.Equals(SystemColors.Window);
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0002A0E6 File Offset: 0x000282E6
		public new void ResetBackColor()
		{
			this.BackColor = SystemColors.Window;
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x0002A0F3 File Offset: 0x000282F3
		[Description("Returns the GridEXAreasStyle object used to specify the style in which the different grid areas are drawn.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public GridEXVisualStyleAreas VisualStyleAreas
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x0002A0FB File Offset: 0x000282FB
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x0002A108 File Offset: 0x00028308
		[Description("Specifies the visual style the control uses to draw itself.")]
		[DefaultValue(VisualStyle.Standard)]
		public VisualStyle VisualStyle
		{
			get
			{
				return this.a.a();
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.VisualStyle)
				{
					this.a.a(value);
					this.OnVisualStyleAreaChanged();
				}
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x0002A142 File Offset: 0x00028342
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x0002A14F File Offset: 0x0002834F
		[Localizable(false)]
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		public Office2007ColorScheme Office2007ColorScheme
		{
			get
			{
				return this.ControlStyle.a();
			}
			set
			{
				if (!Enum.IsDefined(typeof(Office2007ColorScheme), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.Office2007ColorScheme)
				{
					this.a.a(value);
					this.OnVisualStyleAreaChanged();
				}
			}
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0002A189 File Offset: 0x00028389
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007ColorScheme()
		{
			return this.Office2007ColorScheme != Office2007ColorScheme.Default;
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0002A197 File Offset: 0x00028397
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007ColorScheme()
		{
			this.Office2007ColorScheme = Office2007ColorScheme.Default;
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x0002A1A0 File Offset: 0x000283A0
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x0002A1B0 File Offset: 0x000283B0
		[Localizable(false)]
		[Description("Specifies the Color to be used as the base color for a custom Office2007 color scheme.")]
		public Color Office2007CustomColor
		{
			get
			{
				return this.a.c();
			}
			set
			{
				if (!value.IsEmpty && value.A < 255)
				{
					throw new ArgumentException(global::a.a("ᒸᓏᓏᓒᓌᓎᒛᒙᒙᒠᒬᓞᓜᓝᓘᓖᒬᓘᓕᓘᓛᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓗᓘᓝᒉᓌᓘᓗᓝᓊᓒᓗᒉᓜᓎᓖᓒᓝᓛᓊᓗᓜᓙᓊᓛᓎᓗᓝᒉᓌᓘᓕᓘᓛᓜᒗ"));
				}
				if (this.Office2007CustomColor != value)
				{
					this.a.g(value);
					this.OnVisualStyleAreaChanged();
				}
			}
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0002A204 File Offset: 0x00028404
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.Office2007CustomColor.IsEmpty;
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x0002A222 File Offset: 0x00028422
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0002A22F File Offset: 0x0002842F
		internal void m()
		{
			this.OnVisualStyleAreaChanged();
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0002A237 File Offset: 0x00028437
		protected virtual void OnVisualStyleAreaChanged()
		{
			this.a.a().b();
			base.Invalidate(true);
			this.g();
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0002A258 File Offset: 0x00028458
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.b != null)
				{
					this.b.b(new ScrollEventHandler(this.a));
					this.b.b(new EventHandler(this.c));
					this.b.Dispose();
					this.b = null;
				}
				if (this.a != null)
				{
					this.a.b(new ScrollEventHandler(this.b));
					this.a.b(new EventHandler(this.d));
					this.a.Dispose();
					this.a = null;
				}
				if (this.a != null)
				{
					this.a.Resize -= this.e;
					this.a.b(new JNSCQ(this.a));
					this.a.b(new EventHandler(this.f));
					this.a.Dispose();
					this.a = null;
				}
				if (this.a != null)
				{
					this.a.Paint -= this.a;
					this.a.Resize -= this.b;
					this.a.Dispose();
					this.a = null;
				}
				if (this.a != null)
				{
					this.a.c();
				}
				if (this.a != null)
				{
					this.a.b();
					if (this.a.a == this)
					{
						this.a.a = null;
					}
				}
				this.VisualStyleManager = null;
				VisualStyleManager.Office2007DefaultChanged -= this.a;
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0002A401 File Offset: 0x00028601
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.GetColorScheme())
			{
				this.n();
			}
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0002A420 File Offset: 0x00028620
		protected virtual void OnColorSchemeChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[ScrollableBase.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000049 RID: 73
		// (add) Token: 0x0600056E RID: 1390 RVA: 0x0002A44E File Offset: 0x0002864E
		// (remove) Token: 0x0600056F RID: 1391 RVA: 0x0002A461 File Offset: 0x00028661
		public event EventHandler ColorSchemeChanged
		{
			add
			{
				base.Events.AddHandler(ScrollableBase.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(ScrollableBase.a, value);
			}
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0002A474 File Offset: 0x00028674
		private void n()
		{
			JanusColorScheme colorScheme = this.GetColorScheme();
			if (this.a != null && this.a.a == this)
			{
				this.a.a(colorScheme);
				this.a.d();
			}
			this.OnThemedAreasChanged();
			base.Invalidate();
			this.OnSystemColorsChanged(EventArgs.Empty);
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x0002A4CC File Offset: 0x000286CC
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x0002A4D4 File Offset: 0x000286D4
		[DefaultValue(null)]
		[Description("The VisualStyleManager that defines the appearance of the control.")]
		public VisualStyleManager VisualStyleManager
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null)
					{
						this.a.ColorSchemeChanged -= this.a;
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.ColorSchemeChanged += this.a;
					}
					this.n();
				}
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x0002A535 File Offset: 0x00028735
		// (set) Token: 0x06000574 RID: 1396 RVA: 0x0002A53D File Offset: 0x0002873D
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[Description("The name of the ColorScheme in the VisualStyleManager to use in the control.")]
		public string ColorScheme
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				this.n();
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x0002A54C File Offset: 0x0002874C
		// (set) Token: 0x06000576 RID: 1398 RVA: 0x0002A554 File Offset: 0x00028754
		string ISupportVisualStyles.ColorScheme
		{
			get
			{
				return this.ColorScheme;
			}
			set
			{
				this.ColorScheme = value;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x0002A55D File Offset: 0x0002875D
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x0002A565 File Offset: 0x00028765
		VisualStyleManager ISupportVisualStyles.VisualStyleManager
		{
			get
			{
				return this.VisualStyleManager;
			}
			set
			{
				this.VisualStyleManager = value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x0002A56E File Offset: 0x0002876E
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x0002A571 File Offset: 0x00028771
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override bool AutoScroll
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0002A573 File Offset: 0x00028773
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x0002A57C File Offset: 0x0002877C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new Size AutoScrollMargin
		{
			get
			{
				return new Size(0, 0);
			}
			set
			{
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0002A57E File Offset: 0x0002877E
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x0002A587 File Offset: 0x00028787
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Size AutoScrollMinSize
		{
			get
			{
				return new Size(0, 0);
			}
			set
			{
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x0002A58C File Offset: 0x0002878C
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x0002A5A2 File Offset: 0x000287A2
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Point AutoScrollPosition
		{
			get
			{
				return default(Point);
			}
			set
			{
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x0002A5A4 File Offset: 0x000287A4
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x0002A5A7 File Offset: 0x000287A7
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ScrollableControl.DockPaddingEdges DockPadding
		{
			get
			{
				return null;
			}
			set
			{
				throw new Exception(global::a.a("ᒽᓑᓎᒉᓖᓎᓝᓑᓘᓍᒉᓘᓛᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓒᓜᒉᓗᓘᓝᒉᓒᓖᓙᓕᓎᓖᓎᓗᓝᓎᓍᒗ"));
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0002A5B8 File Offset: 0x000287B8
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x0002A5BB File Offset: 0x000287BB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new AutoScaleMode AutoScaleMode
		{
			get
			{
				return AutoScaleMode.None;
			}
			set
			{
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0002A5C0 File Offset: 0x000287C0
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x0002A5D6 File Offset: 0x000287D6
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new SizeF AutoScaleDimensions
		{
			get
			{
				return default(SizeF);
			}
			set
			{
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0002A5D8 File Offset: 0x000287D8
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x0002A5E0 File Offset: 0x000287E0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new Padding Padding
		{
			get
			{
				return new Padding(0);
			}
			set
			{
			}
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0002A5E2 File Offset: 0x000287E2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new void PerformAutoScale()
		{
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0002A5E4 File Offset: 0x000287E4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new void ScrollControlIntoView(Control ctl)
		{
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0002A5E6 File Offset: 0x000287E6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new void SetAutoScrollMargin(int x, int y)
		{
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0002A5E8 File Offset: 0x000287E8
		// (set) Token: 0x0600058D RID: 1421 RVA: 0x0002A608 File Offset: 0x00028808
		[Description("Specifies whether text rendering should be compatible with previous releases of Windows Forms.")]
		public bool UseCompatibleTextRendering
		{
			get
			{
				if (this.a == null)
				{
					return VisualStyleManager.DefaultUseCompatibleTextRendering;
				}
				return this.a.Value;
			}
			set
			{
				if (this.a != value)
				{
					this.a = new bool?(value);
					this.OnUseCompatibleTextRenderingChanged();
				}
			}
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0002A649 File Offset: 0x00028849
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0002A656 File Offset: 0x00028856
		public void ResetUseCompatibleTextRendering()
		{
			this.a = null;
			this.OnUseCompatibleTextRenderingChanged();
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0002A66A File Offset: 0x0002886A
		protected virtual void OnUseCompatibleTextRenderingChanged()
		{
			if (this.a != null)
			{
				this.a.e(this.UseCompatibleTextRendering);
			}
			this.g();
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0002A68B File Offset: 0x0002888B
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.b.Visible)
			{
				this.b.Update();
			}
			if (this.a.Visible)
			{
				this.a.Update();
			}
			base.OnPaint(e);
		}

		// Token: 0x04000184 RID: 388
		internal const int _Deleted;

		// Token: 0x04000185 RID: 389
		internal const int $FD$1B6;

		// Token: 0x04000186 RID: 390
		internal const int $FD$1B7;

		// Token: 0x04000187 RID: 391
		internal const int $FD$1B8;

		// Token: 0x04000188 RID: 392
		private int a = -1;

		// Token: 0x04000189 RID: 393
		private JNSDR a;

		// Token: 0x0400018A RID: 394
		internal Panel a;

		// Token: 0x0400018B RID: 395
		private JNSDR b;

		// Token: 0x0400018C RID: 396
		internal JNSCO a;

		// Token: 0x0400018D RID: 397
		internal Font a;

		// Token: 0x0400018E RID: 398
		private bool a;

		// Token: 0x0400018F RID: 399
		private BorderStyle a = BorderStyle.SunkenLight3D;

		// Token: 0x04000190 RID: 400
		private Rectangle a;

		// Token: 0x04000191 RID: 401
		private bool b;

		// Token: 0x04000192 RID: 402
		private bool c;

		// Token: 0x04000193 RID: 403
		internal int b;

		// Token: 0x04000194 RID: 404
		private bool d;

		// Token: 0x04000195 RID: 405
		private bool e;

		// Token: 0x04000196 RID: 406
		private ScrollBars a = ScrollBars.Automatic;

		// Token: 0x04000197 RID: 407
		private bool f;

		// Token: 0x04000198 RID: 408
		private bool g;

		// Token: 0x04000199 RID: 409
		internal ControlStyle a;

		// Token: 0x0400019A RID: 410
		private ThemedArea a = ThemedArea.All;

		// Token: 0x0400019B RID: 411
		private GridEXVisualStyleAreas a;

		// Token: 0x0400019C RID: 412
		private static readonly object a = new object();

		// Token: 0x0400019D RID: 413
		private VisualStyleManager a;

		// Token: 0x0400019E RID: 414
		private string a;

		// Token: 0x0400019F RID: 415
		private bool? a;
	}
}
