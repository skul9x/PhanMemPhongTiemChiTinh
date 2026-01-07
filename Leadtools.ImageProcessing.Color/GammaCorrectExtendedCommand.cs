using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200023E RID: 574
	public class GammaCorrectExtendedCommand : RasterCommand
	{
		// Token: 0x06000492 RID: 1170 RVA: 0x00008498 File Offset: 0x00007898
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_GammaCorrectBitmapExt((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Gamma, (uint)this.Type);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00008410 File Offset: 0x00007810
		public GammaCorrectExtendedCommand(int gamma, GammaCorrectExtendedCommandType type)
		{
			this._gamma = gamma;
			this._type = type;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x000083E8 File Offset: 0x000077E8
		public GammaCorrectExtendedCommand()
		{
			this._gamma = 250;
			this._type = GammaCorrectExtendedCommandType.YuvSpace;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00008434 File Offset: 0x00007834
		public override string ToString()
		{
			return "Gamma Correct Extended";
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x00008448 File Offset: 0x00007848
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x0000845C File Offset: 0x0000785C
		public int Gamma
		{
			get
			{
				return this._gamma;
			}
			set
			{
				this._gamma = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00008470 File Offset: 0x00007870
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x00008484 File Offset: 0x00007884
		public GammaCorrectExtendedCommandType Type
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

		// Token: 0x0400058E RID: 1422
		private int _gamma;

		// Token: 0x0400058F RID: 1423
		private GammaCorrectExtendedCommandType _type;
	}
}
