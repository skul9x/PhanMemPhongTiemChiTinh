using System;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x020000AC RID: 172
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class _CommandBarComboBoxEvents_SinkHelper : _CommandBarComboBoxEvents
	{
		// Token: 0x06000607 RID: 1543 RVA: 0x00002870 File Offset: 0x00001870
		public void Change(CommandBarComboBox A_1)
		{
			if (this.m_ChangeDelegate != null)
			{
				this.m_ChangeDelegate(A_1);
				return;
			}
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x000028A0 File Offset: 0x000018A0
		internal _CommandBarComboBoxEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_ChangeDelegate = null;
		}

		// Token: 0x040004F5 RID: 1269
		public _CommandBarComboBoxEvents_ChangeEventHandler m_ChangeDelegate;

		// Token: 0x040004F6 RID: 1270
		public int m_dwCookie;
	}
}
