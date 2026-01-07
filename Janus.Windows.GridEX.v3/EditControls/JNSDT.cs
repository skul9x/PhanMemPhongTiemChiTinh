using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x020001C5 RID: 453
	[ToolboxItem(false)]
	internal class JNSDT : Control
	{
		// Token: 0x06001C92 RID: 7314 RVA: 0x000AABAF File Offset: 0x000A8DAF
		public JNSDT()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x000AABC3 File Offset: 0x000A8DC3
		public GridEXFilterCondition a()
		{
			return this.a;
		}

		// Token: 0x06001C94 RID: 7316 RVA: 0x000AABCB File Offset: 0x000A8DCB
		public void a(GridEXFilterCondition A_1)
		{
			this.a = A_1;
			base.Invalidate();
		}

		// Token: 0x06001C95 RID: 7317 RVA: 0x000AABDA File Offset: 0x000A8DDA
		public GridEXFilterCondition b()
		{
			return this.b;
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x000AABE2 File Offset: 0x000A8DE2
		public void b(GridEXFilterCondition A_1)
		{
			this.b = A_1;
			base.Invalidate();
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x000AABF4 File Offset: 0x000A8DF4
		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			Brush brush = new SolidBrush(this.BackColor);
			e.Graphics.FillRectangle(brush, base.ClientRectangle);
			brush.Dispose();
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Inflate(-4, 0);
			JNSDI.a(e.Graphics, SystemPens.ControlDark, clientRectangle);
			clientRectangle.Inflate(-4, -4);
			JNSCC jnscc = new JNSCC(true);
			jnscc.b(true);
			if (this.a != null)
			{
				string a_ = this.a.ToString();
				jnscc.a(e.Graphics, a_, clientRectangle, this.Font, this.ForeColor);
			}
			else
			{
				jnscc.a(StringAlignment.Center);
				string a_ = global::a.a("ᒬᓕᓒᓌᓔᒉᓒᓗᒉᓝᓑᓎᒉᒪᓍᓍᒉᒬᓘᓗᓍᓒᓝᓒᓘᓗᒉᓋᓞᓝᓝᓘᓗᒉᓝᓘᒉᓌᓛᓎᓊᓝᓎᒉᓊᒉᓗᓎᓠᒉᓏᓒᓕᓝᓎᓛᒉᓌᓘᓗᓍᓒᓝᓒᓘᓗ");
				jnscc.a(e.Graphics, a_, clientRectangle, this.Font, this.ForeColor);
			}
			jnscc.c();
		}

		// Token: 0x04000C80 RID: 3200
		private GridEXFilterCondition a;

		// Token: 0x04000C81 RID: 3201
		private GridEXFilterCondition b;
	}
}
