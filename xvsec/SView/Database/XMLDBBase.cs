using System;
using System.Data;
using System.IO;

namespace SView.Database
{
	// Token: 0x02000004 RID: 4
	public class XMLDBBase
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002C48 File Offset: 0x00000E48
		public int Count
		{
			get
			{
				return this.ds.Tables[0].Rows.Count;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002C78 File Offset: 0x00000E78
		public DataSet DB
		{
			get
			{
				return this.ds;
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002CAC File Offset: 0x00000EAC
		protected bool LoadDatabase()
		{
			bool result = true;
			try
			{
				if (!File.Exists(this.dbFileName))
				{
					return false;
				}
				this.ds.ReadXml(this.dbFileName);
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002D04 File Offset: 0x00000F04
		public bool ReLoadDatabase()
		{
			bool result = true;
			try
			{
				if (this.ds != null && this.ds.Tables.Count > 0)
				{
					this.ds.Tables[0].Rows.Clear();
				}
				this.ds.ReadXml(this.dbFileName);
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002D8C File Offset: 0x00000F8C
		public bool Save()
		{
			bool result = false;
			try
			{
				this.ds.WriteXml(this.dbFileName, XmlWriteMode.WriteSchema);
				result = true;
			}
			catch
			{
			}
			return result;
		}

		// Token: 0x04000017 RID: 23
		protected DataSet ds = new DataSet("DICOMSVR");

		// Token: 0x04000018 RID: 24
		protected string dbFileName;
	}
}
