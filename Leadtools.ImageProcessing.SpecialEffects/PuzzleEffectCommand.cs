using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000250 RID: 592
	public class PuzzleEffectCommand : RasterCommand
	{
		// Token: 0x060005FB RID: 1531 RVA: 0x0000B8B8 File Offset: 0x0000ACB8
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			RasterColor borderColor = this.BorderColor;
			RasterColor borderColor2 = this.BorderColor;
			RasterColor borderColor3 = this.BorderColor;
			uint num = (uint)((uint)borderColor2.G << 8);
			uint num2 = (uint)((int)borderColor3.B << 16 | (int)num);
			uint num3 = (uint)borderColor.R | num2;
			int result;
			try
			{
				result = <Module>.L_PuzzleEffectBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.XBlock, (uint)this.YBlock, (uint)this.Randomize, (uint)this.Flags, num3);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0000B7A0 File Offset: 0x0000ABA0
		public PuzzleEffectCommand(int xblock, int yblock, int randomize, PuzzleEffectCommandFlags flags, RasterColor borderColor)
		{
			this._xblock = xblock;
			this._yblock = yblock;
			this._randomize = randomize;
			this._flags = flags;
			this._borderColor = borderColor;
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0000B760 File Offset: 0x0000AB60
		public PuzzleEffectCommand()
		{
			this._xblock = 0;
			this._yblock = 0;
			this._randomize = 0;
			this._flags = PuzzleEffectCommandFlags.None;
			RasterColor borderColor = new RasterColor(0, 0, 0);
			this._borderColor = borderColor;
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0000B7D8 File Offset: 0x0000ABD8
		public override string ToString()
		{
			return "Puzzle Effect";
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x0000B7EC File Offset: 0x0000ABEC
		// (set) Token: 0x06000600 RID: 1536 RVA: 0x0000B854 File Offset: 0x0000AC54
		public int XBlock
		{
			get
			{
				return this._xblock;
			}
			set
			{
				this._xblock = value;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x0000B800 File Offset: 0x0000AC00
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x0000B868 File Offset: 0x0000AC68
		public int YBlock
		{
			get
			{
				return this._yblock;
			}
			set
			{
				this._yblock = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x0000B814 File Offset: 0x0000AC14
		// (set) Token: 0x06000604 RID: 1540 RVA: 0x0000B87C File Offset: 0x0000AC7C
		public int Randomize
		{
			get
			{
				return this._randomize;
			}
			set
			{
				this._randomize = value;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x0000B828 File Offset: 0x0000AC28
		// (set) Token: 0x06000606 RID: 1542 RVA: 0x0000B890 File Offset: 0x0000AC90
		public RasterColor BorderColor
		{
			get
			{
				return this._borderColor;
			}
			set
			{
				this._borderColor = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x0000B840 File Offset: 0x0000AC40
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x0000B8A4 File Offset: 0x0000ACA4
		public PuzzleEffectCommandFlags Flags
		{
			get
			{
				return this._flags;
			}
			set
			{
				this._flags = value;
			}
		}

		// Token: 0x0400069D RID: 1693
		private int _xblock;

		// Token: 0x0400069E RID: 1694
		private int _yblock;

		// Token: 0x0400069F RID: 1695
		private int _randomize;

		// Token: 0x040006A0 RID: 1696
		private PuzzleEffectCommandFlags _flags;

		// Token: 0x040006A1 RID: 1697
		private RasterColor _borderColor;
	}
}
