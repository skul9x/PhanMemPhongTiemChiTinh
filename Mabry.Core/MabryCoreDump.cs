using System;
using System.IO;
using System.Text;

namespace Mabry.Core
{
	// Token: 0x02000003 RID: 3
	public class MabryCoreDump
	{
		// Token: 0x0600000D RID: 13 RVA: 0x00002E90 File Offset: 0x00001E90
		public static void Indent()
		{
			MabryCoreDump.d += 3;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002EAC File Offset: 0x00001EAC
		public static void Exdent()
		{
			if (MabryCoreDump.d >= 3)
			{
				MabryCoreDump.d -= 3;
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002ED8 File Offset: 0x00001ED8
		public static void Write(string s)
		{
			if (!MabryCoreDump.a)
			{
				MabryCoreDump.a = true;
			}
			if (!MabryCoreDump.b)
			{
				return;
			}
			if (MabryCoreDump.c == null)
			{
				MabryCoreDump.c = new ASCIIEncoding();
			}
			byte[] bytes = MabryCoreDump.c.GetBytes(new string(' ', MabryCoreDump.d) + s + "\r\n");
			FileStream fileStream = new FileStream("C:\\Mabry Core Dump.txt", FileMode.Append, FileAccess.Write);
			fileStream.Write(bytes, 0, bytes.Length);
			fileStream.Close();
		}

		// Token: 0x04000013 RID: 19
		private static bool a = false;

		// Token: 0x04000014 RID: 20
		private static bool b = false;

		// Token: 0x04000015 RID: 21
		private static ASCIIEncoding c;

		// Token: 0x04000016 RID: 22
		private static int d = 0;
	}
}
