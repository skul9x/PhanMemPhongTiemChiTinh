using System;
using System.Collections;
using System.Drawing;
using System.Globalization;
using Janus.Data;
using Janus.Windows.GridEX;

namespace Janus.Windows.FilterEditor
{
	// Token: 0x02000006 RID: 6
	internal class JNSC
	{
		// Token: 0x06000097 RID: 151 RVA: 0x00004AD8 File Offset: 0x00002CD8
		internal static string a(Janus.Data.LogicalOperator A_0, bool A_1, BuiltInTextList A_2)
		{
			switch (A_0)
			{
			case Janus.Data.LogicalOperator.Or:
				if (A_1)
				{
					return A_2[BuiltInText.OrNotOperator];
				}
				return A_2[BuiltInText.OrOperator];
			case Janus.Data.LogicalOperator.Xor:
				if (A_1)
				{
					return A_2[BuiltInText.XorNotOperator];
				}
				return A_2[BuiltInText.XorOperator];
			default:
				if (A_1)
				{
					return A_2[BuiltInText.AndNotOperator];
				}
				return A_2[BuiltInText.AndOperator];
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004B38 File Offset: 0x00002D38
		internal static string a(Janus.Data.ConditionOperator A_0, BuiltInTextList A_1)
		{
			switch (A_0)
			{
			case Janus.Data.ConditionOperator.Equal:
				return A_1[BuiltInText.Equal];
			case Janus.Data.ConditionOperator.NotEqual:
				return A_1[BuiltInText.NotEqual];
			case Janus.Data.ConditionOperator.GreaterThan:
				return A_1[BuiltInText.GreaterThan];
			case Janus.Data.ConditionOperator.LessThan:
				return A_1[BuiltInText.LessThan];
			case Janus.Data.ConditionOperator.GreaterThanOrEqualTo:
				return A_1[BuiltInText.GreaterThanOrEqualTo];
			case Janus.Data.ConditionOperator.LessThanOrEqualTo:
				return A_1[BuiltInText.LessThanOrEqualTo];
			case Janus.Data.ConditionOperator.Between:
				return A_1[BuiltInText.Between];
			case Janus.Data.ConditionOperator.NotBetween:
				return A_1[BuiltInText.NotBetween];
			case Janus.Data.ConditionOperator.Contains:
				return A_1[BuiltInText.Contains];
			case Janus.Data.ConditionOperator.NotContains:
				return A_1[BuiltInText.NotContains];
			case Janus.Data.ConditionOperator.BeginsWith:
				return A_1[BuiltInText.BeginsWith];
			case Janus.Data.ConditionOperator.EndsWith:
				return A_1[BuiltInText.EndsWith];
			case Janus.Data.ConditionOperator.IsNull:
				return A_1[BuiltInText.IsNull];
			case Janus.Data.ConditionOperator.NotIsNull:
				return A_1[BuiltInText.NotIsNull];
			case Janus.Data.ConditionOperator.IsEmpty:
				return A_1[BuiltInText.IsEmpty];
			case Janus.Data.ConditionOperator.NotIsEmpty:
				return A_1[BuiltInText.NotIsEmpty];
			case Janus.Data.ConditionOperator.In:
				return A_1[BuiltInText.In];
			case Janus.Data.ConditionOperator.NotIn:
				return A_1[BuiltInText.NotIn];
			default:
				return global::a.a("");
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004C40 File Offset: 0x00002E40
		internal static int a(object A_0, object A_1, IComparer A_2, bool A_3)
		{
			int result = 0;
			if (A_0 != null && A_0 != DBNull.Value)
			{
				Type.GetTypeCode(A_0.GetType());
			}
			if (A_0 != null && A_0.GetType().IsArray)
			{
				return 1;
			}
			if (A_1 != null && A_1.GetType().IsArray)
			{
				return -1;
			}
			try
			{
				if (A_2 == null)
				{
					if (A_0 == DBNull.Value)
					{
						A_0 = null;
					}
					if (A_1 == DBNull.Value)
					{
						A_1 = null;
					}
					if (A_0 is string && A_1 is string)
					{
						result = string.Compare((string)A_0, (string)A_1, A_3, CultureInfo.CurrentCulture);
					}
					else if (A_0 != null)
					{
						if (A_1 != null)
						{
							if (A_0 is IComparable)
							{
								if (A_1.GetType() == A_0.GetType())
								{
									result = ((IComparable)A_0).CompareTo(A_1);
									goto IL_EF;
								}
								try
								{
									object obj = Convert.ChangeType(A_1, A_0.GetType());
									result = ((IComparable)A_0).CompareTo(obj);
									goto IL_EF;
								}
								catch
								{
									result = 1;
									goto IL_EF;
								}
							}
							if (A_0 == A_1)
							{
								result = 0;
							}
							else
							{
								result = 1;
							}
						}
						else
						{
							result = 1;
						}
					}
					else if (A_1 != null)
					{
						result = -1;
					}
				}
				else
				{
					result = A_2.Compare(A_0, A_1);
				}
				IL_EF:;
			}
			catch
			{
				result = 1;
			}
			return result;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00004D60 File Offset: 0x00002F60
		internal static NumericEditValueType a(TypeCode A_0)
		{
			switch (A_0)
			{
			case TypeCode.SByte:
				return NumericEditValueType.SByte;
			case TypeCode.Byte:
				return NumericEditValueType.Byte;
			case TypeCode.Int16:
				return NumericEditValueType.Int16;
			case TypeCode.UInt16:
				return NumericEditValueType.UInt16;
			case TypeCode.Int32:
				return NumericEditValueType.Int32;
			case TypeCode.UInt32:
				return NumericEditValueType.UInt32;
			case TypeCode.Int64:
				return NumericEditValueType.Int64;
			case TypeCode.UInt64:
				return NumericEditValueType.UInt64;
			case TypeCode.Single:
				return NumericEditValueType.Single;
			case TypeCode.Double:
				return NumericEditValueType.Double;
			case TypeCode.Decimal:
				return NumericEditValueType.Decimal;
			default:
				return NumericEditValueType.Int32;
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004DC4 File Offset: 0x00002FC4
		public static Bitmap a(Bitmap A_0)
		{
			Bitmap result;
			try
			{
				if (A_0 != null)
				{
					A_0.MakeTransparent(Color.Magenta);
				}
				result = A_0;
			}
			catch
			{
				result = null;
			}
			return result;
		}
	}
}
