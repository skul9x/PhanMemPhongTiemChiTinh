using System;
using Crownwood.Magic.Common;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000050 RID: 80
	public interface IZoneMaximizeWindow
	{
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060004B7 RID: 1207
		Direction Direction { get; }

		// Token: 0x060004B8 RID: 1208
		bool IsMaximizeAvailable();

		// Token: 0x060004B9 RID: 1209
		bool IsWindowMaximized(Window w);

		// Token: 0x060004BA RID: 1210
		void MaximizeWindow(Window w);

		// Token: 0x060004BB RID: 1211
		void RestoreWindow();

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x060004BC RID: 1212
		// (remove) Token: 0x060004BD RID: 1213
		event EventHandler RefreshMaximize;
	}
}
