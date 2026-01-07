using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200023C RID: 572
	public class DynamicBinaryCommand : RasterCommand
	{
		// Token: 0x06000484 RID: 1156 RVA: 0x000082CC File Offset: 0x000076CC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_DynamicBinaryBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Dimension, (uint)this.LocalContrast, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00008244 File Offset: 0x00007644
		public DynamicBinaryCommand(int dimension, int localContrast)
		{
			this._dimension = dimension;
			this._localContrast = localContrast;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00008220 File Offset: 0x00007620
		public DynamicBinaryCommand()
		{
			this._dimension = 9;
			this._localContrast = 15;
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00008268 File Offset: 0x00007668
		public override string ToString()
		{
			return "Dynamic Binary";
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x0000827C File Offset: 0x0000767C
		// (set) Token: 0x06000489 RID: 1161 RVA: 0x000082A4 File Offset: 0x000076A4
		public int Dimension
		{
			get
			{
				return this._dimension;
			}
			set
			{
				this._dimension = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x00008290 File Offset: 0x00007690
		// (set) Token: 0x0600048B RID: 1163 RVA: 0x000082B8 File Offset: 0x000076B8
		public int LocalContrast
		{
			get
			{
				return this._localContrast;
			}
			set
			{
				this._localContrast = value;
			}
		}

		// Token: 0x0400058B RID: 1419
		private int _dimension;

		// Token: 0x0400058C RID: 1420
		private int _localContrast;
	}
}
