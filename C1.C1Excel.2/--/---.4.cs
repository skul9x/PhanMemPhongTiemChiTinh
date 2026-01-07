using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;

namespace \u0007\u0004\u0002
{
	// Token: 0x020000A5 RID: 165
	internal static class \u0010\u0004\u0002
	{
		// Token: 0x0600067A RID: 1658 RVA: 0x000343B8 File Offset: 0x00030BB8
		internal static string \u0011\u0005\u0002(LicenseContext context, Type type, Assembly resAsm)
		{
			string text = (string)\u0010\u0004\u0002.\u0001[type.AssemblyQualifiedName];
			if (text != null)
			{
				return text;
			}
			if (resAsm != null)
			{
				bool flag;
				if (\u0010\u0004\u0002.\u0002.TryGetValue(resAsm, out flag))
				{
					goto IL_67;
				}
			}
			try
			{
				text = context.GetSavedLicenseKey(type, resAsm);
				if (!string.IsNullOrEmpty(text))
				{
					\u0010\u0004\u0002.\u0001[type.AssemblyQualifiedName] = text;
					return text;
				}
			}
			catch (Exception)
			{
				if (resAsm != null)
				{
					\u0010\u0004\u0002.\u0002[resAsm] = true;
				}
			}
			try
			{
				IL_67:
				text = \u0010\u0004\u0002.\u0012\u009F\u0002(context, type, resAsm);
				if (!string.IsNullOrEmpty(text))
				{
					\u0010\u0004\u0002.\u0001[type.AssemblyQualifiedName] = text;
					return text;
				}
			}
			catch (Exception)
			{
			}
			return null;
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00034478 File Offset: 0x00030C78
		private static string \u0012\u009F\u0002(LicenseContext context, Type type, Assembly resAsm)
		{
			Uri uri = null;
			if (resAsm == null)
			{
				AppDomainSetup setupInformation = AppDomain.CurrentDomain.SetupInformation;
				string licenseFile = setupInformation.LicenseFile;
				string applicationBase = setupInformation.ApplicationBase;
				if (licenseFile != null && applicationBase != null)
				{
					uri = new Uri(new Uri(applicationBase), licenseFile);
				}
			}
			if (uri == null)
			{
				if (resAsm == null)
				{
					resAsm = Assembly.GetEntryAssembly();
				}
				if (resAsm == null)
				{
					Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
					Array.Reverse(assemblies);
					foreach (Assembly assembly in assemblies)
					{
						if (!(assembly is AssemblyBuilder))
						{
							try
							{
								string text = \u0010\u0004\u0002.\u0012\u0005\u0002(assembly.EscapedCodeBase);
								text = new FileInfo(text).Name;
								Stream stream = \u0010\u0004\u0002.\u0013\u0005\u0002(assembly, text + ".licenses");
								if (stream != null)
								{
									\u0010\u0004\u0002.\u0014\u0005\u0002(stream, text);
									break;
								}
							}
							catch
							{
							}
						}
					}
				}
				else if (!(resAsm is AssemblyBuilder))
				{
					string name = resAsm.ManifestModule.Name;
					string name2 = name + ".licenses";
					Stream stream2 = \u0010\u0004\u0002.\u0013\u0005\u0002(resAsm, name2);
					if (stream2 != null)
					{
						\u0010\u0004\u0002.\u0014\u0005\u0002(stream2, name);
					}
				}
			}
			else
			{
				Stream stream3 = \u0010\u0004\u0002.\u0015\u0005\u0002(uri);
				if (stream3 != null)
				{
					string[] segments = uri.Segments;
					string text2 = segments[segments.Length - 1];
					string key = text2.Substring(0, text2.LastIndexOf("."));
					\u0010\u0004\u0002.\u0014\u0005\u0002(stream3, key);
				}
			}
			return (string)\u0010\u0004\u0002.\u0001[type.AssemblyQualifiedName];
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x000345F8 File Offset: 0x00030DF8
		private static string \u0012\u0005\u0002(string fileName)
		{
			Uri uri = new Uri(fileName);
			return uri.LocalPath + uri.Fragment;
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00034620 File Offset: 0x00030E20
		private static Stream \u0013\u0005\u0002(Assembly satellite, string name)
		{
			string str = satellite.FullName.Split(new char[]
			{
				','
			})[0];
			foreach (string text in satellite.GetManifestResourceNames())
			{
				if (string.Compare(text, name, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text, str + ".exe.licenses", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text, str + ".dll.licenses", StringComparison.OrdinalIgnoreCase) == 0)
				{
					name = text;
					break;
				}
			}
			return satellite.GetManifestResourceStream(name);
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x000346A4 File Offset: 0x00030EA4
		private static void \u0014\u0005\u0002(Stream stream, string key)
		{
			\u0010\u0004\u0002.\u0011\u0004\u0002 u0011_u0004_u = new \u0010\u0004\u0002.\u0011\u0004\u0002(stream);
			if (u0011_u0004_u != null && u0011_u0004_u.IsValid)
			{
				Hashtable hashtable = u0011_u0004_u.\u0016\u0005\u0002();
				foreach (object obj in hashtable.Keys)
				{
					string key2 = (string)obj;
					\u0010\u0004\u0002.\u0001[key2] = hashtable[key2];
				}
			}
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00034724 File Offset: 0x00030F24
		private static Stream \u0015\u0005\u0002(Uri resourceUri)
		{
			return new WebClient
			{
				Credentials = CredentialCache.DefaultCredentials
			}.OpenRead(resourceUri.ToString());
		}

		// Token: 0x04000625 RID: 1573
		private static Hashtable \u0001 = new Hashtable();

		// Token: 0x04000626 RID: 1574
		private static Dictionary<Assembly, bool> \u0002 = new Dictionary<Assembly, bool>();

		// Token: 0x020000A6 RID: 166
		private class \u0011\u0004\u0002
		{
			// Token: 0x06000681 RID: 1665 RVA: 0x00034768 File Offset: 0x00030F68
			public \u0011\u0004\u0002(Stream stream)
			{
				int num = (int)stream.Length;
				this.\u0005 = new byte[num];
				this.\u0006 = stream.Read(this.\u0005, 0, this.\u0005.Length);
				this.\u001F\u0005\u0002();
				this.\u0005 = null;
			}

			// Token: 0x170001DE RID: 478
			// (get) Token: 0x06000682 RID: 1666 RVA: 0x000347CC File Offset: 0x00030FCC
			public bool IsValid
			{
				get
				{
					return this.\u0004;
				}
			}

			// Token: 0x06000683 RID: 1667 RVA: 0x000347D4 File Offset: 0x00030FD4
			public Hashtable \u0016\u0005\u0002()
			{
				Hashtable hashtable = null;
				if (this.\u0004)
				{
					hashtable = new Hashtable();
					for (int i = 0; i < this.\u0001.Length; i++)
					{
						hashtable.Add(this.\u0001[i], this.\u0002[i]);
					}
				}
				return hashtable;
			}

			// Token: 0x06000684 RID: 1668 RVA: 0x0003481C File Offset: 0x0003101C
			private void \u0017\u0005\u0002(string hexdump)
			{
				string text = hexdump.Replace(" ", string.Empty);
				for (int i = 0; i < text.Length / 2; i++)
				{
					string text2 = text.Substring(i * 2, 2);
					if (text2 != "??")
					{
						byte.Parse(text2, NumberStyles.HexNumber);
						byte b = this.\u0005[this.\u0007 + i];
					}
				}
				this.\u0007 += text.Length / 2;
			}

			// Token: 0x06000685 RID: 1669 RVA: 0x00034898 File Offset: 0x00031098
			private int \u0018\u0005\u0002()
			{
				int num = (int)this.ReadByte();
				if (num > 127)
				{
					int num2 = (int)this.ReadByte();
					num |= num2 << 7;
					if (num2 > 127)
					{
						int num3 = (int)this.ReadByte();
						num |= num3 << 14;
					}
				}
				return num;
			}

			// Token: 0x06000686 RID: 1670 RVA: 0x000348D4 File Offset: 0x000310D4
			private byte ReadByte()
			{
				byte result = this.\u0005[this.\u0007];
				this.\u0007++;
				return result;
			}

			// Token: 0x06000687 RID: 1671 RVA: 0x00034900 File Offset: 0x00031100
			private int \u001A\u0005\u0002()
			{
				int result = (int)this.\u0005[this.\u0007] | (int)this.\u0005[this.\u0007 + 1] << 8 | (int)this.\u0005[this.\u0007 + 2] << 16 | (int)this.\u0005[this.\u0007 + 3] << 24;
				this.\u0007 += 4;
				return result;
			}

			// Token: 0x06000688 RID: 1672 RVA: 0x00034964 File Offset: 0x00031164
			private void \u001B\u0005\u0002(int objectid, object obj)
			{
				this.\u0008[objectid] = obj;
			}

			// Token: 0x06000689 RID: 1673 RVA: 0x00034974 File Offset: 0x00031174
			private object \u001C\u0005\u0002(int objectid)
			{
				return this.\u0008[objectid];
			}

			// Token: 0x0600068A RID: 1674 RVA: 0x00034990 File Offset: 0x00031190
			private string \u001D\u0005\u0002()
			{
				int num = (int)this.ReadByte();
				int objectid = this.\u001A\u0005\u0002();
				if (num == 9)
				{
					return (string)this.\u001C\u0005\u0002(objectid);
				}
				if (num == 6)
				{
					int num2 = this.\u0018\u0005\u0002();
					char[] chars = Encoding.UTF8.GetChars(this.\u0005, this.\u0007, num2);
					string text = new string(chars);
					this.\u0007 += num2;
					this.\u001B\u0005\u0002(objectid, text);
					return text;
				}
				throw new Exception("invalid file");
			}

			// Token: 0x0600068B RID: 1675 RVA: 0x00034A10 File Offset: 0x00031210
			private string[] \u001E\u0005\u0002()
			{
				this.\u0017\u0005\u0002("10");
				int objectid = this.\u001A\u0005\u0002();
				int num = this.\u001A\u0005\u0002();
				List<string> list = new List<string>();
				for (int i = 0; i < num; i++)
				{
					string item = this.\u001D\u0005\u0002();
					list.Add(item);
				}
				string[] array = list.ToArray();
				this.\u001B\u0005\u0002(objectid, array);
				return array;
			}

			// Token: 0x0600068C RID: 1676 RVA: 0x00034A6C File Offset: 0x0003126C
			private void \u001F\u0005\u0002()
			{
				this.\u0017\u0005\u0002("00010000 00ffffff ff010000 00000000");
				this.\u0017\u0005\u0002("00100100 00000200 0000             ");
				this.\u0003 = this.\u001D\u0005\u0002();
				this.\u0017\u0005\u0002("           090300 00000403 0000001c");
				this.\u0017\u0005\u0002("53797374 656d2e43 6f6c6c65 6374696f");
				this.\u0017\u0005\u0002("6e732e48 61736874 61626c65 07000000");
				this.\u0017\u0005\u0002("0a4c6f61 64466163 746f7207 56657273");
				this.\u0017\u0005\u0002("696f6e08 436f6d70 61726572 10486173");
				this.\u0017\u0005\u0002("68436f64 6550726f 76696465 72084861");
				this.\u0017\u0005\u0002("73685369 7a65044b 65797306 56616c75");
				this.\u0017\u0005\u0002("65730000 03030005 050b081c 53797374");
				this.\u0017\u0005\u0002("656d2e43 6f6c6c65 6374696f 6e732e49");
				this.\u0017\u0005\u0002("436f6d70 61726572 24537973 74656d2e");
				this.\u0017\u0005\u0002("436f6c6c 65637469 6f6e732e 49486173");
				this.\u0017\u0005\u0002("68436f64 6550726f 76696465 7208ec51");
				this.\u0017\u0005\u0002("383f??00 00000a0a ??000000 09040000");
				this.\u0017\u0005\u0002("00090500 0000");
				this.\u0001 = this.\u001E\u0005\u0002();
				this.\u0002 = this.\u001E\u0005\u0002();
				this.\u0017\u0005\u0002("0b");
				if (this.\u0007 != this.\u0006)
				{
					throw new Exception("LicenseFileReader5");
				}
			}

			// Token: 0x04000627 RID: 1575
			private string[] \u0001;

			// Token: 0x04000628 RID: 1576
			private string[] \u0002;

			// Token: 0x04000629 RID: 1577
			private string \u0003;

			// Token: 0x0400062A RID: 1578
			private bool \u0004 = true;

			// Token: 0x0400062B RID: 1579
			private byte[] \u0005;

			// Token: 0x0400062C RID: 1580
			private int \u0006;

			// Token: 0x0400062D RID: 1581
			private int \u0007;

			// Token: 0x0400062E RID: 1582
			private Dictionary<int, object> \u0008 = new Dictionary<int, object>();
		}
	}
}
