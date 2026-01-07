using System;
using System.Collections;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200013B RID: 315
	[XmlRoot]
	[XmlInclude(typeof(TableLogOnInfo))]
	[CLSCompliant(true)]
	public class TableLogOnInfos : ArrayList
	{
		// Token: 0x06000405 RID: 1029 RVA: 0x00010DB8 File Offset: 0x0000FDB8
		public TableLogOnInfos()
		{
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00010DC3 File Offset: 0x0000FDC3
		public TableLogOnInfos(ICollection logOnInfos) : base(logOnInfos)
		{
		}

		// Token: 0x170000C8 RID: 200
		public TableLogOnInfo this[int index]
		{
			get
			{
				object obj = base[index];
				return (TableLogOnInfo)obj;
			}
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00010DF0 File Offset: 0x0000FDF0
		public override int Add(object logOnInfo)
		{
			if (logOnInfo is TableLogOnInfo)
			{
				return base.Add(logOnInfo);
			}
			throw new ArgumentException(SharedSys.GetString("IDS_INVALID_OBJECT_TYPE"));
		}

		// Token: 0x170000C9 RID: 201
		public TableLogOnInfo this[string name]
		{
			get
			{
				return this[name, null];
			}
		}

		// Token: 0x170000CA RID: 202
		public TableLogOnInfo this[string tableName, string reportName]
		{
			get
			{
				TableLogOnInfo tableLogOnInfo = this.Find(tableName, reportName);
				if (tableLogOnInfo == null)
				{
					throw new ArgumentOutOfRangeException();
				}
				return tableLogOnInfo;
			}
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00010E78 File Offset: 0x0000FE78
		public TableLogOnInfo Find(string tableName, string reportName)
		{
			if (tableName == null)
			{
				tableName = string.Empty;
			}
			if (reportName == null)
			{
				reportName = string.Empty;
			}
			for (int i = 0; i < this.Count; i++)
			{
				TableLogOnInfo tableLogOnInfo = (TableLogOnInfo)base[i];
				if (tableLogOnInfo.ReportName == null)
				{
					tableLogOnInfo.ReportName = string.Empty;
				}
				if (string.Compare(tableName, tableLogOnInfo.TableName, false) == 0)
				{
					if (string.Compare(reportName, tableLogOnInfo.ReportName, false) == 0)
					{
						return tableLogOnInfo;
					}
				}
			}
			return null;
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00010F24 File Offset: 0x0000FF24
		public TableLogOnInfo FindByConnection(string server, string database)
		{
			if (database == null)
			{
				database = string.Empty;
			}
			for (int i = 0; i < this.Count; i++)
			{
				TableLogOnInfo tableLogOnInfo = this[i];
				if (string.Compare(server, tableLogOnInfo.ConnectionInfo.ServerName, true) == 0)
				{
					if ((tableLogOnInfo.ConnectionInfo.DatabaseName == null && database == string.Empty) || string.Compare(database, tableLogOnInfo.ConnectionInfo.DatabaseName, false) == 0)
					{
						return tableLogOnInfo;
					}
				}
			}
			return null;
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00010FC4 File Offset: 0x0000FFC4
		public void Merge(TableLogOnInfos sourceTables)
		{
			for (int i = 0; i < sourceTables.Count; i++)
			{
				TableLogOnInfo tableLogOnInfo = sourceTables[i];
				TableLogOnInfo tableLogOnInfo2 = this.Find(tableLogOnInfo.TableName, tableLogOnInfo.ReportName);
				if (tableLogOnInfo2 != null)
				{
					tableLogOnInfo2.ConnectionInfo = tableLogOnInfo.ConnectionInfo;
				}
				else
				{
					this.Add(tableLogOnInfo);
				}
			}
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0001102C File Offset: 0x0001002C
		public void MergeByConnection(TableLogOnInfos sourceTables)
		{
			for (int i = 0; i < sourceTables.Count; i++)
			{
				TableLogOnInfo tableLogOnInfo = sourceTables[i];
				TableLogOnInfo tableLogOnInfo2 = this.FindByConnection(tableLogOnInfo.ConnectionInfo.ServerName, tableLogOnInfo.ConnectionInfo.DatabaseName);
				if (tableLogOnInfo2 != null)
				{
					tableLogOnInfo2.ConnectionInfo = tableLogOnInfo.ConnectionInfo;
				}
				else
				{
					this.Add(tableLogOnInfo);
				}
			}
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x000110A0 File Offset: 0x000100A0
		public override object Clone()
		{
			return new TableLogOnInfos(this);
		}
	}
}
