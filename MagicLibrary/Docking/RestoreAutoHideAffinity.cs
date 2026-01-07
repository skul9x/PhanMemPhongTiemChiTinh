using System;
using System.Xml;
using Crownwood.Magic.Collections;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000069 RID: 105
	public class RestoreAutoHideAffinity : RestoreAutoHideState
	{
		// Token: 0x060005BB RID: 1467 RVA: 0x0001BC11 File Offset: 0x0001AC11
		public RestoreAutoHideAffinity()
		{
			this._next = new StringCollection();
			this._previous = new StringCollection();
			this._nextAll = new StringCollection();
			this._previousAll = new StringCollection();
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0001BC45 File Offset: 0x0001AC45
		public RestoreAutoHideAffinity(Restore child, State state, Content content, StringCollection next, StringCollection previous, StringCollection nextAll, StringCollection previousAll) : base(child, state, content)
		{
			this._next = next;
			this._previous = previous;
			this._nextAll = nextAll;
			this._previousAll = previousAll;
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0001BC70 File Offset: 0x0001AC70
		public override void PerformRestore(DockingManager dm)
		{
			AutoHidePanel autoHidePanel = dm.AutoHidePanelForState(this._state);
			autoHidePanel.AddContent(this._content, this._next, this._previous, this._nextAll, this._previousAll);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0001BCB0 File Offset: 0x0001ACB0
		public override void SaveInternalToXml(XmlTextWriter xmlOut)
		{
			base.SaveInternalToXml(xmlOut);
			this._next.SaveToXml("Next", xmlOut);
			this._previous.SaveToXml("Previous", xmlOut);
			this._nextAll.SaveToXml("NextAll", xmlOut);
			this._previousAll.SaveToXml("PreviousAll", xmlOut);
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0001BD08 File Offset: 0x0001AD08
		public override void LoadInternalFromXml(XmlTextReader xmlIn, int formatVersion)
		{
			base.LoadInternalFromXml(xmlIn, formatVersion);
			this._next.LoadFromXml("Next", xmlIn);
			this._previous.LoadFromXml("Previous", xmlIn);
			this._nextAll.LoadFromXml("NextAll", xmlIn);
			this._previousAll.LoadFromXml("PreviousAll", xmlIn);
		}

		// Token: 0x04000234 RID: 564
		protected StringCollection _next;

		// Token: 0x04000235 RID: 565
		protected StringCollection _previous;

		// Token: 0x04000236 RID: 566
		protected StringCollection _nextAll;

		// Token: 0x04000237 RID: 567
		protected StringCollection _previousAll;
	}
}
