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
	// Token: 0x02000143 RID: 323
	[ToolboxItem(true)]
	[LicenseProvider(typeof(UIBarsLicenseProvider))]
	[DefaultBindingProperty("BindableValue")]
	[DefaultEvent("CheckedChanged")]
	public class UIRadioButton : UICheckBase
	{
		// Token: 0x06001CDF RID: 7391 RVA: 0x000B7144 File Offset: 0x000B5344
		public UIRadioButton()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				base.b();
			}
			base.SetStyle(ControlStyles.Selectable, true);
			this.TabStop = false;
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06001CE0 RID: 7392 RVA: 0x000B7195 File Offset: 0x000B5395
		// (set) Token: 0x06001CE1 RID: 7393 RVA: 0x000B71B6 File Offset: 0x000B53B6
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(false)]
		public new bool TabStop
		{
			get
			{
				if (base.DesignMode)
				{
					return base.TabStop;
				}
				return this.Checked && base.TabStop;
			}
			set
			{
				base.TabStop = value;
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001CE2 RID: 7394 RVA: 0x000B71BF File Offset: 0x000B53BF
		// (set) Token: 0x06001CE3 RID: 7395 RVA: 0x000B71C8 File Offset: 0x000B53C8
		[DefaultValue(false)]
		[Bindable(BindableSupport.Yes)]
		[Description("Indicates whether the radio button is checked or not")]
		public bool Checked
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					if (value)
					{
						UIRadioButton uiradioButton = this.c();
						this.b = value;
						if (uiradioButton != null)
						{
							uiradioButton.Checked = false;
						}
					}
					this.b = value;
					if (this.b)
					{
						this.TabStop = true;
					}
					else
					{
						this.TabStop = false;
					}
					this.OnCheckedChanged(EventArgs.Empty);
					this.BindableValue = this.BindableValue;
					base.Invalidate();
				}
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x000B7235 File Offset: 0x000B5435
		// (set) Token: 0x06001CE5 RID: 7397 RVA: 0x000B723D File Offset: 0x000B543D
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
					this.a();
				}
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06001CE6 RID: 7398 RVA: 0x000B7258 File Offset: 0x000B5458
		// (set) Token: 0x06001CE7 RID: 7399 RVA: 0x000B729B File Offset: 0x000B549B
		[Browsable(false)]
		[Description("An object that represents a value, or null (Nothing in Visual Basic), associated with the control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Bindable(BindableSupport.Yes)]
		public object BindableValue
		{
			get
			{
				if (this.Checked)
				{
					if (this.a != null)
					{
						return this.a;
					}
				}
				else
				{
					UIRadioButton uiradioButton = this.c();
					if (uiradioButton != null && uiradioButton.CheckedValue != null)
					{
						return uiradioButton.CheckedValue;
					}
				}
				return this.b;
			}
			set
			{
				if (JNSBD.b(value, this.b, null, true) != 0)
				{
					this.b = value;
					bool @checked = this.Checked;
					this.a();
					this.OnBindableValueChanged(EventArgs.Empty);
					this.a(this.b);
				}
			}
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x000B72D8 File Offset: 0x000B54D8
		private new void a()
		{
			if (this.a != null)
			{
				if (JNSBD.b(this.b, this.a, null, true) == 0)
				{
					this.Checked = true;
					return;
				}
			}
			else if (JNSBD.b(this.b, true, null, true) == 0)
			{
				this.Checked = true;
				return;
			}
			this.Checked = false;
		}

		// Token: 0x06001CE9 RID: 7401 RVA: 0x000B7330 File Offset: 0x000B5530
		private new UIRadioButton b()
		{
			Control control = JNSBD.b(this);
			int num = -1;
			UIRadioButton result = null;
			if (control != null)
			{
				foreach (object obj in control.Controls)
				{
					Control control2 = (Control)obj;
					if (control2 is UIRadioButton)
					{
						UIRadioButton uiradioButton = (UIRadioButton)control2;
						if (uiradioButton.TabIndex < num || num < 0)
						{
							result = uiradioButton;
							num = uiradioButton.TabIndex;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06001CEA RID: 7402 RVA: 0x000B73C4 File Offset: 0x000B55C4
		private new UIRadioButton c()
		{
			Control control = JNSBD.b(this);
			if (control != null)
			{
				foreach (object obj in control.Controls)
				{
					Control control2 = (Control)obj;
					if (control2 is UIRadioButton)
					{
						UIRadioButton uiradioButton = (UIRadioButton)control2;
						if (uiradioButton.Checked)
						{
							return uiradioButton;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06001CEB RID: 7403 RVA: 0x000B7448 File Offset: 0x000B5648
		private new void a(object A_1)
		{
			Control control = JNSBD.b(this);
			if (control != null)
			{
				foreach (object obj in control.Controls)
				{
					Control control2 = (Control)obj;
					if (control2 is UIRadioButton)
					{
						UIRadioButton uiradioButton = (UIRadioButton)control2;
						uiradioButton.BindableValue = A_1;
					}
				}
			}
		}

		// Token: 0x06001CEC RID: 7404 RVA: 0x000B74C0 File Offset: 0x000B56C0
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessMnemonic(char charCode)
		{
			if (base.Enabled && base.Visible && Control.IsMnemonic(charCode, this.Text))
			{
				this.Focus();
				this.Checked = true;
				return true;
			}
			return base.ProcessMnemonic(charCode);
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x000B74F6 File Offset: 0x000B56F6
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			base.b(false);
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x000B7506 File Offset: 0x000B5706
		protected override void OnClick(EventArgs e)
		{
			if (base.AutoCheck && base.l())
			{
				this.Checked = true;
			}
			base.OnClick(e);
		}

		// Token: 0x06001CEF RID: 7407 RVA: 0x000B7526 File Offset: 0x000B5726
		protected override void OnMouseDown(MouseEventArgs e)
		{
			this.a = false;
			base.OnMouseDown(e);
			this.a = true;
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x000B753D File Offset: 0x000B573D
		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			if (this.a && base.AutoCheck && base.Enabled)
			{
				this.Checked = true;
			}
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x000B7565 File Offset: 0x000B5765
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new JNSAW(this);
		}

		// Token: 0x06001CF2 RID: 7410 RVA: 0x000B756D File Offset: 0x000B576D
		public new void Focus()
		{
			base.Focus();
			if (this.a && base.AutoCheck && base.Enabled)
			{
				this.Checked = true;
			}
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x000B7598 File Offset: 0x000B5798
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys key)
		{
			switch (key)
			{
			case Keys.Left:
			case Keys.Up:
			{
				Control control = JNSBD.b(this);
				Control nextControl = control.GetNextControl(this, false);
				if (nextControl != null && nextControl is UIRadioButton && nextControl.Enabled && ((UIRadioButton)nextControl).AutoCheck)
				{
					((UIRadioButton)nextControl).Checked = true;
				}
				break;
			}
			case Keys.Right:
			case Keys.Down:
			{
				Control control2 = JNSBD.b(this);
				Control nextControl2 = control2.GetNextControl(this, true);
				if (nextControl2 != null && nextControl2 is UIRadioButton && ((UIRadioButton)nextControl2).AutoCheck && nextControl2.Enabled)
				{
					((UIRadioButton)nextControl2).Checked = true;
				}
				break;
			}
			}
			return base.ProcessDialogKey(key);
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x000B7648 File Offset: 0x000B5848
		protected override void OnPaint(PaintEventArgs e)
		{
			JNSBW jnsbw = base.q();
			UIFormatStyle uiformatStyle = this.d();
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
				base.a(e.Graphics, uiformatStyle, e.ClipRectangle, this.Checked, false);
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

		// Token: 0x06001CF5 RID: 7413 RVA: 0x000B7740 File Offset: 0x000B5940
		private new void a(Graphics A_1, UIFormatStyle A_2, Rectangle A_3)
		{
			if (base.VisualStyle == VisualStyle.Office2007)
			{
				base.g().PaintRadioButton(A_1, this.a, this.Checked, base.k(), base.l(), !base.Enabled);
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
				this.a.e(A_1, this.a, base.k(), base.l() && base.k(), this.Checked, base.Enabled);
				return;
			}
			JNSBD.a(A_1, A_2, A_3, base.ClientRectangle);
			if (base.VisualStyle == VisualStyle.Standard)
			{
				ButtonState buttonState = ButtonState.Normal;
				if (this.Checked)
				{
					buttonState |= ButtonState.Checked;
				}
				if (base.l())
				{
					buttonState |= ButtonState.Pushed;
				}
				if (!base.Enabled)
				{
					buttonState |= ButtonState.Inactive;
				}
				ControlPaint.DrawRadioButton(A_1, this.a, buttonState);
				return;
			}
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			Color color = Color.Black;
			Brush brush;
			Pen pen;
			if (!base.Enabled)
			{
				brush = new SolidBrush(JNSBD.a(ColorName.Control, base.h()));
				color = JNSBD.a(ColorName.GrayText, base.h());
				pen = new Pen(color);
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
				pen = new Pen(JNSBD.a(ColorName.Highlight, base.h()));
			}
			else
			{
				brush = new SolidBrush(JNSBD.a(ColorName.Window, base.h()));
				pen = new Pen(JNSBD.a(ColorName.ControlDark, base.h()));
			}
			Rectangle rectangle = this.a;
			rectangle.Height -= 2;
			rectangle.Width -= 2;
			A_1.FillEllipse(brush, rectangle);
			A_1.DrawEllipse(pen, rectangle);
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			if (this.Checked)
			{
				Rectangle rect = rectangle;
				rect.Inflate(-3, -3);
				Brush brush2 = new SolidBrush(color);
				A_1.FillEllipse(brush2, rect);
				brush2.Dispose();
			}
			pen.Dispose();
			brush.Dispose();
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x06001CF6 RID: 7414 RVA: 0x000B796C File Offset: 0x000B5B6C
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
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			Rectangle rectangle = this.a;
			rectangle.Width -= 2;
			rectangle.Height -= 2;
			A_1.FillEllipse(brush, rectangle);
			brush.Dispose();
			A_1.DrawEllipse(pen, rectangle);
			pen.Dispose();
			if (base.Enabled && (double)color.GetBrightness() > 0.4)
			{
				color = JNSBD.a(color, Color.Black, 0.75f);
			}
			if (this.Checked)
			{
				Rectangle rect = rectangle;
				rect.Inflate(-3, -3);
				Brush brush2 = new SolidBrush(color);
				A_1.FillEllipse(brush2, rect);
				brush2.Dispose();
			}
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x06001CF7 RID: 7415 RVA: 0x000B7C2C File Offset: 0x000B5E2C
		private new UIFormatStyle d()
		{
			UIFormatStyle uiformatStyle = new UIFormatStyle();
			uiformatStyle.BackColor = base.e();
			if (base.Enabled)
			{
				uiformatStyle.ForeColor = base.d();
			}
			else
			{
				uiformatStyle.ForeColor = JNSBD.a(ColorName.GrayText, base.h());
			}
			uiformatStyle.BackgroundImage = this.BackgroundImage;
			return uiformatStyle;
		}

		// Token: 0x1400007B RID: 123
		// (add) Token: 0x06001CF8 RID: 7416 RVA: 0x000B7C81 File Offset: 0x000B5E81
		// (remove) Token: 0x06001CF9 RID: 7417 RVA: 0x000B7C94 File Offset: 0x000B5E94
		[Description("Event fired when the Checked property has changed.")]
		public event EventHandler CheckedChanged
		{
			add
			{
				base.Events.AddHandler(UIRadioButton.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIRadioButton.c, value);
			}
		}

		// Token: 0x06001CFA RID: 7418 RVA: 0x000B7CA8 File Offset: 0x000B5EA8
		protected virtual void OnCheckedChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIRadioButton.c] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400007C RID: 124
		// (add) Token: 0x06001CFB RID: 7419 RVA: 0x000B7CD6 File Offset: 0x000B5ED6
		// (remove) Token: 0x06001CFC RID: 7420 RVA: 0x000B7CE9 File Offset: 0x000B5EE9
		[Description("Event fired when the BindableValue property has changed.")]
		public event EventHandler BindableValueChanged
		{
			add
			{
				base.Events.AddHandler(UIRadioButton.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIRadioButton.d, value);
			}
		}

		// Token: 0x06001CFD RID: 7421 RVA: 0x000B7CFC File Offset: 0x000B5EFC
		protected virtual void OnBindableValueChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIRadioButton.d] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x04000C4A RID: 3146
		private new bool a = true;

		// Token: 0x04000C4B RID: 3147
		private new bool b;

		// Token: 0x04000C4C RID: 3148
		private new object a;

		// Token: 0x04000C4D RID: 3149
		private new object b = false;

		// Token: 0x04000C4E RID: 3150
		private new static readonly object c = new object();

		// Token: 0x04000C4F RID: 3151
		private static readonly object d = new object();
	}
}
