using System;
using System.Drawing;
using Crownwood.Magic.Common;

namespace Crownwood.Magic.Docking
{
	// Token: 0x0200005B RID: 91
	public class HotZone
	{
		// Token: 0x0600055F RID: 1375 RVA: 0x0001935D File Offset: 0x0001835D
		public HotZone(Rectangle hotArea, Rectangle newSize)
		{
			this._hotArea = hotArea;
			this._newSize = newSize;
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x00019374 File Offset: 0x00018374
		public Rectangle HotArea
		{
			get
			{
				return this._hotArea;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x0001938C File Offset: 0x0001838C
		public Rectangle NewSize
		{
			get
			{
				return this._newSize;
			}
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x000193A4 File Offset: 0x000183A4
		public virtual bool ApplyChange(Point screenPos, Redocker parent)
		{
			return false;
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x000193B6 File Offset: 0x000183B6
		public virtual void UpdateForMousePosition(Point screenPos, Redocker parent)
		{
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x000193B9 File Offset: 0x000183B9
		public virtual void DrawIndicator(Point mousePos)
		{
			this.DrawReversible(this._newSize);
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x000193C7 File Offset: 0x000183C7
		public virtual void RemoveIndicator(Point mousePos)
		{
			this.DrawReversible(this._newSize);
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x000193D5 File Offset: 0x000183D5
		public virtual void DrawReversible(Rectangle rect)
		{
			DrawHelper.DrawDragRectangle(rect, HotZone._dragWidth);
		}

		// Token: 0x04000204 RID: 516
		protected static int _dragWidth = 4;

		// Token: 0x04000205 RID: 517
		protected Rectangle _hotArea;

		// Token: 0x04000206 RID: 518
		protected Rectangle _newSize;
	}
}
