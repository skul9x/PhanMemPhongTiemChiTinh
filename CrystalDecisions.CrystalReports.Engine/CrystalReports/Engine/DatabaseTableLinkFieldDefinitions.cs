using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200001A RID: 26
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class DatabaseTableLinkFieldDefinitions : DatabaseFieldDefinitions
	{
		// Token: 0x060000AA RID: 170 RVA: 0x00003941 File Offset: 0x00002941
		internal DatabaseTableLinkFieldDefinitions()
		{
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000AB RID: 171 RVA: 0x0000394C File Offset: 0x0000294C
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00003964 File Offset: 0x00002964
		internal ISCRStrings RasLinkFields
		{
			get
			{
				return this.m_rasLinkFields;
			}
			set
			{
				this.m_rasLinkFields = value;
				this.Enumerator = new DatabaseTableLinkFieldDefinitions.LinkFieldEnumerator(this, this.m_rasLinkFields.GetEnumerator());
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00003988 File Offset: 0x00002988
		public override int Count
		{
			get
			{
				return this.RasLinkFields.Count;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000AE RID: 174 RVA: 0x000039A8 File Offset: 0x000029A8
		public override object Current
		{
			get
			{
				return this.GetElementEngineObject(this.Search((string)this.Enumerator.Current));
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000039D8 File Offset: 0x000029D8
		public override IEnumerator GetEnumerator()
		{
			return new DatabaseTableLinkFieldDefinitions.LinkFieldEnumerator(this, this.m_rasLinkFields.GetEnumerator());
		}

		// Token: 0x1700005C RID: 92
		public override DatabaseFieldDefinition this[string fieldName]
		{
			get
			{
				int index = -1;
				for (int i = 0; i < this.RasLinkFields.Count; i++)
				{
					if (this.RasLinkFields[i].Equals(fieldName))
					{
						index = i;
						break;
					}
				}
				return this[index];
			}
		}

		// Token: 0x1700005D RID: 93
		public override DatabaseFieldDefinition this[int index]
		{
			get
			{
				return (DatabaseFieldDefinition)this.GetElementEngineObject(this.Search(this.RasLinkFields[index]));
			}
		}

		// Token: 0x0400001A RID: 26
		private ISCRStrings m_rasLinkFields;

		// Token: 0x0200001B RID: 27
		public class LinkFieldEnumerator : SCRCollection.SCRCollectionEnumerator
		{
			// Token: 0x060000B2 RID: 178 RVA: 0x00003A83 File Offset: 0x00002A83
			public LinkFieldEnumerator(DatabaseTableLinkFieldDefinitions collection, IEnumerator enumerator) : base(collection, enumerator)
			{
			}

			// Token: 0x1700005E RID: 94
			// (get) Token: 0x060000B3 RID: 179 RVA: 0x00003A90 File Offset: 0x00002A90
			public override object Current
			{
				get
				{
					DatabaseTableLinkFieldDefinitions databaseTableLinkFieldDefinitions = (DatabaseTableLinkFieldDefinitions)base.Collection;
					object rasObject = databaseTableLinkFieldDefinitions.Search((string)base.Enumerator.Current);
					return databaseTableLinkFieldDefinitions.GetElementEngineObject(rasObject);
				}
			}
		}
	}
}
