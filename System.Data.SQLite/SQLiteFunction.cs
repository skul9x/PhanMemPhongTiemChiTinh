using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Data.SQLite
{
	// Token: 0x02000010 RID: 16
	public abstract class SQLiteFunction : IDisposable
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x000AD32C File Offset: 0x000A872C
		protected SQLiteFunction()
		{
			this._contextDataList = new Dictionary<long, SQLiteFunction.AggregateData>();
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x000AD33F File Offset: 0x000A873F
		public SQLiteConvert SQLiteConvert
		{
			get
			{
				return this._base;
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000AD347 File Offset: 0x000A8747
		public virtual object Invoke(object[] args)
		{
			return null;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000AD34A File Offset: 0x000A874A
		public virtual void Step(object[] args, int stepNumber, ref object contextData)
		{
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000AD34C File Offset: 0x000A874C
		public virtual object Final(object contextData)
		{
			return null;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000AD34F File Offset: 0x000A874F
		public virtual int Compare(string param1, string param2)
		{
			return 0;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000AD354 File Offset: 0x000A8754
		internal object[] ConvertParams(int nArgs, IntPtr argsptr)
		{
			object[] array = new object[nArgs];
			IntPtr[] array2 = new IntPtr[nArgs];
			Marshal.Copy(argsptr, array2, 0, nArgs);
			for (int i = 0; i < nArgs; i++)
			{
				switch (this._base.GetParamValueType(array2[i]))
				{
				case TypeAffinity.Int64:
					array[i] = this._base.GetParamValueInt64(array2[i]);
					break;
				case TypeAffinity.Double:
					array[i] = this._base.GetParamValueDouble(array2[i]);
					break;
				case TypeAffinity.Text:
					array[i] = this._base.GetParamValueText(array2[i]);
					break;
				case TypeAffinity.Blob:
				{
					int num = (int)this._base.GetParamValueBytes(array2[i], 0, null, 0, 0);
					byte[] array3 = new byte[num];
					this._base.GetParamValueBytes(array2[i], 0, array3, 0, num);
					array[i] = array3;
					break;
				}
				case TypeAffinity.Null:
					array[i] = DBNull.Value;
					break;
				case TypeAffinity.DateTime:
					array[i] = this._base.ToDateTime(this._base.GetParamValueText(array2[i]));
					break;
				}
			}
			return array;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000AD4C0 File Offset: 0x000A88C0
		private void SetReturnValue(IntPtr context, object returnValue)
		{
			if (returnValue == null || returnValue == DBNull.Value)
			{
				this._base.ReturnNull(context);
				return;
			}
			Type type = returnValue.GetType();
			if (type == typeof(DateTime))
			{
				this._base.ReturnText(context, this._base.ToString((DateTime)returnValue));
				return;
			}
			Exception ex = returnValue as Exception;
			if (ex != null)
			{
				this._base.ReturnError(context, ex.Message);
				return;
			}
			switch (SQLiteConvert.TypeToAffinity(type))
			{
			case TypeAffinity.Int64:
				this._base.ReturnInt64(context, Convert.ToInt64(returnValue, CultureInfo.CurrentCulture));
				return;
			case TypeAffinity.Double:
				this._base.ReturnDouble(context, Convert.ToDouble(returnValue, CultureInfo.CurrentCulture));
				return;
			case TypeAffinity.Text:
				this._base.ReturnText(context, returnValue.ToString());
				return;
			case TypeAffinity.Blob:
				this._base.ReturnBlob(context, (byte[])returnValue);
				return;
			case TypeAffinity.Null:
				this._base.ReturnNull(context);
				return;
			default:
				return;
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000AD5BA File Offset: 0x000A89BA
		internal void ScalarCallback(IntPtr context, int nArgs, IntPtr argsptr)
		{
			this._context = context;
			this.SetReturnValue(context, this.Invoke(this.ConvertParams(nArgs, argsptr)));
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000AD5D8 File Offset: 0x000A89D8
		internal int CompareCallback(IntPtr ptr, int len1, IntPtr ptr1, int len2, IntPtr ptr2)
		{
			return this.Compare(SQLiteConvert.UTF8ToString(ptr1, len1), SQLiteConvert.UTF8ToString(ptr2, len2));
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x000AD5F0 File Offset: 0x000A89F0
		internal int CompareCallback16(IntPtr ptr, int len1, IntPtr ptr1, int len2, IntPtr ptr2)
		{
			return this.Compare(SQLite3_UTF16.UTF16ToString(ptr1, len1), SQLite3_UTF16.UTF16ToString(ptr2, len2));
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000AD608 File Offset: 0x000A8A08
		internal void StepCallback(IntPtr context, int nArgs, IntPtr argsptr)
		{
			long key = (long)this._base.AggregateContext(context);
			SQLiteFunction.AggregateData aggregateData;
			if (!this._contextDataList.TryGetValue(key, out aggregateData))
			{
				aggregateData = new SQLiteFunction.AggregateData();
				this._contextDataList[key] = aggregateData;
			}
			try
			{
				this._context = context;
				this.Step(this.ConvertParams(nArgs, argsptr), aggregateData._count, ref aggregateData._data);
			}
			finally
			{
				aggregateData._count++;
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000AD68C File Offset: 0x000A8A8C
		internal void FinalCallback(IntPtr context)
		{
			long key = (long)this._base.AggregateContext(context);
			object obj = null;
			if (this._contextDataList.ContainsKey(key))
			{
				obj = this._contextDataList[key]._data;
				this._contextDataList.Remove(key);
			}
			this._context = context;
			this.SetReturnValue(context, this.Final(obj));
			IDisposable disposable = obj as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000AD700 File Offset: 0x000A8B00
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				foreach (KeyValuePair<long, SQLiteFunction.AggregateData> keyValuePair in this._contextDataList)
				{
					IDisposable disposable = keyValuePair.Value._data as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
				this._contextDataList.Clear();
				this._InvokeFunc = null;
				this._StepFunc = null;
				this._FinalFunc = null;
				this._CompareFunc = null;
				this._base = null;
				this._contextDataList = null;
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000AD7A0 File Offset: 0x000A8BA0
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000AD7AC File Offset: 0x000A8BAC
		[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
		static SQLiteFunction()
		{
			try
			{
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				int num = assemblies.Length;
				AssemblyName name = Assembly.GetCallingAssembly().GetName();
				int i = 0;
				while (i < num)
				{
					bool flag = false;
					Type[] types;
					try
					{
						AssemblyName[] referencedAssemblies = assemblies[i].GetReferencedAssemblies();
						int num2 = referencedAssemblies.Length;
						for (int j = 0; j < num2; j++)
						{
							if (referencedAssemblies[j].Name == name.Name)
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							goto IL_100;
						}
						types = assemblies[i].GetTypes();
					}
					catch (ReflectionTypeLoadException ex)
					{
						types = ex.Types;
					}
					goto IL_90;
					IL_100:
					i++;
					continue;
					IL_90:
					int num3 = types.Length;
					for (int k = 0; k < num3; k++)
					{
						if (types[k] != null)
						{
							object[] customAttributes = types[k].GetCustomAttributes(typeof(SQLiteFunctionAttribute), false);
							int num4 = customAttributes.Length;
							for (int l = 0; l < num4; l++)
							{
								SQLiteFunctionAttribute sqliteFunctionAttribute = customAttributes[l] as SQLiteFunctionAttribute;
								if (sqliteFunctionAttribute != null)
								{
									sqliteFunctionAttribute._instanceType = types[k];
									SQLiteFunction._registeredFunctions.Add(sqliteFunctionAttribute);
								}
							}
						}
					}
					goto IL_100;
				}
			}
			catch
			{
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000AD900 File Offset: 0x000A8D00
		public static void RegisterFunction(Type typ)
		{
			object[] customAttributes = typ.GetCustomAttributes(typeof(SQLiteFunctionAttribute), false);
			int num = customAttributes.Length;
			for (int i = 0; i < num; i++)
			{
				SQLiteFunctionAttribute sqliteFunctionAttribute = customAttributes[i] as SQLiteFunctionAttribute;
				if (sqliteFunctionAttribute != null)
				{
					sqliteFunctionAttribute._instanceType = typ;
					SQLiteFunction._registeredFunctions.Add(sqliteFunctionAttribute);
				}
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000AD950 File Offset: 0x000A8D50
		internal static SQLiteFunction[] BindFunctions(SQLiteBase sqlbase)
		{
			List<SQLiteFunction> list = new List<SQLiteFunction>();
			foreach (SQLiteFunctionAttribute sqliteFunctionAttribute in SQLiteFunction._registeredFunctions)
			{
				SQLiteFunction sqliteFunction = (SQLiteFunction)Activator.CreateInstance(sqliteFunctionAttribute._instanceType);
				sqliteFunction._base = sqlbase;
				sqliteFunction._InvokeFunc = ((sqliteFunctionAttribute.FuncType == FunctionType.Scalar) ? new SQLiteCallback(sqliteFunction.ScalarCallback) : null);
				sqliteFunction._StepFunc = ((sqliteFunctionAttribute.FuncType == FunctionType.Aggregate) ? new SQLiteCallback(sqliteFunction.StepCallback) : null);
				sqliteFunction._FinalFunc = ((sqliteFunctionAttribute.FuncType == FunctionType.Aggregate) ? new SQLiteFinalCallback(sqliteFunction.FinalCallback) : null);
				sqliteFunction._CompareFunc = ((sqliteFunctionAttribute.FuncType == FunctionType.Collation) ? new SQLiteCollation(sqliteFunction.CompareCallback) : null);
				sqliteFunction._CompareFunc16 = ((sqliteFunctionAttribute.FuncType == FunctionType.Collation) ? new SQLiteCollation(sqliteFunction.CompareCallback16) : null);
				if (sqliteFunctionAttribute.FuncType != FunctionType.Collation)
				{
					sqlbase.CreateFunction(sqliteFunctionAttribute.Name, sqliteFunctionAttribute.Arguments, sqliteFunction is SQLiteFunctionEx, sqliteFunction._InvokeFunc, sqliteFunction._StepFunc, sqliteFunction._FinalFunc);
				}
				else
				{
					sqlbase.CreateCollation(sqliteFunctionAttribute.Name, sqliteFunction._CompareFunc, sqliteFunction._CompareFunc16);
				}
				list.Add(sqliteFunction);
			}
			SQLiteFunction[] array = new SQLiteFunction[list.Count];
			list.CopyTo(array, 0);
			return array;
		}

		// Token: 0x0400004E RID: 78
		internal SQLiteBase _base;

		// Token: 0x0400004F RID: 79
		private Dictionary<long, SQLiteFunction.AggregateData> _contextDataList;

		// Token: 0x04000050 RID: 80
		private SQLiteCallback _InvokeFunc;

		// Token: 0x04000051 RID: 81
		private SQLiteCallback _StepFunc;

		// Token: 0x04000052 RID: 82
		private SQLiteFinalCallback _FinalFunc;

		// Token: 0x04000053 RID: 83
		private SQLiteCollation _CompareFunc;

		// Token: 0x04000054 RID: 84
		private SQLiteCollation _CompareFunc16;

		// Token: 0x04000055 RID: 85
		internal IntPtr _context;

		// Token: 0x04000056 RID: 86
		private static List<SQLiteFunctionAttribute> _registeredFunctions = new List<SQLiteFunctionAttribute>();

		// Token: 0x02000011 RID: 17
		private class AggregateData
		{
			// Token: 0x04000057 RID: 87
			internal int _count = 1;

			// Token: 0x04000058 RID: 88
			internal object _data;
		}
	}
}
