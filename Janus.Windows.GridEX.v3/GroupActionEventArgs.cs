using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000139 RID: 313
	public class GroupActionEventArgs : EventArgs
	{
		// Token: 0x0600191E RID: 6430 RVA: 0x0009A4AE File Offset: 0x000986AE
		internal GroupActionEventArgs(GridEXGroup group)
		{
			this.a = group;
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x0600191F RID: 6431 RVA: 0x0009A4BD File Offset: 0x000986BD
		public GridEXGroup Group
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000A4C RID: 2636
		private readonly GridEXGroup a;
	}
}
