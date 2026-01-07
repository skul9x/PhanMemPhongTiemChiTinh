using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000135 RID: 309
	public class GroupsChangingEventArgs : EventArgs
	{
		// Token: 0x06001912 RID: 6418 RVA: 0x0009A421 File Offset: 0x00098621
		internal GroupsChangingEventArgs(GridEXGroup group, GridEXTable table, GroupChangeAction action, int proposedPosition)
		{
			this.a = group;
			this.a = table;
			this.a = action;
			this.a = proposedPosition;
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06001913 RID: 6419 RVA: 0x0009A446 File Offset: 0x00098646
		public GridEXGroup Group
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06001914 RID: 6420 RVA: 0x0009A44E File Offset: 0x0009864E
		public GroupChangeAction Action
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06001915 RID: 6421 RVA: 0x0009A456 File Offset: 0x00098656
		// (set) Token: 0x06001916 RID: 6422 RVA: 0x0009A45E File Offset: 0x0009865E
		public int ProposedPosition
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

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06001917 RID: 6423 RVA: 0x0009A467 File Offset: 0x00098667
		// (set) Token: 0x06001918 RID: 6424 RVA: 0x0009A46F File Offset: 0x0009866F
		public bool Cancel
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

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06001919 RID: 6425 RVA: 0x0009A478 File Offset: 0x00098678
		public GridEXTable Table
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000A40 RID: 2624
		private readonly GridEXGroup a;

		// Token: 0x04000A41 RID: 2625
		private readonly GroupChangeAction a;

		// Token: 0x04000A42 RID: 2626
		private int a;

		// Token: 0x04000A43 RID: 2627
		private bool a;

		// Token: 0x04000A44 RID: 2628
		private readonly GridEXTable a;
	}
}
