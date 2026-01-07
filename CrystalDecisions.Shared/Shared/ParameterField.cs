using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200013C RID: 316
	[CLSCompliant(true)]
	[XmlRoot]
	public class ParameterField : ICloneable, IParameterField
	{
		// Token: 0x06000410 RID: 1040 RVA: 0x000110B8 File Offset: 0x000100B8
		public ParameterField()
		{
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00011164 File Offset: 0x00010164
		public ParameterField(ParameterField field)
		{
			this.ParameterFieldName = field.ParameterFieldName;
			this.PromptText = field.PromptText;
			this.ReportName = field.ReportName;
			this.EditMask = field.EditMask;
			this.EnableAllowEditingDefaultValue = field.EnableAllowEditingDefaultValue;
			this.EnableAllowMultipleValue = field.EnableAllowMultipleValue;
			this.EnableNullValue = field.EnableNullValue;
			this.ParameterType = field.ParameterType;
			this.ParameterValueKind = field.ParameterValueKind;
			this.DiscreteOrRangeKind = field.DiscreteOrRangeKind;
			this.DefaultValueSortOrder = field.DefaultValueSortOrder;
			this.DefaultValueSortMethod = field.DefaultValueSortMethod;
			this.MinimumValue = field.MinimumValue;
			this.MaximumValue = field.MaximumValue;
			this.DefaultValues = (ParameterValues)field.DefaultValues.Clone();
			this.CurrentValues = (ParameterValues)field.CurrentValues.Clone();
			this.DefaultValueDisplayType = field.DefaultValueDisplayType;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00011304 File Offset: 0x00010304
		public ParameterField(IParameter parameter)
		{
			this.m_Parameter = parameter;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x000113B8 File Offset: 0x000103B8
		public virtual object Clone()
		{
			return new ParameterField(this);
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x000113D0 File Offset: 0x000103D0
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x000113E8 File Offset: 0x000103E8
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[XmlAttribute]
		public int _DefaultValueDisplayType
		{
			get
			{
				return (int)this.DefaultValueDisplayType;
			}
			set
			{
				this.DefaultValueDisplayType = (DefaultValueDisplayType)value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x000113F4 File Offset: 0x000103F4
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x0001142C File Offset: 0x0001042C
		[XmlIgnore]
		public virtual DefaultValueDisplayType DefaultValueDisplayType
		{
			get
			{
				DefaultValueDisplayType defaultValueDisplayType;
				if (this.m_Parameter == null)
				{
					defaultValueDisplayType = this.m_DefaultValueDisplayType;
				}
				else
				{
					defaultValueDisplayType = this.m_Parameter.DefaultValueDisplayType;
				}
				return defaultValueDisplayType;
			}
			set
			{
				if (this.m_Parameter == null)
				{
					this.m_DefaultValueDisplayType = value;
				}
				else
				{
					this.m_Parameter.DefaultValueDisplayType = value;
				}
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x00011464 File Offset: 0x00010464
		// (set) Token: 0x06000419 RID: 1049 RVA: 0x0001149C File Offset: 0x0001049C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[XmlAttribute]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string ParameterFieldName
		{
			get
			{
				string result;
				if (this.m_Parameter == null)
				{
					result = this.m_ParameterFieldName;
				}
				else
				{
					result = this.m_Parameter.Name;
				}
				return result;
			}
			set
			{
				if (this.m_Parameter == null)
				{
					this.m_ParameterFieldName = value;
				}
				else
				{
					this.m_Parameter.Name = value;
				}
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x000114D4 File Offset: 0x000104D4
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x000114EC File Offset: 0x000104EC
		[XmlIgnore]
		public virtual string Name
		{
			get
			{
				return this.ParameterFieldName;
			}
			set
			{
				this.ParameterFieldName = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x000114F8 File Offset: 0x000104F8
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x00011530 File Offset: 0x00010530
		[XmlAttribute]
		public virtual string PromptText
		{
			get
			{
				string promptText;
				if (this.m_Parameter == null)
				{
					promptText = this.m_PromptText;
				}
				else
				{
					promptText = this.m_Parameter.PromptText;
				}
				return promptText;
			}
			set
			{
				if (this.m_Parameter == null)
				{
					this.m_PromptText = value;
				}
				else
				{
					this.m_Parameter.PromptText = value;
				}
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x00011568 File Offset: 0x00010568
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x000115A0 File Offset: 0x000105A0
		[XmlAttribute]
		public virtual string ReportName
		{
			get
			{
				string reportName;
				if (this.m_Parameter == null)
				{
					reportName = this.m_ReportName;
				}
				else
				{
					reportName = this.m_Parameter.ReportName;
				}
				return reportName;
			}
			set
			{
				if (this.m_Parameter == null)
				{
					this.m_ReportName = value;
				}
				else
				{
					this.m_Parameter.ReportName = value;
				}
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x000115D8 File Offset: 0x000105D8
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x00011610 File Offset: 0x00010610
		[XmlAttribute]
		public virtual string EditMask
		{
			get
			{
				string editMask;
				if (this.m_Parameter == null)
				{
					editMask = this.m_EditMask;
				}
				else
				{
					editMask = this.m_Parameter.EditMask;
				}
				return editMask;
			}
			set
			{
				if (this.m_Parameter == null)
				{
					this.m_EditMask = value;
				}
				else
				{
					this.m_Parameter.EditMask = value;
				}
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x00011648 File Offset: 0x00010648
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x000116AB File Offset: 0x000106AB
		[XmlAttribute]
		public virtual bool HasCurrentValue
		{
			get
			{
				bool result;
				if (this.m_Parameter == null)
				{
					result = (this.m_CurrentValues != null && this.m_CurrentValues.Count > 0);
				}
				else
				{
					result = (this.m_Parameter.CurrentValues != null && this.m_Parameter.CurrentValues.Count > 0);
				}
				return result;
			}
			set
			{
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x000116B0 File Offset: 0x000106B0
		// (set) Token: 0x06000425 RID: 1061 RVA: 0x000116E8 File Offset: 0x000106E8
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[XmlAttribute]
		[Browsable(false)]
		public virtual bool EnableAllowEditingDefaultValue
		{
			get
			{
				bool result;
				if (this.m_Parameter == null)
				{
					result = this.m_EnableAllowEditingDefaultValue;
				}
				else
				{
					result = this.m_Parameter.AllowCustomValues;
				}
				return result;
			}
			set
			{
				if (this.m_Parameter == null)
				{
					this.m_EnableAllowEditingDefaultValue = value;
				}
				else
				{
					this.m_Parameter.AllowCustomValues = value;
				}
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x00011720 File Offset: 0x00010720
		// (set) Token: 0x06000427 RID: 1063 RVA: 0x00011738 File Offset: 0x00010738
		[XmlIgnore]
		public virtual bool AllowCustomValues
		{
			get
			{
				return this.EnableAllowEditingDefaultValue;
			}
			set
			{
				this.EnableAllowEditingDefaultValue = value;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x00011744 File Offset: 0x00010744
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x0001177C File Offset: 0x0001077C
		[XmlAttribute]
		public virtual bool EnableAllowMultipleValue
		{
			get
			{
				bool result;
				if (this.m_Parameter == null)
				{
					result = this.m_EnableAllowMultipleValue;
				}
				else
				{
					result = this.m_Parameter.AllowMultipleValues;
				}
				return result;
			}
			set
			{
				if (this.m_Parameter == null)
				{
					this.m_EnableAllowMultipleValue = value;
				}
				else
				{
					this.m_Parameter.AllowMultipleValues = value;
				}
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x000117B4 File Offset: 0x000107B4
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x000117EC File Offset: 0x000107EC
		[XmlAttribute]
		public virtual bool EnableNullValue
		{
			get
			{
				bool result;
				if (this.m_Parameter == null)
				{
					result = this.m_EnableNullValue;
				}
				else
				{
					result = this.m_Parameter.AllowNullValue;
				}
				return result;
			}
			set
			{
				if (this.m_Parameter == null)
				{
					this.m_EnableNullValue = value;
				}
				else
				{
					this.m_Parameter.AllowNullValue = value;
				}
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x00011824 File Offset: 0x00010824
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x0001183C File Offset: 0x0001083C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[XmlAttribute]
		public int UParameterValueKind
		{
			get
			{
				return (int)this.ParameterValueKind;
			}
			set
			{
				this.ParameterValueKind = (ParameterValueKind)value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x00011848 File Offset: 0x00010848
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x00011880 File Offset: 0x00010880
		[EditorBrowsable(EditorBrowsableState.Never)]
		[XmlIgnore]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual ParameterValueKind ParameterValueKind
		{
			get
			{
				ParameterValueKind result;
				if (this.m_Parameter == null)
				{
					result = this.m_ParameterValueKind;
				}
				else
				{
					result = this.m_Parameter.ParameterValueType;
				}
				return result;
			}
			set
			{
				if (this.m_Parameter == null)
				{
					this.m_ParameterValueKind = value;
				}
				else
				{
					this.m_Parameter.ParameterValueType = value;
				}
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x000118B8 File Offset: 0x000108B8
		// (set) Token: 0x06000431 RID: 1073 RVA: 0x000118D0 File Offset: 0x000108D0
		[XmlIgnore]
		public virtual ParameterValueKind ParameterValueType
		{
			get
			{
				return this.ParameterValueKind;
			}
			set
			{
				this.ParameterValueKind = value;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x000118DC File Offset: 0x000108DC
		// (set) Token: 0x06000433 RID: 1075 RVA: 0x000118F4 File Offset: 0x000108F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[XmlAttribute]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int UParameterType
		{
			get
			{
				return (int)this.ParameterType;
			}
			set
			{
				this.ParameterType = (ParameterType)value;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x00011900 File Offset: 0x00010900
		// (set) Token: 0x06000435 RID: 1077 RVA: 0x00011938 File Offset: 0x00010938
		[XmlIgnore]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual ParameterType ParameterType
		{
			get
			{
				ParameterType result;
				if (this.m_Parameter == null)
				{
					result = this.m_ParameterType;
				}
				else
				{
					result = this.m_Parameter.ReportParameterType;
				}
				return result;
			}
			set
			{
				if (this.m_Parameter == null)
				{
					this.m_ParameterType = value;
				}
				else
				{
					this.m_Parameter.ReportParameterType = value;
				}
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x00011970 File Offset: 0x00010970
		// (set) Token: 0x06000437 RID: 1079 RVA: 0x00011988 File Offset: 0x00010988
		[XmlIgnore]
		public virtual ParameterType ReportParameterType
		{
			get
			{
				return this.ParameterType;
			}
			set
			{
				this.ParameterType = value;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x00011994 File Offset: 0x00010994
		// (set) Token: 0x06000439 RID: 1081 RVA: 0x000119AC File Offset: 0x000109AC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[XmlAttribute]
		[Browsable(false)]
		public int UDiscreteOrRangeKind
		{
			get
			{
				return (int)this.DiscreteOrRangeKind;
			}
			set
			{
				this.DiscreteOrRangeKind = (DiscreteOrRangeKind)value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x000119B8 File Offset: 0x000109B8
		// (set) Token: 0x0600043B RID: 1083 RVA: 0x000119F0 File Offset: 0x000109F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[XmlIgnore]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual DiscreteOrRangeKind DiscreteOrRangeKind
		{
			get
			{
				DiscreteOrRangeKind result;
				if (this.m_Parameter == null)
				{
					result = this.m_DiscreteOrRangeKind;
				}
				else
				{
					result = this.m_Parameter.PromptingType;
				}
				return result;
			}
			set
			{
				if (this.m_Parameter == null)
				{
					this.m_DiscreteOrRangeKind = value;
				}
				else
				{
					this.m_Parameter.PromptingType = value;
				}
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x00011A28 File Offset: 0x00010A28
		// (set) Token: 0x0600043D RID: 1085 RVA: 0x00011A40 File Offset: 0x00010A40
		[XmlIgnore]
		public virtual DiscreteOrRangeKind PromptingType
		{
			get
			{
				return this.DiscreteOrRangeKind;
			}
			set
			{
				this.DiscreteOrRangeKind = value;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x00011A4C File Offset: 0x00010A4C
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x00011A84 File Offset: 0x00010A84
		[XmlElement("MinimumValueDateTime", typeof(DateTime))]
		[XmlElement("MinimumLength", typeof(int))]
		[XmlElement("MinimumValueDouble", typeof(double))]
		[XmlElement("MinimumValueBool", typeof(bool))]
		[XmlElement("MinimumValueString", typeof(string))]
		[XmlElement("MinimumValueCurrency", typeof(decimal))]
		public virtual object MinimumValue
		{
			get
			{
				object minimumValue;
				if (this.m_Parameter == null)
				{
					minimumValue = this.m_MinimumValue;
				}
				else
				{
					minimumValue = this.m_Parameter.MinimumValue;
				}
				return minimumValue;
			}
			set
			{
				if (this.m_Parameter == null)
				{
					this.m_MinimumValue = SharedUtils.ConvertToDecimal(value);
				}
				else
				{
					this.m_Parameter.MinimumValue = value;
				}
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00011AC4 File Offset: 0x00010AC4
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x00011AFC File Offset: 0x00010AFC
		[XmlElement("MaximumValueDateTime", typeof(DateTime))]
		[XmlElement("MaximumLength", typeof(int))]
		[XmlElement("MaximumValueCurrency", typeof(decimal))]
		[XmlElement("MaximumValueString", typeof(string))]
		[XmlElement("MaximumValueDouble", typeof(double))]
		[XmlElement("MaximumValueBool", typeof(bool))]
		public virtual object MaximumValue
		{
			get
			{
				object maximumValue;
				if (this.m_Parameter == null)
				{
					maximumValue = this.m_MaximumValue;
				}
				else
				{
					maximumValue = this.m_Parameter.MaximumValue;
				}
				return maximumValue;
			}
			set
			{
				if (this.m_Parameter == null)
				{
					this.m_MaximumValue = SharedUtils.ConvertToDecimal(value);
				}
				else
				{
					this.m_Parameter.MaximumValue = value;
				}
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x00011B3C File Offset: 0x00010B3C
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x00011B54 File Offset: 0x00010B54
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[XmlAttribute]
		public int UDefaultValueSortOrder
		{
			get
			{
				return (int)this.DefaultValueSortOrder;
			}
			set
			{
				this.DefaultValueSortOrder = (DefaultValueSortOrder)value;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x00011B60 File Offset: 0x00010B60
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x00011B98 File Offset: 0x00010B98
		[XmlIgnore]
		public virtual DefaultValueSortOrder DefaultValueSortOrder
		{
			get
			{
				DefaultValueSortOrder result;
				if (this.m_Parameter == null)
				{
					result = this.m_SortOrder;
				}
				else
				{
					result = this.m_Parameter.DefaultValueSortOrder;
				}
				return result;
			}
			set
			{
				if (this.m_Parameter == null)
				{
					this.m_SortOrder = value;
				}
				else
				{
					this.m_Parameter.DefaultValueSortOrder = value;
				}
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x00011BD0 File Offset: 0x00010BD0
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x00011BE8 File Offset: 0x00010BE8
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[XmlAttribute]
		public int UDefaultValueSortMethod
		{
			get
			{
				return (int)this.DefaultValueSortMethod;
			}
			set
			{
				this.DefaultValueSortMethod = (DefaultValueSortMethod)value;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x00011BF4 File Offset: 0x00010BF4
		// (set) Token: 0x06000449 RID: 1097 RVA: 0x00011C2C File Offset: 0x00010C2C
		[XmlIgnore]
		public virtual DefaultValueSortMethod DefaultValueSortMethod
		{
			get
			{
				DefaultValueSortMethod result;
				if (this.m_Parameter == null)
				{
					result = this.m_SortMethod;
				}
				else
				{
					result = this.m_Parameter.DefaultValueSortMethod;
				}
				return result;
			}
			set
			{
				if (this.m_Parameter == null)
				{
					this.m_SortMethod = value;
				}
				else
				{
					this.m_Parameter.DefaultValueSortMethod = value;
				}
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x00011C64 File Offset: 0x00010C64
		// (set) Token: 0x0600044B RID: 1099 RVA: 0x00011C9C File Offset: 0x00010C9C
		[XmlElement("ParameterDefaultDiscreteValue", typeof(ParameterDiscreteValue))]
		public virtual ParameterValues DefaultValues
		{
			get
			{
				ParameterValues defaultValues;
				if (this.m_Parameter == null)
				{
					defaultValues = this.m_DefaultValues;
				}
				else
				{
					defaultValues = this.m_Parameter.DefaultValues;
				}
				return defaultValues;
			}
			set
			{
				if (this.m_Parameter == null)
				{
					this.m_DefaultValues = value;
				}
				else
				{
					this.m_Parameter.DefaultValues = value;
				}
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x00011CD4 File Offset: 0x00010CD4
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x00011D0C File Offset: 0x00010D0C
		[XmlElement("ParameterCurrentRangeValue", typeof(ParameterRangeValue))]
		[XmlElement("ParameterCurrentDiscreteValue", typeof(ParameterDiscreteValue))]
		public virtual ParameterValues CurrentValues
		{
			get
			{
				ParameterValues currentValues;
				if (this.m_Parameter == null)
				{
					currentValues = this.m_CurrentValues;
				}
				else
				{
					currentValues = this.m_Parameter.CurrentValues;
				}
				return currentValues;
			}
			set
			{
				if (this.m_Parameter == null)
				{
					this.m_CurrentValues = value;
				}
				else
				{
					this.m_Parameter.CurrentValues = value;
				}
			}
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00011D44 File Offset: 0x00010D44
		public override bool Equals(object obj)
		{
			bool result;
			if (this.m_Parameter == null)
			{
				if (obj is ParameterField)
				{
					ParameterField parameterField = (ParameterField)obj;
					result = (object.Equals(this.Name, parameterField.Name) && object.Equals(this.ReportName, parameterField.ReportName) && object.Equals(this.ReportParameterType, parameterField.ReportParameterType) && object.Equals(this.PromptText, parameterField.PromptText) && object.Equals(this.EditMask, parameterField.EditMask) && object.Equals(this.PromptingType, parameterField.PromptingType) && object.Equals(this.ParameterValueType, parameterField.ParameterValueType) && object.Equals(this.MinimumValue, parameterField.MinimumValue) && object.Equals(this.MaximumValue, parameterField.MaximumValue) && object.Equals(this.DefaultValues, parameterField.DefaultValues) && object.Equals(this.CurrentValues, parameterField.CurrentValues));
				}
				else
				{
					result = (obj is IParameter && obj.Equals(this));
				}
			}
			else
			{
				result = this.m_Parameter.Equals(obj);
			}
			return result;
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00011EB4 File Offset: 0x00010EB4
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04000E1F RID: 3615
		private IParameter m_Parameter = null;

		// Token: 0x04000E20 RID: 3616
		private string m_ParameterFieldName = string.Empty;

		// Token: 0x04000E21 RID: 3617
		private string m_PromptText = string.Empty;

		// Token: 0x04000E22 RID: 3618
		private string m_ReportName = string.Empty;

		// Token: 0x04000E23 RID: 3619
		private string m_EditMask = string.Empty;

		// Token: 0x04000E24 RID: 3620
		private bool m_EnableAllowEditingDefaultValue = true;

		// Token: 0x04000E25 RID: 3621
		private bool m_EnableAllowMultipleValue = false;

		// Token: 0x04000E26 RID: 3622
		private bool m_EnableNullValue = true;

		// Token: 0x04000E27 RID: 3623
		private ParameterType m_ParameterType = ParameterType.ReportParameter;

		// Token: 0x04000E28 RID: 3624
		private ParameterValueKind m_ParameterValueKind = ParameterValueKind.NumberParameter;

		// Token: 0x04000E29 RID: 3625
		private DiscreteOrRangeKind m_DiscreteOrRangeKind = DiscreteOrRangeKind.DiscreteValue;

		// Token: 0x04000E2A RID: 3626
		private DefaultValueDisplayType m_DefaultValueDisplayType = DefaultValueDisplayType.Description;

		// Token: 0x04000E2B RID: 3627
		private DefaultValueSortOrder m_SortOrder = DefaultValueSortOrder.NoSort;

		// Token: 0x04000E2C RID: 3628
		private DefaultValueSortMethod m_SortMethod = DefaultValueSortMethod.BasedOnValue;

		// Token: 0x04000E2D RID: 3629
		private object m_MinimumValue = null;

		// Token: 0x04000E2E RID: 3630
		private object m_MaximumValue = null;

		// Token: 0x04000E2F RID: 3631
		private ParameterValues m_DefaultValues = new ParameterValues();

		// Token: 0x04000E30 RID: 3632
		private ParameterValues m_CurrentValues = new ParameterValues();
	}
}
