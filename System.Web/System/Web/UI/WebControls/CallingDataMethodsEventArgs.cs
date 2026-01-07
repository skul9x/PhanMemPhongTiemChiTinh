using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200047C RID: 1148
	public class CallingDataMethodsEventArgs : EventArgs
	{
		// Token: 0x170010A3 RID: 4259
		// (get) Token: 0x06003908 RID: 14600 RVA: 0x000B9A46 File Offset: 0x000B7C46
		// (set) Token: 0x06003909 RID: 14601 RVA: 0x000B9A4E File Offset: 0x000B7C4E
		public Type DataMethodsType { get; set; }

		// Token: 0x170010A4 RID: 4260
		// (get) Token: 0x0600390A RID: 14602 RVA: 0x000B9A57 File Offset: 0x000B7C57
		// (set) Token: 0x0600390B RID: 14603 RVA: 0x000B9A5F File Offset: 0x000B7C5F
		public object DataMethodsObject { get; set; }
	}
}
