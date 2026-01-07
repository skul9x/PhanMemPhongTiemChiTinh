using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Leadtools.Internal
{
	// Token: 0x0200032F RID: 815
	internal class RasterStreamRedirects
	{
		// Token: 0x06000D6B RID: 3435 RVA: 0x0001F410 File Offset: 0x0001E810
		public RasterStreamRedirects()
		{
			this.a = null;
			this.a = 0L;
			this.a = null;
			this.a = 0L;
			this.a = 0L;
			this.b = 0L;
			this.a = 0L;
			this.a = 0L;
			this.a = false;
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x0001F468 File Offset: 0x0001E868
		public unsafe void Start(Stream stream, void* thunk, [MarshalAs(UnmanagedType.U1)] bool useFilterIO)
		{
			if (this.a != null)
			{
				throw new InvalidOperationException("Already redirecting");
			}
			method l_HFILE__*_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(System.Char*,System.Int32,System.Int32,System.Void*) = 0L;
			method system.UInt32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Byte*,System.UInt32,System.Void*) = 0L;
			method system.UInt32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Byte*,System.UInt32,System.Void*)2 = 0L;
			method system.Int64_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Int64,System.Int32,System.Void*) = 0L;
			method system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Void*) = 0L;
			if (useFilterIO)
			{
				<Module>.L_FilterIO(&l_HFILE__*_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(System.Char*,System.Int32,System.Int32,System.Void*), &system.UInt32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Byte*,System.UInt32,System.Void*), &system.UInt32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Byte*,System.UInt32,System.Void*)2, &system.Int64_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Int64,System.Int32,System.Void*), &system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Void*), null, null, null, null, null);
			}
			this.a = l_HFILE__*_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(System.Char*,System.Int32,System.Int32,System.Void*);
			this.a = system.UInt32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Byte*,System.UInt32,System.Void*);
			this.b = system.UInt32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Byte*,System.UInt32,System.Void*)2;
			this.a = system.Int64_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Int64,System.Int32,System.Void*);
			this.a = system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Void*);
			<Module>.L_RedirectIO(<Module>.__unep@?Open@RasterStreamRedirectThunk@LM_Namespace@@$$FSAPEAUL_HFILE__@@PEA_WHHPEAX@Z, <Module>.__unep@?Read@RasterStreamRedirectThunk@LM_Namespace@@$$FSAIPEAUL_HFILE__@@PEAEIPEAX@Z, <Module>.__unep@?Write@RasterStreamRedirectThunk@LM_Namespace@@$$FSAIPEAUL_HFILE__@@PEAEIPEAX@Z, <Module>.__unep@?Seek@RasterStreamRedirectThunk@LM_Namespace@@$$FSA_JPEAUL_HFILE__@@_JHPEAX@Z, <Module>.__unep@?Close@RasterStreamRedirectThunk@LM_Namespace@@$$FSAHPEAUL_HFILE__@@PEAX@Z, thunk);
			this.a = stream;
			this.a = stream.Position;
			this.a = new byte[4096];
			this.a = false;
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0001F524 File Offset: 0x0001E924
		public unsafe void Start(Stream stream, void* thunk)
		{
			this.Start(stream, thunk, false);
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x0001F570 File Offset: 0x0001E970
		public void Stop([MarshalAs(UnmanagedType.U1)] bool resetPosition)
		{
			<Module>.L_RedirectIO(0L, 0L, 0L, 0L, 0L, null);
			Stream stream = this.a;
			if (stream != null)
			{
				if (resetPosition)
				{
					stream.Position = this.a;
				}
				this.a = null;
			}
			this.a = false;
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x0001F53C File Offset: 0x0001E93C
		public void Stop()
		{
			<Module>.L_RedirectIO(0L, 0L, 0L, 0L, 0L, null);
			if (this.a != null)
			{
				this.a = null;
			}
			this.a = false;
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x0001F5B8 File Offset: 0x0001E9B8
		private void a(uint A_1)
		{
			byte[] array = this.a;
			if (array == null || (array.Length < (int)A_1 && A_1 > 0U))
			{
				this.a = new byte[A_1];
			}
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0001F5E4 File Offset: 0x0001E9E4
		public unsafe L_HFILE__* Open(char* pFile, int nMode, int nShare, void* pUserData)
		{
			if (this.a)
			{
				method l_HFILE__*_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(System.Char*,System.Int32,System.Int32,System.Void*) = this.a;
				if (l_HFILE__*_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(System.Char*,System.Int32,System.Int32,System.Void*) != null)
				{
					return calli(L_HFILE__* modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.Char*,System.Int32,System.Int32,System.Void*), pFile, nMode, nShare, pUserData, l_HFILE__*_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(System.Char*,System.Int32,System.Int32,System.Void*));
				}
			}
			this.a = true;
			this.a.Position = this.a;
			return 1515870810L;
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x0001F630 File Offset: 0x0001EA30
		public unsafe uint Read(L_HFILE__* nFd, byte* pBuf, uint uCount, void* pUserData)
		{
			long num = (long)stackalloc byte[<Module>.__CxxQueryExceptionSize()];
			if (nFd != 1515870810L)
			{
				method system.UInt32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Byte*,System.UInt32,System.Void*) = this.a;
				if (system.UInt32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Byte*,System.UInt32,System.Void*) != null)
				{
					return calli(System.UInt32 modopt(System.Runtime.CompilerServices.CallConvCdecl)(L_HFILE__*,System.Byte*,System.UInt32,System.Void*), nFd, pBuf, uCount, pUserData, system.UInt32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Byte*,System.UInt32,System.Void*));
				}
			}
			if (uCount == 0U)
			{
				return 0U;
			}
			byte[] array = this.a;
			if (array == null || (array.Length < (int)uCount && uCount > 0U))
			{
				this.a = new byte[uCount];
			}
			uint num2;
			uint exceptionCode;
			try
			{
				num2 = (uint)this.a.Read(this.a, 0, (int)uCount);
			}
			catch when (delegate
			{
				// Failed to create a 'catch-when' expression
				exceptionCode = (uint)Marshal.GetExceptionCode();
				endfilter(<Module>.__CxxExceptionFilter(Marshal.GetExceptionPointers(), null, 0, null) != null);
			})
			{
				uint num3 = 0U;
				<Module>.__CxxRegisterExceptionObject(Marshal.GetExceptionPointers(), num);
				try
				{
					try
					{
						num2 = 0U;
						goto IL_B7;
					}
					catch when (delegate
					{
						// Failed to create a 'catch-when' expression
						num3 = <Module>.__CxxDetectRethrow(Marshal.GetExceptionPointers());
						endfilter(num3 != 0U);
					})
					{
					}
					if (num3 != 0U)
					{
						throw;
					}
				}
				finally
				{
					<Module>.__CxxUnregisterExceptionObject(num, (int)num3);
				}
			}
			IL_B7:
			if (num2 > 0U)
			{
				array = this.a;
				ref byte byte& = (array == null) ? 0L : ref array[0];
				try
				{
					byte* ptr = ref byte&;
					<Module>.L_MemoryCopy((void*)pBuf, (void*)ptr, (ulong)num2);
				}
				catch
				{
					throw;
				}
			}
			return num2;
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x0001F78C File Offset: 0x0001EB8C
		public unsafe uint Write(L_HFILE__* nFd, byte* pBuf, uint uCount, void* pUserData)
		{
			if (nFd != 1515870810L)
			{
				method system.UInt32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Byte*,System.UInt32,System.Void*) = this.b;
				if (system.UInt32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Byte*,System.UInt32,System.Void*) != null)
				{
					return calli(System.UInt32 modopt(System.Runtime.CompilerServices.CallConvCdecl)(L_HFILE__*,System.Byte*,System.UInt32,System.Void*), nFd, pBuf, uCount, pUserData, system.UInt32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Byte*,System.UInt32,System.Void*));
				}
			}
			if (uCount == 0U)
			{
				return 0U;
			}
			byte[] array = this.a;
			if (array == null || (array.Length < (int)uCount && uCount > 0U))
			{
				this.a = new byte[uCount];
			}
			array = this.a;
			ref byte byte& = (array == null) ? 0L : ref array[0];
			<Module>.L_MemoryCopy(ref byte&, (void*)pBuf, (ulong)uCount);
			this.a.Write(this.a, 0, (int)uCount);
			return uCount;
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x0001F810 File Offset: 0x0001EC10
		public unsafe long Seek(L_HFILE__* nFd, long nPos, int nOrigin, void* pUserData)
		{
			if (nFd != 1515870810L)
			{
				method system.Int64_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Int64,System.Int32,System.Void*) = this.a;
				if (system.Int64_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Int64,System.Int32,System.Void*) != null)
				{
					return calli(System.Int64 modopt(System.Runtime.CompilerServices.CallConvCdecl)(L_HFILE__*,System.Int64,System.Int32,System.Void*), nFd, nPos, nOrigin, pUserData, system.Int64_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Int64,System.Int32,System.Void*));
				}
			}
			SeekOrigin origin;
			long num;
			if (nOrigin != 1)
			{
				if (nOrigin != 2)
				{
					origin = SeekOrigin.Begin;
					num = this.a + nPos;
				}
				else
				{
					origin = SeekOrigin.End;
					num = nPos;
				}
			}
			else
			{
				origin = SeekOrigin.Current;
				num = nPos;
			}
			num = this.a.Seek(num, origin);
			return num - this.a;
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x0001F874 File Offset: 0x0001EC74
		public unsafe int Close(L_HFILE__* nFd, void* pUserData)
		{
			if (nFd != 1515870810L)
			{
				method system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Void*) = this.a;
				if (system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Void*) != null)
				{
					return calli(System.Int32 modopt(System.Runtime.CompilerServices.CallConvCdecl)(L_HFILE__*,System.Void*), nFd, pUserData, system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(L_HFILE__*,System.Void*));
				}
			}
			this.a = false;
			return 1;
		}

		// Token: 0x04000B89 RID: 2953
		private Stream a;

		// Token: 0x04000B8A RID: 2954
		private long a;

		// Token: 0x04000B8B RID: 2955
		private byte[] a;

		// Token: 0x04000B8C RID: 2956
		private method a;

		// Token: 0x04000B8D RID: 2957
		private method a;

		// Token: 0x04000B8E RID: 2958
		private method b;

		// Token: 0x04000B8F RID: 2959
		private method a;

		// Token: 0x04000B90 RID: 2960
		private method a;

		// Token: 0x04000B91 RID: 2961
		private bool a;
	}
}
