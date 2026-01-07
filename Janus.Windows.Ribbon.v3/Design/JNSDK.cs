using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design.Behavior;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x020000AB RID: 171
	internal class JNSDK : Behavior
	{
		// Token: 0x06000E70 RID: 3696 RVA: 0x00061D66 File Offset: 0x0005FF66
		internal JNSDK(CommandBase command, JNSAE owner, RibbonDesigner designer, BehaviorService behaviorService)
		{
			this.a = command;
			this.a = owner;
			this.a = designer;
			this.a = behaviorService;
			this.a = Cursor.Position;
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x00061D96 File Offset: 0x0005FF96
		internal JNSDK(CommandBase command, JNSAE owner, StatusBarDesigner designer, BehaviorService behaviorService)
		{
			this.a = command;
			this.a = owner;
			this.a = designer;
			this.a = behaviorService;
			this.a = Cursor.Position;
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x00061DC8 File Offset: 0x0005FFC8
		public override bool OnMouseDown(Glyph g, MouseButtons button, Point mouseLoc)
		{
			this.a = Cursor.Position;
			this.a = true;
			Point screenPoint = this.a.AdornerWindowPointToScreen(mouseLoc);
			CommandBase commandAt = this.a.GetCommandAt(this.a.PointToClient(screenPoint));
			if (commandAt != null && Control.ModifierKeys != Keys.Control && commandAt != this.a)
			{
				if (this.a != null)
				{
					this.a.a(commandAt);
				}
				else if (this.a != null)
				{
					this.a.a(commandAt);
				}
			}
			return true;
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x00061E54 File Offset: 0x00060054
		public override bool OnMouseUp(Glyph g, MouseButtons button)
		{
			this.a = Point.Empty;
			if (this.a)
			{
				this.a = false;
				if (this.a != null)
				{
					if (Control.ModifierKeys == Keys.Control && this.a.a() != null)
					{
						CommandBase commandAt = this.a.GetCommandAt(this.a.PointToClient(Cursor.Position));
						if (commandAt != this.a)
						{
							this.a.a(commandAt);
						}
						else
						{
							ArrayList arrayList = new ArrayList();
							arrayList.Add(this.a);
							this.a.a().SetSelectedComponents(arrayList, SelectionTypes.Remove);
						}
						return true;
					}
				}
				else if (this.a != null && Control.ModifierKeys == Keys.Control && this.a.a() != null)
				{
					CommandBase commandAt2 = this.a.GetCommandAt(this.a.PointToClient(Cursor.Position));
					if (commandAt2 != this.a)
					{
						this.a.a(commandAt2);
					}
					else
					{
						ArrayList arrayList2 = new ArrayList();
						arrayList2.Add(this.a);
						this.a.a().SetSelectedComponents(arrayList2, SelectionTypes.Remove);
					}
					return true;
				}
			}
			return base.OnMouseUp(g, button);
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x00061F8C File Offset: 0x0006018C
		public override bool OnMouseMove(Glyph g, MouseButtons button, Point mouseLoc)
		{
			if (button == MouseButtons.Left && !this.a.IsEmpty && this.a.CommandType != CommandType.GalleryItem && this.a(this.a))
			{
				if (this.a != null)
				{
					this.a.a(this.a);
				}
				if (this.a != null)
				{
					this.a.a(this.a);
				}
			}
			return base.OnMouseMove(g, button, mouseLoc);
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x00062008 File Offset: 0x00060208
		internal bool a(Point A_1)
		{
			Point position = Cursor.Position;
			int x = position.X;
			int y = position.Y;
			Size dragSize = SystemInformation.DragSize;
			Rectangle rectangle = new Rectangle(A_1.X - dragSize.Width, A_1.Y - dragSize.Height, dragSize.Width * 2, dragSize.Height * 2);
			return !rectangle.Contains(x, y);
		}

		// Token: 0x0400072C RID: 1836
		private CommandBase a;

		// Token: 0x0400072D RID: 1837
		private JNSAE a;

		// Token: 0x0400072E RID: 1838
		private RibbonDesigner a;

		// Token: 0x0400072F RID: 1839
		private StatusBarDesigner a;

		// Token: 0x04000730 RID: 1840
		private BehaviorService a;

		// Token: 0x04000731 RID: 1841
		private Point a;

		// Token: 0x04000732 RID: 1842
		private bool a;
	}
}
