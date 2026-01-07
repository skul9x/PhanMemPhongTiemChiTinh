using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using <CppImplementationDetails>;
using <CrtImplementationDetails>;
using Leadtools.ImageProcessing.Utilities;
using Leadtools.Internal;
using std;

// Token: 0x02000001 RID: 1
internal class <Module>
{
	// Token: 0x06000001 RID: 1 RVA: 0x0008DE20 File Offset: 0x0008D220
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInDllMain()
	{
		return (<Module>.__native_dllmain_reason != uint.MaxValue) ? 1 : 0;
	}

	// Token: 0x06000002 RID: 2 RVA: 0x0008DE3C File Offset: 0x0008D23C
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInProcessAttach()
	{
		return (<Module>.__native_dllmain_reason == 1U) ? 1 : 0;
	}

	// Token: 0x06000003 RID: 3 RVA: 0x0008DE54 File Offset: 0x0008D254
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInProcessDetach()
	{
		return (<Module>.__native_dllmain_reason == 0U) ? 1 : 0;
	}

	// Token: 0x06000004 RID: 4 RVA: 0x0008DE6C File Offset: 0x0008D26C
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInVcclrit()
	{
		return (<Module>.__native_vcclrit_reason != uint.MaxValue) ? 1 : 0;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x0008DE88 File Offset: 0x0008D288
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

	// Token: 0x06000006 RID: 6 RVA: 0x0008DEF0 File Offset: 0x0008D2F0
	internal unsafe static int <CrtImplementationDetails>.DefaultDomain.DoNothing(void* cookie)
	{
		GC.KeepAlive(int.MaxValue);
		return 0;
	}

	// Token: 0x06000007 RID: 7 RVA: 0x0008DF10 File Offset: 0x0008D310
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool <CrtImplementationDetails>.DefaultDomain.HasPerProcess()
	{
		if (<Module>.?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A == (TriBool.State)2)
		{
			void** ptr = (void**)(&<Module>.?A0x1386e2db.__xc_mp_a);
			if (ref <Module>.?A0x1386e2db.__xc_mp_a < ref <Module>.?A0x1386e2db.__xc_mp_z)
			{
				while (*(long*)ptr == 0L)
				{
					ptr += 8L / (long)sizeof(void*);
					if (ptr >= (void**)(&<Module>.?A0x1386e2db.__xc_mp_z))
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

	// Token: 0x06000008 RID: 8 RVA: 0x0008DF64 File Offset: 0x0008D364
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

	// Token: 0x06000009 RID: 9 RVA: 0x0008DFE4 File Offset: 0x0008D3E4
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

	// Token: 0x0600000A RID: 10 RVA: 0x0008E020 File Offset: 0x0008D420
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.DefaultDomain.NeedsUninitialization()
	{
		return <Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;
	}

	// Token: 0x0600000B RID: 11 RVA: 0x0008E034 File Offset: 0x0008D434
	internal static void <CrtImplementationDetails>.DefaultDomain.Initialize()
	{
		<Module>.<CrtImplementationDetails>.DoCallBackInDefaultDomain(<Module>.__unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z, null);
	}

	// Token: 0x0600000C RID: 12 RVA: 0x0008F29C File Offset: 0x0008E69C
	internal static void ??__E?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600000D RID: 13 RVA: 0x0008F2B0 File Offset: 0x0008E6B0
	internal static void ??__E?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600000E RID: 14 RVA: 0x0008F2C4 File Offset: 0x0008E6C4
	internal static void ??__E?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA@@YMXXZ()
	{
		<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA = false;
	}

	// Token: 0x0600000F RID: 15 RVA: 0x0008F2D8 File Offset: 0x0008E6D8
	internal static void ??__E?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000010 RID: 16 RVA: 0x0008F2EC File Offset: 0x0008E6EC
	internal static void ??__E?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000011 RID: 17 RVA: 0x0008F300 File Offset: 0x0008E700
	internal static void ??__E?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000012 RID: 18 RVA: 0x0008F314 File Offset: 0x0008E714
	internal static void ??__E?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000013 RID: 19 RVA: 0x0008E220 File Offset: 0x0008D620
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeVtables(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during vtable initialization.\n");
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initterm_m((method*)(&<Module>.?A0x1386e2db.__xi_vt_a), (method*)(&<Module>.?A0x1386e2db.__xi_vt_z));
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x0008E254 File Offset: 0x0008D654
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeDefaultAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load while attempting to initialize the default appdomain.\n");
		<Module>.<CrtImplementationDetails>.DefaultDomain.Initialize();
	}

	// Token: 0x06000015 RID: 21 RVA: 0x0008E274 File Offset: 0x0008D674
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

	// Token: 0x06000016 RID: 22 RVA: 0x0008E310 File Offset: 0x0008D710
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializePerProcess(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during process initialization.\n");
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initatexit_m();
		<Module>._initterm_m((method*)(&<Module>.?A0x1386e2db.__xc_mp_a), (method*)(&<Module>.?A0x1386e2db.__xc_mp_z));
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
		<Module>.?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
	}

	// Token: 0x06000017 RID: 23 RVA: 0x0008E350 File Offset: 0x0008D750
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializePerAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during appdomain initialization.\n");
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initatexit_app_domain();
		<Module>._initterm_m((method*)(&<Module>.?A0x1386e2db.__xc_ma_a), (method*)(&<Module>.?A0x1386e2db.__xc_ma_z));
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x0008E38C File Offset: 0x0008D78C
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeUninitializer(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during registration for the unload events.\n");
		<Module>.<CrtImplementationDetails>.RegisterModuleUninitializer(new EventHandler(<Module>.<CrtImplementationDetails>.LanguageSupport.DomainUnload));
	}

	// Token: 0x06000019 RID: 25 RVA: 0x0008E3B8 File Offset: 0x0008D7B8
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

	// Token: 0x0600001A RID: 26 RVA: 0x0008E050 File Offset: 0x0008D450
	internal static void <CrtImplementationDetails>.LanguageSupport.UninitializeAppDomain()
	{
		<Module>._app_exit_callback();
	}

	// Token: 0x0600001B RID: 27 RVA: 0x0008E064 File Offset: 0x0008D464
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

	// Token: 0x0600001C RID: 28 RVA: 0x0008E0A0 File Offset: 0x0008D4A0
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

	// Token: 0x0600001D RID: 29 RVA: 0x0008E0D8 File Offset: 0x0008D4D8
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

	// Token: 0x0600001E RID: 30 RVA: 0x0008E114 File Offset: 0x0008D514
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

	// Token: 0x0600001F RID: 31 RVA: 0x0008E4C0 File Offset: 0x0008D8C0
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

	// Token: 0x06000020 RID: 32 RVA: 0x0008E5B0 File Offset: 0x0008D9B0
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

	// Token: 0x06000021 RID: 33 RVA: 0x0008E57C File Offset: 0x0008D97C
	internal unsafe static LanguageSupport* <CrtImplementationDetails>.LanguageSupport.{ctor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{ctor}(A_0);
		return A_0;
	}

	// Token: 0x06000022 RID: 34 RVA: 0x0008E598 File Offset: 0x0008D998
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.{dtor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{dtor}(A_0);
	}

	// Token: 0x06000023 RID: 35 RVA: 0x0008E188 File Offset: 0x0008D588
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* {ctor}(gcroot<System::String\u0020^>* A_0)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(null)).ToPointer();
		return A_0;
	}

	// Token: 0x06000024 RID: 36 RVA: 0x0008E1AC File Offset: 0x0008D5AC
	[DebuggerStepThrough]
	internal unsafe static void {dtor}(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x06000025 RID: 37 RVA: 0x0008E1D4 File Offset: 0x0008D5D4
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* =(gcroot<System::String\u0020^>* A_0, string t)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Target = t;
		return A_0;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x0008E1FC File Offset: 0x0008D5FC
	internal unsafe static string PE$AAVString@System@@(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x0008E600 File Offset: 0x0008DA00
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

	// Token: 0x06000028 RID: 40 RVA: 0x0008EB04 File Offset: 0x0008DF04
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock._lock_Construct(object value)
	{
		<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA = null;
		<Module>.<CrtImplementationDetails>.AtExitLock._lock_Set(value);
	}

	// Token: 0x06000029 RID: 41 RVA: 0x0008E630 File Offset: 0x0008DA30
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

	// Token: 0x0600002A RID: 42 RVA: 0x0008E680 File Offset: 0x0008DA80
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

	// Token: 0x0600002B RID: 43 RVA: 0x0008E6A4 File Offset: 0x0008DAA4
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

	// Token: 0x0600002C RID: 44 RVA: 0x0008E6CC File Offset: 0x0008DACC
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.AtExitLock.IsInitialized()
	{
		return (<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get() != null) ? 1 : 0;
	}

	// Token: 0x0600002D RID: 45 RVA: 0x0008EB20 File Offset: 0x0008DF20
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

	// Token: 0x0600002E RID: 46 RVA: 0x0008E6E8 File Offset: 0x0008DAE8
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.RemoveRef()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA += -1;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x0600002F RID: 47 RVA: 0x0008E710 File Offset: 0x0008DB10
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.Enter()
	{
		Monitor.Enter(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
	}

	// Token: 0x06000030 RID: 48 RVA: 0x0008E728 File Offset: 0x0008DB28
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.Exit()
	{
		Monitor.Exit(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
	}

	// Token: 0x06000031 RID: 49 RVA: 0x0008E740 File Offset: 0x0008DB40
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

	// Token: 0x06000032 RID: 50 RVA: 0x0008E764 File Offset: 0x0008DB64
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

	// Token: 0x06000033 RID: 51 RVA: 0x0008EB58 File Offset: 0x0008DF58
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool __alloc_global_lock()
	{
		<Module>.<CrtImplementationDetails>.AtExitLock.AddRef();
		return <Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized();
	}

	// Token: 0x06000034 RID: 52 RVA: 0x0008E788 File Offset: 0x0008DB88
	[DebuggerStepThrough]
	internal static void __dealloc_global_lock()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA += -1;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x06000035 RID: 53 RVA: 0x0008E7B0 File Offset: 0x0008DBB0
	internal unsafe static int _atexit_helper(method func, ulong* __pexit_list_size, method** __ponexitend_e, method** __ponexitbegin_e)
	{
		method system.Void_u0020() = 0L;
		if (func == null)
		{
			return -1;
		}
		if (<Module>.?A0x27fb6efc.__global_lock() == 1)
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
				<Module>.?A0x27fb6efc.__global_unlock();
			}
			if (system.Void_u0020() != null)
			{
				return 0;
			}
		}
		return -1;
	}

	// Token: 0x06000036 RID: 54 RVA: 0x0008E928 File Offset: 0x0008DD28
	internal unsafe static void _exit_callback()
	{
		if (<Module>.?A0x27fb6efc.__exit_list_size != 0UL)
		{
			method* ptr = <Module>._decode_pointer((void*)<Module>.?A0x27fb6efc.__onexitbegin_m);
			method* ptr2 = <Module>._decode_pointer((void*)<Module>.?A0x27fb6efc.__onexitend_m);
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
						method* ptr6 = <Module>._decode_pointer((void*)<Module>.?A0x27fb6efc.__onexitbegin_m);
						method* ptr7 = <Module>._decode_pointer((void*)<Module>.?A0x27fb6efc.__onexitend_m);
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
			<Module>.?A0x27fb6efc.__dealloc_global_lock();
		}
	}

	// Token: 0x06000037 RID: 55 RVA: 0x0008EB70 File Offset: 0x0008DF70
	[DebuggerStepThrough]
	internal static int _initatexit_m()
	{
		int result = 0;
		if (<Module>.?A0x27fb6efc.__alloc_global_lock() == 1)
		{
			<Module>.?A0x27fb6efc.__onexitbegin_m = <Module>._encode_pointer(Marshal.AllocHGlobal(256).ToPointer());
			<Module>.?A0x27fb6efc.__onexitend_m = <Module>.?A0x27fb6efc.__onexitbegin_m;
			<Module>.?A0x27fb6efc.__exit_list_size = 32UL;
			result = 1;
		}
		return result;
	}

	// Token: 0x06000038 RID: 56 RVA: 0x0008EBB8 File Offset: 0x0008DFB8
	internal static method _onexit_m(method _Function)
	{
		return (<Module>._atexit_m(_Function) == -1) ? 0L : _Function;
	}

	// Token: 0x06000039 RID: 57 RVA: 0x0008E9D4 File Offset: 0x0008DDD4
	internal unsafe static int _atexit_m(method func)
	{
		return <Module>._atexit_helper(<Module>._encode_pointer(func), &<Module>.?A0x27fb6efc.__exit_list_size, &<Module>.?A0x27fb6efc.__onexitend_m, &<Module>.?A0x27fb6efc.__onexitbegin_m);
	}

	// Token: 0x0600003A RID: 58 RVA: 0x0008EBD4 File Offset: 0x0008DFD4
	[DebuggerStepThrough]
	internal static int _initatexit_app_domain()
	{
		if (<Module>.?A0x27fb6efc.__alloc_global_lock() == 1)
		{
			<Module>.__onexitbegin_app_domain = <Module>._encode_pointer(Marshal.AllocHGlobal(256).ToPointer());
			<Module>.__onexitend_app_domain = <Module>.__onexitbegin_app_domain;
			<Module>.__exit_list_size_app_domain = 32UL;
		}
		return 1;
	}

	// Token: 0x0600003B RID: 59 RVA: 0x0008E9FC File Offset: 0x0008DDFC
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
				<Module>.?A0x27fb6efc.__dealloc_global_lock();
			}
		}
	}

	// Token: 0x0600003C RID: 60 RVA: 0x0008EC18 File Offset: 0x0008E018
	internal static method _onexit_m_appdomain(method _Function)
	{
		return (<Module>._atexit_m_appdomain(_Function) == -1) ? 0L : _Function;
	}

	// Token: 0x0600003D RID: 61 RVA: 0x0008EADC File Offset: 0x0008DEDC
	[DebuggerStepThrough]
	internal unsafe static int _atexit_m_appdomain(method func)
	{
		return <Module>._atexit_helper(<Module>._encode_pointer(func), &<Module>.__exit_list_size_app_domain, &<Module>.__onexitend_app_domain, &<Module>.__onexitbegin_app_domain);
	}

	// Token: 0x0600003E RID: 62 RVA: 0x0008EC34 File Offset: 0x0008E034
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

	// Token: 0x0600003F RID: 63 RVA: 0x0008EC64 File Offset: 0x0008E064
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

	// Token: 0x06000040 RID: 64 RVA: 0x0008EC8C File Offset: 0x0008E08C
	[DebuggerStepThrough]
	internal static ModuleHandle <CrtImplementationDetails>.ThisModule.Handle()
	{
		return typeof(ThisModule).Module.ModuleHandle;
	}

	// Token: 0x06000041 RID: 65 RVA: 0x0008ECDC File Offset: 0x0008E0DC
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

	// Token: 0x06000042 RID: 66 RVA: 0x0008ECB0 File Offset: 0x0008E0B0
	[DebuggerStepThrough]
	internal static method <CrtImplementationDetails>.ThisModule.ResolveMethod<void\u0020const\u0020*\u0020__clrcall(void)>(method methodToken)
	{
		return <Module>.<CrtImplementationDetails>.ThisModule.Handle().ResolveMethodHandle(methodToken).GetFunctionPointer().ToPointer();
	}

	// Token: 0x06000043 RID: 67 RVA: 0x0008ED0C File Offset: 0x0008E10C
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

	// Token: 0x06000044 RID: 68 RVA: 0x0008ED50 File Offset: 0x0008E150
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

	// Token: 0x06000045 RID: 69 RVA: 0x0008ED94 File Offset: 0x0008E194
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

	// Token: 0x06000046 RID: 70 RVA: 0x0008F284 File Offset: 0x0008E684
	internal static void ??__E?A0xaf9fa29e@LT_NaN@@YMXXZ()
	{
		<Module>.?A0xaf9fa29e.LT_NaN = <Module>.?A0xaf9fa29e._mynan;
	}

	// Token: 0x06000047 RID: 71 RVA: 0x000015D0 File Offset: 0x000009D0
	internal static int L_GetScreenDpiX()
	{
		return LtSystemExports.L_GetScreenDpiX();
	}

	// Token: 0x06000048 RID: 72 RVA: 0x000015E4 File Offset: 0x000009E4
	internal static int L_GetScreenDpiY()
	{
		return LtSystemExports.L_GetScreenDpiY();
	}

	// Token: 0x06000049 RID: 73 RVA: 0x000015F8 File Offset: 0x000009F8
	internal unsafe static void* L_MemoryCopy(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCopy(dest, src, count);
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00001610 File Offset: 0x00000A10
	internal unsafe static void L_MemoryMove(void* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryMove(dest, src, count);
	}

	// Token: 0x0600004B RID: 75 RVA: 0x00001628 File Offset: 0x00000A28
	internal unsafe static int L_MemoryCompare(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare(dest, src, count);
	}

	// Token: 0x0600004C RID: 76 RVA: 0x00001640 File Offset: 0x00000A40
	internal unsafe static int L_MemoryCompareI(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompareI(dest, src, count);
	}

	// Token: 0x0600004D RID: 77 RVA: 0x00001658 File Offset: 0x00000A58
	internal unsafe static void L_MemorySet(void* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet(dest, c, count);
	}

	// Token: 0x0600004E RID: 78 RVA: 0x00001670 File Offset: 0x00000A70
	internal unsafe static void* L_MemoryChr(void* buf, int c, ulong count)
	{
		return LtSystemExports.L_MemoryChr(buf, c, count);
	}

	// Token: 0x0600004F RID: 79 RVA: 0x00001688 File Offset: 0x00000A88
	internal unsafe static void* L_GlobalAlloc(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalAlloc(num, size, line, fileName);
	}

	// Token: 0x06000050 RID: 80 RVA: 0x000016A0 File Offset: 0x00000AA0
	internal unsafe static void* L_GlobalAllocInit(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalAllocInit(num, size, line, fileName);
	}

	// Token: 0x06000051 RID: 81 RVA: 0x000016B8 File Offset: 0x00000AB8
	internal unsafe static void* L_GlobalRealloc(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalRealloc(ptr, size, line, fileName);
	}

	// Token: 0x06000052 RID: 82 RVA: 0x000016D0 File Offset: 0x00000AD0
	internal unsafe static int L_GlobalFree(void* ptr, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalFree(ptr, line, fileName);
	}

	// Token: 0x06000053 RID: 83 RVA: 0x000016E8 File Offset: 0x00000AE8
	internal unsafe static void* L_LocalAlloc(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalAlloc(num, size, line, fileName);
	}

	// Token: 0x06000054 RID: 84 RVA: 0x00001700 File Offset: 0x00000B00
	internal unsafe static void* L_LocalAllocInit(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalAllocInit(num, size, line, fileName);
	}

	// Token: 0x06000055 RID: 85 RVA: 0x00001718 File Offset: 0x00000B18
	internal unsafe static void* L_LocalRealloc(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalRealloc(ptr, size, line, fileName);
	}

	// Token: 0x06000056 RID: 86 RVA: 0x00001730 File Offset: 0x00000B30
	internal unsafe static void* L_LocalReallocInit(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalReallocInit(ptr, size, line, fileName);
	}

	// Token: 0x06000057 RID: 87 RVA: 0x00001748 File Offset: 0x00000B48
	internal unsafe static void L_LocalFree(void* ptr, int line, char* fileName)
	{
		LtSystemExports.L_LocalFree(ptr, line, fileName);
	}

	// Token: 0x06000058 RID: 88 RVA: 0x00001760 File Offset: 0x00000B60
	internal unsafe static void* L_OsAllocHandle(uint type, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_OsAllocHandle(type, size, line, fileName);
	}

	// Token: 0x06000059 RID: 89 RVA: 0x00001778 File Offset: 0x00000B78
	internal unsafe static void* L_OsAllocHandleInit(uint flags, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_OsAllocHandleInit(flags, size, line, fileName);
	}

	// Token: 0x0600005A RID: 90 RVA: 0x00001790 File Offset: 0x00000B90
	internal unsafe static void* L_OsReallocHandle(void* handle, ulong size, uint flags, int line, char* fileName)
	{
		return LtSystemExports.L_OsReallocHandle(handle, size, flags, line, fileName);
	}

	// Token: 0x0600005B RID: 91 RVA: 0x000017A8 File Offset: 0x00000BA8
	internal unsafe static void* L_OsLockHandle(void* handle)
	{
		return LtSystemExports.L_OsLockHandle(handle);
	}

	// Token: 0x0600005C RID: 92 RVA: 0x000017BC File Offset: 0x00000BBC
	internal unsafe static int L_OsUnlockHandle(void* handle)
	{
		return LtSystemExports.L_OsUnlockHandle(handle);
	}

	// Token: 0x0600005D RID: 93 RVA: 0x000017D0 File Offset: 0x00000BD0
	internal unsafe static void* L_OsFreeHandle(void* handle, int line, char* fileName)
	{
		return LtSystemExports.L_OsFreeHandle(handle, line, fileName);
	}

	// Token: 0x0600005E RID: 94 RVA: 0x000017E8 File Offset: 0x00000BE8
	internal static void L_ResourceLogStart(uint maxAllocSize)
	{
		LtSystemExports.L_ResourceLogStart(maxAllocSize);
	}

	// Token: 0x0600005F RID: 95 RVA: 0x000017FC File Offset: 0x00000BFC
	internal unsafe static void L_ResourceLogStop(char* logFileName)
	{
		LtSystemExports.L_ResourceLogStop(logFileName);
	}

	// Token: 0x06000060 RID: 96 RVA: 0x00001810 File Offset: 0x00000C10
	internal unsafe static void L_ResourceLog(RESOURCE_LOG_TYPE type, ulong size, uint width, uint height, uint bitsPerPixel, int line, char* fileName)
	{
		LtSystemExports.L_ResourceLog((RESOURCE_LOG_TYPE)type, size, width, height, bitsPerPixel, line, fileName);
	}

	// Token: 0x06000061 RID: 97 RVA: 0x0000182C File Offset: 0x00000C2C
	internal unsafe static void L_ResourceAdd(RESOURCE_TYPE type, void* handle, int line, char* fileName)
	{
		LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)type, handle, line, fileName);
	}

	// Token: 0x06000062 RID: 98 RVA: 0x00001844 File Offset: 0x00000C44
	internal unsafe static void L_ResourceRemove(RESOURCE_TYPE type, void* handle, int line, char* fileName)
	{
		LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)type, handle, line, fileName);
	}

	// Token: 0x06000063 RID: 99 RVA: 0x0000185C File Offset: 0x00000C5C
	internal static void L_ResourceLeakDetect(int enable)
	{
		LtSystemExports.L_ResourceLeakDetect(enable);
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00001870 File Offset: 0x00000C70
	internal unsafe static void L_ResourceLeakReport(char* fileName)
	{
		LtSystemExports.L_ResourceLeakReport(fileName);
	}

	// Token: 0x06000065 RID: 101 RVA: 0x00001884 File Offset: 0x00000C84
	internal unsafe static sbyte* L_Setlocale(int category, sbyte* locale)
	{
		return LtSystemExports.L_Setlocale(category, locale);
	}

	// Token: 0x06000066 RID: 102 RVA: 0x00001898 File Offset: 0x00000C98
	internal unsafe static HDC__* L_WinCreateDCA(sbyte* pwszDriver, sbyte* pwszDevice, sbyte* pszPort, _devicemodeA* pdm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDCA(pwszDriver, pwszDevice, pszPort, (void*)pdm, line, fileName);
	}

	// Token: 0x06000067 RID: 103 RVA: 0x000018B4 File Offset: 0x00000CB4
	internal unsafe static HDC__* L_WinCreateDCW(char* pwszDriver, char* pwszDevice, char* pszPort, _devicemodeW* pdm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDCW(pwszDriver, pwszDevice, pszPort, (void*)pdm, line, fileName);
	}

	// Token: 0x06000068 RID: 104 RVA: 0x000018D0 File Offset: 0x00000CD0
	internal unsafe static HDC__* L_WinCreateCompatibleDC(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateCompatibleDC((void*)hdc, line, fileName);
	}

	// Token: 0x06000069 RID: 105 RVA: 0x000018E8 File Offset: 0x00000CE8
	internal unsafe static int L_WinDeleteDC(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteDC((void*)hdc, line, fileName);
	}

	// Token: 0x0600006A RID: 106 RVA: 0x00001900 File Offset: 0x00000D00
	internal unsafe static HDC__* L_WinGetDC(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetDC((void*)hWnd, line, fileName);
	}

	// Token: 0x0600006B RID: 107 RVA: 0x00001918 File Offset: 0x00000D18
	internal unsafe static HDC__* L_WinGetDCEx(HWND__* hWnd, HRGN__* hrgnClip, uint flags, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetDCEx((void*)hWnd, (void*)hrgnClip, flags, line, fileName);
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00001930 File Offset: 0x00000D30
	internal unsafe static HDC__* L_WinGetWindowDC(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetWindowDC((void*)hWnd, line, fileName);
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00001948 File Offset: 0x00000D48
	internal unsafe static int L_WinReleaseDC(HWND__* hWnd, HDC__* hDC, int line, char* fileName)
	{
		return LtSystemExports.L_WinReleaseDC((void*)hWnd, (void*)hDC, line, fileName);
	}

	// Token: 0x0600006E RID: 110 RVA: 0x00001960 File Offset: 0x00000D60
	internal unsafe static int L_WinDeleteObject(void* ho, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteObject(ho, line, fileName);
	}

	// Token: 0x0600006F RID: 111 RVA: 0x00001978 File Offset: 0x00000D78
	internal unsafe static HBITMAP__* L_WinCreateBitmap(int nWidth, int nHeight, uint nPlanes, uint nBitCount, void* lpBits, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBitmap(nWidth, nHeight, nPlanes, nBitCount, lpBits, line, fileName);
	}

	// Token: 0x06000070 RID: 112 RVA: 0x00001994 File Offset: 0x00000D94
	internal unsafe static HBITMAP__* L_WinCreateBitmapIndirect(tagBITMAP* pbm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBitmapIndirect((void*)pbm, line, fileName);
	}

	// Token: 0x06000071 RID: 113 RVA: 0x000019AC File Offset: 0x00000DAC
	internal unsafe static HBITMAP__* L_WinCreateCompatibleBitmap(HDC__* hdc, int cx, int cy, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateCompatibleBitmap((void*)hdc, cx, cy, line, fileName);
	}

	// Token: 0x06000072 RID: 114 RVA: 0x000019C4 File Offset: 0x00000DC4
	internal unsafe static HBITMAP__* L_WinCreateDIBitmap(HDC__* hdc, tagBITMAPINFOHEADER* pbmih, uint flInit, void* pjBits, tagBITMAPINFO* pbmi, uint iUsage, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBitmap((void*)hdc, (void*)pbmih, flInit, pjBits, (void*)pbmi, iUsage, line, fileName);
	}

	// Token: 0x06000073 RID: 115 RVA: 0x000019E4 File Offset: 0x00000DE4
	internal unsafe static HBITMAP__* L_WinCreateDIBSection(HDC__* hdc, tagBITMAPINFO* lpbmi, uint usage, void** ppvBits, void* hSection, uint offset, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBSection((void*)hdc, (void*)lpbmi, usage, ppvBits, hSection, offset, line, fileName);
	}

	// Token: 0x06000074 RID: 116 RVA: 0x00001A04 File Offset: 0x00000E04
	internal unsafe static HBITMAP__* L_WinLoadBitmapA(HINSTANCE__* hInstance, sbyte* lpBitmapName, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadBitmapA((void*)hInstance, lpBitmapName, line, fileName);
	}

	// Token: 0x06000075 RID: 117 RVA: 0x00001A1C File Offset: 0x00000E1C
	internal unsafe static HBITMAP__* L_WinLoadBitmapW(HINSTANCE__* hInstance, char* lpBitmapName, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadBitmapW((void*)hInstance, lpBitmapName, line, fileName);
	}

	// Token: 0x06000076 RID: 118 RVA: 0x00001A34 File Offset: 0x00000E34
	internal unsafe static void* L_WinLoadImageA(HINSTANCE__* hInstance, sbyte* name, uint type, int cx, int cy, uint fuLoad, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadImageA((void*)hInstance, name, type, cx, cy, fuLoad, line, fileName);
	}

	// Token: 0x06000077 RID: 119 RVA: 0x00001A54 File Offset: 0x00000E54
	internal unsafe static void* L_WinLoadImageW(HINSTANCE__* hInstance, char* name, uint type, int cx, int cy, uint fuLoad, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadImageW((void*)hInstance, name, type, cx, cy, fuLoad, line, fileName);
	}

	// Token: 0x06000078 RID: 120 RVA: 0x00001A74 File Offset: 0x00000E74
	internal unsafe static HPEN__* L_WinCreatePen(int iStyle, int cWidth, uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePen(iStyle, cWidth, color, line, fileName);
	}

	// Token: 0x06000079 RID: 121 RVA: 0x00001A8C File Offset: 0x00000E8C
	internal unsafe static HPEN__* L_WinCreatePenIndirect(tagLOGPEN* plpen, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePenIndirect((void*)plpen, line, fileName);
	}

	// Token: 0x0600007A RID: 122 RVA: 0x00001AA4 File Offset: 0x00000EA4
	internal unsafe static HPEN__* L_WinExtCreatePen(uint iPenStyle, uint cWidth, tagLOGBRUSH* plbrush, uint cStyle, uint* pstyle, int line, char* fileName)
	{
		return LtSystemExports.L_WinExtCreatePen(iPenStyle, cWidth, (void*)plbrush, cStyle, pstyle, line, fileName);
	}

	// Token: 0x0600007B RID: 123 RVA: 0x00001AC0 File Offset: 0x00000EC0
	internal unsafe static HBRUSH__* L_WinCreateBrushIndirect(tagLOGBRUSH* plbrush, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBrushIndirect((void*)plbrush, line, fileName);
	}

	// Token: 0x0600007C RID: 124 RVA: 0x00001AD8 File Offset: 0x00000ED8
	internal unsafe static HBRUSH__* L_WinCreateDIBPatternBrushPt(void* lpPackedDIB, uint iUsage, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBPatternBrushPt(lpPackedDIB, iUsage, line, fileName);
	}

	// Token: 0x0600007D RID: 125 RVA: 0x00001AF0 File Offset: 0x00000EF0
	internal unsafe static HBRUSH__* L_WinCreateHatchBrush(int iHatch, uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateHatchBrush(iHatch, color, line, fileName);
	}

	// Token: 0x0600007E RID: 126 RVA: 0x00001B08 File Offset: 0x00000F08
	internal unsafe static HBRUSH__* L_WinCreatePatternBrush(HBITMAP__* hbm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePatternBrush((void*)hbm, line, fileName);
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00001B20 File Offset: 0x00000F20
	internal unsafe static HBRUSH__* L_WinCreateSolidBrush(uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateSolidBrush(color, line, fileName);
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00001B38 File Offset: 0x00000F38
	internal unsafe static HPALETTE__* L_WinCreatePalette(tagLOGPALETTE* plpal, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePalette((void*)plpal, line, fileName);
	}

	// Token: 0x06000081 RID: 129 RVA: 0x00001B50 File Offset: 0x00000F50
	internal unsafe static HFONT__* L_WinCreateFontA(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, sbyte* pszFaceName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontA(cHeight, cWidth, cEscapement, cOrientation, cWeight, bItalic, bUnderline, bStrikeOut, iCharSet, iOutPrecision, iClipPrecision, iQuality, iPitchAndFamily, pszFaceName, line, fileName);
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00001B80 File Offset: 0x00000F80
	internal unsafe static HFONT__* L_WinCreateFontW(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, char* pszFaceName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontW(cHeight, cWidth, cEscapement, cOrientation, cWeight, bItalic, bUnderline, bStrikeOut, iCharSet, iOutPrecision, iClipPrecision, iQuality, iPitchAndFamily, pszFaceName, line, fileName);
	}

	// Token: 0x06000083 RID: 131 RVA: 0x00001BB0 File Offset: 0x00000FB0
	internal unsafe static HFONT__* L_WinCreateFontIndirectA(tagLOGFONTA* lplf, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontIndirectA((void*)lplf, line, fileName);
	}

	// Token: 0x06000084 RID: 132 RVA: 0x00001BC8 File Offset: 0x00000FC8
	internal unsafe static HFONT__* L_WinCreateFontIndirectW(tagLOGFONTW* lplf, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontIndirectW((void*)lplf, line, fileName);
	}

	// Token: 0x06000085 RID: 133 RVA: 0x00001BE0 File Offset: 0x00000FE0
	internal unsafe static HRGN__* L_WinCreateEllipticRgn(int x1, int y1, int x2, int y2, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEllipticRgn(x1, y1, x2, y2, line, fileName);
	}

	// Token: 0x06000086 RID: 134 RVA: 0x00001BFC File Offset: 0x00000FFC
	internal unsafe static HRGN__* L_WinCreateEllipticRgnIndirect(tagRECT* lprect, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEllipticRgnIndirect((void*)lprect, line, fileName);
	}

	// Token: 0x06000087 RID: 135 RVA: 0x00001C14 File Offset: 0x00001014
	internal unsafe static HRGN__* L_WinCreatePolygonRgn(tagPOINT* pptl, int cPoint, int iMode, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePolygonRgn((void*)pptl, cPoint, iMode, line, fileName);
	}

	// Token: 0x06000088 RID: 136 RVA: 0x00001C2C File Offset: 0x0000102C
	internal unsafe static HRGN__* L_WinCreatePolyPolygonRgn(tagPOINT* pptl, int* pc, int cPoly, int iMode, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePolyPolygonRgn((void*)pptl, pc, cPoly, iMode, line, fileName);
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00001C48 File Offset: 0x00001048
	internal unsafe static HRGN__* L_WinCreateRectRgn(int x1, int y1, int x2, int y2, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRectRgn(x1, y1, x2, y2, line, fileName);
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00001C64 File Offset: 0x00001064
	internal unsafe static HRGN__* L_WinCreateRectRgnIndirect(tagRECT* lprect, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRectRgnIndirect((void*)lprect, line, fileName);
	}

	// Token: 0x0600008B RID: 139 RVA: 0x00001C7C File Offset: 0x0000107C
	internal unsafe static HRGN__* L_WinCreateRoundRectRgn(int x1, int y1, int x2, int y2, int w, int h, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRoundRectRgn(x1, y1, x2, y2, w, h, line, fileName);
	}

	// Token: 0x0600008C RID: 140 RVA: 0x00001C9C File Offset: 0x0000109C
	internal unsafe static HRGN__* L_WinExtCreateRegion(tagXFORM* lpx, uint nCount, _RGNDATA* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinExtCreateRegion((void*)lpx, nCount, (void*)lpData, line, fileName);
	}

	// Token: 0x0600008D RID: 141 RVA: 0x00001CB4 File Offset: 0x000010B4
	internal unsafe static HRGN__* L_WinPathToRegion(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinPathToRegion((void*)hdc, line, fileName);
	}

	// Token: 0x0600008E RID: 142 RVA: 0x00001CCC File Offset: 0x000010CC
	internal unsafe static int L_WinCloseHandle(void* hObject, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseHandle(hObject, line, fileName);
	}

	// Token: 0x0600008F RID: 143 RVA: 0x00001CE4 File Offset: 0x000010E4
	internal unsafe static HWND__* L_WinCreateWindowExA(uint dwExStyle, sbyte* lpClassName, sbyte* lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, HWND__* hWndParent, HMENU__* hMenu, HINSTANCE__* hInstance, void* lpParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateWindowExA(dwExStyle, lpClassName, lpWindowName, dwStyle, X, Y, nWidth, nHeight, (void*)hWndParent, (void*)hMenu, (void*)hInstance, lpParam, line, fileName);
	}

	// Token: 0x06000090 RID: 144 RVA: 0x00001D10 File Offset: 0x00001110
	internal unsafe static HWND__* L_WinCreateWindowExW(uint dwExStyle, char* lpClassName, char* lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, HWND__* hWndParent, HMENU__* hMenu, HINSTANCE__* hInstance, void* lpParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateWindowExW(dwExStyle, lpClassName, lpWindowName, dwStyle, X, Y, nWidth, nHeight, (void*)hWndParent, (void*)hMenu, (void*)hInstance, lpParam, line, fileName);
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00001D3C File Offset: 0x0000113C
	internal unsafe static int L_WinDestroyWindow(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinDestroyWindow((void*)hWnd, line, fileName);
	}

	// Token: 0x06000092 RID: 146 RVA: 0x00001D54 File Offset: 0x00001154
	internal unsafe static HWND__* L_WinCreateDialogIndirectParamA(HINSTANCE__* hInstance, DLGTEMPLATE* lpTemplate, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogIndirectParamA((void*)hInstance, (void*)lpTemplate, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000093 RID: 147 RVA: 0x00001D70 File Offset: 0x00001170
	internal unsafe static HWND__* L_WinCreateDialogIndirectParamW(HINSTANCE__* hInstance, DLGTEMPLATE* lpTemplate, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogIndirectParamW((void*)hInstance, (void*)lpTemplate, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000094 RID: 148 RVA: 0x00001D8C File Offset: 0x0000118C
	internal unsafe static HWND__* L_WinCreateDialogParamA(HINSTANCE__* hInstance, sbyte* lpTemplateName, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogParamA((void*)hInstance, lpTemplateName, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000095 RID: 149 RVA: 0x00001DA8 File Offset: 0x000011A8
	internal unsafe static HWND__* L_WinCreateDialogParamW(HINSTANCE__* hInstance, char* lpTemplateName, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogParamW((void*)hInstance, lpTemplateName, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000096 RID: 150 RVA: 0x00001DC4 File Offset: 0x000011C4
	internal unsafe static void* L_WinCreateFileA(sbyte* lpFileName, uint dwDesiredAccess, uint dwShareMode, _SECURITY_ATTRIBUTES* lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, void* hTemplateFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileA(lpFileName, dwDesiredAccess, dwShareMode, (void*)lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile, line, fileName);
	}

	// Token: 0x06000097 RID: 151 RVA: 0x00001DE4 File Offset: 0x000011E4
	internal unsafe static void* L_WinCreateFileW(char* lpFileName, uint dwDesiredAccess, uint dwShareMode, _SECURITY_ATTRIBUTES* lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, void* hTemplateFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileW(lpFileName, dwDesiredAccess, dwShareMode, (void*)lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile, line, fileName);
	}

	// Token: 0x06000098 RID: 152 RVA: 0x00001E04 File Offset: 0x00001204
	internal unsafe static void* L_WinCreateFileMappingA(void* hFile, _SECURITY_ATTRIBUTES* lpFileMappingAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileMappingA(hFile, (void*)lpFileMappingAttributes, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, lpName, line, fileName);
	}

	// Token: 0x06000099 RID: 153 RVA: 0x00001E24 File Offset: 0x00001224
	internal unsafe static void* L_WinCreateFileMappingW(void* hFile, _SECURITY_ATTRIBUTES* lpFileMappingAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileMappingW(hFile, (void*)lpFileMappingAttributes, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, lpName, line, fileName);
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00001E44 File Offset: 0x00001244
	internal unsafe static HENHMETAFILE__* L_WinCloseEnhMetaFile(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseEnhMetaFile((void*)hdc, line, fileName);
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00001E5C File Offset: 0x0000125C
	internal unsafe static HENHMETAFILE__* L_WinCopyEnhMetaFileA(HENHMETAFILE__* hEnh, sbyte* lpFileName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyEnhMetaFileA((void*)hEnh, lpFileName, line, fileName);
	}

	// Token: 0x0600009C RID: 156 RVA: 0x00001E74 File Offset: 0x00001274
	internal unsafe static HENHMETAFILE__* L_WinCopyEnhMetaFileW(HENHMETAFILE__* hEnh, char* lpFileName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyEnhMetaFileW((void*)hEnh, lpFileName, line, fileName);
	}

	// Token: 0x0600009D RID: 157 RVA: 0x00001E8C File Offset: 0x0000128C
	internal unsafe static HDC__* L_WinCreateEnhMetaFileA(HDC__* hdc, sbyte* lpFilename, tagRECT* lprc, sbyte* lpDesc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEnhMetaFileA((void*)hdc, lpFilename, (void*)lprc, lpDesc, line, fileName);
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00001EA8 File Offset: 0x000012A8
	internal unsafe static HDC__* L_WinCreateEnhMetaFileW(HDC__* hdc, char* lpFilename, tagRECT* lprc, char* lpDesc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEnhMetaFileW((void*)hdc, lpFilename, (void*)lprc, lpDesc, line, fileName);
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00001EC4 File Offset: 0x000012C4
	internal unsafe static int L_WinDeleteEnhMetaFile(HENHMETAFILE__* hmf, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteEnhMetaFile((void*)hmf, line, fileName);
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x00001EDC File Offset: 0x000012DC
	internal unsafe static HENHMETAFILE__* L_WinGetEnhMetaFileA(sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetEnhMetaFileA(lpName, line, fileName);
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x00001EF4 File Offset: 0x000012F4
	internal unsafe static HENHMETAFILE__* L_WinGetEnhMetaFileW(char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetEnhMetaFileW(lpName, line, fileName);
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x00001F0C File Offset: 0x0000130C
	internal unsafe static HMETAFILE__* L_WinCloseMetaFile(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseMetaFile((void*)hdc, line, fileName);
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00001F24 File Offset: 0x00001324
	internal unsafe static HMETAFILE__* L_WinCopyMetaFileA(HMETAFILE__* hmf, sbyte* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyMetaFileA((void*)hmf, pszFile, line, fileName);
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x00001F3C File Offset: 0x0000133C
	internal unsafe static HMETAFILE__* L_WinCopyMetaFileW(HMETAFILE__* hmf, char* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyMetaFileW((void*)hmf, pszFile, line, fileName);
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00001F54 File Offset: 0x00001354
	internal unsafe static HDC__* L_WinCreateMetaFileA(sbyte* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMetaFileA(pszFile, line, fileName);
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x00001F6C File Offset: 0x0000136C
	internal unsafe static HDC__* L_WinCreateMetaFileW(char* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMetaFileW(pszFile, line, fileName);
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x00001F84 File Offset: 0x00001384
	internal unsafe static int L_WinDeleteMetaFile(HMETAFILE__* hmf, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteMetaFile((void*)hmf, line, fileName);
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00001F9C File Offset: 0x0000139C
	internal unsafe static HMETAFILE__* L_WinGetMetaFileA(sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetMetaFileA(lpName, line, fileName);
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x00001FB4 File Offset: 0x000013B4
	internal unsafe static HMETAFILE__* L_WinGetMetaFileW(char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetMetaFileW(lpName, line, fileName);
	}

	// Token: 0x060000AA RID: 170 RVA: 0x00001FCC File Offset: 0x000013CC
	internal unsafe static HMETAFILE__* L_WinSetMetaFileBitsEx(uint nSize, byte* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinSetMetaFileBitsEx(nSize, lpData, line, fileName);
	}

	// Token: 0x060000AB RID: 171 RVA: 0x00001FE4 File Offset: 0x000013E4
	internal unsafe static HENHMETAFILE__* L_WinSetEnhMetaFileBits(uint cbBuffer, byte* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinSetEnhMetaFileBits(cbBuffer, lpData, line, fileName);
	}

	// Token: 0x060000AC RID: 172 RVA: 0x00001FFC File Offset: 0x000013FC
	internal unsafe static void* L_WinCreateThread(_SECURITY_ATTRIBUTES* lpThreadAttributes, ulong dwStackSize, method lpStartAddress, void* lpParameter, uint dwCreationFlags, uint* lpThreadId, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateThread((void*)lpThreadAttributes, dwStackSize, lpStartAddress, lpParameter, dwCreationFlags, lpThreadId, line, fileName);
	}

	// Token: 0x060000AD RID: 173 RVA: 0x0000201C File Offset: 0x0000141C
	internal unsafe static void* L_WinCreateEventA(_SECURITY_ATTRIBUTES* lpEventAttributes, int bManualReset, int bInitialState, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEventA((void*)lpEventAttributes, bManualReset, bInitialState, lpName, line, fileName);
	}

	// Token: 0x060000AE RID: 174 RVA: 0x00002038 File Offset: 0x00001438
	internal unsafe static void* L_WinCreateEventW(_SECURITY_ATTRIBUTES* lpEventAttributes, int bManualReset, int bInitialState, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEventW((void*)lpEventAttributes, bManualReset, bInitialState, lpName, line, fileName);
	}

	// Token: 0x060000AF RID: 175 RVA: 0x00002054 File Offset: 0x00001454
	internal unsafe static void* L_WinCreateMutexA(_SECURITY_ATTRIBUTES* lpMutexAttributes, int bInitialOwner, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMutexA((void*)lpMutexAttributes, bInitialOwner, lpName, line, fileName);
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x0000206C File Offset: 0x0000146C
	internal unsafe static void* L_WinCreateMutexW(_SECURITY_ATTRIBUTES* lpMutexAttributes, int bInitialOwner, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMutexW((void*)lpMutexAttributes, bInitialOwner, lpName, line, fileName);
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x00002084 File Offset: 0x00001484
	internal unsafe static int L_WinDuplicateHandle(void* hSourceProcessHandle, void* hSourceHandle, void* hTargetProcessHandle, void** lpTargetHandle, uint dwDesiredAccess, int bInheritHandle, uint dwOptions, int line, char* fileName)
	{
		return LtSystemExports.L_WinDuplicateHandle(hSourceProcessHandle, hSourceHandle, hTargetProcessHandle, lpTargetHandle, dwDesiredAccess, bInheritHandle, dwOptions, line, fileName);
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x000020A4 File Offset: 0x000014A4
	internal unsafe static int L_LeadThreadCreateAndRun(_LEAD_THREAD_DATA* pData)
	{
		return LtSystemExports.L_LeadThreadCreateAndRun((void*)pData);
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x000020B8 File Offset: 0x000014B8
	internal unsafe static _HEAPDESC* L_HeapInit(ulong uInitialHeapSize)
	{
		return LtKrnExports.L_HeapInit(uInitialHeapSize);
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x000020CC File Offset: 0x000014CC
	internal unsafe static void L_HeapTerm(_HEAPDESC* pHeap)
	{
		LtKrnExports.L_HeapTerm((void*)pHeap);
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x000020E0 File Offset: 0x000014E0
	internal unsafe static void L_HeapFree(_HEAPDESC* pHeap, ulong uBlock)
	{
		LtKrnExports.L_HeapFree((void*)pHeap, uBlock);
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x000020F4 File Offset: 0x000014F4
	internal static uint L_CalcConvertSize(int nInWidth, int nInBitsPixel, int nOutWidth, int nOutBitsPixel)
	{
		return LtKrnExports.L_CalcConvertSize(nInWidth, nInBitsPixel, nOutWidth, nOutBitsPixel);
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x0000210C File Offset: 0x0000150C
	internal unsafe static int L_CompareBitmapToPalette(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CompareBitmapToPalette((void*)pBitmap, (void*)pPalette, uColors);
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00002124 File Offset: 0x00001524
	internal unsafe static int L_CopyGrayParams(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, int bAllocCopyOfLUT)
	{
		return LtKrnExports.L_CopyGrayParams((void*)pDstBitmap, (void*)pSrcBitmap, bAllocCopyOfLUT);
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x0000213C File Offset: 0x0000153C
	internal unsafe static int L_CopyPlaybackParms(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc)
	{
		return LtKrnExports.L_CopyPlaybackParms((void*)pBitmapDst, (void*)pBitmapSrc);
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00002150 File Offset: 0x00001550
	internal static int L_CosValue(int nAngle)
	{
		return LtKrnExports.L_CosValue(nAngle);
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00002164 File Offset: 0x00001564
	internal unsafe static int L_CreateBitmapFixedPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateBitmapFixedPalette((void*)pBitmap);
	}

	// Token: 0x060000BC RID: 188 RVA: 0x00002178 File Offset: 0x00001578
	internal unsafe static int L_CreateBitmapGrayPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateBitmapGrayPalette((void*)pBitmap);
	}

	// Token: 0x060000BD RID: 189 RVA: 0x0000218C File Offset: 0x0000158C
	internal unsafe static tagRGBQUAD* L_CreateFixedPalette(uint uBitsPerPixel)
	{
		return LtKrnExports.L_CreateFixedPalette(uBitsPerPixel);
	}

	// Token: 0x060000BE RID: 190 RVA: 0x000021A0 File Offset: 0x000015A0
	internal unsafe static tagRGBQUAD* L_CreateGrayPalette(uint uBitsPerPixel)
	{
		return LtKrnExports.L_CreateGrayPalette(uBitsPerPixel);
	}

	// Token: 0x060000BF RID: 191 RVA: 0x000021B4 File Offset: 0x000015B4
	internal unsafe static void* L_CreatePalette(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreatePalette((void*)pPalette, uColors);
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x000021C8 File Offset: 0x000015C8
	internal unsafe static int L_SetBitmapNewPalette(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, int nColors)
	{
		return LtKrnExports.L_SetBitmapNewPalette((void*)pBitmap, (void*)pPalette, nColors);
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x000021E0 File Offset: 0x000015E0
	internal unsafe static tagRGBQUAD* L_CreateNewPalette(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreateNewPalette((void*)pPalette, uColors);
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x000021F4 File Offset: 0x000015F4
	internal unsafe static HPALETTE__* L_CreateSystemPalette()
	{
		return LtKrnExports.L_CreateSystemPalette();
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00002208 File Offset: 0x00001608
	internal unsafe static uint L_GetNearestPaletteIndex(_BITMAPHANDLE* pBitmap, uint crColor)
	{
		return LtKrnExports.L_GetNearestPaletteIndex((void*)pBitmap, crColor);
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x0000221C File Offset: 0x0000161C
	internal unsafe static int L_DupBitmapNewDim(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int nNewWidth, int nNewHeight, int nBitsPerPixel, uint ulFlags)
	{
		return LtKrnExports.L_DupBitmapNewDim((void*)pDstBitmap, (void*)pSrcBitmap, uStructSize, nNewWidth, nNewHeight, nBitsPerPixel, ulFlags);
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00002238 File Offset: 0x00001638
	internal unsafe static void L_FilterIO(method* ppOpenFile, method* ppReadFile, method* ppWriteFile, method* ppSeekFile, method* ppCloseFile, void** ppOpenUserData, void** ppReadUserData, void** ppWriteUserData, void** ppSeekUserData, void** ppCloseUserData)
	{
		LtKrnExports.L_FilterIO((void**)ppOpenFile, (void**)ppReadFile, (void**)ppWriteFile, (void**)ppSeekFile, (void**)ppCloseFile, ppOpenUserData, ppReadUserData, ppWriteUserData, ppSeekUserData, ppCloseUserData);
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x0000225C File Offset: 0x0000165C
	internal unsafe static void L_GetFilterIOData(void** ppOpenData, void** ppReadData, void** ppWriteData, void** ppSeekData, void** ppCloseData)
	{
		LtKrnExports.L_GetFilterIOData(ppOpenData, ppReadData, ppWriteData, ppSeekData, ppCloseData);
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00002274 File Offset: 0x00001674
	internal unsafe static uint L_FindPaletteIndex(tagRGBQUAD* pPalette, uint uColors, uint uRed, uint uGreen, uint uBlue)
	{
		return LtKrnExports.L_FindPaletteIndex((void*)pPalette, uColors, uRed, uGreen, uBlue);
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x0000228C File Offset: 0x0000168C
	internal unsafe static int L_FlipCompressedBuffer(ushort* pSrcBuffer, ushort* pDestBuffer, uint nLines)
	{
		return LtKrnExports.L_FlipCompressedBuffer(pSrcBuffer, pDestBuffer, nLines);
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x000022A4 File Offset: 0x000016A4
	internal unsafe static int L_FreeDuplicateBitmap(_BITMAPHANDLE* pBitmap, uint ulFlags)
	{
		return LtKrnExports.L_FreeDuplicateBitmap((void*)pBitmap, ulFlags);
	}

	// Token: 0x060000CA RID: 202 RVA: 0x000022B8 File Offset: 0x000016B8
	internal unsafe static void L_FreeGrayParams(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_FreeGrayParams((void*)pBitmap);
	}

	// Token: 0x060000CB RID: 203 RVA: 0x000022CC File Offset: 0x000016CC
	internal unsafe static byte* L_Get1BitOnTable()
	{
		return LtKrnExports.L_Get1BitOnTable();
	}

	// Token: 0x060000CC RID: 204 RVA: 0x000022E0 File Offset: 0x000016E0
	internal unsafe static int L_GetBitmapColorCountExt(_BITMAPHANDLE* pBitmap, uint* puCount, tagRGBQUAD* pColors)
	{
		return LtKrnExports.L_GetBitmapColorCountExt((void*)pBitmap, puCount, (void*)pColors);
	}

	// Token: 0x060000CD RID: 205 RVA: 0x000022F8 File Offset: 0x000016F8
	internal unsafe static int L_GetChangeViewPerspectiveParams(int nSrcViewPerspective, int nDstViewPerspective, int* pbSrcFlip, int* pnAngle)
	{
		return LtKrnExports.L_GetChangeViewPerspectiveParams(nSrcViewPerspective, nDstViewPerspective, pbSrcFlip, pnAngle);
	}

	// Token: 0x060000CE RID: 206 RVA: 0x00002310 File Offset: 0x00001710
	internal unsafe static int L_ChangeRectViewPerspective(int nSrcViewPerspective, int nSrcWidth, int nSrcHeight, int nDestViewPerspective, void* lprc)
	{
		return LtKrnExports.L_ChangeRectViewPerspective(nSrcViewPerspective, nSrcWidth, nSrcHeight, nDestViewPerspective, lprc);
	}

	// Token: 0x060000CF RID: 207 RVA: 0x00002328 File Offset: 0x00001728
	internal static int L_GetDefaultXResolution()
	{
		return LtKrnExports.L_GetDefaultXResolution();
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x0000233C File Offset: 0x0000173C
	internal static int L_GetDefaultYResolution()
	{
		return LtKrnExports.L_GetDefaultYResolution();
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00002350 File Offset: 0x00001750
	internal unsafe static void L_GetGrayParams(int nSrcBits, int nDestBits, int nLowBit, int nHighBit, int* pValidBits, uint* pMask16, int* pShiftRight)
	{
		LtKrnExports.L_GetGrayParams(nSrcBits, nDestBits, nLowBit, nHighBit, pValidBits, pMask16, pShiftRight);
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x0000236C File Offset: 0x0000176C
	internal unsafe static uint L_GetPaletteEntries(HPALETTE__* hPalette, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetPaletteEntries((void*)hPalette, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00002384 File Offset: 0x00001784
	internal unsafe static uint L_GetBitmapPaletteEntries(_BITMAPHANDLE* pBitmap, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetBitmapPaletteEntries((void*)pBitmap, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x0000239C File Offset: 0x0000179C
	internal unsafe static uint L_GetPaletteSize(HPALETTE__* hPalette)
	{
		return LtKrnExports.L_GetPaletteSize((void*)hPalette);
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x000023B0 File Offset: 0x000017B0
	internal unsafe static int L_GrowBitmapHeap(_BITMAPHANDLE* pBitmap, ulong uSize)
	{
		return LtKrnExports.L_GrowBitmapHeap((void*)pBitmap, uSize);
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x000023C4 File Offset: 0x000017C4
	internal unsafe static void L_InitGrayParams(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_InitGrayParams((void*)pBitmap);
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x000023D8 File Offset: 0x000017D8
	internal unsafe static int L_IntChangeBitmapViewPerspective(_BITMAPHANDLE* pDestBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int ViewPerspective, uint uFlags)
	{
		return LtKrnExports.L_IntChangeBitmapViewPerspective((void*)pDestBitmap, (void*)pSrcBitmap, uStructSize, ViewPerspective, uFlags);
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x000023F0 File Offset: 0x000017F0
	internal unsafe static int L_IntFlipBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntFlipBitmap((void*)pBitmap);
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x00002404 File Offset: 0x00001804
	internal unsafe static tagRGBQUAD* L_IntGetFixedPalette(int nBitsPerPixel)
	{
		return LtKrnExports.L_IntGetFixedPalette(nBitsPerPixel);
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00002418 File Offset: 0x00001818
	internal unsafe static tagRGBQUAD* L_IntGetNetscapePalette()
	{
		return LtKrnExports.L_IntGetNetscapePalette();
	}

	// Token: 0x060000DB RID: 219 RVA: 0x0000242C File Offset: 0x0000182C
	internal unsafe static int L_IntReverseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntReverseBitmap((void*)pBitmap);
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00002440 File Offset: 0x00001840
	internal unsafe static int L_IntRotateBitmap(_BITMAPHANDLE* pBitmap, int nAngle, uint uFlags, uint crFill, int nStatusStart, int nStatusStop, float fxCenter, float fyCenter)
	{
		return LtKrnExports.L_IntRotateBitmap((void*)pBitmap, nAngle, uFlags, crFill, nStatusStart, nStatusStop, fxCenter, fyCenter);
	}

	// Token: 0x060000DD RID: 221 RVA: 0x00002460 File Offset: 0x00001860
	internal unsafe static int L_IntFlipBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntFlipBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00002474 File Offset: 0x00001874
	internal unsafe static int L_IntRotateBitmapViewPerspective(_BITMAPHANDLE* pBitmap, int degrees)
	{
		return LtKrnExports.L_IntRotateBitmapViewPerspective((void*)pBitmap, degrees);
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00002488 File Offset: 0x00001888
	internal unsafe static int L_IntReverseBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntReverseBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x0000249C File Offset: 0x0000189C
	internal unsafe static int L_MirrorLine(byte* pLine, uint Width, int BitsPerPixel)
	{
		return LtKrnExports.L_MirrorLine(pLine, Width, BitsPerPixel);
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x000024B4 File Offset: 0x000018B4
	internal unsafe static int L_MirrorFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtKrnExports.L_MirrorFromDIB((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x000024CC File Offset: 0x000018CC
	internal unsafe static int L_MirrorCompressedBuffer(ushort* pSrcBuffer, ushort* pDestBuffer, uint nLines)
	{
		return LtKrnExports.L_MirrorCompressedBuffer(pSrcBuffer, pDestBuffer, nLines);
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x000024E4 File Offset: 0x000018E4
	internal unsafe static int L_OsClose(L_HFILE__* hFile, void* pUserData)
	{
		return LtKrnExports.L_OsClose((void*)hFile, pUserData);
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x000024F8 File Offset: 0x000018F8
	internal unsafe static L_HFILE__* L_OsCreat(char* pFile, int nAttr)
	{
		return LtKrnExports.L_OsCreat(pFile, nAttr);
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x0000250C File Offset: 0x0000190C
	internal unsafe static int L_OsDelete(char* pFile)
	{
		return LtKrnExports.L_OsDelete(pFile);
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00002520 File Offset: 0x00001920
	internal unsafe static int L_OsSetFileSize(L_HFILE__* hFile, ulong uSize)
	{
		return LtKrnExports.L_OsSetFileSize((void*)hFile, uSize);
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00002534 File Offset: 0x00001934
	internal unsafe static int L_OsGetTempName(char* pName)
	{
		return LtKrnExports.L_OsGetTempName(pName);
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x00002548 File Offset: 0x00001948
	internal unsafe static L_HFILE__* L_OsOpen(char* pFile, int mode, int share, void* pUserData)
	{
		return LtKrnExports.L_OsOpen(pFile, mode, share, pUserData);
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00002560 File Offset: 0x00001960
	internal unsafe static uint L_OsRead(L_HFILE__* fd, byte* pBuffer, uint nSize, void* pUserData)
	{
		return LtKrnExports.L_OsRead((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EA RID: 234 RVA: 0x00002578 File Offset: 0x00001978
	internal unsafe static ulong L_OsReadBig(L_HFILE__* fd, byte* pBuffer, ulong nSize, void* pUserData)
	{
		return LtKrnExports.L_OsReadBig((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EB RID: 235 RVA: 0x00002590 File Offset: 0x00001990
	internal unsafe static long L_OsSeek(L_HFILE__* fd, long pos, int origin, void* pUserData)
	{
		return LtKrnExports.L_OsSeek((void*)fd, pos, origin, pUserData);
	}

	// Token: 0x060000EC RID: 236 RVA: 0x000025A8 File Offset: 0x000019A8
	internal unsafe static uint L_OsWrite(L_HFILE__* fd, byte* pBuffer, uint nSize, void* pUserData)
	{
		return LtKrnExports.L_OsWrite((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000ED RID: 237 RVA: 0x000025C0 File Offset: 0x000019C0
	internal unsafe static ulong L_OsWriteBig(L_HFILE__* fd, byte* pBuffer, ulong nSize, void* pUserData)
	{
		return LtKrnExports.L_OsWriteBig((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EE RID: 238 RVA: 0x000025D8 File Offset: 0x000019D8
	internal unsafe static int L_PutBitmapRowSegments(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, uint* pSegments, uint uSegmentCount, int fPreserveAlpha)
	{
		return LtKrnExports.L_PutBitmapRowSegments((void*)pBitmap, pBuffer, nRow, nCol, pSegments, uSegmentCount, fPreserveAlpha);
	}

	// Token: 0x060000EF RID: 239 RVA: 0x000025F4 File Offset: 0x000019F4
	internal unsafe static int L_RedirectedClose(L_HFILE__* fd)
	{
		return LtKrnExports.L_RedirectedClose((void*)fd);
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00002608 File Offset: 0x00001A08
	internal unsafe static L_HFILE__* L_RedirectedOpen(char* pFile, int mode, int share)
	{
		return LtKrnExports.L_RedirectedOpen(pFile, mode, share);
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x00002620 File Offset: 0x00001A20
	internal unsafe static uint L_RedirectedRead(L_HFILE__* fd, byte* pBuffer, uint nSize)
	{
		return LtKrnExports.L_RedirectedRead((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x00002638 File Offset: 0x00001A38
	internal unsafe static ulong L_RedirectedReadBig(L_HFILE__* fd, byte* pBuffer, ulong nSize)
	{
		return LtKrnExports.L_RedirectedReadBig((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00002650 File Offset: 0x00001A50
	internal unsafe static long L_RedirectedSeek(L_HFILE__* fd, long pos, int origin)
	{
		return LtKrnExports.L_RedirectedSeek((void*)fd, pos, origin);
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x00002668 File Offset: 0x00001A68
	internal unsafe static uint L_RedirectedWrite(L_HFILE__* fd, byte* pBuffer, uint nSize)
	{
		return LtKrnExports.L_RedirectedWrite((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x00002680 File Offset: 0x00001A80
	internal unsafe static ulong L_RedirectedWriteBig(L_HFILE__* fd, byte* pBuffer, ulong nSize)
	{
		return LtKrnExports.L_RedirectedWriteBig((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x00002698 File Offset: 0x00001A98
	internal unsafe static int L_CopyFile(char* pExistingFile, char* pNewFile, int bFailIfExists)
	{
		return LtKrnExports.L_CopyFile(pExistingFile, pNewFile, bFailIfExists);
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x000026B0 File Offset: 0x00001AB0
	internal static int L_OsGetLastError(int nDefaultError)
	{
		return LtKrnExports.L_OsGetLastError(nDefaultError);
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x000026C4 File Offset: 0x00001AC4
	internal unsafe static int L_ResampleBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_ResampleBitmap((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x000026DC File Offset: 0x00001ADC
	internal unsafe static int L_ResampleBitmapInt(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pNewBitmap, uint uStructSize)
	{
		return LtKrnExports.L_ResampleBitmapInt((void*)pBitmap, (void*)pNewBitmap, uStructSize);
	}

	// Token: 0x060000FA RID: 250 RVA: 0x000026F4 File Offset: 0x00001AF4
	internal unsafe static int L_BicubicResampleBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_BicubicResampleBitmap((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060000FB RID: 251 RVA: 0x0000270C File Offset: 0x00001B0C
	internal unsafe static int L_BicubicResampleBitmapInt(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pNewBitmap, uint uStructSize)
	{
		return LtKrnExports.L_BicubicResampleBitmapInt((void*)pBitmap, (void*)pNewBitmap, uStructSize);
	}

	// Token: 0x060000FC RID: 252 RVA: 0x00002724 File Offset: 0x00001B24
	internal unsafe static int L_RotateBuffer90(byte* pSrcBuffer, byte* pDstBuffer, int fClockwise, uint uWidth, uint uHeight, uint uBitsPerPixel)
	{
		return LtKrnExports.L_RotateBuffer90(pSrcBuffer, pDstBuffer, fClockwise, uWidth, uHeight, uBitsPerPixel);
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00002740 File Offset: 0x00001B40
	internal unsafe static int L_RotateBuffer180(byte* pSrcBuffer, byte* pDstBuffer, uint uWidth, uint uHeight, uint uBitsPerPixel)
	{
		return LtKrnExports.L_RotateBuffer180(pSrcBuffer, pDstBuffer, uWidth, uHeight, uBitsPerPixel);
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00002758 File Offset: 0x00001B58
	internal unsafe static int L_TrimBitmapHeap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_TrimBitmapHeap((void*)pBitmap);
	}

	// Token: 0x060000FF RID: 255 RVA: 0x0000276C File Offset: 0x00001B6C
	internal static int L_SetDefaultXResolution(int nXResolution)
	{
		return LtKrnExports.L_SetDefaultXResolution(nXResolution);
	}

	// Token: 0x06000100 RID: 256 RVA: 0x00002780 File Offset: 0x00001B80
	internal static int L_SetDefaultYResolution(int nYResolution)
	{
		return LtKrnExports.L_SetDefaultYResolution(nYResolution);
	}

	// Token: 0x06000101 RID: 257 RVA: 0x00002794 File Offset: 0x00001B94
	internal unsafe static uint L_SetPaletteEntries(HPALETTE__* hPalette, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_SetPaletteEntries((void*)hPalette, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x06000102 RID: 258 RVA: 0x000027AC File Offset: 0x00001BAC
	internal static int L_SinValue(int nAngle)
	{
		return LtKrnExports.L_SinValue(nAngle);
	}

	// Token: 0x06000103 RID: 259 RVA: 0x000027C0 File Offset: 0x00001BC0
	internal static uint L_SQRT(uint ulValue)
	{
		return LtKrnExports.L_SQRT(ulValue);
	}

	// Token: 0x06000104 RID: 260 RVA: 0x000027D4 File Offset: 0x00001BD4
	internal unsafe static int L_StartDitheringExt(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors, int nBitsPerPixel, uint* pMatchTable)
	{
		return LtKrnExports.L_StartDitheringExt((void*)pBitmap, (void*)pPalette, uColors, nBitsPerPixel, pMatchTable);
	}

	// Token: 0x06000105 RID: 261 RVA: 0x000027EC File Offset: 0x00001BEC
	internal unsafe static void L_ReverseGetResizedScanLine(int BitsPerPixel, uint uOutBytes, int x0, int xS, int xr0, int xrS, byte* pSrc, byte* pDest, int nDestPixelsNeeded, int nDestWidth, int fxEnlarge)
	{
		LtKrnExports.L_ReverseGetResizedScanLine(BitsPerPixel, uOutBytes, x0, xS, xr0, xrS, pSrc, pDest, nDestPixelsNeeded, nDestWidth, fxEnlarge);
	}

	// Token: 0x06000106 RID: 262 RVA: 0x00002810 File Offset: 0x00001C10
	internal unsafe static void L_GetResizedScanLine(int BitsPerPixel, uint uOutBytes, int x0, int xS, int xr0, int xrS, byte* pIn, byte* pDest, int nDestPixelsNeeded, int nDestWidth, int fxEnlarge)
	{
		LtKrnExports.L_GetResizedScanLine(BitsPerPixel, uOutBytes, x0, xS, xr0, xrS, pIn, pDest, nDestPixelsNeeded, nDestWidth, fxEnlarge);
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00002834 File Offset: 0x00001C34
	internal unsafe static int L_IsGrayScalePalette(tagRGBQUAD* pPalette, uint nColors)
	{
		return LtKrnExports.L_IsGrayScalePalette((void*)pPalette, nColors);
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00002848 File Offset: 0x00001C48
	internal unsafe static int L_RotateBitmap90(_BITMAPHANDLE* pBitmap, int fClockwise, int nStatusStart, int nStatusStop)
	{
		return LtKrnExports.L_RotateBitmap90((void*)pBitmap, fClockwise, nStatusStart, nStatusStop);
	}

	// Token: 0x06000109 RID: 265 RVA: 0x00002860 File Offset: 0x00001C60
	internal static uint L_GetDefaultDithering()
	{
		return LtKrnExports.L_GetDefaultDithering();
	}

	// Token: 0x0600010A RID: 266 RVA: 0x00002874 File Offset: 0x00001C74
	internal unsafe static int L_StartRedirectToBuffer(void** ppHandle, L_HFILE__** phFile, uint uFlags, byte* pBuffer, ulong dwBufferSize)
	{
		return LtKrnExports.L_StartRedirectToBuffer(ppHandle, (void**)phFile, uFlags, pBuffer, dwBufferSize);
	}

	// Token: 0x0600010B RID: 267 RVA: 0x0000288C File Offset: 0x00001C8C
	internal unsafe static int L_StopRedirectToBuffer(void* pvData, byte** ppBuffer, ulong* pBufferSize)
	{
		return LtKrnExports.L_StopRedirectToBuffer(pvData, ppBuffer, pBufferSize);
	}

	// Token: 0x0600010C RID: 268 RVA: 0x000028A4 File Offset: 0x00001CA4
	internal unsafe static int L_UpdateBitmapSize(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_UpdateBitmapSize((void*)pBitmap);
	}

	// Token: 0x0600010D RID: 269 RVA: 0x000028B8 File Offset: 0x00001CB8
	internal unsafe static int L_CreateBitmapListOptPal(HBITMAPLIST__* hList, tagRGBQUAD* pPalette, uint* puColors, uint** ppMatchTable, int* pbGenerated)
	{
		return LtKrnExports.L_CreateBitmapListOptPal((void*)hList, (void*)pPalette, puColors, ppMatchTable, pbGenerated);
	}

	// Token: 0x0600010E RID: 270 RVA: 0x000028D0 File Offset: 0x00001CD0
	internal static uint L_TlsAlloc()
	{
		return LtKrnExports.L_TlsAlloc();
	}

	// Token: 0x0600010F RID: 271 RVA: 0x000028E4 File Offset: 0x00001CE4
	internal unsafe static int L_TlsSetValue(uint dwIndex, void* pValue)
	{
		return LtKrnExports.L_TlsSetValue(dwIndex, pValue);
	}

	// Token: 0x06000110 RID: 272 RVA: 0x000028F8 File Offset: 0x00001CF8
	internal unsafe static void* L_TlsGetValue(uint dwIndex)
	{
		return LtKrnExports.L_TlsGetValue(dwIndex);
	}

	// Token: 0x06000111 RID: 273 RVA: 0x0000290C File Offset: 0x00001D0C
	internal static int L_TlsFree(uint dwIndex)
	{
		return LtKrnExports.L_TlsFree(dwIndex);
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00002920 File Offset: 0x00001D20
	internal unsafe static int L_DeleteLeadRgn(void* pRgn)
	{
		return LtKrnExports.L_DeleteLeadRgn(pRgn);
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00002934 File Offset: 0x00001D34
	internal unsafe static int L_KrnSizeBitmapRgn(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_KrnSizeBitmapRgn((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x06000114 RID: 276 RVA: 0x0000294C File Offset: 0x00001D4C
	internal unsafe static int L_GetDisDispatch(void* pDispatchPtr)
	{
		return LtKrnExports.L_GetDisDispatch(pDispatchPtr);
	}

	// Token: 0x06000115 RID: 277 RVA: 0x00002960 File Offset: 0x00001D60
	internal unsafe static int L_SetDisDispatch(void* pDispatchPtr)
	{
		return LtKrnExports.L_SetDisDispatch(pDispatchPtr);
	}

	// Token: 0x06000116 RID: 278 RVA: 0x00002974 File Offset: 0x00001D74
	internal static void L_ResetDisDispatch()
	{
		LtKrnExports.L_ResetDisDispatch();
	}

	// Token: 0x06000117 RID: 279 RVA: 0x00002988 File Offset: 0x00001D88
	internal unsafe static void L_SetRowAlphaValues(int nBitsPerPixel, byte* pRow, uint uBytesPerLine, ushort uAlpha)
	{
		LtKrnExports.L_SetRowAlphaValues(nBitsPerPixel, pRow, uBytesPerLine, uAlpha);
	}

	// Token: 0x06000118 RID: 280 RVA: 0x000029A0 File Offset: 0x00001DA0
	internal unsafe static void L_ConvertToPremultipliedAlpha(int nBitsPerPixel, byte* pRow, uint uBytesPerLine)
	{
		LtKrnExports.L_ConvertToPremultipliedAlpha(nBitsPerPixel, pRow, uBytesPerLine);
	}

	// Token: 0x06000119 RID: 281 RVA: 0x000029B8 File Offset: 0x00001DB8
	internal unsafe static void L_ConvertFromPremultipliedAlpha(int nBitsPerPixel, byte* pRow, uint uBytesPerLine)
	{
		LtKrnExports.L_ConvertFromPremultipliedAlpha(nBitsPerPixel, pRow, uBytesPerLine);
	}

	// Token: 0x0600011A RID: 282 RVA: 0x000029D0 File Offset: 0x00001DD0
	internal unsafe static int L_AccessBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_AccessBitmap((void*)pBitmap);
	}

	// Token: 0x0600011B RID: 283 RVA: 0x000029E4 File Offset: 0x00001DE4
	internal unsafe static int L_AllocateBitmap(_BITMAPHANDLE* pBitmap, uint uMemory)
	{
		return LtKrnExports.L_AllocateBitmap((void*)pBitmap, uMemory);
	}

	// Token: 0x0600011C RID: 284 RVA: 0x000029F8 File Offset: 0x00001DF8
	internal unsafe static int L_ChangeBitmapHeight(_BITMAPHANDLE* pBitmap, int nHeight)
	{
		return LtKrnExports.L_ChangeBitmapHeight((void*)pBitmap, nHeight);
	}

	// Token: 0x0600011D RID: 285 RVA: 0x00002A0C File Offset: 0x00001E0C
	internal unsafe static int L_ChangeBitmapViewPerspective(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int ViewPerspective)
	{
		return LtKrnExports.L_ChangeBitmapViewPerspective((void*)pDstBitmap, (void*)pSrcBitmap, uStructSize, ViewPerspective);
	}

	// Token: 0x0600011E RID: 286 RVA: 0x00002A24 File Offset: 0x00001E24
	internal unsafe static int L_ChangeFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtKrnExports.L_ChangeFromDIB((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x0600011F RID: 287 RVA: 0x00002A3C File Offset: 0x00001E3C
	internal unsafe static void* L_ChangeToDIB(_BITMAPHANDLE* pBitmap, uint uType)
	{
		return LtKrnExports.L_ChangeToDIB((void*)pBitmap, uType);
	}

	// Token: 0x06000120 RID: 288 RVA: 0x00002A50 File Offset: 0x00001E50
	internal unsafe static int L_ClearBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ClearBitmap((void*)pBitmap);
	}

	// Token: 0x06000121 RID: 289 RVA: 0x00002A64 File Offset: 0x00001E64
	internal unsafe static int L_ClearNegativePixels(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ClearNegativePixels((void*)pBitmap);
	}

	// Token: 0x06000122 RID: 290 RVA: 0x00002A78 File Offset: 0x00001E78
	internal unsafe static int L_ColorResBitmap(_BITMAPHANDLE* pBitmapSrc, _BITMAPHANDLE* pBitmapDst, uint uStructSize, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors, method pfnCallback, void* pUserData)
	{
		return LtKrnExports.L_ColorResBitmap((void*)pBitmapSrc, (void*)pBitmapDst, uStructSize, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors, pfnCallback, pUserData);
	}

	// Token: 0x06000123 RID: 291 RVA: 0x00002A9C File Offset: 0x00001E9C
	internal unsafe static int L_ColorResBitmapList(HBITMAPLIST__* hList, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors)
	{
		return LtKrnExports.L_ColorResBitmapList((void*)hList, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors);
	}

	// Token: 0x06000124 RID: 292 RVA: 0x00002AB8 File Offset: 0x00001EB8
	internal unsafe static int L_ColorResBitmapListExt(HBITMAPLIST__* hList, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors, method pfnCallback, void* pUserData)
	{
		return LtKrnExports.L_ColorResBitmapListExt((void*)hList, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors, pfnCallback, pUserData);
	}

	// Token: 0x06000125 RID: 293 RVA: 0x00002AD8 File Offset: 0x00001ED8
	internal unsafe static int L_CompressRow(ushort* pRunBuffer, byte* pBuffer, int nCol, int nWidth)
	{
		return LtKrnExports.L_CompressRow(pRunBuffer, pBuffer, nCol, nWidth);
	}

	// Token: 0x06000126 RID: 294 RVA: 0x00002AF0 File Offset: 0x00001EF0
	internal unsafe static int L_CompressRows(ushort* pRunBuffer, byte* pBuffer, uint nWidth, uint nRows)
	{
		return LtKrnExports.L_CompressRows(pRunBuffer, pBuffer, nWidth, nRows);
	}

	// Token: 0x06000127 RID: 295 RVA: 0x00002B08 File Offset: 0x00001F08
	internal unsafe static int L_ConvertBuffer(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst)
	{
		return LtKrnExports.L_ConvertBuffer(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, (void*)pPaletteSrc, (void*)pPaletteDst);
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00002B28 File Offset: 0x00001F28
	internal unsafe static int L_ConvertBufferExt(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, uint uFlags, int uLowBit, int uHighBit)
	{
		return LtKrnExports.L_ConvertBufferExt(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, (void*)pPaletteSrc, (void*)pPaletteDst, uFlags, uLowBit, uHighBit);
	}

	// Token: 0x06000129 RID: 297 RVA: 0x00002B4C File Offset: 0x00001F4C
	internal unsafe static int L_ConvertBufferExt2(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, tagL_RGBQUAD16* pPaletteSrc16, tagL_RGBQUAD16* pPaletteDst16, uint uFlags, int uLowBit, int uHighBit)
	{
		return LtKrnExports.L_ConvertBufferExt2(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, pPaletteSrc, pPaletteDst, pPaletteSrc16, pPaletteDst16, uFlags, uLowBit, uHighBit);
	}

	// Token: 0x0600012A RID: 298 RVA: 0x00002B74 File Offset: 0x00001F74
	internal unsafe static int L_ConvertBufferExt3(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, tagL_RGBQUAD16* pPaletteSrc16, tagL_RGBQUAD16* pPaletteDst16, uint uFlags, int uLowBit, int uHighBit, uint crTransparency)
	{
		return LtKrnExports.L_ConvertBufferExt3(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, pPaletteSrc, pPaletteDst, pPaletteSrc16, pPaletteDst16, uFlags, uLowBit, uHighBit, crTransparency);
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00002BA0 File Offset: 0x00001FA0
	internal unsafe static int L_ConvertFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, tagBITMAPINFO* pInfo, byte* pBits)
	{
		return LtKrnExports.L_ConvertFromDIB((void*)pBitmap, uStructSize, (void*)pInfo, pBits);
	}

	// Token: 0x0600012C RID: 300 RVA: 0x00002BB8 File Offset: 0x00001FB8
	internal unsafe static void* L_ConvertToDIB(_BITMAPHANDLE* pBitmap, uint uType)
	{
		return LtKrnExports.L_ConvertToDIB((void*)pBitmap, uType);
	}

	// Token: 0x0600012D RID: 301 RVA: 0x00002BCC File Offset: 0x00001FCC
	internal unsafe static int L_CopyBitmap(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize)
	{
		return LtKrnExports.L_CopyBitmap((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize);
	}

	// Token: 0x0600012E RID: 302 RVA: 0x00002BE4 File Offset: 0x00001FE4
	internal unsafe static int L_CopyBitmap2(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, uint uMemory)
	{
		return LtKrnExports.L_CopyBitmap2((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, uMemory);
	}

	// Token: 0x0600012F RID: 303 RVA: 0x00002BFC File Offset: 0x00001FFC
	internal unsafe static int L_CopyBitmapData(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc)
	{
		return LtKrnExports.L_CopyBitmapData((void*)pBitmapDst, (void*)pBitmapSrc);
	}

	// Token: 0x06000130 RID: 304 RVA: 0x00002C10 File Offset: 0x00002010
	internal unsafe static int L_CopyBitmapHandle(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize)
	{
		return LtKrnExports.L_CopyBitmapHandle((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize);
	}

	// Token: 0x06000131 RID: 305 RVA: 0x00002C28 File Offset: 0x00002028
	internal unsafe static int L_CopyBitmapListItems(HBITMAPLIST__** phList, HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_CopyBitmapListItems((void**)phList, (void*)hList, uIndex, uCount);
	}

	// Token: 0x06000132 RID: 306 RVA: 0x00002C40 File Offset: 0x00002040
	internal unsafe static int L_CopyBitmapRect(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight)
	{
		return LtKrnExports.L_CopyBitmapRect((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, nCol, nRow, uWidth, uHeight);
	}

	// Token: 0x06000133 RID: 307 RVA: 0x00002C5C File Offset: 0x0000205C
	internal unsafe static int L_CopyBitmapRect2(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight, uint uMemory)
	{
		return LtKrnExports.L_CopyBitmapRect2((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, nCol, nRow, uWidth, uHeight, uMemory);
	}

	// Token: 0x06000134 RID: 308 RVA: 0x00002C7C File Offset: 0x0000207C
	internal unsafe static int L_CreateBitmap(_BITMAPHANDLE* pBitmap, uint uStructSize, uint uMemory, uint uWidth, uint uHeight, uint uBitsPerPixel, uint uOrder, tagRGBQUAD* pPalette, uint uViewPerspective, byte* pData, ulong dwSize)
	{
		return LtKrnExports.L_CreateBitmap((void*)pBitmap, uStructSize, uMemory, uWidth, uHeight, uBitsPerPixel, uOrder, (void*)pPalette, uViewPerspective, pData, dwSize);
	}

	// Token: 0x06000135 RID: 309 RVA: 0x00002CA0 File Offset: 0x000020A0
	internal unsafe static int L_VersionInfo(_VERSIONINFO* pVersionInfo, uint uStructSize)
	{
		return LtKrnExports.L_VersionInfo(pVersionInfo, uStructSize);
	}

	// Token: 0x06000136 RID: 310 RVA: 0x00002CB4 File Offset: 0x000020B4
	internal unsafe static int L_CreateBitmapList(HBITMAPLIST__** phList)
	{
		return LtKrnExports.L_CreateBitmapList((void**)phList);
	}

	// Token: 0x06000137 RID: 311 RVA: 0x00002CC8 File Offset: 0x000020C8
	internal unsafe static uint* L_CreateUserMatchTable(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreateUserMatchTable((void*)pPalette, uColors);
	}

	// Token: 0x06000138 RID: 312 RVA: 0x00002CDC File Offset: 0x000020DC
	internal static int L_DefaultDithering(uint uMethod)
	{
		return LtKrnExports.L_DefaultDithering(uMethod);
	}

	// Token: 0x06000139 RID: 313 RVA: 0x00002CF0 File Offset: 0x000020F0
	internal unsafe static int L_DeleteBitmapListItems(HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_DeleteBitmapListItems((void*)hList, uIndex, uCount);
	}

	// Token: 0x0600013A RID: 314 RVA: 0x00002D08 File Offset: 0x00002108
	internal unsafe static int L_DestroyBitmapList(HBITMAPLIST__* hList)
	{
		return LtKrnExports.L_DestroyBitmapList((void*)hList);
	}

	// Token: 0x0600013B RID: 315 RVA: 0x00002D1C File Offset: 0x0000211C
	internal unsafe static int L_DitherLine(_BITMAPHANDLE* pBitmap, byte* pBufferSrc, byte* pBufferDst)
	{
		return LtKrnExports.L_DitherLine((void*)pBitmap, pBufferSrc, pBufferDst);
	}

	// Token: 0x0600013C RID: 316 RVA: 0x00002D34 File Offset: 0x00002134
	internal unsafe static int L_CopyBitmapPalette(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap)
	{
		return LtKrnExports.L_CopyBitmapPalette((void*)pDstBitmap, (void*)pSrcBitmap);
	}

	// Token: 0x0600013D RID: 317 RVA: 0x00002D48 File Offset: 0x00002148
	internal unsafe static HPALETTE__* L_DupBitmapPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_DupBitmapPalette((void*)pBitmap);
	}

	// Token: 0x0600013E RID: 318 RVA: 0x00002D5C File Offset: 0x0000215C
	internal unsafe static HPALETTE__* L_DupPalette(HPALETTE__* hPalette)
	{
		return LtKrnExports.L_DupPalette((void*)hPalette);
	}

	// Token: 0x0600013F RID: 319 RVA: 0x00002D70 File Offset: 0x00002170
	internal unsafe static int L_ExpandRow(ushort* pRunBuffer, byte* pBuffer, uint nCol, int nWidth)
	{
		return LtKrnExports.L_ExpandRow(pRunBuffer, pBuffer, nCol, nWidth);
	}

	// Token: 0x06000140 RID: 320 RVA: 0x00002D88 File Offset: 0x00002188
	internal unsafe static int L_ExpandRows(ushort* pRun, byte* pBuffer, uint nWidth, uint nRows)
	{
		return LtKrnExports.L_ExpandRows(pRun, pBuffer, nWidth, nRows);
	}

	// Token: 0x06000141 RID: 321 RVA: 0x00002DA0 File Offset: 0x000021A0
	internal unsafe static int L_FillBitmap(_BITMAPHANDLE* pBitmap, uint crFill)
	{
		return LtKrnExports.L_FillBitmap((void*)pBitmap, crFill);
	}

	// Token: 0x06000142 RID: 322 RVA: 0x00002DB4 File Offset: 0x000021B4
	internal unsafe static int L_FillBitmap2(_BITMAPHANDLE* pBitmap, uint crFill, byte bAlpha)
	{
		return LtKrnExports.L_FillBitmap2((void*)pBitmap, crFill, bAlpha);
	}

	// Token: 0x06000143 RID: 323 RVA: 0x00002DCC File Offset: 0x000021CC
	internal unsafe static int L_FlipBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_FlipBitmap((void*)pBitmap);
	}

	// Token: 0x06000144 RID: 324 RVA: 0x00002DE0 File Offset: 0x000021E0
	internal unsafe static void L_FreeBitmap(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_FreeBitmap((void*)pBitmap);
	}

	// Token: 0x06000145 RID: 325 RVA: 0x00002DF4 File Offset: 0x000021F4
	internal unsafe static int L_FreeUserMatchTable(uint* pTable)
	{
		return LtKrnExports.L_FreeUserMatchTable(pTable);
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00002E08 File Offset: 0x00002208
	internal unsafe static int L_GetBitmapColors(_BITMAPHANDLE* pBitmap, int nIndex, int nCount, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetBitmapColors((void*)pBitmap, nIndex, nCount, (void*)pPalette);
	}

	// Token: 0x06000147 RID: 327 RVA: 0x00002E20 File Offset: 0x00002220
	internal unsafe static int L_GetBitmapListCount(HBITMAPLIST__* hList, uint* puCount)
	{
		return LtKrnExports.L_GetBitmapListCount((void*)hList, puCount);
	}

	// Token: 0x06000148 RID: 328 RVA: 0x00002E34 File Offset: 0x00002234
	internal unsafe static int L_GetBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap, uint uStructSize)
	{
		return LtKrnExports.L_GetBitmapListItem((void*)hList, uIndex, (void*)pBitmap, uStructSize);
	}

	// Token: 0x06000149 RID: 329 RVA: 0x00002E4C File Offset: 0x0000224C
	internal unsafe static long L_GetBitmapRow(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, ulong uBytes)
	{
		return LtKrnExports.L_GetBitmapRow((void*)pBitmap, pBuffer, nRow, uBytes);
	}

	// Token: 0x0600014A RID: 330 RVA: 0x00002E64 File Offset: 0x00002264
	internal unsafe static long L_GetBitmapRowCol(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetBitmapRowCol((void*)pBitmap, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x0600014B RID: 331 RVA: 0x00002E7C File Offset: 0x0000227C
	internal unsafe static long L_GetBitmapRowColCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, int nRow, int nCol, ulong uWidth)
	{
		return LtKrnExports.L_GetBitmapRowColCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nCol, uWidth);
	}

	// Token: 0x0600014C RID: 332 RVA: 0x00002E98 File Offset: 0x00002298
	internal unsafe static int L_GetBitmapRowCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, uint nRow, uint nLines)
	{
		return LtKrnExports.L_GetBitmapRowCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nLines);
	}

	// Token: 0x0600014D RID: 333 RVA: 0x00002EB0 File Offset: 0x000022B0
	internal unsafe static int L_GetFixedPalette(tagRGBQUAD* pPalette, int nBitsPerPixel)
	{
		return LtKrnExports.L_GetFixedPalette((void*)pPalette, nBitsPerPixel);
	}

	// Token: 0x0600014E RID: 334 RVA: 0x00002EC4 File Offset: 0x000022C4
	internal unsafe static uint L_GetPixelColor(_BITMAPHANDLE* pBitmap, int nRow, int nCol)
	{
		return LtKrnExports.L_GetPixelColor((void*)pBitmap, nRow, nCol);
	}

	// Token: 0x0600014F RID: 335 RVA: 0x00002EDC File Offset: 0x000022DC
	internal unsafe static method L_GetStatusCallBack(void** ppUserData)
	{
		return LtKrnExports.L_GetStatusCallBack(ppUserData);
	}

	// Token: 0x06000150 RID: 336 RVA: 0x00002EF0 File Offset: 0x000022F0
	internal unsafe static void L_SetStatusCallBack(method pfnCallback, void* pUserData, method* pfnOldCallback, void** ppOldUserData)
	{
		LtKrnExports.L_SetStatusCallBack(pfnCallback, pUserData, pfnOldCallback, ppOldUserData);
	}

	// Token: 0x06000151 RID: 337 RVA: 0x00002F08 File Offset: 0x00002308
	internal unsafe static void L_SetAllocateBitmapCallback(method pfnCallback, void* pUserData, method* pfnOldCallback, void** ppOldUserData)
	{
		LtKrnExports.L_SetAllocateBitmapCallback(pfnCallback, pUserData, pfnOldCallback, ppOldUserData);
	}

	// Token: 0x06000152 RID: 338 RVA: 0x00002F20 File Offset: 0x00002320
	internal unsafe static method L_GetCopyStatusCallBack(void** ppUserData)
	{
		return LtKrnExports.L_GetCopyStatusCallBack(ppUserData);
	}

	// Token: 0x06000153 RID: 339 RVA: 0x00002F34 File Offset: 0x00002334
	internal unsafe static void L_SetCopyStatusCallBack(method pfnCallback, void* pUserData, method* pOldFunction, void** ppUserData)
	{
		LtKrnExports.L_SetCopyStatusCallBack(pfnCallback, pUserData, pOldFunction, ppUserData);
	}

	// Token: 0x06000154 RID: 340 RVA: 0x00002F4C File Offset: 0x0000234C
	internal unsafe static void L_Gray32To16(int nWidth, uint* pInPixel, ushort* pOutPixel, uint uMask16, int nShiftRight, long nMinVal, long nMaxVal)
	{
		LtKrnExports.L_Gray32To16(nWidth, pInPixel, pOutPixel, uMask16, nShiftRight, nMinVal, nMaxVal);
	}

	// Token: 0x06000155 RID: 341 RVA: 0x00002F68 File Offset: 0x00002368
	internal unsafe static void L_Gray32To8(int nWidth, uint* pInPixel, byte* pOutPixel, uint uMask16, int nShiftRight, long nMinVal, long nMaxVal)
	{
		LtKrnExports.L_Gray32To8(nWidth, pInPixel, pOutPixel, uMask16, nShiftRight, nMinVal, nMaxVal);
	}

	// Token: 0x06000156 RID: 342 RVA: 0x00002F84 File Offset: 0x00002384
	internal unsafe static int L_GrayScaleBitmap(_BITMAPHANDLE* pBitmap, int nBitsPerPixel)
	{
		return LtKrnExports.L_GrayScaleBitmap((void*)pBitmap, nBitsPerPixel);
	}

	// Token: 0x06000157 RID: 343 RVA: 0x00002F98 File Offset: 0x00002398
	internal unsafe static int L_InitBitmap(_BITMAPHANDLE* pBitmap, uint uStructSize, int nWidth, int nHeight, int nBitsPerPixel)
	{
		return LtKrnExports.L_InitBitmap((void*)pBitmap, uStructSize, nWidth, nHeight, nBitsPerPixel);
	}

	// Token: 0x06000158 RID: 344 RVA: 0x00002FB0 File Offset: 0x000023B0
	internal unsafe static int L_InsertBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_InsertBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000159 RID: 345 RVA: 0x00002FC8 File Offset: 0x000023C8
	internal unsafe static int L_IsGrayScaleBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IsGrayScaleBitmap((void*)pBitmap);
	}

	// Token: 0x0600015A RID: 346 RVA: 0x00002FDC File Offset: 0x000023DC
	internal static int L_IsSupportLocked(uint uType)
	{
		return LtKrnExports.L_IsSupportLocked(uType);
	}

	// Token: 0x0600015B RID: 347 RVA: 0x00002FF0 File Offset: 0x000023F0
	internal unsafe static int L_PointFromBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, int* px, int* py)
	{
		return LtKrnExports.L_PointFromBitmap((void*)pBitmap, ViewPerspective, px, py);
	}

	// Token: 0x0600015C RID: 348 RVA: 0x00003008 File Offset: 0x00002408
	internal unsafe static int L_PointToBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, int* px, int* py)
	{
		return LtKrnExports.L_PointToBitmap((void*)pBitmap, ViewPerspective, px, py);
	}

	// Token: 0x0600015D RID: 349 RVA: 0x00003020 File Offset: 0x00002420
	internal unsafe static int L_PutBitmapColors(_BITMAPHANDLE* pBitmap, int nIndex, int nCount, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_PutBitmapColors((void*)pBitmap, nIndex, nCount, (void*)pPalette);
	}

	// Token: 0x0600015E RID: 350 RVA: 0x00003038 File Offset: 0x00002438
	internal unsafe static long L_PutBitmapRow(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, ulong uBytes)
	{
		return LtKrnExports.L_PutBitmapRow((void*)pBitmap, pBuffer, nRow, uBytes);
	}

	// Token: 0x0600015F RID: 351 RVA: 0x00003050 File Offset: 0x00002450
	internal unsafe static long L_PutBitmapRowCol(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_PutBitmapRowCol((void*)pBitmap, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x06000160 RID: 352 RVA: 0x00003068 File Offset: 0x00002468
	internal unsafe static long L_PutBitmapRowColCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, int nRow, int nCol, uint uWidth)
	{
		return LtKrnExports.L_PutBitmapRowColCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nCol, uWidth);
	}

	// Token: 0x06000161 RID: 353 RVA: 0x00003084 File Offset: 0x00002484
	internal unsafe static int L_PutBitmapRowCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, uint nRow, uint nLines)
	{
		return LtKrnExports.L_PutBitmapRowCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nLines);
	}

	// Token: 0x06000162 RID: 354 RVA: 0x0000309C File Offset: 0x0000249C
	internal unsafe static int L_PutPixelColor(_BITMAPHANDLE* pBitmap, int nRow, int nCol, uint crColor)
	{
		return LtKrnExports.L_PutPixelColor((void*)pBitmap, nRow, nCol, crColor);
	}

	// Token: 0x06000163 RID: 355 RVA: 0x000030B4 File Offset: 0x000024B4
	internal unsafe static int L_RectFromBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, tagRECT* lprc)
	{
		return LtKrnExports.L_RectFromBitmap((void*)pBitmap, ViewPerspective, (void*)lprc);
	}

	// Token: 0x06000164 RID: 356 RVA: 0x000030CC File Offset: 0x000024CC
	internal unsafe static int L_RectToBitmap(_BITMAPHANDLE* pBitmap, int nViewPerspective, tagRECT* lprc)
	{
		return LtKrnExports.L_RectToBitmap((void*)pBitmap, nViewPerspective, (void*)lprc);
	}

	// Token: 0x06000165 RID: 357 RVA: 0x000030E4 File Offset: 0x000024E4
	internal unsafe static void L_RedirectIO(method pfnOpen, method pfnRead, method pfnWrite, method pfnSeek, method pfnClose, void* pUserData)
	{
		LtKrnExports.L_RedirectIO(pfnOpen, pfnRead, pfnWrite, pfnSeek, pfnClose, pUserData);
	}

	// Token: 0x06000166 RID: 358 RVA: 0x00003100 File Offset: 0x00002500
	internal unsafe static int L_ReleaseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReleaseBitmap((void*)pBitmap);
	}

	// Token: 0x06000167 RID: 359 RVA: 0x00003114 File Offset: 0x00002514
	internal unsafe static int L_RemoveBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_RemoveBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000168 RID: 360 RVA: 0x0000312C File Offset: 0x0000252C
	internal unsafe static int L_ReplaceBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pNewBitmap, _BITMAPHANDLE* pOldBitmap, uint uStructSize)
	{
		return LtKrnExports.L_ReplaceBitmapListItem((void*)hList, uIndex, (void*)pNewBitmap, (void*)pOldBitmap, uStructSize);
	}

	// Token: 0x06000169 RID: 361 RVA: 0x00003144 File Offset: 0x00002544
	internal unsafe static int L_Resize(byte* pBuffer, int nRow, int nBitsPerPixel, int* pXSize, int* pYSize, void* pResizeData)
	{
		return LtKrnExports.L_Resize(pBuffer, nRow, nBitsPerPixel, pXSize, pYSize, pResizeData);
	}

	// Token: 0x0600016A RID: 362 RVA: 0x00003160 File Offset: 0x00002560
	internal unsafe static int L_ResizeBitmap(_BITMAPHANDLE* pBitmapSrc, _BITMAPHANDLE* pDestBitmap, uint uFlags)
	{
		return LtKrnExports.L_ResizeBitmap((void*)pBitmapSrc, (void*)pDestBitmap, uFlags);
	}

	// Token: 0x0600016B RID: 363 RVA: 0x00003178 File Offset: 0x00002578
	internal unsafe static int L_ReverseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReverseBitmap((void*)pBitmap);
	}

	// Token: 0x0600016C RID: 364 RVA: 0x0000318C File Offset: 0x0000258C
	internal unsafe static int L_RotateBitmap(_BITMAPHANDLE* pBitmap, int nAngle, uint uFlags, uint crFill)
	{
		return LtKrnExports.L_RotateBitmap((void*)pBitmap, nAngle, uFlags, crFill);
	}

	// Token: 0x0600016D RID: 365 RVA: 0x000031A4 File Offset: 0x000025A4
	internal unsafe static int L_RotateBitmapViewPerspective(_BITMAPHANDLE* pBitmap, int nAngle)
	{
		return LtKrnExports.L_RotateBitmapViewPerspective((void*)pBitmap, nAngle);
	}

	// Token: 0x0600016E RID: 366 RVA: 0x000031B8 File Offset: 0x000025B8
	internal unsafe static int L_SetBitmapDataPointer(_BITMAPHANDLE* pBitmap, byte* pData, ulong dwSize)
	{
		return LtKrnExports.L_SetBitmapDataPointer((void*)pBitmap, pData, dwSize);
	}

	// Token: 0x0600016F RID: 367 RVA: 0x000031D0 File Offset: 0x000025D0
	internal unsafe static int L_SetBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_SetBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000170 RID: 368 RVA: 0x000031E8 File Offset: 0x000025E8
	internal unsafe static uint* L_SetUserMatchTable(uint* pTable)
	{
		return LtKrnExports.L_SetUserMatchTable(pTable);
	}

	// Token: 0x06000171 RID: 369 RVA: 0x000031FC File Offset: 0x000025FC
	internal unsafe static int L_SizeBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight, uint uFlags)
	{
		return LtKrnExports.L_SizeBitmap((void*)pBitmap, nWidth, nHeight, uFlags);
	}

	// Token: 0x06000172 RID: 370 RVA: 0x00003214 File Offset: 0x00002614
	internal unsafe static int L_StartDithering(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_StartDithering((void*)pBitmap, (void*)pPalette, uColors);
	}

	// Token: 0x06000173 RID: 371 RVA: 0x0000322C File Offset: 0x0000262C
	internal unsafe static int L_StartResize(int nOldWidth, int nOldHeight, int nNewWidth, int nNewHeight, void** ppResizeData)
	{
		return LtKrnExports.L_StartResize(nOldWidth, nOldHeight, nNewWidth, nNewHeight, ppResizeData);
	}

	// Token: 0x06000174 RID: 372 RVA: 0x00003244 File Offset: 0x00002644
	internal unsafe static int L_StopDithering(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_StopDithering((void*)pBitmap);
	}

	// Token: 0x06000175 RID: 373 RVA: 0x00003258 File Offset: 0x00002658
	internal unsafe static int L_StopResize(void* pResizeData)
	{
		return LtKrnExports.L_StopResize(pResizeData);
	}

	// Token: 0x06000176 RID: 374 RVA: 0x0000326C File Offset: 0x0000266C
	internal unsafe static uint L_TranslateBitmapColor(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint crColor)
	{
		return LtKrnExports.L_TranslateBitmapColor((void*)pBitmapDst, (void*)pBitmapSrc, crColor);
	}

	// Token: 0x06000177 RID: 375 RVA: 0x00003284 File Offset: 0x00002684
	internal unsafe static int L_ToggleBitmapCompression(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ToggleBitmapCompression((void*)pBitmap);
	}

	// Token: 0x06000178 RID: 376 RVA: 0x00003298 File Offset: 0x00002698
	internal unsafe static int L_TrimBitmap(_BITMAPHANDLE* pBitmap, int nCol, int nRow, uint uWidth, uint uHeight)
	{
		return LtKrnExports.L_TrimBitmap((void*)pBitmap, nCol, nRow, uWidth, uHeight);
	}

	// Token: 0x06000179 RID: 377 RVA: 0x000032B0 File Offset: 0x000026B0
	internal unsafe static int L_SetLicenseFile(char* pszLicenseFile, char* pszDeveloperKey)
	{
		return LtKrnExports.L_SetLicenseFile(pszLicenseFile, pszDeveloperKey);
	}

	// Token: 0x0600017A RID: 378 RVA: 0x000032C4 File Offset: 0x000026C4
	internal unsafe static int L_SetLicenseBuffer(byte* pLicenseBuffer, long nSize, char* pszDeveloperKey)
	{
		return LtKrnExports.L_SetLicenseBuffer(pLicenseBuffer, nSize, pszDeveloperKey);
	}

	// Token: 0x0600017B RID: 379 RVA: 0x000032DC File Offset: 0x000026DC
	internal static int L_KernelHasExpired()
	{
		return LtKrnExports.L_KernelHasExpired();
	}

	// Token: 0x0600017C RID: 380 RVA: 0x000032F0 File Offset: 0x000026F0
	internal unsafe static int L_IntInitLEADTOOLSData(int* exp_year, int* exp_month, int* exp_day, int bForce)
	{
		return LtKrnExports.L_IntInitLEADTOOLSData(exp_year, exp_month, exp_day, bForce);
	}

	// Token: 0x0600017D RID: 381 RVA: 0x00003308 File Offset: 0x00002708
	internal unsafe static int L_FlipBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_FlipBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x0600017E RID: 382 RVA: 0x0000331C File Offset: 0x0000271C
	internal unsafe static int L_ReverseBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReverseBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x0600017F RID: 383 RVA: 0x00003330 File Offset: 0x00002730
	internal unsafe static int L_StartResizeBitmap(_BITMAPHANDLE* pBitmap, int nNewWidth, int nNewHeight, int nNewBits, tagRGBQUAD* pPalette, int nColors, uint uFlags, method pfnCallback, void* pCallbackData, void** ppResizeData)
	{
		return LtKrnExports.L_StartResizeBitmap((void*)pBitmap, nNewWidth, nNewHeight, nNewBits, (void*)pPalette, nColors, uFlags, pfnCallback, pCallbackData, ppResizeData);
	}

	// Token: 0x06000180 RID: 384 RVA: 0x00003354 File Offset: 0x00002754
	internal unsafe static int L_GetResizedRowCol(void* pResizeData, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetResizedRowCol(pResizeData, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x06000181 RID: 385 RVA: 0x0000336C File Offset: 0x0000276C
	internal unsafe static int L_StopResizeBitmap(void* pResizeData)
	{
		return LtKrnExports.L_StopResizeBitmap(pResizeData);
	}

	// Token: 0x06000182 RID: 386 RVA: 0x00003380 File Offset: 0x00002780
	internal unsafe static int L_MoveBitmapListItems(HBITMAPLIST__** phList, HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_MoveBitmapListItems((void**)phList, (void*)hList, uIndex, uCount);
	}

	// Token: 0x06000183 RID: 387 RVA: 0x00003398 File Offset: 0x00002798
	internal unsafe static int L_ChangeBitmapCompression(_BITMAPHANDLE* pBitmap, int nComp)
	{
		return LtKrnExports.L_ChangeBitmapCompression((void*)pBitmap, nComp);
	}

	// Token: 0x06000184 RID: 388 RVA: 0x000033AC File Offset: 0x000027AC
	internal unsafe static int L_GetPixelData(_BITMAPHANDLE* pBitmap, void* pData, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetPixelData((void*)pBitmap, pData, nRow, nCol, uBytes);
	}

	// Token: 0x06000185 RID: 389 RVA: 0x000033C4 File Offset: 0x000027C4
	internal unsafe static int L_PutPixelData(_BITMAPHANDLE* pBitmap, void* pData, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_PutPixelData((void*)pBitmap, pData, nRow, nCol, uBytes);
	}

	// Token: 0x06000186 RID: 390 RVA: 0x000033DC File Offset: 0x000027DC
	internal static int L_SetDefaultMemoryType(uint uMemory)
	{
		return LtKrnExports.L_SetDefaultMemoryType(uMemory);
	}

	// Token: 0x06000187 RID: 391 RVA: 0x000033F0 File Offset: 0x000027F0
	internal unsafe static int L_GetDefaultMemoryType(uint* puMemory)
	{
		return LtKrnExports.L_GetDefaultMemoryType(puMemory);
	}

	// Token: 0x06000188 RID: 392 RVA: 0x00003404 File Offset: 0x00002804
	internal static int L_SetMemoryThresholds(int nTiledThreshold, long nMaxConvSize, long nTileSize, int nConvTiles, int nConvBuffers, uint uFlags)
	{
		return LtKrnExports.L_SetMemoryThresholds(nTiledThreshold, nMaxConvSize, nTileSize, nConvTiles, nConvBuffers, uFlags);
	}

	// Token: 0x06000189 RID: 393 RVA: 0x00003420 File Offset: 0x00002820
	internal unsafe static void L_GetMemoryThresholds(int* pnTiledThreshold, long* pnMaxConvSize, long* pnTileSize, int* pnConvTiles, int* pnConvBuffers)
	{
		LtKrnExports.L_GetMemoryThresholds(pnTiledThreshold, pnMaxConvSize, pnTileSize, pnConvTiles, pnConvBuffers);
	}

	// Token: 0x0600018A RID: 394 RVA: 0x00003438 File Offset: 0x00002838
	internal unsafe static int L_SetBitmapMemoryInfo(_BITMAPHANDLE* pBitmap, uint uMemory, long uTileSize, uint uTotalTiles, uint uConvTiles, uint uMaxTileViews, uint uTileViews, uint uFlags)
	{
		return LtKrnExports.L_SetBitmapMemoryInfo((void*)pBitmap, uMemory, uTileSize, uTotalTiles, uConvTiles, uMaxTileViews, uTileViews, uFlags);
	}

	// Token: 0x0600018B RID: 395 RVA: 0x00003458 File Offset: 0x00002858
	internal unsafe static int L_GetBitmapMemoryInfo(_BITMAPHANDLE* pBitmap, uint* puMemory, long* puTileSize, uint* puTotalTiles, uint* puConvTiles, uint* puMaxTileViews, uint* puTileViews)
	{
		return LtKrnExports.L_GetBitmapMemoryInfo((void*)pBitmap, puMemory, puTileSize, puTotalTiles, puConvTiles, puMaxTileViews, puTileViews);
	}

	// Token: 0x0600018C RID: 396 RVA: 0x00003474 File Offset: 0x00002874
	internal unsafe static int L_SetTempDirectory(char* pszTempDir)
	{
		return LtKrnExports.L_SetTempDirectory(pszTempDir);
	}

	// Token: 0x0600018D RID: 397 RVA: 0x00003488 File Offset: 0x00002888
	internal unsafe static int L_GetTempDirectory(char* pszTempDir, ulong uSize)
	{
		return LtKrnExports.L_GetTempDirectory(pszTempDir, uSize);
	}

	// Token: 0x0600018E RID: 398 RVA: 0x0000349C File Offset: 0x0000289C
	internal unsafe static int L_SetBitmapPalette(_BITMAPHANDLE* pBitmap, HPALETTE__* hPalette)
	{
		return LtKrnExports.L_SetBitmapPalette((void*)pBitmap, (void*)hPalette);
	}

	// Token: 0x0600018F RID: 399 RVA: 0x000034B0 File Offset: 0x000028B0
	internal unsafe static int L_ScrambleBitmap(_BITMAPHANDLE* pBitmap, int nColStart, int nRowStart, int nWidth, int nHeight, uint uKey, uint uFlags)
	{
		return LtKrnExports.L_ScrambleBitmap((void*)pBitmap, nColStart, nRowStart, nWidth, nHeight, uKey, uFlags);
	}

	// Token: 0x06000190 RID: 400 RVA: 0x000034CC File Offset: 0x000028CC
	internal unsafe static int L_CombineBitmapWarp(_BITMAPHANDLE* pBitmapDst, tagPOINT* ptDstArray, _BITMAPHANDLE* pBitmapSrc, tagPOINT ptSrc, int nSrcWidth, int nSrcHeight, uint uFlags)
	{
		return LtKrnExports.L_CombineBitmapWarp((void*)pBitmapDst, ptDstArray, (void*)pBitmapSrc, ptSrc, *(ref ptSrc + 4), nSrcWidth, nSrcHeight, uFlags);
	}

	// Token: 0x06000191 RID: 401 RVA: 0x000034F0 File Offset: 0x000028F0
	internal unsafe static int L_SetOverlayBitmap(_BITMAPHANDLE* pBitmap, int nIndex, _BITMAPHANDLE* pOverlayBitmap, uint uFlags)
	{
		return LtKrnExports.L_SetOverlayBitmap((void*)pBitmap, nIndex, (void*)pOverlayBitmap, uFlags);
	}

	// Token: 0x06000192 RID: 402 RVA: 0x00003508 File Offset: 0x00002908
	internal unsafe static int L_GetOverlayBitmap(_BITMAPHANDLE* pBitmap, int nIndex, _BITMAPHANDLE* pOverlayBitmap, uint uStructSize, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayBitmap((void*)pBitmap, nIndex, (void*)pOverlayBitmap, uStructSize, uFlags);
	}

	// Token: 0x06000193 RID: 403 RVA: 0x00003520 File Offset: 0x00002920
	internal unsafe static int L_SetOverlayAttributes(_BITMAPHANDLE* pBitmap, int nIndex, _OVERLAYATTRIBUTES* pOverlayAttributes, uint uFlags)
	{
		return LtKrnExports.L_SetOverlayAttributes((void*)pBitmap, nIndex, (void*)pOverlayAttributes, uFlags);
	}

	// Token: 0x06000194 RID: 404 RVA: 0x00003538 File Offset: 0x00002938
	internal unsafe static int L_GetOverlayAttributes(_BITMAPHANDLE* pBitmap, int nIndex, _OVERLAYATTRIBUTES* pOverlayAttributes, uint uStructSize, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayAttributes((void*)pBitmap, nIndex, (void*)pOverlayAttributes, uStructSize, uFlags);
	}

	// Token: 0x06000195 RID: 405 RVA: 0x00003550 File Offset: 0x00002950
	internal unsafe static int L_UpdateBitmapOverlayBits(_BITMAPHANDLE* pBitmap, int nIndex, uint uFlags)
	{
		return LtKrnExports.L_UpdateBitmapOverlayBits((void*)pBitmap, nIndex, uFlags);
	}

	// Token: 0x06000196 RID: 406 RVA: 0x00003568 File Offset: 0x00002968
	internal unsafe static int L_GetOverlayCount(_BITMAPHANDLE* pBitmap, uint* puCount, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayCount((void*)pBitmap, puCount, uFlags);
	}

	// Token: 0x06000197 RID: 407 RVA: 0x00003580 File Offset: 0x00002980
	internal unsafe static HDC__* L_CreateLeadDC(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateLeadDC((void*)pBitmap);
	}

	// Token: 0x06000198 RID: 408 RVA: 0x00003594 File Offset: 0x00002994
	internal unsafe static int L_DeleteLeadDC(HDC__* hDC)
	{
		return LtKrnExports.L_DeleteLeadDC((void*)hDC);
	}

	// Token: 0x06000199 RID: 409 RVA: 0x000035A8 File Offset: 0x000029A8
	internal unsafe static int L_GetBitmapAlpha(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pAlpha, uint uStructSize)
	{
		return LtKrnExports.L_GetBitmapAlpha((void*)pBitmap, (void*)pAlpha, uStructSize);
	}

	// Token: 0x0600019A RID: 410 RVA: 0x000035C0 File Offset: 0x000029C0
	internal unsafe static int L_SetBitmapAlpha(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pAlpha)
	{
		return LtKrnExports.L_SetBitmapAlpha((void*)pBitmap, (void*)pAlpha);
	}

	// Token: 0x0600019B RID: 411 RVA: 0x000035D4 File Offset: 0x000029D4
	internal unsafe static int L_SetBitmapAlphaValues(_BITMAPHANDLE* pBitmap, ushort uAlpha)
	{
		return LtKrnExports.L_SetBitmapAlphaValues((void*)pBitmap, uAlpha);
	}

	// Token: 0x0600019C RID: 412 RVA: 0x000035E8 File Offset: 0x000029E8
	internal unsafe static int L_ShearBitmap(_BITMAPHANDLE* pBitmap, int nAngle, int fHorizontal, uint crFill)
	{
		return LtKrnExports.L_ShearBitmap((void*)pBitmap, nAngle, fHorizontal, crFill);
	}

	// Token: 0x0600019D RID: 413 RVA: 0x00003600 File Offset: 0x00002A00
	internal static int L_HasExpired()
	{
		return LtKrnExports.L_HasExpired();
	}

	// Token: 0x0600019E RID: 414 RVA: 0x00003614 File Offset: 0x00002A14
	internal unsafe static char* L_SkipPath(char* path)
	{
		return LtKrnExports.L_SkipPath(path);
	}

	// Token: 0x0600019F RID: 415 RVA: 0x00003628 File Offset: 0x00002A28
	internal unsafe static int L_IsMissingFile(char* apiDllName)
	{
		return LtKrnExports.L_IsMissingFile(apiDllName);
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x0000363C File Offset: 0x00002A3C
	internal unsafe static int L_CombineBitmapKrn(_BITMAPHANDLE* pBitmapDst, int nXDst, int nYDst, int nWidth, int nHeight, _BITMAPHANDLE* pBitmapSrc, int nXSrc, int nYSrc, uint uFlags)
	{
		return LtKrnExports.L_CombineBitmapKrn((void*)pBitmapDst, nXDst, nYDst, nWidth, nHeight, (void*)pBitmapSrc, nXSrc, nYSrc, uFlags);
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x0000365C File Offset: 0x00002A5C
	internal unsafe static int L_IntGetMinMaxValGray(_BITMAPHANDLE* pBitmap, long* pMinVal, long* pMaxVal)
	{
		return LtKrnExports.L_IntGetMinMaxValGray((void*)pBitmap, pMinVal, pMaxVal);
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x00003674 File Offset: 0x00002A74
	internal static int L_IntCheckShutdown()
	{
		return LtKrnExports.L_IntCheckShutdown();
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x00003688 File Offset: 0x00002A88
	internal static void L_IntShutdown2(uint uType)
	{
		LtKrnExports.L_IntShutdown2(uType);
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x0000369C File Offset: 0x00002A9C
	internal unsafe static tagHugeMemoryHandle* L_AllocHugeMemory(uint uSize)
	{
		return LtKrnExports.L_AllocHugeMemory(uSize);
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x000036B0 File Offset: 0x00002AB0
	internal unsafe static void L_FreeHugeMemory(tagHugeMemoryHandle* pHandle)
	{
		LtKrnExports.L_FreeHugeMemory(pHandle);
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x000036C4 File Offset: 0x00002AC4
	internal unsafe static int L_AccessHugeMemory(tagHugeMemoryHandle* pHandle, void** ppBuffer, uint uOffset, uint uMinSize)
	{
		return LtKrnExports.L_AccessHugeMemory(pHandle, ppBuffer, uOffset, uMinSize);
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x000036DC File Offset: 0x00002ADC
	internal unsafe static int L_ZeroHugeMemory(tagHugeMemoryHandle* pHandle, uint uOffset, uint uSize)
	{
		return LtKrnExports.L_ZeroHugeMemory(pHandle, uOffset, uSize);
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x000036F4 File Offset: 0x00002AF4
	internal unsafe static int L_DuplicateLUT(tagRGBQUAD** ppLUT8, uint* puLength8, tagL_RGBQUAD16** ppLUT16, uint* puLength16, uint uFlags)
	{
		return LtKrnExports.L_DuplicateLUT(ppLUT8, puLength8, ppLUT16, puLength16, uFlags);
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x0000370C File Offset: 0x00002B0C
	internal unsafe static int L_IsBitmapLUTLengthValid(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IsBitmapLUTLengthValid(pBitmap);
	}

	// Token: 0x060001AA RID: 426 RVA: 0x00003720 File Offset: 0x00002B20
	internal unsafe static tagL_RGBQUAD16* L_GetLUT16(_BITMAPHANDLE* pBitmap, int bIgnoreUseLUTFlag)
	{
		return LtKrnExports.L_GetLUT16(pBitmap, bIgnoreUseLUTFlag);
	}

	// Token: 0x060001AB RID: 427 RVA: 0x00003734 File Offset: 0x00002B34
	internal unsafe static int L_BitmapHasMeaningfulAlpha(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_BitmapHasMeaningfulAlpha(pBitmap);
	}

	// Token: 0x060001AC RID: 428 RVA: 0x00003748 File Offset: 0x00002B48
	internal unsafe static int L_IntBeginCopyBitmap(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uReason, uint* puMemoryType)
	{
		return LtKrnExports.L_IntBeginCopyBitmap(pDstBitmap, pSrcBitmap, uReason, puMemoryType);
	}

	// Token: 0x060001AD RID: 429 RVA: 0x00003760 File Offset: 0x00002B60
	internal unsafe static int L_IntEndCopyBitmap(_BITMAPHANDLE* pSrcBitmap, uint uReason)
	{
		return LtKrnExports.L_IntEndCopyBitmap(pSrcBitmap, uReason);
	}

	// Token: 0x060001AE RID: 430 RVA: 0x00003774 File Offset: 0x00002B74
	internal unsafe static int L_IntCopyBitmapAccess(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint dwFlags)
	{
		return LtKrnExports.L_IntCopyBitmapAccess(pDstBitmap, pSrcBitmap, dwFlags);
	}

	// Token: 0x060001AF RID: 431 RVA: 0x0000378C File Offset: 0x00002B8C
	internal unsafe static int L_IntAccessBitmap(_BITMAPHANDLE* pBitmap, int* pbLocked)
	{
		return LtKrnExports.L_IntAccessBitmap(pBitmap, pbLocked);
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x000037A0 File Offset: 0x00002BA0
	internal unsafe static int L_IntReleaseBitmap(_BITMAPHANDLE* pBitmap, int bLocked, int nRet)
	{
		return LtKrnExports.L_IntReleaseBitmap(pBitmap, bLocked, nRet);
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x000037B8 File Offset: 0x00002BB8
	internal unsafe static int L_StartResizeBitmap2(_BITMAPHANDLE* pBitmap, int nNewWidth, int nNewHeight, int nNewBits, tagRGBQUAD* pPalette, int nColors, uint uFlags, method pfnCallback, void* pCallbackData, void** ppResizeData, int nLowBit, int nHighBit)
	{
		return LtKrnExports.L_StartResizeBitmap2(pBitmap, nNewWidth, nNewHeight, nNewBits, pPalette, nColors, uFlags, pfnCallback, pCallbackData, ppResizeData, nLowBit, nHighBit);
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x000037E0 File Offset: 0x00002BE0
	internal unsafe static int L_InitBitmapWithCallbacks(_BITMAPHANDLE* pBitmap, uint uStructSize, int nWidth, int nHeight, int nBitsPerPixel, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_InitBitmapWithCallbacks(pBitmap, uStructSize, nWidth, nHeight, nBitsPerPixel, pDataCallbacks);
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x000037FC File Offset: 0x00002BFC
	internal unsafe static int L_CreateBitmapWithCallbacks(_BITMAPHANDLE* pBitmap, uint uStructSize, uint uMemory, uint uWidth, uint uHeight, uint uBitsPerPixel, uint uOrder, tagRGBQUAD* pPalette, uint uViewPerspective, byte* pData, ulong dwSize, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_CreateBitmapWithCallbacks(pBitmap, uStructSize, uMemory, uWidth, uHeight, uBitsPerPixel, uOrder, pPalette, uViewPerspective, pData, (ulong)((uint)dwSize), pDataCallbacks);
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x00003824 File Offset: 0x00002C24
	internal unsafe static int L_SetBitmapDataCallbacks(_BITMAPHANDLE* pBitmap, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_SetBitmapDataCallbacks(pBitmap, pDataCallbacks);
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x00003838 File Offset: 0x00002C38
	internal unsafe static int L_GetBitmapDataCallbacks(_BITMAPHANDLE* pBitmap, _BITMAPHANDLEDATACALLBACKS** ppDataCallbacks)
	{
		return LtKrnExports.L_GetBitmapDataCallbacks(pBitmap, ppDataCallbacks);
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x0000384C File Offset: 0x00002C4C
	internal unsafe static int L_IntResizeBitmap(_BITMAPHANDLE* pSrcBitmap, _BITMAPHANDLE* pDestBitmap, uint uFlags)
	{
		return LtKrnExports.L_IntResizeBitmap(pSrcBitmap, pDestBitmap, uFlags);
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x00003864 File Offset: 0x00002C64
	internal unsafe static int L_PadPixelData(byte* pData, int nBitsPerPixel, int nPixels, int nHighBit, int nLowBit, int nPadValue)
	{
		return LtKrnExports.L_PadPixelData(pData, nBitsPerPixel, nPixels, nHighBit, nLowBit, nPadValue);
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x00003880 File Offset: 0x00002C80
	internal unsafe static void L_WriteEvent(char* pszMessage, L_EVENT_LEVEL level)
	{
		LtKrnExports.L_WriteEvent(pszMessage, (L_EVENT_LEVEL)level);
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x00003894 File Offset: 0x00002C94
	internal unsafe static int L_CopyMetaBitmap(_METABITMAP* pDst, _METABITMAP* pSrc)
	{
		return LtDisExports.L_CopyMetaBitmap((void*)pDst, (void*)pSrc);
	}

	// Token: 0x060001BA RID: 442 RVA: 0x000038A8 File Offset: 0x00002CA8
	internal unsafe static HMETAFILE__* L_CopyMetafile(HMETAFILE__* hwmf, int bEMF)
	{
		return LtDisExports.L_CopyMetafile((void*)hwmf, bEMF);
	}

	// Token: 0x060001BB RID: 443 RVA: 0x000038BC File Offset: 0x00002CBC
	internal unsafe static void L_DeleteMetaBitmap(_METABITMAP* pMetaBitmap)
	{
		LtDisExports.L_DeleteMetaBitmap((void*)pMetaBitmap);
	}

	// Token: 0x060001BC RID: 444 RVA: 0x000038D0 File Offset: 0x00002CD0
	internal unsafe static int L_GetMetafileInfo(HMETAFILE__* hMetafile, _METABITMAP* pMetaBitmap)
	{
		return LtDisExports.L_GetMetafileInfo((void*)hMetafile, (void*)pMetaBitmap);
	}

	// Token: 0x060001BD RID: 445 RVA: 0x000038E4 File Offset: 0x00002CE4
	internal unsafe static int L_PaintMetaBitmap(HDC__* hDC, _METABITMAP* pMetaBitmap, tagRECT* lprc)
	{
		return LtDisExports.L_PaintMetaBitmap((void*)hDC, (void*)pMetaBitmap, (void*)lprc);
	}

	// Token: 0x060001BE RID: 446 RVA: 0x000038FC File Offset: 0x00002CFC
	internal unsafe static int L_AllocateMetaBitmapBits(_METABITMAP* pMetaBitmap, void** ppMetaBits, uint* pdwMetaBitsSize)
	{
		return LtDisExports.L_AllocateMetaBitmapBits((void*)pMetaBitmap, ppMetaBits, pdwMetaBitsSize);
	}

	// Token: 0x060001BF RID: 447 RVA: 0x00003914 File Offset: 0x00002D14
	internal unsafe static int L_LoadMetaBitmap(char* pFile, _METABITMAP* pMetaBitmap)
	{
		return LtDisExports.L_LoadMetaBitmap(pFile, (void*)pMetaBitmap);
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x00003928 File Offset: 0x00002D28
	internal unsafe static int L_ParseMetaBits(byte* pData, uint dwSize, _METABITMAP* pMetaBitmap, int bLoad)
	{
		return LtDisExports.L_ParseMetaBits(pData, dwSize, (void*)pMetaBitmap, bLoad);
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x00003940 File Offset: 0x00002D40
	internal unsafe static void* L_CopyLeadRgnPtr(void* pRgn, int* pnRet)
	{
		return LtDisExports.L_CopyLeadRgnPtr(pRgn, pnRet);
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x00003954 File Offset: 0x00002D54
	internal unsafe static int L_CopyBitmapRgn(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, int nXOffset, int nYOffset)
	{
		return LtDisExports.L_CopyBitmapRgn((void*)pBitmapDst, (void*)pBitmapSrc, nXOffset, nYOffset);
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x0000396C File Offset: 0x00002D6C
	internal unsafe static int L_IntRotateBitmapRgn(_BITMAPHANDLE* pBitmap, int nOldWidth, int nOldHeight, int nAngle)
	{
		return LtDisExports.L_IntRotateBitmapRgn((void*)pBitmap, nOldWidth, nOldHeight, nAngle);
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x00003984 File Offset: 0x00002D84
	internal unsafe static int L_FlipBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_FlipBitmapRgn((void*)pBitmap);
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x00003998 File Offset: 0x00002D98
	internal unsafe static int L_ReverseBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ReverseBitmapRgn((void*)pBitmap);
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x000039AC File Offset: 0x00002DAC
	internal unsafe static int L_SizeBitmapRgn(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtDisExports.L_SizeBitmapRgn((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x000039C4 File Offset: 0x00002DC4
	internal unsafe static int L_CopyLeadRgn(_LEADRGN** ppRgnOut, _LEADRGN* pRgn)
	{
		return LtDisExports.L_CopyLeadRgn((void**)ppRgnOut, (void*)pRgn);
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x000039D8 File Offset: 0x00002DD8
	internal unsafe static int L_ConvertHandleToRgn(HRGN__* hRgn, _LEADRGN** ppRgn, int bNoClip)
	{
		return LtDisExports.L_ConvertHandleToRgn((void*)hRgn, (void**)ppRgn, bNoClip);
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x000039F0 File Offset: 0x00002DF0
	internal unsafe static int L_SetBitmapRgn(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _LEADRGN* pRgn, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgn((void*)pBitmap, (void*)pXForm, (void*)pRgn, uCombineMode);
	}

	// Token: 0x060001CA RID: 458 RVA: 0x00003A08 File Offset: 0x00002E08
	internal unsafe static int L_OffsetLeadRgn(_LEADRGN* pRgn, int dx, int dy)
	{
		return LtDisExports.L_OffsetLeadRgn((void*)pRgn, dx, dy);
	}

	// Token: 0x060001CB RID: 459 RVA: 0x00003A20 File Offset: 0x00002E20
	internal unsafe static int L_IntShearBitmapRgn(_BITMAPHANDLE* pBitmap, int nAngle)
	{
		return LtDisExports.L_IntShearBitmapRgn((void*)pBitmap, nAngle);
	}

	// Token: 0x060001CC RID: 460 RVA: 0x00003A34 File Offset: 0x00002E34
	internal unsafe static int L_IntSetBitmapRgnColor(_BITMAPHANDLE* pBitmap, uint crColor, uint uCombineMode)
	{
		return LtDisExports.L_IntSetBitmapRgnColor((void*)pBitmap, crColor, uCombineMode);
	}

	// Token: 0x060001CD RID: 461 RVA: 0x00003A4C File Offset: 0x00002E4C
	internal unsafe static int L_IntSetBitmapRgnMagicWand(_BITMAPHANDLE* pBitmap, int x, int y, uint crBorderColor, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode, int bBorderValid)
	{
		return LtDisExports.L_IntSetBitmapRgnMagicWand((void*)pBitmap, x, y, crBorderColor, crLowerTolerance, crUpperTolerance, uCombineMode, bBorderValid);
	}

	// Token: 0x060001CE RID: 462 RVA: 0x00003A6C File Offset: 0x00002E6C
	internal unsafe static int L_IntSetBitmapRgnRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_IntSetBitmapRgnRect((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x060001CF RID: 463 RVA: 0x00003A84 File Offset: 0x00002E84
	internal unsafe static int L_FlipLeadRgn(_LEADRGN* pRgn, int nHeight)
	{
		return LtDisExports.L_FlipLeadRgn((void*)pRgn, nHeight);
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x00003A98 File Offset: 0x00002E98
	internal unsafe static int L_RotateLeadRgn(_LEADRGN* pRgn, int nSrcWidth, int nSrcHeight, int nDestWidth, int nDestHeight, int nAngle)
	{
		return LtDisExports.L_RotateLeadRgn((void*)pRgn, nSrcWidth, nSrcHeight, nDestWidth, nDestHeight, nAngle);
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x00003AB4 File Offset: 0x00002EB4
	internal unsafe static int L_FrameBitmapRgn2(HDC__* hDC, HRGN__* hRgn, tagRECT* prcRgnBox, uint uType)
	{
		return LtDisExports.L_FrameBitmapRgn2((void*)hDC, (void*)hRgn, (void*)prcRgnBox, uType);
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x00003ACC File Offset: 0x00002ECC
	internal unsafe static void L_GetDitherFlags(HDC__* hDC, _BITMAPHANDLE* pBitmap, int* pBitsPixel, int* pFlags)
	{
		LtDisExports.L_GetDitherFlags((void*)hDC, (void*)pBitmap, pBitsPixel, pFlags);
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x00003AE4 File Offset: 0x00002EE4
	internal unsafe static int L_IntGetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__** phRgn, int* pfCopy)
	{
		return LtDisExports.L_IntGetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void**)phRgn, pfCopy);
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x00003AFC File Offset: 0x00002EFC
	internal unsafe static HMETAFILE__* L_ConvertToMetafile(_BITMAPHANDLE* pBitmap, int bEnhanced)
	{
		return LtDisExports.L_ConvertToMetafile((void*)pBitmap, bEnhanced);
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x00003B10 File Offset: 0x00002F10
	internal unsafe static int L_ConvertFromMetafile(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromMetafile((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x00003B28 File Offset: 0x00002F28
	internal unsafe static HMETAFILE__* L_ChangeToMetafile(_BITMAPHANDLE* pBitmap, int bEnhanced)
	{
		return LtDisExports.L_ChangeToMetafile((void*)pBitmap, bEnhanced);
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x00003B3C File Offset: 0x00002F3C
	internal unsafe static int L_ChangeFromMetafile(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromMetafile((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x00003B54 File Offset: 0x00002F54
	internal unsafe static int L_GetResizedRgnHandle(_BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pDst, HRGN__** phRgn, int* pfCopy)
	{
		return LtDisExports.L_GetResizedRgnHandle((void*)pBitmap, (void*)pSrc, (void*)pDst, (void**)phRgn, pfCopy);
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x00003B6C File Offset: 0x00002F6C
	internal unsafe static int L_SegmentsToRegion(_LEADRGN** ppleadRgn, tagPOINT* pSegments, tagL_SEGMENTTYPE* pSegmentType, uint nSegmentCounter, uint uFillMode)
	{
		return LtDisExports.L_SegmentsToRegion(ppleadRgn, pSegments, pSegmentType, nSegmentCounter, uFillMode);
	}

	// Token: 0x060001DA RID: 474 RVA: 0x00003B84 File Offset: 0x00002F84
	internal unsafe static int L_RegionToSegments(_LEADRGN* pleadRgn, tagPOINT** ppSegments, tagL_SEGMENTTYPE** ppSegmentType, uint* pSegmentCounter)
	{
		return LtDisExports.L_RegionToSegments(pleadRgn, ppSegments, ppSegmentType, pSegmentCounter);
	}

	// Token: 0x060001DB RID: 475 RVA: 0x00003B9C File Offset: 0x00002F9C
	internal unsafe static void L_FreeRegionSegments(tagPOINT** ppSegments, tagL_SEGMENTTYPE** ppSegmentType)
	{
		LtDisExports.L_FreeRegionSegments(ppSegments, ppSegmentType);
	}

	// Token: 0x060001DC RID: 476 RVA: 0x00003BB0 File Offset: 0x00002FB0
	internal unsafe static int L_DIBToLead(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtDisExports.L_DIBToLead((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x060001DD RID: 477 RVA: 0x00003BC8 File Offset: 0x00002FC8
	internal unsafe static int L_CheckPaintCallbackData(_PAINTCALLBACKDATA* pSrcCallbackData, _PAINTCALLBACKDATA* pDstCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* prcDestClip)
	{
		return LtDisExports.L_CheckPaintCallbackData((void*)pSrcCallbackData, (void*)pDstCallbackData, (void*)pBitmap, (void*)prcDestClip);
	}

	// Token: 0x060001DE RID: 478 RVA: 0x00003BE0 File Offset: 0x00002FE0
	internal unsafe static int L_AppendPlayback(HPLAYBACK__* hPlayback, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_AppendPlayback((void*)hPlayback, (void*)pBitmap);
	}

	// Token: 0x060001DF RID: 479 RVA: 0x00003BF4 File Offset: 0x00002FF4
	internal unsafe static int L_CancelPlaybackWait(HPLAYBACK__* hPlayback)
	{
		return LtDisExports.L_CancelPlaybackWait((void*)hPlayback);
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x00003C08 File Offset: 0x00003008
	internal unsafe static int L_ChangeFromDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, HBITMAP__* hBitmap, HPALETTE__* hPalette)
	{
		return LtDisExports.L_ChangeFromDDB((void*)hDC, (void*)pBitmap, uStructSize, (void*)hBitmap, (void*)hPalette);
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x00003C20 File Offset: 0x00003020
	internal unsafe static HBITMAP__* L_ChangeToDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToDDB((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x00003C34 File Offset: 0x00003034
	internal unsafe static int L_ClearPlaybackUpdateRect(HPLAYBACK__* hPlayback)
	{
		return LtDisExports.L_ClearPlaybackUpdateRect((void*)hPlayback);
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x00003C48 File Offset: 0x00003048
	internal static int L_ClipboardReady()
	{
		return LtDisExports.L_ClipboardReady();
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x00003C5C File Offset: 0x0000305C
	internal unsafe static int L_ConvertColorSpace(byte* pBufferSrc, byte* pBufferDst, int nWidth, int nFormatSrc, int nFormatDst)
	{
		return LtDisExports.L_ConvertColorSpace(pBufferSrc, pBufferDst, nWidth, nFormatSrc, nFormatDst);
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x00003C74 File Offset: 0x00003074
	internal unsafe static int L_ConvertFromDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, HBITMAP__* hBitmap, HPALETTE__* hPalette)
	{
		return LtDisExports.L_ConvertFromDDB((void*)hDC, (void*)pBitmap, uStructSize, (void*)hBitmap, (void*)hPalette);
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x00003C8C File Offset: 0x0000308C
	internal unsafe static HBITMAP__* L_ConvertToDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToDDB((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x00003CA0 File Offset: 0x000030A0
	internal unsafe static int L_CopyFromClipboard(HWND__* hWnd, _BITMAPHANDLE* pBitmap, uint uStructSize)
	{
		return LtDisExports.L_CopyFromClipboard((void*)hWnd, (void*)pBitmap, uStructSize);
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x00003CB8 File Offset: 0x000030B8
	internal unsafe static int L_CopyToClipboard(HWND__* hWnd, _BITMAPHANDLE* pBitmap, uint uFlags)
	{
		return LtDisExports.L_CopyToClipboard((void*)hWnd, (void*)pBitmap, uFlags);
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x00003CD0 File Offset: 0x000030D0
	internal unsafe static HPALETTE__* L_CreatePaintPalette(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_CreatePaintPalette((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001EA RID: 490 RVA: 0x00003CE4 File Offset: 0x000030E4
	internal unsafe static int L_CreatePlayback(HPLAYBACK__** phPlayback, _BITMAPHANDLE* pBitmap, HBITMAPLIST__* hList)
	{
		return LtDisExports.L_CreatePlayback((void**)phPlayback, (void*)pBitmap, (void*)hList);
	}

	// Token: 0x060001EB RID: 491 RVA: 0x00003CFC File Offset: 0x000030FC
	internal unsafe static int L_DestroyPlayback(HPLAYBACK__* hPlayback, HBITMAPLIST__** phList)
	{
		return LtDisExports.L_DestroyPlayback((void*)hPlayback, (void**)phList);
	}

	// Token: 0x060001EC RID: 492 RVA: 0x00003D10 File Offset: 0x00003110
	internal static uint L_GetDisplayMode()
	{
		return LtDisExports.L_GetDisplayMode();
	}

	// Token: 0x060001ED RID: 493 RVA: 0x00003D24 File Offset: 0x00003124
	internal unsafe static int L_GetPaintContrast(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintContrast((void*)pBitmap);
	}

	// Token: 0x060001EE RID: 494 RVA: 0x00003D38 File Offset: 0x00003138
	internal unsafe static uint L_GetPaintGamma(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintGamma((void*)pBitmap);
	}

	// Token: 0x060001EF RID: 495 RVA: 0x00003D4C File Offset: 0x0000314C
	internal unsafe static int L_GetPaintIntensity(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintIntensity((void*)pBitmap);
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x00003D60 File Offset: 0x00003160
	internal unsafe static int L_GetPlaybackDelay(HPLAYBACK__* hPlayback, uint* puDelay)
	{
		return LtDisExports.L_GetPlaybackDelay((void*)hPlayback, puDelay);
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x00003D74 File Offset: 0x00003174
	internal unsafe static int L_GetPlaybackIndex(HPLAYBACK__* hPlayback, int* pnIndex)
	{
		return LtDisExports.L_GetPlaybackIndex((void*)hPlayback, pnIndex);
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x00003D88 File Offset: 0x00003188
	internal unsafe static int L_GetPlaybackState(HPLAYBACK__* hPlayback, uint* puState)
	{
		return LtDisExports.L_GetPlaybackState((void*)hPlayback, puState);
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x00003D9C File Offset: 0x0000319C
	internal unsafe static int L_GetPlaybackUpdateRect(HPLAYBACK__* hPlayback, tagRECT* prcUpdate, int fClear)
	{
		return LtDisExports.L_GetPlaybackUpdateRect((void*)hPlayback, (void*)prcUpdate, fClear);
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x00003DB4 File Offset: 0x000031B4
	internal unsafe static int L_PaintDC(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDC((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x00003DD0 File Offset: 0x000031D0
	internal unsafe static int L_PaintDCBuffer(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintDCBuffer((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x00003DF4 File Offset: 0x000031F4
	internal unsafe static int L_PaintDCOverlayCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, int nIndex, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDCOverlayCallback((void*)pCallbackData, (void*)pBitmap, nIndex, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x00003E14 File Offset: 0x00003214
	internal unsafe static int L_PaintDCBufferCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pSrcClip, tagRECT* pDest, tagRECT* pDestClip, uint uROP3, byte* pBuffer, int nBufferRow, int nNumRows)
	{
		return LtDisExports.L_PaintDCBufferCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pSrcClip, (void*)pDest, (void*)pDestClip, uROP3, pBuffer, nBufferRow, nNumRows);
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x00003E38 File Offset: 0x00003238
	internal unsafe static int L_PaintDCCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pSrcClip, tagRECT* pDest, tagRECT* pDestClip, uint uROP3)
	{
		return LtDisExports.L_PaintDCCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pSrcClip, (void*)pDest, (void*)pDestClip, uROP3);
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x00003E54 File Offset: 0x00003254
	internal unsafe static int L_PaintRgnDCCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintRgnDCCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001FA RID: 506 RVA: 0x00003E70 File Offset: 0x00003270
	internal unsafe static int L_PaintRgnDCBufferCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintRgnDCBufferCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x060001FB RID: 507 RVA: 0x00003E94 File Offset: 0x00003294
	internal unsafe static int L_ProcessPlayback(HPLAYBACK__* hPlayback, uint* puState)
	{
		return LtDisExports.L_ProcessPlayback((void*)hPlayback, puState);
	}

	// Token: 0x060001FC RID: 508 RVA: 0x00003EA8 File Offset: 0x000032A8
	internal unsafe static _HSVREF L_RGBtoHSV(uint crColor)
	{
		_HSVREF result;
		LtDisExports.L_RGBtoHSV(crColor, (void*)(&result));
		return result;
	}

	// Token: 0x060001FD RID: 509 RVA: 0x00003EC0 File Offset: 0x000032C0
	internal unsafe static uint L_HSVtoRGB(_HSVREF hsvColor)
	{
		return LtDisExports.L_HSVtoRGB((void*)(&hsvColor));
	}

	// Token: 0x060001FE RID: 510 RVA: 0x00003ED4 File Offset: 0x000032D4
	internal static uint L_SetDisplayMode(uint uFlagPos, uint uFlagSet)
	{
		return LtDisExports.L_SetDisplayMode(uFlagPos, uFlagSet);
	}

	// Token: 0x060001FF RID: 511 RVA: 0x00003EE8 File Offset: 0x000032E8
	internal unsafe static int L_SetPaintContrast(_BITMAPHANDLE* pBitmap, int nValue)
	{
		return LtDisExports.L_SetPaintContrast((void*)pBitmap, nValue);
	}

	// Token: 0x06000200 RID: 512 RVA: 0x00003EFC File Offset: 0x000032FC
	internal unsafe static int L_SetPaintGamma(_BITMAPHANDLE* pBitmap, uint uValue)
	{
		return LtDisExports.L_SetPaintGamma((void*)pBitmap, uValue);
	}

	// Token: 0x06000201 RID: 513 RVA: 0x00003F10 File Offset: 0x00003310
	internal unsafe static int L_SetPaintIntensity(_BITMAPHANDLE* pBitmap, int nValue)
	{
		return LtDisExports.L_SetPaintIntensity((void*)pBitmap, nValue);
	}

	// Token: 0x06000202 RID: 514 RVA: 0x00003F24 File Offset: 0x00003324
	internal unsafe static int L_SetPlaybackIndex(HPLAYBACK__* hPlayback, int nIndex)
	{
		return LtDisExports.L_SetPlaybackIndex((void*)hPlayback, nIndex);
	}

	// Token: 0x06000203 RID: 515 RVA: 0x00003F38 File Offset: 0x00003338
	internal unsafe static int L_UnderlayBitmap(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pUnderlay, uint uFlags)
	{
		return LtDisExports.L_UnderlayBitmap((void*)pBitmapDst, (void*)pUnderlay, uFlags);
	}

	// Token: 0x06000204 RID: 516 RVA: 0x00003F50 File Offset: 0x00003350
	internal unsafe static int L_ValidatePlaybackLines(HPLAYBACK__* hPlayback, int nRow, int nLines)
	{
		return LtDisExports.L_ValidatePlaybackLines((void*)hPlayback, nRow, nLines);
	}

	// Token: 0x06000205 RID: 517 RVA: 0x00003F68 File Offset: 0x00003368
	internal unsafe static int L_WindowLevel(_BITMAPHANDLE* pBitmap, int nLowBit, int nHighBit, tagRGBQUAD* pLUT, uint ulLUTLength, uint uFlags)
	{
		return LtDisExports.L_WindowLevel((void*)pBitmap, nLowBit, nHighBit, (void*)pLUT, ulLUTLength, uFlags);
	}

	// Token: 0x06000206 RID: 518 RVA: 0x00003F84 File Offset: 0x00003384
	internal unsafe static int L_WindowLevelExt(_BITMAPHANDLE* pBitmap, int nLowBit, int nHighBit, tagL_RGBQUAD16* pLUT, uint ulLUTLength, uint uFlags)
	{
		return LtDisExports.L_WindowLevelExt((void*)pBitmap, nLowBit, nHighBit, (void*)pLUT, ulLUTLength, uFlags);
	}

	// Token: 0x06000207 RID: 519 RVA: 0x00003FA0 File Offset: 0x000033A0
	internal unsafe static int L_WindowLevelFillLUT(tagRGBQUAD* pLUT, uint ulLUTLen, uint crStart, uint crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUT((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x06000208 RID: 520 RVA: 0x00003FC8 File Offset: 0x000033C8
	internal unsafe static int L_WindowLevelFillLUT2(tagRGBQUAD* pLUT, uint ulLUTLen, uint crStart, uint crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUT2((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x06000209 RID: 521 RVA: 0x00003FF0 File Offset: 0x000033F0
	internal unsafe static int L_WindowLevelFillLUTExt(tagL_RGBQUAD16* pLUT, uint ulLUTLen, tagL_RGBQUAD16 crStart, tagL_RGBQUAD16 crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUTExt((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x0600020A RID: 522 RVA: 0x00004018 File Offset: 0x00003418
	internal unsafe static int L_GetBitmapClipSegments(_BITMAPHANDLE* pBitmap, int nRow, uint* pSegmentBuffer, uint* puSegmentCount)
	{
		return LtDisExports.L_GetBitmapClipSegments((void*)pBitmap, nRow, pSegmentBuffer, puSegmentCount);
	}

	// Token: 0x0600020B RID: 523 RVA: 0x00004030 File Offset: 0x00003430
	internal unsafe static int L_GetBitmapClipSegmentsMax(_BITMAPHANDLE* pBitmap, uint* puMaxSegments)
	{
		return LtDisExports.L_GetBitmapClipSegmentsMax((void*)pBitmap, puMaxSegments);
	}

	// Token: 0x0600020C RID: 524 RVA: 0x00004044 File Offset: 0x00003444
	internal unsafe static HDC__* L_PrintBitmap(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nX, int nY, int nWidth, int nHeight, int fEndDoc)
	{
		return LtDisExports.L_PrintBitmap((void*)hDC, (void*)pBitmap, nX, nY, nWidth, nHeight, fEndDoc);
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00004060 File Offset: 0x00003460
	internal unsafe static HDC__* L_PrintBitmapFast(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nX, int nY, int nWidth, int nHeight, int fEndDoc)
	{
		return LtDisExports.L_PrintBitmapFast((void*)hDC, (void*)pBitmap, nX, nY, nWidth, nHeight, fEndDoc);
	}

	// Token: 0x0600020E RID: 526 RVA: 0x0000407C File Offset: 0x0000347C
	internal unsafe static int L_ScreenCaptureBitmap(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, tagRECT* pRect)
	{
		return LtDisExports.L_ScreenCaptureBitmap((void*)hDC, (void*)pBitmap, uStructSize, (void*)pRect);
	}

	// Token: 0x0600020F RID: 527 RVA: 0x00004094 File Offset: 0x00003494
	internal unsafe static int L_BitmapHasRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_BitmapHasRgn((void*)pBitmap);
	}

	// Token: 0x06000210 RID: 528 RVA: 0x000040A8 File Offset: 0x000034A8
	internal unsafe static int L_CreateMaskFromBitmapRgn(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pMask, uint uStructSize)
	{
		return LtDisExports.L_CreateMaskFromBitmapRgn((void*)pBitmap, (void*)pMask, uStructSize);
	}

	// Token: 0x06000211 RID: 529 RVA: 0x000040C0 File Offset: 0x000034C0
	internal unsafe static int L_CurveToBezier(_CURVE* pCurve, int* pOutPointCount, tagPOINT* OutPoint)
	{
		return LtDisExports.L_CurveToBezier((void*)pCurve, pOutPointCount, (void*)OutPoint);
	}

	// Token: 0x06000212 RID: 530 RVA: 0x000040D8 File Offset: 0x000034D8
	internal unsafe static int L_FrameBitmapRgn(HDC__* hDC, _BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, uint uType)
	{
		return LtDisExports.L_FrameBitmapRgn((void*)hDC, (void*)pBitmap, (void*)pXForm, uType);
	}

	// Token: 0x06000213 RID: 531 RVA: 0x000040F0 File Offset: 0x000034F0
	internal unsafe static int L_ColorBitmapRgn(HDC__* hDC, _BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, uint crRgnColor)
	{
		return LtDisExports.L_ColorBitmapRgn((void*)hDC, (void*)pBitmap, (void*)pXForm, crRgnColor);
	}

	// Token: 0x06000214 RID: 532 RVA: 0x00004108 File Offset: 0x00003508
	internal unsafe static int L_FreeBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_FreeBitmapRgn((void*)pBitmap);
	}

	// Token: 0x06000215 RID: 533 RVA: 0x0000411C File Offset: 0x0000351C
	internal unsafe static int L_GetBitmapRgnArea(_BITMAPHANDLE* pBitmap, ulong* puArea)
	{
		return LtDisExports.L_GetBitmapRgnArea((void*)pBitmap, puArea);
	}

	// Token: 0x06000216 RID: 534 RVA: 0x00004130 File Offset: 0x00003530
	internal unsafe static int L_GetBitmapRgnBounds(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect)
	{
		return LtDisExports.L_GetBitmapRgnBounds((void*)pBitmap, (void*)pXForm, (void*)pRect);
	}

	// Token: 0x06000217 RID: 535 RVA: 0x00004148 File Offset: 0x00003548
	internal unsafe static int L_GetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__** phRgn)
	{
		return LtDisExports.L_GetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void**)phRgn);
	}

	// Token: 0x06000218 RID: 536 RVA: 0x00004160 File Offset: 0x00003560
	internal unsafe static int L_IsPtInBitmapRgn(_BITMAPHANDLE* pBitmap, int nRow, int nCol)
	{
		return LtDisExports.L_IsPtInBitmapRgn((void*)pBitmap, nRow, nCol);
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00004178 File Offset: 0x00003578
	internal unsafe static int L_OffsetBitmapRgn(_BITMAPHANDLE* pBitmap, int nRowOffset, int nColOffset)
	{
		return LtDisExports.L_OffsetBitmapRgn((void*)pBitmap, nRowOffset, nColOffset);
	}

	// Token: 0x0600021A RID: 538 RVA: 0x00004190 File Offset: 0x00003590
	internal unsafe static int L_PaintRgnDC(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintRgnDC((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x0600021B RID: 539 RVA: 0x000041AC File Offset: 0x000035AC
	internal unsafe static int L_PaintRgnDCBuffer(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintRgnDCBuffer((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x0600021C RID: 540 RVA: 0x000041D0 File Offset: 0x000035D0
	internal unsafe static int L_SetBitmapRgnColor(_BITMAPHANDLE* pBitmap, uint crColor, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColor((void*)pBitmap, crColor, uCombineMode);
	}

	// Token: 0x0600021D RID: 541 RVA: 0x000041E8 File Offset: 0x000035E8
	internal unsafe static int L_SetBitmapRgnColorHSVRange(_BITMAPHANDLE* pBitmap, _HSVREF hsvLower, _HSVREF hsvUpper, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColorHSVRange((void*)pBitmap, (void*)(&hsvLower), (void*)(&hsvUpper), uCombineMode);
	}

	// Token: 0x0600021E RID: 542 RVA: 0x00004200 File Offset: 0x00003600
	internal unsafe static int L_SetBitmapRgnColorRGBRange(_BITMAPHANDLE* pBitmap, uint crLower, uint crUpper, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColorRGBRange((void*)pBitmap, crLower, crUpper, uCombineMode);
	}

	// Token: 0x0600021F RID: 543 RVA: 0x00004218 File Offset: 0x00003618
	internal unsafe static int L_SetBitmapRgnMagicWand(_BITMAPHANDLE* pBitmap, int x, int y, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnMagicWand((void*)pBitmap, x, y, crLowerTolerance, crUpperTolerance, uCombineMode);
	}

	// Token: 0x06000220 RID: 544 RVA: 0x00004234 File Offset: 0x00003634
	internal unsafe static int L_SetBitmapRgnEllipse(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnEllipse((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x06000221 RID: 545 RVA: 0x0000424C File Offset: 0x0000364C
	internal unsafe static int L_SetBitmapRgnFromMask(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _BITMAPHANDLE* pMask, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnFromMask((void*)pBitmap, (void*)pXForm, (void*)pMask, uCombineMode);
	}

	// Token: 0x06000222 RID: 546 RVA: 0x00004264 File Offset: 0x00003664
	internal unsafe static int L_SetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__* hRgn, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void*)hRgn, uCombineMode);
	}

	// Token: 0x06000223 RID: 547 RVA: 0x0000427C File Offset: 0x0000367C
	internal unsafe static int L_SetBitmapRgnPolygon(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagPOINT* pPoints, uint uPoints, uint uFillMode, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnPolygon((void*)pBitmap, (void*)pXForm, (void*)pPoints, uPoints, uFillMode, uCombineMode);
	}

	// Token: 0x06000224 RID: 548 RVA: 0x00004298 File Offset: 0x00003698
	internal unsafe static int L_SetBitmapRgnRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnRect((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x06000225 RID: 549 RVA: 0x000042B0 File Offset: 0x000036B0
	internal unsafe static int L_SetBitmapRgnRoundRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, int nWidthEllipse, int nHeightEllipse, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnRoundRect((void*)pBitmap, (void*)pXForm, (void*)pRect, nWidthEllipse, nHeightEllipse, uCombineMode);
	}

	// Token: 0x06000226 RID: 550 RVA: 0x000042CC File Offset: 0x000036CC
	internal unsafe static int L_SetBitmapRgnCurve(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _CURVE* pCurve, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnCurve((void*)pBitmap, (void*)pXForm, (void*)pCurve, uCombineMode);
	}

	// Token: 0x06000227 RID: 551 RVA: 0x000042E4 File Offset: 0x000036E4
	internal unsafe static int L_GetBitmapRgnData(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, int nDataSize, void* pData)
	{
		return LtDisExports.L_GetBitmapRgnData((void*)pBitmap, (void*)pXForm, nDataSize, pData);
	}

	// Token: 0x06000228 RID: 552 RVA: 0x000042FC File Offset: 0x000036FC
	internal unsafe static int L_SetBitmapRgnData(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, int nDataSize, void* pData, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnData((void*)pBitmap, (void*)pXForm, nDataSize, pData, uCombineMode);
	}

	// Token: 0x06000229 RID: 553 RVA: 0x00004314 File Offset: 0x00003714
	internal unsafe static int L_SetBitmapRgnClip(_BITMAPHANDLE* pBitmap, int bClip)
	{
		return LtDisExports.L_SetBitmapRgnClip((void*)pBitmap, bClip);
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00004328 File Offset: 0x00003728
	internal unsafe static int L_GetBitmapRgnClip(_BITMAPHANDLE* pBitmap, int* pbClip)
	{
		return LtDisExports.L_GetBitmapRgnClip((void*)pBitmap, pbClip);
	}

	// Token: 0x0600022B RID: 555 RVA: 0x0000433C File Offset: 0x0000373C
	internal unsafe static int L_GetBitmapRgnBoundsClip(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect)
	{
		return LtDisExports.L_GetBitmapRgnBoundsClip((void*)pBitmap, (void*)pXForm, (void*)pRect);
	}

	// Token: 0x0600022C RID: 556 RVA: 0x00004354 File Offset: 0x00003754
	internal unsafe static int L_ConvertFromWMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromWMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x0600022D RID: 557 RVA: 0x0000436C File Offset: 0x0000376C
	internal unsafe static int L_ConvertFromWMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ConvertFromWMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x0600022E RID: 558 RVA: 0x00004388 File Offset: 0x00003788
	internal unsafe static int L_ChangeFromWMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromWMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x0600022F RID: 559 RVA: 0x000043A0 File Offset: 0x000037A0
	internal unsafe static int L_ChangeFromWMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ChangeFromWMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000230 RID: 560 RVA: 0x000043BC File Offset: 0x000037BC
	internal unsafe static HMETAFILE__* L_ConvertToWMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToWMF((void*)pBitmap);
	}

	// Token: 0x06000231 RID: 561 RVA: 0x000043D0 File Offset: 0x000037D0
	internal unsafe static HMETAFILE__* L_ChangeToWMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToWMF((void*)pBitmap);
	}

	// Token: 0x06000232 RID: 562 RVA: 0x000043E4 File Offset: 0x000037E4
	internal unsafe static int L_ConvertFromEMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromEMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x06000233 RID: 563 RVA: 0x000043FC File Offset: 0x000037FC
	internal unsafe static int L_ConvertFromEMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ConvertFromEMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000234 RID: 564 RVA: 0x00004418 File Offset: 0x00003818
	internal unsafe static int L_ChangeFromEMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromEMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x06000235 RID: 565 RVA: 0x00004430 File Offset: 0x00003830
	internal unsafe static int L_ChangeFromEMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ChangeFromEMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000236 RID: 566 RVA: 0x0000444C File Offset: 0x0000384C
	internal unsafe static HENHMETAFILE__* L_ConvertToEMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToEMF((void*)pBitmap);
	}

	// Token: 0x06000237 RID: 567 RVA: 0x00004460 File Offset: 0x00003860
	internal unsafe static HENHMETAFILE__* L_ChangeToEMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToEMF((void*)pBitmap);
	}

	// Token: 0x06000238 RID: 568 RVA: 0x00004474 File Offset: 0x00003874
	internal unsafe static int L_PaintDCOverlay(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nIndex, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDCOverlay((void*)hDC, (void*)pBitmap, nIndex, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x06000239 RID: 569 RVA: 0x00004494 File Offset: 0x00003894
	internal unsafe static int L_SetBitmapRgnBorder(_BITMAPHANDLE* pBitmap, int x, int y, uint crBorderColor, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnBorder((void*)pBitmap, x, y, crBorderColor, crLowerTolerance, crUpperTolerance, uCombineMode);
	}

	// Token: 0x0600023A RID: 570 RVA: 0x000044B0 File Offset: 0x000038B0
	internal unsafe static int L_CalculatePaintModeRectangle(uint uSrcWidth, uint uSrcHeight, tagRECT* prcDestRect, uint uSizeMode, uint uHorzAlignMode, uint uVertAlignMode)
	{
		return LtDisExports.L_CalculatePaintModeRectangle(uSrcWidth, uSrcHeight, (void*)prcDestRect, uSizeMode, uHorzAlignMode, uVertAlignMode);
	}

	// Token: 0x0600023B RID: 571 RVA: 0x000044CC File Offset: 0x000038CC
	internal unsafe static int L_PaintDCCMYKArray(HDC__* hDC, _BITMAPHANDLE** ppBitmapArray, uint uBitmapArrayCount, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, void* hClrHandle)
	{
		return LtDisExports.L_PaintDCCMYKArray((void*)hDC, (void**)ppBitmapArray, uBitmapArrayCount, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, hClrHandle);
	}

	// Token: 0x0600023C RID: 572 RVA: 0x000044EC File Offset: 0x000038EC
	internal unsafe static int L_DoubleBufferEnable(void* hDoubleBufferHandle, int bEnable)
	{
		return LtDisExports.L_DoubleBufferEnable(hDoubleBufferHandle, bEnable);
	}

	// Token: 0x0600023D RID: 573 RVA: 0x00004500 File Offset: 0x00003900
	internal unsafe static int L_DoubleBufferCreateHandle(void** phDoubleBufferHandle)
	{
		return LtDisExports.L_DoubleBufferCreateHandle(phDoubleBufferHandle);
	}

	// Token: 0x0600023E RID: 574 RVA: 0x00004514 File Offset: 0x00003914
	internal unsafe static int L_DoubleBufferDestroyHandle(void* hDoubleBufferHandle)
	{
		return LtDisExports.L_DoubleBufferDestroyHandle(hDoubleBufferHandle);
	}

	// Token: 0x0600023F RID: 575 RVA: 0x00004528 File Offset: 0x00003928
	internal unsafe static HDC__* L_DoubleBufferBegin(void* hDoubleBufferHandle, HDC__* hDC, int cx, int cy)
	{
		return LtDisExports.L_DoubleBufferBegin(hDoubleBufferHandle, (void*)hDC, cx, cy);
	}

	// Token: 0x06000240 RID: 576 RVA: 0x00004540 File Offset: 0x00003940
	internal unsafe static int L_DoubleBufferEnd(void* hDoubleBufferHandle, HDC__* hDC)
	{
		return LtDisExports.L_DoubleBufferEnd(hDoubleBufferHandle, (void*)hDC);
	}

	// Token: 0x06000241 RID: 577 RVA: 0x00004554 File Offset: 0x00003954
	internal unsafe static int L_StartMagGlass(HWND__* hWnd, _BITMAPHANDLE* pBitmap, tagRECT* prcDst, _MAGGLASSOPTIONS* pMagGlassOptions, method pfnCallback, void* pUserData)
	{
		return LtDisExports.L_StartMagGlass((void*)hWnd, (void*)pBitmap, (void*)prcDst, (void*)pMagGlassOptions, pfnCallback, pUserData);
	}

	// Token: 0x06000242 RID: 578 RVA: 0x00004570 File Offset: 0x00003970
	internal unsafe static int L_StopMagGlass(HWND__* hWnd)
	{
		return LtDisExports.L_StopMagGlass((void*)hWnd);
	}

	// Token: 0x06000243 RID: 579 RVA: 0x00004584 File Offset: 0x00003984
	internal unsafe static int L_UpdateMagGlassRect(HWND__* hWnd, tagRECT* prcDst)
	{
		return LtDisExports.L_UpdateMagGlassRect((void*)hWnd, (void*)prcDst);
	}

	// Token: 0x06000244 RID: 580 RVA: 0x00004598 File Offset: 0x00003998
	internal unsafe static int L_UpdateMagGlassPaintFlags(HWND__* hWnd, uint uPaintFlags)
	{
		return LtDisExports.L_UpdateMagGlassPaintFlags((void*)hWnd, uPaintFlags);
	}

	// Token: 0x06000245 RID: 581 RVA: 0x000045AC File Offset: 0x000039AC
	internal unsafe static int L_UpdateMagGlass(HWND__* hWnd, uint* pColor, byte* pMaskPlane, int nMaskPlaneStart, int nMaskPlaneEnd, int bUpdateBitmap)
	{
		return LtDisExports.L_UpdateMagGlass((void*)hWnd, pColor, pMaskPlane, nMaskPlaneStart, nMaskPlaneEnd, bUpdateBitmap);
	}

	// Token: 0x06000246 RID: 582 RVA: 0x000045C8 File Offset: 0x000039C8
	internal unsafe static int L_UpdateMagGlassBitmap(HWND__* hWnd, _BITMAPHANDLE* pBitmap, int bUpdateBitmap)
	{
		return LtDisExports.L_UpdateMagGlassBitmap((void*)hWnd, (void*)pBitmap, bUpdateBitmap);
	}

	// Token: 0x06000247 RID: 583 RVA: 0x000045E0 File Offset: 0x000039E0
	internal unsafe static int L_WindowHasMagGlass(HWND__* hWnd)
	{
		return LtDisExports.L_WindowHasMagGlass((void*)hWnd);
	}

	// Token: 0x06000248 RID: 584 RVA: 0x000045F4 File Offset: 0x000039F4
	internal unsafe static int L_SetMagGlassOwnerDrawCallback(HWND__* hWnd, method pfnCallback, void* pUserData)
	{
		return LtDisExports.L_SetMagGlassOwnerDrawCallback((void*)hWnd, pfnCallback, pUserData);
	}

	// Token: 0x06000249 RID: 585 RVA: 0x0000460C File Offset: 0x00003A0C
	internal unsafe static int L_SetMagGlassPaintOptions(HWND__* hWnd, _MAGGLASSPAINTOPTIONS* pMagGlassPaintOptions)
	{
		return LtDisExports.L_SetMagGlassPaintOptions((void*)hWnd, (void*)pMagGlassPaintOptions);
	}

	// Token: 0x0600024A RID: 586 RVA: 0x00004620 File Offset: 0x00003A20
	internal unsafe static int L_ShowMagGlass(HWND__* hWnd, int bShowMagGlass)
	{
		return LtDisExports.L_ShowMagGlass((void*)hWnd, bShowMagGlass);
	}

	// Token: 0x0600024B RID: 587 RVA: 0x00004634 File Offset: 0x00003A34
	internal unsafe static int L_SetMagGlassPos(HWND__* hWnd, int xPos, int yPos)
	{
		return LtDisExports.L_SetMagGlassPos((void*)hWnd, xPos, yPos);
	}

	// Token: 0x0600024C RID: 588 RVA: 0x0000464C File Offset: 0x00003A4C
	internal unsafe static int L_UpdateMagGlassShape(HWND__* hWnd, uint uMagGlassShape, HRGN__* hMagGlassRgn)
	{
		return LtDisExports.L_UpdateMagGlassShape((void*)hWnd, uMagGlassShape, (void*)hMagGlassRgn);
	}

	// Token: 0x0600024D RID: 589 RVA: 0x00004664 File Offset: 0x00003A64
	internal unsafe static int L_CreateGdiPlusPaintCallbacks(_GDIPLUSPAINTCALLBACKOPTIONS* pOptions, _BITMAPHANDLE* pBitmap, _PAINTCALLBACKDATA* pPaintCallbacks)
	{
		return LtDisExports.L_CreateGdiPlusPaintCallbacks(pOptions, pBitmap, pPaintCallbacks);
	}

	// Token: 0x0600024E RID: 590 RVA: 0x0000467C File Offset: 0x00003A7C
	internal unsafe static int L_FreeGdiPlusPaintCallbacks(_PAINTCALLBACKDATA* pPaintCallbacks)
	{
		return LtDisExports.L_FreeGdiPlusPaintCallbacks(pPaintCallbacks);
	}

	// Token: 0x0600024F RID: 591 RVA: 0x00004690 File Offset: 0x00003A90
	internal unsafe static int L_ImageProcessInit(_BITMAPHANDLE* pBitmap, _IMAGEPROCESSDATA** pData, uint uFlags)
	{
		return LtImgUtlExports.L_ImageProcessInit((void*)pBitmap, (void**)pData, uFlags);
	}

	// Token: 0x06000250 RID: 592 RVA: 0x000046A8 File Offset: 0x00003AA8
	internal unsafe static void L_ImageProcessSetOutputBits(_IMAGEPROCESSDATA* pProcData, int nNewLowBit, int nNewHighBit)
	{
		LtImgUtlExports.L_ImageProcessSetOutputBits((void*)pProcData, nNewLowBit, nNewHighBit);
	}

	// Token: 0x06000251 RID: 593 RVA: 0x000046C0 File Offset: 0x00003AC0
	internal unsafe static int L_ImageProcessInitStatus(_IMAGEPROCESSDATA* pProcData)
	{
		return LtImgUtlExports.L_ImageProcessInitStatus((void*)pProcData);
	}

	// Token: 0x06000252 RID: 594 RVA: 0x000046D4 File Offset: 0x00003AD4
	internal unsafe static int L_IntContourFilterBitmap(_BITMAPHANDLE* pBitmap, short nThreshold, short nDeltaDirection, short nMaximumError, int nOption, uint uFlags)
	{
		return LtImgUtlExports.L_IntContourFilterBitmap((void*)pBitmap, nThreshold, nDeltaDirection, nMaximumError, nOption, uFlags);
	}

	// Token: 0x06000253 RID: 595 RVA: 0x000046F0 File Offset: 0x00003AF0
	internal unsafe static int L_ImageProcessInitStatusExt(_IMAGEPROCESSDATA* pProcData, int nStart, int nStop)
	{
		return LtImgUtlExports.L_ImageProcessInitStatusExt((void*)pProcData, nStart, nStop);
	}

	// Token: 0x06000254 RID: 596 RVA: 0x00004708 File Offset: 0x00003B08
	internal unsafe static int L_ImageProcessInitStatusRgn(_IMAGEPROCESSDATA* pProcData)
	{
		return LtImgUtlExports.L_ImageProcessInitStatusRgn((void*)pProcData);
	}

	// Token: 0x06000255 RID: 597 RVA: 0x0000471C File Offset: 0x00003B1C
	internal unsafe static int L_ImageProcessInitStatusRgnExt(_IMAGEPROCESSDATA* pProcData, int nStart, int nStop)
	{
		return LtImgUtlExports.L_ImageProcessInitStatusRgnExt((void*)pProcData, nStart, nStop);
	}

	// Token: 0x06000256 RID: 598 RVA: 0x00004734 File Offset: 0x00003B34
	internal unsafe static int L_ImageProcessInitStatusRct(_IMAGEPROCESSDATA* pProcData, tagRECT* pRct)
	{
		return LtImgUtlExports.L_ImageProcessInitStatusRct((void*)pProcData, (void*)pRct);
	}

	// Token: 0x06000257 RID: 599 RVA: 0x00004748 File Offset: 0x00003B48
	internal unsafe static int L_ImageProcessInitStatusRctExt(_IMAGEPROCESSDATA* pProcData, int nStart, int nStop, tagRECT* pRct)
	{
		return LtImgUtlExports.L_ImageProcessInitStatusRctExt((void*)pProcData, nStart, nStop, (void*)pRct);
	}

	// Token: 0x06000258 RID: 600 RVA: 0x00004760 File Offset: 0x00003B60
	internal unsafe static int L_ImageProcessGet(_IMAGEPROCESSDATA* pProcData, byte* pScan, uint uRow, uint* pScanData, uint* puScanDataCount)
	{
		return LtImgUtlExports.L_ImageProcessGet((void*)pProcData, pScan, uRow, pScanData, puScanDataCount);
	}

	// Token: 0x06000259 RID: 601 RVA: 0x00004778 File Offset: 0x00003B78
	internal unsafe static int L_ImageProcessPutReal(_IMAGEPROCESSDATA* pProcData, byte* pScan, uint uRow, uint* pScanData, uint uScanDataCount, int bInc)
	{
		return LtImgUtlExports.L_ImageProcessPutReal((void*)pProcData, pScan, uRow, pScanData, uScanDataCount, bInc);
	}

	// Token: 0x0600025A RID: 602 RVA: 0x00004794 File Offset: 0x00003B94
	internal unsafe static int L_ImageProcessPut(_IMAGEPROCESSDATA* pProcData, byte* pScan, uint uRow, uint* pScanData, uint uScanDataCount)
	{
		return LtImgUtlExports.L_ImageProcessPut((void*)pProcData, pScan, uRow, pScanData, uScanDataCount);
	}

	// Token: 0x0600025B RID: 603 RVA: 0x000047AC File Offset: 0x00003BAC
	internal unsafe static int L_ImageProcessPutNoInc(_IMAGEPROCESSDATA* pProcData, byte* pScan, uint uRow, uint* pScanData, uint uScanDataCount)
	{
		return LtImgUtlExports.L_ImageProcessPutNoInc((void*)pProcData, pScan, uRow, pScanData, uScanDataCount);
	}

	// Token: 0x0600025C RID: 604 RVA: 0x000047C4 File Offset: 0x00003BC4
	internal unsafe static int L_ImageProcessGetClipRect(_IMAGEPROCESSDATA* pProcData, tagRECT* pRect)
	{
		return LtImgUtlExports.L_ImageProcessGetClipRect((void*)pProcData, (void*)pRect);
	}

	// Token: 0x0600025D RID: 605 RVA: 0x000047D8 File Offset: 0x00003BD8
	internal unsafe static int L_ImageProcessNumComponents(_IMAGEPROCESSDATA* pProcData)
	{
		return LtImgUtlExports.L_ImageProcessNumComponents((void*)pProcData);
	}

	// Token: 0x0600025E RID: 606 RVA: 0x000047EC File Offset: 0x00003BEC
	internal unsafe static int L_ImageProcessBitsPerComponent(_IMAGEPROCESSDATA* pProcData)
	{
		return LtImgUtlExports.L_ImageProcessBitsPerComponent((void*)pProcData);
	}

	// Token: 0x0600025F RID: 607 RVA: 0x00004800 File Offset: 0x00003C00
	internal unsafe static uint L_ImageProcessGetScanSize(_IMAGEPROCESSDATA* pProcData)
	{
		return LtImgUtlExports.L_ImageProcessGetScanSize((void*)pProcData);
	}

	// Token: 0x06000260 RID: 608 RVA: 0x00004814 File Offset: 0x00003C14
	internal unsafe static byte* L_ImageProcessAllocScan(_IMAGEPROCESSDATA* pProcData)
	{
		return LtImgUtlExports.L_ImageProcessAllocScan((void*)pProcData);
	}

	// Token: 0x06000261 RID: 609 RVA: 0x00004828 File Offset: 0x00003C28
	internal unsafe static int L_ImageProcessTerm(_IMAGEPROCESSDATA* pProcData)
	{
		return LtImgUtlExports.L_ImageProcessTerm((void*)pProcData);
	}

	// Token: 0x06000262 RID: 610 RVA: 0x0000483C File Offset: 0x00003C3C
	internal unsafe static uint* L_ImageProcessAllocClipScanData(_IMAGEPROCESSDATA* pProcData)
	{
		return LtImgUtlExports.L_ImageProcessAllocClipScanData((void*)pProcData);
	}

	// Token: 0x06000263 RID: 611 RVA: 0x00004850 File Offset: 0x00003C50
	internal unsafe static int L_ImageProcessUpdateStatus(_IMAGEPROCESSDATA* pProcData)
	{
		return LtImgUtlExports.L_ImageProcessUpdateStatus((void*)pProcData);
	}

	// Token: 0x06000264 RID: 612 RVA: 0x00004864 File Offset: 0x00003C64
	internal unsafe static int L_ImageProcessGet8Gray(_IMAGEPROCESSDATA* pProcData, byte* pScan, uint uRow, uint* pScanData, uint* puScanDataCount)
	{
		return LtImgUtlExports.L_ImageProcessGet8Gray((void*)pProcData, pScan, uRow, pScanData, puScanDataCount);
	}

	// Token: 0x06000265 RID: 613 RVA: 0x0000487C File Offset: 0x00003C7C
	internal unsafe static int L_ImageProcessPut8Gray(_IMAGEPROCESSDATA* pProcData, byte* pScan, uint uRow, uint* pScanData, uint uScanDataCount)
	{
		return LtImgUtlExports.L_ImageProcessPut8Gray((void*)pProcData, pScan, uRow, pScanData, uScanDataCount);
	}

	// Token: 0x06000266 RID: 614 RVA: 0x00004894 File Offset: 0x00003C94
	internal static int L_NoProcessingNeeded()
	{
		return LtImgUtlExports.L_NoProcessingNeeded();
	}

	// Token: 0x06000267 RID: 615 RVA: 0x000048A8 File Offset: 0x00003CA8
	internal unsafe static int L_InitStatus(_STATUSDATA* pStatusData)
	{
		return LtImgUtlExports.L_InitStatus((void*)pStatusData);
	}

	// Token: 0x06000268 RID: 616 RVA: 0x000048BC File Offset: 0x00003CBC
	internal unsafe static int L_InitStatusStep(_STATUSDATA* pStatusData, int nStep)
	{
		return LtImgUtlExports.L_InitStatusStep((void*)pStatusData, nStep);
	}

	// Token: 0x06000269 RID: 617 RVA: 0x000048D0 File Offset: 0x00003CD0
	internal unsafe static int L_UpdateStatus(_STATUSDATA* pStatusData, int nNewPercent)
	{
		return LtImgUtlExports.L_UpdateStatus((void*)pStatusData, nNewPercent);
	}

	// Token: 0x0600026A RID: 618 RVA: 0x000048E4 File Offset: 0x00003CE4
	internal unsafe static int GetMin8(uint* uHist)
	{
		return LtImgUtlExports.GetMin8(uHist);
	}

	// Token: 0x0600026B RID: 619 RVA: 0x000048F8 File Offset: 0x00003CF8
	internal unsafe static int GetMinFast8(uint* uHist, int nMin, int nNewMin, int bMin)
	{
		return LtImgUtlExports.GetMinFast8(uHist, nMin, nNewMin, bMin);
	}

	// Token: 0x0600026C RID: 620 RVA: 0x00004910 File Offset: 0x00003D10
	internal unsafe static void GetMin16(uint** uHist, int* nMinLow, int* nMinHigh)
	{
		LtImgUtlExports.GetMin16(uHist, nMinLow, nMinHigh);
	}

	// Token: 0x0600026D RID: 621 RVA: 0x00004928 File Offset: 0x00003D28
	internal unsafe static void GetMinFast16(uint** uHist, int nNewMinHi, int* nMinHigh, int* nMinLow, int bMin)
	{
		LtImgUtlExports.GetMinFast16(uHist, nNewMinHi, nMinHigh, nMinLow, bMin);
	}

	// Token: 0x0600026E RID: 622 RVA: 0x00004940 File Offset: 0x00003D40
	internal unsafe static int GetMax8(uint* uHist)
	{
		return LtImgUtlExports.GetMax8(uHist);
	}

	// Token: 0x0600026F RID: 623 RVA: 0x00004954 File Offset: 0x00003D54
	internal unsafe static int GetMaxFast8(uint* uHist, int nMax)
	{
		return LtImgUtlExports.GetMaxFast8(uHist, nMax);
	}

	// Token: 0x06000270 RID: 624 RVA: 0x00004968 File Offset: 0x00003D68
	internal unsafe static void GetMax16(uint** uHist, int* nMaxLow, int* nMaxHigh)
	{
		LtImgUtlExports.GetMax16(uHist, nMaxLow, nMaxHigh);
	}

	// Token: 0x06000271 RID: 625 RVA: 0x00004980 File Offset: 0x00003D80
	internal unsafe static void GetMaxFast16(uint** uHist, int nNewMaxHi, int* nMaxHigh, int* nMaxLow, int bMax)
	{
		LtImgUtlExports.GetMaxFast16(uHist, nNewMaxHi, nMaxHigh, nMaxLow, bMax);
	}

	// Token: 0x06000272 RID: 626 RVA: 0x00004998 File Offset: 0x00003D98
	internal unsafe static void Dry_AsendScans(byte** pReadScan, byte** pAsendScan, int uAmplitude, int nScan3)
	{
		LtImgUtlExports.Dry_AsendScans(pReadScan, pAsendScan, uAmplitude, nScan3);
	}

	// Token: 0x06000273 RID: 627 RVA: 0x000049B0 File Offset: 0x00003DB0
	internal unsafe static int L_IntAverageFilterBitmap(_BITMAPHANDLE* pBitmap, uint uDim)
	{
		return LtImgUtlExports.L_IntAverageFilterBitmap((void*)pBitmap, uDim);
	}

	// Token: 0x06000274 RID: 628 RVA: 0x000049C4 File Offset: 0x00003DC4
	internal unsafe static int L_IntColorSeparateBitmap(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE** ppBitmap, uint uStructSize, uint ulFlags)
	{
		return LtImgUtlExports.L_IntColorSeparateBitmap((void*)pBitmap, (void**)ppBitmap, uStructSize, ulFlags);
	}

	// Token: 0x06000275 RID: 629 RVA: 0x000049DC File Offset: 0x00003DDC
	internal unsafe static int L_IntGetMinMaxVal(_BITMAPHANDLE* pBitmap, int* pMinVal, int* pMaxVal)
	{
		return LtImgUtlExports.L_IntGetMinMaxVal((void*)pBitmap, pMinVal, pMaxVal);
	}

	// Token: 0x06000276 RID: 630 RVA: 0x000049F4 File Offset: 0x00003DF4
	internal unsafe static void AsendScans(byte** pReadScan, byte** pAsendScan, int uAmplitude, int nScan3)
	{
		LtImgUtlExports.AsendScans(pReadScan, pAsendScan, uAmplitude, nScan3);
	}

	// Token: 0x06000277 RID: 631 RVA: 0x00004A0C File Offset: 0x00003E0C
	internal unsafe static int L_IntChangeBitmapIntensity(_BITMAPHANDLE* pBitmap, int nBright)
	{
		return LtImgUtlExports.L_IntChangeBitmapIntensity((void*)pBitmap, nBright);
	}

	// Token: 0x06000278 RID: 632 RVA: 0x00004A20 File Offset: 0x00003E20
	internal unsafe static void GetFillColor(byte* pColor, uint crFill, int nBitsPerCmp, int nMaxCmp)
	{
		LtImgUtlExports.GetFillColor(pColor, crFill, nBitsPerCmp, nMaxCmp);
	}

	// Token: 0x06000279 RID: 633 RVA: 0x00004A38 File Offset: 0x00003E38
	internal unsafe static int L_IntInvertBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtImgUtlExports.L_IntInvertBitmap((void*)pBitmap);
	}

	// Token: 0x0600027A RID: 634 RVA: 0x00004A4C File Offset: 0x00003E4C
	internal unsafe static int L_IntGetBitmapHistogram(_BITMAPHANDLE* pBitmap, ulong* pHisto, uint uHistoLen, uint uChannel, int nStatusStart, int nStatusEnd)
	{
		return LtImgUtlExports.L_IntGetBitmapHistogram((void*)pBitmap, pHisto, uHistoLen, uChannel, nStatusStart, nStatusEnd);
	}

	// Token: 0x0600027B RID: 635 RVA: 0x00004A68 File Offset: 0x00003E68
	internal unsafe static int LUTBitmapHistogram(_BITMAPHANDLE* pBitmap, ulong* pHist, uint uSize, uint* puNewSize, uint uChannel)
	{
		return LtImgUtlExports.LUTBitmapHistogram((void*)pBitmap, pHist, uSize, puNewSize, uChannel);
	}

	// Token: 0x0600027C RID: 636 RVA: 0x00004A80 File Offset: 0x00003E80
	internal unsafe static void InitAlisMask(_ALISDATA** pAlisMask)
	{
		LtImgUtlExports.InitAlisMask((void**)pAlisMask);
	}

	// Token: 0x0600027D RID: 637 RVA: 0x00004A94 File Offset: 0x00003E94
	internal unsafe static int L_IntAddBitmapNoise(_BITMAPHANDLE* pBitmap, uint uRange, uint uChannel)
	{
		return LtImgUtlExports.L_IntAddBitmapNoise((void*)pBitmap, uRange, uChannel);
	}

	// Token: 0x0600027E RID: 638 RVA: 0x00004AAC File Offset: 0x00003EAC
	internal unsafe static int L_IntGaussianFilterBitmap(_BITMAPHANDLE* pBitmap, int nRadius)
	{
		return LtImgUtlExports.L_IntGaussianFilterBitmap((void*)pBitmap, nRadius);
	}

	// Token: 0x0600027F RID: 639 RVA: 0x00004AC0 File Offset: 0x00003EC0
	internal unsafe static void GetHistogram8(byte** paComponent, int nPixelPos, uint* uHist, int nPreDim, int nPostDim, uint uDim, uint uDim2, int nWidth, int nCmp, int nMaxCmp)
	{
		LtImgUtlExports.GetHistogram8(paComponent, nPixelPos, uHist, nPreDim, nPostDim, uDim, uDim2, nWidth, nCmp, nMaxCmp);
	}

	// Token: 0x06000280 RID: 640 RVA: 0x00004AE4 File Offset: 0x00003EE4
	internal unsafe static void GetHistoGray16(byte** paComponent, int nPixelPos, uint** histogray, int nPreDim, int nPostDim, int uDim, int uDim2, int nWidth, int nCmp, int nMaxCmp)
	{
		LtImgUtlExports.GetHistoGray16(paComponent, nPixelPos, histogray, nPreDim, nPostDim, uDim, uDim2, nWidth, nCmp, nMaxCmp);
	}

	// Token: 0x06000281 RID: 641 RVA: 0x00004B08 File Offset: 0x00003F08
	internal unsafe static int L_IntCombineBitmap(_BITMAPHANDLE* pBitmapDst, int nXDst, int nYDst, int nWidth, int nHeight, _BITMAPHANDLE* pBitmapSrc, int nXSrc, int nYSrc, uint uFlag)
	{
		return LtImgUtlExports.L_IntCombineBitmap((void*)pBitmapDst, nXDst, nYDst, nWidth, nHeight, (void*)pBitmapSrc, nXSrc, nYSrc, uFlag);
	}

	// Token: 0x06000282 RID: 642 RVA: 0x00004B28 File Offset: 0x00003F28
	internal unsafe static void GetRowRad(double* pRowRad, double* pWavHorz, int nWidth, int uAmplt)
	{
		LtImgUtlExports.GetRowRad(pRowRad, pWavHorz, nWidth, uAmplt);
	}

	// Token: 0x06000283 RID: 643 RVA: 0x00004B40 File Offset: 0x00003F40
	internal unsafe static int L_FreeHandLightBitmap(_BITMAPHANDLE* pBitmap, _LIGHTPARAMS* pLightParams)
	{
		return LtImgUtlExports.L_FreeHandLightBitmap((void*)pBitmap, (void*)pLightParams);
	}

	// Token: 0x06000284 RID: 644 RVA: 0x00004B54 File Offset: 0x00003F54
	internal unsafe static int L_TrigLightBitmap(_BITMAPHANDLE* pBitmap, _LIGHTPARAMS* pLightParams)
	{
		return LtImgUtlExports.L_TrigLightBitmap((void*)pBitmap, (void*)pLightParams);
	}

	// Token: 0x06000285 RID: 645 RVA: 0x00004B68 File Offset: 0x00003F68
	internal unsafe static int L_LinearLightBitmap(_BITMAPHANDLE* pBitmap, _LIGHTPARAMS* pLightParams)
	{
		return LtImgUtlExports.L_LinearLightBitmap((void*)pBitmap, (void*)pLightParams);
	}

	// Token: 0x06000286 RID: 646 RVA: 0x00004B7C File Offset: 0x00003F7C
	internal unsafe static int CreateMask(ushort* pGusMask, double dSigma)
	{
		return LtImgUtlExports.CreateMask(pGusMask, dSigma);
	}

	// Token: 0x06000287 RID: 647 RVA: 0x00004B90 File Offset: 0x00003F90
	internal unsafe static void RGB_YUV(byte* pRGB_Buff, short* pYUV_Buff, int nWidth)
	{
		LtImgUtlExports.RGB_YUV(pRGB_Buff, pYUV_Buff, nWidth);
	}

	// Token: 0x06000288 RID: 648 RVA: 0x00004BA8 File Offset: 0x00003FA8
	internal unsafe static void YUV_RGB(byte* pRGB_Buff, short* pYUV_Buff, int nWidth)
	{
		LtImgUtlExports.YUV_RGB(pRGB_Buff, pYUV_Buff, nWidth);
	}

	// Token: 0x06000289 RID: 649 RVA: 0x00004BC0 File Offset: 0x00003FC0
	internal unsafe static int SBK_IncStatus(void* pProcData, int nInc)
	{
		return LtImgUtlExports.SBK_IncStatus(pProcData, nInc);
	}

	// Token: 0x0600028A RID: 650 RVA: 0x00004BD4 File Offset: 0x00003FD4
	internal unsafe static int L_IntMaxFilterBitmap(_BITMAPHANDLE* pBitmap, uint uDim)
	{
		return LtImgUtlExports.L_IntMaxFilterBitmap((void*)pBitmap, uDim);
	}

	// Token: 0x0600028B RID: 651 RVA: 0x00004BE8 File Offset: 0x00003FE8
	internal unsafe static int L_IntMinFilterBitmap(_BITMAPHANDLE* pBitmap, uint uDim)
	{
		return LtImgUtlExports.L_IntMinFilterBitmap((void*)pBitmap, uDim);
	}

	// Token: 0x0600028C RID: 652 RVA: 0x00004BFC File Offset: 0x00003FFC
	internal unsafe static int GetLine(void* pProcData, byte* pInScan, int Width, int y, int nMaxCmp, int nBitsPerCmp)
	{
		return LtImgUtlExports.GetLine(pProcData, pInScan, Width, y, nMaxCmp, nBitsPerCmp);
	}

	// Token: 0x0600028D RID: 653 RVA: 0x00004C18 File Offset: 0x00004018
	internal unsafe static int L_IntIntensityDetectBitmap(_BITMAPHANDLE* pBitmap, ulong uLow, ulong uHigh, uint crInColor, uint crOutColor, uint uChannel)
	{
		return LtImgUtlExports.L_IntIntensityDetectBitmap((void*)pBitmap, uLow, uHigh, crInColor, crOutColor, uChannel);
	}

	// Token: 0x0600028E RID: 654 RVA: 0x00004C34 File Offset: 0x00004034
	internal unsafe static int L_IntColorLevelBitmap(_BITMAPHANDLE* pBitmap, _LVLCLR* pLvlClr, uint uFlags)
	{
		return LtImgUtlExports.L_IntColorLevelBitmap((void*)pBitmap, (void*)pLvlClr, uFlags);
	}

	// Token: 0x0600028F RID: 655 RVA: 0x00004C4C File Offset: 0x0000404C
	internal unsafe static int L_IntEdgeDetectEffectBitmap(_BITMAPHANDLE* pBitmap, uint uLevel, uint uThreshold, uint uFlags)
	{
		return LtImgUtlExports.L_IntEdgeDetectEffectBitmap((void*)pBitmap, uLevel, uThreshold, uFlags);
	}

	// Token: 0x06000290 RID: 656 RVA: 0x00004C64 File Offset: 0x00004064
	internal unsafe static int AutoColorLevelBitmap(_BITMAPHANDLE* pBitmap, _LVLCLR* pLvlClr, uint uBlackClip, uint uWhiteClip, uint uFlag, int nStatusStart, int nStatusEnd)
	{
		return LtImgUtlExports.AutoColorLevelBitmap((void*)pBitmap, (void*)pLvlClr, uBlackClip, uWhiteClip, uFlag, nStatusStart, nStatusEnd);
	}

	// Token: 0x06000291 RID: 657 RVA: 0x00004C80 File Offset: 0x00004080
	internal unsafe static int L_Internal_SkeletonBitmap(_BITMAPHANDLE* pBitmap, uint uThreshold)
	{
		return LtImgUtlExports.L_Internal_SkeletonBitmap((void*)pBitmap, uThreshold);
	}

	// Token: 0x06000292 RID: 658 RVA: 0x00004C94 File Offset: 0x00004094
	internal unsafe static int L_IntHolesRemovalBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtImgUtlExports.L_IntHolesRemovalBitmapRgn((void*)pBitmap);
	}

	// Token: 0x06000293 RID: 659 RVA: 0x00004CA8 File Offset: 0x000040A8
	internal unsafe static int L_IntLightControlBitmap(_BITMAPHANDLE* pBitmap, uint* puLowerAvr, uint* puAvrage, uint* puUpperAvr, uint uFlag)
	{
		return LtImgUtlExports.L_IntLightControlBitmap((void*)pBitmap, puLowerAvr, puAvrage, puUpperAvr, uFlag);
	}

	// Token: 0x06000294 RID: 660 RVA: 0x00004CC0 File Offset: 0x000040C0
	internal unsafe static int L_IntGrayScaleBitmapExt(_BITMAPHANDLE* pBitmap, int nRedFact, int nGreenFact, int nBlueFact)
	{
		return LtImgUtlExports.L_IntGrayScaleBitmapExt((void*)pBitmap, nRedFact, nGreenFact, nBlueFact);
	}

	// Token: 0x06000295 RID: 661 RVA: 0x00004CD8 File Offset: 0x000040D8
	internal unsafe static int L_IntGetObjectInfo(_BITMAPHANDLE* pBitmap, uint* puX, uint* puY, int* pnAngle, uint* puRoundness, int bWeighted)
	{
		return LtImgUtlExports.L_IntGetObjectInfo((void*)pBitmap, puX, puY, pnAngle, puRoundness, bWeighted);
	}

	// Token: 0x06000296 RID: 662 RVA: 0x00004CF4 File Offset: 0x000040F4
	internal unsafe static int ApplyGaussianFilter(_BITMAPHANDLE* pBitmap, int nRadius, uint uColorType, int nStart, int nStop)
	{
		return LtImgUtlExports.ApplyGaussianFilter((void*)pBitmap, nRadius, uColorType, nStart, nStop);
	}

	// Token: 0x06000297 RID: 663 RVA: 0x00004D0C File Offset: 0x0000410C
	internal unsafe static int L_IntAutoColorLevelBitmap(_BITMAPHANDLE* pBitmap, _LVLCLR* pLvlClr, uint uBlackClip, uint uWhiteClip, uint uFlags)
	{
		return LtImgUtlExports.L_IntAutoColorLevelBitmap((void*)pBitmap, (void*)pLvlClr, uBlackClip, uWhiteClip, uFlags);
	}

	// Token: 0x06000298 RID: 664 RVA: 0x00004D24 File Offset: 0x00004124
	internal unsafe static int AllocRemapTable(_BITMAPHANDLE* pBitmap, uint** ppLUT, uint* puLUTLength)
	{
		return LtImgUtlExports.AllocRemapTable((void*)pBitmap, ppLUT, puLUTLength);
	}

	// Token: 0x06000299 RID: 665 RVA: 0x00004D3C File Offset: 0x0000413C
	internal unsafe static void ConvertToSignedLut(uint* pLUT, uint uLUTLength)
	{
		LtImgUtlExports.ConvertToSignedLut(pLUT, uLUTLength);
	}

	// Token: 0x0600029A RID: 666 RVA: 0x00004D50 File Offset: 0x00004150
	internal unsafe static int GetBitmapHistogram(_BITMAPHANDLE* pBitmap, ulong* pHisto, uint uChannel, int nStatusStart, int nStatusStop)
	{
		return LtImgUtlExports.GetBitmapHistogram((void*)pBitmap, pHisto, uChannel, nStatusStart, nStatusStop);
	}

	// Token: 0x0600029B RID: 667 RVA: 0x00004D68 File Offset: 0x00004168
	internal unsafe static int L_IntRemapBitmapIntensity(_BITMAPHANDLE* pBitmap, int* pLUT, uint uLUTLen, uint uChannel, int nStatusStart, int nStatusEnd)
	{
		return LtImgUtlExports.L_IntRemapBitmapIntensity((void*)pBitmap, pLUT, uLUTLen, uChannel, nStatusStart, nStatusEnd);
	}

	// Token: 0x0600029C RID: 668 RVA: 0x00004D84 File Offset: 0x00004184
	internal unsafe static void RemapInterval(int minsrc, int maxsrc, int mindest, int maxdest, uint* ppal)
	{
		LtImgUtlExports.RemapInterval(minsrc, maxsrc, mindest, maxdest, ppal);
	}

	// Token: 0x0600029D RID: 669 RVA: 0x00004D9C File Offset: 0x0000419C
	internal unsafe static int GetAttrib16(_BITMAPHANDLE* pBitmap, int nMaxCmp, int nBitsPerCmp, int* nShift)
	{
		return LtImgUtlExports.GetAttrib16((void*)pBitmap, nMaxCmp, nBitsPerCmp, nShift);
	}

	// Token: 0x0600029E RID: 670 RVA: 0x00004DB4 File Offset: 0x000041B4
	internal unsafe static int GaussianFilterBitmap(_BITMAPHANDLE* pBitmap, int nRadius, uint uColorType, int nDiv)
	{
		return LtImgUtlExports.GaussianFilterBitmap((void*)pBitmap, nRadius, uColorType, nDiv);
	}

	// Token: 0x0600029F RID: 671 RVA: 0x00004DCC File Offset: 0x000041CC
	internal unsafe static int L_ConvertBitmapSignedToUnsigned2(_BITMAPHANDLE* pBitmap, uint uFlags)
	{
		return LtImgUtlExports.L_ConvertBitmapSignedToUnsigned2((void*)pBitmap, uFlags);
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x00004DE0 File Offset: 0x000041E0
	internal unsafe static int RemapBitmapIntensity(_BITMAPHANDLE* pBitmap, uint* pLUT, uint uChannel, int nStatusStart, int nStatusStop)
	{
		return LtImgUtlExports.RemapBitmapIntensity((void*)pBitmap, pLUT, uChannel, nStatusStart, nStatusStop);
	}

	// Token: 0x060002A1 RID: 673 RVA: 0x00004DF8 File Offset: 0x000041F8
	internal unsafe static void FillRange(uint* pLUT, uint uMinIndex, uint uMaxIndex, uint uMinVal, uint uMaxVal)
	{
		LtImgUtlExports.FillRange(pLUT, uMinIndex, uMaxIndex, uMinVal, uMaxVal);
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x00004E10 File Offset: 0x00004210
	internal unsafe static uint GetRemapLength(_BITMAPHANDLE* pBitmap)
	{
		return LtImgUtlExports.GetRemapLength((void*)pBitmap);
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x00004E24 File Offset: 0x00004224
	internal unsafe static uint L_IntGetUserLookUpTable(uint* pLookupTable, uint uLookupLen, tagPOINT* apUserPoint, uint uUserPointCount, uint* puPointCount)
	{
		return LtImgUtlExports.L_IntGetUserLookUpTable(pLookupTable, uLookupLen, apUserPoint, uUserPointCount, puPointCount);
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x00004E3C File Offset: 0x0000423C
	internal unsafe static uint L_IntGetFunctionalLookupTable(int* pLookupTable, uint uLookupLen, int nStart, int nEnd, int nFactor, uint uFlags)
	{
		return LtImgUtlExports.L_IntGetFunctionalLookupTable(pLookupTable, uLookupLen, nStart, nEnd, nFactor, uFlags);
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x00004E58 File Offset: 0x00004258
	internal unsafe static uint DuplicatEdgePnt(tagPOINT* apControl, uint UserPointCount)
	{
		return LtImgUtlExports.DuplicatEdgePnt(apControl, UserPointCount);
	}

	// Token: 0x060002A6 RID: 678 RVA: 0x00004E6C File Offset: 0x0000426C
	internal unsafe static uint CopyPntArray(tagPOINT* apControl, tagPOINT* apUserPoint, uint UserPointCount)
	{
		return LtImgUtlExports.CopyPntArray(apControl, apUserPoint, UserPointCount);
	}

	// Token: 0x060002A7 RID: 679 RVA: 0x00004E84 File Offset: 0x00004284
	internal unsafe static uint SortUserPnt(tagPOINT* apControl, int left, int right)
	{
		return LtImgUtlExports.SortUserPnt(apControl, left, right);
	}

	// Token: 0x060002A8 RID: 680 RVA: 0x00004E9C File Offset: 0x0000429C
	internal unsafe static int L_IntConvertBitmapUnsignedToSigned(_BITMAPHANDLE* pBitmap, uint uFlag, int bUseProgress)
	{
		return LtImgUtlExports.L_IntConvertBitmapUnsignedToSigned(pBitmap, uFlag, bUseProgress);
	}

	// Token: 0x060002A9 RID: 681 RVA: 0x00004EB4 File Offset: 0x000042B4
	internal unsafe static int L_IntConvertBitmapSignedToUnsigned(_BITMAPHANDLE* pBitmap, uint uShift, int bUseProgress)
	{
		return LtImgUtlExports.L_IntConvertBitmapSignedToUnsigned(pBitmap, uShift, bUseProgress);
	}

	// Token: 0x060002AA RID: 682 RVA: 0x00004ECC File Offset: 0x000042CC
	internal unsafe static int L_IntEdgeDetectorBitmap(_BITMAPHANDLE* pBitmap, int nThreshold, uint uFilter)
	{
		return LtImgUtlExports.L_IntEdgeDetectorBitmap(pBitmap, nThreshold, uFilter);
	}

	// Token: 0x060002AB RID: 683 RVA: 0x00004EE4 File Offset: 0x000042E4
	internal unsafe static int L_IntGetLinearVOILUT(_BITMAPHANDLE* pBitmap, double* pCenter, double* pWidth)
	{
		return LtImgUtlExports.L_IntGetLinearVOILUT(pBitmap, pCenter, pWidth);
	}

	// Token: 0x060002AC RID: 684 RVA: 0x00004EFC File Offset: 0x000042FC
	internal unsafe static int L_IntMotionBlurBitmap(_BITMAPHANDLE* pBitmap, uint uDim, int nAngle, int bUnidirectional)
	{
		return LtImgUtlExports.L_IntMotionBlurBitmap((void*)pBitmap, uDim, nAngle, bUnidirectional);
	}

	// Token: 0x060002AD RID: 685 RVA: 0x00004F14 File Offset: 0x00004314
	internal unsafe static int L_IntMultiplyBitmap(_BITMAPHANDLE* pBitmap, uint uFactor)
	{
		return LtImgUtlExports.L_IntMultiplyBitmap((void*)pBitmap, uFactor);
	}

	// Token: 0x060002AE RID: 686 RVA: 0x00004F28 File Offset: 0x00004328
	internal unsafe static int L_IntUserFilterBitmap(_BITMAPHANDLE* pBitmap, _USERFLT* pFilter)
	{
		return LtImgUtlExports.L_IntUserFilterBitmap((void*)pBitmap, (void*)pFilter);
	}

	// Token: 0x060002AF RID: 687 RVA: 0x00004F3C File Offset: 0x0000433C
	internal unsafe static int L_IntGammaCorrectBitmap(_BITMAPHANDLE* pBitmap, uint uGamma, uint uFlags)
	{
		return LtImgUtlExports.L_IntGammaCorrectBitmap(pBitmap, uGamma, uFlags);
	}

	// Token: 0x060002B0 RID: 688 RVA: 0x00004F54 File Offset: 0x00004354
	internal unsafe static int L_IntUnsharpMaskBitmap(_BITMAPHANDLE* pBitmap, int nAmount, int nRadius, int nThreshold, uint uColorType)
	{
		return LtImgUtlExports.L_IntUnsharpMaskBitmap(pBitmap, nAmount, nRadius, nThreshold, uColorType);
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x00004F6C File Offset: 0x0000436C
	internal unsafe static int L_IntAdaptiveContrastBitmap(_BITMAPHANDLE* pBitmap, uint uDim, uint uAmount, uint uFlag)
	{
		return LtImgUtlExports.L_IntAdaptiveContrastBitmap(pBitmap, uDim, uAmount, uFlag);
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x00004F84 File Offset: 0x00004384
	internal unsafe static int L_IntGetRgnContourPoints(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagPOINT** ppPoints, uint* puSize, uint uFlag)
	{
		return LtImgUtlExports.L_IntGetRgnContourPoints(pBitmap, pXForm, ppPoints, puSize, uFlag);
	}

	// Token: 0x060002B3 RID: 691 RVA: 0x00004F9C File Offset: 0x0000439C
	internal unsafe static int L_IntResizeBitmapRgn(_BITMAPHANDLE* pBitmap, uint uInflate, uint uFlag, int bAsFrame)
	{
		return LtImgUtlExports.L_IntResizeBitmapRgn(pBitmap, uInflate, uFlag, bAsFrame);
	}

	// Token: 0x060002B4 RID: 692 RVA: 0x00004FB4 File Offset: 0x000043B4
	internal unsafe static int L_IntContBrightIntBitmap(_BITMAPHANDLE* pBitmap, int nContrast, int nBrightness, int nIntensity, uint uFlags)
	{
		return LtImgUtlExports.L_IntContBrightIntBitmap(pBitmap, nContrast, nBrightness, nIntensity, uFlags);
	}

	// Token: 0x060002B5 RID: 693 RVA: 0x00004FCC File Offset: 0x000043CC
	internal unsafe static int L_IntShiftBitmapData(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uSrcLowBit, uint uSrcHighBit, uint uDstLowBit, uint uDstBitsPerPixel)
	{
		return LtImgUtlExports.L_IntShiftBitmapData(pDstBitmap, pSrcBitmap, uSrcLowBit, uSrcHighBit, uDstLowBit, uDstBitsPerPixel);
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x000068CC File Offset: 0x00005CCC
	internal unsafe static uint* NewArray<unsigned\u0020long>(int line, char* fileName, uint* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x060002B7 RID: 695 RVA: 0x000068E8 File Offset: 0x00005CE8
	internal unsafe static void DeleteArray<unsigned\u0020long>(int line, char* fileName, uint* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x060002B8 RID: 696 RVA: 0x000099D8 File Offset: 0x00008DD8
	internal unsafe static _LIGHTINFO* NewArray<struct\u0020_LIGHTINFO>(int line, char* fileName, _LIGHTINFO* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x000099F4 File Offset: 0x00008DF4
	internal unsafe static void DeleteArray<struct\u0020_LIGHTINFO>(int line, char* fileName, _LIGHTINFO* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x060002BA RID: 698 RVA: 0x0000A540 File Offset: 0x00009940
	internal unsafe static tagPOINT* NewArray<struct\u0020tagPOINT>(int line, char* fileName, tagPOINT* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x060002BB RID: 699 RVA: 0x0000A55C File Offset: 0x0000995C
	internal unsafe static void DeleteArray<struct\u0020tagPOINT>(int line, char* fileName, tagPOINT* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x060002BC RID: 700 RVA: 0x0000ECC4 File Offset: 0x0000E0C4
	internal unsafe static void L_SetMemory<unsigned\u0020char>(byte* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002BD RID: 701 RVA: 0x0000ECDC File Offset: 0x0000E0DC
	internal unsafe static void L_SetMemory<unsigned\u0020char\u0020*>(byte** dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002BE RID: 702 RVA: 0x0001DF70 File Offset: 0x0001D370
	internal static int abs(int _X)
	{
		return Math.Abs(_X);
	}

	// Token: 0x060002BF RID: 703 RVA: 0x000252F8 File Offset: 0x000246F8
	internal unsafe static void L_SetMemory<unsigned\u0020short>(ushort* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x00025310 File Offset: 0x00024710
	internal unsafe static void L_SetMemory<unsigned\u0020short\u0020*>(ushort** dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x00025328 File Offset: 0x00024728
	internal unsafe static void L_SetMemory<struct\u0020_CLRBALLCIRCLELINE>(_CLRBALLCIRCLELINE* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x00025340 File Offset: 0x00024740
	internal unsafe static void L_CopyMemory<unsigned\u0020char,unsigned\u0020char>(byte* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x0002A650 File Offset: 0x00029A50
	internal unsafe static void L_CopyMemory<unsigned\u0020short,unsigned\u0020short>(ushort* dest, ushort* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x0002A668 File Offset: 0x00029A68
	internal unsafe static void L_SetMemory<unsigned\u0020char\u0020*\u0020*>(byte*** dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002C5 RID: 709 RVA: 0x0002A680 File Offset: 0x00029A80
	internal unsafe static void L_SetMemory<unsigned\u0020short\u0020*\u0020*>(ushort*** dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x0002BFF8 File Offset: 0x0002B3F8
	internal unsafe static void L_SetMemory<unsigned\u0020int\u0020*>(uint** dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x0002C010 File Offset: 0x0002B410
	internal unsafe static void L_SetMemory<unsigned\u0020int>(uint* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x00034664 File Offset: 0x00033A64
	internal unsafe static void L_CopyMemory<unsigned\u0020char,unsigned\u0020short>(byte* dest, ushort* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060002C9 RID: 713 RVA: 0x0003E7E4 File Offset: 0x0003DBE4
	internal unsafe static void L_SetMemory<int>(int* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002CA RID: 714 RVA: 0x0003E7FC File Offset: 0x0003DBFC
	internal unsafe static void L_SetMemory<int\u0020*>(int** dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002CB RID: 715 RVA: 0x0003E814 File Offset: 0x0003DC14
	internal static float floor(float _X)
	{
		return <Module>.floorf(_X);
	}

	// Token: 0x060002CC RID: 716 RVA: 0x0004E63C File Offset: 0x0004DA3C
	internal unsafe static void L_SetMemory<double>(double* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002CD RID: 717 RVA: 0x0006D144 File Offset: 0x0006C544
	internal unsafe static void L_CopyMemory<unsigned\u0020char,void>(byte* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, src, count);
	}

	// Token: 0x060002CE RID: 718 RVA: 0x00077BE4 File Offset: 0x00076FE4
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x060002CF RID: 719 RVA: 0x0007F808 File Offset: 0x0007EC08
	internal static double abs(double _X)
	{
		return Math.Abs(_X);
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x0008D694 File Offset: 0x0008CA94
	internal unsafe static void L_SetMemory<struct\u0020tagPOINT\u0020*>(tagPOINT** dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x0008D6AC File Offset: 0x0008CAAC
	internal unsafe static void L_SetMemory<struct\u0020tagPOINT>(tagPOINT* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002D2 RID: 722 RVA: 0x0008DEE0 File Offset: 0x0008D2E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* _getFiberPtrId();

	// Token: 0x060002D3 RID: 723 RVA: 0x0008DD40 File Offset: 0x0008D140
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _amsg_exit(int);

	// Token: 0x060002D4 RID: 724 RVA: 0x0008DD54 File Offset: 0x0008D154
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void __security_init_cookie();

	// Token: 0x060002D5 RID: 725 RVA: 0x0008EDDC File Offset: 0x0008E1DC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void Sleep(uint);

	// Token: 0x060002D6 RID: 726 RVA: 0x0008EED2 File Offset: 0x0008E2D2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowModuleLoadException(string, Exception);

	// Token: 0x060002D7 RID: 727 RVA: 0x0008EEC0 File Offset: 0x0008E2C0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowModuleLoadException(string);

	// Token: 0x060002D8 RID: 728 RVA: 0x0008EECC File Offset: 0x0008E2CC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.DoDllLanguageSupportValidation();

	// Token: 0x060002D9 RID: 729 RVA: 0x0008EEBA File Offset: 0x0008E2BA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowNestedModuleLoadException(Exception, Exception);

	// Token: 0x060002DA RID: 730 RVA: 0x0008EEC6 File Offset: 0x0008E2C6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.RegisterModuleUninitializer(EventHandler);

	// Token: 0x060002DB RID: 731 RVA: 0x0008EEB4 File Offset: 0x0008E2B4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void <CrtImplementationDetails>.DoCallBackInDefaultDomain(method, void*);

	// Token: 0x060002DC RID: 732 RVA: 0x0008EE7A File Offset: 0x0008E27A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _cexit();

	// Token: 0x060002DD RID: 733 RVA: 0x0008DC4C File Offset: 0x0008D04C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _encode_pointer(void*);

	// Token: 0x060002DE RID: 734 RVA: 0x0008DD3A File Offset: 0x0008D13A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _decode_pointer(void*);

	// Token: 0x060002DF RID: 735 RVA: 0x0008DD34 File Offset: 0x0008D134
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _encoded_null();

	// Token: 0x060002E0 RID: 736 RVA: 0x0008EE80 File Offset: 0x0008E280
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int __FrameUnwindFilter(_EXCEPTION_POINTERS*);

	// Token: 0x060002E1 RID: 737 RVA: 0x0008EE4A File Offset: 0x0008E24A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void delete[](void*);

	// Token: 0x060002E2 RID: 738 RVA: 0x0008EE44 File Offset: 0x0008E244
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* new[](ulong, nothrow_t*);

	// Token: 0x060002E3 RID: 739 RVA: 0x0000E8A0 File Offset: 0x0000DCA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_AgingBitmap(_BITMAPHANDLE*, uint, uint, uint, uint, uint, uint, uint, uint, uint, uint);

	// Token: 0x060002E4 RID: 740 RVA: 0x0008EE5C File Offset: 0x0008E25C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void srand(uint);

	// Token: 0x060002E5 RID: 741 RVA: 0x0008EE56 File Offset: 0x0008E256
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int rand();

	// Token: 0x060002E6 RID: 742 RVA: 0x0008EE50 File Offset: 0x0008E250
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern long _time64(long*);

	// Token: 0x060002E7 RID: 743 RVA: 0x000111C0 File Offset: 0x000105C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_BendingBitmap(_BITMAPHANDLE*, int, tagPOINT, uint, uint);

	// Token: 0x060002E8 RID: 744 RVA: 0x0008EE06 File Offset: 0x0008E206
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int PtInRect(tagRECT*, tagPOINT);

	// Token: 0x060002E9 RID: 745 RVA: 0x0008EE00 File Offset: 0x0008E200
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int InflateRect(tagRECT*, int, int);

	// Token: 0x060002EA RID: 746 RVA: 0x0001A9D0 File Offset: 0x00019DD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_BricksTextureBitmap(_BITMAPHANDLE*, uint, uint, uint, uint, uint, uint, uint, uint, uint, uint, uint, uint, uint, uint);

	// Token: 0x060002EB RID: 747 RVA: 0x0001DCA0 File Offset: 0x0001D0A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_BumpMapBitmap(_BITMAPHANDLE*, _BITMAPHANDLE*, _BUMPDATA*, uint);

	// Token: 0x060002EC RID: 748 RVA: 0x0008EE18 File Offset: 0x0008E218
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int IntersectRect(tagRECT*, tagRECT*, tagRECT*);

	// Token: 0x060002ED RID: 749 RVA: 0x0008EE12 File Offset: 0x0008E212
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int OffsetRect(tagRECT*, int, int);

	// Token: 0x060002EE RID: 750 RVA: 0x0008EE0C File Offset: 0x0008E20C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetRect(tagRECT*, int, int, int, int);

	// Token: 0x060002EF RID: 751 RVA: 0x0008EE62 File Offset: 0x0008E262
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int labs(int);

	// Token: 0x060002F0 RID: 752 RVA: 0x0001F490 File Offset: 0x0001E890
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CanvasBitmap(_BITMAPHANDLE*, _BITMAPHANDLE*, uint, uint, int, int, uint, uint);

	// Token: 0x060002F1 RID: 753 RVA: 0x00020E50 File Offset: 0x00020250
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CloudsBitmap(_BITMAPHANDLE*, uint, uint, uint, uint, uint, uint, uint);

	// Token: 0x060002F2 RID: 754 RVA: 0x00024E80 File Offset: 0x00024280
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ColoredBallsBitmap(_BITMAPHANDLE*, uint, uint, uint, int, uint, uint, uint, uint*, uint, uint, uint, uint, uint);

	// Token: 0x060002F3 RID: 755 RVA: 0x00025930 File Offset: 0x00024D30
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ColoredPencilBitmap(_BITMAPHANDLE*, uint, uint, uint);

	// Token: 0x060002F4 RID: 756 RVA: 0x000275C0 File Offset: 0x000269C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ColoredPencilBitmapExt(_BITMAPHANDLE*, uint, uint, uint, uint, uint, uint, int, uint);

	// Token: 0x060002F5 RID: 757 RVA: 0x00028260 File Offset: 0x00027660
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CylindricalBitmap(_BITMAPHANDLE*, int, uint, uint);

	// Token: 0x060002F6 RID: 758 RVA: 0x0002A520 File Offset: 0x00029920
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DiceEffectBitmap(_BITMAPHANDLE*, uint, uint, uint, uint, uint);

	// Token: 0x060002F7 RID: 759 RVA: 0x0008EDE8 File Offset: 0x0008E1E8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern uint GetTickCount();

	// Token: 0x060002F8 RID: 760 RVA: 0x0002BEE0 File Offset: 0x0002B2E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DiffuseGlowBitmap(_BITMAPHANDLE*, int, uint, uint, uint, uint, uint);

	// Token: 0x060002F9 RID: 761 RVA: 0x0002D530 File Offset: 0x0002C930
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DryBitmap(_BITMAPHANDLE*, uint, uint);

	// Token: 0x060002FA RID: 762 RVA: 0x00033A00 File Offset: 0x00032E00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LensFlareBitmap(_BITMAPHANDLE*, tagPOINT, uint, uint, uint);

	// Token: 0x060002FB RID: 763 RVA: 0x0008EE68 File Offset: 0x0008E268
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern double _hypot(double, double);

	// Token: 0x060002FC RID: 764 RVA: 0x00034560 File Offset: 0x00033960
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FragmentBitmap(_BITMAPHANDLE*, uint, uint, uint);

	// Token: 0x060002FD RID: 765 RVA: 0x0008EE1E File Offset: 0x0008E21E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int CopyRect(tagRECT*, tagRECT*);

	// Token: 0x060002FE RID: 766 RVA: 0x00034680 File Offset: 0x00033A80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FunctionalLightBitmap(_BITMAPHANDLE*, _LIGHTPARAMS*, uint);

	// Token: 0x060002FF RID: 767 RVA: 0x000352D0 File Offset: 0x000346D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GlassEffectBitmap(_BITMAPHANDLE*, uint, uint, uint);

	// Token: 0x06000300 RID: 768 RVA: 0x00037230 File Offset: 0x00036630
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GlowFilterBitmap(_BITMAPHANDLE*, uint, uint, uint, uint);

	// Token: 0x06000301 RID: 769 RVA: 0x000392D0 File Offset: 0x000386D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FreeHandWaveBitmap(_BITMAPHANDLE*, int*, uint, uint, uint, int, uint, uint);

	// Token: 0x06000302 RID: 770 RVA: 0x0003A430 File Offset: 0x00039830
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ImpressionistBitmap(_BITMAPHANDLE*, uint, uint, uint);

	// Token: 0x06000303 RID: 771 RVA: 0x0003A590 File Offset: 0x00039990
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntelligentUpScaleBitmap(_BITMAPHANDLE*, _BITMAPHANDLE*, uint, uint, int, int, int, int, int, uint);

	// Token: 0x06000304 RID: 772 RVA: 0x0003C500 File Offset: 0x0003B900
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntelligentDownScaleBitmap(_BITMAPHANDLE*, _BITMAPHANDLE*, uint, uint, int, int, int, uint);

	// Token: 0x06000305 RID: 773 RVA: 0x0008EE6E File Offset: 0x0008E26E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern float floorf(float);

	// Token: 0x06000306 RID: 774 RVA: 0x00041770 File Offset: 0x00040B70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LightBitmap(_BITMAPHANDLE*, _LIGHTINFO*, uint, uint, uint, uint, uint);

	// Token: 0x06000307 RID: 775 RVA: 0x00043300 File Offset: 0x00042700
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_MosaicTilesBitmap(_BITMAPHANDLE*, _tagMOSAICTILESINFO*, uint);

	// Token: 0x06000308 RID: 776 RVA: 0x0008EE2A File Offset: 0x0008E22A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int PolyBezier(HDC__*, tagPOINT*, uint);

	// Token: 0x06000309 RID: 777 RVA: 0x0008EE24 File Offset: 0x0008E224
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* SelectObject(HDC__*, void*);

	// Token: 0x0600030A RID: 778 RVA: 0x00044310 File Offset: 0x00043710
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_OceanBitmap(_BITMAPHANDLE*, uint, uint, int, uint);

	// Token: 0x0600030B RID: 779 RVA: 0x00045E90 File Offset: 0x00045290
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PerlinBitmap(_BITMAPHANDLE*, uint, uint, uint, uint, uint, uint, int, int, int, int, uint);

	// Token: 0x0600030C RID: 780 RVA: 0x000482A0 File Offset: 0x000476A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PixelateBitmap(_BITMAPHANDLE*, uint, uint, uint, tagPOINT, uint);

	// Token: 0x0600030D RID: 781 RVA: 0x0004E240 File Offset: 0x0004D640
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PlaneBitmap(_BITMAPHANDLE*, tagPOINT, uint, int, uint, int, int, uint, uint, uint, uint, uint, uint, uint);

	// Token: 0x0600030E RID: 782 RVA: 0x00052B60 File Offset: 0x00051F60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PlaneBendBitmap(_BITMAPHANDLE*, tagPOINT, uint, int, uint, int, int, uint, uint, uint, uint, uint, uint, uint, uint);

	// Token: 0x0600030F RID: 783 RVA: 0x000543C0 File Offset: 0x000537C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PlasmaFilterBitmap(_BITMAPHANDLE*, _PLASMAINFO*, uint);

	// Token: 0x06000310 RID: 784 RVA: 0x000569B0 File Offset: 0x00055DB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PointillistBitmap(_BITMAPHANDLE*, uint, uint, uint);

	// Token: 0x06000311 RID: 785 RVA: 0x00057D90 File Offset: 0x00057190
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PolarBitmap(_BITMAPHANDLE*, uint, uint);

	// Token: 0x06000312 RID: 786 RVA: 0x0005A2A0 File Offset: 0x000596A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PerspectiveBitmap(_BITMAPHANDLE*, tagPOINT*, uint, uint);

	// Token: 0x06000313 RID: 787 RVA: 0x0005C030 File Offset: 0x0005B430
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PunchBitmap(_BITMAPHANDLE*, int, uint, tagPOINT, uint, uint);

	// Token: 0x06000314 RID: 788 RVA: 0x0005E2E0 File Offset: 0x0005D6E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PuzzleEffectBitmap(_BITMAPHANDLE*, uint, uint, uint, uint, uint);

	// Token: 0x06000315 RID: 789 RVA: 0x0005FB40 File Offset: 0x0005EF40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RadialBlurBitmap(_BITMAPHANDLE*, uint, uint, tagPOINT, uint);

	// Token: 0x06000316 RID: 790 RVA: 0x00062080 File Offset: 0x00061480
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FreeRadBendBitmap(_BITMAPHANDLE*, int*, uint, uint, tagPOINT, uint, uint);

	// Token: 0x06000317 RID: 791 RVA: 0x00064400 File Offset: 0x00063800
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RadWaveBitmap(_BITMAPHANDLE*, uint, uint, int, tagPOINT, uint, uint);

	// Token: 0x06000318 RID: 792 RVA: 0x00066830 File Offset: 0x00065C30
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RevEffectBitmap(_BITMAPHANDLE*, uint, uint, uint);

	// Token: 0x06000319 RID: 793 RVA: 0x00068430 File Offset: 0x00067830
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RippleBitmap(_BITMAPHANDLE*, uint, uint, int, uint, tagPOINT, uint, uint);

	// Token: 0x0600031A RID: 794 RVA: 0x0006A230 File Offset: 0x00069630
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RingEffectBitmap(_BITMAPHANDLE*, int, int, uint, uint, uint, uint, int, uint);

	// Token: 0x0600031B RID: 795 RVA: 0x0006BBF0 File Offset: 0x0006AFF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_RomanMosaicBitmap(_BITMAPHANDLE*, uint, uint, uint, uint, uint, uint, uint);

	// Token: 0x0600031C RID: 796 RVA: 0x0008EE30 File Offset: 0x0008E230
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int Polygon(HDC__*, tagPOINT*, int);

	// Token: 0x0600031D RID: 797 RVA: 0x0006D050 File Offset: 0x0006C450
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_AddShadowBitmap(_BITMAPHANDLE*, uint, uint, uint);

	// Token: 0x0600031E RID: 798 RVA: 0x0006DF50 File Offset: 0x0006D350
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FreeHandShearBitmap(_BITMAPHANDLE*, int*, uint, uint, uint, uint);

	// Token: 0x0600031F RID: 799 RVA: 0x000705E0 File Offset: 0x0006F9E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SpherizeBitmap(_BITMAPHANDLE*, int, tagPOINT, uint, uint);

	// Token: 0x06000320 RID: 800 RVA: 0x00077850 File Offset: 0x00076C50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DrawStarBitmap(_BITMAPHANDLE*, _STARINFO*, uint);

	// Token: 0x06000321 RID: 801 RVA: 0x000787E0 File Offset: 0x00077BE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SwirlBitmap(_BITMAPHANDLE*, int, tagPOINT, uint);

	// Token: 0x06000322 RID: 802 RVA: 0x0007BE90 File Offset: 0x0007B290
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_TunnelBitmap(_BITMAPHANDLE*, tagPOINT, uint, int, uint, int, int, uint, uint, uint, uint, uint, uint, uint);

	// Token: 0x06000323 RID: 803 RVA: 0x0007F5B0 File Offset: 0x0007E9B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_VignetteBitmap(_BITMAPHANDLE*, _tagVIGNETTEINFO*, uint);

	// Token: 0x06000324 RID: 804 RVA: 0x0008EE3C File Offset: 0x0008E23C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int OffsetRgn(HRGN__*, int, int);

	// Token: 0x06000325 RID: 805 RVA: 0x0008EE36 File Offset: 0x0008E236
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GetRgnBox(HRGN__*, tagRECT*);

	// Token: 0x06000326 RID: 806 RVA: 0x0008EE74 File Offset: 0x0008E274
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern double fabs(double);

	// Token: 0x06000327 RID: 807 RVA: 0x000823F0 File Offset: 0x000817F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WaveBitmap(_BITMAPHANDLE*, uint, uint, int, uint, uint, uint, uint);

	// Token: 0x06000328 RID: 808 RVA: 0x00084600 File Offset: 0x00083A00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WindBitmap(_BITMAPHANDLE*, uint, int, uint, uint);

	// Token: 0x06000329 RID: 809 RVA: 0x000859B0 File Offset: 0x00084DB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FreePlaneBendBitmap(_BITMAPHANDLE*, int*, uint, uint, uint, uint);

	// Token: 0x0600032A RID: 810 RVA: 0x00089290 File Offset: 0x00088690
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ZigZagBitmap(_BITMAPHANDLE*, uint, uint, uint, int, tagPOINT, uint, uint);

	// Token: 0x0600032B RID: 811 RVA: 0x0008B4F0 File Offset: 0x0008A8F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ZoomWaveBitmap(_BITMAPHANDLE*, uint, uint, int, uint, tagPOINT, uint, uint);

	// Token: 0x0600032C RID: 812 RVA: 0x0008D470 File Offset: 0x0008C870
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ZoomBlurBitmap(_BITMAPHANDLE*, uint, uint, tagPOINT, uint);

	// Token: 0x04000001 RID: 1 RVA: 0x000932F0 File Offset: 0x000918F0
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_z;

	// Token: 0x04000002 RID: 2 RVA: 0x000932F8 File Offset: 0x000918F8
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_a;

	// Token: 0x04000003 RID: 3
	[FixedAddressValueType]
	internal static Progress.State ?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000004 RID: 4 RVA: 0x000932B8 File Offset: 0x000918B8
	internal static method ?InitializedVtables$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000005 RID: 5
	[FixedAddressValueType]
	internal static bool ?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA;

	// Token: 0x04000006 RID: 6 RVA: 0x000932B0 File Offset: 0x000918B0
	internal static method ?IsDefaultDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000007 RID: 7 RVA: 0x00093298 File Offset: 0x00091898
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_a;

	// Token: 0x04000008 RID: 8
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000009 RID: 9 RVA: 0x000932D0 File Offset: 0x000918D0
	internal static method ?InitializedPerAppDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x0400000A RID: 10 RVA: 0x000932D8 File Offset: 0x000918D8
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_z;

	// Token: 0x0400000B RID: 11
	[FixedAddressValueType]
	internal static Progress.State ?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x0400000C RID: 12 RVA: 0x000932C0 File Offset: 0x000918C0
	internal static method ?InitializedNative$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x0400000D RID: 13 RVA: 0x00093300 File Offset: 0x00091900
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_z;

	// Token: 0x0400000E RID: 14
	[FixedAddressValueType]
	internal static int ?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x0400000F RID: 15 RVA: 0x000932A8 File Offset: 0x000918A8
	internal static method ?Uninitialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000010 RID: 16
	[FixedAddressValueType]
	internal static int ?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x04000011 RID: 17 RVA: 0x000932A0 File Offset: 0x000918A0
	internal static method ?Initialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000012 RID: 18 RVA: 0x000E5EBB File Offset: 0x000E3ABB
	internal static bool ?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000013 RID: 19
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000014 RID: 20 RVA: 0x000E5EB8 File Offset: 0x000E3AB8
	internal static bool ?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000015 RID: 21 RVA: 0x000E5EB9 File Offset: 0x000E3AB9
	internal static bool ?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000016 RID: 22 RVA: 0x000E5EB4 File Offset: 0x000E3AB4
	internal static int ?Count@AllDomains@<CrtImplementationDetails>@@2HA;

	// Token: 0x04000017 RID: 23 RVA: 0x0009333C File Offset: 0x0009193C
	internal static uint ?ProcessAttach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x04000018 RID: 24 RVA: 0x00093340 File Offset: 0x00091940
	internal static uint ?ThreadAttach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x04000019 RID: 25 RVA: 0x000E3024 File Offset: 0x000E0C24
	internal static TriBool.State ?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x0400001A RID: 26 RVA: 0x00093338 File Offset: 0x00091938
	internal static uint ?ProcessDetach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001B RID: 27 RVA: 0x00093344 File Offset: 0x00091944
	internal static uint ?ThreadDetach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001C RID: 28 RVA: 0x00093348 File Offset: 0x00091948
	internal static uint ?ProcessVerifier@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001D RID: 29 RVA: 0x000E3020 File Offset: 0x000E0C20
	internal static TriBool.State ?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x0400001E RID: 30 RVA: 0x000E5EBA File Offset: 0x000E3ABA
	internal static bool ?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x0400001F RID: 31 RVA: 0x000932E0 File Offset: 0x000918E0
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_a;

	// Token: 0x04000020 RID: 32 RVA: 0x000932C8 File Offset: 0x000918C8
	internal static method ?InitializedPerProcess$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000021 RID: 33 RVA: 0x000E3030 File Offset: 0x000E0C30
	public static method __m2mep@?IsInDllMain@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000022 RID: 34 RVA: 0x000E3040 File Offset: 0x000E0C40
	public static method __m2mep@?IsInProcessAttach@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000023 RID: 35 RVA: 0x000E3050 File Offset: 0x000E0C50
	public static method __m2mep@?IsInProcessDetach@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000024 RID: 36 RVA: 0x000E3060 File Offset: 0x000E0C60
	public static method __m2mep@?IsInVcclrit@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000025 RID: 37 RVA: 0x000E3070 File Offset: 0x000E0C70
	public static method __m2mep@?IsSafeForManagedCode@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000026 RID: 38 RVA: 0x000E3080 File Offset: 0x000E0C80
	public static method __m2mep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000027 RID: 39 RVA: 0x000E3090 File Offset: 0x000E0C90
	public static method __m2mep@?HasPerProcess@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000028 RID: 40 RVA: 0x000E30A0 File Offset: 0x000E0CA0
	public static method __m2mep@?HasNative@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000029 RID: 41 RVA: 0x000E30B0 File Offset: 0x000E0CB0
	public static method __m2mep@?NeedsInitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x0400002A RID: 42 RVA: 0x000E30C0 File Offset: 0x000E0CC0
	public static method __m2mep@?NeedsUninitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x0400002B RID: 43 RVA: 0x000E30D0 File Offset: 0x000E0CD0
	public static method __m2mep@?Initialize@DefaultDomain@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x0400002C RID: 44 RVA: 0x000E3170 File Offset: 0x000E0D70
	public static method __m2mep@?InitializeVtables@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002D RID: 45 RVA: 0x000E3180 File Offset: 0x000E0D80
	public static method __m2mep@?InitializeDefaultAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002E RID: 46 RVA: 0x000E3190 File Offset: 0x000E0D90
	public static method __m2mep@?InitializeNative@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002F RID: 47 RVA: 0x000E31A0 File Offset: 0x000E0DA0
	public static method __m2mep@?InitializePerProcess@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000030 RID: 48 RVA: 0x000E31B0 File Offset: 0x000E0DB0
	public static method __m2mep@?InitializePerAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000031 RID: 49 RVA: 0x000E31C0 File Offset: 0x000E0DC0
	public static method __m2mep@?InitializeUninitializer@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000032 RID: 50 RVA: 0x000E31D0 File Offset: 0x000E0DD0
	public static method __m2mep@?_Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000033 RID: 51 RVA: 0x000E30E0 File Offset: 0x000E0CE0
	public static method __m2mep@?UninitializeAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000034 RID: 52 RVA: 0x000E30F0 File Offset: 0x000E0CF0
	public static method __m2mep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000035 RID: 53 RVA: 0x000E3100 File Offset: 0x000E0D00
	public static method __m2mep@?UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000036 RID: 54 RVA: 0x000E3110 File Offset: 0x000E0D10
	public static method __m2mep@?DomainUnload@LanguageSupport@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@PE$AAVEventArgs@4@@Z;

	// Token: 0x04000037 RID: 55 RVA: 0x000E3120 File Offset: 0x000E0D20
	public static method __m2mep@?Cleanup@LanguageSupport@<CrtImplementationDetails>@@$$FAEAMXPE$AAVException@System@@@Z;

	// Token: 0x04000038 RID: 56 RVA: 0x000E31E0 File Offset: 0x000E0DE0
	public static method __m2mep@?Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FQEAAXXZ;

	// Token: 0x04000039 RID: 57 RVA: 0x000E3210 File Offset: 0x000E0E10
	public static method cctor@@$$FYMXXZ;

	// Token: 0x0400003A RID: 58 RVA: 0x000E31F0 File Offset: 0x000E0DF0
	public static method __m2mep@??0LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ;

	// Token: 0x0400003B RID: 59 RVA: 0x000E3200 File Offset: 0x000E0E00
	public static method __m2mep@??1LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ;

	// Token: 0x0400003C RID: 60 RVA: 0x000E3130 File Offset: 0x000E0D30
	public static method __m2mep@??0?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ;

	// Token: 0x0400003D RID: 61 RVA: 0x000E3140 File Offset: 0x000E0D40
	public static method __m2mep@??1?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ;

	// Token: 0x0400003E RID: 62 RVA: 0x000E3150 File Offset: 0x000E0D50
	public static method __m2mep@??4?$gcroot@PE$AAVString@System@@@@$$FQEAMAEAU0@PE$AAVString@System@@@Z;

	// Token: 0x0400003F RID: 63 RVA: 0x000E3160 File Offset: 0x000E0D60
	public static method __m2mep@??B?$gcroot@PE$AAVString@System@@@@$$FQEBMPE$AAVString@System@@XZ;

	// Token: 0x04000040 RID: 64 RVA: 0x00093350 File Offset: 0x00091950
	public unsafe static int** __unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000041 RID: 65 RVA: 0x00093358 File Offset: 0x00091958
	public unsafe static int** __unep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000042 RID: 66
	[FixedAddressValueType]
	internal static ulong __exit_list_size_app_domain;

	// Token: 0x04000043 RID: 67
	[FixedAddressValueType]
	internal unsafe static method* __onexitbegin_app_domain;

	// Token: 0x04000044 RID: 68 RVA: 0x000E60A0 File Offset: 0x000E3CA0
	internal static ulong __exit_list_size;

	// Token: 0x04000045 RID: 69
	[FixedAddressValueType]
	internal unsafe static method* __onexitend_app_domain;

	// Token: 0x04000046 RID: 70 RVA: 0x000E6090 File Offset: 0x000E3C90
	internal unsafe static method* __onexitbegin_m;

	// Token: 0x04000047 RID: 71 RVA: 0x000E6098 File Offset: 0x000E3C98
	internal unsafe static method* __onexitend_m;

	// Token: 0x04000048 RID: 72
	[FixedAddressValueType]
	internal static int ?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA;

	// Token: 0x04000049 RID: 73
	[FixedAddressValueType]
	internal unsafe static void* ?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA;

	// Token: 0x0400004A RID: 74 RVA: 0x000E3258 File Offset: 0x000E0E58
	public static method __m2mep@?_handle@AtExitLock@<CrtImplementationDetails>@@$$FCMPE$AAVGCHandle@InteropServices@Runtime@System@@XZ;

	// Token: 0x0400004B RID: 75 RVA: 0x000E3358 File Offset: 0x000E0F58
	public static method __m2mep@?_lock_Construct@AtExitLock@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@@Z;

	// Token: 0x0400004C RID: 76 RVA: 0x000E3268 File Offset: 0x000E0E68
	public static method __m2mep@?_lock_Set@AtExitLock@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@@Z;

	// Token: 0x0400004D RID: 77 RVA: 0x000E3278 File Offset: 0x000E0E78
	public static method __m2mep@?_lock_Get@AtExitLock@<CrtImplementationDetails>@@$$FCMPE$AAVObject@System@@XZ;

	// Token: 0x0400004E RID: 78 RVA: 0x000E3288 File Offset: 0x000E0E88
	public static method __m2mep@?_lock_Destruct@AtExitLock@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x0400004F RID: 79 RVA: 0x000E3298 File Offset: 0x000E0E98
	public static method __m2mep@?IsInitialized@AtExitLock@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000050 RID: 80 RVA: 0x000E3368 File Offset: 0x000E0F68
	public static method __m2mep@?AddRef@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000051 RID: 81 RVA: 0x000E32A8 File Offset: 0x000E0EA8
	public static method __m2mep@?RemoveRef@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000052 RID: 82 RVA: 0x000E32B8 File Offset: 0x000E0EB8
	public static method __m2mep@?Enter@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000053 RID: 83 RVA: 0x000E32C8 File Offset: 0x000E0EC8
	public static method __m2mep@?Exit@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000054 RID: 84 RVA: 0x000E32D8 File Offset: 0x000E0ED8
	public static method __m2mep@?__global_lock@?A0x27fb6efc@@$$FYA_NXZ;

	// Token: 0x04000055 RID: 85 RVA: 0x000E32E8 File Offset: 0x000E0EE8
	public static method __m2mep@?__global_unlock@?A0x27fb6efc@@$$FYA_NXZ;

	// Token: 0x04000056 RID: 86 RVA: 0x000E3378 File Offset: 0x000E0F78
	public static method __m2mep@?__alloc_global_lock@?A0x27fb6efc@@$$FYA_NXZ;

	// Token: 0x04000057 RID: 87 RVA: 0x000E32F8 File Offset: 0x000E0EF8
	public static method __m2mep@?__dealloc_global_lock@?A0x27fb6efc@@$$FYAXXZ;

	// Token: 0x04000058 RID: 88 RVA: 0x000E3308 File Offset: 0x000E0F08
	public static method __m2mep@?_atexit_helper@@$$J0YMHP6MXXZPEA_KPEAPEAP6MXXZ2@Z;

	// Token: 0x04000059 RID: 89 RVA: 0x000E3318 File Offset: 0x000E0F18
	public static method __m2mep@?_exit_callback@@$$J0YMXXZ;

	// Token: 0x0400005A RID: 90 RVA: 0x000E3388 File Offset: 0x000E0F88
	public static method __m2mep@?_initatexit_m@@$$J0YMHXZ;

	// Token: 0x0400005B RID: 91 RVA: 0x000E3398 File Offset: 0x000E0F98
	public static method __m2mep@?_onexit_m@@$$J0YMP6MHXZP6MHXZ@Z;

	// Token: 0x0400005C RID: 92 RVA: 0x000E3328 File Offset: 0x000E0F28
	public static method __m2mep@?_atexit_m@@$$J0YMHP6MXXZ@Z;

	// Token: 0x0400005D RID: 93 RVA: 0x000E33A8 File Offset: 0x000E0FA8
	public static method __m2mep@?_initatexit_app_domain@@$$J0YMHXZ;

	// Token: 0x0400005E RID: 94 RVA: 0x000E3338 File Offset: 0x000E0F38
	public static method __m2mep@?_app_exit_callback@@$$J0YMXXZ;

	// Token: 0x0400005F RID: 95 RVA: 0x000E33B8 File Offset: 0x000E0FB8
	public static method __m2mep@?_onexit_m_appdomain@@$$J0YMP6MHXZP6MHXZ@Z;

	// Token: 0x04000060 RID: 96 RVA: 0x000E3348 File Offset: 0x000E0F48
	public static method __m2mep@?_atexit_m_appdomain@@$$J0YMHP6MXXZ@Z;

	// Token: 0x04000061 RID: 97 RVA: 0x000E33C8 File Offset: 0x000E0FC8
	public static method __m2mep@?_initterm_e@@$$FYMHPEAP6AHXZ0@Z;

	// Token: 0x04000062 RID: 98 RVA: 0x000E33D8 File Offset: 0x000E0FD8
	public static method __m2mep@?_initterm@@$$FYMXPEAP6AXXZ0@Z;

	// Token: 0x04000063 RID: 99 RVA: 0x000E33E8 File Offset: 0x000E0FE8
	public static method __m2mep@?Handle@ThisModule@<CrtImplementationDetails>@@$$FCM?AVModuleHandle@System@@XZ;

	// Token: 0x04000064 RID: 100 RVA: 0x000E3408 File Offset: 0x000E1008
	public static method __m2mep@?_initterm_m@@$$FYMXPEBQ6MPEBXXZ0@Z;

	// Token: 0x04000065 RID: 101 RVA: 0x000E33F8 File Offset: 0x000E0FF8
	public static method __m2mep@??$ResolveMethod@$$A6MPEBXXZ@ThisModule@<CrtImplementationDetails>@@$$FSMP6MPEBXXZP6MPEBXXZ@Z;

	// Token: 0x04000066 RID: 102 RVA: 0x000E3418 File Offset: 0x000E1018
	public static method __m2mep@?___CxxCallUnwindDtor@@$$J0YMXP6MXPEAX@Z0@Z;

	// Token: 0x04000067 RID: 103 RVA: 0x000E3428 File Offset: 0x000E1028
	public static method __m2mep@?___CxxCallUnwindDelDtor@@$$J0YMXP6MXPEAX@Z0@Z;

	// Token: 0x04000068 RID: 104 RVA: 0x000E3438 File Offset: 0x000E1038
	public static method __m2mep@?___CxxCallUnwindVecDtor@@$$J0YMXP6MXPEAX_KHP6MX0@Z@Z01H2@Z;

	// Token: 0x04000069 RID: 105 RVA: 0x000933D0 File Offset: 0x000919D0
	internal static $ArrayType$$$BY0P@$$CBD ??_C@_0P@GHFPNOJB@bad?5allocation?$AA@;

	// Token: 0x0400006A RID: 106 RVA: 0x000E621C File Offset: 0x000E3E1C
	internal static int __@@_PchSym_@00@UovzwBFUwlgmvgUrnztvkilxvhhrmtOhkvxrzovuuvxghUcGEivovzhvBJCAAIUhgwzucOlyq@;

	// Token: 0x0400006B RID: 107 RVA: 0x000E9498 File Offset: 0x000E7098
	internal static double LT_NaN;

	// Token: 0x0400006C RID: 108 RVA: 0x00093688 File Offset: 0x00091C88
	internal static $ArrayType$$$BY01$$CBI _mynan;

	// Token: 0x0400006D RID: 109 RVA: 0x000932E8 File Offset: 0x000918E8
	internal static method LT_NaN$initializer$;

	// Token: 0x0400006E RID: 110 RVA: 0x000E3450 File Offset: 0x000E1050
	internal unsafe static sbyte* _bad_alloc_Message;

	// Token: 0x0400006F RID: 111 RVA: 0x000E5B80 File Offset: 0x000E3780
	public static method __m2mep@?L_GetScreenDpiX@@$$J0YAHXZ;

	// Token: 0x04000070 RID: 112 RVA: 0x000E5B70 File Offset: 0x000E3770
	public static method __m2mep@?L_GetScreenDpiY@@$$J0YAHXZ;

	// Token: 0x04000071 RID: 113 RVA: 0x000E5B60 File Offset: 0x000E3760
	public static method __m2mep@?L_MemoryCopy@@$$J0YAPEAXPEAXPEBX_K@Z;

	// Token: 0x04000072 RID: 114 RVA: 0x000E5B50 File Offset: 0x000E3750
	public static method __m2mep@?L_MemoryMove@@$$J0YAXPEAXPEBX_K@Z;

	// Token: 0x04000073 RID: 115 RVA: 0x000E5B40 File Offset: 0x000E3740
	public static method __m2mep@?L_MemoryCompare@@$$J0YAHPEBX0_K@Z;

	// Token: 0x04000074 RID: 116 RVA: 0x000E5B30 File Offset: 0x000E3730
	public static method __m2mep@?L_MemoryCompareI@@$$J0YAHPEBX0_K@Z;

	// Token: 0x04000075 RID: 117 RVA: 0x000E5B20 File Offset: 0x000E3720
	public static method __m2mep@?L_MemorySet@@$$J0YAXPEAXH_K@Z;

	// Token: 0x04000076 RID: 118 RVA: 0x000E5B10 File Offset: 0x000E3710
	public static method __m2mep@?L_MemoryChr@@$$J0YAPEBXPEBXH_K@Z;

	// Token: 0x04000077 RID: 119 RVA: 0x000E5B00 File Offset: 0x000E3700
	public static method __m2mep@?L_GlobalAlloc@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x04000078 RID: 120 RVA: 0x000E5AF0 File Offset: 0x000E36F0
	public static method __m2mep@?L_GlobalAllocInit@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x04000079 RID: 121 RVA: 0x000E5AE0 File Offset: 0x000E36E0
	public static method __m2mep@?L_GlobalRealloc@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007A RID: 122 RVA: 0x000E5AD0 File Offset: 0x000E36D0
	public static method __m2mep@?L_GlobalFree@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x0400007B RID: 123 RVA: 0x000E5AC0 File Offset: 0x000E36C0
	public static method __m2mep@?L_LocalAlloc@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x0400007C RID: 124 RVA: 0x000E5AB0 File Offset: 0x000E36B0
	public static method __m2mep@?L_LocalAllocInit@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x0400007D RID: 125 RVA: 0x000E5AA0 File Offset: 0x000E36A0
	public static method __m2mep@?L_LocalRealloc@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007E RID: 126 RVA: 0x000E5A90 File Offset: 0x000E3690
	public static method __m2mep@?L_LocalReallocInit@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007F RID: 127 RVA: 0x000E5A80 File Offset: 0x000E3680
	public static method __m2mep@?L_LocalFree@@$$J0YAXPEAXHPEB_W@Z;

	// Token: 0x04000080 RID: 128 RVA: 0x000E5A70 File Offset: 0x000E3670
	public static method __m2mep@?L_OsAllocHandle@@$$J0YAPEAXI_KHPEB_W@Z;

	// Token: 0x04000081 RID: 129 RVA: 0x000E5A60 File Offset: 0x000E3660
	public static method __m2mep@?L_OsAllocHandleInit@@$$J0YAPEAXI_KHPEB_W@Z;

	// Token: 0x04000082 RID: 130 RVA: 0x000E5A50 File Offset: 0x000E3650
	public static method __m2mep@?L_OsReallocHandle@@$$J0YAPEAXPEAX_KIHPEB_W@Z;

	// Token: 0x04000083 RID: 131 RVA: 0x000E5A40 File Offset: 0x000E3640
	public static method __m2mep@?L_OsLockHandle@@$$J0YAPEAXPEAX@Z;

	// Token: 0x04000084 RID: 132 RVA: 0x000E5A30 File Offset: 0x000E3630
	public static method __m2mep@?L_OsUnlockHandle@@$$J0YAHPEAX@Z;

	// Token: 0x04000085 RID: 133 RVA: 0x000E5A20 File Offset: 0x000E3620
	public static method __m2mep@?L_OsFreeHandle@@$$J0YAPEAXPEAXHPEB_W@Z;

	// Token: 0x04000086 RID: 134 RVA: 0x000E5A10 File Offset: 0x000E3610
	public static method __m2mep@?L_ResourceLogStart@@$$J0YAXI@Z;

	// Token: 0x04000087 RID: 135 RVA: 0x000E5A00 File Offset: 0x000E3600
	public static method __m2mep@?L_ResourceLogStop@@$$J0YAXPEB_W@Z;

	// Token: 0x04000088 RID: 136 RVA: 0x000E59F0 File Offset: 0x000E35F0
	public static method __m2mep@?L_ResourceLog@@$$J0YAXW4RESOURCE_LOG_TYPE@@_KIIIHPEB_W@Z;

	// Token: 0x04000089 RID: 137 RVA: 0x000E59E0 File Offset: 0x000E35E0
	public static method __m2mep@?L_ResourceAdd@@$$J0YAXW4RESOURCE_TYPE@@PEAXHPEB_W@Z;

	// Token: 0x0400008A RID: 138 RVA: 0x000E59D0 File Offset: 0x000E35D0
	public static method __m2mep@?L_ResourceRemove@@$$J0YAXW4RESOURCE_TYPE@@PEAXHPEB_W@Z;

	// Token: 0x0400008B RID: 139 RVA: 0x000E59C0 File Offset: 0x000E35C0
	public static method __m2mep@?L_ResourceLeakDetect@@$$J0YAXH@Z;

	// Token: 0x0400008C RID: 140 RVA: 0x000E59B0 File Offset: 0x000E35B0
	public static method __m2mep@?L_ResourceLeakReport@@$$J0YAXPEB_W@Z;

	// Token: 0x0400008D RID: 141 RVA: 0x000E59A0 File Offset: 0x000E35A0
	public static method __m2mep@?L_Setlocale@@$$FYAPEADHPEBD@Z;

	// Token: 0x0400008E RID: 142 RVA: 0x000E5990 File Offset: 0x000E3590
	public static method __m2mep@?L_WinCreateDCA@@$$J0YAPEAUHDC__@@PEBD00PEBU_devicemodeA@@HPEB_W@Z;

	// Token: 0x0400008F RID: 143 RVA: 0x000E5980 File Offset: 0x000E3580
	public static method __m2mep@?L_WinCreateDCW@@$$J0YAPEAUHDC__@@PEB_W00PEBU_devicemodeW@@H0@Z;

	// Token: 0x04000090 RID: 144 RVA: 0x000E5970 File Offset: 0x000E3570
	public static method __m2mep@?L_WinCreateCompatibleDC@@$$J0YAPEAUHDC__@@PEAU1@HPEB_W@Z;

	// Token: 0x04000091 RID: 145 RVA: 0x000E5960 File Offset: 0x000E3560
	public static method __m2mep@?L_WinDeleteDC@@$$J0YAHPEAUHDC__@@HPEB_W@Z;

	// Token: 0x04000092 RID: 146 RVA: 0x000E5950 File Offset: 0x000E3550
	public static method __m2mep@?L_WinGetDC@@$$J0YAPEAUHDC__@@PEAUHWND__@@HPEB_W@Z;

	// Token: 0x04000093 RID: 147 RVA: 0x000E5940 File Offset: 0x000E3540
	public static method __m2mep@?L_WinGetDCEx@@$$J0YAPEAUHDC__@@PEAUHWND__@@PEAUHRGN__@@IHPEB_W@Z;

	// Token: 0x04000094 RID: 148 RVA: 0x000E5930 File Offset: 0x000E3530
	public static method __m2mep@?L_WinGetWindowDC@@$$J0YAPEAUHDC__@@PEAUHWND__@@HPEB_W@Z;

	// Token: 0x04000095 RID: 149 RVA: 0x000E5920 File Offset: 0x000E3520
	public static method __m2mep@?L_WinReleaseDC@@$$J0YAHPEAUHWND__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x04000096 RID: 150 RVA: 0x000E5910 File Offset: 0x000E3510
	public static method __m2mep@?L_WinDeleteObject@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x04000097 RID: 151 RVA: 0x000E5900 File Offset: 0x000E3500
	public static method __m2mep@?L_WinCreateBitmap@@$$J0YAPEAUHBITMAP__@@HHIIPEBXHPEB_W@Z;

	// Token: 0x04000098 RID: 152 RVA: 0x000E58F0 File Offset: 0x000E34F0
	public static method __m2mep@?L_WinCreateBitmapIndirect@@$$J0YAPEAUHBITMAP__@@PEBUtagBITMAP@@HPEB_W@Z;

	// Token: 0x04000099 RID: 153 RVA: 0x000E58E0 File Offset: 0x000E34E0
	public static method __m2mep@?L_WinCreateCompatibleBitmap@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@HHHPEB_W@Z;

	// Token: 0x0400009A RID: 154 RVA: 0x000E58D0 File Offset: 0x000E34D0
	public static method __m2mep@?L_WinCreateDIBitmap@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEBUtagBITMAPINFOHEADER@@IPEBXPEBUtagBITMAPINFO@@IHPEB_W@Z;

	// Token: 0x0400009B RID: 155 RVA: 0x000E58C0 File Offset: 0x000E34C0
	public static method __m2mep@?L_WinCreateDIBSection@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEBUtagBITMAPINFO@@IPEAPEAXPEAXIHPEB_W@Z;

	// Token: 0x0400009C RID: 156 RVA: 0x000E58B0 File Offset: 0x000E34B0
	public static method __m2mep@?L_WinLoadBitmapA@@$$J0YAPEAUHBITMAP__@@PEAUHINSTANCE__@@PEBDHPEB_W@Z;

	// Token: 0x0400009D RID: 157 RVA: 0x000E58A0 File Offset: 0x000E34A0
	public static method __m2mep@?L_WinLoadBitmapW@@$$J0YAPEAUHBITMAP__@@PEAUHINSTANCE__@@PEB_WH1@Z;

	// Token: 0x0400009E RID: 158 RVA: 0x000E5890 File Offset: 0x000E3490
	public static method __m2mep@?L_WinLoadImageA@@$$J0YAPEAXPEAUHINSTANCE__@@PEBDIHHIHPEB_W@Z;

	// Token: 0x0400009F RID: 159 RVA: 0x000E5880 File Offset: 0x000E3480
	public static method __m2mep@?L_WinLoadImageW@@$$J0YAPEAXPEAUHINSTANCE__@@PEB_WIHHIH1@Z;

	// Token: 0x040000A0 RID: 160 RVA: 0x000E5870 File Offset: 0x000E3470
	public static method __m2mep@?L_WinCreatePen@@$$J0YAPEAUHPEN__@@HHKHPEB_W@Z;

	// Token: 0x040000A1 RID: 161 RVA: 0x000E5860 File Offset: 0x000E3460
	public static method __m2mep@?L_WinCreatePenIndirect@@$$J0YAPEAUHPEN__@@PEBUtagLOGPEN@@HPEB_W@Z;

	// Token: 0x040000A2 RID: 162 RVA: 0x000E5850 File Offset: 0x000E3450
	public static method __m2mep@?L_WinExtCreatePen@@$$J0YAPEAUHPEN__@@IIPEBUtagLOGBRUSH@@IPEBIHPEB_W@Z;

	// Token: 0x040000A3 RID: 163 RVA: 0x000E5840 File Offset: 0x000E3440
	public static method __m2mep@?L_WinCreateBrushIndirect@@$$J0YAPEAUHBRUSH__@@PEBUtagLOGBRUSH@@HPEB_W@Z;

	// Token: 0x040000A4 RID: 164 RVA: 0x000E5830 File Offset: 0x000E3430
	public static method __m2mep@?L_WinCreateDIBPatternBrushPt@@$$J0YAPEAUHBRUSH__@@PEBXIHPEB_W@Z;

	// Token: 0x040000A5 RID: 165 RVA: 0x000E5820 File Offset: 0x000E3420
	public static method __m2mep@?L_WinCreateHatchBrush@@$$J0YAPEAUHBRUSH__@@HKHPEB_W@Z;

	// Token: 0x040000A6 RID: 166 RVA: 0x000E5810 File Offset: 0x000E3410
	public static method __m2mep@?L_WinCreatePatternBrush@@$$J0YAPEAUHBRUSH__@@PEAUHBITMAP__@@HPEB_W@Z;

	// Token: 0x040000A7 RID: 167 RVA: 0x000E5800 File Offset: 0x000E3400
	public static method __m2mep@?L_WinCreateSolidBrush@@$$J0YAPEAUHBRUSH__@@KHPEB_W@Z;

	// Token: 0x040000A8 RID: 168 RVA: 0x000E57F0 File Offset: 0x000E33F0
	public static method __m2mep@?L_WinCreatePalette@@$$J0YAPEAUHPALETTE__@@PEBUtagLOGPALETTE@@HPEB_W@Z;

	// Token: 0x040000A9 RID: 169 RVA: 0x000E57E0 File Offset: 0x000E33E0
	public static method __m2mep@?L_WinCreateFontA@@$$J0YAPEAUHFONT__@@HHHHHIIIIIIIIPEBDHPEB_W@Z;

	// Token: 0x040000AA RID: 170 RVA: 0x000E57D0 File Offset: 0x000E33D0
	public static method __m2mep@?L_WinCreateFontW@@$$J0YAPEAUHFONT__@@HHHHHIIIIIIIIPEB_WH0@Z;

	// Token: 0x040000AB RID: 171 RVA: 0x000E57C0 File Offset: 0x000E33C0
	public static method __m2mep@?L_WinCreateFontIndirectA@@$$J0YAPEAUHFONT__@@PEBUtagLOGFONTA@@HPEB_W@Z;

	// Token: 0x040000AC RID: 172 RVA: 0x000E57B0 File Offset: 0x000E33B0
	public static method __m2mep@?L_WinCreateFontIndirectW@@$$J0YAPEAUHFONT__@@PEBUtagLOGFONTW@@HPEB_W@Z;

	// Token: 0x040000AD RID: 173 RVA: 0x000E57A0 File Offset: 0x000E33A0
	public static method __m2mep@?L_WinCreateEllipticRgn@@$$J0YAPEAUHRGN__@@HHHHHPEB_W@Z;

	// Token: 0x040000AE RID: 174 RVA: 0x000E5790 File Offset: 0x000E3390
	public static method __m2mep@?L_WinCreateEllipticRgnIndirect@@$$J0YAPEAUHRGN__@@PEBUtagRECT@@HPEB_W@Z;

	// Token: 0x040000AF RID: 175 RVA: 0x000E5780 File Offset: 0x000E3380
	public static method __m2mep@?L_WinCreatePolygonRgn@@$$J0YAPEAUHRGN__@@PEBUtagPOINT@@HHHPEB_W@Z;

	// Token: 0x040000B0 RID: 176 RVA: 0x000E5770 File Offset: 0x000E3370
	public static method __m2mep@?L_WinCreatePolyPolygonRgn@@$$J0YAPEAUHRGN__@@PEBUtagPOINT@@PEBHHHHPEB_W@Z;

	// Token: 0x040000B1 RID: 177 RVA: 0x000E5760 File Offset: 0x000E3360
	public static method __m2mep@?L_WinCreateRectRgn@@$$J0YAPEAUHRGN__@@HHHHHPEB_W@Z;

	// Token: 0x040000B2 RID: 178 RVA: 0x000E5750 File Offset: 0x000E3350
	public static method __m2mep@?L_WinCreateRectRgnIndirect@@$$J0YAPEAUHRGN__@@PEBUtagRECT@@HPEB_W@Z;

	// Token: 0x040000B3 RID: 179 RVA: 0x000E5740 File Offset: 0x000E3340
	public static method __m2mep@?L_WinCreateRoundRectRgn@@$$J0YAPEAUHRGN__@@HHHHHHHPEB_W@Z;

	// Token: 0x040000B4 RID: 180 RVA: 0x000E5730 File Offset: 0x000E3330
	public static method __m2mep@?L_WinExtCreateRegion@@$$J0YAPEAUHRGN__@@PEBUtagXFORM@@IPEBU_RGNDATA@@HPEB_W@Z;

	// Token: 0x040000B5 RID: 181 RVA: 0x000E5720 File Offset: 0x000E3320
	public static method __m2mep@?L_WinPathToRegion@@$$J0YAPEAUHRGN__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000B6 RID: 182 RVA: 0x000E5710 File Offset: 0x000E3310
	public static method __m2mep@?L_WinCloseHandle@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x040000B7 RID: 183 RVA: 0x000E5700 File Offset: 0x000E3300
	public static method __m2mep@?L_WinCreateWindowExA@@$$J0YAPEAUHWND__@@IPEBD0IHHHHPEAU1@PEAUHMENU__@@PEAUHINSTANCE__@@PEAXHPEB_W@Z;

	// Token: 0x040000B8 RID: 184 RVA: 0x000E56F0 File Offset: 0x000E32F0
	public static method __m2mep@?L_WinCreateWindowExW@@$$J0YAPEAUHWND__@@IPEB_W0IHHHHPEAU1@PEAUHMENU__@@PEAUHINSTANCE__@@PEAXH0@Z;

	// Token: 0x040000B9 RID: 185 RVA: 0x000E56E0 File Offset: 0x000E32E0
	public static method __m2mep@?L_WinDestroyWindow@@$$J0YAHPEAUHWND__@@HPEB_W@Z;

	// Token: 0x040000BA RID: 186 RVA: 0x000E56D0 File Offset: 0x000E32D0
	public static method __m2mep@?L_WinCreateDialogIndirectParamA@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBUDLGTEMPLATE@@PEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BB RID: 187 RVA: 0x000E56C0 File Offset: 0x000E32C0
	public static method __m2mep@?L_WinCreateDialogIndirectParamW@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBUDLGTEMPLATE@@PEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BC RID: 188 RVA: 0x000E56B0 File Offset: 0x000E32B0
	public static method __m2mep@?L_WinCreateDialogParamA@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBDPEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BD RID: 189 RVA: 0x000E56A0 File Offset: 0x000E32A0
	public static method __m2mep@?L_WinCreateDialogParamW@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEB_WPEAU1@P6A_J2I_K_J@Z4H1@Z;

	// Token: 0x040000BE RID: 190 RVA: 0x000E5690 File Offset: 0x000E3290
	public static method __m2mep@?L_WinCreateFileA@@$$J0YAPEAXPEBDIIPEAU_SECURITY_ATTRIBUTES@@IIPEAXHPEB_W@Z;

	// Token: 0x040000BF RID: 191 RVA: 0x000E5680 File Offset: 0x000E3280
	public static method __m2mep@?L_WinCreateFileW@@$$J0YAPEAXPEB_WIIPEAU_SECURITY_ATTRIBUTES@@IIPEAXH0@Z;

	// Token: 0x040000C0 RID: 192 RVA: 0x000E5670 File Offset: 0x000E3270
	public static method __m2mep@?L_WinCreateFileMappingA@@$$J0YAPEAXPEAXPEAU_SECURITY_ATTRIBUTES@@IIIPEBDHPEB_W@Z;

	// Token: 0x040000C1 RID: 193 RVA: 0x000E5660 File Offset: 0x000E3260
	public static method __m2mep@?L_WinCreateFileMappingW@@$$J0YAPEAXPEAXPEAU_SECURITY_ATTRIBUTES@@IIIPEB_WH2@Z;

	// Token: 0x040000C2 RID: 194 RVA: 0x000E5650 File Offset: 0x000E3250
	public static method __m2mep@?L_WinCloseEnhMetaFile@@$$J0YAPEAUHENHMETAFILE__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000C3 RID: 195 RVA: 0x000E5640 File Offset: 0x000E3240
	public static method __m2mep@?L_WinCopyEnhMetaFileA@@$$J0YAPEAUHENHMETAFILE__@@PEAU1@PEBDHPEB_W@Z;

	// Token: 0x040000C4 RID: 196 RVA: 0x000E5630 File Offset: 0x000E3230
	public static method __m2mep@?L_WinCopyEnhMetaFileW@@$$J0YAPEAUHENHMETAFILE__@@PEAU1@PEB_WH1@Z;

	// Token: 0x040000C5 RID: 197 RVA: 0x000E5620 File Offset: 0x000E3220
	public static method __m2mep@?L_WinCreateEnhMetaFileA@@$$J0YAPEAUHDC__@@PEAU1@PEBDPEBUtagRECT@@1HPEB_W@Z;

	// Token: 0x040000C6 RID: 198 RVA: 0x000E5610 File Offset: 0x000E3210
	public static method __m2mep@?L_WinCreateEnhMetaFileW@@$$J0YAPEAUHDC__@@PEAU1@PEB_WPEBUtagRECT@@1H1@Z;

	// Token: 0x040000C7 RID: 199 RVA: 0x000E5600 File Offset: 0x000E3200
	public static method __m2mep@?L_WinDeleteEnhMetaFile@@$$J0YAHPEAUHENHMETAFILE__@@HPEB_W@Z;

	// Token: 0x040000C8 RID: 200 RVA: 0x000E55F0 File Offset: 0x000E31F0
	public static method __m2mep@?L_WinGetEnhMetaFileA@@$$J0YAPEAUHENHMETAFILE__@@PEBDHPEB_W@Z;

	// Token: 0x040000C9 RID: 201 RVA: 0x000E55E0 File Offset: 0x000E31E0
	public static method __m2mep@?L_WinGetEnhMetaFileW@@$$J0YAPEAUHENHMETAFILE__@@PEB_WH0@Z;

	// Token: 0x040000CA RID: 202 RVA: 0x000E55D0 File Offset: 0x000E31D0
	public static method __m2mep@?L_WinCloseMetaFile@@$$J0YAPEAUHMETAFILE__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000CB RID: 203 RVA: 0x000E55C0 File Offset: 0x000E31C0
	public static method __m2mep@?L_WinCopyMetaFileA@@$$J0YAPEAUHMETAFILE__@@PEAU1@PEBDHPEB_W@Z;

	// Token: 0x040000CC RID: 204 RVA: 0x000E55B0 File Offset: 0x000E31B0
	public static method __m2mep@?L_WinCopyMetaFileW@@$$J0YAPEAUHMETAFILE__@@PEAU1@PEB_WH1@Z;

	// Token: 0x040000CD RID: 205 RVA: 0x000E55A0 File Offset: 0x000E31A0
	public static method __m2mep@?L_WinCreateMetaFileA@@$$J0YAPEAUHDC__@@PEBDHPEB_W@Z;

	// Token: 0x040000CE RID: 206 RVA: 0x000E5590 File Offset: 0x000E3190
	public static method __m2mep@?L_WinCreateMetaFileW@@$$J0YAPEAUHDC__@@PEB_WH0@Z;

	// Token: 0x040000CF RID: 207 RVA: 0x000E5580 File Offset: 0x000E3180
	public static method __m2mep@?L_WinDeleteMetaFile@@$$J0YAHPEAUHMETAFILE__@@HPEB_W@Z;

	// Token: 0x040000D0 RID: 208 RVA: 0x000E5570 File Offset: 0x000E3170
	public static method __m2mep@?L_WinGetMetaFileA@@$$J0YAPEAUHMETAFILE__@@PEBDHPEB_W@Z;

	// Token: 0x040000D1 RID: 209 RVA: 0x000E5560 File Offset: 0x000E3160
	public static method __m2mep@?L_WinGetMetaFileW@@$$J0YAPEAUHMETAFILE__@@PEB_WH0@Z;

	// Token: 0x040000D2 RID: 210 RVA: 0x000E5550 File Offset: 0x000E3150
	public static method __m2mep@?L_WinSetMetaFileBitsEx@@$$J0YAPEAUHMETAFILE__@@IPEBEHPEB_W@Z;

	// Token: 0x040000D3 RID: 211 RVA: 0x000E5540 File Offset: 0x000E3140
	public static method __m2mep@?L_WinSetEnhMetaFileBits@@$$J0YAPEAUHENHMETAFILE__@@IPEBEHPEB_W@Z;

	// Token: 0x040000D4 RID: 212 RVA: 0x000E5530 File Offset: 0x000E3130
	public static method __m2mep@?L_WinCreateThread@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@_KP6AKPEAX@Z2KPEAKHPEB_W@Z;

	// Token: 0x040000D5 RID: 213 RVA: 0x000E5520 File Offset: 0x000E3120
	public static method __m2mep@?L_WinCreateEventA@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HHPEBDHPEB_W@Z;

	// Token: 0x040000D6 RID: 214 RVA: 0x000E5510 File Offset: 0x000E3110
	public static method __m2mep@?L_WinCreateEventW@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HHPEB_WH1@Z;

	// Token: 0x040000D7 RID: 215 RVA: 0x000E5500 File Offset: 0x000E3100
	public static method __m2mep@?L_WinCreateMutexA@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HPEBDHPEB_W@Z;

	// Token: 0x040000D8 RID: 216 RVA: 0x000E54F0 File Offset: 0x000E30F0
	public static method __m2mep@?L_WinCreateMutexW@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HPEB_WH1@Z;

	// Token: 0x040000D9 RID: 217 RVA: 0x000E54E0 File Offset: 0x000E30E0
	public static method __m2mep@?L_WinDuplicateHandle@@$$J0YAHPEAX00PEAPEAXIHIHPEB_W@Z;

	// Token: 0x040000DA RID: 218 RVA: 0x000E54D0 File Offset: 0x000E30D0
	public static method __m2mep@?L_LeadThreadCreateAndRun@@$$FYAHPEAU_LEAD_THREAD_DATA@@@Z;

	// Token: 0x040000DB RID: 219 RVA: 0x000E54C0 File Offset: 0x000E30C0
	public static method __m2mep@?L_HeapInit@@$$FYAPEAU_HEAPDESC@@_K@Z;

	// Token: 0x040000DC RID: 220 RVA: 0x000E54B0 File Offset: 0x000E30B0
	public static method __m2mep@?L_HeapTerm@@$$FYAXPEAU_HEAPDESC@@@Z;

	// Token: 0x040000DD RID: 221 RVA: 0x000E54A0 File Offset: 0x000E30A0
	public static method __m2mep@?L_HeapFree@@$$FYAXPEAU_HEAPDESC@@_K@Z;

	// Token: 0x040000DE RID: 222 RVA: 0x000E5490 File Offset: 0x000E3090
	public static method __m2mep@?L_CalcConvertSize@@$$FYAIHHHH@Z;

	// Token: 0x040000DF RID: 223 RVA: 0x000E5480 File Offset: 0x000E3080
	public static method __m2mep@?L_CompareBitmapToPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E0 RID: 224 RVA: 0x000E5470 File Offset: 0x000E3070
	public static method __m2mep@?L_CopyGrayParams@@$$FYAHPEAU_BITMAPHANDLE@@0H@Z;

	// Token: 0x040000E1 RID: 225 RVA: 0x000E5460 File Offset: 0x000E3060
	public static method __m2mep@?L_CopyPlaybackParms@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x040000E2 RID: 226 RVA: 0x000E5450 File Offset: 0x000E3050
	public static method __m2mep@?L_CosValue@@$$FYAHH@Z;

	// Token: 0x040000E3 RID: 227 RVA: 0x000E5440 File Offset: 0x000E3040
	public static method __m2mep@?L_CreateBitmapFixedPalette@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000E4 RID: 228 RVA: 0x000E5430 File Offset: 0x000E3030
	public static method __m2mep@?L_CreateBitmapGrayPalette@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000E5 RID: 229 RVA: 0x000E5420 File Offset: 0x000E3020
	public static method __m2mep@?L_CreateFixedPalette@@$$FYAPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E6 RID: 230 RVA: 0x000E5410 File Offset: 0x000E3010
	public static method __m2mep@?L_CreateGrayPalette@@$$FYAPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E7 RID: 231 RVA: 0x000E5400 File Offset: 0x000E3000
	public static method __m2mep@?L_CreatePalette@@$$FYAPEAXPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E8 RID: 232 RVA: 0x000E53F0 File Offset: 0x000E2FF0
	public static method __m2mep@?L_SetBitmapNewPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@H@Z;

	// Token: 0x040000E9 RID: 233 RVA: 0x000E53E0 File Offset: 0x000E2FE0
	public static method __m2mep@?L_CreateNewPalette@@$$FYAPEAUtagRGBQUAD@@PEAU1@I@Z;

	// Token: 0x040000EA RID: 234 RVA: 0x000E53D0 File Offset: 0x000E2FD0
	public static method __m2mep@?L_CreateSystemPalette@@$$FYAPEAUHPALETTE__@@XZ;

	// Token: 0x040000EB RID: 235 RVA: 0x000E53C0 File Offset: 0x000E2FC0
	public static method __m2mep@?L_GetNearestPaletteIndex@@$$FYAIPEAU_BITMAPHANDLE@@K@Z;

	// Token: 0x040000EC RID: 236 RVA: 0x000E53B0 File Offset: 0x000E2FB0
	public static method __m2mep@?L_DupBitmapNewDim@@$$FYAHPEAU_BITMAPHANDLE@@0IHHHI@Z;

	// Token: 0x040000ED RID: 237 RVA: 0x000E53A0 File Offset: 0x000E2FA0
	public static method __m2mep@?L_FilterIO@@$$FYAXPEAP6APEAUL_HFILE__@@PEA_WHHPEAX@ZPEAP6AIPEAU1@PEAEI1@Z5PEAP6A_J3_JH1@ZPEAP6AH31@ZPEAPEAX9999@Z;

	// Token: 0x040000EE RID: 238 RVA: 0x000E5390 File Offset: 0x000E2F90
	public static method __m2mep@?L_GetFilterIOData@@$$FYAXPEAPEAX0000@Z;

	// Token: 0x040000EF RID: 239 RVA: 0x000E5380 File Offset: 0x000E2F80
	public static method __m2mep@?L_FindPaletteIndex@@$$FYAIPEAUtagRGBQUAD@@IIII@Z;

	// Token: 0x040000F0 RID: 240 RVA: 0x000E5370 File Offset: 0x000E2F70
	public static method __m2mep@?L_FlipCompressedBuffer@@$$FYAHPEAG0I@Z;

	// Token: 0x040000F1 RID: 241 RVA: 0x000E5360 File Offset: 0x000E2F60
	public static method __m2mep@?L_FreeDuplicateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040000F2 RID: 242 RVA: 0x000E5350 File Offset: 0x000E2F50
	public static method __m2mep@?L_FreeGrayParams@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000F3 RID: 243 RVA: 0x000E5340 File Offset: 0x000E2F40
	public static method __m2mep@?L_Get1BitOnTable@@$$FYAPEAEXZ;

	// Token: 0x040000F4 RID: 244 RVA: 0x000E5330 File Offset: 0x000E2F30
	public static method __m2mep@?L_GetBitmapColorCountExt@@$$FYAHPEAU_BITMAPHANDLE@@PEAIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000F5 RID: 245 RVA: 0x000E5320 File Offset: 0x000E2F20
	public static method __m2mep@?L_GetChangeViewPerspectiveParams@@$$FYAHHHPEAH0@Z;

	// Token: 0x040000F6 RID: 246 RVA: 0x000E5310 File Offset: 0x000E2F10
	public static method __m2mep@?L_ChangeRectViewPerspective@@$$FYAHHHHHPEAX@Z;

	// Token: 0x040000F7 RID: 247 RVA: 0x000E5300 File Offset: 0x000E2F00
	public static method __m2mep@?L_GetDefaultXResolution@@$$FYAHXZ;

	// Token: 0x040000F8 RID: 248 RVA: 0x000E52F0 File Offset: 0x000E2EF0
	public static method __m2mep@?L_GetDefaultYResolution@@$$FYAHXZ;

	// Token: 0x040000F9 RID: 249 RVA: 0x000E52E0 File Offset: 0x000E2EE0
	public static method __m2mep@?L_GetGrayParams@@$$FYAXHHHHPEAHPEAI0@Z;

	// Token: 0x040000FA RID: 250 RVA: 0x000E52D0 File Offset: 0x000E2ED0
	public static method __m2mep@?L_GetPaletteEntries@@$$FYAIPEAUHPALETTE__@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000FB RID: 251 RVA: 0x000E52C0 File Offset: 0x000E2EC0
	public static method __m2mep@?L_GetBitmapPaletteEntries@@$$FYAIPEAU_BITMAPHANDLE@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000FC RID: 252 RVA: 0x000E52B0 File Offset: 0x000E2EB0
	public static method __m2mep@?L_GetPaletteSize@@$$FYAIPEAUHPALETTE__@@@Z;

	// Token: 0x040000FD RID: 253 RVA: 0x000E52A0 File Offset: 0x000E2EA0
	public static method __m2mep@?L_GrowBitmapHeap@@$$FYAHPEAU_BITMAPHANDLE@@_K@Z;

	// Token: 0x040000FE RID: 254 RVA: 0x000E5290 File Offset: 0x000E2E90
	public static method __m2mep@?L_InitGrayParams@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000FF RID: 255 RVA: 0x000E5280 File Offset: 0x000E2E80
	public static method __m2mep@?L_IntChangeBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@0IHI@Z;

	// Token: 0x04000100 RID: 256 RVA: 0x000E5270 File Offset: 0x000E2E70
	public static method __m2mep@?L_IntFlipBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000101 RID: 257 RVA: 0x000E5260 File Offset: 0x000E2E60
	public static method __m2mep@?L_IntGetFixedPalette@@$$FYAPEAUtagRGBQUAD@@H@Z;

	// Token: 0x04000102 RID: 258 RVA: 0x000E5250 File Offset: 0x000E2E50
	public static method __m2mep@?L_IntGetNetscapePalette@@$$FYAPEAUtagRGBQUAD@@XZ;

	// Token: 0x04000103 RID: 259 RVA: 0x000E5240 File Offset: 0x000E2E40
	public static method __m2mep@?L_IntReverseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000104 RID: 260 RVA: 0x000E5230 File Offset: 0x000E2E30
	public static method __m2mep@?L_IntRotateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HIKHHMM@Z;

	// Token: 0x04000105 RID: 261 RVA: 0x000E5220 File Offset: 0x000E2E20
	public static method __m2mep@?L_IntFlipBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000106 RID: 262 RVA: 0x000E5210 File Offset: 0x000E2E10
	public static method __m2mep@?L_IntRotateBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000107 RID: 263 RVA: 0x000E5200 File Offset: 0x000E2E00
	public static method __m2mep@?L_IntReverseBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000108 RID: 264 RVA: 0x000E51F0 File Offset: 0x000E2DF0
	public static method __m2mep@?L_MirrorLine@@$$FYAHPEAEIH@Z;

	// Token: 0x04000109 RID: 265 RVA: 0x000E51E0 File Offset: 0x000E2DE0
	public static method __m2mep@?L_MirrorFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x0400010A RID: 266 RVA: 0x000E51D0 File Offset: 0x000E2DD0
	public static method __m2mep@?L_MirrorCompressedBuffer@@$$FYAHPEAG0I@Z;

	// Token: 0x0400010B RID: 267 RVA: 0x000E51C0 File Offset: 0x000E2DC0
	public static method __m2mep@?L_OsClose@@$$FYAHPEAUL_HFILE__@@PEAX@Z;

	// Token: 0x0400010C RID: 268 RVA: 0x000E51B0 File Offset: 0x000E2DB0
	public static method __m2mep@?L_OsCreat@@$$FYAPEAUL_HFILE__@@PEA_WH@Z;

	// Token: 0x0400010D RID: 269 RVA: 0x000E51A0 File Offset: 0x000E2DA0
	public static method __m2mep@?L_OsDelete@@$$FYAHPEA_W@Z;

	// Token: 0x0400010E RID: 270 RVA: 0x000E5190 File Offset: 0x000E2D90
	public static method __m2mep@?L_OsSetFileSize@@$$FYAHPEAUL_HFILE__@@_K@Z;

	// Token: 0x0400010F RID: 271 RVA: 0x000E5180 File Offset: 0x000E2D80
	public static method __m2mep@?L_OsGetTempName@@$$FYAHPEA_W@Z;

	// Token: 0x04000110 RID: 272 RVA: 0x000E5170 File Offset: 0x000E2D70
	public static method __m2mep@?L_OsOpen@@$$FYAPEAUL_HFILE__@@PEA_WHHPEAX@Z;

	// Token: 0x04000111 RID: 273 RVA: 0x000E5160 File Offset: 0x000E2D60
	public static method __m2mep@?L_OsRead@@$$FYAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000112 RID: 274 RVA: 0x000E5150 File Offset: 0x000E2D50
	public static method __m2mep@?L_OsReadBig@@$$FYA_KPEAUL_HFILE__@@PEAE_KPEAX@Z;

	// Token: 0x04000113 RID: 275 RVA: 0x000E5140 File Offset: 0x000E2D40
	public static method __m2mep@?L_OsSeek@@$$FYA_JPEAUL_HFILE__@@_JHPEAX@Z;

	// Token: 0x04000114 RID: 276 RVA: 0x000E5130 File Offset: 0x000E2D30
	public static method __m2mep@?L_OsWrite@@$$FYAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000115 RID: 277 RVA: 0x000E5120 File Offset: 0x000E2D20
	public static method __m2mep@?L_OsWriteBig@@$$FYA_KPEAUL_HFILE__@@PEAE_KPEAX@Z;

	// Token: 0x04000116 RID: 278 RVA: 0x000E5110 File Offset: 0x000E2D10
	public static method __m2mep@?L_PutBitmapRowSegments@@$$FYAHPEAU_BITMAPHANDLE@@PEAEHHPEAIIH@Z;

	// Token: 0x04000117 RID: 279 RVA: 0x000E5100 File Offset: 0x000E2D00
	public static method __m2mep@?L_RedirectedClose@@$$FYAHPEAUL_HFILE__@@@Z;

	// Token: 0x04000118 RID: 280 RVA: 0x000E50F0 File Offset: 0x000E2CF0
	public static method __m2mep@?L_RedirectedOpen@@$$FYAPEAUL_HFILE__@@PEA_WHH@Z;

	// Token: 0x04000119 RID: 281 RVA: 0x000E50E0 File Offset: 0x000E2CE0
	public static method __m2mep@?L_RedirectedRead@@$$FYAIPEAUL_HFILE__@@PEAEI@Z;

	// Token: 0x0400011A RID: 282 RVA: 0x000E50D0 File Offset: 0x000E2CD0
	public static method __m2mep@?L_RedirectedReadBig@@$$FYA_KPEAUL_HFILE__@@PEAE_K@Z;

	// Token: 0x0400011B RID: 283 RVA: 0x000E50C0 File Offset: 0x000E2CC0
	public static method __m2mep@?L_RedirectedSeek@@$$FYA_JPEAUL_HFILE__@@_JH@Z;

	// Token: 0x0400011C RID: 284 RVA: 0x000E50B0 File Offset: 0x000E2CB0
	public static method __m2mep@?L_RedirectedWrite@@$$FYAIPEAUL_HFILE__@@PEAEI@Z;

	// Token: 0x0400011D RID: 285 RVA: 0x000E50A0 File Offset: 0x000E2CA0
	public static method __m2mep@?L_RedirectedWriteBig@@$$FYA_KPEAUL_HFILE__@@PEAE_K@Z;

	// Token: 0x0400011E RID: 286 RVA: 0x000E5090 File Offset: 0x000E2C90
	public static method __m2mep@?L_CopyFile@@$$FYAHPEA_W0H@Z;

	// Token: 0x0400011F RID: 287 RVA: 0x000E5080 File Offset: 0x000E2C80
	public static method __m2mep@?L_OsGetLastError@@$$FYAHH@Z;

	// Token: 0x04000120 RID: 288 RVA: 0x000E5070 File Offset: 0x000E2C70
	public static method __m2mep@?L_ResampleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000121 RID: 289 RVA: 0x000E5060 File Offset: 0x000E2C60
	public static method __m2mep@?L_ResampleBitmapInt@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000122 RID: 290 RVA: 0x000E5050 File Offset: 0x000E2C50
	public static method __m2mep@?L_BicubicResampleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000123 RID: 291 RVA: 0x000E5040 File Offset: 0x000E2C40
	public static method __m2mep@?L_BicubicResampleBitmapInt@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000124 RID: 292 RVA: 0x000E5030 File Offset: 0x000E2C30
	public static method __m2mep@?L_RotateBuffer90@@$$FYAHPEAE0HIII@Z;

	// Token: 0x04000125 RID: 293 RVA: 0x000E5020 File Offset: 0x000E2C20
	public static method __m2mep@?L_RotateBuffer180@@$$FYAHPEAE0III@Z;

	// Token: 0x04000126 RID: 294 RVA: 0x000E5010 File Offset: 0x000E2C10
	public static method __m2mep@?L_TrimBitmapHeap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000127 RID: 295 RVA: 0x000E5000 File Offset: 0x000E2C00
	public static method __m2mep@?L_SetDefaultXResolution@@$$FYAHH@Z;

	// Token: 0x04000128 RID: 296 RVA: 0x000E4FF0 File Offset: 0x000E2BF0
	public static method __m2mep@?L_SetDefaultYResolution@@$$FYAHH@Z;

	// Token: 0x04000129 RID: 297 RVA: 0x000E4FE0 File Offset: 0x000E2BE0
	public static method __m2mep@?L_SetPaletteEntries@@$$FYAIPEAUHPALETTE__@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x0400012A RID: 298 RVA: 0x000E4FD0 File Offset: 0x000E2BD0
	public static method __m2mep@?L_SinValue@@$$FYAHH@Z;

	// Token: 0x0400012B RID: 299 RVA: 0x000E4FC0 File Offset: 0x000E2BC0
	public static method __m2mep@?L_SQRT@@$$FYAII@Z;

	// Token: 0x0400012C RID: 300 RVA: 0x000E4FB0 File Offset: 0x000E2BB0
	public static method __m2mep@?L_StartDitheringExt@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@IHPEAI@Z;

	// Token: 0x0400012D RID: 301 RVA: 0x000E4FA0 File Offset: 0x000E2BA0
	public static method __m2mep@?L_ReverseGetResizedScanLine@@$$FYAXHIHHHHPEAE0HHH@Z;

	// Token: 0x0400012E RID: 302 RVA: 0x000E4F90 File Offset: 0x000E2B90
	public static method __m2mep@?L_GetResizedScanLine@@$$FYAXHIHHHHPEAE0HHH@Z;

	// Token: 0x0400012F RID: 303 RVA: 0x000E4F80 File Offset: 0x000E2B80
	public static method __m2mep@?L_IsGrayScalePalette@@$$FYAHPEAUtagRGBQUAD@@I@Z;

	// Token: 0x04000130 RID: 304 RVA: 0x000E4F70 File Offset: 0x000E2B70
	public static method __m2mep@?L_RotateBitmap90@@$$FYAHPEAU_BITMAPHANDLE@@HHH@Z;

	// Token: 0x04000131 RID: 305 RVA: 0x000E4F60 File Offset: 0x000E2B60
	public static method __m2mep@?L_GetDefaultDithering@@$$FYAIXZ;

	// Token: 0x04000132 RID: 306 RVA: 0x000E4F50 File Offset: 0x000E2B50
	public static method __m2mep@?L_StartRedirectToBuffer@@$$FYAHPEAPEAXPEAPEAUL_HFILE__@@IPEAE_K@Z;

	// Token: 0x04000133 RID: 307 RVA: 0x000E4F40 File Offset: 0x000E2B40
	public static method __m2mep@?L_StopRedirectToBuffer@@$$FYAHPEAXPEAPEAEPEA_K@Z;

	// Token: 0x04000134 RID: 308 RVA: 0x000E4F30 File Offset: 0x000E2B30
	public static method __m2mep@?L_UpdateBitmapSize@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000135 RID: 309 RVA: 0x000E4F20 File Offset: 0x000E2B20
	public static method __m2mep@?L_CreateBitmapListOptPal@@$$FYAHPEAUHBITMAPLIST__@@PEAUtagRGBQUAD@@PEAIPEAPEAIPEAH@Z;

	// Token: 0x04000136 RID: 310 RVA: 0x000E4F10 File Offset: 0x000E2B10
	public static method __m2mep@?L_TlsAlloc@@$$FYAIXZ;

	// Token: 0x04000137 RID: 311 RVA: 0x000E4F00 File Offset: 0x000E2B00
	public static method __m2mep@?L_TlsSetValue@@$$FYAHIPEAX@Z;

	// Token: 0x04000138 RID: 312 RVA: 0x000E4EF0 File Offset: 0x000E2AF0
	public static method __m2mep@?L_TlsGetValue@@$$FYAPEAXI@Z;

	// Token: 0x04000139 RID: 313 RVA: 0x000E4EE0 File Offset: 0x000E2AE0
	public static method __m2mep@?L_TlsFree@@$$FYAHI@Z;

	// Token: 0x0400013A RID: 314 RVA: 0x000E4ED0 File Offset: 0x000E2AD0
	public static method __m2mep@?L_DeleteLeadRgn@@$$FYAHPEAX@Z;

	// Token: 0x0400013B RID: 315 RVA: 0x000E4EC0 File Offset: 0x000E2AC0
	public static method __m2mep@?L_KrnSizeBitmapRgn@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x0400013C RID: 316 RVA: 0x000E4EB0 File Offset: 0x000E2AB0
	public static method __m2mep@?L_GetDisDispatch@@$$FYAHPEAX@Z;

	// Token: 0x0400013D RID: 317 RVA: 0x000E4EA0 File Offset: 0x000E2AA0
	public static method __m2mep@?L_SetDisDispatch@@$$FYAHPEAX@Z;

	// Token: 0x0400013E RID: 318 RVA: 0x000E4E90 File Offset: 0x000E2A90
	public static method __m2mep@?L_ResetDisDispatch@@$$FYAXXZ;

	// Token: 0x0400013F RID: 319 RVA: 0x000E4E80 File Offset: 0x000E2A80
	public static method __m2mep@?L_SetRowAlphaValues@@$$FYAXHPEAEIG@Z;

	// Token: 0x04000140 RID: 320 RVA: 0x000E4E70 File Offset: 0x000E2A70
	public static method __m2mep@?L_ConvertToPremultipliedAlpha@@$$FYAXHPEAEI@Z;

	// Token: 0x04000141 RID: 321 RVA: 0x000E4E60 File Offset: 0x000E2A60
	public static method __m2mep@?L_ConvertFromPremultipliedAlpha@@$$FYAXHPEAEI@Z;

	// Token: 0x04000142 RID: 322 RVA: 0x000E4E50 File Offset: 0x000E2A50
	public static method __m2mep@?L_AccessBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000143 RID: 323 RVA: 0x000E4E40 File Offset: 0x000E2A40
	public static method __m2mep@?L_AllocateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000144 RID: 324 RVA: 0x000E4E30 File Offset: 0x000E2A30
	public static method __m2mep@?L_ChangeBitmapHeight@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000145 RID: 325 RVA: 0x000E4E20 File Offset: 0x000E2A20
	public static method __m2mep@?L_ChangeBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@0IH@Z;

	// Token: 0x04000146 RID: 326 RVA: 0x000E4E10 File Offset: 0x000E2A10
	public static method __m2mep@?L_ChangeFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x04000147 RID: 327 RVA: 0x000E4E00 File Offset: 0x000E2A00
	public static method __m2mep@?L_ChangeToDIB@@$$FYAPEAXPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000148 RID: 328 RVA: 0x000E4DF0 File Offset: 0x000E29F0
	public static method __m2mep@?L_ClearBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000149 RID: 329 RVA: 0x000E4DE0 File Offset: 0x000E29E0
	public static method __m2mep@?L_ClearNegativePixels@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400014A RID: 330 RVA: 0x000E4DD0 File Offset: 0x000E29D0
	public static method __m2mep@?L_ColorResBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0IHIPEAUtagRGBQUAD@@PEAUHPALETTE__@@IP6AH0PEAEHPEAX@Z4@Z;

	// Token: 0x0400014B RID: 331 RVA: 0x000E4DC0 File Offset: 0x000E29C0
	public static method __m2mep@?L_ColorResBitmapList@@$$FYAHPEAUHBITMAPLIST__@@HIPEAUtagRGBQUAD@@PEAUHPALETTE__@@I@Z;

	// Token: 0x0400014C RID: 332 RVA: 0x000E4DB0 File Offset: 0x000E29B0
	public static method __m2mep@?L_ColorResBitmapListExt@@$$FYAHPEAUHBITMAPLIST__@@HIPEAUtagRGBQUAD@@PEAUHPALETTE__@@IP6AHPEAU_BITMAPHANDLE@@PEAEIIHPEAX@Z5@Z;

	// Token: 0x0400014D RID: 333 RVA: 0x000E4DA0 File Offset: 0x000E29A0
	public static method __m2mep@?L_CompressRow@@$$FYAHPEAGPEAEHH@Z;

	// Token: 0x0400014E RID: 334 RVA: 0x000E4D90 File Offset: 0x000E2990
	public static method __m2mep@?L_CompressRows@@$$FYAHPEAGPEAEII@Z;

	// Token: 0x0400014F RID: 335 RVA: 0x000E4D80 File Offset: 0x000E2980
	public static method __m2mep@?L_ConvertBuffer@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1@Z;

	// Token: 0x04000150 RID: 336 RVA: 0x000E4D70 File Offset: 0x000E2970
	public static method __m2mep@?L_ConvertBufferExt@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1IHH@Z;

	// Token: 0x04000151 RID: 337 RVA: 0x000E4D60 File Offset: 0x000E2960
	public static method __m2mep@?L_ConvertBufferExt2@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1PEAUtagL_RGBQUAD16@@2IHH@Z;

	// Token: 0x04000152 RID: 338 RVA: 0x000E4D50 File Offset: 0x000E2950
	public static method __m2mep@?L_ConvertBufferExt3@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1PEAUtagL_RGBQUAD16@@2IHHK@Z;

	// Token: 0x04000153 RID: 339 RVA: 0x000E4D40 File Offset: 0x000E2940
	public static method __m2mep@?L_ConvertFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAUtagBITMAPINFO@@PEAE@Z;

	// Token: 0x04000154 RID: 340 RVA: 0x000E4D30 File Offset: 0x000E2930
	public static method __m2mep@?L_ConvertToDIB@@$$FYAPEAXPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000155 RID: 341 RVA: 0x000E4D20 File Offset: 0x000E2920
	public static method __m2mep@?L_CopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000156 RID: 342 RVA: 0x000E4D10 File Offset: 0x000E2910
	public static method __m2mep@?L_CopyBitmap2@@$$FYAHPEAU_BITMAPHANDLE@@0II@Z;

	// Token: 0x04000157 RID: 343 RVA: 0x000E4D00 File Offset: 0x000E2900
	public static method __m2mep@?L_CopyBitmapData@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x04000158 RID: 344 RVA: 0x000E4CF0 File Offset: 0x000E28F0
	public static method __m2mep@?L_CopyBitmapHandle@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000159 RID: 345 RVA: 0x000E4CE0 File Offset: 0x000E28E0
	public static method __m2mep@?L_CopyBitmapListItems@@$$FYAHPEAPEAUHBITMAPLIST__@@PEAU1@II@Z;

	// Token: 0x0400015A RID: 346 RVA: 0x000E4CD0 File Offset: 0x000E28D0
	public static method __m2mep@?L_CopyBitmapRect@@$$FYAHPEAU_BITMAPHANDLE@@0IHHII@Z;

	// Token: 0x0400015B RID: 347 RVA: 0x000E4CC0 File Offset: 0x000E28C0
	public static method __m2mep@?L_CopyBitmapRect2@@$$FYAHPEAU_BITMAPHANDLE@@0IHHIII@Z;

	// Token: 0x0400015C RID: 348 RVA: 0x000E4CB0 File Offset: 0x000E28B0
	public static method __m2mep@?L_CreateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IIIIIIPEAUtagRGBQUAD@@IPEAE_K@Z;

	// Token: 0x0400015D RID: 349 RVA: 0x000E4CA0 File Offset: 0x000E28A0
	public static method __m2mep@?L_VersionInfo@@$$FYAHPEAU_VERSIONINFO@@I@Z;

	// Token: 0x0400015E RID: 350 RVA: 0x000E4C90 File Offset: 0x000E2890
	public static method __m2mep@?L_CreateBitmapList@@$$FYAHPEAPEAUHBITMAPLIST__@@@Z;

	// Token: 0x0400015F RID: 351 RVA: 0x000E4C80 File Offset: 0x000E2880
	public static method __m2mep@?L_CreateUserMatchTable@@$$FYAPEAIPEAUtagRGBQUAD@@I@Z;

	// Token: 0x04000160 RID: 352 RVA: 0x000E4C70 File Offset: 0x000E2870
	public static method __m2mep@?L_DefaultDithering@@$$FYAHI@Z;

	// Token: 0x04000161 RID: 353 RVA: 0x000E4C60 File Offset: 0x000E2860
	public static method __m2mep@?L_DeleteBitmapListItems@@$$FYAHPEAUHBITMAPLIST__@@II@Z;

	// Token: 0x04000162 RID: 354 RVA: 0x000E4C50 File Offset: 0x000E2850
	public static method __m2mep@?L_DestroyBitmapList@@$$FYAHPEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000163 RID: 355 RVA: 0x000E4C40 File Offset: 0x000E2840
	public static method __m2mep@?L_DitherLine@@$$FYAHPEAU_BITMAPHANDLE@@PEAE1@Z;

	// Token: 0x04000164 RID: 356 RVA: 0x000E4C30 File Offset: 0x000E2830
	public static method __m2mep@?L_CopyBitmapPalette@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x04000165 RID: 357 RVA: 0x000E4C20 File Offset: 0x000E2820
	public static method __m2mep@?L_DupBitmapPalette@@$$FYAPEAUHPALETTE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000166 RID: 358 RVA: 0x000E4C10 File Offset: 0x000E2810
	public static method __m2mep@?L_DupPalette@@$$FYAPEAUHPALETTE__@@PEAU1@@Z;

	// Token: 0x04000167 RID: 359 RVA: 0x000E4C00 File Offset: 0x000E2800
	public static method __m2mep@?L_ExpandRow@@$$FYAHPEAGPEAEIH@Z;

	// Token: 0x04000168 RID: 360 RVA: 0x000E4BF0 File Offset: 0x000E27F0
	public static method __m2mep@?L_ExpandRows@@$$FYAHPEAGPEAEII@Z;

	// Token: 0x04000169 RID: 361 RVA: 0x000E4BE0 File Offset: 0x000E27E0
	public static method __m2mep@?L_FillBitmap@@$$FYAHPEAU_BITMAPHANDLE@@K@Z;

	// Token: 0x0400016A RID: 362 RVA: 0x000E4BD0 File Offset: 0x000E27D0
	public static method __m2mep@?L_FillBitmap2@@$$FYAHPEAU_BITMAPHANDLE@@KE@Z;

	// Token: 0x0400016B RID: 363 RVA: 0x000E4BC0 File Offset: 0x000E27C0
	public static method __m2mep@?L_FlipBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400016C RID: 364 RVA: 0x000E4BB0 File Offset: 0x000E27B0
	public static method __m2mep@?L_FreeBitmap@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400016D RID: 365 RVA: 0x000E4BA0 File Offset: 0x000E27A0
	public static method __m2mep@?L_FreeUserMatchTable@@$$FYAHPEAI@Z;

	// Token: 0x0400016E RID: 366 RVA: 0x000E4B90 File Offset: 0x000E2790
	public static method __m2mep@?L_GetBitmapColors@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@@Z;

	// Token: 0x0400016F RID: 367 RVA: 0x000E4B80 File Offset: 0x000E2780
	public static method __m2mep@?L_GetBitmapListCount@@$$FYAHPEAUHBITMAPLIST__@@PEAI@Z;

	// Token: 0x04000170 RID: 368 RVA: 0x000E4B70 File Offset: 0x000E2770
	public static method __m2mep@?L_GetBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000171 RID: 369 RVA: 0x000E4B60 File Offset: 0x000E2760
	public static method __m2mep@?L_GetBitmapRow@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEH_K@Z;

	// Token: 0x04000172 RID: 370 RVA: 0x000E4B50 File Offset: 0x000E2750
	public static method __m2mep@?L_GetBitmapRowCol@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEHH_K@Z;

	// Token: 0x04000173 RID: 371 RVA: 0x000E4B40 File Offset: 0x000E2740
	public static method __m2mep@?L_GetBitmapRowColCompressed@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEPEAGHH_K@Z;

	// Token: 0x04000174 RID: 372 RVA: 0x000E4B30 File Offset: 0x000E2730
	public static method __m2mep@?L_GetBitmapRowCompressed@@$$FYAHPEAU_BITMAPHANDLE@@PEAEPEAGII@Z;

	// Token: 0x04000175 RID: 373 RVA: 0x000E4B20 File Offset: 0x000E2720
	public static method __m2mep@?L_GetFixedPalette@@$$FYAHPEAUtagRGBQUAD@@H@Z;

	// Token: 0x04000176 RID: 374 RVA: 0x000E4B10 File Offset: 0x000E2710
	public static method __m2mep@?L_GetPixelColor@@$$FYAKPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000177 RID: 375 RVA: 0x000E4B00 File Offset: 0x000E2700
	public static method __m2mep@?L_GetStatusCallBack@@$$FYAP6AHHPEAX@ZPEAPEAX@Z;

	// Token: 0x04000178 RID: 376 RVA: 0x000E4AF0 File Offset: 0x000E26F0
	public static method __m2mep@?L_SetStatusCallBack@@$$FYAXP6AHHPEAX@Z0PEAP6AHH0@ZPEAPEAX@Z;

	// Token: 0x04000179 RID: 377 RVA: 0x000E4AE0 File Offset: 0x000E26E0
	public static method __m2mep@?L_SetAllocateBitmapCallback@@$$FYAXP6AHPEAU_ALLOCATEBITMAPCALLBACKDATA@@PEAX@Z1PEAP6AH01@ZPEAPEAX@Z;

	// Token: 0x0400017A RID: 378 RVA: 0x000E4AD0 File Offset: 0x000E26D0
	public static method __m2mep@?L_GetCopyStatusCallBack@@$$FYAP6AHHPEAX@ZPEAPEAX@Z;

	// Token: 0x0400017B RID: 379 RVA: 0x000E4AC0 File Offset: 0x000E26C0
	public static method __m2mep@?L_SetCopyStatusCallBack@@$$FYAXP6AHHPEAX@Z0PEAP6AHH0@ZPEAPEAX@Z;

	// Token: 0x0400017C RID: 380 RVA: 0x000E4AB0 File Offset: 0x000E26B0
	public static method __m2mep@?L_Gray32To16@@$$FYAXHPEAIPEAGIH_J2@Z;

	// Token: 0x0400017D RID: 381 RVA: 0x000E4AA0 File Offset: 0x000E26A0
	public static method __m2mep@?L_Gray32To8@@$$FYAXHPEAIPEAEIH_J2@Z;

	// Token: 0x0400017E RID: 382 RVA: 0x000E4A90 File Offset: 0x000E2690
	public static method __m2mep@?L_GrayScaleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400017F RID: 383 RVA: 0x000E4A80 File Offset: 0x000E2680
	public static method __m2mep@?L_InitBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IHHH@Z;

	// Token: 0x04000180 RID: 384 RVA: 0x000E4A70 File Offset: 0x000E2670
	public static method __m2mep@?L_InsertBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000181 RID: 385 RVA: 0x000E4A60 File Offset: 0x000E2660
	public static method __m2mep@?L_IsGrayScaleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000182 RID: 386 RVA: 0x000E4A50 File Offset: 0x000E2650
	public static method __m2mep@?L_IsSupportLocked@@$$FYAHI@Z;

	// Token: 0x04000183 RID: 387 RVA: 0x000E4A40 File Offset: 0x000E2640
	public static method __m2mep@?L_PointFromBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAH1@Z;

	// Token: 0x04000184 RID: 388 RVA: 0x000E4A30 File Offset: 0x000E2630
	public static method __m2mep@?L_PointToBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAH1@Z;

	// Token: 0x04000185 RID: 389 RVA: 0x000E4A20 File Offset: 0x000E2620
	public static method __m2mep@?L_PutBitmapColors@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@@Z;

	// Token: 0x04000186 RID: 390 RVA: 0x000E4A10 File Offset: 0x000E2610
	public static method __m2mep@?L_PutBitmapRow@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEH_K@Z;

	// Token: 0x04000187 RID: 391 RVA: 0x000E4A00 File Offset: 0x000E2600
	public static method __m2mep@?L_PutBitmapRowCol@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEHH_K@Z;

	// Token: 0x04000188 RID: 392 RVA: 0x000E49F0 File Offset: 0x000E25F0
	public static method __m2mep@?L_PutBitmapRowColCompressed@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEPEAGHHI@Z;

	// Token: 0x04000189 RID: 393 RVA: 0x000E49E0 File Offset: 0x000E25E0
	public static method __m2mep@?L_PutBitmapRowCompressed@@$$FYAHPEAU_BITMAPHANDLE@@PEAEPEAGII@Z;

	// Token: 0x0400018A RID: 394 RVA: 0x000E49D0 File Offset: 0x000E25D0
	public static method __m2mep@?L_PutPixelColor@@$$FYAHPEAU_BITMAPHANDLE@@HHK@Z;

	// Token: 0x0400018B RID: 395 RVA: 0x000E49C0 File Offset: 0x000E25C0
	public static method __m2mep@?L_RectFromBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAUtagRECT@@@Z;

	// Token: 0x0400018C RID: 396 RVA: 0x000E49B0 File Offset: 0x000E25B0
	public static method __m2mep@?L_RectToBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAUtagRECT@@@Z;

	// Token: 0x0400018D RID: 397 RVA: 0x000E49A0 File Offset: 0x000E25A0
	public static method __m2mep@?L_RedirectIO@@$$FYAXP6APEAUL_HFILE__@@PEA_WHHPEAX@ZP6AIPEAU1@PEAEI1@Z5P6A_J3_JH1@ZP6AH31@Z1@Z;

	// Token: 0x0400018E RID: 398 RVA: 0x000E4990 File Offset: 0x000E2590
	public static method __m2mep@?L_ReleaseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400018F RID: 399 RVA: 0x000E4980 File Offset: 0x000E2580
	public static method __m2mep@?L_RemoveBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000190 RID: 400 RVA: 0x000E4970 File Offset: 0x000E2570
	public static method __m2mep@?L_ReplaceBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@1I@Z;

	// Token: 0x04000191 RID: 401 RVA: 0x000E4960 File Offset: 0x000E2560
	public static method __m2mep@?L_Resize@@$$FYAHPEAEHHPEAH1PEAX@Z;

	// Token: 0x04000192 RID: 402 RVA: 0x000E4950 File Offset: 0x000E2550
	public static method __m2mep@?L_ResizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000193 RID: 403 RVA: 0x000E4940 File Offset: 0x000E2540
	public static method __m2mep@?L_ReverseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000194 RID: 404 RVA: 0x000E4930 File Offset: 0x000E2530
	public static method __m2mep@?L_RotateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HIK@Z;

	// Token: 0x04000195 RID: 405 RVA: 0x000E4920 File Offset: 0x000E2520
	public static method __m2mep@?L_RotateBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000196 RID: 406 RVA: 0x000E4910 File Offset: 0x000E2510
	public static method __m2mep@?L_SetBitmapDataPointer@@$$FYAHPEAU_BITMAPHANDLE@@PEAE_K@Z;

	// Token: 0x04000197 RID: 407 RVA: 0x000E4900 File Offset: 0x000E2500
	public static method __m2mep@?L_SetBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000198 RID: 408 RVA: 0x000E48F0 File Offset: 0x000E24F0
	public static method __m2mep@?L_SetUserMatchTable@@$$FYAPEAIPEAI@Z;

	// Token: 0x04000199 RID: 409 RVA: 0x000E48E0 File Offset: 0x000E24E0
	public static method __m2mep@?L_SizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHI@Z;

	// Token: 0x0400019A RID: 410 RVA: 0x000E48D0 File Offset: 0x000E24D0
	public static method __m2mep@?L_StartDithering@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@I@Z;

	// Token: 0x0400019B RID: 411 RVA: 0x000E48C0 File Offset: 0x000E24C0
	public static method __m2mep@?L_StartResize@@$$FYAHHHHHPEAPEAX@Z;

	// Token: 0x0400019C RID: 412 RVA: 0x000E48B0 File Offset: 0x000E24B0
	public static method __m2mep@?L_StopDithering@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400019D RID: 413 RVA: 0x000E48A0 File Offset: 0x000E24A0
	public static method __m2mep@?L_StopResize@@$$FYAHPEAX@Z;

	// Token: 0x0400019E RID: 414 RVA: 0x000E4890 File Offset: 0x000E2490
	public static method __m2mep@?L_TranslateBitmapColor@@$$FYAKPEAU_BITMAPHANDLE@@0K@Z;

	// Token: 0x0400019F RID: 415 RVA: 0x000E4880 File Offset: 0x000E2480
	public static method __m2mep@?L_ToggleBitmapCompression@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A0 RID: 416 RVA: 0x000E4870 File Offset: 0x000E2470
	public static method __m2mep@?L_TrimBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHII@Z;

	// Token: 0x040001A1 RID: 417 RVA: 0x000E4860 File Offset: 0x000E2460
	public static method __m2mep@?L_SetLicenseFile@@$$FYAHPEA_W0@Z;

	// Token: 0x040001A2 RID: 418 RVA: 0x000E4850 File Offset: 0x000E2450
	public static method __m2mep@?L_SetLicenseBuffer@@$$FYAHPEAE_JPEA_W@Z;

	// Token: 0x040001A3 RID: 419 RVA: 0x000E4840 File Offset: 0x000E2440
	public static method __m2mep@?L_KernelHasExpired@@$$FYAHXZ;

	// Token: 0x040001A4 RID: 420 RVA: 0x000E4830 File Offset: 0x000E2430
	public static method __m2mep@?L_IntInitLEADTOOLSData@@$$J0YAHPEAH00H@Z;

	// Token: 0x040001A5 RID: 421 RVA: 0x000E4820 File Offset: 0x000E2420
	public static method __m2mep@?L_FlipBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A6 RID: 422 RVA: 0x000E4810 File Offset: 0x000E2410
	public static method __m2mep@?L_ReverseBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A7 RID: 423 RVA: 0x000E4800 File Offset: 0x000E2400
	public static method __m2mep@?L_StartResizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAX@Z;

	// Token: 0x040001A8 RID: 424 RVA: 0x000E47F0 File Offset: 0x000E23F0
	public static method __m2mep@?L_GetResizedRowCol@@$$FYAHPEAXPEAEHH_K@Z;

	// Token: 0x040001A9 RID: 425 RVA: 0x000E47E0 File Offset: 0x000E23E0
	public static method __m2mep@?L_StopResizeBitmap@@$$FYAHPEAX@Z;

	// Token: 0x040001AA RID: 426 RVA: 0x000E47D0 File Offset: 0x000E23D0
	public static method __m2mep@?L_MoveBitmapListItems@@$$FYAHPEAPEAUHBITMAPLIST__@@PEAU1@II@Z;

	// Token: 0x040001AB RID: 427 RVA: 0x000E47C0 File Offset: 0x000E23C0
	public static method __m2mep@?L_ChangeBitmapCompression@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001AC RID: 428 RVA: 0x000E47B0 File Offset: 0x000E23B0
	public static method __m2mep@?L_GetPixelData@@$$FYAHPEAU_BITMAPHANDLE@@PEAXHH_K@Z;

	// Token: 0x040001AD RID: 429 RVA: 0x000E47A0 File Offset: 0x000E23A0
	public static method __m2mep@?L_PutPixelData@@$$FYAHPEAU_BITMAPHANDLE@@PEAXHH_K@Z;

	// Token: 0x040001AE RID: 430 RVA: 0x000E4790 File Offset: 0x000E2390
	public static method __m2mep@?L_SetDefaultMemoryType@@$$FYAHI@Z;

	// Token: 0x040001AF RID: 431 RVA: 0x000E4780 File Offset: 0x000E2380
	public static method __m2mep@?L_GetDefaultMemoryType@@$$FYAHPEAI@Z;

	// Token: 0x040001B0 RID: 432 RVA: 0x000E4770 File Offset: 0x000E2370
	public static method __m2mep@?L_SetMemoryThresholds@@$$FYAHH_J0HHI@Z;

	// Token: 0x040001B1 RID: 433 RVA: 0x000E4760 File Offset: 0x000E2360
	public static method __m2mep@?L_GetMemoryThresholds@@$$FYAXPEAHPEA_J100@Z;

	// Token: 0x040001B2 RID: 434 RVA: 0x000E4750 File Offset: 0x000E2350
	public static method __m2mep@?L_SetBitmapMemoryInfo@@$$FYAHPEAU_BITMAPHANDLE@@I_JIIIII@Z;

	// Token: 0x040001B3 RID: 435 RVA: 0x000E4740 File Offset: 0x000E2340
	public static method __m2mep@?L_GetBitmapMemoryInfo@@$$FYAHPEAU_BITMAPHANDLE@@PEAIPEA_J1111@Z;

	// Token: 0x040001B4 RID: 436 RVA: 0x000E4730 File Offset: 0x000E2330
	public static method __m2mep@?L_SetTempDirectory@@$$FYAHPEA_W@Z;

	// Token: 0x040001B5 RID: 437 RVA: 0x000E4720 File Offset: 0x000E2320
	public static method __m2mep@?L_GetTempDirectory@@$$FYAHPEA_W_K@Z;

	// Token: 0x040001B6 RID: 438 RVA: 0x000E4710 File Offset: 0x000E2310
	public static method __m2mep@?L_SetBitmapPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUHPALETTE__@@@Z;

	// Token: 0x040001B7 RID: 439 RVA: 0x000E4700 File Offset: 0x000E2300
	public static method __m2mep@?L_ScrambleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHHII@Z;

	// Token: 0x040001B8 RID: 440 RVA: 0x000E46F0 File Offset: 0x000E22F0
	public static method __m2mep@?L_CombineBitmapWarp@@$$FYAHPEAU_BITMAPHANDLE@@QEAUtagPOINT@@0U2@HHI@Z;

	// Token: 0x040001B9 RID: 441 RVA: 0x000E46E0 File Offset: 0x000E22E0
	public static method __m2mep@?L_SetOverlayBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H0I@Z;

	// Token: 0x040001BA RID: 442 RVA: 0x000E46D0 File Offset: 0x000E22D0
	public static method __m2mep@?L_GetOverlayBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H0II@Z;

	// Token: 0x040001BB RID: 443 RVA: 0x000E46C0 File Offset: 0x000E22C0
	public static method __m2mep@?L_SetOverlayAttributes@@$$FYAHPEAU_BITMAPHANDLE@@HPEAU_OVERLAYATTRIBUTES@@I@Z;

	// Token: 0x040001BC RID: 444 RVA: 0x000E46B0 File Offset: 0x000E22B0
	public static method __m2mep@?L_GetOverlayAttributes@@$$FYAHPEAU_BITMAPHANDLE@@HPEAU_OVERLAYATTRIBUTES@@II@Z;

	// Token: 0x040001BD RID: 445 RVA: 0x000E46A0 File Offset: 0x000E22A0
	public static method __m2mep@?L_UpdateBitmapOverlayBits@@$$FYAHPEAU_BITMAPHANDLE@@HI@Z;

	// Token: 0x040001BE RID: 446 RVA: 0x000E4690 File Offset: 0x000E2290
	public static method __m2mep@?L_GetOverlayCount@@$$FYAHPEAU_BITMAPHANDLE@@PEAII@Z;

	// Token: 0x040001BF RID: 447 RVA: 0x000E4680 File Offset: 0x000E2280
	public static method __m2mep@?L_CreateLeadDC@@$$FYAPEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001C0 RID: 448 RVA: 0x000E4670 File Offset: 0x000E2270
	public static method __m2mep@?L_DeleteLeadDC@@$$FYAHPEAUHDC__@@@Z;

	// Token: 0x040001C1 RID: 449 RVA: 0x000E4660 File Offset: 0x000E2260
	public static method __m2mep@?L_GetBitmapAlpha@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001C2 RID: 450 RVA: 0x000E4650 File Offset: 0x000E2250
	public static method __m2mep@?L_SetBitmapAlpha@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x040001C3 RID: 451 RVA: 0x000E4640 File Offset: 0x000E2240
	public static method __m2mep@?L_SetBitmapAlphaValues@@$$FYAHPEAU_BITMAPHANDLE@@G@Z;

	// Token: 0x040001C4 RID: 452 RVA: 0x000E4630 File Offset: 0x000E2230
	public static method __m2mep@?L_ShearBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHK@Z;

	// Token: 0x040001C5 RID: 453 RVA: 0x000E4620 File Offset: 0x000E2220
	public static method __m2mep@?L_HasExpired@@$$FYAHXZ;

	// Token: 0x040001C6 RID: 454 RVA: 0x000E4610 File Offset: 0x000E2210
	public static method __m2mep@?L_SkipPath@@$$FYAPEB_WPEB_W@Z;

	// Token: 0x040001C7 RID: 455 RVA: 0x000E4600 File Offset: 0x000E2200
	public static method __m2mep@?L_IsMissingFile@@$$FYAHPEB_W@Z;

	// Token: 0x040001C8 RID: 456 RVA: 0x000E45F0 File Offset: 0x000E21F0
	public static method __m2mep@?L_CombineBitmapKrn@@$$FYAHPEAU_BITMAPHANDLE@@HHHH0HHI@Z;

	// Token: 0x040001C9 RID: 457 RVA: 0x000E45E0 File Offset: 0x000E21E0
	public static method __m2mep@?L_IntGetMinMaxValGray@@$$FYAHPEAU_BITMAPHANDLE@@PEA_J1@Z;

	// Token: 0x040001CA RID: 458 RVA: 0x000E45D0 File Offset: 0x000E21D0
	public static method __m2mep@?L_IntCheckShutdown@@$$FYAHXZ;

	// Token: 0x040001CB RID: 459 RVA: 0x000E45C0 File Offset: 0x000E21C0
	public static method __m2mep@?L_IntShutdown2@@$$FYAXI@Z;

	// Token: 0x040001CC RID: 460 RVA: 0x000E45B0 File Offset: 0x000E21B0
	public static method __m2mep@?L_AllocHugeMemory@@$$FYAPEAUtagHugeMemoryHandle@@I@Z;

	// Token: 0x040001CD RID: 461 RVA: 0x000E45A0 File Offset: 0x000E21A0
	public static method __m2mep@?L_FreeHugeMemory@@$$FYAXPEAUtagHugeMemoryHandle@@@Z;

	// Token: 0x040001CE RID: 462 RVA: 0x000E4590 File Offset: 0x000E2190
	public static method __m2mep@?L_AccessHugeMemory@@$$FYAHPEAUtagHugeMemoryHandle@@PEAPEAXII@Z;

	// Token: 0x040001CF RID: 463 RVA: 0x000E4580 File Offset: 0x000E2180
	public static method __m2mep@?L_ZeroHugeMemory@@$$FYAHPEAUtagHugeMemoryHandle@@II@Z;

	// Token: 0x040001D0 RID: 464 RVA: 0x000E4570 File Offset: 0x000E2170
	public static method __m2mep@?L_DuplicateLUT@@$$FYAHPEFAPEAUtagRGBQUAD@@PEFAIPEFAPEAUtagL_RGBQUAD16@@1I@Z;

	// Token: 0x040001D1 RID: 465 RVA: 0x000E4560 File Offset: 0x000E2160
	public static method __m2mep@?L_IsBitmapLUTLengthValid@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001D2 RID: 466 RVA: 0x000E4550 File Offset: 0x000E2150
	public static method __m2mep@?L_GetLUT16@@$$FYAPEAUtagL_RGBQUAD16@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001D3 RID: 467 RVA: 0x000E4540 File Offset: 0x000E2140
	public static method __m2mep@?L_BitmapHasMeaningfulAlpha@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001D4 RID: 468 RVA: 0x000E4530 File Offset: 0x000E2130
	public static method __m2mep@?L_IntBeginCopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0IPEAI@Z;

	// Token: 0x040001D5 RID: 469 RVA: 0x000E4520 File Offset: 0x000E2120
	public static method __m2mep@?L_IntEndCopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040001D6 RID: 470 RVA: 0x000E4510 File Offset: 0x000E2110
	public static method __m2mep@?L_IntCopyBitmapAccess@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001D7 RID: 471 RVA: 0x000E4500 File Offset: 0x000E2100
	public static method __m2mep@?L_IntAccessBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAH@Z;

	// Token: 0x040001D8 RID: 472 RVA: 0x000E44F0 File Offset: 0x000E20F0
	public static method __m2mep@?L_IntReleaseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x040001D9 RID: 473 RVA: 0x000E44E0 File Offset: 0x000E20E0
	public static method __m2mep@?L_StartResizeBitmap2@@$$J0YAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAXHH@Z;

	// Token: 0x040001DA RID: 474 RVA: 0x000E44D0 File Offset: 0x000E20D0
	public static method __m2mep@?L_InitBitmapWithCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@IHHHQEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DB RID: 475 RVA: 0x000E44C0 File Offset: 0x000E20C0
	public static method __m2mep@?L_CreateBitmapWithCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@IIIIIIPEAUtagRGBQUAD@@IPEAE_KQEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DC RID: 476 RVA: 0x000E44B0 File Offset: 0x000E20B0
	public static method __m2mep@?L_SetBitmapDataCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@QEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DD RID: 477 RVA: 0x000E44A0 File Offset: 0x000E20A0
	public static method __m2mep@?L_GetBitmapDataCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DE RID: 478 RVA: 0x000E4490 File Offset: 0x000E2090
	public static method __m2mep@?L_IntResizeBitmap@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001DF RID: 479 RVA: 0x000E4480 File Offset: 0x000E2080
	public static method __m2mep@?L_PadPixelData@@$$J0YAHPEAEHHHHH@Z;

	// Token: 0x040001E0 RID: 480 RVA: 0x000E4470 File Offset: 0x000E2070
	public static method __m2mep@?L_WriteEvent@@$$J0YAXPEB_WW4L_EVENT_LEVEL@@@Z;

	// Token: 0x040001E1 RID: 481 RVA: 0x000E4460 File Offset: 0x000E2060
	public static method __m2mep@?L_CopyMetaBitmap@@$$J0YAHPEAU_METABITMAP@@0@Z;

	// Token: 0x040001E2 RID: 482 RVA: 0x000E4450 File Offset: 0x000E2050
	public static method __m2mep@?L_CopyMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU1@H@Z;

	// Token: 0x040001E3 RID: 483 RVA: 0x000E4440 File Offset: 0x000E2040
	public static method __m2mep@?L_DeleteMetaBitmap@@$$J0YAXPEAU_METABITMAP@@@Z;

	// Token: 0x040001E4 RID: 484 RVA: 0x000E4430 File Offset: 0x000E2030
	public static method __m2mep@?L_GetMetafileInfo@@$$J0YAHPEAUHMETAFILE__@@PEAU_METABITMAP@@@Z;

	// Token: 0x040001E5 RID: 485 RVA: 0x000E4420 File Offset: 0x000E2020
	public static method __m2mep@?L_PaintMetaBitmap@@$$J0YAHPEAUHDC__@@PEAU_METABITMAP@@PEAUtagRECT@@@Z;

	// Token: 0x040001E6 RID: 486 RVA: 0x000E4410 File Offset: 0x000E2010
	public static method __m2mep@?L_AllocateMetaBitmapBits@@$$J0YAHPEAU_METABITMAP@@PEAPEAXPEAI@Z;

	// Token: 0x040001E7 RID: 487 RVA: 0x000E4400 File Offset: 0x000E2000
	public static method __m2mep@?L_LoadMetaBitmap@@$$J0YAHPEA_WPEAU_METABITMAP@@@Z;

	// Token: 0x040001E8 RID: 488 RVA: 0x000E43F0 File Offset: 0x000E1FF0
	public static method __m2mep@?L_ParseMetaBits@@$$J0YAHPEAEIPEAU_METABITMAP@@H@Z;

	// Token: 0x040001E9 RID: 489 RVA: 0x000E43E0 File Offset: 0x000E1FE0
	public static method __m2mep@?L_CopyLeadRgnPtr@@$$J0YAPEAXPEAXPEAH@Z;

	// Token: 0x040001EA RID: 490 RVA: 0x000E43D0 File Offset: 0x000E1FD0
	public static method __m2mep@?L_CopyBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@0HH@Z;

	// Token: 0x040001EB RID: 491 RVA: 0x000E43C0 File Offset: 0x000E1FC0
	public static method __m2mep@?L_IntRotateBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HHH@Z;

	// Token: 0x040001EC RID: 492 RVA: 0x000E43B0 File Offset: 0x000E1FB0
	public static method __m2mep@?L_FlipBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001ED RID: 493 RVA: 0x000E43A0 File Offset: 0x000E1FA0
	public static method __m2mep@?L_ReverseBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001EE RID: 494 RVA: 0x000E4390 File Offset: 0x000E1F90
	public static method __m2mep@?L_SizeBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x040001EF RID: 495 RVA: 0x000E4380 File Offset: 0x000E1F80
	public static method __m2mep@?L_CopyLeadRgn@@$$J0YAHPEAPEAU_LEADRGN@@PEAU1@@Z;

	// Token: 0x040001F0 RID: 496 RVA: 0x000E4370 File Offset: 0x000E1F70
	public static method __m2mep@?L_ConvertHandleToRgn@@$$J0YAHPEAUHRGN__@@PEAPEAU_LEADRGN@@H@Z;

	// Token: 0x040001F1 RID: 497 RVA: 0x000E4360 File Offset: 0x000E1F60
	public static method __m2mep@?L_SetBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAU_LEADRGN@@I@Z;

	// Token: 0x040001F2 RID: 498 RVA: 0x000E4350 File Offset: 0x000E1F50
	public static method __m2mep@?L_OffsetLeadRgn@@$$J0YAHPEAU_LEADRGN@@HH@Z;

	// Token: 0x040001F3 RID: 499 RVA: 0x000E4340 File Offset: 0x000E1F40
	public static method __m2mep@?L_IntShearBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001F4 RID: 500 RVA: 0x000E4330 File Offset: 0x000E1F30
	public static method __m2mep@?L_IntSetBitmapRgnColor@@$$J0YAHPEAU_BITMAPHANDLE@@KI@Z;

	// Token: 0x040001F5 RID: 501 RVA: 0x000E4320 File Offset: 0x000E1F20
	public static method __m2mep@?L_IntSetBitmapRgnMagicWand@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKKIH@Z;

	// Token: 0x040001F6 RID: 502 RVA: 0x000E4310 File Offset: 0x000E1F10
	public static method __m2mep@?L_IntSetBitmapRgnRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x040001F7 RID: 503 RVA: 0x000E4300 File Offset: 0x000E1F00
	public static method __m2mep@?L_FlipLeadRgn@@$$J0YAHPEAU_LEADRGN@@H@Z;

	// Token: 0x040001F8 RID: 504 RVA: 0x000E42F0 File Offset: 0x000E1EF0
	public static method __m2mep@?L_RotateLeadRgn@@$$J0YAHPEAU_LEADRGN@@HHHHH@Z;

	// Token: 0x040001F9 RID: 505 RVA: 0x000E42E0 File Offset: 0x000E1EE0
	public static method __m2mep@?L_FrameBitmapRgn2@@$$J0YAHPEAUHDC__@@PEAUHRGN__@@PEAUtagRECT@@I@Z;

	// Token: 0x040001FA RID: 506 RVA: 0x000E42D0 File Offset: 0x000E1ED0
	public static method __m2mep@?L_GetDitherFlags@@$$J0YAXPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAH2@Z;

	// Token: 0x040001FB RID: 507 RVA: 0x000E42C0 File Offset: 0x000E1EC0
	public static method __m2mep@?L_IntGetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAPEAUHRGN__@@PEAH@Z;

	// Token: 0x040001FC RID: 508 RVA: 0x000E42B0 File Offset: 0x000E1EB0
	public static method __m2mep@?L_ConvertToMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001FD RID: 509 RVA: 0x000E42A0 File Offset: 0x000E1EA0
	public static method __m2mep@?L_ConvertFromMetafile@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x040001FE RID: 510 RVA: 0x000E4290 File Offset: 0x000E1E90
	public static method __m2mep@?L_ChangeToMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001FF RID: 511 RVA: 0x000E4280 File Offset: 0x000E1E80
	public static method __m2mep@?L_ChangeFromMetafile@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000200 RID: 512 RVA: 0x000E4270 File Offset: 0x000E1E70
	public static method __m2mep@?L_GetResizedRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAUtagRECT@@1PEAPEAUHRGN__@@PEAH@Z;

	// Token: 0x04000201 RID: 513 RVA: 0x000E4260 File Offset: 0x000E1E60
	public static method __m2mep@?L_SegmentsToRegion@@$$J0YAHPEAPEAU_LEADRGN@@PEBUtagPOINT@@PEBW4tagL_SEGMENTTYPE@@II@Z;

	// Token: 0x04000202 RID: 514 RVA: 0x000E4250 File Offset: 0x000E1E50
	public static method __m2mep@?L_RegionToSegments@@$$J0YAHPEAU_LEADRGN@@PEAPEAUtagPOINT@@PEAPEAW4tagL_SEGMENTTYPE@@PEAI@Z;

	// Token: 0x04000203 RID: 515 RVA: 0x000E4240 File Offset: 0x000E1E40
	public static method __m2mep@?L_FreeRegionSegments@@$$J0YAXPEAPEAUtagPOINT@@PEAPEAW4tagL_SEGMENTTYPE@@@Z;

	// Token: 0x04000204 RID: 516 RVA: 0x000E4230 File Offset: 0x000E1E30
	public static method __m2mep@?L_DIBToLead@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x04000205 RID: 517 RVA: 0x000E4220 File Offset: 0x000E1E20
	public static method __m2mep@?L_CheckPaintCallbackData@@$$J0YAHPEAU_PAINTCALLBACKDATA@@0PEAU_BITMAPHANDLE@@PEAUtagRECT@@@Z;

	// Token: 0x04000206 RID: 518 RVA: 0x000E4210 File Offset: 0x000E1E10
	public static method __m2mep@?L_AppendPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000207 RID: 519 RVA: 0x000E4200 File Offset: 0x000E1E00
	public static method __m2mep@?L_CancelPlaybackWait@@$$J0YAHPEAUHPLAYBACK__@@@Z;

	// Token: 0x04000208 RID: 520 RVA: 0x000E41F0 File Offset: 0x000E1DF0
	public static method __m2mep@?L_ChangeFromDDB@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUHBITMAP__@@PEAUHPALETTE__@@@Z;

	// Token: 0x04000209 RID: 521 RVA: 0x000E41E0 File Offset: 0x000E1DE0
	public static method __m2mep@?L_ChangeToDDB@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400020A RID: 522 RVA: 0x000E41D0 File Offset: 0x000E1DD0
	public static method __m2mep@?L_ClearPlaybackUpdateRect@@$$J0YAHPEAUHPLAYBACK__@@@Z;

	// Token: 0x0400020B RID: 523 RVA: 0x000E41C0 File Offset: 0x000E1DC0
	public static method __m2mep@?L_ClipboardReady@@$$J0YAHXZ;

	// Token: 0x0400020C RID: 524 RVA: 0x000E41B0 File Offset: 0x000E1DB0
	public static method __m2mep@?L_ConvertColorSpace@@$$J0YAHPEAE0HHH@Z;

	// Token: 0x0400020D RID: 525 RVA: 0x000E41A0 File Offset: 0x000E1DA0
	public static method __m2mep@?L_ConvertFromDDB@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUHBITMAP__@@PEAUHPALETTE__@@@Z;

	// Token: 0x0400020E RID: 526 RVA: 0x000E4190 File Offset: 0x000E1D90
	public static method __m2mep@?L_ConvertToDDB@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400020F RID: 527 RVA: 0x000E4180 File Offset: 0x000E1D80
	public static method __m2mep@?L_CopyFromClipboard@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000210 RID: 528 RVA: 0x000E4170 File Offset: 0x000E1D70
	public static method __m2mep@?L_CopyToClipboard@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000211 RID: 529 RVA: 0x000E4160 File Offset: 0x000E1D60
	public static method __m2mep@?L_CreatePaintPalette@@$$J0YAPEAUHPALETTE__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000212 RID: 530 RVA: 0x000E4150 File Offset: 0x000E1D50
	public static method __m2mep@?L_CreatePlayback@@$$J0YAHPEAPEAUHPLAYBACK__@@PEAU_BITMAPHANDLE@@PEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000213 RID: 531 RVA: 0x000E4140 File Offset: 0x000E1D40
	public static method __m2mep@?L_DestroyPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAPEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000214 RID: 532 RVA: 0x000E4130 File Offset: 0x000E1D30
	public static method __m2mep@?L_GetDisplayMode@@$$J0YAIXZ;

	// Token: 0x04000215 RID: 533 RVA: 0x000E4120 File Offset: 0x000E1D20
	public static method __m2mep@?L_GetPaintContrast@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000216 RID: 534 RVA: 0x000E4110 File Offset: 0x000E1D10
	public static method __m2mep@?L_GetPaintGamma@@$$J0YAIPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000217 RID: 535 RVA: 0x000E4100 File Offset: 0x000E1D00
	public static method __m2mep@?L_GetPaintIntensity@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000218 RID: 536 RVA: 0x000E40F0 File Offset: 0x000E1CF0
	public static method __m2mep@?L_GetPlaybackDelay@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x04000219 RID: 537 RVA: 0x000E40E0 File Offset: 0x000E1CE0
	public static method __m2mep@?L_GetPlaybackIndex@@$$J0YAHPEAUHPLAYBACK__@@PEAH@Z;

	// Token: 0x0400021A RID: 538 RVA: 0x000E40D0 File Offset: 0x000E1CD0
	public static method __m2mep@?L_GetPlaybackState@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x0400021B RID: 539 RVA: 0x000E40C0 File Offset: 0x000E1CC0
	public static method __m2mep@?L_GetPlaybackUpdateRect@@$$J0YAHPEAUHPLAYBACK__@@PEAUtagRECT@@H@Z;

	// Token: 0x0400021C RID: 540 RVA: 0x000E40B0 File Offset: 0x000E1CB0
	public static method __m2mep@?L_PaintDC@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x0400021D RID: 541 RVA: 0x000E40A0 File Offset: 0x000E1CA0
	public static method __m2mep@?L_PaintDCBuffer@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x0400021E RID: 542 RVA: 0x000E4090 File Offset: 0x000E1C90
	public static method __m2mep@?L_PaintDCOverlayCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@HPEAUtagRECT@@222I@Z;

	// Token: 0x0400021F RID: 543 RVA: 0x000E4080 File Offset: 0x000E1C80
	public static method __m2mep@?L_PaintDCBufferCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000220 RID: 544 RVA: 0x000E4070 File Offset: 0x000E1C70
	public static method __m2mep@?L_PaintDCCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000221 RID: 545 RVA: 0x000E4060 File Offset: 0x000E1C60
	public static method __m2mep@?L_PaintRgnDCCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000222 RID: 546 RVA: 0x000E4050 File Offset: 0x000E1C50
	public static method __m2mep@?L_PaintRgnDCBufferCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000223 RID: 547 RVA: 0x000E4040 File Offset: 0x000E1C40
	public static method __m2mep@?L_ProcessPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x04000224 RID: 548 RVA: 0x000E4030 File Offset: 0x000E1C30
	public static method __m2mep@?L_RGBtoHSV@@$$J0YA?AU_HSVREF@@K@Z;

	// Token: 0x04000225 RID: 549 RVA: 0x000E4020 File Offset: 0x000E1C20
	public static method __m2mep@?L_HSVtoRGB@@$$J0YAKU_HSVREF@@@Z;

	// Token: 0x04000226 RID: 550 RVA: 0x000E4010 File Offset: 0x000E1C10
	public static method __m2mep@?L_SetDisplayMode@@$$J0YAIII@Z;

	// Token: 0x04000227 RID: 551 RVA: 0x000E4000 File Offset: 0x000E1C00
	public static method __m2mep@?L_SetPaintContrast@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000228 RID: 552 RVA: 0x000E3FF0 File Offset: 0x000E1BF0
	public static method __m2mep@?L_SetPaintGamma@@$$J0YAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000229 RID: 553 RVA: 0x000E3FE0 File Offset: 0x000E1BE0
	public static method __m2mep@?L_SetPaintIntensity@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400022A RID: 554 RVA: 0x000E3FD0 File Offset: 0x000E1BD0
	public static method __m2mep@?L_SetPlaybackIndex@@$$J0YAHPEAUHPLAYBACK__@@H@Z;

	// Token: 0x0400022B RID: 555 RVA: 0x000E3FC0 File Offset: 0x000E1BC0
	public static method __m2mep@?L_UnderlayBitmap@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x0400022C RID: 556 RVA: 0x000E3FB0 File Offset: 0x000E1BB0
	public static method __m2mep@?L_ValidatePlaybackLines@@$$J0YAHPEAUHPLAYBACK__@@HH@Z;

	// Token: 0x0400022D RID: 557 RVA: 0x000E3FA0 File Offset: 0x000E1BA0
	public static method __m2mep@?L_WindowLevel@@$$J0YAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@II@Z;

	// Token: 0x0400022E RID: 558 RVA: 0x000E3F90 File Offset: 0x000E1B90
	public static method __m2mep@?L_WindowLevelExt@@$$J0YAHPEAU_BITMAPHANDLE@@HHPEAUtagL_RGBQUAD16@@II@Z;

	// Token: 0x0400022F RID: 559 RVA: 0x000E3F80 File Offset: 0x000E1B80
	public static method __m2mep@?L_WindowLevelFillLUT@@$$J0YAHPEAUtagRGBQUAD@@IKKHHIIHHHI@Z;

	// Token: 0x04000230 RID: 560 RVA: 0x000E3F70 File Offset: 0x000E1B70
	public static method __m2mep@?L_WindowLevelFillLUT2@@$$J0YAHPEAUtagRGBQUAD@@IKKHHIIHHHI@Z;

	// Token: 0x04000231 RID: 561 RVA: 0x000E3F60 File Offset: 0x000E1B60
	public static method __m2mep@?L_WindowLevelFillLUTExt@@$$J0YAHPEAUtagL_RGBQUAD16@@IU1@1HHIIHHHI@Z;

	// Token: 0x04000232 RID: 562 RVA: 0x000E3F50 File Offset: 0x000E1B50
	public static method __m2mep@?L_GetBitmapClipSegments@@$$J0YAHPEAU_BITMAPHANDLE@@HPEAI1@Z;

	// Token: 0x04000233 RID: 563 RVA: 0x000E3F40 File Offset: 0x000E1B40
	public static method __m2mep@?L_GetBitmapClipSegmentsMax@@$$J0YAHPEAU_BITMAPHANDLE@@PEAI@Z;

	// Token: 0x04000234 RID: 564 RVA: 0x000E3F30 File Offset: 0x000E1B30
	public static method __m2mep@?L_PrintBitmap@@$$J0YAPEAUHDC__@@PEAU1@PEAU_BITMAPHANDLE@@HHHHH@Z;

	// Token: 0x04000235 RID: 565 RVA: 0x000E3F20 File Offset: 0x000E1B20
	public static method __m2mep@?L_PrintBitmapFast@@$$J0YAPEAUHDC__@@PEAU1@PEAU_BITMAPHANDLE@@HHHHH@Z;

	// Token: 0x04000236 RID: 566 RVA: 0x000E3F10 File Offset: 0x000E1B10
	public static method __m2mep@?L_ScreenCaptureBitmap@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUtagRECT@@@Z;

	// Token: 0x04000237 RID: 567 RVA: 0x000E3F00 File Offset: 0x000E1B00
	public static method __m2mep@?L_BitmapHasRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000238 RID: 568 RVA: 0x000E3EF0 File Offset: 0x000E1AF0
	public static method __m2mep@?L_CreateMaskFromBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000239 RID: 569 RVA: 0x000E3EE0 File Offset: 0x000E1AE0
	public static method __m2mep@?L_CurveToBezier@@$$J0YAHPEAU_CURVE@@PEAHPEAUtagPOINT@@@Z;

	// Token: 0x0400023A RID: 570 RVA: 0x000E3ED0 File Offset: 0x000E1AD0
	public static method __m2mep@?L_FrameBitmapRgn@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@I@Z;

	// Token: 0x0400023B RID: 571 RVA: 0x000E3EC0 File Offset: 0x000E1AC0
	public static method __m2mep@?L_ColorBitmapRgn@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@K@Z;

	// Token: 0x0400023C RID: 572 RVA: 0x000E3EB0 File Offset: 0x000E1AB0
	public static method __m2mep@?L_FreeBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400023D RID: 573 RVA: 0x000E3EA0 File Offset: 0x000E1AA0
	public static method __m2mep@?L_GetBitmapRgnArea@@$$J0YAHPEAU_BITMAPHANDLE@@PEA_K@Z;

	// Token: 0x0400023E RID: 574 RVA: 0x000E3E90 File Offset: 0x000E1A90
	public static method __m2mep@?L_GetBitmapRgnBounds@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@@Z;

	// Token: 0x0400023F RID: 575 RVA: 0x000E3E80 File Offset: 0x000E1A80
	public static method __m2mep@?L_GetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAPEAUHRGN__@@@Z;

	// Token: 0x04000240 RID: 576 RVA: 0x000E3E70 File Offset: 0x000E1A70
	public static method __m2mep@?L_IsPtInBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000241 RID: 577 RVA: 0x000E3E60 File Offset: 0x000E1A60
	public static method __m2mep@?L_OffsetBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000242 RID: 578 RVA: 0x000E3E50 File Offset: 0x000E1A50
	public static method __m2mep@?L_PaintRgnDC@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000243 RID: 579 RVA: 0x000E3E40 File Offset: 0x000E1A40
	public static method __m2mep@?L_PaintRgnDCBuffer@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000244 RID: 580 RVA: 0x000E3E30 File Offset: 0x000E1A30
	public static method __m2mep@?L_SetBitmapRgnColor@@$$J0YAHPEAU_BITMAPHANDLE@@KI@Z;

	// Token: 0x04000245 RID: 581 RVA: 0x000E3E20 File Offset: 0x000E1A20
	public static method __m2mep@?L_SetBitmapRgnColorHSVRange@@$$J0YAHPEAU_BITMAPHANDLE@@U_HSVREF@@1I@Z;

	// Token: 0x04000246 RID: 582 RVA: 0x000E3E10 File Offset: 0x000E1A10
	public static method __m2mep@?L_SetBitmapRgnColorRGBRange@@$$J0YAHPEAU_BITMAPHANDLE@@KKI@Z;

	// Token: 0x04000247 RID: 583 RVA: 0x000E3E00 File Offset: 0x000E1A00
	public static method __m2mep@?L_SetBitmapRgnMagicWand@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKI@Z;

	// Token: 0x04000248 RID: 584 RVA: 0x000E3DF0 File Offset: 0x000E19F0
	public static method __m2mep@?L_SetBitmapRgnEllipse@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x04000249 RID: 585 RVA: 0x000E3DE0 File Offset: 0x000E19E0
	public static method __m2mep@?L_SetBitmapRgnFromMask@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@0I@Z;

	// Token: 0x0400024A RID: 586 RVA: 0x000E3DD0 File Offset: 0x000E19D0
	public static method __m2mep@?L_SetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUHRGN__@@I@Z;

	// Token: 0x0400024B RID: 587 RVA: 0x000E3DC0 File Offset: 0x000E19C0
	public static method __m2mep@?L_SetBitmapRgnPolygon@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagPOINT@@III@Z;

	// Token: 0x0400024C RID: 588 RVA: 0x000E3DB0 File Offset: 0x000E19B0
	public static method __m2mep@?L_SetBitmapRgnRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x0400024D RID: 589 RVA: 0x000E3DA0 File Offset: 0x000E19A0
	public static method __m2mep@?L_SetBitmapRgnRoundRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@HHI@Z;

	// Token: 0x0400024E RID: 590 RVA: 0x000E3D90 File Offset: 0x000E1990
	public static method __m2mep@?L_SetBitmapRgnCurve@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAU_CURVE@@I@Z;

	// Token: 0x0400024F RID: 591 RVA: 0x000E3D80 File Offset: 0x000E1980
	public static method __m2mep@?L_GetBitmapRgnData@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@HPEAX@Z;

	// Token: 0x04000250 RID: 592 RVA: 0x000E3D70 File Offset: 0x000E1970
	public static method __m2mep@?L_SetBitmapRgnData@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@HPEAXI@Z;

	// Token: 0x04000251 RID: 593 RVA: 0x000E3D60 File Offset: 0x000E1960
	public static method __m2mep@?L_SetBitmapRgnClip@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000252 RID: 594 RVA: 0x000E3D50 File Offset: 0x000E1950
	public static method __m2mep@?L_GetBitmapRgnClip@@$$J0YAHPEAU_BITMAPHANDLE@@PEAH@Z;

	// Token: 0x04000253 RID: 595 RVA: 0x000E3D40 File Offset: 0x000E1940
	public static method __m2mep@?L_GetBitmapRgnBoundsClip@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@@Z;

	// Token: 0x04000254 RID: 596 RVA: 0x000E3D30 File Offset: 0x000E1930
	public static method __m2mep@?L_ConvertFromWMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000255 RID: 597 RVA: 0x000E3D20 File Offset: 0x000E1920
	public static method __m2mep@?L_ConvertFromWMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@IIK@Z;

	// Token: 0x04000256 RID: 598 RVA: 0x000E3D10 File Offset: 0x000E1910
	public static method __m2mep@?L_ChangeFromWMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000257 RID: 599 RVA: 0x000E3D00 File Offset: 0x000E1900
	public static method __m2mep@?L_ChangeFromWMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@IIK@Z;

	// Token: 0x04000258 RID: 600 RVA: 0x000E3CF0 File Offset: 0x000E18F0
	public static method __m2mep@?L_ConvertToWMF@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000259 RID: 601 RVA: 0x000E3CE0 File Offset: 0x000E18E0
	public static method __m2mep@?L_ChangeToWMF@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400025A RID: 602 RVA: 0x000E3CD0 File Offset: 0x000E18D0
	public static method __m2mep@?L_ConvertFromEMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@II@Z;

	// Token: 0x0400025B RID: 603 RVA: 0x000E3CC0 File Offset: 0x000E18C0
	public static method __m2mep@?L_ConvertFromEMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@IIK@Z;

	// Token: 0x0400025C RID: 604 RVA: 0x000E3CB0 File Offset: 0x000E18B0
	public static method __m2mep@?L_ChangeFromEMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@II@Z;

	// Token: 0x0400025D RID: 605 RVA: 0x000E3CA0 File Offset: 0x000E18A0
	public static method __m2mep@?L_ChangeFromEMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@IIK@Z;

	// Token: 0x0400025E RID: 606 RVA: 0x000E3C90 File Offset: 0x000E1890
	public static method __m2mep@?L_ConvertToEMF@@$$J0YAPEAUHENHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400025F RID: 607 RVA: 0x000E3C80 File Offset: 0x000E1880
	public static method __m2mep@?L_ChangeToEMF@@$$J0YAPEAUHENHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000260 RID: 608 RVA: 0x000E3C70 File Offset: 0x000E1870
	public static method __m2mep@?L_PaintDCOverlay@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@HPEAUtagRECT@@222I@Z;

	// Token: 0x04000261 RID: 609 RVA: 0x000E3C60 File Offset: 0x000E1860
	public static method __m2mep@?L_SetBitmapRgnBorder@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKKI@Z;

	// Token: 0x04000262 RID: 610 RVA: 0x000E3C50 File Offset: 0x000E1850
	public static method __m2mep@?L_CalculatePaintModeRectangle@@$$J0YAHIIPEAUtagRECT@@III@Z;

	// Token: 0x04000263 RID: 611 RVA: 0x000E3C40 File Offset: 0x000E1840
	public static method __m2mep@?L_PaintDCCMYKArray@@$$J0YAHPEAUHDC__@@PEAPEAU_BITMAPHANDLE@@IPEAUtagRECT@@222IPEAX@Z;

	// Token: 0x04000264 RID: 612 RVA: 0x000E3C30 File Offset: 0x000E1830
	public static method __m2mep@?L_DoubleBufferEnable@@$$J0YAHPEAXH@Z;

	// Token: 0x04000265 RID: 613 RVA: 0x000E3C20 File Offset: 0x000E1820
	public static method __m2mep@?L_DoubleBufferCreateHandle@@$$J0YAHPEAPEAX@Z;

	// Token: 0x04000266 RID: 614 RVA: 0x000E3C10 File Offset: 0x000E1810
	public static method __m2mep@?L_DoubleBufferDestroyHandle@@$$J0YAHPEAX@Z;

	// Token: 0x04000267 RID: 615 RVA: 0x000E3C00 File Offset: 0x000E1800
	public static method __m2mep@?L_DoubleBufferBegin@@$$J0YAPEAUHDC__@@PEAXPEAU1@HH@Z;

	// Token: 0x04000268 RID: 616 RVA: 0x000E3BF0 File Offset: 0x000E17F0
	public static method __m2mep@?L_DoubleBufferEnd@@$$J0YAHPEAXPEAUHDC__@@@Z;

	// Token: 0x04000269 RID: 617 RVA: 0x000E3BE0 File Offset: 0x000E17E0
	public static method __m2mep@?L_StartMagGlass@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@PEAU_MAGGLASSOPTIONS@@P6AH0HHPEAE_KPEAX@Z6@Z;

	// Token: 0x0400026A RID: 618 RVA: 0x000E3BD0 File Offset: 0x000E17D0
	public static method __m2mep@?L_StopMagGlass@@$$J0YAHPEAUHWND__@@@Z;

	// Token: 0x0400026B RID: 619 RVA: 0x000E3BC0 File Offset: 0x000E17C0
	public static method __m2mep@?L_UpdateMagGlassRect@@$$J0YAHPEAUHWND__@@PEAUtagRECT@@@Z;

	// Token: 0x0400026C RID: 620 RVA: 0x000E3BB0 File Offset: 0x000E17B0
	public static method __m2mep@?L_UpdateMagGlassPaintFlags@@$$J0YAHPEAUHWND__@@I@Z;

	// Token: 0x0400026D RID: 621 RVA: 0x000E3BA0 File Offset: 0x000E17A0
	public static method __m2mep@?L_UpdateMagGlass@@$$J0YAHPEAUHWND__@@PEAKPEAEHHH@Z;

	// Token: 0x0400026E RID: 622 RVA: 0x000E3B90 File Offset: 0x000E1790
	public static method __m2mep@?L_UpdateMagGlassBitmap@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400026F RID: 623 RVA: 0x000E3B80 File Offset: 0x000E1780
	public static method __m2mep@?L_WindowHasMagGlass@@$$J0YAHPEAUHWND__@@@Z;

	// Token: 0x04000270 RID: 624 RVA: 0x000E3B70 File Offset: 0x000E1770
	public static method __m2mep@?L_SetMagGlassOwnerDrawCallback@@$$J0YAHPEAUHWND__@@P6AH0PEAUHDC__@@HHPEAUtagRECT@@PEAX@Z3@Z;

	// Token: 0x04000271 RID: 625 RVA: 0x000E3B60 File Offset: 0x000E1760
	public static method __m2mep@?L_SetMagGlassPaintOptions@@$$J0YAHPEAUHWND__@@PEAU_MAGGLASSPAINTOPTIONS@@@Z;

	// Token: 0x04000272 RID: 626 RVA: 0x000E3B50 File Offset: 0x000E1750
	public static method __m2mep@?L_ShowMagGlass@@$$J0YAHPEAUHWND__@@H@Z;

	// Token: 0x04000273 RID: 627 RVA: 0x000E3B40 File Offset: 0x000E1740
	public static method __m2mep@?L_SetMagGlassPos@@$$J0YAHPEAUHWND__@@HH@Z;

	// Token: 0x04000274 RID: 628 RVA: 0x000E3B30 File Offset: 0x000E1730
	public static method __m2mep@?L_UpdateMagGlassShape@@$$J0YAHPEAUHWND__@@IPEAUHRGN__@@@Z;

	// Token: 0x04000275 RID: 629 RVA: 0x000E3B20 File Offset: 0x000E1720
	public static method __m2mep@?L_CreateGdiPlusPaintCallbacks@@$$J0YAHQEAU_GDIPLUSPAINTCALLBACKOPTIONS@@PEAU_BITMAPHANDLE@@PEAU_PAINTCALLBACKDATA@@@Z;

	// Token: 0x04000276 RID: 630 RVA: 0x000E3B10 File Offset: 0x000E1710
	public static method __m2mep@?L_FreeGdiPlusPaintCallbacks@@$$J0YAHPEAU_PAINTCALLBACKDATA@@@Z;

	// Token: 0x04000277 RID: 631 RVA: 0x000E3B00 File Offset: 0x000E1700
	public static method __m2mep@?L_ImageProcessInit@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAU_IMAGEPROCESSDATA@@I@Z;

	// Token: 0x04000278 RID: 632 RVA: 0x000E3AF0 File Offset: 0x000E16F0
	public static method __m2mep@?L_ImageProcessSetOutputBits@@$$FYAXPEAU_IMAGEPROCESSDATA@@HH@Z;

	// Token: 0x04000279 RID: 633 RVA: 0x000E3AE0 File Offset: 0x000E16E0
	public static method __m2mep@?L_ImageProcessInitStatus@@$$FYAHPEAU_IMAGEPROCESSDATA@@@Z;

	// Token: 0x0400027A RID: 634 RVA: 0x000E3AD0 File Offset: 0x000E16D0
	public static method __m2mep@?L_IntContourFilterBitmap@@$$FYAHPEAU_BITMAPHANDLE@@FFFHI@Z;

	// Token: 0x0400027B RID: 635 RVA: 0x000E3AC0 File Offset: 0x000E16C0
	public static method __m2mep@?L_ImageProcessInitStatusExt@@$$FYAHPEAU_IMAGEPROCESSDATA@@HH@Z;

	// Token: 0x0400027C RID: 636 RVA: 0x000E3AB0 File Offset: 0x000E16B0
	public static method __m2mep@?L_ImageProcessInitStatusRgn@@$$FYAHPEAU_IMAGEPROCESSDATA@@@Z;

	// Token: 0x0400027D RID: 637 RVA: 0x000E3AA0 File Offset: 0x000E16A0
	public static method __m2mep@?L_ImageProcessInitStatusRgnExt@@$$FYAHPEAU_IMAGEPROCESSDATA@@HH@Z;

	// Token: 0x0400027E RID: 638 RVA: 0x000E3A90 File Offset: 0x000E1690
	public static method __m2mep@?L_ImageProcessInitStatusRct@@$$FYAHPEAU_IMAGEPROCESSDATA@@PEAUtagRECT@@@Z;

	// Token: 0x0400027F RID: 639 RVA: 0x000E3A80 File Offset: 0x000E1680
	public static method __m2mep@?L_ImageProcessInitStatusRctExt@@$$FYAHPEAU_IMAGEPROCESSDATA@@HHPEAUtagRECT@@@Z;

	// Token: 0x04000280 RID: 640 RVA: 0x000E3A70 File Offset: 0x000E1670
	public static method __m2mep@?L_ImageProcessGet@@$$FYAHPEAU_IMAGEPROCESSDATA@@PEAEIPEAI2@Z;

	// Token: 0x04000281 RID: 641 RVA: 0x000E3A60 File Offset: 0x000E1660
	public static method __m2mep@?L_ImageProcessPutReal@@$$FYAHPEAU_IMAGEPROCESSDATA@@PEAEIPEAIIH@Z;

	// Token: 0x04000282 RID: 642 RVA: 0x000E3A50 File Offset: 0x000E1650
	public static method __m2mep@?L_ImageProcessPut@@$$FYAHPEAU_IMAGEPROCESSDATA@@PEAEIPEAII@Z;

	// Token: 0x04000283 RID: 643 RVA: 0x000E3A40 File Offset: 0x000E1640
	public static method __m2mep@?L_ImageProcessPutNoInc@@$$FYAHPEAU_IMAGEPROCESSDATA@@PEAEIPEAII@Z;

	// Token: 0x04000284 RID: 644 RVA: 0x000E3A30 File Offset: 0x000E1630
	public static method __m2mep@?L_ImageProcessGetClipRect@@$$FYAHPEAU_IMAGEPROCESSDATA@@PEAUtagRECT@@@Z;

	// Token: 0x04000285 RID: 645 RVA: 0x000E3A20 File Offset: 0x000E1620
	public static method __m2mep@?L_ImageProcessNumComponents@@$$FYAHPEAU_IMAGEPROCESSDATA@@@Z;

	// Token: 0x04000286 RID: 646 RVA: 0x000E3A10 File Offset: 0x000E1610
	public static method __m2mep@?L_ImageProcessBitsPerComponent@@$$FYAHPEAU_IMAGEPROCESSDATA@@@Z;

	// Token: 0x04000287 RID: 647 RVA: 0x000E3A00 File Offset: 0x000E1600
	public static method __m2mep@?L_ImageProcessGetScanSize@@$$FYAIPEAU_IMAGEPROCESSDATA@@@Z;

	// Token: 0x04000288 RID: 648 RVA: 0x000E39F0 File Offset: 0x000E15F0
	public static method __m2mep@?L_ImageProcessAllocScan@@$$FYAPEAEPEAU_IMAGEPROCESSDATA@@@Z;

	// Token: 0x04000289 RID: 649 RVA: 0x000E39E0 File Offset: 0x000E15E0
	public static method __m2mep@?L_ImageProcessTerm@@$$FYAHPEAU_IMAGEPROCESSDATA@@@Z;

	// Token: 0x0400028A RID: 650 RVA: 0x000E39D0 File Offset: 0x000E15D0
	public static method __m2mep@?L_ImageProcessAllocClipScanData@@$$FYAPEAIPEAU_IMAGEPROCESSDATA@@@Z;

	// Token: 0x0400028B RID: 651 RVA: 0x000E39C0 File Offset: 0x000E15C0
	public static method __m2mep@?L_ImageProcessUpdateStatus@@$$FYAHPEAU_IMAGEPROCESSDATA@@@Z;

	// Token: 0x0400028C RID: 652 RVA: 0x000E39B0 File Offset: 0x000E15B0
	public static method __m2mep@?L_ImageProcessGet8Gray@@$$FYAHPEAU_IMAGEPROCESSDATA@@PEAEIPEAI2@Z;

	// Token: 0x0400028D RID: 653 RVA: 0x000E39A0 File Offset: 0x000E15A0
	public static method __m2mep@?L_ImageProcessPut8Gray@@$$FYAHPEAU_IMAGEPROCESSDATA@@PEAEIPEAII@Z;

	// Token: 0x0400028E RID: 654 RVA: 0x000E3990 File Offset: 0x000E1590
	public static method __m2mep@?L_NoProcessingNeeded@@$$FYAHXZ;

	// Token: 0x0400028F RID: 655 RVA: 0x000E3980 File Offset: 0x000E1580
	public static method __m2mep@?L_InitStatus@@$$FYAHPEAU_STATUSDATA@@@Z;

	// Token: 0x04000290 RID: 656 RVA: 0x000E3970 File Offset: 0x000E1570
	public static method __m2mep@?L_InitStatusStep@@$$FYAHPEAU_STATUSDATA@@H@Z;

	// Token: 0x04000291 RID: 657 RVA: 0x000E3960 File Offset: 0x000E1560
	public static method __m2mep@?L_UpdateStatus@@$$FYAHPEAU_STATUSDATA@@H@Z;

	// Token: 0x04000292 RID: 658 RVA: 0x000E3950 File Offset: 0x000E1550
	public static method __m2mep@?GetMin8@@$$FYAHPEAI@Z;

	// Token: 0x04000293 RID: 659 RVA: 0x000E3940 File Offset: 0x000E1540
	public static method __m2mep@?GetMinFast8@@$$FYAHPEAIHHH@Z;

	// Token: 0x04000294 RID: 660 RVA: 0x000E3930 File Offset: 0x000E1530
	public static method __m2mep@?GetMin16@@$$FYAXPEAPEAIPEAH1@Z;

	// Token: 0x04000295 RID: 661 RVA: 0x000E3920 File Offset: 0x000E1520
	public static method __m2mep@?GetMinFast16@@$$FYAXPEAPEAIHPEAH1H@Z;

	// Token: 0x04000296 RID: 662 RVA: 0x000E3910 File Offset: 0x000E1510
	public static method __m2mep@?GetMax8@@$$FYAHPEAI@Z;

	// Token: 0x04000297 RID: 663 RVA: 0x000E3900 File Offset: 0x000E1500
	public static method __m2mep@?GetMaxFast8@@$$FYAHPEAIH@Z;

	// Token: 0x04000298 RID: 664 RVA: 0x000E38F0 File Offset: 0x000E14F0
	public static method __m2mep@?GetMax16@@$$FYAXPEAPEAIPEAH1@Z;

	// Token: 0x04000299 RID: 665 RVA: 0x000E38E0 File Offset: 0x000E14E0
	public static method __m2mep@?GetMaxFast16@@$$FYAXPEAPEAIHPEAH1H@Z;

	// Token: 0x0400029A RID: 666 RVA: 0x000E38D0 File Offset: 0x000E14D0
	public static method __m2mep@?Dry_AsendScans@@$$FYAXPEAPEAE0HH@Z;

	// Token: 0x0400029B RID: 667 RVA: 0x000E38C0 File Offset: 0x000E14C0
	public static method __m2mep@?L_IntAverageFilterBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x0400029C RID: 668 RVA: 0x000E38B0 File Offset: 0x000E14B0
	public static method __m2mep@?L_IntColorSeparateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAU1@II@Z;

	// Token: 0x0400029D RID: 669 RVA: 0x000E38A0 File Offset: 0x000E14A0
	public static method __m2mep@?L_IntGetMinMaxVal@@$$FYAHPEAU_BITMAPHANDLE@@PEAH1@Z;

	// Token: 0x0400029E RID: 670 RVA: 0x000E3890 File Offset: 0x000E1490
	public static method __m2mep@?AsendScans@@$$FYAXPEAPEAE0HH@Z;

	// Token: 0x0400029F RID: 671 RVA: 0x000E3880 File Offset: 0x000E1480
	public static method __m2mep@?L_IntChangeBitmapIntensity@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040002A0 RID: 672 RVA: 0x000E3870 File Offset: 0x000E1470
	public static method __m2mep@?GetFillColor@@$$FYAXPEAEKHH@Z;

	// Token: 0x040002A1 RID: 673 RVA: 0x000E3860 File Offset: 0x000E1460
	public static method __m2mep@?L_IntInvertBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040002A2 RID: 674 RVA: 0x000E3850 File Offset: 0x000E1450
	public static method __m2mep@?L_IntGetBitmapHistogram@@$$FYAHPEAU_BITMAPHANDLE@@PEA_KIIHH@Z;

	// Token: 0x040002A3 RID: 675 RVA: 0x000E3840 File Offset: 0x000E1440
	public static method __m2mep@?LUTBitmapHistogram@@$$FYAHPEAU_BITMAPHANDLE@@PEA_KIPEAII@Z;

	// Token: 0x040002A4 RID: 676 RVA: 0x000E3830 File Offset: 0x000E1430
	public static method __m2mep@?InitAlisMask@@$$FYAXPEAPEAU_ALISDATA@@@Z;

	// Token: 0x040002A5 RID: 677 RVA: 0x000E3820 File Offset: 0x000E1420
	public static method __m2mep@?L_IntAddBitmapNoise@@$$FYAHPEAU_BITMAPHANDLE@@II@Z;

	// Token: 0x040002A6 RID: 678 RVA: 0x000E3810 File Offset: 0x000E1410
	public static method __m2mep@?L_IntGaussianFilterBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040002A7 RID: 679 RVA: 0x000E3800 File Offset: 0x000E1400
	public static method __m2mep@?GetHistogram8@@$$FYAXPEAPEAEHPEAIHHIIHHH@Z;

	// Token: 0x040002A8 RID: 680 RVA: 0x000E37F0 File Offset: 0x000E13F0
	public static method __m2mep@?GetHistoGray16@@$$FYAXPEAPEAEHPEAPEAIHHHHHHH@Z;

	// Token: 0x040002A9 RID: 681 RVA: 0x000E37E0 File Offset: 0x000E13E0
	public static method __m2mep@?L_IntCombineBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHH0HHI@Z;

	// Token: 0x040002AA RID: 682 RVA: 0x000E37D0 File Offset: 0x000E13D0
	public static method __m2mep@?GetRowRad@@$$FYAXPEAN0HH@Z;

	// Token: 0x040002AB RID: 683 RVA: 0x000E37C0 File Offset: 0x000E13C0
	public static method __m2mep@?L_FreeHandLightBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_LIGHTPARAMS@@@Z;

	// Token: 0x040002AC RID: 684 RVA: 0x000E37B0 File Offset: 0x000E13B0
	public static method __m2mep@?L_TrigLightBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_LIGHTPARAMS@@@Z;

	// Token: 0x040002AD RID: 685 RVA: 0x000E37A0 File Offset: 0x000E13A0
	public static method __m2mep@?L_LinearLightBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_LIGHTPARAMS@@@Z;

	// Token: 0x040002AE RID: 686 RVA: 0x000E3790 File Offset: 0x000E1390
	public static method __m2mep@?CreateMask@@$$FYAHPEAGN@Z;

	// Token: 0x040002AF RID: 687 RVA: 0x000E3780 File Offset: 0x000E1380
	public static method __m2mep@?RGB_YUV@@$$FYAXPEAEPEAFH@Z;

	// Token: 0x040002B0 RID: 688 RVA: 0x000E3770 File Offset: 0x000E1370
	public static method __m2mep@?YUV_RGB@@$$FYAXPEAEPEAFH@Z;

	// Token: 0x040002B1 RID: 689 RVA: 0x000E3760 File Offset: 0x000E1360
	public static method __m2mep@?SBK_IncStatus@@$$FYAHPEAXH@Z;

	// Token: 0x040002B2 RID: 690 RVA: 0x000E3750 File Offset: 0x000E1350
	public static method __m2mep@?L_IntMaxFilterBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040002B3 RID: 691 RVA: 0x000E3740 File Offset: 0x000E1340
	public static method __m2mep@?L_IntMinFilterBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040002B4 RID: 692 RVA: 0x000E3730 File Offset: 0x000E1330
	public static method __m2mep@?GetLine@@$$J0YAHPEAXPEAEHHHH@Z;

	// Token: 0x040002B5 RID: 693 RVA: 0x000E3720 File Offset: 0x000E1320
	public static method __m2mep@?L_IntIntensityDetectBitmap@@$$FYAHPEAU_BITMAPHANDLE@@_K1KKI@Z;

	// Token: 0x040002B6 RID: 694 RVA: 0x000E3710 File Offset: 0x000E1310
	public static method __m2mep@?L_IntColorLevelBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_LVLCLR@@I@Z;

	// Token: 0x040002B7 RID: 695 RVA: 0x000E3700 File Offset: 0x000E1300
	public static method __m2mep@?L_IntEdgeDetectEffectBitmap@@$$FYAHPEAU_BITMAPHANDLE@@III@Z;

	// Token: 0x040002B8 RID: 696 RVA: 0x000E36F0 File Offset: 0x000E12F0
	public static method __m2mep@?AutoColorLevelBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_LVLCLR@@IIIHH@Z;

	// Token: 0x040002B9 RID: 697 RVA: 0x000E36E0 File Offset: 0x000E12E0
	public static method __m2mep@?L_Internal_SkeletonBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040002BA RID: 698 RVA: 0x000E36D0 File Offset: 0x000E12D0
	public static method __m2mep@?L_IntHolesRemovalBitmapRgn@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040002BB RID: 699 RVA: 0x000E36C0 File Offset: 0x000E12C0
	public static method __m2mep@?L_IntLightControlBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAI11I@Z;

	// Token: 0x040002BC RID: 700 RVA: 0x000E36B0 File Offset: 0x000E12B0
	public static method __m2mep@?L_IntGrayScaleBitmapExt@@$$FYAHPEAU_BITMAPHANDLE@@HHH@Z;

	// Token: 0x040002BD RID: 701 RVA: 0x000E36A0 File Offset: 0x000E12A0
	public static method __m2mep@?L_IntGetObjectInfo@@$$FYAHPEAU_BITMAPHANDLE@@PEAI1PEAH1H@Z;

	// Token: 0x040002BE RID: 702 RVA: 0x000E3690 File Offset: 0x000E1290
	public static method __m2mep@?ApplyGaussianFilter@@$$FYAHPEAU_BITMAPHANDLE@@HIHH@Z;

	// Token: 0x040002BF RID: 703 RVA: 0x000E3680 File Offset: 0x000E1280
	public static method __m2mep@?L_IntAutoColorLevelBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_LVLCLR@@III@Z;

	// Token: 0x040002C0 RID: 704 RVA: 0x000E3670 File Offset: 0x000E1270
	public static method __m2mep@?AllocRemapTable@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAIPEAI@Z;

	// Token: 0x040002C1 RID: 705 RVA: 0x000E3660 File Offset: 0x000E1260
	public static method __m2mep@?ConvertToSignedLut@@$$FYAXPEAII@Z;

	// Token: 0x040002C2 RID: 706 RVA: 0x000E3650 File Offset: 0x000E1250
	public static method __m2mep@?GetBitmapHistogram@@$$FYAHPEAU_BITMAPHANDLE@@PEA_KIHH@Z;

	// Token: 0x040002C3 RID: 707 RVA: 0x000E3640 File Offset: 0x000E1240
	public static method __m2mep@?L_IntRemapBitmapIntensity@@$$FYAHPEAU_BITMAPHANDLE@@PEAHIIHH@Z;

	// Token: 0x040002C4 RID: 708 RVA: 0x000E3630 File Offset: 0x000E1230
	public static method __m2mep@?RemapInterval@@$$FYAXHHHHPEAI@Z;

	// Token: 0x040002C5 RID: 709 RVA: 0x000E3620 File Offset: 0x000E1220
	public static method __m2mep@?GetAttrib16@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAH@Z;

	// Token: 0x040002C6 RID: 710 RVA: 0x000E3610 File Offset: 0x000E1210
	public static method __m2mep@?GaussianFilterBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HIH@Z;

	// Token: 0x040002C7 RID: 711 RVA: 0x000E3600 File Offset: 0x000E1200
	public static method __m2mep@?L_ConvertBitmapSignedToUnsigned2@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040002C8 RID: 712 RVA: 0x000E35F0 File Offset: 0x000E11F0
	public static method __m2mep@?RemapBitmapIntensity@@$$FYAHPEAU_BITMAPHANDLE@@PEAIIHH@Z;

	// Token: 0x040002C9 RID: 713 RVA: 0x000E35E0 File Offset: 0x000E11E0
	public static method __m2mep@?FillRange@@$$FYAXPEAIIIII@Z;

	// Token: 0x040002CA RID: 714 RVA: 0x000E35D0 File Offset: 0x000E11D0
	public static method __m2mep@?GetRemapLength@@$$FYAIPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040002CB RID: 715 RVA: 0x000E35C0 File Offset: 0x000E11C0
	public static method __m2mep@?L_IntGetUserLookUpTable@@$$FYAIPEAIIPEAUtagPOINT@@I0@Z;

	// Token: 0x040002CC RID: 716 RVA: 0x000E35B0 File Offset: 0x000E11B0
	public static method __m2mep@?L_IntGetFunctionalLookupTable@@$$FYAIPEAHIHHHI@Z;

	// Token: 0x040002CD RID: 717 RVA: 0x000E35A0 File Offset: 0x000E11A0
	public static method __m2mep@?DuplicatEdgePnt@@$$FYAIPEAUtagPOINT@@I@Z;

	// Token: 0x040002CE RID: 718 RVA: 0x000E3590 File Offset: 0x000E1190
	public static method __m2mep@?CopyPntArray@@$$FYAIPEAUtagPOINT@@0I@Z;

	// Token: 0x040002CF RID: 719 RVA: 0x000E3580 File Offset: 0x000E1180
	public static method __m2mep@?SortUserPnt@@$$FYAIPEAUtagPOINT@@HH@Z;

	// Token: 0x040002D0 RID: 720 RVA: 0x000E3570 File Offset: 0x000E1170
	public static method __m2mep@?L_IntConvertBitmapUnsignedToSigned@@$$FYAHPEAU_BITMAPHANDLE@@IH@Z;

	// Token: 0x040002D1 RID: 721 RVA: 0x000E3560 File Offset: 0x000E1160
	public static method __m2mep@?L_IntConvertBitmapSignedToUnsigned@@$$FYAHPEAU_BITMAPHANDLE@@IH@Z;

	// Token: 0x040002D2 RID: 722 RVA: 0x000E3550 File Offset: 0x000E1150
	public static method __m2mep@?L_IntEdgeDetectorBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HI@Z;

	// Token: 0x040002D3 RID: 723 RVA: 0x000E3540 File Offset: 0x000E1140
	public static method __m2mep@?L_IntGetLinearVOILUT@@$$FYAHPEAU_BITMAPHANDLE@@PEAN1@Z;

	// Token: 0x040002D4 RID: 724 RVA: 0x000E3530 File Offset: 0x000E1130
	public static method __m2mep@?L_IntMotionBlurBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IHH@Z;

	// Token: 0x040002D5 RID: 725 RVA: 0x000E3520 File Offset: 0x000E1120
	public static method __m2mep@?L_IntMultiplyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040002D6 RID: 726 RVA: 0x000E3510 File Offset: 0x000E1110
	public static method __m2mep@?L_IntUserFilterBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_USERFLT@@@Z;

	// Token: 0x040002D7 RID: 727 RVA: 0x000E3500 File Offset: 0x000E1100
	public static method __m2mep@?L_IntGammaCorrectBitmap@@$$FYAHPEAU_BITMAPHANDLE@@II@Z;

	// Token: 0x040002D8 RID: 728 RVA: 0x000E34F0 File Offset: 0x000E10F0
	public static method __m2mep@?L_IntUnsharpMaskBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHI@Z;

	// Token: 0x040002D9 RID: 729 RVA: 0x000E34E0 File Offset: 0x000E10E0
	public static method __m2mep@?L_IntAdaptiveContrastBitmap@@$$FYAHPEAU_BITMAPHANDLE@@III@Z;

	// Token: 0x040002DA RID: 730 RVA: 0x000E34D0 File Offset: 0x000E10D0
	public static method __m2mep@?L_IntGetRgnContourPoints@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAPEAUtagPOINT@@PEAII@Z;

	// Token: 0x040002DB RID: 731 RVA: 0x000E34C0 File Offset: 0x000E10C0
	public static method __m2mep@?L_IntResizeBitmapRgn@@$$FYAHPEAU_BITMAPHANDLE@@IIH@Z;

	// Token: 0x040002DC RID: 732 RVA: 0x000E34B0 File Offset: 0x000E10B0
	public static method __m2mep@?L_IntContBrightIntBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHI@Z;

	// Token: 0x040002DD RID: 733 RVA: 0x000E34A0 File Offset: 0x000E10A0
	public static method __m2mep@?L_IntShiftBitmapData@@$$FYAHPEAU_BITMAPHANDLE@@0IIII@Z;

	// Token: 0x040002DE RID: 734 RVA: 0x00093690 File Offset: 0x00091C90
	internal static $ArrayType$$$BY0CB@$$CB_W ??_C@_1EC@DNPODPOF@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAe?$AAd?$AAB?$AAa?$AAl?$AAl?$AAs?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp@;

	// Token: 0x040002DF RID: 735 RVA: 0x000E5D00 File Offset: 0x000E3900
	public static method __m2mep@??$NewArray@K@LT_Namespace@@$$FYAPEAKHPEB_WPEAK@Z;

	// Token: 0x040002E0 RID: 736 RVA: 0x000E5CF0 File Offset: 0x000E38F0
	public static method __m2mep@??$DeleteArray@K@LT_Namespace@@$$FYAXHPEA_WPEAK@Z;

	// Token: 0x040002E1 RID: 737 RVA: 0x000936D8 File Offset: 0x00091CD8
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@DOJGKGNF@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAL?$AAi?$AAg?$AAh?$AAt?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x040002E2 RID: 738 RVA: 0x000E5CE0 File Offset: 0x000E38E0
	public static method __m2mep@??$NewArray@U_LIGHTINFO@@@LT_Namespace@@$$FYAPEAU_LIGHTINFO@@HPEB_WPEAU1@@Z;

	// Token: 0x040002E3 RID: 739 RVA: 0x000E5CD0 File Offset: 0x000E38D0
	public static method __m2mep@??$DeleteArray@U_LIGHTINFO@@@LT_Namespace@@$$FYAXHPEA_WPEAU_LIGHTINFO@@@Z;

	// Token: 0x040002E4 RID: 740 RVA: 0x00093710 File Offset: 0x00091D10
	internal static $ArrayType$$$BY0CA@$$CB_W ??_C@_1EA@OKMKFECP@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAP?$AAe?$AAr?$AAs?$AAp?$AAe?$AAc?$AAt?$AAi?$AAv?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x040002E5 RID: 741 RVA: 0x000E5CC0 File Offset: 0x000E38C0
	public static method __m2mep@??$NewArray@UtagPOINT@@@LT_Namespace@@$$FYAPEAUtagPOINT@@HPEB_WPEAU1@@Z;

	// Token: 0x040002E6 RID: 742 RVA: 0x000E5CB0 File Offset: 0x000E38B0
	public static method __m2mep@??$DeleteArray@UtagPOINT@@@LT_Namespace@@$$FYAXHPEA_WPEAUtagPOINT@@@Z;

	// Token: 0x040002E7 RID: 743 RVA: 0x00093750 File Offset: 0x00091D50
	internal static $ArrayType$$$BY0CK@$$CB_W ??_C@_1FE@FNBOFJO@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002E8 RID: 744 RVA: 0x000E5CA0 File Offset: 0x000E38A0
	public static method __m2mep@??$L_SetMemory@E@LT_Namespace@@$$FYAXPEAEH_K@Z;

	// Token: 0x040002E9 RID: 745 RVA: 0x000E5C90 File Offset: 0x000E3890
	public static method __m2mep@??$L_SetMemory@PEAE@LT_Namespace@@$$FYAXPEAPEAEH_K@Z;

	// Token: 0x040002EA RID: 746 RVA: 0x000937B0 File Offset: 0x00091DB0
	internal static $ArrayType$$$BY0CJ@$$CB_W ??_C@_1FC@JBHMHOJB@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002EB RID: 747 RVA: 0x00093810 File Offset: 0x00091E10
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@LOLCPABK@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002EC RID: 748 RVA: 0x00093870 File Offset: 0x00091E70
	internal static $ArrayType$$$BY0CM@$$CB_W ??_C@_1FI@GPGJLBI@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002ED RID: 749 RVA: 0x000E3490 File Offset: 0x000E1090
	public static method __m2mep@?abs@@$$FYAJJ@Z;

	// Token: 0x040002EE RID: 750 RVA: 0x000938D0 File Offset: 0x00091ED0
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@EJJCEBEC@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002EF RID: 751 RVA: 0x00093930 File Offset: 0x00091F30
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@LNPKCLJB@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002F0 RID: 752 RVA: 0x00093990 File Offset: 0x00091F90
	internal static $ArrayType$$$BY0CM@$$CB_W ??_C@_1FI@GENCNKIC@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002F1 RID: 753 RVA: 0x000E5C80 File Offset: 0x000E3880
	public static method __m2mep@??$L_SetMemory@G@LT_Namespace@@$$FYAXPEAGH_K@Z;

	// Token: 0x040002F2 RID: 754 RVA: 0x000E5C70 File Offset: 0x000E3870
	public static method __m2mep@??$L_SetMemory@PEAG@LT_Namespace@@$$FYAXPEAPEAGH_K@Z;

	// Token: 0x040002F3 RID: 755 RVA: 0x000E5C60 File Offset: 0x000E3860
	public static method __m2mep@??$L_SetMemory@U_CLRBALLCIRCLELINE@@@LT_Namespace@@$$FYAXPEAU_CLRBALLCIRCLELINE@@H_K@Z;

	// Token: 0x040002F4 RID: 756 RVA: 0x000E5C50 File Offset: 0x000E3850
	public static method __m2mep@??$L_CopyMemory@EE@LT_Namespace@@$$FYAXPEAEPEBE_K@Z;

	// Token: 0x040002F5 RID: 757 RVA: 0x000939F0 File Offset: 0x00091FF0
	internal static $ArrayType$$$BY0DC@$$CB_W ??_C@_1GE@LAPOKOGA@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002F6 RID: 758 RVA: 0x00093A60 File Offset: 0x00092060
	internal static $ArrayType$$$BY0DF@$$CB_W ??_C@_1GK@LDFMFHK@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAL?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002F7 RID: 759 RVA: 0x00093AD0 File Offset: 0x000920D0
	internal static $ArrayType$$$BY0CN@$$CB_W ??_C@_1FK@FCDEBFII@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002F8 RID: 760 RVA: 0x00093B30 File Offset: 0x00092130
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@PDDONAHG@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002F9 RID: 761 RVA: 0x000E5C40 File Offset: 0x000E3840
	public static method __m2mep@??$L_CopyMemory@GG@LT_Namespace@@$$FYAXPEAGPEBG_K@Z;

	// Token: 0x040002FA RID: 762 RVA: 0x000E5C30 File Offset: 0x000E3830
	public static method __m2mep@??$L_SetMemory@PEAPEAE@LT_Namespace@@$$FYAXPEAPEAPEAEH_K@Z;

	// Token: 0x040002FB RID: 763 RVA: 0x000E5C20 File Offset: 0x000E3820
	public static method __m2mep@??$L_SetMemory@PEAPEAG@LT_Namespace@@$$FYAXPEAPEAPEAGH_K@Z;

	// Token: 0x040002FC RID: 764 RVA: 0x00093B90 File Offset: 0x00092190
	internal static $ArrayType$$$BY0CM@$$CB_W ??_C@_1FI@FMDDBFNO@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x040002FD RID: 765 RVA: 0x000E5C10 File Offset: 0x000E3810
	public static method __m2mep@??$L_SetMemory@PEAI@LT_Namespace@@$$FYAXPEAPEAIH_K@Z;

	// Token: 0x040002FE RID: 766 RVA: 0x000E5C00 File Offset: 0x000E3800
	public static method __m2mep@??$L_SetMemory@I@LT_Namespace@@$$FYAXPEAIH_K@Z;

	// Token: 0x040002FF RID: 767 RVA: 0x00093BF0 File Offset: 0x000921F0
	internal static $ArrayType$$$BY0CM@$$CB_W ??_C@_1FI@GEFLMEFK@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000300 RID: 768 RVA: 0x00093C50 File Offset: 0x00092250
	internal static $ArrayType$$$BY0CK@$$CB_W ??_C@_1FE@MKCNJMPC@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000301 RID: 769 RVA: 0x00093CB0 File Offset: 0x000922B0
	internal static $ArrayType$$$BY0CN@$$CB_W ??_C@_1FK@BKHHPIAO@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000302 RID: 770 RVA: 0x000E5BF0 File Offset: 0x000E37F0
	public static method __m2mep@??$L_CopyMemory@EG@LT_Namespace@@$$FYAXPEAEPEBG_K@Z;

	// Token: 0x04000303 RID: 771 RVA: 0x00093D10 File Offset: 0x00092310
	internal static $ArrayType$$$BY0CN@$$CB_W ??_C@_1FK@KKOOCMPC@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000304 RID: 772 RVA: 0x00093D70 File Offset: 0x00092370
	internal static $ArrayType$$$BY0CJ@$$CB_W ??_C@_1FC@EOHEMPNC@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000305 RID: 773 RVA: 0x00093DD0 File Offset: 0x000923D0
	internal static $ArrayType$$$BY0CM@$$CB_W ??_C@_1FI@IPJNFFGO@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000306 RID: 774 RVA: 0x00093E30 File Offset: 0x00092430
	internal static $ArrayType$$$BY0CM@$$CB_W ??_C@_1FI@FLHMGKMH@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000307 RID: 775 RVA: 0x00093E90 File Offset: 0x00092490
	internal static $ArrayType$$$BY0DH@$$CB_W ??_C@_1GO@OICKBOHN@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAL?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000308 RID: 776 RVA: 0x000E5BE0 File Offset: 0x000E37E0
	public static method __m2mep@??$L_SetMemory@H@LT_Namespace@@$$FYAXPEAHH_K@Z;

	// Token: 0x04000309 RID: 777 RVA: 0x000E5BD0 File Offset: 0x000E37D0
	public static method __m2mep@??$L_SetMemory@PEAH@LT_Namespace@@$$FYAXPEAPEAHH_K@Z;

	// Token: 0x0400030A RID: 778 RVA: 0x000E3480 File Offset: 0x000E1080
	public static method __m2mep@?floor@@$$FYAMM@Z;

	// Token: 0x0400030B RID: 779 RVA: 0x00093F00 File Offset: 0x00092500
	internal static $ArrayType$$$BY0CK@$$CB_W ??_C@_1FE@JGLHDKL@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400030C RID: 780 RVA: 0x00093F60 File Offset: 0x00092560
	internal static $ArrayType$$$BY0CP@$$CB_W ??_C@_1FO@GBOBCNHC@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400030D RID: 781 RVA: 0x00093FC0 File Offset: 0x000925C0
	internal static $ArrayType$$$BY0CK@$$CB_W ??_C@_1FE@GBGCHEFL@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400030E RID: 782 RVA: 0x00094020 File Offset: 0x00092620
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@BGNABOJO@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400030F RID: 783 RVA: 0x00094080 File Offset: 0x00092680
	internal static $ArrayType$$$BY0CN@$$CB_W ??_C@_1FK@KPIKFHGD@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000310 RID: 784 RVA: 0x000940E0 File Offset: 0x000926E0
	internal static $ArrayType$$$BY0CJ@$$CB_W ??_C@_1FC@NLNDBLED@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000311 RID: 785 RVA: 0x000E5BC0 File Offset: 0x000E37C0
	public static method __m2mep@??$L_SetMemory@N@LT_Namespace@@$$FYAXPEANH_K@Z;

	// Token: 0x04000312 RID: 786 RVA: 0x00094140 File Offset: 0x00092740
	internal static $ArrayType$$$BY0CK@$$CB_W ??_C@_1FE@IOCGDFDE@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000313 RID: 787 RVA: 0x000941A0 File Offset: 0x000927A0
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@CJLMDLNO@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000314 RID: 788 RVA: 0x00094200 File Offset: 0x00092800
	internal static $ArrayType$$$BY0CP@$$CB_W ??_C@_1FO@JGPJHJJD@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000315 RID: 789 RVA: 0x00094260 File Offset: 0x00092860
	internal static $ArrayType$$$BY0CK@$$CB_W ??_C@_1FE@CPFHCIPN@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000316 RID: 790 RVA: 0x000942C0 File Offset: 0x000928C0
	internal static $ArrayType$$$BY0CJ@$$CB_W ??_C@_1FC@LNOJMNAI@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000317 RID: 791 RVA: 0x00094320 File Offset: 0x00092920
	internal static $ArrayType$$$BY0CK@$$CB_W ??_C@_1FE@JDJAFFDJ@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000318 RID: 792 RVA: 0x00094380 File Offset: 0x00092980
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@ODDINLAM@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000319 RID: 793 RVA: 0x000943E0 File Offset: 0x000929E0
	internal static $ArrayType$$$BY0CP@$$CB_W ??_C@_1FO@PCOMDPPA@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400031A RID: 794 RVA: 0x00094440 File Offset: 0x00092A40
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@COKKGNJP@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400031B RID: 795 RVA: 0x000944A0 File Offset: 0x00092AA0
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@MEDMDHLA@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400031C RID: 796 RVA: 0x00094500 File Offset: 0x00092B00
	internal static $ArrayType$$$BY0CJ@$$CB_W ??_C@_1FC@BABBPMNB@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400031D RID: 797 RVA: 0x00094560 File Offset: 0x00092B60
	internal static $ArrayType$$$BY0CI@$$CB_W ??_C@_1FA@NIAPNFNN@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400031E RID: 798 RVA: 0x000945B0 File Offset: 0x00092BB0
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@FKFGKGED@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400031F RID: 799 RVA: 0x00094610 File Offset: 0x00092C10
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@MCNELBCC@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000320 RID: 800 RVA: 0x00094670 File Offset: 0x00092C70
	internal static $ArrayType$$$BY0CN@$$CB_W ??_C@_1FK@JJFHNEJC@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000321 RID: 801 RVA: 0x000946D0 File Offset: 0x00092CD0
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@MPCDKFFO@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000322 RID: 802 RVA: 0x000E5BB0 File Offset: 0x000E37B0
	public static method __m2mep@??$L_CopyMemory@EX@LT_Namespace@@$$FYAXPEAEPEBX_K@Z;

	// Token: 0x04000323 RID: 803 RVA: 0x00094730 File Offset: 0x00092D30
	internal static $ArrayType$$$BY0CK@$$CB_W ??_C@_1FE@LMKLGBIN@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000324 RID: 804 RVA: 0x00094790 File Offset: 0x00092D90
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@FNKBPMCC@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000325 RID: 805 RVA: 0x000947F0 File Offset: 0x00092DF0
	internal static $ArrayType$$$BY0CJ@$$CB_W ??_C@_1FC@KNHDMHIN@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000326 RID: 806 RVA: 0x000E3470 File Offset: 0x000E1070
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x162ce3f7@@$$J0YAHXZ;

	// Token: 0x04000327 RID: 807 RVA: 0x00094850 File Offset: 0x00092E50
	internal static $ArrayType$$$BY0CK@$$CB_W ??_C@_1FE@DMKPGNGA@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000328 RID: 808 RVA: 0x000948B0 File Offset: 0x00092EB0
	internal static $ArrayType$$$BY0CI@$$CB_W ??_C@_1FA@OHDIBLFH@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000329 RID: 809 RVA: 0x00094900 File Offset: 0x00092F00
	internal static $ArrayType$$$BY0CM@$$CB_W ??_C@_1FI@BIEIBAHP@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400032A RID: 810 RVA: 0x000E3460 File Offset: 0x000E1060
	public static method __m2mep@?abs@@$$FYANN@Z;

	// Token: 0x0400032B RID: 811 RVA: 0x00094960 File Offset: 0x00092F60
	internal static $ArrayType$$$BY0CN@$$CB_W ??_C@_1FK@IDHJFKBP@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400032C RID: 812 RVA: 0x000949C0 File Offset: 0x00092FC0
	internal static $ArrayType$$$BY0CJ@$$CB_W ??_C@_1FC@PMAHJAKG@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400032D RID: 813 RVA: 0x00094A20 File Offset: 0x00093020
	internal static $ArrayType$$$BY0CM@$$CB_W ??_C@_1FI@EEBFPONK@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400032E RID: 814 RVA: 0x00094A80 File Offset: 0x00093080
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@JENFPJKK@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x0400032F RID: 815 RVA: 0x00094AE0 File Offset: 0x000930E0
	internal static $ArrayType$$$BY0CL@$$CB_W ??_C@_1FG@JMIEECDK@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000330 RID: 816 RVA: 0x00094B40 File Offset: 0x00093140
	internal static $ArrayType$$$BY0CN@$$CB_W ??_C@_1FK@KGIPMMLG@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AA?2?$AAl?$AAt?$AAi?$AAm?$AAg?$AAs?$AAf?$AAx?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000331 RID: 817 RVA: 0x000E5BA0 File Offset: 0x000E37A0
	public static method __m2mep@??$L_SetMemory@PEAUtagPOINT@@@LT_Namespace@@$$FYAXPEAPEAUtagPOINT@@H_K@Z;

	// Token: 0x04000332 RID: 818 RVA: 0x000E5B90 File Offset: 0x000E3790
	public static method __m2mep@??$L_SetMemory@UtagPOINT@@@LT_Namespace@@$$FYAXPEAUtagPOINT@@H_K@Z;

	// Token: 0x04000333 RID: 819 RVA: 0x00093278 File Offset: 0x00091878
	public static $ArrayType$$$BY0A@P6AXXZ __xc_z;

	// Token: 0x04000334 RID: 820 RVA: 0x000E300C File Offset: 0x000E0C0C
	public static volatile uint __native_vcclrit_reason;

	// Token: 0x04000335 RID: 821 RVA: 0x00093270 File Offset: 0x00091870
	public static $ArrayType$$$BY0A@P6AXXZ __xc_a;

	// Token: 0x04000336 RID: 822 RVA: 0x00093280 File Offset: 0x00091880
	public static $ArrayType$$$BY0A@P6AHXZ __xi_a;

	// Token: 0x04000337 RID: 823 RVA: 0x000E9A10 File Offset: 0x000E7610
	public static volatile __enative_startup_state __native_startup_state;

	// Token: 0x04000338 RID: 824 RVA: 0x00093290 File Offset: 0x00091890
	public static $ArrayType$$$BY0A@P6AHXZ __xi_z;

	// Token: 0x04000339 RID: 825 RVA: 0x000E9A18 File Offset: 0x000E7618
	public unsafe static volatile void* __native_startup_lock;

	// Token: 0x0400033A RID: 826 RVA: 0x000E3008 File Offset: 0x000E0C08
	public static volatile uint __native_dllmain_reason;

	// Token: 0x0400033B RID: 827 RVA: 0x000E5D20 File Offset: 0x000E3920
	public static nothrow_t nothrow;
}
