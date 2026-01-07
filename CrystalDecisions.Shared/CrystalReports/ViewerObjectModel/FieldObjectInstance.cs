using System;
using System.Collections;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x02000192 RID: 402
	public class FieldObjectInstance : ReportObjectInstance
	{
		// Token: 0x060007A2 RID: 1954 RVA: 0x0001C6DC File Offset: 0x0001B6DC
		public FieldObjectInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.FieldObjectInstance;
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x0001C75C File Offset: 0x0001B75C
		// (set) Token: 0x060007A4 RID: 1956 RVA: 0x0001C774 File Offset: 0x0001B774
		public FontColor FontColor
		{
			get
			{
				return this.m_FontColor;
			}
			set
			{
				this.m_FontColor = value;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x0001C780 File Offset: 0x0001B780
		// (set) Token: 0x060007A6 RID: 1958 RVA: 0x0001C798 File Offset: 0x0001B798
		public FieldFormat FieldFormat
		{
			get
			{
				return this.m_FieldFormat;
			}
			set
			{
				this.m_FieldFormat = value;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x0001C7A4 File Offset: 0x0001B7A4
		// (set) Token: 0x060007A8 RID: 1960 RVA: 0x0001C7BC File Offset: 0x0001B7BC
		public bool LeftAlignFixedLeft
		{
			get
			{
				return this.m_LeftAlignFixedLeft;
			}
			set
			{
				this.m_LeftAlignFixedLeft = value;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x0001C7C8 File Offset: 0x0001B7C8
		// (set) Token: 0x060007AA RID: 1962 RVA: 0x0001C7E0 File Offset: 0x0001B7E0
		public bool RightAlignFixedRight
		{
			get
			{
				return this.m_RightAlignFixedRight;
			}
			set
			{
				this.m_RightAlignFixedRight = value;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x0001C7EC File Offset: 0x0001B7EC
		// (set) Token: 0x060007AC RID: 1964 RVA: 0x0001C804 File Offset: 0x0001B804
		public bool IsFieldNumeric
		{
			get
			{
				return this.m_FieldIsNumeric;
			}
			set
			{
				this.m_FieldIsNumeric = value;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x0001C810 File Offset: 0x0001B810
		// (set) Token: 0x060007AE RID: 1966 RVA: 0x0001C828 File Offset: 0x0001B828
		public bool FieldHasRawValue
		{
			get
			{
				return this.m_FieldHasRawValue;
			}
			set
			{
				this.m_FieldHasRawValue = value;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x0001C834 File Offset: 0x0001B834
		// (set) Token: 0x060007B0 RID: 1968 RVA: 0x0001C84C File Offset: 0x0001B84C
		public bool AllowClipping
		{
			get
			{
				return this.m_AllowClipping;
			}
			set
			{
				this.m_AllowClipping = value;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x0001C858 File Offset: 0x0001B858
		// (set) Token: 0x060007B2 RID: 1970 RVA: 0x0001C870 File Offset: 0x0001B870
		public ArrayList TextLines
		{
			get
			{
				return this.m_TextLines;
			}
			set
			{
				this.m_TextLines = value;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x0001C87C File Offset: 0x0001B87C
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

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x0001C8B8 File Offset: 0x0001B8B8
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

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x0001C8F4 File Offset: 0x0001B8F4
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

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x0001C930 File Offset: 0x0001B930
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

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x0001C96C File Offset: 0x0001B96C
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

		// Token: 0x060007B8 RID: 1976 RVA: 0x0001C9A8 File Offset: 0x0001B9A8
		public override bool canDrillDown()
		{
			FieldDefinitionType definitionType = this.DefinitionType;
			return definitionType == FieldDefinitionType.DatabaseField || definitionType == FieldDefinitionType.FormulaField || definitionType == FieldDefinitionType.SummaryField || definitionType == FieldDefinitionType.GroupNameField;
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x0001C9D4 File Offset: 0x0001B9D4
		public override bool findString(string searchString, ref int nInstancesToIgnore)
		{
			string objectText = this.getObjectText();
			return objectText != null && objectText.IndexOf(searchString) >= 0;
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x0001CA08 File Offset: 0x0001BA08
		public override bool canBeCopied()
		{
			return true;
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0001CA1C File Offset: 0x0001BA1C
		public override string getObjectText()
		{
			string text = string.Copy("");
			if (this.ValueType == FieldValueType.StringField || this.ValueType == FieldValueType.PersistentMemoField)
			{
				for (int i = 0; i < this.m_TextLines.Count; i++)
				{
					text += (string)this.m_TextLines[i];
					if (i < this.m_TextLines.Count - 1)
					{
						text += "\r\n";
					}
				}
			}
			else if (this.m_TextLines.Count > 0 && ((string)this.m_TextLines[0]).Length > 0)
			{
				text += (string)this.m_TextLines[0];
			}
			return text;
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x0001CAFC File Offset: 0x0001BAFC
		public override string getObjectTitle()
		{
			string result;
			if (this.ReportObject is FieldObject)
			{
				FieldObject fieldObject = this.ReportObject as FieldObject;
				result = fieldObject.FieldName;
			}
			else
			{
				result = this.getObjectText();
			}
			return result;
		}

		// Token: 0x04000FDF RID: 4063
		protected FontColor m_FontColor = null;

		// Token: 0x04000FE0 RID: 4064
		protected FieldFormat m_FieldFormat = null;

		// Token: 0x04000FE1 RID: 4065
		protected bool m_LeftAlignFixedLeft = true;

		// Token: 0x04000FE2 RID: 4066
		protected bool m_RightAlignFixedRight = false;

		// Token: 0x04000FE3 RID: 4067
		protected bool m_FieldIsNumeric = false;

		// Token: 0x04000FE4 RID: 4068
		protected bool m_FieldHasRawValue = false;

		// Token: 0x04000FE5 RID: 4069
		protected bool m_AllowClipping = false;

		// Token: 0x04000FE6 RID: 4070
		protected ArrayList m_TextLines = new ArrayList();

		// Token: 0x04000FE7 RID: 4071
		private FieldValueType m_ValueType = FieldValueType.UnknownField;

		// Token: 0x04000FE8 RID: 4072
		private FieldDefinitionType m_DefinitionType = FieldDefinitionType.UnknownFieldDefType;

		// Token: 0x04000FE9 RID: 4073
		private bool m_ConstantField = false;

		// Token: 0x04000FEA RID: 4074
		private bool m_PrintTimeField = true;

		// Token: 0x04000FEB RID: 4075
		private string m_FieldName = null;
	}
}
