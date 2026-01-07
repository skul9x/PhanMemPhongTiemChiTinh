using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x0200007A RID: 122
	internal class \u0013\u0001\u0005 : \u000F\u0001\u0005
	{
		// Token: 0x06000543 RID: 1347 RVA: 0x0002D780 File Offset: 0x00029F80
		public \u0013\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0002D78C File Offset: 0x00029F8C
		public \u0013\u0001\u0005(C1XLBook book, \u008F\u0001\u0005 opts, int value) : base(book)
		{
			this.Options = opts;
			this.Value = value;
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0002D7A4 File Offset: 0x00029FA4
		public \u0013\u0001\u0005(C1XLBook book, \u001B\u0092\u0011 spacesType, int count) : base(book)
		{
			this.Options = \u008F\u0001\u0005.\u0007;
			this.Value = (((int)spacesType | count << 8) & 65535);
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x0002D7C8 File Offset: 0x00029FC8
		// (set) Token: 0x06000547 RID: 1351 RVA: 0x0002D7D0 File Offset: 0x00029FD0
		public \u008F\u0001\u0005 Options
		{
			get
			{
				return this.\u0001;
			}
			set
			{
				this.\u0001 = value;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x0002D7DC File Offset: 0x00029FDC
		// (set) Token: 0x06000549 RID: 1353 RVA: 0x0002D7E4 File Offset: 0x00029FE4
		public int Value
		{
			get
			{
				return this.\u0002;
			}
			set
			{
				this.\u0002 = value;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x0002D7F0 File Offset: 0x00029FF0
		public List<int> Offsets
		{
			get
			{
				if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0003) != 0)
				{
					if (this.\u0004 == null)
					{
						this.\u0004 = new List<int>();
					}
					return this.\u0004;
				}
				return null;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x0002D818 File Offset: 0x0002A018
		public List<\u008F\u009F\u0004> Cases
		{
			get
			{
				if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0003) != 0)
				{
					if (this.\u0003 == null)
					{
						this.\u0003 = new List<\u008F\u009F\u0004>();
					}
					return this.\u0003;
				}
				return null;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x0002D840 File Offset: 0x0002A040
		// (set) Token: 0x0600054D RID: 1357 RVA: 0x0002D858 File Offset: 0x0002A058
		internal int Spaces
		{
			get
			{
				if (this.Options == \u008F\u0001\u0005.\u0007)
				{
					return this.Value >> 8;
				}
				return 0;
			}
			set
			{
				if (this.Options == \u008F\u0001\u0005.\u0007)
				{
					this.Value = (value << 8 | (this.Value & 255));
				}
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x0002D87C File Offset: 0x0002A07C
		// (set) Token: 0x0600054F RID: 1359 RVA: 0x0002D88C File Offset: 0x0002A08C
		internal \u001B\u0092\u0011 SpacesType
		{
			get
			{
				return (\u001B\u0092\u0011)(this.Value & 255);
			}
			set
			{
				this.Value = ((int)value | (this.Value & 65280));
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x0002D8A4 File Offset: 0x0002A0A4
		public override int Length
		{
			get
			{
				if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0003) != 0)
				{
					return 4 + 2 * (this.Value + 1);
				}
				return 4;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x0002D8C0 File Offset: 0x0002A0C0
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u001F;
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0002D8C4 File Offset: 0x0002A0C4
		public override void Read(BinaryReader br)
		{
			base.Read(br);
			this.Options = (\u008F\u0001\u0005)br.ReadByte();
			this.Value = (int)br.ReadInt16();
			if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0003) != 0)
			{
				for (int i = 0; i <= this.Value; i++)
				{
					this.Offsets.Add((int)br.ReadUInt16());
				}
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0002D920 File Offset: 0x0002A120
		public override void Write(BinaryWriter bw)
		{
			base.Write(bw);
			bw.Write((byte)this.Options);
			bw.Write((short)this.Value);
			if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0003) != 0)
			{
				for (int i = 0; i < this.Offsets.Count; i++)
				{
					bw.Write((ushort)this.Offsets[i]);
				}
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x0002D984 File Offset: 0x0002A184
		public override int OperandCount
		{
			get
			{
				if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0001) != 0)
				{
					return 0;
				}
				if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0002) != 0)
				{
					return 1;
				}
				if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0003) != 0)
				{
					return 0;
				}
				if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0004) != 0)
				{
					return 1;
				}
				if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0005) != 0)
				{
					return 9;
				}
				if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0006) != 0)
				{
					return 0;
				}
				if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0007) != 0)
				{
					return 0;
				}
				return base.OperandCount;
			}
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0002D9F8 File Offset: 0x0002A1F8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0001) != 0)
			{
				stringBuilder.Append(string.Empty);
			}
			if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0002) != 0)
			{
				stringBuilder.Append("IF");
			}
			if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0003) != 0)
			{
				stringBuilder.Append("CHOOSE");
			}
			if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0004) != 0)
			{
				stringBuilder.Append(string.Empty);
			}
			if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0005) != 0)
			{
				stringBuilder.Append("SUM");
			}
			if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0006) != 0)
			{
				stringBuilder.Append("ATTR(baxcel)");
			}
			if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0007) != 0)
			{
				stringBuilder.Append(" ");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0002DAB8 File Offset: 0x0002A2B8
		public override string \u008A\u0003\u0005(string[] operands)
		{
			if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0001) != 0)
			{
				return string.Empty;
			}
			if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0002) != 0 && operands.Length == 1 && operands[0].StartsWith("SPECIAL"))
			{
				return operands[0].Replace("SPECIAL", "IF").Replace("GOTO", string.Empty);
			}
			if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0003) != 0)
			{
				return string.Empty;
			}
			if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0004) != 0 && operands.Length == 1)
			{
				return string.Format("GOTO{0}", operands[0]);
			}
			if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0005) != 0)
			{
				return base.\u008A\u0003\u0005(operands);
			}
			byte b = (byte)(this.\u0001 & \u008F\u0001\u0005.\u0006);
			if ((byte)(this.\u0001 & \u008F\u0001\u0005.\u0007) != 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < operands.Length; i++)
				{
					stringBuilder.Append(" ");
					stringBuilder.Append(operands[i]);
				}
				return stringBuilder.ToString();
			}
			return base.\u008A\u0003\u0005(operands);
		}

		// Token: 0x0400040E RID: 1038
		private \u008F\u0001\u0005 \u0001;

		// Token: 0x0400040F RID: 1039
		private int \u0002;

		// Token: 0x04000410 RID: 1040
		private List<\u008F\u009F\u0004> \u0003;

		// Token: 0x04000411 RID: 1041
		private List<int> \u0004;
	}
}
