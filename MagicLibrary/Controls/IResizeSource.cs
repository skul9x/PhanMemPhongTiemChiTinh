using System;
using System.Drawing;
using Crownwood.Magic.Common;

namespace Crownwood.Magic.Controls
{
	// Token: 0x0200001D RID: 29
	public interface IResizeSource
	{
		// Token: 0x060000EB RID: 235
		bool CanResize(ResizeBar bar);

		// Token: 0x060000EC RID: 236
		bool StartResizeOperation(ResizeBar bar, ref Rectangle screenBoundary);

		// Token: 0x060000ED RID: 237
		void EndResizeOperation(ResizeBar bar, int delta);

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000EE RID: 238
		Color ResizeBarColor { get; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000EF RID: 239
		int ResizeBarVector { get; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000F0 RID: 240
		VisualStyle Style { get; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000F1 RID: 241
		Color BackgroundColor { get; }
	}
}
