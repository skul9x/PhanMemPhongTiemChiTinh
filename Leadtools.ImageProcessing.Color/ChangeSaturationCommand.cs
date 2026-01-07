using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000225 RID: 549
	public class ChangeSaturationCommand : RasterCommand
	{
		// Token: 0x060003F9 RID: 1017 RVA: 0x0000645C File Offset: 0x0000585C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_ChangeBitmapSaturation((_BITMAPHANDLE*)bitmap.ToPointer(), this.Change, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000642C File Offset: 0x0000582C
		public ChangeSaturationCommand(int change)
		{
			this._change = change;
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00006410 File Offset: 0x00005810
		public ChangeSaturationCommand()
		{
			this._change = 0;
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x000063FC File Offset: 0x000057FC
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x000063E8 File Offset: 0x000057E8
		public int Change
		{
			get
			{
				return this._change;
			}
			set
			{
				this._change = value;
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00006448 File Offset: 0x00005848
		public override string ToString()
		{
			return "Change Saturation";
		}

		// Token: 0x0400053C RID: 1340
		private int _change;
	}
}
