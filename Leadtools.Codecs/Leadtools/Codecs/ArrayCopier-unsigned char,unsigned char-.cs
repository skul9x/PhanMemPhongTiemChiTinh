using System;
using Leadtools.Internal;

namespace Leadtools.Codecs
{
	// Token: 0x0200025F RID: 607
	internal class ArrayCopier<unsigned\u0020char,unsigned\u0020char>
	{
		// Token: 0x0600095F RID: 2399 RVA: 0x0001EDC4 File Offset: 0x0001E1C4
		public unsafe static byte[] ToManaged(byte* source, uint length)
		{
			byte[] array = new byte[length];
			ref byte dest = (array == null) ? 0L : ref array[0];
			LtSystemExports.L_MemoryCopy(ref dest, (void*)source, (ulong)length);
			return array;
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x0001EDF4 File Offset: 0x0001E1F4
		public unsafe static void ToUnmanaged(byte[] source, string sourceName, byte* dest, uint length)
		{
			if (source == null)
			{
				throw new ArgumentNullException(sourceName);
			}
			if (source.Length > (int)length)
			{
				throw new ArgumentException(string.Format("{0} array must have a length of less than or equal to {1}", sourceName, length), sourceName);
			}
			ArrayCopier<unsigned\u0020char,unsigned\u0020char>.ToUnmanaged(source, dest, length);
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x0001EE90 File Offset: 0x0001E290
		public unsafe static void ToUnmanaged(byte[] source, byte* dest, uint length)
		{
			if (source != null && source.Length > 0)
			{
				ref byte byte& = ref source[0];
				try
				{
					int num = source.Length;
					uint num2 = (uint)((num < (int)length) ? num : ((int)length));
					byte* src = ref byte&;
					LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, (ulong)num2);
				}
				catch
				{
					throw;
				}
			}
		}
	}
}
