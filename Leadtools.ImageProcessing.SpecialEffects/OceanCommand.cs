using System;
using System.Runtime.InteropServices;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200023D RID: 573
	public class OceanCommand : RasterCommand
	{
		// Token: 0x0600054F RID: 1359 RVA: 0x00009F20 File Offset: 0x00009320
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_OceanBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Amplitude, (uint)this.Frequency, this.LowerTransparency ? 1 : 0, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00009E6C File Offset: 0x0000926C
		public OceanCommand(int amplitude, int frequency, [MarshalAs(UnmanagedType.U1)] bool lowerTransparency)
		{
			this._amplitude = amplitude;
			this._frequency = frequency;
			this._lowerTransparency = lowerTransparency;
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00009E40 File Offset: 0x00009240
		public OceanCommand()
		{
			this._amplitude = 30;
			this._frequency = 20;
			this._lowerTransparency = false;
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00009E94 File Offset: 0x00009294
		public override string ToString()
		{
			return "Ocean";
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x00009EA8 File Offset: 0x000092A8
		// (set) Token: 0x06000554 RID: 1364 RVA: 0x00009EBC File Offset: 0x000092BC
		public int Amplitude
		{
			get
			{
				return this._amplitude;
			}
			set
			{
				this._amplitude = value;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x00009ED0 File Offset: 0x000092D0
		// (set) Token: 0x06000556 RID: 1366 RVA: 0x00009EE4 File Offset: 0x000092E4
		public int Frequency
		{
			get
			{
				return this._frequency;
			}
			set
			{
				this._frequency = value;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x00009EF8 File Offset: 0x000092F8
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x00009F0C File Offset: 0x0000930C
		public bool LowerTransparency
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._lowerTransparency;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._lowerTransparency = value;
			}
		}

		// Token: 0x04000621 RID: 1569
		private int _amplitude;

		// Token: 0x04000622 RID: 1570
		private int _frequency;

		// Token: 0x04000623 RID: 1571
		private bool _lowerTransparency;
	}
}
