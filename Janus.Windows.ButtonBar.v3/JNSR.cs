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

namespace Janus.Windows.ButtonBar
{
	// Token: 0x02000068 RID: 104
	internal class JNSR : LicenseContext
	{
		// Token: 0x06000523 RID: 1315 RVA: 0x00023AAC File Offset: 0x00021CAC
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
				Stream stream = JNSR.a(uri);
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

		// Token: 0x06000524 RID: 1316 RVA: 0x00023BE4 File Offset: 0x00021DE4
		private string a(Type A_1, Assembly A_2)
		{
			FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
			fileIOPermission.Assert();
			string result;
			try
			{
				string text = new Uri(A_2.EscapedCodeBase).LocalPath;
				text = new FileInfo(text).Name;
				Stream stream = A_2.GetManifestResourceStream(text + global::a.a("ᒗᓕᓒᓌᓎᓗᓜᓎᓜ"));
				if (stream == null)
				{
					stream = this.a(A_2, text + global::a.a("ᒗᓕᓒᓌᓎᓗᓜᓎᓜ"));
				}
				result = this.a(A_1, text, stream);
			}
			catch
			{
				result = null;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00023C84 File Offset: 0x00021E84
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

		// Token: 0x06000526 RID: 1318 RVA: 0x00023D48 File Offset: 0x00021F48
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

		// Token: 0x06000527 RID: 1319 RVA: 0x00023D90 File Offset: 0x00021F90
		private Hashtable a(Stream A_1, string A_2)
		{
			IFormatter formatter = new BinaryFormatter();
			new SecurityPermission(SecurityPermissionFlag.SerializationFormatter).Assert();
			object obj;
			try
			{
				obj = formatter.Deserialize(A_1);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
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

		// Token: 0x06000528 RID: 1320 RVA: 0x00023E08 File Offset: 0x00022008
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

		// Token: 0x06000529 RID: 1321 RVA: 0x00023E58 File Offset: 0x00022058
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
