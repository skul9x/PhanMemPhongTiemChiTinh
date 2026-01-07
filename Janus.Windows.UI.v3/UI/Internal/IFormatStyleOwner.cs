using System;
using System.Windows.Forms;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x02000016 RID: 22
	public interface IFormatStyleOwner
	{
		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000719 RID: 1817
		Control Owner { get; }

		// Token: 0x0600071A RID: 1818
		void PropertyChange();
	}
}
