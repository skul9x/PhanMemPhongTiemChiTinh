using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000026 RID: 38
	internal class XlsBiffWindow1 : XlsBiffRecord
	{
		// Token: 0x06000081 RID: 129 RVA: 0x0000358B File Offset: 0x0000178B
		internal XlsBiffWindow1(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00003596 File Offset: 0x00001796
		public ushort Left
		{
			get
			{
				return base.ReadUInt16(0);
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000083 RID: 131 RVA: 0x0000359F File Offset: 0x0000179F
		public ushort Top
		{
			get
			{
				return base.ReadUInt16(2);
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000035A8 File Offset: 0x000017A8
		public ushort Width
		{
			get
			{
				return base.ReadUInt16(4);
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000035B1 File Offset: 0x000017B1
		public ushort Height
		{
			get
			{
				return base.ReadUInt16(6);
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000086 RID: 134 RVA: 0x000035BA File Offset: 0x000017BA
		public XlsBiffWindow1.Window1Flags Flags
		{
			get
			{
				return (XlsBiffWindow1.Window1Flags)base.ReadUInt16(8);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000087 RID: 135 RVA: 0x000035C3 File Offset: 0x000017C3
		public ushort ActiveTab
		{
			get
			{
				return base.ReadUInt16(10);
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000088 RID: 136 RVA: 0x000035CD File Offset: 0x000017CD
		public ushort FirstVisibleTab
		{
			get
			{
				return base.ReadUInt16(12);
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000089 RID: 137 RVA: 0x000035D7 File Offset: 0x000017D7
		public ushort SelectedTabCount
		{
			get
			{
				return base.ReadUInt16(14);
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000035E1 File Offset: 0x000017E1
		public ushort TabRatio
		{
			get
			{
				return base.ReadUInt16(16);
			}
		}

		// Token: 0x02000027 RID: 39
		[Flags]
		public enum Window1Flags : ushort
		{
			// Token: 0x040000C4 RID: 196
			Hidden = 1,
			// Token: 0x040000C5 RID: 197
			Minimized = 2,
			// Token: 0x040000C6 RID: 198
			HScrollVisible = 8,
			// Token: 0x040000C7 RID: 199
			VScrollVisible = 16,
			// Token: 0x040000C8 RID: 200
			WorkbookTabs = 32
		}
	}
}
