using System;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000018 RID: 24
	internal interface JNSP
	{
		// Token: 0x06000431 RID: 1073
		void InvokeMouseEnter();

		// Token: 0x06000432 RID: 1074
		void InvokeMouseLeave();

		// Token: 0x06000433 RID: 1075
		void InvokeMouseMove(MouseEventArgs e);

		// Token: 0x06000434 RID: 1076
		void InvokeMouseDown(MouseEventArgs e);

		// Token: 0x06000435 RID: 1077
		void InvokeMouseUp(MouseEventArgs e);
	}
}
