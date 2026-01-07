using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000041 RID: 65
	public class ComboDropDownHideEventArgs : EventArgs
	{
		// Token: 0x06000CA5 RID: 3237 RVA: 0x0005A1B6 File Offset: 0x000583B6
		internal ComboDropDownHideEventArgs(bool valueSelected)
		{
			this.a = valueSelected;
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x0005A1C5 File Offset: 0x000583C5
		public bool ValueSelected
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000460 RID: 1120
		private readonly bool a;
	}
}
