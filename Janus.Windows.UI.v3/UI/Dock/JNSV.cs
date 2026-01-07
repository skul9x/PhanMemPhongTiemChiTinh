using System;
using System.Drawing;
using Janus.Windows.UI.Dock.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200006C RID: 108
	internal interface JNSV
	{
		// Token: 0x0600103D RID: 4157
		PanelDropInfo GetDropInfo(UIPanelBase panel, Point screenPoint);
	}
}
