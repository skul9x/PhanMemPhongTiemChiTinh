using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using C1.C1Excel;
using C1.C1Excel.Tokens;
using \u0090\u009F\u0004;

namespace \u009C\u008E\u0004
{
	// Token: 0x02000008 RID: 8
	internal class \u009D\u008E\u0004
	{
		// Token: 0x06000016 RID: 22 RVA: 0x00004760 File Offset: 0x00000F60
		internal \u009D\u008E\u0004(object owner)
		{
			this.\u0003 = owner;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00004770 File Offset: 0x00000F70
		internal \u009D\u008E\u0004(string formula)
		{
			this.\u0008 = formula;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00004780 File Offset: 0x00000F80
		internal \u009D\u008E\u0004(object owner, \u009F\u008E\u0004 br) : this(owner)
		{
			byte b = br.ReadByte();
			br.ReadByte();
			byte b2 = br.ReadByte();
			br.\u001D\u001E\u0004(3);
			ushort num = br.\u0002\u0098\u0004();
			if (num != 65535)
			{
				br.Position = 6L;
				this.\u0008 = br.\u0083\u001E\u0004();
			}
			else
			{
				switch (b)
				{
				case 0:
					this.\u0008 = "";
					break;
				case 1:
					this.\u0008 = (b2 != 0);
					break;
				case 2:
					this.\u0008 = XLCell.\u009E\u0099\u0004((short)b2);
					break;
				case 3:
					this.\u0008 = null;
					break;
				}
			}
			this.Options = (\u009E\u008E\u0004)br.\u009F\u0097\u0004();
			br.\u0001\u0098\u0004();
			int num2 = (int)((long)br.Size - br.Position);
			this.\u0001 = br.\u001D\u001E\u0004(num2);
			int parseLength = (int)this.\u0001[0] + (int)this.\u0001[1] * 256;
			using (MemoryStream memoryStream = new MemoryStream(this.\u0001, 2, num2 - 2))
			{
				using (BinaryReader binaryReader = new BinaryReader(memoryStream))
				{
					this.\u0005 = \u009D\u008E\u0004.\u0013\u0006\u0004(binaryReader, this.Book, parseLength);
				}
			}
			\u0007\u008F\u0004 u0007_u008F_u = br.\u009D\u0097\u0004();
			if (u0007_u008F_u == \u0007\u008F\u0004.\u001B || u0007_u008F_u == \u0007\u008F\u0004.\u001C)
			{
				br.Read();
				num2 = (int)((long)br.Size - br.Position);
				this.\u0002 = br.\u001D\u001E\u0004(num2);
				using (MemoryStream memoryStream2 = new MemoryStream(this.\u0002, 0, num2))
				{
					using (BinaryReader binaryReader2 = new BinaryReader(memoryStream2))
					{
						int row = (int)binaryReader2.ReadUInt16();
						int row2 = (int)binaryReader2.ReadUInt16();
						int col = (int)binaryReader2.ReadByte();
						int col2 = (int)binaryReader2.ReadByte();
						this.\u0007 = new \u0095\u008F\u0004(new \u0094\u008F\u0004[]
						{
							new \u0094\u008F\u0004(row, col),
							new \u0094\u008F\u0004(row2, col2)
						});
						if (u0007_u008F_u == \u0007\u008F\u0004.\u001C)
						{
							this.Options |= \u009E\u008E\u0004.\u0005;
							binaryReader2.ReadUInt16();
							binaryReader2.ReadUInt16();
							binaryReader2.ReadByte();
							binaryReader2.ReadByte();
						}
						else
						{
							binaryReader2.ReadByte();
							binaryReader2.ReadByte();
						}
						parseLength = (int)binaryReader2.ReadUInt16();
						num2 = this.\u0002.Length - ((u0007_u008F_u == \u0007\u008F\u0004.\u001C) ? 14 : 10);
						this.\u0006 = \u009D\u008E\u0004.\u0013\u0006\u0004(binaryReader2.ReadBytes(num2), this.Book, parseLength);
					}
					goto IL_333;
				}
			}
			if (u0007_u008F_u == \u0007\u008F\u0004.\u001D)
			{
				br.Read();
				int row3 = (int)br.\u0002\u0098\u0004();
				int row4 = (int)br.\u0002\u0098\u0004();
				int col3 = (int)br.ReadByte();
				int col4 = (int)br.ReadByte();
				this.\u0007 = new \u0095\u008F\u0004(new \u0094\u008F\u0004[]
				{
					new \u0094\u008F\u0004(row3, col3),
					new \u0094\u008F\u0004(row4, col4)
				});
				ushort num3 = br.\u0002\u0098\u0004();
				this.Options |= (\u009E\u008E\u0004)(num3 << 16);
				this.InputRow = (int)br.\u0002\u0098\u0004();
				this.InputColumn = (int)br.\u0002\u0098\u0004();
				this.SharedRow = (int)br.\u0002\u0098\u0004();
				this.SharedColumn = (int)br.\u0002\u0098\u0004();
			}
			IL_333:
			if (num == 65535 && b == 0)
			{
				br.Read();
				if (br.Code == \u0007\u008F\u0004.\u0081)
				{
					this.\u0008 = br.\u001D\u0005\u0002();
				}
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00004B20 File Offset: 0x00001320
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00004B3C File Offset: 0x0000133C
		internal byte[] Data
		{
			get
			{
				if (this.\u0005 == null)
				{
					return this.\u0001;
				}
				return \u009D\u008E\u0004.\u0005\u001F(this.\u0005);
			}
			set
			{
				this.\u0001 = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00004B48 File Offset: 0x00001348
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00004B60 File Offset: 0x00001360
		internal byte[] SharedData
		{
			get
			{
				if (this.\u0006 == null)
				{
					return this.\u0002;
				}
				return this.\u009E\u0001\u0005();
			}
			set
			{
				this.\u0002 = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00004B6C File Offset: 0x0000136C
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00004B74 File Offset: 0x00001374
		internal \u009E\u008E\u0004 Options
		{
			get
			{
				return this.\u0004;
			}
			set
			{
				this.\u0004 = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00004B80 File Offset: 0x00001380
		// (set) Token: 0x06000020 RID: 32 RVA: 0x00004B88 File Offset: 0x00001388
		public object Value
		{
			get
			{
				return this.\u0008;
			}
			set
			{
				this.\u0008 = value;
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00004B94 File Offset: 0x00001394
		private byte[] \u009E\u0001\u0005()
		{
			byte[] buffer;
			if ((this.\u0004 & \u009E\u008E\u0004.\u0005) != (\u009E\u008E\u0004)0)
			{
				buffer = \u009D\u008E\u0004.\u0005\u001F(this.\u0016\u0002\u0005(this.\u0006));
			}
			else
			{
				buffer = \u009D\u008E\u0004.\u0005\u001F(this.\u0006);
			}
			\u0094\u008F\u0004[] array = this.\u0007.CellReferences;
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
				{
					binaryWriter.Write((ushort)array[0].Row);
					binaryWriter.Write((ushort)((array.Length > 1) ? array[1].Row : array[0].Row));
					binaryWriter.Write((byte)array[0].Column);
					binaryWriter.Write((byte)((array.Length > 1) ? array[1].Column : array[0].Column));
					if (this.IsArray)
					{
						binaryWriter.Write((ushort)(this.\u0004 & (\u009E\u008E\u0004.\u0001 | \u009E\u008E\u0004.\u0002)));
						binaryWriter.Write((ushort)array[0].Row);
						binaryWriter.Write((byte)array[0].Column);
						binaryWriter.Write(byte.MaxValue);
					}
					else
					{
						binaryWriter.Write(0);
					}
					binaryWriter.Write(buffer);
					binaryWriter.Flush();
					result = memoryStream.ToArray();
				}
			}
			return result;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00004CD8 File Offset: 0x000014D8
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00004EC0 File Offset: 0x000016C0
		public string Text
		{
			get
			{
				if (this.Book != null && this.\u0005 != null)
				{
					try
					{
						if (this.\u0006 != null)
						{
							return \u009D\u008E\u0004.ToString(this.\u0016\u0002\u0005(this.\u0006));
						}
						if (this.IsShared && this.Sheet != null)
						{
							foreach (\u009D\u008E\u0004 u009D_u008E_u in this.Sheet.\u001E)
							{
								if (this.\u0015\u0002\u0005(u009D_u008E_u))
								{
									return \u009D\u008E\u0004.ToString(this.\u0016\u0002\u0005(u009D_u008E_u.SharedTokens));
								}
							}
							return string.Empty;
						}
						if (!this.IsTable)
						{
							return \u009D\u008E\u0004.ToString(this.\u0005);
						}
						if (this.IsMainTable)
						{
							\u0094\u008F\u0004 u0094_u008F_u = new \u0094\u008F\u0004(this.InputRow, this.InputColumn);
							string arg = string.Empty;
							string arg2 = u0094_u008F_u.ToString();
							if ((this.Options & \u009E\u008E\u0004.\u0007) != (\u009E\u008E\u0004)0)
							{
								u0094_u008F_u = new \u0094\u008F\u0004(this.SharedRow, this.SharedColumn);
								arg = u0094_u008F_u.ToString();
							}
							return string.Format("TABLE({0};{1})", arg, arg2);
						}
						\u0011\u0001\u0005 u0011_u0001_u = (\u0011\u0001\u0005)this.\u0005.Peek();
						int num = this.Sheet.\u001F.IndexOf(u0011_u0001_u.Row, u0011_u0001_u.Column);
						if (num >= 0)
						{
							return this.Sheet.\u001F[num].Text;
						}
						return string.Empty;
					}
					catch (Exception)
					{
						return string.Empty;
					}
				}
				if (!(this.\u0008 is string))
				{
					return string.Empty;
				}
				return (string)this.\u0008;
			}
			set
			{
				this.\u0005 = \u009D\u008E\u0004.\u0018\u0002\u0005(this.\u0003, value, \u0094\u009B\u0010.\u0001);
				this.\u0002 = null;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00004EDC File Offset: 0x000016DC
		internal bool IsShared
		{
			get
			{
				if (this.Book != null && this.\u0005 == null && this.Text.Length > 0)
				{
					this.\u0005 = \u009D\u008E\u0004.\u0018\u0002\u0005(this.\u0003, this.Text, \u0094\u009B\u0010.\u0002);
				}
				return this.\u0005 != null && this.\u0005.Count == 1 && this.\u0005.Peek() is \u0010\u0001\u0005;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00004F4C File Offset: 0x0000174C
		internal bool IsArray
		{
			get
			{
				return this.\u0006 != null && (this.\u0004 & \u009E\u008E\u0004.\u0003) == (\u009E\u008E\u0004)0 && (this.\u0004 & \u009E\u008E\u0004.\u0005) != (\u009E\u008E\u0004)0;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00004F74 File Offset: 0x00001774
		internal bool IsTable
		{
			get
			{
				if (this.Book != null && this.\u0005 == null && this.Text.Length > 0)
				{
					this.\u0005 = \u009D\u008E\u0004.\u0018\u0002\u0005(this.\u0003, this.Text, \u0094\u009B\u0010.\u0005);
				}
				return this.\u0005 != null && this.\u0005.Count == 1 && this.\u0005.Peek() is \u0011\u0001\u0005;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00004FE4 File Offset: 0x000017E4
		internal bool IsMainTable
		{
			get
			{
				return this.IsTable && this.SharedArea != null;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00004FFC File Offset: 0x000017FC
		internal bool IsParentShared
		{
			get
			{
				return this.IsShared && this.\u0006 != null && this.\u0006.Count > 0;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00005020 File Offset: 0x00001820
		// (set) Token: 0x0600002A RID: 42 RVA: 0x0000505C File Offset: 0x0000185C
		internal C1XLBook Book
		{
			get
			{
				if (this.\u0003 is C1XLBook)
				{
					return (C1XLBook)this.\u0003;
				}
				if (this.\u0003 is XLSheet)
				{
					return ((XLSheet)this.\u0003).Book;
				}
				return null;
			}
			set
			{
				this.\u0003 = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00005068 File Offset: 0x00001868
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00005084 File Offset: 0x00001884
		internal XLSheet Sheet
		{
			get
			{
				if (!(this.\u0003 is XLSheet))
				{
					return null;
				}
				return (XLSheet)this.\u0003;
			}
			set
			{
				this.\u0003 = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00005090 File Offset: 0x00001890
		// (set) Token: 0x0600002E RID: 46 RVA: 0x000050AC File Offset: 0x000018AC
		internal \u008F\u009F\u0004[] Tokens
		{
			get
			{
				if (this.\u0005 == null)
				{
					return new \u008F\u009F\u0004[0];
				}
				return this.\u0005.ToArray();
			}
			set
			{
				this.\u0005 = ((value != null) ? new Stack<\u008F\u009F\u0004>(value) : null);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000050C0 File Offset: 0x000018C0
		// (set) Token: 0x06000030 RID: 48 RVA: 0x000050E0 File Offset: 0x000018E0
		internal \u008F\u009F\u0004[] SharedTokens
		{
			get
			{
				if (this.\u0006 == null)
				{
					return new \u008F\u009F\u0004[0];
				}
				return this.\u0017\u0002\u0005(this.\u0006);
			}
			set
			{
				this.\u0006 = ((value != null) ? new Stack<\u008F\u009F\u0004>(value) : null);
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000031 RID: 49 RVA: 0x000050F4 File Offset: 0x000018F4
		// (set) Token: 0x06000032 RID: 50 RVA: 0x000050FC File Offset: 0x000018FC
		internal \u0095\u008F\u0004 SharedArea
		{
			get
			{
				return this.\u0007;
			}
			set
			{
				this.\u0007 = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00005108 File Offset: 0x00001908
		// (set) Token: 0x06000034 RID: 52 RVA: 0x00005110 File Offset: 0x00001910
		internal int InputRow { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000035 RID: 53 RVA: 0x0000511C File Offset: 0x0000191C
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00005124 File Offset: 0x00001924
		internal int InputColumn { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00005130 File Offset: 0x00001930
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00005138 File Offset: 0x00001938
		internal int SharedRow { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00005144 File Offset: 0x00001944
		// (set) Token: 0x0600003A RID: 58 RVA: 0x0000514C File Offset: 0x0000194C
		internal int SharedColumn { get; set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00005158 File Offset: 0x00001958
		internal int SharedIndex
		{
			get
			{
				if (this.Sheet != null)
				{
					return this.Sheet.\u001E.IndexOf(this.SharedRow, this.SharedColumn);
				}
				return -1;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00005180 File Offset: 0x00001980
		internal string SharedText
		{
			get
			{
				if (this.Book != null && this.\u0006 != null)
				{
					return \u009D\u008E\u0004.ToString(this.\u0016\u0002\u0005(this.\u0006));
				}
				return string.Empty;
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000051AC File Offset: 0x000019AC
		internal void \u0096\u009B\u0010(string formula, \u0094\u009B\u0010 type)
		{
			\u008F\u009F\u0004[] array = this.\u0017\u0002\u0005(\u009D\u008E\u0004.\u0018\u0002\u0005(this.\u0003, formula, type));
			this.\u0006 = new Stack<\u008F\u009F\u0004>(array.Length);
			if (type == \u0094\u009B\u0010.\u0003 || type == \u0094\u009B\u0010.\u0004)
			{
				this.\u0004 |= \u009E\u008E\u0004.\u0005;
			}
			for (int i = array.Length - 1; i >= 0; i--)
			{
				this.\u0006.Push(array[i]);
			}
			this.\u0002 = null;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000521C File Offset: 0x00001A1C
		internal bool \u0015\u0002\u0005(\u009D\u008E\u0004 bf)
		{
			if (bf.Book != this.Book)
			{
				return false;
			}
			if (this.\u0005 == null || this.\u0005.Count != 1)
			{
				return false;
			}
			\u008F\u009F\u0004[] array = bf.Tokens;
			if (array == null || array.Length != 1)
			{
				return false;
			}
			\u0010\u0001\u0005 u0010_u0001_u = this.\u0005.Peek() as \u0010\u0001\u0005;
			return (u0010_u0001_u != null || array[0] is \u0010\u0001\u0005) && u0010_u0001_u.Row == ((\u0010\u0001\u0005)array[0]).Row && u0010_u0001_u.Column == ((\u0010\u0001\u0005)array[0]).Column;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000052B0 File Offset: 0x00001AB0
		private \u008F\u009F\u0004[] \u0016\u0002\u0005(Stack<\u008F\u009F\u0004> tokens)
		{
			return this.\u0016\u0002\u0005(tokens.ToArray());
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000052C0 File Offset: 0x00001AC0
		private \u008F\u009F\u0004[] \u0016\u0002\u0005(\u008F\u009F\u0004[] tkns)
		{
			\u008F\u009F\u0004[] array = new \u008F\u009F\u0004[tkns.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (tkns[i] is \u0080\u0001\u0005)
				{
					array[i] = ((\u0080\u0001\u0005)tkns[i]).\u009F\u0003\u0005(this.SharedRow, this.SharedColumn);
				}
				else if (tkns[i] is \u007F\u0001\u0005)
				{
					array[i] = ((\u007F\u0001\u0005)tkns[i]).\u009E\u0003\u0005(this.SharedRow, this.SharedColumn);
				}
				else
				{
					array[i] = tkns[i];
				}
			}
			return array;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000533C File Offset: 0x00001B3C
		private \u008F\u009F\u0004[] \u0017\u0002\u0005(Stack<\u008F\u009F\u0004> tokens)
		{
			return this.\u0017\u0002\u0005(tokens.ToArray());
		}

		// Token: 0x06000042 RID: 66 RVA: 0x0000534C File Offset: 0x00001B4C
		private \u008F\u009F\u0004[] \u0017\u0002\u0005(\u008F\u009F\u0004[] tkns)
		{
			\u008F\u009F\u0004[] array = new \u008F\u009F\u0004[tkns.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (tkns[i] is \u001E\u0001\u0005)
				{
					array[i] = ((\u001E\u0001\u0005)tkns[i]).\u009B\u0003\u0005(this.SharedRow, this.SharedColumn);
				}
				else if (tkns[i] is \u001D\u0001\u0005)
				{
					array[i] = ((\u001D\u0001\u0005)tkns[i]).\u0091\u0003\u0005(this.SharedRow, this.SharedColumn);
				}
				else
				{
					array[i] = tkns[i];
				}
			}
			return array;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000053C8 File Offset: 0x00001BC8
		public \u009D\u008E\u0004 Clone(C1XLBook book)
		{
			\u009D\u008E\u0004 u009D_u008E_u = (\u009D\u008E\u0004)base.MemberwiseClone();
			if (this.\u0005 != null)
			{
				List<\u008F\u009F\u0004> list = new List<\u008F\u009F\u0004>();
				u009D_u008E_u.\u0005 = new Stack<\u008F\u009F\u0004>();
				foreach (\u008F\u009F\u0004 item in this.\u0005)
				{
					list.Insert(0, item);
				}
				foreach (\u008F\u009F\u0004 u008F_u009F_u in list)
				{
					u009D_u008E_u.\u0005.Push(u008F_u009F_u.Clone(book));
				}
			}
			if (this.\u0006 != null)
			{
				List<\u008F\u009F\u0004> list2 = new List<\u008F\u009F\u0004>();
				u009D_u008E_u.\u0006 = new Stack<\u008F\u009F\u0004>();
				foreach (\u008F\u009F\u0004 item2 in this.\u0006)
				{
					list2.Insert(0, item2);
				}
				foreach (\u008F\u009F\u0004 u008F_u009F_u2 in list2)
				{
					u009D_u008E_u.\u0006.Push(u008F_u009F_u2.Clone(book));
				}
			}
			return u009D_u008E_u;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00005540 File Offset: 0x00001D40
		internal static Stack<\u008F\u009F\u0004> \u0013\u0006\u0004(BinaryReader br, C1XLBook book, int parseLength)
		{
			int i = 0;
			int num = -1;
			int num2 = -1;
			\u0013\u0001\u0005 u0013_u0001_u = null;
			Stack<\u008F\u009F\u0004> stack = new Stack<\u008F\u009F\u0004>();
			int num3 = (int)(br.BaseStream.Length - (long)parseLength);
			while (i < parseLength)
			{
				\u008F\u009F\u0004 u008F_u009F_u = \u008F\u009F\u0004.\u0002\u001B(br, book);
				if (u008F_u009F_u != null)
				{
					if (u008F_u009F_u is \u0013\u0001\u0005 && ((\u0013\u0001\u0005)u008F_u009F_u).Offsets != null)
					{
						u0013_u0001_u = (u008F_u009F_u as \u0013\u0001\u0005);
						num2 = i + 4;
						num = 0;
					}
					else if (num >= 0 && i - num2 == u0013_u0001_u.Offsets[num])
					{
						u0013_u0001_u.Cases.Add(u008F_u009F_u);
						if (num < u0013_u0001_u.Value)
						{
							num++;
						}
						else
						{
							num = -1;
						}
					}
					i += u008F_u009F_u.Length;
					stack.Push(u008F_u009F_u);
				}
			}
			if (num3 > 0)
			{
				List<\u001B\u0001\u0005> list = new List<\u001B\u0001\u0005>();
				foreach (\u008F\u009F\u0004 u008F_u009F_u2 in stack.ToArray())
				{
					if (u008F_u009F_u2 is \u001B\u0001\u0005)
					{
						list.Insert(0, (\u001B\u0001\u0005)u008F_u009F_u2);
					}
				}
				foreach (\u001B\u0001\u0005 u001B_u0001_u in list)
				{
					u001B_u0001_u.\u0098\u0001\u0010(br);
				}
			}
			return stack;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000567C File Offset: 0x00001E7C
		internal static Stack<\u008F\u009F\u0004> \u0013\u0006\u0004(byte[] buffer, C1XLBook book, int parseLength)
		{
			Stack<\u008F\u009F\u0004> result;
			using (MemoryStream memoryStream = new MemoryStream(buffer, 0, buffer.Length))
			{
				using (BinaryReader binaryReader = new BinaryReader(memoryStream))
				{
					result = \u009D\u008E\u0004.\u0013\u0006\u0004(binaryReader, book, parseLength);
				}
			}
			return result;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000056D8 File Offset: 0x00001ED8
		internal static int \u0089\u0002\u0005(C1XLBook book, Stack<\u008F\u009F\u0004> tokens, int level, \u008E\u0001\u0005 paramClass)
		{
			if (tokens.Count - level <= 1 || tokens.Peek().NumTokens >= tokens.Count - level - 1)
			{
				return tokens.Count;
			}
			if (tokens.Peek() is \u0097\u0001\u0005)
			{
				return tokens.Count;
			}
			int num = 0;
			Stack<\u008F\u009F\u0004> stack = new Stack<\u008F\u009F\u0004>();
			while (tokens.Count > level)
			{
				\u008F\u009F\u0004 u008F_u009F_u = tokens.Pop();
				num += u008F_u009F_u.Length;
				stack.Push(u008F_u009F_u);
			}
			tokens.Push(new \u0082\u0001\u0005(book, num));
			tokens.Peek().ParamClass = paramClass;
			while (stack.Count > 0)
			{
				tokens.Push(stack.Pop());
			}
			return tokens.Count;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00005784 File Offset: 0x00001F84
		internal static byte[] \u0005\u001F(Stack<\u008F\u009F\u0004> tokens)
		{
			return \u009D\u008E\u0004.\u0005\u001F(tokens.ToArray());
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00005794 File Offset: 0x00001F94
		internal static byte[] \u0005\u001F(\u008F\u009F\u0004[] tokens)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
				{
					binaryWriter.Write(0);
					\u009D\u008E\u0004.Write(binaryWriter, tokens);
					binaryWriter.Flush();
					binaryWriter.Seek(0, SeekOrigin.Begin);
					binaryWriter.Write((ushort)(memoryStream.Length - 2L));
					List<\u001B\u0001\u0005> list = new List<\u001B\u0001\u0005>();
					foreach (\u008F\u009F\u0004 u008F_u009F_u in tokens)
					{
						if (u008F_u009F_u is \u001B\u0001\u0005)
						{
							list.Insert(0, (\u001B\u0001\u0005)u008F_u009F_u);
						}
					}
					if (list.Count > 0)
					{
						binaryWriter.Seek(0, SeekOrigin.End);
						foreach (\u001B\u0001\u0005 u001B_u0001_u in list)
						{
							u001B_u0001_u.\u0099\u0001\u0010(binaryWriter);
						}
					}
					binaryWriter.Flush();
					result = memoryStream.ToArray();
				}
			}
			return result;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000058A8 File Offset: 0x000020A8
		internal static void Write(BinaryWriter bw, Stack<\u008F\u009F\u0004> tokens)
		{
			if (tokens != null)
			{
				\u009D\u008E\u0004.Write(bw, tokens.ToArray());
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000058BC File Offset: 0x000020BC
		internal static void Write(BinaryWriter bw, \u008F\u009F\u0004[] tokens)
		{
			if (tokens != null)
			{
				for (int i = tokens.Length; i > 0; i--)
				{
					\u008F\u009F\u0004 u008F_u009F_u = tokens[i - 1];
					u008F_u009F_u.Write(bw);
				}
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000058E8 File Offset: 0x000020E8
		internal static Stack<\u008F\u009F\u0004> \u0018\u0002\u0005(object owner, string formula, \u0094\u009B\u0010 type)
		{
			return new \u009D\u008E\u0004.\u0089\u009F\u0004(owner, formula, type).\u0013\u0006\u0004();
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000058F8 File Offset: 0x000020F8
		internal static int \u001F\u0008\u0003(Stack<\u008F\u009F\u0004> tokens)
		{
			int num = 0;
			if (tokens != null)
			{
				\u008F\u009F\u0004[] array = tokens.ToArray();
				for (int i = 0; i < array.Length; i++)
				{
					num += array[i].Length;
				}
			}
			return num;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0000592C File Offset: 0x0000212C
		internal static string \u0019\u0002\u0005(string text)
		{
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < text.Length; i++)
			{
				if (text[i] == '"')
				{
					flag = !flag;
				}
				else if (!flag)
				{
					stringBuilder.Append(text[i]);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0000597C File Offset: 0x0000217C
		internal static string ToString(Stack<\u008F\u009F\u0004> tokens)
		{
			if (tokens == null || tokens.Count == 0)
			{
				return "#NAME";
			}
			return \u009D\u008E\u0004.ToString(tokens.ToArray());
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000599C File Offset: 0x0000219C
		internal static string ToString(\u008F\u009F\u0004[] tkns)
		{
			if (tkns == null || tkns.Length == 0)
			{
				return "#NAME";
			}
			int num = 0;
			\u001B\u0092\u0011 u001B_u0092_u = \u001B\u0092\u0011.\u0001;
			Stack<string> stack = new Stack<string>();
			Stack<\u0013\u0001\u0005> stack2 = new Stack<\u0013\u0001\u0005>();
			for (int i = tkns.Length; i > 0; i--)
			{
				string text = null;
				\u008F\u009F\u0004 u008F_u009F_u = tkns[i - 1];
				if (u008F_u009F_u is \u0091\u009F\u0004 && i > 0)
				{
					if (u008F_u009F_u is \u0013\u0001\u0005 && ((\u0013\u0001\u0005)u008F_u009F_u).Options == \u008F\u0001\u0005.\u0002)
					{
						stack2.Push((\u0013\u0001\u0005)u008F_u009F_u);
					}
					else if (u008F_u009F_u is \u0013\u0001\u0005 && ((\u0013\u0001\u0005)u008F_u009F_u).Options == \u008F\u0001\u0005.\u0007)
					{
						u001B_u0092_u = ((\u0013\u0001\u0005)u008F_u009F_u).SpacesType;
						num = ((\u0013\u0001\u0005)u008F_u009F_u).Spaces;
					}
					else
					{
						int num2 = ((\u0091\u009F\u0004)u008F_u009F_u).OperandCount;
						int num3 = Math.Min(num2, stack.Count);
						if (num2 >= 9 && num3 > 0)
						{
							string[] array = stack.ToArray();
							if (i - 1 > 0 && tkns[i - 2] is \u0092\u009F\u0004)
							{
								num3--;
							}
							for (int j = 0; j < num3; j++)
							{
								string text2 = \u009D\u008E\u0004.\u0019\u0002\u0005(array[j]);
								if (text2.IndexOf('=') != -1 || text2.StartsWith("GOTO"))
								{
									num3 = Math.Max(1, j);
									break;
								}
							}
						}
						string[] array2 = new string[num3];
						for (int k = 0; k < num3; k++)
						{
							string text3 = stack.Pop();
							if (num > 0 && k == num3 - 1)
							{
								switch (u001B_u0092_u)
								{
								case \u001B\u0092\u0011.\u0001:
									if (u008F_u009F_u is \u0092\u009F\u0004)
									{
										text3 += new string(' ', num);
									}
									else
									{
										text3 = new string(' ', num) + text3;
									}
									num = 0;
									break;
								case \u001B\u0092\u0011.\u0002:
									text3 = Environment.NewLine + text3;
									num = 0;
									break;
								case \u001B\u0092\u0011.\u0007:
									text3 += new string(' ', num);
									num = 0;
									break;
								}
							}
							array2[num3 - k - 1] = text3;
						}
						if (u008F_u009F_u is \u0017\u0001\u0005 && ((\u0017\u0001\u0005)u008F_u009F_u).IsSpecial && stack2.Count > 0)
						{
							text = stack2.Peek().\u008A\u0003\u0005(new string[]
							{
								((\u0091\u009F\u0004)u008F_u009F_u).\u008A\u0003\u0005(array2)
							});
							stack2.Pop();
						}
						else if (u008F_u009F_u is \u0097\u0001\u0005 && num > 0)
						{
							switch (u001B_u0092_u)
							{
							case \u001B\u0092\u0011.\u0003:
								text = new string(' ', num) + ((\u0097\u0001\u0005)u008F_u009F_u).\u008A\u0003\u0005(array2);
								break;
							case \u001B\u0092\u0011.\u0004:
								text = Environment.NewLine + ((\u0097\u0001\u0005)u008F_u009F_u).\u008A\u0003\u0005(array2);
								break;
							case \u001B\u0092\u0011.\u0005:
								if (array2.Length > 0)
								{
									string[] array3;
									(array3 = array2)[0] = array3[0] + new string(' ', num);
								}
								text = ((\u0097\u0001\u0005)u008F_u009F_u).\u008A\u0003\u0005(array2);
								break;
							case \u001B\u0092\u0011.\u0006:
								if (array2.Length > 0)
								{
									string[] array4;
									(array4 = array2)[0] = array4[0] + Environment.NewLine;
								}
								text = ((\u0097\u0001\u0005)u008F_u009F_u).\u008A\u0003\u0005(array2);
								break;
							}
							num = 0;
						}
						else
						{
							text = ((\u0091\u009F\u0004)u008F_u009F_u).\u008A\u0003\u0005(array2);
						}
						if (!string.IsNullOrEmpty(text))
						{
							stack.Push(text);
						}
					}
				}
				else
				{
					string text4;
					if (u008F_u009F_u is \u0082\u0001\u0005)
					{
						int l = ((\u0082\u0001\u0005)u008F_u009F_u).ExpressionLength;
						List<\u008F\u009F\u0004> list = new List<\u008F\u009F\u0004>();
						while (l > 0)
						{
							i--;
							if (i <= 0)
							{
								break;
							}
							l -= tkns[i - 1].Length;
							list.Insert(0, tkns[i - 1]);
						}
						text4 = \u009D\u008E\u0004.ToString(list.ToArray());
					}
					else
					{
						text4 = u008F_u009F_u.ToString();
					}
					if (num > 0)
					{
						\u001B\u0092\u0011 u001B_u0092_u2 = u001B_u0092_u;
						switch (u001B_u0092_u2)
						{
						case \u001B\u0092\u0011.\u0001:
							text4 = new string(' ', num) + text4;
							break;
						case \u001B\u0092\u0011.\u0002:
							text4 = Environment.NewLine + text4;
							break;
						default:
							if (u001B_u0092_u2 != \u001B\u0092\u0011.\u0007)
							{
								text4 = new string(' ', num) + text4;
							}
							else
							{
								text4 += new string(' ', num);
							}
							break;
						}
						num = 0;
					}
					if (stack.Count > 0 || text4 != string.Empty)
					{
						stack.Push(text4);
					}
				}
			}
			return stack.Pop();
		}

		// Token: 0x04000004 RID: 4
		private byte[] \u0001;

		// Token: 0x04000005 RID: 5
		private byte[] \u0002;

		// Token: 0x04000006 RID: 6
		internal object \u0003;

		// Token: 0x04000007 RID: 7
		private \u009E\u008E\u0004 \u0004;

		// Token: 0x04000008 RID: 8
		private Stack<\u008F\u009F\u0004> \u0005;

		// Token: 0x04000009 RID: 9
		private Stack<\u008F\u009F\u0004> \u0006;

		// Token: 0x0400000A RID: 10
		private \u0095\u008F\u0004 \u0007;

		// Token: 0x0400000B RID: 11
		private object \u0008;

		// Token: 0x0400000C RID: 12
		[CompilerGenerated]
		private int \u000E;

		// Token: 0x0400000D RID: 13
		[CompilerGenerated]
		private int \u000F;

		// Token: 0x0400000E RID: 14
		[CompilerGenerated]
		private int \u0010;

		// Token: 0x0400000F RID: 15
		[CompilerGenerated]
		private int \u0011;

		// Token: 0x02000009 RID: 9
		private class \u0089\u009F\u0004
		{
			// Token: 0x06000050 RID: 80 RVA: 0x00005DF0 File Offset: 0x000025F0
			public \u0089\u009F\u0004(object owner, string formula, \u0094\u009B\u0010 type)
			{
				this.\u0005 = new Stack<\u008E\u0001\u0005>();
				this.\u0004 = new Stack<List<int>>();
				this.\u0003 = new Stack<\u008F\u009F\u0004>();
				this.\u0002 = new Stack<\u008F\u009F\u0004>();
				this.\u0006 = new Stack<int>();
				this.\u0007 = formula.Trim(new char[]
				{
					' ',
					'='
				});
				this.\u000E = (\u001B\u0092\u0011)255;
				this.\u0001 = owner;
				this.\u0010 = type;
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x06000051 RID: 81 RVA: 0x00005E74 File Offset: 0x00002674
			private char Char
			{
				get
				{
					if (this.\u0008 < this.\u0007.Length)
					{
						return this.\u0007[this.\u0008];
					}
					return '\0';
				}
			}

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x06000052 RID: 82 RVA: 0x00005E9C File Offset: 0x0000269C
			private char NextChar
			{
				get
				{
					if (this.\u0008 + 1 < this.\u0007.Length)
					{
						return this.\u0007[this.\u0008 + 1];
					}
					return '\0';
				}
			}

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x06000053 RID: 83 RVA: 0x00005EC8 File Offset: 0x000026C8
			private char PreviousChar
			{
				get
				{
					if (this.\u0008 <= 0 || this.\u0008 > this.\u0007.Length)
					{
						return '\0';
					}
					return this.\u0007[this.\u0008 - 1];
				}
			}

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x06000054 RID: 84 RVA: 0x00005EFC File Offset: 0x000026FC
			private bool IsUnion
			{
				get
				{
					return (this.\u0002.Count == 0 && this.\u0003.Count > 0 && this.\u0003.Peek() is \u0095\u0001\u0005) || (this.\u0002.Count > 0 && this.\u0002.Peek() is \u009F\u009F\u0004 && this.\u0003.Count > 0 && this.\u0003.Peek() is \u0095\u0001\u0005) || (this.\u0002.Count > 0 && this.\u0002.Peek() is \u0095\u0001\u0005) || (this.\u0002.Count > 0 && this.\u0002.Peek() is \u0001\u0001\u0005);
				}
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x06000055 RID: 85 RVA: 0x00005FC0 File Offset: 0x000027C0
			public string Text
			{
				get
				{
					return this.\u0007;
				}
			}

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x06000056 RID: 86 RVA: 0x00005FC8 File Offset: 0x000027C8
			public C1XLBook Book
			{
				get
				{
					if (!(this.\u0001 is XLSheet))
					{
						return this.\u0001 as C1XLBook;
					}
					return this.Sheet.Book;
				}
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x06000057 RID: 87 RVA: 0x00005FF0 File Offset: 0x000027F0
			public XLSheet Sheet
			{
				get
				{
					return this.\u0001 as XLSheet;
				}
			}

			// Token: 0x06000058 RID: 88 RVA: 0x00006000 File Offset: 0x00002800
			public Stack<\u008F\u009F\u0004> \u0013\u0006\u0004()
			{
				this.\u0002.Clear();
				this.\u001E\u0002\u0005();
				this.\u0092\u0002\u0005();
				this.\u0010\u0080();
				return this.\u0002;
			}

			// Token: 0x06000059 RID: 89 RVA: 0x00006028 File Offset: 0x00002828
			private static bool \u0097\u009B\u0010(\u008F\u009F\u0004 token)
			{
				if (token is \u0013\u0001\u0005)
				{
					\u0013\u0001\u0005 u0013_u0001_u = (\u0013\u0001\u0005)token;
					return (byte)(u0013_u0001_u.Options & \u008F\u0001\u0005.\u0005) != 0;
				}
				return false;
			}

			// Token: 0x0600005A RID: 90 RVA: 0x00006058 File Offset: 0x00002858
			private static bool \u0098\u009B\u0010(\u008F\u009F\u0004 token)
			{
				if (!(token is \u0017\u0001\u0005))
				{
					return false;
				}
				\u0017\u0001\u0005 u0017_u0001_u = (\u0017\u0001\u0005)token;
				\u0016\u0001\u0005 item = u0017_u0001_u.Item;
				if (item.\u0004 != \u008E\u0001\u0005.\u0003)
				{
					return false;
				}
				int num = Math.Max(1, item.\u0003);
				for (int i = 0; i < num; i++)
				{
					if (item.\u0005 != null && item.\u0005[i] != \u008E\u0001\u0005.\u0003)
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x0600005B RID: 91 RVA: 0x000060BC File Offset: 0x000028BC
			private \u008E\u0001\u0005 \u0010\u0080(\u008E\u0001\u0005 currentOperandClass, \u008E\u0001\u0005 desiredOperandClass, bool callerForceArrayFlag)
			{
				switch (desiredOperandClass)
				{
				case \u008E\u0001\u0005.\u0002:
					if (callerForceArrayFlag)
					{
						return currentOperandClass;
					}
					return \u008E\u0001\u0005.\u0002;
				case \u008E\u0001\u0005.\u0003:
					if (!callerForceArrayFlag)
					{
						return currentOperandClass;
					}
					return \u008E\u0001\u0005.\u0004;
				case \u008E\u0001\u0005.\u0004:
					return \u008E\u0001\u0005.\u0004;
				default:
					return currentOperandClass;
				}
			}

			// Token: 0x0600005C RID: 92 RVA: 0x000060F4 File Offset: 0x000028F4
			private void \u0010\u0080()
			{
				\u008E\u0001\u0005 desiredOperandClass = \u008E\u0001\u0005.\u0001;
				switch (this.\u0010)
				{
				case \u0094\u009B\u0010.\u0001:
				case \u0094\u009B\u0010.\u0002:
				case \u0094\u009B\u0010.\u0005:
					desiredOperandClass = \u008E\u0001\u0005.\u0003;
					break;
				case \u0094\u009B\u0010.\u0003:
				case \u0094\u009B\u0010.\u0004:
					desiredOperandClass = \u008E\u0001\u0005.\u0004;
					break;
				case \u0094\u009B\u0010.\u0006:
				case \u0094\u009B\u0010.\u0007:
					desiredOperandClass = \u008E\u0001\u0005.\u0002;
					break;
				}
				\u008F\u009F\u0004 u008F_u009F_u = this.\u0002.Peek();
				this.\u0010\u0080(u008F_u009F_u, desiredOperandClass, false);
				if (this.\u0010 == \u0094\u009B\u0010.\u0004)
				{
					u008F_u009F_u.ParamClass = \u008E\u0001\u0005.\u0003;
					for (int i = 0; i < u008F_u009F_u.Children.Count; i++)
					{
						if (u008F_u009F_u.Children[i] is \u001D\u0001\u0005)
						{
							u008F_u009F_u.Children[i].ParamClass = \u008E\u0001\u0005.\u0003;
						}
					}
				}
			}

			// Token: 0x0600005D RID: 93 RVA: 0x00006198 File Offset: 0x00002998
			private void \u0010\u0080(\u008F\u009F\u0004 token, \u008E\u0001\u0005 desiredOperandClass, bool callerForceArrayFlag)
			{
				List<\u008F\u009F\u0004> list = token.Children;
				if (\u009D\u008E\u0004.\u0089\u009F\u0004.\u0098\u009B\u0010(token))
				{
					bool callerForceArrayFlag2 = desiredOperandClass == \u008E\u0001\u0005.\u0004;
					for (int i = 0; i < list.Count; i++)
					{
						this.\u0010\u0080(list[i], desiredOperandClass, callerForceArrayFlag2);
					}
					if (callerForceArrayFlag || desiredOperandClass == \u008E\u0001\u0005.\u0004)
					{
						token.ParamClass = \u008E\u0001\u0005.\u0004;
						return;
					}
					token.ParamClass = \u008E\u0001\u0005.\u0003;
					return;
				}
				else
				{
					if (token is \u0092\u009F\u0004 || token is \u000F\u0001\u0005 || token is \u0082\u0001\u0005 || token is \u001F\u0001\u0005 || token is \u0098\u009F\u0004)
					{
						\u008E\u0001\u0005 desiredOperandClass2 = (desiredOperandClass == \u008E\u0001\u0005.\u0002) ? \u008E\u0001\u0005.\u0003 : desiredOperandClass;
						for (int j = 0; j < list.Count; j++)
						{
							this.\u0010\u0080(list[j], desiredOperandClass2, callerForceArrayFlag);
							if (list[j].ParamClass == \u008E\u0001\u0005.\u0004)
							{
								callerForceArrayFlag = true;
							}
						}
						return;
					}
					if (token is \u0017\u0001\u0005 && !((\u0017\u0001\u0005)token).IsExternal)
					{
						this.\u0010\u0080((\u0017\u0001\u0005)token, list, desiredOperandClass, callerForceArrayFlag);
						return;
					}
					if (token.IsBaseToken)
					{
						return;
					}
					token.ParamClass = this.\u0010\u0080(token.ParamClass, desiredOperandClass, callerForceArrayFlag);
					return;
				}
			}

			// Token: 0x0600005E RID: 94 RVA: 0x0000629C File Offset: 0x00002A9C
			private void \u0010\u0080(\u0017\u0001\u0005 afp, List<\u008F\u009F\u0004> children, \u008E\u0001\u0005 desiredOperandClass, bool callerForceArrayFlag)
			{
				bool callerForceArrayFlag2 = false;
				\u008E\u0001\u0005 u = afp.Item.\u0004;
				if (callerForceArrayFlag)
				{
					switch (u)
					{
					case \u008E\u0001\u0005.\u0002:
						if (desiredOperandClass == \u008E\u0001\u0005.\u0002)
						{
							afp.ParamClass = \u008E\u0001\u0005.\u0002;
						}
						else if (!afp.IsSpecial && !afp.IsDirect)
						{
							afp.ParamClass = \u008E\u0001\u0005.\u0004;
						}
						callerForceArrayFlag2 = (afp.IsSpecial || afp.IsDirect);
						break;
					case \u008E\u0001\u0005.\u0003:
					case \u008E\u0001\u0005.\u0004:
						afp.ParamClass = \u008E\u0001\u0005.\u0004;
						callerForceArrayFlag2 = true;
						break;
					}
				}
				else if (u == desiredOperandClass)
				{
					callerForceArrayFlag2 = false;
					afp.ParamClass = u;
				}
				else
				{
					switch (desiredOperandClass)
					{
					case \u008E\u0001\u0005.\u0002:
						switch (u)
						{
						case \u008E\u0001\u0005.\u0003:
						case \u008E\u0001\u0005.\u0004:
							afp.ParamClass = u;
							break;
						}
						callerForceArrayFlag2 = false;
						break;
					case \u008E\u0001\u0005.\u0003:
						afp.ParamClass = \u008E\u0001\u0005.\u0003;
						callerForceArrayFlag2 = false;
						break;
					case \u008E\u0001\u0005.\u0004:
						switch (u)
						{
						case \u008E\u0001\u0005.\u0002:
							afp.ParamClass = \u008E\u0001\u0005.\u0002;
							break;
						case \u008E\u0001\u0005.\u0003:
							afp.ParamClass = \u008E\u0001\u0005.\u0004;
							break;
						}
						callerForceArrayFlag2 = (afp.IsSpecial || afp.IsDirect || u == \u008E\u0001\u0005.\u0003);
						break;
					}
				}
				for (int i = 0; i < children.Count; i++)
				{
					\u008F\u009F\u0004 token = children[i];
					\u008E\u0001\u0005[] u2 = afp.Item.\u0005;
					\u008E\u0001\u0005 desiredOperandClass2 = (i < u2.Length) ? u2[i] : u2[0];
					this.\u0010\u0080(token, desiredOperandClass2, callerForceArrayFlag2);
				}
			}

			// Token: 0x0600005F RID: 95 RVA: 0x000063FC File Offset: 0x00002BFC
			private static bool \u0099\u009B\u0010(List<\u008F\u009F\u0004> list, \u008F\u009F\u0004 child)
			{
				if (list.Contains(child))
				{
					return true;
				}
				foreach (\u008F\u009F\u0004 u008F_u009F_u in list)
				{
					if (\u009D\u008E\u0004.\u0089\u009F\u0004.\u0099\u009B\u0010(u008F_u009F_u.Children, child))
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x06000060 RID: 96 RVA: 0x00006464 File Offset: 0x00002C64
			private static bool \u0008\u0089\u0004(List<\u008F\u009F\u0004> list, \u008F\u009F\u0004 child)
			{
				if (\u009D\u008E\u0004.\u0089\u009F\u0004.\u0099\u009B\u0010(list, child))
				{
					return false;
				}
				list.Add(child);
				return true;
			}

			// Token: 0x06000061 RID: 97 RVA: 0x0000647C File Offset: 0x00002C7C
			private void \u001D\u0092\u0011(\u008F\u009F\u0004 token)
			{
				int level = this.\u0006.Peek();
				this.\u001D\u0092\u0011(token, level);
			}

			// Token: 0x06000062 RID: 98 RVA: 0x000064A0 File Offset: 0x00002CA0
			private void \u001D\u0092\u0011(\u008F\u009F\u0004 token, int level)
			{
				new List<\u008F\u009F\u0004>();
				List<\u008F\u009F\u0004> list = new List<\u008F\u009F\u0004>(this.\u0002.ToArray());
				int num = list.Count - level;
				for (int i = 0; i < num; i++)
				{
					\u009D\u008E\u0004.\u0089\u009F\u0004.\u0008\u0089\u0004(token.Children, list[i]);
				}
				this.\u0002.Push(token);
			}

			// Token: 0x06000063 RID: 99 RVA: 0x000064F8 File Offset: 0x00002CF8
			private void \u001E\u0092\u0011(\u001B\u0092\u0011 spacesType)
			{
				this.\u001E\u0092\u0011(spacesType, 1);
			}

			// Token: 0x06000064 RID: 100 RVA: 0x00006504 File Offset: 0x00002D04
			private void \u001E\u0092\u0011(\u001B\u0092\u0011 spacesType, int count)
			{
				\u0013\u0001\u0005 u0013_u0001_u = (this.\u0002.Count > 0) ? (this.\u0002.Peek() as \u0013\u0001\u0005) : null;
				if (u0013_u0001_u != null && u0013_u0001_u.Options == \u008F\u0001\u0005.\u0007 && u0013_u0001_u.SpacesType == spacesType)
				{
					u0013_u0001_u.Spaces += count;
					return;
				}
				this.\u0002.Push(new \u0013\u0001\u0005(this.Book, spacesType, count));
			}

			// Token: 0x06000065 RID: 101 RVA: 0x00006570 File Offset: 0x00002D70
			private void \u001E\u0002\u0005()
			{
				while (this.Char == ' ' || this.Char == '\t')
				{
					this.\u0008++;
				}
			}

			// Token: 0x06000066 RID: 102 RVA: 0x00006598 File Offset: 0x00002D98
			private void \u001F\u0002\u0005()
			{
				this.\u0008++;
			}

			// Token: 0x06000067 RID: 103 RVA: 0x000065A8 File Offset: 0x00002DA8
			private void \u001F\u0002\u0005(bool skipWhite)
			{
				this.\u0008++;
				if (skipWhite)
				{
					this.\u001E\u0002\u0005();
				}
			}

			// Token: 0x06000068 RID: 104 RVA: 0x000065C4 File Offset: 0x00002DC4
			private void \u001F\u0002\u0005(char ch)
			{
				this.\u001F\u0002\u0005(ch, true);
			}

			// Token: 0x06000069 RID: 105 RVA: 0x000065D0 File Offset: 0x00002DD0
			private void \u001F\u0002\u0005(char ch, bool skipWhite)
			{
				this.\u0008++;
				if (skipWhite)
				{
					this.\u001E\u0002\u0005();
				}
			}

			// Token: 0x0600006A RID: 106 RVA: 0x000065EC File Offset: 0x00002DEC
			private string \u0099\u008E()
			{
				return this.\u0099\u008E(true);
			}

			// Token: 0x0600006B RID: 107 RVA: 0x000065F8 File Offset: 0x00002DF8
			private string \u0099\u008E(bool skipWhite)
			{
				StringBuilder stringBuilder = new StringBuilder();
				while (char.IsLetter(this.Char) || this.Char == '_' || this.Char == '.' || this.Char == '$' || char.IsDigit(this.Char))
				{
					stringBuilder.Append(this.Char);
					this.\u001F\u0002\u0005();
				}
				if (skipWhite)
				{
					this.\u001E\u0002\u0005();
				}
				return stringBuilder.ToString();
			}

			// Token: 0x0600006C RID: 108 RVA: 0x00006668 File Offset: 0x00002E68
			private string \u009E\u008C\u0004()
			{
				StringBuilder stringBuilder = new StringBuilder();
				while (char.IsLetterOrDigit(this.Char) || this.Char == '.' || this.Char == ',' || this.Char == ':' || this.Char == ';' || this.Char == '$' || this.Char == ' ' || this.Char == '/' || this.Char == '\\')
				{
					stringBuilder.Append(this.Char);
					this.\u001F\u0002\u0005();
				}
				this.\u001E\u0002\u0005();
				return stringBuilder.ToString();
			}

			// Token: 0x0600006D RID: 109 RVA: 0x000066FC File Offset: 0x00002EFC
			private string \u009E\u008C\u0004(params char[] ends)
			{
				StringBuilder stringBuilder = new StringBuilder();
				while (this.Char != '\0')
				{
					bool flag = false;
					foreach (char c in ends)
					{
						if (this.Char == c)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
					stringBuilder.Append(this.Char);
					this.\u001F\u0002\u0005();
				}
				this.\u001E\u0002\u0005();
				return stringBuilder.ToString();
			}

			// Token: 0x0600006E RID: 110 RVA: 0x00006764 File Offset: 0x00002F64
			private string \u007F\u0002\u0005()
			{
				StringBuilder stringBuilder = new StringBuilder();
				while (char.IsDigit(this.Char))
				{
					stringBuilder.Append(this.Char);
					this.\u001F\u0002\u0005();
				}
				this.\u001E\u0002\u0005();
				return stringBuilder.ToString();
			}

			// Token: 0x0600006F RID: 111 RVA: 0x000067A8 File Offset: 0x00002FA8
			private int \u0080\u0002\u0005()
			{
				int num = 0;
				this.\u0006.Push(this.\u0002.Count);
				if (this.Char != ')')
				{
					this.\u0004.Peek().Add(this.\u0002.Count);
					this.\u0092\u0002\u0005();
					num++;
				}
				while (this.Char == ',' || this.Char == ';')
				{
					this.\u0004.Peek().Add(this.\u0002.Count);
					this.\u001F\u0002\u0005(true);
					this.\u0006.Push(this.\u0002.Count);
					if (this.Char == ',' || this.Char == ';')
					{
						this.\u0002.Push(new \u0004\u0001\u0005(this.Book));
						num++;
					}
					else
					{
						this.\u0092\u0002\u0005();
						if (this.\u0002.Peek() is \u0013\u0001\u0005)
						{
							this.\u001F\u0002\u0005();
							this.\u0092\u0002\u0005();
						}
						this.\u0006.Pop();
						num++;
					}
				}
				this.\u0006.Pop();
				return num;
			}

			// Token: 0x06000070 RID: 112 RVA: 0x000068C8 File Offset: 0x000030C8
			private void \u0016\u0095(string name)
			{
				if (name != null && !(name == "INDIRECT"))
				{
					name == "OFFSET";
				}
				\u008E\u0001\u0005 item = \u008E\u0001\u0005.\u0001;
				FuncItemType funcItemType = \u0017\u0001\u0005.\u0090\u0003\u0005(name);
				if (funcItemType != FuncItemType.UNKNOWN)
				{
					\u0016\u0001\u0005 u0016_u0001_u = \u0017\u0001\u0005.\u0084\u008C(funcItemType);
					if (u0016_u0001_u.\u0005 != null && u0016_u0001_u.\u0005.Length > 0)
					{
						item = u0016_u0001_u.\u0005[0];
					}
				}
				this.\u0004.Push(new List<int>());
				this.\u0005.Push(item);
				int count = this.\u0002.Count;
				this.\u001F\u0002\u0005('(');
				int count2 = this.\u0080\u0002\u0005();
				this.\u001F\u0002\u0005(')');
				\u008F\u009F\u0004 item2 = this.\u0010\u0086(name, count2, count);
				this.\u0002.Push(item2);
				this.\u0005.Pop();
				this.\u0004.Pop();
			}

			// Token: 0x06000071 RID: 113 RVA: 0x0000699C File Offset: 0x0000319C
			private \u008F\u009F\u0004 \u0010\u0086(string name, int count, int level)
			{
				int num = this.\u0002.Count - level;
				int num2 = 0;
				string a;
				\u008F\u009F\u0004[] array;
				if ((a = name.ToUpper()) != null)
				{
					if (a == "IF")
					{
						return this.\u0082\u0002\u0005(count);
					}
					if (a == "CHOOSE")
					{
						return this.\u0089\u0003\u0013(count);
					}
					if (a == "GOTO")
					{
						return new \u0013\u0001\u0005(this.Book, \u008F\u0001\u0005.\u0004, 0);
					}
					if (!(a == "SUM"))
					{
						if (a == " ")
						{
							return new \u0013\u0001\u0005(this.Book, \u001B\u0092\u0011.\u0001, 1);
						}
					}
					else if (count <= 2)
					{
						array = this.\u0002.ToArray();
						\u0013\u0001\u0005 u0013_u0001_u = new \u0013\u0001\u0005(this.Book, \u008F\u0001\u0005.\u0005, 0);
						for (int i = 0; i < num; i++)
						{
							\u009D\u008E\u0004.\u0089\u009F\u0004.\u0008\u0089\u0004(u0013_u0001_u.Children, array[i]);
							i += array[i].NumTokens;
							num2++;
						}
						return u0013_u0001_u;
					}
				}
				FuncItemType funcItemType = \u0017\u0001\u0005.\u0090\u0003\u0005(name);
				\u0016\u0001\u0005 u0016_u0001_u;
				\u0017\u0001\u0005 u0017_u0001_u;
				if (funcItemType != FuncItemType.UNKNOWN)
				{
					u0016_u0001_u = \u0017\u0001\u0005.\u0084\u008C(funcItemType);
					if (u0016_u0001_u.\u0001)
					{
						u0017_u0001_u = new \u0018\u0001\u0005(this.Book, name);
					}
					else
					{
						u0017_u0001_u = new \u0019\u0001\u0005(this.Book, name, count);
					}
				}
				else
				{
					funcItemType = FuncItemType.EXTERNAL;
					u0016_u0001_u = \u0017\u0001\u0005.\u0084\u008C(funcItemType);
					u0017_u0001_u = new \u0019\u0001\u0005(this.Book, "EXTERNAL", count + 1);
					int count2 = this.Book.\u000F.Count;
					this.Book.\u000F.Add(new \u0015\u0003\u0010(this.Book, name, "#REF!"));
					int isheet = (this.Sheet != null) ? this.Book.Sheets.IndexOf(this.Sheet) : 0;
					this.\u0081\u009D\u000F(level, new \u0088\u0001\u0005(this.Book, isheet, count2));
				}
				array = this.\u0002.ToArray();
				\u008E\u0001\u0005 u = u0016_u0001_u.\u0004;
				this.\u0005.ToArray();
				for (int j = 0; j < num; j++)
				{
					u0017_u0001_u.Children.Add(array[j]);
					j += array[j].NumTokens;
					num2++;
				}
				u0017_u0001_u.ParamClass = u;
				if (this.\u0002.Count > 0 && this.\u000F != null && this.\u0002.Peek() is \u001C\u0001\u0005 && this.\u000F.Index == ((\u001C\u0001\u0005)this.\u0002.Peek()).Index)
				{
					u0017_u0001_u.ParamClass = \u008E\u0001\u0005.\u0004;
				}
				return u0017_u0001_u;
			}

			// Token: 0x06000072 RID: 114 RVA: 0x00006C18 File Offset: 0x00003418
			private \u008F\u009F\u0004 \u0089\u0003\u0013(int count)
			{
				List<int> list = this.\u0004.Peek();
				new List<\u008F\u009F\u0004>();
				Stack<\u008F\u009F\u0004> stack = new Stack<\u008F\u009F\u0004>();
				int num = this.\u0002.Count - list[0];
				int num2 = num - list[1] + list[0];
				List<int> list2 = new List<int>();
				int num3 = 0;
				\u0019\u0001\u0005 u0019_u0001_u = new \u0019\u0001\u0005(this.Book, "CHOOSE", count);
				\u0013\u0001\u0005 u0013_u0001_u = new \u0013\u0001\u0005(this.Book, \u008F\u0001\u0005.\u0003, count - 1);
				for (int i = 0; i < num; i++)
				{
					\u008F\u009F\u0004 u008F_u009F_u = this.\u0002.Pop();
					\u009D\u008E\u0004.\u0089\u009F\u0004.\u0008\u0089\u0004(u0019_u0001_u.Children, u008F_u009F_u);
					if (i < num2)
					{
						stack.Push(new \u0013\u0001\u0005(this.Book, \u008F\u0001\u0005.\u0004, num3 + 3));
						num3 += 4;
					}
					else
					{
						stack.Push(u0013_u0001_u);
						num3 += u0013_u0001_u.Length;
					}
					list2.Add(num3);
					num3 += u008F_u009F_u.Length;
					stack.Push(u008F_u009F_u);
					foreach (\u008F\u009F\u0004 u008F_u009F_u2 in u008F_u009F_u.Children)
					{
						num3 += u008F_u009F_u2.Length;
						stack.Push(u008F_u009F_u);
					}
				}
				if (list2.Count > 0)
				{
					int count2 = list2.Count;
					int num4 = list2[count2 - 1];
					u0013_u0001_u.Offsets.Add(2 * count2);
					for (int j = count2 - 1; j > 0; j--)
					{
						u0013_u0001_u.Offsets.Add(num4 - list2[j - 1]);
					}
				}
				while (stack.Count > 0)
				{
					\u008F\u009F\u0004 item = stack.Pop();
					this.\u0002.Push(item);
				}
				return u0019_u0001_u;
			}

			// Token: 0x06000073 RID: 115 RVA: 0x00006DEC File Offset: 0x000035EC
			private \u008F\u009F\u0004 \u0082\u0002\u0005(int count)
			{
				List<int> list = this.\u0004.Peek();
				List<\u008F\u009F\u0004> list2 = new List<\u008F\u009F\u0004>();
				Stack<\u008F\u009F\u0004> stack = new Stack<\u008F\u009F\u0004>();
				int num = this.\u0002.Count - list[0];
				int num2 = 0;
				\u0019\u0001\u0005 u0019_u0001_u = new \u0019\u0001\u0005(this.Book, "SPECIAL", count);
				for (int i = 0; i < num - list[1] + list[0]; i++)
				{
					\u008F\u009F\u0004 u008F_u009F_u = this.\u0002.Pop();
					\u009D\u008E\u0004.\u0089\u009F\u0004.\u0008\u0089\u0004(u0019_u0001_u.Children, u008F_u009F_u);
					num2 += u008F_u009F_u.Length;
					stack.Push(u008F_u009F_u);
				}
				\u0013\u0001\u0005 u0013_u0001_u = new \u0013\u0001\u0005(this.Book, \u008F\u0001\u0005.\u0002, num2 + 4);
				u0013_u0001_u.Children.Add(this.\u0002.Peek());
				\u009D\u008E\u0004.\u0089\u009F\u0004.\u0008\u0089\u0004(u0019_u0001_u.Children, u0013_u0001_u);
				this.\u0002.Push(u0013_u0001_u);
				list2.Add(u0013_u0001_u);
				if (list.Count > 2)
				{
					for (int j = 0; j < list[2] - list[1]; j++)
					{
						\u008F\u009F\u0004 u008F_u009F_u2 = stack.Pop();
						\u009D\u008E\u0004.\u0089\u009F\u0004.\u0008\u0089\u0004(u0019_u0001_u.Children, u008F_u009F_u2);
						num2 -= u008F_u009F_u2.Length;
						this.\u0002.Push(u008F_u009F_u2);
					}
					u0013_u0001_u.Value -= num2;
					this.\u0002.Push(new \u0013\u0001\u0005(this.Book, \u008F\u0001\u0005.\u0004, num2 + 7));
					\u009D\u008E\u0004.\u0089\u009F\u0004.\u0008\u0089\u0004(u0019_u0001_u.Children, this.\u0002.Peek());
					list2.Add(this.\u0002.Peek());
				}
				for (int k = 0; k < num - ((list.Count > 2) ? list[2] : list[1]) + list[0]; k++)
				{
					\u008F\u009F\u0004 u008F_u009F_u3 = stack.Pop();
					\u009D\u008E\u0004.\u0089\u009F\u0004.\u0008\u0089\u0004(u0019_u0001_u.Children, u008F_u009F_u3);
					num2 -= u008F_u009F_u3.Length;
					this.\u0002.Push(u008F_u009F_u3);
				}
				this.\u0002.Push(new \u0013\u0001\u0005(this.Book, \u008F\u0001\u0005.\u0004, 3));
				\u009D\u008E\u0004.\u0089\u009F\u0004.\u0008\u0089\u0004(u0019_u0001_u.Children, this.\u0002.Peek());
				list2.Add(this.\u0002.Peek());
				if (this.\u000F != null || this.\u0010 == \u0094\u009B\u0010.\u0003 || this.\u0010 == \u0094\u009B\u0010.\u0004)
				{
					u0019_u0001_u.ParamClass = \u008E\u0001\u0005.\u0002;
					this.\u000F = null;
				}
				return u0019_u0001_u;
			}

			// Token: 0x06000074 RID: 116 RVA: 0x00007054 File Offset: 0x00003854
			private void \u0083\u0002\u0005(bool union)
			{
				string text;
				if (this.Char == '\'')
				{
					this.\u001F\u0002\u0005('\'', false);
					text = this.\u009E\u008C\u0004(new char[]
					{
						'\''
					});
					this.\u001F\u0002\u0005('\'');
				}
				else
				{
					text = this.\u0099\u008E(false);
				}
				if (text == string.Empty)
				{
					this.\u0092\u0002\u0005();
					return;
				}
				if (this.Char == '(')
				{
					this.\u0016\u0095(text.ToUpper());
					return;
				}
				if (this.Char == ':')
				{
					string str = text.ToUpper();
					this.\u001F\u0002\u0005(':');
					string str2 = this.\u0099\u008E().ToUpper();
					this.\u0002.Push(new \u001E\u0001\u0005(this.Book, str + ":" + str2));
					return;
				}
				if (this.Char == '!')
				{
					this.\u001F\u0002\u0005('!');
					string sheetName = text;
					string text2 = this.\u0099\u008E(false).ToUpper();
					if (this.Char == ':')
					{
						this.\u001F\u0002\u0005(':');
						string str3 = this.\u0099\u008E(false).ToUpper();
						this.\u0002.Push(new \u008A\u0001\u0005(this.Book, sheetName, text2 + ":" + str3));
						return;
					}
					this.\u0002.Push(new \u0089\u0001\u0005(this.Book, sheetName, text2));
					return;
				}
				else
				{
					int num = this.Book.NamedRanges.IndexOf(text);
					if (num != -1)
					{
						\u008E\u0001\u0005 classType = \u008E\u0001\u0005.\u0002;
						XLCellRange cellRange = this.Book.NamedRanges[num].CellRange;
						if (cellRange != null && !cellRange.IsZero)
						{
							switch (this.\u0010)
							{
							case \u0094\u009B\u0010.\u0002:
								if (cellRange.RowCount <= 1 || cellRange.ColumnCount <= 1)
								{
									classType = \u008E\u0001\u0005.\u0003;
								}
								break;
							case \u0094\u009B\u0010.\u0003:
								if (cellRange.RowCount > 1 || cellRange.ColumnCount > 1)
								{
									classType = \u008E\u0001\u0005.\u0004;
								}
								else
								{
									classType = \u008E\u0001\u0005.\u0003;
								}
								break;
							default:
								if (cellRange.RowCount <= 1 && cellRange.ColumnCount <= 1)
								{
									classType = \u008E\u0001\u0005.\u0003;
								}
								break;
							}
						}
						this.\u0002.Push(new \u001C\u0001\u0005(this.Book, num + 1, classType));
						return;
					}
					if (text.ToUpper().Equals("TRUE"))
					{
						this.\u0002.Push(new \u0007\u0001\u0005(this.Book, true));
						return;
					}
					if (text.ToUpper().Equals("FALSE"))
					{
						this.\u0002.Push(new \u0007\u0001\u0005(this.Book, false));
						return;
					}
					if (\u009D\u008E\u0004.\u0089\u009F\u0004.\u009D\u0011\u0004(text))
					{
						this.\u0002.Push(new \u001D\u0001\u0005(this.Book, text));
						return;
					}
					this.Book.NamedRanges.Add(text, new XLCellRange());
					this.\u0002.Push(new \u001C\u0001\u0005(this.Book, this.Book.NamedRanges.Count));
					return;
				}
			}

			// Token: 0x06000075 RID: 117 RVA: 0x00007310 File Offset: 0x00003B10
			internal static bool \u009D\u0011\u0004(string text)
			{
				bool flag = false;
				foreach (char c in text)
				{
					if (char.IsDigit(c))
					{
						if (!flag && c == '0')
						{
							return false;
						}
						flag = true;
					}
					else
					{
						if (char.IsLower(c))
						{
							return false;
						}
						if (char.IsPunctuation(c) || char.IsWhiteSpace(c))
						{
							return false;
						}
						if (char.IsLetter(c) && flag)
						{
							return false;
						}
					}
				}
				return flag;
			}

			// Token: 0x06000076 RID: 118 RVA: 0x0000738C File Offset: 0x00003B8C
			private void \u0084\u0002\u0005()
			{
				this.\u001F\u0002\u0005('*');
				this.\u0087\u0002\u0005(false);
				this.\u001D\u0092\u0011(new \u0095\u009F\u0004(this.Book));
			}

			// Token: 0x06000077 RID: 119 RVA: 0x000073B0 File Offset: 0x00003BB0
			private void \u0086\u0002\u0005()
			{
				this.\u001F\u0002\u0005('/');
				this.\u0087\u0002\u0005(false);
				this.\u001D\u0092\u0011(new \u0096\u009F\u0004(this.Book));
			}

			// Token: 0x06000078 RID: 120 RVA: 0x000073D4 File Offset: 0x00003BD4
			private void \u0087\u0002\u0005(bool union)
			{
				if (this.Char == ' ')
				{
					this.\u001F\u0002\u0005(' ');
					this.\u000E = \u001B\u0092\u0011.\u0001;
				}
				if (this.Char == '(')
				{
					this.\u001F\u0002\u0005('(');
					\u001B\u0092\u0011 u000E = this.\u000E;
					this.\u000E = (\u001B\u0092\u0011)255;
					this.\u0092\u0002\u0005();
					this.\u000E = u000E;
					this.\u001F\u0002\u0005(')', false);
					this.\u0002.Push(new \u0097\u0001\u0005(this.Book));
					return;
				}
				if (this.Char == '\'' || char.IsLetter(this.Char) || this.Char == '$')
				{
					this.\u0083\u0002\u0005(union);
					return;
				}
				if (this.Char == '"')
				{
					this.\u001F\u0002\u0005('"', false);
					string s = this.\u009E\u008C\u0004(new char[]
					{
						'"'
					});
					this.\u001F\u0002\u0005('"');
					this.\u0002.Push(new \u0005\u0001\u0005(this.Book, s));
					return;
				}
				if (this.Char == '+')
				{
					this.\u001F\u0002\u0005('+', false);
					this.\u0003.Push(new \u0094\u0001\u0005(this.Book));
					this.\u0092\u0002\u0005();
					return;
				}
				if (this.Char == '-')
				{
					this.\u001F\u0002\u0005('-', false);
					this.\u0003.Push(new \u0095\u0001\u0005(this.Book));
					this.\u0092\u0002\u0005();
					return;
				}
				if (this.Char == '#')
				{
					this.\u001F\u0002\u0005('#', false);
					string message = this.\u009E\u008C\u0004();
					this.\u001F\u0002\u0005('!', false);
					short value = (short)XLCell.\u009F\u0099\u0004(new Exception(message));
					this.\u0002.Push(new \u0006\u0001\u0005(this.Book, value));
					return;
				}
				if (this.Char == '.')
				{
					this.\u001F\u0002\u0005('.');
					if (char.IsDigit(this.Char))
					{
						string value2 = string.Format("0.{0}", this.\u007F\u0002\u0005());
						this.\u0002.Push(new \u000E\u0001\u0005(this.Book, Convert.ToDouble(value2, CultureInfo.InvariantCulture)));
						return;
					}
				}
				else
				{
					if (char.IsDigit(this.Char))
					{
						string text = this.\u007F\u0002\u0005();
						if (this.Char == '.')
						{
							this.\u001F\u0002\u0005('.');
							if (char.IsDigit(this.Char))
							{
								text = text + "." + this.\u007F\u0002\u0005();
							}
							this.\u0002.Push(new \u000E\u0001\u0005(this.Book, Convert.ToDouble(text, CultureInfo.InvariantCulture)));
							return;
						}
						if (this.Char == '_' || this.Char == '\'' || char.IsLetter(this.Char) || this.Char == '$')
						{
							this.\u0008 -= text.Length;
							this.\u0083\u0002\u0005(false);
							return;
						}
						try
						{
							int value3 = (int)Convert.ToInt16(text);
							this.\u0002.Push(new \u0008\u0001\u0005(this.Book, value3));
							return;
						}
						catch (OverflowException)
						{
							double value4 = Convert.ToDouble(text);
							this.\u0002.Push(new \u000E\u0001\u0005(this.Book, value4));
							return;
						}
					}
					if (this.Char == '{')
					{
						this.\u001F\u0002\u0005('{');
						\u001B\u0001\u0005 u001B_u0001_u = new \u001B\u0001\u0005(this.Book);
						new List<object>();
						for (;;)
						{
							u001B_u0001_u.Add(this.\u009E\u008C\u0004(new char[]
							{
								',',
								';',
								'}'
							}));
							if (this.Char == ',')
							{
								this.\u001F\u0002\u0005(',');
								u001B_u0001_u.Columns++;
							}
							else
							{
								if (this.Char != ';')
								{
									break;
								}
								this.\u001F\u0002\u0005(';');
								u001B_u0001_u.Rows++;
							}
						}
						this.\u001F\u0002\u0005('}');
						this.\u0002.Push(u001B_u0001_u);
						return;
					}
					if (this.Char == '[')
					{
						throw new NotSupportedException();
					}
				}
			}

			// Token: 0x06000079 RID: 121 RVA: 0x0000778C File Offset: 0x00003F8C
			private void \u0081\u009D\u000F(int level, \u008F\u009F\u0004 insertedToken)
			{
				Stack<\u008F\u009F\u0004> stack = new Stack<\u008F\u009F\u0004>();
				while (this.\u0002.Count > level)
				{
					\u008F\u009F\u0004 item = this.\u0002.Pop();
					stack.Push(item);
				}
				this.\u0002.Push(insertedToken);
				while (stack.Count > 0)
				{
					this.\u0002.Push(stack.Pop());
				}
			}

			// Token: 0x0600007A RID: 122 RVA: 0x000077EC File Offset: 0x00003FEC
			private void \u0088\u0002\u0005()
			{
				this.\u0089\u0002\u0005(this.\u0006.Peek());
				if (this.\u000E != (\u001B\u0092\u0011)255)
				{
					this.\u001E\u0092\u0011(this.\u000E);
					this.\u000E = (\u001B\u0092\u0011)255;
				}
				while (this.\u0003.Count > 0)
				{
					this.\u0002.Push(this.\u0003.Pop());
				}
			}

			// Token: 0x0600007B RID: 123 RVA: 0x00007858 File Offset: 0x00004058
			private int \u0089\u0002\u0005(int level)
			{
				return \u009D\u008E\u0004.\u0089\u0002\u0005(this.Book, this.\u0002, level, \u008E\u0001\u0005.\u0003);
			}

			// Token: 0x0600007C RID: 124 RVA: 0x00007870 File Offset: 0x00004070
			private void Add()
			{
				this.\u001F\u0002\u0005('+', false);
				this.\u0087\u0002\u0005(false);
				this.\u009B\u009B\u0010();
				this.\u001D\u0092\u0011(new \u0093\u009F\u0004(this.Book));
			}

			// Token: 0x0600007D RID: 125 RVA: 0x0000789C File Offset: 0x0000409C
			private void \u008A\u0002\u0005()
			{
				this.\u001F\u0002\u0005('-', false);
				this.\u0087\u0002\u0005(false);
				this.\u009B\u009B\u0010();
				this.\u001D\u0092\u0011(new \u0094\u009F\u0004(this.Book));
			}

			// Token: 0x0600007E RID: 126 RVA: 0x000078C8 File Offset: 0x000040C8
			private void \u008B\u0002\u0005()
			{
				char c = this.PreviousChar;
				this.\u001F\u0002\u0005('&', false);
				if (!(this.\u0002.Peek() is \u0098\u009F\u0004))
				{
					this.\u0089\u0002\u0005(this.\u0006.Peek());
					this.\u0088\u0002\u0005();
				}
				this.\u0006.Push(this.\u0002.Count);
				bool flag = this.IsUnion;
				if (flag && this.Char == ' ')
				{
					this.\u001F\u0002\u0005(' ');
					this.\u001E\u0092\u0011(\u001B\u0092\u0011.\u0001);
				}
				this.\u001F\u0092\u0011(flag);
				this.\u0089\u0002\u0005(this.\u0006.Peek());
				this.\u009B\u009B\u0010();
				this.\u0006.Pop();
				if (c == ' ' && !(this.\u0002.Peek() is \u0013\u0001\u0005))
				{
					this.\u001E\u0092\u0011(\u001B\u0092\u0011.\u0001);
				}
				this.\u001D\u0092\u0011(new \u0098\u009F\u0004(this.Book));
			}

			// Token: 0x0600007F RID: 127 RVA: 0x000079A4 File Offset: 0x000041A4
			private void \u008C\u0002\u0005()
			{
				this.\u001F\u0002\u0005('^');
				this.\u0087\u0002\u0005(false);
				this.\u001D\u0092\u0011(new \u0097\u009F\u0004(this.Book));
			}

			// Token: 0x06000080 RID: 128 RVA: 0x000079C8 File Offset: 0x000041C8
			private void \u008E\u0096()
			{
				this.\u001F\u0002\u0005('=');
				this.\u0087\u0002\u0005(false);
				this.\u001D\u0092\u0011(new \u009B\u009F\u0004(this.Book));
			}

			// Token: 0x06000081 RID: 129 RVA: 0x000079EC File Offset: 0x000041EC
			private void \u008D\u0002\u0005()
			{
				this.\u001F\u0002\u0005('%');
				List<\u008F\u009F\u0004> list = new List<\u008F\u009F\u0004>();
				while (!(this.\u0002.Peek() is \u0003\u0001\u0005))
				{
					if (this.\u0002.Count <= 1)
					{
						return;
					}
					list.Add(this.\u0002.Pop());
				}
				this.\u0002.Push(new \u0096\u0001\u0005(this.Book));
				foreach (\u008F\u009F\u0004 item in list)
				{
					this.\u0002.Push(item);
				}
			}

			// Token: 0x06000082 RID: 130 RVA: 0x00007A98 File Offset: 0x00004298
			private void \u001F\u001D()
			{
				this.\u001F\u0002\u0005('<');
				this.\u0087\u0002\u0005(false);
				this.\u001D\u0092\u0011(new \u0099\u009F\u0004(this.Book));
			}

			// Token: 0x06000083 RID: 131 RVA: 0x00007ABC File Offset: 0x000042BC
			private void \u008E\u0002\u0005()
			{
				this.\u001F\u0002\u0005('<');
				this.\u001F\u0002\u0005('=');
				this.\u0087\u0002\u0005(false);
				this.\u001D\u0092\u0011(new \u009A\u009F\u0004(this.Book));
			}

			// Token: 0x06000084 RID: 132 RVA: 0x00007AE8 File Offset: 0x000042E8
			private void \u001E\u001D()
			{
				this.\u001F\u0002\u0005('>');
				this.\u0087\u0002\u0005(false);
				this.\u001D\u0092\u0011(new \u009D\u009F\u0004(this.Book));
			}

			// Token: 0x06000085 RID: 133 RVA: 0x00007B0C File Offset: 0x0000430C
			private void \u008F\u0002\u0005()
			{
				this.\u001F\u0002\u0005('>');
				this.\u001F\u0002\u0005('=');
				this.\u0087\u0002\u0005(false);
				this.\u001D\u0092\u0011(new \u009C\u009F\u0004(this.Book));
			}

			// Token: 0x06000086 RID: 134 RVA: 0x00007B38 File Offset: 0x00004338
			private void \u0090\u0002\u0005()
			{
				this.\u001F\u0002\u0005('!');
				this.\u001F\u0002\u0005('=');
				this.\u0087\u0002\u0005(false);
				this.\u001D\u0092\u0011(new \u009E\u009F\u0004(this.Book));
			}

			// Token: 0x06000087 RID: 135 RVA: 0x00007B64 File Offset: 0x00004364
			private void \u001F\u0092\u0011(bool run)
			{
				this.\u001F\u0092\u0011(run, this.IsUnion);
			}

			// Token: 0x06000088 RID: 136 RVA: 0x00007B74 File Offset: 0x00004374
			private void \u001F\u0092\u0011(bool run, bool union)
			{
				this.\u0087\u0002\u0005(union);
				if (run)
				{
					if (!union && this.\u0002.Count == 1 && this.\u0002.Peek() is \u0089\u0001\u0005)
					{
						union = true;
					}
					this.\u0091\u0002\u0005(true, union);
				}
			}

			// Token: 0x06000089 RID: 137 RVA: 0x00007BB0 File Offset: 0x000043B0
			private void \u0091\u0002\u0005(bool run, bool union)
			{
				for (;;)
				{
					char c = this.Char;
					switch (c)
					{
					case ' ':
					{
						this.\u001F\u0002\u0005(' ', false);
						\u008F\u009F\u0004 u008F_u009F_u = (this.\u0002.Count > 0) ? this.\u0002.Peek() : null;
						if (this.Char == ' ')
						{
							this.\u001F\u0002\u0005(' ');
							if (u008F_u009F_u is \u0013\u0001\u0005 && ((\u0013\u0001\u0005)u008F_u009F_u).Options == \u008F\u0001\u0005.\u0007)
							{
								this.\u001E\u0092\u0011(\u001B\u0092\u0011.\u0001);
							}
							else
							{
								if (this.\u000E != (\u001B\u0092\u0011)255)
								{
									this.\u001E\u0092\u0011(this.\u000E);
								}
								this.\u000E = \u001B\u0092\u0011.\u0001;
							}
						}
						if (this.Char == '*' || this.Char == '/' || this.Char == '^' || this.Char == '&' || this.Char == '=' || this.Char == '%' || this.Char == '<' || this.Char == '>')
						{
							if (u008F_u009F_u is \u0013\u0001\u0005 && ((\u0013\u0001\u0005)u008F_u009F_u).Options == \u008F\u0001\u0005.\u0007)
							{
								this.\u001E\u0092\u0011(\u001B\u0092\u0011.\u0001);
								this.\u000E = (\u001B\u0092\u0011)255;
							}
							else if (u008F_u009F_u is \u001C\u0001\u0005)
							{
								this.\u001E\u0092\u0011(\u001B\u0092\u0011.\u0001);
								this.\u0002.Push(new \u009F\u009F\u0004(this.Book));
							}
							else if (u008F_u009F_u is \u009F\u009F\u0004)
							{
								u008F_u009F_u = this.\u0002.Pop();
								this.\u001E\u0092\u0011(\u001B\u0092\u0011.\u0001);
								this.\u0002.Push(u008F_u009F_u);
							}
						}
						else if (this.Char == '(')
						{
							if (this.\u0002.Count == 0)
							{
								this.\u000E = \u001B\u0092\u0011.\u0003;
								this.\u0087\u0002\u0005(union);
								continue;
							}
							this.\u0087\u0002\u0005(union);
							this.\u0002.Push(new \u009F\u009F\u0004(this.Book));
							continue;
						}
						else if (this.Char == ')')
						{
							this.\u000E = \u001B\u0092\u0011.\u0005;
						}
						else if (this.Char == ',' || this.Char == '+' || this.Char == '-')
						{
							this.\u000E = \u001B\u0092\u0011.\u0001;
						}
						else
						{
							if (this.\u0002.Count == 0)
							{
								this.\u001E\u0092\u0011(\u001B\u0092\u0011.\u0001);
							}
							else if (this.\u000E != (\u001B\u0092\u0011)255 && this.\u0002.Count == 1)
							{
								this.\u0081\u009D\u000F(0, new \u0013\u0001\u0005(this.Book, this.\u000E, 1));
								this.\u000E = (\u001B\u0092\u0011)255;
							}
							bool flag = u008F_u009F_u is \u001C\u0001\u0005 || u008F_u009F_u is \u009F\u009F\u0004 || u008F_u009F_u is \u0097\u0001\u0005;
							this.\u0087\u0002\u0005(true);
							if (flag)
							{
								this.\u0002.Push(new \u009F\u009F\u0004(this.Book));
							}
						}
						break;
					}
					case '!':
						if (this.NextChar == '=')
						{
							this.\u0090\u0002\u0005();
						}
						else
						{
							run = false;
						}
						break;
					case '"':
					case '#':
					case '$':
					case '\'':
					case '(':
					case ')':
					case '.':
						goto IL_470;
					case '%':
						this.\u008D\u0002\u0005();
						break;
					case '&':
						this.\u008B\u0002\u0005();
						break;
					case '*':
						this.\u0088\u0002\u0005();
						this.\u0084\u0002\u0005();
						union = false;
						break;
					case '+':
						this.\u0088\u0002\u0005();
						this.Add();
						union = false;
						break;
					case ',':
						if (!union)
						{
							run = false;
						}
						else
						{
							this.\u001F\u0002\u0005(',', false);
							if (this.Char == ' ')
							{
								this.\u001F\u0002\u0005(' ');
								this.\u001E\u0092\u0011(\u001B\u0092\u0011.\u0001);
							}
							int count = this.\u0002.Count;
							this.\u0087\u0002\u0005(true);
							do
							{
								this.\u0091\u0002\u0005(false, false);
							}
							while (this.Char == ' ');
							this.\u001D\u0092\u0011(new \u0001\u0001\u0005(this.Book), count);
						}
						break;
					case '-':
						this.\u0088\u0002\u0005();
						this.\u008A\u0002\u0005();
						union = false;
						break;
					case '/':
						this.\u0088\u0002\u0005();
						this.\u0086\u0002\u0005();
						union = false;
						break;
					default:
						switch (c)
						{
						case ':':
							this.\u001F\u0002\u0005(':');
							this.\u0087\u0002\u0005(false);
							this.\u0002.Push(new \u0002\u0001\u0005(this.Book));
							break;
						case ';':
							goto IL_470;
						case '<':
							if (this.NextChar == '=')
							{
								this.\u008E\u0002\u0005();
							}
							else if (this.NextChar == '>')
							{
								this.\u0090\u0002\u0005();
							}
							else
							{
								this.\u001F\u001D();
							}
							break;
						case '=':
							this.\u008E\u0096();
							break;
						case '>':
							if (this.NextChar == '=')
							{
								this.\u008F\u0002\u0005();
							}
							else
							{
								this.\u001E\u001D();
							}
							break;
						default:
							if (c != '^')
							{
								goto IL_470;
							}
							this.\u0088\u0002\u0005();
							this.\u008C\u0002\u0005();
							union = false;
							break;
						}
						break;
					}
					IL_473:
					if (!run)
					{
						break;
					}
					continue;
					IL_470:
					run = false;
					goto IL_473;
				}
			}

			// Token: 0x0600008A RID: 138 RVA: 0x00008038 File Offset: 0x00004838
			private void \u0092\u0002\u0005()
			{
				this.\u0006.Push(this.\u0002.Count);
				char c = this.Char;
				if (c == '+')
				{
					this.\u0003.Push(new \u0094\u0001\u0005(this.Book));
					this.\u001F\u0002\u0005('+', false);
				}
				else if (c == '-')
				{
					this.\u001F\u0002\u0005('-', false);
					this.\u0003.Push(new \u0095\u0001\u0005(this.Book));
				}
				this.\u001F\u0092\u0011(true);
				if ((c == '+' || c == '-') && this.\u0003.Count > 0)
				{
					this.\u0088\u0002\u0005();
				}
				this.\u009B\u009B\u0010();
				this.\u0006.Pop();
			}

			// Token: 0x0600008B RID: 139 RVA: 0x000080E4 File Offset: 0x000048E4
			private void \u009B\u009B\u0010()
			{
				if (this.\u000E != (\u001B\u0092\u0011)255)
				{
					this.\u001E\u0092\u0011(this.\u000E);
					this.\u000E = (\u001B\u0092\u0011)255;
				}
				while (this.Char == '+' || this.Char == '-' || this.Char == '*' || this.Char == '/')
				{
					if (this.Char == '+')
					{
						this.Add();
					}
					if (this.Char == '-')
					{
						this.\u008A\u0002\u0005();
					}
					if (this.Char == '*')
					{
						this.\u0084\u0002\u0005();
					}
					if (this.Char == '/')
					{
						this.\u0086\u0002\u0005();
					}
				}
			}

			// Token: 0x04000010 RID: 16
			private object \u0001;

			// Token: 0x04000011 RID: 17
			private Stack<\u008F\u009F\u0004> \u0002;

			// Token: 0x04000012 RID: 18
			private Stack<\u008F\u009F\u0004> \u0003;

			// Token: 0x04000013 RID: 19
			private Stack<List<int>> \u0004;

			// Token: 0x04000014 RID: 20
			private Stack<\u008E\u0001\u0005> \u0005;

			// Token: 0x04000015 RID: 21
			private Stack<int> \u0006;

			// Token: 0x04000016 RID: 22
			private string \u0007;

			// Token: 0x04000017 RID: 23
			private int \u0008;

			// Token: 0x04000018 RID: 24
			private \u001B\u0092\u0011 \u000E;

			// Token: 0x04000019 RID: 25
			private \u001C\u0001\u0005 \u000F;

			// Token: 0x0400001A RID: 26
			private \u0094\u009B\u0010 \u0010;
		}
	}
}
