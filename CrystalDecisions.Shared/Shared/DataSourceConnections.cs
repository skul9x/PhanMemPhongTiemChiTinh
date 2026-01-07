using System;
using System.Collections;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000174 RID: 372
	[CLSCompliant(true)]
	public class DataSourceConnections : CollectionBase, ICloneable
	{
		// Token: 0x06000642 RID: 1602 RVA: 0x00018796 File Offset: 0x00017796
		public DataSourceConnections()
		{
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x000187A1 File Offset: 0x000177A1
		public DataSourceConnections(DataSourceConnections connections)
		{
			base.InnerList.AddRange(connections);
		}

		// Token: 0x17000155 RID: 341
		public IConnectionInfo this[int index]
		{
			get
			{
				return (IConnectionInfo)base.InnerList[index];
			}
		}

		// Token: 0x17000156 RID: 342
		public IConnectionInfo this[string server, string database]
		{
			get
			{
				return this.Find(server, database, true);
			}
		}

		// Token: 0x17000157 RID: 343
		public IConnectionInfo this[string server, string database, bool ignoreCaseInDatabaseName]
		{
			get
			{
				return this.Find(server, database, ignoreCaseInDatabaseName);
			}
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00018818 File Offset: 0x00017818
		private IConnectionInfo Find(string server, string database, bool ignoreCase)
		{
			for (int i = 0; i < base.InnerList.Count; i++)
			{
				IConnectionInfo connectionInfo = (IConnectionInfo)base.InnerList[i];
				if (string.Compare(server, connectionInfo.ServerName, true) == 0 && string.Compare(database, connectionInfo.DatabaseName, ignoreCase) == 0)
				{
					return connectionInfo;
				}
			}
			return null;
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00018888 File Offset: 0x00017888
		public virtual object Clone()
		{
			return new DataSourceConnections(this);
		}
	}
}
