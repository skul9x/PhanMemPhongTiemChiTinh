using System;
using System.Xml;

namespace Crownwood.Magic.Controls
{
	// Token: 0x02000022 RID: 34
	public class TGPageLoadingEventArgs
	{
		// Token: 0x0600010F RID: 271 RVA: 0x00005F37 File Offset: 0x00004F37
		public TGPageLoadingEventArgs(TabPage tp, XmlTextReader xmlIn)
		{
			this._tp = tp;
			this._xmlIn = xmlIn;
			this._cancel = false;
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00005F54 File Offset: 0x00004F54
		public TabPage TabPage
		{
			get
			{
				return this._tp;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00005F6C File Offset: 0x00004F6C
		public XmlTextReader XmlIn
		{
			get
			{
				return this._xmlIn;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00005F84 File Offset: 0x00004F84
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00005F9B File Offset: 0x00004F9B
		public bool Cancel
		{
			get
			{
				return this._cancel;
			}
			set
			{
				this._cancel = value;
			}
		}

		// Token: 0x0400003B RID: 59
		protected TabPage _tp;

		// Token: 0x0400003C RID: 60
		protected XmlTextReader _xmlIn;

		// Token: 0x0400003D RID: 61
		protected bool _cancel;
	}
}
