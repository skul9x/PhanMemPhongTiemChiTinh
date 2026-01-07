using System;
using Leadtools.Internal;

namespace Leadtools.Codecs
{
	// Token: 0x02000257 RID: 599
	internal class ArrayCopier<int,unsigned\u0020int>
	{
		// Token: 0x060008F8 RID: 2296 RVA: 0x0001ED54 File Offset: 0x0001E154
		public unsafe static int[] ToManaged(uint* source, uint length)
		{
			int[] array = new int[length];
			ref int dest = (array == null) ? 0L : ref array[0];
			LtSystemExports.L_MemoryCopy(ref dest, (void*)source, (ulong)length * 4UL);
			return array;
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0001ED88 File Offset: 0x0001E188
		public unsafe static void ToUnmanaged(int[] source, string sourceName, uint* dest, uint length)
		{
			if (source == null)
			{
				throw new ArgumentNullException(sourceName);
			}
			if (source.Length > (int)length)
			{
				throw new ArgumentException(string.Format("{0} array must have a length of less than or equal to {1}", sourceName, length), sourceName);
			}
			ArrayCopier<int,unsigned\u0020int>.ToUnmanaged(source, dest, length);
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x0001EE30 File Offset: 0x0001E230
		public unsafe static void ToUnmanaged(int[] source, uint* dest, uint length)
		{
			if (source != null && source.Length > 0)
			{
				ref int int32& = ref source[0];
				try
				{
					int num = source.Length;
					uint num2 = (uint)((num < (int)length) ? num : ((int)length));
					uint* src = ref int32&;
					LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, (ulong)num2 * 4UL);
				}
				catch
				{
					throw;
				}
			}
		}
	}
}
