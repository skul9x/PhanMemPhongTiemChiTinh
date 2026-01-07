using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000251 RID: 593
	public class MathematicalFunctionCommand : RasterCommand
	{
		// Token: 0x06000506 RID: 1286 RVA: 0x00009ADC File Offset: 0x00008EDC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_MathFunctionBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Type, (uint)this.Factor, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00009A54 File Offset: 0x00008E54
		public MathematicalFunctionCommand(MathematicalFunctionCommandType type, int factor)
		{
			this._type = type;
			this._factor = factor;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00009A30 File Offset: 0x00008E30
		public MathematicalFunctionCommand()
		{
			this._type = MathematicalFunctionCommandType.Cosine;
			this._factor = 1;
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00009A78 File Offset: 0x00008E78
		public override string ToString()
		{
			return "Mathematical Function";
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x00009A8C File Offset: 0x00008E8C
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x00009AA0 File Offset: 0x00008EA0
		public MathematicalFunctionCommandType Type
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

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x00009AB4 File Offset: 0x00008EB4
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x00009AC8 File Offset: 0x00008EC8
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

		// Token: 0x040005CF RID: 1487
		private MathematicalFunctionCommandType _type;

		// Token: 0x040005D0 RID: 1488
		private int _factor;
	}
}
