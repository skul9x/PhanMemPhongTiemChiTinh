using System;
using System.Drawing;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200006A RID: 106
	public class PanelDragDropEventArgs : EventArgs
	{
		// Token: 0x06001031 RID: 4145 RVA: 0x00062970 File Offset: 0x00060B70
		internal PanelDragDropEventArgs(UIPanelBase panel, PanelDockState dockState, PanelDockStyle dockStyle, UIPanelBase parent, PanelGroupStyle groupStyle, PanelDropAction dropAction, Size size)
		{
			this.a = true;
			this.a = dockState;
			this.a = dockStyle;
			this.a = parent;
			this.b = panel;
			this.a = groupStyle;
			this.a = dropAction;
			this.a = size;
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06001032 RID: 4146 RVA: 0x000629BF File Offset: 0x00060BBF
		// (set) Token: 0x06001033 RID: 4147 RVA: 0x000629C7 File Offset: 0x00060BC7
		public bool CanDrop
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

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06001034 RID: 4148 RVA: 0x000629D0 File Offset: 0x00060BD0
		// (set) Token: 0x06001035 RID: 4149 RVA: 0x000629D8 File Offset: 0x00060BD8
		public PanelGroupStyle GroupStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != PanelDropAction.CreateGroup)
				{
					throw new InvalidOperationException(global::a.a("ᒰᓛᓘᓞᓙᒼᓝᓢᓕᓎᒉᓌᓊᓗᒉᓋᓎᒉᓌᓑᓊᓗᓐᓎᓍᒉᓘᓗᓕᓢᒉᓠᓑᓎᓗᒉᒭᓛᓘᓙᒪᓌᓝᓒᓘᓗᒉᓒᓜᒉᒬᓛᓎᓊᓝᓎᒰᓛᓘᓞᓙᒗ"));
				}
				this.a = value;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06001036 RID: 4150 RVA: 0x000629F9 File Offset: 0x00060BF9
		public PanelDockState DockState
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x00062A01 File Offset: 0x00060C01
		public PanelDockStyle DockStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x00062A09 File Offset: 0x00060C09
		public UIPanelBase ParentPanel
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06001039 RID: 4153 RVA: 0x00062A11 File Offset: 0x00060C11
		// (set) Token: 0x0600103A RID: 4154 RVA: 0x00062A19 File Offset: 0x00060C19
		public Size Size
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

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x00062A22 File Offset: 0x00060C22
		public UIPanelBase Panel
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x00062A2A File Offset: 0x00060C2A
		public PanelDropAction DropAction
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x040005FF RID: 1535
		private bool a;

		// Token: 0x04000600 RID: 1536
		private PanelDockState a;

		// Token: 0x04000601 RID: 1537
		private PanelDockStyle a;

		// Token: 0x04000602 RID: 1538
		private UIPanelBase a;

		// Token: 0x04000603 RID: 1539
		private UIPanelBase b;

		// Token: 0x04000604 RID: 1540
		private PanelGroupStyle a;

		// Token: 0x04000605 RID: 1541
		private PanelDropAction a;

		// Token: 0x04000606 RID: 1542
		private Size a;
	}
}
