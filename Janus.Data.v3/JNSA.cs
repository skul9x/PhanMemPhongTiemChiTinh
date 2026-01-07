using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace Janus.Data
{
	// Token: 0x02000008 RID: 8
	internal class JNSA
	{
		// Token: 0x0600002D RID: 45 RVA: 0x00002686 File Offset: 0x00001686
		internal static bool a(object A_0)
		{
			return A_0 == null || A_0 is IList || A_0 is IListSource;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000026A4 File Offset: 0x000016A4
		public static object a(object A_0, string A_1)
		{
			int num = A_1.IndexOf(global::a.a("ᒗ"));
			string name;
			if (num == -1)
			{
				name = A_1;
			}
			else
			{
				name = A_1.Substring(0, num);
			}
			object obj = null;
			if (A_0 != null)
			{
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(A_0);
				if (properties != null)
				{
					PropertyDescriptor propertyDescriptor = properties.Find(name, true);
					if (propertyDescriptor != null)
					{
						obj = propertyDescriptor.GetValue(A_0);
						if (num >= 0)
						{
							return JNSA.a(obj, A_1.Substring(num + 1));
						}
					}
				}
			}
			return obj;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000270E File Offset: 0x0000170E
		public static void a(CultureInfo A_0, object A_1, PropertyDescriptor A_2, string A_3, object A_4)
		{
			if (A_1 != null)
			{
				if (A_2 == null)
				{
					JNSA.a(A_0, A_1, A_3, A_4);
					return;
				}
				if (!A_2.IsReadOnly)
				{
					A_4 = JNSA.a(A_0, A_4, A_2.PropertyType);
					A_2.SetValue(A_1, A_4);
				}
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002744 File Offset: 0x00001744
		public static object a(object A_0, PropertyDescriptor A_1, string A_2)
		{
			if (A_0 != null && !(A_0 is JNSG))
			{
				if (A_1 != null)
				{
					try
					{
						object obj = A_1.GetValue(A_0);
						if (obj != null && obj.GetType() != A_1.PropertyType)
						{
							obj = JNSA.a(null, obj, A_1.PropertyType);
						}
						return obj;
					}
					catch
					{
					}
				}
				if (A_1 == null || (!A_0.GetType().IsAssignableFrom(A_1.ComponentType) && !A_1.ComponentType.IsAssignableFrom(A_0.GetType())))
				{
					return JNSA.a(A_0, A_2);
				}
				try
				{
					return A_1.GetValue(A_0);
				}
				catch
				{
					return null;
				}
			}
			return null;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000027EC File Offset: 0x000017EC
		public static object a(CultureInfo A_0, object A_1, Type A_2)
		{
			object obj = null;
			if (A_1 != null && A_1 != DBNull.Value && A_1.GetType() != A_2)
			{
				string text = A_1 as string;
				if (text != null)
				{
					if (text.Length != 0)
					{
						obj = JNSA.a(A_0, text, A_2);
					}
				}
				else if (A_2.IsAssignableFrom(A_1.GetType()))
				{
					obj = A_1;
				}
				else
				{
					if (A_1 != null && A_1.GetType().IsEnum && Enum.GetUnderlyingType(A_1.GetType()) == A_1.GetType())
					{
						EnumConverter enumConverter = new EnumConverter(A_2);
						return enumConverter.ConvertFrom(A_1);
					}
					obj = JNSA.b(A_0, A_1, A_2);
					if (obj == null)
					{
						obj = Convert.ChangeType(A_1, A_2);
					}
				}
			}
			else
			{
				obj = A_1;
			}
			return obj;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002890 File Offset: 0x00001890
		public static void a(CultureInfo A_0, object A_1, string A_2, object A_3)
		{
			int num = A_2.IndexOf(global::a.a("ᒗ"));
			string name;
			if (num == -1)
			{
				name = A_2;
			}
			else
			{
				name = A_2.Substring(0, num);
			}
			if (A_1 != null)
			{
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(A_1);
				if (properties != null)
				{
					PropertyDescriptor propertyDescriptor = properties.Find(name, true);
					if (propertyDescriptor != null)
					{
						if (num >= 0)
						{
							A_1 = propertyDescriptor.GetValue(A_1);
							JNSA.a(A_0, A_1, A_2.Substring(num + 1), A_3);
							return;
						}
						if (!propertyDescriptor.IsReadOnly)
						{
							A_3 = JNSA.a(A_0, A_3, propertyDescriptor.PropertyType);
							propertyDescriptor.SetValue(A_1, A_3);
						}
					}
				}
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002918 File Offset: 0x00001918
		internal static object b(CultureInfo A_0, object A_1, Type A_2)
		{
			if (A_1 != null && A_1 != DBNull.Value && A_2.IsEnum)
			{
				Array values = Enum.GetValues(A_2);
				foreach (object obj in values)
				{
					if (JNSA.a(null, obj, A_1.GetType()).Equals(A_1))
					{
						return obj;
					}
				}
			}
			object[] customAttributes = A_2.GetCustomAttributes(typeof(TypeConverterAttribute), false);
			if (A_1 != null && customAttributes.Length > 0)
			{
				TypeConverterAttribute typeConverterAttribute = (TypeConverterAttribute)customAttributes[0];
				Type type = Type.GetType(((TypeConverterAttribute)customAttributes[0]).ConverterTypeName);
				TypeConverter typeConverter = (TypeConverter)Activator.CreateInstance(type, false);
				if (typeConverter.CanConvertFrom(A_1.GetType()))
				{
					return typeConverter.ConvertFrom(null, A_0, A_1);
				}
			}
			return null;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002A08 File Offset: 0x00001A08
		internal static object a(CultureInfo A_0, string A_1, Type A_2)
		{
			if (A_2.IsEnum)
			{
				try
				{
					return Enum.Parse(A_2, A_1, true);
				}
				catch
				{
				}
			}
			if (!A_2.IsGenericType || A_2.GetGenericTypeDefinition() != typeof(Nullable<>))
			{
				switch (Type.GetTypeCode(A_2))
				{
				case TypeCode.Object:
				{
					if (A_2 == typeof(TimeSpan))
					{
						return TimeSpan.Parse(A_1);
					}
					if (A_2 == typeof(Guid))
					{
						return new Guid(A_1);
					}
					object obj = JNSA.b(A_0, A_1, A_2);
					if (obj != null)
					{
						return obj;
					}
					return A_1;
				}
				case TypeCode.Boolean:
					if (string.Compare(A_1, bool.TrueString, true, CultureInfo.InvariantCulture) == 0)
					{
						return true;
					}
					if (string.Compare(A_1, bool.FalseString, true, CultureInfo.InvariantCulture) == 0)
					{
						return false;
					}
					throw new InvalidCastException();
				case TypeCode.Int16:
					return short.Parse(A_1, NumberStyles.Integer, A_0.NumberFormat);
				case TypeCode.UInt16:
					return ushort.Parse(A_1, NumberStyles.Integer, A_0.NumberFormat);
				case TypeCode.Int32:
					return int.Parse(A_1, NumberStyles.Integer, A_0.NumberFormat);
				case TypeCode.UInt32:
					return uint.Parse(A_1, NumberStyles.Integer, A_0.NumberFormat);
				case TypeCode.Int64:
					return long.Parse(A_1, NumberStyles.Integer, A_0.NumberFormat);
				case TypeCode.UInt64:
					return ulong.Parse(A_1, NumberStyles.Integer, A_0.NumberFormat);
				case TypeCode.Single:
					return float.Parse(A_1, NumberStyles.Float, A_0.NumberFormat);
				case TypeCode.Double:
					return double.Parse(A_1, NumberStyles.Float, A_0.NumberFormat);
				case TypeCode.Decimal:
					return decimal.Parse(A_1, NumberStyles.Currency, A_0.NumberFormat);
				case TypeCode.DateTime:
					return DateTime.Parse(A_1, A_0.DateTimeFormat, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.NoCurrentDateDefault);
				}
				return Convert.ChangeType(A_1, A_2);
			}
			Type[] genericArguments = A_2.GetGenericArguments();
			if (genericArguments.Length == 1)
			{
				Type a_ = genericArguments[0];
				return JNSA.a(A_0, A_1, a_);
			}
			return new InvalidCastException();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002C20 File Offset: 0x00001C20
		internal static CultureInfo a(DataSourceManager A_0)
		{
			if (A_0 != null)
			{
				return A_0.CurrentCulture;
			}
			return CultureInfo.CurrentCulture;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002C34 File Offset: 0x00001C34
		private static object b(CultureInfo A_0, string A_1, Type A_2)
		{
			object[] customAttributes = A_2.GetCustomAttributes(typeof(TypeConverterAttribute), false);
			if (customAttributes.Length > 0)
			{
				TypeConverterAttribute typeConverterAttribute = (TypeConverterAttribute)customAttributes[0];
				Type type = Type.GetType(((TypeConverterAttribute)customAttributes[0]).ConverterTypeName);
				TypeConverter typeConverter = (TypeConverter)Activator.CreateInstance(type, false);
				if (typeConverter.CanConvertFrom(typeof(string)))
				{
					return typeConverter.ConvertFrom(null, A_0, A_1);
				}
			}
			return null;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002CA4 File Offset: 0x00001CA4
		private static bool a(Type A_0)
		{
			TypeCode typeCode = Type.GetTypeCode(A_0);
			switch (typeCode)
			{
			case TypeCode.Empty:
			case TypeCode.Object:
			case TypeCode.DBNull:
				break;
			default:
				switch (typeCode)
				{
				case TypeCode.DateTime:
				case TypeCode.String:
					return false;
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002CE4 File Offset: 0x00001CE4
		private static bool a(object A_0, Type A_1)
		{
			if (A_0 == null)
			{
				return false;
			}
			if (A_0 == DBNull.Value)
			{
				return false;
			}
			if (A_0 is string)
			{
				string text = A_0 as string;
				switch (Type.GetTypeCode(A_1))
				{
				case TypeCode.Boolean:
				{
					bool flag = false;
					return bool.TryParse(text, out flag);
				}
				case TypeCode.Char:
				{
					char c = ' ';
					return char.TryParse(text, out c);
				}
				case TypeCode.SByte:
				{
					sbyte b = 0;
					return sbyte.TryParse(text, out b);
				}
				case TypeCode.Byte:
				{
					byte b2 = 0;
					return byte.TryParse(text, out b2);
				}
				case TypeCode.Int16:
				{
					short num = 0;
					return short.TryParse(text, out num);
				}
				case TypeCode.UInt16:
				{
					ushort num2 = 0;
					return ushort.TryParse(text, out num2);
				}
				case TypeCode.Int32:
				{
					int num3 = 0;
					return int.TryParse(text, out num3);
				}
				case TypeCode.UInt32:
				{
					uint num4 = 0U;
					return uint.TryParse(text, out num4);
				}
				case TypeCode.Int64:
				{
					long num5 = 0L;
					return long.TryParse(text, out num5);
				}
				case TypeCode.UInt64:
				{
					ulong num6 = 0UL;
					return ulong.TryParse(text, out num6);
				}
				case TypeCode.Single:
				{
					float num7 = 0f;
					return float.TryParse(text, out num7);
				}
				case TypeCode.Double:
				{
					double num8 = 0.0;
					return double.TryParse(text, out num8);
				}
				case TypeCode.Decimal:
				{
					decimal num9 = 0m;
					return decimal.TryParse(text, out num9);
				}
				case TypeCode.DateTime:
				{
					DateTime minValue = DateTime.MinValue;
					return DateTime.TryParse(text, out minValue);
				}
				case TypeCode.String:
					return true;
				}
				return false;
			}
			return (JNSA.a(A_0.GetType()) && JNSA.a(A_1)) || A_1 == typeof(string);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002E50 File Offset: 0x00001E50
		public static bool b(object A_0)
		{
			bool result;
			try
			{
				if (A_0 == null)
				{
					result = false;
				}
				else if (A_0 == DBNull.Value)
				{
					result = false;
				}
				else if (A_0 is string)
				{
					result = false;
				}
				else
				{
					Convert.ToDecimal(A_0);
					result = true;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002EA0 File Offset: 0x00001EA0
		private JNSA()
		{
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002EA8 File Offset: 0x00001EA8
		public static bool c(object A_0)
		{
			return A_0 == null || Convert.IsDBNull(A_0);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002EBC File Offset: 0x00001EBC
		public static int a(CultureInfo A_0, object A_1, object A_2, IComparer A_3, bool A_4, bool A_5)
		{
			int result = 0;
			try
			{
				if (A_3 == null)
				{
					if (A_1 == null)
					{
						A_1 = DBNull.Value;
					}
					if (A_2 == null)
					{
						A_2 = DBNull.Value;
					}
					string text = A_1 as string;
					string text2 = A_2 as string;
					if (text != null && text2 != null)
					{
						result = string.Compare(text, text2, A_4, A_0);
					}
					else if (A_1 != DBNull.Value)
					{
						if (A_2 != DBNull.Value)
						{
							IComparable comparable = A_1 as IComparable;
							if (comparable != null)
							{
								if (A_2.GetType() == A_1.GetType())
								{
									result = comparable.CompareTo(A_2);
								}
								else if (A_5)
								{
									if (A_1 is bool && A_2 is string)
									{
										text2 = ((string)A_2).ToUpper();
										if (text2 == global::a.a("ᒙ"))
										{
											A_2 = false;
										}
										else if (text2 == bool.FalseString.ToUpper())
										{
											A_2 = false;
										}
										else if (text2 == bool.TrueString.ToUpper())
										{
											A_2 = true;
										}
										else
										{
											if (!(text2 == global::a.a("ᒚ")) && !(text2 == global::a.a("ᒖᒚ")))
											{
												return 1;
											}
											A_2 = true;
										}
										return ((IComparable)A_1).CompareTo(A_2);
									}
									if (A_1 is IConvertible && A_2 is IConvertible)
									{
										try
										{
											if (JNSA.a(A_2, A_1.GetType()))
											{
												if (A_1.GetType().IsEnum && A_2.GetType() == Enum.GetUnderlyingType(A_1.GetType()))
												{
													A_1 = Convert.ChangeType(A_1, A_2.GetType());
													result = ((IComparable)A_1).CompareTo(A_2);
												}
												else
												{
													A_2 = Convert.ChangeType(A_2, A_1.GetType());
													result = comparable.CompareTo(A_2);
												}
											}
											else
											{
												result = 1;
											}
											goto IL_1F2;
										}
										catch
										{
											result = 1;
											goto IL_1F2;
										}
									}
									result = 1;
								}
								else
								{
									result = 1;
								}
							}
							else if (A_1.Equals(A_2))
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
					else if (A_2 != DBNull.Value)
					{
						result = -1;
					}
				}
				else
				{
					result = A_3.Compare(A_1, A_2);
				}
				IL_1F2:;
			}
			catch
			{
				result = 1;
			}
			return result;
		}
	}
}
