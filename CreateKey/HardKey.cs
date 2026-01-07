using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using VietBaIT;

namespace VBITJSC
{
	// Token: 0x0200000A RID: 10
	public class HardKey
	{
		// Token: 0x06000050 RID: 80 RVA: 0x00002050 File Offset: 0x00001050
		public HardKey(string _AppType)
		{
			this.pwd = "";
			Utils.chk.AppType = _AppType;
			Thread thread = new Thread(new ThreadStart(this.Checking));
			thread.Start();
			this.AppType = _AppType;
			this.GenKey = this.GetGenKey();
			this.RegKey = this.GetRegKey();
			try
			{
				thread.Abort();
				Utils.chk.Close();
			}
			catch (Exception ex)
			{
				Utils.chk.Close();
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000020EC File Offset: 0x000010EC
		private void Checking()
		{
			Utils.chk.ShowDialog();
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000020FC File Offset: 0x000010FC
		private string GetRegKey()
		{
			string result;
			try
			{
				if (Operators.CompareString(this.GenKey, "", false) == 0)
				{
					result = "";
				}
				else
				{
					string text = new Encrypt("Rijndael")
					{
						SaltIVFile = Application.StartupPath + "\\data.dat"
					}.Mahoa(this.GenKey).Replace("\\", "").Replace("+", "").Replace("-", "").Replace("*", "").Replace("/", "").ToUpper();
					if (text.Length > 20)
					{
						text = text.Substring(0, 20);
					}
					result = text.ToUpper();
				}
			}
			catch (Exception ex)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000021E8 File Offset: 0x000011E8
		public string sGetRegKey(string Key1, string subKey1, string Subkey2)
		{
			return Interaction.GetSetting(Key1, subKey1, Subkey2, "");
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002204 File Offset: 0x00001204
		private string GetGenKey()
		{
			string text = "";
			Encrypt encrypt = new Encrypt("Rijndael");
			encrypt.SaltIVFile = Application.StartupPath + "\\data.dat";
			if (Operators.CompareString(this.AppType.Trim().ToUpper(), "HIS", false) != 0)
			{
				if (Operators.CompareString(this.AppType.Trim().ToUpper(), "GOLFMAN", false) != 0)
				{
					if (Operators.CompareString(this.AppType.Trim().ToUpper(), "DICOMVIEWER", false) != 0)
					{
						if (Operators.CompareString(this.AppType.Trim().ToUpper(), "LABLINK", false) != 0)
						{
							if (Operators.CompareString(this.AppType.Trim().ToUpper(), "RISLINK", false) != 0)
							{
								return "";
							}
						}
					}
				}
			}
			string result2;
			try
			{
				object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(Interaction.GetObject("Winmgmts:{impersonationLevel=impersonate}", null), null, "InstancesOf", new object[]
				{
					"Win32_Processor"
				}, null, null, null));
				try
				{
					foreach (object obj in ((IEnumerable)objectValue))
					{
						object objectValue2 = RuntimeHelpers.GetObjectValue(obj);
						if ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "ProcessorID", new object[0], null, null, null))) & !Information.IsNothing(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "ProcessorID", new object[0], null, null, null)))) && Operators.CompareString(Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(objectValue2, null, "ProcessorID", new object[0], null, null, null))), "", false) != 0)
						{
							text = Conversions.ToString(Operators.ConcatenateObject(text, NewLateBinding.LateGet(objectValue2, null, "ProcessorID", new object[0], null, null, null)));
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(Interaction.GetObject("Winmgmts:{impersonationLevel=impersonate}", null), null, "InstancesOf", new object[]
				{
					"Win32_PhysicalMedia"
				}, null, null, null));
				try
				{
					foreach (object obj2 in ((IEnumerable)objectValue))
					{
						object objectValue2 = RuntimeHelpers.GetObjectValue(obj2);
						if ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "SerialNumber", new object[0], null, null, null))) & !Information.IsNothing(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "SerialNumber", new object[0], null, null, null)))) && Operators.CompareString(Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(objectValue2, null, "SerialNumber", new object[0], null, null, null))), "", false) != 0)
						{
							text = Conversions.ToString(Operators.ConcatenateObject(text, NewLateBinding.LateGet(objectValue2, null, "SerialNumber", new object[0], null, null, null)));
							this.pwd = Conversions.ToString(Operators.ConcatenateObject(this.pwd, NewLateBinding.LateGet(objectValue2, null, "SerialNumber", new object[0], null, null, null)));
						}
					}
				}
				finally
				{
					IEnumerator enumerator2;
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
				if ((text != null & !Information.IsDBNull(text)) && text.Length > 20)
				{
					text = text.Substring(0, 20);
				}
				encrypt.sPwd = this.pwd;
				string result = text;
				string text2 = encrypt.Mahoa(text).Replace("\\", "").Replace("+", "").Replace("-", "").Replace("*", "").Replace("/", "").ToUpper();
				string text3 = encrypt.Mahoa(text2).Replace("\\", "").Replace("+", "").Replace("-", "").Replace("*", "").Replace("/", "").ToUpper();
				if (text2.Length > 20)
				{
					text2 = text2.Substring(0, 20);
				}
				if (text3.Length > 20)
				{
					text3 = text3.Substring(0, 20);
				}
				Utils.bHasFound = true;
				if (Operators.CompareString(this.AppType.Trim().ToUpper(), "DICOMVIEWER", false) != 0)
				{
					if (Operators.CompareString(this.AppType.Trim().ToUpper(), "GOLFMAN", false) != 0)
					{
						if (Operators.CompareString(this.AppType.Trim().ToUpper(), "HIS", false) != 0)
						{
							if (Operators.CompareString(this.AppType.Trim().ToUpper(), "RISLINK", false) == 0)
							{
								return text3;
							}
							return result;
						}
					}
				}
				result2 = text2;
			}
			catch (Exception ex)
			{
				result2 = "";
			}
			return result2;
		}

		// Token: 0x04000024 RID: 36
		private string AppType;

		// Token: 0x04000025 RID: 37
		public string GenKey;

		// Token: 0x04000026 RID: 38
		public string RegKey;

		// Token: 0x04000027 RID: 39
		public string pwd;
	}
}
