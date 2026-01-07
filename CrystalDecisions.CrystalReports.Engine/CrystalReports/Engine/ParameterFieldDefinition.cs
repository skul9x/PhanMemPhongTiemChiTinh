using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000041 RID: 65
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.Demand)]
	public class ParameterFieldDefinition : FieldDefinition, IParameterField
	{
		// Token: 0x060001D7 RID: 471 RVA: 0x00008366 File Offset: 0x00007366
		internal ParameterFieldDefinition()
		{
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00008378 File Offset: 0x00007378
		private ISCRParameterField RasParameterField
		{
			get
			{
				return (ISCRParameterField)base.RasObject;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x00008398 File Offset: 0x00007398
		public virtual ParameterValues CurrentValues
		{
			get
			{
				if (this.m_CurrentValues == null)
				{
					PropertyBag propertyBag = new PropertyBagClass();
					propertyBag[CREngineRes.GetString("PARAM_PROMPT_ALL")] = true;
					propertyBag[CREngineRes.GetString("PARAM_PROMPT_INCLUDE_ONDEMAND_SUBREPORT")] = true;
					ISCRFields promptParameterFields = base.RasDocument.DataDefController.ParameterFieldController.GetPromptParameterFields(propertyBag);
					foreach (object obj in promptParameterFields)
					{
						ISCRParameterField iscrparameterField = (ISCRParameterField)obj;
						if (this.RasParameterField.Name == iscrparameterField.Name && this.RasParameterField.ReportName == iscrparameterField.ReportName)
						{
							this.m_CurrentValues = ParameterConverter.EROMValuesToDNETParameterValues(iscrparameterField.CurrentValues);
							break;
						}
					}
					if (this.m_CurrentValues == null)
					{
						this.m_CurrentValues = new ParameterValues();
					}
				}
				return this.m_CurrentValues;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060001DA RID: 474 RVA: 0x000084D4 File Offset: 0x000074D4
		public virtual ParameterValues DefaultValues
		{
			get
			{
				return ParameterConverter.EROMValuesToDNETParameterValues(this.RasParameterField.DefaultValues);
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060001DB RID: 475 RVA: 0x000084F8 File Offset: 0x000074F8
		// (set) Token: 0x060001DC RID: 476 RVA: 0x0000851C File Offset: 0x0000751C
		public virtual DefaultValueDisplayType DefaultValueDisplayType
		{
			get
			{
				return ParameterConverter.EROMParameterDefaultValueDisplayTypeToDNETDefaultValueDisplayType(this.RasParameterField.DefaultValueDisplayType);
			}
			set
			{
				ParameterField parameterField = (ParameterField)this.RasParameterField.Clone(true);
				parameterField.DefaultValueDisplayType = ParameterConverter.DNETDefaultValueDisplayTypeToEROMParameterDefaultValueDisplayType(value);
				base.RasDocument.DataDefController.ParameterFieldController.Modify(this.RasParameterField, parameterField);
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060001DD RID: 477 RVA: 0x00008568 File Offset: 0x00007568
		// (set) Token: 0x060001DE RID: 478 RVA: 0x0000858A File Offset: 0x0000758A
		public virtual DefaultValueSortMethod DefaultValueSortMethod
		{
			get
			{
				return ParameterConverter.EROMParameterSortMethodToDNETDefaultValueSortMethod(this.RasParameterField.DefaultValueSortMethod);
			}
			set
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_PARAMETER_NOT_IMPLEMENTED"));
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000859C File Offset: 0x0000759C
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x000085BE File Offset: 0x000075BE
		public virtual DefaultValueSortOrder DefaultValueSortOrder
		{
			get
			{
				return ParameterConverter.EROMParameterSortOrderToDNETDefaultValueSortOrder(this.RasParameterField.DefaultValueSortOrder);
			}
			set
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_PARAMETER_NOT_IMPLEMENTED"));
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x000085D0 File Offset: 0x000075D0
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x000085F4 File Offset: 0x000075F4
		public virtual DiscreteOrRangeKind DiscreteOrRangeKind
		{
			get
			{
				return ParameterConverter.EROMParameterValueRangeKindToDNETDiscreteOrRangeKind(this.RasParameterField.ValueRangeKind);
			}
			set
			{
				ParameterField parameterField = (ParameterField)this.RasParameterField.Clone(true);
				parameterField.ValueRangeKind = ParameterConverter.DNETDiscreteOrRangeKindToEROMParameterValueRangeKind(value);
				base.RasDocument.DataDefController.ParameterFieldController.Modify(this.RasParameterField, parameterField);
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x00008640 File Offset: 0x00007640
		public virtual ParameterFieldUsage ParameterFieldUsage
		{
			get
			{
				return ParameterConverter.EROMParameterFieldUsageToDNETParameterFieldUsage(this.RasParameterField.Usage);
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x00008664 File Offset: 0x00007664
		// (set) Token: 0x060001E5 RID: 485 RVA: 0x00008684 File Offset: 0x00007684
		public virtual string EditMask
		{
			get
			{
				return this.RasParameterField.EditMask;
			}
			set
			{
				ParameterField parameterField = (ParameterField)this.RasParameterField.Clone(true);
				parameterField.EditMask = value;
				base.RasDocument.DataDefController.ParameterFieldController.Modify(this.RasParameterField, parameterField);
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x000086CC File Offset: 0x000076CC
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x000086EC File Offset: 0x000076EC
		public virtual bool EnableAllowEditingDefaultValue
		{
			get
			{
				return this.RasParameterField.AllowCustomCurrentValues;
			}
			set
			{
				ParameterField parameterField = (ParameterField)this.RasParameterField.Clone(true);
				parameterField.AllowCustomCurrentValues = value;
				base.RasDocument.DataDefController.ParameterFieldController.Modify(this.RasParameterField, parameterField);
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x00008734 File Offset: 0x00007734
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x00008754 File Offset: 0x00007754
		public virtual bool EnableAllowMultipleValue
		{
			get
			{
				return this.RasParameterField.AllowMultiValue;
			}
			set
			{
				ParameterField parameterField = (ParameterField)this.RasParameterField.Clone(true);
				parameterField.AllowMultiValue = value;
				base.RasDocument.DataDefController.ParameterFieldController.Modify(this.RasParameterField, parameterField);
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060001EA RID: 490 RVA: 0x0000879C File Offset: 0x0000779C
		// (set) Token: 0x060001EB RID: 491 RVA: 0x000087BC File Offset: 0x000077BC
		public virtual bool EnableNullValue
		{
			get
			{
				return this.RasParameterField.AllowNullValue;
			}
			set
			{
				ParameterField parameterField = (ParameterField)this.RasParameterField.Clone(true);
				parameterField.AllowNullValue = value;
				base.RasDocument.DataDefController.ParameterFieldController.Modify(this.RasParameterField, parameterField);
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060001EC RID: 492 RVA: 0x00008804 File Offset: 0x00007804
		public virtual bool HasCurrentValue
		{
			get
			{
				ParameterValues currentValues = this.CurrentValues;
				return currentValues != null && currentValues.Count > 0;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000882C File Offset: 0x0000782C
		public virtual object MaximumValue
		{
			get
			{
				ISCRParameterFieldDiscreteValue maximumValue = this.RasParameterField.MaximumValue;
				return (maximumValue == null) ? null : maximumValue.Value;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060001EE RID: 494 RVA: 0x00008858 File Offset: 0x00007858
		public virtual object MinimumValue
		{
			get
			{
				ISCRParameterFieldDiscreteValue minimumValue = this.RasParameterField.MinimumValue;
				return (minimumValue == null) ? null : minimumValue.Value;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060001EF RID: 495 RVA: 0x00008884 File Offset: 0x00007884
		public virtual string ParameterFieldName
		{
			get
			{
				string name = this.RasField.Name;
				string result;
				if (name == null)
				{
					result = string.Empty;
				}
				else
				{
					result = name;
				}
				return result;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x000088B8 File Offset: 0x000078B8
		public virtual ParameterType ParameterType
		{
			get
			{
				return ParameterConverter.EROMParameterFieldTypeToDNETParameterType(this.RasParameterField.ParameterType);
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x000088DC File Offset: 0x000078DC
		public virtual ParameterValueKind ParameterValueKind
		{
			get
			{
				return ParameterConverter.EROMFieldValueTypeToDNETParameterValueKind(this.RasParameterField.Type);
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x00008900 File Offset: 0x00007900
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x00008920 File Offset: 0x00007920
		public virtual string PromptText
		{
			get
			{
				return this.RasParameterField.Description;
			}
			set
			{
				ParameterField parameterField = (ParameterField)this.RasParameterField.Clone(true);
				parameterField.Description = value;
				base.RasDocument.DataDefController.ParameterFieldController.Modify(this.RasParameterField, parameterField);
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x00008968 File Offset: 0x00007968
		public virtual string ReportName
		{
			get
			{
				string reportName = this.RasParameterField.ReportName;
				string result;
				if (reportName == null)
				{
					result = string.Empty;
				}
				else
				{
					result = reportName;
				}
				return result;
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000899C File Offset: 0x0000799C
		public virtual void ApplyCurrentValues(ParameterValues currentValues)
		{
			if (currentValues.Count > 1 && !this.RasParameterField.AllowMultiValue)
			{
				object value = currentValues[currentValues.Count - 1];
				ParameterValues parameterValues = new ParameterValues();
				parameterValues.Add(value);
				base.RasDocument.DataDefController.ParameterFieldController.SetCurrentValues(this.RasParameterField.ReportName, this.RasParameterField.Name, ParameterConverter.DNETParameterValuesToEROMValues(parameterValues));
			}
			else
			{
				base.RasDocument.DataDefController.ParameterFieldController.SetCurrentValues(this.RasParameterField.ReportName, this.RasParameterField.Name, ParameterConverter.DNETParameterValuesToEROMValues(currentValues));
			}
			this.m_CurrentValues = null;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00008A53 File Offset: 0x00007A53
		public virtual void ApplyCurrentValues(IParameterValues currentValues)
		{
			base.RasDocument.DataDefController.ParameterFieldController.SetCurrentValues(this.RasParameterField.ReportName, this.RasParameterField.Name, ParameterConverter.DNETParameterValuesToEROMValues(currentValues));
			this.m_CurrentValues = null;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00008A90 File Offset: 0x00007A90
		public virtual void ApplyDefaultValues(ParameterValues defaultValue)
		{
			ParameterField parameterField = (ParameterField)this.RasParameterField.Clone(true);
			parameterField.DefaultValues = ParameterConverter.DNETParameterValuesToEROMValues(defaultValue);
			base.RasDocument.DataDefController.ParameterFieldController.Modify(this.RasParameterField, parameterField);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00008ADC File Offset: 0x00007ADC
		public virtual void ApplyDefaultValues(IParameterValues defaultValue)
		{
			ParameterField parameterField = (ParameterField)this.RasParameterField.Clone(true);
			parameterField.DefaultValues = ParameterConverter.DNETParameterValuesToEROMValues(defaultValue);
			base.RasDocument.DataDefController.ParameterFieldController.Modify(this.RasParameterField, parameterField);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00008B28 File Offset: 0x00007B28
		public virtual void ApplyMinMaxValues(object minValue, object maxValue)
		{
			ParameterField parameterField = (ParameterField)this.RasParameterField.Clone(true);
			if (minValue == null)
			{
				parameterField.MinimumValue = null;
			}
			else
			{
				if (parameterField.MinimumValue == null)
				{
					parameterField.MinimumValue = new ParameterFieldDiscreteValueClass();
				}
				parameterField.MinimumValue.Value = minValue;
			}
			if (maxValue == null)
			{
				parameterField.MaximumValue = null;
			}
			else
			{
				if (parameterField.MaximumValue == null)
				{
					parameterField.MaximumValue = new ParameterFieldDiscreteValueClass();
				}
				parameterField.MaximumValue.Value = maxValue;
			}
			base.RasDocument.DataDefController.ParameterFieldController.Modify(this.RasParameterField, parameterField);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00008BF0 File Offset: 0x00007BF0
		public virtual bool IsLinked()
		{
			bool result;
			if (this.ReportName.Equals(string.Empty))
			{
				result = false;
			}
			else
			{
				ISCRReportObjects reportObjectsByKind = base.RasDocument.ReportDefController.ReportObjectController.GetReportObjectsByKind(5);
				ISCRSubreportObject iscrsubreportObject = null;
				foreach (object obj in reportObjectsByKind)
				{
					ISCRSubreportObject iscrsubreportObject2 = (ISCRSubreportObject)obj;
					if (iscrsubreportObject2.SubreportName == this.ReportName)
					{
						iscrsubreportObject = iscrsubreportObject2;
						break;
					}
				}
				foreach (object obj2 in iscrsubreportObject.SubreportLinks)
				{
					ISCRSubreportLink iscrsubreportLink = (ISCRSubreportLink)obj2;
					if (string.Equals(this.FormulaName, iscrsubreportLink.LinkedParameterName))
					{
						return true;
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x0400008F RID: 143
		private ParameterValues m_CurrentValues = null;
	}
}
