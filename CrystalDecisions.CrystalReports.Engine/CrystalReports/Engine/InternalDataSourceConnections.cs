using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200006A RID: 106
	public class InternalDataSourceConnections : DataSourceConnections
	{
		// Token: 0x06000416 RID: 1046 RVA: 0x00012698 File Offset: 0x00011698
		internal InternalDataSourceConnections(Tables tables)
		{
			for (int i = 0; i < tables.Count; i++)
			{
				ConnectionInfo connectionInfo = tables[i].LogOnInfo.ConnectionInfo;
				InternalConnectionInfo internalConnectionInfo = (InternalConnectionInfo)base[connectionInfo.ServerName, connectionInfo.DatabaseName];
				if (internalConnectionInfo == null)
				{
					internalConnectionInfo = new InternalConnectionInfo(tables[i]);
					base.InnerList.Add(internalConnectionInfo);
				}
				else
				{
					internalConnectionInfo.AddTable(tables[i]);
				}
			}
		}
	}
}
