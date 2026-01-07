using System;

namespace Janus.Windows.EditControls
{
	// Token: 0x02000116 RID: 278
	internal class JNSAJ : EventArgs
	{
		// Token: 0x06001BA6 RID: 7078 RVA: 0x000B09AC File Offset: 0x000AEBAC
		internal JNSAJ(bool valueSelected)
		{
			this.a = valueSelected;
		}

		// Token: 0x06001BA7 RID: 7079 RVA: 0x000B09BB File Offset: 0x000AEBBB
		public bool a()
		{
			return this.a;
		}

		// Token: 0x04000B78 RID: 2936
		private readonly bool a;
	}
}
