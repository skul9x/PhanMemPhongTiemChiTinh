using System;
using System.Collections.Generic;
using System.Text;
using GemBox.Spreadsheet;

// Token: 0x020000C7 RID: 199
internal class ed : ar
{
	// Token: 0x0600075D RID: 1885 RVA: 0x0003712E File Offset: 0x0003612E
	public ed(DocumentProperties A_0) : base(A_0)
	{
	}

	// Token: 0x0600075E RID: 1886 RVA: 0x00037138 File Offset: 0x00036138
	public new void a(byte[] A_0)
	{
		if (A_0 == null)
		{
			return;
		}
		int num = BitConverter.ToInt32(A_0, 24);
		for (int i = 0; i < num; i++)
		{
			int num2 = 28 + i * 20;
			byte[] array = new byte[16];
			Array.Copy(A_0, num2, array, 0, 16);
			Guid guid = new Guid(array);
			num2 = BitConverter.ToInt32(A_0, num2 + 16);
			if (guid.Equals(ar.a))
			{
				if (!this.b(A_0, num2))
				{
					this.d.BuiltIn.Clear();
				}
			}
			else if (guid.Equals(ar.b) && !this.a(A_0, num2))
			{
				this.d.Custom.Clear();
			}
		}
	}

	// Token: 0x0600075F RID: 1887 RVA: 0x000371E4 File Offset: 0x000361E4
	private new bool b(byte[] A_0, int A_1)
	{
		int num;
		int[] array;
		int[] array2;
		Encoding encoding;
		ed.a(A_0, A_1, out num, out array, out array2, out encoding);
		if (encoding == null)
		{
			return false;
		}
		IDictionary<BuiltInDocumentProperties, string> builtIn = this.d.BuiltIn;
		for (int i = 0; i < num; i++)
		{
			switch (array[i])
			{
			case 2:
				builtIn[BuiltInDocumentProperties.Title] = ed.a(A_0, A_1 + array2[i], encoding);
				break;
			case 3:
				builtIn[BuiltInDocumentProperties.Subject] = ed.a(A_0, A_1 + array2[i], encoding);
				break;
			case 4:
				builtIn[BuiltInDocumentProperties.Author] = ed.a(A_0, A_1 + array2[i], encoding);
				break;
			case 5:
				builtIn[BuiltInDocumentProperties.Keywords] = ed.a(A_0, A_1 + array2[i], encoding);
				break;
			case 6:
				builtIn[BuiltInDocumentProperties.Comments] = ed.a(A_0, A_1 + array2[i], encoding);
				break;
			case 8:
				builtIn[BuiltInDocumentProperties.LastSavedBy] = ed.a(A_0, A_1 + array2[i], encoding);
				break;
			}
		}
		return true;
	}

