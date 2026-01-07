using System;
using System.Xml;

namespace Crownwood.Magic.Controls
{
	// Token: 0x02000023 RID: 35
	public class TGPageSavingEventArgs
	{
		// Token: 0x06000114 RID: 276 RVA: 0x00005FA4 File Offset: 0x00004FA4
		public TGPageSavingEventArgs(TabPage tp, XmlTextWriter xmlOut)
		{
			this._tp = tp;
			this._xmlOut = xmlOut;
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00005FBC File Offset: 0x00004FBC
		public TabPage TabPage
		{
			get
			{
				return this._tp;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00005FD4 File Offset: 0x00004FD4
		public XmlTextWriter XmlOut
		{
			get
			{
				return this._xmlOut;
			}
		}

		// Token: 0x0400003E RID: 62
		protected TabPage _tp;

		// Token: 0x0400003F RID: 63
		protected XmlTextWriter _xmlOut;
	}
}
