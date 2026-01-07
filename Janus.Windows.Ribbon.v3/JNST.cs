using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000057 RID: 87
	internal interface JNST
	{
		// Token: 0x06000918 RID: 2328
		void AddNewCommand(CommandBase command, bool editItem);

		// Token: 0x06000919 RID: 2329
		bool CanAddCommand(CommandType commandType);

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600091A RID: 2330
		ImageList DesingerImageList { get; }

		// Token: 0x0600091B RID: 2331
		Point PointToScreen(Point clientPoint);

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600091C RID: 2332
		Control Control { get; }
	}
}
