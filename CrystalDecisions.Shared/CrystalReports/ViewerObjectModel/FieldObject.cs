using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001A5 RID: 421
	internal class FieldObject : ReportObject
	{
		// Token: 0x06000850 RID: 2128 RVA: 0x0001E602 File Offset: 0x0001D602
		internal FieldObject()
		{
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x0001E634 File Offset: 0x0001D634
		// (set) Token: 0x06000852 RID: 2130 RVA: 0x0001E64C File Offset: 0x0001D64C
		internal string FieldName
		{
			get
			{
				return this.m_FieldName;
			}
			set
			{
				this.m_FieldName = value;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x0001E658 File Offset: 0x0001D658
		// (set) Token: 0x06000854 RID: 2132 RVA: 0x0001E670 File Offset: 0x0001D670
		internal FieldDefinitionType DefinitionType
		{
			get
			{
				return this.m_DefinitionType;
			}
			set
			{
				this.m_DefinitionType = value;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x0001E67C File Offset: 0x0001D67C
		// (set) Token: 0x06000856 RID: 2134 RVA: 0x0001E694 File Offset: 0x0001D694
		internal bool ConstantField
		{
			get
			{
				return this.m_ConstantField;
			}
			set
			{
				this.m_ConstantField = value;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x0001E6A0 File Offset: 0x0001D6A0
		// (set) Token: 0x06000858 RID: 2136 RVA: 0x0001E6B8 File Offset: 0x0001D6B8
		internal bool PrintTimeField
		{
			get
			{
				return this.m_PrintTimeField;
			}
			set
			{
				this.m_PrintTimeField = value;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x0001E6C4 File Offset: 0x0001D6C4
		// (set) Token: 0x0600085A RID: 2138 RVA: 0x0001E6DC File Offset: 0x0001D6DC
		internal FieldValueType ValueType
		{
			get
			{
				return this.m_ValueType;
			}
			set
			{
				this.m_ValueType = value;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x0001E6E8 File Offset: 0x0001D6E8
		internal override string ToolTip
		{
			get
			{
				string toolTip;
				if (this.m_ToolTip != null && this.m_ToolTip.Length > 0)
				{
					toolTip = this.m_ToolTip;
				}
				else
				{
					this.m_ToolTip = "";
					if (this.m_ShowDefaultTooltip)
					{
						this.m_ToolTip = this.m_FieldName;
						string text = string.Empty;
						FieldValueType valueType = this.m_ValueType;
						switch (valueType)
						{
						case FieldValueType.Int8sField:
							break;
						case FieldValueType.Int8uField:
							break;
						case FieldValueType.Int16sField:
							break;
						case FieldValueType.Int16uField:
							break;
						case FieldValueType.Int32sField:
							break;
						case FieldValueType.Int32uField:
							break;
						case FieldValueType.NumberField:
							break;
						case FieldValueType.CurrencyField:
							text = "IDS_CURRENCY";
							goto IL_142;
						case FieldValueType.BooleanField:
							text = "IDS_BOOLEAN";
							goto IL_142;
						case FieldValueType.DateField:
							text = "IDS_DATE";
							goto IL_142;
						case FieldValueType.TimeField:
							text = "IDS_TIME";
							goto IL_142;
						case FieldValueType.StringField:
							text = "IDS_STRING";
							goto IL_142;
						case FieldValueType.TransientMemoField:
							goto IL_128;
						case FieldValueType.PersistentMemoField:
							goto IL_128;
						case FieldValueType.BlobField:
							goto IL_13E;
						case FieldValueType.DateTimeField:
							text = "IDS_DATETIME";
							goto IL_142;
						case (FieldValueType)16:
						case (FieldValueType)17:
						case (FieldValueType)18:
						case (FieldValueType)19:
							goto IL_140;
						case FieldValueType.BitmapField:
							goto IL_13E;
						case FieldValueType.IconField:
							goto IL_13E;
						case FieldValueType.PictureField:
							goto IL_13E;
						case FieldValueType.OleField:
							goto IL_13E;
						case FieldValueType.ChartField:
							goto IL_13E;
						default:
							if (valueType == FieldValueType.SameAsInputField)
							{
								goto IL_13E;
							}
							if (valueType != FieldValueType.UnknownField)
							{
								goto IL_140;
							}
							goto IL_13E;
						}
						text = "IDS_NUMBER";
						goto IL_142;
						IL_128:
						text = "IDS_MEMO";
						IL_13E:
						IL_140:
						IL_142:
						if (text.Length > 0)
						{
							string str = SharedSys.GetString(text);
							str = " (" + str + ")";
							this.m_ToolTip += str;
						}
					}
					toolTip = this.m_ToolTip;
				}
				return toolTip;
			}
		}

		// Token: 0x0400102A RID: 4138
		private string m_FieldName = null;

		// Token: 0x0400102B RID: 4139
		private FieldValueType m_ValueType = FieldValueType.UnknownField;

		// Token: 0x0400102C RID: 4140
		private FieldDefinitionType m_DefinitionType = FieldDefinitionType.UnknownFieldDefType;

		// Token: 0x0400102D RID: 4141
		private bool m_ConstantField = false;

		// Token: 0x0400102E RID: 4142
		private bool m_PrintTimeField = false;
	}
}
