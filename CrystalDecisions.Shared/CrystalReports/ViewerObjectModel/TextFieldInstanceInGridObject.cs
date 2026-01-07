using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001C1 RID: 449
	public class TextFieldInstanceInGridObject : TextInstanceInGridObject
	{
		// Token: 0x06000963 RID: 2403 RVA: 0x000207DA File Offset: 0x0001F7DA
		public TextFieldInstanceInGridObject()
		{
			this.m_Kind = ReportObjectInstanceKind.TextFieldInstanceInGridObject;
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000964 RID: 2404 RVA: 0x00020814 File Offset: 0x0001F814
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

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000965 RID: 2405 RVA: 0x00020850 File Offset: 0x0001F850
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

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000966 RID: 2406 RVA: 0x0002088C File Offset: 0x0001F88C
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

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000967 RID: 2407 RVA: 0x000208C8 File Offset: 0x0001F8C8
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

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000968 RID: 2408 RVA: 0x00020904 File Offset: 0x0001F904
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

		// Token: 0x06000969 RID: 2409 RVA: 0x00020940 File Offset: 0x0001F940
		public override bool canDrillDown()
		{
			FieldDefinitionType definitionType = this.DefinitionType;
			return definitionType == FieldDefinitionType.DatabaseField || definitionType == FieldDefinitionType.FormulaField || definitionType == FieldDefinitionType.SummaryField || definitionType == FieldDefinitionType.GroupNameField;
		}

		// Token: 0x04001096 RID: 4246
		private FieldValueType m_ValueType = FieldValueType.UnknownField;

		// Token: 0x04001097 RID: 4247
		private FieldDefinitionType m_DefinitionType = FieldDefinitionType.UnknownFieldDefType;

		// Token: 0x04001098 RID: 4248
		private bool m_ConstantField = false;

		// Token: 0x04001099 RID: 4249
		private bool m_PrintTimeField = true;

		// Token: 0x0400109A RID: 4250
		private string m_FieldName = null;
	}
}
