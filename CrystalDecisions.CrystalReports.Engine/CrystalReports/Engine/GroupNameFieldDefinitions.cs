using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000034 RID: 52
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class GroupNameFieldDefinitions : FieldDefinitions, ICollection, IEnumerable, IEnumerator
	{
		// Token: 0x0600018A RID: 394 RVA: 0x00006DE0 File Offset: 0x00005DE0
		protected override object GetElementEngineObject(object rasObject)
		{
			if (rasObject is ISCRGroup)
			{
				return base.EngineObjectFactory.GetEngineObject(typeof(GroupNameFieldDefinition), rasObject);
			}
			throw new ArgumentException();
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00006E1F File Offset: 0x00005E1F
		internal GroupNameFieldDefinitions()
		{
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00006E2C File Offset: 0x00005E2C
		protected override ISCRFields RasFields
		{
			get
			{
				throw new CrystalReportsException();
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00006E40 File Offset: 0x00005E40
		protected virtual ISCRGroups RasGroups
		{
			get
			{
				return (ISCRGroups)base.RasObject;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00006E60 File Offset: 0x00005E60
		public override int Count
		{
			get
			{
				return this.RasGroups.Count;
			}
		}

		// Token: 0x170000BB RID: 187
		public virtual GroupNameFieldDefinition this[string fieldName]
		{
			get
			{
				return (GroupNameFieldDefinition)this.GetElementEngineObject(this.Search(fieldName));
			}
		}

		// Token: 0x170000BC RID: 188
		public virtual GroupNameFieldDefinition this[int index]
		{
			get
			{
				return (GroupNameFieldDefinition)this.GetElementEngineObject(this.RasGroups[index]);
			}
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00006ED0 File Offset: 0x00005ED0
		private ISCRGroup Search(string name)
		{
			ISCRGroup result = null;
			string @string = CREngineRes.GetString("GROUP_NAME_FIELD_NAME");
			for (int i = 0; i < this.RasGroups.Count; i++)
			{
				string text = string.Format(@string, i + 1, this.RasGroups[i].ConditionField.get_LongName(1024));
				if (text.Equals(name))
				{
					result = this.RasGroups[i];
					break;
				}
			}
			return result;
		}
	}
}
