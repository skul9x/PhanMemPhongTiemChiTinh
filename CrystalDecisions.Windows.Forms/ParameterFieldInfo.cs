using System;
using System.Collections;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x0200003E RID: 62
	internal class ParameterFieldInfo : ParameterField
	{
		// Token: 0x06000350 RID: 848 RVA: 0x00017828 File Offset: 0x00016828
		internal ParameterFieldInfo()
		{
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0001789C File Offset: 0x0001689C
		public ParameterFieldInfo(ParameterField paramFld) : base(paramFld)
		{
			this.storedDefaultValueIdx = -1;
			this.storedRngStartIdx = -1;
			this.storedRngEndIdx = -1;
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00017924 File Offset: 0x00016924
		public bool IsPassword()
		{
			return string.Compare(this.EditMask, "password", true) == 0;
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0001794C File Offset: 0x0001694C
		public bool IsDateOrTimeOrDatetime()
		{
			ParameterValueKind parameterValueKind = this.ParameterValueKind;
			return parameterValueKind == ParameterValueKind.DateParameter || parameterValueKind == ParameterValueKind.DateTimeParameter || parameterValueKind == ParameterValueKind.TimeParameter;
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00017980 File Offset: 0x00016980
		public bool IsKindOfDiscreteValue()
		{
			return this.DiscreteOrRangeKind != DiscreteOrRangeKind.RangeValue;
		}

		// Token: 0x06000355 RID: 853 RVA: 0x000179A0 File Offset: 0x000169A0
		public bool IsKindOfRangeValue()
		{
			return this.DiscreteOrRangeKind != DiscreteOrRangeKind.DiscreteValue;
		}

		// Token: 0x06000356 RID: 854 RVA: 0x000179C0 File Offset: 0x000169C0
		public bool UseDateTimePickers()
		{
			return this.IsDateOrTimeOrDatetime() && (this.DefaultValues.Count <= 0 || !this.pickFromDefaults);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00017A04 File Offset: 0x00016A04
		public bool ShowPickFromDefaults()
		{
			return this.DefaultValues.Count > 0 && this.IsDateOrTimeOrDatetime();
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00017A30 File Offset: 0x00016A30
		public bool ShowSetNullValue()
		{
			return this.EnableNullValue;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00017A48 File Offset: 0x00016A48
		private int IsValueWithinLimits(object val)
		{
			int result;
			if (this.ParameterValueKind == ParameterValueKind.BooleanParameter)
			{
				result = 0;
			}
			else if (this.ParameterValueKind == ParameterValueKind.StringParameter)
			{
				object minimumValue = this.MinimumValue;
				object maximumValue = this.MaximumValue;
				string sValue = (string)val;
				int codePointCount = SharedUtils.GetCodePointCount(sValue);
				if (minimumValue != null && Convert.ToInt32(minimumValue) > codePointCount)
				{
					result = -1;
				}
				else if (maximumValue != null && Convert.ToInt32(maximumValue) < codePointCount)
				{
					result = 1;
				}
				else
				{
					result = 0;
				}
			}
			else if (val is IComparable)
			{
				IComparable comparable = (IComparable)this.MinimumValue;
				IComparable comparable2 = (IComparable)this.MaximumValue;
				this.NormalizeParameterValues(val, ref comparable, ref comparable2);
				if (comparable != null && comparable.CompareTo(val) > 0)
				{
					result = -1;
				}
				else if (comparable2 != null && comparable2.CompareTo(val) < 0)
				{
					result = 1;
				}
				else
				{
					result = 0;
				}
			}
			else
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00017B70 File Offset: 0x00016B70
		private void NormalizeParameterValues(object val, ref IComparable min, ref IComparable max)
		{
			if (val != null)
			{
				if (this.ParameterValueKind == ParameterValueKind.TimeParameter)
				{
					DateTime dateTime = (DateTime)val;
					if (min != null)
					{
						DateTime dateTime2 = (DateTime)min;
						dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime2.Hour, dateTime2.Minute, dateTime2.Second);
						min = dateTime2;
					}
					if (max != null)
					{
						DateTime dateTime3 = (DateTime)max;
						dateTime3 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime3.Hour, dateTime3.Minute, dateTime3.Second);
						max = dateTime3;
					}
				}
				if (this.ParameterValueKind == ParameterValueKind.CurrencyParameter)
				{
					if (min is decimal)
					{
						min = Convert.ToDouble(min);
					}
					if (max is decimal)
					{
						max = Convert.ToDouble(max);
					}
				}
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600035B RID: 859 RVA: 0x00017C9C File Offset: 0x00016C9C
		internal string LocalizedParameterValueTypeString
		{
			get
			{
				string result = string.Empty;
				switch (this.ParameterValueKind)
				{
				case ParameterValueKind.NumberParameter:
					result = CRViewerSys.GetString("IDS_PT_NUMBER");
					break;
				case ParameterValueKind.CurrencyParameter:
					result = CRViewerSys.GetString("IDS_PT_CURRENCY");
					break;
				case ParameterValueKind.BooleanParameter:
					result = CRViewerSys.GetString("IDS_PT_BOOLEAN");
					break;
				case ParameterValueKind.DateParameter:
					result = CRViewerSys.GetString("IDS_PT_DATE");
					break;
				case ParameterValueKind.StringParameter:
					result = CRViewerSys.GetString("IDS_PT_STRING");
					break;
				case ParameterValueKind.DateTimeParameter:
					result = CRViewerSys.GetString("IDS_PT_DATETIME");
					break;
				case ParameterValueKind.TimeParameter:
					result = CRViewerSys.GetString("IDS_PT_TIME");
					break;
				}
				return result;
			}
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00017D40 File Offset: 0x00016D40
		public object GetDiscreteValueFromString(string discreteString)
		{
			object result = null;
			switch (this.ParameterValueKind)
			{
			case ParameterValueKind.NumberParameter:
				result = double.Parse(discreteString);
				break;
			case ParameterValueKind.CurrencyParameter:
				result = double.Parse(discreteString, NumberStyles.Currency);
				break;
			case ParameterValueKind.BooleanParameter:
				result = SharedUtils.GetBooleanValue(discreteString);
				break;
			case ParameterValueKind.DateParameter:
				result = DateTime.Parse(discreteString);
				break;
			case ParameterValueKind.StringParameter:
				result = string.Copy(discreteString);
				break;
			case ParameterValueKind.DateTimeParameter:
				result = DateTime.Parse(discreteString);
				break;
			case ParameterValueKind.TimeParameter:
				result = DateTime.Parse(discreteString);
				break;
			}
			return result;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00017DE4 File Offset: 0x00016DE4
		public bool Validate(object val, bool EnsureValueInBounds)
		{
			int num = 0;
			object obj;
			if (val is ParameterFieldValueInfo)
			{
				obj = ((ParameterFieldValueInfo)val).Value;
			}
			else
			{
				obj = val;
			}
			try
			{
				if (!this.EnableNullValue || obj != null)
				{
					if (EnsureValueInBounds)
					{
						num = this.IsValueWithinLimits(obj);
						if (num != 0)
						{
							throw new CrystalReportsException();
						}
					}
				}
			}
			catch
			{
				string text = string.Empty;
				string str = string.Empty;
				if (num == 0)
				{
					text = CRViewerSys.GetString("IDS_ERROR_PARAMETER_TYPE");
				}
				else
				{
					if (num == -1)
					{
						text = CRViewerSys.GetString("IDS_ERROR_PARAMETER_LESS_THAN_MIN");
					}
					else
					{
						text = CRViewerSys.GetString("IDS_ERROR_PARAMETER_GREATER_THAN_MAX");
					}
					if (this.ParameterValueKind == ParameterValueKind.StringParameter)
					{
						str = CRViewerSys.GetString("IDS_PROMPT_RANGE_STRING2", new object[]
						{
							this.FormatParameterValue(this.MinimumValue),
							this.FormatParameterValue(this.MaximumValue)
						});
					}
					else
					{
						str = CRViewerSys.GetString("IDS_PROMPT_RANGE2", new object[]
						{
							this.FormatParameterValue(this.MinimumValue),
							this.FormatParameterValue(this.MaximumValue)
						});
					}
					text += '\n';
					text += str;
				}
				MessageBox.Show(string.Format(text, this.LocalizedParameterValueTypeString));
				return false;
			}
			return true;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00017F74 File Offset: 0x00016F74
		public object Validate(string discreteString, bool ensureValueInBounds)
		{
			object obj = null;
			try
			{
				obj = this.GetDiscreteValueFromString(discreteString);
				if (!this.EnableNullValue || obj != null)
				{
					this.Validate(obj, ensureValueInBounds);
				}
			}
			catch
			{
				MessageBox.Show(string.Format(CRViewerSys.GetString("IDS_ERROR_PARAMETER_TYPE"), this.LocalizedParameterValueTypeString));
				return null;
			}
			return obj;
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00017FE8 File Offset: 0x00016FE8
		public bool ValidateRange(object rngStartValue, object rngEndValue)
		{
			string text = null;
			bool result;
			if (this.IsNoLowerLimit() || this.IsNoUpperLimit())
			{
				result = true;
			}
			else
			{
				switch (this.ParameterValueKind)
				{
				case ParameterValueKind.NumberParameter:
				case ParameterValueKind.CurrencyParameter:
					if (((IComparable)rngStartValue).CompareTo(rngEndValue) > 0)
					{
						text = "IDS_ERROR_PARAMETER_RANGE";
					}
					break;
				case ParameterValueKind.DateParameter:
				case ParameterValueKind.DateTimeParameter:
				case ParameterValueKind.TimeParameter:
					if ((DateTime)rngStartValue > (DateTime)rngEndValue)
					{
						text = "IDS_ERROR_PARAMETER_RANGE";
					}
					break;
				}
				if (text != null)
				{
					string @string = CRViewerSys.GetString(text);
					MessageBox.Show(@string);
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000360 RID: 864 RVA: 0x000180A8 File Offset: 0x000170A8
		public string FormatParameterValue(object objValue)
		{
			string result;
			if (objValue == null)
			{
				result = string.Empty;
			}
			else
			{
				string text = null;
				try
				{
					switch (this.ParameterValueKind)
					{
					case ParameterValueKind.NumberParameter:
						text = ((IConvertible)objValue).ToDouble(CultureInfo.CurrentCulture).ToString("N");
						goto IL_121;
					case ParameterValueKind.CurrencyParameter:
						text = ((IConvertible)objValue).ToDecimal(CultureInfo.CurrentCulture).ToString("N");
						goto IL_121;
					case ParameterValueKind.BooleanParameter:
					{
						Type type = objValue.GetType();
						if (type == typeof(bool))
						{
							text = SharedUtils.GetBooleanString((bool)objValue);
						}
						else
						{
							text = string.Empty;
						}
						goto IL_121;
					}
					case ParameterValueKind.DateParameter:
						text = ((DateTime)objValue).ToString("d");
						goto IL_121;
					case ParameterValueKind.DateTimeParameter:
						text = ((DateTime)objValue).ToString("G");
						goto IL_121;
					case ParameterValueKind.TimeParameter:
						text = ((DateTime)objValue).ToString("T");
						goto IL_121;
					}
					text = objValue.ToString();
					IL_121:;
				}
				catch (InvalidCastException)
				{
					return "";
				}
				result = text;
			}
			return result;
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0001820C File Offset: 0x0001720C
		public string GetDefaultValueString(int idx)
		{
			ParameterValues defaultValues = this.DefaultValues;
			object value = ((ParameterDiscreteValue)defaultValues[idx]).Value;
			return this.FormatParameterValue(value);
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00018240 File Offset: 0x00017240
		internal ArrayList DefaultValueDisplayItems
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				if (this.DefaultValues != null)
				{
					int count = this.DefaultValues.Count;
					for (int i = 0; i < count; i++)
					{
						ParameterDiscreteValue parameterDiscreteValue = null;
						if (this.DefaultValues[i] is ParameterDiscreteValue)
						{
							parameterDiscreteValue = (ParameterDiscreteValue)this.DefaultValues[i];
						}
						arrayList.Add(new ParameterFieldValueInfo(this.GetDefaultValueDisplayText(parameterDiscreteValue), parameterDiscreteValue.Value));
					}
				}
				return arrayList;
			}
		}

		// Token: 0x06000363 RID: 867 RVA: 0x000182D8 File Offset: 0x000172D8
		private string GetDefaultValueDisplayText(ParameterDiscreteValue discreteValue)
		{
			string value = this.FormatParameterValue(discreteValue.Value);
			string text = discreteValue.Description;
			if (text == null)
			{
				text = string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (this.DefaultValueDisplayType == DefaultValueDisplayType.DescriptionAndValue)
			{
				stringBuilder.Append(value);
				if (text.Length > 0)
				{
					stringBuilder.Append(" - ");
				}
			}
			stringBuilder.Append(text);
			return stringBuilder.ToString();
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00018360 File Offset: 0x00017360
		public bool IsNoLowerLimit()
		{
			return this.lowerBoundType == RangeBoundType.NoBound;
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0001837C File Offset: 0x0001737C
		public bool IsNoUpperLimit()
		{
			return this.upperBoundType == RangeBoundType.NoBound;
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00018398 File Offset: 0x00017398
		public bool IsIncludeStart()
		{
			return this.lowerBoundType == RangeBoundType.BoundInclusive;
		}

		// Token: 0x06000367 RID: 871 RVA: 0x000183B4 File Offset: 0x000173B4
		public bool IsIncludeEnd()
		{
			return this.upperBoundType == RangeBoundType.BoundInclusive;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x000183D0 File Offset: 0x000173D0
		public bool RangeLimitEnabled()
		{
			return this.MinimumValue != null || this.MaximumValue != null;
		}

		// Token: 0x04000229 RID: 553
		public int storedDefaultValueIdx = -1;

		// Token: 0x0400022A RID: 554
		public int storedRngStartIdx = -1;

		// Token: 0x0400022B RID: 555
		public int storedRngEndIdx = -1;

		// Token: 0x0400022C RID: 556
		public bool storedSetToNullFlag = false;

		// Token: 0x0400022D RID: 557
		public bool storedRngStartNoLowerLimit = false;

		// Token: 0x0400022E RID: 558
		public bool storedRngEndNoUpperLimit = false;

		// Token: 0x0400022F RID: 559
		public object storedDefaultValueObject = null;

		// Token: 0x04000230 RID: 560
		public object storedRngStartValueObject = null;

		// Token: 0x04000231 RID: 561
		public object storedRngEndValueObject = null;

		// Token: 0x04000232 RID: 562
		public RangeBoundType lowerBoundType = RangeBoundType.BoundInclusive;

		// Token: 0x04000233 RID: 563
		public RangeBoundType upperBoundType = RangeBoundType.BoundInclusive;

		// Token: 0x04000234 RID: 564
		public bool pickFromDefaults = true;

		// Token: 0x04000235 RID: 565
		public bool setValueToNull = false;
	}
}
