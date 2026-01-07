using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.UI;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.EditControls
{
	// Token: 0x020000B2 RID: 178
	[DefaultEvent("CheckedChanged")]
	[ToolboxItem(true)]
	[LicenseProvider(typeof(UIBarsLicenseProvider))]
	[DefaultBindingProperty("BindableValue")]
	public class UICheckBox : UICheckBase
	{
		// Token: 0x0600157A RID: 5498 RVA: 0x0008705A File Offset: 0x0008525A
		public UICheckBox()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				base.b();
			}
			this.a();
		}

		// Token: 0x0600157B RID: 5499 RVA: 0x00087080 File Offset: 0x00085280
		private new void a()
		{
			this.a = new Container();
		}

		// Token: 0x0600157C RID: 5500 RVA: 0x0008708D File Offset: 0x0008528D
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x0600157D RID: 5501 RVA: 0x000870AC File Offset: 0x000852AC
		// (set) Token: 0x0600157E RID: 5502 RVA: 0x000870B4 File Offset: 0x000852B4
		[DefaultValue(CheckState.Unchecked)]
		[Bindable(BindableSupport.Yes)]
		[Description("Indicates the check state of the check box")]
		public CheckState CheckState
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.OnBindableValueChanged(EventArgs.Empty);
					this.OnCheckStateChanged(EventArgs.Empty);
					if (this.a == CheckState.Checked)
					{
						this.Checked = true;
					}
					else if (this.a == CheckState.Unchecked)
					{
						this.Checked = false;
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x0600157F RID: 5503 RVA: 0x0008710E File Offset: 0x0008530E
		// (set) Token: 0x06001580 RID: 5504 RVA: 0x00087116 File Offset: 0x00085316
		[DefaultValue(false)]
		[Description("Indicates whether the check box is checked or unchecked")]
		[Bindable(BindableSupport.Yes)]
		public bool Checked
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					if (this.a)
					{
						this.CheckState = CheckState.Checked;
					}
					else
					{
						this.CheckState = CheckState.Unchecked;
					}
					this.OnCheckedChanged(EventArgs.Empty);
					base.Invalidate();
				}
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06001581 RID: 5505 RVA: 0x00087151 File Offset: 0x00085351
		// (set) Token: 0x06001582 RID: 5506 RVA: 0x00087159 File Offset: 0x00085359
		[Description("Represents the value that will be consider as the checked value.")]
		[Editor(typeof(ObjectTypeEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		public object CheckedValue
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					if (this.d != null)
					{
						this.b();
					}
				}
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06001583 RID: 5507 RVA: 0x00087179 File Offset: 0x00085379
		// (set) Token: 0x06001584 RID: 5508 RVA: 0x00087181 File Offset: 0x00085381
		[Description("Represents the value that will be consider as the unchecked value.")]
		[DefaultValue(null)]
		[Editor(typeof(ObjectTypeEditor), typeof(UITypeEditor))]
		public object UncheckedValue
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					if (this.d != null)
					{
						this.b();
					}
				}
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06001585 RID: 5509 RVA: 0x000871A1 File Offset: 0x000853A1
		// (set) Token: 0x06001586 RID: 5510 RVA: 0x000871A9 File Offset: 0x000853A9
		[Editor(typeof(ObjectTypeEditor), typeof(UITypeEditor))]
		[Description("Represents the value that will be consider as the indeterminated value.")]
		[DefaultValue(null)]
		public object IndeterminatedValue
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					if (this.d != null)
					{
						this.b();
					}
				}
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06001587 RID: 5511 RVA: 0x000871CC File Offset: 0x000853CC
		// (set) Token: 0x06001588 RID: 5512 RVA: 0x00087230 File Offset: 0x00085430
		[Browsable(false)]
		[Bindable(BindableSupport.Yes)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Description("An object that represents a value, or null (Nothing in Visual Basic), associated with the control.")]
		public object BindableValue
		{
			get
			{
				switch (this.CheckState)
				{
				case CheckState.Unchecked:
					if (this.b != null)
					{
						return this.b;
					}
					return false;
				case CheckState.Checked:
					if (this.a != null)
					{
						return this.a;
					}
					return true;
				default:
					if (this.c != null)
					{
						return this.c;
					}
					return DBNull.Value;
				}
			}
			set
			{
				if (value != this.d)
				{
					this.d = value;
					this.b();
				}
			}
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x00087248 File Offset: 0x00085448
		private new void b()
		{
			if (this.d == null)
			{
				this.CheckState = CheckState.Indeterminate;
				return;
			}
			if (this.a != null)
			{
				if (JNSBD.b(this.d, this.a, null, true) == 0)
				{
					this.CheckState = CheckState.Checked;
					return;
				}
			}
			else if (JNSBD.b(this.d, true, null, true) == 0)
			{
				this.CheckState = CheckState.Checked;
				return;
			}
			if (this.b != null)
			{
				if (JNSBD.b(this.d, this.b, null, true) == 0)
				{
					this.CheckState = CheckState.Unchecked;
					return;
				}
			}
			else if (JNSBD.b(this.d, false, null, true) == 0)
			{
				this.CheckState = CheckState.Unchecked;
				return;
			}
			this.CheckState = CheckState.Indeterminate;
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x0600158A RID: 5514 RVA: 0x000872F0 File Offset: 0x000854F0
		// (set) Token: 0x0600158B RID: 5515 RVA: 0x000872F8 File Offset: 0x000854F8
		[Description("Indicates whether the check box will allow three check states rather than two.")]
		[DefaultValue(false)]
		public bool ThreeState
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x00087304 File Offset: 0x00085504
		private new void c()
		{
			if (!this.ThreeState)
			{
				this.Checked = !this.Checked;
				return;
			}
			switch (this.a)
			{
			case CheckState.Unchecked:
				this.CheckState = CheckState.Checked;
				return;
			case CheckState.Checked:
				this.CheckState = CheckState.Indeterminate;
				return;
			case CheckState.Indeterminate:
				this.CheckState = CheckState.Unchecked;
				return;
			default:
				return;
			}
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x0008735A File Offset: 0x0008555A
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessMnemonic(char charCode)
		{
			if (base.Enabled && base.Visible && Control.IsMnemonic(charCode, this.Text))
			{
				base.Focus();
				this.c();
				return true;
			}
			return base.ProcessMnemonic(charCode);
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x00087390 File Offset: 0x00085590
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			base.b(false);
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x000873A0 File Offset: 0x000855A0
		protected override void OnClick(EventArgs e)
		{
			if (base.AutoCheck)
			{
				this.c();
			}
			base.OnClick(e);
		}

		// Token: 0x06001590 RID: 5520 RVA: 0x000873B7 File Offset: 0x000855B7
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (!e.Handled && base.AutoCheck && e.KeyData == Keys.Space)
			{
				base.b(true);
			}
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x000873E1 File Offset: 0x000855E1
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new JNSDP(this);
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x000873E9 File Offset: 0x000855E9
		protected override void OnKeyUp(KeyEventArgs e)
		{
			base.OnKeyUp(e);
			if (!e.Handled && base.AutoCheck && e.KeyData == Keys.Space)
			{
				this.c();
				base.b(false);
			}
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x0008741C File Offset: 0x0008561C
		protected override void OnPaint(PaintEventArgs e)
		{
			JNSBW jnsbw = base.q();
			UIFormatStyle uiformatStyle = this.e();
			uiformatStyle = uiformatStyle.a(base.FormatStyle);
			if (this.a)
			{
				base.a(e.Graphics, uiformatStyle, jnsbw);
			}
			if (base.VisualStyle == VisualStyle.Office2007 || (base.UseThemes && JNSG.a(base.f())))
			{
				this.a = new JNSAX(global::a.a("ᒫᓞᓝᓝᓘᓗ"), base.VisualStyle, base.Office2007ColorScheme, base.Office2007CustomColor);
			}
			if (base.Appearance == System.Windows.Forms.Appearance.Normal)
			{
				this.a(e.Graphics, uiformatStyle, e.ClipRectangle);
			}
			else
			{
				base.a(e.Graphics, uiformatStyle, e.ClipRectangle, this.Checked, this.CheckState == CheckState.Indeterminate);
			}
			base.b(e.Graphics, uiformatStyle, jnsbw);
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
			uiformatStyle.b();
			jnsbw.c();
			base.OnPaint(e);
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x0008751C File Offset: 0x0008571C
		private new void a(Graphics A_1)
		{
			Brush brush;
			Color color;
			Pen pen;
			if (!base.Enabled)
			{
				brush = new SolidBrush(JNSBD.a(ColorName.Window, base.h()));
				color = JNSBD.a(Color.Black, JNSBD.a(ColorName.Control, base.h()), 0.14f);
				pen = new Pen(color);
			}
			else if (this.a != null)
			{
				color = JNSBD.a(ColorName.Highlight, base.h());
				if (base.k())
				{
					if (base.l())
					{
						brush = new LinearGradientBrush(this.a, this.a.k, this.a.l, LinearGradientMode.Vertical);
					}
					else
					{
						brush = new LinearGradientBrush(this.a, this.a.i, this.a.j, LinearGradientMode.Vertical);
					}
				}
				else
				{
					brush = new LinearGradientBrush(this.a, this.a.K, Color.White, LinearGradientMode.ForwardDiagonal);
					Blend blend = new Blend(3);
					blend.Positions = new float[]
					{
						0f,
						0.3f,
						1f
					};
					blend.Factors = new float[]
					{
						0.4f,
						0.6f,
						1f
					};
					((LinearGradientBrush)brush).Blend = blend;
				}
				pen = new Pen(this.a.c);
			}
			else if (base.k())
			{
				if (base.l())
				{
					brush = new SolidBrush(this.a.d);
				}
				else
				{
					brush = new SolidBrush(this.a.c);
				}
				color = JNSBD.a(ColorName.Highlight, base.h());
				pen = new Pen(color);
			}
			else
			{
				color = JNSBD.a(ColorName.ControlDark, base.h());
				brush = new LinearGradientBrush(this.a, color, Color.White, LinearGradientMode.ForwardDiagonal);
				Blend blend2 = new Blend(3);
				blend2.Positions = new float[]
				{
					0f,
					0.3f,
					1f
				};
				blend2.Factors = new float[]
				{
					0.6f,
					0.8f,
					1f
				};
				((LinearGradientBrush)brush).Blend = blend2;
				pen = new Pen(color);
			}
			A_1.FillRectangle(brush, this.a);
			brush.Dispose();
			JNSBD.a(A_1, pen, this.a);
			pen.Dispose();
			if (base.Enabled && (double)color.GetBrightness() > 0.4)
			{
				color = JNSBD.a(color, Color.Black, 0.75f);
			}
			if (this.a == CheckState.Checked)
			{
				Rectangle a_ = this.a;
				a_.Inflate(-2, -2);
				pen = new Pen(color);
				this.a(A_1, a_, pen);
				pen.Dispose();
				return;
			}
			if (this.a == CheckState.Indeterminate)
			{
				if (base.Enabled)
				{
					color = JNSBD.a(color, Color.White, 0.5f);
				}
				Rectangle rect = this.a;
				rect.Inflate(-3, -3);
				Brush brush2 = new SolidBrush(color);
				A_1.FillRectangle(brush2, rect);
				brush2.Dispose();
			}
		}

		// Token: 0x06001595 RID: 5525 RVA: 0x000877F8 File Offset: 0x000859F8
		private new void a(Graphics A_1, UIFormatStyle A_2, Rectangle A_3)
		{
			if (base.VisualStyle == VisualStyle.Office2007)
			{
				base.g().PaintCheckBox(A_1, this.a, this.CheckState, base.k(), base.l(), !base.Enabled);
				return;
			}
			if (base.f())
			{
				JNSBD.a(A_1, A_2, A_3, base.ClientRectangle);
				this.a(A_1);
				return;
			}
			if (this.a != null)
			{
				this.a.a(A_1, this.a, base.k(), base.l() && base.k(), this.a, base.Enabled);
				return;
			}
			Color color = JNSBD.a(ColorName.Window, base.h());
			JNSBD.a(A_1, A_2, A_3, base.ClientRectangle);
			Color color2 = Color.Empty;
			Brush brush;
			if (!base.Enabled)
			{
				brush = new SolidBrush(JNSBD.a(ColorName.Control, base.h()));
				color2 = JNSBD.a(ColorName.GrayText, base.h());
			}
			else if (base.VisualStyle == VisualStyle.Standard)
			{
				if (this.CheckState == CheckState.Indeterminate)
				{
					brush = this.d();
					color2 = JNSBD.a(ColorName.ControlDark, base.h());
				}
				else
				{
					brush = new SolidBrush(color);
					color2 = Color.Black;
				}
			}
			else if (base.k())
			{
				if (base.l())
				{
					brush = new SolidBrush(this.a.d);
				}
				else
				{
					brush = new SolidBrush(this.a.c);
				}
				color2 = JNSBD.a(ColorName.Highlight, base.h());
			}
			else
			{
				brush = new SolidBrush(color);
				color2 = JNSBD.a(ColorName.ControlDark, base.h());
			}
			A_1.FillRectangle(brush, this.a);
			if (base.VisualStyle == VisualStyle.OfficeXP)
			{
				Pen pen = new Pen(color2);
				JNSBD.a(A_1, pen, this.a);
				pen.Dispose();
			}
			else
			{
				JNSBD.a(A_1, color, this.a, Janus.Windows.UI.BorderStyle.SunkenLight3D);
			}
			brush.Dispose();
			if (this.a == CheckState.Checked || (base.VisualStyle == VisualStyle.Standard && this.a == CheckState.Indeterminate))
			{
				if (this.a == CheckState.Checked)
				{
					color2 = Color.Black;
				}
				Rectangle a_ = this.a;
				a_.Inflate(-2, -2);
				Pen pen2 = new Pen(color2);
				this.a(A_1, a_, pen2);
				pen2.Dispose();
				return;
			}
			if (this.a == CheckState.Indeterminate)
			{
				Rectangle rect = this.a;
				rect.Inflate(-3, -3);
				Brush brush2 = new SolidBrush(color2);
				A_1.FillRectangle(brush2, rect);
				brush2.Dispose();
			}
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x00087A50 File Offset: 0x00085C50
		private new void a(Graphics A_1, Rectangle A_2, Pen A_3)
		{
			A_2.Inflate(-1, -1);
			int num = A_2.Top + 2;
			int num2 = A_2.Left;
			for (int i = 0; i < A_2.Width; i++)
			{
				A_1.DrawLine(A_3, num2, num, num2, num + 2);
				if (i < 2)
				{
					num++;
				}
				else
				{
					num--;
				}
				num2++;
			}
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x00087AAC File Offset: 0x00085CAC
		private new Brush d()
		{
			Bitmap bitmap = new Bitmap(8, 8);
			Color color = JNSBD.a(ColorName.Control, base.h());
			Color color2 = JNSBD.a(ColorName.Window, base.h());
			for (int i = 0; i < bitmap.Width; i += 2)
			{
				for (int j = 0; j < bitmap.Height; j++)
				{
					try
					{
						if (j % 2 == 0)
						{
							bitmap.SetPixel(i, j, color);
						}
						else
						{
							bitmap.SetPixel(i, j, color2);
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
							bitmap.SetPixel(i, j, color2);
						}
						else
						{
							bitmap.SetPixel(i, j, color);
						}
					}
					catch
					{
					}
				}
			}
			Brush result = new TextureBrush(bitmap);
			bitmap.Dispose();
			bitmap = null;
			return result;
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x00087B8C File Offset: 0x00085D8C
		private new UIFormatStyle e()
		{
			UIFormatStyle uiformatStyle = new UIFormatStyle();
			uiformatStyle.BackColor = base.e();
			bool flag = base.Enabled;
			if (this.CheckState == CheckState.Indeterminate && base.Appearance == System.Windows.Forms.Appearance.Button)
			{
				flag = false;
			}
			if (flag)
			{
				uiformatStyle.ForeColor = base.d();
			}
			else if (base.VisualStyle == VisualStyle.Office2007)
			{
				uiformatStyle.ForeColor = base.g().DisabledForegroundColor;
			}
			else
			{
				uiformatStyle.ForeColor = JNSBD.a(ColorName.GrayText, base.h());
			}
			uiformatStyle.BackgroundImage = this.BackgroundImage;
			return uiformatStyle;
		}

		// Token: 0x14000061 RID: 97
		// (add) Token: 0x06001599 RID: 5529 RVA: 0x00087C13 File Offset: 0x00085E13
		// (remove) Token: 0x0600159A RID: 5530 RVA: 0x00087C26 File Offset: 0x00085E26
		[Description("Event fired when the BindableValue property has changed.")]
		public event EventHandler BindableValueChanged
		{
			add
			{
				base.Events.AddHandler(UICheckBox.e, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICheckBox.e, value);
			}
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x00087C3C File Offset: 0x00085E3C
		protected virtual void OnBindableValueChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UICheckBox.e] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000062 RID: 98
		// (add) Token: 0x0600159C RID: 5532 RVA: 0x00087C6A File Offset: 0x00085E6A
		// (remove) Token: 0x0600159D RID: 5533 RVA: 0x00087C7D File Offset: 0x00085E7D
		[Description("Event fired when the Checked property has changed.")]
		public event EventHandler CheckedChanged
		{
			add
			{
				base.Events.AddHandler(UICheckBox.f, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICheckBox.f, value);
			}
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x00087C90 File Offset: 0x00085E90
		protected virtual void OnCheckedChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UICheckBox.f] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000063 RID: 99
		// (add) Token: 0x0600159F RID: 5535 RVA: 0x00087CBE File Offset: 0x00085EBE
		// (remove) Token: 0x060015A0 RID: 5536 RVA: 0x00087CD1 File Offset: 0x00085ED1
		[Description("Event fired when the CheckState property has changed.")]
		public event EventHandler CheckStateChanged
		{
			add
			{
				base.Events.AddHandler(UICheckBox.g, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICheckBox.g, value);
			}
		}

		// Token: 0x060015A1 RID: 5537 RVA: 0x00087CE4 File Offset: 0x00085EE4
		protected virtual void OnCheckStateChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UICheckBox.g] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0400082C RID: 2092
		private new Container a;

		// Token: 0x0400082D RID: 2093
		private new CheckState a;

		// Token: 0x0400082E RID: 2094
		private new bool a;

		// Token: 0x0400082F RID: 2095
		private new object a;

		// Token: 0x04000830 RID: 2096
		private new object b;

		// Token: 0x04000831 RID: 2097
		private new object c;

		// Token: 0x04000832 RID: 2098
		private object d;

		// Token: 0x04000833 RID: 2099
		private new bool b;

		// Token: 0x04000834 RID: 2100
		private static readonly object e = new object();

		// Token: 0x04000835 RID: 2101
		private static readonly object f = new object();

		// Token: 0x04000836 RID: 2102
		private static readonly object g = new object();
	}
}