	// Token: 0x06000760 RID: 1888 RVA: 0x000372E4 File Offset: 0x000362E4
	private new bool a(byte[] A_0, int A_1)
	{
		int num;
		int[] array;
		int[] array2;
		Encoding encoding;
		ed.a(A_0, A_1, out num, out array, out array2, out encoding);
		if (encoding == null)
		{
			return false;
		}
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		int num2 = Array.IndexOf<int>(array, 0);
		if (num2 == -1)
		{
			throw new Exception("Invalid summary stream. No dictionary found.");
		}
		int num3 = BitConverter.ToInt32(A_0, A_1 + array2[num2]);
		int num4 = 0;
		for (int i = 0; i < num3; i++)
		{
			int num5 = A_1 + array2[num2] + num4;
			int key = BitConverter.ToInt32(A_0, num5 + 4);
			int num6 = BitConverter.ToInt32(A_0, num5 + 8);
			string value = ed.a(A_0, num5 + 12, num6, encoding);
			dictionary.Add(key, value);
			num4 += 8 + num6;
		}
		if (dictionary.Count == 0)
		{
			return true;
		}
		for (int j = 0; j < num; j++)
		{
			if (array[j] != 0 && array[j] != 1)
			{
				short num7 = BitConverter.ToInt16(A_0, A_1 + array2[j]);
				BitConverter.ToInt16(A_0, A_1 + array2[j] + 2);
				short num8 = num7;
				object value2;
				if (num8 <= 11)
				{
					switch (num8)
					{
					case 3:
						value2 = BitConverter.ToInt32(A_0, A_1 + array2[j] + 4);
						goto IL_1D0;
					case 4:
						break;
					case 5:
						value2 = BitConverter.ToDouble(A_0, A_1 + array2[j] + 4);
						goto IL_1D0;
					default:
						if (num8 == 11)
						{
							value2 = BitConverter.ToBoolean(A_0, A_1 + array2[j] + 4);
							goto IL_1D0;
						}
						break;
					}
				}
				else
				{
					if (num8 == 30)
					{
						int a_ = BitConverter.ToInt32(A_0, A_1 + array2[j] + 4);
						value2 = ed.a(A_0, A_1 + array2[j] + 8, a_, encoding);
						goto IL_1D0;
					}
					if (num8 == 64)
					{
						uint num9 = BitConverter.ToUInt32(A_0, A_1 + array2[j] + 4);
						uint num10 = BitConverter.ToUInt32(A_0, A_1 + array2[j] + 8);
						long fileTime = (long)((ulong)num10 << 32 | (ulong)num9);
						DateTime dateTime = DateTime.FromFileTime(fileTime);
						value2 = dateTime;
						goto IL_1D0;
					}
				}
				goto IL_1EB;
				IL_1D0:
				this.d.Custom.Add(dictionary[j], value2);
			}
			IL_1EB:;
		}
		return true;
	}

	// Token: 0x06000761 RID: 1889 RVA: 0x000374EC File Offset: 0x000364EC
	private new static void a(byte[] A_0, int A_1, out int A_2, out int[] A_3, out int[] A_4, out Encoding A_5)
	{
		BitConverter.ToInt32(A_0, A_1);
		A_2 = BitConverter.ToInt32(A_0, A_1 + 4);
		A_3 = new int[A_2];
		A_4 = new int[A_2];
		for (int i = 0; i < A_2; i++)
		{
			int num = A_1 + (i + 1) * 8;
			A_3[i] = BitConverter.ToInt32(A_0, num);
			A_4[i] = BitConverter.ToInt32(A_0, num + 4);
		}
		int num2 = Array.IndexOf<int>(A_3, 1);
		if (num2 == -1)
		{
			throw new Exception("Invalid summary stream. No codepage found.");
		}
		int startIndex = A_1 + A_4[num2] + 4;
		int num3 = (int)BitConverter.ToInt16(A_0, startIndex);
		A_5 = ((num3 >= 0 && num3 <= 65535) ? Encoding.GetEncoding(num3) : null);
	}

	// Token: 0x06000762 RID: 1890 RVA: 0x00037594 File Offset: 0x00036594
	private new static string a(byte[] A_0, int A_1, int A_2, Encoding A_3)
	{
		string @string = A_3.GetString(A_0, A_1, A_2);
		char[] trimChars = new char[1];
		return @string.TrimEnd(trimChars);
	}

	// Token: 0x06000763 RID: 1891 RVA: 0x000375B8 File Offset: 0x000365B8
	private new static string a(byte[] A_0, int A_1, Encoding A_2)
	{
		short num = BitConverter.ToInt16(A_0, A_1);
		if (num == 30)
		{
			int a_ = BitConverter.ToInt32(A_0, A_1 + 4);
			return ed.a(A_0, A_1 + 8, a_, A_2);
		}
		if (num == 31)
		{
			int num2 = BitConverter.ToInt32(A_0, A_1 + 4);
			return ed.a(A_0, A_1 + 8, num2 * 2, Encoding.Unicode);
		}
		throw new Exception("Unexpected property type.");
	}
}
