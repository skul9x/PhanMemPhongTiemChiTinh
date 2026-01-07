using System;
using System.IO;
using System.Text;
using GemBox.Spreadsheet;

// Token: 0x0200007F RID: 127
internal class di : d3
{
	// Token: 0x0600046F RID: 1135 RVA: 0x00025582 File Offset: 0x00024582
	public di(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(di.a, A_0, A_1)
	{
	}

	// Token: 0x06000470 RID: 1136 RVA: 0x00025591 File Offset: 0x00024591
	public di(string A_0) : base(di.a.e, A_0)
	{
	}

	// Token: 0x06000471 RID: 1137 RVA: 0x000255A4 File Offset: 0x000245A4
	public override string d()
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (MemoryStream memoryStream = new MemoryStream(this.m()))
		{
			using (BinaryReader binaryReader = new BinaryReader(memoryStream, new UnicodeEncoding()))
			{
				ushort num = binaryReader.ReadUInt16();
				int num2 = (int)(num & 4095);
				bool flag = (num & 32768) == 0;
				stringBuilder.Append("indexXF:" + num2);
				stringBuilder.Append(" userDefined:" + flag);
				if (flag)
				{
					string str = new ExcelShortString(binaryReader).a;
					stringBuilder.Append(" name:" + str);
				}
				else
				{
					int num3 = (int)binaryReader.ReadByte();
					int num4 = (int)binaryReader.ReadByte();
					stringBuilder.Append(" builtInID:" + num3);
					stringBuilder.Append(" outlineLevel:" + num4);
				}
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x04000377 RID: 887
	private new static a6 a = eq.a("Style");
}
