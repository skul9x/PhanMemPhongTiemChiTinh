using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200021F RID: 543
	public class ChangeHueCommand : RasterCommand
	{
		// Token: 0x060003CE RID: 974 RVA: 0x00005D4C File Offset: 0x0000514C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_ChangeBitmapHue((_BITMAPHANDLE*)bitmap.ToPointer(), this.Angle, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00005D1C File Offset: 0x0000511C
		public ChangeHueCommand(int angle)
		{
			this._angle = angle;
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00005D00 File Offset: 0x00005100
		public ChangeHueCommand()
		{
			this._angle = 0;
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00005CEC File Offset: 0x000050EC
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x00005CD8 File Offset: 0x000050D8
		public int Angle
		{
			get
			{
				return this._angle;
			}
			set
			{
				this._angle = value;
			}
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00005D38 File Offset: 0x00005138
		public override string ToString()
		{
			return "Change Hue";
		}

		// Token: 0x0400052F RID: 1327
		private int _angle;
	}
}
