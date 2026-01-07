using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200024C RID: 588
	public class PolarCommand : RasterCommand
	{
		// Token: 0x060005E5 RID: 1509 RVA: 0x0000B4C0 File Offset: 0x0000A8C0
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
				result = <Module>.L_PolarBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), num3, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0000B434 File Offset: 0x0000A834
		public PolarCommand(RasterColor fillColor, PolarCommandFlags flags)
		{
			this._flags = flags;
			this._fillColor = fillColor;
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0000B408 File Offset: 0x0000A808
		public PolarCommand()
		{
			this._flags = PolarCommandFlags.CartToPolar;
			RasterColor fillColor = new RasterColor(0, 0, 0);
			this._fillColor = fillColor;
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0000B458 File Offset: 0x0000A858
		public override string ToString()
		{
			return "Polar";
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x0000B46C File Offset: 0x0000A86C
		// (set) Token: 0x060005EA RID: 1514 RVA: 0x0000B484 File Offset: 0x0000A884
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

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x0000B498 File Offset: 0x0000A898
		// (set) Token: 0x060005EC RID: 1516 RVA: 0x0000B4AC File Offset: 0x0000A8AC
		public PolarCommandFlags Flags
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

		// Token: 0x0400068A RID: 1674
		private PolarCommandFlags _flags;

		// Token: 0x0400068B RID: 1675
		private RasterColor _fillColor;
	}
}
