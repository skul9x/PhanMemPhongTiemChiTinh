using System;
using System.Collections;
using System.IO;

namespace Aspose.Words.NS003
{
	// Token: 0x020000B5 RID: 181
	internal class c000229
	{
		// Token: 0x06000856 RID: 2134 RVA: 0x0001EB3C File Offset: 0x0001CD3C
		internal static void m00001a(c0000b1 p0, BinaryReader p1, Document p2)
		{
			if (p0.f000420 == 0)
			{
				return;
			}
			p1.BaseStream.Position = (long)p0.f00041f;
			int num = (int)p1.ReadUInt16();
			if (num != 65535)
			{
				throw new InvalidOperationException(string.Intern("Wrong signature of the document variables storage."));
			}
			int num2 = (int)p1.ReadInt16();
			p1.ReadInt16();
			string[] array = new string[num2];
			for (int i = 0; i < num2; i++)
			{
				array[i] = c00002c.m00004f(p1, true, false);
				p1.ReadInt32();
			}
			for (int j = 0; j < num2; j++)
			{
				if (array[j] != "Sign")
				{
					string value = c00002c.m00004f(p1, true, false);
					p2.Variables.Add(array[j], value);
				}
				else
				{
					int count = (int)(p1.ReadUInt16() * 2);
					p2.p0006c3 = p1.ReadBytes(count);
				}
			}
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x0001EC10 File Offset: 0x0001CE10
		internal static int m000006(Document p0, BinaryWriter p1)
		{
			int num = (int)p1.BaseStream.Position;
			int num2 = p0.Variables.Count;
			if (p0.p0006c3 != null)
			{
				num2++;
			}
			if (num2 == 0)
			{
				return 0;
			}
			p1.Write(ushort.MaxValue);
			p1.Write((short)num2);
			p1.Write(4);
			foreach (object obj in p0.Variables)
			{
				c00002c.m000050((string)((DictionaryEntry)obj).Key, p1, true, false);
				p1.Write(0);
			}
			if (p0.p0006c3 != null)
			{
				c00002c.m000050("Sign", p1, true, false);
				p1.Write(0);
			}
			foreach (object obj2 in p0.Variables)
			{
				c00002c.m000050((string)((DictionaryEntry)obj2).Value, p1, true, false);
			}
			if (p0.p0006c3 != null)
			{
				p1.Write((ushort)(p0.p0006c3.Length / 2));
				p1.Write(p0.p0006c3);
			}
			return (int)p1.BaseStream.Position - num;
		}

		// Token: 0x0400060F RID: 1551
		private const string f000b1a = "Sign";
	}
}
