using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x02000096 RID: 150
	[ToolboxItem(false)]
	internal class JNSAR : Control
	{
		// Token: 0x06000B19 RID: 2841 RVA: 0x0004462F File Offset: 0x0004282F
		public JNSAR()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00044643 File Offset: 0x00042843
		public TimeLineFilterCondition a()
		{
			return this.a;
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0004464B File Offset: 0x0004284B
		public void a(TimeLineFilterCondition A_1)
		{
			this.a = A_1;
			base.Invalidate();
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0004465A File Offset: 0x0004285A
		public TimeLineFilterCondition b()
		{
			return this.b;
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x00044662 File Offset: 0x00042862
		public void b(TimeLineFilterCondition A_1)
		{
			this.b = A_1;
			base.Invalidate();
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x00044674 File Offset: 0x00042874
		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			Brush brush = new SolidBrush(this.BackColor);
			e.Graphics.FillRectangle(brush, base.ClientRectangle);
			brush.Dispose();
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Inflate(-4, 0);
			JNSAP.a(e.Graphics, SystemPens.ControlDark, clientRectangle);
			clientRectangle.Inflate(-4, -4);
			brush = null;
			if (this.a != null)
			{
				string text = this.a.ToString();
				if (this.b == null)
				{
					StringFormat stringFormat = new StringFormat();
					stringFormat.LineAlignment = StringAlignment.Center;
					stringFormat.Alignment = StringAlignment.Center;
					e.Graphics.DrawString(text, this.Font, brush, clientRectangle, stringFormat);
					return;
				}
				RectangleF rectangleF = new RectangleF((float)clientRectangle.Left, (float)clientRectangle.Top, (float)clientRectangle.Width, (float)clientRectangle.Height);
				StringFormat stringFormat2 = new StringFormat();
				brush = new SolidBrush(this.ForeColor);
				e.Graphics.DrawString(this.a.ToString(), this.Font, brush, rectangleF, stringFormat2);
				brush.Dispose();
				if (this.b != this.a)
				{
					bool flag = false;
					string text2 = this.a.a(this.b, ref flag);
					string text3 = this.b.ToString();
					stringFormat2.SetMeasurableCharacterRanges(new CharacterRange[]
					{
						new CharacterRange(text2.Length, text3.Length)
					});
					Region[] array = e.Graphics.MeasureCharacterRanges(text, this.Font, rectangleF, stringFormat2);
					stringFormat2.Dispose();
					e.Graphics.FillRegion(SystemBrushes.Highlight, array[0]);
					e.Graphics.Clip = array[0];
					e.Graphics.DrawString(text, this.Font, SystemBrushes.HighlightText, rectangleF, stringFormat2);
					e.Graphics.Clip = new Region();
					return;
				}
			}
			else
			{
				StringFormat stringFormat3 = new StringFormat();
				stringFormat3.LineAlignment = StringAlignment.Center;
				stringFormat3.Alignment = StringAlignment.Center;
				string text = global::a.a("ᒬᓕᓒᓌᓔᒉᓒᓗᒉᓝᓑᓎᒉᒪᓍᓍᒉᒬᓘᓗᓍᓒᓝᓒᓘᓗᒉᓋᓞᓝᓝᓘᓗᒉᓝᓘᒉᓌᓛᓎᓊᓝᓎᒉᓊᒉᓗᓎᓠᒉᓏᓒᓕᓝᓎᓛᒉᓌᓘᓗᓍᓒᓝᓒᓘᓗ");
				brush = new SolidBrush(this.ForeColor);
				e.Graphics.DrawString(text, this.Font, brush, clientRectangle, stringFormat3);
				brush.Dispose();
			}
		}

		// Token: 0x04000528 RID: 1320
		private TimeLineFilterCondition a;

		// Token: 0x04000529 RID: 1321
		private TimeLineFilterCondition b;
	}
}
