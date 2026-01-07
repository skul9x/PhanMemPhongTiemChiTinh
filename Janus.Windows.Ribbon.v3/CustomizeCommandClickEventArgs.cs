using System;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000B3 RID: 179
	public class CustomizeCommandClickEventArgs : EventArgs
	{
		// Token: 0x06000E93 RID: 3731 RVA: 0x00062767 File Offset: 0x00060967
		public CustomizeCommandClickEventArgs(CustomizeCommandButton button)
		{
			this.a = button;
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000E94 RID: 3732 RVA: 0x0006277D File Offset: 0x0006097D
		public CustomizeCommandButton CustomizeCommandButton
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000E95 RID: 3733 RVA: 0x00062785 File Offset: 0x00060985
		// (set) Token: 0x06000E96 RID: 3734 RVA: 0x0006278D File Offset: 0x0006098D
		public bool DoDefaultAction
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

		// Token: 0x04000740 RID: 1856
		private CustomizeCommandButton a;

		// Token: 0x04000741 RID: 1857
		private bool a = true;
	}
}
