using System;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000068 RID: 104
	public abstract class RegistryKeyBase
	{
		// Token: 0x060002A1 RID: 673
		public abstract void Close();

		// Token: 0x060002A2 RID: 674
		protected abstract object DoGetValue(string valueName);

		// Token: 0x060002A3 RID: 675
		public abstract IRegistryKey DoOpenSubKey(string name);

		// Token: 0x060002A4 RID: 676 RVA: 0x00007F48 File Offset: 0x00006F48
		public bool? GetBoolValue(string valueName)
		{
			return new bool?(this.GetIntValue(valueName).Value == 1);
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00007F6C File Offset: 0x00006F6C
		public T? GetEnumValue<T>(string valueName) where T : struct
		{
			string stringValue = this.GetStringValue(valueName);
			T? result;
			try
			{
				result = new T?((T)((object)Enum.Parse(typeof(T), stringValue)));
			}
			catch (ArgumentException)
			{
				throw new RegistryAccessException(string.Format(Resources.Culture, Resources.ExceptionRegistryValueNotEnumValue, new object[]
				{
					this.Name,
					valueName,
					typeof(T).Name,
					stringValue
				}));
			}
			return result;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00007FF0 File Offset: 0x00006FF0
		public int? GetIntValue(string valueName)
		{
			object value = this.GetValue(valueName);
			int? result;
			try
			{
				result = new int?((int)value);
			}
			catch (InvalidCastException)
			{
				throw new RegistryAccessException(string.Format(Resources.Culture, Resources.ExceptionRegistryValueOfWrongType, new object[]
				{
					this.Name,
					valueName,
					typeof(int).Name,
					value.GetType().Name
				}));
			}
			return result;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x00008070 File Offset: 0x00007070
		public string GetStringValue(string valueName)
		{
			object value = this.GetValue(valueName);
			string result;
			try
			{
				result = (string)value;
			}
			catch (InvalidCastException)
			{
				throw new RegistryAccessException(string.Format(Resources.Culture, Resources.ExceptionRegistryValueOfWrongType, new object[]
				{
					this.Name,
					valueName,
					typeof(string).Name,
					value.GetType().Name
				}));
			}
			return result;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x000080EC File Offset: 0x000070EC
		public Type GetTypeValue(string valueName)
		{
			string stringValue = this.GetStringValue(valueName);
			Type type = Type.GetType(stringValue, false);
			if (type == null)
			{
				throw new RegistryAccessException(string.Format(Resources.Culture, Resources.ExceptionRegistryValueNotTypeName, new object[]
				{
					this.Name,
					valueName,
					stringValue
				}));
			}
			return type;
		}

		// Token: 0x060002A9 RID: 681
		public abstract string[] GetValueNames();

		// Token: 0x060002AA RID: 682 RVA: 0x0000813B File Offset: 0x0000713B
		public IRegistryKey OpenSubKey(string name)
		{
			RegistryKeyBase.CheckValidName(name, "name");
			return this.DoOpenSubKey(name);
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000814F File Offset: 0x0000714F
		public bool IsPolicyKey
		{
			get
			{
				return this.DoGetValue("Available") != null;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060002AC RID: 684
		public abstract string Name { get; }

		// Token: 0x060002AD RID: 685 RVA: 0x00008164 File Offset: 0x00007164
		private object GetValue(string valueName)
		{
			RegistryKeyBase.CheckValidName(valueName, "valueName");
			object obj = this.DoGetValue(valueName);
			if (obj == null)
			{
				throw new RegistryAccessException(string.Format(Resources.Culture, Resources.ExceptionMissingRegistryValue, new object[]
				{
					this.Name,
					valueName
				}));
			}
			return obj;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x000081B4 File Offset: 0x000071B4
		private static void CheckValidName(string name, string argumentName)
		{
			if (name == null)
			{
				throw new ArgumentNullException(argumentName);
			}
			if (name.Length == 0)
			{
				throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionArgumentEmpty, new object[]
				{
					argumentName
				}));
			}
		}

		// Token: 0x040000C6 RID: 198
		public const string PolicyValueName = "Available";
	}
}
