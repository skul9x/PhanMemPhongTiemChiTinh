using System;
using System.Collections.Generic;
using System.IO;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x0200005D RID: 93
	internal abstract class \u008F\u009F\u0004
	{
		// Token: 0x060004AE RID: 1198 RVA: 0x0002C888 File Offset: 0x00029088
		public \u008F\u009F\u0004(C1XLBook book)
		{
			this.\u0002 = \u008E\u0001\u0005.\u0001;
			this.\u0003 = new List<\u008F\u009F\u0004>();
			this.\u0001 = book;
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060004AF RID: 1199
		public abstract \u008D\u0001\u0005 Identifier { get; }

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0002C8AC File Offset: 0x000290AC
		public virtual int Length
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x0002C8B0 File Offset: 0x000290B0
		public virtual bool IsBaseToken
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0002C8B4 File Offset: 0x000290B4
		public List<\u008F\u009F\u0004> Children
		{
			get
			{
				return this.\u0003;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0002C8BC File Offset: 0x000290BC
		public int NumTokens
		{
			get
			{
				int num = 0;
				foreach (\u008F\u009F\u0004 u008F_u009F_u in this.Children)
				{
					num += u008F_u009F_u.NumTokens;
					num++;
				}
				return num;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x0002C918 File Offset: 0x00029118
		// (set) Token: 0x060004B5 RID: 1205 RVA: 0x0002C920 File Offset: 0x00029120
		public \u008E\u0001\u0005 ParamClass
		{
			get
			{
				return this.\u0002;
			}
			set
			{
				if (this.\u0002 != value)
				{
					this.\u0002 = value;
				}
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x0002C934 File Offset: 0x00029134
		public C1XLBook Book
		{
			get
			{
				return this.\u0001;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x0002C93C File Offset: 0x0002913C
		internal byte RealIdentifier
		{
			get
			{
				return (byte)(this.ParamClass << 5 | (\u008E\u0001\u0005)(this.Identifier & \u008D\u0001\u0005.\u0084));
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x0002C954 File Offset: 0x00029154
		internal FileFormat BiffVersion
		{
			get
			{
				return FileFormat.Biff8;
			}
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0002C958 File Offset: 0x00029158
		public virtual void Read(BinaryReader br)
		{
			br.ReadByte();
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0002C964 File Offset: 0x00029164
		public virtual void Write(BinaryWriter bw)
		{
			bw.Write(this.RealIdentifier);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0002C974 File Offset: 0x00029174
		public \u008F\u009F\u0004 Clone(C1XLBook book)
		{
			\u008F\u009F\u0004 u008F_u009F_u = (\u008F\u009F\u0004)base.MemberwiseClone();
			u008F_u009F_u.\u0001 = book;
			return u008F_u009F_u;
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0002C998 File Offset: 0x00029198
		public static \u008F\u009F\u0004 \u0002\u001B(BinaryReader br, C1XLBook book)
		{
			\u008F\u009F\u0004 u008F_u009F_u = null;
			byte b = br.ReadByte();
			\u008E\u0001\u0005 value = (\u008E\u0001\u0005)(b >> 5);
			switch ((((b & 64) != 0) ? (b | 32) : b) & 63)
			{
			case 0:
				u008F_u009F_u = new \u0093\u0001\u0005(book);
				break;
			case 1:
				u008F_u009F_u = new \u0010\u0001\u0005(book);
				break;
			case 2:
			{
				long position = br.BaseStream.Position;
				byte[] buffer = new byte[40];
				br.Read(buffer, 0, 40);
				br.BaseStream.Position = position;
				u008F_u009F_u = new \u0011\u0001\u0005(book);
				break;
			}
			case 3:
				u008F_u009F_u = new \u0093\u009F\u0004(book);
				break;
			case 4:
				u008F_u009F_u = new \u0094\u009F\u0004(book);
				break;
			case 5:
				u008F_u009F_u = new \u0095\u009F\u0004(book);
				break;
			case 6:
				u008F_u009F_u = new \u0096\u009F\u0004(book);
				break;
			case 7:
				u008F_u009F_u = new \u0097\u009F\u0004(book);
				break;
			case 8:
				u008F_u009F_u = new \u0098\u009F\u0004(book);
				break;
			case 9:
				u008F_u009F_u = new \u0099\u009F\u0004(book);
				break;
			case 10:
				u008F_u009F_u = new \u009A\u009F\u0004(book);
				break;
			case 11:
				u008F_u009F_u = new \u009B\u009F\u0004(book);
				break;
			case 12:
				u008F_u009F_u = new \u009C\u009F\u0004(book);
				break;
			case 13:
				u008F_u009F_u = new \u009D\u009F\u0004(book);
				break;
			case 14:
				u008F_u009F_u = new \u009E\u009F\u0004(book);
				break;
			case 15:
				u008F_u009F_u = new \u009F\u009F\u0004(book);
				break;
			case 16:
				u008F_u009F_u = new \u0001\u0001\u0005(book);
				break;
			case 17:
				u008F_u009F_u = new \u0002\u0001\u0005(book);
				break;
			case 18:
				u008F_u009F_u = new \u0094\u0001\u0005(book);
				break;
			case 19:
				u008F_u009F_u = new \u0095\u0001\u0005(book);
				break;
			case 20:
				u008F_u009F_u = new \u0096\u0001\u0005(book);
				break;
			case 21:
				u008F_u009F_u = new \u0097\u0001\u0005(book);
				break;
			case 22:
				u008F_u009F_u = new \u0004\u0001\u0005(book);
				break;
			case 23:
				u008F_u009F_u = new \u0005\u0001\u0005(book);
				break;
			case 24:
				u008F_u009F_u = new \u0012\u0001\u0005(book);
				break;
			case 25:
				u008F_u009F_u = new \u0013\u0001\u0005(book);
				break;
			case 26:
				u008F_u009F_u = new \u0014\u0001\u0005(book);
				break;
			case 27:
				u008F_u009F_u = new \u0015\u0001\u0005(book);
				break;
			case 28:
				u008F_u009F_u = new \u0006\u0001\u0005(book);
				break;
			case 29:
				u008F_u009F_u = new \u0007\u0001\u0005(book);
				break;
			case 30:
				u008F_u009F_u = new \u0008\u0001\u0005(book);
				break;
			case 31:
				u008F_u009F_u = new \u000E\u0001\u0005(book);
				break;
			case 32:
				u008F_u009F_u = new \u001B\u0001\u0005(book);
				break;
			case 33:
				u008F_u009F_u = new \u0018\u0001\u0005(book);
				break;
			case 34:
				u008F_u009F_u = new \u0019\u0001\u0005(book);
				break;
			case 35:
				u008F_u009F_u = new \u001C\u0001\u0005(book);
				break;
			case 36:
				u008F_u009F_u = new \u001D\u0001\u0005(book);
				break;
			case 37:
				u008F_u009F_u = new \u001E\u0001\u0005(book);
				break;
			case 38:
				u008F_u009F_u = new \u001F\u0001\u0005(book);
				break;
			case 39:
				u008F_u009F_u = new \u0083\u0001\u0005(book);
				break;
			case 41:
				u008F_u009F_u = new \u0082\u0001\u0005(book);
				break;
			case 42:
				u008F_u009F_u = new \u0084\u0001\u0005(book);
				break;
			case 43:
				u008F_u009F_u = new \u0086\u0001\u0005(book);
				break;
			case 44:
				u008F_u009F_u = new \u007F\u0001\u0005(book);
				break;
			case 45:
				u008F_u009F_u = new \u0080\u0001\u0005(book);
				break;
			case 46:
				u008F_u009F_u = new \u0081\u0001\u0005(book);
				break;
			case 57:
				u008F_u009F_u = new \u0088\u0001\u0005(book);
				break;
			case 58:
				u008F_u009F_u = new \u0089\u0001\u0005(book);
				break;
			case 59:
				u008F_u009F_u = new \u008A\u0001\u0005(book);
				break;
			case 60:
				u008F_u009F_u = new \u008B\u0001\u0005(book);
				break;
			case 61:
				u008F_u009F_u = new \u008C\u0001\u0005(book);
				break;
			}
			if (u008F_u009F_u != null)
			{
				br.BaseStream.Position -= 1L;
				u008F_u009F_u.ParamClass = value;
				u008F_u009F_u.Read(br);
			}
			return u008F_u009F_u;
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0002CD58 File Offset: 0x00029558
		internal virtual void \u009A\u0001\u0005(XLSheet sheet, int delta)
		{
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0002CD5C File Offset: 0x0002955C
		internal virtual void \u009B\u0001\u0005(XLSheet sheet, int row, int delta)
		{
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0002CD60 File Offset: 0x00029560
		internal virtual void \u009C\u0001\u0005(XLSheet sheet, int col, int delta)
		{
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0002CD64 File Offset: 0x00029564
		private static string \u0089\u0003\u0005(BinaryReader br)
		{
			string text = string.Empty;
			int num = 0;
			while ((long)num < br.BaseStream.Length)
			{
				switch (br.ReadByte())
				{
				case 3:
					text += '+';
					break;
				case 4:
					text += '-';
					break;
				case 5:
					text += '*';
					break;
				case 6:
					text += '/';
					break;
				case 9:
					text += '<';
					break;
				case 10:
					text += "<=";
					break;
				case 11:
					text += '=';
					break;
				case 12:
					text += ">=";
					break;
				case 13:
					text += '>';
					break;
				case 14:
					text += "!=";
					break;
				}
				num++;
			}
			return text;
		}

		// Token: 0x04000402 RID: 1026
		private C1XLBook \u0001;

		// Token: 0x04000403 RID: 1027
		private \u008E\u0001\u0005 \u0002;

		// Token: 0x04000404 RID: 1028
		private List<\u008F\u009F\u0004> \u0003;
	}
}
