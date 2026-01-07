using System;
using System.Windows.Forms;

namespace Janus.Windows.Common
{
	// Token: 0x02000037 RID: 55
	public class ToolTipPopUpEventArgs : EventArgs
	{
		// Token: 0x0600029F RID: 671 RVA: 0x0001C714 File Offset: 0x0001B714
		internal ToolTipPopUpEventArgs(Control control, SuperTipSettings settings)
		{
			this.a = control;
			this.a = settings;
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0001C72A File Offset: 0x0001B72A
		public Control AssociatedControl
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0001C732 File Offset: 0x0001B732
		public SuperTipSettings ToolTipSettings
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0001C73A File Offset: 0x0001B73A
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x0001C742 File Offset: 0x0001B742
		public bool Cancel
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x040002B1 RID: 689
		private Control a;

		// Token: 0x040002B2 RID: 690
		private SuperTipSettings a;

		// Token: 0x040002B3 RID: 691
		private bool a;
	}
}
