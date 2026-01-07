using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000064 RID: 100
	internal class InternalParameterField : IParameter
	{
		// Token: 0x060003B5 RID: 949 RVA: 0x00011253 File Offset: 0x00010253
		public InternalParameterField(ParameterFieldDefinition field)
		{
			this.m_Field = field;
			this.m_CurrentValues = new ParameterValues(new InternalParameterValues(field, true));
			this.m_DefaultValues = new ParameterValues(new InternalParameterValues(field, false));
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x00011290 File Offset: 0x00010290
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x000112AD File Offset: 0x000102AD
		public virtual string Name
		{
			get
			{
				return this.m_Field.ParameterFieldName;
			}
			set
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED"));
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x000112C0 File Offset: 0x000102C0
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x000112DD File Offset: 0x000102DD
		public virtual string PromptText
		{
			get
			{
				return this.m_Field.PromptText;
			}
			set
			{
				this.m_Field.PromptText = value;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060003BA RID: 954 RVA: 0x000112F0 File Offset: 0x000102F0
		// (set) Token: 0x060003BB RID: 955 RVA: 0x0001130D File Offset: 0x0001030D
		public virtual string ReportName
		{
			get
			{
				return this.m_Field.ReportName;
			}
			set
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED"));
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060003BC RID: 956 RVA: 0x00011320 File Offset: 0x00010320
		// (set) Token: 0x060003BD RID: 957 RVA: 0x0001133D File Offset: 0x0001033D
		public virtual string EditMask
		{
			get
			{
				return this.m_Field.EditMask;
			}
			set
			{
				this.m_Field.EditMask = value;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060003BE RID: 958 RVA: 0x00011350 File Offset: 0x00010350
		// (set) Token: 0x060003BF RID: 959 RVA: 0x0001136D File Offset: 0x0001036D
		public virtual bool AllowCustomValues
		{
			get
			{
				return this.m_Field.EnableAllowEditingDefaultValue;
			}
			set
			{
				this.m_Field.EnableAllowEditingDefaultValue = value;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00011380 File Offset: 0x00010380
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x0001139D File Offset: 0x0001039D
		public virtual bool AllowMultipleValues
		{
			get
			{
				return this.m_Field.EnableAllowMultipleValue;
			}
			set
			{
				this.m_Field.EnableAllowMultipleValue = value;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x000113B0 File Offset: 0x000103B0
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x000113CD File Offset: 0x000103CD
		public virtual bool AllowNullValue
		{
			get
			{
				return this.m_Field.EnableNullValue;
			}
			set
			{
				this.m_Field.EnableNullValue = value;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x000113E0 File Offset: 0x000103E0
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x000113FD File Offset: 0x000103FD
		public virtual ParameterValueKind ParameterValueType
		{
			get
			{
				return this.m_Field.ParameterValueKind;
			}
			set
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED"));
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x00011410 File Offset: 0x00010410
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x0001142D File Offset: 0x0001042D
		public virtual ParameterType ReportParameterType
		{
			get
			{
				return this.m_Field.ParameterType;
			}
			set
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED"));
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x00011440 File Offset: 0x00010440
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x0001145D File Offset: 0x0001045D
		public virtual DiscreteOrRangeKind PromptingType
		{
			get
			{
				return this.m_Field.DiscreteOrRangeKind;
			}
			set
			{
				this.m_Field.DiscreteOrRangeKind = value;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060003CA RID: 970 RVA: 0x00011470 File Offset: 0x00010470
		// (set) Token: 0x060003CB RID: 971 RVA: 0x0001148D File Offset: 0x0001048D
		public virtual object MinimumValue
		{
			get
			{
				return this.m_Field.MinimumValue;
			}
			set
			{
				this.m_Field.ApplyMinMaxValues(value, this.m_Field.MaximumValue);
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060003CC RID: 972 RVA: 0x000114A8 File Offset: 0x000104A8
		// (set) Token: 0x060003CD RID: 973 RVA: 0x000114C5 File Offset: 0x000104C5
		public virtual object MaximumValue
		{
			get
			{
				return this.m_Field.MaximumValue;
			}
			set
			{
				this.m_Field.ApplyMinMaxValues(this.m_Field.MinimumValue, value);
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060003CE RID: 974 RVA: 0x000114E0 File Offset: 0x000104E0
		// (set) Token: 0x060003CF RID: 975 RVA: 0x000114FD File Offset: 0x000104FD
		public virtual DefaultValueDisplayType DefaultValueDisplayType
		{
			get
			{
				return this.m_Field.DefaultValueDisplayType;
			}
			set
			{
				this.m_Field.DefaultValueDisplayType = value;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x00011510 File Offset: 0x00010510
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x0001152D File Offset: 0x0001052D
		public virtual DefaultValueSortOrder DefaultValueSortOrder
		{
			get
			{
				return this.m_Field.DefaultValueSortOrder;
			}
			set
			{
				this.m_Field.DefaultValueSortOrder = value;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x00011540 File Offset: 0x00010540
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x0001155D File Offset: 0x0001055D
		public virtual DefaultValueSortMethod DefaultValueSortMethod
		{
			get
			{
				return this.m_Field.DefaultValueSortMethod;
			}
			set
			{
				this.m_Field.DefaultValueSortMethod = value;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x00011570 File Offset: 0x00010570
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x00011588 File Offset: 0x00010588
		public virtual ParameterValues DefaultValues
		{
			get
			{
				return this.m_DefaultValues;
			}
			set
			{
				this.m_Field.ApplyDefaultValues(value);
				this.m_DefaultValues = new ParameterValues(new InternalParameterValues(this.m_Field, false));
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x000115B0 File Offset: 0x000105B0
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x000115C8 File Offset: 0x000105C8
		public virtual ParameterValues CurrentValues
		{
			get
			{
				return this.m_CurrentValues;
			}
			set
			{
				this.m_Field.ApplyCurrentValues(value);
				this.m_CurrentValues = new ParameterValues(new InternalParameterValues(this.m_Field, true));
			}
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x000115F0 File Offset: 0x000105F0
		public override bool Equals(object obj)
		{
			bool result;
			if (obj is InternalParameterField)
			{
				InternalParameterField internalParameterField = (InternalParameterField)obj;
				result = (object.Equals(this.Name, internalParameterField.Name) && object.Equals(this.ReportName, internalParameterField.ReportName) && object.Equals(this.ReportParameterType, internalParameterField.ReportParameterType) && object.Equals(this.PromptText, internalParameterField.PromptText) && object.Equals(this.EditMask, internalParameterField.EditMask) && object.Equals(this.PromptingType, internalParameterField.PromptingType) && object.Equals(this.ParameterValueType, internalParameterField.ParameterValueType) && object.Equals(this.MinimumValue, internalParameterField.MinimumValue) && object.Equals(this.MaximumValue, internalParameterField.MaximumValue) && object.Equals(this.DefaultValues, internalParameterField.DefaultValues) && object.Equals(this.CurrentValues, internalParameterField.CurrentValues));
			}
			else if (obj is ParameterField)
			{
				ParameterField parameterField = (ParameterField)obj;
				result = (object.Equals(this.Name, parameterField.Name) && object.Equals(this.ReportName, parameterField.ReportName) && object.Equals(this.ReportParameterType, parameterField.ReportParameterType) && object.Equals(this.PromptText, parameterField.PromptText) && object.Equals(this.EditMask, parameterField.EditMask) && object.Equals(this.PromptingType, parameterField.PromptingType) && object.Equals(this.ParameterValueType, parameterField.ParameterValueType) && object.Equals(this.MinimumValue, parameterField.MinimumValue) && object.Equals(this.MaximumValue, parameterField.MaximumValue) && object.Equals(this.DefaultValues, parameterField.DefaultValues) && object.Equals(this.CurrentValues, parameterField.CurrentValues));
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00011844 File Offset: 0x00010844
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x040000F2 RID: 242
		private ParameterFieldDefinition m_Field = null;

		// Token: 0x040000F3 RID: 243
		private ParameterValues m_CurrentValues;

		// Token: 0x040000F4 RID: 244
		private ParameterValues m_DefaultValues;
	}
}
