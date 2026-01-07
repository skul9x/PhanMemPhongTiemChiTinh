using System;
using Crownwood.Magic.Menus;

namespace Crownwood.Magic.Controls
{
	// Token: 0x02000021 RID: 33
	public class TGContextMenuEventArgs : TGCloseRequestEventArgs
	{
		// Token: 0x0600010D RID: 269 RVA: 0x00005F0C File Offset: 0x00004F0C
		public TGContextMenuEventArgs(TabGroupLeaf tgl, TabControl tc, TabPage tp, PopupMenu contextMenu) : base(tgl, tc, tp)
		{
			this._contextMenu = contextMenu;
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00005F20 File Offset: 0x00004F20
		public PopupMenu ContextMenu
		{
			get
			{
				return this._contextMenu;
			}
		}

		// Token: 0x0400003A RID: 58
		protected PopupMenu _contextMenu;
	}
}
