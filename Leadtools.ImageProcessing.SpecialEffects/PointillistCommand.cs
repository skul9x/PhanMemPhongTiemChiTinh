using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200024A RID: 586
	public class PointillistCommand : RasterCommand
	{
		// Token: 0x060005DB RID: 1499 RVA: 0x0000B380 File Offset: 0x0000A780
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				RasterColor fillColor = this.FillColor;
				RasterColor fillColor2 = this.FillColor;
				RasterColor fillColor3 = this.FillColor;
				uint num = (uint)((uint)fillColor2.G << 8);
				uint num2 = (uint)((int)fillColor3.B << 16 | (int)num);
				uint num3 = (uint)fillColor.R | num2;
				result = <Module>.L_PointillistBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Size, num3, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0000B2C8 File Offset: 0x0000A6C8
		public PointillistCommand(int size, RasterColor fillColor, PointillistCommandFlags flags)
		{
			this._size = size;
			this._fillColor = fillColor;
			this._flags = flags;
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0000B294 File Offset: 0x0000A694
		public PointillistCommand()
		{
			this._size = 10;
			RasterColor fillColor = new RasterColor(0, 0, 0);
			this._fillColor = fillColor;
			this._flags = (PointillistCommandFlags.BackGroundImage | PointillistCommandFlags.Point);
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0000B2F0 File Offset: 0x0000A6F0
		public override string ToString()
		{
			return "Pointillist Effect";
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x0000B304 File Offset: 0x0000A704
		// (set) Token: 0x060005E0 RID: 1504 RVA: 0x0000B318 File Offset: 0x0000A718
		public int Size
		{
			get
			{
				return this._size;
			}
			set
			{
				this._size = value;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x0000B32C File Offset: 0x0000A72C
		// (set) Token: 0x060005E2 RID: 1506 RVA: 0x0000B344 File Offset: 0x0000A744
		public RasterColor FillColor
		{
			get
			{
				return this._fillColor;
			}
			set
			{
				this._fillColor = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x0000B358 File Offset: 0x0000A758
		// (set) Token: 0x060005E4 RID: 1508 RVA: 0x0000B36C File Offset: 0x0000A76C
		public PointillistCommandFlags Flags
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

		// Token: 0x04000681 RID: 1665
		private int _size;

		// Token: 0x04000682 RID: 1666
		private RasterColor _fillColor;

		// Token: 0x04000683 RID: 1667
		private PointillistCommandFlags _flags;
	}
}
