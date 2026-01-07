using System;
using System.Drawing;
using System.Windows.Forms;
using Crownwood.Magic.Common;

namespace Crownwood.Magic.Docking
{
	// Token: 0x0200005C RID: 92
	public class HotZoneFloating : HotZone
	{
		// Token: 0x06000568 RID: 1384 RVA: 0x000193EC File Offset: 0x000183EC
		public HotZoneFloating(Rectangle hotArea, Rectangle newSize, Point offset, RedockerContent redocker) : base(hotArea, newSize)
		{
			this._offset = offset;
			this._redocker = redocker;
			Size size = this.CalculateFloatingSize();
			float num = (float)size.Width / (float)this._newSize.Width;
			float num2 = (float)size.Height / (float)this._newSize.Height;
			this._newSize.Width = size.Width;
			this._newSize.Height = size.Height + SystemInformation.ToolWindowCaptionHeight;
			this._offset.X = (int)((float)this._offset.X * num);
			this._offset.Y = (int)((float)this._offset.Y * num2);
			if (this._offset.X > newSize.Width)
			{
				this._offset.X = newSize.Width;
			}
			if (this._offset.Y > newSize.Height)
			{
				this._offset.Y = newSize.Height;
			}
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x000194F0 File Offset: 0x000184F0
		public override bool ApplyChange(Point screenPos, Redocker parent)
		{
			RedockerContent redockerContent = parent as RedockerContent;
			DockingManager dockingManager = redockerContent.DockingManager;
			Zone zone = null;
			dockingManager.RemoveShowingAutoHideWindows();
			switch (redockerContent.DockingSource)
			{
			case RedockerContent.Source.RawContent:
			{
				redockerContent.Content.ContentBecomesFloating();
				Window value = dockingManager.CreateWindowForContent(redockerContent.Content);
				zone = dockingManager.CreateZoneForContent(State.Floating);
				zone.Windows.Add(value);
				break;
			}
			case RedockerContent.Source.ContentInsideWindow:
			{
				redockerContent.Content.ContentBecomesFloating();
				if (redockerContent.Content.ParentWindowContent != null)
				{
					redockerContent.Content.ParentWindowContent.Contents.Remove(redockerContent.Content);
				}
				Window value2 = dockingManager.CreateWindowForContent(redockerContent.Content);
				zone = dockingManager.CreateZoneForContent(State.Floating);
				zone.Windows.Add(value2);
				break;
			}
			case RedockerContent.Source.WindowContent:
				foreach (object obj in redockerContent.WindowContent.Contents)
				{
					Content content = (Content)obj;
					content.ContentBecomesFloating();
				}
				if (redockerContent.WindowContent.ParentZone != null)
				{
					redockerContent.WindowContent.ParentZone.Windows.Remove(redockerContent.WindowContent);
				}
				zone = dockingManager.CreateZoneForContent(State.Floating);
				zone.Windows.Add(redockerContent.WindowContent);
				break;
			case RedockerContent.Source.FloatingForm:
				redockerContent.FloatingForm.Location = new Point(screenPos.X - this._offset.X, screenPos.Y - this._offset.Y);
				return false;
			}
			dockingManager.UpdateInsideFill();
			FloatingForm floatingForm = new FloatingForm(redockerContent.DockingManager, zone, new ContextHandler(dockingManager.OnShowContextMenu));
			this._drawRect = new Rectangle(screenPos.X, screenPos.Y, this._newSize.Width, this._newSize.Height);
			this._drawRect.X = this._drawRect.X - this._offset.X;
			this._drawRect.Y = this._drawRect.Y - this._offset.Y;
			floatingForm.Location = new Point(this._drawRect.Left, this._drawRect.Top);
			floatingForm.Size = new Size(this._drawRect.Width, this._drawRect.Height);
			floatingForm.Show();
			return true;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00019788 File Offset: 0x00018788
		public override void UpdateForMousePosition(Point screenPos, Redocker parent)
		{
			Point drawPos = screenPos;
			Rectangle rectangle = new Rectangle(drawPos.X, drawPos.Y, this._newSize.Width, this._newSize.Height);
			rectangle.X -= this._offset.X;
			rectangle.Y -= this._offset.Y;
			DrawHelper.DrawDragRectangles(new Rectangle[]
			{
				this._drawRect,
				rectangle
			}, HotZone._dragWidth);
			this._drawPos = drawPos;
			this._drawRect = rectangle;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00019834 File Offset: 0x00018834
		public override void DrawIndicator(Point mousePos)
		{
			this._drawPos = mousePos;
			this._drawRect = new Rectangle(this._drawPos.X, this._drawPos.Y, this._newSize.Width, this._newSize.Height);
			this._drawRect.X = this._drawRect.X - this._offset.X;
			this._drawRect.Y = this._drawRect.Y - this._offset.Y;
			this.DrawReversible(this._drawRect);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x000198C5 File Offset: 0x000188C5
		public override void RemoveIndicator(Point mousePos)
		{
			this.DrawReversible(this._drawRect);
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x000198D4 File Offset: 0x000188D4
		protected Size CalculateFloatingSize()
		{
			Size floatingSize = new Size(0, 0);
			RedockerContent redocker = this._redocker;
			switch (redocker.DockingSource)
			{
			case RedockerContent.Source.RawContent:
				floatingSize = redocker.Content.FloatingSize;
				break;
			case RedockerContent.Source.ContentInsideWindow:
				floatingSize = redocker.Content.FloatingSize;
				break;
			case RedockerContent.Source.WindowContent:
				foreach (object obj in redocker.WindowContent.Contents)
				{
					Content content = (Content)obj;
					if (content.FloatingSize.Width > floatingSize.Width)
					{
						floatingSize.Width = content.FloatingSize.Width;
					}
					if (content.FloatingSize.Height > floatingSize.Height)
					{
						floatingSize.Height = content.FloatingSize.Height;
					}
				}
				foreach (object obj2 in redocker.WindowContent.Contents)
				{
					Content content2 = (Content)obj2;
					content2.FloatingSize = floatingSize;
				}
				break;
			case RedockerContent.Source.FloatingForm:
				floatingSize.Width = this._newSize.Width;
				floatingSize.Height = this._newSize.Height;
				break;
			}
			return floatingSize;
		}

		// Token: 0x04000207 RID: 519
		protected Point _offset;

		// Token: 0x04000208 RID: 520
		protected Point _drawPos;

		// Token: 0x04000209 RID: 521
		protected Rectangle _drawRect;

		// Token: 0x0400020A RID: 522
		protected RedockerContent _redocker;
	}
}
