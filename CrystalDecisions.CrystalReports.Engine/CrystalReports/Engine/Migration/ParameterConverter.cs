using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine.Migration
{
	// Token: 0x02000075 RID: 117
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	internal class ParameterConverter
	{
		// Token: 0x0600047B RID: 1147 RVA: 0x000149B4 File Offset: 0x000139B4
		public static DefaultValueDisplayType EROMParameterDefaultValueDisplayTypeToDNETDefaultValueDisplayType(CrParameterDefaultValueDisplayTypeEnum eParameterDefaultValueDisplayType)
		{
			DefaultValueDisplayType result;
			try
			{
				result = ParameterConverter.sm_dnetDefaultValueDisplayTypes[eParameterDefaultValueDisplayType];
			}
			catch (IndexOutOfRangeException)
			{
				throw new ArgumentException();
			}
			return result;
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x000149E8 File Offset: 0x000139E8
		public static CrParameterDefaultValueDisplayTypeEnum DNETDefaultValueDisplayTypeToEROMParameterDefaultValueDisplayType(DefaultValueDisplayType eDefaultValueDisplayType)
		{
			CrParameterDefaultValueDisplayTypeEnum result;
			try
			{
				result = ParameterConverter.sm_eromParameterDefaultValueDisplayTypes[(int)eDefaultValueDisplayType];
			}
			catch (IndexOutOfRangeException)
			{
				throw new ArgumentException();
			}
			return result;
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00014A1C File Offset: 0x00013A1C
		public static DefaultValueSortMethod EROMParameterSortMethodToDNETDefaultValueSortMethod(CrParameterSortMethodEnum eParameterSortMethod)
		{
			DefaultValueSortMethod result;
			try
			{
				result = ParameterConverter.sm_dnetDefaultValueSortMethods[eParameterSortMethod];
			}
			catch (IndexOutOfRangeException)
			{
				throw new ArgumentException();
			}
			return result;
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00014A50 File Offset: 0x00013A50
		public static CrParameterSortMethodEnum DNETDefaultValueSortMethodToEROMParameterSortMethod(DefaultValueSortMethod eDefaultValueSortMethod)
		{
			CrParameterSortMethodEnum result;
			try
			{
				result = ParameterConverter.sm_eromParameterSortMethods[(int)eDefaultValueSortMethod];
			}
			catch (IndexOutOfRangeException)
			{
				throw new ArgumentException();
			}
			return result;
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00014A84 File Offset: 0x00013A84
		public static DefaultValueSortOrder EROMParameterSortOrderToDNETDefaultValueSortOrder(CrParameterSortOrderEnum eParameterSortOrder)
		{
			DefaultValueSortOrder result;
			try
			{
				result = ParameterConverter.sm_dnetDefaultValueSortOrders[eParameterSortOrder];
			}
			catch (IndexOutOfRangeException)
			{
				throw new ArgumentException();
			}
			return result;
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00014AB8 File Offset: 0x00013AB8
		public static CrParameterSortOrderEnum DNETDefaultValueSortOrderToEROMParameterSortOrder(DefaultValueSortOrder eDefaultValueSortOrder)
		{
			CrParameterSortOrderEnum result;
			try
			{
				result = ParameterConverter.sm_eromParameterSortOrders[(int)eDefaultValueSortOrder];
			}
			catch (IndexOutOfRangeException)
			{
				throw new ArgumentException();
			}
			return result;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00014AEC File Offset: 0x00013AEC
		public static ParameterType EROMParameterFieldTypeToDNETParameterType(CrParameterFieldTypeEnum eParameterFieldType)
		{
			ParameterType result;
			try
			{
				result = ParameterConverter.sm_dnetParameterTypes[eParameterFieldType];
			}
			catch (IndexOutOfRangeException)
			{
				throw new ArgumentException();
			}
			return result;
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00014B20 File Offset: 0x00013B20
		public static CrParameterFieldTypeEnum DNETParameterTypeToEROMParameterFieldType(ParameterType eParameterType)
		{
			CrParameterFieldTypeEnum result;
			try
			{
				result = ParameterConverter.sm_eromParameterFieldTypes[(int)eParameterType];
			}
			catch (IndexOutOfRangeException)
			{
				throw new ArgumentException();
			}
			return result;
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00014B54 File Offset: 0x00013B54
		public static DiscreteOrRangeKind EROMParameterValueRangeKindToDNETDiscreteOrRangeKind(CrParameterValueRangeKindEnum eParameterValueRangeKind)
		{
			DiscreteOrRangeKind result;
			try
			{
				result = ParameterConverter.sm_dnetDiscreteOrRangeKinds[eParameterValueRangeKind];
			}
			catch (IndexOutOfRangeException)
			{
				throw new ArgumentException();
			}
			return result;
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00014B88 File Offset: 0x00013B88
		public static CrParameterValueRangeKindEnum DNETDiscreteOrRangeKindToEROMParameterValueRangeKind(DiscreteOrRangeKind eDiscreteOrRangeKind)
		{
			CrParameterValueRangeKindEnum result;
			try
			{
				result = ParameterConverter.sm_eromParameterValueRangeKinds[(int)eDiscreteOrRangeKind];
			}
			catch (IndexOutOfRangeException)
			{
				throw new ArgumentException();
			}
			return result;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00014BBC File Offset: 0x00013BBC
		public static RangeBoundType EROMRangeValueBoundTypeToDNETRangeBoundType(CrRangeValueBoundTypeEnum eRangeValueBoundType)
		{
			RangeBoundType result;
			try
			{
				result = ParameterConverter.sm_dnetRangeBoundTypes[eRangeValueBoundType];
			}
			catch (IndexOutOfRangeException)
			{
				throw new ArgumentException();
			}
			return result;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00014BF0 File Offset: 0x00013BF0
		public static CrRangeValueBoundTypeEnum DNETRangeBoundTypeToEROMRangeValueBoundType(RangeBoundType eRangeBoundType)
		{
			CrRangeValueBoundTypeEnum result;
			try
			{
				result = ParameterConverter.sm_eromRangeValueBoundTypes[(int)eRangeBoundType];
			}
			catch (IndexOutOfRangeException)
			{
				throw new ArgumentException();
			}
			return result;
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00014C24 File Offset: 0x00013C24
		public static ParameterValueKind EROMFieldValueTypeToDNETParameterValueKind(CrFieldValueTypeEnum eFieldValueType)
		{
			ParameterValueKind result;
			try
			{
				if (eFieldValueType == 255)
				{
					throw new NotSupportedException();
				}
				ParameterValueKind parameterValueKind = ParameterConverter.sm_dnetParameterValueKinds[eFieldValueType];
				if (parameterValueKind < ParameterValueKind.NumberParameter)
				{
					throw new NotSupportedException();
				}
				result = parameterValueKind;
			}
			catch (IndexOutOfRangeException)
			{
				throw new ArgumentException();
			}
			return result;
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00014C84 File Offset: 0x00013C84
		public static CrFieldValueTypeEnum DNETParameterValueKindToEROMFieldValueType(ParameterValueKind eParameterValueKind)
		{
			CrFieldValueTypeEnum result;
			try
			{
				result = ParameterConverter.sm_eromFieldValueTypes[(int)eParameterValueKind];
			}
			catch (IndexOutOfRangeException)
			{
				throw new ArgumentException();
			}
			return result;
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00014CB8 File Offset: 0x00013CB8
		public static ISCRParameterFieldValue DNETParameterValueToEROMParameterFieldValue(ParameterValue dnetParamValue)
		{
			ISCRParameterFieldValue result;
			if (dnetParamValue is ParameterDiscreteValue)
			{
				ParameterDiscreteValue parameterDiscreteValue = (ParameterDiscreteValue)dnetParamValue;
				result = new ParameterFieldDiscreteValueClass
				{
					Description = parameterDiscreteValue.Description,
					Value = parameterDiscreteValue.Value
				};
			}
			else
			{
				if (!(dnetParamValue is ParameterRangeValue))
				{
					throw new ArgumentException();
				}
				ParameterRangeValue parameterRangeValue = (ParameterRangeValue)dnetParamValue;
				result = new ParameterFieldRangeValueClass
				{
					Description = parameterRangeValue.Description,
					BeginValue = parameterRangeValue.StartValue,
					EndValue = parameterRangeValue.EndValue,
					LowerBoundType = ParameterConverter.DNETRangeBoundTypeToEROMRangeValueBoundType(parameterRangeValue.LowerBoundType),
					UpperBoundType = ParameterConverter.DNETRangeBoundTypeToEROMRangeValueBoundType(parameterRangeValue.UpperBoundType)
				};
			}
			return result;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00014D80 File Offset: 0x00013D80
		public static ParameterValue EROMParameterFieldValueToDNETParameterValue(ISCRParameterFieldValue eromParamFieldValue)
		{
			ParameterValue result;
			if (eromParamFieldValue is ISCRParameterFieldDiscreteValue)
			{
				ISCRParameterFieldDiscreteValue iscrparameterFieldDiscreteValue = (ISCRParameterFieldDiscreteValue)eromParamFieldValue;
				ParameterDiscreteValue parameterDiscreteValue = new ParameterDiscreteValue();
				parameterDiscreteValue.Description = iscrparameterFieldDiscreteValue.Description;
				if (iscrparameterFieldDiscreteValue.Value is DBNull)
				{
					parameterDiscreteValue.Value = null;
				}
				else
				{
					parameterDiscreteValue.Value = iscrparameterFieldDiscreteValue.Value;
				}
				result = parameterDiscreteValue;
			}
			else
			{
				if (!(eromParamFieldValue is ISCRParameterFieldRangeValue))
				{
					throw new ArgumentException();
				}
				ISCRParameterFieldRangeValue iscrparameterFieldRangeValue = (ISCRParameterFieldRangeValue)eromParamFieldValue;
				ParameterRangeValue parameterRangeValue = new ParameterRangeValue();
				parameterRangeValue.Description = iscrparameterFieldRangeValue.Description;
				parameterRangeValue.LowerBoundType = ParameterConverter.EROMRangeValueBoundTypeToDNETRangeBoundType(iscrparameterFieldRangeValue.LowerBoundType);
				if (parameterRangeValue.LowerBoundType == RangeBoundType.NoBound)
				{
					parameterRangeValue.StartValue = null;
				}
				else
				{
					parameterRangeValue.StartValue = iscrparameterFieldRangeValue.BeginValue;
				}
				parameterRangeValue.UpperBoundType = ParameterConverter.EROMRangeValueBoundTypeToDNETRangeBoundType(iscrparameterFieldRangeValue.UpperBoundType);
				if (parameterRangeValue.UpperBoundType == RangeBoundType.NoBound)
				{
					parameterRangeValue.EndValue = null;
				}
				else
				{
					parameterRangeValue.EndValue = iscrparameterFieldRangeValue.EndValue;
				}
				result = parameterRangeValue;
			}
			return result;
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00014EB0 File Offset: 0x00013EB0
		public static Values DNETParameterValuesToEROMValues(ParameterValues dnetParamValues)
		{
			Values values = new ValuesClass();
			Values result;
			if (dnetParamValues == null || dnetParamValues.Count == 0)
			{
				result = values;
			}
			else
			{
				int count = dnetParamValues.Count;
				values.EnsureCapacity(count);
				for (int i = 0; i < count; i++)
				{
					ISCRParameterFieldValue iscrparameterFieldValue = ParameterConverter.DNETParameterValueToEROMParameterFieldValue(dnetParamValues[i]);
					values.Add(iscrparameterFieldValue);
				}
				result = values;
			}
			return result;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00014F24 File Offset: 0x00013F24
		public static Values DNETParameterValuesToEROMValues(IParameterValues dnetParamValues)
		{
			Values values = new ValuesClass();
			Values result;
			if (dnetParamValues == null || dnetParamValues.Count == 0)
			{
				result = values;
			}
			else
			{
				int count = dnetParamValues.Count;
				values.EnsureCapacity(count);
				for (int i = 0; i < count; i++)
				{
					ISCRParameterFieldValue iscrparameterFieldValue = ParameterConverter.DNETParameterValueToEROMParameterFieldValue(dnetParamValues[i]);
					values.Add(iscrparameterFieldValue);
				}
				result = values;
			}
			return result;
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00014F98 File Offset: 0x00013F98
		public static ParameterValues EROMValuesToDNETParameterValues(Values eromValues)
		{
			ParameterValues parameterValues = new ParameterValues();
			ParameterValues result;
			if (eromValues == null || eromValues.Count == 0)
			{
				result = parameterValues;
			}
			else
			{
				int count = eromValues.Count;
				parameterValues.Capacity = count;
				for (int i = 0; i < count; i++)
				{
					ParameterValue parameterValue = ParameterConverter.EROMParameterFieldValueToDNETParameterValue((ISCRParameterFieldValue)eromValues[i]);
					parameterValues.Add(parameterValue);
				}
				result = parameterValues;
			}
			return result;
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00015010 File Offset: 0x00014010
		public static ParameterFieldUsage EROMParameterFieldUsageToDNETParameterFieldUsage(CrParameterFieldUsageEnum eParameterFieldUsage)
		{
			ParameterFieldUsage result;
			try
			{
				result = ParameterConverter.sm_dnetParameterFieldUses[eParameterFieldUsage];
			}
			catch (IndexOutOfRangeException)
			{
				throw new ArgumentException();
			}
			return result;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00015044 File Offset: 0x00014044
		// Note: this type is marked as 'beforefieldinit'.
		static ParameterConverter()
		{
			CrParameterFieldUsageEnum[] array = new CrParameterFieldUsageEnum[4];
			array[0] = 4;
			array[1] = 1;
			array[2] = 2;
			ParameterConverter.sm_eromParameterFieldUses = array;
			ParameterConverter.sm_dnetParameterFieldUses = new ParameterFieldUsage[]
			{
				ParameterFieldUsage.CurrentValuesProvidedByServer,
				ParameterFieldUsage.InUse,
				ParameterFieldUsage.NotInUse,
				ParameterFieldUsage.Unknown
			};
		}

		// Token: 0x0400018E RID: 398
		private static CrParameterDefaultValueDisplayTypeEnum[] sm_eromParameterDefaultValueDisplayTypes = new CrParameterDefaultValueDisplayTypeEnum[]
		{
			default(CrParameterDefaultValueDisplayTypeEnum),
			1
		};

		// Token: 0x0400018F RID: 399
		private static DefaultValueDisplayType[] sm_dnetDefaultValueDisplayTypes = new DefaultValueDisplayType[]
		{
			DefaultValueDisplayType.Description,
			DefaultValueDisplayType.DescriptionAndValue
		};

		// Token: 0x04000190 RID: 400
		private static CrParameterSortMethodEnum[] sm_eromParameterSortMethods = new CrParameterSortMethodEnum[]
		{
			default(CrParameterSortMethodEnum),
			1
		};

		// Token: 0x04000191 RID: 401
		private static DefaultValueSortMethod[] sm_dnetDefaultValueSortMethods = new DefaultValueSortMethod[]
		{
			DefaultValueSortMethod.BasedOnValue,
			DefaultValueSortMethod.BasedOnDescription
		};

		// Token: 0x04000192 RID: 402
		private static CrParameterSortOrderEnum[] sm_eromParameterSortOrders = new CrParameterSortOrderEnum[]
		{
			default(CrParameterSortOrderEnum),
			1,
			2,
			3,
			4,
			3,
			4
		};

		// Token: 0x04000193 RID: 403
		private static DefaultValueSortOrder[] sm_dnetDefaultValueSortOrders = new DefaultValueSortOrder[]
		{
			DefaultValueSortOrder.NoSort,
			DefaultValueSortOrder.AlphabeticalAscending,
			DefaultValueSortOrder.AlphabeticalDescending,
			DefaultValueSortOrder.NumericAscending,
			DefaultValueSortOrder.NumericDescending,
			DefaultValueSortOrder.DateTimeAscending,
			DefaultValueSortOrder.DateTimeDescending
		};

		// Token: 0x04000194 RID: 404
		private static CrParameterFieldTypeEnum[] sm_eromParameterFieldTypes = new CrParameterFieldTypeEnum[]
		{
			default(CrParameterFieldTypeEnum),
			1,
			2,
			3,
			4
		};

		// Token: 0x04000195 RID: 405
		private static ParameterType[] sm_dnetParameterTypes = new ParameterType[]
		{
			ParameterType.ReportParameter,
			ParameterType.StoreProcedureParameter,
			ParameterType.QueryParameter,
			ParameterType.ConnectionParameter,
			ParameterType.MetaDataParameter
		};

		// Token: 0x04000196 RID: 406
		private static CrParameterValueRangeKindEnum[] sm_eromParameterValueRangeKinds = new CrParameterValueRangeKindEnum[]
		{
			1,
			default(CrParameterValueRangeKindEnum),
			2
		};

		// Token: 0x04000197 RID: 407
		private static DiscreteOrRangeKind[] sm_dnetDiscreteOrRangeKinds = new DiscreteOrRangeKind[]
		{
			DiscreteOrRangeKind.RangeValue,
			DiscreteOrRangeKind.DiscreteValue,
			DiscreteOrRangeKind.DiscreteAndRangeValue
		};

		// Token: 0x04000198 RID: 408
		private static CrRangeValueBoundTypeEnum[] sm_eromRangeValueBoundTypes = new CrRangeValueBoundTypeEnum[]
		{
			default(CrRangeValueBoundTypeEnum),
			1,
			2
		};

		// Token: 0x04000199 RID: 409
		private static RangeBoundType[] sm_dnetRangeBoundTypes = new RangeBoundType[]
		{
			RangeBoundType.NoBound,
			RangeBoundType.BoundExclusive,
			RangeBoundType.BoundInclusive
		};

		// Token: 0x0400019A RID: 410
		private static CrFieldValueTypeEnum[] sm_eromFieldValueTypes = new CrFieldValueTypeEnum[]
		{
			6,
			7,
			8,
			9,
			11,
			15,
			10
		};

		// Token: 0x0400019B RID: 411
		private static ParameterValueKind[] sm_dnetParameterValueKinds = new ParameterValueKind[]
		{
			(ParameterValueKind)(-1),
			(ParameterValueKind)(-1),
			(ParameterValueKind)(-1),
			(ParameterValueKind)(-1),
			(ParameterValueKind)(-1),
			(ParameterValueKind)(-1),
			ParameterValueKind.NumberParameter,
			ParameterValueKind.CurrencyParameter,
			ParameterValueKind.BooleanParameter,
			ParameterValueKind.DateParameter,
			ParameterValueKind.TimeParameter,
			ParameterValueKind.StringParameter,
			(ParameterValueKind)(-1),
			(ParameterValueKind)(-1),
			(ParameterValueKind)(-1),
			ParameterValueKind.DateTimeParameter,
			(ParameterValueKind)(-1),
			(ParameterValueKind)(-1),
			(ParameterValueKind)(-1),
			(ParameterValueKind)(-1),
			(ParameterValueKind)(-1),
			(ParameterValueKind)(-1),
			(ParameterValueKind)(-1),
			(ParameterValueKind)(-1),
			(ParameterValueKind)(-1),
			(ParameterValueKind)(-1)
		};

		// Token: 0x0400019C RID: 412
		private static CrParameterFieldUsageEnum[] sm_eromParameterFieldUses;

		// Token: 0x0400019D RID: 413
		private static ParameterFieldUsage[] sm_dnetParameterFieldUses;
	}
}
