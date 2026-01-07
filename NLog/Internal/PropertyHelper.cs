using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using NLog.Common;
using NLog.Conditions;
using NLog.Config;
using NLog.Layouts;

namespace NLog.Internal
{
	/// <summary>
	/// Reflection helpers for accessing properties.
	/// </summary>
	// Token: 0x0200007F RID: 127
	internal static class PropertyHelper
	{
		// Token: 0x0600030D RID: 781 RVA: 0x00009A2C File Offset: 0x00007C2C
		internal static void SetPropertyFromString(object o, string name, string value, ConfigurationItemFactory configurationItemFactory)
		{
			InternalLogger.Debug("Setting '{0}.{1}' to '{2}'", new object[]
			{
				o.GetType().Name,
				name,
				value
			});
			PropertyInfo propertyInfo;
			if (!PropertyHelper.TryGetPropertyInfo(o, name, out propertyInfo))
			{
				throw new NotSupportedException("Parameter " + name + " not supported on " + o.GetType().Name);
			}
			try
			{
				if (propertyInfo.IsDefined(typeof(ArrayParameterAttribute), false))
				{
					throw new NotSupportedException(string.Concat(new string[]
					{
						"Parameter ",
						name,
						" of ",
						o.GetType().Name,
						" is an array and cannot be assigned a scalar value."
					}));
				}
				Type type = propertyInfo.PropertyType;
				type = (Nullable.GetUnderlyingType(type) ?? type);
				object value2;
				if (!PropertyHelper.TryNLogSpecificConversion(type, value, out value2, configurationItemFactory) && !PropertyHelper.TryGetEnumValue(type, value, out value2) && !PropertyHelper.TryImplicitConversion(type, value, out value2) && !PropertyHelper.TrySpecialConversion(type, value, out value2))
				{
					value2 = Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
				}
				propertyInfo.SetValue(o, value2, null);
			}
			catch (TargetInvocationException ex)
			{
				throw new NLogConfigurationException(string.Concat(new object[]
				{
					"Error when setting property '",
					propertyInfo.Name,
					"' on ",
					o
				}), ex.InnerException);
			}
			catch (Exception ex2)
			{
				if (ex2.MustBeRethrown())
				{
					throw;
				}
				throw new NLogConfigurationException(string.Concat(new object[]
				{
					"Error when setting property '",
					propertyInfo.Name,
					"' on ",
					o
				}), ex2);
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00009BE4 File Offset: 0x00007DE4
		internal static bool IsArrayProperty(Type t, string name)
		{
			PropertyInfo propertyInfo;
			if (!PropertyHelper.TryGetPropertyInfo(t, name, out propertyInfo))
			{
				throw new NotSupportedException("Parameter " + name + " not supported on " + t.Name);
			}
			return propertyInfo.IsDefined(typeof(ArrayParameterAttribute), false);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00009C2C File Offset: 0x00007E2C
		internal static bool TryGetPropertyInfo(object o, string propertyName, out PropertyInfo result)
		{
			PropertyInfo property = o.GetType().GetProperty(propertyName, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
			if (property != null)
			{
				result = property;
				return true;
			}
			bool result2;
			lock (PropertyHelper.parameterInfoCache)
			{
				Type type = o.GetType();
				Dictionary<string, PropertyInfo> dictionary;
				if (!PropertyHelper.parameterInfoCache.TryGetValue(type, out dictionary))
				{
					dictionary = PropertyHelper.BuildPropertyInfoDictionary(type);
					PropertyHelper.parameterInfoCache[type] = dictionary;
				}
				result2 = dictionary.TryGetValue(propertyName, out result);
			}
			return result2;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00009CAC File Offset: 0x00007EAC
		internal static Type GetArrayItemType(PropertyInfo propInfo)
		{
			ArrayParameterAttribute arrayParameterAttribute = (ArrayParameterAttribute)Attribute.GetCustomAttribute(propInfo, typeof(ArrayParameterAttribute));
			if (arrayParameterAttribute != null)
			{
				return arrayParameterAttribute.ItemType;
			}
			return null;
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00009CDA File Offset: 0x00007EDA
		internal static IEnumerable<PropertyInfo> GetAllReadableProperties(Type type)
		{
			return type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00009CE4 File Offset: 0x00007EE4
		internal static void CheckRequiredParameters(object o)
		{
			foreach (PropertyInfo propertyInfo in PropertyHelper.GetAllReadableProperties(o.GetType()))
			{
				if (propertyInfo.IsDefined(typeof(RequiredParameterAttribute), false) && propertyInfo.GetValue(o, null) == null)
				{
					throw new NLogConfigurationException(string.Concat(new object[]
					{
						"Required parameter '",
						propertyInfo.Name,
						"' on '",
						o,
						"' was not specified."
					}));
				}
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00009D88 File Offset: 0x00007F88
		private static bool TryImplicitConversion(Type resultType, string value, out object result)
		{
			MethodInfo method = resultType.GetMethod("op_Implicit", BindingFlags.Static | BindingFlags.Public, null, new Type[]
			{
				typeof(string)
			}, null);
			if (method == null)
			{
				result = null;
				return false;
			}
			result = method.Invoke(null, new object[]
			{
				value
			});
			return true;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00009DD8 File Offset: 0x00007FD8
		private static bool TryNLogSpecificConversion(Type propertyType, string value, out object newValue, ConfigurationItemFactory configurationItemFactory)
		{
			if (propertyType == typeof(Layout) || propertyType == typeof(SimpleLayout))
			{
				newValue = new SimpleLayout(value, configurationItemFactory);
				return true;
			}
			if (propertyType == typeof(ConditionExpression))
			{
				newValue = ConditionParser.ParseExpression(value, configurationItemFactory);
				return true;
			}
			newValue = null;
			return false;
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00009E28 File Offset: 0x00008028
		private static bool TryGetEnumValue(Type resultType, string value, out object result)
		{
			if (!resultType.IsEnum)
			{
				result = null;
				return false;
			}
			if (resultType.IsDefined(typeof(FlagsAttribute), false))
			{
				ulong num = 0UL;
				foreach (string text in value.Split(new char[]
				{
					','
				}))
				{
					FieldInfo field = resultType.GetField(text.Trim(), BindingFlags.IgnoreCase | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
					if (field == null)
					{
						throw new NLogConfigurationException("Invalid enumeration value '" + value + "'.");
					}
					num |= Convert.ToUInt64(field.GetValue(null), CultureInfo.InvariantCulture);
				}
				result = Convert.ChangeType(num, Enum.GetUnderlyingType(resultType), CultureInfo.InvariantCulture);
				result = Enum.ToObject(resultType, result);
				return true;
			}
			FieldInfo field2 = resultType.GetField(value, BindingFlags.IgnoreCase | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			if (field2 == null)
			{
				throw new NLogConfigurationException("Invalid enumeration value '" + value + "'.");
			}
			result = field2.GetValue(null);
			return true;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00009F1C File Offset: 0x0000811C
		private static bool TrySpecialConversion(Type type, string value, out object newValue)
		{
			if (type == typeof(Uri))
			{
				newValue = new Uri(value, UriKind.RelativeOrAbsolute);
				return true;
			}
			if (type == typeof(Encoding))
			{
				newValue = Encoding.GetEncoding(value);
				return true;
			}
			if (type == typeof(CultureInfo))
			{
				newValue = new CultureInfo(value);
				return true;
			}
			if (type == typeof(Type))
			{
				newValue = Type.GetType(value, true);
				return true;
			}
			newValue = null;
			return false;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00009F8C File Offset: 0x0000818C
		private static bool TryGetPropertyInfo(Type targetType, string propertyName, out PropertyInfo result)
		{
			if (!string.IsNullOrEmpty(propertyName))
			{
				PropertyInfo property = targetType.GetProperty(propertyName, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
				if (property != null)
				{
					result = property;
					return true;
				}
			}
			bool result2;
			lock (PropertyHelper.parameterInfoCache)
			{
				Dictionary<string, PropertyInfo> dictionary;
				if (!PropertyHelper.parameterInfoCache.TryGetValue(targetType, out dictionary))
				{
					dictionary = PropertyHelper.BuildPropertyInfoDictionary(targetType);
					PropertyHelper.parameterInfoCache[targetType] = dictionary;
				}
				result2 = dictionary.TryGetValue(propertyName, out result);
			}
			return result2;
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000A004 File Offset: 0x00008204
		private static Dictionary<string, PropertyInfo> BuildPropertyInfoDictionary(Type t)
		{
			Dictionary<string, PropertyInfo> dictionary = new Dictionary<string, PropertyInfo>(StringComparer.OrdinalIgnoreCase);
			foreach (PropertyInfo propertyInfo in PropertyHelper.GetAllReadableProperties(t))
			{
				ArrayParameterAttribute arrayParameterAttribute = (ArrayParameterAttribute)Attribute.GetCustomAttribute(propertyInfo, typeof(ArrayParameterAttribute));
				if (arrayParameterAttribute != null)
				{
					dictionary[arrayParameterAttribute.ElementName] = propertyInfo;
				}
				else
				{
					dictionary[propertyInfo.Name] = propertyInfo;
				}
				if (propertyInfo.IsDefined(typeof(DefaultParameterAttribute), false))
				{
					dictionary[string.Empty] = propertyInfo;
				}
			}
			return dictionary;
		}

		// Token: 0x040000CD RID: 205
		private static Dictionary<Type, Dictionary<string, PropertyInfo>> parameterInfoCache = new Dictionary<Type, Dictionary<string, PropertyInfo>>();
	}
}
