using System;
using System.Globalization;
using System.Linq;
using System.Reflection;

namespace RestSharp.Extensions
{
	// Token: 0x0200002C RID: 44
	public static class ReflectionExtensions
	{
		// Token: 0x06000187 RID: 391 RVA: 0x00008057 File Offset: 0x00006257
		public static T GetAttribute<T>(this MemberInfo prop) where T : Attribute
		{
			return Attribute.GetCustomAttribute(prop, typeof(T)) as T;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00008073 File Offset: 0x00006273
		public static T GetAttribute<T>(this Type type) where T : Attribute
		{
			return Attribute.GetCustomAttribute(type, typeof(T)) as T;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00008090 File Offset: 0x00006290
		public static bool IsSubclassOfRawGeneric(this Type toCheck, Type generic)
		{
			while (toCheck != null && toCheck != typeof(object))
			{
				Type right = toCheck.IsGenericType ? toCheck.GetGenericTypeDefinition() : toCheck;
				if (generic == right)
				{
					return true;
				}
				toCheck = toCheck.BaseType;
			}
			return false;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000080E0 File Offset: 0x000062E0
		public static object ChangeType(this object source, Type newType)
		{
			return Convert.ChangeType(source, newType);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000080E9 File Offset: 0x000062E9
		public static object ChangeType(this object source, Type newType, CultureInfo culture)
		{
			return Convert.ChangeType(source, newType, culture);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00008128 File Offset: 0x00006328
		public static object FindEnumValue(this Type type, string value, CultureInfo culture)
		{
			Enum @enum = Enum.GetValues(type).Cast<Enum>().FirstOrDefault((Enum v) => v.ToString().GetNameVariants(culture).Contains(value, StringComparer.Create(culture, true)));
			if (@enum == null)
			{
				object obj = Convert.ChangeType(value, Enum.GetUnderlyingType(type), culture);
				if (obj != null && Enum.IsDefined(type, obj))
				{
					@enum = (Enum)Enum.ToObject(type, obj);
				}
			}
			return @enum;
		}
	}
}
