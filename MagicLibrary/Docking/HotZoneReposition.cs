using System;
using System.Drawing;
using System.Windows.Forms;
using Crownwood.Magic.Common;

namespace Crownwood.Magic.Docking
{
	// Token: 0x0200005E RID: 94
	public class HotZoneReposition : HotZone
	{
		// Token: 0x06000571 RID: 1393 RVA: 0x00019A8C File Offset: 0x00018A8C
		public HotZoneReposition(Rectangle hotArea, Rectangle newSize, State state, bool inner) : base(hotArea, newSize)
		{
			this.InternalConstruct(inner ? HotZoneReposition.Position.Inner : HotZoneReposition.Position.Outer, state, -1);
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00019AA6 File Offset: 0x00018AA6
		public HotZoneReposition(Rectangle hotArea, Rectangle newSize, State state, int newIndex) : base(hotArea, newSize)
		{
			this.InternalConstruct(HotZoneReposition.Position.Index, state, newIndex);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00019ABA File Offset: 0x00018ABA
		protected void InternalConstruct(HotZoneReposition.Position position, State state, int newIndex)
		{
			this._position = position;
			this._newIndex = newIndex;
			this._state = state;
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00019AD4 File Offset: 0x00018AD4
		public override bool ApplyChange(Point screenPos, Redocker parent)
		{
			RedockerContent redockerContent = parent as RedockerContent;
			DockingManager dockingManager = redockerContent.DockingManager;
			dockingManager.Container.SuspendLayout();
			Zone zone;
			if (redockerContent.DockingSource == RedockerContent.Source.FloatingForm)
			{
				redockerContent.FloatingForm.ExitFloating();
				zone = redockerContent.FloatingForm.Zone;
			}
			else
			{
				zone = dockingManager.CreateZoneForContent(this._state);
			}
			dockingManager.Container.Controls.Add(zone);
			switch (this._position)
			{
			case HotZoneReposition.Position.Inner:
				dockingManager.ReorderZoneToInnerMost(zone);
				break;
			case HotZoneReposition.Position.Index:
				dockingManager.RemoveShowingAutoHideWindows();
				dockingManager.Container.Controls.SetChildIndex(zone, this._newIndex + 1);
				break;
			case HotZoneReposition.Position.Outer:
				dockingManager.ReorderZoneToOuterMost(zone);
				break;
			}
			switch (redockerContent.DockingSource)
			{
			case RedockerContent.Source.RawContent:
			{
				Window value = dockingManager.CreateWindowForContent(redockerContent.Content);
				zone.Windows.Add(value);
				break;
			}
			case RedockerContent.Source.ContentInsideWindow:
			{
				if (redockerContent.Content.ParentWindowContent != null)
				{
					if (redockerContent.Content.ParentWindowContent.State == State.Floating)
					{
						redockerContent.Content.ContentLeavesFloating();
					}
					redockerContent.Content.ParentWindowContent.Contents.Remove(redockerContent.Content);
				}
				Window value2 = dockingManager.CreateWindowForContent(redockerContent.Content);
				zone.Windows.Add(value2);
				break;
			}
			case RedockerContent.Source.WindowContent:
				if (redockerContent.WindowContent.ParentZone != null)
				{
					if (redockerContent.WindowContent.State == State.Floating)
					{
						foreach (object obj in redockerContent.WindowContent.Contents)
						{
							Content content = (Content)obj;
							content.ContentLeavesFloating();
						}
					}
					redockerContent.WindowContent.ParentZone.Windows.Remove(redockerContent.WindowContent);
				}
				zone.Windows.Add(redockerContent.WindowContent);
				break;
			case RedockerContent.Source.FloatingForm:
			{
				DockStyle dock;
				Direction direction;
				dockingManager.ValuesFromState(this._state, out dock, out direction);
				zone.Dock = dock;
				direction = Direction.Vertical;
				ZoneSequence zoneSequence = zone as ZoneSequence;
				if (zoneSequence != null)
				{
					zoneSequence.Direction = direction;
				}
				zone.State = this._state;
				break;
			}
			}
			switch (this._state)
			{
			case State.DockTop:
			case State.DockBottom:
				zone.Height = this._newSize.Height;
				break;
			case State.DockLeft:
			case State.DockRight:
				zone.Width = this._newSize.Width;
				break;
			}
			dockingManager.UpdateInsideFill();
			dockingManager.Container.ResumeLayout();
			return true;
		}

		// Token: 0x0400020B RID: 523
		protected int _newIndex;

		// Token: 0x0400020C RID: 524
		protected HotZoneReposition.Position _position;

		// Token: 0x0400020D RID: 525
		protected State _state;

		// Token: 0x0200005F RID: 95
		protected enum Position
		{
			// Token: 0x0400020F RID: 527
			Inner,
			// Token: 0x04000210 RID: 528
			Index,
			// Token: 0x04000211 RID: 529
			Outer
		}
	}
}
