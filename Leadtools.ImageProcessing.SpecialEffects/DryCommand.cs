using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000222 RID: 546
	public class DryCommand : RasterCommand
	{
		// Token: 0x06000462 RID: 1122 RVA: 0x000076EC File Offset: 0x00006AEC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_DryBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Dimension, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00007694 File Offset: 0x00006A94
		public DryCommand(int dimension)
		{
			this._dimension = dimension;
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00007678 File Offset: 0x00006A78
		public DryCommand()
		{
			this._dimension = 0;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x000076B0 File Offset: 0x00006AB0
		public override string ToString()
		{
			return "Dry";
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x000076C4 File Offset: 0x00006AC4
		// (set) Token: 0x06000467 RID: 1127 RVA: 0x000076D8 File Offset: 0x00006AD8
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

		// Token: 0x0400058B RID: 1419
		private int _dimension;
	}
}
