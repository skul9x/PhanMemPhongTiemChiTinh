using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using \u0090\u009F\u0004;
using \u009C\u008E\u0004;

namespace C1.C1Excel
{
	// Token: 0x0200002A RID: 42
	public abstract class XLTextShape : XLShape
	{
		// Token: 0x06000193 RID: 403 RVA: 0x0000CFC8 File Offset: 0x000097C8
		internal XLTextShape()
		{
			this.\u0016\u001E();
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000CFD8 File Offset: 0x000097D8
		internal XLTextShape(XLSheet sheet) : base(sheet)
		{
			this.\u0016\u001E();
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000CFE8 File Offset: 0x000097E8
		private void \u0016\u001E()
		{
			this.Bidirectional = 2;
			this.TextScale = 1f;
			this.Locked = true;
			this.HorizAlign = XLHorizTextAlign.LeftAligned;
			this.VertAlign = XLVertTextAlign.Top;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000D014 File Offset: 0x00009814
		internal override XLShape Clone(XLSheet sheet)
		{
			XLTextShape xltextShape = (XLTextShape)base.Clone(sheet);
			if (this.\u0004 != null && this.\u0004.Count > 0 && sheet != null && sheet.Book != null)
			{
				xltextShape.\u0003 = this.\u0003;
				xltextShape.\u0004 = new Stack<\u008F\u009F\u0004>();
				foreach (\u008F\u009F\u0004 u008F_u009F_u in this.\u0004.ToArray())
				{
					xltextShape.\u0004.Push(u008F_u009F_u.Clone(sheet.Book));
				}
				xltextShape.\u0005 = this.\u0005;
			}
			return xltextShape;
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000197 RID: 407 RVA: 0x0000D0A8 File Offset: 0x000098A8
		// (set) Token: 0x06000198 RID: 408 RVA: 0x0000D0C0 File Offset: 0x000098C0
		public string Text
		{
			get
			{
				if (this.\u0002 == null)
				{
					return string.Empty;
				}
				return this.\u0002;
			}
			set
			{
				this.\u0002 = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000199 RID: 409 RVA: 0x0000D0CC File Offset: 0x000098CC
		// (set) Token: 0x0600019A RID: 410 RVA: 0x0000D0D4 File Offset: 0x000098D4
		public XLTextOrientation Orientation { get; set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600019B RID: 411 RVA: 0x0000D0E0 File Offset: 0x000098E0
		// (set) Token: 0x0600019C RID: 412 RVA: 0x0000D0E8 File Offset: 0x000098E8
		public XLHorizTextAlign HorizAlign { get; set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600019D RID: 413 RVA: 0x0000D0F4 File Offset: 0x000098F4
		// (set) Token: 0x0600019E RID: 414 RVA: 0x0000D0FC File Offset: 0x000098FC
		public XLVertTextAlign VertAlign { get; set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600019F RID: 415 RVA: 0x0000D108 File Offset: 0x00009908
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x0000D110 File Offset: 0x00009910
		public bool Locked { get; set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x0000D11C File Offset: 0x0000991C
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x0000D124 File Offset: 0x00009924
		public bool Wrapped { get; set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000D130 File Offset: 0x00009930
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x0000D138 File Offset: 0x00009938
		public float TextScale { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x0000D144 File Offset: 0x00009944
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x0000D14C File Offset: 0x0000994C
		public int TextId { get; set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000D158 File Offset: 0x00009958
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x0000D160 File Offset: 0x00009960
		public int Bidirectional { get; set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000D16C File Offset: 0x0000996C
		// (set) Token: 0x060001AA RID: 426 RVA: 0x0000D174 File Offset: 0x00009974
		public bool TextToFit { get; set; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001AB RID: 427 RVA: 0x0000D180 File Offset: 0x00009980
		// (set) Token: 0x060001AC RID: 428 RVA: 0x0000D188 File Offset: 0x00009988
		public int LeftMargin { get; set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001AD RID: 429 RVA: 0x0000D194 File Offset: 0x00009994
		// (set) Token: 0x060001AE RID: 430 RVA: 0x0000D19C File Offset: 0x0000999C
		public int RightMargin { get; set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001AF RID: 431 RVA: 0x0000D1A8 File Offset: 0x000099A8
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x0000D1B0 File Offset: 0x000099B0
		public int TopMargin { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x0000D1BC File Offset: 0x000099BC
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x0000D1C4 File Offset: 0x000099C4
		public int BottomMargin { get; set; }

		// Token: 0x060001B3 RID: 435 RVA: 0x0000D1D0 File Offset: 0x000099D0
		protected internal override IDictionary ParseProperties(IDictionary properties)
		{
			Dictionary<ushort, int> dictionary = new Dictionary<ushort, int>();
			properties = base.ParseProperties(properties);
			foreach (object obj in properties.Keys)
			{
				ushort num = (ushort)obj;
				int num2 = (int)properties[num];
				int num3 = (int)(num & 16383);
				switch (num3)
				{
				case 128:
					this.TextId = num2;
					continue;
				case 129:
					this.LeftMargin = num2;
					continue;
				case 130:
					this.TopMargin = num2;
					continue;
				case 131:
					this.RightMargin = num2;
					continue;
				case 132:
					this.BottomMargin = num2;
					continue;
				case 133:
					this.Wrapped = (num2 != 0);
					continue;
				case 134:
					this.TextScale = (float)num2 / 65536f;
					continue;
				case 135:
				case 136:
				case 137:
				case 138:
					break;
				case 139:
					this.Bidirectional = num2;
					continue;
				default:
					if (num3 == 191)
					{
						this.TextToFit = (num2 == 524296);
						continue;
					}
					break;
				}
				dictionary.Add(num, num2);
			}
			return dictionary;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000D310 File Offset: 0x00009B10
		protected internal override void CreateProperties(IDictionary properties)
		{
			properties.Add(191, this.TextToFit ? 524296 : 524288);
			if (this.TextId > 0)
			{
				properties.Add(128, this.TextId);
			}
			if (this.TopMargin > 0)
			{
				properties.Add(130, this.TopMargin);
			}
			if (this.BottomMargin > 0)
			{
				properties.Add(132, this.BottomMargin);
			}
			if (this.LeftMargin > 0)
			{
				properties.Add(129, this.LeftMargin);
			}
			if (this.RightMargin > 0)
			{
				properties.Add(131, this.RightMargin);
			}
			if (this.Wrapped)
			{
				properties.Add(133, 1);
			}
			if (this.TextScale != 1f)
			{
				properties.Add(134, (int)(this.TextScale * 65536f));
			}
			if (this.Bidirectional > 0)
			{
				properties.Add(139, this.Bidirectional);
			}
			base.CreateProperties(properties);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000D474 File Offset: 0x00009C74
		internal void \u0092\u0096\u0015(\u009F\u008E\u0004 br)
		{
			ushort num = br.\u0002\u0098\u0004();
			this.HorizAlign = (XLHorizTextAlign)((num & 14) >> 1);
			this.VertAlign = (XLVertTextAlign)((num & 112) >> 4);
			this.Locked = ((num & 512) != 0);
			this.Orientation = (XLTextOrientation)br.\u0002\u0098\u0004();
			br.\u0002\u0098\u0004();
			br.\u0002\u0098\u0004();
			br.\u0002\u0098\u0004();
			int num2 = (int)br.\u0002\u0098\u0004();
			br.\u0002\u0098\u0004();
			br.\u0001\u0098\u0004();
			if (num2 <= 0)
			{
				string empty = string.Empty;
				return;
			}
			br.\u001D\u0005\u0002(num2);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000D500 File Offset: 0x00009D00
		private byte[] \u0093\u0096\u0015()
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
				{
					\u009D\u008E\u0004.Write(binaryWriter, this.\u0004);
					memoryStream.Flush();
					result = memoryStream.ToArray();
				}
			}
			return result;
		}

		// Token: 0x04000253 RID: 595
		private new const int \u0001 = 8;

		// Token: 0x04000254 RID: 596
		private new string \u0002;

		// Token: 0x04000255 RID: 597
		private new int \u0003;

		// Token: 0x04000256 RID: 598
		private new Stack<\u008F\u009F\u0004> \u0004;

		// Token: 0x04000257 RID: 599
		private byte? \u0005;

		// Token: 0x04000258 RID: 600
		[CompilerGenerated]
		private XLTextOrientation \u0006;

		// Token: 0x04000259 RID: 601
		[CompilerGenerated]
		private XLHorizTextAlign \u0007;

		// Token: 0x0400025A RID: 602
		[CompilerGenerated]
		private XLVertTextAlign \u0008;

		// Token: 0x0400025B RID: 603
		[CompilerGenerated]
		private bool \u000E;

		// Token: 0x0400025C RID: 604
		[CompilerGenerated]
		private bool \u000F;

		// Token: 0x0400025D RID: 605
		[CompilerGenerated]
		private float \u0010;

		// Token: 0x0400025E RID: 606
		[CompilerGenerated]
		private int \u0011;

		// Token: 0x0400025F RID: 607
		[CompilerGenerated]
		private int \u0012;

		// Token: 0x04000260 RID: 608
		[CompilerGenerated]
		private bool \u0013;

		// Token: 0x04000261 RID: 609
		[CompilerGenerated]
		private int \u0014;

		// Token: 0x04000262 RID: 610
		[CompilerGenerated]
		private int \u0015;

		// Token: 0x04000263 RID: 611
		[CompilerGenerated]
		private int \u0016;

		// Token: 0x04000264 RID: 612
		[CompilerGenerated]
		private int \u0017;
	}
}
