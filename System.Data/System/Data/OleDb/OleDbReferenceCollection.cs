using System;
using System.Data.ProviderBase;

namespace System.Data.OleDb
{
	// Token: 0x0200025F RID: 607
	internal sealed class OleDbReferenceCollection : DbReferenceCollection
	{
		// Token: 0x0600264D RID: 9805 RVA: 0x00103A80 File Offset: 0x00102E80
		public override void Add(object value, int tag)
		{
			base.AddItem(value, tag);
		}

		// Token: 0x0600264E RID: 9806 RVA: 0x00103A98 File Offset: 0x00102E98
		protected override void NotifyItem(int message, int tag, object value)
		{
			bool canceling = -1 == message;
			if (1 == tag)
			{
				((OleDbCommand)value).CloseCommandFromConnection(canceling);
				return;
			}
			if (2 == tag)
			{
				((OleDbDataReader)value).CloseReaderFromConnection(canceling);
			}
		}

		// Token: 0x0600264F RID: 9807 RVA: 0x00103ACC File Offset: 0x00102ECC
		public override void Remove(object value)
		{
			base.RemoveItem(value);
		}

		// Token: 0x04001788 RID: 6024
		internal const int Closing = 0;

		// Token: 0x04001789 RID: 6025
		internal const int Canceling = -1;

		// Token: 0x0400178A RID: 6026
		internal const int CommandTag = 1;

		// Token: 0x0400178B RID: 6027
		internal const int DataReaderTag = 2;
	}
}
