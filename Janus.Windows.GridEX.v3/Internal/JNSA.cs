using System;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000002 RID: 2
	internal class JNSA : IMessageFilter
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000021A0 File Offset: 0x000003A0
		internal JNSA(JNSEG tp)
		{
			this.a = tp;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000021B0 File Offset: 0x000003B0
		bool IMessageFilter.PreFilterMessage(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 167)
			{
				if (msg != 161 && msg != 164 && msg != 167)
				{
					return false;
				}
			}
			else if (msg != 513 && msg != 516 && msg != 519)
			{
				return false;
			}
			this.a.q();
			return false;
		}

		// Token: 0x04000001 RID: 1
		private JNSEG a;
	}
}
