using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security;
using System.Security.Permissions;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000115 RID: 277
	internal class JNSBZ : LicenseContext
	{
		// Token: 0x060018AB RID: 6315 RVA: 0x00098774 File Offset: 0x00096974
		public override string GetSavedLicenseKey(Type type, Assembly resourceAssembly)
		{
			Uri uri = null;
			if (resourceAssembly == null)
			{
				string licenseFile = AppDomain.CurrentDomain.SetupInformation.LicenseFile;
				FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
				fileIOPermission.Assert();
				string applicationBase;
				try
				{
					applicationBase = AppDomain.CurrentDomain.SetupInformation.ApplicationBase;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				if (licenseFile != null && applicationBase != null)
				{
					uri = new Uri(new Uri(applicationBase), licenseFile);
				}
			}
			if (uri == null)
			{
				resourceAssembly = Assembly.GetEntryAssembly();
				string text = null;
				if (resourceAssembly != null)
				{
					text = this.a(type, resourceAssembly);
				}
				if (text != null && text.Length > 0)
				{
					return text;
				}
				foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
				{
					if (!(assembly is AssemblyBuilder))
					{
						text = this.a(type, assembly);
						if (text != null && text.Length > 0)
						{
							return text;
						}
					}
				}
			}
			else
			{
				Stream stream = JNSBZ.a(uri);
				if (stream != null)
				{
					string[] segments = uri.Segments;
					string text2 = segments[segments.Length - 1];
					string a_ = text2.Substring(0, text2.LastIndexOf(global::a.a("ᒗ")));
					return this.a(type, a_, stream);
				}
			}
			return null;
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x000988AC File Offset: 0x00096AAC
		private string a(Type A_1, Assembly A_2)
		{
			string text;
			try
			{
				text = new Uri(A_2.EscapedCodeBase).LocalPath;
				text = new FileInfo(text).Name;
			}
			catch
			{
				return null;
			}
			Stream stream = A_2.GetManifestResourceStream(text + global::a.a("ᒗᓕᓒᓌᓎᓗᓜᓎᓜ"));
			if (stream == null)
			{
				stream = this.a(A_2, text + global::a.a("ᒗᓕᓒᓌᓎᓗᓜᓎᓜ"));
				if (stream == null)
				{
					stream = this.a(A_2);
					if (stream != null)
					{
						text = A_2.GetName().Name + global::a.a("ᒗᓍᓕᓕ");
					}
				}
			}
			return this.a(A_1, text, stream);
		}

		// Token: 0x060018AD RID: 6317 RVA: 0x00098954 File Offset: 0x00096B54
		private Stream a(Assembly A_1)
		{
			string text = string.Empty;
			foreach (string text2 in A_1.GetManifestResourceNames())
			{
				if (text2.IndexOf(global::a.a("ᒗᓕᓒᓌᓎᓗᓜᓎᓜ")) >= 0)
				{
					text = text2;
					break;
				}
			}
			if (text.Length > 0)
			{
				return A_1.GetManifestResourceStream(text);
			}
			return null;
		}

		// Token: 0x060018AE RID: 6318 RVA: 0x000989AC File Offset: 0x00096BAC
		private string a(Type A_1, string A_2, Stream A_3)
		{
			Hashtable hashtable = null;
			if (A_3 != null)
			{
				hashtable = this.a(A_3, A_2.ToUpper(CultureInfo.InvariantCulture));
			}
			if (hashtable != null)
			{
				string strA = this.a(A_1.AssemblyQualifiedName);
				string key = A_1.AssemblyQualifiedName;
				foreach (object obj in hashtable.Keys)
				{
					string text = obj as string;
					if (text != null)
					{
						text = this.a(text);
						if (string.Compare(strA, text, false, CultureInfo.InvariantCulture) == 0)
						{
							key = (obj as string);
							break;
						}
					}
				}
				return (string)hashtable[key];
			}
			return null;
		}

		// Token: 0x060018AF RID: 6319 RVA: 0x00098A70 File Offset: 0x00096C70
		private Stream a(Assembly A_1, string A_2)
		{
			CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
			foreach (string text in A_1.GetManifestResourceNames())
			{
				if (compareInfo.Compare(text, A_2, CompareOptions.IgnoreCase) == 0)
				{
					A_2 = text;
					break;
				}
			}
			return A_1.GetManifestResourceStream(A_2);
		}

		// Token: 0x060018B0 RID: 6320 RVA: 0x00098AB8 File Offset: 0x00096CB8
		private Hashtable a(Stream A_1, string A_2)
		{
			IFormatter formatter = new BinaryFormatter();
			new SecurityPermission(SecurityPermissionFlag.SerializationFormatter).PermitOnly();
			new SecurityPermission(SecurityPermissionFlag.SerializationFormatter).Assert();
			object obj;
			try
			{
				obj = formatter.Deserialize(A_1);
			}
			catch
			{
				return null;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
				CodeAccessPermission.RevertPermitOnly();
			}
			if (obj is object[])
			{
				object[] array = (object[])obj;
				if (array[0] is string && (string)array[0] == A_2)
				{
					return (Hashtable)array[1];
				}
			}
			return null;
		}

		// Token: 0x060018B1 RID: 6321 RVA: 0x00098B58 File Offset: 0x00096D58
		private string a(string A_1)
		{
			int num = A_1.IndexOf(global::a.a("ᒿᓎᓛᓜᓒᓘᓗᒦ"));
			if (num == -1)
			{
				return A_1;
			}
			int num2 = A_1.IndexOf(',', num + 1);
			if (num2 == -1)
			{
				num -= 2;
				return A_1.Substring(0, num);
			}
			num2 += 2;
			return A_1.Remove(num, num2 - num);
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x00098BA8 File Offset: 0x00096DA8
		internal static Stream a(Uri A_0)
		{
			Stream result = null;
			PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
			permissionSet.Assert();
			try
			{
				result = new WebClient().OpenRead(A_0.ToString());
			}
			catch (Exception)
			{
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}
	}
}
