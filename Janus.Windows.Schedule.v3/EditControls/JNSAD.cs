using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Schedule.EditControls
{
	// Token: 0x020000DB RID: 219
	[ToolboxItem(false)]
	internal class JNSAD : Control
	{
		// Token: 0x06000EC5 RID: 3781 RVA: 0x0006C577 File Offset: 0x0006A777
		public JNSAD()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x0006C58B File Offset: 0x0006A78B
		public ScheduleFilterCondition a()
		{
			return this.a;
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x0006C593 File Offset: 0x0006A793
		public void a(ScheduleFilterCondition A_1)
		{
			this.a = A_1;
			base.Invalidate();
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x0006C5A2 File Offset: 0x0006A7A2
		public ScheduleFilterCondition b()
		{
			return this.b;
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x0006C5AA File Offset: 0x0006A7AA
		public void b(ScheduleFilterCondition A_1)
		{
			this.b = A_1;
			base.Invalidate();
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x0006C5BC File Offset: 0x0006A7BC
		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			Brush brush = new SolidBrush(this.BackColor);
			e.Graphics.FillRectangle(brush, base.ClientRectangle);
			brush.Dispose();
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Inflate(-4, 0);
			JNSW.a(e.Graphics, SystemPens.ControlDark, clientRectangle);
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
					brush.Dispose();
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

		// Token: 0x04000728 RID: 1832
		private ScheduleFilterCondition a;

		// Token: 0x04000729 RID: 1833
		private ScheduleFilterCondition b;
	}
}
