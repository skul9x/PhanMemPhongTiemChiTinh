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

// Token: 0x02000001 RID: 1
internal class <Module>
{
	// Token: 0x06000001 RID: 1 RVA: 0x0000FED0 File Offset: 0x0000F2D0
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInDllMain()
	{
		return (<Module>.__native_dllmain_reason != uint.MaxValue) ? 1 : 0;
	}

	// Token: 0x06000002 RID: 2 RVA: 0x0000FEEC File Offset: 0x0000F2EC
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInProcessAttach()
	{
		return (<Module>.__native_dllmain_reason == 1U) ? 1 : 0;
	}

	// Token: 0x06000003 RID: 3 RVA: 0x0000FF04 File Offset: 0x0000F304
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInProcessDetach()
	{
		return (<Module>.__native_dllmain_reason == 0U) ? 1 : 0;
	}

	// Token: 0x06000004 RID: 4 RVA: 0x0000FF1C File Offset: 0x0000F31C
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInVcclrit()
	{
		return (<Module>.__native_vcclrit_reason != uint.MaxValue) ? 1 : 0;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x0000FF38 File Offset: 0x0000F338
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

	// Token: 0x06000006 RID: 6 RVA: 0x0000FFA0 File Offset: 0x0000F3A0
	internal unsafe static int <CrtImplementationDetails>.DefaultDomain.DoNothing(void* cookie)
	{
		GC.KeepAlive(int.MaxValue);
		return 0;
	}

	// Token: 0x06000007 RID: 7 RVA: 0x0000FFC0 File Offset: 0x0000F3C0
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

	// Token: 0x06000008 RID: 8 RVA: 0x00010014 File Offset: 0x0000F414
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

	// Token: 0x06000009 RID: 9 RVA: 0x00010094 File Offset: 0x0000F494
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

	// Token: 0x0600000A RID: 10 RVA: 0x000100D0 File Offset: 0x0000F4D0
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.DefaultDomain.NeedsUninitialization()
	{
		return <Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;
	}

	// Token: 0x0600000B RID: 11 RVA: 0x000100E4 File Offset: 0x0000F4E4
	internal static void <CrtImplementationDetails>.DefaultDomain.Initialize()
	{
		<Module>.<CrtImplementationDetails>.DoCallBackInDefaultDomain(<Module>.__unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z, null);
	}

	// Token: 0x0600000C RID: 12 RVA: 0x0001117C File Offset: 0x0001057C
	internal static void ??__E?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00011190 File Offset: 0x00010590
	internal static void ??__E?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600000E RID: 14 RVA: 0x000111A4 File Offset: 0x000105A4
	internal static void ??__E?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA@@YMXXZ()
	{
		<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA = false;
	}

	// Token: 0x0600000F RID: 15 RVA: 0x000111B8 File Offset: 0x000105B8
	internal static void ??__E?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000010 RID: 16 RVA: 0x000111CC File Offset: 0x000105CC
	internal static void ??__E?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000011 RID: 17 RVA: 0x000111E0 File Offset: 0x000105E0
	internal static void ??__E?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000012 RID: 18 RVA: 0x000111F4 File Offset: 0x000105F4
	internal static void ??__E?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000013 RID: 19 RVA: 0x000102D0 File Offset: 0x0000F6D0
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeVtables(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during vtable initialization.\n");
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initterm_m((method*)(&<Module>.?A0xf0db7bd7.__xi_vt_a), (method*)(&<Module>.?A0xf0db7bd7.__xi_vt_z));
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00010304 File Offset: 0x0000F704
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeDefaultAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load while attempting to initialize the default appdomain.\n");
		<Module>.<CrtImplementationDetails>.DefaultDomain.Initialize();
	}

	// Token: 0x06000015 RID: 21 RVA: 0x00010324 File Offset: 0x0000F724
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

	// Token: 0x06000016 RID: 22 RVA: 0x000103C0 File Offset: 0x0000F7C0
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

	// Token: 0x06000017 RID: 23 RVA: 0x00010400 File Offset: 0x0000F800
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializePerAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during appdomain initialization.\n");
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initatexit_app_domain();
		<Module>._initterm_m((method*)(&<Module>.?A0xf0db7bd7.__xc_ma_a), (method*)(&<Module>.?A0xf0db7bd7.__xc_ma_z));
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x0001043C File Offset: 0x0000F83C
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeUninitializer(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during registration for the unload events.\n");
		<Module>.<CrtImplementationDetails>.RegisterModuleUninitializer(new EventHandler(<Module>.<CrtImplementationDetails>.LanguageSupport.DomainUnload));
	}

	// Token: 0x06000019 RID: 25 RVA: 0x00010468 File Offset: 0x0000F868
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

	// Token: 0x0600001A RID: 26 RVA: 0x00010100 File Offset: 0x0000F500
	internal static void <CrtImplementationDetails>.LanguageSupport.UninitializeAppDomain()
	{
		<Module>._app_exit_callback();
	}

	// Token: 0x0600001B RID: 27 RVA: 0x00010114 File Offset: 0x0000F514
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

	// Token: 0x0600001C RID: 28 RVA: 0x00010150 File Offset: 0x0000F550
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

	// Token: 0x0600001D RID: 29 RVA: 0x00010188 File Offset: 0x0000F588
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[PrePrepareMethod]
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

	// Token: 0x0600001E RID: 30 RVA: 0x000101C4 File Offset: 0x0000F5C4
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

	// Token: 0x0600001F RID: 31 RVA: 0x00010570 File Offset: 0x0000F970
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

	// Token: 0x06000020 RID: 32 RVA: 0x00010660 File Offset: 0x0000FA60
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

	// Token: 0x06000021 RID: 33 RVA: 0x0001062C File Offset: 0x0000FA2C
	internal unsafe static LanguageSupport* <CrtImplementationDetails>.LanguageSupport.{ctor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{ctor}(A_0);
		return A_0;
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00010648 File Offset: 0x0000FA48
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.{dtor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{dtor}(A_0);
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00010238 File Offset: 0x0000F638
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* {ctor}(gcroot<System::String\u0020^>* A_0)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(null)).ToPointer();
		return A_0;
	}

	// Token: 0x06000024 RID: 36 RVA: 0x0001025C File Offset: 0x0000F65C
	[DebuggerStepThrough]
	internal unsafe static void {dtor}(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00010284 File Offset: 0x0000F684
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* =(gcroot<System::String\u0020^>* A_0, string t)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Target = t;
		return A_0;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x000102AC File Offset: 0x0000F6AC
	internal unsafe static string PE$AAVString@System@@(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x000106B0 File Offset: 0x0000FAB0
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

	// Token: 0x06000028 RID: 40 RVA: 0x00010B8C File Offset: 0x0000FF8C
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock._lock_Construct(object value)
	{
		<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA = null;
		<Module>.<CrtImplementationDetails>.AtExitLock._lock_Set(value);
	}

	// Token: 0x06000029 RID: 41 RVA: 0x000106E0 File Offset: 0x0000FAE0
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

	// Token: 0x0600002A RID: 42 RVA: 0x00010730 File Offset: 0x0000FB30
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

	// Token: 0x0600002B RID: 43 RVA: 0x00010754 File Offset: 0x0000FB54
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

	// Token: 0x0600002C RID: 44 RVA: 0x0001077C File Offset: 0x0000FB7C
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.AtExitLock.IsInitialized()
	{
		return (<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get() != null) ? 1 : 0;
	}

	// Token: 0x0600002D RID: 45 RVA: 0x00010BA8 File Offset: 0x0000FFA8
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

	// Token: 0x0600002E RID: 46 RVA: 0x00010810 File Offset: 0x0000FC10
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.RemoveRef()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA += -1;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00010798 File Offset: 0x0000FB98
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.Enter()
	{
		Monitor.Enter(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
	}

	// Token: 0x06000030 RID: 48 RVA: 0x000107B0 File Offset: 0x0000FBB0
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.Exit()
	{
		Monitor.Exit(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
	}

	// Token: 0x06000031 RID: 49 RVA: 0x000107C8 File Offset: 0x0000FBC8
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

	// Token: 0x06000032 RID: 50 RVA: 0x000107EC File Offset: 0x0000FBEC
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

	// Token: 0x06000033 RID: 51 RVA: 0x00010BE0 File Offset: 0x0000FFE0
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool __alloc_global_lock()
	{
		<Module>.<CrtImplementationDetails>.AtExitLock.AddRef();
		return <Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized();
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00010810 File Offset: 0x0000FC10
	[DebuggerStepThrough]
	internal static void __dealloc_global_lock()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA += -1;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x06000035 RID: 53 RVA: 0x00010838 File Offset: 0x0000FC38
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

	// Token: 0x06000036 RID: 54 RVA: 0x000109B0 File Offset: 0x0000FDB0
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

	// Token: 0x06000037 RID: 55 RVA: 0x00010BF8 File Offset: 0x0000FFF8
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

	// Token: 0x06000038 RID: 56 RVA: 0x00010C40 File Offset: 0x00010040
	internal static method _onexit_m(method _Function)
	{
		return (<Module>._atexit_m(_Function) == -1) ? 0L : _Function;
	}

	// Token: 0x06000039 RID: 57 RVA: 0x00010A5C File Offset: 0x0000FE5C
	internal unsafe static int _atexit_m(method func)
	{
		return <Module>._atexit_helper(<Module>._encode_pointer(func), &<Module>.?A0xc4a6f7f0.__exit_list_size, &<Module>.?A0xc4a6f7f0.__onexitend_m, &<Module>.?A0xc4a6f7f0.__onexitbegin_m);
	}

	// Token: 0x0600003A RID: 58 RVA: 0x00010C5C File Offset: 0x0001005C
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

	// Token: 0x0600003B RID: 59 RVA: 0x00010A84 File Offset: 0x0000FE84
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

	// Token: 0x0600003C RID: 60 RVA: 0x00010CA0 File Offset: 0x000100A0
	internal static method _onexit_m_appdomain(method _Function)
	{
		return (<Module>._atexit_m_appdomain(_Function) == -1) ? 0L : _Function;
	}

	// Token: 0x0600003D RID: 61 RVA: 0x00010B64 File Offset: 0x0000FF64
	[DebuggerStepThrough]
	internal unsafe static int _atexit_m_appdomain(method func)
	{
		return <Module>._atexit_helper(<Module>._encode_pointer(func), &<Module>.__exit_list_size_app_domain, &<Module>.__onexitend_app_domain, &<Module>.__onexitbegin_app_domain);
	}

	// Token: 0x0600003E RID: 62 RVA: 0x00010CBC File Offset: 0x000100BC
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

	// Token: 0x0600003F RID: 63 RVA: 0x00010CEC File Offset: 0x000100EC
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

	// Token: 0x06000040 RID: 64 RVA: 0x00010D14 File Offset: 0x00010114
	[DebuggerStepThrough]
	internal static ModuleHandle <CrtImplementationDetails>.ThisModule.Handle()
	{
		return typeof(ThisModule).Module.ModuleHandle;
	}

	// Token: 0x06000041 RID: 65 RVA: 0x00010D64 File Offset: 0x00010164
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

	// Token: 0x06000042 RID: 66 RVA: 0x00010D38 File Offset: 0x00010138
	[DebuggerStepThrough]
	internal static method <CrtImplementationDetails>.ThisModule.ResolveMethod<void\u0020const\u0020*\u0020__clrcall(void)>(method methodToken)
	{
		return <Module>.<CrtImplementationDetails>.ThisModule.Handle().ResolveMethodHandle(methodToken).GetFunctionPointer().ToPointer();
	}

	// Token: 0x06000043 RID: 67 RVA: 0x00010D94 File Offset: 0x00010194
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

	// Token: 0x06000044 RID: 68 RVA: 0x00010D94 File Offset: 0x00010194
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

	// Token: 0x06000045 RID: 69 RVA: 0x00010DD8 File Offset: 0x000101D8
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

	// Token: 0x06000046 RID: 70 RVA: 0x00011164 File Offset: 0x00010564
	internal static void ??__E?A0x4ce9b53f@LT_NaN@@YMXXZ()
	{
		<Module>.?A0x4ce9b53f.LT_NaN = <Module>.?A0x4ce9b53f._mynan;
	}

	// Token: 0x06000047 RID: 71 RVA: 0x000011C8 File Offset: 0x000005C8
	internal static int L_GetScreenDpiX()
	{
		return LtSystemExports.L_GetScreenDpiX();
	}

	// Token: 0x06000048 RID: 72 RVA: 0x000011DC File Offset: 0x000005DC
	internal static int L_GetScreenDpiY()
	{
		return LtSystemExports.L_GetScreenDpiY();
	}

	// Token: 0x06000049 RID: 73 RVA: 0x000011F0 File Offset: 0x000005F0
	internal unsafe static void* L_MemoryCopy(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCopy(dest, src, count);
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00001208 File Offset: 0x00000608
	internal unsafe static void L_MemoryMove(void* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryMove(dest, src, count);
	}

	// Token: 0x0600004B RID: 75 RVA: 0x00001220 File Offset: 0x00000620
	internal unsafe static int L_MemoryCompare(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare(dest, src, count);
	}

	// Token: 0x0600004C RID: 76 RVA: 0x00001238 File Offset: 0x00000638
	internal unsafe static int L_MemoryCompareI(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompareI(dest, src, count);
	}

	// Token: 0x0600004D RID: 77 RVA: 0x0000F0DC File Offset: 0x0000E4DC
	internal unsafe static void L_MemorySet(void* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet(dest, c, count);
	}

	// Token: 0x0600004E RID: 78 RVA: 0x00001250 File Offset: 0x00000650
	internal unsafe static void* L_MemoryChr(void* buf, int c, ulong count)
	{
		return LtSystemExports.L_MemoryChr(buf, c, count);
	}

	// Token: 0x0600004F RID: 79 RVA: 0x00001268 File Offset: 0x00000668
	internal unsafe static void* L_GlobalAlloc(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalAlloc(num, size, line, fileName);
	}

	// Token: 0x06000050 RID: 80 RVA: 0x00001280 File Offset: 0x00000680
	internal unsafe static void* L_GlobalAllocInit(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalAllocInit(num, size, line, fileName);
	}

	// Token: 0x06000051 RID: 81 RVA: 0x00001298 File Offset: 0x00000698
	internal unsafe static void* L_GlobalRealloc(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalRealloc(ptr, size, line, fileName);
	}

	// Token: 0x06000052 RID: 82 RVA: 0x000012B0 File Offset: 0x000006B0
	internal unsafe static int L_GlobalFree(void* ptr, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalFree(ptr, line, fileName);
	}

	// Token: 0x06000053 RID: 83 RVA: 0x000012C8 File Offset: 0x000006C8
	internal unsafe static void* L_LocalAlloc(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalAlloc(num, size, line, fileName);
	}

	// Token: 0x06000054 RID: 84 RVA: 0x000012E0 File Offset: 0x000006E0
	internal unsafe static void* L_LocalAllocInit(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalAllocInit(num, size, line, fileName);
	}

	// Token: 0x06000055 RID: 85 RVA: 0x000012F8 File Offset: 0x000006F8
	internal unsafe static void* L_LocalRealloc(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalRealloc(ptr, size, line, fileName);
	}

	// Token: 0x06000056 RID: 86 RVA: 0x00001310 File Offset: 0x00000710
	internal unsafe static void* L_LocalReallocInit(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalReallocInit(ptr, size, line, fileName);
	}

	// Token: 0x06000057 RID: 87 RVA: 0x00001328 File Offset: 0x00000728
	internal unsafe static void L_LocalFree(void* ptr, int line, char* fileName)
	{
		LtSystemExports.L_LocalFree(ptr, line, fileName);
	}

	// Token: 0x06000058 RID: 88 RVA: 0x00001340 File Offset: 0x00000740
	internal unsafe static void* L_OsAllocHandle(uint type, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_OsAllocHandle(type, size, line, fileName);
	}

	// Token: 0x06000059 RID: 89 RVA: 0x00001358 File Offset: 0x00000758
	internal unsafe static void* L_OsAllocHandleInit(uint flags, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_OsAllocHandleInit(flags, size, line, fileName);
	}

	// Token: 0x0600005A RID: 90 RVA: 0x00001370 File Offset: 0x00000770
	internal unsafe static void* L_OsReallocHandle(void* handle, ulong size, uint flags, int line, char* fileName)
	{
		return LtSystemExports.L_OsReallocHandle(handle, size, flags, line, fileName);
	}

	// Token: 0x0600005B RID: 91 RVA: 0x00001388 File Offset: 0x00000788
	internal unsafe static void* L_OsLockHandle(void* handle)
	{
		return LtSystemExports.L_OsLockHandle(handle);
	}

	// Token: 0x0600005C RID: 92 RVA: 0x0000139C File Offset: 0x0000079C
	internal unsafe static int L_OsUnlockHandle(void* handle)
	{
		return LtSystemExports.L_OsUnlockHandle(handle);
	}

	// Token: 0x0600005D RID: 93 RVA: 0x000013B0 File Offset: 0x000007B0
	internal unsafe static void* L_OsFreeHandle(void* handle, int line, char* fileName)
	{
		return LtSystemExports.L_OsFreeHandle(handle, line, fileName);
	}

	// Token: 0x0600005E RID: 94 RVA: 0x000013C8 File Offset: 0x000007C8
	internal static void L_ResourceLogStart(uint maxAllocSize)
	{
		LtSystemExports.L_ResourceLogStart(maxAllocSize);
	}

	// Token: 0x0600005F RID: 95 RVA: 0x000013DC File Offset: 0x000007DC
	internal unsafe static void L_ResourceLogStop(char* logFileName)
	{
		LtSystemExports.L_ResourceLogStop(logFileName);
	}

	// Token: 0x06000060 RID: 96 RVA: 0x000013F0 File Offset: 0x000007F0
	internal unsafe static void L_ResourceLog(RESOURCE_LOG_TYPE type, ulong size, uint width, uint height, uint bitsPerPixel, int line, char* fileName)
	{
		LtSystemExports.L_ResourceLog((RESOURCE_LOG_TYPE)type, size, width, height, bitsPerPixel, line, fileName);
	}

	// Token: 0x06000061 RID: 97 RVA: 0x0000140C File Offset: 0x0000080C
	internal unsafe static void L_ResourceAdd(RESOURCE_TYPE type, void* handle, int line, char* fileName)
	{
		LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)type, handle, line, fileName);
	}

	// Token: 0x06000062 RID: 98 RVA: 0x00001424 File Offset: 0x00000824
	internal unsafe static void L_ResourceRemove(RESOURCE_TYPE type, void* handle, int line, char* fileName)
	{
		LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)type, handle, line, fileName);
	}

	// Token: 0x06000063 RID: 99 RVA: 0x0000143C File Offset: 0x0000083C
	internal static void L_ResourceLeakDetect(int enable)
	{
		LtSystemExports.L_ResourceLeakDetect(enable);
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00001450 File Offset: 0x00000850
	internal unsafe static void L_ResourceLeakReport(char* fileName)
	{
		LtSystemExports.L_ResourceLeakReport(fileName);
	}

	// Token: 0x06000065 RID: 101 RVA: 0x00001464 File Offset: 0x00000864
	internal unsafe static sbyte* L_Setlocale(int category, sbyte* locale)
	{
		return LtSystemExports.L_Setlocale(category, locale);
	}

	// Token: 0x06000066 RID: 102 RVA: 0x00001478 File Offset: 0x00000878
	internal unsafe static HDC__* L_WinCreateDCA(sbyte* pwszDriver, sbyte* pwszDevice, sbyte* pszPort, _devicemodeA* pdm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDCA(pwszDriver, pwszDevice, pszPort, (void*)pdm, line, fileName);
	}

	// Token: 0x06000067 RID: 103 RVA: 0x00001494 File Offset: 0x00000894
	internal unsafe static HDC__* L_WinCreateDCW(char* pwszDriver, char* pwszDevice, char* pszPort, _devicemodeW* pdm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDCW(pwszDriver, pwszDevice, pszPort, (void*)pdm, line, fileName);
	}

	// Token: 0x06000068 RID: 104 RVA: 0x000014B0 File Offset: 0x000008B0
	internal unsafe static HDC__* L_WinCreateCompatibleDC(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateCompatibleDC((void*)hdc, line, fileName);
	}

	// Token: 0x06000069 RID: 105 RVA: 0x000014C8 File Offset: 0x000008C8
	internal unsafe static int L_WinDeleteDC(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteDC((void*)hdc, line, fileName);
	}

	// Token: 0x0600006A RID: 106 RVA: 0x000014E0 File Offset: 0x000008E0
	internal unsafe static HDC__* L_WinGetDC(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetDC((void*)hWnd, line, fileName);
	}

	// Token: 0x0600006B RID: 107 RVA: 0x000014F8 File Offset: 0x000008F8
	internal unsafe static HDC__* L_WinGetDCEx(HWND__* hWnd, HRGN__* hrgnClip, uint flags, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetDCEx((void*)hWnd, (void*)hrgnClip, flags, line, fileName);
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00001510 File Offset: 0x00000910
	internal unsafe static HDC__* L_WinGetWindowDC(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetWindowDC((void*)hWnd, line, fileName);
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00001528 File Offset: 0x00000928
	internal unsafe static int L_WinReleaseDC(HWND__* hWnd, HDC__* hDC, int line, char* fileName)
	{
		return LtSystemExports.L_WinReleaseDC((void*)hWnd, (void*)hDC, line, fileName);
	}

	// Token: 0x0600006E RID: 110 RVA: 0x00001540 File Offset: 0x00000940
	internal unsafe static int L_WinDeleteObject(void* ho, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteObject(ho, line, fileName);
	}

	// Token: 0x0600006F RID: 111 RVA: 0x00001558 File Offset: 0x00000958
	internal unsafe static HBITMAP__* L_WinCreateBitmap(int nWidth, int nHeight, uint nPlanes, uint nBitCount, void* lpBits, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBitmap(nWidth, nHeight, nPlanes, nBitCount, lpBits, line, fileName);
	}

	// Token: 0x06000070 RID: 112 RVA: 0x00001574 File Offset: 0x00000974
	internal unsafe static HBITMAP__* L_WinCreateBitmapIndirect(tagBITMAP* pbm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBitmapIndirect((void*)pbm, line, fileName);
	}

	// Token: 0x06000071 RID: 113 RVA: 0x0000158C File Offset: 0x0000098C
	internal unsafe static HBITMAP__* L_WinCreateCompatibleBitmap(HDC__* hdc, int cx, int cy, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateCompatibleBitmap((void*)hdc, cx, cy, line, fileName);
	}

	// Token: 0x06000072 RID: 114 RVA: 0x000015A4 File Offset: 0x000009A4
	internal unsafe static HBITMAP__* L_WinCreateDIBitmap(HDC__* hdc, tagBITMAPINFOHEADER* pbmih, uint flInit, void* pjBits, tagBITMAPINFO* pbmi, uint iUsage, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBitmap((void*)hdc, (void*)pbmih, flInit, pjBits, (void*)pbmi, iUsage, line, fileName);
	}

	// Token: 0x06000073 RID: 115 RVA: 0x000015C4 File Offset: 0x000009C4
	internal unsafe static HBITMAP__* L_WinCreateDIBSection(HDC__* hdc, tagBITMAPINFO* lpbmi, uint usage, void** ppvBits, void* hSection, uint offset, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBSection((void*)hdc, (void*)lpbmi, usage, ppvBits, hSection, offset, line, fileName);
	}

	// Token: 0x06000074 RID: 116 RVA: 0x000015E4 File Offset: 0x000009E4
	internal unsafe static HBITMAP__* L_WinLoadBitmapA(HINSTANCE__* hInstance, sbyte* lpBitmapName, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadBitmapA((void*)hInstance, lpBitmapName, line, fileName);
	}

	// Token: 0x06000075 RID: 117 RVA: 0x000015FC File Offset: 0x000009FC
	internal unsafe static HBITMAP__* L_WinLoadBitmapW(HINSTANCE__* hInstance, char* lpBitmapName, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadBitmapW((void*)hInstance, lpBitmapName, line, fileName);
	}

	// Token: 0x06000076 RID: 118 RVA: 0x00001614 File Offset: 0x00000A14
	internal unsafe static void* L_WinLoadImageA(HINSTANCE__* hInstance, sbyte* name, uint type, int cx, int cy, uint fuLoad, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadImageA((void*)hInstance, name, type, cx, cy, fuLoad, line, fileName);
	}

	// Token: 0x06000077 RID: 119 RVA: 0x00001634 File Offset: 0x00000A34
	internal unsafe static void* L_WinLoadImageW(HINSTANCE__* hInstance, char* name, uint type, int cx, int cy, uint fuLoad, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadImageW((void*)hInstance, name, type, cx, cy, fuLoad, line, fileName);
	}

	// Token: 0x06000078 RID: 120 RVA: 0x00001654 File Offset: 0x00000A54
	internal unsafe static HPEN__* L_WinCreatePen(int iStyle, int cWidth, uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePen(iStyle, cWidth, color, line, fileName);
	}

	// Token: 0x06000079 RID: 121 RVA: 0x0000166C File Offset: 0x00000A6C
	internal unsafe static HPEN__* L_WinCreatePenIndirect(tagLOGPEN* plpen, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePenIndirect((void*)plpen, line, fileName);
	}

	// Token: 0x0600007A RID: 122 RVA: 0x00001684 File Offset: 0x00000A84
	internal unsafe static HPEN__* L_WinExtCreatePen(uint iPenStyle, uint cWidth, tagLOGBRUSH* plbrush, uint cStyle, uint* pstyle, int line, char* fileName)
	{
		return LtSystemExports.L_WinExtCreatePen(iPenStyle, cWidth, (void*)plbrush, cStyle, pstyle, line, fileName);
	}

	// Token: 0x0600007B RID: 123 RVA: 0x000016A0 File Offset: 0x00000AA0
	internal unsafe static HBRUSH__* L_WinCreateBrushIndirect(tagLOGBRUSH* plbrush, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBrushIndirect((void*)plbrush, line, fileName);
	}

	// Token: 0x0600007C RID: 124 RVA: 0x000016B8 File Offset: 0x00000AB8
	internal unsafe static HBRUSH__* L_WinCreateDIBPatternBrushPt(void* lpPackedDIB, uint iUsage, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBPatternBrushPt(lpPackedDIB, iUsage, line, fileName);
	}

	// Token: 0x0600007D RID: 125 RVA: 0x000016D0 File Offset: 0x00000AD0
	internal unsafe static HBRUSH__* L_WinCreateHatchBrush(int iHatch, uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateHatchBrush(iHatch, color, line, fileName);
	}

	// Token: 0x0600007E RID: 126 RVA: 0x000016E8 File Offset: 0x00000AE8
	internal unsafe static HBRUSH__* L_WinCreatePatternBrush(HBITMAP__* hbm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePatternBrush((void*)hbm, line, fileName);
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00001700 File Offset: 0x00000B00
	internal unsafe static HBRUSH__* L_WinCreateSolidBrush(uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateSolidBrush(color, line, fileName);
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00001718 File Offset: 0x00000B18
	internal unsafe static HPALETTE__* L_WinCreatePalette(tagLOGPALETTE* plpal, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePalette((void*)plpal, line, fileName);
	}

	// Token: 0x06000081 RID: 129 RVA: 0x00001730 File Offset: 0x00000B30
	internal unsafe static HFONT__* L_WinCreateFontA(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, sbyte* pszFaceName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontA(cHeight, cWidth, cEscapement, cOrientation, cWeight, bItalic, bUnderline, bStrikeOut, iCharSet, iOutPrecision, iClipPrecision, iQuality, iPitchAndFamily, pszFaceName, line, fileName);
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00001760 File Offset: 0x00000B60
	internal unsafe static HFONT__* L_WinCreateFontW(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, char* pszFaceName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontW(cHeight, cWidth, cEscapement, cOrientation, cWeight, bItalic, bUnderline, bStrikeOut, iCharSet, iOutPrecision, iClipPrecision, iQuality, iPitchAndFamily, pszFaceName, line, fileName);
	}

	// Token: 0x06000083 RID: 131 RVA: 0x00001790 File Offset: 0x00000B90
	internal unsafe static HFONT__* L_WinCreateFontIndirectA(tagLOGFONTA* lplf, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontIndirectA((void*)lplf, line, fileName);
	}

	// Token: 0x06000084 RID: 132 RVA: 0x000017A8 File Offset: 0x00000BA8
	internal unsafe static HFONT__* L_WinCreateFontIndirectW(tagLOGFONTW* lplf, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontIndirectW((void*)lplf, line, fileName);
	}

	// Token: 0x06000085 RID: 133 RVA: 0x000017C0 File Offset: 0x00000BC0
	internal unsafe static HRGN__* L_WinCreateEllipticRgn(int x1, int y1, int x2, int y2, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEllipticRgn(x1, y1, x2, y2, line, fileName);
	}

	// Token: 0x06000086 RID: 134 RVA: 0x000017DC File Offset: 0x00000BDC
	internal unsafe static HRGN__* L_WinCreateEllipticRgnIndirect(tagRECT* lprect, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEllipticRgnIndirect((void*)lprect, line, fileName);
	}

	// Token: 0x06000087 RID: 135 RVA: 0x000017F4 File Offset: 0x00000BF4
	internal unsafe static HRGN__* L_WinCreatePolygonRgn(tagPOINT* pptl, int cPoint, int iMode, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePolygonRgn((void*)pptl, cPoint, iMode, line, fileName);
	}

	// Token: 0x06000088 RID: 136 RVA: 0x0000180C File Offset: 0x00000C0C
	internal unsafe static HRGN__* L_WinCreatePolyPolygonRgn(tagPOINT* pptl, int* pc, int cPoly, int iMode, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePolyPolygonRgn((void*)pptl, pc, cPoly, iMode, line, fileName);
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00001828 File Offset: 0x00000C28
	internal unsafe static HRGN__* L_WinCreateRectRgn(int x1, int y1, int x2, int y2, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRectRgn(x1, y1, x2, y2, line, fileName);
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00001844 File Offset: 0x00000C44
	internal unsafe static HRGN__* L_WinCreateRectRgnIndirect(tagRECT* lprect, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRectRgnIndirect((void*)lprect, line, fileName);
	}

	// Token: 0x0600008B RID: 139 RVA: 0x0000185C File Offset: 0x00000C5C
	internal unsafe static HRGN__* L_WinCreateRoundRectRgn(int x1, int y1, int x2, int y2, int w, int h, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRoundRectRgn(x1, y1, x2, y2, w, h, line, fileName);
	}

	// Token: 0x0600008C RID: 140 RVA: 0x0000187C File Offset: 0x00000C7C
	internal unsafe static HRGN__* L_WinExtCreateRegion(tagXFORM* lpx, uint nCount, _RGNDATA* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinExtCreateRegion((void*)lpx, nCount, (void*)lpData, line, fileName);
	}

	// Token: 0x0600008D RID: 141 RVA: 0x00001894 File Offset: 0x00000C94
	internal unsafe static HRGN__* L_WinPathToRegion(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinPathToRegion((void*)hdc, line, fileName);
	}

	// Token: 0x0600008E RID: 142 RVA: 0x000018AC File Offset: 0x00000CAC
	internal unsafe static int L_WinCloseHandle(void* hObject, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseHandle(hObject, line, fileName);
	}

	// Token: 0x0600008F RID: 143 RVA: 0x000018C4 File Offset: 0x00000CC4
	internal unsafe static HWND__* L_WinCreateWindowExA(uint dwExStyle, sbyte* lpClassName, sbyte* lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, HWND__* hWndParent, HMENU__* hMenu, HINSTANCE__* hInstance, void* lpParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateWindowExA(dwExStyle, lpClassName, lpWindowName, dwStyle, X, Y, nWidth, nHeight, (void*)hWndParent, (void*)hMenu, (void*)hInstance, lpParam, line, fileName);
	}

	// Token: 0x06000090 RID: 144 RVA: 0x000018F0 File Offset: 0x00000CF0
	internal unsafe static HWND__* L_WinCreateWindowExW(uint dwExStyle, char* lpClassName, char* lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, HWND__* hWndParent, HMENU__* hMenu, HINSTANCE__* hInstance, void* lpParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateWindowExW(dwExStyle, lpClassName, lpWindowName, dwStyle, X, Y, nWidth, nHeight, (void*)hWndParent, (void*)hMenu, (void*)hInstance, lpParam, line, fileName);
	}

	// Token: 0x06000091 RID: 145 RVA: 0x0000191C File Offset: 0x00000D1C
	internal unsafe static int L_WinDestroyWindow(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinDestroyWindow((void*)hWnd, line, fileName);
	}

	// Token: 0x06000092 RID: 146 RVA: 0x00001934 File Offset: 0x00000D34
	internal unsafe static HWND__* L_WinCreateDialogIndirectParamA(HINSTANCE__* hInstance, DLGTEMPLATE* lpTemplate, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogIndirectParamA((void*)hInstance, (void*)lpTemplate, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000093 RID: 147 RVA: 0x00001950 File Offset: 0x00000D50
	internal unsafe static HWND__* L_WinCreateDialogIndirectParamW(HINSTANCE__* hInstance, DLGTEMPLATE* lpTemplate, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogIndirectParamW((void*)hInstance, (void*)lpTemplate, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000094 RID: 148 RVA: 0x0000196C File Offset: 0x00000D6C
	internal unsafe static HWND__* L_WinCreateDialogParamA(HINSTANCE__* hInstance, sbyte* lpTemplateName, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogParamA((void*)hInstance, lpTemplateName, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000095 RID: 149 RVA: 0x00001988 File Offset: 0x00000D88
	internal unsafe static HWND__* L_WinCreateDialogParamW(HINSTANCE__* hInstance, char* lpTemplateName, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogParamW((void*)hInstance, lpTemplateName, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000096 RID: 150 RVA: 0x000019A4 File Offset: 0x00000DA4
	internal unsafe static void* L_WinCreateFileA(sbyte* lpFileName, uint dwDesiredAccess, uint dwShareMode, _SECURITY_ATTRIBUTES* lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, void* hTemplateFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileA(lpFileName, dwDesiredAccess, dwShareMode, (void*)lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile, line, fileName);
	}

	// Token: 0x06000097 RID: 151 RVA: 0x000019C4 File Offset: 0x00000DC4
	internal unsafe static void* L_WinCreateFileW(char* lpFileName, uint dwDesiredAccess, uint dwShareMode, _SECURITY_ATTRIBUTES* lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, void* hTemplateFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileW(lpFileName, dwDesiredAccess, dwShareMode, (void*)lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile, line, fileName);
	}

	// Token: 0x06000098 RID: 152 RVA: 0x000019E4 File Offset: 0x00000DE4
	internal unsafe static void* L_WinCreateFileMappingA(void* hFile, _SECURITY_ATTRIBUTES* lpFileMappingAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileMappingA(hFile, (void*)lpFileMappingAttributes, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, lpName, line, fileName);
	}

	// Token: 0x06000099 RID: 153 RVA: 0x00001A04 File Offset: 0x00000E04
	internal unsafe static void* L_WinCreateFileMappingW(void* hFile, _SECURITY_ATTRIBUTES* lpFileMappingAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileMappingW(hFile, (void*)lpFileMappingAttributes, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, lpName, line, fileName);
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00001A24 File Offset: 0x00000E24
	internal unsafe static HENHMETAFILE__* L_WinCloseEnhMetaFile(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseEnhMetaFile((void*)hdc, line, fileName);
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00001A3C File Offset: 0x00000E3C
	internal unsafe static HENHMETAFILE__* L_WinCopyEnhMetaFileA(HENHMETAFILE__* hEnh, sbyte* lpFileName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyEnhMetaFileA((void*)hEnh, lpFileName, line, fileName);
	}

	// Token: 0x0600009C RID: 156 RVA: 0x00001A54 File Offset: 0x00000E54
	internal unsafe static HENHMETAFILE__* L_WinCopyEnhMetaFileW(HENHMETAFILE__* hEnh, char* lpFileName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyEnhMetaFileW((void*)hEnh, lpFileName, line, fileName);
	}

	// Token: 0x0600009D RID: 157 RVA: 0x00001A6C File Offset: 0x00000E6C
	internal unsafe static HDC__* L_WinCreateEnhMetaFileA(HDC__* hdc, sbyte* lpFilename, tagRECT* lprc, sbyte* lpDesc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEnhMetaFileA((void*)hdc, lpFilename, (void*)lprc, lpDesc, line, fileName);
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00001A88 File Offset: 0x00000E88
	internal unsafe static HDC__* L_WinCreateEnhMetaFileW(HDC__* hdc, char* lpFilename, tagRECT* lprc, char* lpDesc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEnhMetaFileW((void*)hdc, lpFilename, (void*)lprc, lpDesc, line, fileName);
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00001AA4 File Offset: 0x00000EA4
	internal unsafe static int L_WinDeleteEnhMetaFile(HENHMETAFILE__* hmf, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteEnhMetaFile((void*)hmf, line, fileName);
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x00001ABC File Offset: 0x00000EBC
	internal unsafe static HENHMETAFILE__* L_WinGetEnhMetaFileA(sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetEnhMetaFileA(lpName, line, fileName);
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x00001AD4 File Offset: 0x00000ED4
	internal unsafe static HENHMETAFILE__* L_WinGetEnhMetaFileW(char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetEnhMetaFileW(lpName, line, fileName);
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x00001AEC File Offset: 0x00000EEC
	internal unsafe static HMETAFILE__* L_WinCloseMetaFile(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseMetaFile((void*)hdc, line, fileName);
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00001B04 File Offset: 0x00000F04
	internal unsafe static HMETAFILE__* L_WinCopyMetaFileA(HMETAFILE__* hmf, sbyte* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyMetaFileA((void*)hmf, pszFile, line, fileName);
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x00001B1C File Offset: 0x00000F1C
	internal unsafe static HMETAFILE__* L_WinCopyMetaFileW(HMETAFILE__* hmf, char* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyMetaFileW((void*)hmf, pszFile, line, fileName);
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00001B34 File Offset: 0x00000F34
	internal unsafe static HDC__* L_WinCreateMetaFileA(sbyte* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMetaFileA(pszFile, line, fileName);
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x00001B4C File Offset: 0x00000F4C
	internal unsafe static HDC__* L_WinCreateMetaFileW(char* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMetaFileW(pszFile, line, fileName);
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x00001B64 File Offset: 0x00000F64
	internal unsafe static int L_WinDeleteMetaFile(HMETAFILE__* hmf, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteMetaFile((void*)hmf, line, fileName);
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00001B7C File Offset: 0x00000F7C
	internal unsafe static HMETAFILE__* L_WinGetMetaFileA(sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetMetaFileA(lpName, line, fileName);
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x00001B94 File Offset: 0x00000F94
	internal unsafe static HMETAFILE__* L_WinGetMetaFileW(char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetMetaFileW(lpName, line, fileName);
	}

	// Token: 0x060000AA RID: 170 RVA: 0x00001BAC File Offset: 0x00000FAC
	internal unsafe static HMETAFILE__* L_WinSetMetaFileBitsEx(uint nSize, byte* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinSetMetaFileBitsEx(nSize, lpData, line, fileName);
	}

	// Token: 0x060000AB RID: 171 RVA: 0x00001BC4 File Offset: 0x00000FC4
	internal unsafe static HENHMETAFILE__* L_WinSetEnhMetaFileBits(uint cbBuffer, byte* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinSetEnhMetaFileBits(cbBuffer, lpData, line, fileName);
	}

	// Token: 0x060000AC RID: 172 RVA: 0x00001BDC File Offset: 0x00000FDC
	internal unsafe static void* L_WinCreateThread(_SECURITY_ATTRIBUTES* lpThreadAttributes, ulong dwStackSize, method lpStartAddress, void* lpParameter, uint dwCreationFlags, uint* lpThreadId, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateThread((void*)lpThreadAttributes, dwStackSize, lpStartAddress, lpParameter, dwCreationFlags, lpThreadId, line, fileName);
	}

	// Token: 0x060000AD RID: 173 RVA: 0x00001BFC File Offset: 0x00000FFC
	internal unsafe static void* L_WinCreateEventA(_SECURITY_ATTRIBUTES* lpEventAttributes, int bManualReset, int bInitialState, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEventA((void*)lpEventAttributes, bManualReset, bInitialState, lpName, line, fileName);
	}

	// Token: 0x060000AE RID: 174 RVA: 0x00001C18 File Offset: 0x00001018
	internal unsafe static void* L_WinCreateEventW(_SECURITY_ATTRIBUTES* lpEventAttributes, int bManualReset, int bInitialState, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEventW((void*)lpEventAttributes, bManualReset, bInitialState, lpName, line, fileName);
	}

	// Token: 0x060000AF RID: 175 RVA: 0x00001C34 File Offset: 0x00001034
	internal unsafe static void* L_WinCreateMutexA(_SECURITY_ATTRIBUTES* lpMutexAttributes, int bInitialOwner, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMutexA((void*)lpMutexAttributes, bInitialOwner, lpName, line, fileName);
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00001C4C File Offset: 0x0000104C
	internal unsafe static void* L_WinCreateMutexW(_SECURITY_ATTRIBUTES* lpMutexAttributes, int bInitialOwner, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMutexW((void*)lpMutexAttributes, bInitialOwner, lpName, line, fileName);
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x00001C64 File Offset: 0x00001064
	internal unsafe static int L_WinDuplicateHandle(void* hSourceProcessHandle, void* hSourceHandle, void* hTargetProcessHandle, void** lpTargetHandle, uint dwDesiredAccess, int bInheritHandle, uint dwOptions, int line, char* fileName)
	{
		return LtSystemExports.L_WinDuplicateHandle(hSourceProcessHandle, hSourceHandle, hTargetProcessHandle, lpTargetHandle, dwDesiredAccess, bInheritHandle, dwOptions, line, fileName);
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x00001C84 File Offset: 0x00001084
	internal unsafe static int L_LeadThreadCreateAndRun(_LEAD_THREAD_DATA* pData)
	{
		return LtSystemExports.L_LeadThreadCreateAndRun((void*)pData);
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x00001C98 File Offset: 0x00001098
	internal unsafe static _HEAPDESC* L_HeapInit(ulong uInitialHeapSize)
	{
		return LtKrnExports.L_HeapInit(uInitialHeapSize);
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x00001CAC File Offset: 0x000010AC
	internal unsafe static void L_HeapTerm(_HEAPDESC* pHeap)
	{
		LtKrnExports.L_HeapTerm((void*)pHeap);
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00001CC0 File Offset: 0x000010C0
	internal unsafe static void L_HeapFree(_HEAPDESC* pHeap, ulong uBlock)
	{
		LtKrnExports.L_HeapFree((void*)pHeap, uBlock);
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00001CD4 File Offset: 0x000010D4
	internal static uint L_CalcConvertSize(int nInWidth, int nInBitsPixel, int nOutWidth, int nOutBitsPixel)
	{
		return LtKrnExports.L_CalcConvertSize(nInWidth, nInBitsPixel, nOutWidth, nOutBitsPixel);
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00001CEC File Offset: 0x000010EC
	internal unsafe static int L_CompareBitmapToPalette(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CompareBitmapToPalette((void*)pBitmap, (void*)pPalette, uColors);
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00001D04 File Offset: 0x00001104
	internal unsafe static int L_CopyGrayParams(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, int bAllocCopyOfLUT)
	{
		return LtKrnExports.L_CopyGrayParams((void*)pDstBitmap, (void*)pSrcBitmap, bAllocCopyOfLUT);
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00001D1C File Offset: 0x0000111C
	internal unsafe static int L_CopyPlaybackParms(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc)
	{
		return LtKrnExports.L_CopyPlaybackParms((void*)pBitmapDst, (void*)pBitmapSrc);
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00001D30 File Offset: 0x00001130
	internal static int L_CosValue(int nAngle)
	{
		return LtKrnExports.L_CosValue(nAngle);
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00001D44 File Offset: 0x00001144
	internal unsafe static int L_CreateBitmapFixedPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateBitmapFixedPalette((void*)pBitmap);
	}

	// Token: 0x060000BC RID: 188 RVA: 0x00001D58 File Offset: 0x00001158
	internal unsafe static int L_CreateBitmapGrayPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateBitmapGrayPalette((void*)pBitmap);
	}

	// Token: 0x060000BD RID: 189 RVA: 0x00001D6C File Offset: 0x0000116C
	internal unsafe static tagRGBQUAD* L_CreateFixedPalette(uint uBitsPerPixel)
	{
		return LtKrnExports.L_CreateFixedPalette(uBitsPerPixel);
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00001D80 File Offset: 0x00001180
	internal unsafe static tagRGBQUAD* L_CreateGrayPalette(uint uBitsPerPixel)
	{
		return LtKrnExports.L_CreateGrayPalette(uBitsPerPixel);
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00001D94 File Offset: 0x00001194
	internal unsafe static void* L_CreatePalette(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreatePalette((void*)pPalette, uColors);
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00001DA8 File Offset: 0x000011A8
	internal unsafe static int L_SetBitmapNewPalette(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, int nColors)
	{
		return LtKrnExports.L_SetBitmapNewPalette((void*)pBitmap, (void*)pPalette, nColors);
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00001DC0 File Offset: 0x000011C0
	internal unsafe static tagRGBQUAD* L_CreateNewPalette(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreateNewPalette((void*)pPalette, uColors);
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00001DD4 File Offset: 0x000011D4
	internal unsafe static HPALETTE__* L_CreateSystemPalette()
	{
		return LtKrnExports.L_CreateSystemPalette();
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00001DE8 File Offset: 0x000011E8
	internal unsafe static uint L_GetNearestPaletteIndex(_BITMAPHANDLE* pBitmap, uint crColor)
	{
		return LtKrnExports.L_GetNearestPaletteIndex((void*)pBitmap, crColor);
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x00001DFC File Offset: 0x000011FC
	internal unsafe static int L_DupBitmapNewDim(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int nNewWidth, int nNewHeight, int nBitsPerPixel, uint ulFlags)
	{
		return LtKrnExports.L_DupBitmapNewDim((void*)pDstBitmap, (void*)pSrcBitmap, uStructSize, nNewWidth, nNewHeight, nBitsPerPixel, ulFlags);
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00001E18 File Offset: 0x00001218
	internal unsafe static void L_FilterIO(method* ppOpenFile, method* ppReadFile, method* ppWriteFile, method* ppSeekFile, method* ppCloseFile, void** ppOpenUserData, void** ppReadUserData, void** ppWriteUserData, void** ppSeekUserData, void** ppCloseUserData)
	{
		LtKrnExports.L_FilterIO((void**)ppOpenFile, (void**)ppReadFile, (void**)ppWriteFile, (void**)ppSeekFile, (void**)ppCloseFile, ppOpenUserData, ppReadUserData, ppWriteUserData, ppSeekUserData, ppCloseUserData);
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x00001E3C File Offset: 0x0000123C
	internal unsafe static void L_GetFilterIOData(void** ppOpenData, void** ppReadData, void** ppWriteData, void** ppSeekData, void** ppCloseData)
	{
		LtKrnExports.L_GetFilterIOData(ppOpenData, ppReadData, ppWriteData, ppSeekData, ppCloseData);
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00001E54 File Offset: 0x00001254
	internal unsafe static uint L_FindPaletteIndex(tagRGBQUAD* pPalette, uint uColors, uint uRed, uint uGreen, uint uBlue)
	{
		return LtKrnExports.L_FindPaletteIndex((void*)pPalette, uColors, uRed, uGreen, uBlue);
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x00001E6C File Offset: 0x0000126C
	internal unsafe static int L_FlipCompressedBuffer(ushort* pSrcBuffer, ushort* pDestBuffer, uint nLines)
	{
		return LtKrnExports.L_FlipCompressedBuffer(pSrcBuffer, pDestBuffer, nLines);
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x00001E84 File Offset: 0x00001284
	internal unsafe static int L_FreeDuplicateBitmap(_BITMAPHANDLE* pBitmap, uint ulFlags)
	{
		return LtKrnExports.L_FreeDuplicateBitmap((void*)pBitmap, ulFlags);
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00001E98 File Offset: 0x00001298
	internal unsafe static void L_FreeGrayParams(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_FreeGrayParams((void*)pBitmap);
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00001EAC File Offset: 0x000012AC
	internal unsafe static byte* L_Get1BitOnTable()
	{
		return LtKrnExports.L_Get1BitOnTable();
	}

	// Token: 0x060000CC RID: 204 RVA: 0x00001EC0 File Offset: 0x000012C0
	internal unsafe static int L_GetBitmapColorCountExt(_BITMAPHANDLE* pBitmap, uint* puCount, tagRGBQUAD* pColors)
	{
		return LtKrnExports.L_GetBitmapColorCountExt((void*)pBitmap, puCount, (void*)pColors);
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00001ED8 File Offset: 0x000012D8
	internal unsafe static int L_GetChangeViewPerspectiveParams(int nSrcViewPerspective, int nDstViewPerspective, int* pbSrcFlip, int* pnAngle)
	{
		return LtKrnExports.L_GetChangeViewPerspectiveParams(nSrcViewPerspective, nDstViewPerspective, pbSrcFlip, pnAngle);
	}

	// Token: 0x060000CE RID: 206 RVA: 0x00001EF0 File Offset: 0x000012F0
	internal unsafe static int L_ChangeRectViewPerspective(int nSrcViewPerspective, int nSrcWidth, int nSrcHeight, int nDestViewPerspective, void* lprc)
	{
		return LtKrnExports.L_ChangeRectViewPerspective(nSrcViewPerspective, nSrcWidth, nSrcHeight, nDestViewPerspective, lprc);
	}

	// Token: 0x060000CF RID: 207 RVA: 0x00001F08 File Offset: 0x00001308
	internal static int L_GetDefaultXResolution()
	{
		return LtKrnExports.L_GetDefaultXResolution();
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00001F1C File Offset: 0x0000131C
	internal static int L_GetDefaultYResolution()
	{
		return LtKrnExports.L_GetDefaultYResolution();
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00001F30 File Offset: 0x00001330
	internal unsafe static void L_GetGrayParams(int nSrcBits, int nDestBits, int nLowBit, int nHighBit, int* pValidBits, uint* pMask16, int* pShiftRight)
	{
		LtKrnExports.L_GetGrayParams(nSrcBits, nDestBits, nLowBit, nHighBit, pValidBits, pMask16, pShiftRight);
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00001F4C File Offset: 0x0000134C
	internal unsafe static uint L_GetPaletteEntries(HPALETTE__* hPalette, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetPaletteEntries((void*)hPalette, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00001F64 File Offset: 0x00001364
	internal unsafe static uint L_GetBitmapPaletteEntries(_BITMAPHANDLE* pBitmap, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetBitmapPaletteEntries((void*)pBitmap, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x00001F7C File Offset: 0x0000137C
	internal unsafe static uint L_GetPaletteSize(HPALETTE__* hPalette)
	{
		return LtKrnExports.L_GetPaletteSize((void*)hPalette);
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x00001F90 File Offset: 0x00001390
	internal unsafe static int L_GrowBitmapHeap(_BITMAPHANDLE* pBitmap, ulong uSize)
	{
		return LtKrnExports.L_GrowBitmapHeap((void*)pBitmap, uSize);
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x00001FA4 File Offset: 0x000013A4
	internal unsafe static void L_InitGrayParams(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_InitGrayParams((void*)pBitmap);
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x00001FB8 File Offset: 0x000013B8
	internal unsafe static int L_IntChangeBitmapViewPerspective(_BITMAPHANDLE* pDestBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int ViewPerspective, uint uFlags)
	{
		return LtKrnExports.L_IntChangeBitmapViewPerspective((void*)pDestBitmap, (void*)pSrcBitmap, uStructSize, ViewPerspective, uFlags);
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x00001FD0 File Offset: 0x000013D0
	internal unsafe static int L_IntFlipBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntFlipBitmap((void*)pBitmap);
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x00001FE4 File Offset: 0x000013E4
	internal unsafe static tagRGBQUAD* L_IntGetFixedPalette(int nBitsPerPixel)
	{
		return LtKrnExports.L_IntGetFixedPalette(nBitsPerPixel);
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00001FF8 File Offset: 0x000013F8
	internal unsafe static tagRGBQUAD* L_IntGetNetscapePalette()
	{
		return LtKrnExports.L_IntGetNetscapePalette();
	}

	// Token: 0x060000DB RID: 219 RVA: 0x0000200C File Offset: 0x0000140C
	internal unsafe static int L_IntReverseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntReverseBitmap((void*)pBitmap);
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00002020 File Offset: 0x00001420
	internal unsafe static int L_IntRotateBitmap(_BITMAPHANDLE* pBitmap, int nAngle, uint uFlags, uint crFill, int nStatusStart, int nStatusStop, float fxCenter, float fyCenter)
	{
		return LtKrnExports.L_IntRotateBitmap((void*)pBitmap, nAngle, uFlags, crFill, nStatusStart, nStatusStop, fxCenter, fyCenter);
	}

	// Token: 0x060000DD RID: 221 RVA: 0x00002040 File Offset: 0x00001440
	internal unsafe static int L_IntFlipBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntFlipBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00002054 File Offset: 0x00001454
	internal unsafe static int L_IntRotateBitmapViewPerspective(_BITMAPHANDLE* pBitmap, int degrees)
	{
		return LtKrnExports.L_IntRotateBitmapViewPerspective((void*)pBitmap, degrees);
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00002068 File Offset: 0x00001468
	internal unsafe static int L_IntReverseBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntReverseBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x0000207C File Offset: 0x0000147C
	internal unsafe static int L_MirrorLine(byte* pLine, uint Width, int BitsPerPixel)
	{
		return LtKrnExports.L_MirrorLine(pLine, Width, BitsPerPixel);
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x00002094 File Offset: 0x00001494
	internal unsafe static int L_MirrorFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtKrnExports.L_MirrorFromDIB((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x000020AC File Offset: 0x000014AC
	internal unsafe static int L_MirrorCompressedBuffer(ushort* pSrcBuffer, ushort* pDestBuffer, uint nLines)
	{
		return LtKrnExports.L_MirrorCompressedBuffer(pSrcBuffer, pDestBuffer, nLines);
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x000020C4 File Offset: 0x000014C4
	internal unsafe static int L_OsClose(L_HFILE__* hFile, void* pUserData)
	{
		return LtKrnExports.L_OsClose((void*)hFile, pUserData);
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x000020D8 File Offset: 0x000014D8
	internal unsafe static L_HFILE__* L_OsCreat(char* pFile, int nAttr)
	{
		return LtKrnExports.L_OsCreat(pFile, nAttr);
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x000020EC File Offset: 0x000014EC
	internal unsafe static int L_OsDelete(char* pFile)
	{
		return LtKrnExports.L_OsDelete(pFile);
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00002100 File Offset: 0x00001500
	internal unsafe static int L_OsSetFileSize(L_HFILE__* hFile, ulong uSize)
	{
		return LtKrnExports.L_OsSetFileSize((void*)hFile, uSize);
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00002114 File Offset: 0x00001514
	internal unsafe static int L_OsGetTempName(char* pName)
	{
		return LtKrnExports.L_OsGetTempName(pName);
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x00002128 File Offset: 0x00001528
	internal unsafe static L_HFILE__* L_OsOpen(char* pFile, int mode, int share, void* pUserData)
	{
		return LtKrnExports.L_OsOpen(pFile, mode, share, pUserData);
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00002140 File Offset: 0x00001540
	internal unsafe static uint L_OsRead(L_HFILE__* fd, byte* pBuffer, uint nSize, void* pUserData)
	{
		return LtKrnExports.L_OsRead((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EA RID: 234 RVA: 0x00002158 File Offset: 0x00001558
	internal unsafe static ulong L_OsReadBig(L_HFILE__* fd, byte* pBuffer, ulong nSize, void* pUserData)
	{
		return LtKrnExports.L_OsReadBig((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EB RID: 235 RVA: 0x00002170 File Offset: 0x00001570
	internal unsafe static long L_OsSeek(L_HFILE__* fd, long pos, int origin, void* pUserData)
	{
		return LtKrnExports.L_OsSeek((void*)fd, pos, origin, pUserData);
	}

	// Token: 0x060000EC RID: 236 RVA: 0x00002188 File Offset: 0x00001588
	internal unsafe static uint L_OsWrite(L_HFILE__* fd, byte* pBuffer, uint nSize, void* pUserData)
	{
		return LtKrnExports.L_OsWrite((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000ED RID: 237 RVA: 0x000021A0 File Offset: 0x000015A0
	internal unsafe static ulong L_OsWriteBig(L_HFILE__* fd, byte* pBuffer, ulong nSize, void* pUserData)
	{
		return LtKrnExports.L_OsWriteBig((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EE RID: 238 RVA: 0x000021B8 File Offset: 0x000015B8
	internal unsafe static int L_PutBitmapRowSegments(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, uint* pSegments, uint uSegmentCount, int fPreserveAlpha)
	{
		return LtKrnExports.L_PutBitmapRowSegments((void*)pBitmap, pBuffer, nRow, nCol, pSegments, uSegmentCount, fPreserveAlpha);
	}

	// Token: 0x060000EF RID: 239 RVA: 0x000021D4 File Offset: 0x000015D4
	internal unsafe static int L_RedirectedClose(L_HFILE__* fd)
	{
		return LtKrnExports.L_RedirectedClose((void*)fd);
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x000021E8 File Offset: 0x000015E8
	internal unsafe static L_HFILE__* L_RedirectedOpen(char* pFile, int mode, int share)
	{
		return LtKrnExports.L_RedirectedOpen(pFile, mode, share);
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x00002200 File Offset: 0x00001600
	internal unsafe static uint L_RedirectedRead(L_HFILE__* fd, byte* pBuffer, uint nSize)
	{
		return LtKrnExports.L_RedirectedRead((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x00002218 File Offset: 0x00001618
	internal unsafe static ulong L_RedirectedReadBig(L_HFILE__* fd, byte* pBuffer, ulong nSize)
	{
		return LtKrnExports.L_RedirectedReadBig((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00002230 File Offset: 0x00001630
	internal unsafe static long L_RedirectedSeek(L_HFILE__* fd, long pos, int origin)
	{
		return LtKrnExports.L_RedirectedSeek((void*)fd, pos, origin);
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x00002248 File Offset: 0x00001648
	internal unsafe static uint L_RedirectedWrite(L_HFILE__* fd, byte* pBuffer, uint nSize)
	{
		return LtKrnExports.L_RedirectedWrite((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x00002260 File Offset: 0x00001660
	internal unsafe static ulong L_RedirectedWriteBig(L_HFILE__* fd, byte* pBuffer, ulong nSize)
	{
		return LtKrnExports.L_RedirectedWriteBig((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x00002278 File Offset: 0x00001678
	internal unsafe static int L_CopyFile(char* pExistingFile, char* pNewFile, int bFailIfExists)
	{
		return LtKrnExports.L_CopyFile(pExistingFile, pNewFile, bFailIfExists);
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x00002290 File Offset: 0x00001690
	internal static int L_OsGetLastError(int nDefaultError)
	{
		return LtKrnExports.L_OsGetLastError(nDefaultError);
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x000022A4 File Offset: 0x000016A4
	internal unsafe static int L_ResampleBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_ResampleBitmap((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x000022BC File Offset: 0x000016BC
	internal unsafe static int L_ResampleBitmapInt(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pNewBitmap, uint uStructSize)
	{
		return LtKrnExports.L_ResampleBitmapInt((void*)pBitmap, (void*)pNewBitmap, uStructSize);
	}

	// Token: 0x060000FA RID: 250 RVA: 0x000022D4 File Offset: 0x000016D4
	internal unsafe static int L_BicubicResampleBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_BicubicResampleBitmap((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060000FB RID: 251 RVA: 0x000022EC File Offset: 0x000016EC
	internal unsafe static int L_BicubicResampleBitmapInt(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pNewBitmap, uint uStructSize)
	{
		return LtKrnExports.L_BicubicResampleBitmapInt((void*)pBitmap, (void*)pNewBitmap, uStructSize);
	}

	// Token: 0x060000FC RID: 252 RVA: 0x00002304 File Offset: 0x00001704
	internal unsafe static int L_RotateBuffer90(byte* pSrcBuffer, byte* pDstBuffer, int fClockwise, uint uWidth, uint uHeight, uint uBitsPerPixel)
	{
		return LtKrnExports.L_RotateBuffer90(pSrcBuffer, pDstBuffer, fClockwise, uWidth, uHeight, uBitsPerPixel);
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00002320 File Offset: 0x00001720
	internal unsafe static int L_RotateBuffer180(byte* pSrcBuffer, byte* pDstBuffer, uint uWidth, uint uHeight, uint uBitsPerPixel)
	{
		return LtKrnExports.L_RotateBuffer180(pSrcBuffer, pDstBuffer, uWidth, uHeight, uBitsPerPixel);
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00002338 File Offset: 0x00001738
	internal unsafe static int L_TrimBitmapHeap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_TrimBitmapHeap((void*)pBitmap);
	}

	// Token: 0x060000FF RID: 255 RVA: 0x0000234C File Offset: 0x0000174C
	internal static int L_SetDefaultXResolution(int nXResolution)
	{
		return LtKrnExports.L_SetDefaultXResolution(nXResolution);
	}

	// Token: 0x06000100 RID: 256 RVA: 0x00002360 File Offset: 0x00001760
	internal static int L_SetDefaultYResolution(int nYResolution)
	{
		return LtKrnExports.L_SetDefaultYResolution(nYResolution);
	}

	// Token: 0x06000101 RID: 257 RVA: 0x00002374 File Offset: 0x00001774
	internal unsafe static uint L_SetPaletteEntries(HPALETTE__* hPalette, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_SetPaletteEntries((void*)hPalette, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x06000102 RID: 258 RVA: 0x0000238C File Offset: 0x0000178C
	internal static int L_SinValue(int nAngle)
	{
		return LtKrnExports.L_SinValue(nAngle);
	}

	// Token: 0x06000103 RID: 259 RVA: 0x000023A0 File Offset: 0x000017A0
	internal static uint L_SQRT(uint ulValue)
	{
		return LtKrnExports.L_SQRT(ulValue);
	}

	// Token: 0x06000104 RID: 260 RVA: 0x000023B4 File Offset: 0x000017B4
	internal unsafe static int L_StartDitheringExt(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors, int nBitsPerPixel, uint* pMatchTable)
	{
		return LtKrnExports.L_StartDitheringExt((void*)pBitmap, (void*)pPalette, uColors, nBitsPerPixel, pMatchTable);
	}

	// Token: 0x06000105 RID: 261 RVA: 0x000023CC File Offset: 0x000017CC
	internal unsafe static void L_ReverseGetResizedScanLine(int BitsPerPixel, uint uOutBytes, int x0, int xS, int xr0, int xrS, byte* pSrc, byte* pDest, int nDestPixelsNeeded, int nDestWidth, int fxEnlarge)
	{
		LtKrnExports.L_ReverseGetResizedScanLine(BitsPerPixel, uOutBytes, x0, xS, xr0, xrS, pSrc, pDest, nDestPixelsNeeded, nDestWidth, fxEnlarge);
	}

	// Token: 0x06000106 RID: 262 RVA: 0x000023F0 File Offset: 0x000017F0
	internal unsafe static void L_GetResizedScanLine(int BitsPerPixel, uint uOutBytes, int x0, int xS, int xr0, int xrS, byte* pIn, byte* pDest, int nDestPixelsNeeded, int nDestWidth, int fxEnlarge)
	{
		LtKrnExports.L_GetResizedScanLine(BitsPerPixel, uOutBytes, x0, xS, xr0, xrS, pIn, pDest, nDestPixelsNeeded, nDestWidth, fxEnlarge);
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00002414 File Offset: 0x00001814
	internal unsafe static int L_IsGrayScalePalette(tagRGBQUAD* pPalette, uint nColors)
	{
		return LtKrnExports.L_IsGrayScalePalette((void*)pPalette, nColors);
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00002428 File Offset: 0x00001828
	internal unsafe static int L_RotateBitmap90(_BITMAPHANDLE* pBitmap, int fClockwise, int nStatusStart, int nStatusStop)
	{
		return LtKrnExports.L_RotateBitmap90((void*)pBitmap, fClockwise, nStatusStart, nStatusStop);
	}

	// Token: 0x06000109 RID: 265 RVA: 0x00002440 File Offset: 0x00001840
	internal static uint L_GetDefaultDithering()
	{
		return LtKrnExports.L_GetDefaultDithering();
	}

	// Token: 0x0600010A RID: 266 RVA: 0x00002454 File Offset: 0x00001854
	internal unsafe static int L_StartRedirectToBuffer(void** ppHandle, L_HFILE__** phFile, uint uFlags, byte* pBuffer, ulong dwBufferSize)
	{
		return LtKrnExports.L_StartRedirectToBuffer(ppHandle, (void**)phFile, uFlags, pBuffer, dwBufferSize);
	}

	// Token: 0x0600010B RID: 267 RVA: 0x0000246C File Offset: 0x0000186C
	internal unsafe static int L_StopRedirectToBuffer(void* pvData, byte** ppBuffer, ulong* pBufferSize)
	{
		return LtKrnExports.L_StopRedirectToBuffer(pvData, ppBuffer, pBufferSize);
	}

	// Token: 0x0600010C RID: 268 RVA: 0x00002484 File Offset: 0x00001884
	internal unsafe static int L_UpdateBitmapSize(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_UpdateBitmapSize((void*)pBitmap);
	}

	// Token: 0x0600010D RID: 269 RVA: 0x00002498 File Offset: 0x00001898
	internal unsafe static int L_CreateBitmapListOptPal(HBITMAPLIST__* hList, tagRGBQUAD* pPalette, uint* puColors, uint** ppMatchTable, int* pbGenerated)
	{
		return LtKrnExports.L_CreateBitmapListOptPal((void*)hList, (void*)pPalette, puColors, ppMatchTable, pbGenerated);
	}

	// Token: 0x0600010E RID: 270 RVA: 0x000024B0 File Offset: 0x000018B0
	internal static uint L_TlsAlloc()
	{
		return LtKrnExports.L_TlsAlloc();
	}

	// Token: 0x0600010F RID: 271 RVA: 0x000024C4 File Offset: 0x000018C4
	internal unsafe static int L_TlsSetValue(uint dwIndex, void* pValue)
	{
		return LtKrnExports.L_TlsSetValue(dwIndex, pValue);
	}

	// Token: 0x06000110 RID: 272 RVA: 0x000024D8 File Offset: 0x000018D8
	internal unsafe static void* L_TlsGetValue(uint dwIndex)
	{
		return LtKrnExports.L_TlsGetValue(dwIndex);
	}

	// Token: 0x06000111 RID: 273 RVA: 0x000024EC File Offset: 0x000018EC
	internal static int L_TlsFree(uint dwIndex)
	{
		return LtKrnExports.L_TlsFree(dwIndex);
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00002500 File Offset: 0x00001900
	internal unsafe static int L_DeleteLeadRgn(void* pRgn)
	{
		return LtKrnExports.L_DeleteLeadRgn(pRgn);
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00002514 File Offset: 0x00001914
	internal unsafe static int L_KrnSizeBitmapRgn(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_KrnSizeBitmapRgn((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x06000114 RID: 276 RVA: 0x0000252C File Offset: 0x0000192C
	internal unsafe static int L_GetDisDispatch(void* pDispatchPtr)
	{
		return LtKrnExports.L_GetDisDispatch(pDispatchPtr);
	}

	// Token: 0x06000115 RID: 277 RVA: 0x00002540 File Offset: 0x00001940
	internal unsafe static int L_SetDisDispatch(void* pDispatchPtr)
	{
		return LtKrnExports.L_SetDisDispatch(pDispatchPtr);
	}

	// Token: 0x06000116 RID: 278 RVA: 0x00002554 File Offset: 0x00001954
	internal static void L_ResetDisDispatch()
	{
		LtKrnExports.L_ResetDisDispatch();
	}

	// Token: 0x06000117 RID: 279 RVA: 0x00002568 File Offset: 0x00001968
	internal unsafe static void L_SetRowAlphaValues(int nBitsPerPixel, byte* pRow, uint uBytesPerLine, ushort uAlpha)
	{
		LtKrnExports.L_SetRowAlphaValues(nBitsPerPixel, pRow, uBytesPerLine, uAlpha);
	}

	// Token: 0x06000118 RID: 280 RVA: 0x00002580 File Offset: 0x00001980
	internal unsafe static void L_ConvertToPremultipliedAlpha(int nBitsPerPixel, byte* pRow, uint uBytesPerLine)
	{
		LtKrnExports.L_ConvertToPremultipliedAlpha(nBitsPerPixel, pRow, uBytesPerLine);
	}

	// Token: 0x06000119 RID: 281 RVA: 0x00002598 File Offset: 0x00001998
	internal unsafe static void L_ConvertFromPremultipliedAlpha(int nBitsPerPixel, byte* pRow, uint uBytesPerLine)
	{
		LtKrnExports.L_ConvertFromPremultipliedAlpha(nBitsPerPixel, pRow, uBytesPerLine);
	}

	// Token: 0x0600011A RID: 282 RVA: 0x000025B0 File Offset: 0x000019B0
	internal unsafe static int L_AccessBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_AccessBitmap((void*)pBitmap);
	}

	// Token: 0x0600011B RID: 283 RVA: 0x000025C4 File Offset: 0x000019C4
	internal unsafe static int L_AllocateBitmap(_BITMAPHANDLE* pBitmap, uint uMemory)
	{
		return LtKrnExports.L_AllocateBitmap((void*)pBitmap, uMemory);
	}

	// Token: 0x0600011C RID: 284 RVA: 0x000025D8 File Offset: 0x000019D8
	internal unsafe static int L_ChangeBitmapHeight(_BITMAPHANDLE* pBitmap, int nHeight)
	{
		return LtKrnExports.L_ChangeBitmapHeight((void*)pBitmap, nHeight);
	}

	// Token: 0x0600011D RID: 285 RVA: 0x000025EC File Offset: 0x000019EC
	internal unsafe static int L_ChangeBitmapViewPerspective(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int ViewPerspective)
	{
		return LtKrnExports.L_ChangeBitmapViewPerspective((void*)pDstBitmap, (void*)pSrcBitmap, uStructSize, ViewPerspective);
	}

	// Token: 0x0600011E RID: 286 RVA: 0x00002604 File Offset: 0x00001A04
	internal unsafe static int L_ChangeFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtKrnExports.L_ChangeFromDIB((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x0600011F RID: 287 RVA: 0x0000261C File Offset: 0x00001A1C
	internal unsafe static void* L_ChangeToDIB(_BITMAPHANDLE* pBitmap, uint uType)
	{
		return LtKrnExports.L_ChangeToDIB((void*)pBitmap, uType);
	}

	// Token: 0x06000120 RID: 288 RVA: 0x00002630 File Offset: 0x00001A30
	internal unsafe static int L_ClearBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ClearBitmap((void*)pBitmap);
	}

	// Token: 0x06000121 RID: 289 RVA: 0x00002644 File Offset: 0x00001A44
	internal unsafe static int L_ClearNegativePixels(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ClearNegativePixels((void*)pBitmap);
	}

	// Token: 0x06000122 RID: 290 RVA: 0x00002658 File Offset: 0x00001A58
	internal unsafe static int L_ColorResBitmap(_BITMAPHANDLE* pBitmapSrc, _BITMAPHANDLE* pBitmapDst, uint uStructSize, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors, method pfnCallback, void* pUserData)
	{
		return LtKrnExports.L_ColorResBitmap((void*)pBitmapSrc, (void*)pBitmapDst, uStructSize, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors, pfnCallback, pUserData);
	}

	// Token: 0x06000123 RID: 291 RVA: 0x0000267C File Offset: 0x00001A7C
	internal unsafe static int L_ColorResBitmapList(HBITMAPLIST__* hList, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors)
	{
		return LtKrnExports.L_ColorResBitmapList((void*)hList, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors);
	}

	// Token: 0x06000124 RID: 292 RVA: 0x00002698 File Offset: 0x00001A98
	internal unsafe static int L_ColorResBitmapListExt(HBITMAPLIST__* hList, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors, method pfnCallback, void* pUserData)
	{
		return LtKrnExports.L_ColorResBitmapListExt((void*)hList, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors, pfnCallback, pUserData);
	}

	// Token: 0x06000125 RID: 293 RVA: 0x000026B8 File Offset: 0x00001AB8
	internal unsafe static int L_CompressRow(ushort* pRunBuffer, byte* pBuffer, int nCol, int nWidth)
	{
		return LtKrnExports.L_CompressRow(pRunBuffer, pBuffer, nCol, nWidth);
	}

	// Token: 0x06000126 RID: 294 RVA: 0x000026D0 File Offset: 0x00001AD0
	internal unsafe static int L_CompressRows(ushort* pRunBuffer, byte* pBuffer, uint nWidth, uint nRows)
	{
		return LtKrnExports.L_CompressRows(pRunBuffer, pBuffer, nWidth, nRows);
	}

	// Token: 0x06000127 RID: 295 RVA: 0x000026E8 File Offset: 0x00001AE8
	internal unsafe static int L_ConvertBuffer(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst)
	{
		return LtKrnExports.L_ConvertBuffer(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, (void*)pPaletteSrc, (void*)pPaletteDst);
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00002708 File Offset: 0x00001B08
	internal unsafe static int L_ConvertBufferExt(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, uint uFlags, int uLowBit, int uHighBit)
	{
		return LtKrnExports.L_ConvertBufferExt(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, (void*)pPaletteSrc, (void*)pPaletteDst, uFlags, uLowBit, uHighBit);
	}

	// Token: 0x06000129 RID: 297 RVA: 0x0000272C File Offset: 0x00001B2C
	internal unsafe static int L_ConvertBufferExt2(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, tagL_RGBQUAD16* pPaletteSrc16, tagL_RGBQUAD16* pPaletteDst16, uint uFlags, int uLowBit, int uHighBit)
	{
		return LtKrnExports.L_ConvertBufferExt2(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, pPaletteSrc, pPaletteDst, pPaletteSrc16, pPaletteDst16, uFlags, uLowBit, uHighBit);
	}

	// Token: 0x0600012A RID: 298 RVA: 0x00002754 File Offset: 0x00001B54
	internal unsafe static int L_ConvertBufferExt3(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, tagL_RGBQUAD16* pPaletteSrc16, tagL_RGBQUAD16* pPaletteDst16, uint uFlags, int uLowBit, int uHighBit, uint crTransparency)
	{
		return LtKrnExports.L_ConvertBufferExt3(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, pPaletteSrc, pPaletteDst, pPaletteSrc16, pPaletteDst16, uFlags, uLowBit, uHighBit, crTransparency);
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00002780 File Offset: 0x00001B80
	internal unsafe static int L_ConvertFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, tagBITMAPINFO* pInfo, byte* pBits)
	{
		return LtKrnExports.L_ConvertFromDIB((void*)pBitmap, uStructSize, (void*)pInfo, pBits);
	}

	// Token: 0x0600012C RID: 300 RVA: 0x00002798 File Offset: 0x00001B98
	internal unsafe static void* L_ConvertToDIB(_BITMAPHANDLE* pBitmap, uint uType)
	{
		return LtKrnExports.L_ConvertToDIB((void*)pBitmap, uType);
	}

	// Token: 0x0600012D RID: 301 RVA: 0x000027AC File Offset: 0x00001BAC
	internal unsafe static int L_CopyBitmap(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize)
	{
		return LtKrnExports.L_CopyBitmap((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize);
	}

	// Token: 0x0600012E RID: 302 RVA: 0x000027C4 File Offset: 0x00001BC4
	internal unsafe static int L_CopyBitmap2(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, uint uMemory)
	{
		return LtKrnExports.L_CopyBitmap2((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, uMemory);
	}

	// Token: 0x0600012F RID: 303 RVA: 0x000027DC File Offset: 0x00001BDC
	internal unsafe static int L_CopyBitmapData(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc)
	{
		return LtKrnExports.L_CopyBitmapData((void*)pBitmapDst, (void*)pBitmapSrc);
	}

	// Token: 0x06000130 RID: 304 RVA: 0x000027F0 File Offset: 0x00001BF0
	internal unsafe static int L_CopyBitmapHandle(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize)
	{
		return LtKrnExports.L_CopyBitmapHandle((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize);
	}

	// Token: 0x06000131 RID: 305 RVA: 0x00002808 File Offset: 0x00001C08
	internal unsafe static int L_CopyBitmapListItems(HBITMAPLIST__** phList, HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_CopyBitmapListItems((void**)phList, (void*)hList, uIndex, uCount);
	}

	// Token: 0x06000132 RID: 306 RVA: 0x00002820 File Offset: 0x00001C20
	internal unsafe static int L_CopyBitmapRect(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight)
	{
		return LtKrnExports.L_CopyBitmapRect((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, nCol, nRow, uWidth, uHeight);
	}

	// Token: 0x06000133 RID: 307 RVA: 0x0000283C File Offset: 0x00001C3C
	internal unsafe static int L_CopyBitmapRect2(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight, uint uMemory)
	{
		return LtKrnExports.L_CopyBitmapRect2((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, nCol, nRow, uWidth, uHeight, uMemory);
	}

	// Token: 0x06000134 RID: 308 RVA: 0x0000285C File Offset: 0x00001C5C
	internal unsafe static int L_CreateBitmap(_BITMAPHANDLE* pBitmap, uint uStructSize, uint uMemory, uint uWidth, uint uHeight, uint uBitsPerPixel, uint uOrder, tagRGBQUAD* pPalette, uint uViewPerspective, byte* pData, ulong dwSize)
	{
		return LtKrnExports.L_CreateBitmap((void*)pBitmap, uStructSize, uMemory, uWidth, uHeight, uBitsPerPixel, uOrder, (void*)pPalette, uViewPerspective, pData, dwSize);
	}

	// Token: 0x06000135 RID: 309 RVA: 0x00002880 File Offset: 0x00001C80
	internal unsafe static int L_VersionInfo(_VERSIONINFO* pVersionInfo, uint uStructSize)
	{
		return LtKrnExports.L_VersionInfo(pVersionInfo, uStructSize);
	}

	// Token: 0x06000136 RID: 310 RVA: 0x00002894 File Offset: 0x00001C94
	internal unsafe static int L_CreateBitmapList(HBITMAPLIST__** phList)
	{
		return LtKrnExports.L_CreateBitmapList((void**)phList);
	}

	// Token: 0x06000137 RID: 311 RVA: 0x000028A8 File Offset: 0x00001CA8
	internal unsafe static uint* L_CreateUserMatchTable(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreateUserMatchTable((void*)pPalette, uColors);
	}

	// Token: 0x06000138 RID: 312 RVA: 0x000028BC File Offset: 0x00001CBC
	internal static int L_DefaultDithering(uint uMethod)
	{
		return LtKrnExports.L_DefaultDithering(uMethod);
	}

	// Token: 0x06000139 RID: 313 RVA: 0x000028D0 File Offset: 0x00001CD0
	internal unsafe static int L_DeleteBitmapListItems(HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_DeleteBitmapListItems((void*)hList, uIndex, uCount);
	}

	// Token: 0x0600013A RID: 314 RVA: 0x000028E8 File Offset: 0x00001CE8
	internal unsafe static int L_DestroyBitmapList(HBITMAPLIST__* hList)
	{
		return LtKrnExports.L_DestroyBitmapList((void*)hList);
	}

	// Token: 0x0600013B RID: 315 RVA: 0x000028FC File Offset: 0x00001CFC
	internal unsafe static int L_DitherLine(_BITMAPHANDLE* pBitmap, byte* pBufferSrc, byte* pBufferDst)
	{
		return LtKrnExports.L_DitherLine((void*)pBitmap, pBufferSrc, pBufferDst);
	}

	// Token: 0x0600013C RID: 316 RVA: 0x00002914 File Offset: 0x00001D14
	internal unsafe static int L_CopyBitmapPalette(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap)
	{
		return LtKrnExports.L_CopyBitmapPalette((void*)pDstBitmap, (void*)pSrcBitmap);
	}

	// Token: 0x0600013D RID: 317 RVA: 0x00002928 File Offset: 0x00001D28
	internal unsafe static HPALETTE__* L_DupBitmapPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_DupBitmapPalette((void*)pBitmap);
	}

	// Token: 0x0600013E RID: 318 RVA: 0x0000293C File Offset: 0x00001D3C
	internal unsafe static HPALETTE__* L_DupPalette(HPALETTE__* hPalette)
	{
		return LtKrnExports.L_DupPalette((void*)hPalette);
	}

	// Token: 0x0600013F RID: 319 RVA: 0x00002950 File Offset: 0x00001D50
	internal unsafe static int L_ExpandRow(ushort* pRunBuffer, byte* pBuffer, uint nCol, int nWidth)
	{
		return LtKrnExports.L_ExpandRow(pRunBuffer, pBuffer, nCol, nWidth);
	}

	// Token: 0x06000140 RID: 320 RVA: 0x00002968 File Offset: 0x00001D68
	internal unsafe static int L_ExpandRows(ushort* pRun, byte* pBuffer, uint nWidth, uint nRows)
	{
		return LtKrnExports.L_ExpandRows(pRun, pBuffer, nWidth, nRows);
	}

	// Token: 0x06000141 RID: 321 RVA: 0x00002980 File Offset: 0x00001D80
	internal unsafe static int L_FillBitmap(_BITMAPHANDLE* pBitmap, uint crFill)
	{
		return LtKrnExports.L_FillBitmap((void*)pBitmap, crFill);
	}

	// Token: 0x06000142 RID: 322 RVA: 0x00002994 File Offset: 0x00001D94
	internal unsafe static int L_FillBitmap2(_BITMAPHANDLE* pBitmap, uint crFill, byte bAlpha)
	{
		return LtKrnExports.L_FillBitmap2((void*)pBitmap, crFill, bAlpha);
	}

	// Token: 0x06000143 RID: 323 RVA: 0x000029AC File Offset: 0x00001DAC
	internal unsafe static int L_FlipBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_FlipBitmap((void*)pBitmap);
	}

	// Token: 0x06000144 RID: 324 RVA: 0x000029C0 File Offset: 0x00001DC0
	internal unsafe static void L_FreeBitmap(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_FreeBitmap((void*)pBitmap);
	}

	// Token: 0x06000145 RID: 325 RVA: 0x000029D4 File Offset: 0x00001DD4
	internal unsafe static int L_FreeUserMatchTable(uint* pTable)
	{
		return LtKrnExports.L_FreeUserMatchTable(pTable);
	}

	// Token: 0x06000146 RID: 326 RVA: 0x000029E8 File Offset: 0x00001DE8
	internal unsafe static int L_GetBitmapColors(_BITMAPHANDLE* pBitmap, int nIndex, int nCount, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetBitmapColors((void*)pBitmap, nIndex, nCount, (void*)pPalette);
	}

	// Token: 0x06000147 RID: 327 RVA: 0x00002A00 File Offset: 0x00001E00
	internal unsafe static int L_GetBitmapListCount(HBITMAPLIST__* hList, uint* puCount)
	{
		return LtKrnExports.L_GetBitmapListCount((void*)hList, puCount);
	}

	// Token: 0x06000148 RID: 328 RVA: 0x00002A14 File Offset: 0x00001E14
	internal unsafe static int L_GetBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap, uint uStructSize)
	{
		return LtKrnExports.L_GetBitmapListItem((void*)hList, uIndex, (void*)pBitmap, uStructSize);
	}

	// Token: 0x06000149 RID: 329 RVA: 0x00002A2C File Offset: 0x00001E2C
	internal unsafe static long L_GetBitmapRow(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, ulong uBytes)
	{
		return LtKrnExports.L_GetBitmapRow((void*)pBitmap, pBuffer, nRow, uBytes);
	}

	// Token: 0x0600014A RID: 330 RVA: 0x00002A44 File Offset: 0x00001E44
	internal unsafe static long L_GetBitmapRowCol(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetBitmapRowCol((void*)pBitmap, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x0600014B RID: 331 RVA: 0x00002A5C File Offset: 0x00001E5C
	internal unsafe static long L_GetBitmapRowColCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, int nRow, int nCol, ulong uWidth)
	{
		return LtKrnExports.L_GetBitmapRowColCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nCol, uWidth);
	}

	// Token: 0x0600014C RID: 332 RVA: 0x00002A78 File Offset: 0x00001E78
	internal unsafe static int L_GetBitmapRowCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, uint nRow, uint nLines)
	{
		return LtKrnExports.L_GetBitmapRowCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nLines);
	}

	// Token: 0x0600014D RID: 333 RVA: 0x00002A90 File Offset: 0x00001E90
	internal unsafe static int L_GetFixedPalette(tagRGBQUAD* pPalette, int nBitsPerPixel)
	{
		return LtKrnExports.L_GetFixedPalette((void*)pPalette, nBitsPerPixel);
	}

	// Token: 0x0600014E RID: 334 RVA: 0x00002AA4 File Offset: 0x00001EA4
	internal unsafe static uint L_GetPixelColor(_BITMAPHANDLE* pBitmap, int nRow, int nCol)
	{
		return LtKrnExports.L_GetPixelColor((void*)pBitmap, nRow, nCol);
	}

	// Token: 0x0600014F RID: 335 RVA: 0x00002ABC File Offset: 0x00001EBC
	internal unsafe static method L_GetStatusCallBack(void** ppUserData)
	{
		return LtKrnExports.L_GetStatusCallBack(ppUserData);
	}

	// Token: 0x06000150 RID: 336 RVA: 0x00002AD0 File Offset: 0x00001ED0
	internal unsafe static void L_SetStatusCallBack(method pfnCallback, void* pUserData, method* pfnOldCallback, void** ppOldUserData)
	{
		LtKrnExports.L_SetStatusCallBack(pfnCallback, pUserData, pfnOldCallback, ppOldUserData);
	}

	// Token: 0x06000151 RID: 337 RVA: 0x00002AE8 File Offset: 0x00001EE8
	internal unsafe static void L_SetAllocateBitmapCallback(method pfnCallback, void* pUserData, method* pfnOldCallback, void** ppOldUserData)
	{
		LtKrnExports.L_SetAllocateBitmapCallback(pfnCallback, pUserData, pfnOldCallback, ppOldUserData);
	}

	// Token: 0x06000152 RID: 338 RVA: 0x00002B00 File Offset: 0x00001F00
	internal unsafe static method L_GetCopyStatusCallBack(void** ppUserData)
	{
		return LtKrnExports.L_GetCopyStatusCallBack(ppUserData);
	}

	// Token: 0x06000153 RID: 339 RVA: 0x00002B14 File Offset: 0x00001F14
	internal unsafe static void L_SetCopyStatusCallBack(method pfnCallback, void* pUserData, method* pOldFunction, void** ppUserData)
	{
		LtKrnExports.L_SetCopyStatusCallBack(pfnCallback, pUserData, pOldFunction, ppUserData);
	}

	// Token: 0x06000154 RID: 340 RVA: 0x00002B2C File Offset: 0x00001F2C
	internal unsafe static void L_Gray32To16(int nWidth, uint* pInPixel, ushort* pOutPixel, uint uMask16, int nShiftRight, long nMinVal, long nMaxVal)
	{
		LtKrnExports.L_Gray32To16(nWidth, pInPixel, pOutPixel, uMask16, nShiftRight, nMinVal, nMaxVal);
	}

	// Token: 0x06000155 RID: 341 RVA: 0x00002B48 File Offset: 0x00001F48
	internal unsafe static void L_Gray32To8(int nWidth, uint* pInPixel, byte* pOutPixel, uint uMask16, int nShiftRight, long nMinVal, long nMaxVal)
	{
		LtKrnExports.L_Gray32To8(nWidth, pInPixel, pOutPixel, uMask16, nShiftRight, nMinVal, nMaxVal);
	}

	// Token: 0x06000156 RID: 342 RVA: 0x00002B64 File Offset: 0x00001F64
	internal unsafe static int L_GrayScaleBitmap(_BITMAPHANDLE* pBitmap, int nBitsPerPixel)
	{
		return LtKrnExports.L_GrayScaleBitmap((void*)pBitmap, nBitsPerPixel);
	}

	// Token: 0x06000157 RID: 343 RVA: 0x00002B78 File Offset: 0x00001F78
	internal unsafe static int L_InitBitmap(_BITMAPHANDLE* pBitmap, uint uStructSize, int nWidth, int nHeight, int nBitsPerPixel)
	{
		return LtKrnExports.L_InitBitmap((void*)pBitmap, uStructSize, nWidth, nHeight, nBitsPerPixel);
	}

	// Token: 0x06000158 RID: 344 RVA: 0x00002B90 File Offset: 0x00001F90
	internal unsafe static int L_InsertBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_InsertBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000159 RID: 345 RVA: 0x00002BA8 File Offset: 0x00001FA8
	internal unsafe static int L_IsGrayScaleBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IsGrayScaleBitmap((void*)pBitmap);
	}

	// Token: 0x0600015A RID: 346 RVA: 0x00002BBC File Offset: 0x00001FBC
	internal static int L_IsSupportLocked(uint uType)
	{
		return LtKrnExports.L_IsSupportLocked(uType);
	}

	// Token: 0x0600015B RID: 347 RVA: 0x00002BD0 File Offset: 0x00001FD0
	internal unsafe static int L_PointFromBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, int* px, int* py)
	{
		return LtKrnExports.L_PointFromBitmap((void*)pBitmap, ViewPerspective, px, py);
	}

	// Token: 0x0600015C RID: 348 RVA: 0x00002BE8 File Offset: 0x00001FE8
	internal unsafe static int L_PointToBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, int* px, int* py)
	{
		return LtKrnExports.L_PointToBitmap((void*)pBitmap, ViewPerspective, px, py);
	}

	// Token: 0x0600015D RID: 349 RVA: 0x00002C00 File Offset: 0x00002000
	internal unsafe static int L_PutBitmapColors(_BITMAPHANDLE* pBitmap, int nIndex, int nCount, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_PutBitmapColors((void*)pBitmap, nIndex, nCount, (void*)pPalette);
	}

	// Token: 0x0600015E RID: 350 RVA: 0x00002C18 File Offset: 0x00002018
	internal unsafe static long L_PutBitmapRow(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, ulong uBytes)
	{
		return LtKrnExports.L_PutBitmapRow((void*)pBitmap, pBuffer, nRow, uBytes);
	}

	// Token: 0x0600015F RID: 351 RVA: 0x00002C30 File Offset: 0x00002030
	internal unsafe static long L_PutBitmapRowCol(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_PutBitmapRowCol((void*)pBitmap, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x06000160 RID: 352 RVA: 0x00002C48 File Offset: 0x00002048
	internal unsafe static long L_PutBitmapRowColCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, int nRow, int nCol, uint uWidth)
	{
		return LtKrnExports.L_PutBitmapRowColCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nCol, uWidth);
	}

	// Token: 0x06000161 RID: 353 RVA: 0x00002C64 File Offset: 0x00002064
	internal unsafe static int L_PutBitmapRowCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, uint nRow, uint nLines)
	{
		return LtKrnExports.L_PutBitmapRowCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nLines);
	}

	// Token: 0x06000162 RID: 354 RVA: 0x00002C7C File Offset: 0x0000207C
	internal unsafe static int L_PutPixelColor(_BITMAPHANDLE* pBitmap, int nRow, int nCol, uint crColor)
	{
		return LtKrnExports.L_PutPixelColor((void*)pBitmap, nRow, nCol, crColor);
	}

	// Token: 0x06000163 RID: 355 RVA: 0x00002C94 File Offset: 0x00002094
	internal unsafe static int L_RectFromBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, tagRECT* lprc)
	{
		return LtKrnExports.L_RectFromBitmap((void*)pBitmap, ViewPerspective, (void*)lprc);
	}

	// Token: 0x06000164 RID: 356 RVA: 0x00002CAC File Offset: 0x000020AC
	internal unsafe static int L_RectToBitmap(_BITMAPHANDLE* pBitmap, int nViewPerspective, tagRECT* lprc)
	{
		return LtKrnExports.L_RectToBitmap((void*)pBitmap, nViewPerspective, (void*)lprc);
	}

	// Token: 0x06000165 RID: 357 RVA: 0x00002CC4 File Offset: 0x000020C4
	internal unsafe static void L_RedirectIO(method pfnOpen, method pfnRead, method pfnWrite, method pfnSeek, method pfnClose, void* pUserData)
	{
		LtKrnExports.L_RedirectIO(pfnOpen, pfnRead, pfnWrite, pfnSeek, pfnClose, pUserData);
	}

	// Token: 0x06000166 RID: 358 RVA: 0x00002CE0 File Offset: 0x000020E0
	internal unsafe static int L_ReleaseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReleaseBitmap((void*)pBitmap);
	}

	// Token: 0x06000167 RID: 359 RVA: 0x00002CF4 File Offset: 0x000020F4
	internal unsafe static int L_RemoveBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_RemoveBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000168 RID: 360 RVA: 0x00002D0C File Offset: 0x0000210C
	internal unsafe static int L_ReplaceBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pNewBitmap, _BITMAPHANDLE* pOldBitmap, uint uStructSize)
	{
		return LtKrnExports.L_ReplaceBitmapListItem((void*)hList, uIndex, (void*)pNewBitmap, (void*)pOldBitmap, uStructSize);
	}

	// Token: 0x06000169 RID: 361 RVA: 0x00002D24 File Offset: 0x00002124
	internal unsafe static int L_Resize(byte* pBuffer, int nRow, int nBitsPerPixel, int* pXSize, int* pYSize, void* pResizeData)
	{
		return LtKrnExports.L_Resize(pBuffer, nRow, nBitsPerPixel, pXSize, pYSize, pResizeData);
	}

	// Token: 0x0600016A RID: 362 RVA: 0x00002D40 File Offset: 0x00002140
	internal unsafe static int L_ResizeBitmap(_BITMAPHANDLE* pBitmapSrc, _BITMAPHANDLE* pDestBitmap, uint uFlags)
	{
		return LtKrnExports.L_ResizeBitmap((void*)pBitmapSrc, (void*)pDestBitmap, uFlags);
	}

	// Token: 0x0600016B RID: 363 RVA: 0x00002D58 File Offset: 0x00002158
	internal unsafe static int L_ReverseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReverseBitmap((void*)pBitmap);
	}

	// Token: 0x0600016C RID: 364 RVA: 0x00002D6C File Offset: 0x0000216C
	internal unsafe static int L_RotateBitmap(_BITMAPHANDLE* pBitmap, int nAngle, uint uFlags, uint crFill)
	{
		return LtKrnExports.L_RotateBitmap((void*)pBitmap, nAngle, uFlags, crFill);
	}

	// Token: 0x0600016D RID: 365 RVA: 0x00002D84 File Offset: 0x00002184
	internal unsafe static int L_RotateBitmapViewPerspective(_BITMAPHANDLE* pBitmap, int nAngle)
	{
		return LtKrnExports.L_RotateBitmapViewPerspective((void*)pBitmap, nAngle);
	}

	// Token: 0x0600016E RID: 366 RVA: 0x00002D98 File Offset: 0x00002198
	internal unsafe static int L_SetBitmapDataPointer(_BITMAPHANDLE* pBitmap, byte* pData, ulong dwSize)
	{
		return LtKrnExports.L_SetBitmapDataPointer((void*)pBitmap, pData, dwSize);
	}

	// Token: 0x0600016F RID: 367 RVA: 0x00002DB0 File Offset: 0x000021B0
	internal unsafe static int L_SetBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_SetBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000170 RID: 368 RVA: 0x00002DC8 File Offset: 0x000021C8
	internal unsafe static uint* L_SetUserMatchTable(uint* pTable)
	{
		return LtKrnExports.L_SetUserMatchTable(pTable);
	}

	// Token: 0x06000171 RID: 369 RVA: 0x00002DDC File Offset: 0x000021DC
	internal unsafe static int L_SizeBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight, uint uFlags)
	{
		return LtKrnExports.L_SizeBitmap((void*)pBitmap, nWidth, nHeight, uFlags);
	}

	// Token: 0x06000172 RID: 370 RVA: 0x00002DF4 File Offset: 0x000021F4
	internal unsafe static int L_StartDithering(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_StartDithering((void*)pBitmap, (void*)pPalette, uColors);
	}

	// Token: 0x06000173 RID: 371 RVA: 0x00002E0C File Offset: 0x0000220C
	internal unsafe static int L_StartResize(int nOldWidth, int nOldHeight, int nNewWidth, int nNewHeight, void** ppResizeData)
	{
		return LtKrnExports.L_StartResize(nOldWidth, nOldHeight, nNewWidth, nNewHeight, ppResizeData);
	}

	// Token: 0x06000174 RID: 372 RVA: 0x00002E24 File Offset: 0x00002224
	internal unsafe static int L_StopDithering(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_StopDithering((void*)pBitmap);
	}

	// Token: 0x06000175 RID: 373 RVA: 0x00002E38 File Offset: 0x00002238
	internal unsafe static int L_StopResize(void* pResizeData)
	{
		return LtKrnExports.L_StopResize(pResizeData);
	}

	// Token: 0x06000176 RID: 374 RVA: 0x00002E4C File Offset: 0x0000224C
	internal unsafe static uint L_TranslateBitmapColor(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint crColor)
	{
		return LtKrnExports.L_TranslateBitmapColor((void*)pBitmapDst, (void*)pBitmapSrc, crColor);
	}

	// Token: 0x06000177 RID: 375 RVA: 0x00002E64 File Offset: 0x00002264
	internal unsafe static int L_ToggleBitmapCompression(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ToggleBitmapCompression((void*)pBitmap);
	}

	// Token: 0x06000178 RID: 376 RVA: 0x00002E78 File Offset: 0x00002278
	internal unsafe static int L_TrimBitmap(_BITMAPHANDLE* pBitmap, int nCol, int nRow, uint uWidth, uint uHeight)
	{
		return LtKrnExports.L_TrimBitmap((void*)pBitmap, nCol, nRow, uWidth, uHeight);
	}

	// Token: 0x06000179 RID: 377 RVA: 0x00002E90 File Offset: 0x00002290
	internal unsafe static int L_SetLicenseFile(char* pszLicenseFile, char* pszDeveloperKey)
	{
		return LtKrnExports.L_SetLicenseFile(pszLicenseFile, pszDeveloperKey);
	}

	// Token: 0x0600017A RID: 378 RVA: 0x00002EA4 File Offset: 0x000022A4
	internal unsafe static int L_SetLicenseBuffer(byte* pLicenseBuffer, long nSize, char* pszDeveloperKey)
	{
		return LtKrnExports.L_SetLicenseBuffer(pLicenseBuffer, nSize, pszDeveloperKey);
	}

	// Token: 0x0600017B RID: 379 RVA: 0x00002EBC File Offset: 0x000022BC
	internal static int L_KernelHasExpired()
	{
		return LtKrnExports.L_KernelHasExpired();
	}

	// Token: 0x0600017C RID: 380 RVA: 0x00002ED0 File Offset: 0x000022D0
	internal unsafe static int L_IntInitLEADTOOLSData(int* exp_year, int* exp_month, int* exp_day, int bForce)
	{
		return LtKrnExports.L_IntInitLEADTOOLSData(exp_year, exp_month, exp_day, bForce);
	}

	// Token: 0x0600017D RID: 381 RVA: 0x00002EE8 File Offset: 0x000022E8
	internal unsafe static int L_FlipBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_FlipBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x0600017E RID: 382 RVA: 0x00002EFC File Offset: 0x000022FC
	internal unsafe static int L_ReverseBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReverseBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x0600017F RID: 383 RVA: 0x00002F10 File Offset: 0x00002310
	internal unsafe static int L_StartResizeBitmap(_BITMAPHANDLE* pBitmap, int nNewWidth, int nNewHeight, int nNewBits, tagRGBQUAD* pPalette, int nColors, uint uFlags, method pfnCallback, void* pCallbackData, void** ppResizeData)
	{
		return LtKrnExports.L_StartResizeBitmap((void*)pBitmap, nNewWidth, nNewHeight, nNewBits, (void*)pPalette, nColors, uFlags, pfnCallback, pCallbackData, ppResizeData);
	}

	// Token: 0x06000180 RID: 384 RVA: 0x00002F34 File Offset: 0x00002334
	internal unsafe static int L_GetResizedRowCol(void* pResizeData, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetResizedRowCol(pResizeData, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x06000181 RID: 385 RVA: 0x00002F4C File Offset: 0x0000234C
	internal unsafe static int L_StopResizeBitmap(void* pResizeData)
	{
		return LtKrnExports.L_StopResizeBitmap(pResizeData);
	}

	// Token: 0x06000182 RID: 386 RVA: 0x00002F60 File Offset: 0x00002360
	internal unsafe static int L_MoveBitmapListItems(HBITMAPLIST__** phList, HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_MoveBitmapListItems((void**)phList, (void*)hList, uIndex, uCount);
	}

	// Token: 0x06000183 RID: 387 RVA: 0x00002F78 File Offset: 0x00002378
	internal unsafe static int L_ChangeBitmapCompression(_BITMAPHANDLE* pBitmap, int nComp)
	{
		return LtKrnExports.L_ChangeBitmapCompression((void*)pBitmap, nComp);
	}

	// Token: 0x06000184 RID: 388 RVA: 0x00002F8C File Offset: 0x0000238C
	internal unsafe static int L_GetPixelData(_BITMAPHANDLE* pBitmap, void* pData, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetPixelData((void*)pBitmap, pData, nRow, nCol, uBytes);
	}

	// Token: 0x06000185 RID: 389 RVA: 0x00002FA4 File Offset: 0x000023A4
	internal unsafe static int L_PutPixelData(_BITMAPHANDLE* pBitmap, void* pData, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_PutPixelData((void*)pBitmap, pData, nRow, nCol, uBytes);
	}

	// Token: 0x06000186 RID: 390 RVA: 0x00002FBC File Offset: 0x000023BC
	internal static int L_SetDefaultMemoryType(uint uMemory)
	{
		return LtKrnExports.L_SetDefaultMemoryType(uMemory);
	}

	// Token: 0x06000187 RID: 391 RVA: 0x00002FD0 File Offset: 0x000023D0
	internal unsafe static int L_GetDefaultMemoryType(uint* puMemory)
	{
		return LtKrnExports.L_GetDefaultMemoryType(puMemory);
	}

	// Token: 0x06000188 RID: 392 RVA: 0x00002FE4 File Offset: 0x000023E4
	internal static int L_SetMemoryThresholds(int nTiledThreshold, long nMaxConvSize, long nTileSize, int nConvTiles, int nConvBuffers, uint uFlags)
	{
		return LtKrnExports.L_SetMemoryThresholds(nTiledThreshold, nMaxConvSize, nTileSize, nConvTiles, nConvBuffers, uFlags);
	}

	// Token: 0x06000189 RID: 393 RVA: 0x00003000 File Offset: 0x00002400
	internal unsafe static void L_GetMemoryThresholds(int* pnTiledThreshold, long* pnMaxConvSize, long* pnTileSize, int* pnConvTiles, int* pnConvBuffers)
	{
		LtKrnExports.L_GetMemoryThresholds(pnTiledThreshold, pnMaxConvSize, pnTileSize, pnConvTiles, pnConvBuffers);
	}

	// Token: 0x0600018A RID: 394 RVA: 0x00003018 File Offset: 0x00002418
	internal unsafe static int L_SetBitmapMemoryInfo(_BITMAPHANDLE* pBitmap, uint uMemory, long uTileSize, uint uTotalTiles, uint uConvTiles, uint uMaxTileViews, uint uTileViews, uint uFlags)
	{
		return LtKrnExports.L_SetBitmapMemoryInfo((void*)pBitmap, uMemory, uTileSize, uTotalTiles, uConvTiles, uMaxTileViews, uTileViews, uFlags);
	}

	// Token: 0x0600018B RID: 395 RVA: 0x00003038 File Offset: 0x00002438
	internal unsafe static int L_GetBitmapMemoryInfo(_BITMAPHANDLE* pBitmap, uint* puMemory, long* puTileSize, uint* puTotalTiles, uint* puConvTiles, uint* puMaxTileViews, uint* puTileViews)
	{
		return LtKrnExports.L_GetBitmapMemoryInfo((void*)pBitmap, puMemory, puTileSize, puTotalTiles, puConvTiles, puMaxTileViews, puTileViews);
	}

	// Token: 0x0600018C RID: 396 RVA: 0x00003054 File Offset: 0x00002454
	internal unsafe static int L_SetTempDirectory(char* pszTempDir)
	{
		return LtKrnExports.L_SetTempDirectory(pszTempDir);
	}

	// Token: 0x0600018D RID: 397 RVA: 0x00003068 File Offset: 0x00002468
	internal unsafe static int L_GetTempDirectory(char* pszTempDir, ulong uSize)
	{
		return LtKrnExports.L_GetTempDirectory(pszTempDir, uSize);
	}

	// Token: 0x0600018E RID: 398 RVA: 0x0000307C File Offset: 0x0000247C
	internal unsafe static int L_SetBitmapPalette(_BITMAPHANDLE* pBitmap, HPALETTE__* hPalette)
	{
		return LtKrnExports.L_SetBitmapPalette((void*)pBitmap, (void*)hPalette);
	}

	// Token: 0x0600018F RID: 399 RVA: 0x00003090 File Offset: 0x00002490
	internal unsafe static int L_ScrambleBitmap(_BITMAPHANDLE* pBitmap, int nColStart, int nRowStart, int nWidth, int nHeight, uint uKey, uint uFlags)
	{
		return LtKrnExports.L_ScrambleBitmap((void*)pBitmap, nColStart, nRowStart, nWidth, nHeight, uKey, uFlags);
	}

	// Token: 0x06000190 RID: 400 RVA: 0x000030AC File Offset: 0x000024AC
	internal unsafe static int L_CombineBitmapWarp(_BITMAPHANDLE* pBitmapDst, tagPOINT* ptDstArray, _BITMAPHANDLE* pBitmapSrc, tagPOINT ptSrc, int nSrcWidth, int nSrcHeight, uint uFlags)
	{
		return LtKrnExports.L_CombineBitmapWarp((void*)pBitmapDst, ptDstArray, (void*)pBitmapSrc, ptSrc, *(ref ptSrc + 4), nSrcWidth, nSrcHeight, uFlags);
	}

	// Token: 0x06000191 RID: 401 RVA: 0x000030D0 File Offset: 0x000024D0
	internal unsafe static int L_SetOverlayBitmap(_BITMAPHANDLE* pBitmap, int nIndex, _BITMAPHANDLE* pOverlayBitmap, uint uFlags)
	{
		return LtKrnExports.L_SetOverlayBitmap((void*)pBitmap, nIndex, (void*)pOverlayBitmap, uFlags);
	}

	// Token: 0x06000192 RID: 402 RVA: 0x000030E8 File Offset: 0x000024E8
	internal unsafe static int L_GetOverlayBitmap(_BITMAPHANDLE* pBitmap, int nIndex, _BITMAPHANDLE* pOverlayBitmap, uint uStructSize, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayBitmap((void*)pBitmap, nIndex, (void*)pOverlayBitmap, uStructSize, uFlags);
	}

	// Token: 0x06000193 RID: 403 RVA: 0x00003100 File Offset: 0x00002500
	internal unsafe static int L_SetOverlayAttributes(_BITMAPHANDLE* pBitmap, int nIndex, _OVERLAYATTRIBUTES* pOverlayAttributes, uint uFlags)
	{
		return LtKrnExports.L_SetOverlayAttributes((void*)pBitmap, nIndex, (void*)pOverlayAttributes, uFlags);
	}

	// Token: 0x06000194 RID: 404 RVA: 0x00003118 File Offset: 0x00002518
	internal unsafe static int L_GetOverlayAttributes(_BITMAPHANDLE* pBitmap, int nIndex, _OVERLAYATTRIBUTES* pOverlayAttributes, uint uStructSize, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayAttributes((void*)pBitmap, nIndex, (void*)pOverlayAttributes, uStructSize, uFlags);
	}

	// Token: 0x06000195 RID: 405 RVA: 0x00003130 File Offset: 0x00002530
	internal unsafe static int L_UpdateBitmapOverlayBits(_BITMAPHANDLE* pBitmap, int nIndex, uint uFlags)
	{
		return LtKrnExports.L_UpdateBitmapOverlayBits((void*)pBitmap, nIndex, uFlags);
	}

	// Token: 0x06000196 RID: 406 RVA: 0x00003148 File Offset: 0x00002548
	internal unsafe static int L_GetOverlayCount(_BITMAPHANDLE* pBitmap, uint* puCount, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayCount((void*)pBitmap, puCount, uFlags);
	}

	// Token: 0x06000197 RID: 407 RVA: 0x00003160 File Offset: 0x00002560
	internal unsafe static HDC__* L_CreateLeadDC(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateLeadDC((void*)pBitmap);
	}

	// Token: 0x06000198 RID: 408 RVA: 0x00003174 File Offset: 0x00002574
	internal unsafe static int L_DeleteLeadDC(HDC__* hDC)
	{
		return LtKrnExports.L_DeleteLeadDC((void*)hDC);
	}

	// Token: 0x06000199 RID: 409 RVA: 0x00003188 File Offset: 0x00002588
	internal unsafe static int L_GetBitmapAlpha(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pAlpha, uint uStructSize)
	{
		return LtKrnExports.L_GetBitmapAlpha((void*)pBitmap, (void*)pAlpha, uStructSize);
	}

	// Token: 0x0600019A RID: 410 RVA: 0x000031A0 File Offset: 0x000025A0
	internal unsafe static int L_SetBitmapAlpha(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pAlpha)
	{
		return LtKrnExports.L_SetBitmapAlpha((void*)pBitmap, (void*)pAlpha);
	}

	// Token: 0x0600019B RID: 411 RVA: 0x000031B4 File Offset: 0x000025B4
	internal unsafe static int L_SetBitmapAlphaValues(_BITMAPHANDLE* pBitmap, ushort uAlpha)
	{
		return LtKrnExports.L_SetBitmapAlphaValues((void*)pBitmap, uAlpha);
	}

	// Token: 0x0600019C RID: 412 RVA: 0x000031C8 File Offset: 0x000025C8
	internal unsafe static int L_ShearBitmap(_BITMAPHANDLE* pBitmap, int nAngle, int fHorizontal, uint crFill)
	{
		return LtKrnExports.L_ShearBitmap((void*)pBitmap, nAngle, fHorizontal, crFill);
	}

	// Token: 0x0600019D RID: 413 RVA: 0x000031E0 File Offset: 0x000025E0
	internal static int L_HasExpired()
	{
		return LtKrnExports.L_HasExpired();
	}

	// Token: 0x0600019E RID: 414 RVA: 0x000031F4 File Offset: 0x000025F4
	internal unsafe static char* L_SkipPath(char* path)
	{
		return LtKrnExports.L_SkipPath(path);
	}

	// Token: 0x0600019F RID: 415 RVA: 0x00003208 File Offset: 0x00002608
	internal unsafe static int L_IsMissingFile(char* apiDllName)
	{
		return LtKrnExports.L_IsMissingFile(apiDllName);
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x0000321C File Offset: 0x0000261C
	internal unsafe static int L_CombineBitmapKrn(_BITMAPHANDLE* pBitmapDst, int nXDst, int nYDst, int nWidth, int nHeight, _BITMAPHANDLE* pBitmapSrc, int nXSrc, int nYSrc, uint uFlags)
	{
		return LtKrnExports.L_CombineBitmapKrn((void*)pBitmapDst, nXDst, nYDst, nWidth, nHeight, (void*)pBitmapSrc, nXSrc, nYSrc, uFlags);
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x0000323C File Offset: 0x0000263C
	internal unsafe static int L_IntGetMinMaxValGray(_BITMAPHANDLE* pBitmap, long* pMinVal, long* pMaxVal)
	{
		return LtKrnExports.L_IntGetMinMaxValGray((void*)pBitmap, pMinVal, pMaxVal);
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x00003254 File Offset: 0x00002654
	internal static int L_IntCheckShutdown()
	{
		return LtKrnExports.L_IntCheckShutdown();
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x00003268 File Offset: 0x00002668
	internal static void L_IntShutdown2(uint uType)
	{
		LtKrnExports.L_IntShutdown2(uType);
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x0000327C File Offset: 0x0000267C
	internal unsafe static tagHugeMemoryHandle* L_AllocHugeMemory(uint uSize)
	{
		return LtKrnExports.L_AllocHugeMemory(uSize);
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x00003290 File Offset: 0x00002690
	internal unsafe static void L_FreeHugeMemory(tagHugeMemoryHandle* pHandle)
	{
		LtKrnExports.L_FreeHugeMemory(pHandle);
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x000032A4 File Offset: 0x000026A4
	internal unsafe static int L_AccessHugeMemory(tagHugeMemoryHandle* pHandle, void** ppBuffer, uint uOffset, uint uMinSize)
	{
		return LtKrnExports.L_AccessHugeMemory(pHandle, ppBuffer, uOffset, uMinSize);
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x000032BC File Offset: 0x000026BC
	internal unsafe static int L_ZeroHugeMemory(tagHugeMemoryHandle* pHandle, uint uOffset, uint uSize)
	{
		return LtKrnExports.L_ZeroHugeMemory(pHandle, uOffset, uSize);
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x000032D4 File Offset: 0x000026D4
	internal unsafe static int L_DuplicateLUT(tagRGBQUAD** ppLUT8, uint* puLength8, tagL_RGBQUAD16** ppLUT16, uint* puLength16, uint uFlags)
	{
		return LtKrnExports.L_DuplicateLUT(ppLUT8, puLength8, ppLUT16, puLength16, uFlags);
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x000032EC File Offset: 0x000026EC
	internal unsafe static int L_IsBitmapLUTLengthValid(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IsBitmapLUTLengthValid(pBitmap);
	}

	// Token: 0x060001AA RID: 426 RVA: 0x00003300 File Offset: 0x00002700
	internal unsafe static tagL_RGBQUAD16* L_GetLUT16(_BITMAPHANDLE* pBitmap, int bIgnoreUseLUTFlag)
	{
		return LtKrnExports.L_GetLUT16(pBitmap, bIgnoreUseLUTFlag);
	}

	// Token: 0x060001AB RID: 427 RVA: 0x00003314 File Offset: 0x00002714
	internal unsafe static int L_BitmapHasMeaningfulAlpha(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_BitmapHasMeaningfulAlpha(pBitmap);
	}

	// Token: 0x060001AC RID: 428 RVA: 0x00003328 File Offset: 0x00002728
	internal unsafe static int L_IntBeginCopyBitmap(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uReason, uint* puMemoryType)
	{
		return LtKrnExports.L_IntBeginCopyBitmap(pDstBitmap, pSrcBitmap, uReason, puMemoryType);
	}

	// Token: 0x060001AD RID: 429 RVA: 0x00003340 File Offset: 0x00002740
	internal unsafe static int L_IntEndCopyBitmap(_BITMAPHANDLE* pSrcBitmap, uint uReason)
	{
		return LtKrnExports.L_IntEndCopyBitmap(pSrcBitmap, uReason);
	}

	// Token: 0x060001AE RID: 430 RVA: 0x00003354 File Offset: 0x00002754
	internal unsafe static int L_IntCopyBitmapAccess(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint dwFlags)
	{
		return LtKrnExports.L_IntCopyBitmapAccess(pDstBitmap, pSrcBitmap, dwFlags);
	}

	// Token: 0x060001AF RID: 431 RVA: 0x0000336C File Offset: 0x0000276C
	internal unsafe static int L_IntAccessBitmap(_BITMAPHANDLE* pBitmap, int* pbLocked)
	{
		return LtKrnExports.L_IntAccessBitmap(pBitmap, pbLocked);
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x00003380 File Offset: 0x00002780
	internal unsafe static int L_IntReleaseBitmap(_BITMAPHANDLE* pBitmap, int bLocked, int nRet)
	{
		return LtKrnExports.L_IntReleaseBitmap(pBitmap, bLocked, nRet);
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x00003398 File Offset: 0x00002798
	internal unsafe static int L_StartResizeBitmap2(_BITMAPHANDLE* pBitmap, int nNewWidth, int nNewHeight, int nNewBits, tagRGBQUAD* pPalette, int nColors, uint uFlags, method pfnCallback, void* pCallbackData, void** ppResizeData, int nLowBit, int nHighBit)
	{
		return LtKrnExports.L_StartResizeBitmap2(pBitmap, nNewWidth, nNewHeight, nNewBits, pPalette, nColors, uFlags, pfnCallback, pCallbackData, ppResizeData, nLowBit, nHighBit);
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x000033C0 File Offset: 0x000027C0
	internal unsafe static int L_InitBitmapWithCallbacks(_BITMAPHANDLE* pBitmap, uint uStructSize, int nWidth, int nHeight, int nBitsPerPixel, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_InitBitmapWithCallbacks(pBitmap, uStructSize, nWidth, nHeight, nBitsPerPixel, pDataCallbacks);
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x000033DC File Offset: 0x000027DC
	internal unsafe static int L_CreateBitmapWithCallbacks(_BITMAPHANDLE* pBitmap, uint uStructSize, uint uMemory, uint uWidth, uint uHeight, uint uBitsPerPixel, uint uOrder, tagRGBQUAD* pPalette, uint uViewPerspective, byte* pData, ulong dwSize, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_CreateBitmapWithCallbacks(pBitmap, uStructSize, uMemory, uWidth, uHeight, uBitsPerPixel, uOrder, pPalette, uViewPerspective, pData, (ulong)((uint)dwSize), pDataCallbacks);
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x00003404 File Offset: 0x00002804
	internal unsafe static int L_SetBitmapDataCallbacks(_BITMAPHANDLE* pBitmap, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_SetBitmapDataCallbacks(pBitmap, pDataCallbacks);
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x00003418 File Offset: 0x00002818
	internal unsafe static int L_GetBitmapDataCallbacks(_BITMAPHANDLE* pBitmap, _BITMAPHANDLEDATACALLBACKS** ppDataCallbacks)
	{
		return LtKrnExports.L_GetBitmapDataCallbacks(pBitmap, ppDataCallbacks);
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x0000342C File Offset: 0x0000282C
	internal unsafe static int L_IntResizeBitmap(_BITMAPHANDLE* pSrcBitmap, _BITMAPHANDLE* pDestBitmap, uint uFlags)
	{
		return LtKrnExports.L_IntResizeBitmap(pSrcBitmap, pDestBitmap, uFlags);
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x00003444 File Offset: 0x00002844
	internal unsafe static int L_PadPixelData(byte* pData, int nBitsPerPixel, int nPixels, int nHighBit, int nLowBit, int nPadValue)
	{
		return LtKrnExports.L_PadPixelData(pData, nBitsPerPixel, nPixels, nHighBit, nLowBit, nPadValue);
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x00003460 File Offset: 0x00002860
	internal unsafe static void L_WriteEvent(char* pszMessage, L_EVENT_LEVEL level)
	{
		LtKrnExports.L_WriteEvent(pszMessage, (L_EVENT_LEVEL)level);
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x00003474 File Offset: 0x00002874
	internal unsafe static int L_CopyMetaBitmap(_METABITMAP* pDst, _METABITMAP* pSrc)
	{
		return LtDisExports.L_CopyMetaBitmap((void*)pDst, (void*)pSrc);
	}

	// Token: 0x060001BA RID: 442 RVA: 0x00003488 File Offset: 0x00002888
	internal unsafe static HMETAFILE__* L_CopyMetafile(HMETAFILE__* hwmf, int bEMF)
	{
		return LtDisExports.L_CopyMetafile((void*)hwmf, bEMF);
	}

	// Token: 0x060001BB RID: 443 RVA: 0x0000349C File Offset: 0x0000289C
	internal unsafe static void L_DeleteMetaBitmap(_METABITMAP* pMetaBitmap)
	{
		LtDisExports.L_DeleteMetaBitmap((void*)pMetaBitmap);
	}

	// Token: 0x060001BC RID: 444 RVA: 0x000034B0 File Offset: 0x000028B0
	internal unsafe static int L_GetMetafileInfo(HMETAFILE__* hMetafile, _METABITMAP* pMetaBitmap)
	{
		return LtDisExports.L_GetMetafileInfo((void*)hMetafile, (void*)pMetaBitmap);
	}

	// Token: 0x060001BD RID: 445 RVA: 0x000034C4 File Offset: 0x000028C4
	internal unsafe static int L_PaintMetaBitmap(HDC__* hDC, _METABITMAP* pMetaBitmap, tagRECT* lprc)
	{
		return LtDisExports.L_PaintMetaBitmap((void*)hDC, (void*)pMetaBitmap, (void*)lprc);
	}

	// Token: 0x060001BE RID: 446 RVA: 0x000034DC File Offset: 0x000028DC
	internal unsafe static int L_AllocateMetaBitmapBits(_METABITMAP* pMetaBitmap, void** ppMetaBits, uint* pdwMetaBitsSize)
	{
		return LtDisExports.L_AllocateMetaBitmapBits((void*)pMetaBitmap, ppMetaBits, pdwMetaBitsSize);
	}

	// Token: 0x060001BF RID: 447 RVA: 0x000034F4 File Offset: 0x000028F4
	internal unsafe static int L_LoadMetaBitmap(char* pFile, _METABITMAP* pMetaBitmap)
	{
		return LtDisExports.L_LoadMetaBitmap(pFile, (void*)pMetaBitmap);
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x00003508 File Offset: 0x00002908
	internal unsafe static int L_ParseMetaBits(byte* pData, uint dwSize, _METABITMAP* pMetaBitmap, int bLoad)
	{
		return LtDisExports.L_ParseMetaBits(pData, dwSize, (void*)pMetaBitmap, bLoad);
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x00003520 File Offset: 0x00002920
	internal unsafe static void* L_CopyLeadRgnPtr(void* pRgn, int* pnRet)
	{
		return LtDisExports.L_CopyLeadRgnPtr(pRgn, pnRet);
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x00003534 File Offset: 0x00002934
	internal unsafe static int L_CopyBitmapRgn(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, int nXOffset, int nYOffset)
	{
		return LtDisExports.L_CopyBitmapRgn((void*)pBitmapDst, (void*)pBitmapSrc, nXOffset, nYOffset);
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x0000354C File Offset: 0x0000294C
	internal unsafe static int L_IntRotateBitmapRgn(_BITMAPHANDLE* pBitmap, int nOldWidth, int nOldHeight, int nAngle)
	{
		return LtDisExports.L_IntRotateBitmapRgn((void*)pBitmap, nOldWidth, nOldHeight, nAngle);
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x00003564 File Offset: 0x00002964
	internal unsafe static int L_FlipBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_FlipBitmapRgn((void*)pBitmap);
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x00003578 File Offset: 0x00002978
	internal unsafe static int L_ReverseBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ReverseBitmapRgn((void*)pBitmap);
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x0000358C File Offset: 0x0000298C
	internal unsafe static int L_SizeBitmapRgn(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtDisExports.L_SizeBitmapRgn((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x000035A4 File Offset: 0x000029A4
	internal unsafe static int L_CopyLeadRgn(_LEADRGN** ppRgnOut, _LEADRGN* pRgn)
	{
		return LtDisExports.L_CopyLeadRgn((void**)ppRgnOut, (void*)pRgn);
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x000035B8 File Offset: 0x000029B8
	internal unsafe static int L_ConvertHandleToRgn(HRGN__* hRgn, _LEADRGN** ppRgn, int bNoClip)
	{
		return LtDisExports.L_ConvertHandleToRgn((void*)hRgn, (void**)ppRgn, bNoClip);
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x000035D0 File Offset: 0x000029D0
	internal unsafe static int L_SetBitmapRgn(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _LEADRGN* pRgn, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgn((void*)pBitmap, (void*)pXForm, (void*)pRgn, uCombineMode);
	}

	// Token: 0x060001CA RID: 458 RVA: 0x000035E8 File Offset: 0x000029E8
	internal unsafe static int L_OffsetLeadRgn(_LEADRGN* pRgn, int dx, int dy)
	{
		return LtDisExports.L_OffsetLeadRgn((void*)pRgn, dx, dy);
	}

	// Token: 0x060001CB RID: 459 RVA: 0x00003600 File Offset: 0x00002A00
	internal unsafe static int L_IntShearBitmapRgn(_BITMAPHANDLE* pBitmap, int nAngle)
	{
		return LtDisExports.L_IntShearBitmapRgn((void*)pBitmap, nAngle);
	}

	// Token: 0x060001CC RID: 460 RVA: 0x00003614 File Offset: 0x00002A14
	internal unsafe static int L_IntSetBitmapRgnColor(_BITMAPHANDLE* pBitmap, uint crColor, uint uCombineMode)
	{
		return LtDisExports.L_IntSetBitmapRgnColor((void*)pBitmap, crColor, uCombineMode);
	}

	// Token: 0x060001CD RID: 461 RVA: 0x0000362C File Offset: 0x00002A2C
	internal unsafe static int L_IntSetBitmapRgnMagicWand(_BITMAPHANDLE* pBitmap, int x, int y, uint crBorderColor, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode, int bBorderValid)
	{
		return LtDisExports.L_IntSetBitmapRgnMagicWand((void*)pBitmap, x, y, crBorderColor, crLowerTolerance, crUpperTolerance, uCombineMode, bBorderValid);
	}

	// Token: 0x060001CE RID: 462 RVA: 0x0000364C File Offset: 0x00002A4C
	internal unsafe static int L_IntSetBitmapRgnRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_IntSetBitmapRgnRect((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x060001CF RID: 463 RVA: 0x00003664 File Offset: 0x00002A64
	internal unsafe static int L_FlipLeadRgn(_LEADRGN* pRgn, int nHeight)
	{
		return LtDisExports.L_FlipLeadRgn((void*)pRgn, nHeight);
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x00003678 File Offset: 0x00002A78
	internal unsafe static int L_RotateLeadRgn(_LEADRGN* pRgn, int nSrcWidth, int nSrcHeight, int nDestWidth, int nDestHeight, int nAngle)
	{
		return LtDisExports.L_RotateLeadRgn((void*)pRgn, nSrcWidth, nSrcHeight, nDestWidth, nDestHeight, nAngle);
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x00003694 File Offset: 0x00002A94
	internal unsafe static int L_FrameBitmapRgn2(HDC__* hDC, HRGN__* hRgn, tagRECT* prcRgnBox, uint uType)
	{
		return LtDisExports.L_FrameBitmapRgn2((void*)hDC, (void*)hRgn, (void*)prcRgnBox, uType);
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x000036AC File Offset: 0x00002AAC
	internal unsafe static void L_GetDitherFlags(HDC__* hDC, _BITMAPHANDLE* pBitmap, int* pBitsPixel, int* pFlags)
	{
		LtDisExports.L_GetDitherFlags((void*)hDC, (void*)pBitmap, pBitsPixel, pFlags);
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x000036C4 File Offset: 0x00002AC4
	internal unsafe static int L_IntGetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__** phRgn, int* pfCopy)
	{
		return LtDisExports.L_IntGetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void**)phRgn, pfCopy);
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x000036DC File Offset: 0x00002ADC
	internal unsafe static HMETAFILE__* L_ConvertToMetafile(_BITMAPHANDLE* pBitmap, int bEnhanced)
	{
		return LtDisExports.L_ConvertToMetafile((void*)pBitmap, bEnhanced);
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x000036F0 File Offset: 0x00002AF0
	internal unsafe static int L_ConvertFromMetafile(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromMetafile((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x00003708 File Offset: 0x00002B08
	internal unsafe static HMETAFILE__* L_ChangeToMetafile(_BITMAPHANDLE* pBitmap, int bEnhanced)
	{
		return LtDisExports.L_ChangeToMetafile((void*)pBitmap, bEnhanced);
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x0000371C File Offset: 0x00002B1C
	internal unsafe static int L_ChangeFromMetafile(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromMetafile((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x00003734 File Offset: 0x00002B34
	internal unsafe static int L_GetResizedRgnHandle(_BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pDst, HRGN__** phRgn, int* pfCopy)
	{
		return LtDisExports.L_GetResizedRgnHandle((void*)pBitmap, (void*)pSrc, (void*)pDst, (void**)phRgn, pfCopy);
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x0000374C File Offset: 0x00002B4C
	internal unsafe static int L_SegmentsToRegion(_LEADRGN** ppleadRgn, tagPOINT* pSegments, tagL_SEGMENTTYPE* pSegmentType, uint nSegmentCounter, uint uFillMode)
	{
		return LtDisExports.L_SegmentsToRegion(ppleadRgn, pSegments, pSegmentType, nSegmentCounter, uFillMode);
	}

	// Token: 0x060001DA RID: 474 RVA: 0x00003764 File Offset: 0x00002B64
	internal unsafe static int L_RegionToSegments(_LEADRGN* pleadRgn, tagPOINT** ppSegments, tagL_SEGMENTTYPE** ppSegmentType, uint* pSegmentCounter)
	{
		return LtDisExports.L_RegionToSegments(pleadRgn, ppSegments, ppSegmentType, pSegmentCounter);
	}

	// Token: 0x060001DB RID: 475 RVA: 0x0000377C File Offset: 0x00002B7C
	internal unsafe static void L_FreeRegionSegments(tagPOINT** ppSegments, tagL_SEGMENTTYPE** ppSegmentType)
	{
		LtDisExports.L_FreeRegionSegments(ppSegments, ppSegmentType);
	}

	// Token: 0x060001DC RID: 476 RVA: 0x00003790 File Offset: 0x00002B90
	internal unsafe static int L_DIBToLead(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtDisExports.L_DIBToLead((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x060001DD RID: 477 RVA: 0x000037A8 File Offset: 0x00002BA8
	internal unsafe static int L_CheckPaintCallbackData(_PAINTCALLBACKDATA* pSrcCallbackData, _PAINTCALLBACKDATA* pDstCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* prcDestClip)
	{
		return LtDisExports.L_CheckPaintCallbackData((void*)pSrcCallbackData, (void*)pDstCallbackData, (void*)pBitmap, (void*)prcDestClip);
	}

	// Token: 0x060001DE RID: 478 RVA: 0x000037C0 File Offset: 0x00002BC0
	internal unsafe static int L_AppendPlayback(HPLAYBACK__* hPlayback, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_AppendPlayback((void*)hPlayback, (void*)pBitmap);
	}

	// Token: 0x060001DF RID: 479 RVA: 0x000037D4 File Offset: 0x00002BD4
	internal unsafe static int L_CancelPlaybackWait(HPLAYBACK__* hPlayback)
	{
		return LtDisExports.L_CancelPlaybackWait((void*)hPlayback);
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x000037E8 File Offset: 0x00002BE8
	internal unsafe static int L_ChangeFromDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, HBITMAP__* hBitmap, HPALETTE__* hPalette)
	{
		return LtDisExports.L_ChangeFromDDB((void*)hDC, (void*)pBitmap, uStructSize, (void*)hBitmap, (void*)hPalette);
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x00003800 File Offset: 0x00002C00
	internal unsafe static HBITMAP__* L_ChangeToDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToDDB((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x00003814 File Offset: 0x00002C14
	internal unsafe static int L_ClearPlaybackUpdateRect(HPLAYBACK__* hPlayback)
	{
		return LtDisExports.L_ClearPlaybackUpdateRect((void*)hPlayback);
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x00003828 File Offset: 0x00002C28
	internal static int L_ClipboardReady()
	{
		return LtDisExports.L_ClipboardReady();
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x0000383C File Offset: 0x00002C3C
	internal unsafe static int L_ConvertColorSpace(byte* pBufferSrc, byte* pBufferDst, int nWidth, int nFormatSrc, int nFormatDst)
	{
		return LtDisExports.L_ConvertColorSpace(pBufferSrc, pBufferDst, nWidth, nFormatSrc, nFormatDst);
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x00003854 File Offset: 0x00002C54
	internal unsafe static int L_ConvertFromDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, HBITMAP__* hBitmap, HPALETTE__* hPalette)
	{
		return LtDisExports.L_ConvertFromDDB((void*)hDC, (void*)pBitmap, uStructSize, (void*)hBitmap, (void*)hPalette);
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x0000386C File Offset: 0x00002C6C
	internal unsafe static HBITMAP__* L_ConvertToDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToDDB((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x00003880 File Offset: 0x00002C80
	internal unsafe static int L_CopyFromClipboard(HWND__* hWnd, _BITMAPHANDLE* pBitmap, uint uStructSize)
	{
		return LtDisExports.L_CopyFromClipboard((void*)hWnd, (void*)pBitmap, uStructSize);
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x00003898 File Offset: 0x00002C98
	internal unsafe static int L_CopyToClipboard(HWND__* hWnd, _BITMAPHANDLE* pBitmap, uint uFlags)
	{
		return LtDisExports.L_CopyToClipboard((void*)hWnd, (void*)pBitmap, uFlags);
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x000038B0 File Offset: 0x00002CB0
	internal unsafe static HPALETTE__* L_CreatePaintPalette(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_CreatePaintPalette((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001EA RID: 490 RVA: 0x000038C4 File Offset: 0x00002CC4
	internal unsafe static int L_CreatePlayback(HPLAYBACK__** phPlayback, _BITMAPHANDLE* pBitmap, HBITMAPLIST__* hList)
	{
		return LtDisExports.L_CreatePlayback((void**)phPlayback, (void*)pBitmap, (void*)hList);
	}

	// Token: 0x060001EB RID: 491 RVA: 0x000038DC File Offset: 0x00002CDC
	internal unsafe static int L_DestroyPlayback(HPLAYBACK__* hPlayback, HBITMAPLIST__** phList)
	{
		return LtDisExports.L_DestroyPlayback((void*)hPlayback, (void**)phList);
	}

	// Token: 0x060001EC RID: 492 RVA: 0x000038F0 File Offset: 0x00002CF0
	internal static uint L_GetDisplayMode()
	{
		return LtDisExports.L_GetDisplayMode();
	}

	// Token: 0x060001ED RID: 493 RVA: 0x00003904 File Offset: 0x00002D04
	internal unsafe static int L_GetPaintContrast(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintContrast((void*)pBitmap);
	}

	// Token: 0x060001EE RID: 494 RVA: 0x00003918 File Offset: 0x00002D18
	internal unsafe static uint L_GetPaintGamma(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintGamma((void*)pBitmap);
	}

	// Token: 0x060001EF RID: 495 RVA: 0x0000392C File Offset: 0x00002D2C
	internal unsafe static int L_GetPaintIntensity(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintIntensity((void*)pBitmap);
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x00003940 File Offset: 0x00002D40
	internal unsafe static int L_GetPlaybackDelay(HPLAYBACK__* hPlayback, uint* puDelay)
	{
		return LtDisExports.L_GetPlaybackDelay((void*)hPlayback, puDelay);
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x00003954 File Offset: 0x00002D54
	internal unsafe static int L_GetPlaybackIndex(HPLAYBACK__* hPlayback, int* pnIndex)
	{
		return LtDisExports.L_GetPlaybackIndex((void*)hPlayback, pnIndex);
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x00003968 File Offset: 0x00002D68
	internal unsafe static int L_GetPlaybackState(HPLAYBACK__* hPlayback, uint* puState)
	{
		return LtDisExports.L_GetPlaybackState((void*)hPlayback, puState);
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x0000397C File Offset: 0x00002D7C
	internal unsafe static int L_GetPlaybackUpdateRect(HPLAYBACK__* hPlayback, tagRECT* prcUpdate, int fClear)
	{
		return LtDisExports.L_GetPlaybackUpdateRect((void*)hPlayback, (void*)prcUpdate, fClear);
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x00003994 File Offset: 0x00002D94
	internal unsafe static int L_PaintDC(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDC((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x000039B0 File Offset: 0x00002DB0
	internal unsafe static int L_PaintDCBuffer(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintDCBuffer((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x000039D4 File Offset: 0x00002DD4
	internal unsafe static int L_PaintDCOverlayCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, int nIndex, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDCOverlayCallback((void*)pCallbackData, (void*)pBitmap, nIndex, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x000039F4 File Offset: 0x00002DF4
	internal unsafe static int L_PaintDCBufferCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pSrcClip, tagRECT* pDest, tagRECT* pDestClip, uint uROP3, byte* pBuffer, int nBufferRow, int nNumRows)
	{
		return LtDisExports.L_PaintDCBufferCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pSrcClip, (void*)pDest, (void*)pDestClip, uROP3, pBuffer, nBufferRow, nNumRows);
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x00003A18 File Offset: 0x00002E18
	internal unsafe static int L_PaintDCCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pSrcClip, tagRECT* pDest, tagRECT* pDestClip, uint uROP3)
	{
		return LtDisExports.L_PaintDCCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pSrcClip, (void*)pDest, (void*)pDestClip, uROP3);
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x00003A34 File Offset: 0x00002E34
	internal unsafe static int L_PaintRgnDCCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintRgnDCCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001FA RID: 506 RVA: 0x00003A50 File Offset: 0x00002E50
	internal unsafe static int L_PaintRgnDCBufferCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintRgnDCBufferCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x060001FB RID: 507 RVA: 0x00003A74 File Offset: 0x00002E74
	internal unsafe static int L_ProcessPlayback(HPLAYBACK__* hPlayback, uint* puState)
	{
		return LtDisExports.L_ProcessPlayback((void*)hPlayback, puState);
	}

	// Token: 0x060001FC RID: 508 RVA: 0x00003A88 File Offset: 0x00002E88
	internal unsafe static _HSVREF L_RGBtoHSV(uint crColor)
	{
		_HSVREF result;
		LtDisExports.L_RGBtoHSV(crColor, (void*)(&result));
		return result;
	}

	// Token: 0x060001FD RID: 509 RVA: 0x00003AA0 File Offset: 0x00002EA0
	internal unsafe static uint L_HSVtoRGB(_HSVREF hsvColor)
	{
		return LtDisExports.L_HSVtoRGB((void*)(&hsvColor));
	}

	// Token: 0x060001FE RID: 510 RVA: 0x00003AB4 File Offset: 0x00002EB4
	internal static uint L_SetDisplayMode(uint uFlagPos, uint uFlagSet)
	{
		return LtDisExports.L_SetDisplayMode(uFlagPos, uFlagSet);
	}

	// Token: 0x060001FF RID: 511 RVA: 0x00003AC8 File Offset: 0x00002EC8
	internal unsafe static int L_SetPaintContrast(_BITMAPHANDLE* pBitmap, int nValue)
	{
		return LtDisExports.L_SetPaintContrast((void*)pBitmap, nValue);
	}

	// Token: 0x06000200 RID: 512 RVA: 0x00003ADC File Offset: 0x00002EDC
	internal unsafe static int L_SetPaintGamma(_BITMAPHANDLE* pBitmap, uint uValue)
	{
		return LtDisExports.L_SetPaintGamma((void*)pBitmap, uValue);
	}

	// Token: 0x06000201 RID: 513 RVA: 0x00003AF0 File Offset: 0x00002EF0
	internal unsafe static int L_SetPaintIntensity(_BITMAPHANDLE* pBitmap, int nValue)
	{
		return LtDisExports.L_SetPaintIntensity((void*)pBitmap, nValue);
	}

	// Token: 0x06000202 RID: 514 RVA: 0x00003B04 File Offset: 0x00002F04
	internal unsafe static int L_SetPlaybackIndex(HPLAYBACK__* hPlayback, int nIndex)
	{
		return LtDisExports.L_SetPlaybackIndex((void*)hPlayback, nIndex);
	}

	// Token: 0x06000203 RID: 515 RVA: 0x00003B18 File Offset: 0x00002F18
	internal unsafe static int L_UnderlayBitmap(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pUnderlay, uint uFlags)
	{
		return LtDisExports.L_UnderlayBitmap((void*)pBitmapDst, (void*)pUnderlay, uFlags);
	}

	// Token: 0x06000204 RID: 516 RVA: 0x00003B30 File Offset: 0x00002F30
	internal unsafe static int L_ValidatePlaybackLines(HPLAYBACK__* hPlayback, int nRow, int nLines)
	{
		return LtDisExports.L_ValidatePlaybackLines((void*)hPlayback, nRow, nLines);
	}

	// Token: 0x06000205 RID: 517 RVA: 0x00003B48 File Offset: 0x00002F48
	internal unsafe static int L_WindowLevel(_BITMAPHANDLE* pBitmap, int nLowBit, int nHighBit, tagRGBQUAD* pLUT, uint ulLUTLength, uint uFlags)
	{
		return LtDisExports.L_WindowLevel((void*)pBitmap, nLowBit, nHighBit, (void*)pLUT, ulLUTLength, uFlags);
	}

	// Token: 0x06000206 RID: 518 RVA: 0x00003B64 File Offset: 0x00002F64
	internal unsafe static int L_WindowLevelExt(_BITMAPHANDLE* pBitmap, int nLowBit, int nHighBit, tagL_RGBQUAD16* pLUT, uint ulLUTLength, uint uFlags)
	{
		return LtDisExports.L_WindowLevelExt((void*)pBitmap, nLowBit, nHighBit, (void*)pLUT, ulLUTLength, uFlags);
	}

	// Token: 0x06000207 RID: 519 RVA: 0x00003B80 File Offset: 0x00002F80
	internal unsafe static int L_WindowLevelFillLUT(tagRGBQUAD* pLUT, uint ulLUTLen, uint crStart, uint crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUT((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x06000208 RID: 520 RVA: 0x00003BA8 File Offset: 0x00002FA8
	internal unsafe static int L_WindowLevelFillLUT2(tagRGBQUAD* pLUT, uint ulLUTLen, uint crStart, uint crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUT2((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x06000209 RID: 521 RVA: 0x00003BD0 File Offset: 0x00002FD0
	internal unsafe static int L_WindowLevelFillLUTExt(tagL_RGBQUAD16* pLUT, uint ulLUTLen, tagL_RGBQUAD16 crStart, tagL_RGBQUAD16 crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUTExt((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x0600020A RID: 522 RVA: 0x00003BF8 File Offset: 0x00002FF8
	internal unsafe static int L_GetBitmapClipSegments(_BITMAPHANDLE* pBitmap, int nRow, uint* pSegmentBuffer, uint* puSegmentCount)
	{
		return LtDisExports.L_GetBitmapClipSegments((void*)pBitmap, nRow, pSegmentBuffer, puSegmentCount);
	}

	// Token: 0x0600020B RID: 523 RVA: 0x00003C10 File Offset: 0x00003010
	internal unsafe static int L_GetBitmapClipSegmentsMax(_BITMAPHANDLE* pBitmap, uint* puMaxSegments)
	{
		return LtDisExports.L_GetBitmapClipSegmentsMax((void*)pBitmap, puMaxSegments);
	}

	// Token: 0x0600020C RID: 524 RVA: 0x00003C24 File Offset: 0x00003024
	internal unsafe static HDC__* L_PrintBitmap(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nX, int nY, int nWidth, int nHeight, int fEndDoc)
	{
		return LtDisExports.L_PrintBitmap((void*)hDC, (void*)pBitmap, nX, nY, nWidth, nHeight, fEndDoc);
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00003C40 File Offset: 0x00003040
	internal unsafe static HDC__* L_PrintBitmapFast(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nX, int nY, int nWidth, int nHeight, int fEndDoc)
	{
		return LtDisExports.L_PrintBitmapFast((void*)hDC, (void*)pBitmap, nX, nY, nWidth, nHeight, fEndDoc);
	}

	// Token: 0x0600020E RID: 526 RVA: 0x00003C5C File Offset: 0x0000305C
	internal unsafe static int L_ScreenCaptureBitmap(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, tagRECT* pRect)
	{
		return LtDisExports.L_ScreenCaptureBitmap((void*)hDC, (void*)pBitmap, uStructSize, (void*)pRect);
	}

	// Token: 0x0600020F RID: 527 RVA: 0x00003C74 File Offset: 0x00003074
	internal unsafe static int L_BitmapHasRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_BitmapHasRgn((void*)pBitmap);
	}

	// Token: 0x06000210 RID: 528 RVA: 0x00003C88 File Offset: 0x00003088
	internal unsafe static int L_CreateMaskFromBitmapRgn(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pMask, uint uStructSize)
	{
		return LtDisExports.L_CreateMaskFromBitmapRgn((void*)pBitmap, (void*)pMask, uStructSize);
	}

	// Token: 0x06000211 RID: 529 RVA: 0x00003CA0 File Offset: 0x000030A0
	internal unsafe static int L_CurveToBezier(_CURVE* pCurve, int* pOutPointCount, tagPOINT* OutPoint)
	{
		return LtDisExports.L_CurveToBezier((void*)pCurve, pOutPointCount, (void*)OutPoint);
	}

	// Token: 0x06000212 RID: 530 RVA: 0x00003CB8 File Offset: 0x000030B8
	internal unsafe static int L_FrameBitmapRgn(HDC__* hDC, _BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, uint uType)
	{
		return LtDisExports.L_FrameBitmapRgn((void*)hDC, (void*)pBitmap, (void*)pXForm, uType);
	}

	// Token: 0x06000213 RID: 531 RVA: 0x00003CD0 File Offset: 0x000030D0
	internal unsafe static int L_ColorBitmapRgn(HDC__* hDC, _BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, uint crRgnColor)
	{
		return LtDisExports.L_ColorBitmapRgn((void*)hDC, (void*)pBitmap, (void*)pXForm, crRgnColor);
	}

	// Token: 0x06000214 RID: 532 RVA: 0x00003CE8 File Offset: 0x000030E8
	internal unsafe static int L_FreeBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_FreeBitmapRgn((void*)pBitmap);
	}

	// Token: 0x06000215 RID: 533 RVA: 0x00003CFC File Offset: 0x000030FC
	internal unsafe static int L_GetBitmapRgnArea(_BITMAPHANDLE* pBitmap, ulong* puArea)
	{
		return LtDisExports.L_GetBitmapRgnArea((void*)pBitmap, puArea);
	}

	// Token: 0x06000216 RID: 534 RVA: 0x00003D10 File Offset: 0x00003110
	internal unsafe static int L_GetBitmapRgnBounds(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect)
	{
		return LtDisExports.L_GetBitmapRgnBounds((void*)pBitmap, (void*)pXForm, (void*)pRect);
	}

	// Token: 0x06000217 RID: 535 RVA: 0x00003D28 File Offset: 0x00003128
	internal unsafe static int L_GetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__** phRgn)
	{
		return LtDisExports.L_GetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void**)phRgn);
	}

	// Token: 0x06000218 RID: 536 RVA: 0x00003D40 File Offset: 0x00003140
	internal unsafe static int L_IsPtInBitmapRgn(_BITMAPHANDLE* pBitmap, int nRow, int nCol)
	{
		return LtDisExports.L_IsPtInBitmapRgn((void*)pBitmap, nRow, nCol);
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00003D58 File Offset: 0x00003158
	internal unsafe static int L_OffsetBitmapRgn(_BITMAPHANDLE* pBitmap, int nRowOffset, int nColOffset)
	{
		return LtDisExports.L_OffsetBitmapRgn((void*)pBitmap, nRowOffset, nColOffset);
	}

	// Token: 0x0600021A RID: 538 RVA: 0x00003D70 File Offset: 0x00003170
	internal unsafe static int L_PaintRgnDC(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintRgnDC((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x0600021B RID: 539 RVA: 0x00003D8C File Offset: 0x0000318C
	internal unsafe static int L_PaintRgnDCBuffer(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintRgnDCBuffer((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x0600021C RID: 540 RVA: 0x00003DB0 File Offset: 0x000031B0
	internal unsafe static int L_SetBitmapRgnColor(_BITMAPHANDLE* pBitmap, uint crColor, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColor((void*)pBitmap, crColor, uCombineMode);
	}

	// Token: 0x0600021D RID: 541 RVA: 0x00003DC8 File Offset: 0x000031C8
	internal unsafe static int L_SetBitmapRgnColorHSVRange(_BITMAPHANDLE* pBitmap, _HSVREF hsvLower, _HSVREF hsvUpper, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColorHSVRange((void*)pBitmap, (void*)(&hsvLower), (void*)(&hsvUpper), uCombineMode);
	}

	// Token: 0x0600021E RID: 542 RVA: 0x00003DE0 File Offset: 0x000031E0
	internal unsafe static int L_SetBitmapRgnColorRGBRange(_BITMAPHANDLE* pBitmap, uint crLower, uint crUpper, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColorRGBRange((void*)pBitmap, crLower, crUpper, uCombineMode);
	}

	// Token: 0x0600021F RID: 543 RVA: 0x00003DF8 File Offset: 0x000031F8
	internal unsafe static int L_SetBitmapRgnMagicWand(_BITMAPHANDLE* pBitmap, int x, int y, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnMagicWand((void*)pBitmap, x, y, crLowerTolerance, crUpperTolerance, uCombineMode);
	}

	// Token: 0x06000220 RID: 544 RVA: 0x00003E14 File Offset: 0x00003214
	internal unsafe static int L_SetBitmapRgnEllipse(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnEllipse((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00003E2C File Offset: 0x0000322C
	internal unsafe static int L_SetBitmapRgnFromMask(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _BITMAPHANDLE* pMask, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnFromMask((void*)pBitmap, (void*)pXForm, (void*)pMask, uCombineMode);
	}

	// Token: 0x06000222 RID: 546 RVA: 0x00003E44 File Offset: 0x00003244
	internal unsafe static int L_SetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__* hRgn, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void*)hRgn, uCombineMode);
	}

	// Token: 0x06000223 RID: 547 RVA: 0x00003E5C File Offset: 0x0000325C
	internal unsafe static int L_SetBitmapRgnPolygon(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagPOINT* pPoints, uint uPoints, uint uFillMode, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnPolygon((void*)pBitmap, (void*)pXForm, (void*)pPoints, uPoints, uFillMode, uCombineMode);
	}

	// Token: 0x06000224 RID: 548 RVA: 0x00003E78 File Offset: 0x00003278
	internal unsafe static int L_SetBitmapRgnRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnRect((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x06000225 RID: 549 RVA: 0x00003E90 File Offset: 0x00003290
	internal unsafe static int L_SetBitmapRgnRoundRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, int nWidthEllipse, int nHeightEllipse, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnRoundRect((void*)pBitmap, (void*)pXForm, (void*)pRect, nWidthEllipse, nHeightEllipse, uCombineMode);
	}

	// Token: 0x06000226 RID: 550 RVA: 0x00003EAC File Offset: 0x000032AC
	internal unsafe static int L_SetBitmapRgnCurve(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _CURVE* pCurve, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnCurve((void*)pBitmap, (void*)pXForm, (void*)pCurve, uCombineMode);
	}

	// Token: 0x06000227 RID: 551 RVA: 0x00003EC4 File Offset: 0x000032C4
	internal unsafe static int L_GetBitmapRgnData(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, int nDataSize, void* pData)
	{
		return LtDisExports.L_GetBitmapRgnData((void*)pBitmap, (void*)pXForm, nDataSize, pData);
	}

	// Token: 0x06000228 RID: 552 RVA: 0x00003EDC File Offset: 0x000032DC
	internal unsafe static int L_SetBitmapRgnData(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, int nDataSize, void* pData, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnData((void*)pBitmap, (void*)pXForm, nDataSize, pData, uCombineMode);
	}

	// Token: 0x06000229 RID: 553 RVA: 0x00003EF4 File Offset: 0x000032F4
	internal unsafe static int L_SetBitmapRgnClip(_BITMAPHANDLE* pBitmap, int bClip)
	{
		return LtDisExports.L_SetBitmapRgnClip((void*)pBitmap, bClip);
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00003F08 File Offset: 0x00003308
	internal unsafe static int L_GetBitmapRgnClip(_BITMAPHANDLE* pBitmap, int* pbClip)
	{
		return LtDisExports.L_GetBitmapRgnClip((void*)pBitmap, pbClip);
	}

	// Token: 0x0600022B RID: 555 RVA: 0x00003F1C File Offset: 0x0000331C
	internal unsafe static int L_GetBitmapRgnBoundsClip(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect)
	{
		return LtDisExports.L_GetBitmapRgnBoundsClip((void*)pBitmap, (void*)pXForm, (void*)pRect);
	}

	// Token: 0x0600022C RID: 556 RVA: 0x00003F34 File Offset: 0x00003334
	internal unsafe static int L_ConvertFromWMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromWMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x0600022D RID: 557 RVA: 0x00003F4C File Offset: 0x0000334C
	internal unsafe static int L_ConvertFromWMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ConvertFromWMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x0600022E RID: 558 RVA: 0x00003F68 File Offset: 0x00003368
	internal unsafe static int L_ChangeFromWMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromWMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x0600022F RID: 559 RVA: 0x00003F80 File Offset: 0x00003380
	internal unsafe static int L_ChangeFromWMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ChangeFromWMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000230 RID: 560 RVA: 0x00003F9C File Offset: 0x0000339C
	internal unsafe static HMETAFILE__* L_ConvertToWMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToWMF((void*)pBitmap);
	}

	// Token: 0x06000231 RID: 561 RVA: 0x00003FB0 File Offset: 0x000033B0
	internal unsafe static HMETAFILE__* L_ChangeToWMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToWMF((void*)pBitmap);
	}

	// Token: 0x06000232 RID: 562 RVA: 0x00003FC4 File Offset: 0x000033C4
	internal unsafe static int L_ConvertFromEMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromEMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x06000233 RID: 563 RVA: 0x00003FDC File Offset: 0x000033DC
	internal unsafe static int L_ConvertFromEMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ConvertFromEMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000234 RID: 564 RVA: 0x00003FF8 File Offset: 0x000033F8
	internal unsafe static int L_ChangeFromEMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromEMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x06000235 RID: 565 RVA: 0x00004010 File Offset: 0x00003410
	internal unsafe static int L_ChangeFromEMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ChangeFromEMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000236 RID: 566 RVA: 0x0000402C File Offset: 0x0000342C
	internal unsafe static HENHMETAFILE__* L_ConvertToEMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToEMF((void*)pBitmap);
	}

	// Token: 0x06000237 RID: 567 RVA: 0x00004040 File Offset: 0x00003440
	internal unsafe static HENHMETAFILE__* L_ChangeToEMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToEMF((void*)pBitmap);
	}

	// Token: 0x06000238 RID: 568 RVA: 0x00004054 File Offset: 0x00003454
	internal unsafe static int L_PaintDCOverlay(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nIndex, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDCOverlay((void*)hDC, (void*)pBitmap, nIndex, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x06000239 RID: 569 RVA: 0x00004074 File Offset: 0x00003474
	internal unsafe static int L_SetBitmapRgnBorder(_BITMAPHANDLE* pBitmap, int x, int y, uint crBorderColor, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnBorder((void*)pBitmap, x, y, crBorderColor, crLowerTolerance, crUpperTolerance, uCombineMode);
	}

	// Token: 0x0600023A RID: 570 RVA: 0x00004090 File Offset: 0x00003490
	internal unsafe static int L_CalculatePaintModeRectangle(uint uSrcWidth, uint uSrcHeight, tagRECT* prcDestRect, uint uSizeMode, uint uHorzAlignMode, uint uVertAlignMode)
	{
		return LtDisExports.L_CalculatePaintModeRectangle(uSrcWidth, uSrcHeight, (void*)prcDestRect, uSizeMode, uHorzAlignMode, uVertAlignMode);
	}

	// Token: 0x0600023B RID: 571 RVA: 0x000040AC File Offset: 0x000034AC
	internal unsafe static int L_PaintDCCMYKArray(HDC__* hDC, _BITMAPHANDLE** ppBitmapArray, uint uBitmapArrayCount, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, void* hClrHandle)
	{
		return LtDisExports.L_PaintDCCMYKArray((void*)hDC, (void**)ppBitmapArray, uBitmapArrayCount, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, hClrHandle);
	}

	// Token: 0x0600023C RID: 572 RVA: 0x000040CC File Offset: 0x000034CC
	internal unsafe static int L_DoubleBufferEnable(void* hDoubleBufferHandle, int bEnable)
	{
		return LtDisExports.L_DoubleBufferEnable(hDoubleBufferHandle, bEnable);
	}

	// Token: 0x0600023D RID: 573 RVA: 0x000040E0 File Offset: 0x000034E0
	internal unsafe static int L_DoubleBufferCreateHandle(void** phDoubleBufferHandle)
	{
		return LtDisExports.L_DoubleBufferCreateHandle(phDoubleBufferHandle);
	}

	// Token: 0x0600023E RID: 574 RVA: 0x000040F4 File Offset: 0x000034F4
	internal unsafe static int L_DoubleBufferDestroyHandle(void* hDoubleBufferHandle)
	{
		return LtDisExports.L_DoubleBufferDestroyHandle(hDoubleBufferHandle);
	}

	// Token: 0x0600023F RID: 575 RVA: 0x00004108 File Offset: 0x00003508
	internal unsafe static HDC__* L_DoubleBufferBegin(void* hDoubleBufferHandle, HDC__* hDC, int cx, int cy)
	{
		return LtDisExports.L_DoubleBufferBegin(hDoubleBufferHandle, (void*)hDC, cx, cy);
	}

	// Token: 0x06000240 RID: 576 RVA: 0x00004120 File Offset: 0x00003520
	internal unsafe static int L_DoubleBufferEnd(void* hDoubleBufferHandle, HDC__* hDC)
	{
		return LtDisExports.L_DoubleBufferEnd(hDoubleBufferHandle, (void*)hDC);
	}

	// Token: 0x06000241 RID: 577 RVA: 0x00004134 File Offset: 0x00003534
	internal unsafe static int L_StartMagGlass(HWND__* hWnd, _BITMAPHANDLE* pBitmap, tagRECT* prcDst, _MAGGLASSOPTIONS* pMagGlassOptions, method pfnCallback, void* pUserData)
	{
		return LtDisExports.L_StartMagGlass((void*)hWnd, (void*)pBitmap, (void*)prcDst, (void*)pMagGlassOptions, pfnCallback, pUserData);
	}

	// Token: 0x06000242 RID: 578 RVA: 0x00004150 File Offset: 0x00003550
	internal unsafe static int L_StopMagGlass(HWND__* hWnd)
	{
		return LtDisExports.L_StopMagGlass((void*)hWnd);
	}

	// Token: 0x06000243 RID: 579 RVA: 0x00004164 File Offset: 0x00003564
	internal unsafe static int L_UpdateMagGlassRect(HWND__* hWnd, tagRECT* prcDst)
	{
		return LtDisExports.L_UpdateMagGlassRect((void*)hWnd, (void*)prcDst);
	}

	// Token: 0x06000244 RID: 580 RVA: 0x00004178 File Offset: 0x00003578
	internal unsafe static int L_UpdateMagGlassPaintFlags(HWND__* hWnd, uint uPaintFlags)
	{
		return LtDisExports.L_UpdateMagGlassPaintFlags((void*)hWnd, uPaintFlags);
	}

	// Token: 0x06000245 RID: 581 RVA: 0x0000418C File Offset: 0x0000358C
	internal unsafe static int L_UpdateMagGlass(HWND__* hWnd, uint* pColor, byte* pMaskPlane, int nMaskPlaneStart, int nMaskPlaneEnd, int bUpdateBitmap)
	{
		return LtDisExports.L_UpdateMagGlass((void*)hWnd, pColor, pMaskPlane, nMaskPlaneStart, nMaskPlaneEnd, bUpdateBitmap);
	}

	// Token: 0x06000246 RID: 582 RVA: 0x000041A8 File Offset: 0x000035A8
	internal unsafe static int L_UpdateMagGlassBitmap(HWND__* hWnd, _BITMAPHANDLE* pBitmap, int bUpdateBitmap)
	{
		return LtDisExports.L_UpdateMagGlassBitmap((void*)hWnd, (void*)pBitmap, bUpdateBitmap);
	}

	// Token: 0x06000247 RID: 583 RVA: 0x000041C0 File Offset: 0x000035C0
	internal unsafe static int L_WindowHasMagGlass(HWND__* hWnd)
	{
		return LtDisExports.L_WindowHasMagGlass((void*)hWnd);
	}

	// Token: 0x06000248 RID: 584 RVA: 0x000041D4 File Offset: 0x000035D4
	internal unsafe static int L_SetMagGlassOwnerDrawCallback(HWND__* hWnd, method pfnCallback, void* pUserData)
	{
		return LtDisExports.L_SetMagGlassOwnerDrawCallback((void*)hWnd, pfnCallback, pUserData);
	}

	// Token: 0x06000249 RID: 585 RVA: 0x000041EC File Offset: 0x000035EC
	internal unsafe static int L_SetMagGlassPaintOptions(HWND__* hWnd, _MAGGLASSPAINTOPTIONS* pMagGlassPaintOptions)
	{
		return LtDisExports.L_SetMagGlassPaintOptions((void*)hWnd, (void*)pMagGlassPaintOptions);
	}

	// Token: 0x0600024A RID: 586 RVA: 0x00004200 File Offset: 0x00003600
	internal unsafe static int L_ShowMagGlass(HWND__* hWnd, int bShowMagGlass)
	{
		return LtDisExports.L_ShowMagGlass((void*)hWnd, bShowMagGlass);
	}

	// Token: 0x0600024B RID: 587 RVA: 0x00004214 File Offset: 0x00003614
	internal unsafe static int L_SetMagGlassPos(HWND__* hWnd, int xPos, int yPos)
	{
		return LtDisExports.L_SetMagGlassPos((void*)hWnd, xPos, yPos);
	}

	// Token: 0x0600024C RID: 588 RVA: 0x0000422C File Offset: 0x0000362C
	internal unsafe static int L_UpdateMagGlassShape(HWND__* hWnd, uint uMagGlassShape, HRGN__* hMagGlassRgn)
	{
		return LtDisExports.L_UpdateMagGlassShape((void*)hWnd, uMagGlassShape, (void*)hMagGlassRgn);
	}

	// Token: 0x0600024D RID: 589 RVA: 0x00004244 File Offset: 0x00003644
	internal unsafe static int L_CreateGdiPlusPaintCallbacks(_GDIPLUSPAINTCALLBACKOPTIONS* pOptions, _BITMAPHANDLE* pBitmap, _PAINTCALLBACKDATA* pPaintCallbacks)
	{
		return LtDisExports.L_CreateGdiPlusPaintCallbacks(pOptions, pBitmap, pPaintCallbacks);
	}

	// Token: 0x0600024E RID: 590 RVA: 0x0000425C File Offset: 0x0000365C
	internal unsafe static int L_FreeGdiPlusPaintCallbacks(_PAINTCALLBACKDATA* pPaintCallbacks)
	{
		return LtDisExports.L_FreeGdiPlusPaintCallbacks(pPaintCallbacks);
	}

	// Token: 0x0600024F RID: 591 RVA: 0x0000F0C4 File Offset: 0x0000E4C4
	internal unsafe static void L_CopyMemory<unsigned\u0020char,unsigned\u0020char>(byte* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000250 RID: 592 RVA: 0x0000F0DC File Offset: 0x0000E4DC
	internal unsafe static void L_SetMemory<unsigned\u0020char>(byte* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000251 RID: 593 RVA: 0x0000F0DC File Offset: 0x0000E4DC
	internal unsafe static void L_SetMemory<struct\u0020CCITTG34>(CCITTG34* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000252 RID: 594 RVA: 0x0000F0DC File Offset: 0x0000E4DC
	internal unsafe static void L_SetMemory<struct\u0020tagRGBQUAD>(tagRGBQUAD* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000253 RID: 595 RVA: 0x00001220 File Offset: 0x00000620
	internal unsafe static int L_CompareMemory<char,char>(sbyte* dest, sbyte* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare((void*)dest, (void*)src, count);
	}

	// Token: 0x06000254 RID: 596 RVA: 0x0000FF90 File Offset: 0x0000F390
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* _getFiberPtrId();

	// Token: 0x06000255 RID: 597 RVA: 0x0000FDF0 File Offset: 0x0000F1F0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _amsg_exit(int);

	// Token: 0x06000256 RID: 598 RVA: 0x0000FE04 File Offset: 0x0000F204
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void __security_init_cookie();

	// Token: 0x06000257 RID: 599 RVA: 0x00010E20 File Offset: 0x00010220
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void Sleep(uint);

	// Token: 0x06000258 RID: 600 RVA: 0x00010E7A File Offset: 0x0001027A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowModuleLoadException(string, Exception);

	// Token: 0x06000259 RID: 601 RVA: 0x00010E68 File Offset: 0x00010268
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowModuleLoadException(string);

	// Token: 0x0600025A RID: 602 RVA: 0x00010E74 File Offset: 0x00010274
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.DoDllLanguageSupportValidation();

	// Token: 0x0600025B RID: 603 RVA: 0x00010E62 File Offset: 0x00010262
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowNestedModuleLoadException(Exception, Exception);

	// Token: 0x0600025C RID: 604 RVA: 0x00010E6E File Offset: 0x0001026E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.RegisterModuleUninitializer(EventHandler);

	// Token: 0x0600025D RID: 605 RVA: 0x00010E5C File Offset: 0x0001025C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void <CrtImplementationDetails>.DoCallBackInDefaultDomain(method, void*);

	// Token: 0x0600025E RID: 606 RVA: 0x00010E50 File Offset: 0x00010250
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _cexit();

	// Token: 0x0600025F RID: 607 RVA: 0x0000FCFC File Offset: 0x0000F0FC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _encode_pointer(void*);

	// Token: 0x06000260 RID: 608 RVA: 0x0000FDEA File Offset: 0x0000F1EA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _decode_pointer(void*);

	// Token: 0x06000261 RID: 609 RVA: 0x0000FDE4 File Offset: 0x0000F1E4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _encoded_null();

	// Token: 0x06000262 RID: 610 RVA: 0x00010E56 File Offset: 0x00010256
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int __FrameUnwindFilter(_EXCEPTION_POINTERS*);

	// Token: 0x06000263 RID: 611 RVA: 0x00004270 File Offset: 0x00003670
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltInfoFAX(_INFODISPATCH*);

	// Token: 0x06000264 RID: 612 RVA: 0x00004680 File Offset: 0x00003A80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltSaveFAX(_SAVEDISPATCH*);

	// Token: 0x06000265 RID: 613 RVA: 0x00004760 File Offset: 0x00003B60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltLoadFAX(_LOADDISPATCH*);

	// Token: 0x06000266 RID: 614 RVA: 0x00010E44 File Offset: 0x00010244
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int wcscpy_s(char*, ulong, char*);

	// Token: 0x06000267 RID: 615 RVA: 0x0000CB70 File Offset: 0x0000BF70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SaveRawFax(_SAVEDISPATCH*, L_HFILE__*, _BITMAPHANDLE*, int, int, uint, method, void*, uint*, uint, method, void*);

	// Token: 0x06000268 RID: 616 RVA: 0x0000CFF0 File Offset: 0x0000C3F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadRawFax(_LOADDISPATCH*, L_HFILE__*, _LOADINFO*, _FILEINFO*, _BITMAPHANDLE*, method, int, void*);

	// Token: 0x06000269 RID: 617 RVA: 0x0000D750 File Offset: 0x0000CB50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltSaveBufferFAX(byte*, tagBITMAPINFOHEADER*, byte*, ulong*, int, uint, uint, byte*, int);

	// Token: 0x0600026A RID: 618 RVA: 0x0000D8F0 File Offset: 0x0000CCF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltLoadBufferFAX(byte*, ulong, byte*, int, int, int, uint, void*, uint);

	// Token: 0x0600026B RID: 619 RVA: 0x0000DC70 File Offset: 0x0000D070
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadTiledFax(_LOADDISPATCH*, L_HFILE__*, _LOADINFO*, _FAXTILEINFO*, _FILEINFO*, _BITMAPHANDLE*, method, int, void*, byte*);

	// Token: 0x0600026C RID: 620 RVA: 0x0000EAB0 File Offset: 0x0000DEB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SaveTiledFax(_SAVEDISPATCH*, L_HFILE__*, _BITMAPHANDLE*, _FAXTILEINFO*, byte*, uint, int, int, uint, method, void*, uint*, uint);

	// Token: 0x0600026D RID: 621 RVA: 0x00010E4A File Offset: 0x0001024A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int printf(sbyte*, __arglist);

	// Token: 0x04000001 RID: 1 RVA: 0x000151F0 File Offset: 0x00012FF0
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_z;

	// Token: 0x04000002 RID: 2 RVA: 0x000151F8 File Offset: 0x00012FF8
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_a;

	// Token: 0x04000003 RID: 3
	[FixedAddressValueType]
	internal static Progress.State ?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000004 RID: 4 RVA: 0x000151B8 File Offset: 0x00012FB8
	internal static method ?InitializedVtables$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000005 RID: 5
	[FixedAddressValueType]
	internal static bool ?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA;

	// Token: 0x04000006 RID: 6 RVA: 0x000151B0 File Offset: 0x00012FB0
	internal static method ?IsDefaultDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000007 RID: 7 RVA: 0x00015198 File Offset: 0x00012F98
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_a;

	// Token: 0x04000008 RID: 8
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000009 RID: 9 RVA: 0x000151D0 File Offset: 0x00012FD0
	internal static method ?InitializedPerAppDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x0400000A RID: 10 RVA: 0x000151D8 File Offset: 0x00012FD8
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_z;

	// Token: 0x0400000B RID: 11
	[FixedAddressValueType]
	internal static Progress.State ?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x0400000C RID: 12 RVA: 0x000151C0 File Offset: 0x00012FC0
	internal static method ?InitializedNative$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x0400000D RID: 13 RVA: 0x00015200 File Offset: 0x00013000
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_z;

	// Token: 0x0400000E RID: 14
	[FixedAddressValueType]
	internal static int ?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x0400000F RID: 15 RVA: 0x000151A8 File Offset: 0x00012FA8
	internal static method ?Uninitialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000010 RID: 16
	[FixedAddressValueType]
	internal static int ?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x04000011 RID: 17 RVA: 0x000151A0 File Offset: 0x00012FA0
	internal static method ?Initialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000012 RID: 18 RVA: 0x0004B963 File Offset: 0x00049763
	internal static bool ?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000013 RID: 19
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000014 RID: 20 RVA: 0x0004B960 File Offset: 0x00049760
	internal static bool ?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000015 RID: 21 RVA: 0x0004B961 File Offset: 0x00049761
	internal static bool ?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000016 RID: 22 RVA: 0x0004B95C File Offset: 0x0004975C
	internal static int ?Count@AllDomains@<CrtImplementationDetails>@@2HA;

	// Token: 0x04000017 RID: 23 RVA: 0x0001521C File Offset: 0x0001301C
	internal static uint ?ProcessAttach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x04000018 RID: 24 RVA: 0x00015220 File Offset: 0x00013020
	internal static uint ?ThreadAttach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x04000019 RID: 25 RVA: 0x0004201C File Offset: 0x0003FE1C
	internal static TriBool.State ?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x0400001A RID: 26 RVA: 0x00015218 File Offset: 0x00013018
	internal static uint ?ProcessDetach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001B RID: 27 RVA: 0x00015224 File Offset: 0x00013024
	internal static uint ?ThreadDetach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001C RID: 28 RVA: 0x00015228 File Offset: 0x00013028
	internal static uint ?ProcessVerifier@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001D RID: 29 RVA: 0x00042018 File Offset: 0x0003FE18
	internal static TriBool.State ?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x0400001E RID: 30 RVA: 0x0004B962 File Offset: 0x00049762
	internal static bool ?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x0400001F RID: 31 RVA: 0x000151E0 File Offset: 0x00012FE0
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_a;

	// Token: 0x04000020 RID: 32 RVA: 0x000151C8 File Offset: 0x00012FC8
	internal static method ?InitializedPerProcess$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000021 RID: 33 RVA: 0x00042028 File Offset: 0x0003FE28
	public static method __m2mep@?IsInDllMain@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000022 RID: 34 RVA: 0x00042038 File Offset: 0x0003FE38
	public static method __m2mep@?IsInProcessAttach@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000023 RID: 35 RVA: 0x00042048 File Offset: 0x0003FE48
	public static method __m2mep@?IsInProcessDetach@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000024 RID: 36 RVA: 0x00042058 File Offset: 0x0003FE58
	public static method __m2mep@?IsInVcclrit@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000025 RID: 37 RVA: 0x00042068 File Offset: 0x0003FE68
	public static method __m2mep@?IsSafeForManagedCode@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000026 RID: 38 RVA: 0x00042078 File Offset: 0x0003FE78
	public static method __m2mep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000027 RID: 39 RVA: 0x00042088 File Offset: 0x0003FE88
	public static method __m2mep@?HasPerProcess@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000028 RID: 40 RVA: 0x00042098 File Offset: 0x0003FE98
	public static method __m2mep@?HasNative@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000029 RID: 41 RVA: 0x000420A8 File Offset: 0x0003FEA8
	public static method __m2mep@?NeedsInitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x0400002A RID: 42 RVA: 0x000420B8 File Offset: 0x0003FEB8
	public static method __m2mep@?NeedsUninitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x0400002B RID: 43 RVA: 0x000420C8 File Offset: 0x0003FEC8
	public static method __m2mep@?Initialize@DefaultDomain@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x0400002C RID: 44 RVA: 0x00042168 File Offset: 0x0003FF68
	public static method __m2mep@?InitializeVtables@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002D RID: 45 RVA: 0x00042178 File Offset: 0x0003FF78
	public static method __m2mep@?InitializeDefaultAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002E RID: 46 RVA: 0x00042188 File Offset: 0x0003FF88
	public static method __m2mep@?InitializeNative@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002F RID: 47 RVA: 0x00042198 File Offset: 0x0003FF98
	public static method __m2mep@?InitializePerProcess@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000030 RID: 48 RVA: 0x000421A8 File Offset: 0x0003FFA8
	public static method __m2mep@?InitializePerAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000031 RID: 49 RVA: 0x000421B8 File Offset: 0x0003FFB8
	public static method __m2mep@?InitializeUninitializer@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000032 RID: 50 RVA: 0x000421C8 File Offset: 0x0003FFC8
	public static method __m2mep@?_Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000033 RID: 51 RVA: 0x000420D8 File Offset: 0x0003FED8
	public static method __m2mep@?UninitializeAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000034 RID: 52 RVA: 0x000420E8 File Offset: 0x0003FEE8
	public static method __m2mep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000035 RID: 53 RVA: 0x000420F8 File Offset: 0x0003FEF8
	public static method __m2mep@?UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000036 RID: 54 RVA: 0x00042108 File Offset: 0x0003FF08
	public static method __m2mep@?DomainUnload@LanguageSupport@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@PE$AAVEventArgs@4@@Z;

	// Token: 0x04000037 RID: 55 RVA: 0x00042118 File Offset: 0x0003FF18
	public static method __m2mep@?Cleanup@LanguageSupport@<CrtImplementationDetails>@@$$FAEAMXPE$AAVException@System@@@Z;

	// Token: 0x04000038 RID: 56 RVA: 0x000421D8 File Offset: 0x0003FFD8
	public static method __m2mep@?Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FQEAAXXZ;

	// Token: 0x04000039 RID: 57 RVA: 0x00042208 File Offset: 0x00040008
	public static method cctor@@$$FYMXXZ;

	// Token: 0x0400003A RID: 58 RVA: 0x000421E8 File Offset: 0x0003FFE8
	public static method __m2mep@??0LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ;

	// Token: 0x0400003B RID: 59 RVA: 0x000421F8 File Offset: 0x0003FFF8
	public static method __m2mep@??1LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ;

	// Token: 0x0400003C RID: 60 RVA: 0x00042128 File Offset: 0x0003FF28
	public static method __m2mep@??0?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ;

	// Token: 0x0400003D RID: 61 RVA: 0x00042138 File Offset: 0x0003FF38
	public static method __m2mep@??1?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ;

	// Token: 0x0400003E RID: 62 RVA: 0x00042148 File Offset: 0x0003FF48
	public static method __m2mep@??4?$gcroot@PE$AAVString@System@@@@$$FQEAMAEAU0@PE$AAVString@System@@@Z;

	// Token: 0x0400003F RID: 63 RVA: 0x00042158 File Offset: 0x0003FF58
	public static method __m2mep@??B?$gcroot@PE$AAVString@System@@@@$$FQEBMPE$AAVString@System@@XZ;

	// Token: 0x04000040 RID: 64 RVA: 0x00015230 File Offset: 0x00013030
	public unsafe static int** __unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000041 RID: 65 RVA: 0x00015238 File Offset: 0x00013038
	public unsafe static int** __unep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000042 RID: 66
	[FixedAddressValueType]
	internal static ulong __exit_list_size_app_domain;

	// Token: 0x04000043 RID: 67
	[FixedAddressValueType]
	internal unsafe static method* __onexitbegin_app_domain;

	// Token: 0x04000044 RID: 68 RVA: 0x0004BB48 File Offset: 0x00049948
	internal static ulong __exit_list_size;

	// Token: 0x04000045 RID: 69
	[FixedAddressValueType]
	internal unsafe static method* __onexitend_app_domain;

	// Token: 0x04000046 RID: 70 RVA: 0x0004BB38 File Offset: 0x00049938
	internal unsafe static method* __onexitbegin_m;

	// Token: 0x04000047 RID: 71 RVA: 0x0004BB40 File Offset: 0x00049940
	internal unsafe static method* __onexitend_m;

	// Token: 0x04000048 RID: 72
	[FixedAddressValueType]
	internal static int ?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA;

	// Token: 0x04000049 RID: 73
	[FixedAddressValueType]
	internal unsafe static void* ?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA;

	// Token: 0x0400004A RID: 74 RVA: 0x00042250 File Offset: 0x00040050
	public static method __m2mep@?_handle@AtExitLock@<CrtImplementationDetails>@@$$FCMPE$AAVGCHandle@InteropServices@Runtime@System@@XZ;

	// Token: 0x0400004B RID: 75 RVA: 0x00042350 File Offset: 0x00040150
	public static method __m2mep@?_lock_Construct@AtExitLock@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@@Z;

	// Token: 0x0400004C RID: 76 RVA: 0x00042260 File Offset: 0x00040060
	public static method __m2mep@?_lock_Set@AtExitLock@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@@Z;

	// Token: 0x0400004D RID: 77 RVA: 0x00042270 File Offset: 0x00040070
	public static method __m2mep@?_lock_Get@AtExitLock@<CrtImplementationDetails>@@$$FCMPE$AAVObject@System@@XZ;

	// Token: 0x0400004E RID: 78 RVA: 0x00042280 File Offset: 0x00040080
	public static method __m2mep@?_lock_Destruct@AtExitLock@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x0400004F RID: 79 RVA: 0x00042290 File Offset: 0x00040090
	public static method __m2mep@?IsInitialized@AtExitLock@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000050 RID: 80 RVA: 0x00042360 File Offset: 0x00040160
	public static method __m2mep@?AddRef@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000051 RID: 81 RVA: 0x000422A0 File Offset: 0x000400A0
	public static method __m2mep@?RemoveRef@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000052 RID: 82 RVA: 0x000422B0 File Offset: 0x000400B0
	public static method __m2mep@?Enter@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000053 RID: 83 RVA: 0x000422C0 File Offset: 0x000400C0
	public static method __m2mep@?Exit@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000054 RID: 84 RVA: 0x000422D0 File Offset: 0x000400D0
	public static method __m2mep@?__global_lock@?A0xc4a6f7f0@@$$FYA_NXZ;

	// Token: 0x04000055 RID: 85 RVA: 0x000422E0 File Offset: 0x000400E0
	public static method __m2mep@?__global_unlock@?A0xc4a6f7f0@@$$FYA_NXZ;

	// Token: 0x04000056 RID: 86 RVA: 0x00042370 File Offset: 0x00040170
	public static method __m2mep@?__alloc_global_lock@?A0xc4a6f7f0@@$$FYA_NXZ;

	// Token: 0x04000057 RID: 87 RVA: 0x000422F0 File Offset: 0x000400F0
	public static method __m2mep@?__dealloc_global_lock@?A0xc4a6f7f0@@$$FYAXXZ;

	// Token: 0x04000058 RID: 88 RVA: 0x00042300 File Offset: 0x00040100
	public static method __m2mep@?_atexit_helper@@$$J0YMHP6MXXZPEA_KPEAPEAP6MXXZ2@Z;

	// Token: 0x04000059 RID: 89 RVA: 0x00042310 File Offset: 0x00040110
	public static method __m2mep@?_exit_callback@@$$J0YMXXZ;

	// Token: 0x0400005A RID: 90 RVA: 0x00042380 File Offset: 0x00040180
	public static method __m2mep@?_initatexit_m@@$$J0YMHXZ;

	// Token: 0x0400005B RID: 91 RVA: 0x00042390 File Offset: 0x00040190
	public static method __m2mep@?_onexit_m@@$$J0YMP6MHXZP6MHXZ@Z;

	// Token: 0x0400005C RID: 92 RVA: 0x00042320 File Offset: 0x00040120
	public static method __m2mep@?_atexit_m@@$$J0YMHP6MXXZ@Z;

	// Token: 0x0400005D RID: 93 RVA: 0x000423A0 File Offset: 0x000401A0
	public static method __m2mep@?_initatexit_app_domain@@$$J0YMHXZ;

	// Token: 0x0400005E RID: 94 RVA: 0x00042330 File Offset: 0x00040130
	public static method __m2mep@?_app_exit_callback@@$$J0YMXXZ;

	// Token: 0x0400005F RID: 95 RVA: 0x000423B0 File Offset: 0x000401B0
	public static method __m2mep@?_onexit_m_appdomain@@$$J0YMP6MHXZP6MHXZ@Z;

	// Token: 0x04000060 RID: 96 RVA: 0x00042340 File Offset: 0x00040140
	public static method __m2mep@?_atexit_m_appdomain@@$$J0YMHP6MXXZ@Z;

	// Token: 0x04000061 RID: 97 RVA: 0x000423C0 File Offset: 0x000401C0
	public static method __m2mep@?_initterm_e@@$$FYMHPEAP6AHXZ0@Z;

	// Token: 0x04000062 RID: 98 RVA: 0x000423D0 File Offset: 0x000401D0
	public static method __m2mep@?_initterm@@$$FYMXPEAP6AXXZ0@Z;

	// Token: 0x04000063 RID: 99 RVA: 0x000423E0 File Offset: 0x000401E0
	public static method __m2mep@?Handle@ThisModule@<CrtImplementationDetails>@@$$FCM?AVModuleHandle@System@@XZ;

	// Token: 0x04000064 RID: 100 RVA: 0x00042400 File Offset: 0x00040200
	public static method __m2mep@?_initterm_m@@$$FYMXPEBQ6MPEBXXZ0@Z;

	// Token: 0x04000065 RID: 101 RVA: 0x000423F0 File Offset: 0x000401F0
	public static method __m2mep@??$ResolveMethod@$$A6MPEBXXZ@ThisModule@<CrtImplementationDetails>@@$$FSMP6MPEBXXZP6MPEBXXZ@Z;

	// Token: 0x04000066 RID: 102 RVA: 0x00042410 File Offset: 0x00040210
	public static method __m2mep@?___CxxCallUnwindDtor@@$$J0YMXP6MXPEAX@Z0@Z;

	// Token: 0x04000067 RID: 103 RVA: 0x00042420 File Offset: 0x00040220
	public static method __m2mep@?___CxxCallUnwindDelDtor@@$$J0YMXP6MXPEAX@Z0@Z;

	// Token: 0x04000068 RID: 104 RVA: 0x00042430 File Offset: 0x00040230
	public static method __m2mep@?___CxxCallUnwindVecDtor@@$$J0YMXP6MXPEAX_KHP6MX0@Z@Z01H2@Z;

	// Token: 0x04000069 RID: 105 RVA: 0x00015288 File Offset: 0x00013088
	internal static $ArrayType$$$BY0P@$$CBD ??_C@_0P@GHFPNOJB@bad?5allocation?$AA@;

	// Token: 0x0400006A RID: 106 RVA: 0x0004C188 File Offset: 0x00049F88
	internal static double LT_NaN;

	// Token: 0x0400006B RID: 107 RVA: 0x00015388 File Offset: 0x00013188
	internal static $ArrayType$$$BY01$$CBI _mynan;

	// Token: 0x0400006C RID: 108 RVA: 0x000151E8 File Offset: 0x00012FE8
	internal static method LT_NaN$initializer$;

	// Token: 0x0400006D RID: 109 RVA: 0x0004BFB0 File Offset: 0x00049DB0
	internal static int __@@_PchSym_@00@UyowUBIUCCEUhlfixvhUovzwBFUwlgmvgUurogvihUuzcUcGEivovzhvBJCAAIUhgwzucOlyq@;

	// Token: 0x0400006E RID: 110 RVA: 0x000496E0 File Offset: 0x000474E0
	internal unsafe static sbyte* _bad_alloc_Message;

	// Token: 0x0400006F RID: 111 RVA: 0x0004B760 File Offset: 0x00049560
	public static method __m2mep@?L_GetScreenDpiX@@$$J0YAHXZ;

	// Token: 0x04000070 RID: 112 RVA: 0x0004B750 File Offset: 0x00049550
	public static method __m2mep@?L_GetScreenDpiY@@$$J0YAHXZ;

	// Token: 0x04000071 RID: 113 RVA: 0x0004B740 File Offset: 0x00049540
	public static method __m2mep@?L_MemoryCopy@@$$J0YAPEAXPEAXPEBX_K@Z;

	// Token: 0x04000072 RID: 114 RVA: 0x0004B730 File Offset: 0x00049530
	public static method __m2mep@?L_MemoryMove@@$$J0YAXPEAXPEBX_K@Z;

	// Token: 0x04000073 RID: 115 RVA: 0x0004B720 File Offset: 0x00049520
	public static method __m2mep@?L_MemoryCompare@@$$J0YAHPEBX0_K@Z;

	// Token: 0x04000074 RID: 116 RVA: 0x0004B710 File Offset: 0x00049510
	public static method __m2mep@?L_MemoryCompareI@@$$J0YAHPEBX0_K@Z;

	// Token: 0x04000075 RID: 117 RVA: 0x0004B700 File Offset: 0x00049500
	public static method __m2mep@?L_MemorySet@@$$J0YAXPEAXH_K@Z;

	// Token: 0x04000076 RID: 118 RVA: 0x0004B6F0 File Offset: 0x000494F0
	public static method __m2mep@?L_MemoryChr@@$$J0YAPEBXPEBXH_K@Z;

	// Token: 0x04000077 RID: 119 RVA: 0x0004B6E0 File Offset: 0x000494E0
	public static method __m2mep@?L_GlobalAlloc@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x04000078 RID: 120 RVA: 0x0004B6D0 File Offset: 0x000494D0
	public static method __m2mep@?L_GlobalAllocInit@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x04000079 RID: 121 RVA: 0x0004B6C0 File Offset: 0x000494C0
	public static method __m2mep@?L_GlobalRealloc@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007A RID: 122 RVA: 0x0004B6B0 File Offset: 0x000494B0
	public static method __m2mep@?L_GlobalFree@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x0400007B RID: 123 RVA: 0x0004B6A0 File Offset: 0x000494A0
	public static method __m2mep@?L_LocalAlloc@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x0400007C RID: 124 RVA: 0x0004B690 File Offset: 0x00049490
	public static method __m2mep@?L_LocalAllocInit@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x0400007D RID: 125 RVA: 0x0004B680 File Offset: 0x00049480
	public static method __m2mep@?L_LocalRealloc@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007E RID: 126 RVA: 0x0004B670 File Offset: 0x00049470
	public static method __m2mep@?L_LocalReallocInit@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007F RID: 127 RVA: 0x0004B660 File Offset: 0x00049460
	public static method __m2mep@?L_LocalFree@@$$J0YAXPEAXHPEB_W@Z;

	// Token: 0x04000080 RID: 128 RVA: 0x0004B650 File Offset: 0x00049450
	public static method __m2mep@?L_OsAllocHandle@@$$J0YAPEAXI_KHPEB_W@Z;

	// Token: 0x04000081 RID: 129 RVA: 0x0004B640 File Offset: 0x00049440
	public static method __m2mep@?L_OsAllocHandleInit@@$$J0YAPEAXI_KHPEB_W@Z;

	// Token: 0x04000082 RID: 130 RVA: 0x0004B630 File Offset: 0x00049430
	public static method __m2mep@?L_OsReallocHandle@@$$J0YAPEAXPEAX_KIHPEB_W@Z;

	// Token: 0x04000083 RID: 131 RVA: 0x0004B620 File Offset: 0x00049420
	public static method __m2mep@?L_OsLockHandle@@$$J0YAPEAXPEAX@Z;

	// Token: 0x04000084 RID: 132 RVA: 0x0004B610 File Offset: 0x00049410
	public static method __m2mep@?L_OsUnlockHandle@@$$J0YAHPEAX@Z;

	// Token: 0x04000085 RID: 133 RVA: 0x0004B600 File Offset: 0x00049400
	public static method __m2mep@?L_OsFreeHandle@@$$J0YAPEAXPEAXHPEB_W@Z;

	// Token: 0x04000086 RID: 134 RVA: 0x0004B5F0 File Offset: 0x000493F0
	public static method __m2mep@?L_ResourceLogStart@@$$J0YAXI@Z;

	// Token: 0x04000087 RID: 135 RVA: 0x0004B5E0 File Offset: 0x000493E0
	public static method __m2mep@?L_ResourceLogStop@@$$J0YAXPEB_W@Z;

	// Token: 0x04000088 RID: 136 RVA: 0x0004B5D0 File Offset: 0x000493D0
	public static method __m2mep@?L_ResourceLog@@$$J0YAXW4RESOURCE_LOG_TYPE@@_KIIIHPEB_W@Z;

	// Token: 0x04000089 RID: 137 RVA: 0x0004B5C0 File Offset: 0x000493C0
	public static method __m2mep@?L_ResourceAdd@@$$J0YAXW4RESOURCE_TYPE@@PEAXHPEB_W@Z;

	// Token: 0x0400008A RID: 138 RVA: 0x0004B5B0 File Offset: 0x000493B0
	public static method __m2mep@?L_ResourceRemove@@$$J0YAXW4RESOURCE_TYPE@@PEAXHPEB_W@Z;

	// Token: 0x0400008B RID: 139 RVA: 0x0004B5A0 File Offset: 0x000493A0
	public static method __m2mep@?L_ResourceLeakDetect@@$$J0YAXH@Z;

	// Token: 0x0400008C RID: 140 RVA: 0x0004B590 File Offset: 0x00049390
	public static method __m2mep@?L_ResourceLeakReport@@$$J0YAXPEB_W@Z;

	// Token: 0x0400008D RID: 141 RVA: 0x0004B580 File Offset: 0x00049380
	public static method __m2mep@?L_Setlocale@@$$FYAPEADHPEBD@Z;

	// Token: 0x0400008E RID: 142 RVA: 0x0004B570 File Offset: 0x00049370
	public static method __m2mep@?L_WinCreateDCA@@$$J0YAPEAUHDC__@@PEBD00PEBU_devicemodeA@@HPEB_W@Z;

	// Token: 0x0400008F RID: 143 RVA: 0x0004B560 File Offset: 0x00049360
	public static method __m2mep@?L_WinCreateDCW@@$$J0YAPEAUHDC__@@PEB_W00PEBU_devicemodeW@@H0@Z;

	// Token: 0x04000090 RID: 144 RVA: 0x0004B550 File Offset: 0x00049350
	public static method __m2mep@?L_WinCreateCompatibleDC@@$$J0YAPEAUHDC__@@PEAU1@HPEB_W@Z;

	// Token: 0x04000091 RID: 145 RVA: 0x0004B540 File Offset: 0x00049340
	public static method __m2mep@?L_WinDeleteDC@@$$J0YAHPEAUHDC__@@HPEB_W@Z;

	// Token: 0x04000092 RID: 146 RVA: 0x0004B530 File Offset: 0x00049330
	public static method __m2mep@?L_WinGetDC@@$$J0YAPEAUHDC__@@PEAUHWND__@@HPEB_W@Z;

	// Token: 0x04000093 RID: 147 RVA: 0x0004B520 File Offset: 0x00049320
	public static method __m2mep@?L_WinGetDCEx@@$$J0YAPEAUHDC__@@PEAUHWND__@@PEAUHRGN__@@IHPEB_W@Z;

	// Token: 0x04000094 RID: 148 RVA: 0x0004B510 File Offset: 0x00049310
	public static method __m2mep@?L_WinGetWindowDC@@$$J0YAPEAUHDC__@@PEAUHWND__@@HPEB_W@Z;

	// Token: 0x04000095 RID: 149 RVA: 0x0004B500 File Offset: 0x00049300
	public static method __m2mep@?L_WinReleaseDC@@$$J0YAHPEAUHWND__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x04000096 RID: 150 RVA: 0x0004B4F0 File Offset: 0x000492F0
	public static method __m2mep@?L_WinDeleteObject@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x04000097 RID: 151 RVA: 0x0004B4E0 File Offset: 0x000492E0
	public static method __m2mep@?L_WinCreateBitmap@@$$J0YAPEAUHBITMAP__@@HHIIPEBXHPEB_W@Z;

	// Token: 0x04000098 RID: 152 RVA: 0x0004B4D0 File Offset: 0x000492D0
	public static method __m2mep@?L_WinCreateBitmapIndirect@@$$J0YAPEAUHBITMAP__@@PEBUtagBITMAP@@HPEB_W@Z;

	// Token: 0x04000099 RID: 153 RVA: 0x0004B4C0 File Offset: 0x000492C0
	public static method __m2mep@?L_WinCreateCompatibleBitmap@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@HHHPEB_W@Z;

	// Token: 0x0400009A RID: 154 RVA: 0x0004B4B0 File Offset: 0x000492B0
	public static method __m2mep@?L_WinCreateDIBitmap@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEBUtagBITMAPINFOHEADER@@IPEBXPEBUtagBITMAPINFO@@IHPEB_W@Z;

	// Token: 0x0400009B RID: 155 RVA: 0x0004B4A0 File Offset: 0x000492A0
	public static method __m2mep@?L_WinCreateDIBSection@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEBUtagBITMAPINFO@@IPEAPEAXPEAXIHPEB_W@Z;

	// Token: 0x0400009C RID: 156 RVA: 0x0004B490 File Offset: 0x00049290
	public static method __m2mep@?L_WinLoadBitmapA@@$$J0YAPEAUHBITMAP__@@PEAUHINSTANCE__@@PEBDHPEB_W@Z;

	// Token: 0x0400009D RID: 157 RVA: 0x0004B480 File Offset: 0x00049280
	public static method __m2mep@?L_WinLoadBitmapW@@$$J0YAPEAUHBITMAP__@@PEAUHINSTANCE__@@PEB_WH1@Z;

	// Token: 0x0400009E RID: 158 RVA: 0x0004B470 File Offset: 0x00049270
	public static method __m2mep@?L_WinLoadImageA@@$$J0YAPEAXPEAUHINSTANCE__@@PEBDIHHIHPEB_W@Z;

	// Token: 0x0400009F RID: 159 RVA: 0x0004B460 File Offset: 0x00049260
	public static method __m2mep@?L_WinLoadImageW@@$$J0YAPEAXPEAUHINSTANCE__@@PEB_WIHHIH1@Z;

	// Token: 0x040000A0 RID: 160 RVA: 0x0004B450 File Offset: 0x00049250
	public static method __m2mep@?L_WinCreatePen@@$$J0YAPEAUHPEN__@@HHKHPEB_W@Z;

	// Token: 0x040000A1 RID: 161 RVA: 0x0004B440 File Offset: 0x00049240
	public static method __m2mep@?L_WinCreatePenIndirect@@$$J0YAPEAUHPEN__@@PEBUtagLOGPEN@@HPEB_W@Z;

	// Token: 0x040000A2 RID: 162 RVA: 0x0004B430 File Offset: 0x00049230
	public static method __m2mep@?L_WinExtCreatePen@@$$J0YAPEAUHPEN__@@IIPEBUtagLOGBRUSH@@IPEBIHPEB_W@Z;

	// Token: 0x040000A3 RID: 163 RVA: 0x0004B420 File Offset: 0x00049220
	public static method __m2mep@?L_WinCreateBrushIndirect@@$$J0YAPEAUHBRUSH__@@PEBUtagLOGBRUSH@@HPEB_W@Z;

	// Token: 0x040000A4 RID: 164 RVA: 0x0004B410 File Offset: 0x00049210
	public static method __m2mep@?L_WinCreateDIBPatternBrushPt@@$$J0YAPEAUHBRUSH__@@PEBXIHPEB_W@Z;

	// Token: 0x040000A5 RID: 165 RVA: 0x0004B400 File Offset: 0x00049200
	public static method __m2mep@?L_WinCreateHatchBrush@@$$J0YAPEAUHBRUSH__@@HKHPEB_W@Z;

	// Token: 0x040000A6 RID: 166 RVA: 0x0004B3F0 File Offset: 0x000491F0
	public static method __m2mep@?L_WinCreatePatternBrush@@$$J0YAPEAUHBRUSH__@@PEAUHBITMAP__@@HPEB_W@Z;

	// Token: 0x040000A7 RID: 167 RVA: 0x0004B3E0 File Offset: 0x000491E0
	public static method __m2mep@?L_WinCreateSolidBrush@@$$J0YAPEAUHBRUSH__@@KHPEB_W@Z;

	// Token: 0x040000A8 RID: 168 RVA: 0x0004B3D0 File Offset: 0x000491D0
	public static method __m2mep@?L_WinCreatePalette@@$$J0YAPEAUHPALETTE__@@PEBUtagLOGPALETTE@@HPEB_W@Z;

	// Token: 0x040000A9 RID: 169 RVA: 0x0004B3C0 File Offset: 0x000491C0
	public static method __m2mep@?L_WinCreateFontA@@$$J0YAPEAUHFONT__@@HHHHHIIIIIIIIPEBDHPEB_W@Z;

	// Token: 0x040000AA RID: 170 RVA: 0x0004B3B0 File Offset: 0x000491B0
	public static method __m2mep@?L_WinCreateFontW@@$$J0YAPEAUHFONT__@@HHHHHIIIIIIIIPEB_WH0@Z;

	// Token: 0x040000AB RID: 171 RVA: 0x0004B3A0 File Offset: 0x000491A0
	public static method __m2mep@?L_WinCreateFontIndirectA@@$$J0YAPEAUHFONT__@@PEBUtagLOGFONTA@@HPEB_W@Z;

	// Token: 0x040000AC RID: 172 RVA: 0x0004B390 File Offset: 0x00049190
	public static method __m2mep@?L_WinCreateFontIndirectW@@$$J0YAPEAUHFONT__@@PEBUtagLOGFONTW@@HPEB_W@Z;

	// Token: 0x040000AD RID: 173 RVA: 0x0004B380 File Offset: 0x00049180
	public static method __m2mep@?L_WinCreateEllipticRgn@@$$J0YAPEAUHRGN__@@HHHHHPEB_W@Z;

	// Token: 0x040000AE RID: 174 RVA: 0x0004B370 File Offset: 0x00049170
	public static method __m2mep@?L_WinCreateEllipticRgnIndirect@@$$J0YAPEAUHRGN__@@PEBUtagRECT@@HPEB_W@Z;

	// Token: 0x040000AF RID: 175 RVA: 0x0004B360 File Offset: 0x00049160
	public static method __m2mep@?L_WinCreatePolygonRgn@@$$J0YAPEAUHRGN__@@PEBUtagPOINT@@HHHPEB_W@Z;

	// Token: 0x040000B0 RID: 176 RVA: 0x0004B350 File Offset: 0x00049150
	public static method __m2mep@?L_WinCreatePolyPolygonRgn@@$$J0YAPEAUHRGN__@@PEBUtagPOINT@@PEBHHHHPEB_W@Z;

	// Token: 0x040000B1 RID: 177 RVA: 0x0004B340 File Offset: 0x00049140
	public static method __m2mep@?L_WinCreateRectRgn@@$$J0YAPEAUHRGN__@@HHHHHPEB_W@Z;

	// Token: 0x040000B2 RID: 178 RVA: 0x0004B330 File Offset: 0x00049130
	public static method __m2mep@?L_WinCreateRectRgnIndirect@@$$J0YAPEAUHRGN__@@PEBUtagRECT@@HPEB_W@Z;

	// Token: 0x040000B3 RID: 179 RVA: 0x0004B320 File Offset: 0x00049120
	public static method __m2mep@?L_WinCreateRoundRectRgn@@$$J0YAPEAUHRGN__@@HHHHHHHPEB_W@Z;

	// Token: 0x040000B4 RID: 180 RVA: 0x0004B310 File Offset: 0x00049110
	public static method __m2mep@?L_WinExtCreateRegion@@$$J0YAPEAUHRGN__@@PEBUtagXFORM@@IPEBU_RGNDATA@@HPEB_W@Z;

	// Token: 0x040000B5 RID: 181 RVA: 0x0004B300 File Offset: 0x00049100
	public static method __m2mep@?L_WinPathToRegion@@$$J0YAPEAUHRGN__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000B6 RID: 182 RVA: 0x0004B2F0 File Offset: 0x000490F0
	public static method __m2mep@?L_WinCloseHandle@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x040000B7 RID: 183 RVA: 0x0004B2E0 File Offset: 0x000490E0
	public static method __m2mep@?L_WinCreateWindowExA@@$$J0YAPEAUHWND__@@IPEBD0IHHHHPEAU1@PEAUHMENU__@@PEAUHINSTANCE__@@PEAXHPEB_W@Z;

	// Token: 0x040000B8 RID: 184 RVA: 0x0004B2D0 File Offset: 0x000490D0
	public static method __m2mep@?L_WinCreateWindowExW@@$$J0YAPEAUHWND__@@IPEB_W0IHHHHPEAU1@PEAUHMENU__@@PEAUHINSTANCE__@@PEAXH0@Z;

	// Token: 0x040000B9 RID: 185 RVA: 0x0004B2C0 File Offset: 0x000490C0
	public static method __m2mep@?L_WinDestroyWindow@@$$J0YAHPEAUHWND__@@HPEB_W@Z;

	// Token: 0x040000BA RID: 186 RVA: 0x0004B2B0 File Offset: 0x000490B0
	public static method __m2mep@?L_WinCreateDialogIndirectParamA@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBUDLGTEMPLATE@@PEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BB RID: 187 RVA: 0x0004B2A0 File Offset: 0x000490A0
	public static method __m2mep@?L_WinCreateDialogIndirectParamW@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBUDLGTEMPLATE@@PEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BC RID: 188 RVA: 0x0004B290 File Offset: 0x00049090
	public static method __m2mep@?L_WinCreateDialogParamA@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBDPEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BD RID: 189 RVA: 0x0004B280 File Offset: 0x00049080
	public static method __m2mep@?L_WinCreateDialogParamW@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEB_WPEAU1@P6A_J2I_K_J@Z4H1@Z;

	// Token: 0x040000BE RID: 190 RVA: 0x0004B270 File Offset: 0x00049070
	public static method __m2mep@?L_WinCreateFileA@@$$J0YAPEAXPEBDIIPEAU_SECURITY_ATTRIBUTES@@IIPEAXHPEB_W@Z;

	// Token: 0x040000BF RID: 191 RVA: 0x0004B260 File Offset: 0x00049060
	public static method __m2mep@?L_WinCreateFileW@@$$J0YAPEAXPEB_WIIPEAU_SECURITY_ATTRIBUTES@@IIPEAXH0@Z;

	// Token: 0x040000C0 RID: 192 RVA: 0x0004B250 File Offset: 0x00049050
	public static method __m2mep@?L_WinCreateFileMappingA@@$$J0YAPEAXPEAXPEAU_SECURITY_ATTRIBUTES@@IIIPEBDHPEB_W@Z;

	// Token: 0x040000C1 RID: 193 RVA: 0x0004B240 File Offset: 0x00049040
	public static method __m2mep@?L_WinCreateFileMappingW@@$$J0YAPEAXPEAXPEAU_SECURITY_ATTRIBUTES@@IIIPEB_WH2@Z;

	// Token: 0x040000C2 RID: 194 RVA: 0x0004B230 File Offset: 0x00049030
	public static method __m2mep@?L_WinCloseEnhMetaFile@@$$J0YAPEAUHENHMETAFILE__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000C3 RID: 195 RVA: 0x0004B220 File Offset: 0x00049020
	public static method __m2mep@?L_WinCopyEnhMetaFileA@@$$J0YAPEAUHENHMETAFILE__@@PEAU1@PEBDHPEB_W@Z;

	// Token: 0x040000C4 RID: 196 RVA: 0x0004B210 File Offset: 0x00049010
	public static method __m2mep@?L_WinCopyEnhMetaFileW@@$$J0YAPEAUHENHMETAFILE__@@PEAU1@PEB_WH1@Z;

	// Token: 0x040000C5 RID: 197 RVA: 0x0004B200 File Offset: 0x00049000
	public static method __m2mep@?L_WinCreateEnhMetaFileA@@$$J0YAPEAUHDC__@@PEAU1@PEBDPEBUtagRECT@@1HPEB_W@Z;

	// Token: 0x040000C6 RID: 198 RVA: 0x0004B1F0 File Offset: 0x00048FF0
	public static method __m2mep@?L_WinCreateEnhMetaFileW@@$$J0YAPEAUHDC__@@PEAU1@PEB_WPEBUtagRECT@@1H1@Z;

	// Token: 0x040000C7 RID: 199 RVA: 0x0004B1E0 File Offset: 0x00048FE0
	public static method __m2mep@?L_WinDeleteEnhMetaFile@@$$J0YAHPEAUHENHMETAFILE__@@HPEB_W@Z;

	// Token: 0x040000C8 RID: 200 RVA: 0x0004B1D0 File Offset: 0x00048FD0
	public static method __m2mep@?L_WinGetEnhMetaFileA@@$$J0YAPEAUHENHMETAFILE__@@PEBDHPEB_W@Z;

	// Token: 0x040000C9 RID: 201 RVA: 0x0004B1C0 File Offset: 0x00048FC0
	public static method __m2mep@?L_WinGetEnhMetaFileW@@$$J0YAPEAUHENHMETAFILE__@@PEB_WH0@Z;

	// Token: 0x040000CA RID: 202 RVA: 0x0004B1B0 File Offset: 0x00048FB0
	public static method __m2mep@?L_WinCloseMetaFile@@$$J0YAPEAUHMETAFILE__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000CB RID: 203 RVA: 0x0004B1A0 File Offset: 0x00048FA0
	public static method __m2mep@?L_WinCopyMetaFileA@@$$J0YAPEAUHMETAFILE__@@PEAU1@PEBDHPEB_W@Z;

	// Token: 0x040000CC RID: 204 RVA: 0x0004B190 File Offset: 0x00048F90
	public static method __m2mep@?L_WinCopyMetaFileW@@$$J0YAPEAUHMETAFILE__@@PEAU1@PEB_WH1@Z;

	// Token: 0x040000CD RID: 205 RVA: 0x0004B180 File Offset: 0x00048F80
	public static method __m2mep@?L_WinCreateMetaFileA@@$$J0YAPEAUHDC__@@PEBDHPEB_W@Z;

	// Token: 0x040000CE RID: 206 RVA: 0x0004B170 File Offset: 0x00048F70
	public static method __m2mep@?L_WinCreateMetaFileW@@$$J0YAPEAUHDC__@@PEB_WH0@Z;

	// Token: 0x040000CF RID: 207 RVA: 0x0004B160 File Offset: 0x00048F60
	public static method __m2mep@?L_WinDeleteMetaFile@@$$J0YAHPEAUHMETAFILE__@@HPEB_W@Z;

	// Token: 0x040000D0 RID: 208 RVA: 0x0004B150 File Offset: 0x00048F50
	public static method __m2mep@?L_WinGetMetaFileA@@$$J0YAPEAUHMETAFILE__@@PEBDHPEB_W@Z;

	// Token: 0x040000D1 RID: 209 RVA: 0x0004B140 File Offset: 0x00048F40
	public static method __m2mep@?L_WinGetMetaFileW@@$$J0YAPEAUHMETAFILE__@@PEB_WH0@Z;

	// Token: 0x040000D2 RID: 210 RVA: 0x0004B130 File Offset: 0x00048F30
	public static method __m2mep@?L_WinSetMetaFileBitsEx@@$$J0YAPEAUHMETAFILE__@@IPEBEHPEB_W@Z;

	// Token: 0x040000D3 RID: 211 RVA: 0x0004B120 File Offset: 0x00048F20
	public static method __m2mep@?L_WinSetEnhMetaFileBits@@$$J0YAPEAUHENHMETAFILE__@@IPEBEHPEB_W@Z;

	// Token: 0x040000D4 RID: 212 RVA: 0x0004B110 File Offset: 0x00048F10
	public static method __m2mep@?L_WinCreateThread@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@_KP6AKPEAX@Z2KPEAKHPEB_W@Z;

	// Token: 0x040000D5 RID: 213 RVA: 0x0004B100 File Offset: 0x00048F00
	public static method __m2mep@?L_WinCreateEventA@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HHPEBDHPEB_W@Z;

	// Token: 0x040000D6 RID: 214 RVA: 0x0004B0F0 File Offset: 0x00048EF0
	public static method __m2mep@?L_WinCreateEventW@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HHPEB_WH1@Z;

	// Token: 0x040000D7 RID: 215 RVA: 0x0004B0E0 File Offset: 0x00048EE0
	public static method __m2mep@?L_WinCreateMutexA@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HPEBDHPEB_W@Z;

	// Token: 0x040000D8 RID: 216 RVA: 0x0004B0D0 File Offset: 0x00048ED0
	public static method __m2mep@?L_WinCreateMutexW@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HPEB_WH1@Z;

	// Token: 0x040000D9 RID: 217 RVA: 0x0004B0C0 File Offset: 0x00048EC0
	public static method __m2mep@?L_WinDuplicateHandle@@$$J0YAHPEAX00PEAPEAXIHIHPEB_W@Z;

	// Token: 0x040000DA RID: 218 RVA: 0x0004B0B0 File Offset: 0x00048EB0
	public static method __m2mep@?L_LeadThreadCreateAndRun@@$$FYAHPEAU_LEAD_THREAD_DATA@@@Z;

	// Token: 0x040000DB RID: 219 RVA: 0x0004B0A0 File Offset: 0x00048EA0
	public static method __m2mep@?L_HeapInit@@$$FYAPEAU_HEAPDESC@@_K@Z;

	// Token: 0x040000DC RID: 220 RVA: 0x0004B090 File Offset: 0x00048E90
	public static method __m2mep@?L_HeapTerm@@$$FYAXPEAU_HEAPDESC@@@Z;

	// Token: 0x040000DD RID: 221 RVA: 0x0004B080 File Offset: 0x00048E80
	public static method __m2mep@?L_HeapFree@@$$FYAXPEAU_HEAPDESC@@_K@Z;

	// Token: 0x040000DE RID: 222 RVA: 0x0004B070 File Offset: 0x00048E70
	public static method __m2mep@?L_CalcConvertSize@@$$FYAIHHHH@Z;

	// Token: 0x040000DF RID: 223 RVA: 0x0004B060 File Offset: 0x00048E60
	public static method __m2mep@?L_CompareBitmapToPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E0 RID: 224 RVA: 0x0004B050 File Offset: 0x00048E50
	public static method __m2mep@?L_CopyGrayParams@@$$FYAHPEAU_BITMAPHANDLE@@0H@Z;

	// Token: 0x040000E1 RID: 225 RVA: 0x0004B040 File Offset: 0x00048E40
	public static method __m2mep@?L_CopyPlaybackParms@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x040000E2 RID: 226 RVA: 0x0004B030 File Offset: 0x00048E30
	public static method __m2mep@?L_CosValue@@$$FYAHH@Z;

	// Token: 0x040000E3 RID: 227 RVA: 0x0004B020 File Offset: 0x00048E20
	public static method __m2mep@?L_CreateBitmapFixedPalette@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000E4 RID: 228 RVA: 0x0004B010 File Offset: 0x00048E10
	public static method __m2mep@?L_CreateBitmapGrayPalette@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000E5 RID: 229 RVA: 0x0004B000 File Offset: 0x00048E00
	public static method __m2mep@?L_CreateFixedPalette@@$$FYAPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E6 RID: 230 RVA: 0x0004AFF0 File Offset: 0x00048DF0
	public static method __m2mep@?L_CreateGrayPalette@@$$FYAPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E7 RID: 231 RVA: 0x0004AFE0 File Offset: 0x00048DE0
	public static method __m2mep@?L_CreatePalette@@$$FYAPEAXPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E8 RID: 232 RVA: 0x0004AFD0 File Offset: 0x00048DD0
	public static method __m2mep@?L_SetBitmapNewPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@H@Z;

	// Token: 0x040000E9 RID: 233 RVA: 0x0004AFC0 File Offset: 0x00048DC0
	public static method __m2mep@?L_CreateNewPalette@@$$FYAPEAUtagRGBQUAD@@PEAU1@I@Z;

	// Token: 0x040000EA RID: 234 RVA: 0x0004AFB0 File Offset: 0x00048DB0
	public static method __m2mep@?L_CreateSystemPalette@@$$FYAPEAUHPALETTE__@@XZ;

	// Token: 0x040000EB RID: 235 RVA: 0x0004AFA0 File Offset: 0x00048DA0
	public static method __m2mep@?L_GetNearestPaletteIndex@@$$FYAIPEAU_BITMAPHANDLE@@K@Z;

	// Token: 0x040000EC RID: 236 RVA: 0x0004AF90 File Offset: 0x00048D90
	public static method __m2mep@?L_DupBitmapNewDim@@$$FYAHPEAU_BITMAPHANDLE@@0IHHHI@Z;

	// Token: 0x040000ED RID: 237 RVA: 0x0004AF80 File Offset: 0x00048D80
	public static method __m2mep@?L_FilterIO@@$$FYAXPEAP6APEAUL_HFILE__@@PEA_WHHPEAX@ZPEAP6AIPEAU1@PEAEI1@Z5PEAP6A_J3_JH1@ZPEAP6AH31@ZPEAPEAX9999@Z;

	// Token: 0x040000EE RID: 238 RVA: 0x0004AF70 File Offset: 0x00048D70
	public static method __m2mep@?L_GetFilterIOData@@$$FYAXPEAPEAX0000@Z;

	// Token: 0x040000EF RID: 239 RVA: 0x0004AF60 File Offset: 0x00048D60
	public static method __m2mep@?L_FindPaletteIndex@@$$FYAIPEAUtagRGBQUAD@@IIII@Z;

	// Token: 0x040000F0 RID: 240 RVA: 0x0004AF50 File Offset: 0x00048D50
	public static method __m2mep@?L_FlipCompressedBuffer@@$$FYAHPEAG0I@Z;

	// Token: 0x040000F1 RID: 241 RVA: 0x0004AF40 File Offset: 0x00048D40
	public static method __m2mep@?L_FreeDuplicateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040000F2 RID: 242 RVA: 0x0004AF30 File Offset: 0x00048D30
	public static method __m2mep@?L_FreeGrayParams@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000F3 RID: 243 RVA: 0x0004AF20 File Offset: 0x00048D20
	public static method __m2mep@?L_Get1BitOnTable@@$$FYAPEAEXZ;

	// Token: 0x040000F4 RID: 244 RVA: 0x0004AF10 File Offset: 0x00048D10
	public static method __m2mep@?L_GetBitmapColorCountExt@@$$FYAHPEAU_BITMAPHANDLE@@PEAIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000F5 RID: 245 RVA: 0x0004AF00 File Offset: 0x00048D00
	public static method __m2mep@?L_GetChangeViewPerspectiveParams@@$$FYAHHHPEAH0@Z;

	// Token: 0x040000F6 RID: 246 RVA: 0x0004AEF0 File Offset: 0x00048CF0
	public static method __m2mep@?L_ChangeRectViewPerspective@@$$FYAHHHHHPEAX@Z;

	// Token: 0x040000F7 RID: 247 RVA: 0x0004AEE0 File Offset: 0x00048CE0
	public static method __m2mep@?L_GetDefaultXResolution@@$$FYAHXZ;

	// Token: 0x040000F8 RID: 248 RVA: 0x0004AED0 File Offset: 0x00048CD0
	public static method __m2mep@?L_GetDefaultYResolution@@$$FYAHXZ;

	// Token: 0x040000F9 RID: 249 RVA: 0x0004AEC0 File Offset: 0x00048CC0
	public static method __m2mep@?L_GetGrayParams@@$$FYAXHHHHPEAHPEAI0@Z;

	// Token: 0x040000FA RID: 250 RVA: 0x0004AEB0 File Offset: 0x00048CB0
	public static method __m2mep@?L_GetPaletteEntries@@$$FYAIPEAUHPALETTE__@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000FB RID: 251 RVA: 0x0004AEA0 File Offset: 0x00048CA0
	public static method __m2mep@?L_GetBitmapPaletteEntries@@$$FYAIPEAU_BITMAPHANDLE@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000FC RID: 252 RVA: 0x0004AE90 File Offset: 0x00048C90
	public static method __m2mep@?L_GetPaletteSize@@$$FYAIPEAUHPALETTE__@@@Z;

	// Token: 0x040000FD RID: 253 RVA: 0x0004AE80 File Offset: 0x00048C80
	public static method __m2mep@?L_GrowBitmapHeap@@$$FYAHPEAU_BITMAPHANDLE@@_K@Z;

	// Token: 0x040000FE RID: 254 RVA: 0x0004AE70 File Offset: 0x00048C70
	public static method __m2mep@?L_InitGrayParams@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000FF RID: 255 RVA: 0x0004AE60 File Offset: 0x00048C60
	public static method __m2mep@?L_IntChangeBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@0IHI@Z;

	// Token: 0x04000100 RID: 256 RVA: 0x0004AE50 File Offset: 0x00048C50
	public static method __m2mep@?L_IntFlipBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000101 RID: 257 RVA: 0x0004AE40 File Offset: 0x00048C40
	public static method __m2mep@?L_IntGetFixedPalette@@$$FYAPEAUtagRGBQUAD@@H@Z;

	// Token: 0x04000102 RID: 258 RVA: 0x0004AE30 File Offset: 0x00048C30
	public static method __m2mep@?L_IntGetNetscapePalette@@$$FYAPEAUtagRGBQUAD@@XZ;

	// Token: 0x04000103 RID: 259 RVA: 0x0004AE20 File Offset: 0x00048C20
	public static method __m2mep@?L_IntReverseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000104 RID: 260 RVA: 0x0004AE10 File Offset: 0x00048C10
	public static method __m2mep@?L_IntRotateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HIKHHMM@Z;

	// Token: 0x04000105 RID: 261 RVA: 0x0004AE00 File Offset: 0x00048C00
	public static method __m2mep@?L_IntFlipBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000106 RID: 262 RVA: 0x0004ADF0 File Offset: 0x00048BF0
	public static method __m2mep@?L_IntRotateBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000107 RID: 263 RVA: 0x0004ADE0 File Offset: 0x00048BE0
	public static method __m2mep@?L_IntReverseBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000108 RID: 264 RVA: 0x0004ADD0 File Offset: 0x00048BD0
	public static method __m2mep@?L_MirrorLine@@$$FYAHPEAEIH@Z;

	// Token: 0x04000109 RID: 265 RVA: 0x0004ADC0 File Offset: 0x00048BC0
	public static method __m2mep@?L_MirrorFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x0400010A RID: 266 RVA: 0x0004ADB0 File Offset: 0x00048BB0
	public static method __m2mep@?L_MirrorCompressedBuffer@@$$FYAHPEAG0I@Z;

	// Token: 0x0400010B RID: 267 RVA: 0x0004ADA0 File Offset: 0x00048BA0
	public static method __m2mep@?L_OsClose@@$$FYAHPEAUL_HFILE__@@PEAX@Z;

	// Token: 0x0400010C RID: 268 RVA: 0x0004AD90 File Offset: 0x00048B90
	public static method __m2mep@?L_OsCreat@@$$FYAPEAUL_HFILE__@@PEA_WH@Z;

	// Token: 0x0400010D RID: 269 RVA: 0x0004AD80 File Offset: 0x00048B80
	public static method __m2mep@?L_OsDelete@@$$FYAHPEA_W@Z;

	// Token: 0x0400010E RID: 270 RVA: 0x0004AD70 File Offset: 0x00048B70
	public static method __m2mep@?L_OsSetFileSize@@$$FYAHPEAUL_HFILE__@@_K@Z;

	// Token: 0x0400010F RID: 271 RVA: 0x0004AD60 File Offset: 0x00048B60
	public static method __m2mep@?L_OsGetTempName@@$$FYAHPEA_W@Z;

	// Token: 0x04000110 RID: 272 RVA: 0x0004AD50 File Offset: 0x00048B50
	public static method __m2mep@?L_OsOpen@@$$FYAPEAUL_HFILE__@@PEA_WHHPEAX@Z;

	// Token: 0x04000111 RID: 273 RVA: 0x0004AD40 File Offset: 0x00048B40
	public static method __m2mep@?L_OsRead@@$$FYAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000112 RID: 274 RVA: 0x0004AD30 File Offset: 0x00048B30
	public static method __m2mep@?L_OsReadBig@@$$FYA_KPEAUL_HFILE__@@PEAE_KPEAX@Z;

	// Token: 0x04000113 RID: 275 RVA: 0x0004AD20 File Offset: 0x00048B20
	public static method __m2mep@?L_OsSeek@@$$FYA_JPEAUL_HFILE__@@_JHPEAX@Z;

	// Token: 0x04000114 RID: 276 RVA: 0x0004AD10 File Offset: 0x00048B10
	public static method __m2mep@?L_OsWrite@@$$FYAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000115 RID: 277 RVA: 0x0004AD00 File Offset: 0x00048B00
	public static method __m2mep@?L_OsWriteBig@@$$FYA_KPEAUL_HFILE__@@PEAE_KPEAX@Z;

	// Token: 0x04000116 RID: 278 RVA: 0x0004ACF0 File Offset: 0x00048AF0
	public static method __m2mep@?L_PutBitmapRowSegments@@$$FYAHPEAU_BITMAPHANDLE@@PEAEHHPEAIIH@Z;

	// Token: 0x04000117 RID: 279 RVA: 0x0004ACE0 File Offset: 0x00048AE0
	public static method __m2mep@?L_RedirectedClose@@$$FYAHPEAUL_HFILE__@@@Z;

	// Token: 0x04000118 RID: 280 RVA: 0x0004ACD0 File Offset: 0x00048AD0
	public static method __m2mep@?L_RedirectedOpen@@$$FYAPEAUL_HFILE__@@PEA_WHH@Z;

	// Token: 0x04000119 RID: 281 RVA: 0x0004ACC0 File Offset: 0x00048AC0
	public static method __m2mep@?L_RedirectedRead@@$$FYAIPEAUL_HFILE__@@PEAEI@Z;

	// Token: 0x0400011A RID: 282 RVA: 0x0004ACB0 File Offset: 0x00048AB0
	public static method __m2mep@?L_RedirectedReadBig@@$$FYA_KPEAUL_HFILE__@@PEAE_K@Z;

	// Token: 0x0400011B RID: 283 RVA: 0x0004ACA0 File Offset: 0x00048AA0
	public static method __m2mep@?L_RedirectedSeek@@$$FYA_JPEAUL_HFILE__@@_JH@Z;

	// Token: 0x0400011C RID: 284 RVA: 0x0004AC90 File Offset: 0x00048A90
	public static method __m2mep@?L_RedirectedWrite@@$$FYAIPEAUL_HFILE__@@PEAEI@Z;

	// Token: 0x0400011D RID: 285 RVA: 0x0004AC80 File Offset: 0x00048A80
	public static method __m2mep@?L_RedirectedWriteBig@@$$FYA_KPEAUL_HFILE__@@PEAE_K@Z;

	// Token: 0x0400011E RID: 286 RVA: 0x0004AC70 File Offset: 0x00048A70
	public static method __m2mep@?L_CopyFile@@$$FYAHPEA_W0H@Z;

	// Token: 0x0400011F RID: 287 RVA: 0x0004AC60 File Offset: 0x00048A60
	public static method __m2mep@?L_OsGetLastError@@$$FYAHH@Z;

	// Token: 0x04000120 RID: 288 RVA: 0x0004AC50 File Offset: 0x00048A50
	public static method __m2mep@?L_ResampleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000121 RID: 289 RVA: 0x0004AC40 File Offset: 0x00048A40
	public static method __m2mep@?L_ResampleBitmapInt@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000122 RID: 290 RVA: 0x0004AC30 File Offset: 0x00048A30
	public static method __m2mep@?L_BicubicResampleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000123 RID: 291 RVA: 0x0004AC20 File Offset: 0x00048A20
	public static method __m2mep@?L_BicubicResampleBitmapInt@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000124 RID: 292 RVA: 0x0004AC10 File Offset: 0x00048A10
	public static method __m2mep@?L_RotateBuffer90@@$$FYAHPEAE0HIII@Z;

	// Token: 0x04000125 RID: 293 RVA: 0x0004AC00 File Offset: 0x00048A00
	public static method __m2mep@?L_RotateBuffer180@@$$FYAHPEAE0III@Z;

	// Token: 0x04000126 RID: 294 RVA: 0x0004ABF0 File Offset: 0x000489F0
	public static method __m2mep@?L_TrimBitmapHeap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000127 RID: 295 RVA: 0x0004ABE0 File Offset: 0x000489E0
	public static method __m2mep@?L_SetDefaultXResolution@@$$FYAHH@Z;

	// Token: 0x04000128 RID: 296 RVA: 0x0004ABD0 File Offset: 0x000489D0
	public static method __m2mep@?L_SetDefaultYResolution@@$$FYAHH@Z;

	// Token: 0x04000129 RID: 297 RVA: 0x0004ABC0 File Offset: 0x000489C0
	public static method __m2mep@?L_SetPaletteEntries@@$$FYAIPEAUHPALETTE__@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x0400012A RID: 298 RVA: 0x0004ABB0 File Offset: 0x000489B0
	public static method __m2mep@?L_SinValue@@$$FYAHH@Z;

	// Token: 0x0400012B RID: 299 RVA: 0x0004ABA0 File Offset: 0x000489A0
	public static method __m2mep@?L_SQRT@@$$FYAII@Z;

	// Token: 0x0400012C RID: 300 RVA: 0x0004AB90 File Offset: 0x00048990
	public static method __m2mep@?L_StartDitheringExt@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@IHPEAI@Z;

	// Token: 0x0400012D RID: 301 RVA: 0x0004AB80 File Offset: 0x00048980
	public static method __m2mep@?L_ReverseGetResizedScanLine@@$$FYAXHIHHHHPEAE0HHH@Z;

	// Token: 0x0400012E RID: 302 RVA: 0x0004AB70 File Offset: 0x00048970
	public static method __m2mep@?L_GetResizedScanLine@@$$FYAXHIHHHHPEAE0HHH@Z;

	// Token: 0x0400012F RID: 303 RVA: 0x0004AB60 File Offset: 0x00048960
	public static method __m2mep@?L_IsGrayScalePalette@@$$FYAHPEAUtagRGBQUAD@@I@Z;

	// Token: 0x04000130 RID: 304 RVA: 0x0004AB50 File Offset: 0x00048950
	public static method __m2mep@?L_RotateBitmap90@@$$FYAHPEAU_BITMAPHANDLE@@HHH@Z;

	// Token: 0x04000131 RID: 305 RVA: 0x0004AB40 File Offset: 0x00048940
	public static method __m2mep@?L_GetDefaultDithering@@$$FYAIXZ;

	// Token: 0x04000132 RID: 306 RVA: 0x0004AB30 File Offset: 0x00048930
	public static method __m2mep@?L_StartRedirectToBuffer@@$$FYAHPEAPEAXPEAPEAUL_HFILE__@@IPEAE_K@Z;

	// Token: 0x04000133 RID: 307 RVA: 0x0004AB20 File Offset: 0x00048920
	public static method __m2mep@?L_StopRedirectToBuffer@@$$FYAHPEAXPEAPEAEPEA_K@Z;

	// Token: 0x04000134 RID: 308 RVA: 0x0004AB10 File Offset: 0x00048910
	public static method __m2mep@?L_UpdateBitmapSize@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000135 RID: 309 RVA: 0x0004AB00 File Offset: 0x00048900
	public static method __m2mep@?L_CreateBitmapListOptPal@@$$FYAHPEAUHBITMAPLIST__@@PEAUtagRGBQUAD@@PEAIPEAPEAIPEAH@Z;

	// Token: 0x04000136 RID: 310 RVA: 0x0004AAF0 File Offset: 0x000488F0
	public static method __m2mep@?L_TlsAlloc@@$$FYAIXZ;

	// Token: 0x04000137 RID: 311 RVA: 0x0004AAE0 File Offset: 0x000488E0
	public static method __m2mep@?L_TlsSetValue@@$$FYAHIPEAX@Z;

	// Token: 0x04000138 RID: 312 RVA: 0x0004AAD0 File Offset: 0x000488D0
	public static method __m2mep@?L_TlsGetValue@@$$FYAPEAXI@Z;

	// Token: 0x04000139 RID: 313 RVA: 0x0004AAC0 File Offset: 0x000488C0
	public static method __m2mep@?L_TlsFree@@$$FYAHI@Z;

	// Token: 0x0400013A RID: 314 RVA: 0x0004AAB0 File Offset: 0x000488B0
	public static method __m2mep@?L_DeleteLeadRgn@@$$FYAHPEAX@Z;

	// Token: 0x0400013B RID: 315 RVA: 0x0004AAA0 File Offset: 0x000488A0
	public static method __m2mep@?L_KrnSizeBitmapRgn@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x0400013C RID: 316 RVA: 0x0004AA90 File Offset: 0x00048890
	public static method __m2mep@?L_GetDisDispatch@@$$FYAHPEAX@Z;

	// Token: 0x0400013D RID: 317 RVA: 0x0004AA80 File Offset: 0x00048880
	public static method __m2mep@?L_SetDisDispatch@@$$FYAHPEAX@Z;

	// Token: 0x0400013E RID: 318 RVA: 0x0004AA70 File Offset: 0x00048870
	public static method __m2mep@?L_ResetDisDispatch@@$$FYAXXZ;

	// Token: 0x0400013F RID: 319 RVA: 0x0004AA60 File Offset: 0x00048860
	public static method __m2mep@?L_SetRowAlphaValues@@$$FYAXHPEAEIG@Z;

	// Token: 0x04000140 RID: 320 RVA: 0x0004AA50 File Offset: 0x00048850
	public static method __m2mep@?L_ConvertToPremultipliedAlpha@@$$FYAXHPEAEI@Z;

	// Token: 0x04000141 RID: 321 RVA: 0x0004AA40 File Offset: 0x00048840
	public static method __m2mep@?L_ConvertFromPremultipliedAlpha@@$$FYAXHPEAEI@Z;

	// Token: 0x04000142 RID: 322 RVA: 0x0004AA30 File Offset: 0x00048830
	public static method __m2mep@?L_AccessBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000143 RID: 323 RVA: 0x0004AA20 File Offset: 0x00048820
	public static method __m2mep@?L_AllocateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000144 RID: 324 RVA: 0x0004AA10 File Offset: 0x00048810
	public static method __m2mep@?L_ChangeBitmapHeight@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000145 RID: 325 RVA: 0x0004AA00 File Offset: 0x00048800
	public static method __m2mep@?L_ChangeBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@0IH@Z;

	// Token: 0x04000146 RID: 326 RVA: 0x0004A9F0 File Offset: 0x000487F0
	public static method __m2mep@?L_ChangeFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x04000147 RID: 327 RVA: 0x0004A9E0 File Offset: 0x000487E0
	public static method __m2mep@?L_ChangeToDIB@@$$FYAPEAXPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000148 RID: 328 RVA: 0x0004A9D0 File Offset: 0x000487D0
	public static method __m2mep@?L_ClearBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000149 RID: 329 RVA: 0x0004A9C0 File Offset: 0x000487C0
	public static method __m2mep@?L_ClearNegativePixels@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400014A RID: 330 RVA: 0x0004A9B0 File Offset: 0x000487B0
	public static method __m2mep@?L_ColorResBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0IHIPEAUtagRGBQUAD@@PEAUHPALETTE__@@IP6AH0PEAEHPEAX@Z4@Z;

	// Token: 0x0400014B RID: 331 RVA: 0x0004A9A0 File Offset: 0x000487A0
	public static method __m2mep@?L_ColorResBitmapList@@$$FYAHPEAUHBITMAPLIST__@@HIPEAUtagRGBQUAD@@PEAUHPALETTE__@@I@Z;

	// Token: 0x0400014C RID: 332 RVA: 0x0004A990 File Offset: 0x00048790
	public static method __m2mep@?L_ColorResBitmapListExt@@$$FYAHPEAUHBITMAPLIST__@@HIPEAUtagRGBQUAD@@PEAUHPALETTE__@@IP6AHPEAU_BITMAPHANDLE@@PEAEIIHPEAX@Z5@Z;

	// Token: 0x0400014D RID: 333 RVA: 0x0004A980 File Offset: 0x00048780
	public static method __m2mep@?L_CompressRow@@$$FYAHPEAGPEAEHH@Z;

	// Token: 0x0400014E RID: 334 RVA: 0x0004A970 File Offset: 0x00048770
	public static method __m2mep@?L_CompressRows@@$$FYAHPEAGPEAEII@Z;

	// Token: 0x0400014F RID: 335 RVA: 0x0004A960 File Offset: 0x00048760
	public static method __m2mep@?L_ConvertBuffer@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1@Z;

	// Token: 0x04000150 RID: 336 RVA: 0x0004A950 File Offset: 0x00048750
	public static method __m2mep@?L_ConvertBufferExt@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1IHH@Z;

	// Token: 0x04000151 RID: 337 RVA: 0x0004A940 File Offset: 0x00048740
	public static method __m2mep@?L_ConvertBufferExt2@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1PEAUtagL_RGBQUAD16@@2IHH@Z;

	// Token: 0x04000152 RID: 338 RVA: 0x0004A930 File Offset: 0x00048730
	public static method __m2mep@?L_ConvertBufferExt3@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1PEAUtagL_RGBQUAD16@@2IHHK@Z;

	// Token: 0x04000153 RID: 339 RVA: 0x0004A920 File Offset: 0x00048720
	public static method __m2mep@?L_ConvertFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAUtagBITMAPINFO@@PEAE@Z;

	// Token: 0x04000154 RID: 340 RVA: 0x0004A910 File Offset: 0x00048710
	public static method __m2mep@?L_ConvertToDIB@@$$FYAPEAXPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000155 RID: 341 RVA: 0x0004A900 File Offset: 0x00048700
	public static method __m2mep@?L_CopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000156 RID: 342 RVA: 0x0004A8F0 File Offset: 0x000486F0
	public static method __m2mep@?L_CopyBitmap2@@$$FYAHPEAU_BITMAPHANDLE@@0II@Z;

	// Token: 0x04000157 RID: 343 RVA: 0x0004A8E0 File Offset: 0x000486E0
	public static method __m2mep@?L_CopyBitmapData@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x04000158 RID: 344 RVA: 0x0004A8D0 File Offset: 0x000486D0
	public static method __m2mep@?L_CopyBitmapHandle@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000159 RID: 345 RVA: 0x0004A8C0 File Offset: 0x000486C0
	public static method __m2mep@?L_CopyBitmapListItems@@$$FYAHPEAPEAUHBITMAPLIST__@@PEAU1@II@Z;

	// Token: 0x0400015A RID: 346 RVA: 0x0004A8B0 File Offset: 0x000486B0
	public static method __m2mep@?L_CopyBitmapRect@@$$FYAHPEAU_BITMAPHANDLE@@0IHHII@Z;

	// Token: 0x0400015B RID: 347 RVA: 0x0004A8A0 File Offset: 0x000486A0
	public static method __m2mep@?L_CopyBitmapRect2@@$$FYAHPEAU_BITMAPHANDLE@@0IHHIII@Z;

	// Token: 0x0400015C RID: 348 RVA: 0x0004A890 File Offset: 0x00048690
	public static method __m2mep@?L_CreateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IIIIIIPEAUtagRGBQUAD@@IPEAE_K@Z;

	// Token: 0x0400015D RID: 349 RVA: 0x0004A880 File Offset: 0x00048680
	public static method __m2mep@?L_VersionInfo@@$$FYAHPEAU_VERSIONINFO@@I@Z;

	// Token: 0x0400015E RID: 350 RVA: 0x0004A870 File Offset: 0x00048670
	public static method __m2mep@?L_CreateBitmapList@@$$FYAHPEAPEAUHBITMAPLIST__@@@Z;

	// Token: 0x0400015F RID: 351 RVA: 0x0004A860 File Offset: 0x00048660
	public static method __m2mep@?L_CreateUserMatchTable@@$$FYAPEAIPEAUtagRGBQUAD@@I@Z;

	// Token: 0x04000160 RID: 352 RVA: 0x0004A850 File Offset: 0x00048650
	public static method __m2mep@?L_DefaultDithering@@$$FYAHI@Z;

	// Token: 0x04000161 RID: 353 RVA: 0x0004A840 File Offset: 0x00048640
	public static method __m2mep@?L_DeleteBitmapListItems@@$$FYAHPEAUHBITMAPLIST__@@II@Z;

	// Token: 0x04000162 RID: 354 RVA: 0x0004A830 File Offset: 0x00048630
	public static method __m2mep@?L_DestroyBitmapList@@$$FYAHPEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000163 RID: 355 RVA: 0x0004A820 File Offset: 0x00048620
	public static method __m2mep@?L_DitherLine@@$$FYAHPEAU_BITMAPHANDLE@@PEAE1@Z;

	// Token: 0x04000164 RID: 356 RVA: 0x0004A810 File Offset: 0x00048610
	public static method __m2mep@?L_CopyBitmapPalette@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x04000165 RID: 357 RVA: 0x0004A800 File Offset: 0x00048600
	public static method __m2mep@?L_DupBitmapPalette@@$$FYAPEAUHPALETTE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000166 RID: 358 RVA: 0x0004A7F0 File Offset: 0x000485F0
	public static method __m2mep@?L_DupPalette@@$$FYAPEAUHPALETTE__@@PEAU1@@Z;

	// Token: 0x04000167 RID: 359 RVA: 0x0004A7E0 File Offset: 0x000485E0
	public static method __m2mep@?L_ExpandRow@@$$FYAHPEAGPEAEIH@Z;

	// Token: 0x04000168 RID: 360 RVA: 0x0004A7D0 File Offset: 0x000485D0
	public static method __m2mep@?L_ExpandRows@@$$FYAHPEAGPEAEII@Z;

	// Token: 0x04000169 RID: 361 RVA: 0x0004A7C0 File Offset: 0x000485C0
	public static method __m2mep@?L_FillBitmap@@$$FYAHPEAU_BITMAPHANDLE@@K@Z;

	// Token: 0x0400016A RID: 362 RVA: 0x0004A7B0 File Offset: 0x000485B0
	public static method __m2mep@?L_FillBitmap2@@$$FYAHPEAU_BITMAPHANDLE@@KE@Z;

	// Token: 0x0400016B RID: 363 RVA: 0x0004A7A0 File Offset: 0x000485A0
	public static method __m2mep@?L_FlipBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400016C RID: 364 RVA: 0x0004A790 File Offset: 0x00048590
	public static method __m2mep@?L_FreeBitmap@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400016D RID: 365 RVA: 0x0004A780 File Offset: 0x00048580
	public static method __m2mep@?L_FreeUserMatchTable@@$$FYAHPEAI@Z;

	// Token: 0x0400016E RID: 366 RVA: 0x0004A770 File Offset: 0x00048570
	public static method __m2mep@?L_GetBitmapColors@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@@Z;

	// Token: 0x0400016F RID: 367 RVA: 0x0004A760 File Offset: 0x00048560
	public static method __m2mep@?L_GetBitmapListCount@@$$FYAHPEAUHBITMAPLIST__@@PEAI@Z;

	// Token: 0x04000170 RID: 368 RVA: 0x0004A750 File Offset: 0x00048550
	public static method __m2mep@?L_GetBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000171 RID: 369 RVA: 0x0004A740 File Offset: 0x00048540
	public static method __m2mep@?L_GetBitmapRow@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEH_K@Z;

	// Token: 0x04000172 RID: 370 RVA: 0x0004A730 File Offset: 0x00048530
	public static method __m2mep@?L_GetBitmapRowCol@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEHH_K@Z;

	// Token: 0x04000173 RID: 371 RVA: 0x0004A720 File Offset: 0x00048520
	public static method __m2mep@?L_GetBitmapRowColCompressed@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEPEAGHH_K@Z;

	// Token: 0x04000174 RID: 372 RVA: 0x0004A710 File Offset: 0x00048510
	public static method __m2mep@?L_GetBitmapRowCompressed@@$$FYAHPEAU_BITMAPHANDLE@@PEAEPEAGII@Z;

	// Token: 0x04000175 RID: 373 RVA: 0x0004A700 File Offset: 0x00048500
	public static method __m2mep@?L_GetFixedPalette@@$$FYAHPEAUtagRGBQUAD@@H@Z;

	// Token: 0x04000176 RID: 374 RVA: 0x0004A6F0 File Offset: 0x000484F0
	public static method __m2mep@?L_GetPixelColor@@$$FYAKPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000177 RID: 375 RVA: 0x0004A6E0 File Offset: 0x000484E0
	public static method __m2mep@?L_GetStatusCallBack@@$$FYAP6AHHPEAX@ZPEAPEAX@Z;

	// Token: 0x04000178 RID: 376 RVA: 0x0004A6D0 File Offset: 0x000484D0
	public static method __m2mep@?L_SetStatusCallBack@@$$FYAXP6AHHPEAX@Z0PEAP6AHH0@ZPEAPEAX@Z;

	// Token: 0x04000179 RID: 377 RVA: 0x0004A6C0 File Offset: 0x000484C0
	public static method __m2mep@?L_SetAllocateBitmapCallback@@$$FYAXP6AHPEAU_ALLOCATEBITMAPCALLBACKDATA@@PEAX@Z1PEAP6AH01@ZPEAPEAX@Z;

	// Token: 0x0400017A RID: 378 RVA: 0x0004A6B0 File Offset: 0x000484B0
	public static method __m2mep@?L_GetCopyStatusCallBack@@$$FYAP6AHHPEAX@ZPEAPEAX@Z;

	// Token: 0x0400017B RID: 379 RVA: 0x0004A6A0 File Offset: 0x000484A0
	public static method __m2mep@?L_SetCopyStatusCallBack@@$$FYAXP6AHHPEAX@Z0PEAP6AHH0@ZPEAPEAX@Z;

	// Token: 0x0400017C RID: 380 RVA: 0x0004A690 File Offset: 0x00048490
	public static method __m2mep@?L_Gray32To16@@$$FYAXHPEAIPEAGIH_J2@Z;

	// Token: 0x0400017D RID: 381 RVA: 0x0004A680 File Offset: 0x00048480
	public static method __m2mep@?L_Gray32To8@@$$FYAXHPEAIPEAEIH_J2@Z;

	// Token: 0x0400017E RID: 382 RVA: 0x0004A670 File Offset: 0x00048470
	public static method __m2mep@?L_GrayScaleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400017F RID: 383 RVA: 0x0004A660 File Offset: 0x00048460
	public static method __m2mep@?L_InitBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IHHH@Z;

	// Token: 0x04000180 RID: 384 RVA: 0x0004A650 File Offset: 0x00048450
	public static method __m2mep@?L_InsertBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000181 RID: 385 RVA: 0x0004A640 File Offset: 0x00048440
	public static method __m2mep@?L_IsGrayScaleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000182 RID: 386 RVA: 0x0004A630 File Offset: 0x00048430
	public static method __m2mep@?L_IsSupportLocked@@$$FYAHI@Z;

	// Token: 0x04000183 RID: 387 RVA: 0x0004A620 File Offset: 0x00048420
	public static method __m2mep@?L_PointFromBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAH1@Z;

	// Token: 0x04000184 RID: 388 RVA: 0x0004A610 File Offset: 0x00048410
	public static method __m2mep@?L_PointToBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAH1@Z;

	// Token: 0x04000185 RID: 389 RVA: 0x0004A600 File Offset: 0x00048400
	public static method __m2mep@?L_PutBitmapColors@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@@Z;

	// Token: 0x04000186 RID: 390 RVA: 0x0004A5F0 File Offset: 0x000483F0
	public static method __m2mep@?L_PutBitmapRow@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEH_K@Z;

	// Token: 0x04000187 RID: 391 RVA: 0x0004A5E0 File Offset: 0x000483E0
	public static method __m2mep@?L_PutBitmapRowCol@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEHH_K@Z;

	// Token: 0x04000188 RID: 392 RVA: 0x0004A5D0 File Offset: 0x000483D0
	public static method __m2mep@?L_PutBitmapRowColCompressed@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEPEAGHHI@Z;

	// Token: 0x04000189 RID: 393 RVA: 0x0004A5C0 File Offset: 0x000483C0
	public static method __m2mep@?L_PutBitmapRowCompressed@@$$FYAHPEAU_BITMAPHANDLE@@PEAEPEAGII@Z;

	// Token: 0x0400018A RID: 394 RVA: 0x0004A5B0 File Offset: 0x000483B0
	public static method __m2mep@?L_PutPixelColor@@$$FYAHPEAU_BITMAPHANDLE@@HHK@Z;

	// Token: 0x0400018B RID: 395 RVA: 0x0004A5A0 File Offset: 0x000483A0
	public static method __m2mep@?L_RectFromBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAUtagRECT@@@Z;

	// Token: 0x0400018C RID: 396 RVA: 0x0004A590 File Offset: 0x00048390
	public static method __m2mep@?L_RectToBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAUtagRECT@@@Z;

	// Token: 0x0400018D RID: 397 RVA: 0x0004A580 File Offset: 0x00048380
	public static method __m2mep@?L_RedirectIO@@$$FYAXP6APEAUL_HFILE__@@PEA_WHHPEAX@ZP6AIPEAU1@PEAEI1@Z5P6A_J3_JH1@ZP6AH31@Z1@Z;

	// Token: 0x0400018E RID: 398 RVA: 0x0004A570 File Offset: 0x00048370
	public static method __m2mep@?L_ReleaseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400018F RID: 399 RVA: 0x0004A560 File Offset: 0x00048360
	public static method __m2mep@?L_RemoveBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000190 RID: 400 RVA: 0x0004A550 File Offset: 0x00048350
	public static method __m2mep@?L_ReplaceBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@1I@Z;

	// Token: 0x04000191 RID: 401 RVA: 0x0004A540 File Offset: 0x00048340
	public static method __m2mep@?L_Resize@@$$FYAHPEAEHHPEAH1PEAX@Z;

	// Token: 0x04000192 RID: 402 RVA: 0x0004A530 File Offset: 0x00048330
	public static method __m2mep@?L_ResizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000193 RID: 403 RVA: 0x0004A520 File Offset: 0x00048320
	public static method __m2mep@?L_ReverseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000194 RID: 404 RVA: 0x0004A510 File Offset: 0x00048310
	public static method __m2mep@?L_RotateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HIK@Z;

	// Token: 0x04000195 RID: 405 RVA: 0x0004A500 File Offset: 0x00048300
	public static method __m2mep@?L_RotateBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000196 RID: 406 RVA: 0x0004A4F0 File Offset: 0x000482F0
	public static method __m2mep@?L_SetBitmapDataPointer@@$$FYAHPEAU_BITMAPHANDLE@@PEAE_K@Z;

	// Token: 0x04000197 RID: 407 RVA: 0x0004A4E0 File Offset: 0x000482E0
	public static method __m2mep@?L_SetBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000198 RID: 408 RVA: 0x0004A4D0 File Offset: 0x000482D0
	public static method __m2mep@?L_SetUserMatchTable@@$$FYAPEAIPEAI@Z;

	// Token: 0x04000199 RID: 409 RVA: 0x0004A4C0 File Offset: 0x000482C0
	public static method __m2mep@?L_SizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHI@Z;

	// Token: 0x0400019A RID: 410 RVA: 0x0004A4B0 File Offset: 0x000482B0
	public static method __m2mep@?L_StartDithering@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@I@Z;

	// Token: 0x0400019B RID: 411 RVA: 0x0004A4A0 File Offset: 0x000482A0
	public static method __m2mep@?L_StartResize@@$$FYAHHHHHPEAPEAX@Z;

	// Token: 0x0400019C RID: 412 RVA: 0x0004A490 File Offset: 0x00048290
	public static method __m2mep@?L_StopDithering@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400019D RID: 413 RVA: 0x0004A480 File Offset: 0x00048280
	public static method __m2mep@?L_StopResize@@$$FYAHPEAX@Z;

	// Token: 0x0400019E RID: 414 RVA: 0x0004A470 File Offset: 0x00048270
	public static method __m2mep@?L_TranslateBitmapColor@@$$FYAKPEAU_BITMAPHANDLE@@0K@Z;

	// Token: 0x0400019F RID: 415 RVA: 0x0004A460 File Offset: 0x00048260
	public static method __m2mep@?L_ToggleBitmapCompression@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A0 RID: 416 RVA: 0x0004A450 File Offset: 0x00048250
	public static method __m2mep@?L_TrimBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHII@Z;

	// Token: 0x040001A1 RID: 417 RVA: 0x0004A440 File Offset: 0x00048240
	public static method __m2mep@?L_SetLicenseFile@@$$FYAHPEA_W0@Z;

	// Token: 0x040001A2 RID: 418 RVA: 0x0004A430 File Offset: 0x00048230
	public static method __m2mep@?L_SetLicenseBuffer@@$$FYAHPEAE_JPEA_W@Z;

	// Token: 0x040001A3 RID: 419 RVA: 0x0004A420 File Offset: 0x00048220
	public static method __m2mep@?L_KernelHasExpired@@$$FYAHXZ;

	// Token: 0x040001A4 RID: 420 RVA: 0x0004A410 File Offset: 0x00048210
	public static method __m2mep@?L_IntInitLEADTOOLSData@@$$J0YAHPEAH00H@Z;

	// Token: 0x040001A5 RID: 421 RVA: 0x0004A400 File Offset: 0x00048200
	public static method __m2mep@?L_FlipBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A6 RID: 422 RVA: 0x0004A3F0 File Offset: 0x000481F0
	public static method __m2mep@?L_ReverseBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A7 RID: 423 RVA: 0x0004A3E0 File Offset: 0x000481E0
	public static method __m2mep@?L_StartResizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAX@Z;

	// Token: 0x040001A8 RID: 424 RVA: 0x0004A3D0 File Offset: 0x000481D0
	public static method __m2mep@?L_GetResizedRowCol@@$$FYAHPEAXPEAEHH_K@Z;

	// Token: 0x040001A9 RID: 425 RVA: 0x0004A3C0 File Offset: 0x000481C0
	public static method __m2mep@?L_StopResizeBitmap@@$$FYAHPEAX@Z;

	// Token: 0x040001AA RID: 426 RVA: 0x0004A3B0 File Offset: 0x000481B0
	public static method __m2mep@?L_MoveBitmapListItems@@$$FYAHPEAPEAUHBITMAPLIST__@@PEAU1@II@Z;

	// Token: 0x040001AB RID: 427 RVA: 0x0004A3A0 File Offset: 0x000481A0
	public static method __m2mep@?L_ChangeBitmapCompression@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001AC RID: 428 RVA: 0x0004A390 File Offset: 0x00048190
	public static method __m2mep@?L_GetPixelData@@$$FYAHPEAU_BITMAPHANDLE@@PEAXHH_K@Z;

	// Token: 0x040001AD RID: 429 RVA: 0x0004A380 File Offset: 0x00048180
	public static method __m2mep@?L_PutPixelData@@$$FYAHPEAU_BITMAPHANDLE@@PEAXHH_K@Z;

	// Token: 0x040001AE RID: 430 RVA: 0x0004A370 File Offset: 0x00048170
	public static method __m2mep@?L_SetDefaultMemoryType@@$$FYAHI@Z;

	// Token: 0x040001AF RID: 431 RVA: 0x0004A360 File Offset: 0x00048160
	public static method __m2mep@?L_GetDefaultMemoryType@@$$FYAHPEAI@Z;

	// Token: 0x040001B0 RID: 432 RVA: 0x0004A350 File Offset: 0x00048150
	public static method __m2mep@?L_SetMemoryThresholds@@$$FYAHH_J0HHI@Z;

	// Token: 0x040001B1 RID: 433 RVA: 0x0004A340 File Offset: 0x00048140
	public static method __m2mep@?L_GetMemoryThresholds@@$$FYAXPEAHPEA_J100@Z;

	// Token: 0x040001B2 RID: 434 RVA: 0x0004A330 File Offset: 0x00048130
	public static method __m2mep@?L_SetBitmapMemoryInfo@@$$FYAHPEAU_BITMAPHANDLE@@I_JIIIII@Z;

	// Token: 0x040001B3 RID: 435 RVA: 0x0004A320 File Offset: 0x00048120
	public static method __m2mep@?L_GetBitmapMemoryInfo@@$$FYAHPEAU_BITMAPHANDLE@@PEAIPEA_J1111@Z;

	// Token: 0x040001B4 RID: 436 RVA: 0x0004A310 File Offset: 0x00048110
	public static method __m2mep@?L_SetTempDirectory@@$$FYAHPEA_W@Z;

	// Token: 0x040001B5 RID: 437 RVA: 0x0004A300 File Offset: 0x00048100
	public static method __m2mep@?L_GetTempDirectory@@$$FYAHPEA_W_K@Z;

	// Token: 0x040001B6 RID: 438 RVA: 0x0004A2F0 File Offset: 0x000480F0
	public static method __m2mep@?L_SetBitmapPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUHPALETTE__@@@Z;

	// Token: 0x040001B7 RID: 439 RVA: 0x0004A2E0 File Offset: 0x000480E0
	public static method __m2mep@?L_ScrambleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHHII@Z;

	// Token: 0x040001B8 RID: 440 RVA: 0x0004A2D0 File Offset: 0x000480D0
	public static method __m2mep@?L_CombineBitmapWarp@@$$FYAHPEAU_BITMAPHANDLE@@QEAUtagPOINT@@0U2@HHI@Z;

	// Token: 0x040001B9 RID: 441 RVA: 0x0004A2C0 File Offset: 0x000480C0
	public static method __m2mep@?L_SetOverlayBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H0I@Z;

	// Token: 0x040001BA RID: 442 RVA: 0x0004A2B0 File Offset: 0x000480B0
	public static method __m2mep@?L_GetOverlayBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H0II@Z;

	// Token: 0x040001BB RID: 443 RVA: 0x0004A2A0 File Offset: 0x000480A0
	public static method __m2mep@?L_SetOverlayAttributes@@$$FYAHPEAU_BITMAPHANDLE@@HPEAU_OVERLAYATTRIBUTES@@I@Z;

	// Token: 0x040001BC RID: 444 RVA: 0x0004A290 File Offset: 0x00048090
	public static method __m2mep@?L_GetOverlayAttributes@@$$FYAHPEAU_BITMAPHANDLE@@HPEAU_OVERLAYATTRIBUTES@@II@Z;

	// Token: 0x040001BD RID: 445 RVA: 0x0004A280 File Offset: 0x00048080
	public static method __m2mep@?L_UpdateBitmapOverlayBits@@$$FYAHPEAU_BITMAPHANDLE@@HI@Z;

	// Token: 0x040001BE RID: 446 RVA: 0x0004A270 File Offset: 0x00048070
	public static method __m2mep@?L_GetOverlayCount@@$$FYAHPEAU_BITMAPHANDLE@@PEAII@Z;

	// Token: 0x040001BF RID: 447 RVA: 0x0004A260 File Offset: 0x00048060
	public static method __m2mep@?L_CreateLeadDC@@$$FYAPEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001C0 RID: 448 RVA: 0x0004A250 File Offset: 0x00048050
	public static method __m2mep@?L_DeleteLeadDC@@$$FYAHPEAUHDC__@@@Z;

	// Token: 0x040001C1 RID: 449 RVA: 0x0004A240 File Offset: 0x00048040
	public static method __m2mep@?L_GetBitmapAlpha@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001C2 RID: 450 RVA: 0x0004A230 File Offset: 0x00048030
	public static method __m2mep@?L_SetBitmapAlpha@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x040001C3 RID: 451 RVA: 0x0004A220 File Offset: 0x00048020
	public static method __m2mep@?L_SetBitmapAlphaValues@@$$FYAHPEAU_BITMAPHANDLE@@G@Z;

	// Token: 0x040001C4 RID: 452 RVA: 0x0004A210 File Offset: 0x00048010
	public static method __m2mep@?L_ShearBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHK@Z;

	// Token: 0x040001C5 RID: 453 RVA: 0x0004A200 File Offset: 0x00048000
	public static method __m2mep@?L_HasExpired@@$$FYAHXZ;

	// Token: 0x040001C6 RID: 454 RVA: 0x0004A1F0 File Offset: 0x00047FF0
	public static method __m2mep@?L_SkipPath@@$$FYAPEB_WPEB_W@Z;

	// Token: 0x040001C7 RID: 455 RVA: 0x0004A1E0 File Offset: 0x00047FE0
	public static method __m2mep@?L_IsMissingFile@@$$FYAHPEB_W@Z;

	// Token: 0x040001C8 RID: 456 RVA: 0x0004A1D0 File Offset: 0x00047FD0
	public static method __m2mep@?L_CombineBitmapKrn@@$$FYAHPEAU_BITMAPHANDLE@@HHHH0HHI@Z;

	// Token: 0x040001C9 RID: 457 RVA: 0x0004A1C0 File Offset: 0x00047FC0
	public static method __m2mep@?L_IntGetMinMaxValGray@@$$FYAHPEAU_BITMAPHANDLE@@PEA_J1@Z;

	// Token: 0x040001CA RID: 458 RVA: 0x0004A1B0 File Offset: 0x00047FB0
	public static method __m2mep@?L_IntCheckShutdown@@$$FYAHXZ;

	// Token: 0x040001CB RID: 459 RVA: 0x0004A1A0 File Offset: 0x00047FA0
	public static method __m2mep@?L_IntShutdown2@@$$FYAXI@Z;

	// Token: 0x040001CC RID: 460 RVA: 0x0004A190 File Offset: 0x00047F90
	public static method __m2mep@?L_AllocHugeMemory@@$$FYAPEAUtagHugeMemoryHandle@@I@Z;

	// Token: 0x040001CD RID: 461 RVA: 0x0004A180 File Offset: 0x00047F80
	public static method __m2mep@?L_FreeHugeMemory@@$$FYAXPEAUtagHugeMemoryHandle@@@Z;

	// Token: 0x040001CE RID: 462 RVA: 0x0004A170 File Offset: 0x00047F70
	public static method __m2mep@?L_AccessHugeMemory@@$$FYAHPEAUtagHugeMemoryHandle@@PEAPEAXII@Z;

	// Token: 0x040001CF RID: 463 RVA: 0x0004A160 File Offset: 0x00047F60
	public static method __m2mep@?L_ZeroHugeMemory@@$$FYAHPEAUtagHugeMemoryHandle@@II@Z;

	// Token: 0x040001D0 RID: 464 RVA: 0x0004A150 File Offset: 0x00047F50
	public static method __m2mep@?L_DuplicateLUT@@$$FYAHPEFAPEAUtagRGBQUAD@@PEFAIPEFAPEAUtagL_RGBQUAD16@@1I@Z;

	// Token: 0x040001D1 RID: 465 RVA: 0x0004A140 File Offset: 0x00047F40
	public static method __m2mep@?L_IsBitmapLUTLengthValid@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001D2 RID: 466 RVA: 0x0004A130 File Offset: 0x00047F30
	public static method __m2mep@?L_GetLUT16@@$$FYAPEAUtagL_RGBQUAD16@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001D3 RID: 467 RVA: 0x0004A120 File Offset: 0x00047F20
	public static method __m2mep@?L_BitmapHasMeaningfulAlpha@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001D4 RID: 468 RVA: 0x0004A110 File Offset: 0x00047F10
	public static method __m2mep@?L_IntBeginCopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0IPEAI@Z;

	// Token: 0x040001D5 RID: 469 RVA: 0x0004A100 File Offset: 0x00047F00
	public static method __m2mep@?L_IntEndCopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040001D6 RID: 470 RVA: 0x0004A0F0 File Offset: 0x00047EF0
	public static method __m2mep@?L_IntCopyBitmapAccess@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001D7 RID: 471 RVA: 0x0004A0E0 File Offset: 0x00047EE0
	public static method __m2mep@?L_IntAccessBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAH@Z;

	// Token: 0x040001D8 RID: 472 RVA: 0x0004A0D0 File Offset: 0x00047ED0
	public static method __m2mep@?L_IntReleaseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x040001D9 RID: 473 RVA: 0x0004A0C0 File Offset: 0x00047EC0
	public static method __m2mep@?L_StartResizeBitmap2@@$$J0YAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAXHH@Z;

	// Token: 0x040001DA RID: 474 RVA: 0x0004A0B0 File Offset: 0x00047EB0
	public static method __m2mep@?L_InitBitmapWithCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@IHHHQEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DB RID: 475 RVA: 0x0004A0A0 File Offset: 0x00047EA0
	public static method __m2mep@?L_CreateBitmapWithCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@IIIIIIPEAUtagRGBQUAD@@IPEAE_KQEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DC RID: 476 RVA: 0x0004A090 File Offset: 0x00047E90
	public static method __m2mep@?L_SetBitmapDataCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@QEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DD RID: 477 RVA: 0x0004A080 File Offset: 0x00047E80
	public static method __m2mep@?L_GetBitmapDataCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DE RID: 478 RVA: 0x0004A070 File Offset: 0x00047E70
	public static method __m2mep@?L_IntResizeBitmap@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001DF RID: 479 RVA: 0x0004A060 File Offset: 0x00047E60
	public static method __m2mep@?L_PadPixelData@@$$J0YAHPEAEHHHHH@Z;

	// Token: 0x040001E0 RID: 480 RVA: 0x0004A050 File Offset: 0x00047E50
	public static method __m2mep@?L_WriteEvent@@$$J0YAXPEB_WW4L_EVENT_LEVEL@@@Z;

	// Token: 0x040001E1 RID: 481 RVA: 0x0004A040 File Offset: 0x00047E40
	public static method __m2mep@?L_CopyMetaBitmap@@$$J0YAHPEAU_METABITMAP@@0@Z;

	// Token: 0x040001E2 RID: 482 RVA: 0x0004A030 File Offset: 0x00047E30
	public static method __m2mep@?L_CopyMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU1@H@Z;

	// Token: 0x040001E3 RID: 483 RVA: 0x0004A020 File Offset: 0x00047E20
	public static method __m2mep@?L_DeleteMetaBitmap@@$$J0YAXPEAU_METABITMAP@@@Z;

	// Token: 0x040001E4 RID: 484 RVA: 0x0004A010 File Offset: 0x00047E10
	public static method __m2mep@?L_GetMetafileInfo@@$$J0YAHPEAUHMETAFILE__@@PEAU_METABITMAP@@@Z;

	// Token: 0x040001E5 RID: 485 RVA: 0x0004A000 File Offset: 0x00047E00
	public static method __m2mep@?L_PaintMetaBitmap@@$$J0YAHPEAUHDC__@@PEAU_METABITMAP@@PEAUtagRECT@@@Z;

	// Token: 0x040001E6 RID: 486 RVA: 0x00049FF0 File Offset: 0x00047DF0
	public static method __m2mep@?L_AllocateMetaBitmapBits@@$$J0YAHPEAU_METABITMAP@@PEAPEAXPEAI@Z;

	// Token: 0x040001E7 RID: 487 RVA: 0x00049FE0 File Offset: 0x00047DE0
	public static method __m2mep@?L_LoadMetaBitmap@@$$J0YAHPEA_WPEAU_METABITMAP@@@Z;

	// Token: 0x040001E8 RID: 488 RVA: 0x00049FD0 File Offset: 0x00047DD0
	public static method __m2mep@?L_ParseMetaBits@@$$J0YAHPEAEIPEAU_METABITMAP@@H@Z;

	// Token: 0x040001E9 RID: 489 RVA: 0x00049FC0 File Offset: 0x00047DC0
	public static method __m2mep@?L_CopyLeadRgnPtr@@$$J0YAPEAXPEAXPEAH@Z;

	// Token: 0x040001EA RID: 490 RVA: 0x00049FB0 File Offset: 0x00047DB0
	public static method __m2mep@?L_CopyBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@0HH@Z;

	// Token: 0x040001EB RID: 491 RVA: 0x00049FA0 File Offset: 0x00047DA0
	public static method __m2mep@?L_IntRotateBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HHH@Z;

	// Token: 0x040001EC RID: 492 RVA: 0x00049F90 File Offset: 0x00047D90
	public static method __m2mep@?L_FlipBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001ED RID: 493 RVA: 0x00049F80 File Offset: 0x00047D80
	public static method __m2mep@?L_ReverseBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001EE RID: 494 RVA: 0x00049F70 File Offset: 0x00047D70
	public static method __m2mep@?L_SizeBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x040001EF RID: 495 RVA: 0x00049F60 File Offset: 0x00047D60
	public static method __m2mep@?L_CopyLeadRgn@@$$J0YAHPEAPEAU_LEADRGN@@PEAU1@@Z;

	// Token: 0x040001F0 RID: 496 RVA: 0x00049F50 File Offset: 0x00047D50
	public static method __m2mep@?L_ConvertHandleToRgn@@$$J0YAHPEAUHRGN__@@PEAPEAU_LEADRGN@@H@Z;

	// Token: 0x040001F1 RID: 497 RVA: 0x00049F40 File Offset: 0x00047D40
	public static method __m2mep@?L_SetBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAU_LEADRGN@@I@Z;

	// Token: 0x040001F2 RID: 498 RVA: 0x00049F30 File Offset: 0x00047D30
	public static method __m2mep@?L_OffsetLeadRgn@@$$J0YAHPEAU_LEADRGN@@HH@Z;

	// Token: 0x040001F3 RID: 499 RVA: 0x00049F20 File Offset: 0x00047D20
	public static method __m2mep@?L_IntShearBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001F4 RID: 500 RVA: 0x00049F10 File Offset: 0x00047D10
	public static method __m2mep@?L_IntSetBitmapRgnColor@@$$J0YAHPEAU_BITMAPHANDLE@@KI@Z;

	// Token: 0x040001F5 RID: 501 RVA: 0x00049F00 File Offset: 0x00047D00
	public static method __m2mep@?L_IntSetBitmapRgnMagicWand@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKKIH@Z;

	// Token: 0x040001F6 RID: 502 RVA: 0x00049EF0 File Offset: 0x00047CF0
	public static method __m2mep@?L_IntSetBitmapRgnRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x040001F7 RID: 503 RVA: 0x00049EE0 File Offset: 0x00047CE0
	public static method __m2mep@?L_FlipLeadRgn@@$$J0YAHPEAU_LEADRGN@@H@Z;

	// Token: 0x040001F8 RID: 504 RVA: 0x00049ED0 File Offset: 0x00047CD0
	public static method __m2mep@?L_RotateLeadRgn@@$$J0YAHPEAU_LEADRGN@@HHHHH@Z;

	// Token: 0x040001F9 RID: 505 RVA: 0x00049EC0 File Offset: 0x00047CC0
	public static method __m2mep@?L_FrameBitmapRgn2@@$$J0YAHPEAUHDC__@@PEAUHRGN__@@PEAUtagRECT@@I@Z;

	// Token: 0x040001FA RID: 506 RVA: 0x00049EB0 File Offset: 0x00047CB0
	public static method __m2mep@?L_GetDitherFlags@@$$J0YAXPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAH2@Z;

	// Token: 0x040001FB RID: 507 RVA: 0x00049EA0 File Offset: 0x00047CA0
	public static method __m2mep@?L_IntGetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAPEAUHRGN__@@PEAH@Z;

	// Token: 0x040001FC RID: 508 RVA: 0x00049E90 File Offset: 0x00047C90
	public static method __m2mep@?L_ConvertToMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001FD RID: 509 RVA: 0x00049E80 File Offset: 0x00047C80
	public static method __m2mep@?L_ConvertFromMetafile@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x040001FE RID: 510 RVA: 0x00049E70 File Offset: 0x00047C70
	public static method __m2mep@?L_ChangeToMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001FF RID: 511 RVA: 0x00049E60 File Offset: 0x00047C60
	public static method __m2mep@?L_ChangeFromMetafile@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000200 RID: 512 RVA: 0x00049E50 File Offset: 0x00047C50
	public static method __m2mep@?L_GetResizedRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAUtagRECT@@1PEAPEAUHRGN__@@PEAH@Z;

	// Token: 0x04000201 RID: 513 RVA: 0x00049E40 File Offset: 0x00047C40
	public static method __m2mep@?L_SegmentsToRegion@@$$J0YAHPEAPEAU_LEADRGN@@PEBUtagPOINT@@PEBW4tagL_SEGMENTTYPE@@II@Z;

	// Token: 0x04000202 RID: 514 RVA: 0x00049E30 File Offset: 0x00047C30
	public static method __m2mep@?L_RegionToSegments@@$$J0YAHPEAU_LEADRGN@@PEAPEAUtagPOINT@@PEAPEAW4tagL_SEGMENTTYPE@@PEAI@Z;

	// Token: 0x04000203 RID: 515 RVA: 0x00049E20 File Offset: 0x00047C20
	public static method __m2mep@?L_FreeRegionSegments@@$$J0YAXPEAPEAUtagPOINT@@PEAPEAW4tagL_SEGMENTTYPE@@@Z;

	// Token: 0x04000204 RID: 516 RVA: 0x00049E10 File Offset: 0x00047C10
	public static method __m2mep@?L_DIBToLead@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x04000205 RID: 517 RVA: 0x00049E00 File Offset: 0x00047C00
	public static method __m2mep@?L_CheckPaintCallbackData@@$$J0YAHPEAU_PAINTCALLBACKDATA@@0PEAU_BITMAPHANDLE@@PEAUtagRECT@@@Z;

	// Token: 0x04000206 RID: 518 RVA: 0x00049DF0 File Offset: 0x00047BF0
	public static method __m2mep@?L_AppendPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000207 RID: 519 RVA: 0x00049DE0 File Offset: 0x00047BE0
	public static method __m2mep@?L_CancelPlaybackWait@@$$J0YAHPEAUHPLAYBACK__@@@Z;

	// Token: 0x04000208 RID: 520 RVA: 0x00049DD0 File Offset: 0x00047BD0
	public static method __m2mep@?L_ChangeFromDDB@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUHBITMAP__@@PEAUHPALETTE__@@@Z;

	// Token: 0x04000209 RID: 521 RVA: 0x00049DC0 File Offset: 0x00047BC0
	public static method __m2mep@?L_ChangeToDDB@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400020A RID: 522 RVA: 0x00049DB0 File Offset: 0x00047BB0
	public static method __m2mep@?L_ClearPlaybackUpdateRect@@$$J0YAHPEAUHPLAYBACK__@@@Z;

	// Token: 0x0400020B RID: 523 RVA: 0x00049DA0 File Offset: 0x00047BA0
	public static method __m2mep@?L_ClipboardReady@@$$J0YAHXZ;

	// Token: 0x0400020C RID: 524 RVA: 0x00049D90 File Offset: 0x00047B90
	public static method __m2mep@?L_ConvertColorSpace@@$$J0YAHPEAE0HHH@Z;

	// Token: 0x0400020D RID: 525 RVA: 0x00049D80 File Offset: 0x00047B80
	public static method __m2mep@?L_ConvertFromDDB@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUHBITMAP__@@PEAUHPALETTE__@@@Z;

	// Token: 0x0400020E RID: 526 RVA: 0x00049D70 File Offset: 0x00047B70
	public static method __m2mep@?L_ConvertToDDB@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400020F RID: 527 RVA: 0x00049D60 File Offset: 0x00047B60
	public static method __m2mep@?L_CopyFromClipboard@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000210 RID: 528 RVA: 0x00049D50 File Offset: 0x00047B50
	public static method __m2mep@?L_CopyToClipboard@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000211 RID: 529 RVA: 0x00049D40 File Offset: 0x00047B40
	public static method __m2mep@?L_CreatePaintPalette@@$$J0YAPEAUHPALETTE__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000212 RID: 530 RVA: 0x00049D30 File Offset: 0x00047B30
	public static method __m2mep@?L_CreatePlayback@@$$J0YAHPEAPEAUHPLAYBACK__@@PEAU_BITMAPHANDLE@@PEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000213 RID: 531 RVA: 0x00049D20 File Offset: 0x00047B20
	public static method __m2mep@?L_DestroyPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAPEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000214 RID: 532 RVA: 0x00049D10 File Offset: 0x00047B10
	public static method __m2mep@?L_GetDisplayMode@@$$J0YAIXZ;

	// Token: 0x04000215 RID: 533 RVA: 0x00049D00 File Offset: 0x00047B00
	public static method __m2mep@?L_GetPaintContrast@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000216 RID: 534 RVA: 0x00049CF0 File Offset: 0x00047AF0
	public static method __m2mep@?L_GetPaintGamma@@$$J0YAIPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000217 RID: 535 RVA: 0x00049CE0 File Offset: 0x00047AE0
	public static method __m2mep@?L_GetPaintIntensity@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000218 RID: 536 RVA: 0x00049CD0 File Offset: 0x00047AD0
	public static method __m2mep@?L_GetPlaybackDelay@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x04000219 RID: 537 RVA: 0x00049CC0 File Offset: 0x00047AC0
	public static method __m2mep@?L_GetPlaybackIndex@@$$J0YAHPEAUHPLAYBACK__@@PEAH@Z;

	// Token: 0x0400021A RID: 538 RVA: 0x00049CB0 File Offset: 0x00047AB0
	public static method __m2mep@?L_GetPlaybackState@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x0400021B RID: 539 RVA: 0x00049CA0 File Offset: 0x00047AA0
	public static method __m2mep@?L_GetPlaybackUpdateRect@@$$J0YAHPEAUHPLAYBACK__@@PEAUtagRECT@@H@Z;

	// Token: 0x0400021C RID: 540 RVA: 0x00049C90 File Offset: 0x00047A90
	public static method __m2mep@?L_PaintDC@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x0400021D RID: 541 RVA: 0x00049C80 File Offset: 0x00047A80
	public static method __m2mep@?L_PaintDCBuffer@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x0400021E RID: 542 RVA: 0x00049C70 File Offset: 0x00047A70
	public static method __m2mep@?L_PaintDCOverlayCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@HPEAUtagRECT@@222I@Z;

	// Token: 0x0400021F RID: 543 RVA: 0x00049C60 File Offset: 0x00047A60
	public static method __m2mep@?L_PaintDCBufferCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000220 RID: 544 RVA: 0x00049C50 File Offset: 0x00047A50
	public static method __m2mep@?L_PaintDCCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000221 RID: 545 RVA: 0x00049C40 File Offset: 0x00047A40
	public static method __m2mep@?L_PaintRgnDCCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000222 RID: 546 RVA: 0x00049C30 File Offset: 0x00047A30
	public static method __m2mep@?L_PaintRgnDCBufferCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000223 RID: 547 RVA: 0x00049C20 File Offset: 0x00047A20
	public static method __m2mep@?L_ProcessPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x04000224 RID: 548 RVA: 0x00049C10 File Offset: 0x00047A10
	public static method __m2mep@?L_RGBtoHSV@@$$J0YA?AU_HSVREF@@K@Z;

	// Token: 0x04000225 RID: 549 RVA: 0x00049C00 File Offset: 0x00047A00
	public static method __m2mep@?L_HSVtoRGB@@$$J0YAKU_HSVREF@@@Z;

	// Token: 0x04000226 RID: 550 RVA: 0x00049BF0 File Offset: 0x000479F0
	public static method __m2mep@?L_SetDisplayMode@@$$J0YAIII@Z;

	// Token: 0x04000227 RID: 551 RVA: 0x00049BE0 File Offset: 0x000479E0
	public static method __m2mep@?L_SetPaintContrast@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000228 RID: 552 RVA: 0x00049BD0 File Offset: 0x000479D0
	public static method __m2mep@?L_SetPaintGamma@@$$J0YAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000229 RID: 553 RVA: 0x00049BC0 File Offset: 0x000479C0
	public static method __m2mep@?L_SetPaintIntensity@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400022A RID: 554 RVA: 0x00049BB0 File Offset: 0x000479B0
	public static method __m2mep@?L_SetPlaybackIndex@@$$J0YAHPEAUHPLAYBACK__@@H@Z;

	// Token: 0x0400022B RID: 555 RVA: 0x00049BA0 File Offset: 0x000479A0
	public static method __m2mep@?L_UnderlayBitmap@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x0400022C RID: 556 RVA: 0x00049B90 File Offset: 0x00047990
	public static method __m2mep@?L_ValidatePlaybackLines@@$$J0YAHPEAUHPLAYBACK__@@HH@Z;

	// Token: 0x0400022D RID: 557 RVA: 0x00049B80 File Offset: 0x00047980
	public static method __m2mep@?L_WindowLevel@@$$J0YAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@II@Z;

	// Token: 0x0400022E RID: 558 RVA: 0x00049B70 File Offset: 0x00047970
	public static method __m2mep@?L_WindowLevelExt@@$$J0YAHPEAU_BITMAPHANDLE@@HHPEAUtagL_RGBQUAD16@@II@Z;

	// Token: 0x0400022F RID: 559 RVA: 0x00049B60 File Offset: 0x00047960
	public static method __m2mep@?L_WindowLevelFillLUT@@$$J0YAHPEAUtagRGBQUAD@@IKKHHIIHHHI@Z;

	// Token: 0x04000230 RID: 560 RVA: 0x00049B50 File Offset: 0x00047950
	public static method __m2mep@?L_WindowLevelFillLUT2@@$$J0YAHPEAUtagRGBQUAD@@IKKHHIIHHHI@Z;

	// Token: 0x04000231 RID: 561 RVA: 0x00049B40 File Offset: 0x00047940
	public static method __m2mep@?L_WindowLevelFillLUTExt@@$$J0YAHPEAUtagL_RGBQUAD16@@IU1@1HHIIHHHI@Z;

	// Token: 0x04000232 RID: 562 RVA: 0x00049B30 File Offset: 0x00047930
	public static method __m2mep@?L_GetBitmapClipSegments@@$$J0YAHPEAU_BITMAPHANDLE@@HPEAI1@Z;

	// Token: 0x04000233 RID: 563 RVA: 0x00049B20 File Offset: 0x00047920
	public static method __m2mep@?L_GetBitmapClipSegmentsMax@@$$J0YAHPEAU_BITMAPHANDLE@@PEAI@Z;

	// Token: 0x04000234 RID: 564 RVA: 0x00049B10 File Offset: 0x00047910
	public static method __m2mep@?L_PrintBitmap@@$$J0YAPEAUHDC__@@PEAU1@PEAU_BITMAPHANDLE@@HHHHH@Z;

	// Token: 0x04000235 RID: 565 RVA: 0x00049B00 File Offset: 0x00047900
	public static method __m2mep@?L_PrintBitmapFast@@$$J0YAPEAUHDC__@@PEAU1@PEAU_BITMAPHANDLE@@HHHHH@Z;

	// Token: 0x04000236 RID: 566 RVA: 0x00049AF0 File Offset: 0x000478F0
	public static method __m2mep@?L_ScreenCaptureBitmap@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUtagRECT@@@Z;

	// Token: 0x04000237 RID: 567 RVA: 0x00049AE0 File Offset: 0x000478E0
	public static method __m2mep@?L_BitmapHasRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000238 RID: 568 RVA: 0x00049AD0 File Offset: 0x000478D0
	public static method __m2mep@?L_CreateMaskFromBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000239 RID: 569 RVA: 0x00049AC0 File Offset: 0x000478C0
	public static method __m2mep@?L_CurveToBezier@@$$J0YAHPEAU_CURVE@@PEAHPEAUtagPOINT@@@Z;

	// Token: 0x0400023A RID: 570 RVA: 0x00049AB0 File Offset: 0x000478B0
	public static method __m2mep@?L_FrameBitmapRgn@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@I@Z;

	// Token: 0x0400023B RID: 571 RVA: 0x00049AA0 File Offset: 0x000478A0
	public static method __m2mep@?L_ColorBitmapRgn@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@K@Z;

	// Token: 0x0400023C RID: 572 RVA: 0x00049A90 File Offset: 0x00047890
	public static method __m2mep@?L_FreeBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400023D RID: 573 RVA: 0x00049A80 File Offset: 0x00047880
	public static method __m2mep@?L_GetBitmapRgnArea@@$$J0YAHPEAU_BITMAPHANDLE@@PEA_K@Z;

	// Token: 0x0400023E RID: 574 RVA: 0x00049A70 File Offset: 0x00047870
	public static method __m2mep@?L_GetBitmapRgnBounds@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@@Z;

	// Token: 0x0400023F RID: 575 RVA: 0x00049A60 File Offset: 0x00047860
	public static method __m2mep@?L_GetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAPEAUHRGN__@@@Z;

	// Token: 0x04000240 RID: 576 RVA: 0x00049A50 File Offset: 0x00047850
	public static method __m2mep@?L_IsPtInBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000241 RID: 577 RVA: 0x00049A40 File Offset: 0x00047840
	public static method __m2mep@?L_OffsetBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000242 RID: 578 RVA: 0x00049A30 File Offset: 0x00047830
	public static method __m2mep@?L_PaintRgnDC@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000243 RID: 579 RVA: 0x00049A20 File Offset: 0x00047820
	public static method __m2mep@?L_PaintRgnDCBuffer@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000244 RID: 580 RVA: 0x00049A10 File Offset: 0x00047810
	public static method __m2mep@?L_SetBitmapRgnColor@@$$J0YAHPEAU_BITMAPHANDLE@@KI@Z;

	// Token: 0x04000245 RID: 581 RVA: 0x00049A00 File Offset: 0x00047800
	public static method __m2mep@?L_SetBitmapRgnColorHSVRange@@$$J0YAHPEAU_BITMAPHANDLE@@U_HSVREF@@1I@Z;

	// Token: 0x04000246 RID: 582 RVA: 0x000499F0 File Offset: 0x000477F0
	public static method __m2mep@?L_SetBitmapRgnColorRGBRange@@$$J0YAHPEAU_BITMAPHANDLE@@KKI@Z;

	// Token: 0x04000247 RID: 583 RVA: 0x000499E0 File Offset: 0x000477E0
	public static method __m2mep@?L_SetBitmapRgnMagicWand@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKI@Z;

	// Token: 0x04000248 RID: 584 RVA: 0x000499D0 File Offset: 0x000477D0
	public static method __m2mep@?L_SetBitmapRgnEllipse@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x04000249 RID: 585 RVA: 0x000499C0 File Offset: 0x000477C0
	public static method __m2mep@?L_SetBitmapRgnFromMask@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@0I@Z;

	// Token: 0x0400024A RID: 586 RVA: 0x000499B0 File Offset: 0x000477B0
	public static method __m2mep@?L_SetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUHRGN__@@I@Z;

	// Token: 0x0400024B RID: 587 RVA: 0x000499A0 File Offset: 0x000477A0
	public static method __m2mep@?L_SetBitmapRgnPolygon@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagPOINT@@III@Z;

	// Token: 0x0400024C RID: 588 RVA: 0x00049990 File Offset: 0x00047790
	public static method __m2mep@?L_SetBitmapRgnRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x0400024D RID: 589 RVA: 0x00049980 File Offset: 0x00047780
	public static method __m2mep@?L_SetBitmapRgnRoundRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@HHI@Z;

	// Token: 0x0400024E RID: 590 RVA: 0x00049970 File Offset: 0x00047770
	public static method __m2mep@?L_SetBitmapRgnCurve@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAU_CURVE@@I@Z;

	// Token: 0x0400024F RID: 591 RVA: 0x00049960 File Offset: 0x00047760
	public static method __m2mep@?L_GetBitmapRgnData@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@HPEAX@Z;

	// Token: 0x04000250 RID: 592 RVA: 0x00049950 File Offset: 0x00047750
	public static method __m2mep@?L_SetBitmapRgnData@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@HPEAXI@Z;

	// Token: 0x04000251 RID: 593 RVA: 0x00049940 File Offset: 0x00047740
	public static method __m2mep@?L_SetBitmapRgnClip@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000252 RID: 594 RVA: 0x00049930 File Offset: 0x00047730
	public static method __m2mep@?L_GetBitmapRgnClip@@$$J0YAHPEAU_BITMAPHANDLE@@PEAH@Z;

	// Token: 0x04000253 RID: 595 RVA: 0x00049920 File Offset: 0x00047720
	public static method __m2mep@?L_GetBitmapRgnBoundsClip@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@@Z;

	// Token: 0x04000254 RID: 596 RVA: 0x00049910 File Offset: 0x00047710
	public static method __m2mep@?L_ConvertFromWMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000255 RID: 597 RVA: 0x00049900 File Offset: 0x00047700
	public static method __m2mep@?L_ConvertFromWMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@IIK@Z;

	// Token: 0x04000256 RID: 598 RVA: 0x000498F0 File Offset: 0x000476F0
	public static method __m2mep@?L_ChangeFromWMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000257 RID: 599 RVA: 0x000498E0 File Offset: 0x000476E0
	public static method __m2mep@?L_ChangeFromWMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@IIK@Z;

	// Token: 0x04000258 RID: 600 RVA: 0x000498D0 File Offset: 0x000476D0
	public static method __m2mep@?L_ConvertToWMF@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000259 RID: 601 RVA: 0x000498C0 File Offset: 0x000476C0
	public static method __m2mep@?L_ChangeToWMF@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400025A RID: 602 RVA: 0x000498B0 File Offset: 0x000476B0
	public static method __m2mep@?L_ConvertFromEMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@II@Z;

	// Token: 0x0400025B RID: 603 RVA: 0x000498A0 File Offset: 0x000476A0
	public static method __m2mep@?L_ConvertFromEMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@IIK@Z;

	// Token: 0x0400025C RID: 604 RVA: 0x00049890 File Offset: 0x00047690
	public static method __m2mep@?L_ChangeFromEMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@II@Z;

	// Token: 0x0400025D RID: 605 RVA: 0x00049880 File Offset: 0x00047680
	public static method __m2mep@?L_ChangeFromEMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@IIK@Z;

	// Token: 0x0400025E RID: 606 RVA: 0x00049870 File Offset: 0x00047670
	public static method __m2mep@?L_ConvertToEMF@@$$J0YAPEAUHENHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400025F RID: 607 RVA: 0x00049860 File Offset: 0x00047660
	public static method __m2mep@?L_ChangeToEMF@@$$J0YAPEAUHENHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000260 RID: 608 RVA: 0x00049850 File Offset: 0x00047650
	public static method __m2mep@?L_PaintDCOverlay@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@HPEAUtagRECT@@222I@Z;

	// Token: 0x04000261 RID: 609 RVA: 0x00049840 File Offset: 0x00047640
	public static method __m2mep@?L_SetBitmapRgnBorder@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKKI@Z;

	// Token: 0x04000262 RID: 610 RVA: 0x00049830 File Offset: 0x00047630
	public static method __m2mep@?L_CalculatePaintModeRectangle@@$$J0YAHIIPEAUtagRECT@@III@Z;

	// Token: 0x04000263 RID: 611 RVA: 0x00049820 File Offset: 0x00047620
	public static method __m2mep@?L_PaintDCCMYKArray@@$$J0YAHPEAUHDC__@@PEAPEAU_BITMAPHANDLE@@IPEAUtagRECT@@222IPEAX@Z;

	// Token: 0x04000264 RID: 612 RVA: 0x00049810 File Offset: 0x00047610
	public static method __m2mep@?L_DoubleBufferEnable@@$$J0YAHPEAXH@Z;

	// Token: 0x04000265 RID: 613 RVA: 0x00049800 File Offset: 0x00047600
	public static method __m2mep@?L_DoubleBufferCreateHandle@@$$J0YAHPEAPEAX@Z;

	// Token: 0x04000266 RID: 614 RVA: 0x000497F0 File Offset: 0x000475F0
	public static method __m2mep@?L_DoubleBufferDestroyHandle@@$$J0YAHPEAX@Z;

	// Token: 0x04000267 RID: 615 RVA: 0x000497E0 File Offset: 0x000475E0
	public static method __m2mep@?L_DoubleBufferBegin@@$$J0YAPEAUHDC__@@PEAXPEAU1@HH@Z;

	// Token: 0x04000268 RID: 616 RVA: 0x000497D0 File Offset: 0x000475D0
	public static method __m2mep@?L_DoubleBufferEnd@@$$J0YAHPEAXPEAUHDC__@@@Z;

	// Token: 0x04000269 RID: 617 RVA: 0x000497C0 File Offset: 0x000475C0
	public static method __m2mep@?L_StartMagGlass@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@PEAU_MAGGLASSOPTIONS@@P6AH0HHPEAE_KPEAX@Z6@Z;

	// Token: 0x0400026A RID: 618 RVA: 0x000497B0 File Offset: 0x000475B0
	public static method __m2mep@?L_StopMagGlass@@$$J0YAHPEAUHWND__@@@Z;

	// Token: 0x0400026B RID: 619 RVA: 0x000497A0 File Offset: 0x000475A0
	public static method __m2mep@?L_UpdateMagGlassRect@@$$J0YAHPEAUHWND__@@PEAUtagRECT@@@Z;

	// Token: 0x0400026C RID: 620 RVA: 0x00049790 File Offset: 0x00047590
	public static method __m2mep@?L_UpdateMagGlassPaintFlags@@$$J0YAHPEAUHWND__@@I@Z;

	// Token: 0x0400026D RID: 621 RVA: 0x00049780 File Offset: 0x00047580
	public static method __m2mep@?L_UpdateMagGlass@@$$J0YAHPEAUHWND__@@PEAKPEAEHHH@Z;

	// Token: 0x0400026E RID: 622 RVA: 0x00049770 File Offset: 0x00047570
	public static method __m2mep@?L_UpdateMagGlassBitmap@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400026F RID: 623 RVA: 0x00049760 File Offset: 0x00047560
	public static method __m2mep@?L_WindowHasMagGlass@@$$J0YAHPEAUHWND__@@@Z;

	// Token: 0x04000270 RID: 624 RVA: 0x00049750 File Offset: 0x00047550
	public static method __m2mep@?L_SetMagGlassOwnerDrawCallback@@$$J0YAHPEAUHWND__@@P6AH0PEAUHDC__@@HHPEAUtagRECT@@PEAX@Z3@Z;

	// Token: 0x04000271 RID: 625 RVA: 0x00049740 File Offset: 0x00047540
	public static method __m2mep@?L_SetMagGlassPaintOptions@@$$J0YAHPEAUHWND__@@PEAU_MAGGLASSPAINTOPTIONS@@@Z;

	// Token: 0x04000272 RID: 626 RVA: 0x00049730 File Offset: 0x00047530
	public static method __m2mep@?L_ShowMagGlass@@$$J0YAHPEAUHWND__@@H@Z;

	// Token: 0x04000273 RID: 627 RVA: 0x00049720 File Offset: 0x00047520
	public static method __m2mep@?L_SetMagGlassPos@@$$J0YAHPEAUHWND__@@HH@Z;

	// Token: 0x04000274 RID: 628 RVA: 0x00049710 File Offset: 0x00047510
	public static method __m2mep@?L_UpdateMagGlassShape@@$$J0YAHPEAUHWND__@@IPEAUHRGN__@@@Z;

	// Token: 0x04000275 RID: 629 RVA: 0x00049700 File Offset: 0x00047500
	public static method __m2mep@?L_CreateGdiPlusPaintCallbacks@@$$J0YAHQEAU_GDIPLUSPAINTCALLBACKOPTIONS@@PEAU_BITMAPHANDLE@@PEAU_PAINTCALLBACKDATA@@@Z;

	// Token: 0x04000276 RID: 630 RVA: 0x000496F0 File Offset: 0x000474F0
	public static method __m2mep@?L_FreeGdiPlusPaintCallbacks@@$$J0YAHPEAU_PAINTCALLBACKDATA@@@Z;

	// Token: 0x04000277 RID: 631 RVA: 0x00015390 File Offset: 0x00013190
	internal static $ArrayType$$$BY0BC@$$CB_W ??_C@_1CE@FMCNOIIM@?$AAC?$AAC?$AAI?$AAT?$AAT?$AA?5?$AAG?$AAr?$AAo?$AAu?$AAp?$AA?5?$AA4?$AA?5?$AAF?$AAa?$AAx?$AA?$AA@;

	// Token: 0x04000278 RID: 632 RVA: 0x000153B8 File Offset: 0x000131B8
	internal static $ArrayType$$$BY0BC@$$CB_W ??_C@_1CE@CILFABAD@?$AAC?$AAC?$AAI?$AAT?$AAT?$AA?5?$AAG?$AAr?$AAo?$AAu?$AAp?$AA?5?$AA3?$AA?5?$AAF?$AAa?$AAx?$AA?$AA@;

	// Token: 0x04000279 RID: 633 RVA: 0x000153E0 File Offset: 0x000131E0
	internal static $ArrayType$$$BY0CN@$$CB_W ??_C@_1FK@BLOJKHLF@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAF?$AAa?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400027A RID: 634 RVA: 0x000456E0 File Offset: 0x000434E0
	internal static $ArrayType$$$BY0CAAA@G BlackDecode;

	// Token: 0x0400027B RID: 635 RVA: 0x000436E0 File Offset: 0x000414E0
	internal static $ArrayType$$$BY0BAAA@G WhiteDecode;

	// Token: 0x0400027C RID: 636 RVA: 0x00043640 File Offset: 0x00041440
	internal static $ArrayType$$$BY0CI@I BlackHighEncode;

	// Token: 0x0400027D RID: 637 RVA: 0x00043540 File Offset: 0x00041340
	internal static $ArrayType$$$BY0EA@I BlackLowEncode;

	// Token: 0x0400027E RID: 638 RVA: 0x000434A0 File Offset: 0x000412A0
	internal static $ArrayType$$$BY0CI@I WhiteHighEncode;

	// Token: 0x0400027F RID: 639 RVA: 0x000433A0 File Offset: 0x000411A0
	internal static $ArrayType$$$BY0EA@I WhiteLowEncode;

	// Token: 0x04000280 RID: 640 RVA: 0x00043380 File Offset: 0x00041180
	internal static $ArrayType$$$BY06I Vertical;

	// Token: 0x04000281 RID: 641 RVA: 0x00043280 File Offset: 0x00041080
	internal static $ArrayType$$$BY0BAA@E ReverseByte;

	// Token: 0x04000282 RID: 642 RVA: 0x00043270 File Offset: 0x00041070
	internal static $ArrayType$$$BY08E BlackMask;

	// Token: 0x04000283 RID: 643 RVA: 0x0004B7B0 File Offset: 0x000495B0
	public static method __m2mep@??$L_CopyMemory@EE@LT_Namespace@@$$FYAXPEAEPEBE_K@Z;

	// Token: 0x04000284 RID: 644 RVA: 0x0004B7A0 File Offset: 0x000495A0
	public static method __m2mep@??$L_SetMemory@E@LT_Namespace@@$$FYAXPEAEH_K@Z;

	// Token: 0x04000285 RID: 645 RVA: 0x0004B790 File Offset: 0x00049590
	public static method __m2mep@??$L_SetMemory@UCCITTG34@@@LT_Namespace@@$$FYAXPEAUCCITTG34@@H_K@Z;

	// Token: 0x04000286 RID: 646 RVA: 0x0004B780 File Offset: 0x00049580
	public static method __m2mep@??$L_SetMemory@UtagRGBQUAD@@@LT_Namespace@@$$FYAXPEAUtagRGBQUAD@@H_K@Z;

	// Token: 0x04000287 RID: 647 RVA: 0x0001543C File Offset: 0x0001323C
	internal static $ArrayType$$$BY05$$CBD ??_C@_05CDJMJPEC@?6?5?5?5?5?$AA@;

	// Token: 0x04000288 RID: 648 RVA: 0x00015448 File Offset: 0x00013248
	internal static $ArrayType$$$BY09$$CBD ??_C@_09OJIABIBL@0x?$CF04XU?0?5?$AA@;

	// Token: 0x04000289 RID: 649 RVA: 0x00015458 File Offset: 0x00013258
	internal static $ArrayType$$$BY0O@$$CBD ??_C@_0O@HIEKPEIL@0x?$CF01X?$CF04XL?0?5?$AA@;

	// Token: 0x0400028A RID: 650 RVA: 0x00015468 File Offset: 0x00013268
	internal static $ArrayType$$$BY0N@$$CBD ??_C@_0N@LFINIKKE@0x?$CF01X?$CF04XL?6?$AA@;

	// Token: 0x0400028B RID: 651 RVA: 0x00015480 File Offset: 0x00013280
	internal static $ArrayType$$$BY0FC@$$CBD ??_C@_0FC@ONGLAPOK@?1?1?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN@;

	// Token: 0x0400028C RID: 652 RVA: 0x000154D4 File Offset: 0x000132D4
	internal static $ArrayType$$$BY03$$CBD ??_C@_03OPBEHGNM@?1?1?6?$AA@;

	// Token: 0x0400028D RID: 653 RVA: 0x000154E0 File Offset: 0x000132E0
	internal static $ArrayType$$$BY0EG@$$CBD ??_C@_0EG@NDAKIMHF@?1?1?5?5CCITT?5Group?53?5and?5Group?54?5co@;

	// Token: 0x0400028E RID: 654 RVA: 0x00015528 File Offset: 0x00013328
	internal static $ArrayType$$$BY0DF@$$CBD ??_C@_0DF@KOAJGNAE@?1?1?5?5Created?5by?5Gabriel?5E?4?5Pislar@;

	// Token: 0x0400028F RID: 655 RVA: 0x00015560 File Offset: 0x00013360
	internal static $ArrayType$$$BY01$$CBD ??_C@_01EEMJAFIK@?6?$AA@;

	// Token: 0x04000290 RID: 656 RVA: 0x00015568 File Offset: 0x00013368
	internal static $ArrayType$$$BY0BN@$$CBD ??_C@_0BN@BONHPFPP@?$CDifndef?5CCITTG34_H_INCLUDED?6?$AA@;

	// Token: 0x04000291 RID: 657 RVA: 0x00015588 File Offset: 0x00013388
	internal static $ArrayType$$$BY0BN@$$CBD ??_C@_0BN@HMGMPBOI@?$CDdefine?5CCITTG34_H_INCLUDED?6?$AA@;

	// Token: 0x04000292 RID: 658 RVA: 0x000155B0 File Offset: 0x000133B0
	internal static $ArrayType$$$BY0FC@$$CBD ??_C@_0FC@IKHDOEJH@?1?1?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?5INCLUDES?5?$DN?$DN?$DN?$DN?$DN?$DN?$DN@;

	// Token: 0x04000293 RID: 659 RVA: 0x00015610 File Offset: 0x00013410
	internal static $ArrayType$$$BY0FC@$$CBD ??_C@_0FC@KEFBFBID@?1?1?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?5CONSTANTS?5?$DN?$DN?$DN?$DN?$DN?$DN@;

	// Token: 0x04000294 RID: 660 RVA: 0x00015670 File Offset: 0x00013470
	internal static $ArrayType$$$BY0FC@$$CBD ??_C@_0FC@JHLHNPCA@?1?1?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?5TYPES?5?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN@;

	// Token: 0x04000295 RID: 661 RVA: 0x000156D0 File Offset: 0x000134D0
	internal static $ArrayType$$$BY0FC@$$CBD ??_C@_0FC@CJKOCIIJ@?1?1?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?5VARIABLES?5?$DN?$DN?$DN?$DN?$DN?$DN@;

	// Token: 0x04000296 RID: 662 RVA: 0x00015728 File Offset: 0x00013528
	internal static $ArrayType$$$BY0CL@$$CBD ??_C@_0CL@HOHPLHKM@static?5L_UINT32?5near?5WhiteLowEnc@;

	// Token: 0x04000297 RID: 663 RVA: 0x00015754 File Offset: 0x00013554
	internal static $ArrayType$$$BY05$$CBD ??_C@_05DOLGELLI@?6?$HN?$DL?6?6?$AA@;

	// Token: 0x04000298 RID: 664 RVA: 0x00015760 File Offset: 0x00013560
	internal static $ArrayType$$$BY0CM@$$CBD ??_C@_0CM@DBJLAMJM@static?5L_UINT32?5near?5WhiteHighEn@;

	// Token: 0x04000299 RID: 665 RVA: 0x00015790 File Offset: 0x00013590
	internal static $ArrayType$$$BY0BI@$$CBD ??_C@_0BI@BMJKECIK@?$CDdefine?5WhiteMaxEncode?5?$AA@;

	// Token: 0x0400029A RID: 666 RVA: 0x000157A8 File Offset: 0x000135A8
	internal static $ArrayType$$$BY0CL@$$CBD ??_C@_0CL@FDHCHKOM@static?5L_UINT32?5near?5BlackLowEnc@;

	// Token: 0x0400029B RID: 667 RVA: 0x000157D8 File Offset: 0x000135D8
	internal static $ArrayType$$$BY0CM@$$CBD ??_C@_0CM@EHGKEAMB@static?5L_UINT32?5near?5BlackHighEn@;

	// Token: 0x0400029C RID: 668 RVA: 0x00015808 File Offset: 0x00013608
	internal static $ArrayType$$$BY0BI@$$CBD ??_C@_0BI@BJIEKJML@?$CDdefine?5BlackMaxEncode?5?$AA@;

	// Token: 0x0400029D RID: 669 RVA: 0x00015820 File Offset: 0x00013620
	internal static $ArrayType$$$BY0CI@$$CBD ??_C@_0CI@EKBILELD@static?5L_UINT16?5near?5WhiteDecode@;

	// Token: 0x0400029E RID: 670 RVA: 0x00015848 File Offset: 0x00013648
	internal static $ArrayType$$$BY0CI@$$CBD ??_C@_0CI@HMMFEEAF@static?5L_UINT16?5near?5BlackDecode@;

	// Token: 0x0400029F RID: 671 RVA: 0x00015870 File Offset: 0x00013670
	internal static $ArrayType$$$BY0FC@$$CBD ??_C@_0FC@OBHDFBPI@?1?1?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?5FUNCTIONS?5?$DN?$DN?$DN?$DN?$DN?$DN@;

	// Token: 0x040002A0 RID: 672 RVA: 0x000158D0 File Offset: 0x000136D0
	internal static $ArrayType$$$BY0FC@$$CBD ??_C@_0FC@MMOMGGIF@?1?1?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?$DN?5END?9OF?9FILE?5?$DN?$DN?$DN?$DN@;

	// Token: 0x040002A1 RID: 673 RVA: 0x00015928 File Offset: 0x00013728
	internal static $ArrayType$$$BY0CA@$$CBD ??_C@_0CA@FDGFMOND@?$CDendif?5?5?1?1?5CCITTG34_H_INCLUDED?6?$AA@;

	// Token: 0x040002A2 RID: 674 RVA: 0x00042BB0 File Offset: 0x000409B0
	internal static $ArrayType$$$BY0GM@UTABLE_STRUCT@@ Black;

	// Token: 0x040002A3 RID: 675 RVA: 0x000424F0 File Offset: 0x000402F0
	internal static $ArrayType$$$BY0GM@UTABLE_STRUCT@@ White;

	// Token: 0x040002A4 RID: 676 RVA: 0x00042440 File Offset: 0x00040240
	internal static $ArrayType$$$BY0L@UTABLE_STRUCT@@ Operation;

	// Token: 0x040002A5 RID: 677 RVA: 0x0004B770 File Offset: 0x00049570
	public static method __m2mep@??$L_CompareMemory@DD@LT_Namespace@@$$FYAHPEBD0_K@Z;

	// Token: 0x040002A6 RID: 678 RVA: 0x00015178 File Offset: 0x00012F78
	public static $ArrayType$$$BY0A@P6AXXZ __xc_z;

	// Token: 0x040002A7 RID: 679 RVA: 0x00042004 File Offset: 0x0003FE04
	public static volatile uint __native_vcclrit_reason;

	// Token: 0x040002A8 RID: 680 RVA: 0x00015170 File Offset: 0x00012F70
	public static $ArrayType$$$BY0A@P6AXXZ __xc_a;

	// Token: 0x040002A9 RID: 681 RVA: 0x00015180 File Offset: 0x00012F80
	public static $ArrayType$$$BY0A@P6AHXZ __xi_a;

	// Token: 0x040002AA RID: 682 RVA: 0x0004C700 File Offset: 0x0004A500
	public static volatile __enative_startup_state __native_startup_state;

	// Token: 0x040002AB RID: 683 RVA: 0x00015190 File Offset: 0x00012F90
	public static $ArrayType$$$BY0A@P6AHXZ __xi_z;

	// Token: 0x040002AC RID: 684 RVA: 0x0004C708 File Offset: 0x0004A508
	public unsafe static volatile void* __native_startup_lock;

	// Token: 0x040002AD RID: 685 RVA: 0x00042000 File Offset: 0x0003FE00
	public static volatile uint __native_dllmain_reason;
}
