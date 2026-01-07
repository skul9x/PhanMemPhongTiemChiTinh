using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000104 RID: 260
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class _CommandBarComboBoxEvents_SinkHelper : _CommandBarComboBoxEvents
	{
		// Token: 0x060008B2 RID: 2226 RVA: 0x00002E40 File Offset: 0x00001E40
		public void Change(CommandBarComboBox A_1)
		{
			if (this.m_ChangeDelegate != null)
			{
				this.m_ChangeDelegate(A_1);
				return;
			}
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x00002E70 File Offset: 0x00001E70
		internal _CommandBarComboBoxEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_ChangeDelegate = null;
		}

		// Token: 0x04000626 RID: 1574
		public _CommandBarComboBoxEvents_ChangeEventHandler m_ChangeDelegate;

		// Token: 0x04000627 RID: 1575
		public int m_dwCookie;
	}
}
