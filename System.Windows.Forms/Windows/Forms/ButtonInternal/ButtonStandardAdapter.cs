using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms.ButtonInternal
{
	// Token: 0x020004BB RID: 1211
	internal class ButtonStandardAdapter : ButtonBaseAdapter
	{
		// Token: 0x06004FBB RID: 20411 RVA: 0x00149468 File Offset: 0x00147668
		internal ButtonStandardAdapter(ButtonBase control) : base(control)
		{
		}

		// Token: 0x1700137A RID: 4986
		// (get) Token: 0x06004FBC RID: 20412 RVA: 0x0014A409 File Offset: 0x00148609
		// (set) Token: 0x06004FBD RID: 20413 RVA: 0x0014A411 File Offset: 0x00148611
		private protected bool IsFilledWithHighlightColor { protected get; private set; }

		// Token: 0x06004FBE RID: 20414 RVA: 0x0014A41C File Offset: 0x0014861C
		private PushButtonState DetermineState(bool up)
		{
			PushButtonState result = PushButtonState.Normal;
			if (!up)
			{
				result = PushButtonState.Pressed;
			}
			else if (base.Control.MouseIsOver)
			{
				result = PushButtonState.Hot;
			}
			else if (!base.Control.Enabled)
			{
				result = PushButtonState.Disabled;
			}
			else if (base.Control.Focused || base.Control.IsDefault)
			{
				result = PushButtonState.Default;
			}
			return result;
		}

		// Token: 0x06004FBF RID: 20415 RVA: 0x0014A471 File Offset: 0x00148671
		internal override void PaintUp(PaintEventArgs e, CheckState state)
		{
			this.PaintWorker(e, true, state);
		}

		// Token: 0x06004FC0 RID: 20416 RVA: 0x0014A47C File Offset: 0x0014867C
		internal override void PaintDown(PaintEventArgs e, CheckState state)
		{
			this.PaintWorker(e, false, state);
		}

		// Token: 0x06004FC1 RID: 20417 RVA: 0x0014A487 File Offset: 0x00148687
		internal override void PaintOver(PaintEventArgs e, CheckState state)
		{
			this.PaintUp(e, state);
		}

		// Token: 0x06004FC2 RID: 20418 RVA: 0x0014A494 File Offset: 0x00148694
		private void PaintThemedButtonBackground(PaintEventArgs e, Rectangle bounds, bool up)
		{
			PushButtonState state = this.DetermineState(up);
			if (ButtonRenderer.IsBackgroundPartiallyTransparent(state))
			{
				ButtonRenderer.DrawParentBackground(e.Graphics, bounds, base.Control);
			}
			if (!DpiHelper.EnableDpiChangedHighDpiImprovements)
			{
				ButtonRenderer.DrawButton(e.Graphics, base.Control.ClientRectangle, false, state);
			}
			else
			{
				ButtonRenderer.DrawButtonForHandle(e.Graphics, base.Control.ClientRectangle, false, state, base.Control.HandleInternal);
			}
			bounds.Inflate(-ButtonBaseAdapter.buttonBorderSize, -ButtonBaseAdapter.buttonBorderSize);
			if (!base.Control.UseVisualStyleBackColor)
			{
				bool flag = false;
				bool flag2 = up && base.IsHighContrastHighlighted();
				Color color = flag2 ? SystemColors.Highlight : base.Control.BackColor;
				if (color.A == 255 && e.HDC != IntPtr.Zero && DisplayInformation.BitsPerPixel > 8)
				{
					NativeMethods.RECT rect = new NativeMethods.RECT(bounds.X, bounds.Y, bounds.Right, bounds.Bottom);
					SafeNativeMethods.FillRect(new HandleRef(e, e.HDC), ref rect, new HandleRef(this, flag2 ? SafeNativeMethods.GetSysColorBrush(ColorTranslator.ToOle(color) & 255) : base.Control.BackColorBrush));
					flag = true;
				}
				if (!flag && color.A > 0)
				{
					if (color.A == 255)
					{
						color = e.Graphics.GetNearestColor(color);
					}
					using (Brush brush = new SolidBrush(color))
					{
						e.Graphics.FillRectangle(brush, bounds);
						this.IsFilledWithHighlightColor = (color.ToArgb() == SystemColors.Highlight.ToArgb());
					}
				}
			}
			if (base.Control.BackgroundImage != null && !DisplayInformation.HighContrast)
			{
				ControlPaint.DrawBackgroundImage(e.Graphics, base.Control.BackgroundImage, Color.Transparent, base.Control.BackgroundImageLayout, base.Control.ClientRectangle, bounds, base.Control.DisplayRectangle.Location, base.Control.RightToLeft);
			}
		}

		// Token: 0x06004FC3 RID: 20419 RVA: 0x0014A6B8 File Offset: 0x001488B8
		private void PaintWorker(PaintEventArgs e, bool up, CheckState state)
		{
			up = (up && state == CheckState.Unchecked);
			this.IsFilledWithHighlightColor = false;
			ButtonBaseAdapter.ColorData colorData = base.PaintRender(e.Graphics).Calculate();
			ButtonBaseAdapter.LayoutData layoutData;
			if (Application.RenderWithVisualStyles)
			{
				layoutData = this.PaintLayout(e, true).Layout();
			}
			else
			{
				layoutData = this.PaintLayout(e, up).Layout();
			}
			Graphics graphics = e.Graphics;
			Button button = base.Control as Button;
			if (Application.RenderWithVisualStyles)
			{
				this.PaintThemedButtonBackground(e, base.Control.ClientRectangle, up);
			}
			else
			{
				Brush brush = null;
				if (state == CheckState.Indeterminate)
				{
					brush = ButtonBaseAdapter.CreateDitherBrush(colorData.highlight, colorData.buttonFace);
				}
				try
				{
					Rectangle clientRectangle = base.Control.ClientRectangle;
					if (up)
					{
						clientRectangle.Inflate(-2, -2);
					}
					else
					{
						clientRectangle.Inflate(-1, -1);
					}
					base.PaintButtonBackground(e, clientRectangle, brush);
				}
				finally
				{
					if (brush != null)
					{
						brush.Dispose();
						brush = null;
					}
				}
			}
			base.PaintImage(e, layoutData);
			if (Application.RenderWithVisualStyles)
			{
				layoutData.focus.Inflate(1, 1);
			}
			if (up & base.IsHighContrastHighlighted2())
			{
				Color highlightText = SystemColors.HighlightText;
				base.PaintField(e, layoutData, colorData, highlightText, false);
				if (base.Control.Focused && base.Control.ShowFocusCues)
				{
					ControlPaint.DrawHighContrastFocusRectangle(graphics, layoutData.focus, highlightText);
				}
			}
			else if (up & base.IsHighContrastHighlighted())
			{
				base.PaintField(e, layoutData, colorData, SystemColors.HighlightText, true);
			}
			else
			{
				base.PaintField(e, layoutData, colorData, colorData.windowText, true);
			}
			if (!Application.RenderWithVisualStyles)
			{
				Rectangle clientRectangle2 = base.Control.ClientRectangle;
				if (base.Control.IsDefault)
				{
					clientRectangle2.Inflate(-1, -1);
				}
				ButtonBaseAdapter.DrawDefaultBorder(graphics, clientRectangle2, colorData.windowFrame, base.Control.IsDefault);
				if (up)
				{
					base.Draw3DBorder(graphics, clientRectangle2, colorData, up);
					return;
				}
				ControlPaint.DrawBorder(graphics, clientRectangle2, colorData.buttonShadow, ButtonBorderStyle.Solid);
			}
		}

		// Token: 0x06004FC4 RID: 20420 RVA: 0x0014A89C File Offset: 0x00148A9C
		protected override ButtonBaseAdapter.LayoutOptions Layout(PaintEventArgs e)
		{
			return this.PaintLayout(e, false);
		}

		// Token: 0x06004FC5 RID: 20421 RVA: 0x0014A8B4 File Offset: 0x00148AB4
		private ButtonBaseAdapter.LayoutOptions PaintLayout(PaintEventArgs e, bool up)
		{
			ButtonBaseAdapter.LayoutOptions layoutOptions = this.CommonLayout();
			layoutOptions.textOffset = !up;
			layoutOptions.everettButtonCompat = !Application.RenderWithVisualStyles;
			return layoutOptions;
		}

		// Token: 0x04003464 RID: 13412
		private const int borderWidth = 2;
	}
}
