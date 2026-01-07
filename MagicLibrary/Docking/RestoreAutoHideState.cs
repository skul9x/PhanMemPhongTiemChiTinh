using System;
using Crownwood.Magic.Collections;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000068 RID: 104
	public class RestoreAutoHideState : RestoreContentState
	{
		// Token: 0x060005B7 RID: 1463 RVA: 0x0001BBC5 File Offset: 0x0001ABC5
		public RestoreAutoHideState()
		{
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0001BBCD File Offset: 0x0001ABCD
		public RestoreAutoHideState(State state, Content content) : base(state, content)
		{
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0001BBD7 File Offset: 0x0001ABD7
		public RestoreAutoHideState(Restore child, State state, Content content) : base(child, state, content)
		{
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0001BBE4 File Offset: 0x0001ABE4
		public override void PerformRestore(DockingManager dm)
		{
			dm.AutoHideContents(new ContentCollection
			{
				this._content
			}, this._state);
		}
	}
}
