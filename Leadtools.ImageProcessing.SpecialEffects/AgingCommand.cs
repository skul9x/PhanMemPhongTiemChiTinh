using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000209 RID: 521
	public class AgingCommand : RasterCommand
	{
		// Token: 0x06000361 RID: 865 RVA: 0x00005278 File Offset: 0x00004678
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				RasterColor scratchColor = this.ScratchColor;
				RasterColor scratchColor2 = this.ScratchColor;
				RasterColor scratchColor3 = this.ScratchColor;
				uint num = (uint)((uint)scratchColor2.G << 8);
				uint num2 = (uint)((int)scratchColor3.B << 16 | (int)num);
				uint num3 = (uint)scratchColor.R | num2;
				RasterColor dustColor = this.DustColor;
				RasterColor dustColor2 = this.DustColor;
				RasterColor dustColor3 = this.DustColor;
				uint num4 = (uint)((uint)dustColor2.G << 8);
				uint num5 = (uint)((int)dustColor3.B << 16 | (int)num4);
				uint num6 = (uint)dustColor.R | num5;
				RasterColor pitsColor = this.PitsColor;
				RasterColor pitsColor2 = this.PitsColor;
				RasterColor pitsColor3 = this.PitsColor;
				uint num7 = (uint)((uint)pitsColor2.G << 8);
				uint num8 = (uint)((int)pitsColor3.B << 16 | (int)num7);
				uint num9 = (uint)pitsColor.R | num8;
				result = <Module>.L_AgingBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.HorizontalScratchCount, (uint)this.VerticalScratchCount, (uint)this.MaximumScratchLength, (uint)this.DustDensity, (uint)this.PitsDensity, (uint)this.MaximumPitSize, num3, num6, num9, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00005068 File Offset: 0x00004468
		public AgingCommand(int horizontalScratchCount, int verticalScratchCount, int maximumScratchLength, int dustDensity, int pitsDensity, int maximumPitSize, RasterColor scratchColor, RasterColor dustColor, RasterColor pitsColor, AgingCommandFlags flags)
		{
			this._horizontalScratchCount = horizontalScratchCount;
			this._verticalScratchCount = verticalScratchCount;
			this._maximumScratchLength = maximumScratchLength;
			this._dustDensity = dustDensity;
			this._pitsDensity = pitsDensity;
			this._maximumPitSize = maximumPitSize;
			this._scratchColor = scratchColor;
			this._dustColor = dustColor;
			this._pitsColor = pitsColor;
			this._flags = flags;
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00004FE8 File Offset: 0x000043E8
		public AgingCommand()
		{
			this._horizontalScratchCount = 10;
			this._verticalScratchCount = 10;
			this._maximumScratchLength = 100;
			this._dustDensity = 10;
			this._pitsDensity = 10;
			this._maximumPitSize = 10;
			RasterColor scratchColor = new RasterColor(0, 0, 0);
			this._scratchColor = scratchColor;
			RasterColor dustColor = new RasterColor(0, 0, 0);
			this._dustColor = dustColor;
			RasterColor pitsColor = new RasterColor(0, 0, 0);
			this._pitsColor = pitsColor;
			this._flags = (AgingCommandFlags.PitsColor | AgingCommandFlags.DustColor | AgingCommandFlags.ScratchColor);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x000050C8 File Offset: 0x000044C8
		public override string ToString()
		{
			return "Aging";
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000365 RID: 869 RVA: 0x000050DC File Offset: 0x000044DC
		// (set) Token: 0x06000366 RID: 870 RVA: 0x000050F0 File Offset: 0x000044F0
		public int HorizontalScratchCount
		{
			get
			{
				return this._horizontalScratchCount;
			}
			set
			{
				this._horizontalScratchCount = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000367 RID: 871 RVA: 0x00005104 File Offset: 0x00004504
		// (set) Token: 0x06000368 RID: 872 RVA: 0x00005118 File Offset: 0x00004518
		public int VerticalScratchCount
		{
			get
			{
				return this._verticalScratchCount;
			}
			set
			{
				this._verticalScratchCount = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000369 RID: 873 RVA: 0x0000512C File Offset: 0x0000452C
		// (set) Token: 0x0600036A RID: 874 RVA: 0x00005140 File Offset: 0x00004540
		public int MaximumScratchLength
		{
			get
			{
				return this._maximumScratchLength;
			}
			set
			{
				this._maximumScratchLength = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600036B RID: 875 RVA: 0x00005154 File Offset: 0x00004554
		// (set) Token: 0x0600036C RID: 876 RVA: 0x00005168 File Offset: 0x00004568
		public int DustDensity
		{
			get
			{
				return this._dustDensity;
			}
			set
			{
				this._dustDensity = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600036D RID: 877 RVA: 0x0000517C File Offset: 0x0000457C
		// (set) Token: 0x0600036E RID: 878 RVA: 0x00005190 File Offset: 0x00004590
		public int PitsDensity
		{
			get
			{
				return this._pitsDensity;
			}
			set
			{
				this._pitsDensity = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600036F RID: 879 RVA: 0x000051A4 File Offset: 0x000045A4
		// (set) Token: 0x06000370 RID: 880 RVA: 0x000051B8 File Offset: 0x000045B8
		public int MaximumPitSize
		{
			get
			{
				return this._maximumPitSize;
			}
			set
			{
				this._maximumPitSize = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000371 RID: 881 RVA: 0x000051CC File Offset: 0x000045CC
		// (set) Token: 0x06000372 RID: 882 RVA: 0x000051E4 File Offset: 0x000045E4
		public RasterColor ScratchColor
		{
			get
			{
				return this._scratchColor;
			}
			set
			{
				this._scratchColor = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000373 RID: 883 RVA: 0x000051F8 File Offset: 0x000045F8
		// (set) Token: 0x06000374 RID: 884 RVA: 0x00005210 File Offset: 0x00004610
		public RasterColor DustColor
		{
			get
			{
				return this._dustColor;
			}
			set
			{
				this._dustColor = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000375 RID: 885 RVA: 0x00005224 File Offset: 0x00004624
		// (set) Token: 0x06000376 RID: 886 RVA: 0x0000523C File Offset: 0x0000463C
		public RasterColor PitsColor
		{
			get
			{
				return this._pitsColor;
			}
			set
			{
				this._pitsColor = value;
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000377 RID: 887 RVA: 0x00005250 File Offset: 0x00004650
		// (set) Token: 0x06000378 RID: 888 RVA: 0x00005264 File Offset: 0x00004664
		public AgingCommandFlags Flags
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

		// Token: 0x040004E2 RID: 1250
		private int _horizontalScratchCount;

		// Token: 0x040004E3 RID: 1251
		private int _verticalScratchCount;

		// Token: 0x040004E4 RID: 1252
		private int _maximumScratchLength;

		// Token: 0x040004E5 RID: 1253
		private int _dustDensity;

		// Token: 0x040004E6 RID: 1254
		private int _pitsDensity;

		// Token: 0x040004E7 RID: 1255
		private int _maximumPitSize;

		// Token: 0x040004E8 RID: 1256
		private RasterColor _scratchColor;

		// Token: 0x040004E9 RID: 1257
		private RasterColor _dustColor;

		// Token: 0x040004EA RID: 1258
		private RasterColor _pitsColor;

		// Token: 0x040004EB RID: 1259
		private AgingCommandFlags _flags;
	}
}
