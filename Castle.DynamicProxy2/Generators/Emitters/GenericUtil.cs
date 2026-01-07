using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x02000030 RID: 48
	internal class GenericUtil
	{
		// Token: 0x060000D3 RID: 211 RVA: 0x00003D24 File Offset: 0x00002D24
		public static void PopulateGenericArguments(AbstractTypeEmitter parentEmitter, Dictionary<string, GenericTypeParameterBuilder> name2GenericType)
		{
			if (parentEmitter.GenericTypeParams == null)
			{
				return;
			}
			foreach (GenericTypeParameterBuilder genericTypeParameterBuilder in parentEmitter.GenericTypeParams)
			{
				name2GenericType.Add(genericTypeParameterBuilder.Name, genericTypeParameterBuilder);
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00003D78 File Offset: 0x00002D78
		public static GenericTypeParameterBuilder[] DefineGenericArguments(Type[] genericArguments, TypeBuilder builder, Dictionary<string, GenericTypeParameterBuilder> name2GenericType)
		{
			return GenericUtil.DefineGenericArguments(genericArguments, name2GenericType, (string[] args) => builder.DefineGenericParameters(args));
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00003DBC File Offset: 0x00002DBC
		public static GenericTypeParameterBuilder[] DefineGenericArguments(Type[] genericArguments, MethodBuilder builder, Dictionary<string, GenericTypeParameterBuilder> name2GenericType)
		{
			return GenericUtil.DefineGenericArguments(genericArguments, name2GenericType, (string[] args) => builder.DefineGenericParameters(args));
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00003DFC File Offset: 0x00002DFC
		private static GenericTypeParameterBuilder[] DefineGenericArguments(Type[] genericArguments, Dictionary<string, GenericTypeParameterBuilder> name2GenericType, ApplyGenArgs gen)
		{
			GenericTypeParameterBuilder[] array = null;
			string[] array2 = new string[genericArguments.Length];
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = genericArguments[i].Name;
			}
			if (array2.Length != 0)
			{
				array = gen(array2);
				for (int j = 0; j < array.Length; j++)
				{
					try
					{
						GenericParameterAttributes genericParameterAttributes = genericArguments[j].GenericParameterAttributes;
						Type[] genericParameterConstraints = genericArguments[j].GetGenericParameterConstraints();
						array[j].SetGenericParameterAttributes(genericParameterAttributes);
						Type[] array3 = Array.FindAll<Type>(genericParameterConstraints, (Type type) => type.IsInterface);
						Type type2 = Array.Find<Type>(genericParameterConstraints, (Type type) => type.IsClass);
						if (array3.Length != 0)
						{
							for (int k = 0; k < array3.Length; k++)
							{
								array3[k] = GenericUtil.SubstituteGenericArguments(array3[k], genericArguments, array);
							}
							array[j].SetInterfaceConstraints(array3);
						}
						if (type2 != null)
						{
							type2 = GenericUtil.SubstituteGenericArguments(type2, genericArguments, array);
							array[j].SetBaseTypeConstraint(type2);
						}
					}
					catch (NotSupportedException)
					{
						array[j].SetGenericParameterAttributes(GenericParameterAttributes.None);
					}
					if (name2GenericType.ContainsKey(array2[j]))
					{
						name2GenericType.Remove(array2[j]);
					}
					name2GenericType.Add(array2[j], array[j]);
				}
			}
			return array;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00003F48 File Offset: 0x00002F48
		private static Type SubstituteGenericArguments(Type type, Type[] argumentsToSubstitute, GenericTypeParameterBuilder[] substitutes)
		{
			if (type.IsGenericType)
			{
				Type[] genericArguments = type.GetGenericArguments();
				type = type.GetGenericTypeDefinition();
				for (int i = 0; i < genericArguments.Length; i++)
				{
					int num = Array.IndexOf<Type>(argumentsToSubstitute, genericArguments[i]);
					if (num != -1)
					{
						genericArguments[i] = substitutes[num];
					}
				}
				return type.MakeGenericType(genericArguments);
			}
			return type;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00003F98 File Offset: 0x00002F98
		public static Type[] ExtractParametersTypes(ParameterInfo[] baseMethodParameters, Dictionary<string, GenericTypeParameterBuilder> name2GenericType)
		{
			Type[] array = new Type[baseMethodParameters.Length];
			for (int i = 0; i < baseMethodParameters.Length; i++)
			{
				ParameterInfo parameterInfo = baseMethodParameters[i];
				Type parameterType = parameterInfo.ParameterType;
				array[i] = GenericUtil.ExtractCorrectType(parameterType, name2GenericType);
			}
			return array;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00003FD4 File Offset: 0x00002FD4
		public static Type ExtractCorrectType(Type paramType, Dictionary<string, GenericTypeParameterBuilder> name2GenericType)
		{
			if (paramType.IsArray)
			{
				int arrayRank = paramType.GetArrayRank();
				Type elementType = paramType.GetElementType();
				if (elementType.IsGenericParameter)
				{
					GenericTypeParameterBuilder genericTypeParameterBuilder = name2GenericType[elementType.Name];
					if (arrayRank == 1)
					{
						return genericTypeParameterBuilder.MakeArrayType();
					}
					return genericTypeParameterBuilder.MakeArrayType(arrayRank);
				}
				else
				{
					if (arrayRank == 1)
					{
						return elementType.MakeArrayType();
					}
					return elementType.MakeArrayType(arrayRank);
				}
			}
			else
			{
				if (paramType.IsGenericParameter)
				{
					return name2GenericType[paramType.Name];
				}
				return paramType;
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00004048 File Offset: 0x00003048
		public static Type[] ExtractParameterTypes(ParameterInfo[] baseMethodParameters)
		{
			Type[] array = new Type[baseMethodParameters.Length];
			for (int i = 0; i < baseMethodParameters.Length; i++)
			{
				ParameterInfo parameterInfo = baseMethodParameters[i];
				Type parameterType = parameterInfo.ParameterType;
				array[i] = parameterType;
			}
			return array;
		}

		// Token: 0x04000048 RID: 72
		[CompilerGenerated]
		private static Predicate<Type> <>9__CachedAnonymousMethodDelegate8;

		// Token: 0x04000049 RID: 73
		[CompilerGenerated]
		private static Predicate<Type> <>9__CachedAnonymousMethodDelegate9;
	}
}
