using System;
using System.Drawing;

namespace Crownwood.Magic.Controls
{
	// Token: 0x02000034 RID: 52
	public class Target
	{
		// Token: 0x0600025D RID: 605 RVA: 0x0000AAA8 File Offset: 0x00009AA8
		public Target(Rectangle hotRect, Rectangle drawRect, TabGroupLeaf leaf, Target.TargetActions action)
		{
			this._hotRect = hotRect;
			this._drawRect = drawRect;
			this._leaf = leaf;
			this._action = action;
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600025E RID: 606 RVA: 0x0000AAD0 File Offset: 0x00009AD0
		public Rectangle HotRect
		{
			get
			{
				return this._hotRect;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0000AAE8 File Offset: 0x00009AE8
		public Rectangle DrawRect
		{
			get
			{
				return this._drawRect;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0000AB00 File Offset: 0x00009B00
		public TabGroupLeaf Leaf
		{
			get
			{
				return this._leaf;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000261 RID: 609 RVA: 0x0000AB18 File Offset: 0x00009B18
		public Target.TargetActions Action
		{
			get
			{
				return this._action;
			}
		}

		// Token: 0x040000A4 RID: 164
		protected Rectangle _hotRect;

		// Token: 0x040000A5 RID: 165
		protected Rectangle _drawRect;

		// Token: 0x040000A6 RID: 166
		protected TabGroupLeaf _leaf;

		// Token: 0x040000A7 RID: 167
		protected Target.TargetActions _action;

		// Token: 0x02000035 RID: 53
		public enum TargetActions
		{
			// Token: 0x040000A9 RID: 169
			Transfer,
			// Token: 0x040000AA RID: 170
			GroupLeft,
			// Token: 0x040000AB RID: 171
			GroupRight,
			// Token: 0x040000AC RID: 172
			GroupTop,
			// Token: 0x040000AD RID: 173
			GroupBottom
		}
	}
}
