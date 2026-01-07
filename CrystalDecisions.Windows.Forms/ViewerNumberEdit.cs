using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000033 RID: 51
	[ToolboxItem(false)]
	public class ViewerNumberEdit : TextBox
	{
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002DA RID: 730 RVA: 0x00011BAC File Offset: 0x00010BAC
		// (set) Token: 0x060002DB RID: 731 RVA: 0x00011BC4 File Offset: 0x00010BC4
		[DefaultValue(true)]
		public bool AllowDecimal
		{
			get
			{
				return this.fAllowDecimal;
			}
			set
			{
				this.fAllowDecimal = value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002DC RID: 732 RVA: 0x00011BD0 File Offset: 0x00010BD0
		// (set) Token: 0x060002DD RID: 733 RVA: 0x00011BE8 File Offset: 0x00010BE8
		[DefaultValue(true)]
		public bool AllowNegative
		{
			get
			{
				return this.fAllowNegative;
			}
			set
			{
				this.fAllowNegative = value;
			}
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00011BF4 File Offset: 0x00010BF4
		protected override void OnKeyDown(KeyEventArgs e)
		{
			bool flag = false;
			Keys keyCode = e.KeyCode;
			if ((keyCode >= Keys.NumPad0 && keyCode <= Keys.NumPad9) || (keyCode >= Keys.D0 && keyCode <= Keys.D9))
			{
				flag = true;
			}
			if (keyCode == Keys.Decimal && this.fAllowDecimal)
			{
				flag = true;
			}
			if (keyCode == Keys.Subtract && this.fAllowNegative)
			{
				flag = true;
			}
			if (keyCode == Keys.Back)
			{
				flag = true;
			}
			if (keyCode == Keys.Right)
			{
				flag = true;
			}
			if (keyCode == Keys.Left)
			{
				flag = true;
			}
			if (keyCode == Keys.Delete)
			{
				flag = true;
			}
			if (flag)
			{
				e.Handled = false;
				base.OnKeyDown(e);
			}
			else
			{
				e.Handled = true;
			}
		}

		// Token: 0x040001D8 RID: 472
		private bool fAllowNegative = false;

		// Token: 0x040001D9 RID: 473
		private bool fAllowDecimal = false;
	}
}
