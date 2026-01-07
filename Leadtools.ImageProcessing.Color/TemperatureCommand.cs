using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000265 RID: 613
	public class TemperatureCommand : RasterCommand
	{
		// Token: 0x0600056E RID: 1390 RVA: 0x0000A9EC File Offset: 0x00009DEC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_TemperatureBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), this.Factor, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0000A9BC File Offset: 0x00009DBC
		public TemperatureCommand(int factor)
		{
			this._factor = factor;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0000A9A0 File Offset: 0x00009DA0
		public TemperatureCommand()
		{
			this._factor = 0;
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x0000A98C File Offset: 0x00009D8C
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x0000A978 File Offset: 0x00009D78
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

		// Token: 0x06000573 RID: 1395 RVA: 0x0000A9D8 File Offset: 0x00009DD8
		public override string ToString()
		{
			return "Temperature";
		}

		// Token: 0x04000617 RID: 1559
		private int _factor;
	}
}
