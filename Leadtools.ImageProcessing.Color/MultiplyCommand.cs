using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000253 RID: 595
	public class MultiplyCommand : RasterCommand
	{
		// Token: 0x0600050E RID: 1294 RVA: 0x00009BA4 File Offset: 0x00008FA4
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_MultiplyBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Factor, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x00009B7C File Offset: 0x00008F7C
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x00009B68 File Offset: 0x00008F68
		public int Factor
		{
			get
			{
				return this._factor;
			}
			set
			{
				this._factor = value;
			}
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00009B4C File Offset: 0x00008F4C
		public MultiplyCommand(int factor)
		{
			this._factor = factor;
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00009B2C File Offset: 0x00008F2C
		public MultiplyCommand()
		{
			this._factor = 200;
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00009B90 File Offset: 0x00008F90
		public override string ToString()
		{
			return "Multiply";
		}

		// Token: 0x040005D7 RID: 1495
		private int _factor;
	}
}
