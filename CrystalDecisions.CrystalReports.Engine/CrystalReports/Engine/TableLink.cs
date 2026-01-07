using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200005F RID: 95
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class TableLink : EngineObjectBase
	{
		// Token: 0x06000384 RID: 900 RVA: 0x00010937 File Offset: 0x0000F937
		internal TableLink()
		{
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00010960 File Offset: 0x0000F960
		protected ISCRTableLink RasTableLink
		{
			get
			{
				return (ISCRTableLink)base.RasObject;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00010980 File Offset: 0x0000F980
		public virtual DatabaseFieldDefinitions DestinationFields
		{
			get
			{
				if (this.m_targetFields == null)
				{
					ISCRTable iscrtable = this.Search(this.RasTableLink.TargetTableAlias);
					DatabaseTableLinkFieldDefinitions databaseTableLinkFieldDefinitions = (DatabaseTableLinkFieldDefinitions)base.EngineObjectFactory.GetEngineObject(typeof(DatabaseTableLinkFieldDefinitions), iscrtable.DataFields);
					databaseTableLinkFieldDefinitions.RasLinkFields = this.RasTableLink.TargetFieldNames;
					this.m_targetFields = databaseTableLinkFieldDefinitions;
				}
				return this.m_targetFields;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000387 RID: 903 RVA: 0x000109F8 File Offset: 0x0000F9F8
		public virtual Table DestinationTable
		{
			get
			{
				if (this.m_targetTable == null)
				{
					this.m_targetTable = (Table)base.EngineObjectFactory.GetEngineObject(typeof(Table), this.Search(this.RasTableLink.TargetTableAlias));
				}
				return this.m_targetTable;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000388 RID: 904 RVA: 0x00010A54 File Offset: 0x0000FA54
		public virtual LinkJoinType JoinType
		{
			get
			{
				return ConvertDotNetToErom.EromTableJoinTypeEnumToDotNetLinkJoinType(this.RasTableLink.JoinType);
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000389 RID: 905 RVA: 0x00010A78 File Offset: 0x0000FA78
		public virtual DatabaseFieldDefinitions SourceFields
		{
			get
			{
				if (this.m_sourceFields == null)
				{
					ISCRTable iscrtable = this.Search(this.RasTableLink.SourceTableAlias);
					DatabaseTableLinkFieldDefinitions databaseTableLinkFieldDefinitions = (DatabaseTableLinkFieldDefinitions)base.EngineObjectFactory.GetEngineObject(typeof(DatabaseTableLinkFieldDefinitions), iscrtable.DataFields);
					databaseTableLinkFieldDefinitions.RasLinkFields = this.RasTableLink.SourceFieldNames;
					this.m_sourceFields = databaseTableLinkFieldDefinitions;
				}
				return this.m_sourceFields;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00010AF0 File Offset: 0x0000FAF0
		public virtual Table SourceTable
		{
			get
			{
				if (this.m_sourceTable == null)
				{
					this.m_sourceTable = (Table)base.EngineObjectFactory.GetEngineObject(typeof(Table), this.Search(this.RasTableLink.SourceTableAlias));
				}
				return this.m_sourceTable;
			}
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00010B4C File Offset: 0x0000FB4C
		internal ISCRTable Search(string name)
		{
			ISCRTables tables = base.RasDocument.Database.Tables;
			int num = tables.FindByAlias(name);
			return tables[num];
		}

		// Token: 0x040000EE RID: 238
		private Table m_sourceTable = null;

		// Token: 0x040000EF RID: 239
		private Table m_targetTable = null;

		// Token: 0x040000F0 RID: 240
		private DatabaseFieldDefinitions m_sourceFields = null;

		// Token: 0x040000F1 RID: 241
		private DatabaseFieldDefinitions m_targetFields = null;
	}
}
