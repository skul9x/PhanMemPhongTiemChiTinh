using System;
using System.Drawing;
using Crownwood.Magic.Common;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000061 RID: 97
	public class HotZoneTabbed : HotZone
	{
		// Token: 0x06000577 RID: 1399 RVA: 0x0001A150 File Offset: 0x00019150
		public HotZoneTabbed(Rectangle hotArea, Rectangle newSize, WindowContentTabbed wct, bool itself) : base(hotArea, newSize)
		{
			this._wct = wct;
			this._itself = itself;
			int num = HotZoneTabbed._tabPageHeight;
			if (newSize.Height < num + HotZone._dragWidth)
			{
				num = newSize.Height - HotZone._dragWidth * 3;
			}
			this._tabRect = new Rectangle(newSize.X + HotZoneTabbed._tabPageLeft, newSize.Bottom - num, HotZoneTabbed._tabPageWidth, num);
			if (this._tabRect.Right > newSize.Right)
			{
				this._tabRect.Width = this._tabRect.Width - (this._tabRect.Right - newSize.Right);
			}
			this._tabRectTL = new Rectangle(this._tabRect.X, this._tabRect.Y, HotZone._dragWidth, HotZone._dragWidth);
			this._tabRectTR = new Rectangle(this._tabRect.Right - HotZone._dragWidth, this._tabRect.Y, HotZone._dragWidth, HotZone._dragWidth);
			this._newSize.Height = this._newSize.Height - (num - HotZone._dragWidth);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0001A270 File Offset: 0x00019270
		public override bool ApplyChange(Point screenPos, Redocker parent)
		{
			bool result;
			if (this._itself)
			{
				result = false;
			}
			else
			{
				RedockerContent redockerContent = parent as RedockerContent;
				DockingManager dockingManager = redockerContent.DockingManager;
				bool flag = this._wct.ParentZone.State == State.Floating;
				dockingManager.Container.SuspendLayout();
				dockingManager.RemoveShowingAutoHideWindows();
				switch (redockerContent.DockingSource)
				{
				case RedockerContent.Source.RawContent:
					if (flag)
					{
						redockerContent.Content.ContentBecomesFloating();
					}
					this._wct.Contents.Add(redockerContent.Content);
					break;
				case RedockerContent.Source.ContentInsideWindow:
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
						redockerContent.Content.ParentWindowContent.Contents.Remove(redockerContent.Content);
					}
					this._wct.Contents.Add(redockerContent.Content);
					break;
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
					int count = redockerContent.WindowContent.Contents.Count;
					for (int i = 0; i < count; i++)
					{
						Content value = redockerContent.WindowContent.Contents[0];
						redockerContent.WindowContent.Contents.RemoveAt(0);
						this._wct.Contents.Add(value);
					}
					break;
				}
				case RedockerContent.Source.FloatingForm:
				{
					if (!flag)
					{
						redockerContent.FloatingForm.ExitFloating();
					}
					int count2 = redockerContent.FloatingForm.Zone.Windows.Count;
					for (int j = 0; j < count2; j++)
					{
						WindowContent windowContent = redockerContent.FloatingForm.Zone.Windows[0] as WindowContent;
						if (windowContent != null)
						{
							int count3 = windowContent.Contents.Count;
							for (int k = 0; k < count3; k++)
							{
								Content value2 = windowContent.Contents[0];
								windowContent.Contents.RemoveAt(0);
								this._wct.Contents.Add(value2);
							}
						}
					}
					break;
				}
				}
				dockingManager.UpdateInsideFill();
				dockingManager.Container.ResumeLayout();
				result = true;
			}
			return result;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001A574 File Offset: 0x00019574
		public override void DrawReversible(Rectangle rect)
		{
			DrawHelper.DrawDragRectangles(new Rectangle[]
			{
				rect,
				this._tabRect,
				this._tabRectTL,
				this._tabRectTR
			}, HotZone._dragWidth);
		}

		// Token: 0x04000214 RID: 532
		protected static int _tabPageLeft = 9;

		// Token: 0x04000215 RID: 533
		protected static int _tabPageHeight = 25;

		// Token: 0x04000216 RID: 534
		protected static int _tabPageWidth = 45;

		// Token: 0x04000217 RID: 535
		protected bool _itself;

		// Token: 0x04000218 RID: 536
		protected Rectangle _tabRect;

		// Token: 0x04000219 RID: 537
		protected Rectangle _tabRectTL;

		// Token: 0x0400021A RID: 538
		protected Rectangle _tabRectTR;

		// Token: 0x0400021B RID: 539
		protected WindowContentTabbed _wct;
	}
}
