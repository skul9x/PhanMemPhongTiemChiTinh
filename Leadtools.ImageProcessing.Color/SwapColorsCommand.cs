using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000263 RID: 611
	public class SwapColorsCommand : RasterCommand
	{
		// Token: 0x06000568 RID: 1384 RVA: 0x0000A930 File Offset: 0x00009D30
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_SwapColors((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Type);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x0000A908 File Offset: 0x00009D08
		// (set) Token: 0x0600056A RID: 1386 RVA: 0x0000A8F4 File Offset: 0x00009CF4
		public SwapColorsCommandType Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0000A8D8 File Offset: 0x00009CD8
		public SwapColorsCommand(SwapColorsCommandType type)
		{
			this._type = type;
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0000A8BC File Offset: 0x00009CBC
		public SwapColorsCommand()
		{
			this._type = SwapColorsCommandType.RedGreen;
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0000A91C File Offset: 0x00009D1C
		public override string ToString()
		{
			return "Swap Colors";
		}

		// Token: 0x04000610 RID: 1552
		private SwapColorsCommandType _type;
	}
}
