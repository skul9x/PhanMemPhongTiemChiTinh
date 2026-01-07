using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200023A RID: 570
	public class ParameterValueParser
	{
		// Token: 0x06000DF3 RID: 3571 RVA: 0x00039264 File Offset: 0x00038264
		private static object ConvertDate(string val)
		{
			object result;
			if (val == null || val.Equals(ParameterValueParser.PARAM_EMPTY))
			{
				result = null;
			}
			else
			{
				string[] array = val.Split(ParameterValueParser.DATETIME_DELIMITORS);
				if (array.Length != 5 || !array[0].Equals(ParameterValueParser.DATE))
				{
					throw new FormatException();
				}
				result = new DateTime(int.Parse(array[1]), int.Parse(array[2]), int.Parse(array[3]));
			}
			return result;
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x000392E8 File Offset: 0x000382E8
		private static object ConvertDateTime(string val)
		{
			object result;
			if (val == null || val.Equals(ParameterValueParser.PARAM_EMPTY))
			{
				result = null;
			}
			else
			{
				string[] array = val.Split(ParameterValueParser.DATETIME_DELIMITORS);
				if (array.Length != 8 || !array[0].Equals(ParameterValueParser.DATETIME))
				{
					throw new FormatException();
				}
				result = new DateTime(int.Parse(array[1]), int.Parse(array[2]), int.Parse(array[3]), int.Parse(array[4]), int.Parse(array[5]), int.Parse(array[6]));
			}
			return result;
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x00039384 File Offset: 0x00038384
		private static object ConvertTime(string val)
		{
			object result;
			if (val == null || val.Equals(ParameterValueParser.PARAM_EMPTY))
			{
				result = null;
			}
			else
			{
				string[] array = val.Split(ParameterValueParser.DATETIME_DELIMITORS);
				if (array.Length != 5 || !array[0].Equals(ParameterValueParser.TIME))
				{
					throw new FormatException();
				}
				result = new DateTime(1899, 12, 30, int.Parse(array[1]), int.Parse(array[2]), int.Parse(array[3]));
			}
			return result;
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x00039410 File Offset: 0x00038410
		private static object ConvertNumber(string val)
		{
			object result;
			if (val == null || val.Equals(ParameterValueParser.PARAM_EMPTY))
			{
				result = null;
			}
			else
			{
				result = double.Parse(val, SharedUtils.GetClientCulture().NumberFormat);
			}
			return result;
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x00039454 File Offset: 0x00038454
		private static object ConvertBoolean(string val)
		{
			object result;
			if (val == null || val.Equals(ParameterValueParser.PARAM_EMPTY))
			{
				result = null;
			}
			else
			{
				result = val.Equals("-1");
			}
			return result;
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x0003949C File Offset: 0x0003849C
		private static object ConvertValue(ParameterValue paramValue, ParameterValueKind fType, string val)
		{
			if (paramValue == null)
			{
			}
			object result;
			if (val == null || val.Equals(ParameterValueParser.PARAM_EMPTY) || val.Equals(ParameterValueParser.PARAM_NULL))
			{
				result = null;
			}
			else
			{
				switch (fType)
				{
				case ParameterValueKind.NumberParameter:
					return ParameterValueParser.ConvertNumber(val);
				case ParameterValueKind.CurrencyParameter:
					return ParameterValueParser.ConvertNumber(val);
				case ParameterValueKind.BooleanParameter:
					return ParameterValueParser.ConvertBoolean(val);
				case ParameterValueKind.DateParameter:
					return ParameterValueParser.ConvertDate(val);
				case ParameterValueKind.DateTimeParameter:
					return ParameterValueParser.ConvertDateTime(val);
				case ParameterValueKind.TimeParameter:
					return ParameterValueParser.ConvertTime(val);
				}
				result = val;
			}
			return result;
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x00039544 File Offset: 0x00038544
		private static RangeBoundType GetLowerBoundType(string val)
		{
			if (val != null)
			{
				if (val == "[")
				{
					return RangeBoundType.BoundInclusive;
				}
				if (val == "(")
				{
					return RangeBoundType.BoundExclusive;
				}
			}
			return RangeBoundType.NoBound;
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x00039580 File Offset: 0x00038580
		private static RangeBoundType GetUpperBoundType(string val)
		{
			if (val != null)
			{
				if (val == "]")
				{
					return RangeBoundType.BoundInclusive;
				}
				if (val == ")")
				{
					return RangeBoundType.BoundExclusive;
				}
			}
			return RangeBoundType.NoBound;
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x000395BC File Offset: 0x000385BC
		private static bool IsRangeValue(string val)
		{
			return val != null && val.IndexOf(ParameterValueParser.PARAM_RANGE_SEPARATOR) > 0;
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x000395E4 File Offset: 0x000385E4
		private static bool IsValueWithinLimits(ParameterField field, object val)
		{
			bool result;
			if (field.ParameterValueKind == ParameterValueKind.BooleanParameter)
			{
				result = true;
			}
			else if (field.ParameterValueKind == ParameterValueKind.StringParameter)
			{
				object minimumValue = field.MinimumValue;
				object maximumValue = field.MaximumValue;
				if (minimumValue != null || maximumValue != null)
				{
					int length = ((string)val).Length;
					result = ((minimumValue == null || Convert.ToInt32(minimumValue) <= length) && (maximumValue == null || Convert.ToInt32(maximumValue) >= length));
				}
				else
				{
					result = true;
				}
			}
			else if (val is IComparable)
			{
				IComparable comparable = (IComparable)field.MinimumValue;
				IComparable comparable2 = (IComparable)field.MaximumValue;
				ParameterValueParser.NormalizeParameterValues(field, val, ref comparable, ref comparable2);
				result = ((comparable == null && comparable2 == null) || ((comparable == null || comparable.CompareTo(val) <= 0) && (comparable2 == null || comparable2.CompareTo(val) >= 0)));
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x000396F8 File Offset: 0x000386F8
		private static void NormalizeParameterValues(ParameterField field, object val, ref IComparable min, ref IComparable max)
		{
			if (val != null)
			{
				if (field.ParameterValueKind == ParameterValueKind.TimeParameter)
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
				if (field.ParameterValueKind == ParameterValueKind.CurrencyParameter)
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

		// Token: 0x06000DFE RID: 3582 RVA: 0x00039824 File Offset: 0x00038824
		private static string[] GetRangeParts(string val)
		{
			string[] result;
			try
			{
				string[] array = new string[4];
				int num = val.IndexOf(ParameterValueParser.PARAM_RANGE_SEPARATOR);
				int num2 = num + ParameterValueParser.SEPARATOR_LEN;
				int num3 = val.IndexOfAny(ParameterValueParser.RANGE_PREFIXES);
				int num4 = val.LastIndexOfAny(ParameterValueParser.RANGE_SUFFIXES);
				array[0] = val.Substring(num3, 1);
				array[1] = val.Substring(num3 + 1, num - num3 - 1);
				array[2] = val.Substring(num2, num4 - num2);
				array[3] = val.Substring(num4, 1);
				result = array;
			}
			catch (ArgumentOutOfRangeException)
			{
				throw new FormatException();
			}
			return result;
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x000398C0 File Offset: 0x000388C0
		public static ParameterValue Parse(ParameterField field, string val)
		{
			ParameterValueKind parameterValueKind = field.ParameterValueKind;
			ParameterValue result;
			try
			{
				if (ParameterValueParser.IsRangeValue(val))
				{
					string[] rangeParts = ParameterValueParser.GetRangeParts(val);
					ParameterRangeValue parameterRangeValue = new ParameterRangeValue();
					parameterRangeValue.LowerBoundType = ParameterValueParser.GetLowerBoundType(rangeParts[0]);
					parameterRangeValue.StartValue = ((parameterRangeValue.LowerBoundType == RangeBoundType.NoBound) ? null : ParameterValueParser.ConvertValue(parameterRangeValue, parameterValueKind, rangeParts[1]));
					parameterRangeValue.UpperBoundType = ParameterValueParser.GetUpperBoundType(rangeParts[3]);
					parameterRangeValue.EndValue = ((parameterRangeValue.UpperBoundType == RangeBoundType.NoBound) ? null : ParameterValueParser.ConvertValue(parameterRangeValue, parameterValueKind, rangeParts[2]));
					if ((parameterRangeValue.LowerBoundType != RangeBoundType.NoBound || field.MinimumValue != null) && (parameterRangeValue.LowerBoundType == RangeBoundType.NoBound || !ParameterValueParser.IsValueWithinLimits(field, parameterRangeValue.StartValue)))
					{
						result = null;
					}
					else if ((parameterRangeValue.UpperBoundType != RangeBoundType.NoBound || field.MaximumValue != null) && (parameterRangeValue.UpperBoundType == RangeBoundType.NoBound || !ParameterValueParser.IsValueWithinLimits(field, parameterRangeValue.EndValue)))
					{
						result = null;
					}
					else
					{
						result = parameterRangeValue;
					}
				}
				else
				{
					ParameterDiscreteValue parameterDiscreteValue = new ParameterDiscreteValue();
					parameterDiscreteValue.Value = ParameterValueParser.ConvertValue(parameterDiscreteValue, parameterValueKind, val);
					if ((parameterDiscreteValue.Value == null && field.EnableNullValue) || (parameterDiscreteValue.Value != null && ParameterValueParser.IsValueWithinLimits(field, parameterDiscreteValue.Value)))
					{
						result = parameterDiscreteValue;
					}
					else
					{
						result = null;
					}
				}
			}
			catch (FormatException)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x00039A78 File Offset: 0x00038A78
		// Note: this type is marked as 'beforefieldinit'.
		static ParameterValueParser()
		{
			char[] range_DELIMITORS = new char[1];
			ParameterValueParser.RANGE_DELIMITORS = range_DELIMITORS;
			ParameterValueParser.SEPARATOR_LEN = ParameterValueParser.PARAM_RANGE_SEPARATOR.Length;
		}

		// Token: 0x0400134C RID: 4940
		private static string DATE = "Date";

		// Token: 0x0400134D RID: 4941
		private static string DATETIME = "DateTime";

		// Token: 0x0400134E RID: 4942
		private static string TIME = "Time";

		// Token: 0x0400134F RID: 4943
		private static char[] DATETIME_DELIMITORS = new char[]
		{
			'(',
			',',
			')'
		};

		// Token: 0x04001350 RID: 4944
		private static string PARAM_RANGE_SEPARATOR = "_crRANGE_";

		// Token: 0x04001351 RID: 4945
		private static string PARAM_NULL = "_crNULL_";

		// Token: 0x04001352 RID: 4946
		private static string PARAM_EMPTY = "_crEMPTY_";

		// Token: 0x04001353 RID: 4947
		private static char[] RANGE_PREFIXES = new char[]
		{
			'{',
			'[',
			'('
		};

		// Token: 0x04001354 RID: 4948
		private static char[] RANGE_SUFFIXES = new char[]
		{
			')',
			']',
			'}'
		};

		// Token: 0x04001355 RID: 4949
		private static char[] RANGE_DELIMITORS;

		// Token: 0x04001356 RID: 4950
		private static int SEPARATOR_LEN;
	}
}
