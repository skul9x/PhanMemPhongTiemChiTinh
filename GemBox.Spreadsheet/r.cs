using System;
using System.Collections.Generic;
using System.Text;
using GemBox.Spreadsheet;

// Token: 0x020000C8 RID: 200
internal class r : ar
{
	// Token: 0x06000764 RID: 1892 RVA: 0x00037613 File Offset: 0x00036613
	public r(DocumentProperties A_0) : base(A_0)
	{
	}

	// Token: 0x06000765 RID: 1893 RVA: 0x0003761C File Offset: 0x0003661C
	public byte[] e()
	{
		if (this.d.BuiltIn.Count == 0)
		{
			return null;
		}
		byte[] array = this.d();
		if (array == null)
		{
			return null;
		}
		List<byte> list = new List<byte>();
		this.a(list);
		list.AddRange(r.a(1, 4));
		list.AddRange(ar.a.ToByteArray());
		list.AddRange(r.a(48, 4));
		list.AddRange(array);
		int a_ = Math.Max(4096 - list.Count, list.Count % 4);
		list.AddRange(r.a(0, a_));
		return list.ToArray();
	}

	// Token: 0x06000766 RID: 1894 RVA: 0x000376B8 File Offset: 0x000366B8
	public byte[] f()
	{
		if (this.d.Custom.Count == 0)
		{
			return null;
		}
		List<byte> list = new List<byte>();
		this.a(list);
		list.AddRange(r.a(2, 4));
		list.AddRange(ar.c.ToByteArray());
		list.AddRange(r.a(68, 4));
		list.AddRange(ar.b.ToByteArray());
		list.AddRange(r.a(76, 4));
		list.AddRange(r.a(8, 4));
		list.AddRange(r.a(0, 4));
		list.AddRange(this.c());
		int a_ = Math.Max(4096 - list.Count, list.Count % 4);
		list.AddRange(r.a(0, a_));
		return list.ToArray();
	}

	// Token: 0x06000767 RID: 1895 RVA: 0x00037784 File Offset: 0x00036784
	private new void a(List<byte> A_0)
	{
		A_0.AddRange(r.a(65534, 2));
		A_0.AddRange(r.a(0, 2));
		if (Environment.OSVersion.Platform != PlatformID.Win32NT)
		{
			A_0.AddRange(r.a(0, 4));
		}
		else
		{
			byte b = BitConverter.GetBytes(Environment.OSVersion.Version.Major)[0];
			byte[] array = new byte[4];
			array[0] = b;
			array[2] = 2;
			A_0.AddRange(array);
		}
		A_0.AddRange(r.a(0, 16));
	}

	// Token: 0x06000768 RID: 1896 RVA: 0x00037808 File Offset: 0x00036808
	private new static byte[] a(int A_0, int A_1)
	{
		byte[] bytes = BitConverter.GetBytes(A_0);
		Array.Resize<byte>(ref bytes, A_1);
		return bytes;
	}

	// Token: 0x06000769 RID: 1897 RVA: 0x00037828 File Offset: 0x00036828
	private new static byte[] a(uint A_0, int A_1)
	{
		byte[] bytes = BitConverter.GetBytes(A_0);
		Array.Resize<byte>(ref bytes, A_1);
		return bytes;
	}

	// Token: 0x0600076A RID: 1898 RVA: 0x00037848 File Offset: 0x00036848
	private new static byte[] a(double A_0, int A_1)
	{
		byte[] bytes = BitConverter.GetBytes(A_0);
		Array.Resize<byte>(ref bytes, A_1);
		return bytes;
	}

	// Token: 0x0600076B RID: 1899 RVA: 0x00037868 File Offset: 0x00036868
	private new static byte[] a(string A_0)
	{
		Encoding encoding = new ASCIIEncoding();
		byte[] bytes = encoding.GetBytes(A_0 + "\0");
		int num = bytes.Length % 4;
		Array.Resize<byte>(ref bytes, bytes.Length + num);
		return bytes;
	}

