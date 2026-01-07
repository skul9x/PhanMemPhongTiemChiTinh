using System;
using System.IO;
using System.Reflection;

namespace Aspose.Words.NS028
{
	// Token: 0x020002F2 RID: 754
	internal class c000306
	{
		// Token: 0x06001AE3 RID: 6883 RVA: 0x00080D38 File Offset: 0x0007EF38
		private c000306()
		{
		}

		// Token: 0x06001AE4 RID: 6884 RVA: 0x00080D40 File Offset: 0x0007EF40
		internal static string m0009c1(Type p0, int p1)
		{
			foreach (FieldInfo fieldInfo in p0.GetFields(BindingFlags.Static | BindingFlags.NonPublic))
			{
				if (fieldInfo.FieldType == typeof(int) && (int)fieldInfo.GetValue(null) == p1)
				{
					return fieldInfo.Name;
				}
			}
			return "";
		}

		// Token: 0x06001AE5 RID: 6885 RVA: 0x00080D9C File Offset: 0x0007EF9C
		internal static void m0009c2(byte[] p0, string p1)
		{
			FileStream fileStream = new FileStream(p1, FileMode.Create);
			fileStream.Write(p0, 0, p0.Length);
			fileStream.Close();
		}
	}
}
