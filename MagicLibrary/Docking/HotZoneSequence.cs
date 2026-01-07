using System;
using System.Drawing;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000060 RID: 96
	public class HotZoneSequence : HotZone
	{
		// Token: 0x06000575 RID: 1397 RVA: 0x00019D80 File Offset: 0x00018D80
		public HotZoneSequence(Rectangle hotArea, Rectangle newSize, ZoneSequence zs, int index) : base(hotArea, newSize)
		{
			this._index = index;
			this._zs = zs;
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00019D9C File Offset: 0x00018D9C
		public override bool ApplyChange(Point screenPos, Redocker parent)
		{
			RedockerContent redockerContent = parent as RedockerContent;
			DockingManager dockingManager = redockerContent.DockingManager;
			bool flag = this._zs.State == State.Floating;
			dockingManager.Container.SuspendLayout();
			dockingManager.RemoveShowingAutoHideWindows();
			switch (redockerContent.DockingSource)
			{
			case RedockerContent.Source.RawContent:
			{
				if (flag)
				{
					redockerContent.Content.ContentBecomesFloating();
				}
				Window value = dockingManager.CreateWindowForContent(redockerContent.Content);
				this._zs.Windows.Insert(this._index, value);
				break;
			}
			case RedockerContent.Source.ContentInsideWindow:
			{
				if (flag)
				{
					redockerContent.Content.ContentBecomesFloating();
				}
				else if (redockerContent.Content.ParentWindowContent.State == State.Floating)
				{
					redockerContent.Content.ContentLeavesFloating();
				}
				if (redockerContent.Content.ParentWindowContent != null)
				{
					if (redockerContent.Content.ParentWindowContent.Contents.Count == 1 && redockerContent.Content.ParentWindowContent.ParentZone == this._zs)
					{
						int num = this._zs.Windows.IndexOf(redockerContent.Content.ParentWindowContent);
						if (num < this._index)
						{
							this._index--;
						}
					}
					redockerContent.Content.ParentWindowContent.Contents.Remove(redockerContent.Content);
				}
				Window value2 = dockingManager.CreateWindowForContent(redockerContent.Content);
				this._zs.Windows.Insert(this._index, value2);
				break;
			}
			case RedockerContent.Source.WindowContent:
			{
				if (flag)
				{
					foreach (object obj in redockerContent.WindowContent.Contents)
					{
						Content content = (Content)obj;
						content.ContentBecomesFloating();
					}
				}
				else if (redockerContent.WindowContent.State == State.Floating)
				{
					foreach (object obj2 in redockerContent.WindowContent.Contents)
					{
						Content content2 = (Content)obj2;
						content2.ContentLeavesFloating();
					}
				}
				if (redockerContent.WindowContent.ParentZone == this._zs)
				{
					int num2 = this._zs.Windows.IndexOf(redockerContent.WindowContent);
					if (num2 < this._index)
					{
						this._index--;
					}
				}
				WindowContent windowContent = dockingManager.CreateWindowForContent(null) as WindowContent;
				int count = redockerContent.WindowContent.Contents.Count;
				for (int i = 0; i < count; i++)
				{
					Content value3 = redockerContent.WindowContent.Contents[0];
					redockerContent.WindowContent.Contents.RemoveAt(0);
					windowContent.Contents.Add(value3);
				}
				this._zs.Windows.Insert(this._index, windowContent);
				break;
			}
			case RedockerContent.Source.FloatingForm:
			{
				if (!flag)
				{
					redockerContent.FloatingForm.ExitFloating();
				}
				int count2 = redockerContent.FloatingForm.Zone.Windows.Count;
				for (int j = count2 - 1; j >= 0; j--)
				{
					Window value4 = redockerContent.FloatingForm.Zone.Windows[j];
					redockerContent.FloatingForm.Zone.Windows.RemoveAt(j);
					this._zs.Windows.Insert(this._index, value4);
				}
				break;
			}
			}
			dockingManager.UpdateInsideFill();
			dockingManager.Container.ResumeLayout();
			return true;
		}

		// Token: 0x04000212 RID: 530
		protected int _index;

		// Token: 0x04000213 RID: 531
		protected ZoneSequence _zs;
	}
}