	// Token: 0x0600076C RID: 1900 RVA: 0x000378A0 File Offset: 0x000368A0
	private new byte[] d()
	{
		IDictionary<BuiltInDocumentProperties, string> builtIn = this.d.BuiltIn;
		SortedDictionary<int, byte[]> sortedDictionary = new SortedDictionary<int, byte[]>();
		foreach (BuiltInDocumentProperties key in builtIn.Keys)
		{
			int key2;
			switch (key)
			{
			case BuiltInDocumentProperties.Title:
				key2 = 2;
				break;
			case BuiltInDocumentProperties.Author:
				key2 = 4;
				break;
			case BuiltInDocumentProperties.Subject:
				key2 = 3;
				break;
			case BuiltInDocumentProperties.Comments:
				key2 = 6;
				break;
			case BuiltInDocumentProperties.Category:
			case BuiltInDocumentProperties.Status:
				continue;
			case BuiltInDocumentProperties.Keywords:
				key2 = 5;
				break;
			case BuiltInDocumentProperties.LastSavedBy:
				key2 = 8;
				break;
			default:
				continue;
			}
			sortedDictionary.Add(key2, r.a(builtIn[key]));
		}
		if (sortedDictionary.Count == 0)
		{
			return null;
		}
		List<byte> list = new List<byte>();
		list.AddRange(r.a(sortedDictionary.Count + 1, 4));
		int num = 8 + (sortedDictionary.Count + 1) * 8;
		list.AddRange(r.a(1, 4));
		list.AddRange(r.a(num, 4));
		num += 6;
		foreach (int num2 in sortedDictionary.Keys)
		{
			list.AddRange(r.a(num2, 4));
			list.AddRange(r.a(num, 4));
			num += 8 + sortedDictionary[num2].Length;
		}
		list.AddRange(r.a(2, 2));
		list.AddRange(r.a(0, 2));
		list.AddRange(r.a(1252, 2));
		foreach (int key3 in sortedDictionary.Keys)
		{
			list.AddRange(r.a(30, 2));
			list.AddRange(r.a(0, 2));
			list.AddRange(r.a(sortedDictionary[key3].Length, 4));
			list.AddRange(sortedDictionary[key3]);
		}
		list.InsertRange(0, r.a(list.Count + 4, 4));
		return list.ToArray();
	}

	// Token: 0x0600076D RID: 1901 RVA: 0x00037AE4 File Offset: 0x00036AE4
	private new byte[] c()
	{
		List<byte> list = new List<byte>();
		List<byte> list2 = this.b();
		SortedDictionary<int, byte[]> sortedDictionary = this.a();
		list.AddRange(r.a(sortedDictionary.Count + 2, 4));
		int num = 8 + (sortedDictionary.Count + 2) * 8;
		list.AddRange(r.a(0, 4));
		list.AddRange(r.a(num, 4));
		num += list2.Count;
		list.AddRange(r.a(1, 4));
		list.AddRange(r.a(num, 4));
		num += 6;
		foreach (int num2 in sortedDictionary.Keys)
		{
			list.AddRange(r.a(num2, 4));
			list.AddRange(r.a(num, 4));
			num += sortedDictionary[num2].Length;
		}
		list.AddRange(list2.ToArray());
		list.AddRange(r.a(2, 2));
		list.AddRange(r.a(0, 2));
		list.AddRange(r.a(1252, 2));
		foreach (int key in sortedDictionary.Keys)
		{
			list.AddRange(sortedDictionary[key]);
		}
		list.InsertRange(0, r.a(list.Count + 4, 4));
		return list.ToArray();
	}

	// Token: 0x0600076E RID: 1902 RVA: 0x00037C70 File Offset: 0x00036C70
	private new List<byte> b()
	{
		List<byte> list = new List<byte>();
		IDictionary<string, object> custom = this.d.Custom;
		int num = 2;
		list.AddRange(r.a(custom.Count, 4));
		foreach (string a_ in custom.Keys)
		{
			list.AddRange(r.a(num++, 4));
			byte[] array = r.a(a_);
			list.AddRange(r.a(array.Length, 4));
			list.AddRange(array);
		}
		return list;
	}

	// Token: 0x0600076F RID: 1903 RVA: 0x00037D14 File Offset: 0x00036D14
	private new SortedDictionary<int, byte[]> a()
	{
		SortedDictionary<int, byte[]> sortedDictionary = new SortedDictionary<int, byte[]>();
		IDictionary<string, object> custom = this.d.Custom;
		int num = 2;
		foreach (string key in custom.Keys)
		{
			List<byte> list = new List<byte>();
			Type type = custom[key].GetType();
			if (type == typeof(string))
			{
				list.AddRange(r.a(30, 2));
				list.AddRange(r.a(0, 2));
				byte[] array = r.a(custom[key].ToString());
				list.AddRange(r.a(array.Length, 4));
				list.AddRange(array);
			}
			else if (type == typeof(int))
			{
				list.AddRange(r.a(3, 2));
				list.AddRange(r.a(0, 2));
				list.AddRange(r.a((int)custom[key], 4));
			}
			else if (type == typeof(double))
			{
				list.AddRange(r.a(5, 2));
				list.AddRange(r.a(0, 2));
				list.AddRange(r.a((double)custom[key], 8));
			}
			else if (type == typeof(bool))
			{
				list.AddRange(r.a(11, 2));
				list.AddRange(r.a(0, 2));
				list.AddRange(r.a(((bool)custom[key]) ? 1 : 0, 4));
			}
			else
			{
				if (type != typeof(DateTime))
				{
					continue;
				}
				list.AddRange(r.a(64, 2));
				list.AddRange(r.a(0, 2));
				long num2 = ((DateTime)custom[key]).ToFileTime();
				uint a_ = (uint)(num2 & (long)((ulong)-1));
				uint a_2 = (uint)(num2 >> 32);
				list.AddRange(r.a(a_, 4));
				list.AddRange(r.a(a_2, 4));
			}
			sortedDictionary.Add(num++, list.ToArray());
		}
		return sortedDictionary;
	}
}
