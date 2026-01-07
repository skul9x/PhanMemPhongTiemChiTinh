using System;
using System.Data.ProviderBase;

namespace System.Data.Odbc
{
	// Token: 0x020002AA RID: 682
	internal sealed class OdbcReferenceCollection : DbReferenceCollection
	{
		// Token: 0x060029A0 RID: 10656 RVA: 0x001147A4 File Offset: 0x00113BA4
		public override void Add(object value, int tag)
		{
			base.AddItem(value, tag);
		}

		// Token: 0x060029A1 RID: 10657 RVA: 0x001147BC File Offset: 0x00113BBC
		protected override void NotifyItem(int message, int tag, object value)
		{
			if (message != 0)
			{
				if (message == 1 && 1 == tag)
				{
					((OdbcCommand)value).RecoverFromConnection();
					return;
				}
			}
			else if (1 == tag)
			{
				((OdbcCommand)value).CloseFromConnection();
			}
		}

		// Token: 0x060029A2 RID: 10658 RVA: 0x001147F0 File Offset: 0x00113BF0
		public override void Remove(object value)
		{
			base.RemoveItem(value);
		}

		// Token: 0x04001ADE RID: 6878
		internal const int Closing = 0;

		// Token: 0x04001ADF RID: 6879
		internal const int Recover = 1;

		// Token: 0x04001AE0 RID: 6880
		internal const int CommandTag = 1;
	}
}
