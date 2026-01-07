using System;
using System.Drawing;

namespace System.Windows.Forms.ButtonInternal
{
	// Token: 0x020004C4 RID: 1220
	internal class RadioButtonStandardAdapter : RadioButtonBaseAdapter
	{
		// Token: 0x0600500D RID: 20493 RVA: 0x0014C4FE File Offset: 0x0014A6FE
		internal RadioButtonStandardAdapter(ButtonBase control) : base(control)
		{
		}

		// Token: 0x0600500E RID: 20494 RVA: 0x0014CA5C File Offset: 0x0014AC5C
		internal override void PaintUp(PaintEventArgs e, CheckState state)
		{
			if (base.Control.Appearance == Appearance.Button)
			{
				this.ButtonAdapter.PaintUp(e, base.Control.Checked ? CheckState.Checked : CheckState.Unchecked);
				return;
			}
			ButtonBaseAdapter.ColorData colorData = base.PaintRender(e.Graphics).Calculate();
			ButtonBaseAdapter.LayoutData layout = this.Layout(e).Layout();
			base.PaintButtonBackground(e, base.Control.ClientRectangle, null);
			base.PaintImage(e, layout);
			base.DrawCheckBox(e, layout);
			base.AdjustFocusRectangle(layout);
			base.PaintField(e, layout, colorData, colorData.windowText, true);
		}

		// Token: 0x0600500F RID: 20495 RVA: 0x0014CAEE File Offset: 0x0014ACEE
		internal override void PaintDown(PaintEventArgs e, CheckState state)
		{
			if (base.Control.Appearance == Appearance.Button)
			{
				this.ButtonAdapter.PaintDown(e, base.Control.Checked ? CheckState.Checked : CheckState.Unchecked);
				return;
			}
			this.PaintUp(e, state);
		}

		// Token: 0x06005010 RID: 20496 RVA: 0x0014CB24 File Offset: 0x0014AD24
		internal override void PaintOver(PaintEventArgs e, CheckState state)
		{
			if (base.Control.Appearance == Appearance.Button)
			{
				this.ButtonAdapter.PaintOver(e, base.Control.Checked ? CheckState.Checked : CheckState.Unchecked);
				return;
			}
			this.PaintUp(e, state);
		}

		// Token: 0x17001381 RID: 4993
		// (get) Token: 0x06005011 RID: 20497 RVA: 0x0014BC3C File Offset: 0x00149E3C
		private new ButtonStandardAdapter ButtonAdapter
		{
			get
			{
				return (ButtonStandardAdapter)base.ButtonAdapter;
			}
		}

		// Token: 0x06005012 RID: 20498 RVA: 0x0014CB5A File Offset: 0x0014AD5A
		protected override ButtonBaseAdapter CreateButtonAdapter()
		{
			return new ButtonStandardAdapter(base.Control);
		}

		// Token: 0x06005013 RID: 20499 RVA: 0x0014CB68 File Offset: 0x0014AD68
		protected override ButtonBaseAdapter.LayoutOptions Layout(PaintEventArgs e)
		{
			ButtonBaseAdapter.LayoutOptions layoutOptions = this.CommonLayout();
			layoutOptions.hintTextUp = false;
			layoutOptions.everettButtonCompat = !Application.RenderWithVisualStyles;
			if (Application.RenderWithVisualStyles)
			{
				ButtonBase control = base.Control;
				using (Graphics graphics = WindowsFormsUtils.CreateMeasurementGraphics())
				{
					layoutOptions.checkSize = RadioButtonRenderer.GetGlyphSize(graphics, RadioButtonRenderer.ConvertFromButtonState(base.GetState(), control.MouseIsOver), control.HandleInternal).Width;
					return layoutOptions;
				}
			}
			layoutOptions.checkSize = (int)((double)layoutOptions.checkSize * base.GetDpiScaleRatio(e.Graphics));
			return layoutOptions;
		}
	}
}
