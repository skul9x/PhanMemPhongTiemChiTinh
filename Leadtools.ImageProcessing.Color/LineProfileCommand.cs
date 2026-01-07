using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200024F RID: 591
	public class LineProfileCommand : RasterCommand
	{
		// Token: 0x060004EB RID: 1259 RVA: 0x000095F4 File Offset: 0x000089F4
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				tagPOINT x = this.FirstPoint.X;
				LeadPoint firstPoint = this.FirstPoint;
				*(ref x + 4) = firstPoint.Y;
				tagPOINT x2 = this.SecondPoint.X;
				LeadPoint secondPoint = this.SecondPoint;
				*(ref x2 + 4) = secondPoint.Y;
				int* ptr = null;
				int* ptr2 = null;
				int* ptr3 = null;
				int num = <Module>.L_LineProfile((_BITMAPHANDLE*)bitmap.ToPointer(), x, x2, &ptr, &ptr2, &ptr3, 0U);
				if (num == 1)
				{
					int num2 = (x2 < x) ? x2 : x;
					int num3 = (x2 > x) ? x2 : x;
					int num4 = (*(ref x2 + 4) < *(ref x + 4)) ? (*(ref x2 + 4)) : (*(ref x + 4));
					int num5 = (*(ref x2 + 4) > *(ref x + 4)) ? (*(ref x2 + 4)) : (*(ref x + 4));
					int num6 = num5 - num4;
					int num7 = num3 - num2;
					int num8;
					if (num7 > num6)
					{
						num8 = num7 + 1;
					}
					else
					{
						num8 = num6 + 1;
					}
					int[] array = new int[num8];
					this._redBuffer = array;
					this._greenBuffer = new int[num8];
					this._blueBuffer = new int[num8];
					ref int dest = (array == null) ? 0L : ref array[0];
					try
					{
						ulong count = (ulong)((long)num8 * 4L);
						<Module>.LT_Namespace.L_CopyMemory<int,int>(ref dest, (int*)ptr, count);
						int[] greenBuffer = this._greenBuffer;
						ref int dest2 = (greenBuffer == null) ? 0L : ref greenBuffer[0];
						try
						{
							<Module>.LT_Namespace.L_CopyMemory<int,int>(ref dest2, (int*)ptr2, count);
							int[] blueBuffer = this._blueBuffer;
							ref int dest3 = (blueBuffer == null) ? 0L : ref blueBuffer[0];
							try
							{
								<Module>.LT_Namespace.L_CopyMemory<int,int>(ref dest3, (int*)ptr3, count);
							}
							catch
							{
								throw;
							}
						}
						catch
						{
							throw;
						}
					}
					catch
					{
						throw;
					}
				}
				if (ptr != null)
				{
					<Module>.Leadtools.ImageProcessing.Color.?A0x419c7bbb.MyGlobalFreePtr((void*)ptr);
				}
				if (ptr2 != null)
				{
					<Module>.Leadtools.ImageProcessing.Color.?A0x419c7bbb.MyGlobalFreePtr((void*)ptr2);
				}
				if (ptr3 != null)
				{
					<Module>.Leadtools.ImageProcessing.Color.?A0x419c7bbb.MyGlobalFreePtr((void*)ptr3);
				}
				result = num;
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x00009550 File Offset: 0x00008950
		// (set) Token: 0x060004ED RID: 1261 RVA: 0x00009528 File Offset: 0x00008928
		public LeadPoint FirstPoint
		{
			get
			{
				return this._firstPoint;
			}
			set
			{
				this._firstPoint = value;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x00009568 File Offset: 0x00008968
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x0000953C File Offset: 0x0000893C
		public LeadPoint SecondPoint
		{
			get
			{
				return this._secondPoint;
			}
			set
			{
				this._secondPoint = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00009580 File Offset: 0x00008980
		public int[] RedBuffer
		{
			get
			{
				return this._redBuffer;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x00009594 File Offset: 0x00008994
		public int[] GreenBuffer
		{
			get
			{
				return this._greenBuffer;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x000095A8 File Offset: 0x000089A8
		public int[] BlueBuffer
		{
			get
			{
				return this._blueBuffer;
			}
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00009504 File Offset: 0x00008904
		public LineProfileCommand(LeadPoint firstPoint, LeadPoint secondPoint)
		{
			this._firstPoint = firstPoint;
			this._secondPoint = secondPoint;
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x000094D4 File Offset: 0x000088D4
		public LineProfileCommand()
		{
			LeadPoint empty = LeadPoint.Empty;
			this._firstPoint = empty;
			LeadPoint empty2 = LeadPoint.Empty;
			this._secondPoint = empty2;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x000095BC File Offset: 0x000089BC
		public override string ToString()
		{
			return "Line Profile";
		}

		// Token: 0x040005C4 RID: 1476
		private LeadPoint _firstPoint;

		// Token: 0x040005C5 RID: 1477
		private LeadPoint _secondPoint;

		// Token: 0x040005C6 RID: 1478
		private int[] _redBuffer;

		// Token: 0x040005C7 RID: 1479
		private int[] _greenBuffer;

		// Token: 0x040005C8 RID: 1480
		private int[] _blueBuffer;
	}
}
