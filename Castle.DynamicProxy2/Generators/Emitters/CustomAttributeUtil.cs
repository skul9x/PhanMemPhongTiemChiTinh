using System;
using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x0200002C RID: 44
	internal class CustomAttributeUtil
	{
		// Token: 0x060000BC RID: 188 RVA: 0x00003874 File Offset: 0x00002874
		public static CustomAttributeBuilder CreateCustomAttribute(Attribute attribute)
		{
			Type type = attribute.GetType();
			ConstructorInfo con;
			object[] constructorAndArgs = CustomAttributeUtil.GetConstructorAndArgs(type, attribute, out con);
			PropertyInfo[] namedProperties;
			object[] propertyValues = CustomAttributeUtil.GetPropertyValues(type, out namedProperties, attribute);
			FieldInfo[] namedFields;
			object[] fieldValues = CustomAttributeUtil.GetFieldValues(type, out namedFields, attribute);
			CustomAttributeBuilder result;
			try
			{
				Activator.CreateInstance(type, constructorAndArgs);
				result = new CustomAttributeBuilder(con, constructorAndArgs, namedProperties, propertyValues, namedFields, fieldValues);
			}
			catch
			{
				Trace.WriteLine("Dynamic Proxy 2: Unable to find matching parameters for replicating attribute " + type.FullName + ".");
				result = null;
			}
			return result;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000038F4 File Offset: 0x000028F4
		private static object[] GetConstructorAndArgs(Type attType, Attribute attribute, out ConstructorInfo ci)
		{
			object[] array = new object[0];
			ci = attType.GetConstructors()[0];
			ParameterInfo[] parameters = ci.GetParameters();
			if (parameters.Length != 0)
			{
				array = new object[parameters.Length];
				CustomAttributeUtil.InitializeConstructorArgs(attType, attribute, array, parameters);
			}
			return array;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00003934 File Offset: 0x00002934
		private static object[] GetPropertyValues(Type attType, out PropertyInfo[] properties, Attribute attribute)
		{
			ArrayList arrayList = new ArrayList();
			foreach (PropertyInfo propertyInfo in attType.GetProperties(BindingFlags.Instance | BindingFlags.Public))
			{
				if (propertyInfo.CanRead && propertyInfo.CanWrite)
				{
					arrayList.Add(propertyInfo);
				}
			}
			properties = (PropertyInfo[])arrayList.ToArray(typeof(PropertyInfo));
			object[] array = new object[properties.Length];
			for (int j = 0; j < properties.Length; j++)
			{
				PropertyInfo propertyInfo2 = properties[j];
				array[j] = propertyInfo2.GetValue(attribute, null);
			}
			return array;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x000039C8 File Offset: 0x000029C8
		private static object[] GetFieldValues(Type attType, out FieldInfo[] fields, Attribute attribute)
		{
			fields = attType.GetFields(BindingFlags.Instance | BindingFlags.Public);
			object[] array = new object[fields.Length];
			for (int i = 0; i < fields.Length; i++)
			{
				FieldInfo fieldInfo = fields[i];
				array[i] = fieldInfo.GetValue(attribute);
			}
			return array;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00003A08 File Offset: 0x00002A08
		private static void InitializeConstructorArgs(Type attType, Attribute attribute, object[] args, ParameterInfo[] parameterInfos)
		{
			for (int i = 0; i < args.Length; i++)
			{
				args[i] = CustomAttributeUtil.GetArgValue(attType, attribute, parameterInfos[i]);
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00003A30 File Offset: 0x00002A30
		private static object GetArgValue(Type attType, Attribute attribute, ParameterInfo parameterInfo)
		{
			Type parameterType = parameterInfo.ParameterType;
			PropertyInfo[] properties = attType.GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				if ((propertyInfo.CanRead || propertyInfo.GetIndexParameters().Length == 0) && string.Compare(propertyInfo.Name, parameterInfo.Name, true) == 0)
				{
					return CustomAttributeUtil.ConvertValue(propertyInfo.GetValue(attribute, null), parameterType);
				}
			}
			PropertyInfo propertyInfo2 = null;
			foreach (PropertyInfo propertyInfo3 in properties)
			{
				if (propertyInfo3.CanRead || propertyInfo3.GetIndexParameters().Length == 0)
				{
					propertyInfo2 = CustomAttributeUtil.ReplaceIfBetterMatch(parameterInfo, propertyInfo3, propertyInfo2);
				}
			}
			if (propertyInfo2 != null)
			{
				return CustomAttributeUtil.ConvertValue(propertyInfo2.GetValue(attribute, null), parameterType);
			}
			return CustomAttributeUtil.GetDefaultValueFor(parameterType);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00003AF8 File Offset: 0x00002AF8
		private static PropertyInfo ReplaceIfBetterMatch(ParameterInfo parameterInfo, PropertyInfo propertyInfo, PropertyInfo bestMatch)
		{
			bool flag = bestMatch == null || bestMatch.PropertyType != parameterInfo.ParameterType;
			if (propertyInfo.PropertyType == parameterInfo.ParameterType && flag)
			{
				return propertyInfo;
			}
			if (parameterInfo.ParameterType == typeof(string) && flag)
			{
				return propertyInfo;
			}
			return bestMatch;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00003B48 File Offset: 0x00002B48
		private static object ConvertValue(object obj, Type paramType)
		{
			if (obj == null)
			{
				return null;
			}
			if (paramType == typeof(string))
			{
				return obj.ToString();
			}
			return obj;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00003B64 File Offset: 0x00002B64
		private static object GetDefaultValueFor(Type type)
		{
			if (type == typeof(bool))
			{
				return false;
			}
			if (type.IsEnum)
			{
				return Enum.GetValues(type).GetValue(0);
			}
			if (type == typeof(char))
			{
				return '\0';
			}
			if (type.IsPrimitive)
			{
				return 0;
			}
			return null;
		}
	}
}
