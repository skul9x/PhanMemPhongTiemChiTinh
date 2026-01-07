using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using <CppImplementationDetails>;
using <CrtImplementationDetails>;
using Leadtools.Internal;
using std;

// Token: 0x02000001 RID: 1
internal class <Module>
{
	// Token: 0x06000001 RID: 1 RVA: 0x00063EFC File Offset: 0x000632FC
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInDllMain()
	{
		return (<Module>.__native_dllmain_reason != uint.MaxValue) ? 1 : 0;
	}

	// Token: 0x06000002 RID: 2 RVA: 0x00063F18 File Offset: 0x00063318
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInProcessAttach()
	{
		return (<Module>.__native_dllmain_reason == 1U) ? 1 : 0;
	}

	// Token: 0x06000003 RID: 3 RVA: 0x00063F30 File Offset: 0x00063330
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInProcessDetach()
	{
		return (<Module>.__native_dllmain_reason == 0U) ? 1 : 0;
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00063F48 File Offset: 0x00063348
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInVcclrit()
	{
		return (<Module>.__native_vcclrit_reason != uint.MaxValue) ? 1 : 0;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x00063F64 File Offset: 0x00063364
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsSafeForManagedCode()
	{
		if (((<Module>.__native_dllmain_reason != 4294967295U) ? 1 : 0) == 0)
		{
			return 1;
		}
		if (((<Module>.__native_vcclrit_reason != 4294967295U) ? 1 : 0) != 0)
		{
			return 1;
		}
		int num;
		if (((<Module>.__native_dllmain_reason == 1U) ? 1 : 0) == 0 && ((<Module>.__native_dllmain_reason == 0U) ? 1 : 0) == 0)
		{
			num = 1;
		}
		else
		{
			num = 0;
		}
		return (byte)num;
	}

	// Token: 0x06000006 RID: 6 RVA: 0x00063FCC File Offset: 0x000633CC
	internal unsafe static int <CrtImplementationDetails>.DefaultDomain.DoNothing(void* cookie)
	{
		GC.KeepAlive(int.MaxValue);
		return 0;
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00063FEC File Offset: 0x000633EC
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool <CrtImplementationDetails>.DefaultDomain.HasPerProcess()
	{
		if (<Module>.?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A == (TriBool.State)2)
		{
			void** ptr = (void**)(&<Module>.?A0xf0db7bd7.__xc_mp_a);
			if (ref <Module>.?A0xf0db7bd7.__xc_mp_a < ref <Module>.?A0xf0db7bd7.__xc_mp_z)
			{
				while (*(long*)ptr == 0L)
				{
					ptr += 8L / (long)sizeof(void*);
					if (ptr >= (void**)(&<Module>.?A0xf0db7bd7.__xc_mp_z))
					{
						goto IL_35;
					}
				}
				<Module>.?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)(-1);
				return 1;
			}
			IL_35:
			<Module>.?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)0;
			return 0;
		}
		return (<Module>.?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A == (TriBool.State)(-1)) ? 1 : 0;
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00064040 File Offset: 0x00063440
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool <CrtImplementationDetails>.DefaultDomain.HasNative()
	{
		if (<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A == (TriBool.State)2)
		{
			void** ptr = (void**)(&<Module>.__xi_a);
			if (ref <Module>.__xi_a < ref <Module>.__xi_z)
			{
				while (*(long*)ptr == 0L)
				{
					ptr += 8L / (long)sizeof(void*);
					if (ptr >= (void**)(&<Module>.__xi_z))
					{
						goto IL_35;
					}
				}
				<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)(-1);
				return 1;
			}
			IL_35:
			void** ptr2 = (void**)(&<Module>.__xc_a);
			if (ref <Module>.__xc_a < ref <Module>.__xc_z)
			{
				while (*(long*)ptr2 == 0L)
				{
					ptr2 += 8L / (long)sizeof(void*);
					if (ptr2 >= (void**)(&<Module>.__xc_z))
					{
						goto IL_62;
					}
				}
				<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)(-1);
				return 1;
			}
			IL_62:
			<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A = (TriBool.State)0;
			return 0;
		}
		return (<Module>.?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A == (TriBool.State)(-1)) ? 1 : 0;
	}

	// Token: 0x06000009 RID: 9 RVA: 0x000640C0 File Offset: 0x000634C0
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.DefaultDomain.NeedsInitialization()
	{
		int num;
		if ((<Module>.<CrtImplementationDetails>.DefaultDomain.HasPerProcess() != null && !<Module>.?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA) || (<Module>.<CrtImplementationDetails>.DefaultDomain.HasNative() != null && !<Module>.?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA && <Module>.__native_startup_state == (__enative_startup_state)0))
		{
			num = 1;
		}
		else
		{
			num = 0;
		}
		return (byte)num;
	}

	// Token: 0x0600000A RID: 10 RVA: 0x000640FC File Offset: 0x000634FC
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.DefaultDomain.NeedsUninitialization()
	{
		return <Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;
	}

	// Token: 0x0600000B RID: 11 RVA: 0x00064110 File Offset: 0x00063510
	internal static void <CrtImplementationDetails>.DefaultDomain.Initialize()
	{
		<Module>.<CrtImplementationDetails>.DoCallBackInDefaultDomain(<Module>.__unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z, null);
	}

	// Token: 0x0600000C RID: 12 RVA: 0x0006591C File Offset: 0x00064D1C
	internal static void ??__E?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00065930 File Offset: 0x00064D30
	internal static void ??__E?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600000E RID: 14 RVA: 0x00065944 File Offset: 0x00064D44
	internal static void ??__E?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA@@YMXXZ()
	{
		<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA = false;
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00065958 File Offset: 0x00064D58
	internal static void ??__E?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000010 RID: 16 RVA: 0x0006596C File Offset: 0x00064D6C
	internal static void ??__E?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00065980 File Offset: 0x00064D80
	internal static void ??__E?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000012 RID: 18 RVA: 0x00065994 File Offset: 0x00064D94
	internal static void ??__E?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000013 RID: 19 RVA: 0x000642FC File Offset: 0x000636FC
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeVtables(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during vtable initialization.\n");
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initterm_m((method*)(&<Module>.?A0xf0db7bd7.__xi_vt_a), (method*)(&<Module>.?A0xf0db7bd7.__xi_vt_z));
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00064330 File Offset: 0x00063730
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeDefaultAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load while attempting to initialize the default appdomain.\n");
		<Module>.<CrtImplementationDetails>.DefaultDomain.Initialize();
	}

	// Token: 0x06000015 RID: 21 RVA: 0x00064350 File Offset: 0x00063750
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeNative(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during native initialization.\n");
		<Module>.__security_init_cookie();
		<Module>.?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
		if (<Module>.<CrtImplementationDetails>.NativeDll.IsSafeForManagedCode() == null)
		{
			<Module>._amsg_exit(33);
		}
		if (<Module>.__native_startup_state == (__enative_startup_state)1)
		{
			<Module>._amsg_exit(33);
		}
		else if (<Module>.__native_startup_state == (__enative_startup_state)0)
		{
			<Module>.?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
			<Module>.__native_startup_state = (__enative_startup_state)1;
			if (<Module>._initterm_e((method*)(&<Module>.__xi_a), (method*)(&<Module>.__xi_z)) != 0)
			{
				<Module>.<CrtImplementationDetails>.ThrowModuleLoadException(<Module>.gcroot<System::String\u0020^>..PE$AAVString@System@@(A_0));
			}
			<Module>._initterm((method*)(&<Module>.__xc_a), (method*)(&<Module>.__xc_z));
			<Module>.__native_startup_state = (__enative_startup_state)2;
			<Module>.?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
			<Module>.?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
		}
	}

	// Token: 0x06000016 RID: 22 RVA: 0x000643EC File Offset: 0x000637EC
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializePerProcess(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during process initialization.\n");
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initatexit_m();
		<Module>._initterm_m((method*)(&<Module>.?A0xf0db7bd7.__xc_mp_a), (method*)(&<Module>.?A0xf0db7bd7.__xc_mp_z));
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
		<Module>.?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
	}

	// Token: 0x06000017 RID: 23 RVA: 0x0006442C File Offset: 0x0006382C
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializePerAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during appdomain initialization.\n");
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initatexit_app_domain();
		<Module>._initterm_m((method*)(&<Module>.?A0xf0db7bd7.__xc_ma_a), (method*)(&<Module>.?A0xf0db7bd7.__xc_ma_z));
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x00064468 File Offset: 0x00063868
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeUninitializer(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during registration for the unload events.\n");
		<Module>.<CrtImplementationDetails>.RegisterModuleUninitializer(new EventHandler(<Module>.<CrtImplementationDetails>.LanguageSupport.DomainUnload));
	}

	// Token: 0x06000019 RID: 25 RVA: 0x00064494 File Offset: 0x00063894
	[DebuggerStepThrough]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport._Initialize(LanguageSupport* A_0)
	{
		<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA = AppDomain.CurrentDomain.IsDefaultAppDomain();
		<Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA = (<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA || <Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA);
		<Module>.<CrtImplementationDetails>.DoDllLanguageSupportValidation();
		void* ptr = <Module>._getFiberPtrId();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
			while (num2 == 0)
			{
				try
				{
				}
				finally
				{
					void* ptr2 = Interlocked.CompareExchange(ref <Module>.__native_startup_lock, ptr, 0L);
					if (ptr2 == null)
					{
						num2 = 1;
					}
					else if (ptr2 == ptr)
					{
						num = 1;
						num2 = 1;
					}
				}
				if (num2 == 0)
				{
					<Module>.Sleep(1000);
				}
			}
			<Module>.<CrtImplementationDetails>.LanguageSupport.InitializeVtables(A_0);
			if (<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.InitializeNative(A_0);
				<Module>.<CrtImplementationDetails>.LanguageSupport.InitializePerProcess(A_0);
			}
			else
			{
				num3 = ((<Module>.<CrtImplementationDetails>.DefaultDomain.NeedsInitialization() != 0) ? 1 : num3);
			}
		}
		finally
		{
			if (num == 0)
			{
				Interlocked.Exchange(ref <Module>.__native_startup_lock, 0L);
			}
		}
		if (num3 != 0)
		{
			<Module>.<CrtImplementationDetails>.LanguageSupport.InitializeDefaultAppDomain(A_0);
		}
		<Module>.<CrtImplementationDetails>.LanguageSupport.InitializePerAppDomain(A_0);
		<Module>.?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 1;
		<Module>.<CrtImplementationDetails>.LanguageSupport.InitializeUninitializer(A_0);
	}

	// Token: 0x0600001A RID: 26 RVA: 0x0006412C File Offset: 0x0006352C
	internal static void <CrtImplementationDetails>.LanguageSupport.UninitializeAppDomain()
	{
		<Module>._app_exit_callback();
	}

	// Token: 0x0600001B RID: 27 RVA: 0x00064140 File Offset: 0x00063540
	internal unsafe static int <CrtImplementationDetails>.LanguageSupport._UninitializeDefaultDomain(void* cookie)
	{
		<Module>._exit_callback();
		<Module>.?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA = false;
		if (<Module>.?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA)
		{
			<Module>._cexit();
			<Module>.__native_startup_state = (__enative_startup_state)0;
			<Module>.?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA = false;
		}
		<Module>.?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA = false;
		return 0;
	}

	// Token: 0x0600001C RID: 28 RVA: 0x0006417C File Offset: 0x0006357C
	internal static void <CrtImplementationDetails>.LanguageSupport.UninitializeDefaultDomain()
	{
		if (<Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA)
		{
			if (AppDomain.CurrentDomain.IsDefaultAppDomain())
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport._UninitializeDefaultDomain(null);
			}
			else
			{
				<Module>.<CrtImplementationDetails>.DoCallBackInDefaultDomain(<Module>.__unep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z, null);
			}
		}
	}

	// Token: 0x0600001D RID: 29 RVA: 0x000641B4 File Offset: 0x000635B4
	[PrePrepareMethod]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal static void <CrtImplementationDetails>.LanguageSupport.DomainUnload(object source, EventArgs arguments)
	{
		if (<Module>.?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA != 0 && Interlocked.Exchange(ref <Module>.?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA, 1) == 0)
		{
			byte b = (Interlocked.Decrement(ref <Module>.?Count@AllDomains@<CrtImplementationDetails>@@2HA) == 0) ? 1 : 0;
			<Module>._app_exit_callback();
			if (b != 0)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.UninitializeDefaultDomain();
			}
		}
	}

	// Token: 0x0600001E RID: 30 RVA: 0x000641F0 File Offset: 0x000635F0
	[DebuggerStepThrough]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.Cleanup(LanguageSupport* A_0, Exception innerException)
	{
		try
		{
			bool flag = ((Interlocked.Decrement(ref <Module>.?Count@AllDomains@<CrtImplementationDetails>@@2HA) == 0) ? 1 : 0) != 0;
			<Module>.<CrtImplementationDetails>.LanguageSupport.UninitializeAppDomain();
			if (flag)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.UninitializeDefaultDomain();
			}
		}
		catch (Exception ex)
		{
			<Module>.<CrtImplementationDetails>.ThrowNestedModuleLoadException(innerException, ex);
		}
		catch (object obj)
		{
			<Module>.<CrtImplementationDetails>.ThrowNestedModuleLoadException(innerException, null);
		}
	}

	// Token: 0x0600001F RID: 31 RVA: 0x0006459C File Offset: 0x0006399C
	[DebuggerStepThrough]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.Initialize(LanguageSupport* A_0)
	{
		bool flag = false;
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
			<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load.\n");
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				Interlocked.Increment(ref <Module>.?Count@AllDomains@<CrtImplementationDetails>@@2HA);
				flag = true;
			}
			<Module>.<CrtImplementationDetails>.LanguageSupport._Initialize(A_0);
		}
		catch (Exception ex)
		{
			if (flag)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.Cleanup(A_0, ex);
			}
			<Module>.<CrtImplementationDetails>.ThrowModuleLoadException(<Module>.gcroot<System::String\u0020^>..PE$AAVString@System@@(A_0), ex);
		}
		catch (object obj)
		{
			if (flag)
			{
				<Module>.<CrtImplementationDetails>.LanguageSupport.Cleanup(A_0, null);
			}
			<Module>.<CrtImplementationDetails>.ThrowModuleLoadException(<Module>.gcroot<System::String\u0020^>..PE$AAVString@System@@(A_0), null);
		}
	}

	// Token: 0x06000020 RID: 32 RVA: 0x0006468C File Offset: 0x00063A8C
	[DebuggerStepThrough]
	static unsafe <Module>()
	{
		LanguageSupport languageSupport;
		<Module>.<CrtImplementationDetails>.LanguageSupport.{ctor}(ref languageSupport);
		try
		{
			<Module>.<CrtImplementationDetails>.LanguageSupport.Initialize(ref languageSupport);
		}
		catch
		{
			<Module>.___CxxCallUnwindDtor(ldftn(<CrtImplementationDetails>.LanguageSupport.{dtor}), (void*)(&languageSupport));
			throw;
		}
		<Module>.<CrtImplementationDetails>.LanguageSupport.{dtor}(ref languageSupport);
	}

	// Token: 0x06000021 RID: 33 RVA: 0x00064658 File Offset: 0x00063A58
	internal unsafe static LanguageSupport* <CrtImplementationDetails>.LanguageSupport.{ctor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{ctor}(A_0);
		return A_0;
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00064674 File Offset: 0x00063A74
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.{dtor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{dtor}(A_0);
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00064264 File Offset: 0x00063664
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* {ctor}(gcroot<System::String\u0020^>* A_0)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(null)).ToPointer();
		return A_0;
	}

	// Token: 0x06000024 RID: 36 RVA: 0x00064288 File Offset: 0x00063688
	[DebuggerStepThrough]
	internal unsafe static void {dtor}(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x06000025 RID: 37 RVA: 0x000642B0 File Offset: 0x000636B0
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* =(gcroot<System::String\u0020^>* A_0, string t)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Target = t;
		return A_0;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x000642D8 File Offset: 0x000636D8
	internal unsafe static string PE$AAVString@System@@(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x00064750 File Offset: 0x00063B50
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void __ehvec_dtor(void* ptr, ulong size, int count, method pDtor)
	{
		int num = 0;
		ptr = (void*)((byte*)((long)count * (long)size) + ptr);
		try
		{
			for (;;)
			{
				count += -1;
				if (count < 0)
				{
					break;
				}
				ptr = (void*)((byte*)ptr - size);
				calli(System.Void(System.Void*), ptr, pDtor);
			}
			num = 1;
		}
		finally
		{
			if (num == 0)
			{
				<Module>.__ArrayUnwind(ptr, size, count, pDtor);
			}
		}
	}

	// Token: 0x06000028 RID: 40 RVA: 0x000646DC File Offset: 0x00063ADC
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static int ArrayUnwindFilter(_EXCEPTION_POINTERS* pExPtrs)
	{
		if (*(*(long*)pExPtrs) != -529697949)
		{
			return 0;
		}
		<Module>.terminate();
		return 0;
	}

	// Token: 0x06000029 RID: 41 RVA: 0x000646FC File Offset: 0x00063AFC
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void __ArrayUnwind(void* ptr, ulong size, int count, method pDtor)
	{
		try
		{
			for (;;)
			{
				count += -1;
				if (count < 0)
				{
					break;
				}
				ptr = (void*)((byte*)ptr - size);
				calli(System.Void(System.Void*), ptr, pDtor);
			}
		}
		catch when (endfilter(<Module>.?A0xb5c87e7f.ArrayUnwindFilter(Marshal.GetExceptionPointers()) != null))
		{
		}
	}

	// Token: 0x0600002A RID: 42 RVA: 0x000647AC File Offset: 0x00063BAC
	[DebuggerStepThrough]
	internal static ValueType <CrtImplementationDetails>.AtExitLock._handle()
	{
		if (<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA != null)
		{
			IntPtr value = new IntPtr(<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA);
			return GCHandle.FromIntPtr(value);
		}
		return null;
	}

	// Token: 0x0600002B RID: 43 RVA: 0x00064C88 File Offset: 0x00064088
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock._lock_Construct(object value)
	{
		<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA = null;
		<Module>.<CrtImplementationDetails>.AtExitLock._lock_Set(value);
	}

	// Token: 0x0600002C RID: 44 RVA: 0x000647DC File Offset: 0x00063BDC
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock._lock_Set(object value)
	{
		ValueType valueType = <Module>.<CrtImplementationDetails>.AtExitLock._handle();
		if (valueType == null)
		{
			valueType = GCHandle.Alloc(value);
			<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA = GCHandle.ToIntPtr((GCHandle)valueType).ToPointer();
		}
		else
		{
			((GCHandle)valueType).Target = value;
		}
	}

	// Token: 0x0600002D RID: 45 RVA: 0x0006482C File Offset: 0x00063C2C
	[DebuggerStepThrough]
	internal static object <CrtImplementationDetails>.AtExitLock._lock_Get()
	{
		ValueType valueType = <Module>.<CrtImplementationDetails>.AtExitLock._handle();
		if (valueType != null)
		{
			return ((GCHandle)valueType).Target;
		}
		return null;
	}

	// Token: 0x0600002E RID: 46 RVA: 0x00064850 File Offset: 0x00063C50
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock._lock_Destruct()
	{
		ValueType valueType = <Module>.<CrtImplementationDetails>.AtExitLock._handle();
		if (valueType != null)
		{
			((GCHandle)valueType).Free();
			<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA = null;
		}
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00064878 File Offset: 0x00063C78
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.AtExitLock.IsInitialized()
	{
		return (<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get() != null) ? 1 : 0;
	}

	// Token: 0x06000030 RID: 48 RVA: 0x00064CA4 File Offset: 0x000640A4
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.AddRef()
	{
		if (<Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized() == null)
		{
			object value = new object();
			<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA = null;
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Set(value);
			<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA = 0;
		}
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA++;
	}

	// Token: 0x06000031 RID: 49 RVA: 0x0006490C File Offset: 0x00063D0C
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.RemoveRef()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA += -1;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00064894 File Offset: 0x00063C94
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.Enter()
	{
		Monitor.Enter(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
	}

	// Token: 0x06000033 RID: 51 RVA: 0x000648AC File Offset: 0x00063CAC
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.Exit()
	{
		Monitor.Exit(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
	}

	// Token: 0x06000034 RID: 52 RVA: 0x000648C4 File Offset: 0x00063CC4
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool __global_lock()
	{
		bool result = false;
		if (<Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized() != null)
		{
			Monitor.Enter(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
			result = true;
		}
		return result;
	}

	// Token: 0x06000035 RID: 53 RVA: 0x000648E8 File Offset: 0x00063CE8
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool __global_unlock()
	{
		bool result = false;
		if (<Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized() != null)
		{
			Monitor.Exit(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
			result = true;
		}
		return result;
	}

	// Token: 0x06000036 RID: 54 RVA: 0x00064CDC File Offset: 0x000640DC
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool __alloc_global_lock()
	{
		<Module>.<CrtImplementationDetails>.AtExitLock.AddRef();
		return <Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized();
	}

	// Token: 0x06000037 RID: 55 RVA: 0x0006490C File Offset: 0x00063D0C
	[DebuggerStepThrough]
	internal static void __dealloc_global_lock()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA += -1;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x06000038 RID: 56 RVA: 0x00064934 File Offset: 0x00063D34
	internal unsafe static int _atexit_helper(method func, ulong* __pexit_list_size, method** __ponexitend_e, method** __ponexitbegin_e)
	{
		method system.Void_u0020() = 0L;
		if (func == null)
		{
			return -1;
		}
		if (<Module>.?A0xc4a6f7f0.__global_lock() == 1)
		{
			try
			{
				method* ptr = <Module>._decode_pointer(*(long*)__ponexitbegin_e);
				method* ptr2 = <Module>._decode_pointer(*(long*)__ponexitend_e);
				method* ptr3 = ptr2 - ptr;
				if (*__pexit_list_size - 1UL < ptr3 >> 3)
				{
					try
					{
						ulong num = *__pexit_list_size * 8UL;
						ulong num2 = (num < 4096UL) ? num : 4096UL;
						IntPtr cb = new IntPtr((int)(num + num2));
						IntPtr pv = new IntPtr((void*)ptr);
						IntPtr intPtr = Marshal.ReAllocHGlobal(pv, cb);
						ptr2 = (method*)((byte*)intPtr.ToPointer() + ptr3);
						ptr = (method*)intPtr.ToPointer();
						ulong num3 = *__pexit_list_size;
						ulong num4 = (512UL < num3) ? 512UL : num3;
						*__pexit_list_size = num3 + num4;
					}
					catch (OutOfMemoryException)
					{
						IntPtr cb2 = new IntPtr((int)(*__pexit_list_size * 8UL + 12UL));
						IntPtr pv2 = new IntPtr((void*)ptr);
						IntPtr intPtr2 = Marshal.ReAllocHGlobal(pv2, cb2);
						ptr2 = (intPtr2.ToPointer() - ptr) / (IntPtr)sizeof(method) + ptr2;
						ptr = (method*)intPtr2.ToPointer();
						*__pexit_list_size += 4UL;
					}
				}
				*(long*)ptr2 = func;
				ptr2 += 8L / (long)sizeof(method);
				system.Void_u0020() = func;
				*(long*)__ponexitbegin_e = <Module>._encode_pointer((void*)ptr);
				*(long*)__ponexitend_e = <Module>._encode_pointer((void*)ptr2);
			}
			catch (OutOfMemoryException)
			{
			}
			finally
			{
				<Module>.?A0xc4a6f7f0.__global_unlock();
			}
			if (system.Void_u0020() != null)
			{
				return 0;
			}
		}
		return -1;
	}

	// Token: 0x06000039 RID: 57 RVA: 0x00064AAC File Offset: 0x00063EAC
	internal unsafe static void _exit_callback()
	{
		if (<Module>.?A0xc4a6f7f0.__exit_list_size != 0UL)
		{
			method* ptr = <Module>._decode_pointer((void*)<Module>.?A0xc4a6f7f0.__onexitbegin_m);
			method* ptr2 = <Module>._decode_pointer((void*)<Module>.?A0xc4a6f7f0.__onexitend_m);
			if (ptr != -1L && ptr != null && ptr2 != null)
			{
				method* ptr3 = ptr;
				method* ptr4 = ptr2;
				for (;;)
				{
					ptr2 -= 8L / (long)sizeof(method);
					if (ptr2 < ptr)
					{
						break;
					}
					if (*(long*)ptr2 != <Module>._encoded_null())
					{
						void* ptr5 = <Module>._decode_pointer(*(long*)ptr2);
						*(long*)ptr2 = <Module>._encoded_null();
						calli(System.Void(), ptr5);
						method* ptr6 = <Module>._decode_pointer((void*)<Module>.?A0xc4a6f7f0.__onexitbegin_m);
						method* ptr7 = <Module>._decode_pointer((void*)<Module>.?A0xc4a6f7f0.__onexitend_m);
						if (ptr3 != ptr6 || ptr4 != ptr7)
						{
							ptr3 = ptr6;
							ptr = ptr6;
							ptr4 = ptr7;
							ptr2 = ptr7;
						}
					}
				}
				IntPtr hglobal = new IntPtr((void*)ptr);
				Marshal.FreeHGlobal(hglobal);
			}
			<Module>.?A0xc4a6f7f0.__dealloc_global_lock();
		}
	}

	// Token: 0x0600003A RID: 58 RVA: 0x00064CF4 File Offset: 0x000640F4
	[DebuggerStepThrough]
	internal static int _initatexit_m()
	{
		int result = 0;
		if (<Module>.?A0xc4a6f7f0.__alloc_global_lock() == 1)
		{
			<Module>.?A0xc4a6f7f0.__onexitbegin_m = <Module>._encode_pointer(Marshal.AllocHGlobal(256).ToPointer());
			<Module>.?A0xc4a6f7f0.__onexitend_m = <Module>.?A0xc4a6f7f0.__onexitbegin_m;
			<Module>.?A0xc4a6f7f0.__exit_list_size = 32UL;
			result = 1;
		}
		return result;
	}

	// Token: 0x0600003B RID: 59 RVA: 0x00064D3C File Offset: 0x0006413C
	internal static method _onexit_m(method _Function)
	{
		return (<Module>._atexit_m(_Function) == -1) ? 0L : _Function;
	}

	// Token: 0x0600003C RID: 60 RVA: 0x00064B58 File Offset: 0x00063F58
	internal unsafe static int _atexit_m(method func)
	{
		return <Module>._atexit_helper(<Module>._encode_pointer(func), &<Module>.?A0xc4a6f7f0.__exit_list_size, &<Module>.?A0xc4a6f7f0.__onexitend_m, &<Module>.?A0xc4a6f7f0.__onexitbegin_m);
	}

	// Token: 0x0600003D RID: 61 RVA: 0x00064D58 File Offset: 0x00064158
	[DebuggerStepThrough]
	internal static int _initatexit_app_domain()
	{
		if (<Module>.?A0xc4a6f7f0.__alloc_global_lock() == 1)
		{
			<Module>.__onexitbegin_app_domain = <Module>._encode_pointer(Marshal.AllocHGlobal(256).ToPointer());
			<Module>.__onexitend_app_domain = <Module>.__onexitbegin_app_domain;
			<Module>.__exit_list_size_app_domain = 32UL;
		}
		return 1;
	}

	// Token: 0x0600003E RID: 62 RVA: 0x00064B80 File Offset: 0x00063F80
	internal unsafe static void _app_exit_callback()
	{
		if (<Module>.__exit_list_size_app_domain != 0UL)
		{
			method* ptr = <Module>._decode_pointer((void*)<Module>.__onexitbegin_app_domain);
			method* ptr2 = <Module>._decode_pointer((void*)<Module>.__onexitend_app_domain);
			try
			{
				if (ptr != -1L && ptr != null && ptr2 != null)
				{
					method* ptr3 = ptr;
					method* ptr4 = ptr2;
					for (;;)
					{
						do
						{
							ptr2 -= 8L / (long)sizeof(method);
						}
						while (ptr2 >= ptr && *(long*)ptr2 == <Module>._encoded_null());
						if (ptr2 < ptr)
						{
							break;
						}
						method system.Void_u0020() = <Module>._decode_pointer(*(long*)ptr2);
						*(long*)ptr2 = <Module>._encoded_null();
						calli(System.Void(), system.Void_u0020());
						method* ptr5 = <Module>._decode_pointer((void*)<Module>.__onexitbegin_app_domain);
						method* ptr6 = <Module>._decode_pointer((void*)<Module>.__onexitend_app_domain);
						if (ptr3 != ptr5 || ptr4 != ptr6)
						{
							ptr3 = ptr5;
							ptr = ptr5;
							ptr4 = ptr6;
							ptr2 = ptr6;
						}
					}
				}
			}
			finally
			{
				IntPtr hglobal = new IntPtr((void*)ptr);
				Marshal.FreeHGlobal(hglobal);
				<Module>.?A0xc4a6f7f0.__dealloc_global_lock();
			}
		}
	}

	// Token: 0x0600003F RID: 63 RVA: 0x00064D9C File Offset: 0x0006419C
	internal static method _onexit_m_appdomain(method _Function)
	{
		return (<Module>._atexit_m_appdomain(_Function) == -1) ? 0L : _Function;
	}

	// Token: 0x06000040 RID: 64 RVA: 0x00064C60 File Offset: 0x00064060
	[DebuggerStepThrough]
	internal unsafe static int _atexit_m_appdomain(method func)
	{
		return <Module>._atexit_helper(<Module>._encode_pointer(func), &<Module>.__exit_list_size_app_domain, &<Module>.__onexitend_app_domain, &<Module>.__onexitbegin_app_domain);
	}

	// Token: 0x06000041 RID: 65 RVA: 0x00064DB8 File Offset: 0x000641B8
	[DebuggerStepThrough]
	internal unsafe static int _initterm_e(method* pfbegin, method* pfend)
	{
		int num = 0;
		if (pfbegin < pfend)
		{
			while (num == 0)
			{
				ulong num2 = (ulong)(*(long*)pfbegin);
				if (num2 != 0UL)
				{
					num = calli(System.Int32 modopt(System.Runtime.CompilerServices.CallConvCdecl)(), num2);
				}
				pfbegin += 8L / (long)sizeof(method);
				if (pfbegin >= pfend)
				{
					break;
				}
			}
		}
		return num;
	}

	// Token: 0x06000042 RID: 66 RVA: 0x00064DE8 File Offset: 0x000641E8
	[DebuggerStepThrough]
	internal unsafe static void _initterm(method* pfbegin, method* pfend)
	{
		if (pfbegin < pfend)
		{
			do
			{
				ulong num = (ulong)(*(long*)pfbegin);
				if (num != 0UL)
				{
					calli(System.Void modopt(System.Runtime.CompilerServices.CallConvCdecl)(), num);
				}
				pfbegin += 8L / (long)sizeof(method);
			}
			while (pfbegin < pfend);
		}
	}

	// Token: 0x06000043 RID: 67 RVA: 0x00064E10 File Offset: 0x00064210
	[DebuggerStepThrough]
	internal static ModuleHandle <CrtImplementationDetails>.ThisModule.Handle()
	{
		return typeof(ThisModule).Module.ModuleHandle;
	}

	// Token: 0x06000044 RID: 68 RVA: 0x00064E60 File Offset: 0x00064260
	[DebuggerStepThrough]
	internal unsafe static void _initterm_m(method* pfbegin, method* pfend)
	{
		if (pfbegin < pfend)
		{
			do
			{
				ulong num = (ulong)(*(long*)pfbegin);
				if (num != 0UL)
				{
					object obj = calli(System.Void modopt(System.Runtime.CompilerServices.IsConst)*(), <Module>.<CrtImplementationDetails>.ThisModule.ResolveMethod<void\u0020const\u0020*\u0020__clrcall(void)>(num));
				}
				pfbegin += 8L / (long)sizeof(method);
			}
			while (pfbegin < pfend);
		}
	}

	// Token: 0x06000045 RID: 69 RVA: 0x00064E34 File Offset: 0x00064234
	[DebuggerStepThrough]
	internal static method <CrtImplementationDetails>.ThisModule.ResolveMethod<void\u0020const\u0020*\u0020__clrcall(void)>(method methodToken)
	{
		return <Module>.<CrtImplementationDetails>.ThisModule.Handle().ResolveMethodHandle(methodToken).GetFunctionPointer().ToPointer();
	}

	// Token: 0x06000046 RID: 70 RVA: 0x00064E90 File Offset: 0x00064290
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void ___CxxCallUnwindDtor(method pDtor, void* pThis)
	{
		try
		{
			calli(System.Void(System.Void*), pThis, pDtor);
		}
		catch when (endfilter(<Module>.__FrameUnwindFilter(Marshal.GetExceptionPointers()) != null))
		{
		}
	}

	// Token: 0x06000047 RID: 71 RVA: 0x00064E90 File Offset: 0x00064290
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void ___CxxCallUnwindDelDtor(method pDtor, void* pThis)
	{
		try
		{
			calli(System.Void(System.Void*), pThis, pDtor);
		}
		catch when (endfilter(<Module>.__FrameUnwindFilter(Marshal.GetExceptionPointers()) != null))
		{
		}
	}

	// Token: 0x06000048 RID: 72 RVA: 0x00064ED4 File Offset: 0x000642D4
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void ___CxxCallUnwindVecDtor(method pVecDtor, void* ptr, ulong size, int count, method pDtor)
	{
		try
		{
			calli(System.Void(System.Void*,System.UInt64,System.Int32,System.Void (System.Void*)), ptr, size, count, pDtor, pVecDtor);
		}
		catch when (endfilter(<Module>.__FrameUnwindFilter(Marshal.GetExceptionPointers()) != null))
		{
		}
	}

	// Token: 0x06000049 RID: 73 RVA: 0x00001270 File Offset: 0x00000670
	internal unsafe static int L_WinDuplicateHandle(void* hSourceProcessHandle, void* hSourceHandle, void* hTargetProcessHandle, void** lpTargetHandle, uint dwDesiredAccess, int bInheritHandle, uint dwOptions, int line, char* fileName)
	{
		return LtSystemExports.L_WinDuplicateHandle(hSourceProcessHandle, hSourceHandle, hTargetProcessHandle, lpTargetHandle, dwDesiredAccess, bInheritHandle, dwOptions, line, fileName);
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00001290 File Offset: 0x00000690
	internal unsafe static int L_LeadThreadCreateAndRun(_LEAD_THREAD_DATA* pData)
	{
		return LtSystemExports.L_LeadThreadCreateAndRun((void*)pData);
	}

	// Token: 0x0600004B RID: 75 RVA: 0x000012A4 File Offset: 0x000006A4
	internal unsafe static void* L_WinCreateEventW(_SECURITY_ATTRIBUTES* lpEventAttributes, int bManualReset, int bInitialState, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEventW((void*)lpEventAttributes, bManualReset, bInitialState, lpName, line, fileName);
	}

	// Token: 0x0600004C RID: 76 RVA: 0x000012C0 File Offset: 0x000006C0
	internal unsafe static int L_WinCloseHandle(void* hObject, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseHandle(hObject, line, fileName);
	}

	// Token: 0x0600004D RID: 77 RVA: 0x000012D8 File Offset: 0x000006D8
	internal unsafe static void* L_WinCreateMutexW(_SECURITY_ATTRIBUTES* lpMutexAttributes, int bInitialOwner, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMutexW((void*)lpMutexAttributes, bInitialOwner, lpName, line, fileName);
	}

	// Token: 0x0600004E RID: 78 RVA: 0x00065898 File Offset: 0x00064C98
	internal static void ??__E?A0xadb09980@LT_NaN@@YMXXZ()
	{
		<Module>.?A0xadb09980.LT_NaN = <Module>.?A0xadb09980._mynan;
	}

	// Token: 0x0600004F RID: 79 RVA: 0x000012F0 File Offset: 0x000006F0
	internal static int L_GetScreenDpiX()
	{
		return LtSystemExports.L_GetScreenDpiX();
	}

	// Token: 0x06000050 RID: 80 RVA: 0x00001304 File Offset: 0x00000704
	internal static int L_GetScreenDpiY()
	{
		return LtSystemExports.L_GetScreenDpiY();
	}

	// Token: 0x06000051 RID: 81 RVA: 0x00001318 File Offset: 0x00000718
	internal unsafe static void* L_MemoryCopy(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCopy(dest, src, count);
	}

	// Token: 0x06000052 RID: 82 RVA: 0x0005B0B0 File Offset: 0x0005A4B0
	internal unsafe static void L_MemoryMove(void* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryMove(dest, src, count);
	}

	// Token: 0x06000053 RID: 83 RVA: 0x0004B024 File Offset: 0x0004A424
	internal unsafe static int L_MemoryCompare(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare(dest, src, count);
	}

	// Token: 0x06000054 RID: 84 RVA: 0x00001330 File Offset: 0x00000730
	internal unsafe static int L_MemoryCompareI(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompareI(dest, src, count);
	}

	// Token: 0x06000055 RID: 85 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_MemorySet(void* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet(dest, c, count);
	}

	// Token: 0x06000056 RID: 86 RVA: 0x00016AEC File Offset: 0x00015EEC
	internal unsafe static void* L_MemoryChr(void* buf, int c, ulong count)
	{
		return LtSystemExports.L_MemoryChr(buf, c, count);
	}

	// Token: 0x06000057 RID: 87 RVA: 0x00001348 File Offset: 0x00000748
	internal unsafe static void* L_GlobalAlloc(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalAlloc(num, size, line, fileName);
	}

	// Token: 0x06000058 RID: 88 RVA: 0x00001360 File Offset: 0x00000760
	internal unsafe static void* L_GlobalAllocInit(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalAllocInit(num, size, line, fileName);
	}

	// Token: 0x06000059 RID: 89 RVA: 0x00001378 File Offset: 0x00000778
	internal unsafe static void* L_GlobalRealloc(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalRealloc(ptr, size, line, fileName);
	}

	// Token: 0x0600005A RID: 90 RVA: 0x00001390 File Offset: 0x00000790
	internal unsafe static int L_GlobalFree(void* ptr, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalFree(ptr, line, fileName);
	}

	// Token: 0x0600005B RID: 91 RVA: 0x000013A8 File Offset: 0x000007A8
	internal unsafe static void* L_LocalAlloc(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalAlloc(num, size, line, fileName);
	}

	// Token: 0x0600005C RID: 92 RVA: 0x000013C0 File Offset: 0x000007C0
	internal unsafe static void* L_LocalAllocInit(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalAllocInit(num, size, line, fileName);
	}

	// Token: 0x0600005D RID: 93 RVA: 0x000013D8 File Offset: 0x000007D8
	internal unsafe static void* L_LocalRealloc(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalRealloc(ptr, size, line, fileName);
	}

	// Token: 0x0600005E RID: 94 RVA: 0x000013F0 File Offset: 0x000007F0
	internal unsafe static void* L_LocalReallocInit(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalReallocInit(ptr, size, line, fileName);
	}

	// Token: 0x0600005F RID: 95 RVA: 0x00001408 File Offset: 0x00000808
	internal unsafe static void L_LocalFree(void* ptr, int line, char* fileName)
	{
		LtSystemExports.L_LocalFree(ptr, line, fileName);
	}

	// Token: 0x06000060 RID: 96 RVA: 0x00001420 File Offset: 0x00000820
	internal unsafe static void* L_OsAllocHandle(uint type, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_OsAllocHandle(type, size, line, fileName);
	}

	// Token: 0x06000061 RID: 97 RVA: 0x00001438 File Offset: 0x00000838
	internal unsafe static void* L_OsAllocHandleInit(uint flags, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_OsAllocHandleInit(flags, size, line, fileName);
	}

	// Token: 0x06000062 RID: 98 RVA: 0x00001450 File Offset: 0x00000850
	internal unsafe static void* L_OsReallocHandle(void* handle, ulong size, uint flags, int line, char* fileName)
	{
		return LtSystemExports.L_OsReallocHandle(handle, size, flags, line, fileName);
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00001468 File Offset: 0x00000868
	internal unsafe static void* L_OsLockHandle(void* handle)
	{
		return LtSystemExports.L_OsLockHandle(handle);
	}

	// Token: 0x06000064 RID: 100 RVA: 0x0000147C File Offset: 0x0000087C
	internal unsafe static int L_OsUnlockHandle(void* handle)
	{
		return LtSystemExports.L_OsUnlockHandle(handle);
	}

	// Token: 0x06000065 RID: 101 RVA: 0x00001490 File Offset: 0x00000890
	internal unsafe static void* L_OsFreeHandle(void* handle, int line, char* fileName)
	{
		return LtSystemExports.L_OsFreeHandle(handle, line, fileName);
	}

	// Token: 0x06000066 RID: 102 RVA: 0x000014A8 File Offset: 0x000008A8
	internal static void L_ResourceLogStart(uint maxAllocSize)
	{
		LtSystemExports.L_ResourceLogStart(maxAllocSize);
	}

	// Token: 0x06000067 RID: 103 RVA: 0x000014BC File Offset: 0x000008BC
	internal unsafe static void L_ResourceLogStop(char* logFileName)
	{
		LtSystemExports.L_ResourceLogStop(logFileName);
	}

	// Token: 0x06000068 RID: 104 RVA: 0x000014D0 File Offset: 0x000008D0
	internal unsafe static void L_ResourceLog(RESOURCE_LOG_TYPE type, ulong size, uint width, uint height, uint bitsPerPixel, int line, char* fileName)
	{
		LtSystemExports.L_ResourceLog((RESOURCE_LOG_TYPE)type, size, width, height, bitsPerPixel, line, fileName);
	}

	// Token: 0x06000069 RID: 105 RVA: 0x000014EC File Offset: 0x000008EC
	internal unsafe static void L_ResourceAdd(RESOURCE_TYPE type, void* handle, int line, char* fileName)
	{
		LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)type, handle, line, fileName);
	}

	// Token: 0x0600006A RID: 106 RVA: 0x00001504 File Offset: 0x00000904
	internal unsafe static void L_ResourceRemove(RESOURCE_TYPE type, void* handle, int line, char* fileName)
	{
		LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)type, handle, line, fileName);
	}

	// Token: 0x0600006B RID: 107 RVA: 0x0000151C File Offset: 0x0000091C
	internal static void L_ResourceLeakDetect(int enable)
	{
		LtSystemExports.L_ResourceLeakDetect(enable);
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00001530 File Offset: 0x00000930
	internal unsafe static void L_ResourceLeakReport(char* fileName)
	{
		LtSystemExports.L_ResourceLeakReport(fileName);
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00001544 File Offset: 0x00000944
	internal unsafe static sbyte* L_Setlocale(int category, sbyte* locale)
	{
		return LtSystemExports.L_Setlocale(category, locale);
	}

	// Token: 0x0600006E RID: 110 RVA: 0x00001558 File Offset: 0x00000958
	internal unsafe static HDC__* L_WinCreateDCA(sbyte* pwszDriver, sbyte* pwszDevice, sbyte* pszPort, _devicemodeA* pdm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDCA(pwszDriver, pwszDevice, pszPort, (void*)pdm, line, fileName);
	}

	// Token: 0x0600006F RID: 111 RVA: 0x00001574 File Offset: 0x00000974
	internal unsafe static HDC__* L_WinCreateDCW(char* pwszDriver, char* pwszDevice, char* pszPort, _devicemodeW* pdm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDCW(pwszDriver, pwszDevice, pszPort, (void*)pdm, line, fileName);
	}

	// Token: 0x06000070 RID: 112 RVA: 0x00001590 File Offset: 0x00000990
	internal unsafe static HDC__* L_WinCreateCompatibleDC(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateCompatibleDC((void*)hdc, line, fileName);
	}

	// Token: 0x06000071 RID: 113 RVA: 0x000015A8 File Offset: 0x000009A8
	internal unsafe static int L_WinDeleteDC(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteDC((void*)hdc, line, fileName);
	}

	// Token: 0x06000072 RID: 114 RVA: 0x000015C0 File Offset: 0x000009C0
	internal unsafe static HDC__* L_WinGetDC(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetDC((void*)hWnd, line, fileName);
	}

	// Token: 0x06000073 RID: 115 RVA: 0x000015D8 File Offset: 0x000009D8
	internal unsafe static HDC__* L_WinGetDCEx(HWND__* hWnd, HRGN__* hrgnClip, uint flags, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetDCEx((void*)hWnd, (void*)hrgnClip, flags, line, fileName);
	}

	// Token: 0x06000074 RID: 116 RVA: 0x000015F0 File Offset: 0x000009F0
	internal unsafe static HDC__* L_WinGetWindowDC(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetWindowDC((void*)hWnd, line, fileName);
	}

	// Token: 0x06000075 RID: 117 RVA: 0x00001608 File Offset: 0x00000A08
	internal unsafe static int L_WinReleaseDC(HWND__* hWnd, HDC__* hDC, int line, char* fileName)
	{
		return LtSystemExports.L_WinReleaseDC((void*)hWnd, (void*)hDC, line, fileName);
	}

	// Token: 0x06000076 RID: 118 RVA: 0x00001620 File Offset: 0x00000A20
	internal unsafe static int L_WinDeleteObject(void* ho, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteObject(ho, line, fileName);
	}

	// Token: 0x06000077 RID: 119 RVA: 0x00001638 File Offset: 0x00000A38
	internal unsafe static HBITMAP__* L_WinCreateBitmap(int nWidth, int nHeight, uint nPlanes, uint nBitCount, void* lpBits, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBitmap(nWidth, nHeight, nPlanes, nBitCount, lpBits, line, fileName);
	}

	// Token: 0x06000078 RID: 120 RVA: 0x00001654 File Offset: 0x00000A54
	internal unsafe static HBITMAP__* L_WinCreateBitmapIndirect(tagBITMAP* pbm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBitmapIndirect((void*)pbm, line, fileName);
	}

	// Token: 0x06000079 RID: 121 RVA: 0x0000166C File Offset: 0x00000A6C
	internal unsafe static HBITMAP__* L_WinCreateCompatibleBitmap(HDC__* hdc, int cx, int cy, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateCompatibleBitmap((void*)hdc, cx, cy, line, fileName);
	}

	// Token: 0x0600007A RID: 122 RVA: 0x00001684 File Offset: 0x00000A84
	internal unsafe static HBITMAP__* L_WinCreateDIBitmap(HDC__* hdc, tagBITMAPINFOHEADER* pbmih, uint flInit, void* pjBits, tagBITMAPINFO* pbmi, uint iUsage, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBitmap((void*)hdc, (void*)pbmih, flInit, pjBits, (void*)pbmi, iUsage, line, fileName);
	}

	// Token: 0x0600007B RID: 123 RVA: 0x000016A4 File Offset: 0x00000AA4
	internal unsafe static HBITMAP__* L_WinCreateDIBSection(HDC__* hdc, tagBITMAPINFO* lpbmi, uint usage, void** ppvBits, void* hSection, uint offset, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBSection((void*)hdc, (void*)lpbmi, usage, ppvBits, hSection, offset, line, fileName);
	}

	// Token: 0x0600007C RID: 124 RVA: 0x000016C4 File Offset: 0x00000AC4
	internal unsafe static HBITMAP__* L_WinLoadBitmapA(HINSTANCE__* hInstance, sbyte* lpBitmapName, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadBitmapA((void*)hInstance, lpBitmapName, line, fileName);
	}

	// Token: 0x0600007D RID: 125 RVA: 0x000016DC File Offset: 0x00000ADC
	internal unsafe static HBITMAP__* L_WinLoadBitmapW(HINSTANCE__* hInstance, char* lpBitmapName, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadBitmapW((void*)hInstance, lpBitmapName, line, fileName);
	}

	// Token: 0x0600007E RID: 126 RVA: 0x000016F4 File Offset: 0x00000AF4
	internal unsafe static void* L_WinLoadImageA(HINSTANCE__* hInstance, sbyte* name, uint type, int cx, int cy, uint fuLoad, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadImageA((void*)hInstance, name, type, cx, cy, fuLoad, line, fileName);
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00001714 File Offset: 0x00000B14
	internal unsafe static void* L_WinLoadImageW(HINSTANCE__* hInstance, char* name, uint type, int cx, int cy, uint fuLoad, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadImageW((void*)hInstance, name, type, cx, cy, fuLoad, line, fileName);
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00001734 File Offset: 0x00000B34
	internal unsafe static HPEN__* L_WinCreatePen(int iStyle, int cWidth, uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePen(iStyle, cWidth, color, line, fileName);
	}

	// Token: 0x06000081 RID: 129 RVA: 0x0000174C File Offset: 0x00000B4C
	internal unsafe static HPEN__* L_WinCreatePenIndirect(tagLOGPEN* plpen, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePenIndirect((void*)plpen, line, fileName);
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00001764 File Offset: 0x00000B64
	internal unsafe static HPEN__* L_WinExtCreatePen(uint iPenStyle, uint cWidth, tagLOGBRUSH* plbrush, uint cStyle, uint* pstyle, int line, char* fileName)
	{
		return LtSystemExports.L_WinExtCreatePen(iPenStyle, cWidth, (void*)plbrush, cStyle, pstyle, line, fileName);
	}

	// Token: 0x06000083 RID: 131 RVA: 0x00001780 File Offset: 0x00000B80
	internal unsafe static HBRUSH__* L_WinCreateBrushIndirect(tagLOGBRUSH* plbrush, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBrushIndirect((void*)plbrush, line, fileName);
	}

	// Token: 0x06000084 RID: 132 RVA: 0x00001798 File Offset: 0x00000B98
	internal unsafe static HBRUSH__* L_WinCreateDIBPatternBrushPt(void* lpPackedDIB, uint iUsage, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBPatternBrushPt(lpPackedDIB, iUsage, line, fileName);
	}

	// Token: 0x06000085 RID: 133 RVA: 0x000017B0 File Offset: 0x00000BB0
	internal unsafe static HBRUSH__* L_WinCreateHatchBrush(int iHatch, uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateHatchBrush(iHatch, color, line, fileName);
	}

	// Token: 0x06000086 RID: 134 RVA: 0x000017C8 File Offset: 0x00000BC8
	internal unsafe static HBRUSH__* L_WinCreatePatternBrush(HBITMAP__* hbm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePatternBrush((void*)hbm, line, fileName);
	}

	// Token: 0x06000087 RID: 135 RVA: 0x000017E0 File Offset: 0x00000BE0
	internal unsafe static HBRUSH__* L_WinCreateSolidBrush(uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateSolidBrush(color, line, fileName);
	}

	// Token: 0x06000088 RID: 136 RVA: 0x000017F8 File Offset: 0x00000BF8
	internal unsafe static HPALETTE__* L_WinCreatePalette(tagLOGPALETTE* plpal, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePalette((void*)plpal, line, fileName);
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00001810 File Offset: 0x00000C10
	internal unsafe static HFONT__* L_WinCreateFontA(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, sbyte* pszFaceName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontA(cHeight, cWidth, cEscapement, cOrientation, cWeight, bItalic, bUnderline, bStrikeOut, iCharSet, iOutPrecision, iClipPrecision, iQuality, iPitchAndFamily, pszFaceName, line, fileName);
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00001840 File Offset: 0x00000C40
	internal unsafe static HFONT__* L_WinCreateFontW(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, char* pszFaceName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontW(cHeight, cWidth, cEscapement, cOrientation, cWeight, bItalic, bUnderline, bStrikeOut, iCharSet, iOutPrecision, iClipPrecision, iQuality, iPitchAndFamily, pszFaceName, line, fileName);
	}

	// Token: 0x0600008B RID: 139 RVA: 0x00001870 File Offset: 0x00000C70
	internal unsafe static HFONT__* L_WinCreateFontIndirectA(tagLOGFONTA* lplf, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontIndirectA((void*)lplf, line, fileName);
	}

	// Token: 0x0600008C RID: 140 RVA: 0x00001888 File Offset: 0x00000C88
	internal unsafe static HFONT__* L_WinCreateFontIndirectW(tagLOGFONTW* lplf, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontIndirectW((void*)lplf, line, fileName);
	}

	// Token: 0x0600008D RID: 141 RVA: 0x000018A0 File Offset: 0x00000CA0
	internal unsafe static HRGN__* L_WinCreateEllipticRgn(int x1, int y1, int x2, int y2, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEllipticRgn(x1, y1, x2, y2, line, fileName);
	}

	// Token: 0x0600008E RID: 142 RVA: 0x000018BC File Offset: 0x00000CBC
	internal unsafe static HRGN__* L_WinCreateEllipticRgnIndirect(tagRECT* lprect, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEllipticRgnIndirect((void*)lprect, line, fileName);
	}

	// Token: 0x0600008F RID: 143 RVA: 0x000018D4 File Offset: 0x00000CD4
	internal unsafe static HRGN__* L_WinCreatePolygonRgn(tagPOINT* pptl, int cPoint, int iMode, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePolygonRgn((void*)pptl, cPoint, iMode, line, fileName);
	}

	// Token: 0x06000090 RID: 144 RVA: 0x000018EC File Offset: 0x00000CEC
	internal unsafe static HRGN__* L_WinCreatePolyPolygonRgn(tagPOINT* pptl, int* pc, int cPoly, int iMode, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePolyPolygonRgn((void*)pptl, pc, cPoly, iMode, line, fileName);
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00001908 File Offset: 0x00000D08
	internal unsafe static HRGN__* L_WinCreateRectRgn(int x1, int y1, int x2, int y2, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRectRgn(x1, y1, x2, y2, line, fileName);
	}

	// Token: 0x06000092 RID: 146 RVA: 0x00001924 File Offset: 0x00000D24
	internal unsafe static HRGN__* L_WinCreateRectRgnIndirect(tagRECT* lprect, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRectRgnIndirect((void*)lprect, line, fileName);
	}

	// Token: 0x06000093 RID: 147 RVA: 0x0000193C File Offset: 0x00000D3C
	internal unsafe static HRGN__* L_WinCreateRoundRectRgn(int x1, int y1, int x2, int y2, int w, int h, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRoundRectRgn(x1, y1, x2, y2, w, h, line, fileName);
	}

	// Token: 0x06000094 RID: 148 RVA: 0x0000195C File Offset: 0x00000D5C
	internal unsafe static HRGN__* L_WinExtCreateRegion(tagXFORM* lpx, uint nCount, _RGNDATA* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinExtCreateRegion((void*)lpx, nCount, (void*)lpData, line, fileName);
	}

	// Token: 0x06000095 RID: 149 RVA: 0x00001974 File Offset: 0x00000D74
	internal unsafe static HRGN__* L_WinPathToRegion(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinPathToRegion((void*)hdc, line, fileName);
	}

	// Token: 0x06000096 RID: 150 RVA: 0x0000198C File Offset: 0x00000D8C
	internal unsafe static HWND__* L_WinCreateWindowExA(uint dwExStyle, sbyte* lpClassName, sbyte* lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, HWND__* hWndParent, HMENU__* hMenu, HINSTANCE__* hInstance, void* lpParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateWindowExA(dwExStyle, lpClassName, lpWindowName, dwStyle, X, Y, nWidth, nHeight, (void*)hWndParent, (void*)hMenu, (void*)hInstance, lpParam, line, fileName);
	}

	// Token: 0x06000097 RID: 151 RVA: 0x000019B8 File Offset: 0x00000DB8
	internal unsafe static HWND__* L_WinCreateWindowExW(uint dwExStyle, char* lpClassName, char* lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, HWND__* hWndParent, HMENU__* hMenu, HINSTANCE__* hInstance, void* lpParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateWindowExW(dwExStyle, lpClassName, lpWindowName, dwStyle, X, Y, nWidth, nHeight, (void*)hWndParent, (void*)hMenu, (void*)hInstance, lpParam, line, fileName);
	}

	// Token: 0x06000098 RID: 152 RVA: 0x000019E4 File Offset: 0x00000DE4
	internal unsafe static int L_WinDestroyWindow(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinDestroyWindow((void*)hWnd, line, fileName);
	}

	// Token: 0x06000099 RID: 153 RVA: 0x000019FC File Offset: 0x00000DFC
	internal unsafe static HWND__* L_WinCreateDialogIndirectParamA(HINSTANCE__* hInstance, DLGTEMPLATE* lpTemplate, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogIndirectParamA((void*)hInstance, (void*)lpTemplate, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00001A18 File Offset: 0x00000E18
	internal unsafe static HWND__* L_WinCreateDialogIndirectParamW(HINSTANCE__* hInstance, DLGTEMPLATE* lpTemplate, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogIndirectParamW((void*)hInstance, (void*)lpTemplate, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00001A34 File Offset: 0x00000E34
	internal unsafe static HWND__* L_WinCreateDialogParamA(HINSTANCE__* hInstance, sbyte* lpTemplateName, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogParamA((void*)hInstance, lpTemplateName, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x0600009C RID: 156 RVA: 0x00001A50 File Offset: 0x00000E50
	internal unsafe static HWND__* L_WinCreateDialogParamW(HINSTANCE__* hInstance, char* lpTemplateName, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogParamW((void*)hInstance, lpTemplateName, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x0600009D RID: 157 RVA: 0x00001A6C File Offset: 0x00000E6C
	internal unsafe static void* L_WinCreateFileA(sbyte* lpFileName, uint dwDesiredAccess, uint dwShareMode, _SECURITY_ATTRIBUTES* lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, void* hTemplateFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileA(lpFileName, dwDesiredAccess, dwShareMode, (void*)lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile, line, fileName);
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00001A8C File Offset: 0x00000E8C
	internal unsafe static void* L_WinCreateFileW(char* lpFileName, uint dwDesiredAccess, uint dwShareMode, _SECURITY_ATTRIBUTES* lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, void* hTemplateFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileW(lpFileName, dwDesiredAccess, dwShareMode, (void*)lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile, line, fileName);
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00001AAC File Offset: 0x00000EAC
	internal unsafe static void* L_WinCreateFileMappingA(void* hFile, _SECURITY_ATTRIBUTES* lpFileMappingAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileMappingA(hFile, (void*)lpFileMappingAttributes, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, lpName, line, fileName);
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x00001ACC File Offset: 0x00000ECC
	internal unsafe static void* L_WinCreateFileMappingW(void* hFile, _SECURITY_ATTRIBUTES* lpFileMappingAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileMappingW(hFile, (void*)lpFileMappingAttributes, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, lpName, line, fileName);
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x00001AEC File Offset: 0x00000EEC
	internal unsafe static HENHMETAFILE__* L_WinCloseEnhMetaFile(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseEnhMetaFile((void*)hdc, line, fileName);
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x00001B04 File Offset: 0x00000F04
	internal unsafe static HENHMETAFILE__* L_WinCopyEnhMetaFileA(HENHMETAFILE__* hEnh, sbyte* lpFileName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyEnhMetaFileA((void*)hEnh, lpFileName, line, fileName);
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00001B1C File Offset: 0x00000F1C
	internal unsafe static HENHMETAFILE__* L_WinCopyEnhMetaFileW(HENHMETAFILE__* hEnh, char* lpFileName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyEnhMetaFileW((void*)hEnh, lpFileName, line, fileName);
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x00001B34 File Offset: 0x00000F34
	internal unsafe static HDC__* L_WinCreateEnhMetaFileA(HDC__* hdc, sbyte* lpFilename, tagRECT* lprc, sbyte* lpDesc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEnhMetaFileA((void*)hdc, lpFilename, (void*)lprc, lpDesc, line, fileName);
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00001B50 File Offset: 0x00000F50
	internal unsafe static HDC__* L_WinCreateEnhMetaFileW(HDC__* hdc, char* lpFilename, tagRECT* lprc, char* lpDesc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEnhMetaFileW((void*)hdc, lpFilename, (void*)lprc, lpDesc, line, fileName);
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x00001B6C File Offset: 0x00000F6C
	internal unsafe static int L_WinDeleteEnhMetaFile(HENHMETAFILE__* hmf, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteEnhMetaFile((void*)hmf, line, fileName);
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x00001B84 File Offset: 0x00000F84
	internal unsafe static HENHMETAFILE__* L_WinGetEnhMetaFileA(sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetEnhMetaFileA(lpName, line, fileName);
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00001B9C File Offset: 0x00000F9C
	internal unsafe static HENHMETAFILE__* L_WinGetEnhMetaFileW(char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetEnhMetaFileW(lpName, line, fileName);
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x00001BB4 File Offset: 0x00000FB4
	internal unsafe static HMETAFILE__* L_WinCloseMetaFile(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseMetaFile((void*)hdc, line, fileName);
	}

	// Token: 0x060000AA RID: 170 RVA: 0x00001BCC File Offset: 0x00000FCC
	internal unsafe static HMETAFILE__* L_WinCopyMetaFileA(HMETAFILE__* hmf, sbyte* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyMetaFileA((void*)hmf, pszFile, line, fileName);
	}

	// Token: 0x060000AB RID: 171 RVA: 0x00001BE4 File Offset: 0x00000FE4
	internal unsafe static HMETAFILE__* L_WinCopyMetaFileW(HMETAFILE__* hmf, char* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyMetaFileW((void*)hmf, pszFile, line, fileName);
	}

	// Token: 0x060000AC RID: 172 RVA: 0x00001BFC File Offset: 0x00000FFC
	internal unsafe static HDC__* L_WinCreateMetaFileA(sbyte* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMetaFileA(pszFile, line, fileName);
	}

	// Token: 0x060000AD RID: 173 RVA: 0x00001C14 File Offset: 0x00001014
	internal unsafe static HDC__* L_WinCreateMetaFileW(char* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMetaFileW(pszFile, line, fileName);
	}

	// Token: 0x060000AE RID: 174 RVA: 0x00001C2C File Offset: 0x0000102C
	internal unsafe static int L_WinDeleteMetaFile(HMETAFILE__* hmf, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteMetaFile((void*)hmf, line, fileName);
	}

	// Token: 0x060000AF RID: 175 RVA: 0x00001C44 File Offset: 0x00001044
	internal unsafe static HMETAFILE__* L_WinGetMetaFileA(sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetMetaFileA(lpName, line, fileName);
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00001C5C File Offset: 0x0000105C
	internal unsafe static HMETAFILE__* L_WinGetMetaFileW(char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetMetaFileW(lpName, line, fileName);
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x00001C74 File Offset: 0x00001074
	internal unsafe static HMETAFILE__* L_WinSetMetaFileBitsEx(uint nSize, byte* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinSetMetaFileBitsEx(nSize, lpData, line, fileName);
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x00001C8C File Offset: 0x0000108C
	internal unsafe static HENHMETAFILE__* L_WinSetEnhMetaFileBits(uint cbBuffer, byte* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinSetEnhMetaFileBits(cbBuffer, lpData, line, fileName);
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x00001CA4 File Offset: 0x000010A4
	internal unsafe static void* L_WinCreateThread(_SECURITY_ATTRIBUTES* lpThreadAttributes, ulong dwStackSize, method lpStartAddress, void* lpParameter, uint dwCreationFlags, uint* lpThreadId, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateThread((void*)lpThreadAttributes, dwStackSize, lpStartAddress, lpParameter, dwCreationFlags, lpThreadId, line, fileName);
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x00001CC4 File Offset: 0x000010C4
	internal unsafe static void* L_WinCreateEventA(_SECURITY_ATTRIBUTES* lpEventAttributes, int bManualReset, int bInitialState, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEventA((void*)lpEventAttributes, bManualReset, bInitialState, lpName, line, fileName);
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00001CE0 File Offset: 0x000010E0
	internal unsafe static void* L_WinCreateMutexA(_SECURITY_ATTRIBUTES* lpMutexAttributes, int bInitialOwner, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMutexA((void*)lpMutexAttributes, bInitialOwner, lpName, line, fileName);
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00001CF8 File Offset: 0x000010F8
	internal unsafe static _HEAPDESC* L_HeapInit(ulong uInitialHeapSize)
	{
		return LtKrnExports.L_HeapInit(uInitialHeapSize);
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00001D0C File Offset: 0x0000110C
	internal unsafe static void L_HeapTerm(_HEAPDESC* pHeap)
	{
		LtKrnExports.L_HeapTerm((void*)pHeap);
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00001D20 File Offset: 0x00001120
	internal unsafe static void L_HeapFree(_HEAPDESC* pHeap, ulong uBlock)
	{
		LtKrnExports.L_HeapFree((void*)pHeap, uBlock);
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00001D34 File Offset: 0x00001134
	internal static uint L_CalcConvertSize(int nInWidth, int nInBitsPixel, int nOutWidth, int nOutBitsPixel)
	{
		return LtKrnExports.L_CalcConvertSize(nInWidth, nInBitsPixel, nOutWidth, nOutBitsPixel);
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00001D4C File Offset: 0x0000114C
	internal unsafe static int L_CompareBitmapToPalette(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CompareBitmapToPalette((void*)pBitmap, (void*)pPalette, uColors);
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00001D64 File Offset: 0x00001164
	internal unsafe static int L_CopyGrayParams(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, int bAllocCopyOfLUT)
	{
		return LtKrnExports.L_CopyGrayParams((void*)pDstBitmap, (void*)pSrcBitmap, bAllocCopyOfLUT);
	}

	// Token: 0x060000BC RID: 188 RVA: 0x00001D7C File Offset: 0x0000117C
	internal unsafe static int L_CopyPlaybackParms(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc)
	{
		return LtKrnExports.L_CopyPlaybackParms((void*)pBitmapDst, (void*)pBitmapSrc);
	}

	// Token: 0x060000BD RID: 189 RVA: 0x00001D90 File Offset: 0x00001190
	internal static int L_CosValue(int nAngle)
	{
		return LtKrnExports.L_CosValue(nAngle);
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00001DA4 File Offset: 0x000011A4
	internal unsafe static int L_CreateBitmapFixedPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateBitmapFixedPalette((void*)pBitmap);
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00001DB8 File Offset: 0x000011B8
	internal unsafe static int L_CreateBitmapGrayPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateBitmapGrayPalette((void*)pBitmap);
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00001DCC File Offset: 0x000011CC
	internal unsafe static tagRGBQUAD* L_CreateFixedPalette(uint uBitsPerPixel)
	{
		return LtKrnExports.L_CreateFixedPalette(uBitsPerPixel);
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00001DE0 File Offset: 0x000011E0
	internal unsafe static tagRGBQUAD* L_CreateGrayPalette(uint uBitsPerPixel)
	{
		return LtKrnExports.L_CreateGrayPalette(uBitsPerPixel);
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00001DF4 File Offset: 0x000011F4
	internal unsafe static void* L_CreatePalette(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreatePalette((void*)pPalette, uColors);
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00001E08 File Offset: 0x00001208
	internal unsafe static int L_SetBitmapNewPalette(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, int nColors)
	{
		return LtKrnExports.L_SetBitmapNewPalette((void*)pBitmap, (void*)pPalette, nColors);
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x00001E20 File Offset: 0x00001220
	internal unsafe static tagRGBQUAD* L_CreateNewPalette(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreateNewPalette((void*)pPalette, uColors);
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00001E34 File Offset: 0x00001234
	internal unsafe static HPALETTE__* L_CreateSystemPalette()
	{
		return LtKrnExports.L_CreateSystemPalette();
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x00001E48 File Offset: 0x00001248
	internal unsafe static uint L_GetNearestPaletteIndex(_BITMAPHANDLE* pBitmap, uint crColor)
	{
		return LtKrnExports.L_GetNearestPaletteIndex((void*)pBitmap, crColor);
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00001E5C File Offset: 0x0000125C
	internal unsafe static int L_DupBitmapNewDim(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int nNewWidth, int nNewHeight, int nBitsPerPixel, uint ulFlags)
	{
		return LtKrnExports.L_DupBitmapNewDim((void*)pDstBitmap, (void*)pSrcBitmap, uStructSize, nNewWidth, nNewHeight, nBitsPerPixel, ulFlags);
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x00001E78 File Offset: 0x00001278
	internal unsafe static void L_FilterIO(method* ppOpenFile, method* ppReadFile, method* ppWriteFile, method* ppSeekFile, method* ppCloseFile, void** ppOpenUserData, void** ppReadUserData, void** ppWriteUserData, void** ppSeekUserData, void** ppCloseUserData)
	{
		LtKrnExports.L_FilterIO((void**)ppOpenFile, (void**)ppReadFile, (void**)ppWriteFile, (void**)ppSeekFile, (void**)ppCloseFile, ppOpenUserData, ppReadUserData, ppWriteUserData, ppSeekUserData, ppCloseUserData);
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x00001E9C File Offset: 0x0000129C
	internal unsafe static void L_GetFilterIOData(void** ppOpenData, void** ppReadData, void** ppWriteData, void** ppSeekData, void** ppCloseData)
	{
		LtKrnExports.L_GetFilterIOData(ppOpenData, ppReadData, ppWriteData, ppSeekData, ppCloseData);
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00001EB4 File Offset: 0x000012B4
	internal unsafe static uint L_FindPaletteIndex(tagRGBQUAD* pPalette, uint uColors, uint uRed, uint uGreen, uint uBlue)
	{
		return LtKrnExports.L_FindPaletteIndex((void*)pPalette, uColors, uRed, uGreen, uBlue);
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00001ECC File Offset: 0x000012CC
	internal unsafe static int L_FlipCompressedBuffer(ushort* pSrcBuffer, ushort* pDestBuffer, uint nLines)
	{
		return LtKrnExports.L_FlipCompressedBuffer(pSrcBuffer, pDestBuffer, nLines);
	}

	// Token: 0x060000CC RID: 204 RVA: 0x00001EE4 File Offset: 0x000012E4
	internal unsafe static int L_FreeDuplicateBitmap(_BITMAPHANDLE* pBitmap, uint ulFlags)
	{
		return LtKrnExports.L_FreeDuplicateBitmap((void*)pBitmap, ulFlags);
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00001EF8 File Offset: 0x000012F8
	internal unsafe static void L_FreeGrayParams(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_FreeGrayParams((void*)pBitmap);
	}

	// Token: 0x060000CE RID: 206 RVA: 0x00001F0C File Offset: 0x0000130C
	internal unsafe static byte* L_Get1BitOnTable()
	{
		return LtKrnExports.L_Get1BitOnTable();
	}

	// Token: 0x060000CF RID: 207 RVA: 0x00001F20 File Offset: 0x00001320
	internal unsafe static int L_GetBitmapColorCountExt(_BITMAPHANDLE* pBitmap, uint* puCount, tagRGBQUAD* pColors)
	{
		return LtKrnExports.L_GetBitmapColorCountExt((void*)pBitmap, puCount, (void*)pColors);
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00001F38 File Offset: 0x00001338
	internal unsafe static int L_GetChangeViewPerspectiveParams(int nSrcViewPerspective, int nDstViewPerspective, int* pbSrcFlip, int* pnAngle)
	{
		return LtKrnExports.L_GetChangeViewPerspectiveParams(nSrcViewPerspective, nDstViewPerspective, pbSrcFlip, pnAngle);
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00001F50 File Offset: 0x00001350
	internal unsafe static int L_ChangeRectViewPerspective(int nSrcViewPerspective, int nSrcWidth, int nSrcHeight, int nDestViewPerspective, void* lprc)
	{
		return LtKrnExports.L_ChangeRectViewPerspective(nSrcViewPerspective, nSrcWidth, nSrcHeight, nDestViewPerspective, lprc);
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00001F68 File Offset: 0x00001368
	internal static int L_GetDefaultXResolution()
	{
		return LtKrnExports.L_GetDefaultXResolution();
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00001F7C File Offset: 0x0000137C
	internal static int L_GetDefaultYResolution()
	{
		return LtKrnExports.L_GetDefaultYResolution();
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x00001F90 File Offset: 0x00001390
	internal unsafe static void L_GetGrayParams(int nSrcBits, int nDestBits, int nLowBit, int nHighBit, int* pValidBits, uint* pMask16, int* pShiftRight)
	{
		LtKrnExports.L_GetGrayParams(nSrcBits, nDestBits, nLowBit, nHighBit, pValidBits, pMask16, pShiftRight);
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x00001FAC File Offset: 0x000013AC
	internal unsafe static uint L_GetPaletteEntries(HPALETTE__* hPalette, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetPaletteEntries((void*)hPalette, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x00001FC4 File Offset: 0x000013C4
	internal unsafe static uint L_GetBitmapPaletteEntries(_BITMAPHANDLE* pBitmap, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetBitmapPaletteEntries((void*)pBitmap, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x00001FDC File Offset: 0x000013DC
	internal unsafe static uint L_GetPaletteSize(HPALETTE__* hPalette)
	{
		return LtKrnExports.L_GetPaletteSize((void*)hPalette);
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x00001FF0 File Offset: 0x000013F0
	internal unsafe static int L_GrowBitmapHeap(_BITMAPHANDLE* pBitmap, ulong uSize)
	{
		return LtKrnExports.L_GrowBitmapHeap((void*)pBitmap, uSize);
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x00002004 File Offset: 0x00001404
	internal unsafe static void L_InitGrayParams(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_InitGrayParams((void*)pBitmap);
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00002018 File Offset: 0x00001418
	internal unsafe static int L_IntChangeBitmapViewPerspective(_BITMAPHANDLE* pDestBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int ViewPerspective, uint uFlags)
	{
		return LtKrnExports.L_IntChangeBitmapViewPerspective((void*)pDestBitmap, (void*)pSrcBitmap, uStructSize, ViewPerspective, uFlags);
	}

	// Token: 0x060000DB RID: 219 RVA: 0x00002030 File Offset: 0x00001430
	internal unsafe static int L_IntFlipBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntFlipBitmap((void*)pBitmap);
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00002044 File Offset: 0x00001444
	internal unsafe static tagRGBQUAD* L_IntGetFixedPalette(int nBitsPerPixel)
	{
		return LtKrnExports.L_IntGetFixedPalette(nBitsPerPixel);
	}

	// Token: 0x060000DD RID: 221 RVA: 0x00002058 File Offset: 0x00001458
	internal unsafe static tagRGBQUAD* L_IntGetNetscapePalette()
	{
		return LtKrnExports.L_IntGetNetscapePalette();
	}

	// Token: 0x060000DE RID: 222 RVA: 0x0000206C File Offset: 0x0000146C
	internal unsafe static int L_IntReverseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntReverseBitmap((void*)pBitmap);
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00002080 File Offset: 0x00001480
	internal unsafe static int L_IntRotateBitmap(_BITMAPHANDLE* pBitmap, int nAngle, uint uFlags, uint crFill, int nStatusStart, int nStatusStop, float fxCenter, float fyCenter)
	{
		return LtKrnExports.L_IntRotateBitmap((void*)pBitmap, nAngle, uFlags, crFill, nStatusStart, nStatusStop, fxCenter, fyCenter);
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x000020A0 File Offset: 0x000014A0
	internal unsafe static int L_IntFlipBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntFlipBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x000020B4 File Offset: 0x000014B4
	internal unsafe static int L_IntRotateBitmapViewPerspective(_BITMAPHANDLE* pBitmap, int degrees)
	{
		return LtKrnExports.L_IntRotateBitmapViewPerspective((void*)pBitmap, degrees);
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x000020C8 File Offset: 0x000014C8
	internal unsafe static int L_IntReverseBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntReverseBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x000020DC File Offset: 0x000014DC
	internal unsafe static int L_MirrorLine(byte* pLine, uint Width, int BitsPerPixel)
	{
		return LtKrnExports.L_MirrorLine(pLine, Width, BitsPerPixel);
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x000020F4 File Offset: 0x000014F4
	internal unsafe static int L_MirrorFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtKrnExports.L_MirrorFromDIB((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x0000210C File Offset: 0x0000150C
	internal unsafe static int L_MirrorCompressedBuffer(ushort* pSrcBuffer, ushort* pDestBuffer, uint nLines)
	{
		return LtKrnExports.L_MirrorCompressedBuffer(pSrcBuffer, pDestBuffer, nLines);
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00002124 File Offset: 0x00001524
	internal unsafe static int L_OsClose(L_HFILE__* hFile, void* pUserData)
	{
		return LtKrnExports.L_OsClose((void*)hFile, pUserData);
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00002138 File Offset: 0x00001538
	internal unsafe static L_HFILE__* L_OsCreat(char* pFile, int nAttr)
	{
		return LtKrnExports.L_OsCreat(pFile, nAttr);
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x0000214C File Offset: 0x0000154C
	internal unsafe static int L_OsDelete(char* pFile)
	{
		return LtKrnExports.L_OsDelete(pFile);
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00002160 File Offset: 0x00001560
	internal unsafe static int L_OsSetFileSize(L_HFILE__* hFile, ulong uSize)
	{
		return LtKrnExports.L_OsSetFileSize((void*)hFile, uSize);
	}

	// Token: 0x060000EA RID: 234 RVA: 0x00002174 File Offset: 0x00001574
	internal unsafe static int L_OsGetTempName(char* pName)
	{
		return LtKrnExports.L_OsGetTempName(pName);
	}

	// Token: 0x060000EB RID: 235 RVA: 0x00002188 File Offset: 0x00001588
	internal unsafe static L_HFILE__* L_OsOpen(char* pFile, int mode, int share, void* pUserData)
	{
		return LtKrnExports.L_OsOpen(pFile, mode, share, pUserData);
	}

	// Token: 0x060000EC RID: 236 RVA: 0x000021A0 File Offset: 0x000015A0
	internal unsafe static uint L_OsRead(L_HFILE__* fd, byte* pBuffer, uint nSize, void* pUserData)
	{
		return LtKrnExports.L_OsRead((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000ED RID: 237 RVA: 0x000021B8 File Offset: 0x000015B8
	internal unsafe static ulong L_OsReadBig(L_HFILE__* fd, byte* pBuffer, ulong nSize, void* pUserData)
	{
		return LtKrnExports.L_OsReadBig((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EE RID: 238 RVA: 0x000021D0 File Offset: 0x000015D0
	internal unsafe static long L_OsSeek(L_HFILE__* fd, long pos, int origin, void* pUserData)
	{
		return LtKrnExports.L_OsSeek((void*)fd, pos, origin, pUserData);
	}

	// Token: 0x060000EF RID: 239 RVA: 0x000021E8 File Offset: 0x000015E8
	internal unsafe static uint L_OsWrite(L_HFILE__* fd, byte* pBuffer, uint nSize, void* pUserData)
	{
		return LtKrnExports.L_OsWrite((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00002200 File Offset: 0x00001600
	internal unsafe static ulong L_OsWriteBig(L_HFILE__* fd, byte* pBuffer, ulong nSize, void* pUserData)
	{
		return LtKrnExports.L_OsWriteBig((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x00002218 File Offset: 0x00001618
	internal unsafe static int L_PutBitmapRowSegments(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, uint* pSegments, uint uSegmentCount, int fPreserveAlpha)
	{
		return LtKrnExports.L_PutBitmapRowSegments((void*)pBitmap, pBuffer, nRow, nCol, pSegments, uSegmentCount, fPreserveAlpha);
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x00002234 File Offset: 0x00001634
	internal unsafe static int L_RedirectedClose(L_HFILE__* fd)
	{
		return LtKrnExports.L_RedirectedClose((void*)fd);
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00002248 File Offset: 0x00001648
	internal unsafe static L_HFILE__* L_RedirectedOpen(char* pFile, int mode, int share)
	{
		return LtKrnExports.L_RedirectedOpen(pFile, mode, share);
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x00002260 File Offset: 0x00001660
	internal unsafe static uint L_RedirectedRead(L_HFILE__* fd, byte* pBuffer, uint nSize)
	{
		return LtKrnExports.L_RedirectedRead((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x00002278 File Offset: 0x00001678
	internal unsafe static ulong L_RedirectedReadBig(L_HFILE__* fd, byte* pBuffer, ulong nSize)
	{
		return LtKrnExports.L_RedirectedReadBig((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x00002290 File Offset: 0x00001690
	internal unsafe static long L_RedirectedSeek(L_HFILE__* fd, long pos, int origin)
	{
		return LtKrnExports.L_RedirectedSeek((void*)fd, pos, origin);
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x000022A8 File Offset: 0x000016A8
	internal unsafe static uint L_RedirectedWrite(L_HFILE__* fd, byte* pBuffer, uint nSize)
	{
		return LtKrnExports.L_RedirectedWrite((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x000022C0 File Offset: 0x000016C0
	internal unsafe static ulong L_RedirectedWriteBig(L_HFILE__* fd, byte* pBuffer, ulong nSize)
	{
		return LtKrnExports.L_RedirectedWriteBig((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x000022D8 File Offset: 0x000016D8
	internal unsafe static int L_CopyFile(char* pExistingFile, char* pNewFile, int bFailIfExists)
	{
		return LtKrnExports.L_CopyFile(pExistingFile, pNewFile, bFailIfExists);
	}

	// Token: 0x060000FA RID: 250 RVA: 0x000022F0 File Offset: 0x000016F0
	internal static int L_OsGetLastError(int nDefaultError)
	{
		return LtKrnExports.L_OsGetLastError(nDefaultError);
	}

	// Token: 0x060000FB RID: 251 RVA: 0x00002304 File Offset: 0x00001704
	internal unsafe static int L_ResampleBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_ResampleBitmap((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060000FC RID: 252 RVA: 0x0000231C File Offset: 0x0000171C
	internal unsafe static int L_ResampleBitmapInt(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pNewBitmap, uint uStructSize)
	{
		return LtKrnExports.L_ResampleBitmapInt((void*)pBitmap, (void*)pNewBitmap, uStructSize);
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00002334 File Offset: 0x00001734
	internal unsafe static int L_BicubicResampleBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_BicubicResampleBitmap((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060000FE RID: 254 RVA: 0x0000234C File Offset: 0x0000174C
	internal unsafe static int L_BicubicResampleBitmapInt(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pNewBitmap, uint uStructSize)
	{
		return LtKrnExports.L_BicubicResampleBitmapInt((void*)pBitmap, (void*)pNewBitmap, uStructSize);
	}

	// Token: 0x060000FF RID: 255 RVA: 0x00002364 File Offset: 0x00001764
	internal unsafe static int L_RotateBuffer90(byte* pSrcBuffer, byte* pDstBuffer, int fClockwise, uint uWidth, uint uHeight, uint uBitsPerPixel)
	{
		return LtKrnExports.L_RotateBuffer90(pSrcBuffer, pDstBuffer, fClockwise, uWidth, uHeight, uBitsPerPixel);
	}

	// Token: 0x06000100 RID: 256 RVA: 0x00002380 File Offset: 0x00001780
	internal unsafe static int L_RotateBuffer180(byte* pSrcBuffer, byte* pDstBuffer, uint uWidth, uint uHeight, uint uBitsPerPixel)
	{
		return LtKrnExports.L_RotateBuffer180(pSrcBuffer, pDstBuffer, uWidth, uHeight, uBitsPerPixel);
	}

	// Token: 0x06000101 RID: 257 RVA: 0x00002398 File Offset: 0x00001798
	internal unsafe static int L_TrimBitmapHeap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_TrimBitmapHeap((void*)pBitmap);
	}

	// Token: 0x06000102 RID: 258 RVA: 0x000023AC File Offset: 0x000017AC
	internal static int L_SetDefaultXResolution(int nXResolution)
	{
		return LtKrnExports.L_SetDefaultXResolution(nXResolution);
	}

	// Token: 0x06000103 RID: 259 RVA: 0x000023C0 File Offset: 0x000017C0
	internal static int L_SetDefaultYResolution(int nYResolution)
	{
		return LtKrnExports.L_SetDefaultYResolution(nYResolution);
	}

	// Token: 0x06000104 RID: 260 RVA: 0x000023D4 File Offset: 0x000017D4
	internal unsafe static uint L_SetPaletteEntries(HPALETTE__* hPalette, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_SetPaletteEntries((void*)hPalette, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x06000105 RID: 261 RVA: 0x000023EC File Offset: 0x000017EC
	internal static int L_SinValue(int nAngle)
	{
		return LtKrnExports.L_SinValue(nAngle);
	}

	// Token: 0x06000106 RID: 262 RVA: 0x00002400 File Offset: 0x00001800
	internal static uint L_SQRT(uint ulValue)
	{
		return LtKrnExports.L_SQRT(ulValue);
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00002414 File Offset: 0x00001814
	internal unsafe static int L_StartDitheringExt(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors, int nBitsPerPixel, uint* pMatchTable)
	{
		return LtKrnExports.L_StartDitheringExt((void*)pBitmap, (void*)pPalette, uColors, nBitsPerPixel, pMatchTable);
	}

	// Token: 0x06000108 RID: 264 RVA: 0x0000242C File Offset: 0x0000182C
	internal unsafe static void L_ReverseGetResizedScanLine(int BitsPerPixel, uint uOutBytes, int x0, int xS, int xr0, int xrS, byte* pSrc, byte* pDest, int nDestPixelsNeeded, int nDestWidth, int fxEnlarge)
	{
		LtKrnExports.L_ReverseGetResizedScanLine(BitsPerPixel, uOutBytes, x0, xS, xr0, xrS, pSrc, pDest, nDestPixelsNeeded, nDestWidth, fxEnlarge);
	}

	// Token: 0x06000109 RID: 265 RVA: 0x00002450 File Offset: 0x00001850
	internal unsafe static void L_GetResizedScanLine(int BitsPerPixel, uint uOutBytes, int x0, int xS, int xr0, int xrS, byte* pIn, byte* pDest, int nDestPixelsNeeded, int nDestWidth, int fxEnlarge)
	{
		LtKrnExports.L_GetResizedScanLine(BitsPerPixel, uOutBytes, x0, xS, xr0, xrS, pIn, pDest, nDestPixelsNeeded, nDestWidth, fxEnlarge);
	}

	// Token: 0x0600010A RID: 266 RVA: 0x00002474 File Offset: 0x00001874
	internal unsafe static int L_IsGrayScalePalette(tagRGBQUAD* pPalette, uint nColors)
	{
		return LtKrnExports.L_IsGrayScalePalette((void*)pPalette, nColors);
	}

	// Token: 0x0600010B RID: 267 RVA: 0x00002488 File Offset: 0x00001888
	internal unsafe static int L_RotateBitmap90(_BITMAPHANDLE* pBitmap, int fClockwise, int nStatusStart, int nStatusStop)
	{
		return LtKrnExports.L_RotateBitmap90((void*)pBitmap, fClockwise, nStatusStart, nStatusStop);
	}

	// Token: 0x0600010C RID: 268 RVA: 0x000024A0 File Offset: 0x000018A0
	internal static uint L_GetDefaultDithering()
	{
		return LtKrnExports.L_GetDefaultDithering();
	}

	// Token: 0x0600010D RID: 269 RVA: 0x000024B4 File Offset: 0x000018B4
	internal unsafe static int L_StartRedirectToBuffer(void** ppHandle, L_HFILE__** phFile, uint uFlags, byte* pBuffer, ulong dwBufferSize)
	{
		return LtKrnExports.L_StartRedirectToBuffer(ppHandle, (void**)phFile, uFlags, pBuffer, dwBufferSize);
	}

	// Token: 0x0600010E RID: 270 RVA: 0x000024CC File Offset: 0x000018CC
	internal unsafe static int L_StopRedirectToBuffer(void* pvData, byte** ppBuffer, ulong* pBufferSize)
	{
		return LtKrnExports.L_StopRedirectToBuffer(pvData, ppBuffer, pBufferSize);
	}

	// Token: 0x0600010F RID: 271 RVA: 0x000024E4 File Offset: 0x000018E4
	internal unsafe static int L_UpdateBitmapSize(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_UpdateBitmapSize((void*)pBitmap);
	}

	// Token: 0x06000110 RID: 272 RVA: 0x000024F8 File Offset: 0x000018F8
	internal unsafe static int L_CreateBitmapListOptPal(HBITMAPLIST__* hList, tagRGBQUAD* pPalette, uint* puColors, uint** ppMatchTable, int* pbGenerated)
	{
		return LtKrnExports.L_CreateBitmapListOptPal((void*)hList, (void*)pPalette, puColors, ppMatchTable, pbGenerated);
	}

	// Token: 0x06000111 RID: 273 RVA: 0x00002510 File Offset: 0x00001910
	internal static uint L_TlsAlloc()
	{
		return LtKrnExports.L_TlsAlloc();
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00002524 File Offset: 0x00001924
	internal unsafe static int L_TlsSetValue(uint dwIndex, void* pValue)
	{
		return LtKrnExports.L_TlsSetValue(dwIndex, pValue);
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00002538 File Offset: 0x00001938
	internal unsafe static void* L_TlsGetValue(uint dwIndex)
	{
		return LtKrnExports.L_TlsGetValue(dwIndex);
	}

	// Token: 0x06000114 RID: 276 RVA: 0x0000254C File Offset: 0x0000194C
	internal static int L_TlsFree(uint dwIndex)
	{
		return LtKrnExports.L_TlsFree(dwIndex);
	}

	// Token: 0x06000115 RID: 277 RVA: 0x00002560 File Offset: 0x00001960
	internal unsafe static int L_DeleteLeadRgn(void* pRgn)
	{
		return LtKrnExports.L_DeleteLeadRgn(pRgn);
	}

	// Token: 0x06000116 RID: 278 RVA: 0x00002574 File Offset: 0x00001974
	internal unsafe static int L_KrnSizeBitmapRgn(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_KrnSizeBitmapRgn((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x06000117 RID: 279 RVA: 0x0000258C File Offset: 0x0000198C
	internal unsafe static int L_GetDisDispatch(void* pDispatchPtr)
	{
		return LtKrnExports.L_GetDisDispatch(pDispatchPtr);
	}

	// Token: 0x06000118 RID: 280 RVA: 0x000025A0 File Offset: 0x000019A0
	internal unsafe static int L_SetDisDispatch(void* pDispatchPtr)
	{
		return LtKrnExports.L_SetDisDispatch(pDispatchPtr);
	}

	// Token: 0x06000119 RID: 281 RVA: 0x000025B4 File Offset: 0x000019B4
	internal static void L_ResetDisDispatch()
	{
		LtKrnExports.L_ResetDisDispatch();
	}

	// Token: 0x0600011A RID: 282 RVA: 0x000025C8 File Offset: 0x000019C8
	internal unsafe static void L_SetRowAlphaValues(int nBitsPerPixel, byte* pRow, uint uBytesPerLine, ushort uAlpha)
	{
		LtKrnExports.L_SetRowAlphaValues(nBitsPerPixel, pRow, uBytesPerLine, uAlpha);
	}

	// Token: 0x0600011B RID: 283 RVA: 0x000025E0 File Offset: 0x000019E0
	internal unsafe static void L_ConvertToPremultipliedAlpha(int nBitsPerPixel, byte* pRow, uint uBytesPerLine)
	{
		LtKrnExports.L_ConvertToPremultipliedAlpha(nBitsPerPixel, pRow, uBytesPerLine);
	}

	// Token: 0x0600011C RID: 284 RVA: 0x000025F8 File Offset: 0x000019F8
	internal unsafe static void L_ConvertFromPremultipliedAlpha(int nBitsPerPixel, byte* pRow, uint uBytesPerLine)
	{
		LtKrnExports.L_ConvertFromPremultipliedAlpha(nBitsPerPixel, pRow, uBytesPerLine);
	}

	// Token: 0x0600011D RID: 285 RVA: 0x00002610 File Offset: 0x00001A10
	internal unsafe static int L_AccessBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_AccessBitmap((void*)pBitmap);
	}

	// Token: 0x0600011E RID: 286 RVA: 0x00002624 File Offset: 0x00001A24
	internal unsafe static int L_AllocateBitmap(_BITMAPHANDLE* pBitmap, uint uMemory)
	{
		return LtKrnExports.L_AllocateBitmap((void*)pBitmap, uMemory);
	}

	// Token: 0x0600011F RID: 287 RVA: 0x00002638 File Offset: 0x00001A38
	internal unsafe static int L_ChangeBitmapHeight(_BITMAPHANDLE* pBitmap, int nHeight)
	{
		return LtKrnExports.L_ChangeBitmapHeight((void*)pBitmap, nHeight);
	}

	// Token: 0x06000120 RID: 288 RVA: 0x0000264C File Offset: 0x00001A4C
	internal unsafe static int L_ChangeBitmapViewPerspective(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int ViewPerspective)
	{
		return LtKrnExports.L_ChangeBitmapViewPerspective((void*)pDstBitmap, (void*)pSrcBitmap, uStructSize, ViewPerspective);
	}

	// Token: 0x06000121 RID: 289 RVA: 0x00002664 File Offset: 0x00001A64
	internal unsafe static int L_ChangeFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtKrnExports.L_ChangeFromDIB((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x06000122 RID: 290 RVA: 0x0000267C File Offset: 0x00001A7C
	internal unsafe static void* L_ChangeToDIB(_BITMAPHANDLE* pBitmap, uint uType)
	{
		return LtKrnExports.L_ChangeToDIB((void*)pBitmap, uType);
	}

	// Token: 0x06000123 RID: 291 RVA: 0x00002690 File Offset: 0x00001A90
	internal unsafe static int L_ClearBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ClearBitmap((void*)pBitmap);
	}

	// Token: 0x06000124 RID: 292 RVA: 0x000026A4 File Offset: 0x00001AA4
	internal unsafe static int L_ClearNegativePixels(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ClearNegativePixels((void*)pBitmap);
	}

	// Token: 0x06000125 RID: 293 RVA: 0x000026B8 File Offset: 0x00001AB8
	internal unsafe static int L_ColorResBitmap(_BITMAPHANDLE* pBitmapSrc, _BITMAPHANDLE* pBitmapDst, uint uStructSize, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors, method pfnCallback, void* pUserData)
	{
		return LtKrnExports.L_ColorResBitmap((void*)pBitmapSrc, (void*)pBitmapDst, uStructSize, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors, pfnCallback, pUserData);
	}

	// Token: 0x06000126 RID: 294 RVA: 0x000026DC File Offset: 0x00001ADC
	internal unsafe static int L_ColorResBitmapList(HBITMAPLIST__* hList, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors)
	{
		return LtKrnExports.L_ColorResBitmapList((void*)hList, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors);
	}

	// Token: 0x06000127 RID: 295 RVA: 0x000026F8 File Offset: 0x00001AF8
	internal unsafe static int L_ColorResBitmapListExt(HBITMAPLIST__* hList, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors, method pfnCallback, void* pUserData)
	{
		return LtKrnExports.L_ColorResBitmapListExt((void*)hList, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors, pfnCallback, pUserData);
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00002718 File Offset: 0x00001B18
	internal unsafe static int L_CompressRow(ushort* pRunBuffer, byte* pBuffer, int nCol, int nWidth)
	{
		return LtKrnExports.L_CompressRow(pRunBuffer, pBuffer, nCol, nWidth);
	}

	// Token: 0x06000129 RID: 297 RVA: 0x00002730 File Offset: 0x00001B30
	internal unsafe static int L_CompressRows(ushort* pRunBuffer, byte* pBuffer, uint nWidth, uint nRows)
	{
		return LtKrnExports.L_CompressRows(pRunBuffer, pBuffer, nWidth, nRows);
	}

	// Token: 0x0600012A RID: 298 RVA: 0x00002748 File Offset: 0x00001B48
	internal unsafe static int L_ConvertBuffer(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst)
	{
		return LtKrnExports.L_ConvertBuffer(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, (void*)pPaletteSrc, (void*)pPaletteDst);
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00002768 File Offset: 0x00001B68
	internal unsafe static int L_ConvertBufferExt(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, uint uFlags, int uLowBit, int uHighBit)
	{
		return LtKrnExports.L_ConvertBufferExt(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, (void*)pPaletteSrc, (void*)pPaletteDst, uFlags, uLowBit, uHighBit);
	}

	// Token: 0x0600012C RID: 300 RVA: 0x0000278C File Offset: 0x00001B8C
	internal unsafe static int L_ConvertBufferExt2(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, tagL_RGBQUAD16* pPaletteSrc16, tagL_RGBQUAD16* pPaletteDst16, uint uFlags, int uLowBit, int uHighBit)
	{
		return LtKrnExports.L_ConvertBufferExt2(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, pPaletteSrc, pPaletteDst, pPaletteSrc16, pPaletteDst16, uFlags, uLowBit, uHighBit);
	}

	// Token: 0x0600012D RID: 301 RVA: 0x000027B4 File Offset: 0x00001BB4
	internal unsafe static int L_ConvertBufferExt3(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, tagL_RGBQUAD16* pPaletteSrc16, tagL_RGBQUAD16* pPaletteDst16, uint uFlags, int uLowBit, int uHighBit, uint crTransparency)
	{
		return LtKrnExports.L_ConvertBufferExt3(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, pPaletteSrc, pPaletteDst, pPaletteSrc16, pPaletteDst16, uFlags, uLowBit, uHighBit, crTransparency);
	}

	// Token: 0x0600012E RID: 302 RVA: 0x000027E0 File Offset: 0x00001BE0
	internal unsafe static int L_ConvertFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, tagBITMAPINFO* pInfo, byte* pBits)
	{
		return LtKrnExports.L_ConvertFromDIB((void*)pBitmap, uStructSize, (void*)pInfo, pBits);
	}

	// Token: 0x0600012F RID: 303 RVA: 0x000027F8 File Offset: 0x00001BF8
	internal unsafe static void* L_ConvertToDIB(_BITMAPHANDLE* pBitmap, uint uType)
	{
		return LtKrnExports.L_ConvertToDIB((void*)pBitmap, uType);
	}

	// Token: 0x06000130 RID: 304 RVA: 0x0000280C File Offset: 0x00001C0C
	internal unsafe static int L_CopyBitmap(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize)
	{
		return LtKrnExports.L_CopyBitmap((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize);
	}

	// Token: 0x06000131 RID: 305 RVA: 0x00002824 File Offset: 0x00001C24
	internal unsafe static int L_CopyBitmap2(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, uint uMemory)
	{
		return LtKrnExports.L_CopyBitmap2((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, uMemory);
	}

	// Token: 0x06000132 RID: 306 RVA: 0x0000283C File Offset: 0x00001C3C
	internal unsafe static int L_CopyBitmapData(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc)
	{
		return LtKrnExports.L_CopyBitmapData((void*)pBitmapDst, (void*)pBitmapSrc);
	}

	// Token: 0x06000133 RID: 307 RVA: 0x00002850 File Offset: 0x00001C50
	internal unsafe static int L_CopyBitmapHandle(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize)
	{
		return LtKrnExports.L_CopyBitmapHandle((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize);
	}

	// Token: 0x06000134 RID: 308 RVA: 0x00002868 File Offset: 0x00001C68
	internal unsafe static int L_CopyBitmapListItems(HBITMAPLIST__** phList, HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_CopyBitmapListItems((void**)phList, (void*)hList, uIndex, uCount);
	}

	// Token: 0x06000135 RID: 309 RVA: 0x00002880 File Offset: 0x00001C80
	internal unsafe static int L_CopyBitmapRect(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight)
	{
		return LtKrnExports.L_CopyBitmapRect((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, nCol, nRow, uWidth, uHeight);
	}

	// Token: 0x06000136 RID: 310 RVA: 0x0000289C File Offset: 0x00001C9C
	internal unsafe static int L_CopyBitmapRect2(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight, uint uMemory)
	{
		return LtKrnExports.L_CopyBitmapRect2((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, nCol, nRow, uWidth, uHeight, uMemory);
	}

	// Token: 0x06000137 RID: 311 RVA: 0x000028BC File Offset: 0x00001CBC
	internal unsafe static int L_CreateBitmap(_BITMAPHANDLE* pBitmap, uint uStructSize, uint uMemory, uint uWidth, uint uHeight, uint uBitsPerPixel, uint uOrder, tagRGBQUAD* pPalette, uint uViewPerspective, byte* pData, ulong dwSize)
	{
		return LtKrnExports.L_CreateBitmap((void*)pBitmap, uStructSize, uMemory, uWidth, uHeight, uBitsPerPixel, uOrder, (void*)pPalette, uViewPerspective, pData, dwSize);
	}

	// Token: 0x06000138 RID: 312 RVA: 0x000028E0 File Offset: 0x00001CE0
	internal unsafe static int L_VersionInfo(_VERSIONINFO* pVersionInfo, uint uStructSize)
	{
		return LtKrnExports.L_VersionInfo(pVersionInfo, uStructSize);
	}

	// Token: 0x06000139 RID: 313 RVA: 0x000028F4 File Offset: 0x00001CF4
	internal unsafe static int L_CreateBitmapList(HBITMAPLIST__** phList)
	{
		return LtKrnExports.L_CreateBitmapList((void**)phList);
	}

	// Token: 0x0600013A RID: 314 RVA: 0x00002908 File Offset: 0x00001D08
	internal unsafe static uint* L_CreateUserMatchTable(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreateUserMatchTable((void*)pPalette, uColors);
	}

	// Token: 0x0600013B RID: 315 RVA: 0x0000291C File Offset: 0x00001D1C
	internal static int L_DefaultDithering(uint uMethod)
	{
		return LtKrnExports.L_DefaultDithering(uMethod);
	}

	// Token: 0x0600013C RID: 316 RVA: 0x00002930 File Offset: 0x00001D30
	internal unsafe static int L_DeleteBitmapListItems(HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_DeleteBitmapListItems((void*)hList, uIndex, uCount);
	}

	// Token: 0x0600013D RID: 317 RVA: 0x00002948 File Offset: 0x00001D48
	internal unsafe static int L_DestroyBitmapList(HBITMAPLIST__* hList)
	{
		return LtKrnExports.L_DestroyBitmapList((void*)hList);
	}

	// Token: 0x0600013E RID: 318 RVA: 0x0000295C File Offset: 0x00001D5C
	internal unsafe static int L_DitherLine(_BITMAPHANDLE* pBitmap, byte* pBufferSrc, byte* pBufferDst)
	{
		return LtKrnExports.L_DitherLine((void*)pBitmap, pBufferSrc, pBufferDst);
	}

	// Token: 0x0600013F RID: 319 RVA: 0x00002974 File Offset: 0x00001D74
	internal unsafe static int L_CopyBitmapPalette(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap)
	{
		return LtKrnExports.L_CopyBitmapPalette((void*)pDstBitmap, (void*)pSrcBitmap);
	}

	// Token: 0x06000140 RID: 320 RVA: 0x00002988 File Offset: 0x00001D88
	internal unsafe static HPALETTE__* L_DupBitmapPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_DupBitmapPalette((void*)pBitmap);
	}

	// Token: 0x06000141 RID: 321 RVA: 0x0000299C File Offset: 0x00001D9C
	internal unsafe static HPALETTE__* L_DupPalette(HPALETTE__* hPalette)
	{
		return LtKrnExports.L_DupPalette((void*)hPalette);
	}

	// Token: 0x06000142 RID: 322 RVA: 0x000029B0 File Offset: 0x00001DB0
	internal unsafe static int L_ExpandRow(ushort* pRunBuffer, byte* pBuffer, uint nCol, int nWidth)
	{
		return LtKrnExports.L_ExpandRow(pRunBuffer, pBuffer, nCol, nWidth);
	}

	// Token: 0x06000143 RID: 323 RVA: 0x000029C8 File Offset: 0x00001DC8
	internal unsafe static int L_ExpandRows(ushort* pRun, byte* pBuffer, uint nWidth, uint nRows)
	{
		return LtKrnExports.L_ExpandRows(pRun, pBuffer, nWidth, nRows);
	}

	// Token: 0x06000144 RID: 324 RVA: 0x000029E0 File Offset: 0x00001DE0
	internal unsafe static int L_FillBitmap(_BITMAPHANDLE* pBitmap, uint crFill)
	{
		return LtKrnExports.L_FillBitmap((void*)pBitmap, crFill);
	}

	// Token: 0x06000145 RID: 325 RVA: 0x000029F4 File Offset: 0x00001DF4
	internal unsafe static int L_FillBitmap2(_BITMAPHANDLE* pBitmap, uint crFill, byte bAlpha)
	{
		return LtKrnExports.L_FillBitmap2((void*)pBitmap, crFill, bAlpha);
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00002A0C File Offset: 0x00001E0C
	internal unsafe static int L_FlipBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_FlipBitmap((void*)pBitmap);
	}

	// Token: 0x06000147 RID: 327 RVA: 0x00002A20 File Offset: 0x00001E20
	internal unsafe static void L_FreeBitmap(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_FreeBitmap((void*)pBitmap);
	}

	// Token: 0x06000148 RID: 328 RVA: 0x00002A34 File Offset: 0x00001E34
	internal unsafe static int L_FreeUserMatchTable(uint* pTable)
	{
		return LtKrnExports.L_FreeUserMatchTable(pTable);
	}

	// Token: 0x06000149 RID: 329 RVA: 0x00002A48 File Offset: 0x00001E48
	internal unsafe static int L_GetBitmapColors(_BITMAPHANDLE* pBitmap, int nIndex, int nCount, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetBitmapColors((void*)pBitmap, nIndex, nCount, (void*)pPalette);
	}

	// Token: 0x0600014A RID: 330 RVA: 0x00002A60 File Offset: 0x00001E60
	internal unsafe static int L_GetBitmapListCount(HBITMAPLIST__* hList, uint* puCount)
	{
		return LtKrnExports.L_GetBitmapListCount((void*)hList, puCount);
	}

	// Token: 0x0600014B RID: 331 RVA: 0x00002A74 File Offset: 0x00001E74
	internal unsafe static int L_GetBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap, uint uStructSize)
	{
		return LtKrnExports.L_GetBitmapListItem((void*)hList, uIndex, (void*)pBitmap, uStructSize);
	}

	// Token: 0x0600014C RID: 332 RVA: 0x00002A8C File Offset: 0x00001E8C
	internal unsafe static long L_GetBitmapRow(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, ulong uBytes)
	{
		return LtKrnExports.L_GetBitmapRow((void*)pBitmap, pBuffer, nRow, uBytes);
	}

	// Token: 0x0600014D RID: 333 RVA: 0x00002AA4 File Offset: 0x00001EA4
	internal unsafe static long L_GetBitmapRowCol(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetBitmapRowCol((void*)pBitmap, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x0600014E RID: 334 RVA: 0x00002ABC File Offset: 0x00001EBC
	internal unsafe static long L_GetBitmapRowColCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, int nRow, int nCol, ulong uWidth)
	{
		return LtKrnExports.L_GetBitmapRowColCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nCol, uWidth);
	}

	// Token: 0x0600014F RID: 335 RVA: 0x00002AD8 File Offset: 0x00001ED8
	internal unsafe static int L_GetBitmapRowCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, uint nRow, uint nLines)
	{
		return LtKrnExports.L_GetBitmapRowCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nLines);
	}

	// Token: 0x06000150 RID: 336 RVA: 0x00002AF0 File Offset: 0x00001EF0
	internal unsafe static int L_GetFixedPalette(tagRGBQUAD* pPalette, int nBitsPerPixel)
	{
		return LtKrnExports.L_GetFixedPalette((void*)pPalette, nBitsPerPixel);
	}

	// Token: 0x06000151 RID: 337 RVA: 0x00002B04 File Offset: 0x00001F04
	internal unsafe static uint L_GetPixelColor(_BITMAPHANDLE* pBitmap, int nRow, int nCol)
	{
		return LtKrnExports.L_GetPixelColor((void*)pBitmap, nRow, nCol);
	}

	// Token: 0x06000152 RID: 338 RVA: 0x00002B1C File Offset: 0x00001F1C
	internal unsafe static method L_GetStatusCallBack(void** ppUserData)
	{
		return LtKrnExports.L_GetStatusCallBack(ppUserData);
	}

	// Token: 0x06000153 RID: 339 RVA: 0x00002B30 File Offset: 0x00001F30
	internal unsafe static void L_SetStatusCallBack(method pfnCallback, void* pUserData, method* pfnOldCallback, void** ppOldUserData)
	{
		LtKrnExports.L_SetStatusCallBack(pfnCallback, pUserData, pfnOldCallback, ppOldUserData);
	}

	// Token: 0x06000154 RID: 340 RVA: 0x00002B48 File Offset: 0x00001F48
	internal unsafe static void L_SetAllocateBitmapCallback(method pfnCallback, void* pUserData, method* pfnOldCallback, void** ppOldUserData)
	{
		LtKrnExports.L_SetAllocateBitmapCallback(pfnCallback, pUserData, pfnOldCallback, ppOldUserData);
	}

	// Token: 0x06000155 RID: 341 RVA: 0x00002B60 File Offset: 0x00001F60
	internal unsafe static method L_GetCopyStatusCallBack(void** ppUserData)
	{
		return LtKrnExports.L_GetCopyStatusCallBack(ppUserData);
	}

	// Token: 0x06000156 RID: 342 RVA: 0x00002B74 File Offset: 0x00001F74
	internal unsafe static void L_SetCopyStatusCallBack(method pfnCallback, void* pUserData, method* pOldFunction, void** ppUserData)
	{
		LtKrnExports.L_SetCopyStatusCallBack(pfnCallback, pUserData, pOldFunction, ppUserData);
	}

	// Token: 0x06000157 RID: 343 RVA: 0x00002B8C File Offset: 0x00001F8C
	internal unsafe static void L_Gray32To16(int nWidth, uint* pInPixel, ushort* pOutPixel, uint uMask16, int nShiftRight, long nMinVal, long nMaxVal)
	{
		LtKrnExports.L_Gray32To16(nWidth, pInPixel, pOutPixel, uMask16, nShiftRight, nMinVal, nMaxVal);
	}

	// Token: 0x06000158 RID: 344 RVA: 0x00002BA8 File Offset: 0x00001FA8
	internal unsafe static void L_Gray32To8(int nWidth, uint* pInPixel, byte* pOutPixel, uint uMask16, int nShiftRight, long nMinVal, long nMaxVal)
	{
		LtKrnExports.L_Gray32To8(nWidth, pInPixel, pOutPixel, uMask16, nShiftRight, nMinVal, nMaxVal);
	}

	// Token: 0x06000159 RID: 345 RVA: 0x00002BC4 File Offset: 0x00001FC4
	internal unsafe static int L_GrayScaleBitmap(_BITMAPHANDLE* pBitmap, int nBitsPerPixel)
	{
		return LtKrnExports.L_GrayScaleBitmap((void*)pBitmap, nBitsPerPixel);
	}

	// Token: 0x0600015A RID: 346 RVA: 0x00002BD8 File Offset: 0x00001FD8
	internal unsafe static int L_InitBitmap(_BITMAPHANDLE* pBitmap, uint uStructSize, int nWidth, int nHeight, int nBitsPerPixel)
	{
		return LtKrnExports.L_InitBitmap((void*)pBitmap, uStructSize, nWidth, nHeight, nBitsPerPixel);
	}

	// Token: 0x0600015B RID: 347 RVA: 0x00002BF0 File Offset: 0x00001FF0
	internal unsafe static int L_InsertBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_InsertBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x0600015C RID: 348 RVA: 0x00002C08 File Offset: 0x00002008
	internal unsafe static int L_IsGrayScaleBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IsGrayScaleBitmap((void*)pBitmap);
	}

	// Token: 0x0600015D RID: 349 RVA: 0x00002C1C File Offset: 0x0000201C
	internal static int L_IsSupportLocked(uint uType)
	{
		return LtKrnExports.L_IsSupportLocked(uType);
	}

	// Token: 0x0600015E RID: 350 RVA: 0x00002C30 File Offset: 0x00002030
	internal unsafe static int L_PointFromBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, int* px, int* py)
	{
		return LtKrnExports.L_PointFromBitmap((void*)pBitmap, ViewPerspective, px, py);
	}

	// Token: 0x0600015F RID: 351 RVA: 0x00002C48 File Offset: 0x00002048
	internal unsafe static int L_PointToBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, int* px, int* py)
	{
		return LtKrnExports.L_PointToBitmap((void*)pBitmap, ViewPerspective, px, py);
	}

	// Token: 0x06000160 RID: 352 RVA: 0x00002C60 File Offset: 0x00002060
	internal unsafe static int L_PutBitmapColors(_BITMAPHANDLE* pBitmap, int nIndex, int nCount, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_PutBitmapColors((void*)pBitmap, nIndex, nCount, (void*)pPalette);
	}

	// Token: 0x06000161 RID: 353 RVA: 0x00002C78 File Offset: 0x00002078
	internal unsafe static long L_PutBitmapRow(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, ulong uBytes)
	{
		return LtKrnExports.L_PutBitmapRow((void*)pBitmap, pBuffer, nRow, uBytes);
	}

	// Token: 0x06000162 RID: 354 RVA: 0x00002C90 File Offset: 0x00002090
	internal unsafe static long L_PutBitmapRowCol(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_PutBitmapRowCol((void*)pBitmap, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x06000163 RID: 355 RVA: 0x00002CA8 File Offset: 0x000020A8
	internal unsafe static long L_PutBitmapRowColCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, int nRow, int nCol, uint uWidth)
	{
		return LtKrnExports.L_PutBitmapRowColCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nCol, uWidth);
	}

	// Token: 0x06000164 RID: 356 RVA: 0x00002CC4 File Offset: 0x000020C4
	internal unsafe static int L_PutBitmapRowCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, uint nRow, uint nLines)
	{
		return LtKrnExports.L_PutBitmapRowCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nLines);
	}

	// Token: 0x06000165 RID: 357 RVA: 0x00002CDC File Offset: 0x000020DC
	internal unsafe static int L_PutPixelColor(_BITMAPHANDLE* pBitmap, int nRow, int nCol, uint crColor)
	{
		return LtKrnExports.L_PutPixelColor((void*)pBitmap, nRow, nCol, crColor);
	}

	// Token: 0x06000166 RID: 358 RVA: 0x00002CF4 File Offset: 0x000020F4
	internal unsafe static int L_RectFromBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, tagRECT* lprc)
	{
		return LtKrnExports.L_RectFromBitmap((void*)pBitmap, ViewPerspective, (void*)lprc);
	}

	// Token: 0x06000167 RID: 359 RVA: 0x00002D0C File Offset: 0x0000210C
	internal unsafe static int L_RectToBitmap(_BITMAPHANDLE* pBitmap, int nViewPerspective, tagRECT* lprc)
	{
		return LtKrnExports.L_RectToBitmap((void*)pBitmap, nViewPerspective, (void*)lprc);
	}

	// Token: 0x06000168 RID: 360 RVA: 0x00002D24 File Offset: 0x00002124
	internal unsafe static void L_RedirectIO(method pfnOpen, method pfnRead, method pfnWrite, method pfnSeek, method pfnClose, void* pUserData)
	{
		LtKrnExports.L_RedirectIO(pfnOpen, pfnRead, pfnWrite, pfnSeek, pfnClose, pUserData);
	}

	// Token: 0x06000169 RID: 361 RVA: 0x00002D40 File Offset: 0x00002140
	internal unsafe static int L_ReleaseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReleaseBitmap((void*)pBitmap);
	}

	// Token: 0x0600016A RID: 362 RVA: 0x00002D54 File Offset: 0x00002154
	internal unsafe static int L_RemoveBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_RemoveBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x0600016B RID: 363 RVA: 0x00002D6C File Offset: 0x0000216C
	internal unsafe static int L_ReplaceBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pNewBitmap, _BITMAPHANDLE* pOldBitmap, uint uStructSize)
	{
		return LtKrnExports.L_ReplaceBitmapListItem((void*)hList, uIndex, (void*)pNewBitmap, (void*)pOldBitmap, uStructSize);
	}

	// Token: 0x0600016C RID: 364 RVA: 0x00002D84 File Offset: 0x00002184
	internal unsafe static int L_Resize(byte* pBuffer, int nRow, int nBitsPerPixel, int* pXSize, int* pYSize, void* pResizeData)
	{
		return LtKrnExports.L_Resize(pBuffer, nRow, nBitsPerPixel, pXSize, pYSize, pResizeData);
	}

	// Token: 0x0600016D RID: 365 RVA: 0x00002DA0 File Offset: 0x000021A0
	internal unsafe static int L_ResizeBitmap(_BITMAPHANDLE* pBitmapSrc, _BITMAPHANDLE* pDestBitmap, uint uFlags)
	{
		return LtKrnExports.L_ResizeBitmap((void*)pBitmapSrc, (void*)pDestBitmap, uFlags);
	}

	// Token: 0x0600016E RID: 366 RVA: 0x00002DB8 File Offset: 0x000021B8
	internal unsafe static int L_ReverseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReverseBitmap((void*)pBitmap);
	}

	// Token: 0x0600016F RID: 367 RVA: 0x00002DCC File Offset: 0x000021CC
	internal unsafe static int L_RotateBitmap(_BITMAPHANDLE* pBitmap, int nAngle, uint uFlags, uint crFill)
	{
		return LtKrnExports.L_RotateBitmap((void*)pBitmap, nAngle, uFlags, crFill);
	}

	// Token: 0x06000170 RID: 368 RVA: 0x00002DE4 File Offset: 0x000021E4
	internal unsafe static int L_RotateBitmapViewPerspective(_BITMAPHANDLE* pBitmap, int nAngle)
	{
		return LtKrnExports.L_RotateBitmapViewPerspective((void*)pBitmap, nAngle);
	}

	// Token: 0x06000171 RID: 369 RVA: 0x00002DF8 File Offset: 0x000021F8
	internal unsafe static int L_SetBitmapDataPointer(_BITMAPHANDLE* pBitmap, byte* pData, ulong dwSize)
	{
		return LtKrnExports.L_SetBitmapDataPointer((void*)pBitmap, pData, dwSize);
	}

	// Token: 0x06000172 RID: 370 RVA: 0x00002E10 File Offset: 0x00002210
	internal unsafe static int L_SetBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_SetBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000173 RID: 371 RVA: 0x00002E28 File Offset: 0x00002228
	internal unsafe static uint* L_SetUserMatchTable(uint* pTable)
	{
		return LtKrnExports.L_SetUserMatchTable(pTable);
	}

	// Token: 0x06000174 RID: 372 RVA: 0x00002E3C File Offset: 0x0000223C
	internal unsafe static int L_SizeBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight, uint uFlags)
	{
		return LtKrnExports.L_SizeBitmap((void*)pBitmap, nWidth, nHeight, uFlags);
	}

	// Token: 0x06000175 RID: 373 RVA: 0x00002E54 File Offset: 0x00002254
	internal unsafe static int L_StartDithering(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_StartDithering((void*)pBitmap, (void*)pPalette, uColors);
	}

	// Token: 0x06000176 RID: 374 RVA: 0x00002E6C File Offset: 0x0000226C
	internal unsafe static int L_StartResize(int nOldWidth, int nOldHeight, int nNewWidth, int nNewHeight, void** ppResizeData)
	{
		return LtKrnExports.L_StartResize(nOldWidth, nOldHeight, nNewWidth, nNewHeight, ppResizeData);
	}

	// Token: 0x06000177 RID: 375 RVA: 0x00002E84 File Offset: 0x00002284
	internal unsafe static int L_StopDithering(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_StopDithering((void*)pBitmap);
	}

	// Token: 0x06000178 RID: 376 RVA: 0x00002E98 File Offset: 0x00002298
	internal unsafe static int L_StopResize(void* pResizeData)
	{
		return LtKrnExports.L_StopResize(pResizeData);
	}

	// Token: 0x06000179 RID: 377 RVA: 0x00002EAC File Offset: 0x000022AC
	internal unsafe static uint L_TranslateBitmapColor(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint crColor)
	{
		return LtKrnExports.L_TranslateBitmapColor((void*)pBitmapDst, (void*)pBitmapSrc, crColor);
	}

	// Token: 0x0600017A RID: 378 RVA: 0x00002EC4 File Offset: 0x000022C4
	internal unsafe static int L_ToggleBitmapCompression(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ToggleBitmapCompression((void*)pBitmap);
	}

	// Token: 0x0600017B RID: 379 RVA: 0x00002ED8 File Offset: 0x000022D8
	internal unsafe static int L_TrimBitmap(_BITMAPHANDLE* pBitmap, int nCol, int nRow, uint uWidth, uint uHeight)
	{
		return LtKrnExports.L_TrimBitmap((void*)pBitmap, nCol, nRow, uWidth, uHeight);
	}

	// Token: 0x0600017C RID: 380 RVA: 0x00002EF0 File Offset: 0x000022F0
	internal unsafe static int L_SetLicenseFile(char* pszLicenseFile, char* pszDeveloperKey)
	{
		return LtKrnExports.L_SetLicenseFile(pszLicenseFile, pszDeveloperKey);
	}

	// Token: 0x0600017D RID: 381 RVA: 0x00002F04 File Offset: 0x00002304
	internal unsafe static int L_SetLicenseBuffer(byte* pLicenseBuffer, long nSize, char* pszDeveloperKey)
	{
		return LtKrnExports.L_SetLicenseBuffer(pLicenseBuffer, nSize, pszDeveloperKey);
	}

	// Token: 0x0600017E RID: 382 RVA: 0x00002F1C File Offset: 0x0000231C
	internal static int L_KernelHasExpired()
	{
		return LtKrnExports.L_KernelHasExpired();
	}

	// Token: 0x0600017F RID: 383 RVA: 0x00002F30 File Offset: 0x00002330
	internal unsafe static int L_IntInitLEADTOOLSData(int* exp_year, int* exp_month, int* exp_day, int bForce)
	{
		return LtKrnExports.L_IntInitLEADTOOLSData(exp_year, exp_month, exp_day, bForce);
	}

	// Token: 0x06000180 RID: 384 RVA: 0x00002F48 File Offset: 0x00002348
	internal unsafe static int L_FlipBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_FlipBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x06000181 RID: 385 RVA: 0x00002F5C File Offset: 0x0000235C
	internal unsafe static int L_ReverseBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReverseBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x06000182 RID: 386 RVA: 0x00002F70 File Offset: 0x00002370
	internal unsafe static int L_StartResizeBitmap(_BITMAPHANDLE* pBitmap, int nNewWidth, int nNewHeight, int nNewBits, tagRGBQUAD* pPalette, int nColors, uint uFlags, method pfnCallback, void* pCallbackData, void** ppResizeData)
	{
		return LtKrnExports.L_StartResizeBitmap((void*)pBitmap, nNewWidth, nNewHeight, nNewBits, (void*)pPalette, nColors, uFlags, pfnCallback, pCallbackData, ppResizeData);
	}

	// Token: 0x06000183 RID: 387 RVA: 0x00002F94 File Offset: 0x00002394
	internal unsafe static int L_GetResizedRowCol(void* pResizeData, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetResizedRowCol(pResizeData, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x06000184 RID: 388 RVA: 0x00002FAC File Offset: 0x000023AC
	internal unsafe static int L_StopResizeBitmap(void* pResizeData)
	{
		return LtKrnExports.L_StopResizeBitmap(pResizeData);
	}

	// Token: 0x06000185 RID: 389 RVA: 0x00002FC0 File Offset: 0x000023C0
	internal unsafe static int L_MoveBitmapListItems(HBITMAPLIST__** phList, HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_MoveBitmapListItems((void**)phList, (void*)hList, uIndex, uCount);
	}

	// Token: 0x06000186 RID: 390 RVA: 0x00002FD8 File Offset: 0x000023D8
	internal unsafe static int L_ChangeBitmapCompression(_BITMAPHANDLE* pBitmap, int nComp)
	{
		return LtKrnExports.L_ChangeBitmapCompression((void*)pBitmap, nComp);
	}

	// Token: 0x06000187 RID: 391 RVA: 0x00002FEC File Offset: 0x000023EC
	internal unsafe static int L_GetPixelData(_BITMAPHANDLE* pBitmap, void* pData, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetPixelData((void*)pBitmap, pData, nRow, nCol, uBytes);
	}

	// Token: 0x06000188 RID: 392 RVA: 0x00003004 File Offset: 0x00002404
	internal unsafe static int L_PutPixelData(_BITMAPHANDLE* pBitmap, void* pData, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_PutPixelData((void*)pBitmap, pData, nRow, nCol, uBytes);
	}

	// Token: 0x06000189 RID: 393 RVA: 0x0000301C File Offset: 0x0000241C
	internal static int L_SetDefaultMemoryType(uint uMemory)
	{
		return LtKrnExports.L_SetDefaultMemoryType(uMemory);
	}

	// Token: 0x0600018A RID: 394 RVA: 0x00003030 File Offset: 0x00002430
	internal unsafe static int L_GetDefaultMemoryType(uint* puMemory)
	{
		return LtKrnExports.L_GetDefaultMemoryType(puMemory);
	}

	// Token: 0x0600018B RID: 395 RVA: 0x00003044 File Offset: 0x00002444
	internal static int L_SetMemoryThresholds(int nTiledThreshold, long nMaxConvSize, long nTileSize, int nConvTiles, int nConvBuffers, uint uFlags)
	{
		return LtKrnExports.L_SetMemoryThresholds(nTiledThreshold, nMaxConvSize, nTileSize, nConvTiles, nConvBuffers, uFlags);
	}

	// Token: 0x0600018C RID: 396 RVA: 0x00003060 File Offset: 0x00002460
	internal unsafe static void L_GetMemoryThresholds(int* pnTiledThreshold, long* pnMaxConvSize, long* pnTileSize, int* pnConvTiles, int* pnConvBuffers)
	{
		LtKrnExports.L_GetMemoryThresholds(pnTiledThreshold, pnMaxConvSize, pnTileSize, pnConvTiles, pnConvBuffers);
	}

	// Token: 0x0600018D RID: 397 RVA: 0x00003078 File Offset: 0x00002478
	internal unsafe static int L_SetBitmapMemoryInfo(_BITMAPHANDLE* pBitmap, uint uMemory, long uTileSize, uint uTotalTiles, uint uConvTiles, uint uMaxTileViews, uint uTileViews, uint uFlags)
	{
		return LtKrnExports.L_SetBitmapMemoryInfo((void*)pBitmap, uMemory, uTileSize, uTotalTiles, uConvTiles, uMaxTileViews, uTileViews, uFlags);
	}

	// Token: 0x0600018E RID: 398 RVA: 0x00003098 File Offset: 0x00002498
	internal unsafe static int L_GetBitmapMemoryInfo(_BITMAPHANDLE* pBitmap, uint* puMemory, long* puTileSize, uint* puTotalTiles, uint* puConvTiles, uint* puMaxTileViews, uint* puTileViews)
	{
		return LtKrnExports.L_GetBitmapMemoryInfo((void*)pBitmap, puMemory, puTileSize, puTotalTiles, puConvTiles, puMaxTileViews, puTileViews);
	}

	// Token: 0x0600018F RID: 399 RVA: 0x000030B4 File Offset: 0x000024B4
	internal unsafe static int L_SetTempDirectory(char* pszTempDir)
	{
		return LtKrnExports.L_SetTempDirectory(pszTempDir);
	}

	// Token: 0x06000190 RID: 400 RVA: 0x000030C8 File Offset: 0x000024C8
	internal unsafe static int L_GetTempDirectory(char* pszTempDir, ulong uSize)
	{
		return LtKrnExports.L_GetTempDirectory(pszTempDir, uSize);
	}

	// Token: 0x06000191 RID: 401 RVA: 0x000030DC File Offset: 0x000024DC
	internal unsafe static int L_SetBitmapPalette(_BITMAPHANDLE* pBitmap, HPALETTE__* hPalette)
	{
		return LtKrnExports.L_SetBitmapPalette((void*)pBitmap, (void*)hPalette);
	}

	// Token: 0x06000192 RID: 402 RVA: 0x000030F0 File Offset: 0x000024F0
	internal unsafe static int L_ScrambleBitmap(_BITMAPHANDLE* pBitmap, int nColStart, int nRowStart, int nWidth, int nHeight, uint uKey, uint uFlags)
	{
		return LtKrnExports.L_ScrambleBitmap((void*)pBitmap, nColStart, nRowStart, nWidth, nHeight, uKey, uFlags);
	}

	// Token: 0x06000193 RID: 403 RVA: 0x0000310C File Offset: 0x0000250C
	internal unsafe static int L_CombineBitmapWarp(_BITMAPHANDLE* pBitmapDst, tagPOINT* ptDstArray, _BITMAPHANDLE* pBitmapSrc, tagPOINT ptSrc, int nSrcWidth, int nSrcHeight, uint uFlags)
	{
		return LtKrnExports.L_CombineBitmapWarp((void*)pBitmapDst, ptDstArray, (void*)pBitmapSrc, ptSrc, *(ref ptSrc + 4), nSrcWidth, nSrcHeight, uFlags);
	}

	// Token: 0x06000194 RID: 404 RVA: 0x00003130 File Offset: 0x00002530
	internal unsafe static int L_SetOverlayBitmap(_BITMAPHANDLE* pBitmap, int nIndex, _BITMAPHANDLE* pOverlayBitmap, uint uFlags)
	{
		return LtKrnExports.L_SetOverlayBitmap((void*)pBitmap, nIndex, (void*)pOverlayBitmap, uFlags);
	}

	// Token: 0x06000195 RID: 405 RVA: 0x00003148 File Offset: 0x00002548
	internal unsafe static int L_GetOverlayBitmap(_BITMAPHANDLE* pBitmap, int nIndex, _BITMAPHANDLE* pOverlayBitmap, uint uStructSize, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayBitmap((void*)pBitmap, nIndex, (void*)pOverlayBitmap, uStructSize, uFlags);
	}

	// Token: 0x06000196 RID: 406 RVA: 0x00003160 File Offset: 0x00002560
	internal unsafe static int L_SetOverlayAttributes(_BITMAPHANDLE* pBitmap, int nIndex, _OVERLAYATTRIBUTES* pOverlayAttributes, uint uFlags)
	{
		return LtKrnExports.L_SetOverlayAttributes((void*)pBitmap, nIndex, (void*)pOverlayAttributes, uFlags);
	}

	// Token: 0x06000197 RID: 407 RVA: 0x00003178 File Offset: 0x00002578
	internal unsafe static int L_GetOverlayAttributes(_BITMAPHANDLE* pBitmap, int nIndex, _OVERLAYATTRIBUTES* pOverlayAttributes, uint uStructSize, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayAttributes((void*)pBitmap, nIndex, (void*)pOverlayAttributes, uStructSize, uFlags);
	}

	// Token: 0x06000198 RID: 408 RVA: 0x00003190 File Offset: 0x00002590
	internal unsafe static int L_UpdateBitmapOverlayBits(_BITMAPHANDLE* pBitmap, int nIndex, uint uFlags)
	{
		return LtKrnExports.L_UpdateBitmapOverlayBits((void*)pBitmap, nIndex, uFlags);
	}

	// Token: 0x06000199 RID: 409 RVA: 0x000031A8 File Offset: 0x000025A8
	internal unsafe static int L_GetOverlayCount(_BITMAPHANDLE* pBitmap, uint* puCount, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayCount((void*)pBitmap, puCount, uFlags);
	}

	// Token: 0x0600019A RID: 410 RVA: 0x000031C0 File Offset: 0x000025C0
	internal unsafe static HDC__* L_CreateLeadDC(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateLeadDC((void*)pBitmap);
	}

	// Token: 0x0600019B RID: 411 RVA: 0x000031D4 File Offset: 0x000025D4
	internal unsafe static int L_DeleteLeadDC(HDC__* hDC)
	{
		return LtKrnExports.L_DeleteLeadDC((void*)hDC);
	}

	// Token: 0x0600019C RID: 412 RVA: 0x000031E8 File Offset: 0x000025E8
	internal unsafe static int L_GetBitmapAlpha(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pAlpha, uint uStructSize)
	{
		return LtKrnExports.L_GetBitmapAlpha((void*)pBitmap, (void*)pAlpha, uStructSize);
	}

	// Token: 0x0600019D RID: 413 RVA: 0x00003200 File Offset: 0x00002600
	internal unsafe static int L_SetBitmapAlpha(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pAlpha)
	{
		return LtKrnExports.L_SetBitmapAlpha((void*)pBitmap, (void*)pAlpha);
	}

	// Token: 0x0600019E RID: 414 RVA: 0x00003214 File Offset: 0x00002614
	internal unsafe static int L_SetBitmapAlphaValues(_BITMAPHANDLE* pBitmap, ushort uAlpha)
	{
		return LtKrnExports.L_SetBitmapAlphaValues((void*)pBitmap, uAlpha);
	}

	// Token: 0x0600019F RID: 415 RVA: 0x00003228 File Offset: 0x00002628
	internal unsafe static int L_ShearBitmap(_BITMAPHANDLE* pBitmap, int nAngle, int fHorizontal, uint crFill)
	{
		return LtKrnExports.L_ShearBitmap((void*)pBitmap, nAngle, fHorizontal, crFill);
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x00003240 File Offset: 0x00002640
	internal static int L_HasExpired()
	{
		return LtKrnExports.L_HasExpired();
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x00003254 File Offset: 0x00002654
	internal unsafe static char* L_SkipPath(char* path)
	{
		return LtKrnExports.L_SkipPath(path);
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x00003268 File Offset: 0x00002668
	internal unsafe static int L_IsMissingFile(char* apiDllName)
	{
		return LtKrnExports.L_IsMissingFile(apiDllName);
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x0000327C File Offset: 0x0000267C
	internal unsafe static int L_CombineBitmapKrn(_BITMAPHANDLE* pBitmapDst, int nXDst, int nYDst, int nWidth, int nHeight, _BITMAPHANDLE* pBitmapSrc, int nXSrc, int nYSrc, uint uFlags)
	{
		return LtKrnExports.L_CombineBitmapKrn((void*)pBitmapDst, nXDst, nYDst, nWidth, nHeight, (void*)pBitmapSrc, nXSrc, nYSrc, uFlags);
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x0000329C File Offset: 0x0000269C
	internal unsafe static int L_IntGetMinMaxValGray(_BITMAPHANDLE* pBitmap, long* pMinVal, long* pMaxVal)
	{
		return LtKrnExports.L_IntGetMinMaxValGray((void*)pBitmap, pMinVal, pMaxVal);
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x000032B4 File Offset: 0x000026B4
	internal static int L_IntCheckShutdown()
	{
		return LtKrnExports.L_IntCheckShutdown();
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x000032C8 File Offset: 0x000026C8
	internal static void L_IntShutdown2(uint uType)
	{
		LtKrnExports.L_IntShutdown2(uType);
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x000032DC File Offset: 0x000026DC
	internal unsafe static tagHugeMemoryHandle* L_AllocHugeMemory(uint uSize)
	{
		return LtKrnExports.L_AllocHugeMemory(uSize);
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x000032F0 File Offset: 0x000026F0
	internal unsafe static void L_FreeHugeMemory(tagHugeMemoryHandle* pHandle)
	{
		LtKrnExports.L_FreeHugeMemory(pHandle);
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x00003304 File Offset: 0x00002704
	internal unsafe static int L_AccessHugeMemory(tagHugeMemoryHandle* pHandle, void** ppBuffer, uint uOffset, uint uMinSize)
	{
		return LtKrnExports.L_AccessHugeMemory(pHandle, ppBuffer, uOffset, uMinSize);
	}

	// Token: 0x060001AA RID: 426 RVA: 0x0000331C File Offset: 0x0000271C
	internal unsafe static int L_ZeroHugeMemory(tagHugeMemoryHandle* pHandle, uint uOffset, uint uSize)
	{
		return LtKrnExports.L_ZeroHugeMemory(pHandle, uOffset, uSize);
	}

	// Token: 0x060001AB RID: 427 RVA: 0x00003334 File Offset: 0x00002734
	internal unsafe static int L_DuplicateLUT(tagRGBQUAD** ppLUT8, uint* puLength8, tagL_RGBQUAD16** ppLUT16, uint* puLength16, uint uFlags)
	{
		return LtKrnExports.L_DuplicateLUT(ppLUT8, puLength8, ppLUT16, puLength16, uFlags);
	}

	// Token: 0x060001AC RID: 428 RVA: 0x0000334C File Offset: 0x0000274C
	internal unsafe static int L_IsBitmapLUTLengthValid(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IsBitmapLUTLengthValid(pBitmap);
	}

	// Token: 0x060001AD RID: 429 RVA: 0x00003360 File Offset: 0x00002760
	internal unsafe static tagL_RGBQUAD16* L_GetLUT16(_BITMAPHANDLE* pBitmap, int bIgnoreUseLUTFlag)
	{
		return LtKrnExports.L_GetLUT16(pBitmap, bIgnoreUseLUTFlag);
	}

	// Token: 0x060001AE RID: 430 RVA: 0x00003374 File Offset: 0x00002774
	internal unsafe static int L_BitmapHasMeaningfulAlpha(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_BitmapHasMeaningfulAlpha(pBitmap);
	}

	// Token: 0x060001AF RID: 431 RVA: 0x00003388 File Offset: 0x00002788
	internal unsafe static int L_IntBeginCopyBitmap(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uReason, uint* puMemoryType)
	{
		return LtKrnExports.L_IntBeginCopyBitmap(pDstBitmap, pSrcBitmap, uReason, puMemoryType);
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x000033A0 File Offset: 0x000027A0
	internal unsafe static int L_IntEndCopyBitmap(_BITMAPHANDLE* pSrcBitmap, uint uReason)
	{
		return LtKrnExports.L_IntEndCopyBitmap(pSrcBitmap, uReason);
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x000033B4 File Offset: 0x000027B4
	internal unsafe static int L_IntCopyBitmapAccess(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint dwFlags)
	{
		return LtKrnExports.L_IntCopyBitmapAccess(pDstBitmap, pSrcBitmap, dwFlags);
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x000033CC File Offset: 0x000027CC
	internal unsafe static int L_IntAccessBitmap(_BITMAPHANDLE* pBitmap, int* pbLocked)
	{
		return LtKrnExports.L_IntAccessBitmap(pBitmap, pbLocked);
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x000033E0 File Offset: 0x000027E0
	internal unsafe static int L_IntReleaseBitmap(_BITMAPHANDLE* pBitmap, int bLocked, int nRet)
	{
		return LtKrnExports.L_IntReleaseBitmap(pBitmap, bLocked, nRet);
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x000033F8 File Offset: 0x000027F8
	internal unsafe static int L_StartResizeBitmap2(_BITMAPHANDLE* pBitmap, int nNewWidth, int nNewHeight, int nNewBits, tagRGBQUAD* pPalette, int nColors, uint uFlags, method pfnCallback, void* pCallbackData, void** ppResizeData, int nLowBit, int nHighBit)
	{
		return LtKrnExports.L_StartResizeBitmap2(pBitmap, nNewWidth, nNewHeight, nNewBits, pPalette, nColors, uFlags, pfnCallback, pCallbackData, ppResizeData, nLowBit, nHighBit);
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x00003420 File Offset: 0x00002820
	internal unsafe static int L_InitBitmapWithCallbacks(_BITMAPHANDLE* pBitmap, uint uStructSize, int nWidth, int nHeight, int nBitsPerPixel, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_InitBitmapWithCallbacks(pBitmap, uStructSize, nWidth, nHeight, nBitsPerPixel, pDataCallbacks);
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x0000343C File Offset: 0x0000283C
	internal unsafe static int L_CreateBitmapWithCallbacks(_BITMAPHANDLE* pBitmap, uint uStructSize, uint uMemory, uint uWidth, uint uHeight, uint uBitsPerPixel, uint uOrder, tagRGBQUAD* pPalette, uint uViewPerspective, byte* pData, ulong dwSize, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_CreateBitmapWithCallbacks(pBitmap, uStructSize, uMemory, uWidth, uHeight, uBitsPerPixel, uOrder, pPalette, uViewPerspective, pData, (ulong)((uint)dwSize), pDataCallbacks);
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x00003464 File Offset: 0x00002864
	internal unsafe static int L_SetBitmapDataCallbacks(_BITMAPHANDLE* pBitmap, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_SetBitmapDataCallbacks(pBitmap, pDataCallbacks);
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x00003478 File Offset: 0x00002878
	internal unsafe static int L_GetBitmapDataCallbacks(_BITMAPHANDLE* pBitmap, _BITMAPHANDLEDATACALLBACKS** ppDataCallbacks)
	{
		return LtKrnExports.L_GetBitmapDataCallbacks(pBitmap, ppDataCallbacks);
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x0000348C File Offset: 0x0000288C
	internal unsafe static int L_IntResizeBitmap(_BITMAPHANDLE* pSrcBitmap, _BITMAPHANDLE* pDestBitmap, uint uFlags)
	{
		return LtKrnExports.L_IntResizeBitmap(pSrcBitmap, pDestBitmap, uFlags);
	}

	// Token: 0x060001BA RID: 442 RVA: 0x000034A4 File Offset: 0x000028A4
	internal unsafe static int L_PadPixelData(byte* pData, int nBitsPerPixel, int nPixels, int nHighBit, int nLowBit, int nPadValue)
	{
		return LtKrnExports.L_PadPixelData(pData, nBitsPerPixel, nPixels, nHighBit, nLowBit, nPadValue);
	}

	// Token: 0x060001BB RID: 443 RVA: 0x000034C0 File Offset: 0x000028C0
	internal unsafe static void L_WriteEvent(char* pszMessage, L_EVENT_LEVEL level)
	{
		LtKrnExports.L_WriteEvent(pszMessage, (L_EVENT_LEVEL)level);
	}

	// Token: 0x060001BC RID: 444 RVA: 0x000034D4 File Offset: 0x000028D4
	internal unsafe static int L_CopyMetaBitmap(_METABITMAP* pDst, _METABITMAP* pSrc)
	{
		return LtDisExports.L_CopyMetaBitmap((void*)pDst, (void*)pSrc);
	}

	// Token: 0x060001BD RID: 445 RVA: 0x000034E8 File Offset: 0x000028E8
	internal unsafe static HMETAFILE__* L_CopyMetafile(HMETAFILE__* hwmf, int bEMF)
	{
		return LtDisExports.L_CopyMetafile((void*)hwmf, bEMF);
	}

	// Token: 0x060001BE RID: 446 RVA: 0x000034FC File Offset: 0x000028FC
	internal unsafe static void L_DeleteMetaBitmap(_METABITMAP* pMetaBitmap)
	{
		LtDisExports.L_DeleteMetaBitmap((void*)pMetaBitmap);
	}

	// Token: 0x060001BF RID: 447 RVA: 0x00003510 File Offset: 0x00002910
	internal unsafe static int L_GetMetafileInfo(HMETAFILE__* hMetafile, _METABITMAP* pMetaBitmap)
	{
		return LtDisExports.L_GetMetafileInfo((void*)hMetafile, (void*)pMetaBitmap);
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x00003524 File Offset: 0x00002924
	internal unsafe static int L_PaintMetaBitmap(HDC__* hDC, _METABITMAP* pMetaBitmap, tagRECT* lprc)
	{
		return LtDisExports.L_PaintMetaBitmap((void*)hDC, (void*)pMetaBitmap, (void*)lprc);
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x0000353C File Offset: 0x0000293C
	internal unsafe static int L_AllocateMetaBitmapBits(_METABITMAP* pMetaBitmap, void** ppMetaBits, uint* pdwMetaBitsSize)
	{
		return LtDisExports.L_AllocateMetaBitmapBits((void*)pMetaBitmap, ppMetaBits, pdwMetaBitsSize);
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x00003554 File Offset: 0x00002954
	internal unsafe static int L_LoadMetaBitmap(char* pFile, _METABITMAP* pMetaBitmap)
	{
		return LtDisExports.L_LoadMetaBitmap(pFile, (void*)pMetaBitmap);
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x00003568 File Offset: 0x00002968
	internal unsafe static int L_ParseMetaBits(byte* pData, uint dwSize, _METABITMAP* pMetaBitmap, int bLoad)
	{
		return LtDisExports.L_ParseMetaBits(pData, dwSize, (void*)pMetaBitmap, bLoad);
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x00003580 File Offset: 0x00002980
	internal unsafe static void* L_CopyLeadRgnPtr(void* pRgn, int* pnRet)
	{
		return LtDisExports.L_CopyLeadRgnPtr(pRgn, pnRet);
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x00003594 File Offset: 0x00002994
	internal unsafe static int L_CopyBitmapRgn(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, int nXOffset, int nYOffset)
	{
		return LtDisExports.L_CopyBitmapRgn((void*)pBitmapDst, (void*)pBitmapSrc, nXOffset, nYOffset);
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x000035AC File Offset: 0x000029AC
	internal unsafe static int L_IntRotateBitmapRgn(_BITMAPHANDLE* pBitmap, int nOldWidth, int nOldHeight, int nAngle)
	{
		return LtDisExports.L_IntRotateBitmapRgn((void*)pBitmap, nOldWidth, nOldHeight, nAngle);
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x000035C4 File Offset: 0x000029C4
	internal unsafe static int L_FlipBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_FlipBitmapRgn((void*)pBitmap);
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x000035D8 File Offset: 0x000029D8
	internal unsafe static int L_ReverseBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ReverseBitmapRgn((void*)pBitmap);
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x000035EC File Offset: 0x000029EC
	internal unsafe static int L_SizeBitmapRgn(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtDisExports.L_SizeBitmapRgn((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060001CA RID: 458 RVA: 0x00003604 File Offset: 0x00002A04
	internal unsafe static int L_CopyLeadRgn(_LEADRGN** ppRgnOut, _LEADRGN* pRgn)
	{
		return LtDisExports.L_CopyLeadRgn((void**)ppRgnOut, (void*)pRgn);
	}

	// Token: 0x060001CB RID: 459 RVA: 0x00003618 File Offset: 0x00002A18
	internal unsafe static int L_ConvertHandleToRgn(HRGN__* hRgn, _LEADRGN** ppRgn, int bNoClip)
	{
		return LtDisExports.L_ConvertHandleToRgn((void*)hRgn, (void**)ppRgn, bNoClip);
	}

	// Token: 0x060001CC RID: 460 RVA: 0x00003630 File Offset: 0x00002A30
	internal unsafe static int L_SetBitmapRgn(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _LEADRGN* pRgn, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgn((void*)pBitmap, (void*)pXForm, (void*)pRgn, uCombineMode);
	}

	// Token: 0x060001CD RID: 461 RVA: 0x00003648 File Offset: 0x00002A48
	internal unsafe static int L_OffsetLeadRgn(_LEADRGN* pRgn, int dx, int dy)
	{
		return LtDisExports.L_OffsetLeadRgn((void*)pRgn, dx, dy);
	}

	// Token: 0x060001CE RID: 462 RVA: 0x00003660 File Offset: 0x00002A60
	internal unsafe static int L_IntShearBitmapRgn(_BITMAPHANDLE* pBitmap, int nAngle)
	{
		return LtDisExports.L_IntShearBitmapRgn((void*)pBitmap, nAngle);
	}

	// Token: 0x060001CF RID: 463 RVA: 0x00003674 File Offset: 0x00002A74
	internal unsafe static int L_IntSetBitmapRgnColor(_BITMAPHANDLE* pBitmap, uint crColor, uint uCombineMode)
	{
		return LtDisExports.L_IntSetBitmapRgnColor((void*)pBitmap, crColor, uCombineMode);
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x0000368C File Offset: 0x00002A8C
	internal unsafe static int L_IntSetBitmapRgnMagicWand(_BITMAPHANDLE* pBitmap, int x, int y, uint crBorderColor, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode, int bBorderValid)
	{
		return LtDisExports.L_IntSetBitmapRgnMagicWand((void*)pBitmap, x, y, crBorderColor, crLowerTolerance, crUpperTolerance, uCombineMode, bBorderValid);
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x000036AC File Offset: 0x00002AAC
	internal unsafe static int L_IntSetBitmapRgnRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_IntSetBitmapRgnRect((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x000036C4 File Offset: 0x00002AC4
	internal unsafe static int L_FlipLeadRgn(_LEADRGN* pRgn, int nHeight)
	{
		return LtDisExports.L_FlipLeadRgn((void*)pRgn, nHeight);
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x000036D8 File Offset: 0x00002AD8
	internal unsafe static int L_RotateLeadRgn(_LEADRGN* pRgn, int nSrcWidth, int nSrcHeight, int nDestWidth, int nDestHeight, int nAngle)
	{
		return LtDisExports.L_RotateLeadRgn((void*)pRgn, nSrcWidth, nSrcHeight, nDestWidth, nDestHeight, nAngle);
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x000036F4 File Offset: 0x00002AF4
	internal unsafe static int L_FrameBitmapRgn2(HDC__* hDC, HRGN__* hRgn, tagRECT* prcRgnBox, uint uType)
	{
		return LtDisExports.L_FrameBitmapRgn2((void*)hDC, (void*)hRgn, (void*)prcRgnBox, uType);
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x0000370C File Offset: 0x00002B0C
	internal unsafe static void L_GetDitherFlags(HDC__* hDC, _BITMAPHANDLE* pBitmap, int* pBitsPixel, int* pFlags)
	{
		LtDisExports.L_GetDitherFlags((void*)hDC, (void*)pBitmap, pBitsPixel, pFlags);
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x00003724 File Offset: 0x00002B24
	internal unsafe static int L_IntGetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__** phRgn, int* pfCopy)
	{
		return LtDisExports.L_IntGetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void**)phRgn, pfCopy);
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x0000373C File Offset: 0x00002B3C
	internal unsafe static HMETAFILE__* L_ConvertToMetafile(_BITMAPHANDLE* pBitmap, int bEnhanced)
	{
		return LtDisExports.L_ConvertToMetafile((void*)pBitmap, bEnhanced);
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x00003750 File Offset: 0x00002B50
	internal unsafe static int L_ConvertFromMetafile(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromMetafile((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x00003768 File Offset: 0x00002B68
	internal unsafe static HMETAFILE__* L_ChangeToMetafile(_BITMAPHANDLE* pBitmap, int bEnhanced)
	{
		return LtDisExports.L_ChangeToMetafile((void*)pBitmap, bEnhanced);
	}

	// Token: 0x060001DA RID: 474 RVA: 0x0000377C File Offset: 0x00002B7C
	internal unsafe static int L_ChangeFromMetafile(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromMetafile((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x060001DB RID: 475 RVA: 0x00003794 File Offset: 0x00002B94
	internal unsafe static int L_GetResizedRgnHandle(_BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pDst, HRGN__** phRgn, int* pfCopy)
	{
		return LtDisExports.L_GetResizedRgnHandle((void*)pBitmap, (void*)pSrc, (void*)pDst, (void**)phRgn, pfCopy);
	}

	// Token: 0x060001DC RID: 476 RVA: 0x000037AC File Offset: 0x00002BAC
	internal unsafe static int L_SegmentsToRegion(_LEADRGN** ppleadRgn, tagPOINT* pSegments, tagL_SEGMENTTYPE* pSegmentType, uint nSegmentCounter, uint uFillMode)
	{
		return LtDisExports.L_SegmentsToRegion(ppleadRgn, pSegments, pSegmentType, nSegmentCounter, uFillMode);
	}

	// Token: 0x060001DD RID: 477 RVA: 0x000037C4 File Offset: 0x00002BC4
	internal unsafe static int L_RegionToSegments(_LEADRGN* pleadRgn, tagPOINT** ppSegments, tagL_SEGMENTTYPE** ppSegmentType, uint* pSegmentCounter)
	{
		return LtDisExports.L_RegionToSegments(pleadRgn, ppSegments, ppSegmentType, pSegmentCounter);
	}

	// Token: 0x060001DE RID: 478 RVA: 0x000037DC File Offset: 0x00002BDC
	internal unsafe static void L_FreeRegionSegments(tagPOINT** ppSegments, tagL_SEGMENTTYPE** ppSegmentType)
	{
		LtDisExports.L_FreeRegionSegments(ppSegments, ppSegmentType);
	}

	// Token: 0x060001DF RID: 479 RVA: 0x000037F0 File Offset: 0x00002BF0
	internal unsafe static int L_DIBToLead(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtDisExports.L_DIBToLead((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x00003808 File Offset: 0x00002C08
	internal unsafe static int L_CheckPaintCallbackData(_PAINTCALLBACKDATA* pSrcCallbackData, _PAINTCALLBACKDATA* pDstCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* prcDestClip)
	{
		return LtDisExports.L_CheckPaintCallbackData((void*)pSrcCallbackData, (void*)pDstCallbackData, (void*)pBitmap, (void*)prcDestClip);
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x00003820 File Offset: 0x00002C20
	internal unsafe static int L_AppendPlayback(HPLAYBACK__* hPlayback, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_AppendPlayback((void*)hPlayback, (void*)pBitmap);
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x00003834 File Offset: 0x00002C34
	internal unsafe static int L_CancelPlaybackWait(HPLAYBACK__* hPlayback)
	{
		return LtDisExports.L_CancelPlaybackWait((void*)hPlayback);
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x00003848 File Offset: 0x00002C48
	internal unsafe static int L_ChangeFromDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, HBITMAP__* hBitmap, HPALETTE__* hPalette)
	{
		return LtDisExports.L_ChangeFromDDB((void*)hDC, (void*)pBitmap, uStructSize, (void*)hBitmap, (void*)hPalette);
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x00003860 File Offset: 0x00002C60
	internal unsafe static HBITMAP__* L_ChangeToDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToDDB((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x00003874 File Offset: 0x00002C74
	internal unsafe static int L_ClearPlaybackUpdateRect(HPLAYBACK__* hPlayback)
	{
		return LtDisExports.L_ClearPlaybackUpdateRect((void*)hPlayback);
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x00003888 File Offset: 0x00002C88
	internal static int L_ClipboardReady()
	{
		return LtDisExports.L_ClipboardReady();
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x0000389C File Offset: 0x00002C9C
	internal unsafe static int L_ConvertColorSpace(byte* pBufferSrc, byte* pBufferDst, int nWidth, int nFormatSrc, int nFormatDst)
	{
		return LtDisExports.L_ConvertColorSpace(pBufferSrc, pBufferDst, nWidth, nFormatSrc, nFormatDst);
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x000038B4 File Offset: 0x00002CB4
	internal unsafe static int L_ConvertFromDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, HBITMAP__* hBitmap, HPALETTE__* hPalette)
	{
		return LtDisExports.L_ConvertFromDDB((void*)hDC, (void*)pBitmap, uStructSize, (void*)hBitmap, (void*)hPalette);
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x000038CC File Offset: 0x00002CCC
	internal unsafe static HBITMAP__* L_ConvertToDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToDDB((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001EA RID: 490 RVA: 0x000038E0 File Offset: 0x00002CE0
	internal unsafe static int L_CopyFromClipboard(HWND__* hWnd, _BITMAPHANDLE* pBitmap, uint uStructSize)
	{
		return LtDisExports.L_CopyFromClipboard((void*)hWnd, (void*)pBitmap, uStructSize);
	}

	// Token: 0x060001EB RID: 491 RVA: 0x000038F8 File Offset: 0x00002CF8
	internal unsafe static int L_CopyToClipboard(HWND__* hWnd, _BITMAPHANDLE* pBitmap, uint uFlags)
	{
		return LtDisExports.L_CopyToClipboard((void*)hWnd, (void*)pBitmap, uFlags);
	}

	// Token: 0x060001EC RID: 492 RVA: 0x00003910 File Offset: 0x00002D10
	internal unsafe static HPALETTE__* L_CreatePaintPalette(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_CreatePaintPalette((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001ED RID: 493 RVA: 0x00003924 File Offset: 0x00002D24
	internal unsafe static int L_CreatePlayback(HPLAYBACK__** phPlayback, _BITMAPHANDLE* pBitmap, HBITMAPLIST__* hList)
	{
		return LtDisExports.L_CreatePlayback((void**)phPlayback, (void*)pBitmap, (void*)hList);
	}

	// Token: 0x060001EE RID: 494 RVA: 0x0000393C File Offset: 0x00002D3C
	internal unsafe static int L_DestroyPlayback(HPLAYBACK__* hPlayback, HBITMAPLIST__** phList)
	{
		return LtDisExports.L_DestroyPlayback((void*)hPlayback, (void**)phList);
	}

	// Token: 0x060001EF RID: 495 RVA: 0x00003950 File Offset: 0x00002D50
	internal static uint L_GetDisplayMode()
	{
		return LtDisExports.L_GetDisplayMode();
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x00003964 File Offset: 0x00002D64
	internal unsafe static int L_GetPaintContrast(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintContrast((void*)pBitmap);
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x00003978 File Offset: 0x00002D78
	internal unsafe static uint L_GetPaintGamma(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintGamma((void*)pBitmap);
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x0000398C File Offset: 0x00002D8C
	internal unsafe static int L_GetPaintIntensity(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintIntensity((void*)pBitmap);
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x000039A0 File Offset: 0x00002DA0
	internal unsafe static int L_GetPlaybackDelay(HPLAYBACK__* hPlayback, uint* puDelay)
	{
		return LtDisExports.L_GetPlaybackDelay((void*)hPlayback, puDelay);
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x000039B4 File Offset: 0x00002DB4
	internal unsafe static int L_GetPlaybackIndex(HPLAYBACK__* hPlayback, int* pnIndex)
	{
		return LtDisExports.L_GetPlaybackIndex((void*)hPlayback, pnIndex);
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x000039C8 File Offset: 0x00002DC8
	internal unsafe static int L_GetPlaybackState(HPLAYBACK__* hPlayback, uint* puState)
	{
		return LtDisExports.L_GetPlaybackState((void*)hPlayback, puState);
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x000039DC File Offset: 0x00002DDC
	internal unsafe static int L_GetPlaybackUpdateRect(HPLAYBACK__* hPlayback, tagRECT* prcUpdate, int fClear)
	{
		return LtDisExports.L_GetPlaybackUpdateRect((void*)hPlayback, (void*)prcUpdate, fClear);
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x000039F4 File Offset: 0x00002DF4
	internal unsafe static int L_PaintDC(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDC((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x00003A10 File Offset: 0x00002E10
	internal unsafe static int L_PaintDCBuffer(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintDCBuffer((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x00003A34 File Offset: 0x00002E34
	internal unsafe static int L_PaintDCOverlayCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, int nIndex, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDCOverlayCallback((void*)pCallbackData, (void*)pBitmap, nIndex, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001FA RID: 506 RVA: 0x00003A54 File Offset: 0x00002E54
	internal unsafe static int L_PaintDCBufferCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pSrcClip, tagRECT* pDest, tagRECT* pDestClip, uint uROP3, byte* pBuffer, int nBufferRow, int nNumRows)
	{
		return LtDisExports.L_PaintDCBufferCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pSrcClip, (void*)pDest, (void*)pDestClip, uROP3, pBuffer, nBufferRow, nNumRows);
	}

	// Token: 0x060001FB RID: 507 RVA: 0x00003A78 File Offset: 0x00002E78
	internal unsafe static int L_PaintDCCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pSrcClip, tagRECT* pDest, tagRECT* pDestClip, uint uROP3)
	{
		return LtDisExports.L_PaintDCCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pSrcClip, (void*)pDest, (void*)pDestClip, uROP3);
	}

	// Token: 0x060001FC RID: 508 RVA: 0x00003A94 File Offset: 0x00002E94
	internal unsafe static int L_PaintRgnDCCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintRgnDCCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001FD RID: 509 RVA: 0x00003AB0 File Offset: 0x00002EB0
	internal unsafe static int L_PaintRgnDCBufferCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintRgnDCBufferCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x060001FE RID: 510 RVA: 0x00003AD4 File Offset: 0x00002ED4
	internal unsafe static int L_ProcessPlayback(HPLAYBACK__* hPlayback, uint* puState)
	{
		return LtDisExports.L_ProcessPlayback((void*)hPlayback, puState);
	}

	// Token: 0x060001FF RID: 511 RVA: 0x00003AE8 File Offset: 0x00002EE8
	internal unsafe static _HSVREF L_RGBtoHSV(uint crColor)
	{
		_HSVREF result;
		LtDisExports.L_RGBtoHSV(crColor, (void*)(&result));
		return result;
	}

	// Token: 0x06000200 RID: 512 RVA: 0x00003B00 File Offset: 0x00002F00
	internal unsafe static uint L_HSVtoRGB(_HSVREF hsvColor)
	{
		return LtDisExports.L_HSVtoRGB((void*)(&hsvColor));
	}

	// Token: 0x06000201 RID: 513 RVA: 0x00003B14 File Offset: 0x00002F14
	internal static uint L_SetDisplayMode(uint uFlagPos, uint uFlagSet)
	{
		return LtDisExports.L_SetDisplayMode(uFlagPos, uFlagSet);
	}

	// Token: 0x06000202 RID: 514 RVA: 0x00003B28 File Offset: 0x00002F28
	internal unsafe static int L_SetPaintContrast(_BITMAPHANDLE* pBitmap, int nValue)
	{
		return LtDisExports.L_SetPaintContrast((void*)pBitmap, nValue);
	}

	// Token: 0x06000203 RID: 515 RVA: 0x00003B3C File Offset: 0x00002F3C
	internal unsafe static int L_SetPaintGamma(_BITMAPHANDLE* pBitmap, uint uValue)
	{
		return LtDisExports.L_SetPaintGamma((void*)pBitmap, uValue);
	}

	// Token: 0x06000204 RID: 516 RVA: 0x00003B50 File Offset: 0x00002F50
	internal unsafe static int L_SetPaintIntensity(_BITMAPHANDLE* pBitmap, int nValue)
	{
		return LtDisExports.L_SetPaintIntensity((void*)pBitmap, nValue);
	}

	// Token: 0x06000205 RID: 517 RVA: 0x00003B64 File Offset: 0x00002F64
	internal unsafe static int L_SetPlaybackIndex(HPLAYBACK__* hPlayback, int nIndex)
	{
		return LtDisExports.L_SetPlaybackIndex((void*)hPlayback, nIndex);
	}

	// Token: 0x06000206 RID: 518 RVA: 0x00003B78 File Offset: 0x00002F78
	internal unsafe static int L_UnderlayBitmap(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pUnderlay, uint uFlags)
	{
		return LtDisExports.L_UnderlayBitmap((void*)pBitmapDst, (void*)pUnderlay, uFlags);
	}

	// Token: 0x06000207 RID: 519 RVA: 0x00003B90 File Offset: 0x00002F90
	internal unsafe static int L_ValidatePlaybackLines(HPLAYBACK__* hPlayback, int nRow, int nLines)
	{
		return LtDisExports.L_ValidatePlaybackLines((void*)hPlayback, nRow, nLines);
	}

	// Token: 0x06000208 RID: 520 RVA: 0x00003BA8 File Offset: 0x00002FA8
	internal unsafe static int L_WindowLevel(_BITMAPHANDLE* pBitmap, int nLowBit, int nHighBit, tagRGBQUAD* pLUT, uint ulLUTLength, uint uFlags)
	{
		return LtDisExports.L_WindowLevel((void*)pBitmap, nLowBit, nHighBit, (void*)pLUT, ulLUTLength, uFlags);
	}

	// Token: 0x06000209 RID: 521 RVA: 0x00003BC4 File Offset: 0x00002FC4
	internal unsafe static int L_WindowLevelExt(_BITMAPHANDLE* pBitmap, int nLowBit, int nHighBit, tagL_RGBQUAD16* pLUT, uint ulLUTLength, uint uFlags)
	{
		return LtDisExports.L_WindowLevelExt((void*)pBitmap, nLowBit, nHighBit, (void*)pLUT, ulLUTLength, uFlags);
	}

	// Token: 0x0600020A RID: 522 RVA: 0x00003BE0 File Offset: 0x00002FE0
	internal unsafe static int L_WindowLevelFillLUT(tagRGBQUAD* pLUT, uint ulLUTLen, uint crStart, uint crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUT((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x0600020B RID: 523 RVA: 0x00003C08 File Offset: 0x00003008
	internal unsafe static int L_WindowLevelFillLUT2(tagRGBQUAD* pLUT, uint ulLUTLen, uint crStart, uint crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUT2((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x0600020C RID: 524 RVA: 0x00003C30 File Offset: 0x00003030
	internal unsafe static int L_WindowLevelFillLUTExt(tagL_RGBQUAD16* pLUT, uint ulLUTLen, tagL_RGBQUAD16 crStart, tagL_RGBQUAD16 crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUTExt((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00003C58 File Offset: 0x00003058
	internal unsafe static int L_GetBitmapClipSegments(_BITMAPHANDLE* pBitmap, int nRow, uint* pSegmentBuffer, uint* puSegmentCount)
	{
		return LtDisExports.L_GetBitmapClipSegments((void*)pBitmap, nRow, pSegmentBuffer, puSegmentCount);
	}

	// Token: 0x0600020E RID: 526 RVA: 0x00003C70 File Offset: 0x00003070
	internal unsafe static int L_GetBitmapClipSegmentsMax(_BITMAPHANDLE* pBitmap, uint* puMaxSegments)
	{
		return LtDisExports.L_GetBitmapClipSegmentsMax((void*)pBitmap, puMaxSegments);
	}

	// Token: 0x0600020F RID: 527 RVA: 0x00003C84 File Offset: 0x00003084
	internal unsafe static HDC__* L_PrintBitmap(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nX, int nY, int nWidth, int nHeight, int fEndDoc)
	{
		return LtDisExports.L_PrintBitmap((void*)hDC, (void*)pBitmap, nX, nY, nWidth, nHeight, fEndDoc);
	}

	// Token: 0x06000210 RID: 528 RVA: 0x00003CA0 File Offset: 0x000030A0
	internal unsafe static HDC__* L_PrintBitmapFast(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nX, int nY, int nWidth, int nHeight, int fEndDoc)
	{
		return LtDisExports.L_PrintBitmapFast((void*)hDC, (void*)pBitmap, nX, nY, nWidth, nHeight, fEndDoc);
	}

	// Token: 0x06000211 RID: 529 RVA: 0x00003CBC File Offset: 0x000030BC
	internal unsafe static int L_ScreenCaptureBitmap(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, tagRECT* pRect)
	{
		return LtDisExports.L_ScreenCaptureBitmap((void*)hDC, (void*)pBitmap, uStructSize, (void*)pRect);
	}

	// Token: 0x06000212 RID: 530 RVA: 0x00003CD4 File Offset: 0x000030D4
	internal unsafe static int L_BitmapHasRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_BitmapHasRgn((void*)pBitmap);
	}

	// Token: 0x06000213 RID: 531 RVA: 0x00003CE8 File Offset: 0x000030E8
	internal unsafe static int L_CreateMaskFromBitmapRgn(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pMask, uint uStructSize)
	{
		return LtDisExports.L_CreateMaskFromBitmapRgn((void*)pBitmap, (void*)pMask, uStructSize);
	}

	// Token: 0x06000214 RID: 532 RVA: 0x00003D00 File Offset: 0x00003100
	internal unsafe static int L_CurveToBezier(_CURVE* pCurve, int* pOutPointCount, tagPOINT* OutPoint)
	{
		return LtDisExports.L_CurveToBezier((void*)pCurve, pOutPointCount, (void*)OutPoint);
	}

	// Token: 0x06000215 RID: 533 RVA: 0x00003D18 File Offset: 0x00003118
	internal unsafe static int L_FrameBitmapRgn(HDC__* hDC, _BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, uint uType)
	{
		return LtDisExports.L_FrameBitmapRgn((void*)hDC, (void*)pBitmap, (void*)pXForm, uType);
	}

	// Token: 0x06000216 RID: 534 RVA: 0x00003D30 File Offset: 0x00003130
	internal unsafe static int L_ColorBitmapRgn(HDC__* hDC, _BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, uint crRgnColor)
	{
		return LtDisExports.L_ColorBitmapRgn((void*)hDC, (void*)pBitmap, (void*)pXForm, crRgnColor);
	}

	// Token: 0x06000217 RID: 535 RVA: 0x00003D48 File Offset: 0x00003148
	internal unsafe static int L_FreeBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_FreeBitmapRgn((void*)pBitmap);
	}

	// Token: 0x06000218 RID: 536 RVA: 0x00003D5C File Offset: 0x0000315C
	internal unsafe static int L_GetBitmapRgnArea(_BITMAPHANDLE* pBitmap, ulong* puArea)
	{
		return LtDisExports.L_GetBitmapRgnArea((void*)pBitmap, puArea);
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00003D70 File Offset: 0x00003170
	internal unsafe static int L_GetBitmapRgnBounds(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect)
	{
		return LtDisExports.L_GetBitmapRgnBounds((void*)pBitmap, (void*)pXForm, (void*)pRect);
	}

	// Token: 0x0600021A RID: 538 RVA: 0x00003D88 File Offset: 0x00003188
	internal unsafe static int L_GetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__** phRgn)
	{
		return LtDisExports.L_GetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void**)phRgn);
	}

	// Token: 0x0600021B RID: 539 RVA: 0x00003DA0 File Offset: 0x000031A0
	internal unsafe static int L_IsPtInBitmapRgn(_BITMAPHANDLE* pBitmap, int nRow, int nCol)
	{
		return LtDisExports.L_IsPtInBitmapRgn((void*)pBitmap, nRow, nCol);
	}

	// Token: 0x0600021C RID: 540 RVA: 0x00003DB8 File Offset: 0x000031B8
	internal unsafe static int L_OffsetBitmapRgn(_BITMAPHANDLE* pBitmap, int nRowOffset, int nColOffset)
	{
		return LtDisExports.L_OffsetBitmapRgn((void*)pBitmap, nRowOffset, nColOffset);
	}

	// Token: 0x0600021D RID: 541 RVA: 0x00003DD0 File Offset: 0x000031D0
	internal unsafe static int L_PaintRgnDC(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintRgnDC((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x0600021E RID: 542 RVA: 0x00003DEC File Offset: 0x000031EC
	internal unsafe static int L_PaintRgnDCBuffer(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintRgnDCBuffer((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x0600021F RID: 543 RVA: 0x00003E10 File Offset: 0x00003210
	internal unsafe static int L_SetBitmapRgnColor(_BITMAPHANDLE* pBitmap, uint crColor, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColor((void*)pBitmap, crColor, uCombineMode);
	}

	// Token: 0x06000220 RID: 544 RVA: 0x00003E28 File Offset: 0x00003228
	internal unsafe static int L_SetBitmapRgnColorHSVRange(_BITMAPHANDLE* pBitmap, _HSVREF hsvLower, _HSVREF hsvUpper, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColorHSVRange((void*)pBitmap, (void*)(&hsvLower), (void*)(&hsvUpper), uCombineMode);
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00003E40 File Offset: 0x00003240
	internal unsafe static int L_SetBitmapRgnColorRGBRange(_BITMAPHANDLE* pBitmap, uint crLower, uint crUpper, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColorRGBRange((void*)pBitmap, crLower, crUpper, uCombineMode);
	}

	// Token: 0x06000222 RID: 546 RVA: 0x00003E58 File Offset: 0x00003258
	internal unsafe static int L_SetBitmapRgnMagicWand(_BITMAPHANDLE* pBitmap, int x, int y, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnMagicWand((void*)pBitmap, x, y, crLowerTolerance, crUpperTolerance, uCombineMode);
	}

	// Token: 0x06000223 RID: 547 RVA: 0x00003E74 File Offset: 0x00003274
	internal unsafe static int L_SetBitmapRgnEllipse(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnEllipse((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x06000224 RID: 548 RVA: 0x00003E8C File Offset: 0x0000328C
	internal unsafe static int L_SetBitmapRgnFromMask(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _BITMAPHANDLE* pMask, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnFromMask((void*)pBitmap, (void*)pXForm, (void*)pMask, uCombineMode);
	}

	// Token: 0x06000225 RID: 549 RVA: 0x00003EA4 File Offset: 0x000032A4
	internal unsafe static int L_SetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__* hRgn, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void*)hRgn, uCombineMode);
	}

	// Token: 0x06000226 RID: 550 RVA: 0x00003EBC File Offset: 0x000032BC
	internal unsafe static int L_SetBitmapRgnPolygon(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagPOINT* pPoints, uint uPoints, uint uFillMode, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnPolygon((void*)pBitmap, (void*)pXForm, (void*)pPoints, uPoints, uFillMode, uCombineMode);
	}

	// Token: 0x06000227 RID: 551 RVA: 0x00003ED8 File Offset: 0x000032D8
	internal unsafe static int L_SetBitmapRgnRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnRect((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x06000228 RID: 552 RVA: 0x00003EF0 File Offset: 0x000032F0
	internal unsafe static int L_SetBitmapRgnRoundRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, int nWidthEllipse, int nHeightEllipse, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnRoundRect((void*)pBitmap, (void*)pXForm, (void*)pRect, nWidthEllipse, nHeightEllipse, uCombineMode);
	}

	// Token: 0x06000229 RID: 553 RVA: 0x00003F0C File Offset: 0x0000330C
	internal unsafe static int L_SetBitmapRgnCurve(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _CURVE* pCurve, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnCurve((void*)pBitmap, (void*)pXForm, (void*)pCurve, uCombineMode);
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00003F24 File Offset: 0x00003324
	internal unsafe static int L_GetBitmapRgnData(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, int nDataSize, void* pData)
	{
		return LtDisExports.L_GetBitmapRgnData((void*)pBitmap, (void*)pXForm, nDataSize, pData);
	}

	// Token: 0x0600022B RID: 555 RVA: 0x00003F3C File Offset: 0x0000333C
	internal unsafe static int L_SetBitmapRgnData(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, int nDataSize, void* pData, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnData((void*)pBitmap, (void*)pXForm, nDataSize, pData, uCombineMode);
	}

	// Token: 0x0600022C RID: 556 RVA: 0x00003F54 File Offset: 0x00003354
	internal unsafe static int L_SetBitmapRgnClip(_BITMAPHANDLE* pBitmap, int bClip)
	{
		return LtDisExports.L_SetBitmapRgnClip((void*)pBitmap, bClip);
	}

	// Token: 0x0600022D RID: 557 RVA: 0x00003F68 File Offset: 0x00003368
	internal unsafe static int L_GetBitmapRgnClip(_BITMAPHANDLE* pBitmap, int* pbClip)
	{
		return LtDisExports.L_GetBitmapRgnClip((void*)pBitmap, pbClip);
	}

	// Token: 0x0600022E RID: 558 RVA: 0x00003F7C File Offset: 0x0000337C
	internal unsafe static int L_GetBitmapRgnBoundsClip(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect)
	{
		return LtDisExports.L_GetBitmapRgnBoundsClip((void*)pBitmap, (void*)pXForm, (void*)pRect);
	}

	// Token: 0x0600022F RID: 559 RVA: 0x00003F94 File Offset: 0x00003394
	internal unsafe static int L_ConvertFromWMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromWMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x06000230 RID: 560 RVA: 0x00003FAC File Offset: 0x000033AC
	internal unsafe static int L_ConvertFromWMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ConvertFromWMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000231 RID: 561 RVA: 0x00003FC8 File Offset: 0x000033C8
	internal unsafe static int L_ChangeFromWMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromWMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x06000232 RID: 562 RVA: 0x00003FE0 File Offset: 0x000033E0
	internal unsafe static int L_ChangeFromWMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ChangeFromWMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000233 RID: 563 RVA: 0x00003FFC File Offset: 0x000033FC
	internal unsafe static HMETAFILE__* L_ConvertToWMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToWMF((void*)pBitmap);
	}

	// Token: 0x06000234 RID: 564 RVA: 0x00004010 File Offset: 0x00003410
	internal unsafe static HMETAFILE__* L_ChangeToWMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToWMF((void*)pBitmap);
	}

	// Token: 0x06000235 RID: 565 RVA: 0x00004024 File Offset: 0x00003424
	internal unsafe static int L_ConvertFromEMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromEMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x06000236 RID: 566 RVA: 0x0000403C File Offset: 0x0000343C
	internal unsafe static int L_ConvertFromEMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ConvertFromEMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000237 RID: 567 RVA: 0x00004058 File Offset: 0x00003458
	internal unsafe static int L_ChangeFromEMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromEMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x06000238 RID: 568 RVA: 0x00004070 File Offset: 0x00003470
	internal unsafe static int L_ChangeFromEMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ChangeFromEMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000239 RID: 569 RVA: 0x0000408C File Offset: 0x0000348C
	internal unsafe static HENHMETAFILE__* L_ConvertToEMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToEMF((void*)pBitmap);
	}

	// Token: 0x0600023A RID: 570 RVA: 0x000040A0 File Offset: 0x000034A0
	internal unsafe static HENHMETAFILE__* L_ChangeToEMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToEMF((void*)pBitmap);
	}

	// Token: 0x0600023B RID: 571 RVA: 0x000040B4 File Offset: 0x000034B4
	internal unsafe static int L_PaintDCOverlay(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nIndex, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDCOverlay((void*)hDC, (void*)pBitmap, nIndex, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x0600023C RID: 572 RVA: 0x000040D4 File Offset: 0x000034D4
	internal unsafe static int L_SetBitmapRgnBorder(_BITMAPHANDLE* pBitmap, int x, int y, uint crBorderColor, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnBorder((void*)pBitmap, x, y, crBorderColor, crLowerTolerance, crUpperTolerance, uCombineMode);
	}

	// Token: 0x0600023D RID: 573 RVA: 0x000040F0 File Offset: 0x000034F0
	internal unsafe static int L_CalculatePaintModeRectangle(uint uSrcWidth, uint uSrcHeight, tagRECT* prcDestRect, uint uSizeMode, uint uHorzAlignMode, uint uVertAlignMode)
	{
		return LtDisExports.L_CalculatePaintModeRectangle(uSrcWidth, uSrcHeight, (void*)prcDestRect, uSizeMode, uHorzAlignMode, uVertAlignMode);
	}

	// Token: 0x0600023E RID: 574 RVA: 0x0000410C File Offset: 0x0000350C
	internal unsafe static int L_PaintDCCMYKArray(HDC__* hDC, _BITMAPHANDLE** ppBitmapArray, uint uBitmapArrayCount, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, void* hClrHandle)
	{
		return LtDisExports.L_PaintDCCMYKArray((void*)hDC, (void**)ppBitmapArray, uBitmapArrayCount, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, hClrHandle);
	}

	// Token: 0x0600023F RID: 575 RVA: 0x0000412C File Offset: 0x0000352C
	internal unsafe static int L_DoubleBufferEnable(void* hDoubleBufferHandle, int bEnable)
	{
		return LtDisExports.L_DoubleBufferEnable(hDoubleBufferHandle, bEnable);
	}

	// Token: 0x06000240 RID: 576 RVA: 0x00004140 File Offset: 0x00003540
	internal unsafe static int L_DoubleBufferCreateHandle(void** phDoubleBufferHandle)
	{
		return LtDisExports.L_DoubleBufferCreateHandle(phDoubleBufferHandle);
	}

	// Token: 0x06000241 RID: 577 RVA: 0x00004154 File Offset: 0x00003554
	internal unsafe static int L_DoubleBufferDestroyHandle(void* hDoubleBufferHandle)
	{
		return LtDisExports.L_DoubleBufferDestroyHandle(hDoubleBufferHandle);
	}

	// Token: 0x06000242 RID: 578 RVA: 0x00004168 File Offset: 0x00003568
	internal unsafe static HDC__* L_DoubleBufferBegin(void* hDoubleBufferHandle, HDC__* hDC, int cx, int cy)
	{
		return LtDisExports.L_DoubleBufferBegin(hDoubleBufferHandle, (void*)hDC, cx, cy);
	}

	// Token: 0x06000243 RID: 579 RVA: 0x00004180 File Offset: 0x00003580
	internal unsafe static int L_DoubleBufferEnd(void* hDoubleBufferHandle, HDC__* hDC)
	{
		return LtDisExports.L_DoubleBufferEnd(hDoubleBufferHandle, (void*)hDC);
	}

	// Token: 0x06000244 RID: 580 RVA: 0x00004194 File Offset: 0x00003594
	internal unsafe static int L_StartMagGlass(HWND__* hWnd, _BITMAPHANDLE* pBitmap, tagRECT* prcDst, _MAGGLASSOPTIONS* pMagGlassOptions, method pfnCallback, void* pUserData)
	{
		return LtDisExports.L_StartMagGlass((void*)hWnd, (void*)pBitmap, (void*)prcDst, (void*)pMagGlassOptions, pfnCallback, pUserData);
	}

	// Token: 0x06000245 RID: 581 RVA: 0x000041B0 File Offset: 0x000035B0
	internal unsafe static int L_StopMagGlass(HWND__* hWnd)
	{
		return LtDisExports.L_StopMagGlass((void*)hWnd);
	}

	// Token: 0x06000246 RID: 582 RVA: 0x000041C4 File Offset: 0x000035C4
	internal unsafe static int L_UpdateMagGlassRect(HWND__* hWnd, tagRECT* prcDst)
	{
		return LtDisExports.L_UpdateMagGlassRect((void*)hWnd, (void*)prcDst);
	}

	// Token: 0x06000247 RID: 583 RVA: 0x000041D8 File Offset: 0x000035D8
	internal unsafe static int L_UpdateMagGlassPaintFlags(HWND__* hWnd, uint uPaintFlags)
	{
		return LtDisExports.L_UpdateMagGlassPaintFlags((void*)hWnd, uPaintFlags);
	}

	// Token: 0x06000248 RID: 584 RVA: 0x000041EC File Offset: 0x000035EC
	internal unsafe static int L_UpdateMagGlass(HWND__* hWnd, uint* pColor, byte* pMaskPlane, int nMaskPlaneStart, int nMaskPlaneEnd, int bUpdateBitmap)
	{
		return LtDisExports.L_UpdateMagGlass((void*)hWnd, pColor, pMaskPlane, nMaskPlaneStart, nMaskPlaneEnd, bUpdateBitmap);
	}

	// Token: 0x06000249 RID: 585 RVA: 0x00004208 File Offset: 0x00003608
	internal unsafe static int L_UpdateMagGlassBitmap(HWND__* hWnd, _BITMAPHANDLE* pBitmap, int bUpdateBitmap)
	{
		return LtDisExports.L_UpdateMagGlassBitmap((void*)hWnd, (void*)pBitmap, bUpdateBitmap);
	}

	// Token: 0x0600024A RID: 586 RVA: 0x00004220 File Offset: 0x00003620
	internal unsafe static int L_WindowHasMagGlass(HWND__* hWnd)
	{
		return LtDisExports.L_WindowHasMagGlass((void*)hWnd);
	}

	// Token: 0x0600024B RID: 587 RVA: 0x00004234 File Offset: 0x00003634
	internal unsafe static int L_SetMagGlassOwnerDrawCallback(HWND__* hWnd, method pfnCallback, void* pUserData)
	{
		return LtDisExports.L_SetMagGlassOwnerDrawCallback((void*)hWnd, pfnCallback, pUserData);
	}

	// Token: 0x0600024C RID: 588 RVA: 0x0000424C File Offset: 0x0000364C
	internal unsafe static int L_SetMagGlassPaintOptions(HWND__* hWnd, _MAGGLASSPAINTOPTIONS* pMagGlassPaintOptions)
	{
		return LtDisExports.L_SetMagGlassPaintOptions((void*)hWnd, (void*)pMagGlassPaintOptions);
	}

	// Token: 0x0600024D RID: 589 RVA: 0x00004260 File Offset: 0x00003660
	internal unsafe static int L_ShowMagGlass(HWND__* hWnd, int bShowMagGlass)
	{
		return LtDisExports.L_ShowMagGlass((void*)hWnd, bShowMagGlass);
	}

	// Token: 0x0600024E RID: 590 RVA: 0x00004274 File Offset: 0x00003674
	internal unsafe static int L_SetMagGlassPos(HWND__* hWnd, int xPos, int yPos)
	{
		return LtDisExports.L_SetMagGlassPos((void*)hWnd, xPos, yPos);
	}

	// Token: 0x0600024F RID: 591 RVA: 0x0000428C File Offset: 0x0000368C
	internal unsafe static int L_UpdateMagGlassShape(HWND__* hWnd, uint uMagGlassShape, HRGN__* hMagGlassRgn)
	{
		return LtDisExports.L_UpdateMagGlassShape((void*)hWnd, uMagGlassShape, (void*)hMagGlassRgn);
	}

	// Token: 0x06000250 RID: 592 RVA: 0x000042A4 File Offset: 0x000036A4
	internal unsafe static int L_CreateGdiPlusPaintCallbacks(_GDIPLUSPAINTCALLBACKOPTIONS* pOptions, _BITMAPHANDLE* pBitmap, _PAINTCALLBACKDATA* pPaintCallbacks)
	{
		return LtDisExports.L_CreateGdiPlusPaintCallbacks(pOptions, pBitmap, pPaintCallbacks);
	}

	// Token: 0x06000251 RID: 593 RVA: 0x000042BC File Offset: 0x000036BC
	internal unsafe static int L_FreeGdiPlusPaintCallbacks(_PAINTCALLBACKDATA* pPaintCallbacks)
	{
		return LtDisExports.L_FreeGdiPlusPaintCallbacks(pPaintCallbacks);
	}

	// Token: 0x06000252 RID: 594 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<unsigned\u0020char,unsigned\u0020char>(byte* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000253 RID: 595 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<unsigned\u0020char>(byte* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000254 RID: 596 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020TIFHEADER>(TIFHEADER* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000255 RID: 597 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020ICI_PARAMS>(ICI_PARAMS* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000256 RID: 598 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020_LOADDISPATCH>(_LOADDISPATCH* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000257 RID: 599 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020tagRGBQUAD>(tagRGBQUAD* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000258 RID: 600 RVA: 0x0004B024 File Offset: 0x0004A424
	internal unsafe static int L_CompareMemory<unsigned\u0020char,char>(byte* dest, sbyte* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare((void*)dest, (void*)src, count);
	}

	// Token: 0x06000259 RID: 601 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020COMPBUFFDATA>(COMPBUFFDATA* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600025A RID: 602 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020_LOADFILEOPTION>(_LOADFILEOPTION* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600025B RID: 603 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<unsigned\u0020char,void>(byte* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, src, count);
	}

	// Token: 0x0600025C RID: 604 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<void\u0020*,void\u0020*>(void** dest, void** src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600025D RID: 605 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<unsigned\u0020int\u0020*,void\u0020*>(uint** dest, void** src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600025E RID: 606 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<struct\u0020NODE,struct\u0020NODE>(NODE* dest, NODE* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600025F RID: 607 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020NODE>(NODE* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000260 RID: 608 RVA: 0x00016AEC File Offset: 0x00015EEC
	internal unsafe static byte* L_ChrMemory<unsigned\u0020char>(byte* dest, int c, ulong count)
	{
		return LtSystemExports.L_MemoryChr((void*)dest, c, count);
	}

	// Token: 0x06000261 RID: 609 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<int>(int* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000262 RID: 610 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020_CONVERSION_PARAMS>(_CONVERSION_PARAMS* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000263 RID: 611 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<struct\u0020_SAVEDISPATCH,struct\u0020_SAVEDISPATCH>(_SAVEDISPATCH* dest, _SAVEDISPATCH* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000264 RID: 612 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<wchar_t,unsigned\u0020char>(char* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000265 RID: 613 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<struct\u0020_GUID,unsigned\u0020short>(_GUID* dest, ushort* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000266 RID: 614 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020_LTEXTENSION>(_LTEXTENSION* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000267 RID: 615 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<struct\u0020CU_ICS_INFO,struct\u0020CU_ICS_INFO>(CU_ICS_INFO* dest, CU_ICS_INFO* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000268 RID: 616 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<struct\u0020CU_TABLE_DATA,struct\u0020CU_TABLE_DATA>(CU_TABLE_DATA* dest, CU_TABLE_DATA* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000269 RID: 617 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<struct\u0020_TIFF_TAG,struct\u0020_TIFF_TAG>(_TIFF_TAG* dest, _TIFF_TAG* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600026A RID: 618 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<void,void>(void* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy(dest, src, count);
	}

	// Token: 0x0600026B RID: 619 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<unsigned\u0020char,unsigned\u0020char\u0020*>(byte* dest, byte** src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600026C RID: 620 RVA: 0x0002F6C4 File Offset: 0x0002EAC4
	internal unsafe static CTaskScheduler* NewSingle<class\u0020CTaskScheduler>(int line, char* fileName, CTaskScheduler* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x0600026D RID: 621 RVA: 0x0002F6C4 File Offset: 0x0002EAC4
	internal unsafe static CIDCTAndConvertTaskAllocator* NewSingle<class\u0020CIDCTAndConvertTaskAllocator>(int line, char* fileName, CIDCTAndConvertTaskAllocator* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x0600026E RID: 622 RVA: 0x0002F6C4 File Offset: 0x0002EAC4
	internal unsafe static cLock* NewSingle<class\u0020cLock>(int line, char* fileName, cLock* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x0600026F RID: 623 RVA: 0x0002F6C4 File Offset: 0x0002EAC4
	internal unsafe static CRectList* NewSingle<class\u0020CRectList>(int line, char* fileName, CRectList* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x06000270 RID: 624 RVA: 0x0002F6E0 File Offset: 0x0002EAE0
	internal unsafe static void DeleteSingle<class\u0020CTaskScheduler>(int line, char* fileName, CTaskScheduler* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
			<Module>.CTaskScheduler.__delDtor(p, 1U);
		}
	}

	// Token: 0x06000271 RID: 625 RVA: 0x0002F704 File Offset: 0x0002EB04
	internal unsafe static void DeleteSingle<class\u0020CIDCTAndConvertTaskAllocator>(int line, char* fileName, CIDCTAndConvertTaskAllocator* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
			<Module>.CIDCTAndConvertTaskAllocator.__delDtor(p, 1U);
		}
	}

	// Token: 0x06000272 RID: 626 RVA: 0x0002F728 File Offset: 0x0002EB28
	internal unsafe static void DeleteSingle<class\u0020cLock>(int line, char* fileName, cLock* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
			<Module>.cLock.__delDtor(p, 1U);
		}
	}

	// Token: 0x06000273 RID: 627 RVA: 0x0002F74C File Offset: 0x0002EB4C
	internal unsafe static void DeleteSingle<class\u0020CRectList>(int line, char* fileName, CRectList* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
			<Module>.CRectList.__delDtor(p, 1U);
		}
	}

	// Token: 0x06000274 RID: 628 RVA: 0x0004B024 File Offset: 0x0004A424
	internal unsafe static int L_CompareMemory<void,void>(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare(dest, src, count);
	}

	// Token: 0x06000275 RID: 629 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<unsigned\u0020char\u0020*,unsigned\u0020char\u0020*>(byte** dest, byte** src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000276 RID: 630 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<short>(short* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000277 RID: 631 RVA: 0x00032998 File Offset: 0x00031D98
	internal unsafe static void DeleteSingle<class\u0020CTask>(int line, char* fileName, CTask* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
			object obj = calli(System.Void* modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr,System.UInt32), p, 1, *(*(long*)p));
		}
	}

	// Token: 0x06000278 RID: 632 RVA: 0x00032998 File Offset: 0x00031D98
	internal unsafe static void DeleteSingle<class\u0020cThread>(int line, char* fileName, cThread* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
			object obj = calli(System.Void* modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr,System.UInt32), p, 1, *(*(long*)p));
		}
	}

	// Token: 0x06000279 RID: 633 RVA: 0x0002F6C4 File Offset: 0x0002EAC4
	internal unsafe static CJPEGThread* NewSingle<class\u0020CJPEGThread>(int line, char* fileName, CJPEGThread* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x0600027A RID: 634 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020_SYSTEM_INFO>(_SYSTEM_INFO* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600027B RID: 635 RVA: 0x00032998 File Offset: 0x00031D98
	internal unsafe static void DeleteSingle<class\u0020CIDCTAndConvertTask>(int line, char* fileName, CIDCTAndConvertTask* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
			object obj = calli(System.Void* modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr,System.UInt32), p, 1, *(*(long*)p));
		}
	}

	// Token: 0x0600027C RID: 636 RVA: 0x0002F6C4 File Offset: 0x0002EAC4
	internal unsafe static CIDCTAndConvertTask* NewSingle<class\u0020CIDCTAndConvertTask>(int line, char* fileName, CIDCTAndConvertTask* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x0600027D RID: 637 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020ICI_SUBSAMPLING>(ICI_SUBSAMPLING* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600027E RID: 638 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020ICI_PIXEL_SAMPLES>(ICI_PIXEL_SAMPLES* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600027F RID: 639 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020JFIFCOMPS>(JFIFCOMPS* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000280 RID: 640 RVA: 0x0004B024 File Offset: 0x0004A424
	internal unsafe static int L_CompareMemory<unsigned\u0020char,unsigned\u0020char>(byte* dest, byte* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare((void*)dest, (void*)src, count);
	}

	// Token: 0x06000281 RID: 641 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<void,struct\u0020_JFIFhdr>(void* dest, _JFIFhdr* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy(dest, (void*)src, count);
	}

	// Token: 0x06000282 RID: 642 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<void,struct\u0020_ExtJFIFhdr>(void* dest, _ExtJFIFhdr* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy(dest, (void*)src, count);
	}

	// Token: 0x06000283 RID: 643 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<unsigned\u0020char,char>(byte* dest, sbyte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000284 RID: 644 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<unsigned\u0020char,struct\u0020_STAMPHEADER>(byte* dest, _STAMPHEADER* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000285 RID: 645 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020tagLEADHDR>(tagLEADHDR* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000286 RID: 646 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020tagEXTLEADHDR>(tagEXTLEADHDR* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000287 RID: 647 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<struct\u0020ICI_SUBSAMPLING,struct\u0020ICI_SUBSAMPLING>(ICI_SUBSAMPLING* dest, ICI_SUBSAMPLING* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000288 RID: 648 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<struct\u0020ICI_PIXEL_SAMPLES,struct\u0020ICI_PIXEL_SAMPLES>(ICI_PIXEL_SAMPLES* dest, ICI_PIXEL_SAMPLES* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000289 RID: 649 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020tagTIFLEADHDR>(tagTIFLEADHDR* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600028A RID: 650 RVA: 0x000390B0 File Offset: 0x000384B0
	internal unsafe static int CallTifLoadRegion(_LOADDISPATCH* pDispatch, _FILEINFO* pFileInfo, uint ulRgnIFD)
	{
		L_DllLoader<ITifLoadSaveRegion> l_DllLoader = ColorConverterContainer.tifLoaders[0];
		if (l_DllLoader.IsFunctionOk((sbyte*)(&<Module>.??_C@_0O@IEFHILAE@TifLoadRegion?$AA@)) != 0)
		{
			IntPtr pFileInfo2 = new IntPtr((void*)pFileInfo);
			IntPtr pDispatch2 = new IntPtr((void*)pDispatch);
			return l_DllLoader.TheObject.TifLoadRegion(pDispatch2, pFileInfo2, ulRgnIFD);
		}
		return -16;
	}

	// Token: 0x0600028B RID: 651 RVA: 0x000390F4 File Offset: 0x000384F4
	internal unsafe static int CallTifSaveRegion(_SAVEDISPATCH* pDispatch, TIFHEADER* pHeader, _BITMAPHANDLE* pBitmap, _TIFF_TAG* pTags, uint* puIndex)
	{
		L_DllLoader<ITifLoadSaveRegion> l_DllLoader = ColorConverterContainer.tifLoaders[0];
		if (l_DllLoader.IsFunctionOk((sbyte*)(&<Module>.??_C@_0O@KDJLKEJM@TifSaveRegion?$AA@)) != 0)
		{
			IntPtr pTags2 = new IntPtr((void*)pTags);
			IntPtr pBitmap2 = new IntPtr((void*)pBitmap);
			IntPtr pHeader2 = new IntPtr((void*)pHeader);
			IntPtr pDispatch2 = new IntPtr((void*)pDispatch);
			return l_DllLoader.TheObject.TifSaveRegion(pDispatch2, pHeader2, pBitmap2, pTags2, puIndex);
		}
		return -16;
	}

	// Token: 0x0600028C RID: 652 RVA: 0x000658B0 File Offset: 0x00064CB0
	internal unsafe static void ??__E?A0xe9656ff3@_myCriticalSection@@YMXXZ()
	{
		<Module>.InitializeCriticalSection(ref <Module>.?A0xe9656ff3._myCriticalSection + 8);
		*(ref <Module>.?A0xe9656ff3._myCriticalSection + 48) = 1;
		<Module>._atexit_m(ldftn(?A0xe9656ff3.??__F?A0xe9656ff3@_myCriticalSection@@YMXXZ));
	}

	// Token: 0x0600028D RID: 653 RVA: 0x000659A8 File Offset: 0x00064DA8
	internal unsafe static void ??__F?A0xe9656ff3@_myCriticalSection@@YMXXZ()
	{
		<Module>.?A0xe9656ff3._myCriticalSection = ref <Module>.??_7LTCriticalSection@@6B@;
		<Module>.DeleteCriticalSection(ref <Module>.?A0xe9656ff3._myCriticalSection + 8);
		*(ref <Module>.?A0xe9656ff3._myCriticalSection + 48) = 0;
	}

	// Token: 0x0600028E RID: 654 RVA: 0x0003914C File Offset: 0x0003854C
	internal unsafe static int LoadLFTIF()
	{
		int result = 1;
		if (*(ref <Module>.?A0xe9656ff3._myCriticalSection + 48) == 0)
		{
			<Module>.InitializeCriticalSection(ref <Module>.?A0xe9656ff3._myCriticalSection + 8);
			*(ref <Module>.?A0xe9656ff3._myCriticalSection + 48) = 1;
		}
		<Module>.EnterCriticalSection(ref <Module>.?A0xe9656ff3._myCriticalSection + 8);
		try
		{
			L_DllLoader<ITifLoadSaveRegion> l_DllLoader = ColorConverterContainer.tifLoaders[0];
			if (l_DllLoader.IsLoaded() == 0)
			{
				if (l_DllLoader.Load((char*)(&<Module>.??_C@_1DE@KHHLLHI@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAT?$AAi?$AAf?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DE@KHHLLHI@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAT?$AAi?$AAf?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DM@JIMBAFLK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAT?$AAi?$AAf?$AA?4?$AAT?$AAi?$AAf?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@)) == 0)
				{
					result = 0;
				}
				else if (l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0O@IEFHILAE@TifLoadRegion?$AA@)) == 0 || l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0O@KDJLKEJM@TifSaveRegion?$AA@)) == 0)
				{
					l_DllLoader.Unload();
					result = 0;
				}
			}
		}
		finally
		{
			<Module>.LeaveCriticalSection(ref <Module>.?A0xe9656ff3._myCriticalSection + 8);
		}
		return result;
	}

	// Token: 0x0600028F RID: 655 RVA: 0x00039204 File Offset: 0x00038604
	internal unsafe static void FreeLFTIF()
	{
		if (*(ref <Module>.?A0xe9656ff3._myCriticalSection + 48) == 0)
		{
			<Module>.InitializeCriticalSection(ref <Module>.?A0xe9656ff3._myCriticalSection + 8);
			*(ref <Module>.?A0xe9656ff3._myCriticalSection + 48) = 1;
		}
		<Module>.EnterCriticalSection(ref <Module>.?A0xe9656ff3._myCriticalSection + 8);
		L_DllLoader<ITifLoadSaveRegion> l_DllLoader = ColorConverterContainer.tifLoaders[0];
		if (l_DllLoader.IsLoaded() != 0)
		{
			l_DllLoader.Unload();
		}
		<Module>.LeaveCriticalSection(ref <Module>.?A0xe9656ff3._myCriticalSection + 8);
	}

	// Token: 0x06000290 RID: 656 RVA: 0x00039260 File Offset: 0x00038660
	internal unsafe static void Leave(LTCriticalSection* A_0)
	{
		<Module>.LeaveCriticalSection(A_0 / sizeof(_RTL_CRITICAL_SECTION) + 8L);
	}

	// Token: 0x06000291 RID: 657 RVA: 0x00039278 File Offset: 0x00038678
	internal unsafe static void Enter(LTCriticalSection* A_0)
	{
		if (*(A_0 + 48L) == 0)
		{
			<Module>.InitializeCriticalSection(A_0 / sizeof(_RTL_CRITICAL_SECTION) + 8L);
			*(A_0 + 48L) = 1;
		}
		<Module>.EnterCriticalSection(A_0 / sizeof(_RTL_CRITICAL_SECTION) + 8L);
	}

	// Token: 0x06000292 RID: 658 RVA: 0x000392A8 File Offset: 0x000386A8
	internal unsafe static void {dtor}(LTCriticalSection* A_0)
	{
		*A_0 = ref <Module>.??_7LTCriticalSection@@6B@;
		<Module>.DeleteCriticalSection(A_0 / sizeof(_RTL_CRITICAL_SECTION) + 8L);
		*(A_0 + 48L) = 0;
	}

	// Token: 0x06000293 RID: 659 RVA: 0x000392CC File Offset: 0x000386CC
	internal unsafe static void* __vecDelDtor(LTCriticalSection* A_0, uint A_1)
	{
		if ((A_1 & 2U) != 0U)
		{
			LTCriticalSection* ptr = A_0 - 8L;
			<Module>.__ehvec_dtor(A_0, 56UL, *ptr, ldftn(LTCriticalSection.{dtor}));
			if ((A_1 & 1U) != 0U)
			{
				<Module>.delete[](ptr);
			}
			return ptr;
		}
		*A_0 = ref <Module>.??_7LTCriticalSection@@6B@;
		<Module>.DeleteCriticalSection(A_0 / sizeof(_RTL_CRITICAL_SECTION) + 8L);
		*(A_0 + 48L) = 0;
		if ((A_1 & 1U) != 0U)
		{
			<Module>.delete(A_0);
		}
		return A_0;
	}

	// Token: 0x06000294 RID: 660 RVA: 0x00039324 File Offset: 0x00038724
	internal unsafe static LTCriticalSection* {ctor}(LTCriticalSection* A_0)
	{
		*A_0 = ref <Module>.??_7LTCriticalSection@@6B@;
		if (*(A_0 + 48L) == 0)
		{
			<Module>.InitializeCriticalSection(A_0 / sizeof(_RTL_CRITICAL_SECTION) + 8L);
			*(A_0 + 48L) = 1;
		}
		return A_0;
	}

	// Token: 0x06000295 RID: 661 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<int,unsigned\u0020char>(int* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000296 RID: 662 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<struct\u0020_ExtJFIFhdr,struct\u0020_ExtJFIFhdr>(_ExtJFIFhdr* dest, _ExtJFIFhdr* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000297 RID: 663 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020_SAVEDISPATCH>(_SAVEDISPATCH* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000298 RID: 664 RVA: 0x0004B024 File Offset: 0x0004A424
	internal unsafe static int L_CompareMemory<struct\u0020ICI_PIXEL_SAMPLES,struct\u0020ICI_PIXEL_SAMPLES>(ICI_PIXEL_SAMPLES* dest, ICI_PIXEL_SAMPLES* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare((void*)dest, (void*)src, count);
	}

	// Token: 0x06000299 RID: 665 RVA: 0x0004B024 File Offset: 0x0004A424
	internal unsafe static int L_CompareMemory<struct\u0020ICI_SUBSAMPLING,struct\u0020ICI_SUBSAMPLING>(ICI_SUBSAMPLING* dest, ICI_SUBSAMPLING* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare((void*)dest, (void*)src, count);
	}

	// Token: 0x0600029A RID: 666 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020JPEG_DATA>(JPEG_DATA* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600029B RID: 667 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020ICI_RECT>(ICI_RECT* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600029C RID: 668 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<short,short>(short* dest, short* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600029D RID: 669 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<unsigned\u0020int,unsigned\u0020int>(uint* dest, uint* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600029E RID: 670 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<struct\u0020SCAN_STRUCTURE,struct\u0020SCAN_STRUCTURE>(SCAN_STRUCTURE* dest, SCAN_STRUCTURE* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600029F RID: 671 RVA: 0x000529BC File Offset: 0x00051DBC
	internal unsafe static int CallClrInit(void** pClrHandle, int nSrcFormat, int nDstFormat, _CONVERSION_PARAMS* pParams)
	{
		L_DllLoader<IColorConversionInternal> l_DllLoader = USE_LTCLR_NAMEColorConverterContainer.clrLoaders[0];
		IntPtr pParams2 = new IntPtr((void*)pParams);
		return l_DllLoader.TheObject.L_ClrInit(pClrHandle, nSrcFormat, nDstFormat, pParams2);
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x000529E8 File Offset: 0x00051DE8
	internal unsafe static int CallClrConvert(void* ClrHandle, byte* pSrc, byte* pDst, int nWidth, int nHeight, int nInAlign, int nOutAlign)
	{
		return USE_LTCLR_NAMEColorConverterContainer.clrLoaders[0].TheObject.L_ClrConvert(ClrHandle, pSrc, pDst, nWidth, nHeight, nInAlign, nOutAlign);
	}

	// Token: 0x060002A1 RID: 673 RVA: 0x00052A10 File Offset: 0x00051E10
	internal unsafe static int CallClrFree(void* ClrHandle)
	{
		return USE_LTCLR_NAMEColorConverterContainer.clrLoaders[0].TheObject.L_ClrFree(ClrHandle);
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x00052A30 File Offset: 0x00051E30
	internal unsafe static int CallClrGetEmbeddedProfile(int nProfileIndex, byte* pProfileData, int* pnProfileSize)
	{
		return USE_LTCLR_NAMEColorConverterContainer.clrLoaders[0].TheObject.L_ClrGetEmbeddedProfile(nProfileIndex, pProfileData, pnProfileSize);
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x000658E0 File Offset: 0x00064CE0
	internal unsafe static void ??__E?A0x27beab02@m_nLock@@YMXXZ()
	{
		if (*(ref <Module>.?A0x27beab02.m_nLock + 48) == 0)
		{
			<Module>.InitializeCriticalSection(ref <Module>.?A0x27beab02.m_nLock + 8);
			*(ref <Module>.?A0x27beab02.m_nLock + 48) = 1;
		}
		<Module>._atexit_m(ldftn(?A0x27beab02.??__F?A0x27beab02@m_nLock@@YMXXZ));
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x000659D8 File Offset: 0x00064DD8
	internal unsafe static void ??__F?A0x27beab02@m_nLock@@YMXXZ()
	{
		<Module>.?A0x27beab02.m_nLock = ref <Module>.??_7LTCriticalSection@@6B@;
		<Module>.DeleteCriticalSection(ref <Module>.?A0x27beab02.m_nLock + 8);
		*(ref <Module>.?A0x27beab02.m_nLock + 48) = 0;
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x00052A54 File Offset: 0x00051E54
	internal unsafe static int LoadLTCLR(HINSTANCE__* hInstance)
	{
		int result = 1;
		if (*(ref <Module>.?A0x27beab02.m_nLock + 48) == 0)
		{
			<Module>.InitializeCriticalSection(ref <Module>.?A0x27beab02.m_nLock + 8);
			*(ref <Module>.?A0x27beab02.m_nLock + 48) = 1;
		}
		<Module>.EnterCriticalSection(ref <Module>.?A0x27beab02.m_nLock + 8);
		try
		{
			L_DllLoader<IColorConversionInternal> l_DllLoader = USE_LTCLR_NAMEColorConverterContainer.clrLoaders[0];
			if (l_DllLoader.IsLoaded() == 0)
			{
				if (l_DllLoader.LoadWithPath(hInstance, (char*)(&<Module>.??_C@_1DO@JJDEJKAK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAs?$AAi?$AAo?$AAn?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DO@JJDEJKAK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAs?$AAi?$AAo?$AAn?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1FC@MMOLHDLM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAs?$AAi?$AAo?$AAn?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC@)) == 0)
				{
					result = 0;
				}
				else if (l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_09BKLJEHAA@L_ClrInit?$AA@)) == 0 || l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_09NIOFOCIC@L_ClrFree?$AA@)) == 0 || l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0N@ENCJKBKJ@L_ClrConvert?$AA@)) == 0 || l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BI@LFPKEDNC@L_ClrGetEmbeddedProfile?$AA@)) == 0)
				{
					l_DllLoader.Unload();
					result = 0;
				}
			}
		}
		finally
		{
			<Module>.LeaveCriticalSection(ref <Module>.?A0x27beab02.m_nLock + 8);
		}
		return result;
	}

	// Token: 0x060002A6 RID: 678 RVA: 0x00052B28 File Offset: 0x00051F28
	internal unsafe static void FreeLTCLR()
	{
		if (*(ref <Module>.?A0x27beab02.m_nLock + 48) == 0)
		{
			<Module>.InitializeCriticalSection(ref <Module>.?A0x27beab02.m_nLock + 8);
			*(ref <Module>.?A0x27beab02.m_nLock + 48) = 1;
		}
		<Module>.EnterCriticalSection(ref <Module>.?A0x27beab02.m_nLock + 8);
		L_DllLoader<IColorConversionInternal> l_DllLoader = USE_LTCLR_NAMEColorConverterContainer.clrLoaders[0];
		if (l_DllLoader.IsLoaded() != 0)
		{
			l_DllLoader.Unload();
		}
		<Module>.LeaveCriticalSection(ref <Module>.?A0x27beab02.m_nLock + 8);
	}

	// Token: 0x060002A7 RID: 679 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<void,int>(void* dest, int* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy(dest, (void*)src, count);
	}

	// Token: 0x060002A8 RID: 680 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<struct\u0020TIFHEADER,struct\u0020TIFHEADER>(TIFHEADER* dest, TIFHEADER* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060002A9 RID: 681 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<unsigned\u0020char,int>(byte* dest, int* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060002AA RID: 682 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<struct\u0020_TIFF_TAG2,struct\u0020_TIFF_TAG2>(_TIFF_TAG2* dest, _TIFF_TAG2* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060002AB RID: 683 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<int,void>(int* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, src, count);
	}

	// Token: 0x060002AC RID: 684 RVA: 0x0005B0B0 File Offset: 0x0005A4B0
	internal unsafe static void L_MoveMemory<unsigned\u0020char,unsigned\u0020char>(byte* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryMove((void*)dest, (void*)src, count);
	}

	// Token: 0x060002AD RID: 685 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020tagPROFILE>(tagPROFILE* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002AE RID: 686 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<void,struct\u0020_TIFF_TAG>(void* dest, _TIFF_TAG* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy(dest, (void*)src, count);
	}

	// Token: 0x060002AF RID: 687 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<struct\u0020_IFD,struct\u0020_IFD>(_IFD* dest, _IFD* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060002B0 RID: 688 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<unsigned\u0020int,void>(uint* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, src, count);
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<void,unsigned\u0020char>(void* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy(dest, (void*)src, count);
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x0005B0B0 File Offset: 0x0005A4B0
	internal unsafe static void L_MoveMemory<struct\u0020_TIFF_TAG2,struct\u0020_TIFF_TAG2>(_TIFF_TAG2* dest, _TIFF_TAG2* src, ulong count)
	{
		LtSystemExports.L_MemoryMove((void*)dest, (void*)src, count);
	}

	// Token: 0x060002B3 RID: 691 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<unsigned\u0020short,void>(ushort* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, src, count);
	}

	// Token: 0x060002B4 RID: 692 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<double,void>(double* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, src, count);
	}

	// Token: 0x060002B5 RID: 693 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<unsigned\u0020short,unsigned\u0020short>(ushort* dest, ushort* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x0002F6AC File Offset: 0x0002EAAC
	internal unsafe static void L_CopyMemory<unsigned\u0020int,unsigned\u0020char>(uint* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060002B7 RID: 695 RVA: 0x0005B0C8 File Offset: 0x0005A4C8
	internal unsafe static int DeleteFile(char* lpFileName)
	{
		return <Module>.DeleteFileW(lpFileName);
	}

	// Token: 0x060002B8 RID: 696 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020_GETTAGDISPATCH>(_GETTAGDISPATCH* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020_SAVEFILEOPTION>(_SAVEFILEOPTION* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002BA RID: 698 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static void L_SetMemory<struct\u0020_TRANSFORMDISPATCH>(_TRANSFORMDISPATCH* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002BB RID: 699 RVA: 0x00063FBC File Offset: 0x000633BC
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* _getFiberPtrId();

	// Token: 0x060002BC RID: 700 RVA: 0x00063E10 File Offset: 0x00063210
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _amsg_exit(int);

	// Token: 0x060002BD RID: 701 RVA: 0x00063E24 File Offset: 0x00063224
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void __security_init_cookie();

	// Token: 0x060002BE RID: 702 RVA: 0x00064F1C File Offset: 0x0006431C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void Sleep(uint);

	// Token: 0x060002BF RID: 703 RVA: 0x00065022 File Offset: 0x00064422
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowModuleLoadException(string, Exception);

	// Token: 0x060002C0 RID: 704 RVA: 0x00065010 File Offset: 0x00064410
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowModuleLoadException(string);

	// Token: 0x060002C1 RID: 705 RVA: 0x0006501C File Offset: 0x0006441C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.DoDllLanguageSupportValidation();

	// Token: 0x060002C2 RID: 706 RVA: 0x0006500A File Offset: 0x0006440A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowNestedModuleLoadException(Exception, Exception);

	// Token: 0x060002C3 RID: 707 RVA: 0x00065016 File Offset: 0x00064416
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.RegisterModuleUninitializer(EventHandler);

	// Token: 0x060002C4 RID: 708 RVA: 0x00065004 File Offset: 0x00064404
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void <CrtImplementationDetails>.DoCallBackInDefaultDomain(method, void*);

	// Token: 0x060002C5 RID: 709 RVA: 0x00064FEC File Offset: 0x000643EC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _cexit();

	// Token: 0x060002C6 RID: 710 RVA: 0x00063ED8 File Offset: 0x000632D8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void terminate();

	// Token: 0x060002C7 RID: 711 RVA: 0x00063D18 File Offset: 0x00063118
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _encode_pointer(void*);

	// Token: 0x060002C8 RID: 712 RVA: 0x00063E0A File Offset: 0x0006320A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _decode_pointer(void*);

	// Token: 0x060002C9 RID: 713 RVA: 0x00063E04 File Offset: 0x00063204
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _encoded_null();

	// Token: 0x060002CA RID: 714 RVA: 0x00064FF2 File Offset: 0x000643F2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int __FrameUnwindFilter(_EXCEPTION_POINTERS*);

	// Token: 0x060002CB RID: 715 RVA: 0x00004DB0 File Offset: 0x000041B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltLoadBuffer(byte*, ulong, byte*, int, int, int, uint, void*, uint);

	// Token: 0x060002CC RID: 716 RVA: 0x000053A0 File Offset: 0x000047A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltSaveBuffer(byte*, tagBITMAPINFOHEADER*, byte*, ulong*, int, uint, uint, byte*, int);

	// Token: 0x060002CD RID: 717 RVA: 0x00064F5E File Offset: 0x0006435E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int IsBadReadPtr(void*, ulong);

	// Token: 0x060002CE RID: 718 RVA: 0x00006CA0 File Offset: 0x000060A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltLoadCMP(_LOADDISPATCH*);

	// Token: 0x060002CF RID: 719 RVA: 0x00007680 File Offset: 0x00006A80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltInfoCMP(_INFODISPATCH*);

	// Token: 0x060002D0 RID: 720 RVA: 0x00008030 File Offset: 0x00007430
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltSaveCMP(_SAVEDISPATCH*);

	// Token: 0x060002D1 RID: 721 RVA: 0x00009850 File Offset: 0x00008C50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltGetStampCMP(_GETSTAMPDISPATCH*);

	// Token: 0x060002D2 RID: 722 RVA: 0x00009A50 File Offset: 0x00008E50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltStartCompressBufferCMP(_STARTCOMPRESSBUFFERDISPATCH*);

	// Token: 0x060002D3 RID: 723 RVA: 0x0000A0F0 File Offset: 0x000094F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltCompressBufferCMP(_COMPRESSBUFFERDISPATCH*);

	// Token: 0x060002D4 RID: 724 RVA: 0x0000A200 File Offset: 0x00009600
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltEndCompressBufferCMP(_ENDCOMPRESSBUFFERDISPATCH*);

	// Token: 0x060002D5 RID: 725 RVA: 0x0000A370 File Offset: 0x00009770
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltCommentCMP(_COMMENTDISPATCH*);

	// Token: 0x060002D6 RID: 726 RVA: 0x0000A520 File Offset: 0x00009920
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltGetTagCMP(_GETTAGDISPATCH*);

	// Token: 0x060002D7 RID: 727 RVA: 0x0000A750 File Offset: 0x00009B50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltEnumTagsCMP(_ENUMTAGSDISPATCH*);

	// Token: 0x060002D8 RID: 728 RVA: 0x0000ACD0 File Offset: 0x0000A0D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltSetTagCMP(_SETTAGDISPATCH*);

	// Token: 0x060002D9 RID: 729 RVA: 0x0000BDC0 File Offset: 0x0000B1C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltSetCommentCMP(_SETCOMMENTDISPATCH*);

	// Token: 0x060002DA RID: 730 RVA: 0x0000C060 File Offset: 0x0000B460
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltGetMarkersCMP(_GETMARKERSDISPATCH*);

	// Token: 0x060002DB RID: 731 RVA: 0x0000C310 File Offset: 0x0000B710
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltDeleteTagCMP(_DELETETAGDISPATCH*);

	// Token: 0x060002DC RID: 732 RVA: 0x0000C780 File Offset: 0x0000BB80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltDeleteCommentCMP(_DELETECOMMENTDISPATCH*);

	// Token: 0x060002DD RID: 733 RVA: 0x00064FB2 File Offset: 0x000643B2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int wcscpy_s(char*, ulong, char*);

	// Token: 0x060002DE RID: 734 RVA: 0x0000E760 File Offset: 0x0000DB60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int CuBuildQsdct(ICI_PARAMS*, int, byte*, void**);

	// Token: 0x060002DF RID: 735 RVA: 0x0000EAD0 File Offset: 0x0000DED0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int CuBuildDcTree(ICI_PARAMS*, int, byte*, void**);

	// Token: 0x060002E0 RID: 736 RVA: 0x0000EB80 File Offset: 0x0000DF80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int CuBuildAcTree(ICI_PARAMS*, int, byte*, void**);

	// Token: 0x060002E1 RID: 737 RVA: 0x00064FB8 File Offset: 0x000643B8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void qsort(void*, ulong, ulong, method);

	// Token: 0x060002E2 RID: 738 RVA: 0x00064F46 File Offset: 0x00064346
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int TranslateColors(void*, tagCOLOR*, uint, COLORTYPE, tagCOLOR*, COLORTYPE);

	// Token: 0x060002E3 RID: 739 RVA: 0x00064F40 File Offset: 0x00064340
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int DeleteColorTransform(void*);

	// Token: 0x060002E4 RID: 740 RVA: 0x0002B6D0 File Offset: 0x0002AAD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltGetExtensionCMP(_GETEXTENSIONDISPATCH*);

	// Token: 0x060002E5 RID: 741 RVA: 0x0002B8A0 File Offset: 0x0002ACA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltDeletePage(_DELETEPAGEDISPATCH*);

	// Token: 0x060002E6 RID: 742 RVA: 0x0002F770 File Offset: 0x0002EB70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* __delDtor(CTaskScheduler*, uint);

	// Token: 0x060002E7 RID: 743 RVA: 0x0002F7A0 File Offset: 0x0002EBA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* __delDtor(CIDCTAndConvertTaskAllocator*, uint);

	// Token: 0x060002E8 RID: 744 RVA: 0x0002F7D0 File Offset: 0x0002EBD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* __delDtor(cLock*, uint);

	// Token: 0x060002E9 RID: 745 RVA: 0x0002F800 File Offset: 0x0002EC00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* __delDtor(CRectList*, uint);

	// Token: 0x060002EA RID: 746 RVA: 0x00064FE0 File Offset: 0x000643E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void delete(void*, nothrow_t*);

	// Token: 0x060002EB RID: 747 RVA: 0x00064FC0 File Offset: 0x000643C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* @new(ulong, nothrow_t*);

	// Token: 0x060002EC RID: 748 RVA: 0x00063B06 File Offset: 0x00062F06
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void delete(void*);

	// Token: 0x060002ED RID: 749 RVA: 0x00064F6A File Offset: 0x0006436A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void DeleteCriticalSection(_RTL_CRITICAL_SECTION*);

	// Token: 0x060002EE RID: 750 RVA: 0x00064F64 File Offset: 0x00064364
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void InitializeCriticalSection(_RTL_CRITICAL_SECTION*);

	// Token: 0x060002EF RID: 751 RVA: 0x000315D0 File Offset: 0x000309D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void Clean(cThread*);

	// Token: 0x060002F0 RID: 752 RVA: 0x00031890 File Offset: 0x00030C90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* __vecDelDtor(cThread*, uint);

	// Token: 0x060002F1 RID: 753 RVA: 0x00031940 File Offset: 0x00030D40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* __vecDelDtor(CTask*, uint);

	// Token: 0x060002F2 RID: 754 RVA: 0x00031A80 File Offset: 0x00030E80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* __vecDelDtor(CIDCTAndConvertTask*, uint);

	// Token: 0x060002F3 RID: 755 RVA: 0x00031B90 File Offset: 0x00030F90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int Run(CIDCTAndConvertTask*, long);

	// Token: 0x060002F4 RID: 756 RVA: 0x000325F0 File Offset: 0x000319F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* __vecDelDtor(CJPEGThread*, uint);

	// Token: 0x060002F5 RID: 757 RVA: 0x000326B0 File Offset: 0x00031AB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int OnWorkerRun(CJPEGThread*);

	// Token: 0x060002F6 RID: 758 RVA: 0x00063642 File Offset: 0x00062A42
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int _purecall();

	// Token: 0x060002F7 RID: 759 RVA: 0x00064F9A File Offset: 0x0006439A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void GetSystemInfo(_SYSTEM_INFO*);

	// Token: 0x060002F8 RID: 760 RVA: 0x00064FE6 File Offset: 0x000643E6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void delete[](void*);

	// Token: 0x060002F9 RID: 761 RVA: 0x00063B74 File Offset: 0x00062F74
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void __ehvec_dtor(void*, ulong, int, method);

	// Token: 0x060002FA RID: 762 RVA: 0x00064F94 File Offset: 0x00064394
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GetCurrentThread();

	// Token: 0x060002FB RID: 763 RVA: 0x00064F8E File Offset: 0x0006438E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GetCurrentProcess();

	// Token: 0x060002FC RID: 764 RVA: 0x00064F88 File Offset: 0x00064388
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int ResetEvent(void*);

	// Token: 0x060002FD RID: 765 RVA: 0x00064F82 File Offset: 0x00064382
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetEvent(void*);

	// Token: 0x060002FE RID: 766 RVA: 0x00064F7C File Offset: 0x0006437C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void LeaveCriticalSection(_RTL_CRITICAL_SECTION*);

	// Token: 0x060002FF RID: 767 RVA: 0x00064F76 File Offset: 0x00064376
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void EnterCriticalSection(_RTL_CRITICAL_SECTION*);

	// Token: 0x06000300 RID: 768 RVA: 0x00064F70 File Offset: 0x00064370
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint WaitForSingleObject(void*, uint);

	// Token: 0x06000301 RID: 769 RVA: 0x00064FA0 File Offset: 0x000643A0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int MulDiv(int, int, int);

	// Token: 0x06000302 RID: 770 RVA: 0x00039360 File Offset: 0x00038760
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int CompressLosslessBGR24(ICI_PARAMS*, uint, byte**);

	// Token: 0x06000303 RID: 771 RVA: 0x00039D20 File Offset: 0x00039120
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int CompressLosslessGray12(ICI_PARAMS*, uint, byte**);

	// Token: 0x06000304 RID: 772 RVA: 0x0003A5A0 File Offset: 0x000399A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int CompressLosslessGray16(ICI_PARAMS*, uint, byte**);

	// Token: 0x06000305 RID: 773 RVA: 0x0003AA60 File Offset: 0x00039E60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int CompressLosslessGray8(ICI_PARAMS*, uint, byte**);

	// Token: 0x06000306 RID: 774 RVA: 0x0003AF20 File Offset: 0x0003A320
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int DecompressLosslessBGR24(ICI_PARAMS*, uint, byte**);

	// Token: 0x06000307 RID: 775 RVA: 0x0003D280 File Offset: 0x0003C680
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int DecompressLosslessGray8(ICI_PARAMS*, uint, byte**);

	// Token: 0x06000308 RID: 776 RVA: 0x0003F460 File Offset: 0x0003E860
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int DecompressLosslessGray16(ICI_PARAMS*, uint, byte**);

	// Token: 0x06000309 RID: 777 RVA: 0x00040700 File Offset: 0x0003FB00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int DecompressLosslessGray12(ICI_PARAMS*, uint, byte**);

	// Token: 0x0600030A RID: 778 RVA: 0x000437A0 File Offset: 0x00042BA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltSetStampCMP(_SETSTAMPDISPATCH*);

	// Token: 0x0600030B RID: 779 RVA: 0x00064FAC File Offset: 0x000643AC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int DeleteFileW(char*);

	// Token: 0x0600030C RID: 780 RVA: 0x00064F58 File Offset: 0x00064358
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int CloseColorProfile(void*);

	// Token: 0x0600030D RID: 781 RVA: 0x00064F52 File Offset: 0x00064352
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* CreateMultiProfileTransform(void**, uint, uint*, uint, uint, uint);

	// Token: 0x0600030E RID: 782 RVA: 0x00064F4C File Offset: 0x0006434C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* OpenColorProfileW(tagPROFILE*, uint, uint, uint);

	// Token: 0x0600030F RID: 783 RVA: 0x00064FA6 File Offset: 0x000643A6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern uint GetLastError();

	// Token: 0x06000310 RID: 784 RVA: 0x00063480 File Offset: 0x00062880
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltTransform(_TRANSFORMDISPATCH*);

	// Token: 0x04000001 RID: 1 RVA: 0x000692D0 File Offset: 0x00067ED0
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_z;

	// Token: 0x04000002 RID: 2 RVA: 0x000692D8 File Offset: 0x00067ED8
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_a;

	// Token: 0x04000003 RID: 3
	[FixedAddressValueType]
	internal static Progress.State ?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000004 RID: 4 RVA: 0x00069288 File Offset: 0x00067E88
	internal static method ?InitializedVtables$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000005 RID: 5
	[FixedAddressValueType]
	internal static bool ?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA;

	// Token: 0x04000006 RID: 6 RVA: 0x00069280 File Offset: 0x00067E80
	internal static method ?IsDefaultDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000007 RID: 7 RVA: 0x00069268 File Offset: 0x00067E68
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_a;

	// Token: 0x04000008 RID: 8
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000009 RID: 9 RVA: 0x000692A0 File Offset: 0x00067EA0
	internal static method ?InitializedPerAppDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x0400000A RID: 10 RVA: 0x000692A8 File Offset: 0x00067EA8
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_z;

	// Token: 0x0400000B RID: 11
	[FixedAddressValueType]
	internal static Progress.State ?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x0400000C RID: 12 RVA: 0x00069290 File Offset: 0x00067E90
	internal static method ?InitializedNative$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x0400000D RID: 13 RVA: 0x000692E0 File Offset: 0x00067EE0
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_z;

	// Token: 0x0400000E RID: 14
	[FixedAddressValueType]
	internal static int ?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x0400000F RID: 15 RVA: 0x00069278 File Offset: 0x00067E78
	internal static method ?Uninitialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000010 RID: 16
	[FixedAddressValueType]
	internal static int ?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x04000011 RID: 17 RVA: 0x00069270 File Offset: 0x00067E70
	internal static method ?Initialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000012 RID: 18 RVA: 0x000B63BB File Offset: 0x000B4FBB
	internal static bool ?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000013 RID: 19
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000014 RID: 20 RVA: 0x000B63B8 File Offset: 0x000B4FB8
	internal static bool ?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000015 RID: 21 RVA: 0x000B63B9 File Offset: 0x000B4FB9
	internal static bool ?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000016 RID: 22 RVA: 0x000B63B4 File Offset: 0x000B4FB4
	internal static int ?Count@AllDomains@<CrtImplementationDetails>@@2HA;

	// Token: 0x04000017 RID: 23 RVA: 0x0006930C File Offset: 0x00067F0C
	internal static uint ?ProcessAttach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x04000018 RID: 24 RVA: 0x00069310 File Offset: 0x00067F10
	internal static uint ?ThreadAttach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x04000019 RID: 25 RVA: 0x000A7044 File Offset: 0x000A5C44
	internal static TriBool.State ?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x0400001A RID: 26 RVA: 0x00069308 File Offset: 0x00067F08
	internal static uint ?ProcessDetach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001B RID: 27 RVA: 0x00069314 File Offset: 0x00067F14
	internal static uint ?ThreadDetach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001C RID: 28 RVA: 0x00069318 File Offset: 0x00067F18
	internal static uint ?ProcessVerifier@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001D RID: 29 RVA: 0x000A7040 File Offset: 0x000A5C40
	internal static TriBool.State ?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x0400001E RID: 30 RVA: 0x000B63BA File Offset: 0x000B4FBA
	internal static bool ?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x0400001F RID: 31 RVA: 0x000692B0 File Offset: 0x00067EB0
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_a;

	// Token: 0x04000020 RID: 32 RVA: 0x00069298 File Offset: 0x00067E98
	internal static method ?InitializedPerProcess$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000021 RID: 33 RVA: 0x000A7050 File Offset: 0x000A5C50
	public static method __m2mep@?IsInDllMain@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000022 RID: 34 RVA: 0x000A7060 File Offset: 0x000A5C60
	public static method __m2mep@?IsInProcessAttach@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000023 RID: 35 RVA: 0x000A7070 File Offset: 0x000A5C70
	public static method __m2mep@?IsInProcessDetach@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000024 RID: 36 RVA: 0x000A7080 File Offset: 0x000A5C80
	public static method __m2mep@?IsInVcclrit@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000025 RID: 37 RVA: 0x000A7090 File Offset: 0x000A5C90
	public static method __m2mep@?IsSafeForManagedCode@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000026 RID: 38 RVA: 0x000A70A0 File Offset: 0x000A5CA0
	public static method __m2mep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000027 RID: 39 RVA: 0x000A70B0 File Offset: 0x000A5CB0
	public static method __m2mep@?HasPerProcess@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000028 RID: 40 RVA: 0x000A70C0 File Offset: 0x000A5CC0
	public static method __m2mep@?HasNative@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000029 RID: 41 RVA: 0x000A70D0 File Offset: 0x000A5CD0
	public static method __m2mep@?NeedsInitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x0400002A RID: 42 RVA: 0x000A70E0 File Offset: 0x000A5CE0
	public static method __m2mep@?NeedsUninitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x0400002B RID: 43 RVA: 0x000A70F0 File Offset: 0x000A5CF0
	public static method __m2mep@?Initialize@DefaultDomain@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x0400002C RID: 44 RVA: 0x000A7190 File Offset: 0x000A5D90
	public static method __m2mep@?InitializeVtables@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002D RID: 45 RVA: 0x000A71A0 File Offset: 0x000A5DA0
	public static method __m2mep@?InitializeDefaultAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002E RID: 46 RVA: 0x000A71B0 File Offset: 0x000A5DB0
	public static method __m2mep@?InitializeNative@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002F RID: 47 RVA: 0x000A71C0 File Offset: 0x000A5DC0
	public static method __m2mep@?InitializePerProcess@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000030 RID: 48 RVA: 0x000A71D0 File Offset: 0x000A5DD0
	public static method __m2mep@?InitializePerAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000031 RID: 49 RVA: 0x000A71E0 File Offset: 0x000A5DE0
	public static method __m2mep@?InitializeUninitializer@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000032 RID: 50 RVA: 0x000A71F0 File Offset: 0x000A5DF0
	public static method __m2mep@?_Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000033 RID: 51 RVA: 0x000A7100 File Offset: 0x000A5D00
	public static method __m2mep@?UninitializeAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000034 RID: 52 RVA: 0x000A7110 File Offset: 0x000A5D10
	public static method __m2mep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000035 RID: 53 RVA: 0x000A7120 File Offset: 0x000A5D20
	public static method __m2mep@?UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000036 RID: 54 RVA: 0x000A7130 File Offset: 0x000A5D30
	public static method __m2mep@?DomainUnload@LanguageSupport@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@PE$AAVEventArgs@4@@Z;

	// Token: 0x04000037 RID: 55 RVA: 0x000A7140 File Offset: 0x000A5D40
	public static method __m2mep@?Cleanup@LanguageSupport@<CrtImplementationDetails>@@$$FAEAMXPE$AAVException@System@@@Z;

	// Token: 0x04000038 RID: 56 RVA: 0x000A7200 File Offset: 0x000A5E00
	public static method __m2mep@?Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FQEAAXXZ;

	// Token: 0x04000039 RID: 57 RVA: 0x000A7230 File Offset: 0x000A5E30
	public static method cctor@@$$FYMXXZ;

	// Token: 0x0400003A RID: 58 RVA: 0x000A7210 File Offset: 0x000A5E10
	public static method __m2mep@??0LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ;

	// Token: 0x0400003B RID: 59 RVA: 0x000A7220 File Offset: 0x000A5E20
	public static method __m2mep@??1LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ;

	// Token: 0x0400003C RID: 60 RVA: 0x000A7150 File Offset: 0x000A5D50
	public static method __m2mep@??0?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ;

	// Token: 0x0400003D RID: 61 RVA: 0x000A7160 File Offset: 0x000A5D60
	public static method __m2mep@??1?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ;

	// Token: 0x0400003E RID: 62 RVA: 0x000A7170 File Offset: 0x000A5D70
	public static method __m2mep@??4?$gcroot@PE$AAVString@System@@@@$$FQEAMAEAU0@PE$AAVString@System@@@Z;

	// Token: 0x0400003F RID: 63 RVA: 0x000A7180 File Offset: 0x000A5D80
	public static method __m2mep@??B?$gcroot@PE$AAVString@System@@@@$$FQEBMPE$AAVString@System@@XZ;

	// Token: 0x04000040 RID: 64 RVA: 0x00069320 File Offset: 0x00067F20
	public unsafe static int** __unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000041 RID: 65 RVA: 0x00069328 File Offset: 0x00067F28
	public unsafe static int** __unep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000042 RID: 66 RVA: 0x000A7298 File Offset: 0x000A5E98
	public static method __m2mep@??_M@$$FYMXPEAX_KHP6MX0@Z@Z;

	// Token: 0x04000043 RID: 67 RVA: 0x000A7278 File Offset: 0x000A5E78
	public static method __m2mep@?ArrayUnwindFilter@?A0xb5c87e7f@@$$FYAHPEAU_EXCEPTION_POINTERS@@@Z;

	// Token: 0x04000044 RID: 68 RVA: 0x000A7288 File Offset: 0x000A5E88
	public static method __m2mep@?__ArrayUnwind@@$$FYMXPEAX_KHP6MX0@Z@Z;

	// Token: 0x04000045 RID: 69
	[FixedAddressValueType]
	internal static ulong __exit_list_size_app_domain;

	// Token: 0x04000046 RID: 70
	[FixedAddressValueType]
	internal unsafe static method* __onexitbegin_app_domain;

	// Token: 0x04000047 RID: 71 RVA: 0x000B65A0 File Offset: 0x000B51A0
	internal static ulong __exit_list_size;

	// Token: 0x04000048 RID: 72
	[FixedAddressValueType]
	internal unsafe static method* __onexitend_app_domain;

	// Token: 0x04000049 RID: 73 RVA: 0x000B6590 File Offset: 0x000B5190
	internal unsafe static method* __onexitbegin_m;

	// Token: 0x0400004A RID: 74 RVA: 0x000B6598 File Offset: 0x000B5198
	internal unsafe static method* __onexitend_m;

	// Token: 0x0400004B RID: 75
	[FixedAddressValueType]
	internal static int ?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA;

	// Token: 0x0400004C RID: 76
	[FixedAddressValueType]
	internal unsafe static void* ?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA;

	// Token: 0x0400004D RID: 77 RVA: 0x000A72A8 File Offset: 0x000A5EA8
	public static method __m2mep@?_handle@AtExitLock@<CrtImplementationDetails>@@$$FCMPE$AAVGCHandle@InteropServices@Runtime@System@@XZ;

	// Token: 0x0400004E RID: 78 RVA: 0x000A73A8 File Offset: 0x000A5FA8
	public static method __m2mep@?_lock_Construct@AtExitLock@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@@Z;

	// Token: 0x0400004F RID: 79 RVA: 0x000A72B8 File Offset: 0x000A5EB8
	public static method __m2mep@?_lock_Set@AtExitLock@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@@Z;

	// Token: 0x04000050 RID: 80 RVA: 0x000A72C8 File Offset: 0x000A5EC8
	public static method __m2mep@?_lock_Get@AtExitLock@<CrtImplementationDetails>@@$$FCMPE$AAVObject@System@@XZ;

	// Token: 0x04000051 RID: 81 RVA: 0x000A72D8 File Offset: 0x000A5ED8
	public static method __m2mep@?_lock_Destruct@AtExitLock@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000052 RID: 82 RVA: 0x000A72E8 File Offset: 0x000A5EE8
	public static method __m2mep@?IsInitialized@AtExitLock@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000053 RID: 83 RVA: 0x000A73B8 File Offset: 0x000A5FB8
	public static method __m2mep@?AddRef@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000054 RID: 84 RVA: 0x000A72F8 File Offset: 0x000A5EF8
	public static method __m2mep@?RemoveRef@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000055 RID: 85 RVA: 0x000A7308 File Offset: 0x000A5F08
	public static method __m2mep@?Enter@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000056 RID: 86 RVA: 0x000A7318 File Offset: 0x000A5F18
	public static method __m2mep@?Exit@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000057 RID: 87 RVA: 0x000A7328 File Offset: 0x000A5F28
	public static method __m2mep@?__global_lock@?A0xc4a6f7f0@@$$FYA_NXZ;

	// Token: 0x04000058 RID: 88 RVA: 0x000A7338 File Offset: 0x000A5F38
	public static method __m2mep@?__global_unlock@?A0xc4a6f7f0@@$$FYA_NXZ;

	// Token: 0x04000059 RID: 89 RVA: 0x000A73C8 File Offset: 0x000A5FC8
	public static method __m2mep@?__alloc_global_lock@?A0xc4a6f7f0@@$$FYA_NXZ;

	// Token: 0x0400005A RID: 90 RVA: 0x000A7348 File Offset: 0x000A5F48
	public static method __m2mep@?__dealloc_global_lock@?A0xc4a6f7f0@@$$FYAXXZ;

	// Token: 0x0400005B RID: 91 RVA: 0x000A7358 File Offset: 0x000A5F58
	public static method __m2mep@?_atexit_helper@@$$J0YMHP6MXXZPEA_KPEAPEAP6MXXZ2@Z;

	// Token: 0x0400005C RID: 92 RVA: 0x000A7368 File Offset: 0x000A5F68
	public static method __m2mep@?_exit_callback@@$$J0YMXXZ;

	// Token: 0x0400005D RID: 93 RVA: 0x000A73D8 File Offset: 0x000A5FD8
	public static method __m2mep@?_initatexit_m@@$$J0YMHXZ;

	// Token: 0x0400005E RID: 94 RVA: 0x000A73E8 File Offset: 0x000A5FE8
	public static method __m2mep@?_onexit_m@@$$J0YMP6MHXZP6MHXZ@Z;

	// Token: 0x0400005F RID: 95 RVA: 0x000A7378 File Offset: 0x000A5F78
	public static method __m2mep@?_atexit_m@@$$J0YMHP6MXXZ@Z;

	// Token: 0x04000060 RID: 96 RVA: 0x000A73F8 File Offset: 0x000A5FF8
	public static method __m2mep@?_initatexit_app_domain@@$$J0YMHXZ;

	// Token: 0x04000061 RID: 97 RVA: 0x000A7388 File Offset: 0x000A5F88
	public static method __m2mep@?_app_exit_callback@@$$J0YMXXZ;

	// Token: 0x04000062 RID: 98 RVA: 0x000A7408 File Offset: 0x000A6008
	public static method __m2mep@?_onexit_m_appdomain@@$$J0YMP6MHXZP6MHXZ@Z;

	// Token: 0x04000063 RID: 99 RVA: 0x000A7398 File Offset: 0x000A5F98
	public static method __m2mep@?_atexit_m_appdomain@@$$J0YMHP6MXXZ@Z;

	// Token: 0x04000064 RID: 100 RVA: 0x000A7418 File Offset: 0x000A6018
	public static method __m2mep@?_initterm_e@@$$FYMHPEAP6AHXZ0@Z;

	// Token: 0x04000065 RID: 101 RVA: 0x000A7428 File Offset: 0x000A6028
	public static method __m2mep@?_initterm@@$$FYMXPEAP6AXXZ0@Z;

	// Token: 0x04000066 RID: 102 RVA: 0x000A7438 File Offset: 0x000A6038
	public static method __m2mep@?Handle@ThisModule@<CrtImplementationDetails>@@$$FCM?AVModuleHandle@System@@XZ;

	// Token: 0x04000067 RID: 103 RVA: 0x000A7458 File Offset: 0x000A6058
	public static method __m2mep@?_initterm_m@@$$FYMXPEBQ6MPEBXXZ0@Z;

	// Token: 0x04000068 RID: 104 RVA: 0x000A7448 File Offset: 0x000A6048
	public static method __m2mep@??$ResolveMethod@$$A6MPEBXXZ@ThisModule@<CrtImplementationDetails>@@$$FSMP6MPEBXXZP6MPEBXXZ@Z;

	// Token: 0x04000069 RID: 105 RVA: 0x000A7468 File Offset: 0x000A6068
	public static method __m2mep@?___CxxCallUnwindDtor@@$$J0YMXP6MXPEAX@Z0@Z;

	// Token: 0x0400006A RID: 106 RVA: 0x000A7478 File Offset: 0x000A6078
	public static method __m2mep@?___CxxCallUnwindDelDtor@@$$J0YMXP6MXPEAX@Z0@Z;

	// Token: 0x0400006B RID: 107 RVA: 0x000A7488 File Offset: 0x000A6088
	public static method __m2mep@?___CxxCallUnwindVecDtor@@$$J0YMXP6MXPEAX_KHP6MX0@Z@Z01H2@Z;

	// Token: 0x0400006C RID: 108 RVA: 0x000B5C60 File Offset: 0x000B4860
	public static method __m2mep@?L_WinDuplicateHandle@@$$J0YAHPEAX00PEAPEAXIHIHPEB_W@Z;

	// Token: 0x0400006D RID: 109 RVA: 0x000B5C50 File Offset: 0x000B4850
	public static method __m2mep@?L_LeadThreadCreateAndRun@@$$FYAHPEAU_LEAD_THREAD_DATA@@@Z;

	// Token: 0x0400006E RID: 110 RVA: 0x000B5C40 File Offset: 0x000B4840
	public static method __m2mep@?L_WinCreateEventW@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HHPEB_WH1@Z;

	// Token: 0x0400006F RID: 111 RVA: 0x000B5C30 File Offset: 0x000B4830
	public static method __m2mep@?L_WinCloseHandle@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x04000070 RID: 112 RVA: 0x000B5C20 File Offset: 0x000B4820
	public static method __m2mep@?L_WinCreateMutexW@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HPEB_WH1@Z;

	// Token: 0x04000071 RID: 113 RVA: 0x000693A0 File Offset: 0x00067FA0
	internal static $ArrayType$$$BY0P@$$CBD ??_C@_0P@GHFPNOJB@bad?5allocation?$AA@;

	// Token: 0x04000072 RID: 114 RVA: 0x000B78D0 File Offset: 0x000B64D0
	internal static double LT_NaN;

	// Token: 0x04000073 RID: 115 RVA: 0x000694C8 File Offset: 0x000680C8
	internal static $ArrayType$$$BY01$$CBI _mynan;

	// Token: 0x04000074 RID: 116 RVA: 0x000692B8 File Offset: 0x00067EB8
	internal static method LT_NaN$initializer$;

	// Token: 0x04000075 RID: 117 RVA: 0x000B6908 File Offset: 0x000B5508
	internal static int __@@_PchSym_@00@UyowUBIUCCEUhlfixvhUovzwBFUwlgmvgUurogvihUxnkUcGEivovzhvBJCAAIUhgwzucOlyq@;

	// Token: 0x04000076 RID: 118 RVA: 0x000AD458 File Offset: 0x000AC058
	internal unsafe static sbyte* _bad_alloc_Message;

	// Token: 0x04000077 RID: 119 RVA: 0x000B5C10 File Offset: 0x000B4810
	public static method __m2mep@?L_GetScreenDpiX@@$$J0YAHXZ;

	// Token: 0x04000078 RID: 120 RVA: 0x000B5C00 File Offset: 0x000B4800
	public static method __m2mep@?L_GetScreenDpiY@@$$J0YAHXZ;

	// Token: 0x04000079 RID: 121 RVA: 0x000B5BF0 File Offset: 0x000B47F0
	public static method __m2mep@?L_MemoryCopy@@$$J0YAPEAXPEAXPEBX_K@Z;

	// Token: 0x0400007A RID: 122 RVA: 0x000B5BE0 File Offset: 0x000B47E0
	public static method __m2mep@?L_MemoryMove@@$$J0YAXPEAXPEBX_K@Z;

	// Token: 0x0400007B RID: 123 RVA: 0x000B5BD0 File Offset: 0x000B47D0
	public static method __m2mep@?L_MemoryCompare@@$$J0YAHPEBX0_K@Z;

	// Token: 0x0400007C RID: 124 RVA: 0x000B5BC0 File Offset: 0x000B47C0
	public static method __m2mep@?L_MemoryCompareI@@$$J0YAHPEBX0_K@Z;

	// Token: 0x0400007D RID: 125 RVA: 0x000B5BB0 File Offset: 0x000B47B0
	public static method __m2mep@?L_MemorySet@@$$J0YAXPEAXH_K@Z;

	// Token: 0x0400007E RID: 126 RVA: 0x000B5BA0 File Offset: 0x000B47A0
	public static method __m2mep@?L_MemoryChr@@$$J0YAPEBXPEBXH_K@Z;

	// Token: 0x0400007F RID: 127 RVA: 0x000B5B90 File Offset: 0x000B4790
	public static method __m2mep@?L_GlobalAlloc@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x04000080 RID: 128 RVA: 0x000B5B80 File Offset: 0x000B4780
	public static method __m2mep@?L_GlobalAllocInit@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x04000081 RID: 129 RVA: 0x000B5B70 File Offset: 0x000B4770
	public static method __m2mep@?L_GlobalRealloc@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x04000082 RID: 130 RVA: 0x000B5B60 File Offset: 0x000B4760
	public static method __m2mep@?L_GlobalFree@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x04000083 RID: 131 RVA: 0x000B5B50 File Offset: 0x000B4750
	public static method __m2mep@?L_LocalAlloc@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x04000084 RID: 132 RVA: 0x000B5B40 File Offset: 0x000B4740
	public static method __m2mep@?L_LocalAllocInit@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x04000085 RID: 133 RVA: 0x000B5B30 File Offset: 0x000B4730
	public static method __m2mep@?L_LocalRealloc@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x04000086 RID: 134 RVA: 0x000B5B20 File Offset: 0x000B4720
	public static method __m2mep@?L_LocalReallocInit@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x04000087 RID: 135 RVA: 0x000B5B10 File Offset: 0x000B4710
	public static method __m2mep@?L_LocalFree@@$$J0YAXPEAXHPEB_W@Z;

	// Token: 0x04000088 RID: 136 RVA: 0x000B5B00 File Offset: 0x000B4700
	public static method __m2mep@?L_OsAllocHandle@@$$J0YAPEAXI_KHPEB_W@Z;

	// Token: 0x04000089 RID: 137 RVA: 0x000B5AF0 File Offset: 0x000B46F0
	public static method __m2mep@?L_OsAllocHandleInit@@$$J0YAPEAXI_KHPEB_W@Z;

	// Token: 0x0400008A RID: 138 RVA: 0x000B5AE0 File Offset: 0x000B46E0
	public static method __m2mep@?L_OsReallocHandle@@$$J0YAPEAXPEAX_KIHPEB_W@Z;

	// Token: 0x0400008B RID: 139 RVA: 0x000B5AD0 File Offset: 0x000B46D0
	public static method __m2mep@?L_OsLockHandle@@$$J0YAPEAXPEAX@Z;

	// Token: 0x0400008C RID: 140 RVA: 0x000B5AC0 File Offset: 0x000B46C0
	public static method __m2mep@?L_OsUnlockHandle@@$$J0YAHPEAX@Z;

	// Token: 0x0400008D RID: 141 RVA: 0x000B5AB0 File Offset: 0x000B46B0
	public static method __m2mep@?L_OsFreeHandle@@$$J0YAPEAXPEAXHPEB_W@Z;

	// Token: 0x0400008E RID: 142 RVA: 0x000B5AA0 File Offset: 0x000B46A0
	public static method __m2mep@?L_ResourceLogStart@@$$J0YAXI@Z;

	// Token: 0x0400008F RID: 143 RVA: 0x000B5A90 File Offset: 0x000B4690
	public static method __m2mep@?L_ResourceLogStop@@$$J0YAXPEB_W@Z;

	// Token: 0x04000090 RID: 144 RVA: 0x000B5A80 File Offset: 0x000B4680
	public static method __m2mep@?L_ResourceLog@@$$J0YAXW4RESOURCE_LOG_TYPE@@_KIIIHPEB_W@Z;

	// Token: 0x04000091 RID: 145 RVA: 0x000B5A70 File Offset: 0x000B4670
	public static method __m2mep@?L_ResourceAdd@@$$J0YAXW4RESOURCE_TYPE@@PEAXHPEB_W@Z;

	// Token: 0x04000092 RID: 146 RVA: 0x000B5A60 File Offset: 0x000B4660
	public static method __m2mep@?L_ResourceRemove@@$$J0YAXW4RESOURCE_TYPE@@PEAXHPEB_W@Z;

	// Token: 0x04000093 RID: 147 RVA: 0x000B5A50 File Offset: 0x000B4650
	public static method __m2mep@?L_ResourceLeakDetect@@$$J0YAXH@Z;

	// Token: 0x04000094 RID: 148 RVA: 0x000B5A40 File Offset: 0x000B4640
	public static method __m2mep@?L_ResourceLeakReport@@$$J0YAXPEB_W@Z;

	// Token: 0x04000095 RID: 149 RVA: 0x000B5A30 File Offset: 0x000B4630
	public static method __m2mep@?L_Setlocale@@$$FYAPEADHPEBD@Z;

	// Token: 0x04000096 RID: 150 RVA: 0x000B5A20 File Offset: 0x000B4620
	public static method __m2mep@?L_WinCreateDCA@@$$J0YAPEAUHDC__@@PEBD00PEBU_devicemodeA@@HPEB_W@Z;

	// Token: 0x04000097 RID: 151 RVA: 0x000B5A10 File Offset: 0x000B4610
	public static method __m2mep@?L_WinCreateDCW@@$$J0YAPEAUHDC__@@PEB_W00PEBU_devicemodeW@@H0@Z;

	// Token: 0x04000098 RID: 152 RVA: 0x000B5A00 File Offset: 0x000B4600
	public static method __m2mep@?L_WinCreateCompatibleDC@@$$J0YAPEAUHDC__@@PEAU1@HPEB_W@Z;

	// Token: 0x04000099 RID: 153 RVA: 0x000B59F0 File Offset: 0x000B45F0
	public static method __m2mep@?L_WinDeleteDC@@$$J0YAHPEAUHDC__@@HPEB_W@Z;

	// Token: 0x0400009A RID: 154 RVA: 0x000B59E0 File Offset: 0x000B45E0
	public static method __m2mep@?L_WinGetDC@@$$J0YAPEAUHDC__@@PEAUHWND__@@HPEB_W@Z;

	// Token: 0x0400009B RID: 155 RVA: 0x000B59D0 File Offset: 0x000B45D0
	public static method __m2mep@?L_WinGetDCEx@@$$J0YAPEAUHDC__@@PEAUHWND__@@PEAUHRGN__@@IHPEB_W@Z;

	// Token: 0x0400009C RID: 156 RVA: 0x000B59C0 File Offset: 0x000B45C0
	public static method __m2mep@?L_WinGetWindowDC@@$$J0YAPEAUHDC__@@PEAUHWND__@@HPEB_W@Z;

	// Token: 0x0400009D RID: 157 RVA: 0x000B59B0 File Offset: 0x000B45B0
	public static method __m2mep@?L_WinReleaseDC@@$$J0YAHPEAUHWND__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x0400009E RID: 158 RVA: 0x000B59A0 File Offset: 0x000B45A0
	public static method __m2mep@?L_WinDeleteObject@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x0400009F RID: 159 RVA: 0x000B5990 File Offset: 0x000B4590
	public static method __m2mep@?L_WinCreateBitmap@@$$J0YAPEAUHBITMAP__@@HHIIPEBXHPEB_W@Z;

	// Token: 0x040000A0 RID: 160 RVA: 0x000B5980 File Offset: 0x000B4580
	public static method __m2mep@?L_WinCreateBitmapIndirect@@$$J0YAPEAUHBITMAP__@@PEBUtagBITMAP@@HPEB_W@Z;

	// Token: 0x040000A1 RID: 161 RVA: 0x000B5970 File Offset: 0x000B4570
	public static method __m2mep@?L_WinCreateCompatibleBitmap@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@HHHPEB_W@Z;

	// Token: 0x040000A2 RID: 162 RVA: 0x000B5960 File Offset: 0x000B4560
	public static method __m2mep@?L_WinCreateDIBitmap@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEBUtagBITMAPINFOHEADER@@IPEBXPEBUtagBITMAPINFO@@IHPEB_W@Z;

	// Token: 0x040000A3 RID: 163 RVA: 0x000B5950 File Offset: 0x000B4550
	public static method __m2mep@?L_WinCreateDIBSection@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEBUtagBITMAPINFO@@IPEAPEAXPEAXIHPEB_W@Z;

	// Token: 0x040000A4 RID: 164 RVA: 0x000B5940 File Offset: 0x000B4540
	public static method __m2mep@?L_WinLoadBitmapA@@$$J0YAPEAUHBITMAP__@@PEAUHINSTANCE__@@PEBDHPEB_W@Z;

	// Token: 0x040000A5 RID: 165 RVA: 0x000B5930 File Offset: 0x000B4530
	public static method __m2mep@?L_WinLoadBitmapW@@$$J0YAPEAUHBITMAP__@@PEAUHINSTANCE__@@PEB_WH1@Z;

	// Token: 0x040000A6 RID: 166 RVA: 0x000B5920 File Offset: 0x000B4520
	public static method __m2mep@?L_WinLoadImageA@@$$J0YAPEAXPEAUHINSTANCE__@@PEBDIHHIHPEB_W@Z;

	// Token: 0x040000A7 RID: 167 RVA: 0x000B5910 File Offset: 0x000B4510
	public static method __m2mep@?L_WinLoadImageW@@$$J0YAPEAXPEAUHINSTANCE__@@PEB_WIHHIH1@Z;

	// Token: 0x040000A8 RID: 168 RVA: 0x000B5900 File Offset: 0x000B4500
	public static method __m2mep@?L_WinCreatePen@@$$J0YAPEAUHPEN__@@HHKHPEB_W@Z;

	// Token: 0x040000A9 RID: 169 RVA: 0x000B58F0 File Offset: 0x000B44F0
	public static method __m2mep@?L_WinCreatePenIndirect@@$$J0YAPEAUHPEN__@@PEBUtagLOGPEN@@HPEB_W@Z;

	// Token: 0x040000AA RID: 170 RVA: 0x000B58E0 File Offset: 0x000B44E0
	public static method __m2mep@?L_WinExtCreatePen@@$$J0YAPEAUHPEN__@@IIPEBUtagLOGBRUSH@@IPEBIHPEB_W@Z;

	// Token: 0x040000AB RID: 171 RVA: 0x000B58D0 File Offset: 0x000B44D0
	public static method __m2mep@?L_WinCreateBrushIndirect@@$$J0YAPEAUHBRUSH__@@PEBUtagLOGBRUSH@@HPEB_W@Z;

	// Token: 0x040000AC RID: 172 RVA: 0x000B58C0 File Offset: 0x000B44C0
	public static method __m2mep@?L_WinCreateDIBPatternBrushPt@@$$J0YAPEAUHBRUSH__@@PEBXIHPEB_W@Z;

	// Token: 0x040000AD RID: 173 RVA: 0x000B58B0 File Offset: 0x000B44B0
	public static method __m2mep@?L_WinCreateHatchBrush@@$$J0YAPEAUHBRUSH__@@HKHPEB_W@Z;

	// Token: 0x040000AE RID: 174 RVA: 0x000B58A0 File Offset: 0x000B44A0
	public static method __m2mep@?L_WinCreatePatternBrush@@$$J0YAPEAUHBRUSH__@@PEAUHBITMAP__@@HPEB_W@Z;

	// Token: 0x040000AF RID: 175 RVA: 0x000B5890 File Offset: 0x000B4490
	public static method __m2mep@?L_WinCreateSolidBrush@@$$J0YAPEAUHBRUSH__@@KHPEB_W@Z;

	// Token: 0x040000B0 RID: 176 RVA: 0x000B5880 File Offset: 0x000B4480
	public static method __m2mep@?L_WinCreatePalette@@$$J0YAPEAUHPALETTE__@@PEBUtagLOGPALETTE@@HPEB_W@Z;

	// Token: 0x040000B1 RID: 177 RVA: 0x000B5870 File Offset: 0x000B4470
	public static method __m2mep@?L_WinCreateFontA@@$$J0YAPEAUHFONT__@@HHHHHIIIIIIIIPEBDHPEB_W@Z;

	// Token: 0x040000B2 RID: 178 RVA: 0x000B5860 File Offset: 0x000B4460
	public static method __m2mep@?L_WinCreateFontW@@$$J0YAPEAUHFONT__@@HHHHHIIIIIIIIPEB_WH0@Z;

	// Token: 0x040000B3 RID: 179 RVA: 0x000B5850 File Offset: 0x000B4450
	public static method __m2mep@?L_WinCreateFontIndirectA@@$$J0YAPEAUHFONT__@@PEBUtagLOGFONTA@@HPEB_W@Z;

	// Token: 0x040000B4 RID: 180 RVA: 0x000B5840 File Offset: 0x000B4440
	public static method __m2mep@?L_WinCreateFontIndirectW@@$$J0YAPEAUHFONT__@@PEBUtagLOGFONTW@@HPEB_W@Z;

	// Token: 0x040000B5 RID: 181 RVA: 0x000B5830 File Offset: 0x000B4430
	public static method __m2mep@?L_WinCreateEllipticRgn@@$$J0YAPEAUHRGN__@@HHHHHPEB_W@Z;

	// Token: 0x040000B6 RID: 182 RVA: 0x000B5820 File Offset: 0x000B4420
	public static method __m2mep@?L_WinCreateEllipticRgnIndirect@@$$J0YAPEAUHRGN__@@PEBUtagRECT@@HPEB_W@Z;

	// Token: 0x040000B7 RID: 183 RVA: 0x000B5810 File Offset: 0x000B4410
	public static method __m2mep@?L_WinCreatePolygonRgn@@$$J0YAPEAUHRGN__@@PEBUtagPOINT@@HHHPEB_W@Z;

	// Token: 0x040000B8 RID: 184 RVA: 0x000B5800 File Offset: 0x000B4400
	public static method __m2mep@?L_WinCreatePolyPolygonRgn@@$$J0YAPEAUHRGN__@@PEBUtagPOINT@@PEBHHHHPEB_W@Z;

	// Token: 0x040000B9 RID: 185 RVA: 0x000B57F0 File Offset: 0x000B43F0
	public static method __m2mep@?L_WinCreateRectRgn@@$$J0YAPEAUHRGN__@@HHHHHPEB_W@Z;

	// Token: 0x040000BA RID: 186 RVA: 0x000B57E0 File Offset: 0x000B43E0
	public static method __m2mep@?L_WinCreateRectRgnIndirect@@$$J0YAPEAUHRGN__@@PEBUtagRECT@@HPEB_W@Z;

	// Token: 0x040000BB RID: 187 RVA: 0x000B57D0 File Offset: 0x000B43D0
	public static method __m2mep@?L_WinCreateRoundRectRgn@@$$J0YAPEAUHRGN__@@HHHHHHHPEB_W@Z;

	// Token: 0x040000BC RID: 188 RVA: 0x000B57C0 File Offset: 0x000B43C0
	public static method __m2mep@?L_WinExtCreateRegion@@$$J0YAPEAUHRGN__@@PEBUtagXFORM@@IPEBU_RGNDATA@@HPEB_W@Z;

	// Token: 0x040000BD RID: 189 RVA: 0x000B57B0 File Offset: 0x000B43B0
	public static method __m2mep@?L_WinPathToRegion@@$$J0YAPEAUHRGN__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000BE RID: 190 RVA: 0x000B57A0 File Offset: 0x000B43A0
	public static method __m2mep@?L_WinCreateWindowExA@@$$J0YAPEAUHWND__@@IPEBD0IHHHHPEAU1@PEAUHMENU__@@PEAUHINSTANCE__@@PEAXHPEB_W@Z;

	// Token: 0x040000BF RID: 191 RVA: 0x000B5790 File Offset: 0x000B4390
	public static method __m2mep@?L_WinCreateWindowExW@@$$J0YAPEAUHWND__@@IPEB_W0IHHHHPEAU1@PEAUHMENU__@@PEAUHINSTANCE__@@PEAXH0@Z;

	// Token: 0x040000C0 RID: 192 RVA: 0x000B5780 File Offset: 0x000B4380
	public static method __m2mep@?L_WinDestroyWindow@@$$J0YAHPEAUHWND__@@HPEB_W@Z;

	// Token: 0x040000C1 RID: 193 RVA: 0x000B5770 File Offset: 0x000B4370
	public static method __m2mep@?L_WinCreateDialogIndirectParamA@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBUDLGTEMPLATE@@PEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000C2 RID: 194 RVA: 0x000B5760 File Offset: 0x000B4360
	public static method __m2mep@?L_WinCreateDialogIndirectParamW@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBUDLGTEMPLATE@@PEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000C3 RID: 195 RVA: 0x000B5750 File Offset: 0x000B4350
	public static method __m2mep@?L_WinCreateDialogParamA@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBDPEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000C4 RID: 196 RVA: 0x000B5740 File Offset: 0x000B4340
	public static method __m2mep@?L_WinCreateDialogParamW@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEB_WPEAU1@P6A_J2I_K_J@Z4H1@Z;

	// Token: 0x040000C5 RID: 197 RVA: 0x000B5730 File Offset: 0x000B4330
	public static method __m2mep@?L_WinCreateFileA@@$$J0YAPEAXPEBDIIPEAU_SECURITY_ATTRIBUTES@@IIPEAXHPEB_W@Z;

	// Token: 0x040000C6 RID: 198 RVA: 0x000B5720 File Offset: 0x000B4320
	public static method __m2mep@?L_WinCreateFileW@@$$J0YAPEAXPEB_WIIPEAU_SECURITY_ATTRIBUTES@@IIPEAXH0@Z;

	// Token: 0x040000C7 RID: 199 RVA: 0x000B5710 File Offset: 0x000B4310
	public static method __m2mep@?L_WinCreateFileMappingA@@$$J0YAPEAXPEAXPEAU_SECURITY_ATTRIBUTES@@IIIPEBDHPEB_W@Z;

	// Token: 0x040000C8 RID: 200 RVA: 0x000B5700 File Offset: 0x000B4300
	public static method __m2mep@?L_WinCreateFileMappingW@@$$J0YAPEAXPEAXPEAU_SECURITY_ATTRIBUTES@@IIIPEB_WH2@Z;

	// Token: 0x040000C9 RID: 201 RVA: 0x000B56F0 File Offset: 0x000B42F0
	public static method __m2mep@?L_WinCloseEnhMetaFile@@$$J0YAPEAUHENHMETAFILE__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000CA RID: 202 RVA: 0x000B56E0 File Offset: 0x000B42E0
	public static method __m2mep@?L_WinCopyEnhMetaFileA@@$$J0YAPEAUHENHMETAFILE__@@PEAU1@PEBDHPEB_W@Z;

	// Token: 0x040000CB RID: 203 RVA: 0x000B56D0 File Offset: 0x000B42D0
	public static method __m2mep@?L_WinCopyEnhMetaFileW@@$$J0YAPEAUHENHMETAFILE__@@PEAU1@PEB_WH1@Z;

	// Token: 0x040000CC RID: 204 RVA: 0x000B56C0 File Offset: 0x000B42C0
	public static method __m2mep@?L_WinCreateEnhMetaFileA@@$$J0YAPEAUHDC__@@PEAU1@PEBDPEBUtagRECT@@1HPEB_W@Z;

	// Token: 0x040000CD RID: 205 RVA: 0x000B56B0 File Offset: 0x000B42B0
	public static method __m2mep@?L_WinCreateEnhMetaFileW@@$$J0YAPEAUHDC__@@PEAU1@PEB_WPEBUtagRECT@@1H1@Z;

	// Token: 0x040000CE RID: 206 RVA: 0x000B56A0 File Offset: 0x000B42A0
	public static method __m2mep@?L_WinDeleteEnhMetaFile@@$$J0YAHPEAUHENHMETAFILE__@@HPEB_W@Z;

	// Token: 0x040000CF RID: 207 RVA: 0x000B5690 File Offset: 0x000B4290
	public static method __m2mep@?L_WinGetEnhMetaFileA@@$$J0YAPEAUHENHMETAFILE__@@PEBDHPEB_W@Z;

	// Token: 0x040000D0 RID: 208 RVA: 0x000B5680 File Offset: 0x000B4280
	public static method __m2mep@?L_WinGetEnhMetaFileW@@$$J0YAPEAUHENHMETAFILE__@@PEB_WH0@Z;

	// Token: 0x040000D1 RID: 209 RVA: 0x000B5670 File Offset: 0x000B4270
	public static method __m2mep@?L_WinCloseMetaFile@@$$J0YAPEAUHMETAFILE__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000D2 RID: 210 RVA: 0x000B5660 File Offset: 0x000B4260
	public static method __m2mep@?L_WinCopyMetaFileA@@$$J0YAPEAUHMETAFILE__@@PEAU1@PEBDHPEB_W@Z;

	// Token: 0x040000D3 RID: 211 RVA: 0x000B5650 File Offset: 0x000B4250
	public static method __m2mep@?L_WinCopyMetaFileW@@$$J0YAPEAUHMETAFILE__@@PEAU1@PEB_WH1@Z;

	// Token: 0x040000D4 RID: 212 RVA: 0x000B5640 File Offset: 0x000B4240
	public static method __m2mep@?L_WinCreateMetaFileA@@$$J0YAPEAUHDC__@@PEBDHPEB_W@Z;

	// Token: 0x040000D5 RID: 213 RVA: 0x000B5630 File Offset: 0x000B4230
	public static method __m2mep@?L_WinCreateMetaFileW@@$$J0YAPEAUHDC__@@PEB_WH0@Z;

	// Token: 0x040000D6 RID: 214 RVA: 0x000B5620 File Offset: 0x000B4220
	public static method __m2mep@?L_WinDeleteMetaFile@@$$J0YAHPEAUHMETAFILE__@@HPEB_W@Z;

	// Token: 0x040000D7 RID: 215 RVA: 0x000B5610 File Offset: 0x000B4210
	public static method __m2mep@?L_WinGetMetaFileA@@$$J0YAPEAUHMETAFILE__@@PEBDHPEB_W@Z;

	// Token: 0x040000D8 RID: 216 RVA: 0x000B5600 File Offset: 0x000B4200
	public static method __m2mep@?L_WinGetMetaFileW@@$$J0YAPEAUHMETAFILE__@@PEB_WH0@Z;

	// Token: 0x040000D9 RID: 217 RVA: 0x000B55F0 File Offset: 0x000B41F0
	public static method __m2mep@?L_WinSetMetaFileBitsEx@@$$J0YAPEAUHMETAFILE__@@IPEBEHPEB_W@Z;

	// Token: 0x040000DA RID: 218 RVA: 0x000B55E0 File Offset: 0x000B41E0
	public static method __m2mep@?L_WinSetEnhMetaFileBits@@$$J0YAPEAUHENHMETAFILE__@@IPEBEHPEB_W@Z;

	// Token: 0x040000DB RID: 219 RVA: 0x000B55D0 File Offset: 0x000B41D0
	public static method __m2mep@?L_WinCreateThread@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@_KP6AKPEAX@Z2KPEAKHPEB_W@Z;

	// Token: 0x040000DC RID: 220 RVA: 0x000B55C0 File Offset: 0x000B41C0
	public static method __m2mep@?L_WinCreateEventA@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HHPEBDHPEB_W@Z;

	// Token: 0x040000DD RID: 221 RVA: 0x000B55B0 File Offset: 0x000B41B0
	public static method __m2mep@?L_WinCreateMutexA@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HPEBDHPEB_W@Z;

	// Token: 0x040000DE RID: 222 RVA: 0x000B55A0 File Offset: 0x000B41A0
	public static method __m2mep@?L_HeapInit@@$$FYAPEAU_HEAPDESC@@_K@Z;

	// Token: 0x040000DF RID: 223 RVA: 0x000B5590 File Offset: 0x000B4190
	public static method __m2mep@?L_HeapTerm@@$$FYAXPEAU_HEAPDESC@@@Z;

	// Token: 0x040000E0 RID: 224 RVA: 0x000B5580 File Offset: 0x000B4180
	public static method __m2mep@?L_HeapFree@@$$FYAXPEAU_HEAPDESC@@_K@Z;

	// Token: 0x040000E1 RID: 225 RVA: 0x000B5570 File Offset: 0x000B4170
	public static method __m2mep@?L_CalcConvertSize@@$$FYAIHHHH@Z;

	// Token: 0x040000E2 RID: 226 RVA: 0x000B5560 File Offset: 0x000B4160
	public static method __m2mep@?L_CompareBitmapToPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E3 RID: 227 RVA: 0x000B5550 File Offset: 0x000B4150
	public static method __m2mep@?L_CopyGrayParams@@$$FYAHPEAU_BITMAPHANDLE@@0H@Z;

	// Token: 0x040000E4 RID: 228 RVA: 0x000B5540 File Offset: 0x000B4140
	public static method __m2mep@?L_CopyPlaybackParms@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x040000E5 RID: 229 RVA: 0x000B5530 File Offset: 0x000B4130
	public static method __m2mep@?L_CosValue@@$$FYAHH@Z;

	// Token: 0x040000E6 RID: 230 RVA: 0x000B5520 File Offset: 0x000B4120
	public static method __m2mep@?L_CreateBitmapFixedPalette@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000E7 RID: 231 RVA: 0x000B5510 File Offset: 0x000B4110
	public static method __m2mep@?L_CreateBitmapGrayPalette@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000E8 RID: 232 RVA: 0x000B5500 File Offset: 0x000B4100
	public static method __m2mep@?L_CreateFixedPalette@@$$FYAPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E9 RID: 233 RVA: 0x000B54F0 File Offset: 0x000B40F0
	public static method __m2mep@?L_CreateGrayPalette@@$$FYAPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000EA RID: 234 RVA: 0x000B54E0 File Offset: 0x000B40E0
	public static method __m2mep@?L_CreatePalette@@$$FYAPEAXPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000EB RID: 235 RVA: 0x000B54D0 File Offset: 0x000B40D0
	public static method __m2mep@?L_SetBitmapNewPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@H@Z;

	// Token: 0x040000EC RID: 236 RVA: 0x000B54C0 File Offset: 0x000B40C0
	public static method __m2mep@?L_CreateNewPalette@@$$FYAPEAUtagRGBQUAD@@PEAU1@I@Z;

	// Token: 0x040000ED RID: 237 RVA: 0x000B54B0 File Offset: 0x000B40B0
	public static method __m2mep@?L_CreateSystemPalette@@$$FYAPEAUHPALETTE__@@XZ;

	// Token: 0x040000EE RID: 238 RVA: 0x000B54A0 File Offset: 0x000B40A0
	public static method __m2mep@?L_GetNearestPaletteIndex@@$$FYAIPEAU_BITMAPHANDLE@@K@Z;

	// Token: 0x040000EF RID: 239 RVA: 0x000B5490 File Offset: 0x000B4090
	public static method __m2mep@?L_DupBitmapNewDim@@$$FYAHPEAU_BITMAPHANDLE@@0IHHHI@Z;

	// Token: 0x040000F0 RID: 240 RVA: 0x000B5480 File Offset: 0x000B4080
	public static method __m2mep@?L_FilterIO@@$$FYAXPEAP6APEAUL_HFILE__@@PEA_WHHPEAX@ZPEAP6AIPEAU1@PEAEI1@Z5PEAP6A_J3_JH1@ZPEAP6AH31@ZPEAPEAX9999@Z;

	// Token: 0x040000F1 RID: 241 RVA: 0x000B5470 File Offset: 0x000B4070
	public static method __m2mep@?L_GetFilterIOData@@$$FYAXPEAPEAX0000@Z;

	// Token: 0x040000F2 RID: 242 RVA: 0x000B5460 File Offset: 0x000B4060
	public static method __m2mep@?L_FindPaletteIndex@@$$FYAIPEAUtagRGBQUAD@@IIII@Z;

	// Token: 0x040000F3 RID: 243 RVA: 0x000B5450 File Offset: 0x000B4050
	public static method __m2mep@?L_FlipCompressedBuffer@@$$FYAHPEAG0I@Z;

	// Token: 0x040000F4 RID: 244 RVA: 0x000B5440 File Offset: 0x000B4040
	public static method __m2mep@?L_FreeDuplicateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040000F5 RID: 245 RVA: 0x000B5430 File Offset: 0x000B4030
	public static method __m2mep@?L_FreeGrayParams@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000F6 RID: 246 RVA: 0x000B5420 File Offset: 0x000B4020
	public static method __m2mep@?L_Get1BitOnTable@@$$FYAPEAEXZ;

	// Token: 0x040000F7 RID: 247 RVA: 0x000B5410 File Offset: 0x000B4010
	public static method __m2mep@?L_GetBitmapColorCountExt@@$$FYAHPEAU_BITMAPHANDLE@@PEAIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000F8 RID: 248 RVA: 0x000B5400 File Offset: 0x000B4000
	public static method __m2mep@?L_GetChangeViewPerspectiveParams@@$$FYAHHHPEAH0@Z;

	// Token: 0x040000F9 RID: 249 RVA: 0x000B53F0 File Offset: 0x000B3FF0
	public static method __m2mep@?L_ChangeRectViewPerspective@@$$FYAHHHHHPEAX@Z;

	// Token: 0x040000FA RID: 250 RVA: 0x000B53E0 File Offset: 0x000B3FE0
	public static method __m2mep@?L_GetDefaultXResolution@@$$FYAHXZ;

	// Token: 0x040000FB RID: 251 RVA: 0x000B53D0 File Offset: 0x000B3FD0
	public static method __m2mep@?L_GetDefaultYResolution@@$$FYAHXZ;

	// Token: 0x040000FC RID: 252 RVA: 0x000B53C0 File Offset: 0x000B3FC0
	public static method __m2mep@?L_GetGrayParams@@$$FYAXHHHHPEAHPEAI0@Z;

	// Token: 0x040000FD RID: 253 RVA: 0x000B53B0 File Offset: 0x000B3FB0
	public static method __m2mep@?L_GetPaletteEntries@@$$FYAIPEAUHPALETTE__@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000FE RID: 254 RVA: 0x000B53A0 File Offset: 0x000B3FA0
	public static method __m2mep@?L_GetBitmapPaletteEntries@@$$FYAIPEAU_BITMAPHANDLE@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000FF RID: 255 RVA: 0x000B5390 File Offset: 0x000B3F90
	public static method __m2mep@?L_GetPaletteSize@@$$FYAIPEAUHPALETTE__@@@Z;

	// Token: 0x04000100 RID: 256 RVA: 0x000B5380 File Offset: 0x000B3F80
	public static method __m2mep@?L_GrowBitmapHeap@@$$FYAHPEAU_BITMAPHANDLE@@_K@Z;

	// Token: 0x04000101 RID: 257 RVA: 0x000B5370 File Offset: 0x000B3F70
	public static method __m2mep@?L_InitGrayParams@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000102 RID: 258 RVA: 0x000B5360 File Offset: 0x000B3F60
	public static method __m2mep@?L_IntChangeBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@0IHI@Z;

	// Token: 0x04000103 RID: 259 RVA: 0x000B5350 File Offset: 0x000B3F50
	public static method __m2mep@?L_IntFlipBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000104 RID: 260 RVA: 0x000B5340 File Offset: 0x000B3F40
	public static method __m2mep@?L_IntGetFixedPalette@@$$FYAPEAUtagRGBQUAD@@H@Z;

	// Token: 0x04000105 RID: 261 RVA: 0x000B5330 File Offset: 0x000B3F30
	public static method __m2mep@?L_IntGetNetscapePalette@@$$FYAPEAUtagRGBQUAD@@XZ;

	// Token: 0x04000106 RID: 262 RVA: 0x000B5320 File Offset: 0x000B3F20
	public static method __m2mep@?L_IntReverseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000107 RID: 263 RVA: 0x000B5310 File Offset: 0x000B3F10
	public static method __m2mep@?L_IntRotateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HIKHHMM@Z;

	// Token: 0x04000108 RID: 264 RVA: 0x000B5300 File Offset: 0x000B3F00
	public static method __m2mep@?L_IntFlipBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000109 RID: 265 RVA: 0x000B52F0 File Offset: 0x000B3EF0
	public static method __m2mep@?L_IntRotateBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400010A RID: 266 RVA: 0x000B52E0 File Offset: 0x000B3EE0
	public static method __m2mep@?L_IntReverseBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400010B RID: 267 RVA: 0x000B52D0 File Offset: 0x000B3ED0
	public static method __m2mep@?L_MirrorLine@@$$FYAHPEAEIH@Z;

	// Token: 0x0400010C RID: 268 RVA: 0x000B52C0 File Offset: 0x000B3EC0
	public static method __m2mep@?L_MirrorFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x0400010D RID: 269 RVA: 0x000B52B0 File Offset: 0x000B3EB0
	public static method __m2mep@?L_MirrorCompressedBuffer@@$$FYAHPEAG0I@Z;

	// Token: 0x0400010E RID: 270 RVA: 0x000B52A0 File Offset: 0x000B3EA0
	public static method __m2mep@?L_OsClose@@$$FYAHPEAUL_HFILE__@@PEAX@Z;

	// Token: 0x0400010F RID: 271 RVA: 0x000B5290 File Offset: 0x000B3E90
	public static method __m2mep@?L_OsCreat@@$$FYAPEAUL_HFILE__@@PEA_WH@Z;

	// Token: 0x04000110 RID: 272 RVA: 0x000B5280 File Offset: 0x000B3E80
	public static method __m2mep@?L_OsDelete@@$$FYAHPEA_W@Z;

	// Token: 0x04000111 RID: 273 RVA: 0x000B5270 File Offset: 0x000B3E70
	public static method __m2mep@?L_OsSetFileSize@@$$FYAHPEAUL_HFILE__@@_K@Z;

	// Token: 0x04000112 RID: 274 RVA: 0x000B5260 File Offset: 0x000B3E60
	public static method __m2mep@?L_OsGetTempName@@$$FYAHPEA_W@Z;

	// Token: 0x04000113 RID: 275 RVA: 0x000B5250 File Offset: 0x000B3E50
	public static method __m2mep@?L_OsOpen@@$$FYAPEAUL_HFILE__@@PEA_WHHPEAX@Z;

	// Token: 0x04000114 RID: 276 RVA: 0x000B5240 File Offset: 0x000B3E40
	public static method __m2mep@?L_OsRead@@$$FYAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000115 RID: 277 RVA: 0x000B5230 File Offset: 0x000B3E30
	public static method __m2mep@?L_OsReadBig@@$$FYA_KPEAUL_HFILE__@@PEAE_KPEAX@Z;

	// Token: 0x04000116 RID: 278 RVA: 0x000B5220 File Offset: 0x000B3E20
	public static method __m2mep@?L_OsSeek@@$$FYA_JPEAUL_HFILE__@@_JHPEAX@Z;

	// Token: 0x04000117 RID: 279 RVA: 0x000B5210 File Offset: 0x000B3E10
	public static method __m2mep@?L_OsWrite@@$$FYAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000118 RID: 280 RVA: 0x000B5200 File Offset: 0x000B3E00
	public static method __m2mep@?L_OsWriteBig@@$$FYA_KPEAUL_HFILE__@@PEAE_KPEAX@Z;

	// Token: 0x04000119 RID: 281 RVA: 0x000B51F0 File Offset: 0x000B3DF0
	public static method __m2mep@?L_PutBitmapRowSegments@@$$FYAHPEAU_BITMAPHANDLE@@PEAEHHPEAIIH@Z;

	// Token: 0x0400011A RID: 282 RVA: 0x000B51E0 File Offset: 0x000B3DE0
	public static method __m2mep@?L_RedirectedClose@@$$FYAHPEAUL_HFILE__@@@Z;

	// Token: 0x0400011B RID: 283 RVA: 0x000B51D0 File Offset: 0x000B3DD0
	public static method __m2mep@?L_RedirectedOpen@@$$FYAPEAUL_HFILE__@@PEA_WHH@Z;

	// Token: 0x0400011C RID: 284 RVA: 0x000B51C0 File Offset: 0x000B3DC0
	public static method __m2mep@?L_RedirectedRead@@$$FYAIPEAUL_HFILE__@@PEAEI@Z;

	// Token: 0x0400011D RID: 285 RVA: 0x000B51B0 File Offset: 0x000B3DB0
	public static method __m2mep@?L_RedirectedReadBig@@$$FYA_KPEAUL_HFILE__@@PEAE_K@Z;

	// Token: 0x0400011E RID: 286 RVA: 0x000B51A0 File Offset: 0x000B3DA0
	public static method __m2mep@?L_RedirectedSeek@@$$FYA_JPEAUL_HFILE__@@_JH@Z;

	// Token: 0x0400011F RID: 287 RVA: 0x000B5190 File Offset: 0x000B3D90
	public static method __m2mep@?L_RedirectedWrite@@$$FYAIPEAUL_HFILE__@@PEAEI@Z;

	// Token: 0x04000120 RID: 288 RVA: 0x000B5180 File Offset: 0x000B3D80
	public static method __m2mep@?L_RedirectedWriteBig@@$$FYA_KPEAUL_HFILE__@@PEAE_K@Z;

	// Token: 0x04000121 RID: 289 RVA: 0x000B5170 File Offset: 0x000B3D70
	public static method __m2mep@?L_CopyFile@@$$FYAHPEA_W0H@Z;

	// Token: 0x04000122 RID: 290 RVA: 0x000B5160 File Offset: 0x000B3D60
	public static method __m2mep@?L_OsGetLastError@@$$FYAHH@Z;

	// Token: 0x04000123 RID: 291 RVA: 0x000B5150 File Offset: 0x000B3D50
	public static method __m2mep@?L_ResampleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000124 RID: 292 RVA: 0x000B5140 File Offset: 0x000B3D40
	public static method __m2mep@?L_ResampleBitmapInt@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000125 RID: 293 RVA: 0x000B5130 File Offset: 0x000B3D30
	public static method __m2mep@?L_BicubicResampleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000126 RID: 294 RVA: 0x000B5120 File Offset: 0x000B3D20
	public static method __m2mep@?L_BicubicResampleBitmapInt@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000127 RID: 295 RVA: 0x000B5110 File Offset: 0x000B3D10
	public static method __m2mep@?L_RotateBuffer90@@$$FYAHPEAE0HIII@Z;

	// Token: 0x04000128 RID: 296 RVA: 0x000B5100 File Offset: 0x000B3D00
	public static method __m2mep@?L_RotateBuffer180@@$$FYAHPEAE0III@Z;

	// Token: 0x04000129 RID: 297 RVA: 0x000B50F0 File Offset: 0x000B3CF0
	public static method __m2mep@?L_TrimBitmapHeap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400012A RID: 298 RVA: 0x000B50E0 File Offset: 0x000B3CE0
	public static method __m2mep@?L_SetDefaultXResolution@@$$FYAHH@Z;

	// Token: 0x0400012B RID: 299 RVA: 0x000B50D0 File Offset: 0x000B3CD0
	public static method __m2mep@?L_SetDefaultYResolution@@$$FYAHH@Z;

	// Token: 0x0400012C RID: 300 RVA: 0x000B50C0 File Offset: 0x000B3CC0
	public static method __m2mep@?L_SetPaletteEntries@@$$FYAIPEAUHPALETTE__@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x0400012D RID: 301 RVA: 0x000B50B0 File Offset: 0x000B3CB0
	public static method __m2mep@?L_SinValue@@$$FYAHH@Z;

	// Token: 0x0400012E RID: 302 RVA: 0x000B50A0 File Offset: 0x000B3CA0
	public static method __m2mep@?L_SQRT@@$$FYAII@Z;

	// Token: 0x0400012F RID: 303 RVA: 0x000B5090 File Offset: 0x000B3C90
	public static method __m2mep@?L_StartDitheringExt@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@IHPEAI@Z;

	// Token: 0x04000130 RID: 304 RVA: 0x000B5080 File Offset: 0x000B3C80
	public static method __m2mep@?L_ReverseGetResizedScanLine@@$$FYAXHIHHHHPEAE0HHH@Z;

	// Token: 0x04000131 RID: 305 RVA: 0x000B5070 File Offset: 0x000B3C70
	public static method __m2mep@?L_GetResizedScanLine@@$$FYAXHIHHHHPEAE0HHH@Z;

	// Token: 0x04000132 RID: 306 RVA: 0x000B5060 File Offset: 0x000B3C60
	public static method __m2mep@?L_IsGrayScalePalette@@$$FYAHPEAUtagRGBQUAD@@I@Z;

	// Token: 0x04000133 RID: 307 RVA: 0x000B5050 File Offset: 0x000B3C50
	public static method __m2mep@?L_RotateBitmap90@@$$FYAHPEAU_BITMAPHANDLE@@HHH@Z;

	// Token: 0x04000134 RID: 308 RVA: 0x000B5040 File Offset: 0x000B3C40
	public static method __m2mep@?L_GetDefaultDithering@@$$FYAIXZ;

	// Token: 0x04000135 RID: 309 RVA: 0x000B5030 File Offset: 0x000B3C30
	public static method __m2mep@?L_StartRedirectToBuffer@@$$FYAHPEAPEAXPEAPEAUL_HFILE__@@IPEAE_K@Z;

	// Token: 0x04000136 RID: 310 RVA: 0x000B5020 File Offset: 0x000B3C20
	public static method __m2mep@?L_StopRedirectToBuffer@@$$FYAHPEAXPEAPEAEPEA_K@Z;

	// Token: 0x04000137 RID: 311 RVA: 0x000B5010 File Offset: 0x000B3C10
	public static method __m2mep@?L_UpdateBitmapSize@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000138 RID: 312 RVA: 0x000B5000 File Offset: 0x000B3C00
	public static method __m2mep@?L_CreateBitmapListOptPal@@$$FYAHPEAUHBITMAPLIST__@@PEAUtagRGBQUAD@@PEAIPEAPEAIPEAH@Z;

	// Token: 0x04000139 RID: 313 RVA: 0x000B4FF0 File Offset: 0x000B3BF0
	public static method __m2mep@?L_TlsAlloc@@$$FYAIXZ;

	// Token: 0x0400013A RID: 314 RVA: 0x000B4FE0 File Offset: 0x000B3BE0
	public static method __m2mep@?L_TlsSetValue@@$$FYAHIPEAX@Z;

	// Token: 0x0400013B RID: 315 RVA: 0x000B4FD0 File Offset: 0x000B3BD0
	public static method __m2mep@?L_TlsGetValue@@$$FYAPEAXI@Z;

	// Token: 0x0400013C RID: 316 RVA: 0x000B4FC0 File Offset: 0x000B3BC0
	public static method __m2mep@?L_TlsFree@@$$FYAHI@Z;

	// Token: 0x0400013D RID: 317 RVA: 0x000B4FB0 File Offset: 0x000B3BB0
	public static method __m2mep@?L_DeleteLeadRgn@@$$FYAHPEAX@Z;

	// Token: 0x0400013E RID: 318 RVA: 0x000B4FA0 File Offset: 0x000B3BA0
	public static method __m2mep@?L_KrnSizeBitmapRgn@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x0400013F RID: 319 RVA: 0x000B4F90 File Offset: 0x000B3B90
	public static method __m2mep@?L_GetDisDispatch@@$$FYAHPEAX@Z;

	// Token: 0x04000140 RID: 320 RVA: 0x000B4F80 File Offset: 0x000B3B80
	public static method __m2mep@?L_SetDisDispatch@@$$FYAHPEAX@Z;

	// Token: 0x04000141 RID: 321 RVA: 0x000B4F70 File Offset: 0x000B3B70
	public static method __m2mep@?L_ResetDisDispatch@@$$FYAXXZ;

	// Token: 0x04000142 RID: 322 RVA: 0x000B4F60 File Offset: 0x000B3B60
	public static method __m2mep@?L_SetRowAlphaValues@@$$FYAXHPEAEIG@Z;

	// Token: 0x04000143 RID: 323 RVA: 0x000B4F50 File Offset: 0x000B3B50
	public static method __m2mep@?L_ConvertToPremultipliedAlpha@@$$FYAXHPEAEI@Z;

	// Token: 0x04000144 RID: 324 RVA: 0x000B4F40 File Offset: 0x000B3B40
	public static method __m2mep@?L_ConvertFromPremultipliedAlpha@@$$FYAXHPEAEI@Z;

	// Token: 0x04000145 RID: 325 RVA: 0x000B4F30 File Offset: 0x000B3B30
	public static method __m2mep@?L_AccessBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000146 RID: 326 RVA: 0x000B4F20 File Offset: 0x000B3B20
	public static method __m2mep@?L_AllocateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000147 RID: 327 RVA: 0x000B4F10 File Offset: 0x000B3B10
	public static method __m2mep@?L_ChangeBitmapHeight@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000148 RID: 328 RVA: 0x000B4F00 File Offset: 0x000B3B00
	public static method __m2mep@?L_ChangeBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@0IH@Z;

	// Token: 0x04000149 RID: 329 RVA: 0x000B4EF0 File Offset: 0x000B3AF0
	public static method __m2mep@?L_ChangeFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x0400014A RID: 330 RVA: 0x000B4EE0 File Offset: 0x000B3AE0
	public static method __m2mep@?L_ChangeToDIB@@$$FYAPEAXPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x0400014B RID: 331 RVA: 0x000B4ED0 File Offset: 0x000B3AD0
	public static method __m2mep@?L_ClearBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400014C RID: 332 RVA: 0x000B4EC0 File Offset: 0x000B3AC0
	public static method __m2mep@?L_ClearNegativePixels@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400014D RID: 333 RVA: 0x000B4EB0 File Offset: 0x000B3AB0
	public static method __m2mep@?L_ColorResBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0IHIPEAUtagRGBQUAD@@PEAUHPALETTE__@@IP6AH0PEAEHPEAX@Z4@Z;

	// Token: 0x0400014E RID: 334 RVA: 0x000B4EA0 File Offset: 0x000B3AA0
	public static method __m2mep@?L_ColorResBitmapList@@$$FYAHPEAUHBITMAPLIST__@@HIPEAUtagRGBQUAD@@PEAUHPALETTE__@@I@Z;

	// Token: 0x0400014F RID: 335 RVA: 0x000B4E90 File Offset: 0x000B3A90
	public static method __m2mep@?L_ColorResBitmapListExt@@$$FYAHPEAUHBITMAPLIST__@@HIPEAUtagRGBQUAD@@PEAUHPALETTE__@@IP6AHPEAU_BITMAPHANDLE@@PEAEIIHPEAX@Z5@Z;

	// Token: 0x04000150 RID: 336 RVA: 0x000B4E80 File Offset: 0x000B3A80
	public static method __m2mep@?L_CompressRow@@$$FYAHPEAGPEAEHH@Z;

	// Token: 0x04000151 RID: 337 RVA: 0x000B4E70 File Offset: 0x000B3A70
	public static method __m2mep@?L_CompressRows@@$$FYAHPEAGPEAEII@Z;

	// Token: 0x04000152 RID: 338 RVA: 0x000B4E60 File Offset: 0x000B3A60
	public static method __m2mep@?L_ConvertBuffer@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1@Z;

	// Token: 0x04000153 RID: 339 RVA: 0x000B4E50 File Offset: 0x000B3A50
	public static method __m2mep@?L_ConvertBufferExt@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1IHH@Z;

	// Token: 0x04000154 RID: 340 RVA: 0x000B4E40 File Offset: 0x000B3A40
	public static method __m2mep@?L_ConvertBufferExt2@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1PEAUtagL_RGBQUAD16@@2IHH@Z;

	// Token: 0x04000155 RID: 341 RVA: 0x000B4E30 File Offset: 0x000B3A30
	public static method __m2mep@?L_ConvertBufferExt3@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1PEAUtagL_RGBQUAD16@@2IHHK@Z;

	// Token: 0x04000156 RID: 342 RVA: 0x000B4E20 File Offset: 0x000B3A20
	public static method __m2mep@?L_ConvertFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAUtagBITMAPINFO@@PEAE@Z;

	// Token: 0x04000157 RID: 343 RVA: 0x000B4E10 File Offset: 0x000B3A10
	public static method __m2mep@?L_ConvertToDIB@@$$FYAPEAXPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000158 RID: 344 RVA: 0x000B4E00 File Offset: 0x000B3A00
	public static method __m2mep@?L_CopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000159 RID: 345 RVA: 0x000B4DF0 File Offset: 0x000B39F0
	public static method __m2mep@?L_CopyBitmap2@@$$FYAHPEAU_BITMAPHANDLE@@0II@Z;

	// Token: 0x0400015A RID: 346 RVA: 0x000B4DE0 File Offset: 0x000B39E0
	public static method __m2mep@?L_CopyBitmapData@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x0400015B RID: 347 RVA: 0x000B4DD0 File Offset: 0x000B39D0
	public static method __m2mep@?L_CopyBitmapHandle@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x0400015C RID: 348 RVA: 0x000B4DC0 File Offset: 0x000B39C0
	public static method __m2mep@?L_CopyBitmapListItems@@$$FYAHPEAPEAUHBITMAPLIST__@@PEAU1@II@Z;

	// Token: 0x0400015D RID: 349 RVA: 0x000B4DB0 File Offset: 0x000B39B0
	public static method __m2mep@?L_CopyBitmapRect@@$$FYAHPEAU_BITMAPHANDLE@@0IHHII@Z;

	// Token: 0x0400015E RID: 350 RVA: 0x000B4DA0 File Offset: 0x000B39A0
	public static method __m2mep@?L_CopyBitmapRect2@@$$FYAHPEAU_BITMAPHANDLE@@0IHHIII@Z;

	// Token: 0x0400015F RID: 351 RVA: 0x000B4D90 File Offset: 0x000B3990
	public static method __m2mep@?L_CreateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IIIIIIPEAUtagRGBQUAD@@IPEAE_K@Z;

	// Token: 0x04000160 RID: 352 RVA: 0x000B4D80 File Offset: 0x000B3980
	public static method __m2mep@?L_VersionInfo@@$$FYAHPEAU_VERSIONINFO@@I@Z;

	// Token: 0x04000161 RID: 353 RVA: 0x000B4D70 File Offset: 0x000B3970
	public static method __m2mep@?L_CreateBitmapList@@$$FYAHPEAPEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000162 RID: 354 RVA: 0x000B4D60 File Offset: 0x000B3960
	public static method __m2mep@?L_CreateUserMatchTable@@$$FYAPEAIPEAUtagRGBQUAD@@I@Z;

	// Token: 0x04000163 RID: 355 RVA: 0x000B4D50 File Offset: 0x000B3950
	public static method __m2mep@?L_DefaultDithering@@$$FYAHI@Z;

	// Token: 0x04000164 RID: 356 RVA: 0x000B4D40 File Offset: 0x000B3940
	public static method __m2mep@?L_DeleteBitmapListItems@@$$FYAHPEAUHBITMAPLIST__@@II@Z;

	// Token: 0x04000165 RID: 357 RVA: 0x000B4D30 File Offset: 0x000B3930
	public static method __m2mep@?L_DestroyBitmapList@@$$FYAHPEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000166 RID: 358 RVA: 0x000B4D20 File Offset: 0x000B3920
	public static method __m2mep@?L_DitherLine@@$$FYAHPEAU_BITMAPHANDLE@@PEAE1@Z;

	// Token: 0x04000167 RID: 359 RVA: 0x000B4D10 File Offset: 0x000B3910
	public static method __m2mep@?L_CopyBitmapPalette@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x04000168 RID: 360 RVA: 0x000B4D00 File Offset: 0x000B3900
	public static method __m2mep@?L_DupBitmapPalette@@$$FYAPEAUHPALETTE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000169 RID: 361 RVA: 0x000B4CF0 File Offset: 0x000B38F0
	public static method __m2mep@?L_DupPalette@@$$FYAPEAUHPALETTE__@@PEAU1@@Z;

	// Token: 0x0400016A RID: 362 RVA: 0x000B4CE0 File Offset: 0x000B38E0
	public static method __m2mep@?L_ExpandRow@@$$FYAHPEAGPEAEIH@Z;

	// Token: 0x0400016B RID: 363 RVA: 0x000B4CD0 File Offset: 0x000B38D0
	public static method __m2mep@?L_ExpandRows@@$$FYAHPEAGPEAEII@Z;

	// Token: 0x0400016C RID: 364 RVA: 0x000B4CC0 File Offset: 0x000B38C0
	public static method __m2mep@?L_FillBitmap@@$$FYAHPEAU_BITMAPHANDLE@@K@Z;

	// Token: 0x0400016D RID: 365 RVA: 0x000B4CB0 File Offset: 0x000B38B0
	public static method __m2mep@?L_FillBitmap2@@$$FYAHPEAU_BITMAPHANDLE@@KE@Z;

	// Token: 0x0400016E RID: 366 RVA: 0x000B4CA0 File Offset: 0x000B38A0
	public static method __m2mep@?L_FlipBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400016F RID: 367 RVA: 0x000B4C90 File Offset: 0x000B3890
	public static method __m2mep@?L_FreeBitmap@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000170 RID: 368 RVA: 0x000B4C80 File Offset: 0x000B3880
	public static method __m2mep@?L_FreeUserMatchTable@@$$FYAHPEAI@Z;

	// Token: 0x04000171 RID: 369 RVA: 0x000B4C70 File Offset: 0x000B3870
	public static method __m2mep@?L_GetBitmapColors@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@@Z;

	// Token: 0x04000172 RID: 370 RVA: 0x000B4C60 File Offset: 0x000B3860
	public static method __m2mep@?L_GetBitmapListCount@@$$FYAHPEAUHBITMAPLIST__@@PEAI@Z;

	// Token: 0x04000173 RID: 371 RVA: 0x000B4C50 File Offset: 0x000B3850
	public static method __m2mep@?L_GetBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000174 RID: 372 RVA: 0x000B4C40 File Offset: 0x000B3840
	public static method __m2mep@?L_GetBitmapRow@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEH_K@Z;

	// Token: 0x04000175 RID: 373 RVA: 0x000B4C30 File Offset: 0x000B3830
	public static method __m2mep@?L_GetBitmapRowCol@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEHH_K@Z;

	// Token: 0x04000176 RID: 374 RVA: 0x000B4C20 File Offset: 0x000B3820
	public static method __m2mep@?L_GetBitmapRowColCompressed@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEPEAGHH_K@Z;

	// Token: 0x04000177 RID: 375 RVA: 0x000B4C10 File Offset: 0x000B3810
	public static method __m2mep@?L_GetBitmapRowCompressed@@$$FYAHPEAU_BITMAPHANDLE@@PEAEPEAGII@Z;

	// Token: 0x04000178 RID: 376 RVA: 0x000B4C00 File Offset: 0x000B3800
	public static method __m2mep@?L_GetFixedPalette@@$$FYAHPEAUtagRGBQUAD@@H@Z;

	// Token: 0x04000179 RID: 377 RVA: 0x000B4BF0 File Offset: 0x000B37F0
	public static method __m2mep@?L_GetPixelColor@@$$FYAKPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x0400017A RID: 378 RVA: 0x000B4BE0 File Offset: 0x000B37E0
	public static method __m2mep@?L_GetStatusCallBack@@$$FYAP6AHHPEAX@ZPEAPEAX@Z;

	// Token: 0x0400017B RID: 379 RVA: 0x000B4BD0 File Offset: 0x000B37D0
	public static method __m2mep@?L_SetStatusCallBack@@$$FYAXP6AHHPEAX@Z0PEAP6AHH0@ZPEAPEAX@Z;

	// Token: 0x0400017C RID: 380 RVA: 0x000B4BC0 File Offset: 0x000B37C0
	public static method __m2mep@?L_SetAllocateBitmapCallback@@$$FYAXP6AHPEAU_ALLOCATEBITMAPCALLBACKDATA@@PEAX@Z1PEAP6AH01@ZPEAPEAX@Z;

	// Token: 0x0400017D RID: 381 RVA: 0x000B4BB0 File Offset: 0x000B37B0
	public static method __m2mep@?L_GetCopyStatusCallBack@@$$FYAP6AHHPEAX@ZPEAPEAX@Z;

	// Token: 0x0400017E RID: 382 RVA: 0x000B4BA0 File Offset: 0x000B37A0
	public static method __m2mep@?L_SetCopyStatusCallBack@@$$FYAXP6AHHPEAX@Z0PEAP6AHH0@ZPEAPEAX@Z;

	// Token: 0x0400017F RID: 383 RVA: 0x000B4B90 File Offset: 0x000B3790
	public static method __m2mep@?L_Gray32To16@@$$FYAXHPEAIPEAGIH_J2@Z;

	// Token: 0x04000180 RID: 384 RVA: 0x000B4B80 File Offset: 0x000B3780
	public static method __m2mep@?L_Gray32To8@@$$FYAXHPEAIPEAEIH_J2@Z;

	// Token: 0x04000181 RID: 385 RVA: 0x000B4B70 File Offset: 0x000B3770
	public static method __m2mep@?L_GrayScaleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000182 RID: 386 RVA: 0x000B4B60 File Offset: 0x000B3760
	public static method __m2mep@?L_InitBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IHHH@Z;

	// Token: 0x04000183 RID: 387 RVA: 0x000B4B50 File Offset: 0x000B3750
	public static method __m2mep@?L_InsertBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000184 RID: 388 RVA: 0x000B4B40 File Offset: 0x000B3740
	public static method __m2mep@?L_IsGrayScaleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000185 RID: 389 RVA: 0x000B4B30 File Offset: 0x000B3730
	public static method __m2mep@?L_IsSupportLocked@@$$FYAHI@Z;

	// Token: 0x04000186 RID: 390 RVA: 0x000B4B20 File Offset: 0x000B3720
	public static method __m2mep@?L_PointFromBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAH1@Z;

	// Token: 0x04000187 RID: 391 RVA: 0x000B4B10 File Offset: 0x000B3710
	public static method __m2mep@?L_PointToBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAH1@Z;

	// Token: 0x04000188 RID: 392 RVA: 0x000B4B00 File Offset: 0x000B3700
	public static method __m2mep@?L_PutBitmapColors@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@@Z;

	// Token: 0x04000189 RID: 393 RVA: 0x000B4AF0 File Offset: 0x000B36F0
	public static method __m2mep@?L_PutBitmapRow@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEH_K@Z;

	// Token: 0x0400018A RID: 394 RVA: 0x000B4AE0 File Offset: 0x000B36E0
	public static method __m2mep@?L_PutBitmapRowCol@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEHH_K@Z;

	// Token: 0x0400018B RID: 395 RVA: 0x000B4AD0 File Offset: 0x000B36D0
	public static method __m2mep@?L_PutBitmapRowColCompressed@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEPEAGHHI@Z;

	// Token: 0x0400018C RID: 396 RVA: 0x000B4AC0 File Offset: 0x000B36C0
	public static method __m2mep@?L_PutBitmapRowCompressed@@$$FYAHPEAU_BITMAPHANDLE@@PEAEPEAGII@Z;

	// Token: 0x0400018D RID: 397 RVA: 0x000B4AB0 File Offset: 0x000B36B0
	public static method __m2mep@?L_PutPixelColor@@$$FYAHPEAU_BITMAPHANDLE@@HHK@Z;

	// Token: 0x0400018E RID: 398 RVA: 0x000B4AA0 File Offset: 0x000B36A0
	public static method __m2mep@?L_RectFromBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAUtagRECT@@@Z;

	// Token: 0x0400018F RID: 399 RVA: 0x000B4A90 File Offset: 0x000B3690
	public static method __m2mep@?L_RectToBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAUtagRECT@@@Z;

	// Token: 0x04000190 RID: 400 RVA: 0x000B4A80 File Offset: 0x000B3680
	public static method __m2mep@?L_RedirectIO@@$$FYAXP6APEAUL_HFILE__@@PEA_WHHPEAX@ZP6AIPEAU1@PEAEI1@Z5P6A_J3_JH1@ZP6AH31@Z1@Z;

	// Token: 0x04000191 RID: 401 RVA: 0x000B4A70 File Offset: 0x000B3670
	public static method __m2mep@?L_ReleaseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000192 RID: 402 RVA: 0x000B4A60 File Offset: 0x000B3660
	public static method __m2mep@?L_RemoveBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000193 RID: 403 RVA: 0x000B4A50 File Offset: 0x000B3650
	public static method __m2mep@?L_ReplaceBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@1I@Z;

	// Token: 0x04000194 RID: 404 RVA: 0x000B4A40 File Offset: 0x000B3640
	public static method __m2mep@?L_Resize@@$$FYAHPEAEHHPEAH1PEAX@Z;

	// Token: 0x04000195 RID: 405 RVA: 0x000B4A30 File Offset: 0x000B3630
	public static method __m2mep@?L_ResizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000196 RID: 406 RVA: 0x000B4A20 File Offset: 0x000B3620
	public static method __m2mep@?L_ReverseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000197 RID: 407 RVA: 0x000B4A10 File Offset: 0x000B3610
	public static method __m2mep@?L_RotateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HIK@Z;

	// Token: 0x04000198 RID: 408 RVA: 0x000B4A00 File Offset: 0x000B3600
	public static method __m2mep@?L_RotateBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000199 RID: 409 RVA: 0x000B49F0 File Offset: 0x000B35F0
	public static method __m2mep@?L_SetBitmapDataPointer@@$$FYAHPEAU_BITMAPHANDLE@@PEAE_K@Z;

	// Token: 0x0400019A RID: 410 RVA: 0x000B49E0 File Offset: 0x000B35E0
	public static method __m2mep@?L_SetBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400019B RID: 411 RVA: 0x000B49D0 File Offset: 0x000B35D0
	public static method __m2mep@?L_SetUserMatchTable@@$$FYAPEAIPEAI@Z;

	// Token: 0x0400019C RID: 412 RVA: 0x000B49C0 File Offset: 0x000B35C0
	public static method __m2mep@?L_SizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHI@Z;

	// Token: 0x0400019D RID: 413 RVA: 0x000B49B0 File Offset: 0x000B35B0
	public static method __m2mep@?L_StartDithering@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@I@Z;

	// Token: 0x0400019E RID: 414 RVA: 0x000B49A0 File Offset: 0x000B35A0
	public static method __m2mep@?L_StartResize@@$$FYAHHHHHPEAPEAX@Z;

	// Token: 0x0400019F RID: 415 RVA: 0x000B4990 File Offset: 0x000B3590
	public static method __m2mep@?L_StopDithering@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A0 RID: 416 RVA: 0x000B4980 File Offset: 0x000B3580
	public static method __m2mep@?L_StopResize@@$$FYAHPEAX@Z;

	// Token: 0x040001A1 RID: 417 RVA: 0x000B4970 File Offset: 0x000B3570
	public static method __m2mep@?L_TranslateBitmapColor@@$$FYAKPEAU_BITMAPHANDLE@@0K@Z;

	// Token: 0x040001A2 RID: 418 RVA: 0x000B4960 File Offset: 0x000B3560
	public static method __m2mep@?L_ToggleBitmapCompression@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A3 RID: 419 RVA: 0x000B4950 File Offset: 0x000B3550
	public static method __m2mep@?L_TrimBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHII@Z;

	// Token: 0x040001A4 RID: 420 RVA: 0x000B4940 File Offset: 0x000B3540
	public static method __m2mep@?L_SetLicenseFile@@$$FYAHPEA_W0@Z;

	// Token: 0x040001A5 RID: 421 RVA: 0x000B4930 File Offset: 0x000B3530
	public static method __m2mep@?L_SetLicenseBuffer@@$$FYAHPEAE_JPEA_W@Z;

	// Token: 0x040001A6 RID: 422 RVA: 0x000B4920 File Offset: 0x000B3520
	public static method __m2mep@?L_KernelHasExpired@@$$FYAHXZ;

	// Token: 0x040001A7 RID: 423 RVA: 0x000B4910 File Offset: 0x000B3510
	public static method __m2mep@?L_IntInitLEADTOOLSData@@$$J0YAHPEAH00H@Z;

	// Token: 0x040001A8 RID: 424 RVA: 0x000B4900 File Offset: 0x000B3500
	public static method __m2mep@?L_FlipBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A9 RID: 425 RVA: 0x000B48F0 File Offset: 0x000B34F0
	public static method __m2mep@?L_ReverseBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001AA RID: 426 RVA: 0x000B48E0 File Offset: 0x000B34E0
	public static method __m2mep@?L_StartResizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAX@Z;

	// Token: 0x040001AB RID: 427 RVA: 0x000B48D0 File Offset: 0x000B34D0
	public static method __m2mep@?L_GetResizedRowCol@@$$FYAHPEAXPEAEHH_K@Z;

	// Token: 0x040001AC RID: 428 RVA: 0x000B48C0 File Offset: 0x000B34C0
	public static method __m2mep@?L_StopResizeBitmap@@$$FYAHPEAX@Z;

	// Token: 0x040001AD RID: 429 RVA: 0x000B48B0 File Offset: 0x000B34B0
	public static method __m2mep@?L_MoveBitmapListItems@@$$FYAHPEAPEAUHBITMAPLIST__@@PEAU1@II@Z;

	// Token: 0x040001AE RID: 430 RVA: 0x000B48A0 File Offset: 0x000B34A0
	public static method __m2mep@?L_ChangeBitmapCompression@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001AF RID: 431 RVA: 0x000B4890 File Offset: 0x000B3490
	public static method __m2mep@?L_GetPixelData@@$$FYAHPEAU_BITMAPHANDLE@@PEAXHH_K@Z;

	// Token: 0x040001B0 RID: 432 RVA: 0x000B4880 File Offset: 0x000B3480
	public static method __m2mep@?L_PutPixelData@@$$FYAHPEAU_BITMAPHANDLE@@PEAXHH_K@Z;

	// Token: 0x040001B1 RID: 433 RVA: 0x000B4870 File Offset: 0x000B3470
	public static method __m2mep@?L_SetDefaultMemoryType@@$$FYAHI@Z;

	// Token: 0x040001B2 RID: 434 RVA: 0x000B4860 File Offset: 0x000B3460
	public static method __m2mep@?L_GetDefaultMemoryType@@$$FYAHPEAI@Z;

	// Token: 0x040001B3 RID: 435 RVA: 0x000B4850 File Offset: 0x000B3450
	public static method __m2mep@?L_SetMemoryThresholds@@$$FYAHH_J0HHI@Z;

	// Token: 0x040001B4 RID: 436 RVA: 0x000B4840 File Offset: 0x000B3440
	public static method __m2mep@?L_GetMemoryThresholds@@$$FYAXPEAHPEA_J100@Z;

	// Token: 0x040001B5 RID: 437 RVA: 0x000B4830 File Offset: 0x000B3430
	public static method __m2mep@?L_SetBitmapMemoryInfo@@$$FYAHPEAU_BITMAPHANDLE@@I_JIIIII@Z;

	// Token: 0x040001B6 RID: 438 RVA: 0x000B4820 File Offset: 0x000B3420
	public static method __m2mep@?L_GetBitmapMemoryInfo@@$$FYAHPEAU_BITMAPHANDLE@@PEAIPEA_J1111@Z;

	// Token: 0x040001B7 RID: 439 RVA: 0x000B4810 File Offset: 0x000B3410
	public static method __m2mep@?L_SetTempDirectory@@$$FYAHPEA_W@Z;

	// Token: 0x040001B8 RID: 440 RVA: 0x000B4800 File Offset: 0x000B3400
	public static method __m2mep@?L_GetTempDirectory@@$$FYAHPEA_W_K@Z;

	// Token: 0x040001B9 RID: 441 RVA: 0x000B47F0 File Offset: 0x000B33F0
	public static method __m2mep@?L_SetBitmapPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUHPALETTE__@@@Z;

	// Token: 0x040001BA RID: 442 RVA: 0x000B47E0 File Offset: 0x000B33E0
	public static method __m2mep@?L_ScrambleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHHII@Z;

	// Token: 0x040001BB RID: 443 RVA: 0x000B47D0 File Offset: 0x000B33D0
	public static method __m2mep@?L_CombineBitmapWarp@@$$FYAHPEAU_BITMAPHANDLE@@QEAUtagPOINT@@0U2@HHI@Z;

	// Token: 0x040001BC RID: 444 RVA: 0x000B47C0 File Offset: 0x000B33C0
	public static method __m2mep@?L_SetOverlayBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H0I@Z;

	// Token: 0x040001BD RID: 445 RVA: 0x000B47B0 File Offset: 0x000B33B0
	public static method __m2mep@?L_GetOverlayBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H0II@Z;

	// Token: 0x040001BE RID: 446 RVA: 0x000B47A0 File Offset: 0x000B33A0
	public static method __m2mep@?L_SetOverlayAttributes@@$$FYAHPEAU_BITMAPHANDLE@@HPEAU_OVERLAYATTRIBUTES@@I@Z;

	// Token: 0x040001BF RID: 447 RVA: 0x000B4790 File Offset: 0x000B3390
	public static method __m2mep@?L_GetOverlayAttributes@@$$FYAHPEAU_BITMAPHANDLE@@HPEAU_OVERLAYATTRIBUTES@@II@Z;

	// Token: 0x040001C0 RID: 448 RVA: 0x000B4780 File Offset: 0x000B3380
	public static method __m2mep@?L_UpdateBitmapOverlayBits@@$$FYAHPEAU_BITMAPHANDLE@@HI@Z;

	// Token: 0x040001C1 RID: 449 RVA: 0x000B4770 File Offset: 0x000B3370
	public static method __m2mep@?L_GetOverlayCount@@$$FYAHPEAU_BITMAPHANDLE@@PEAII@Z;

	// Token: 0x040001C2 RID: 450 RVA: 0x000B4760 File Offset: 0x000B3360
	public static method __m2mep@?L_CreateLeadDC@@$$FYAPEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001C3 RID: 451 RVA: 0x000B4750 File Offset: 0x000B3350
	public static method __m2mep@?L_DeleteLeadDC@@$$FYAHPEAUHDC__@@@Z;

	// Token: 0x040001C4 RID: 452 RVA: 0x000B4740 File Offset: 0x000B3340
	public static method __m2mep@?L_GetBitmapAlpha@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001C5 RID: 453 RVA: 0x000B4730 File Offset: 0x000B3330
	public static method __m2mep@?L_SetBitmapAlpha@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x040001C6 RID: 454 RVA: 0x000B4720 File Offset: 0x000B3320
	public static method __m2mep@?L_SetBitmapAlphaValues@@$$FYAHPEAU_BITMAPHANDLE@@G@Z;

	// Token: 0x040001C7 RID: 455 RVA: 0x000B4710 File Offset: 0x000B3310
	public static method __m2mep@?L_ShearBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHK@Z;

	// Token: 0x040001C8 RID: 456 RVA: 0x000B4700 File Offset: 0x000B3300
	public static method __m2mep@?L_HasExpired@@$$FYAHXZ;

	// Token: 0x040001C9 RID: 457 RVA: 0x000B46F0 File Offset: 0x000B32F0
	public static method __m2mep@?L_SkipPath@@$$FYAPEB_WPEB_W@Z;

	// Token: 0x040001CA RID: 458 RVA: 0x000B46E0 File Offset: 0x000B32E0
	public static method __m2mep@?L_IsMissingFile@@$$FYAHPEB_W@Z;

	// Token: 0x040001CB RID: 459 RVA: 0x000B46D0 File Offset: 0x000B32D0
	public static method __m2mep@?L_CombineBitmapKrn@@$$FYAHPEAU_BITMAPHANDLE@@HHHH0HHI@Z;

	// Token: 0x040001CC RID: 460 RVA: 0x000B46C0 File Offset: 0x000B32C0
	public static method __m2mep@?L_IntGetMinMaxValGray@@$$FYAHPEAU_BITMAPHANDLE@@PEA_J1@Z;

	// Token: 0x040001CD RID: 461 RVA: 0x000B46B0 File Offset: 0x000B32B0
	public static method __m2mep@?L_IntCheckShutdown@@$$FYAHXZ;

	// Token: 0x040001CE RID: 462 RVA: 0x000B46A0 File Offset: 0x000B32A0
	public static method __m2mep@?L_IntShutdown2@@$$FYAXI@Z;

	// Token: 0x040001CF RID: 463 RVA: 0x000B4690 File Offset: 0x000B3290
	public static method __m2mep@?L_AllocHugeMemory@@$$FYAPEAUtagHugeMemoryHandle@@I@Z;

	// Token: 0x040001D0 RID: 464 RVA: 0x000B4680 File Offset: 0x000B3280
	public static method __m2mep@?L_FreeHugeMemory@@$$FYAXPEAUtagHugeMemoryHandle@@@Z;

	// Token: 0x040001D1 RID: 465 RVA: 0x000B4670 File Offset: 0x000B3270
	public static method __m2mep@?L_AccessHugeMemory@@$$FYAHPEAUtagHugeMemoryHandle@@PEAPEAXII@Z;

	// Token: 0x040001D2 RID: 466 RVA: 0x000B4660 File Offset: 0x000B3260
	public static method __m2mep@?L_ZeroHugeMemory@@$$FYAHPEAUtagHugeMemoryHandle@@II@Z;

	// Token: 0x040001D3 RID: 467 RVA: 0x000B4650 File Offset: 0x000B3250
	public static method __m2mep@?L_DuplicateLUT@@$$FYAHPEFAPEAUtagRGBQUAD@@PEFAIPEFAPEAUtagL_RGBQUAD16@@1I@Z;

	// Token: 0x040001D4 RID: 468 RVA: 0x000B4640 File Offset: 0x000B3240
	public static method __m2mep@?L_IsBitmapLUTLengthValid@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001D5 RID: 469 RVA: 0x000B4630 File Offset: 0x000B3230
	public static method __m2mep@?L_GetLUT16@@$$FYAPEAUtagL_RGBQUAD16@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001D6 RID: 470 RVA: 0x000B4620 File Offset: 0x000B3220
	public static method __m2mep@?L_BitmapHasMeaningfulAlpha@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001D7 RID: 471 RVA: 0x000B4610 File Offset: 0x000B3210
	public static method __m2mep@?L_IntBeginCopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0IPEAI@Z;

	// Token: 0x040001D8 RID: 472 RVA: 0x000B4600 File Offset: 0x000B3200
	public static method __m2mep@?L_IntEndCopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040001D9 RID: 473 RVA: 0x000B45F0 File Offset: 0x000B31F0
	public static method __m2mep@?L_IntCopyBitmapAccess@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001DA RID: 474 RVA: 0x000B45E0 File Offset: 0x000B31E0
	public static method __m2mep@?L_IntAccessBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAH@Z;

	// Token: 0x040001DB RID: 475 RVA: 0x000B45D0 File Offset: 0x000B31D0
	public static method __m2mep@?L_IntReleaseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x040001DC RID: 476 RVA: 0x000B45C0 File Offset: 0x000B31C0
	public static method __m2mep@?L_StartResizeBitmap2@@$$J0YAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAXHH@Z;

	// Token: 0x040001DD RID: 477 RVA: 0x000B45B0 File Offset: 0x000B31B0
	public static method __m2mep@?L_InitBitmapWithCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@IHHHQEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DE RID: 478 RVA: 0x000B45A0 File Offset: 0x000B31A0
	public static method __m2mep@?L_CreateBitmapWithCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@IIIIIIPEAUtagRGBQUAD@@IPEAE_KQEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DF RID: 479 RVA: 0x000B4590 File Offset: 0x000B3190
	public static method __m2mep@?L_SetBitmapDataCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@QEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001E0 RID: 480 RVA: 0x000B4580 File Offset: 0x000B3180
	public static method __m2mep@?L_GetBitmapDataCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001E1 RID: 481 RVA: 0x000B4570 File Offset: 0x000B3170
	public static method __m2mep@?L_IntResizeBitmap@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001E2 RID: 482 RVA: 0x000B4560 File Offset: 0x000B3160
	public static method __m2mep@?L_PadPixelData@@$$J0YAHPEAEHHHHH@Z;

	// Token: 0x040001E3 RID: 483 RVA: 0x000B4550 File Offset: 0x000B3150
	public static method __m2mep@?L_WriteEvent@@$$J0YAXPEB_WW4L_EVENT_LEVEL@@@Z;

	// Token: 0x040001E4 RID: 484 RVA: 0x000B4540 File Offset: 0x000B3140
	public static method __m2mep@?L_CopyMetaBitmap@@$$J0YAHPEAU_METABITMAP@@0@Z;

	// Token: 0x040001E5 RID: 485 RVA: 0x000B4530 File Offset: 0x000B3130
	public static method __m2mep@?L_CopyMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU1@H@Z;

	// Token: 0x040001E6 RID: 486 RVA: 0x000B4520 File Offset: 0x000B3120
	public static method __m2mep@?L_DeleteMetaBitmap@@$$J0YAXPEAU_METABITMAP@@@Z;

	// Token: 0x040001E7 RID: 487 RVA: 0x000B4510 File Offset: 0x000B3110
	public static method __m2mep@?L_GetMetafileInfo@@$$J0YAHPEAUHMETAFILE__@@PEAU_METABITMAP@@@Z;

	// Token: 0x040001E8 RID: 488 RVA: 0x000B4500 File Offset: 0x000B3100
	public static method __m2mep@?L_PaintMetaBitmap@@$$J0YAHPEAUHDC__@@PEAU_METABITMAP@@PEAUtagRECT@@@Z;

	// Token: 0x040001E9 RID: 489 RVA: 0x000B44F0 File Offset: 0x000B30F0
	public static method __m2mep@?L_AllocateMetaBitmapBits@@$$J0YAHPEAU_METABITMAP@@PEAPEAXPEAI@Z;

	// Token: 0x040001EA RID: 490 RVA: 0x000B44E0 File Offset: 0x000B30E0
	public static method __m2mep@?L_LoadMetaBitmap@@$$J0YAHPEA_WPEAU_METABITMAP@@@Z;

	// Token: 0x040001EB RID: 491 RVA: 0x000B44D0 File Offset: 0x000B30D0
	public static method __m2mep@?L_ParseMetaBits@@$$J0YAHPEAEIPEAU_METABITMAP@@H@Z;

	// Token: 0x040001EC RID: 492 RVA: 0x000B44C0 File Offset: 0x000B30C0
	public static method __m2mep@?L_CopyLeadRgnPtr@@$$J0YAPEAXPEAXPEAH@Z;

	// Token: 0x040001ED RID: 493 RVA: 0x000B44B0 File Offset: 0x000B30B0
	public static method __m2mep@?L_CopyBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@0HH@Z;

	// Token: 0x040001EE RID: 494 RVA: 0x000B44A0 File Offset: 0x000B30A0
	public static method __m2mep@?L_IntRotateBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HHH@Z;

	// Token: 0x040001EF RID: 495 RVA: 0x000B4490 File Offset: 0x000B3090
	public static method __m2mep@?L_FlipBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001F0 RID: 496 RVA: 0x000B4480 File Offset: 0x000B3080
	public static method __m2mep@?L_ReverseBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001F1 RID: 497 RVA: 0x000B4470 File Offset: 0x000B3070
	public static method __m2mep@?L_SizeBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x040001F2 RID: 498 RVA: 0x000B4460 File Offset: 0x000B3060
	public static method __m2mep@?L_CopyLeadRgn@@$$J0YAHPEAPEAU_LEADRGN@@PEAU1@@Z;

	// Token: 0x040001F3 RID: 499 RVA: 0x000B4450 File Offset: 0x000B3050
	public static method __m2mep@?L_ConvertHandleToRgn@@$$J0YAHPEAUHRGN__@@PEAPEAU_LEADRGN@@H@Z;

	// Token: 0x040001F4 RID: 500 RVA: 0x000B4440 File Offset: 0x000B3040
	public static method __m2mep@?L_SetBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAU_LEADRGN@@I@Z;

	// Token: 0x040001F5 RID: 501 RVA: 0x000B4430 File Offset: 0x000B3030
	public static method __m2mep@?L_OffsetLeadRgn@@$$J0YAHPEAU_LEADRGN@@HH@Z;

	// Token: 0x040001F6 RID: 502 RVA: 0x000B4420 File Offset: 0x000B3020
	public static method __m2mep@?L_IntShearBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001F7 RID: 503 RVA: 0x000B4410 File Offset: 0x000B3010
	public static method __m2mep@?L_IntSetBitmapRgnColor@@$$J0YAHPEAU_BITMAPHANDLE@@KI@Z;

	// Token: 0x040001F8 RID: 504 RVA: 0x000B4400 File Offset: 0x000B3000
	public static method __m2mep@?L_IntSetBitmapRgnMagicWand@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKKIH@Z;

	// Token: 0x040001F9 RID: 505 RVA: 0x000B43F0 File Offset: 0x000B2FF0
	public static method __m2mep@?L_IntSetBitmapRgnRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x040001FA RID: 506 RVA: 0x000B43E0 File Offset: 0x000B2FE0
	public static method __m2mep@?L_FlipLeadRgn@@$$J0YAHPEAU_LEADRGN@@H@Z;

	// Token: 0x040001FB RID: 507 RVA: 0x000B43D0 File Offset: 0x000B2FD0
	public static method __m2mep@?L_RotateLeadRgn@@$$J0YAHPEAU_LEADRGN@@HHHHH@Z;

	// Token: 0x040001FC RID: 508 RVA: 0x000B43C0 File Offset: 0x000B2FC0
	public static method __m2mep@?L_FrameBitmapRgn2@@$$J0YAHPEAUHDC__@@PEAUHRGN__@@PEAUtagRECT@@I@Z;

	// Token: 0x040001FD RID: 509 RVA: 0x000B43B0 File Offset: 0x000B2FB0
	public static method __m2mep@?L_GetDitherFlags@@$$J0YAXPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAH2@Z;

	// Token: 0x040001FE RID: 510 RVA: 0x000B43A0 File Offset: 0x000B2FA0
	public static method __m2mep@?L_IntGetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAPEAUHRGN__@@PEAH@Z;

	// Token: 0x040001FF RID: 511 RVA: 0x000B4390 File Offset: 0x000B2F90
	public static method __m2mep@?L_ConvertToMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000200 RID: 512 RVA: 0x000B4380 File Offset: 0x000B2F80
	public static method __m2mep@?L_ConvertFromMetafile@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000201 RID: 513 RVA: 0x000B4370 File Offset: 0x000B2F70
	public static method __m2mep@?L_ChangeToMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000202 RID: 514 RVA: 0x000B4360 File Offset: 0x000B2F60
	public static method __m2mep@?L_ChangeFromMetafile@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000203 RID: 515 RVA: 0x000B4350 File Offset: 0x000B2F50
	public static method __m2mep@?L_GetResizedRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAUtagRECT@@1PEAPEAUHRGN__@@PEAH@Z;

	// Token: 0x04000204 RID: 516 RVA: 0x000B4340 File Offset: 0x000B2F40
	public static method __m2mep@?L_SegmentsToRegion@@$$J0YAHPEAPEAU_LEADRGN@@PEBUtagPOINT@@PEBW4tagL_SEGMENTTYPE@@II@Z;

	// Token: 0x04000205 RID: 517 RVA: 0x000B4330 File Offset: 0x000B2F30
	public static method __m2mep@?L_RegionToSegments@@$$J0YAHPEAU_LEADRGN@@PEAPEAUtagPOINT@@PEAPEAW4tagL_SEGMENTTYPE@@PEAI@Z;

	// Token: 0x04000206 RID: 518 RVA: 0x000B4320 File Offset: 0x000B2F20
	public static method __m2mep@?L_FreeRegionSegments@@$$J0YAXPEAPEAUtagPOINT@@PEAPEAW4tagL_SEGMENTTYPE@@@Z;

	// Token: 0x04000207 RID: 519 RVA: 0x000B4310 File Offset: 0x000B2F10
	public static method __m2mep@?L_DIBToLead@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x04000208 RID: 520 RVA: 0x000B4300 File Offset: 0x000B2F00
	public static method __m2mep@?L_CheckPaintCallbackData@@$$J0YAHPEAU_PAINTCALLBACKDATA@@0PEAU_BITMAPHANDLE@@PEAUtagRECT@@@Z;

	// Token: 0x04000209 RID: 521 RVA: 0x000B42F0 File Offset: 0x000B2EF0
	public static method __m2mep@?L_AppendPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400020A RID: 522 RVA: 0x000B42E0 File Offset: 0x000B2EE0
	public static method __m2mep@?L_CancelPlaybackWait@@$$J0YAHPEAUHPLAYBACK__@@@Z;

	// Token: 0x0400020B RID: 523 RVA: 0x000B42D0 File Offset: 0x000B2ED0
	public static method __m2mep@?L_ChangeFromDDB@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUHBITMAP__@@PEAUHPALETTE__@@@Z;

	// Token: 0x0400020C RID: 524 RVA: 0x000B42C0 File Offset: 0x000B2EC0
	public static method __m2mep@?L_ChangeToDDB@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400020D RID: 525 RVA: 0x000B42B0 File Offset: 0x000B2EB0
	public static method __m2mep@?L_ClearPlaybackUpdateRect@@$$J0YAHPEAUHPLAYBACK__@@@Z;

	// Token: 0x0400020E RID: 526 RVA: 0x000B42A0 File Offset: 0x000B2EA0
	public static method __m2mep@?L_ClipboardReady@@$$J0YAHXZ;

	// Token: 0x0400020F RID: 527 RVA: 0x000B4290 File Offset: 0x000B2E90
	public static method __m2mep@?L_ConvertColorSpace@@$$J0YAHPEAE0HHH@Z;

	// Token: 0x04000210 RID: 528 RVA: 0x000B4280 File Offset: 0x000B2E80
	public static method __m2mep@?L_ConvertFromDDB@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUHBITMAP__@@PEAUHPALETTE__@@@Z;

	// Token: 0x04000211 RID: 529 RVA: 0x000B4270 File Offset: 0x000B2E70
	public static method __m2mep@?L_ConvertToDDB@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000212 RID: 530 RVA: 0x000B4260 File Offset: 0x000B2E60
	public static method __m2mep@?L_CopyFromClipboard@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000213 RID: 531 RVA: 0x000B4250 File Offset: 0x000B2E50
	public static method __m2mep@?L_CopyToClipboard@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000214 RID: 532 RVA: 0x000B4240 File Offset: 0x000B2E40
	public static method __m2mep@?L_CreatePaintPalette@@$$J0YAPEAUHPALETTE__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000215 RID: 533 RVA: 0x000B4230 File Offset: 0x000B2E30
	public static method __m2mep@?L_CreatePlayback@@$$J0YAHPEAPEAUHPLAYBACK__@@PEAU_BITMAPHANDLE@@PEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000216 RID: 534 RVA: 0x000B4220 File Offset: 0x000B2E20
	public static method __m2mep@?L_DestroyPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAPEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000217 RID: 535 RVA: 0x000B4210 File Offset: 0x000B2E10
	public static method __m2mep@?L_GetDisplayMode@@$$J0YAIXZ;

	// Token: 0x04000218 RID: 536 RVA: 0x000B4200 File Offset: 0x000B2E00
	public static method __m2mep@?L_GetPaintContrast@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000219 RID: 537 RVA: 0x000B41F0 File Offset: 0x000B2DF0
	public static method __m2mep@?L_GetPaintGamma@@$$J0YAIPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400021A RID: 538 RVA: 0x000B41E0 File Offset: 0x000B2DE0
	public static method __m2mep@?L_GetPaintIntensity@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400021B RID: 539 RVA: 0x000B41D0 File Offset: 0x000B2DD0
	public static method __m2mep@?L_GetPlaybackDelay@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x0400021C RID: 540 RVA: 0x000B41C0 File Offset: 0x000B2DC0
	public static method __m2mep@?L_GetPlaybackIndex@@$$J0YAHPEAUHPLAYBACK__@@PEAH@Z;

	// Token: 0x0400021D RID: 541 RVA: 0x000B41B0 File Offset: 0x000B2DB0
	public static method __m2mep@?L_GetPlaybackState@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x0400021E RID: 542 RVA: 0x000B41A0 File Offset: 0x000B2DA0
	public static method __m2mep@?L_GetPlaybackUpdateRect@@$$J0YAHPEAUHPLAYBACK__@@PEAUtagRECT@@H@Z;

	// Token: 0x0400021F RID: 543 RVA: 0x000B4190 File Offset: 0x000B2D90
	public static method __m2mep@?L_PaintDC@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000220 RID: 544 RVA: 0x000B4180 File Offset: 0x000B2D80
	public static method __m2mep@?L_PaintDCBuffer@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000221 RID: 545 RVA: 0x000B4170 File Offset: 0x000B2D70
	public static method __m2mep@?L_PaintDCOverlayCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@HPEAUtagRECT@@222I@Z;

	// Token: 0x04000222 RID: 546 RVA: 0x000B4160 File Offset: 0x000B2D60
	public static method __m2mep@?L_PaintDCBufferCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000223 RID: 547 RVA: 0x000B4150 File Offset: 0x000B2D50
	public static method __m2mep@?L_PaintDCCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000224 RID: 548 RVA: 0x000B4140 File Offset: 0x000B2D40
	public static method __m2mep@?L_PaintRgnDCCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000225 RID: 549 RVA: 0x000B4130 File Offset: 0x000B2D30
	public static method __m2mep@?L_PaintRgnDCBufferCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000226 RID: 550 RVA: 0x000B4120 File Offset: 0x000B2D20
	public static method __m2mep@?L_ProcessPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x04000227 RID: 551 RVA: 0x000B4110 File Offset: 0x000B2D10
	public static method __m2mep@?L_RGBtoHSV@@$$J0YA?AU_HSVREF@@K@Z;

	// Token: 0x04000228 RID: 552 RVA: 0x000B4100 File Offset: 0x000B2D00
	public static method __m2mep@?L_HSVtoRGB@@$$J0YAKU_HSVREF@@@Z;

	// Token: 0x04000229 RID: 553 RVA: 0x000B40F0 File Offset: 0x000B2CF0
	public static method __m2mep@?L_SetDisplayMode@@$$J0YAIII@Z;

	// Token: 0x0400022A RID: 554 RVA: 0x000B40E0 File Offset: 0x000B2CE0
	public static method __m2mep@?L_SetPaintContrast@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400022B RID: 555 RVA: 0x000B40D0 File Offset: 0x000B2CD0
	public static method __m2mep@?L_SetPaintGamma@@$$J0YAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x0400022C RID: 556 RVA: 0x000B40C0 File Offset: 0x000B2CC0
	public static method __m2mep@?L_SetPaintIntensity@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400022D RID: 557 RVA: 0x000B40B0 File Offset: 0x000B2CB0
	public static method __m2mep@?L_SetPlaybackIndex@@$$J0YAHPEAUHPLAYBACK__@@H@Z;

	// Token: 0x0400022E RID: 558 RVA: 0x000B40A0 File Offset: 0x000B2CA0
	public static method __m2mep@?L_UnderlayBitmap@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x0400022F RID: 559 RVA: 0x000B4090 File Offset: 0x000B2C90
	public static method __m2mep@?L_ValidatePlaybackLines@@$$J0YAHPEAUHPLAYBACK__@@HH@Z;

	// Token: 0x04000230 RID: 560 RVA: 0x000B4080 File Offset: 0x000B2C80
	public static method __m2mep@?L_WindowLevel@@$$J0YAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@II@Z;

	// Token: 0x04000231 RID: 561 RVA: 0x000B4070 File Offset: 0x000B2C70
	public static method __m2mep@?L_WindowLevelExt@@$$J0YAHPEAU_BITMAPHANDLE@@HHPEAUtagL_RGBQUAD16@@II@Z;

	// Token: 0x04000232 RID: 562 RVA: 0x000B4060 File Offset: 0x000B2C60
	public static method __m2mep@?L_WindowLevelFillLUT@@$$J0YAHPEAUtagRGBQUAD@@IKKHHIIHHHI@Z;

	// Token: 0x04000233 RID: 563 RVA: 0x000B4050 File Offset: 0x000B2C50
	public static method __m2mep@?L_WindowLevelFillLUT2@@$$J0YAHPEAUtagRGBQUAD@@IKKHHIIHHHI@Z;

	// Token: 0x04000234 RID: 564 RVA: 0x000B4040 File Offset: 0x000B2C40
	public static method __m2mep@?L_WindowLevelFillLUTExt@@$$J0YAHPEAUtagL_RGBQUAD16@@IU1@1HHIIHHHI@Z;

	// Token: 0x04000235 RID: 565 RVA: 0x000B4030 File Offset: 0x000B2C30
	public static method __m2mep@?L_GetBitmapClipSegments@@$$J0YAHPEAU_BITMAPHANDLE@@HPEAI1@Z;

	// Token: 0x04000236 RID: 566 RVA: 0x000B4020 File Offset: 0x000B2C20
	public static method __m2mep@?L_GetBitmapClipSegmentsMax@@$$J0YAHPEAU_BITMAPHANDLE@@PEAI@Z;

	// Token: 0x04000237 RID: 567 RVA: 0x000B4010 File Offset: 0x000B2C10
	public static method __m2mep@?L_PrintBitmap@@$$J0YAPEAUHDC__@@PEAU1@PEAU_BITMAPHANDLE@@HHHHH@Z;

	// Token: 0x04000238 RID: 568 RVA: 0x000B4000 File Offset: 0x000B2C00
	public static method __m2mep@?L_PrintBitmapFast@@$$J0YAPEAUHDC__@@PEAU1@PEAU_BITMAPHANDLE@@HHHHH@Z;

	// Token: 0x04000239 RID: 569 RVA: 0x000B3FF0 File Offset: 0x000B2BF0
	public static method __m2mep@?L_ScreenCaptureBitmap@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUtagRECT@@@Z;

	// Token: 0x0400023A RID: 570 RVA: 0x000B3FE0 File Offset: 0x000B2BE0
	public static method __m2mep@?L_BitmapHasRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400023B RID: 571 RVA: 0x000B3FD0 File Offset: 0x000B2BD0
	public static method __m2mep@?L_CreateMaskFromBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x0400023C RID: 572 RVA: 0x000B3FC0 File Offset: 0x000B2BC0
	public static method __m2mep@?L_CurveToBezier@@$$J0YAHPEAU_CURVE@@PEAHPEAUtagPOINT@@@Z;

	// Token: 0x0400023D RID: 573 RVA: 0x000B3FB0 File Offset: 0x000B2BB0
	public static method __m2mep@?L_FrameBitmapRgn@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@I@Z;

	// Token: 0x0400023E RID: 574 RVA: 0x000B3FA0 File Offset: 0x000B2BA0
	public static method __m2mep@?L_ColorBitmapRgn@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@K@Z;

	// Token: 0x0400023F RID: 575 RVA: 0x000B3F90 File Offset: 0x000B2B90
	public static method __m2mep@?L_FreeBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000240 RID: 576 RVA: 0x000B3F80 File Offset: 0x000B2B80
	public static method __m2mep@?L_GetBitmapRgnArea@@$$J0YAHPEAU_BITMAPHANDLE@@PEA_K@Z;

	// Token: 0x04000241 RID: 577 RVA: 0x000B3F70 File Offset: 0x000B2B70
	public static method __m2mep@?L_GetBitmapRgnBounds@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@@Z;

	// Token: 0x04000242 RID: 578 RVA: 0x000B3F60 File Offset: 0x000B2B60
	public static method __m2mep@?L_GetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAPEAUHRGN__@@@Z;

	// Token: 0x04000243 RID: 579 RVA: 0x000B3F50 File Offset: 0x000B2B50
	public static method __m2mep@?L_IsPtInBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000244 RID: 580 RVA: 0x000B3F40 File Offset: 0x000B2B40
	public static method __m2mep@?L_OffsetBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000245 RID: 581 RVA: 0x000B3F30 File Offset: 0x000B2B30
	public static method __m2mep@?L_PaintRgnDC@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000246 RID: 582 RVA: 0x000B3F20 File Offset: 0x000B2B20
	public static method __m2mep@?L_PaintRgnDCBuffer@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000247 RID: 583 RVA: 0x000B3F10 File Offset: 0x000B2B10
	public static method __m2mep@?L_SetBitmapRgnColor@@$$J0YAHPEAU_BITMAPHANDLE@@KI@Z;

	// Token: 0x04000248 RID: 584 RVA: 0x000B3F00 File Offset: 0x000B2B00
	public static method __m2mep@?L_SetBitmapRgnColorHSVRange@@$$J0YAHPEAU_BITMAPHANDLE@@U_HSVREF@@1I@Z;

	// Token: 0x04000249 RID: 585 RVA: 0x000B3EF0 File Offset: 0x000B2AF0
	public static method __m2mep@?L_SetBitmapRgnColorRGBRange@@$$J0YAHPEAU_BITMAPHANDLE@@KKI@Z;

	// Token: 0x0400024A RID: 586 RVA: 0x000B3EE0 File Offset: 0x000B2AE0
	public static method __m2mep@?L_SetBitmapRgnMagicWand@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKI@Z;

	// Token: 0x0400024B RID: 587 RVA: 0x000B3ED0 File Offset: 0x000B2AD0
	public static method __m2mep@?L_SetBitmapRgnEllipse@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x0400024C RID: 588 RVA: 0x000B3EC0 File Offset: 0x000B2AC0
	public static method __m2mep@?L_SetBitmapRgnFromMask@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@0I@Z;

	// Token: 0x0400024D RID: 589 RVA: 0x000B3EB0 File Offset: 0x000B2AB0
	public static method __m2mep@?L_SetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUHRGN__@@I@Z;

	// Token: 0x0400024E RID: 590 RVA: 0x000B3EA0 File Offset: 0x000B2AA0
	public static method __m2mep@?L_SetBitmapRgnPolygon@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagPOINT@@III@Z;

	// Token: 0x0400024F RID: 591 RVA: 0x000B3E90 File Offset: 0x000B2A90
	public static method __m2mep@?L_SetBitmapRgnRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x04000250 RID: 592 RVA: 0x000B3E80 File Offset: 0x000B2A80
	public static method __m2mep@?L_SetBitmapRgnRoundRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@HHI@Z;

	// Token: 0x04000251 RID: 593 RVA: 0x000B3E70 File Offset: 0x000B2A70
	public static method __m2mep@?L_SetBitmapRgnCurve@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAU_CURVE@@I@Z;

	// Token: 0x04000252 RID: 594 RVA: 0x000B3E60 File Offset: 0x000B2A60
	public static method __m2mep@?L_GetBitmapRgnData@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@HPEAX@Z;

	// Token: 0x04000253 RID: 595 RVA: 0x000B3E50 File Offset: 0x000B2A50
	public static method __m2mep@?L_SetBitmapRgnData@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@HPEAXI@Z;

	// Token: 0x04000254 RID: 596 RVA: 0x000B3E40 File Offset: 0x000B2A40
	public static method __m2mep@?L_SetBitmapRgnClip@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000255 RID: 597 RVA: 0x000B3E30 File Offset: 0x000B2A30
	public static method __m2mep@?L_GetBitmapRgnClip@@$$J0YAHPEAU_BITMAPHANDLE@@PEAH@Z;

	// Token: 0x04000256 RID: 598 RVA: 0x000B3E20 File Offset: 0x000B2A20
	public static method __m2mep@?L_GetBitmapRgnBoundsClip@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@@Z;

	// Token: 0x04000257 RID: 599 RVA: 0x000B3E10 File Offset: 0x000B2A10
	public static method __m2mep@?L_ConvertFromWMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000258 RID: 600 RVA: 0x000B3E00 File Offset: 0x000B2A00
	public static method __m2mep@?L_ConvertFromWMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@IIK@Z;

	// Token: 0x04000259 RID: 601 RVA: 0x000B3DF0 File Offset: 0x000B29F0
	public static method __m2mep@?L_ChangeFromWMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x0400025A RID: 602 RVA: 0x000B3DE0 File Offset: 0x000B29E0
	public static method __m2mep@?L_ChangeFromWMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@IIK@Z;

	// Token: 0x0400025B RID: 603 RVA: 0x000B3DD0 File Offset: 0x000B29D0
	public static method __m2mep@?L_ConvertToWMF@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400025C RID: 604 RVA: 0x000B3DC0 File Offset: 0x000B29C0
	public static method __m2mep@?L_ChangeToWMF@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400025D RID: 605 RVA: 0x000B3DB0 File Offset: 0x000B29B0
	public static method __m2mep@?L_ConvertFromEMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@II@Z;

	// Token: 0x0400025E RID: 606 RVA: 0x000B3DA0 File Offset: 0x000B29A0
	public static method __m2mep@?L_ConvertFromEMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@IIK@Z;

	// Token: 0x0400025F RID: 607 RVA: 0x000B3D90 File Offset: 0x000B2990
	public static method __m2mep@?L_ChangeFromEMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@II@Z;

	// Token: 0x04000260 RID: 608 RVA: 0x000B3D80 File Offset: 0x000B2980
	public static method __m2mep@?L_ChangeFromEMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@IIK@Z;

	// Token: 0x04000261 RID: 609 RVA: 0x000B3D70 File Offset: 0x000B2970
	public static method __m2mep@?L_ConvertToEMF@@$$J0YAPEAUHENHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000262 RID: 610 RVA: 0x000B3D60 File Offset: 0x000B2960
	public static method __m2mep@?L_ChangeToEMF@@$$J0YAPEAUHENHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000263 RID: 611 RVA: 0x000B3D50 File Offset: 0x000B2950
	public static method __m2mep@?L_PaintDCOverlay@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@HPEAUtagRECT@@222I@Z;

	// Token: 0x04000264 RID: 612 RVA: 0x000B3D40 File Offset: 0x000B2940
	public static method __m2mep@?L_SetBitmapRgnBorder@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKKI@Z;

	// Token: 0x04000265 RID: 613 RVA: 0x000B3D30 File Offset: 0x000B2930
	public static method __m2mep@?L_CalculatePaintModeRectangle@@$$J0YAHIIPEAUtagRECT@@III@Z;

	// Token: 0x04000266 RID: 614 RVA: 0x000B3D20 File Offset: 0x000B2920
	public static method __m2mep@?L_PaintDCCMYKArray@@$$J0YAHPEAUHDC__@@PEAPEAU_BITMAPHANDLE@@IPEAUtagRECT@@222IPEAX@Z;

	// Token: 0x04000267 RID: 615 RVA: 0x000B3D10 File Offset: 0x000B2910
	public static method __m2mep@?L_DoubleBufferEnable@@$$J0YAHPEAXH@Z;

	// Token: 0x04000268 RID: 616 RVA: 0x000B3D00 File Offset: 0x000B2900
	public static method __m2mep@?L_DoubleBufferCreateHandle@@$$J0YAHPEAPEAX@Z;

	// Token: 0x04000269 RID: 617 RVA: 0x000B3CF0 File Offset: 0x000B28F0
	public static method __m2mep@?L_DoubleBufferDestroyHandle@@$$J0YAHPEAX@Z;

	// Token: 0x0400026A RID: 618 RVA: 0x000B3CE0 File Offset: 0x000B28E0
	public static method __m2mep@?L_DoubleBufferBegin@@$$J0YAPEAUHDC__@@PEAXPEAU1@HH@Z;

	// Token: 0x0400026B RID: 619 RVA: 0x000B3CD0 File Offset: 0x000B28D0
	public static method __m2mep@?L_DoubleBufferEnd@@$$J0YAHPEAXPEAUHDC__@@@Z;

	// Token: 0x0400026C RID: 620 RVA: 0x000B3CC0 File Offset: 0x000B28C0
	public static method __m2mep@?L_StartMagGlass@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@PEAU_MAGGLASSOPTIONS@@P6AH0HHPEAE_KPEAX@Z6@Z;

	// Token: 0x0400026D RID: 621 RVA: 0x000B3CB0 File Offset: 0x000B28B0
	public static method __m2mep@?L_StopMagGlass@@$$J0YAHPEAUHWND__@@@Z;

	// Token: 0x0400026E RID: 622 RVA: 0x000B3CA0 File Offset: 0x000B28A0
	public static method __m2mep@?L_UpdateMagGlassRect@@$$J0YAHPEAUHWND__@@PEAUtagRECT@@@Z;

	// Token: 0x0400026F RID: 623 RVA: 0x000B3C90 File Offset: 0x000B2890
	public static method __m2mep@?L_UpdateMagGlassPaintFlags@@$$J0YAHPEAUHWND__@@I@Z;

	// Token: 0x04000270 RID: 624 RVA: 0x000B3C80 File Offset: 0x000B2880
	public static method __m2mep@?L_UpdateMagGlass@@$$J0YAHPEAUHWND__@@PEAKPEAEHHH@Z;

	// Token: 0x04000271 RID: 625 RVA: 0x000B3C70 File Offset: 0x000B2870
	public static method __m2mep@?L_UpdateMagGlassBitmap@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000272 RID: 626 RVA: 0x000B3C60 File Offset: 0x000B2860
	public static method __m2mep@?L_WindowHasMagGlass@@$$J0YAHPEAUHWND__@@@Z;

	// Token: 0x04000273 RID: 627 RVA: 0x000B3C50 File Offset: 0x000B2850
	public static method __m2mep@?L_SetMagGlassOwnerDrawCallback@@$$J0YAHPEAUHWND__@@P6AH0PEAUHDC__@@HHPEAUtagRECT@@PEAX@Z3@Z;

	// Token: 0x04000274 RID: 628 RVA: 0x000B3C40 File Offset: 0x000B2840
	public static method __m2mep@?L_SetMagGlassPaintOptions@@$$J0YAHPEAUHWND__@@PEAU_MAGGLASSPAINTOPTIONS@@@Z;

	// Token: 0x04000275 RID: 629 RVA: 0x000B3C30 File Offset: 0x000B2830
	public static method __m2mep@?L_ShowMagGlass@@$$J0YAHPEAUHWND__@@H@Z;

	// Token: 0x04000276 RID: 630 RVA: 0x000B3C20 File Offset: 0x000B2820
	public static method __m2mep@?L_SetMagGlassPos@@$$J0YAHPEAUHWND__@@HH@Z;

	// Token: 0x04000277 RID: 631 RVA: 0x000B3C10 File Offset: 0x000B2810
	public static method __m2mep@?L_UpdateMagGlassShape@@$$J0YAHPEAUHWND__@@IPEAUHRGN__@@@Z;

	// Token: 0x04000278 RID: 632 RVA: 0x000B3C00 File Offset: 0x000B2800
	public static method __m2mep@?L_CreateGdiPlusPaintCallbacks@@$$J0YAHQEAU_GDIPLUSPAINTCALLBACKOPTIONS@@PEAU_BITMAPHANDLE@@PEAU_PAINTCALLBACKDATA@@@Z;

	// Token: 0x04000279 RID: 633 RVA: 0x000B3BF0 File Offset: 0x000B27F0
	public static method __m2mep@?L_FreeGdiPlusPaintCallbacks@@$$J0YAHPEAU_PAINTCALLBACKDATA@@@Z;

	// Token: 0x0400027A RID: 634 RVA: 0x000694D0 File Offset: 0x000680D0
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@PPCLOPMP@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400027B RID: 635 RVA: 0x000B78C8 File Offset: 0x000B64C8
	internal static int nMMXLevel;

	// Token: 0x0400027C RID: 636 RVA: 0x000B61E0 File Offset: 0x000B4DE0
	public static method __m2mep@??$L_CopyMemory@EE@LT_Namespace@@$$FYAXPEAEPEBE_K@Z;

	// Token: 0x0400027D RID: 637 RVA: 0x00069530 File Offset: 0x00068130
	internal static $ArrayType$$$BY0CI@$$CB_W ??_C@_1FA@CKMBENEI@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400027E RID: 638 RVA: 0x00069580 File Offset: 0x00068180
	internal static $ArrayType$$$BY05$$CB_W ??_C@_1M@FPCJHGLF@?$AAD?$AAU?$AAM?$AAM?$AAY?$AA?$AA@;

	// Token: 0x0400027F RID: 639 RVA: 0x00069590 File Offset: 0x00068190
	internal static $ArrayType$$$BY0BB@$$CB_W ??_C@_1CC@IMNNLCIK@?$AAP?$AAr?$AAo?$AAg?$AAr?$AAe?$AAs?$AAs?$AAi?$AAv?$AAe?$AA?5?$AAL?$AAE?$AAA?$AAD?$AA?$AA@;

	// Token: 0x04000280 RID: 640 RVA: 0x000695B8 File Offset: 0x000681B8
	internal static $ArrayType$$$BY0BB@$$CB_W ??_C@_1CC@PGFBELJ@?$AAL?$AAE?$AAA?$AAD?$AA?5?$AAP?$AAr?$AAo?$AAp?$AAr?$AAi?$AAe?$AAt?$AAa?$AAr?$AAy?$AA?$AA@;

	// Token: 0x04000281 RID: 641 RVA: 0x000695E0 File Offset: 0x000681E0
	internal static $ArrayType$$$BY0O@$$CB_W ??_C@_1BM@PADGGHCF@?$AAL?$AAo?$AAs?$AAs?$AAl?$AAe?$AAs?$AAs?$AA?5?$AAJ?$AAP?$AAE?$AAG?$AA?$AA@;

	// Token: 0x04000282 RID: 642 RVA: 0x00069600 File Offset: 0x00068200
	internal static $ArrayType$$$BY0BB@$$CB_W ??_C@_1CC@DMLMBAHK@?$AAP?$AAr?$AAo?$AAg?$AAr?$AAe?$AAs?$AAs?$AAi?$AAv?$AAe?$AA?5?$AAJ?$AAP?$AAE?$AAG?$AA?$AA@;

	// Token: 0x04000283 RID: 643 RVA: 0x00069628 File Offset: 0x00068228
	internal static $ArrayType$$$BY04$$CB_W ??_C@_19JJJNAIHN@?$AAJ?$AAP?$AAE?$AAG?$AA?$AA@;

	// Token: 0x04000284 RID: 644 RVA: 0x00069638 File Offset: 0x00068238
	internal static $ArrayType$$$BY09$$CB_W ??_C@_1BE@OEPDEIKL@?$AAL?$AAO?$AAA?$AAD?$AAS?$AAT?$AAA?$AAM?$AAP?$AA?$AA@;

	// Token: 0x04000285 RID: 645 RVA: 0x0006964C File Offset: 0x0006824C
	internal static $ArrayType$$$BY04$$CBD ??_C@_04EMIJBBCH@JFIF?$AA@;

	// Token: 0x04000286 RID: 646 RVA: 0x00069654 File Offset: 0x00068254
	internal static $ArrayType$$$BY04$$CBD ??_C@_04IFCMOHLP@JFXX?$AA@;

	// Token: 0x04000287 RID: 647 RVA: 0x0006965C File Offset: 0x0006825C
	internal static $ArrayType$$$BY04$$CBD ??_C@_04HDOEGLCG@Exif?$AA@;

	// Token: 0x04000288 RID: 648 RVA: 0x000B61D0 File Offset: 0x000B4DD0
	public static method __m2mep@??$L_SetMemory@E@LT_Namespace@@$$FYAXPEAEH_K@Z;

	// Token: 0x04000289 RID: 649 RVA: 0x000B61C0 File Offset: 0x000B4DC0
	public static method __m2mep@??$L_SetMemory@UTIFHEADER@@@LT_Namespace@@$$FYAXPEAUTIFHEADER@@H_K@Z;

	// Token: 0x0400028A RID: 650 RVA: 0x000B61B0 File Offset: 0x000B4DB0
	public static method __m2mep@??$L_SetMemory@UICI_PARAMS@@@LT_Namespace@@$$FYAXPEAUICI_PARAMS@@H_K@Z;

	// Token: 0x0400028B RID: 651 RVA: 0x000B61A0 File Offset: 0x000B4DA0
	public static method __m2mep@??$L_SetMemory@U_LOADDISPATCH@@@LT_Namespace@@$$FYAXPEAU_LOADDISPATCH@@H_K@Z;

	// Token: 0x0400028C RID: 652 RVA: 0x000B6190 File Offset: 0x000B4D90
	public static method __m2mep@??$L_SetMemory@UtagRGBQUAD@@@LT_Namespace@@$$FYAXPEAUtagRGBQUAD@@H_K@Z;

	// Token: 0x0400028D RID: 653 RVA: 0x000B6180 File Offset: 0x000B4D80
	public static method __m2mep@??$L_CompareMemory@ED@LT_Namespace@@$$FYAHPEBEPEBD_K@Z;

	// Token: 0x0400028E RID: 654 RVA: 0x000B6170 File Offset: 0x000B4D70
	public static method __m2mep@??$L_SetMemory@UCOMPBUFFDATA@@@LT_Namespace@@$$FYAXPEAUCOMPBUFFDATA@@H_K@Z;

	// Token: 0x0400028F RID: 655 RVA: 0x000B6160 File Offset: 0x000B4D60
	public static method __m2mep@??$L_SetMemory@U_LOADFILEOPTION@@@LT_Namespace@@$$FYAXPEAU_LOADFILEOPTION@@H_K@Z;

	// Token: 0x04000290 RID: 656 RVA: 0x00069670 File Offset: 0x00068270
	internal static $ArrayType$$$BY0DB@$$CB_W ??_C@_1GC@PKMCAOHI@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000291 RID: 657 RVA: 0x000AA0D8 File Offset: 0x000A8CD8
	internal static $ArrayType$$$BY02P6AHPEAUICI_PARAMS@@HPEAEPEAPEAX@Z BuildTrees;

	// Token: 0x04000292 RID: 658 RVA: 0x000B6150 File Offset: 0x000B4D50
	public static method __m2mep@??$L_CopyMemory@EX@LT_Namespace@@$$FYAXPEAEPEBX_K@Z;

	// Token: 0x04000293 RID: 659 RVA: 0x000B6140 File Offset: 0x000B4D40
	public static method __m2mep@??$L_CopyMemory@PEAXPEAX@LT_Namespace@@$$FYAXPEAPEAXPEBQEAX_K@Z;

	// Token: 0x04000294 RID: 660 RVA: 0x000B6130 File Offset: 0x000B4D30
	public static method __m2mep@??$L_CopyMemory@PEAIPEAX@LT_Namespace@@$$FYAXPEAPEAIPEBQEAX_K@Z;

	// Token: 0x04000295 RID: 661 RVA: 0x000B6120 File Offset: 0x000B4D20
	public static method __m2mep@??$L_CopyMemory@UNODE@@U1@@LT_Namespace@@$$FYAXPEAUNODE@@PEBU1@_K@Z;

	// Token: 0x04000296 RID: 662 RVA: 0x000B6110 File Offset: 0x000B4D10
	public static method __m2mep@??$L_SetMemory@UNODE@@@LT_Namespace@@$$FYAXPEAUNODE@@H_K@Z;

	// Token: 0x04000297 RID: 663 RVA: 0x000B3850 File Offset: 0x000B2450
	internal static $ArrayType$$$BY0BAA@E aNumberBits;

	// Token: 0x04000298 RID: 664 RVA: 0x000B6100 File Offset: 0x000B4D00
	public static method __m2mep@??$L_ChrMemory@E@LT_Namespace@@$$FYAPEBEPEBEH_K@Z;

	// Token: 0x04000299 RID: 665 RVA: 0x000696E0 File Offset: 0x000682E0
	internal static $ArrayType$$$BY0DB@$$CB_W ??_C@_1GC@EGJOBMHI@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400029A RID: 666 RVA: 0x000B60F0 File Offset: 0x000B4CF0
	public static method __m2mep@??$L_SetMemory@H@LT_Namespace@@$$FYAXPEAHH_K@Z;

	// Token: 0x0400029B RID: 667 RVA: 0x000B60E0 File Offset: 0x000B4CE0
	public static method __m2mep@??$L_SetMemory@U_CONVERSION_PARAMS@@@LT_Namespace@@$$FYAXPEAU_CONVERSION_PARAMS@@H_K@Z;

	// Token: 0x0400029C RID: 668 RVA: 0x000B1850 File Offset: 0x000B0450
	internal static $ArrayType$$$BY21EAA@1F CuYuvToRgb;

	// Token: 0x0400029D RID: 669 RVA: 0x000B0050 File Offset: 0x000AEC50
	internal static $ArrayType$$$BY22BAA@3F CuRgbToYuv;

	// Token: 0x0400029E RID: 670 RVA: 0x000AFF50 File Offset: 0x000AEB50
	internal static $ArrayType$$$BY0BAA@E CuCountBits;

	// Token: 0x0400029F RID: 671 RVA: 0x000A90D8 File Offset: 0x000A7CD8
	internal static $ArrayType$$$BY07E CuShift8;

	// Token: 0x040002A0 RID: 672 RVA: 0x000AFF30 File Offset: 0x000AEB30
	internal static $ArrayType$$$BY07I CuCosValsInt;

	// Token: 0x040002A1 RID: 673 RVA: 0x000AFE30 File Offset: 0x000AEA30
	internal static $ArrayType$$$BY0EA@H CuZigzag;

	// Token: 0x040002A2 RID: 674 RVA: 0x000AFD30 File Offset: 0x000AE930
	internal static $ArrayType$$$BY0EA@H CuTranspSnake2;

	// Token: 0x040002A3 RID: 675 RVA: 0x000AFC30 File Offset: 0x000AE830
	internal static $ArrayType$$$BY0EA@H CuTranspSnake;

	// Token: 0x040002A4 RID: 676 RVA: 0x000AFB30 File Offset: 0x000AE730
	internal static $ArrayType$$$BY0EA@H CuSnake;

	// Token: 0x040002A5 RID: 677 RVA: 0x000AFAE0 File Offset: 0x000AE6E0
	internal static $ArrayType$$$BY0BB@H CuCleanMask;

	// Token: 0x040002A6 RID: 678 RVA: 0x000AFAA0 File Offset: 0x000AE6A0
	internal static $ArrayType$$$BY0BA@H CuSignMask;

	// Token: 0x040002A7 RID: 679 RVA: 0x000AFA50 File Offset: 0x000AE650
	internal static $ArrayType$$$BY0BB@H CuBitTest;

	// Token: 0x040002A8 RID: 680 RVA: 0x000AF950 File Offset: 0x000AE550
	internal static $ArrayType$$$BY0EA@H ViewMatrix;

	// Token: 0x040002A9 RID: 681 RVA: 0x000AF550 File Offset: 0x000AE150
	internal static $ArrayType$$$BY0BAA@UtagRGBQUAD@@ xFixed256Palette;

	// Token: 0x040002AA RID: 682 RVA: 0x000AF510 File Offset: 0x000AE110
	internal static $ArrayType$$$BY0BA@UtagRGBQUAD@@ xFixed16Palette;

	// Token: 0x040002AB RID: 683 RVA: 0x000AF220 File Offset: 0x000ADE20
	internal static $ArrayType$$$BY1L@BB@I CuSpaceCombos;

	// Token: 0x040002AC RID: 684 RVA: 0x000AF060 File Offset: 0x000ADC60
	internal static $ArrayType$$$BY0L@UCU_ECS_INFO@@ CuEcsInfo;

	// Token: 0x040002AD RID: 685 RVA: 0x00069750 File Offset: 0x00068350
	internal static $ArrayType$$$BY0CN@$$CB_W ??_C@_1FK@ELCPJDOK@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002AE RID: 686 RVA: 0x000697B0 File Offset: 0x000683B0
	internal static $ArrayType$$$BY05$$CB_W ??_C@_1M@OCMMEDDN@?$AAS?$AAT?$AAA?$AAM?$AAP?$AA?$AA@;

	// Token: 0x040002AF RID: 687 RVA: 0x000AE860 File Offset: 0x000AD460
	internal static $ArrayType$$$BY0CAA@H aBCb;

	// Token: 0x040002B0 RID: 688 RVA: 0x000AE060 File Offset: 0x000ACC60
	internal static $ArrayType$$$BY0CAA@H aRCr;

	// Token: 0x040002B1 RID: 689 RVA: 0x000ADC60 File Offset: 0x000AC860
	internal static $ArrayType$$$BY0BAA@H aBY;

	// Token: 0x040002B2 RID: 690 RVA: 0x000AD860 File Offset: 0x000AC460
	internal static $ArrayType$$$BY0BAA@H aGY;

	// Token: 0x040002B3 RID: 691 RVA: 0x000AD460 File Offset: 0x000AC060
	internal static $ArrayType$$$BY0BAA@H aRY;

	// Token: 0x040002B4 RID: 692 RVA: 0x000AD428 File Offset: 0x000AC028
	internal static $ArrayType$$$BY0M@I aYCbCrRefBlackWhite;

	// Token: 0x040002B5 RID: 693 RVA: 0x000B6E60 File Offset: 0x000B5A60
	internal unsafe static HINSTANCE__* ghInstance;

	// Token: 0x040002B6 RID: 694 RVA: 0x000B60D0 File Offset: 0x000B4CD0
	public static method __m2mep@??$L_CopyMemory@U_SAVEDISPATCH@@U1@@LT_Namespace@@$$FYAXPEAU_SAVEDISPATCH@@PEBU1@_K@Z;

	// Token: 0x040002B7 RID: 695 RVA: 0x000697C0 File Offset: 0x000683C0
	internal static $ArrayType$$$BY0CM@$$CB_W ??_C@_1FI@HKHDEKEA@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002B8 RID: 696 RVA: 0x00069818 File Offset: 0x00068418
	internal static $ArrayType$$$BY04$$CBD ??_C@_04MPEBOKHH@FPXR?$AA@;

	// Token: 0x040002B9 RID: 697 RVA: 0x000B60C0 File Offset: 0x000B4CC0
	public static method __m2mep@??$L_CopyMemory@_WE@LT_Namespace@@$$FYAXPEA_WPEBE_K@Z;

	// Token: 0x040002BA RID: 698 RVA: 0x000B60B0 File Offset: 0x000B4CB0
	public static method __m2mep@??$L_CopyMemory@U_GUID@@G@LT_Namespace@@$$FYAXPEAU_GUID@@PEBG_K@Z;

	// Token: 0x040002BB RID: 699 RVA: 0x000B60A0 File Offset: 0x000B4CA0
	public static method __m2mep@??$L_SetMemory@U_LTEXTENSION@@@LT_Namespace@@$$FYAXPEAU_LTEXTENSION@@H_K@Z;

	// Token: 0x040002BC RID: 700 RVA: 0x00069820 File Offset: 0x00068420
	internal static $ArrayType$$$BY0CP@$$CB_W ??_C@_1FO@BEDOFLGO@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002BD RID: 701 RVA: 0x000B6090 File Offset: 0x000B4C90
	public static method __m2mep@??$L_CopyMemory@UCU_ICS_INFO@@U1@@LT_Namespace@@$$FYAXPEAUCU_ICS_INFO@@PEBU1@_K@Z;

	// Token: 0x040002BE RID: 702 RVA: 0x000B6080 File Offset: 0x000B4C80
	public static method __m2mep@??$L_CopyMemory@UCU_TABLE_DATA@@U1@@LT_Namespace@@$$FYAXPEAUCU_TABLE_DATA@@PEBU1@_K@Z;

	// Token: 0x040002BF RID: 703 RVA: 0x000B6070 File Offset: 0x000B4C70
	public static method __m2mep@??$L_CopyMemory@U_TIFF_TAG@@U1@@LT_Namespace@@$$FYAXPEAU_TIFF_TAG@@PEBU1@_K@Z;

	// Token: 0x040002C0 RID: 704 RVA: 0x000B6060 File Offset: 0x000B4C60
	public static method __m2mep@??$L_CopyMemory@XX@LT_Namespace@@$$FYAXPEAXPEBX_K@Z;

	// Token: 0x040002C1 RID: 705 RVA: 0x000B6050 File Offset: 0x000B4C50
	public static method __m2mep@??$L_CopyMemory@EPEAE@LT_Namespace@@$$FYAXPEAEPEBQEAE_K@Z;

	// Token: 0x040002C2 RID: 706 RVA: 0x000B6040 File Offset: 0x000B4C40
	public static method __m2mep@??$NewSingle@VCTaskScheduler@@@LT_Namespace@@$$FYAPEAVCTaskScheduler@@HPEA_WPEAV1@@Z;

	// Token: 0x040002C3 RID: 707 RVA: 0x000B6030 File Offset: 0x000B4C30
	public static method __m2mep@??$NewSingle@VCIDCTAndConvertTaskAllocator@@@LT_Namespace@@$$FYAPEAVCIDCTAndConvertTaskAllocator@@HPEA_WPEAV1@@Z;

	// Token: 0x040002C4 RID: 708 RVA: 0x000B6020 File Offset: 0x000B4C20
	public static method __m2mep@??$NewSingle@VcLock@@@LT_Namespace@@$$FYAPEAVcLock@@HPEA_WPEAV1@@Z;

	// Token: 0x040002C5 RID: 709 RVA: 0x000B6010 File Offset: 0x000B4C10
	public static method __m2mep@??$NewSingle@VCRectList@@@LT_Namespace@@$$FYAPEAVCRectList@@HPEA_WPEAV1@@Z;

	// Token: 0x040002C6 RID: 710 RVA: 0x000B6000 File Offset: 0x000B4C00
	public static method __m2mep@??$DeleteSingle@VCTaskScheduler@@@LT_Namespace@@$$FYAXHPEA_WPEAVCTaskScheduler@@@Z;

	// Token: 0x040002C7 RID: 711 RVA: 0x000B5FF0 File Offset: 0x000B4BF0
	public static method __m2mep@??$DeleteSingle@VCIDCTAndConvertTaskAllocator@@@LT_Namespace@@$$FYAXHPEA_WPEAVCIDCTAndConvertTaskAllocator@@@Z;

	// Token: 0x040002C8 RID: 712 RVA: 0x000B5FE0 File Offset: 0x000B4BE0
	public static method __m2mep@??$DeleteSingle@VcLock@@@LT_Namespace@@$$FYAXHPEA_WPEAVcLock@@@Z;

	// Token: 0x040002C9 RID: 713 RVA: 0x000B5FD0 File Offset: 0x000B4BD0
	public static method __m2mep@??$DeleteSingle@VCRectList@@@LT_Namespace@@$$FYAXHPEA_WPEAVCRectList@@@Z;

	// Token: 0x040002CA RID: 714 RVA: 0x00069880 File Offset: 0x00068480
	internal static $ArrayType$$$BY0CO@$$CB_W ??_C@_1FM@FHHNFPDL@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002CB RID: 715 RVA: 0x000B5FC0 File Offset: 0x000B4BC0
	public static method __m2mep@??$L_CompareMemory@XX@LT_Namespace@@$$FYAHPEBX0_K@Z;

	// Token: 0x040002CC RID: 716 RVA: 0x000698E0 File Offset: 0x000684E0
	internal static $ArrayType$$$BY0DA@$$CB_W ??_C@_1GA@PHNOGNLG@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002CD RID: 717 RVA: 0x00069940 File Offset: 0x00068540
	internal static $ArrayType$$$BY0EI@$$CB_W ??_C@_1JA@LPPOEHAK@?$AAu?$AA?3?$AA?2?$AAb?$AAl?$AAd?$AA?2?$AA1?$AA8?$AA?2?$AA2?$AA2?$AA4?$AA?2?$AAs?$AAo?$AAu?$AAr?$AAc?$AAe?$AAs?$AA?2?$AAl?$AAe?$AAa?$AAd?$AA1?$AA5?$AA?2?$AAa?$AAp?$AAi@;

	// Token: 0x040002CE RID: 718 RVA: 0x000699D0 File Offset: 0x000685D0
	internal static $ArrayType$$$BY0DJ@$$CB_W ??_C@_1HC@BMJMDPPA@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002CF RID: 719 RVA: 0x000A0A58 File Offset: 0x0009F658
	internal static $_s__RTTIBaseClassArray$_extraBytes_16 ??_R2CJPEGThread@@8;

	// Token: 0x040002D0 RID: 720 RVA: 0x000A0AD8 File Offset: 0x0009F6D8
	internal static $_s__RTTIBaseClassArray$_extraBytes_16 ??_R2CIDCTAndConvertTask@@8;

	// Token: 0x040002D1 RID: 721 RVA: 0x000A0B58 File Offset: 0x0009F758
	internal static $_s__RTTIBaseClassArray$_extraBytes_8 ??_R2CTask@@8;

	// Token: 0x040002D2 RID: 722 RVA: 0x000A0BD0 File Offset: 0x0009F7D0
	internal static $_s__RTTIBaseClassArray$_extraBytes_8 ??_R2cThread@@8;

	// Token: 0x040002D3 RID: 723 RVA: 0x000A0A70 File Offset: 0x0009F670
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@CJPEGThread@@8;

	// Token: 0x040002D4 RID: 724 RVA: 0x000A0AF0 File Offset: 0x0009F6F0
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@CIDCTAndConvertTask@@8;

	// Token: 0x040002D5 RID: 725 RVA: 0x000A0B68 File Offset: 0x0009F768
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@CTask@@8;

	// Token: 0x040002D6 RID: 726 RVA: 0x000A0BE0 File Offset: 0x0009F7E0
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@cThread@@8;

	// Token: 0x040002D7 RID: 727 RVA: 0x000A0A40 File Offset: 0x0009F640
	internal static _s__RTTIClassHierarchyDescriptor ??_R3CJPEGThread@@8;

	// Token: 0x040002D8 RID: 728 RVA: 0x000B39C0 File Offset: 0x000B25C0
	internal static $_TypeDescriptor$_extraBytes_18 ??_R0?AVCJPEGThread@@@8;

	// Token: 0x040002D9 RID: 729 RVA: 0x000A0AC0 File Offset: 0x0009F6C0
	internal static _s__RTTIClassHierarchyDescriptor ??_R3CIDCTAndConvertTask@@8;

	// Token: 0x040002DA RID: 730 RVA: 0x000B39E8 File Offset: 0x000B25E8
	internal static $_TypeDescriptor$_extraBytes_26 ??_R0?AVCIDCTAndConvertTask@@@8;

	// Token: 0x040002DB RID: 731 RVA: 0x000A0B40 File Offset: 0x0009F740
	internal static _s__RTTIClassHierarchyDescriptor ??_R3CTask@@8;

	// Token: 0x040002DC RID: 732 RVA: 0x000B3A18 File Offset: 0x000B2618
	internal static $_TypeDescriptor$_extraBytes_12 ??_R0?AVCTask@@@8;

	// Token: 0x040002DD RID: 733 RVA: 0x000A0BB8 File Offset: 0x0009F7B8
	internal static _s__RTTIClassHierarchyDescriptor ??_R3cThread@@8;

	// Token: 0x040002DE RID: 734 RVA: 0x000B3A38 File Offset: 0x000B2638
	internal static $_TypeDescriptor$_extraBytes_14 ??_R0?AVcThread@@@8;

	// Token: 0x040002DF RID: 735 RVA: 0x000A0A18 File Offset: 0x0009F618
	internal static _s__RTTICompleteObjectLocator2 ??_R4CJPEGThread@@6B@;

	// Token: 0x040002E0 RID: 736 RVA: 0x000A0A98 File Offset: 0x0009F698
	internal static _s__RTTICompleteObjectLocator2 ??_R4CIDCTAndConvertTask@@6B@;

	// Token: 0x040002E1 RID: 737 RVA: 0x000A0B18 File Offset: 0x0009F718
	internal static _s__RTTICompleteObjectLocator2 ??_R4CTask@@6B@;

	// Token: 0x040002E2 RID: 738 RVA: 0x000A0B90 File Offset: 0x0009F790
	internal static _s__RTTICompleteObjectLocator2 ??_R4cThread@@6B@;

	// Token: 0x040002E3 RID: 739 RVA: 0x000B3AB0 File Offset: 0x000B26B0
	internal static $ArrayType$$$BY03Q6AXXZ ??_7CJPEGThread@@6B@;

	// Token: 0x040002E4 RID: 740 RVA: 0x000B3A98 File Offset: 0x000B2698
	internal static $ArrayType$$$BY02Q6AXXZ ??_7CIDCTAndConvertTask@@6B@;

	// Token: 0x040002E5 RID: 741 RVA: 0x000B3A80 File Offset: 0x000B2680
	internal static $ArrayType$$$BY02Q6AXXZ ??_7CTask@@6B@;

	// Token: 0x040002E6 RID: 742 RVA: 0x000B3A60 File Offset: 0x000B2660
	internal static $ArrayType$$$BY03Q6AXXZ ??_7cThread@@6B@;

	// Token: 0x040002E7 RID: 743 RVA: 0x000B5FB0 File Offset: 0x000B4BB0
	public static method __m2mep@??$L_CopyMemory@PEAEPEAE@LT_Namespace@@$$FYAXPEAPEAEPEBQEAE_K@Z;

	// Token: 0x040002E8 RID: 744 RVA: 0x000B5FA0 File Offset: 0x000B4BA0
	public static method __m2mep@??$L_SetMemory@F@LT_Namespace@@$$FYAXPEAFH_K@Z;

	// Token: 0x040002E9 RID: 745 RVA: 0x000B5F90 File Offset: 0x000B4B90
	public static method __m2mep@??$DeleteSingle@VCTask@@@LT_Namespace@@$$FYAXHPEA_WPEAVCTask@@@Z;

	// Token: 0x040002EA RID: 746 RVA: 0x000B5F80 File Offset: 0x000B4B80
	public static method __m2mep@??$DeleteSingle@VcThread@@@LT_Namespace@@$$FYAXHPEA_WPEAVcThread@@@Z;

	// Token: 0x040002EB RID: 747 RVA: 0x000B5F70 File Offset: 0x000B4B70
	public static method __m2mep@??$NewSingle@VCJPEGThread@@@LT_Namespace@@$$FYAPEAVCJPEGThread@@HPEA_WPEAV1@@Z;

	// Token: 0x040002EC RID: 748 RVA: 0x000B5F60 File Offset: 0x000B4B60
	public static method __m2mep@??$L_SetMemory@U_SYSTEM_INFO@@@LT_Namespace@@$$FYAXPEAU_SYSTEM_INFO@@H_K@Z;

	// Token: 0x040002ED RID: 749 RVA: 0x000B5F50 File Offset: 0x000B4B50
	public static method __m2mep@??$DeleteSingle@VCIDCTAndConvertTask@@@LT_Namespace@@$$FYAXHPEA_WPEAVCIDCTAndConvertTask@@@Z;

	// Token: 0x040002EE RID: 750 RVA: 0x000B5F40 File Offset: 0x000B4B40
	public static method __m2mep@??$NewSingle@VCIDCTAndConvertTask@@@LT_Namespace@@$$FYAPEAVCIDCTAndConvertTask@@HPEA_WPEAV1@@Z;

	// Token: 0x040002EF RID: 751 RVA: 0x000AD2C0 File Offset: 0x000ABEC0
	internal static $ArrayType$$$BY02UCU_TABLE_DATA@@ InitCuTableData;

	// Token: 0x040002F0 RID: 752 RVA: 0x000ACFD0 File Offset: 0x000ABBD0
	internal static $ArrayType$$$BY0BB@UCU_ICS_INFO@@ InitCuIcsInfo;

	// Token: 0x040002F1 RID: 753 RVA: 0x000AC030 File Offset: 0x000AAC30
	internal static $ArrayType$$$BY199USCAN_STRUCTURE@@ aProgressiveScans8;

	// Token: 0x040002F2 RID: 754 RVA: 0x000AB090 File Offset: 0x000A9C90
	internal static $ArrayType$$$BY199USCAN_STRUCTURE@@ aProgressiveScans24;

	// Token: 0x040002F3 RID: 755 RVA: 0x000AA0F0 File Offset: 0x000A8CF0
	internal static $ArrayType$$$BY199USCAN_STRUCTURE@@ aProgressiveScans32;

	// Token: 0x040002F4 RID: 756 RVA: 0x000A99F0 File Offset: 0x000A85F0
	internal static $ArrayType$$$BY0BB@UICS_INFO@@ IcsInfo;

	// Token: 0x040002F5 RID: 757 RVA: 0x000A99C0 File Offset: 0x000A85C0
	internal static $ArrayType$$$BY0L@UECS_INFO@@ EcsInfo;

	// Token: 0x040002F6 RID: 758 RVA: 0x000A9690 File Offset: 0x000A8290
	internal static $ArrayType$$$BY02UICI_AC_CODE_TABLE@@ DefAc;

	// Token: 0x040002F7 RID: 759 RVA: 0x000A95E0 File Offset: 0x000A81E0
	internal static $ArrayType$$$BY04UICI_DC_CODE_TABLE@@ DefDc;

	// Token: 0x040002F8 RID: 760 RVA: 0x000A91E0 File Offset: 0x000A7DE0
	internal static $ArrayType$$$BY03UICI_Q_VIS_TABLE@@ DefVis;

	// Token: 0x040002F9 RID: 761 RVA: 0x000A90E0 File Offset: 0x000A7CE0
	internal static $ArrayType$$$BY0EA@I IpSnake;

	// Token: 0x040002FA RID: 762 RVA: 0x000B5F30 File Offset: 0x000B4B30
	public static method __m2mep@??$L_SetMemory@UICI_SUBSAMPLING@@@LT_Namespace@@$$FYAXPEAUICI_SUBSAMPLING@@H_K@Z;

	// Token: 0x040002FB RID: 763 RVA: 0x000B5F20 File Offset: 0x000B4B20
	public static method __m2mep@??$L_SetMemory@UICI_PIXEL_SAMPLES@@@LT_Namespace@@$$FYAXPEAUICI_PIXEL_SAMPLES@@H_K@Z;

	// Token: 0x040002FC RID: 764 RVA: 0x00069A44 File Offset: 0x00068644
	internal static $ArrayType$$$BY04$$CBD ??_C@_04FFHKFNGJ@WANG?$AA@;

	// Token: 0x040002FD RID: 765 RVA: 0x00069A4C File Offset: 0x0006864C
	internal static $ArrayType$$$BY04$$CBD ??_C@_04FJHGBFCL@AVID?$AA@;

	// Token: 0x040002FE RID: 766 RVA: 0x00069A54 File Offset: 0x00068654
	internal static $ArrayType$$$BY05$$CBD ??_C@_05NCHOGBJG@Exif?$AA?$AA@;

	// Token: 0x040002FF RID: 767 RVA: 0x00069A5C File Offset: 0x0006865C
	internal static $ArrayType$$$BY05$$CBD ??_C@_05HKEJBJE@G3FAX?$AA@;

	// Token: 0x04000300 RID: 768 RVA: 0x00069A64 File Offset: 0x00068664
	internal static $ArrayType$$$BY04$$CBD ??_C@_04HCKJDJEJ@mjpg?$AA@;

	// Token: 0x04000301 RID: 769 RVA: 0x00069A6C File Offset: 0x0006866C
	internal static $ArrayType$$$BY05$$CBD ??_C@_05BOPEGGPP@NITF?$AA?$AA@;

	// Token: 0x04000302 RID: 770 RVA: 0x00069A80 File Offset: 0x00068680
	internal static $ArrayType$$$BY0DC@$$CB_W ??_C@_1GE@EIOKJCAE@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000303 RID: 771 RVA: 0x000A90B0 File Offset: 0x000A7CB0
	internal static $ArrayType$$$BY04PEAUICI_Q_VIS_TABLE@@ aDefaultQ_8;

	// Token: 0x04000304 RID: 772 RVA: 0x000A8FB0 File Offset: 0x000A7BB0
	internal static ICI_Q_VIS_TABLE aQ5_8;

	// Token: 0x04000305 RID: 773 RVA: 0x000A8EB0 File Offset: 0x000A7AB0
	internal static ICI_Q_VIS_TABLE aQ4_8;

	// Token: 0x04000306 RID: 774 RVA: 0x000A8DB0 File Offset: 0x000A79B0
	internal static ICI_Q_VIS_TABLE aQ3_8;

	// Token: 0x04000307 RID: 775 RVA: 0x000A8CB0 File Offset: 0x000A78B0
	internal static ICI_Q_VIS_TABLE aQ2_8;

	// Token: 0x04000308 RID: 776 RVA: 0x000A8BB0 File Offset: 0x000A77B0
	internal static ICI_Q_VIS_TABLE aQ1_8;

	// Token: 0x04000309 RID: 777 RVA: 0x000A8B88 File Offset: 0x000A7788
	internal static $ArrayType$$$BY0BN@E BottomUpComment;

	// Token: 0x0400030A RID: 778 RVA: 0x000A89E0 File Offset: 0x000A75E0
	internal static $ArrayType$$$BY0BKE@E MJPGDHTSeg;

	// Token: 0x0400030B RID: 779 RVA: 0x000B5F10 File Offset: 0x000B4B10
	public static method __m2mep@??$L_SetMemory@UJFIFCOMPS@@@LT_Namespace@@$$FYAXPEAUJFIFCOMPS@@H_K@Z;

	// Token: 0x0400030C RID: 780 RVA: 0x000B5F00 File Offset: 0x000B4B00
	public static method __m2mep@??$L_CompareMemory@EE@LT_Namespace@@$$FYAHPEBE0_K@Z;

	// Token: 0x0400030D RID: 781 RVA: 0x00069AF0 File Offset: 0x000686F0
	internal static $ArrayType$$$BY0DC@$$CB_W ??_C@_1GE@CFPOFCED@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400030E RID: 782 RVA: 0x00069B58 File Offset: 0x00068758
	internal static $ArrayType$$$BY0O@$$CBD ??_C@_0O@BLFIJJOC@Photoshop?53?40?$AA@;

	// Token: 0x0400030F RID: 783 RVA: 0x000A760C File Offset: 0x000A620C
	internal static $ArrayType$$$BY02E RGBComponent;

	// Token: 0x04000310 RID: 784 RVA: 0x000B3AD4 File Offset: 0x000B26D4
	internal static $ArrayType$$$BY03E ?aD50@?1??WriteCielabMarkers@@YAHPEAUICI_PARAMS@@@Z@4PAEA;

	// Token: 0x04000311 RID: 785 RVA: 0x000B3AC8 File Offset: 0x000B26C8
	internal static $ArrayType$$$BY0M@E ?CielabRange@?1??WriteCielabMarkers@@YAHPEAUICI_PARAMS@@@Z@4PAEA;

	// Token: 0x04000312 RID: 786 RVA: 0x000A89C8 File Offset: 0x000A75C8
	internal static $ArrayType$$$BY0O@E APP0_AVI1;

	// Token: 0x04000313 RID: 787 RVA: 0x000A7D04 File Offset: 0x000A6904
	internal static $ArrayType$$$BY05E szExif;

	// Token: 0x04000314 RID: 788 RVA: 0x000A89B8 File Offset: 0x000A75B8
	internal static $ArrayType$$$BY0BA@E CLeadComment;

	// Token: 0x04000315 RID: 789 RVA: 0x000A89A8 File Offset: 0x000A75A8
	internal static _JFIFhdr InitJfifHeader;

	// Token: 0x04000316 RID: 790 RVA: 0x000A89A0 File Offset: 0x000A75A0
	internal static _ExtJFIFhdr InitExtJfifHeader;

	// Token: 0x04000317 RID: 791 RVA: 0x000B5EF0 File Offset: 0x000B4AF0
	public static method __m2mep@??$L_CopyMemory@XU_JFIFhdr@@@LT_Namespace@@$$FYAXPEAXPEBU_JFIFhdr@@_K@Z;

	// Token: 0x04000318 RID: 792 RVA: 0x000B5EE0 File Offset: 0x000B4AE0
	public static method __m2mep@??$L_CopyMemory@XU_ExtJFIFhdr@@@LT_Namespace@@$$FYAXPEAXPEBU_ExtJFIFhdr@@_K@Z;

	// Token: 0x04000319 RID: 793 RVA: 0x000B5ED0 File Offset: 0x000B4AD0
	public static method __m2mep@??$L_CopyMemory@ED@LT_Namespace@@$$FYAXPEAEPEBD_K@Z;

	// Token: 0x0400031A RID: 794 RVA: 0x00069B70 File Offset: 0x00068770
	internal static $ArrayType$$$BY0DC@$$CB_W ??_C@_1GE@FOEDECOC@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400031B RID: 795 RVA: 0x000B5EC0 File Offset: 0x000B4AC0
	public static method __m2mep@??$L_CopyMemory@EU_STAMPHEADER@@@LT_Namespace@@$$FYAXPEAEPEBU_STAMPHEADER@@_K@Z;

	// Token: 0x0400031C RID: 796 RVA: 0x000B5EB0 File Offset: 0x000B4AB0
	public static method __m2mep@??$L_SetMemory@UtagLEADHDR@@@LT_Namespace@@$$FYAXPEAUtagLEADHDR@@H_K@Z;

	// Token: 0x0400031D RID: 797 RVA: 0x000B5EA0 File Offset: 0x000B4AA0
	public static method __m2mep@??$L_SetMemory@UtagEXTLEADHDR@@@LT_Namespace@@$$FYAXPEAUtagEXTLEADHDR@@H_K@Z;

	// Token: 0x0400031E RID: 798 RVA: 0x000B5E90 File Offset: 0x000B4A90
	public static method __m2mep@??$L_CopyMemory@UICI_SUBSAMPLING@@U1@@LT_Namespace@@$$FYAXPEAUICI_SUBSAMPLING@@PEBU1@_K@Z;

	// Token: 0x0400031F RID: 799 RVA: 0x000B5E80 File Offset: 0x000B4A80
	public static method __m2mep@??$L_CopyMemory@UICI_PIXEL_SAMPLES@@U1@@LT_Namespace@@$$FYAXPEAUICI_PIXEL_SAMPLES@@PEBU1@_K@Z;

	// Token: 0x04000320 RID: 800 RVA: 0x000B5E70 File Offset: 0x000B4A70
	public static method __m2mep@??$L_SetMemory@UtagTIFLEADHDR@@@LT_Namespace@@$$FYAXPEAUtagTIFLEADHDR@@H_K@Z;

	// Token: 0x04000321 RID: 801 RVA: 0x00069BE0 File Offset: 0x000687E0
	internal static $ArrayType$$$BY0DC@$$CB_W ??_C@_1GE@JOCGBGCE@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000322 RID: 802 RVA: 0x00069C48 File Offset: 0x00068848
	internal static $ArrayType$$$BY0O@$$CBD ??_C@_0O@IEFHILAE@TifLoadRegion?$AA@;

	// Token: 0x04000323 RID: 803 RVA: 0x00069C58 File Offset: 0x00068858
	internal static $ArrayType$$$BY0O@$$CBD ??_C@_0O@KDJLKEJM@TifSaveRegion?$AA@;

	// Token: 0x04000324 RID: 804 RVA: 0x00069C68 File Offset: 0x00068868
	internal static $ArrayType$$$BY0BO@$$CB_W ??_C@_1DM@JIMBAFLK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAT?$AAi?$AAf?$AA?4?$AAT?$AAi?$AAf?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@;

	// Token: 0x04000325 RID: 805 RVA: 0x00069CA8 File Offset: 0x000688A8
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@KHHLLHI@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAT?$AAi?$AAf?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x04000326 RID: 806 RVA: 0x000B3950 File Offset: 0x000B2550
	internal static LTCriticalSection _myCriticalSection;

	// Token: 0x04000327 RID: 807 RVA: 0x000692C0 File Offset: 0x00067EC0
	internal static method _myCriticalSection$initializer$;

	// Token: 0x04000328 RID: 808 RVA: 0x000B3AD8 File Offset: 0x000B26D8
	internal static $_TypeDescriptor$_extraBytes_24 ??_R0?AVLTCriticalSection@@@8;

	// Token: 0x04000329 RID: 809 RVA: 0x000A0C58 File Offset: 0x0009F858
	internal static _s__RTTIBaseClassDescriptor2 ??_R1A@?0A@EA@LTCriticalSection@@8;

	// Token: 0x0400032A RID: 810 RVA: 0x000A0C48 File Offset: 0x0009F848
	internal static $_s__RTTIBaseClassArray$_extraBytes_8 ??_R2LTCriticalSection@@8;

	// Token: 0x0400032B RID: 811 RVA: 0x000A0C30 File Offset: 0x0009F830
	internal static _s__RTTIClassHierarchyDescriptor ??_R3LTCriticalSection@@8;

	// Token: 0x0400032C RID: 812 RVA: 0x000A0C08 File Offset: 0x0009F808
	internal static _s__RTTICompleteObjectLocator2 ??_R4LTCriticalSection@@6B@;

	// Token: 0x0400032D RID: 813 RVA: 0x000B3B08 File Offset: 0x000B2708
	internal static $ArrayType$$$BY01Q6AXXZ ??_7LTCriticalSection@@6B@;

	// Token: 0x0400032E RID: 814 RVA: 0x000B3BE0 File Offset: 0x000B27E0
	public static method __m2mep@?CallTifLoadRegion@@$$FYAHPEAU_LOADDISPATCH@@PEAU_FILEINFO@@I@Z;

	// Token: 0x0400032F RID: 815 RVA: 0x000B3BD0 File Offset: 0x000B27D0
	public static method __m2mep@?CallTifSaveRegion@@$$FYAHPEAU_SAVEDISPATCH@@PEAUTIFHEADER@@PEAU_BITMAPHANDLE@@PEAU_TIFF_TAG@@PEAI@Z;

	// Token: 0x04000330 RID: 816 RVA: 0x000B3BC0 File Offset: 0x000B27C0
	public static method __m2mep@?LoadLFTIF@@$$FYAHXZ;

	// Token: 0x04000331 RID: 817 RVA: 0x000B3BB0 File Offset: 0x000B27B0
	public static method __m2mep@?FreeLFTIF@@$$FYAXXZ;

	// Token: 0x04000332 RID: 818 RVA: 0x000B3BA0 File Offset: 0x000B27A0
	public static method __m2mep@?Leave@LTCriticalSection@@$$FQEAAXXZ;

	// Token: 0x04000333 RID: 819 RVA: 0x000B3B90 File Offset: 0x000B2790
	public static method __m2mep@?Enter@LTCriticalSection@@$$FQEAAXXZ;

	// Token: 0x04000334 RID: 820 RVA: 0x000B3B80 File Offset: 0x000B2780
	public static method __m2mep@??1LTCriticalSection@@$$FUEAA@XZ;

	// Token: 0x04000335 RID: 821 RVA: 0x000B5E60 File Offset: 0x000B4A60
	public static method __m2mep@??_ELTCriticalSection@@$$FUEAAPEAXI@Z;

	// Token: 0x04000336 RID: 822 RVA: 0x000B3B70 File Offset: 0x000B2770
	public static method __m2mep@??0LTCriticalSection@@$$FQEAA@XZ;

	// Token: 0x04000337 RID: 823 RVA: 0x000A8980 File Offset: 0x000A7580
	internal static $ArrayType$$$BY03P6AHPEAUICI_PARAMS@@IPEAPEAE@Z ?Decompress@cLossless@@2PAP6AHPEAUICI_PARAMS@@IPEAPEAE@ZA;

	// Token: 0x04000338 RID: 824 RVA: 0x000A8960 File Offset: 0x000A7560
	internal static $ArrayType$$$BY03P6AHPEAUICI_PARAMS@@IPEAPEAE@Z ?Compress@cLossless@@2PAP6AHPEAUICI_PARAMS@@IPEAPEAE@ZA;

	// Token: 0x04000339 RID: 825 RVA: 0x000A8560 File Offset: 0x000A7160
	internal static $ArrayType$$$BY0BAA@H NumberBitsB;

	// Token: 0x0400033A RID: 826 RVA: 0x000A8160 File Offset: 0x000A6D60
	internal static $ArrayType$$$BY0BAA@H NumberBitsA;

	// Token: 0x0400033B RID: 827 RVA: 0x00069CDC File Offset: 0x000688DC
	internal static $ArrayType$$$BY04$$CBD ??_C@_04CLEGPMMD@0100?$AA@;

	// Token: 0x0400033C RID: 828 RVA: 0x00069CF0 File Offset: 0x000688F0
	internal static $ArrayType$$$BY0CN@$$CB_W ??_C@_1FK@MOGFPBNG@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400033D RID: 829 RVA: 0x00069D4C File Offset: 0x0006894C
	internal static $ArrayType$$$BY05$$CBD ??_C@_05KFEGDMHK@JFIF?$AA?$AA@;

	// Token: 0x0400033E RID: 830 RVA: 0x00069D54 File Offset: 0x00068954
	internal static $ArrayType$$$BY05$$CBD ??_C@_05FLFLICPK@JFXX?$AA?$AA@;

	// Token: 0x0400033F RID: 831 RVA: 0x00069D60 File Offset: 0x00068960
	internal static $ArrayType$$$BY05$$CB_W ??_C@_1M@EOJMLNDL@?$AAD?$AAu?$AAm?$AAm?$AAy?$AA?$AA@;

	// Token: 0x04000340 RID: 832 RVA: 0x00069D70 File Offset: 0x00068970
	internal static $ArrayType$$$BY08$$CBD ??_C@_08GCNLIDMA@?$AA?$AAExif?$AA?$AA?$AA@;

	// Token: 0x04000341 RID: 833 RVA: 0x00069D7C File Offset: 0x0006897C
	internal static $ArrayType$$$BY06$$CBD ??_C@_06BJLOEIBA@Exif?$AA?$AA?$AA@;

	// Token: 0x04000342 RID: 834 RVA: 0x000B5E50 File Offset: 0x000B4A50
	public static method __m2mep@??$L_CopyMemory@HE@LT_Namespace@@$$FYAXPEAHPEBE_K@Z;

	// Token: 0x04000343 RID: 835 RVA: 0x000B5E40 File Offset: 0x000B4A40
	public static method __m2mep@??$L_CopyMemory@U_ExtJFIFhdr@@U1@@LT_Namespace@@$$FYAXPEAU_ExtJFIFhdr@@PEBU1@_K@Z;

	// Token: 0x04000344 RID: 836 RVA: 0x000B5E30 File Offset: 0x000B4A30
	public static method __m2mep@??$L_SetMemory@U_SAVEDISPATCH@@@LT_Namespace@@$$FYAXPEAU_SAVEDISPATCH@@H_K@Z;

	// Token: 0x04000345 RID: 837 RVA: 0x00069D90 File Offset: 0x00068990
	internal static $ArrayType$$$BY0CO@$$CB_W ??_C@_1FM@MMKIJODK@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000346 RID: 838 RVA: 0x000B5E20 File Offset: 0x000B4A20
	public static method __m2mep@??$L_CompareMemory@UICI_PIXEL_SAMPLES@@U1@@LT_Namespace@@$$FYAHPEBUICI_PIXEL_SAMPLES@@0_K@Z;

	// Token: 0x04000347 RID: 839 RVA: 0x000B5E10 File Offset: 0x000B4A10
	public static method __m2mep@??$L_CompareMemory@UICI_SUBSAMPLING@@U1@@LT_Namespace@@$$FYAHPEBUICI_SUBSAMPLING@@0_K@Z;

	// Token: 0x04000348 RID: 840 RVA: 0x000B5E00 File Offset: 0x000B4A00
	public static method __m2mep@??$L_SetMemory@UJPEG_DATA@@@LT_Namespace@@$$FYAXPEAUJPEG_DATA@@H_K@Z;

	// Token: 0x04000349 RID: 841 RVA: 0x000B5DF0 File Offset: 0x000B49F0
	public static method __m2mep@??$L_SetMemory@UICI_RECT@@@LT_Namespace@@$$FYAXPEAUICI_RECT@@H_K@Z;

	// Token: 0x0400034A RID: 842 RVA: 0x000B5DE0 File Offset: 0x000B49E0
	public static method __m2mep@??$L_CopyMemory@FF@LT_Namespace@@$$FYAXPEAFPEBF_K@Z;

	// Token: 0x0400034B RID: 843 RVA: 0x000B5DD0 File Offset: 0x000B49D0
	public static method __m2mep@??$L_CopyMemory@II@LT_Namespace@@$$FYAXPEAIPEBI_K@Z;

	// Token: 0x0400034C RID: 844 RVA: 0x000B5DC0 File Offset: 0x000B49C0
	public static method __m2mep@??$L_CopyMemory@USCAN_STRUCTURE@@U1@@LT_Namespace@@$$FYAXPEAUSCAN_STRUCTURE@@PEBU1@_K@Z;

	// Token: 0x0400034D RID: 845 RVA: 0x0006A048 File Offset: 0x00068C48
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@PKCNDPCC@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAJ?$AAb?$AAg?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x0400034E RID: 846 RVA: 0x0006A010 File Offset: 0x00068C10
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@FJIFJKNC@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAJ?$AAb?$AA2?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x0400034F RID: 847 RVA: 0x00069FD8 File Offset: 0x00068BD8
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@GMJLEIGP@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAD?$AAx?$AAf?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x04000350 RID: 848 RVA: 0x00069FA0 File Offset: 0x00068BA0
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@BIIBGGGL@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAJ?$AA2?$AAk?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x04000351 RID: 849 RVA: 0x00069F68 File Offset: 0x00068B68
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@OKHGHMJJ@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAC?$AAm?$AAw?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x04000352 RID: 850 RVA: 0x00069F30 File Offset: 0x00068B30
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@KPHJOODL@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAD?$AAc?$AAr?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x04000353 RID: 851 RVA: 0x00069EF8 File Offset: 0x00068AF8
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@FPECGPDM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAK?$AAd?$AAc?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x04000354 RID: 852 RVA: 0x00069EC0 File Offset: 0x00068AC0
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@DCHGAPEN@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAD?$AAc?$AAs?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x04000355 RID: 853 RVA: 0x00069E98 File Offset: 0x00068A98
	internal static $ArrayType$$$BY0BD@$$CB_W ??_C@_1CG@BOFMOJAO@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAM?$AAr?$AAc?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x04000356 RID: 854 RVA: 0x00069E60 File Offset: 0x00068A60
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@BOFGMDFH@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAA?$AAb?$AAc?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x04000357 RID: 855 RVA: 0x00069E28 File Offset: 0x00068A28
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@MMGBBJMM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAA?$AAb?$AAi?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x04000358 RID: 856 RVA: 0x00069DF0 File Offset: 0x000689F0
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@NAGHFNEM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAD?$AAc?$AAf?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x04000359 RID: 857 RVA: 0x0006A080 File Offset: 0x00068C80
	internal static $ArrayType$$$BY0CM@$$CB_W ??_C@_1FI@EDHOLLML@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAT?$AAi?$AAf?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400035A RID: 858 RVA: 0x0006A0D8 File Offset: 0x00068CD8
	internal static $ArrayType$$$BY04$$CBD ??_C@_04KMPCFHIA@?$AB?$AC?$AD?$AA?$AA@;

	// Token: 0x0400035B RID: 859 RVA: 0x0006A0E0 File Offset: 0x00068CE0
	internal static $ArrayType$$$BY01$$CBD ??_C@_01LOCGONAA@?$AA?$AA@;

	// Token: 0x0400035C RID: 860 RVA: 0x0006A0F0 File Offset: 0x00068CF0
	internal static $ArrayType$$$BY0CJ@$$CB_W ??_C@_1FC@MMOLHDLM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAs?$AAi?$AAo?$AAn?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC@;

	// Token: 0x0400035D RID: 861 RVA: 0x0006A148 File Offset: 0x00068D48
	internal static $ArrayType$$$BY0BP@$$CB_W ??_C@_1DO@JJDEJKAK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAl?$AAo?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAs?$AAi?$AAo?$AAn?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x0400035E RID: 862 RVA: 0x0006A188 File Offset: 0x00068D88
	internal static $ArrayType$$$BY09$$CBD ??_C@_09BKLJEHAA@L_ClrInit?$AA@;

	// Token: 0x0400035F RID: 863 RVA: 0x0006A198 File Offset: 0x00068D98
	internal static $ArrayType$$$BY09$$CBD ??_C@_09NIOFOCIC@L_ClrFree?$AA@;

	// Token: 0x04000360 RID: 864 RVA: 0x0006A1A8 File Offset: 0x00068DA8
	internal static $ArrayType$$$BY0N@$$CBD ??_C@_0N@ENCJKBKJ@L_ClrConvert?$AA@;

	// Token: 0x04000361 RID: 865 RVA: 0x0006A1B8 File Offset: 0x00068DB8
	internal static $ArrayType$$$BY0BI@$$CBD ??_C@_0BI@LFPKEDNC@L_ClrGetEmbeddedProfile?$AA@;

	// Token: 0x04000362 RID: 866 RVA: 0x000B3988 File Offset: 0x000B2588
	internal static LTCriticalSection m_nLock;

	// Token: 0x04000363 RID: 867 RVA: 0x000692C8 File Offset: 0x00067EC8
	internal static method m_nLock$initializer$;

	// Token: 0x04000364 RID: 868 RVA: 0x000B3B10 File Offset: 0x000B2710
	internal static $ArrayType$$$BY01E ?a02@?8??WriteIPTCCommentsToBuffer@@YAHPEAU_FILECOMMENTSTRINGS@@PEAPEAEPEAIH@Z@4PAEA;

	// Token: 0x04000365 RID: 869 RVA: 0x000A7D10 File Offset: 0x000A6910
	internal static $ArrayType$$$BY0CO@UtagIPTCCOMMENT@@ IptcComments;

	// Token: 0x04000366 RID: 870 RVA: 0x000A7CF0 File Offset: 0x000A68F0
	internal static $ArrayType$$$BY09G TIFFComments;

	// Token: 0x04000367 RID: 871 RVA: 0x000A7CE8 File Offset: 0x000A68E8
	internal static $ArrayType$$$BY04E FlashPixVersion;

	// Token: 0x04000368 RID: 872 RVA: 0x000A7CE0 File Offset: 0x000A68E0
	internal static $ArrayType$$$BY04E GPSVersion;

	// Token: 0x04000369 RID: 873 RVA: 0x000A7708 File Offset: 0x000A6308
	internal static $ArrayType$$$BY04E ExifVersion;

	// Token: 0x0400036A RID: 874 RVA: 0x000A7AF0 File Offset: 0x000A66F0
	internal static $ArrayType$$$BY0BP@UtagEXIFCOMMENT@@ GPSComments;

	// Token: 0x0400036B RID: 875 RVA: 0x000A77A0 File Offset: 0x000A63A0
	internal static $ArrayType$$$BY0DF@UtagEXIFCOMMENT@@ ExifComments;

	// Token: 0x0400036C RID: 876 RVA: 0x000A7710 File Offset: 0x000A6310
	internal static $ArrayType$$$BY0M@U_FILTERDISPATCH@@ aFilters;

	// Token: 0x0400036D RID: 877 RVA: 0x000B3B60 File Offset: 0x000B2760
	public static method __m2mep@?CallClrInit@@$$FYAHPEAPEAXHHPEAU_CONVERSION_PARAMS@@@Z;

	// Token: 0x0400036E RID: 878 RVA: 0x000B3B50 File Offset: 0x000B2750
	public static method __m2mep@?CallClrConvert@@$$FYAHPEAXPEAE1HHHH@Z;

	// Token: 0x0400036F RID: 879 RVA: 0x000B3B40 File Offset: 0x000B2740
	public static method __m2mep@?CallClrFree@@$$FYAHPEAX@Z;

	// Token: 0x04000370 RID: 880 RVA: 0x000B3B30 File Offset: 0x000B2730
	public static method __m2mep@?CallClrGetEmbeddedProfile@@$$FYAHHPEAEPEAH@Z;

	// Token: 0x04000371 RID: 881 RVA: 0x000B5DB0 File Offset: 0x000B49B0
	public static method __m2mep@?LoadLTCLR@@$$FYAHPEAUHINSTANCE__@@@Z;

	// Token: 0x04000372 RID: 882 RVA: 0x000B5DA0 File Offset: 0x000B49A0
	public static method __m2mep@?FreeLTCLR@@$$FYAXXZ;

	// Token: 0x04000373 RID: 883 RVA: 0x000B5D90 File Offset: 0x000B4990
	public static method __m2mep@??$L_CopyMemory@XH@LT_Namespace@@$$FYAXPEAXPEBH_K@Z;

	// Token: 0x04000374 RID: 884 RVA: 0x000B5D80 File Offset: 0x000B4980
	public static method __m2mep@??$L_CopyMemory@UTIFHEADER@@U1@@LT_Namespace@@$$FYAXPEAUTIFHEADER@@PEBU1@_K@Z;

	// Token: 0x04000375 RID: 885 RVA: 0x000B5D70 File Offset: 0x000B4970
	public static method __m2mep@??$L_CopyMemory@EH@LT_Namespace@@$$FYAXPEAEPEBH_K@Z;

	// Token: 0x04000376 RID: 886 RVA: 0x000B5D60 File Offset: 0x000B4960
	public static method __m2mep@??$L_CopyMemory@U_TIFF_TAG2@@U1@@LT_Namespace@@$$FYAXPEAU_TIFF_TAG2@@PEBU1@_K@Z;

	// Token: 0x04000377 RID: 887 RVA: 0x000B5D50 File Offset: 0x000B4950
	public static method __m2mep@??$L_CopyMemory@HX@LT_Namespace@@$$FYAXPEAHPEBX_K@Z;

	// Token: 0x04000378 RID: 888 RVA: 0x000B5D40 File Offset: 0x000B4940
	public static method __m2mep@??$L_MoveMemory@EE@LT_Namespace@@$$FYAXPEAEPEBE_K@Z;

	// Token: 0x04000379 RID: 889 RVA: 0x000B5D30 File Offset: 0x000B4930
	public static method __m2mep@??$L_SetMemory@UtagPROFILE@@@LT_Namespace@@$$FYAXPEAUtagPROFILE@@H_K@Z;

	// Token: 0x0400037A RID: 890 RVA: 0x000B5D20 File Offset: 0x000B4920
	public static method __m2mep@??$L_CopyMemory@XU_TIFF_TAG@@@LT_Namespace@@$$FYAXPEAXPEBU_TIFF_TAG@@_K@Z;

	// Token: 0x0400037B RID: 891 RVA: 0x000B5D10 File Offset: 0x000B4910
	public static method __m2mep@??$L_CopyMemory@U_IFD@@U1@@LT_Namespace@@$$FYAXPEAU_IFD@@PEBU1@_K@Z;

	// Token: 0x0400037C RID: 892 RVA: 0x000B5D00 File Offset: 0x000B4900
	public static method __m2mep@??$L_CopyMemory@IX@LT_Namespace@@$$FYAXPEAIPEBX_K@Z;

	// Token: 0x0400037D RID: 893 RVA: 0x000B5CF0 File Offset: 0x000B48F0
	public static method __m2mep@??$L_CopyMemory@XE@LT_Namespace@@$$FYAXPEAXPEBE_K@Z;

	// Token: 0x0400037E RID: 894 RVA: 0x000B5CE0 File Offset: 0x000B48E0
	public static method __m2mep@??$L_MoveMemory@U_TIFF_TAG2@@U1@@LT_Namespace@@$$FYAXPEAU_TIFF_TAG2@@PEBU1@_K@Z;

	// Token: 0x0400037F RID: 895 RVA: 0x000B5CD0 File Offset: 0x000B48D0
	public static method __m2mep@??$L_CopyMemory@GX@LT_Namespace@@$$FYAXPEAGPEBX_K@Z;

	// Token: 0x04000380 RID: 896 RVA: 0x000B5CC0 File Offset: 0x000B48C0
	public static method __m2mep@??$L_CopyMemory@NX@LT_Namespace@@$$FYAXPEANPEBX_K@Z;

	// Token: 0x04000381 RID: 897 RVA: 0x000B5CB0 File Offset: 0x000B48B0
	public static method __m2mep@??$L_CopyMemory@GG@LT_Namespace@@$$FYAXPEAGPEBG_K@Z;

	// Token: 0x04000382 RID: 898 RVA: 0x000B5CA0 File Offset: 0x000B48A0
	public static method __m2mep@??$L_CopyMemory@IE@LT_Namespace@@$$FYAXPEAIPEBE_K@Z;

	// Token: 0x04000383 RID: 899 RVA: 0x000B3B20 File Offset: 0x000B2720
	public static method __m2mep@?DeleteFile@@$$J0YAHPEB_W@Z;

	// Token: 0x04000384 RID: 900 RVA: 0x000A76D8 File Offset: 0x000A62D8
	internal static $ArrayType$$$BY0M@I ref_bw0;

	// Token: 0x04000385 RID: 901 RVA: 0x000A76A8 File Offset: 0x000A62A8
	internal static $ArrayType$$$BY0M@I ref_bw;

	// Token: 0x04000386 RID: 902 RVA: 0x000A76A0 File Offset: 0x000A62A0
	internal static $ArrayType$$$BY07E tiffMotorolaHdr;

	// Token: 0x04000387 RID: 903 RVA: 0x000A7698 File Offset: 0x000A6298
	internal static $ArrayType$$$BY07E tiffIntelHdr;

	// Token: 0x04000388 RID: 904 RVA: 0x000A7670 File Offset: 0x000A6270
	internal static $ArrayType$$$BY02U_TIFF_TAG@@ InityuvTags;

	// Token: 0x04000389 RID: 905 RVA: 0x000A7664 File Offset: 0x000A6264
	internal static $ArrayType$$$BY02F QMatrixPrec;

	// Token: 0x0400038A RID: 906 RVA: 0x000A765C File Offset: 0x000A625C
	internal static $ArrayType$$$BY02F ResolUnit;

	// Token: 0x0400038B RID: 907 RVA: 0x000A7648 File Offset: 0x000A6248
	internal static $ArrayType$$$BY08F SamplesPerPix;

	// Token: 0x0400038C RID: 908 RVA: 0x000A7620 File Offset: 0x000A6220
	internal static $ArrayType$$$BY0BB@F Photometric;

	// Token: 0x0400038D RID: 909 RVA: 0x000A7610 File Offset: 0x000A6210
	internal static $ArrayType$$$BY05F bytes;

	// Token: 0x0400038E RID: 910 RVA: 0x0006A1D0 File Offset: 0x00068DD0
	internal static $ArrayType$$$BY0DC@$$CB_W ??_C@_1GE@BJPNIEEF@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400038F RID: 911 RVA: 0x000A7608 File Offset: 0x000A6208
	internal static $ArrayType$$$BY01F ICIQMatrixPrec;

	// Token: 0x04000390 RID: 912 RVA: 0x000A7600 File Offset: 0x000A6200
	internal static $ArrayType$$$BY03F ICIResolUnit;

	// Token: 0x04000391 RID: 913 RVA: 0x000A75F0 File Offset: 0x000A61F0
	internal static $ArrayType$$$BY04F ICISamplesPerPix;

	// Token: 0x04000392 RID: 914 RVA: 0x000A75D8 File Offset: 0x000A61D8
	internal static $ArrayType$$$BY0L@F ICIPhotometric;

	// Token: 0x04000393 RID: 915 RVA: 0x0006A234 File Offset: 0x00068E34
	internal static $ArrayType$$$BY00$$CBD ??_C@_00CNPNBAHC@?$AA@;

	// Token: 0x04000394 RID: 916 RVA: 0x0006A240 File Offset: 0x00068E40
	internal static $ArrayType$$$BY0DC@$$CB_W ??_C@_1GE@NJJINAID@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000395 RID: 917 RVA: 0x000A74A0 File Offset: 0x000A60A0
	internal static $ArrayType$$$BY0BK@U_TIFF_TAG@@ InitIciTags;

	// Token: 0x04000396 RID: 918 RVA: 0x0006A2B0 File Offset: 0x00068EB0
	internal static $ArrayType$$$BY0CO@$$CB_W ??_C@_1FM@PMLMACAB@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAC?$AAm?$AAp?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000397 RID: 919 RVA: 0x000B5C90 File Offset: 0x000B4890
	public static method __m2mep@??$L_SetMemory@U_GETTAGDISPATCH@@@LT_Namespace@@$$FYAXPEAU_GETTAGDISPATCH@@H_K@Z;

	// Token: 0x04000398 RID: 920 RVA: 0x000B5C80 File Offset: 0x000B4880
	public static method __m2mep@??$L_SetMemory@U_SAVEFILEOPTION@@@LT_Namespace@@$$FYAXPEAU_SAVEFILEOPTION@@H_K@Z;

	// Token: 0x04000399 RID: 921 RVA: 0x000B5C70 File Offset: 0x000B4870
	public static method __m2mep@??$L_SetMemory@U_TRANSFORMDISPATCH@@@LT_Namespace@@$$FYAXPEAU_TRANSFORMDISPATCH@@H_K@Z;

	// Token: 0x0400039A RID: 922 RVA: 0x00069248 File Offset: 0x00067E48
	public static $ArrayType$$$BY0A@P6AXXZ __xc_z;

	// Token: 0x0400039B RID: 923 RVA: 0x000A702C File Offset: 0x000A5C2C
	public static volatile uint __native_vcclrit_reason;

	// Token: 0x0400039C RID: 924 RVA: 0x00069240 File Offset: 0x00067E40
	public static $ArrayType$$$BY0A@P6AXXZ __xc_a;

	// Token: 0x0400039D RID: 925 RVA: 0x00069250 File Offset: 0x00067E50
	public static $ArrayType$$$BY0A@P6AHXZ __xi_a;

	// Token: 0x0400039E RID: 926 RVA: 0x000B7E50 File Offset: 0x000B6A50
	public static volatile __enative_startup_state __native_startup_state;

	// Token: 0x0400039F RID: 927 RVA: 0x00069260 File Offset: 0x00067E60
	public static $ArrayType$$$BY0A@P6AHXZ __xi_z;

	// Token: 0x040003A0 RID: 928 RVA: 0x000B7E58 File Offset: 0x000B6A58
	public unsafe static volatile void* __native_startup_lock;

	// Token: 0x040003A1 RID: 929 RVA: 0x000A7028 File Offset: 0x000A5C28
	public static volatile uint __native_dllmain_reason;

	// Token: 0x040003A2 RID: 930 RVA: 0x000B6220 File Offset: 0x000B4E20
	public static nothrow_t nothrow;

	// Token: 0x040003A3 RID: 931 RVA: 0x000692F8 File Offset: 0x00067EF8
	public static $ArrayType$$$BY01Q6AXXZ ??_7type_info@@6B@;
}
