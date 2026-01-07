using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200003C RID: 60
	internal interface JNSAE
	{
		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060007B4 RID: 1972
		Control Control { get; }

		// Token: 0x060007B5 RID: 1973
		Point PointToClient(Point screenPoint);

		// Token: 0x060007B6 RID: 1974
		CommandBase GetCommandAt(Point pt);

		// Token: 0x060007B7 RID: 1975
		Rectangle GetCommandBounds(CommandBase command);

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060007B8 RID: 1976
		JNSDG ColorScheme { get; }
	}
}
