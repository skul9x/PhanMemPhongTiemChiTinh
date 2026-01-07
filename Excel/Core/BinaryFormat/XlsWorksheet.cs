using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x0200002D RID: 45
	internal class XlsWorksheet
	{
		// Token: 0x060000CA RID: 202 RVA: 0x00003BC8 File Offset: 0x00001DC8
		public XlsWorksheet(int index, XlsBiffBoundSheet refSheet)
		{
			this.m_Index = index;
			this.m_Name = refSheet.SheetName;
			this.m_dataOffset = refSheet.StartOffset;
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00003BFA File Offset: 0x00001DFA
		public string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00003C02 File Offset: 0x00001E02
		public int Index
		{
			get
			{
				return this.m_Index;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00003C0A File Offset: 0x00001E0A
		public uint DataOffset
		{
			get
			{
				return this.m_dataOffset;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00003C12 File Offset: 0x00001E12
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00003C1A File Offset: 0x00001E1A
		public XlsBiffSimpleValueRecord CalcMode
		{
			get
			{
				return this.m_CalcMode;
			}
			set
			{
				this.m_CalcMode = value;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00003C23 File Offset: 0x00001E23
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00003C2B File Offset: 0x00001E2B
		public XlsBiffSimpleValueRecord CalcCount
		{
			get
			{
				return this.m_CalcCount;
			}
			set
			{
				this.m_CalcCount = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00003C34 File Offset: 0x00001E34
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x00003C3C File Offset: 0x00001E3C
		public XlsBiffSimpleValueRecord RefMode
		{
			get
			{
				return this.m_RefMode;
			}
			set
			{
				this.m_RefMode = value;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00003C45 File Offset: 0x00001E45
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00003C4D File Offset: 0x00001E4D
		public XlsBiffSimpleValueRecord Iteration
		{
			get
			{
				return this.m_Iteration;
			}
			set
			{
				this.m_Iteration = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00003C56 File Offset: 0x00001E56
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x00003C5E File Offset: 0x00001E5E
		public XlsBiffRecord Delta
		{
			get
			{
				return this.m_Delta;
			}
			set
			{
				this.m_Delta = value;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00003C67 File Offset: 0x00001E67
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00003C6F File Offset: 0x00001E6F
		public XlsBiffDimensions Dimensions
		{
			get
			{
				return this.m_Dimensions;
			}
			set
			{
				this.m_Dimensions = value;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00003C78 File Offset: 0x00001E78
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00003C80 File Offset: 0x00001E80
		public XlsBiffRecord Window
		{
			get
			{
				return this.m_Window;
			}
			set
			{
				this.m_Window = value;
			}
		}

		// Token: 0x040000E5 RID: 229
		private readonly uint m_dataOffset;

		// Token: 0x040000E6 RID: 230
		private readonly int m_Index;

		// Token: 0x040000E7 RID: 231
		private readonly string m_Name = string.Empty;

		// Token: 0x040000E8 RID: 232
		private XlsBiffSimpleValueRecord m_CalcCount;

		// Token: 0x040000E9 RID: 233
		private XlsBiffSimpleValueRecord m_CalcMode;

		// Token: 0x040000EA RID: 234
		private XlsBiffRecord m_Delta;

		// Token: 0x040000EB RID: 235
		private XlsBiffDimensions m_Dimensions;

		// Token: 0x040000EC RID: 236
		private XlsBiffSimpleValueRecord m_Iteration;

		// Token: 0x040000ED RID: 237
		private XlsBiffSimpleValueRecord m_RefMode;

		// Token: 0x040000EE RID: 238
		private XlsBiffRecord m_Window;
	}
}
