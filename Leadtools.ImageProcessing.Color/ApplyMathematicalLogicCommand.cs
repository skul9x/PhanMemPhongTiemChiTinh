using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000211 RID: 529
	public class ApplyMathematicalLogicCommand : RasterCommand
	{
		// Token: 0x0600037A RID: 890 RVA: 0x0000544C File Offset: 0x0000484C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_ApplyMathLogicBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), this.Factor, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600037B RID: 891 RVA: 0x000053E8 File Offset: 0x000047E8
		// (set) Token: 0x0600037C RID: 892 RVA: 0x000053FC File Offset: 0x000047FC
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

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00005410 File Offset: 0x00004810
		// (set) Token: 0x0600037E RID: 894 RVA: 0x00005424 File Offset: 0x00004824
		public ApplyMathematicalLogicCommandFlags Flags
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

		// Token: 0x0600037F RID: 895 RVA: 0x000053C4 File Offset: 0x000047C4
		public ApplyMathematicalLogicCommand(int factor, ApplyMathematicalLogicCommandFlags flags)
		{
			this._factor = factor;
			this._flags = flags;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x000053A0 File Offset: 0x000047A0
		public ApplyMathematicalLogicCommand()
		{
			this._factor = 0;
			this._flags = ApplyMathematicalLogicCommandFlags.ResultDoNothing;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00005438 File Offset: 0x00004838
		public override string ToString()
		{
			return "Apply Mathematical Logic";
		}

		// Token: 0x040004E3 RID: 1251
		private int _factor;

		// Token: 0x040004E4 RID: 1252
		private ApplyMathematicalLogicCommandFlags _flags;
	}
}
