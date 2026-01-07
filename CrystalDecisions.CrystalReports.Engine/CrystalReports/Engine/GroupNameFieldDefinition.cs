using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000033 RID: 51
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class GroupNameFieldDefinition : FieldDefinition
	{
		// Token: 0x0600017E RID: 382 RVA: 0x00006C0D File Offset: 0x00005C0D
		internal GroupNameFieldDefinition()
		{
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00006C20 File Offset: 0x00005C20
		protected override ISCRField RasField
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00006C34 File Offset: 0x00005C34
		public override string FormulaName
		{
			get
			{
				if (this.m_RasGroupNameField == null)
				{
					this.m_RasGroupNameField = new GroupNameFieldClass();
					this.m_RasGroupNameField.Group = (Group)this.RasGroup;
				}
				return this.m_RasGroupNameField.FormulaForm;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000181 RID: 385 RVA: 0x00006C88 File Offset: 0x00005C88
		public override FieldKind Kind
		{
			get
			{
				return FieldKind.GroupNameField;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00006C9C File Offset: 0x00005C9C
		public override string Name
		{
			get
			{
				return this.FormulaName;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00006CB4 File Offset: 0x00005CB4
		public override FieldValueType ValueType
		{
			get
			{
				return FieldValueType.StringField;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00006CC8 File Offset: 0x00005CC8
		private ISCRGroup RasGroup
		{
			get
			{
				return (ISCRGroup)base.RasObject;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00006CE8 File Offset: 0x00005CE8
		public virtual Group Group
		{
			get
			{
				return (Group)base.EngineObjectFactory.GetEngineObject(typeof(Group), this.RasGroup);
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00006D1C File Offset: 0x00005D1C
		public virtual string GroupNameFieldName
		{
			get
			{
				string @string = CREngineRes.GetString("GROUP_NAME_FIELD_NAME");
				return string.Format(@string, this.GetGroupIndex() + 1, this.RasGroup.ConditionField.get_LongName(1024));
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00006D64 File Offset: 0x00005D64
		protected virtual int GetGroupIndex()
		{
			ISCRGroups groups = base.RasDocument.DataDefinition.Groups;
			for (int i = 0; i < groups.Count; i++)
			{
				if (groups[i] == this.RasGroup)
				{
					return i;
				}
			}
			throw new ArgumentException();
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00006DBC File Offset: 0x00005DBC
		public override int NumberOfBytes
		{
			get
			{
				return GroupNameFieldDefinition.GROUP_NAME_MAX_LENGTH;
			}
		}

		// Token: 0x04000052 RID: 82
		internal static int GROUP_NAME_MAX_LENGTH = 65534;

		// Token: 0x04000053 RID: 83
		private ISCRGroupNameField m_RasGroupNameField = null;
	}
}
