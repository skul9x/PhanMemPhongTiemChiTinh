using System;
using System.Drawing;
using System.Windows.Forms;
using Crownwood.Magic.Collections;
using Crownwood.Magic.Common;

namespace Crownwood.Magic.Controls
{
	// Token: 0x02000036 RID: 54
	public class TargetManager
	{
		// Token: 0x06000263 RID: 611 RVA: 0x0000AB64 File Offset: 0x00009B64
		public TargetManager(TabbedGroups host, TabGroupLeaf leaf, TabControl source)
		{
			this._host = host;
			this._leaf = leaf;
			this._source = source;
			this._lastTarget = null;
			this._targets = new TargetCollection();
			for (TabGroupLeaf tabGroupLeaf = host.FirstLeaf(); tabGroupLeaf != null; tabGroupLeaf = host.NextLeaf(tabGroupLeaf))
			{
				this.CreateTargets(tabGroupLeaf);
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000ABBC File Offset: 0x00009BBC
		protected void CreateTargets(TabGroupLeaf leaf)
		{
			TabControl tabControl = leaf.GroupControl as TabControl;
			Rectangle rectangle = tabControl.RectangleToScreen(tabControl.ClientRectangle);
			if (leaf != this._leaf)
			{
				Rectangle hotRect = tabControl.RectangleToScreen(tabControl.TabsAreaRect);
				this._targets.Add(new Target(hotRect, rectangle, leaf, Target.TargetActions.Transfer));
			}
			if (leaf != this._leaf || (leaf == this._leaf && this._leaf.TabPages.Count > 1))
			{
				int num = rectangle.Width / 3;
				int num2 = rectangle.Height / 3;
				Rectangle rectangle2 = new Rectangle(rectangle.X, rectangle.Y, num, rectangle.Height);
				Rectangle rectangle3 = new Rectangle(rectangle.Right - num, rectangle.Y, num, rectangle.Height);
				Rectangle rectangle4 = new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, num2);
				Rectangle rectangle5 = new Rectangle(rectangle.X, rectangle.Bottom - num2, rectangle.Width, num2);
				TabGroupSequence tabGroupSequence = this._leaf.Parent as TabGroupSequence;
				if (tabGroupSequence.Count <= 1)
				{
					this._targets.Add(new Target(rectangle2, rectangle2, leaf, Target.TargetActions.GroupLeft));
					this._targets.Add(new Target(rectangle3, rectangle3, leaf, Target.TargetActions.GroupRight));
					this._targets.Add(new Target(rectangle4, rectangle4, leaf, Target.TargetActions.GroupTop));
					this._targets.Add(new Target(rectangle5, rectangle5, leaf, Target.TargetActions.GroupBottom));
				}
				else if (tabGroupSequence.Direction == Direction.Vertical)
				{
					this._targets.Add(new Target(rectangle4, rectangle4, leaf, Target.TargetActions.GroupTop));
					this._targets.Add(new Target(rectangle5, rectangle5, leaf, Target.TargetActions.GroupBottom));
				}
				else
				{
					this._targets.Add(new Target(rectangle2, rectangle2, leaf, Target.TargetActions.GroupLeft));
					this._targets.Add(new Target(rectangle3, rectangle3, leaf, Target.TargetActions.GroupRight));
				}
			}
			if (leaf != this._leaf)
			{
				this._targets.Add(new Target(rectangle, rectangle, leaf, Target.TargetActions.Transfer));
			}
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000ADC8 File Offset: 0x00009DC8
		public void MouseMove(Point mousePos)
		{
			Target target = this._targets.Contains(mousePos);
			if (target != null)
			{
				this._source.Cursor = TargetManager._validCursor;
			}
			else
			{
				this._source.Cursor = TargetManager._invalidCursor;
			}
			if (target != this._lastTarget)
			{
				if (this._lastTarget != null)
				{
					DrawHelper.DrawDragRectangle(this._lastTarget.DrawRect, 4);
				}
				if (target != null)
				{
					DrawHelper.DrawDragRectangle(target.DrawRect, 4);
				}
				this._lastTarget = target;
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000AE40 File Offset: 0x00009E40
		public void Exit()
		{
			this.Quit();
			if (this._lastTarget != null)
			{
				switch (this._lastTarget.Action)
				{
				case Target.TargetActions.Transfer:
					this._leaf.MovePageToLeaf(this._lastTarget.Leaf);
					break;
				case Target.TargetActions.GroupLeft:
					this._lastTarget.Leaf.NewHorizontalGroup(this._leaf, true);
					break;
				case Target.TargetActions.GroupRight:
					this._lastTarget.Leaf.NewHorizontalGroup(this._leaf, false);
					break;
				case Target.TargetActions.GroupTop:
					this._lastTarget.Leaf.NewVerticalGroup(this._leaf, true);
					break;
				case Target.TargetActions.GroupBottom:
					this._lastTarget.Leaf.NewVerticalGroup(this._leaf, false);
					break;
				}
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000AF02 File Offset: 0x00009F02
		public void Quit()
		{
			if (this._lastTarget != null)
			{
				DrawHelper.DrawDragRectangle(this._lastTarget.DrawRect, 4);
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000AF1D File Offset: 0x00009F1D
		public static void DrawDragRectangle(Rectangle rect)
		{
			DrawHelper.DrawDragRectangle(rect, 4);
		}

		// Token: 0x040000AE RID: 174
		protected const int _rectWidth = 4;

		// Token: 0x040000AF RID: 175
		protected static Cursor _validCursor = ResourceHelper.LoadCursor(Type.GetType("Crownwood.Magic.Controls.TabbedGroups"), "Crownwood.Magic.Resources.TabbedValid.cur");

		// Token: 0x040000B0 RID: 176
		protected static Cursor _invalidCursor = ResourceHelper.LoadCursor(Type.GetType("Crownwood.Magic.Controls.TabbedGroups"), "Crownwood.Magic.Resources.TabbedInvalid.cur");

		// Token: 0x040000B1 RID: 177
		protected TabbedGroups _host;

		// Token: 0x040000B2 RID: 178
		protected TabGroupLeaf _leaf;

		// Token: 0x040000B3 RID: 179
		protected TabControl _source;

		// Token: 0x040000B4 RID: 180
		protected Target _lastTarget;

		// Token: 0x040000B5 RID: 181
		protected TargetCollection _targets;
	}
}
