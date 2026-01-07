using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;

namespace RestSharp.Reflection
{
	// Token: 0x02000058 RID: 88
	[GeneratedCode("reflection-utils", "1.0.0")]
	internal class ReflectionUtils
	{
		// Token: 0x06000518 RID: 1304 RVA: 0x0000F723 File Offset: 0x0000D923
		public static Type GetTypeInfo(Type type)
		{
			return type;
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0000F726 File Offset: 0x0000D926
		public static Attribute GetAttribute(MemberInfo info, Type type)
		{
			if (info == null || type == null || !Attribute.IsDefined(info, type))
			{
				return null;
			}
			return Attribute.GetCustomAttribute(info, type);
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0000F74C File Offset: 0x0000D94C
		public static Type GetGenericListElementType(Type type)
		{
			IEnumerable<Type> interfaces = type.GetInterfaces();
			foreach (Type type2 in interfaces)
			{
				if (ReflectionUtils.IsTypeGeneric(type2) && type2.GetGenericTypeDefinition() == typeof(IList<>))
				{
					return ReflectionUtils.GetGenericTypeArguments(type2)[0];
				}
			}
			return ReflectionUtils.GetGenericTypeArguments(type)[0];
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0000F7C8 File Offset: 0x0000D9C8
		public static Attribute GetAttribute(Type objectType, Type attributeType)
		{
			if (objectType == null || attributeType == null || !Attribute.IsDefined(objectType, attributeType))
			{
				return null;
			}
			return Attribute.GetCustomAttribute(objectType, attributeType);
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0000F7EE File Offset: 0x0000D9EE
		public static Type[] GetGenericTypeArguments(Type type)
		{
			return type.GetGenericArguments();
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0000F7F6 File Offset: 0x0000D9F6
		public static bool IsTypeGeneric(Type type)
		{
			return ReflectionUtils.GetTypeInfo(type).IsGenericType;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0000F804 File Offset: 0x0000DA04
		public static bool IsTypeGenericeCollectionInterface(Type type)
		{
			if (!ReflectionUtils.IsTypeGeneric(type))
			{
				return false;
			}
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			return genericTypeDefinition == typeof(IList<>) || genericTypeDefinition == typeof(ICollection<>) || genericTypeDefinition == typeof(IEnumerable<>);
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0000F858 File Offset: 0x0000DA58
		public static bool IsAssignableFrom(Type type1, Type type2)
		{
			return ReflectionUtils.GetTypeInfo(type1).IsAssignableFrom(ReflectionUtils.GetTypeInfo(type2));
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0000F86C File Offset: 0x0000DA6C
		public static bool IsTypeDictionary(Type type)
		{
			if (typeof(IDictionary).IsAssignableFrom(type))
			{
				return true;
			}
			if (!ReflectionUtils.GetTypeInfo(type).IsGenericType)
			{
				return false;
			}
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			return genericTypeDefinition == typeof(IDictionary<, >);
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x0000F8B3 File Offset: 0x0000DAB3
		public static bool IsNullableType(Type type)
		{
			return ReflectionUtils.GetTypeInfo(type).IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0000F8D9 File Offset: 0x0000DAD9
		public static object ToNullableType(object obj, Type nullableType)
		{
			if (obj != null)
			{
				return Convert.ChangeType(obj, Nullable.GetUnderlyingType(nullableType), CultureInfo.InvariantCulture);
			}
			return null;
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0000F8F1 File Offset: 0x0000DAF1
		public static bool IsValueType(Type type)
		{
			return ReflectionUtils.GetTypeInfo(type).IsValueType;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0000F8FE File Offset: 0x0000DAFE
		public static IEnumerable<ConstructorInfo> GetConstructors(Type type)
		{
			return type.GetConstructors();
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0000F908 File Offset: 0x0000DB08
		public static ConstructorInfo GetConstructorInfo(Type type, params Type[] argsType)
		{
			IEnumerable<ConstructorInfo> constructors = ReflectionUtils.GetConstructors(type);
			foreach (ConstructorInfo constructorInfo in constructors)
			{
				ParameterInfo[] parameters = constructorInfo.GetParameters();
				if (argsType.Length == parameters.Length)
				{
					int num = 0;
					bool flag = true;
					foreach (ParameterInfo parameterInfo in constructorInfo.GetParameters())
					{
						if (parameterInfo.ParameterType != argsType[num])
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						return constructorInfo;
					}
				}
			}
			return null;
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0000F9B0 File Offset: 0x0000DBB0
		public static IEnumerable<PropertyInfo> GetProperties(Type type)
		{
			return type.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0000F9BA File Offset: 0x0000DBBA
		public static IEnumerable<FieldInfo> GetFields(Type type)
		{
			return type.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0000F9C4 File Offset: 0x0000DBC4
		public static MethodInfo GetGetterMethodInfo(PropertyInfo propertyInfo)
		{
			return propertyInfo.GetGetMethod(true);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0000F9CD File Offset: 0x0000DBCD
		public static MethodInfo GetSetterMethodInfo(PropertyInfo propertyInfo)
		{
			return propertyInfo.GetSetMethod(true);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0000F9D6 File Offset: 0x0000DBD6
		public static ReflectionUtils.ConstructorDelegate GetContructor(ConstructorInfo constructorInfo)
		{
			return ReflectionUtils.GetConstructorByExpression(constructorInfo);
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0000F9DE File Offset: 0x0000DBDE
		public static ReflectionUtils.ConstructorDelegate GetContructor(Type type, params Type[] argsType)
		{
			return ReflectionUtils.GetConstructorByExpression(type, argsType);
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0000FA00 File Offset: 0x0000DC00
		public static ReflectionUtils.ConstructorDelegate GetConstructorByReflection(ConstructorInfo constructorInfo)
		{
			return (object[] args) => constructorInfo.Invoke(args);
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0000FA28 File Offset: 0x0000DC28
		public static ReflectionUtils.ConstructorDelegate GetConstructorByReflection(Type type, params Type[] argsType)
		{
			ConstructorInfo constructorInfo = ReflectionUtils.GetConstructorInfo(type, argsType);
			if (!(constructorInfo == null))
			{
				return ReflectionUtils.GetConstructorByReflection(constructorInfo);
			}
			return null;
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0000FA64 File Offset: 0x0000DC64
		public static ReflectionUtils.ConstructorDelegate GetConstructorByExpression(ConstructorInfo constructorInfo)
		{
			ParameterInfo[] parameters = constructorInfo.GetParameters();
			ParameterExpression parameterExpression = Expression.Parameter(typeof(object[]), "args");
			Expression[] array = new Expression[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				Expression index = Expression.Constant(i);
				Type parameterType = parameters[i].ParameterType;
				Expression expression = Expression.ArrayIndex(parameterExpression, index);
				Expression expression2 = Expression.Convert(expression, parameterType);
				array[i] = expression2;
			}
			NewExpression body = Expression.New(constructorInfo, array);
			Expression<Func<object[], object>> expression3 = Expression.Lambda<Func<object[], object>>(body, new ParameterExpression[]
			{
				parameterExpression
			});
			Func<object[], object> compiledLambda = expression3.Compile();
			return (object[] args) => compiledLambda(args);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0000FB18 File Offset: 0x0000DD18
		public static ReflectionUtils.ConstructorDelegate GetConstructorByExpression(Type type, params Type[] argsType)
		{
			ConstructorInfo constructorInfo = ReflectionUtils.GetConstructorInfo(type, argsType);
			if (!(constructorInfo == null))
			{
				return ReflectionUtils.GetConstructorByExpression(constructorInfo);
			}
			return null;
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0000FB3E File Offset: 0x0000DD3E
		public static ReflectionUtils.GetDelegate GetGetMethod(PropertyInfo propertyInfo)
		{
			return ReflectionUtils.GetGetMethodByExpression(propertyInfo);
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0000FB46 File Offset: 0x0000DD46
		public static ReflectionUtils.GetDelegate GetGetMethod(FieldInfo fieldInfo)
		{
			return ReflectionUtils.GetGetMethodByExpression(fieldInfo);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0000FB6C File Offset: 0x0000DD6C
		public static ReflectionUtils.GetDelegate GetGetMethodByReflection(PropertyInfo propertyInfo)
		{
			MethodInfo methodInfo = ReflectionUtils.GetGetterMethodInfo(propertyInfo);
			return (object source) => methodInfo.Invoke(source, ReflectionUtils.EmptyObjects);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0000FBB0 File Offset: 0x0000DDB0
		public static ReflectionUtils.GetDelegate GetGetMethodByReflection(FieldInfo fieldInfo)
		{
			return (object source) => fieldInfo.GetValue(source);
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0000FBEC File Offset: 0x0000DDEC
		public static ReflectionUtils.GetDelegate GetGetMethodByExpression(PropertyInfo propertyInfo)
		{
			MethodInfo getterMethodInfo = ReflectionUtils.GetGetterMethodInfo(propertyInfo);
			ParameterExpression parameterExpression = Expression.Parameter(typeof(object), "instance");
			UnaryExpression instance = (!ReflectionUtils.IsValueType(propertyInfo.DeclaringType)) ? Expression.TypeAs(parameterExpression, propertyInfo.DeclaringType) : Expression.Convert(parameterExpression, propertyInfo.DeclaringType);
			Func<object, object> compiled = Expression.Lambda<Func<object, object>>(Expression.TypeAs(Expression.Call(instance, getterMethodInfo), typeof(object)), new ParameterExpression[]
			{
				parameterExpression
			}).Compile();
			return (object source) => compiled(source);
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0000FC9C File Offset: 0x0000DE9C
		public static ReflectionUtils.GetDelegate GetGetMethodByExpression(FieldInfo fieldInfo)
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(object), "instance");
			MemberExpression expression = Expression.Field(Expression.Convert(parameterExpression, fieldInfo.DeclaringType), fieldInfo);
			ReflectionUtils.GetDelegate compiled = Expression.Lambda<ReflectionUtils.GetDelegate>(Expression.Convert(expression, typeof(object)), new ParameterExpression[]
			{
				parameterExpression
			}).Compile();
			return (object source) => compiled(source);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0000FD0F File Offset: 0x0000DF0F
		public static ReflectionUtils.SetDelegate GetSetMethod(PropertyInfo propertyInfo)
		{
			return ReflectionUtils.GetSetMethodByExpression(propertyInfo);
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0000FD17 File Offset: 0x0000DF17
		public static ReflectionUtils.SetDelegate GetSetMethod(FieldInfo fieldInfo)
		{
			return ReflectionUtils.GetSetMethodByExpression(fieldInfo);
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0000FD50 File Offset: 0x0000DF50
		public static ReflectionUtils.SetDelegate GetSetMethodByReflection(PropertyInfo propertyInfo)
		{
			MethodInfo methodInfo = ReflectionUtils.GetSetterMethodInfo(propertyInfo);
			return delegate(object source, object value)
			{
				methodInfo.Invoke(source, new object[]
				{
					value
				});
			};
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0000FD94 File Offset: 0x0000DF94
		public static ReflectionUtils.SetDelegate GetSetMethodByReflection(FieldInfo fieldInfo)
		{
			return delegate(object source, object value)
			{
				fieldInfo.SetValue(source, value);
			};
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0000FDD4 File Offset: 0x0000DFD4
		public static ReflectionUtils.SetDelegate GetSetMethodByExpression(PropertyInfo propertyInfo)
		{
			MethodInfo setterMethodInfo = ReflectionUtils.GetSetterMethodInfo(propertyInfo);
			ParameterExpression parameterExpression = Expression.Parameter(typeof(object), "instance");
			ParameterExpression parameterExpression2 = Expression.Parameter(typeof(object), "value");
			UnaryExpression instance = (!ReflectionUtils.IsValueType(propertyInfo.DeclaringType)) ? Expression.TypeAs(parameterExpression, propertyInfo.DeclaringType) : Expression.Convert(parameterExpression, propertyInfo.DeclaringType);
			UnaryExpression unaryExpression = (!ReflectionUtils.IsValueType(propertyInfo.PropertyType)) ? Expression.TypeAs(parameterExpression2, propertyInfo.PropertyType) : Expression.Convert(parameterExpression2, propertyInfo.PropertyType);
			Action<object, object> compiled = Expression.Lambda<Action<object, object>>(Expression.Call(instance, setterMethodInfo, new Expression[]
			{
				unaryExpression
			}), new ParameterExpression[]
			{
				parameterExpression,
				parameterExpression2
			}).Compile();
			return delegate(object source, object val)
			{
				compiled(source, val);
			};
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0000FECC File Offset: 0x0000E0CC
		public static ReflectionUtils.SetDelegate GetSetMethodByExpression(FieldInfo fieldInfo)
		{
			ParameterExpression parameterExpression;
			ParameterExpression parameterExpression2;
			Action<object, object> compiled = Expression.Lambda<Action<object, object>>(ReflectionUtils.Assign(Expression.Field(Expression.Convert(parameterExpression, fieldInfo.DeclaringType), fieldInfo), Expression.Convert(parameterExpression2, fieldInfo.FieldType)), new ParameterExpression[]
			{
				parameterExpression,
				parameterExpression2
			}).Compile();
			return delegate(object source, object val)
			{
				compiled(source, val);
			};
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0000FF58 File Offset: 0x0000E158
		public static BinaryExpression Assign(Expression left, Expression right)
		{
			MethodInfo method = typeof(ReflectionUtils.Assigner<>).MakeGenericType(new Type[]
			{
				left.Type
			}).GetMethod("Assign");
			return Expression.Add(left, right, method);
		}

		// Token: 0x0400018F RID: 399
		private static readonly object[] EmptyObjects = new object[0];

		// Token: 0x02000059 RID: 89
		// (Invoke) Token: 0x06000540 RID: 1344
		public delegate object GetDelegate(object source);

		// Token: 0x0200005A RID: 90
		// (Invoke) Token: 0x06000544 RID: 1348
		public delegate void SetDelegate(object source, object value);

		// Token: 0x0200005B RID: 91
		// (Invoke) Token: 0x06000548 RID: 1352
		public delegate object ConstructorDelegate(params object[] args);

		// Token: 0x0200005C RID: 92
		// (Invoke) Token: 0x0600054C RID: 1356
		public delegate TValue ThreadSafeDictionaryValueFactory<TKey, TValue>(TKey key);

		// Token: 0x0200005D RID: 93
		private static class Assigner<T>
		{
			// Token: 0x0600054F RID: 1359 RVA: 0x0000FFB0 File Offset: 0x0000E1B0
			public static T Assign(ref T left, T right)
			{
				left = right;
				return right;
			}
		}

		// Token: 0x0200005E RID: 94
		public sealed class ThreadSafeDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
		{
			// Token: 0x06000550 RID: 1360 RVA: 0x0000FFC7 File Offset: 0x0000E1C7
			public ThreadSafeDictionary(ReflectionUtils.ThreadSafeDictionaryValueFactory<TKey, TValue> valueFactory)
			{
				this._valueFactory = valueFactory;
			}

			// Token: 0x06000551 RID: 1361 RVA: 0x0000FFE4 File Offset: 0x0000E1E4
			private TValue Get(TKey key)
			{
				if (this._dictionary == null)
				{
					return this.AddValue(key);
				}
				TValue result;
				if (!this._dictionary.TryGetValue(key, out result))
				{
					return this.AddValue(key);
				}
				return result;
			}

			// Token: 0x06000552 RID: 1362 RVA: 0x0001001C File Offset: 0x0000E21C
			private TValue AddValue(TKey key)
			{
				TValue tvalue = this._valueFactory(key);
				lock (this._lock)
				{
					if (this._dictionary == null)
					{
						this._dictionary = new Dictionary<TKey, TValue>();
						this._dictionary[key] = tvalue;
					}
					else
					{
						TValue result;
						if (this._dictionary.TryGetValue(key, out result))
						{
							return result;
						}
						Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>(this._dictionary);
						dictionary[key] = tvalue;
						this._dictionary = dictionary;
					}
				}
				return tvalue;
			}

			// Token: 0x06000553 RID: 1363 RVA: 0x000100BC File Offset: 0x0000E2BC
			public void Add(TKey key, TValue value)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000554 RID: 1364 RVA: 0x000100C3 File Offset: 0x0000E2C3
			public bool ContainsKey(TKey key)
			{
				return this._dictionary.ContainsKey(key);
			}

			// Token: 0x17000156 RID: 342
			// (get) Token: 0x06000555 RID: 1365 RVA: 0x000100D1 File Offset: 0x0000E2D1
			public ICollection<TKey> Keys
			{
				get
				{
					return this._dictionary.Keys;
				}
			}

			// Token: 0x06000556 RID: 1366 RVA: 0x000100DE File Offset: 0x0000E2DE
			public bool Remove(TKey key)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000557 RID: 1367 RVA: 0x000100E5 File Offset: 0x0000E2E5
			public bool TryGetValue(TKey key, out TValue value)
			{
				value = this[key];
				return true;
			}

			// Token: 0x17000157 RID: 343
			// (get) Token: 0x06000558 RID: 1368 RVA: 0x000100F5 File Offset: 0x0000E2F5
			public ICollection<TValue> Values
			{
				get
				{
					return this._dictionary.Values;
				}
			}

			// Token: 0x17000158 RID: 344
			public TValue this[TKey key]
			{
				get
				{
					return this.Get(key);
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			// Token: 0x0600055B RID: 1371 RVA: 0x00010112 File Offset: 0x0000E312
			public void Add(KeyValuePair<TKey, TValue> item)
			{
				throw new NotImplementedException();
			}

			// Token: 0x0600055C RID: 1372 RVA: 0x00010119 File Offset: 0x0000E319
			public void Clear()
			{
				throw new NotImplementedException();
			}

			// Token: 0x0600055D RID: 1373 RVA: 0x00010120 File Offset: 0x0000E320
			public bool Contains(KeyValuePair<TKey, TValue> item)
			{
				throw new NotImplementedException();
			}

			// Token: 0x0600055E RID: 1374 RVA: 0x00010127 File Offset: 0x0000E327
			public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
			{
				throw new NotImplementedException();
			}

			// Token: 0x17000159 RID: 345
			// (get) Token: 0x0600055F RID: 1375 RVA: 0x0001012E File Offset: 0x0000E32E
			public int Count
			{
				get
				{
					return this._dictionary.Count;
				}
			}

			// Token: 0x1700015A RID: 346
			// (get) Token: 0x06000560 RID: 1376 RVA: 0x0001013B File Offset: 0x0000E33B
			public bool IsReadOnly
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			// Token: 0x06000561 RID: 1377 RVA: 0x00010142 File Offset: 0x0000E342
			public bool Remove(KeyValuePair<TKey, TValue> item)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000562 RID: 1378 RVA: 0x00010149 File Offset: 0x0000E349
			public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
			{
				return this._dictionary.GetEnumerator();
			}

			// Token: 0x06000563 RID: 1379 RVA: 0x0001015B File Offset: 0x0000E35B
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this._dictionary.GetEnumerator();
			}

			// Token: 0x04000190 RID: 400
			private readonly object _lock = new object();

			// Token: 0x04000191 RID: 401
			private readonly ReflectionUtils.ThreadSafeDictionaryValueFactory<TKey, TValue> _valueFactory;

			// Token: 0x04000192 RID: 402
			private Dictionary<TKey, TValue> _dictionary;
		}
	}
}
