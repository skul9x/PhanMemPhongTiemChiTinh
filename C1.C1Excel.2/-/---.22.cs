using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using C1.C1Excel;
using \u009C\u008E\u0004;

namespace \u0090\u009F\u0004
{
	// Token: 0x02000082 RID: 130
	internal class \u001B\u0001\u0005 : \u001A\u0001\u0005
	{
		// Token: 0x06000581 RID: 1409 RVA: 0x0002FB64 File Offset: 0x0002C364
		public \u001B\u0001\u0005(C1XLBook book) : base(book)
		{
			base.ParamClass = \u008E\u0001\u0005.\u0004;
			this.\u0001 = new List<object>();
			this.Columns = 1;
			this.Rows = 1;
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x0002FB90 File Offset: 0x0002C390
		// (set) Token: 0x06000583 RID: 1411 RVA: 0x0002FB98 File Offset: 0x0002C398
		public int Rows { get; set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x0002FBA4 File Offset: 0x0002C3A4
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x0002FBAC File Offset: 0x0002C3AC
		public int Columns { get; set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x0002FBB8 File Offset: 0x0002C3B8
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u0086;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0002FBBC File Offset: 0x0002C3BC
		public override int Length
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0002FBC0 File Offset: 0x0002C3C0
		public override void Read(BinaryReader br)
		{
			base.Read(br);
			br.BaseStream.Position += 7L;
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0002FBE0 File Offset: 0x0002C3E0
		public override void Write(BinaryWriter bw)
		{
			base.Write(bw);
			bw.Write(1);
			for (int i = 0; i < 6; i++)
			{
				bw.Write(0);
			}
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0002FC10 File Offset: 0x0002C410
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			for (int i = 0; i < this.Rows; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(';');
				}
				for (int j = 0; j < this.Columns; j++)
				{
					if (j > 0)
					{
						stringBuilder.Append(',');
					}
					int index = i * this.Columns + j;
					stringBuilder.Append(this.\u0001[index].ToString());
				}
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0002FCA0 File Offset: 0x0002C4A0
		public void Add(string text)
		{
			if (text.ToLower().Equals("true"))
			{
				this.\u0001.Add(true);
				return;
			}
			if (text.ToLower().Equals("false"))
			{
				this.\u0001.Add(false);
				return;
			}
			if (\u001B\u0001\u0005.\u0002.IsMatch(text))
			{
				this.\u0001.Add(Convert.ToDouble(text));
				return;
			}
			if (text.Equals("NULL"))
			{
				this.\u0001.Add(0);
				return;
			}
			if (text.Equals("DIV"))
			{
				this.\u0001.Add(7);
				return;
			}
			if (text.Equals("VALUE"))
			{
				this.\u0001.Add(15);
				return;
			}
			if (text.Equals("REF"))
			{
				this.\u0001.Add(23);
				return;
			}
			if (text.Equals("NAME"))
			{
				this.\u0001.Add(29);
				return;
			}
			if (text.Equals("NUM"))
			{
				this.\u0001.Add(36);
				return;
			}
			if (text.Equals("N/A"))
			{
				this.\u0001.Add(42);
				return;
			}
			if (!string.IsNullOrEmpty(text))
			{
				this.\u0001.Add(text);
				return;
			}
			this.\u0001.Add(null);
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x0002FE18 File Offset: 0x0002C618
		private int \u001F\u0008\u0003(object obj)
		{
			if (obj == null || obj is bool || obj is byte || obj is double)
			{
				return 9;
			}
			if (obj is string)
			{
				return 1 + this.\u0011\u0098\u0004(null, (string)obj);
			}
			return 5;
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x0002FE54 File Offset: 0x0002C654
		private int ExtraLength
		{
			get
			{
				int num = 3;
				for (int i = 0; i < this.\u0001.Count; i++)
				{
					num += this.\u001F\u0008\u0003(this.\u0001[i]);
				}
				return num;
			}
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0002FE90 File Offset: 0x0002C690
		internal void \u0098\u0001\u0010(BinaryReader br)
		{
			this.Columns = (int)(br.ReadByte() + 1);
			this.Rows = (int)(br.ReadUInt16() + 1);
			int num = this.Columns * this.Rows;
			for (int i = 0; i < num; i++)
			{
				if (!this.\u0087\u001E\u0004(i, br))
				{
					return;
				}
			}
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0002FEE0 File Offset: 0x0002C6E0
		internal bool \u0087\u001E\u0004(int index, BinaryReader br)
		{
			object item = null;
			\u0091\u0001\u0005 u0091_u0001_u = (\u0091\u0001\u0005)br.ReadByte();
			\u0091\u0001\u0005 u0091_u0001_u2 = u0091_u0001_u;
			switch (u0091_u0001_u2)
			{
			case \u0091\u0001\u0005.\u0001:
				br.BaseStream.Position += 8L;
				goto IL_B4;
			case \u0091\u0001\u0005.\u0002:
				item = br.ReadDouble();
				goto IL_B4;
			case \u0091\u0001\u0005.\u0003:
				item = this.\u0006\u0098\u0004(br);
				goto IL_B4;
			case \u0091\u0001\u0005.\u0002 | \u0091\u0001\u0005.\u0003:
				break;
			case \u0091\u0001\u0005.\u0004:
				item = br.ReadBoolean();
				br.BaseStream.Position += 7L;
				goto IL_B4;
			default:
				if (u0091_u0001_u2 == \u0091\u0001\u0005.\u0005)
				{
					item = br.ReadByte();
					br.BaseStream.Position += 7L;
					goto IL_B4;
				}
				break;
			}
			br.BaseStream.Position += 4L;
			return false;
			IL_B4:
			int count = this.\u0001.Count;
			this.\u0001.Add(item);
			return true;
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0002FFBC File Offset: 0x0002C7BC
		internal void \u0099\u0001\u0010(BinaryWriter bw)
		{
			bw.Write((byte)(this.Columns - 1));
			bw.Write((ushort)(this.Rows - 1));
			int num = this.Columns * this.Rows;
			for (int i = 0; i < num; i++)
			{
				this.\u0094\u001E\u0004(i, bw);
			}
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0003000C File Offset: 0x0002C80C
		internal void \u0094\u001E\u0004(int index, BinaryWriter bw)
		{
			object obj = this.\u0001[index];
			if (obj == null)
			{
				bw.Write(0);
				for (int i = 0; i < 8; i++)
				{
					bw.Write(0);
				}
				return;
			}
			if (obj is double)
			{
				bw.Write(1);
				bw.Write((double)obj);
				return;
			}
			if (obj is string)
			{
				bw.Write(2);
				this.\u0011\u0098\u0004(bw, (string)obj);
				return;
			}
			if (obj is bool)
			{
				bw.Write(4);
				bw.Write((bool)obj);
				for (int j = 0; j < 7; j++)
				{
					bw.Write(0);
				}
				return;
			}
			if (obj is byte)
			{
				bw.Write(16);
				bw.Write((byte)obj);
				for (int k = 0; k < 7; k++)
				{
					bw.Write(0);
				}
			}
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x000300DC File Offset: 0x0002C8DC
		private string \u0006\u0098\u0004(BinaryReader br)
		{
			\u009F\u008E\u0004 u009F_u008E_u = new \u009F\u008E\u0004(br.BaseStream, \u0007\u008F\u0004.\u001E);
			return u009F_u008E_u.\u001D\u0005\u0002();
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00030100 File Offset: 0x0002C900
		private int \u0011\u0098\u0004(BinaryWriter bw, string text)
		{
			int result = 0;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				\u0001\u008F\u0004 u0001_u008F_u = new \u0001\u008F\u0004(memoryStream);
				u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u001E);
				u0001_u008F_u.\u0011\u0098\u0004(text, true);
				u0001_u008F_u.Close();
				result = (int)memoryStream.Length;
				if (bw != null)
				{
					bw.Write(memoryStream.ToArray());
				}
			}
			return result;
		}

		// Token: 0x04000419 RID: 1049
		private List<object> \u0001;

		// Token: 0x0400041A RID: 1050
		private static Regex \u0002 = new Regex("([-0-9.]+)", RegexOptions.Singleline);

		// Token: 0x0400041B RID: 1051
		[CompilerGenerated]
		private int \u0003;

		// Token: 0x0400041C RID: 1052
		[CompilerGenerated]
		private int \u0004;
	}
}
