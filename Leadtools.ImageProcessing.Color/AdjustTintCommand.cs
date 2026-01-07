using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000210 RID: 528
	public class AdjustTintCommand : RasterCommand
	{
		// Token: 0x06000372 RID: 882 RVA: 0x00005350 File Offset: 0x00004750
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_AdjustBitmapTint((_BITMAPHANDLE*)bitmap.ToPointer(), this.AngleA, this.AngleB, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000373 RID: 883 RVA: 0x000052C8 File Offset: 0x000046C8
		public AdjustTintCommand(int angleA, int angleB)
		{
			this._angleA = angleA;
			this._angleB = angleB;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x000052A4 File Offset: 0x000046A4
		public AdjustTintCommand()
		{
			this._angleA = 0;
			this._angleB = 0;
		}

		// Token: 0x06000375 RID: 885 RVA: 0x000052EC File Offset: 0x000046EC
		public override string ToString()
		{
			return "Adjust Tint";
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00005300 File Offset: 0x00004700
		// (set) Token: 0x06000377 RID: 887 RVA: 0x00005314 File Offset: 0x00004714
		public int AngleA
		{
			get
			{
				return this._angleA;
			}
			set
			{
				this._angleA = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000378 RID: 888 RVA: 0x00005328 File Offset: 0x00004728
		// (set) Token: 0x06000379 RID: 889 RVA: 0x0000533C File Offset: 0x0000473C
		public int AngleB
		{
			get
			{
				return this._angleB;
			}
			set
			{
				this._angleB = value;
			}
		}

		// Token: 0x040004E1 RID: 1249
		private int _angleA;

		// Token: 0x040004E2 RID: 1250
		private int _angleB;
	}
}
