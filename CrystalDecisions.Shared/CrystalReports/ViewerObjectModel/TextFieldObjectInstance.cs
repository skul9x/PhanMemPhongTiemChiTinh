using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001C2 RID: 450
	public class TextFieldObjectInstance : TextObjectInstance
	{
		// Token: 0x0600096A RID: 2410 RVA: 0x0002096C File Offset: 0x0001F96C
		public TextFieldObjectInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.TextFieldObjectInstance;
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x000209A8 File Offset: 0x0001F9A8
		public FieldValueType ValueType
		{
			get
			{
				FieldValueType valueType;
				if (this.m_ReportObject != null)
				{
					valueType = ((FieldObject)this.m_ReportObject).ValueType;
				}
				else
				{
					valueType = this.m_ValueType;
				}
				return valueType;
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600096C RID: 2412 RVA: 0x000209E4 File Offset: 0x0001F9E4
		public FieldDefinitionType DefinitionType
		{
			get
			{
				FieldDefinitionType definitionType;
				if (this.m_ReportObject != null)
				{
					definitionType = ((FieldObject)this.m_ReportObject).DefinitionType;
				}
				else
				{
					definitionType = this.m_DefinitionType;
				}
				return definitionType;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600096D RID: 2413 RVA: 0x00020A20 File Offset: 0x0001FA20
		public bool IsConstantField
		{
			get
			{
				bool constantField;
				if (this.m_ReportObject != null)
				{
					constantField = ((FieldObject)this.m_ReportObject).ConstantField;
				}
				else
				{
					constantField = this.m_ConstantField;
				}
				return constantField;
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600096E RID: 2414 RVA: 0x00020A5C File Offset: 0x0001FA5C
		public bool IsPrintTimeField
		{
			get
			{
				bool printTimeField;
				if (this.m_ReportObject != null)
				{
					printTimeField = ((FieldObject)this.m_ReportObject).PrintTimeField;
				}
				else
				{
					printTimeField = this.m_PrintTimeField;
				}
				return printTimeField;
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x0600096F RID: 2415 RVA: 0x00020A98 File Offset: 0x0001FA98
		public string FieldName
		{
			get
			{
				string fieldName;
				if (this.m_ReportObject != null)
				{
					fieldName = ((FieldObject)this.m_ReportObject).FieldName;
				}
				else
				{
					fieldName = this.m_FieldName;
				}
				return fieldName;
			}
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x00020AD4 File Offset: 0x0001FAD4
		public override bool canDrillDown()
		{
			FieldDefinitionType definitionType = this.DefinitionType;
			return definitionType == FieldDefinitionType.DatabaseField || definitionType == FieldDefinitionType.FormulaField || definitionType == FieldDefinitionType.SummaryField || definitionType == FieldDefinitionType.GroupNameField;
		}

		// Token: 0x0400109B RID: 4251
		private FieldValueType m_ValueType = FieldValueType.UnknownField;

		// Token: 0x0400109C RID: 4252
		private FieldDefinitionType m_DefinitionType = FieldDefinitionType.UnknownFieldDefType;

		// Token: 0x0400109D RID: 4253
		private bool m_ConstantField = false;

		// Token: 0x0400109E RID: 4254
		private bool m_PrintTimeField = true;

		// Token: 0x0400109F RID: 4255
		private string m_FieldName = null;
	}
}
