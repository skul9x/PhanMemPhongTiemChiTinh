using System;
using System.Runtime.InteropServices;
using System.Threading;
using <CppImplementationDetails>;

namespace Leadtools.Internal
{
	// Token: 0x02000337 RID: 823
	internal static class ThreadTools
	{
		// Token: 0x06000D7F RID: 3455 RVA: 0x0001FB2C File Offset: 0x0001EF2C
		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe static bool WaitAll(IntPtr handles, int count, int timeOut)
		{
			if (count < 1)
			{
				return true;
			}
			uint num = count;
			void** ptr = (void**)handles.ToPointer();
			uint num2;
			for (;;)
			{
				num2 = <Module>.MsgWaitForMultipleObjects(count, (void**)ptr, 0, timeOut, 1279);
				if (num2 == count)
				{
					tagMSG tagMSG;
					if (<Module>.PeekMessageW(&tagMSG, null, 0U, 0U, 3U) != null)
					{
						do
						{
							<Module>.TranslateMessage((tagMSG*)(&tagMSG));
							<Module>.DispatchMessageW((tagMSG*)(&tagMSG));
						}
						while (<Module>.PeekMessageW(&tagMSG, null, 0U, 0U, 3U) != null);
					}
				}
				else if (num2 < count)
				{
					num += -1;
					if (num == null)
					{
						break;
					}
				}
				else if (128 <= num2 && num2 < count + 128)
				{
					num += -1;
					if (num == null)
					{
						break;
					}
				}
				else
				{
					if (num2 != 258)
					{
						break;
					}
					if (timeOut == 0)
					{
						goto IL_BB;
					}
					tagMSG tagMSG2;
					if (<Module>.PeekMessageW(&tagMSG2, null, 0U, 0U, 3U) != null)
					{
						do
						{
							<Module>.TranslateMessage((tagMSG*)(&tagMSG2));
							<Module>.DispatchMessageW((tagMSG*)(&tagMSG2));
						}
						while (<Module>.PeekMessageW(&tagMSG2, null, 0U, 0U, 3U) != null);
					}
				}
			}
			int num3;
			if (num2 == null)
			{
				num3 = 0;
				goto IL_C1;
			}
			IL_BB:
			num3 = 1;
			IL_C1:
			return (byte)num3 != 0;
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x0001FA3C File Offset: 0x0001EE3C
		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe static bool WaitAll(WaitHandle[] events, int count, int timeOut)
		{
			if (count < 1)
			{
				return true;
			}
			void** ptr2;
			if (count <= 8)
			{
				int num = 0;
				$ArrayType$$$BY07PEAX $ArrayType$$$BY07PEAX;
				if (0 < count)
				{
					void** ptr = (void**)(&$ArrayType$$$BY07PEAX);
					do
					{
						*(long*)ptr = events[num].SafeWaitHandle.DangerousGetHandle().ToPointer();
						num++;
						ptr += 8L / (long)sizeof(void*);
					}
					while (num < count);
				}
				ptr2 = (void**)(&$ArrayType$$$BY07PEAX);
			}
			else
			{
				ulong num2 = (ulong)((long)count);
				void** ptr3 = <Module>.new[]((num2 > 2305843009213693951UL) ? ulong.MaxValue : (num2 * 8UL), ref <Module>.std.nothrow);
				if (ptr3 != null)
				{
					<Module>.L_ResourceAdd((RESOURCE_TYPE)5, (void*)ptr3, 26, (char*)(&<Module>.??_C@_1DC@HBBCCBIL@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAT?$AAh?$AAr?$AAe?$AAa?$AAd?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				}
				ptr2 = ptr3;
				int num3 = 0;
				if (0 < count)
				{
					void** ptr4 = ptr3;
					do
					{
						*(long*)ptr4 = events[num3].SafeWaitHandle.DangerousGetHandle().ToPointer();
						num3++;
						ptr4 += 8L / (long)sizeof(void*);
					}
					while (num3 < count);
				}
			}
			IntPtr handles = new IntPtr((void*)ptr2);
			bool result = ThreadTools.WaitAll(handles, count, timeOut);
			if (count > 8)
			{
				if (ptr2 != null)
				{
					<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr2, 34, (char*)(&<Module>.??_C@_1DC@HBBCCBIL@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAT?$AAh?$AAr?$AAe?$AAa?$AAd?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				}
				<Module>.delete[]((void*)ptr2);
			}
			return result;
		}
	}
}
