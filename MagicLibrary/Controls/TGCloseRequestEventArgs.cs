using System;

namespace Crownwood.Magic.Controls
{
	// Token: 0x02000020 RID: 32
	public class TGCloseRequestEventArgs
	{
		// Token: 0x06000107 RID: 263 RVA: 0x00005E80 File Offset: 0x00004E80
		public TGCloseRequestEventArgs(TabGroupLeaf tgl, TabControl tc, TabPage tp)
		{
			this._tgl = tgl;
			this._tc = tc;
			this._tp = tp;
			this._cancel = false;
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00005EA4 File Offset: 0x00004EA4
		public TabGroupLeaf Leaf
		{
			get
			{
				return this._tgl;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00005EBC File Offset: 0x00004EBC
		public TabControl TabControl
		{
			get
			{
				return this._tc;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00005ED4 File Offset: 0x00004ED4
		public TabPage TabPage
		{
			get
			{
				return this._tp;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00005EEC File Offset: 0x00004EEC
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00005F03 File Offset: 0x00004F03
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

		// Token: 0x04000036 RID: 54
		protected TabGroupLeaf _tgl;

		// Token: 0x04000037 RID: 55
		protected TabControl _tc;

		// Token: 0x04000038 RID: 56
		protected TabPage _tp;

		// Token: 0x04000039 RID: 57
		protected bool _cancel;
	}
}
