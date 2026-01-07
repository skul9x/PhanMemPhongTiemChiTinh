using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using <CppImplementationDetails>;
using <CrtImplementationDetails>;
using Leadtools;
using Leadtools.Codecs;
using Leadtools.Internal;
using LM_Namespace;
using lt.drawing;
using std;

// Token: 0x02000001 RID: 1
internal class <Module>
{
	// Token: 0x06000001 RID: 1 RVA: 0x0004EC80 File Offset: 0x0004E080
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInDllMain()
	{
		return (<Module>.__native_dllmain_reason != uint.MaxValue) ? 1 : 0;
	}

	// Token: 0x06000002 RID: 2 RVA: 0x0004EC9C File Offset: 0x0004E09C
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInProcessAttach()
	{
		return (<Module>.__native_dllmain_reason == 1U) ? 1 : 0;
	}

	// Token: 0x06000003 RID: 3 RVA: 0x0004ECB4 File Offset: 0x0004E0B4
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInProcessDetach()
	{
		return (<Module>.__native_dllmain_reason == 0U) ? 1 : 0;
	}

	// Token: 0x06000004 RID: 4 RVA: 0x0004ECCC File Offset: 0x0004E0CC
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInVcclrit()
	{
		return (<Module>.__native_vcclrit_reason != uint.MaxValue) ? 1 : 0;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x0004ECE8 File Offset: 0x0004E0E8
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

	// Token: 0x06000006 RID: 6 RVA: 0x0004ED50 File Offset: 0x0004E150
	internal unsafe static int <CrtImplementationDetails>.DefaultDomain.DoNothing(void* cookie)
	{
		GC.KeepAlive(int.MaxValue);
		return 0;
	}

	// Token: 0x06000007 RID: 7 RVA: 0x0004ED70 File Offset: 0x0004E170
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

	// Token: 0x06000008 RID: 8 RVA: 0x0004EDC4 File Offset: 0x0004E1C4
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

	// Token: 0x06000009 RID: 9 RVA: 0x0004EE44 File Offset: 0x0004E244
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

	// Token: 0x0600000A RID: 10 RVA: 0x0004EE80 File Offset: 0x0004E280
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.DefaultDomain.NeedsUninitialization()
	{
		return <Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;
	}

	// Token: 0x0600000B RID: 11 RVA: 0x0004EE94 File Offset: 0x0004E294
	internal static void <CrtImplementationDetails>.DefaultDomain.Initialize()
	{
		<Module>.<CrtImplementationDetails>.DoCallBackInDefaultDomain(<Module>.__unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z, null);
	}

	// Token: 0x0600000C RID: 12 RVA: 0x000501C4 File Offset: 0x0004F5C4
	internal static void ??__E?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600000D RID: 13 RVA: 0x000501D8 File Offset: 0x0004F5D8
	internal static void ??__E?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600000E RID: 14 RVA: 0x000501EC File Offset: 0x0004F5EC
	internal static void ??__E?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA@@YMXXZ()
	{
		<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA = false;
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00050200 File Offset: 0x0004F600
	internal static void ??__E?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000010 RID: 16 RVA: 0x00050214 File Offset: 0x0004F614
	internal static void ??__E?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00050228 File Offset: 0x0004F628
	internal static void ??__E?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000012 RID: 18 RVA: 0x0005023C File Offset: 0x0004F63C
	internal static void ??__E?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000013 RID: 19 RVA: 0x0004F080 File Offset: 0x0004E480
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeVtables(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during vtable initialization.\n");
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initterm_m((method*)(&<Module>.?A0xf0db7bd7.__xi_vt_a), (method*)(&<Module>.?A0xf0db7bd7.__xi_vt_z));
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x0004F0B4 File Offset: 0x0004E4B4
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeDefaultAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load while attempting to initialize the default appdomain.\n");
		<Module>.<CrtImplementationDetails>.DefaultDomain.Initialize();
	}

	// Token: 0x06000015 RID: 21 RVA: 0x0004F0D4 File Offset: 0x0004E4D4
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

	// Token: 0x06000016 RID: 22 RVA: 0x0004F170 File Offset: 0x0004E570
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

	// Token: 0x06000017 RID: 23 RVA: 0x0004F1B0 File Offset: 0x0004E5B0
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializePerAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during appdomain initialization.\n");
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initatexit_app_domain();
		<Module>._initterm_m((method*)(&<Module>.?A0xf0db7bd7.__xc_ma_a), (method*)(&<Module>.?A0xf0db7bd7.__xc_ma_z));
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x0004F1EC File Offset: 0x0004E5EC
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeUninitializer(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during registration for the unload events.\n");
		<Module>.<CrtImplementationDetails>.RegisterModuleUninitializer(new EventHandler(<Module>.<CrtImplementationDetails>.LanguageSupport.DomainUnload));
	}

	// Token: 0x06000019 RID: 25 RVA: 0x0004F218 File Offset: 0x0004E618
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[DebuggerStepThrough]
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

	// Token: 0x0600001A RID: 26 RVA: 0x0004EEB0 File Offset: 0x0004E2B0
	internal static void <CrtImplementationDetails>.LanguageSupport.UninitializeAppDomain()
	{
		<Module>._app_exit_callback();
	}

	// Token: 0x0600001B RID: 27 RVA: 0x0004EEC4 File Offset: 0x0004E2C4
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

	// Token: 0x0600001C RID: 28 RVA: 0x0004EF00 File Offset: 0x0004E300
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

	// Token: 0x0600001D RID: 29 RVA: 0x0004EF38 File Offset: 0x0004E338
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

	// Token: 0x0600001E RID: 30 RVA: 0x0004EF74 File Offset: 0x0004E374
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[DebuggerStepThrough]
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

	// Token: 0x0600001F RID: 31 RVA: 0x0004F320 File Offset: 0x0004E720
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[DebuggerStepThrough]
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

	// Token: 0x06000020 RID: 32 RVA: 0x0004F410 File Offset: 0x0004E810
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

	// Token: 0x06000021 RID: 33 RVA: 0x0004F3DC File Offset: 0x0004E7DC
	internal unsafe static LanguageSupport* <CrtImplementationDetails>.LanguageSupport.{ctor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{ctor}(A_0);
		return A_0;
	}

	// Token: 0x06000022 RID: 34 RVA: 0x0004F3F8 File Offset: 0x0004E7F8
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.{dtor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{dtor}(A_0);
	}

	// Token: 0x06000023 RID: 35 RVA: 0x0004EFE8 File Offset: 0x0004E3E8
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* {ctor}(gcroot<System::String\u0020^>* A_0)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(null)).ToPointer();
		return A_0;
	}

	// Token: 0x06000024 RID: 36 RVA: 0x0004F00C File Offset: 0x0004E40C
	[DebuggerStepThrough]
	internal unsafe static void {dtor}(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x06000025 RID: 37 RVA: 0x0004F034 File Offset: 0x0004E434
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* =(gcroot<System::String\u0020^>* A_0, string t)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Target = t;
		return A_0;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x0004F05C File Offset: 0x0004E45C
	internal unsafe static string PE$AAVString@System@@(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x0004F460 File Offset: 0x0004E860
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

	// Token: 0x06000028 RID: 40 RVA: 0x0004F93C File Offset: 0x0004ED3C
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock._lock_Construct(object value)
	{
		<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA = null;
		<Module>.<CrtImplementationDetails>.AtExitLock._lock_Set(value);
	}

	// Token: 0x06000029 RID: 41 RVA: 0x0004F490 File Offset: 0x0004E890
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

	// Token: 0x0600002A RID: 42 RVA: 0x0004F4E0 File Offset: 0x0004E8E0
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

	// Token: 0x0600002B RID: 43 RVA: 0x0004F504 File Offset: 0x0004E904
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

	// Token: 0x0600002C RID: 44 RVA: 0x0004F52C File Offset: 0x0004E92C
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.AtExitLock.IsInitialized()
	{
		return (<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get() != null) ? 1 : 0;
	}

	// Token: 0x0600002D RID: 45 RVA: 0x0004F958 File Offset: 0x0004ED58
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

	// Token: 0x0600002E RID: 46 RVA: 0x0004F548 File Offset: 0x0004E948
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.RemoveRef()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA += -1;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x0600002F RID: 47 RVA: 0x0004F570 File Offset: 0x0004E970
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.Enter()
	{
		Monitor.Enter(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
	}

	// Token: 0x06000030 RID: 48 RVA: 0x0004F588 File Offset: 0x0004E988
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.Exit()
	{
		Monitor.Exit(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
	}

	// Token: 0x06000031 RID: 49 RVA: 0x0004F5A0 File Offset: 0x0004E9A0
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

	// Token: 0x06000032 RID: 50 RVA: 0x0004F5C4 File Offset: 0x0004E9C4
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

	// Token: 0x06000033 RID: 51 RVA: 0x0004F990 File Offset: 0x0004ED90
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool __alloc_global_lock()
	{
		<Module>.<CrtImplementationDetails>.AtExitLock.AddRef();
		return <Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized();
	}

	// Token: 0x06000034 RID: 52 RVA: 0x0004F548 File Offset: 0x0004E948
	[DebuggerStepThrough]
	internal static void __dealloc_global_lock()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA += -1;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x06000035 RID: 53 RVA: 0x0004F5E8 File Offset: 0x0004E9E8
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

	// Token: 0x06000036 RID: 54 RVA: 0x0004F760 File Offset: 0x0004EB60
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

	// Token: 0x06000037 RID: 55 RVA: 0x0004F9A8 File Offset: 0x0004EDA8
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

	// Token: 0x06000038 RID: 56 RVA: 0x0004F9F0 File Offset: 0x0004EDF0
	internal static method _onexit_m(method _Function)
	{
		return (<Module>._atexit_m(_Function) == -1) ? 0L : _Function;
	}

	// Token: 0x06000039 RID: 57 RVA: 0x0004F80C File Offset: 0x0004EC0C
	internal unsafe static int _atexit_m(method func)
	{
		return <Module>._atexit_helper(<Module>._encode_pointer(func), &<Module>.?A0xc4a6f7f0.__exit_list_size, &<Module>.?A0xc4a6f7f0.__onexitend_m, &<Module>.?A0xc4a6f7f0.__onexitbegin_m);
	}

	// Token: 0x0600003A RID: 58 RVA: 0x0004FA0C File Offset: 0x0004EE0C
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

	// Token: 0x0600003B RID: 59 RVA: 0x0004F834 File Offset: 0x0004EC34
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

	// Token: 0x0600003C RID: 60 RVA: 0x0004FA50 File Offset: 0x0004EE50
	internal static method _onexit_m_appdomain(method _Function)
	{
		return (<Module>._atexit_m_appdomain(_Function) == -1) ? 0L : _Function;
	}

	// Token: 0x0600003D RID: 61 RVA: 0x0004F914 File Offset: 0x0004ED14
	[DebuggerStepThrough]
	internal unsafe static int _atexit_m_appdomain(method func)
	{
		return <Module>._atexit_helper(<Module>._encode_pointer(func), &<Module>.__exit_list_size_app_domain, &<Module>.__onexitend_app_domain, &<Module>.__onexitbegin_app_domain);
	}

	// Token: 0x0600003E RID: 62 RVA: 0x0004FA6C File Offset: 0x0004EE6C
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

	// Token: 0x0600003F RID: 63 RVA: 0x0004FA9C File Offset: 0x0004EE9C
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

	// Token: 0x06000040 RID: 64 RVA: 0x0004FAC4 File Offset: 0x0004EEC4
	[DebuggerStepThrough]
	internal static ModuleHandle <CrtImplementationDetails>.ThisModule.Handle()
	{
		return typeof(ThisModule).Module.ModuleHandle;
	}

	// Token: 0x06000041 RID: 65 RVA: 0x0004FB14 File Offset: 0x0004EF14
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

	// Token: 0x06000042 RID: 66 RVA: 0x0004FAE8 File Offset: 0x0004EEE8
	[DebuggerStepThrough]
	internal static method <CrtImplementationDetails>.ThisModule.ResolveMethod<void\u0020const\u0020*\u0020__clrcall(void)>(method methodToken)
	{
		return <Module>.<CrtImplementationDetails>.ThisModule.Handle().ResolveMethodHandle(methodToken).GetFunctionPointer().ToPointer();
	}

	// Token: 0x06000043 RID: 67 RVA: 0x0004FB44 File Offset: 0x0004EF44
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

	// Token: 0x06000044 RID: 68 RVA: 0x0004FB44 File Offset: 0x0004EF44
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

	// Token: 0x06000045 RID: 69 RVA: 0x0004FB88 File Offset: 0x0004EF88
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

	// Token: 0x06000046 RID: 70 RVA: 0x000501AC File Offset: 0x0004F5AC
	internal static void ??__E?A0xd4ed5059@LT_NaN@@YMXXZ()
	{
		<Module>.?A0xd4ed5059.LT_NaN = <Module>.?A0xd4ed5059._mynan;
	}

	// Token: 0x06000047 RID: 71 RVA: 0x00001000 File Offset: 0x00000400
	internal static int L_GetScreenDpiX()
	{
		return LtSystemExports.L_GetScreenDpiX();
	}

	// Token: 0x06000048 RID: 72 RVA: 0x00001014 File Offset: 0x00000414
	internal static int L_GetScreenDpiY()
	{
		return LtSystemExports.L_GetScreenDpiY();
	}

	// Token: 0x06000049 RID: 73 RVA: 0x00001028 File Offset: 0x00000428
	internal unsafe static void* L_MemoryCopy(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCopy(dest, src, count);
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00046764 File Offset: 0x00045B64
	internal unsafe static void L_MemoryMove(void* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryMove(dest, src, count);
	}

	// Token: 0x0600004B RID: 75 RVA: 0x0002F57C File Offset: 0x0002E97C
	internal unsafe static int L_MemoryCompare(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare(dest, src, count);
	}

	// Token: 0x0600004C RID: 76 RVA: 0x00001040 File Offset: 0x00000440
	internal unsafe static int L_MemoryCompareI(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompareI(dest, src, count);
	}

	// Token: 0x0600004D RID: 77 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_MemorySet(void* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet(dest, c, count);
	}

	// Token: 0x0600004E RID: 78 RVA: 0x0002F564 File Offset: 0x0002E964
	internal unsafe static void* L_MemoryChr(void* buf, int c, ulong count)
	{
		return LtSystemExports.L_MemoryChr(buf, c, count);
	}

	// Token: 0x0600004F RID: 79 RVA: 0x00001058 File Offset: 0x00000458
	internal unsafe static void* L_GlobalAlloc(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalAlloc(num, size, line, fileName);
	}

	// Token: 0x06000050 RID: 80 RVA: 0x00001070 File Offset: 0x00000470
	internal unsafe static void* L_GlobalAllocInit(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalAllocInit(num, size, line, fileName);
	}

	// Token: 0x06000051 RID: 81 RVA: 0x00001088 File Offset: 0x00000488
	internal unsafe static void* L_GlobalRealloc(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalRealloc(ptr, size, line, fileName);
	}

	// Token: 0x06000052 RID: 82 RVA: 0x000010A0 File Offset: 0x000004A0
	internal unsafe static int L_GlobalFree(void* ptr, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalFree(ptr, line, fileName);
	}

	// Token: 0x06000053 RID: 83 RVA: 0x000010B8 File Offset: 0x000004B8
	internal unsafe static void* L_LocalAlloc(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalAlloc(num, size, line, fileName);
	}

	// Token: 0x06000054 RID: 84 RVA: 0x000010D0 File Offset: 0x000004D0
	internal unsafe static void* L_LocalAllocInit(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalAllocInit(num, size, line, fileName);
	}

	// Token: 0x06000055 RID: 85 RVA: 0x000010E8 File Offset: 0x000004E8
	internal unsafe static void* L_LocalRealloc(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalRealloc(ptr, size, line, fileName);
	}

	// Token: 0x06000056 RID: 86 RVA: 0x00001100 File Offset: 0x00000500
	internal unsafe static void* L_LocalReallocInit(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalReallocInit(ptr, size, line, fileName);
	}

	// Token: 0x06000057 RID: 87 RVA: 0x00001118 File Offset: 0x00000518
	internal unsafe static void L_LocalFree(void* ptr, int line, char* fileName)
	{
		LtSystemExports.L_LocalFree(ptr, line, fileName);
	}

	// Token: 0x06000058 RID: 88 RVA: 0x00001130 File Offset: 0x00000530
	internal unsafe static void* L_OsAllocHandle(uint type, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_OsAllocHandle(type, size, line, fileName);
	}

	// Token: 0x06000059 RID: 89 RVA: 0x00001148 File Offset: 0x00000548
	internal unsafe static void* L_OsAllocHandleInit(uint flags, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_OsAllocHandleInit(flags, size, line, fileName);
	}

	// Token: 0x0600005A RID: 90 RVA: 0x00001160 File Offset: 0x00000560
	internal unsafe static void* L_OsReallocHandle(void* handle, ulong size, uint flags, int line, char* fileName)
	{
		return LtSystemExports.L_OsReallocHandle(handle, size, flags, line, fileName);
	}

	// Token: 0x0600005B RID: 91 RVA: 0x00001178 File Offset: 0x00000578
	internal unsafe static void* L_OsLockHandle(void* handle)
	{
		return LtSystemExports.L_OsLockHandle(handle);
	}

	// Token: 0x0600005C RID: 92 RVA: 0x0000118C File Offset: 0x0000058C
	internal unsafe static int L_OsUnlockHandle(void* handle)
	{
		return LtSystemExports.L_OsUnlockHandle(handle);
	}

	// Token: 0x0600005D RID: 93 RVA: 0x000011A0 File Offset: 0x000005A0
	internal unsafe static void* L_OsFreeHandle(void* handle, int line, char* fileName)
	{
		return LtSystemExports.L_OsFreeHandle(handle, line, fileName);
	}

	// Token: 0x0600005E RID: 94 RVA: 0x000011B8 File Offset: 0x000005B8
	internal static void L_ResourceLogStart(uint maxAllocSize)
	{
		LtSystemExports.L_ResourceLogStart(maxAllocSize);
	}

	// Token: 0x0600005F RID: 95 RVA: 0x000011CC File Offset: 0x000005CC
	internal unsafe static void L_ResourceLogStop(char* logFileName)
	{
		LtSystemExports.L_ResourceLogStop(logFileName);
	}

	// Token: 0x06000060 RID: 96 RVA: 0x000011E0 File Offset: 0x000005E0
	internal unsafe static void L_ResourceLog(RESOURCE_LOG_TYPE type, ulong size, uint width, uint height, uint bitsPerPixel, int line, char* fileName)
	{
		LtSystemExports.L_ResourceLog((RESOURCE_LOG_TYPE)type, size, width, height, bitsPerPixel, line, fileName);
	}

	// Token: 0x06000061 RID: 97 RVA: 0x000011FC File Offset: 0x000005FC
	internal unsafe static void L_ResourceAdd(RESOURCE_TYPE type, void* handle, int line, char* fileName)
	{
		LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)type, handle, line, fileName);
	}

	// Token: 0x06000062 RID: 98 RVA: 0x00001214 File Offset: 0x00000614
	internal unsafe static void L_ResourceRemove(RESOURCE_TYPE type, void* handle, int line, char* fileName)
	{
		LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)type, handle, line, fileName);
	}

	// Token: 0x06000063 RID: 99 RVA: 0x0000122C File Offset: 0x0000062C
	internal static void L_ResourceLeakDetect(int enable)
	{
		LtSystemExports.L_ResourceLeakDetect(enable);
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00001240 File Offset: 0x00000640
	internal unsafe static void L_ResourceLeakReport(char* fileName)
	{
		LtSystemExports.L_ResourceLeakReport(fileName);
	}

	// Token: 0x06000065 RID: 101 RVA: 0x00001254 File Offset: 0x00000654
	internal unsafe static sbyte* L_Setlocale(int category, sbyte* locale)
	{
		return LtSystemExports.L_Setlocale(category, locale);
	}

	// Token: 0x06000066 RID: 102 RVA: 0x00001268 File Offset: 0x00000668
	internal unsafe static HDC__* L_WinCreateDCA(sbyte* pwszDriver, sbyte* pwszDevice, sbyte* pszPort, _devicemodeA* pdm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDCA(pwszDriver, pwszDevice, pszPort, (void*)pdm, line, fileName);
	}

	// Token: 0x06000067 RID: 103 RVA: 0x00001284 File Offset: 0x00000684
	internal unsafe static HDC__* L_WinCreateDCW(char* pwszDriver, char* pwszDevice, char* pszPort, _devicemodeW* pdm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDCW(pwszDriver, pwszDevice, pszPort, (void*)pdm, line, fileName);
	}

	// Token: 0x06000068 RID: 104 RVA: 0x000012A0 File Offset: 0x000006A0
	internal unsafe static HDC__* L_WinCreateCompatibleDC(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateCompatibleDC((void*)hdc, line, fileName);
	}

	// Token: 0x06000069 RID: 105 RVA: 0x000012B8 File Offset: 0x000006B8
	internal unsafe static int L_WinDeleteDC(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteDC((void*)hdc, line, fileName);
	}

	// Token: 0x0600006A RID: 106 RVA: 0x000012D0 File Offset: 0x000006D0
	internal unsafe static HDC__* L_WinGetDC(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetDC((void*)hWnd, line, fileName);
	}

	// Token: 0x0600006B RID: 107 RVA: 0x000012E8 File Offset: 0x000006E8
	internal unsafe static HDC__* L_WinGetDCEx(HWND__* hWnd, HRGN__* hrgnClip, uint flags, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetDCEx((void*)hWnd, (void*)hrgnClip, flags, line, fileName);
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00001300 File Offset: 0x00000700
	internal unsafe static HDC__* L_WinGetWindowDC(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetWindowDC((void*)hWnd, line, fileName);
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00001318 File Offset: 0x00000718
	internal unsafe static int L_WinReleaseDC(HWND__* hWnd, HDC__* hDC, int line, char* fileName)
	{
		return LtSystemExports.L_WinReleaseDC((void*)hWnd, (void*)hDC, line, fileName);
	}

	// Token: 0x0600006E RID: 110 RVA: 0x00001330 File Offset: 0x00000730
	internal unsafe static int L_WinDeleteObject(void* ho, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteObject(ho, line, fileName);
	}

	// Token: 0x0600006F RID: 111 RVA: 0x00001348 File Offset: 0x00000748
	internal unsafe static HBITMAP__* L_WinCreateBitmap(int nWidth, int nHeight, uint nPlanes, uint nBitCount, void* lpBits, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBitmap(nWidth, nHeight, nPlanes, nBitCount, lpBits, line, fileName);
	}

	// Token: 0x06000070 RID: 112 RVA: 0x00001364 File Offset: 0x00000764
	internal unsafe static HBITMAP__* L_WinCreateBitmapIndirect(tagBITMAP* pbm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBitmapIndirect((void*)pbm, line, fileName);
	}

	// Token: 0x06000071 RID: 113 RVA: 0x0000137C File Offset: 0x0000077C
	internal unsafe static HBITMAP__* L_WinCreateCompatibleBitmap(HDC__* hdc, int cx, int cy, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateCompatibleBitmap((void*)hdc, cx, cy, line, fileName);
	}

	// Token: 0x06000072 RID: 114 RVA: 0x00001394 File Offset: 0x00000794
	internal unsafe static HBITMAP__* L_WinCreateDIBitmap(HDC__* hdc, tagBITMAPINFOHEADER* pbmih, uint flInit, void* pjBits, tagBITMAPINFO* pbmi, uint iUsage, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBitmap((void*)hdc, (void*)pbmih, flInit, pjBits, (void*)pbmi, iUsage, line, fileName);
	}

	// Token: 0x06000073 RID: 115 RVA: 0x000013B4 File Offset: 0x000007B4
	internal unsafe static HBITMAP__* L_WinCreateDIBSection(HDC__* hdc, tagBITMAPINFO* lpbmi, uint usage, void** ppvBits, void* hSection, uint offset, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBSection((void*)hdc, (void*)lpbmi, usage, ppvBits, hSection, offset, line, fileName);
	}

	// Token: 0x06000074 RID: 116 RVA: 0x000013D4 File Offset: 0x000007D4
	internal unsafe static HBITMAP__* L_WinLoadBitmapA(HINSTANCE__* hInstance, sbyte* lpBitmapName, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadBitmapA((void*)hInstance, lpBitmapName, line, fileName);
	}

	// Token: 0x06000075 RID: 117 RVA: 0x000013EC File Offset: 0x000007EC
	internal unsafe static HBITMAP__* L_WinLoadBitmapW(HINSTANCE__* hInstance, char* lpBitmapName, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadBitmapW((void*)hInstance, lpBitmapName, line, fileName);
	}

	// Token: 0x06000076 RID: 118 RVA: 0x00001404 File Offset: 0x00000804
	internal unsafe static void* L_WinLoadImageA(HINSTANCE__* hInstance, sbyte* name, uint type, int cx, int cy, uint fuLoad, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadImageA((void*)hInstance, name, type, cx, cy, fuLoad, line, fileName);
	}

	// Token: 0x06000077 RID: 119 RVA: 0x00001424 File Offset: 0x00000824
	internal unsafe static void* L_WinLoadImageW(HINSTANCE__* hInstance, char* name, uint type, int cx, int cy, uint fuLoad, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadImageW((void*)hInstance, name, type, cx, cy, fuLoad, line, fileName);
	}

	// Token: 0x06000078 RID: 120 RVA: 0x00001444 File Offset: 0x00000844
	internal unsafe static HPEN__* L_WinCreatePen(int iStyle, int cWidth, uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePen(iStyle, cWidth, color, line, fileName);
	}

	// Token: 0x06000079 RID: 121 RVA: 0x0000145C File Offset: 0x0000085C
	internal unsafe static HPEN__* L_WinCreatePenIndirect(tagLOGPEN* plpen, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePenIndirect((void*)plpen, line, fileName);
	}

	// Token: 0x0600007A RID: 122 RVA: 0x00001474 File Offset: 0x00000874
	internal unsafe static HPEN__* L_WinExtCreatePen(uint iPenStyle, uint cWidth, tagLOGBRUSH* plbrush, uint cStyle, uint* pstyle, int line, char* fileName)
	{
		return LtSystemExports.L_WinExtCreatePen(iPenStyle, cWidth, (void*)plbrush, cStyle, pstyle, line, fileName);
	}

	// Token: 0x0600007B RID: 123 RVA: 0x00001490 File Offset: 0x00000890
	internal unsafe static HBRUSH__* L_WinCreateBrushIndirect(tagLOGBRUSH* plbrush, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBrushIndirect((void*)plbrush, line, fileName);
	}

	// Token: 0x0600007C RID: 124 RVA: 0x000014A8 File Offset: 0x000008A8
	internal unsafe static HBRUSH__* L_WinCreateDIBPatternBrushPt(void* lpPackedDIB, uint iUsage, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBPatternBrushPt(lpPackedDIB, iUsage, line, fileName);
	}

	// Token: 0x0600007D RID: 125 RVA: 0x000014C0 File Offset: 0x000008C0
	internal unsafe static HBRUSH__* L_WinCreateHatchBrush(int iHatch, uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateHatchBrush(iHatch, color, line, fileName);
	}

	// Token: 0x0600007E RID: 126 RVA: 0x000014D8 File Offset: 0x000008D8
	internal unsafe static HBRUSH__* L_WinCreatePatternBrush(HBITMAP__* hbm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePatternBrush((void*)hbm, line, fileName);
	}

	// Token: 0x0600007F RID: 127 RVA: 0x000014F0 File Offset: 0x000008F0
	internal unsafe static HBRUSH__* L_WinCreateSolidBrush(uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateSolidBrush(color, line, fileName);
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00001508 File Offset: 0x00000908
	internal unsafe static HPALETTE__* L_WinCreatePalette(tagLOGPALETTE* plpal, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePalette((void*)plpal, line, fileName);
	}

	// Token: 0x06000081 RID: 129 RVA: 0x00001520 File Offset: 0x00000920
	internal unsafe static HFONT__* L_WinCreateFontA(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, sbyte* pszFaceName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontA(cHeight, cWidth, cEscapement, cOrientation, cWeight, bItalic, bUnderline, bStrikeOut, iCharSet, iOutPrecision, iClipPrecision, iQuality, iPitchAndFamily, pszFaceName, line, fileName);
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00001550 File Offset: 0x00000950
	internal unsafe static HFONT__* L_WinCreateFontW(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, char* pszFaceName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontW(cHeight, cWidth, cEscapement, cOrientation, cWeight, bItalic, bUnderline, bStrikeOut, iCharSet, iOutPrecision, iClipPrecision, iQuality, iPitchAndFamily, pszFaceName, line, fileName);
	}

	// Token: 0x06000083 RID: 131 RVA: 0x00001580 File Offset: 0x00000980
	internal unsafe static HFONT__* L_WinCreateFontIndirectA(tagLOGFONTA* lplf, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontIndirectA((void*)lplf, line, fileName);
	}

	// Token: 0x06000084 RID: 132 RVA: 0x00001598 File Offset: 0x00000998
	internal unsafe static HFONT__* L_WinCreateFontIndirectW(tagLOGFONTW* lplf, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontIndirectW((void*)lplf, line, fileName);
	}

	// Token: 0x06000085 RID: 133 RVA: 0x000015B0 File Offset: 0x000009B0
	internal unsafe static HRGN__* L_WinCreateEllipticRgn(int x1, int y1, int x2, int y2, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEllipticRgn(x1, y1, x2, y2, line, fileName);
	}

	// Token: 0x06000086 RID: 134 RVA: 0x000015CC File Offset: 0x000009CC
	internal unsafe static HRGN__* L_WinCreateEllipticRgnIndirect(tagRECT* lprect, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEllipticRgnIndirect((void*)lprect, line, fileName);
	}

	// Token: 0x06000087 RID: 135 RVA: 0x000015E4 File Offset: 0x000009E4
	internal unsafe static HRGN__* L_WinCreatePolygonRgn(tagPOINT* pptl, int cPoint, int iMode, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePolygonRgn((void*)pptl, cPoint, iMode, line, fileName);
	}

	// Token: 0x06000088 RID: 136 RVA: 0x000015FC File Offset: 0x000009FC
	internal unsafe static HRGN__* L_WinCreatePolyPolygonRgn(tagPOINT* pptl, int* pc, int cPoly, int iMode, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePolyPolygonRgn((void*)pptl, pc, cPoly, iMode, line, fileName);
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00001618 File Offset: 0x00000A18
	internal unsafe static HRGN__* L_WinCreateRectRgn(int x1, int y1, int x2, int y2, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRectRgn(x1, y1, x2, y2, line, fileName);
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00001634 File Offset: 0x00000A34
	internal unsafe static HRGN__* L_WinCreateRectRgnIndirect(tagRECT* lprect, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRectRgnIndirect((void*)lprect, line, fileName);
	}

	// Token: 0x0600008B RID: 139 RVA: 0x0000164C File Offset: 0x00000A4C
	internal unsafe static HRGN__* L_WinCreateRoundRectRgn(int x1, int y1, int x2, int y2, int w, int h, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRoundRectRgn(x1, y1, x2, y2, w, h, line, fileName);
	}

	// Token: 0x0600008C RID: 140 RVA: 0x0000166C File Offset: 0x00000A6C
	internal unsafe static HRGN__* L_WinExtCreateRegion(tagXFORM* lpx, uint nCount, _RGNDATA* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinExtCreateRegion((void*)lpx, nCount, (void*)lpData, line, fileName);
	}

	// Token: 0x0600008D RID: 141 RVA: 0x00001684 File Offset: 0x00000A84
	internal unsafe static HRGN__* L_WinPathToRegion(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinPathToRegion((void*)hdc, line, fileName);
	}

	// Token: 0x0600008E RID: 142 RVA: 0x0000169C File Offset: 0x00000A9C
	internal unsafe static int L_WinCloseHandle(void* hObject, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseHandle(hObject, line, fileName);
	}

	// Token: 0x0600008F RID: 143 RVA: 0x000016B4 File Offset: 0x00000AB4
	internal unsafe static HWND__* L_WinCreateWindowExA(uint dwExStyle, sbyte* lpClassName, sbyte* lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, HWND__* hWndParent, HMENU__* hMenu, HINSTANCE__* hInstance, void* lpParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateWindowExA(dwExStyle, lpClassName, lpWindowName, dwStyle, X, Y, nWidth, nHeight, (void*)hWndParent, (void*)hMenu, (void*)hInstance, lpParam, line, fileName);
	}

	// Token: 0x06000090 RID: 144 RVA: 0x000016E0 File Offset: 0x00000AE0
	internal unsafe static HWND__* L_WinCreateWindowExW(uint dwExStyle, char* lpClassName, char* lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, HWND__* hWndParent, HMENU__* hMenu, HINSTANCE__* hInstance, void* lpParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateWindowExW(dwExStyle, lpClassName, lpWindowName, dwStyle, X, Y, nWidth, nHeight, (void*)hWndParent, (void*)hMenu, (void*)hInstance, lpParam, line, fileName);
	}

	// Token: 0x06000091 RID: 145 RVA: 0x0000170C File Offset: 0x00000B0C
	internal unsafe static int L_WinDestroyWindow(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinDestroyWindow((void*)hWnd, line, fileName);
	}

	// Token: 0x06000092 RID: 146 RVA: 0x00001724 File Offset: 0x00000B24
	internal unsafe static HWND__* L_WinCreateDialogIndirectParamA(HINSTANCE__* hInstance, DLGTEMPLATE* lpTemplate, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogIndirectParamA((void*)hInstance, (void*)lpTemplate, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000093 RID: 147 RVA: 0x00001740 File Offset: 0x00000B40
	internal unsafe static HWND__* L_WinCreateDialogIndirectParamW(HINSTANCE__* hInstance, DLGTEMPLATE* lpTemplate, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogIndirectParamW((void*)hInstance, (void*)lpTemplate, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000094 RID: 148 RVA: 0x0000175C File Offset: 0x00000B5C
	internal unsafe static HWND__* L_WinCreateDialogParamA(HINSTANCE__* hInstance, sbyte* lpTemplateName, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogParamA((void*)hInstance, lpTemplateName, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000095 RID: 149 RVA: 0x00001778 File Offset: 0x00000B78
	internal unsafe static HWND__* L_WinCreateDialogParamW(HINSTANCE__* hInstance, char* lpTemplateName, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogParamW((void*)hInstance, lpTemplateName, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000096 RID: 150 RVA: 0x00001794 File Offset: 0x00000B94
	internal unsafe static void* L_WinCreateFileA(sbyte* lpFileName, uint dwDesiredAccess, uint dwShareMode, _SECURITY_ATTRIBUTES* lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, void* hTemplateFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileA(lpFileName, dwDesiredAccess, dwShareMode, (void*)lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile, line, fileName);
	}

	// Token: 0x06000097 RID: 151 RVA: 0x000017B4 File Offset: 0x00000BB4
	internal unsafe static void* L_WinCreateFileW(char* lpFileName, uint dwDesiredAccess, uint dwShareMode, _SECURITY_ATTRIBUTES* lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, void* hTemplateFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileW(lpFileName, dwDesiredAccess, dwShareMode, (void*)lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile, line, fileName);
	}

	// Token: 0x06000098 RID: 152 RVA: 0x000017D4 File Offset: 0x00000BD4
	internal unsafe static void* L_WinCreateFileMappingA(void* hFile, _SECURITY_ATTRIBUTES* lpFileMappingAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileMappingA(hFile, (void*)lpFileMappingAttributes, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, lpName, line, fileName);
	}

	// Token: 0x06000099 RID: 153 RVA: 0x000017F4 File Offset: 0x00000BF4
	internal unsafe static void* L_WinCreateFileMappingW(void* hFile, _SECURITY_ATTRIBUTES* lpFileMappingAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileMappingW(hFile, (void*)lpFileMappingAttributes, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, lpName, line, fileName);
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00001814 File Offset: 0x00000C14
	internal unsafe static HENHMETAFILE__* L_WinCloseEnhMetaFile(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseEnhMetaFile((void*)hdc, line, fileName);
	}

	// Token: 0x0600009B RID: 155 RVA: 0x0000182C File Offset: 0x00000C2C
	internal unsafe static HENHMETAFILE__* L_WinCopyEnhMetaFileA(HENHMETAFILE__* hEnh, sbyte* lpFileName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyEnhMetaFileA((void*)hEnh, lpFileName, line, fileName);
	}

	// Token: 0x0600009C RID: 156 RVA: 0x00001844 File Offset: 0x00000C44
	internal unsafe static HENHMETAFILE__* L_WinCopyEnhMetaFileW(HENHMETAFILE__* hEnh, char* lpFileName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyEnhMetaFileW((void*)hEnh, lpFileName, line, fileName);
	}

	// Token: 0x0600009D RID: 157 RVA: 0x0000185C File Offset: 0x00000C5C
	internal unsafe static HDC__* L_WinCreateEnhMetaFileA(HDC__* hdc, sbyte* lpFilename, tagRECT* lprc, sbyte* lpDesc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEnhMetaFileA((void*)hdc, lpFilename, (void*)lprc, lpDesc, line, fileName);
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00001878 File Offset: 0x00000C78
	internal unsafe static HDC__* L_WinCreateEnhMetaFileW(HDC__* hdc, char* lpFilename, tagRECT* lprc, char* lpDesc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEnhMetaFileW((void*)hdc, lpFilename, (void*)lprc, lpDesc, line, fileName);
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00001894 File Offset: 0x00000C94
	internal unsafe static int L_WinDeleteEnhMetaFile(HENHMETAFILE__* hmf, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteEnhMetaFile((void*)hmf, line, fileName);
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x000018AC File Offset: 0x00000CAC
	internal unsafe static HENHMETAFILE__* L_WinGetEnhMetaFileA(sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetEnhMetaFileA(lpName, line, fileName);
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x000018C4 File Offset: 0x00000CC4
	internal unsafe static HENHMETAFILE__* L_WinGetEnhMetaFileW(char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetEnhMetaFileW(lpName, line, fileName);
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x000018DC File Offset: 0x00000CDC
	internal unsafe static HMETAFILE__* L_WinCloseMetaFile(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseMetaFile((void*)hdc, line, fileName);
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x000018F4 File Offset: 0x00000CF4
	internal unsafe static HMETAFILE__* L_WinCopyMetaFileA(HMETAFILE__* hmf, sbyte* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyMetaFileA((void*)hmf, pszFile, line, fileName);
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x0000190C File Offset: 0x00000D0C
	internal unsafe static HMETAFILE__* L_WinCopyMetaFileW(HMETAFILE__* hmf, char* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyMetaFileW((void*)hmf, pszFile, line, fileName);
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00001924 File Offset: 0x00000D24
	internal unsafe static HDC__* L_WinCreateMetaFileA(sbyte* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMetaFileA(pszFile, line, fileName);
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x0000193C File Offset: 0x00000D3C
	internal unsafe static HDC__* L_WinCreateMetaFileW(char* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMetaFileW(pszFile, line, fileName);
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x00001954 File Offset: 0x00000D54
	internal unsafe static int L_WinDeleteMetaFile(HMETAFILE__* hmf, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteMetaFile((void*)hmf, line, fileName);
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x0000196C File Offset: 0x00000D6C
	internal unsafe static HMETAFILE__* L_WinGetMetaFileA(sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetMetaFileA(lpName, line, fileName);
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x00001984 File Offset: 0x00000D84
	internal unsafe static HMETAFILE__* L_WinGetMetaFileW(char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetMetaFileW(lpName, line, fileName);
	}

	// Token: 0x060000AA RID: 170 RVA: 0x0000199C File Offset: 0x00000D9C
	internal unsafe static HMETAFILE__* L_WinSetMetaFileBitsEx(uint nSize, byte* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinSetMetaFileBitsEx(nSize, lpData, line, fileName);
	}

	// Token: 0x060000AB RID: 171 RVA: 0x000019B4 File Offset: 0x00000DB4
	internal unsafe static HENHMETAFILE__* L_WinSetEnhMetaFileBits(uint cbBuffer, byte* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinSetEnhMetaFileBits(cbBuffer, lpData, line, fileName);
	}

	// Token: 0x060000AC RID: 172 RVA: 0x000019CC File Offset: 0x00000DCC
	internal unsafe static void* L_WinCreateThread(_SECURITY_ATTRIBUTES* lpThreadAttributes, ulong dwStackSize, method lpStartAddress, void* lpParameter, uint dwCreationFlags, uint* lpThreadId, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateThread((void*)lpThreadAttributes, dwStackSize, lpStartAddress, lpParameter, dwCreationFlags, lpThreadId, line, fileName);
	}

	// Token: 0x060000AD RID: 173 RVA: 0x000019EC File Offset: 0x00000DEC
	internal unsafe static void* L_WinCreateEventA(_SECURITY_ATTRIBUTES* lpEventAttributes, int bManualReset, int bInitialState, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEventA((void*)lpEventAttributes, bManualReset, bInitialState, lpName, line, fileName);
	}

	// Token: 0x060000AE RID: 174 RVA: 0x00001A08 File Offset: 0x00000E08
	internal unsafe static void* L_WinCreateEventW(_SECURITY_ATTRIBUTES* lpEventAttributes, int bManualReset, int bInitialState, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEventW((void*)lpEventAttributes, bManualReset, bInitialState, lpName, line, fileName);
	}

	// Token: 0x060000AF RID: 175 RVA: 0x00001A24 File Offset: 0x00000E24
	internal unsafe static void* L_WinCreateMutexA(_SECURITY_ATTRIBUTES* lpMutexAttributes, int bInitialOwner, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMutexA((void*)lpMutexAttributes, bInitialOwner, lpName, line, fileName);
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00001A3C File Offset: 0x00000E3C
	internal unsafe static void* L_WinCreateMutexW(_SECURITY_ATTRIBUTES* lpMutexAttributes, int bInitialOwner, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMutexW((void*)lpMutexAttributes, bInitialOwner, lpName, line, fileName);
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x00001A54 File Offset: 0x00000E54
	internal unsafe static int L_WinDuplicateHandle(void* hSourceProcessHandle, void* hSourceHandle, void* hTargetProcessHandle, void** lpTargetHandle, uint dwDesiredAccess, int bInheritHandle, uint dwOptions, int line, char* fileName)
	{
		return LtSystemExports.L_WinDuplicateHandle(hSourceProcessHandle, hSourceHandle, hTargetProcessHandle, lpTargetHandle, dwDesiredAccess, bInheritHandle, dwOptions, line, fileName);
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x00001A74 File Offset: 0x00000E74
	internal unsafe static int L_LeadThreadCreateAndRun(_LEAD_THREAD_DATA* pData)
	{
		return LtSystemExports.L_LeadThreadCreateAndRun((void*)pData);
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x00001A88 File Offset: 0x00000E88
	internal unsafe static _HEAPDESC* L_HeapInit(ulong uInitialHeapSize)
	{
		return LtKrnExports.L_HeapInit(uInitialHeapSize);
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x00001A9C File Offset: 0x00000E9C
	internal unsafe static void L_HeapTerm(_HEAPDESC* pHeap)
	{
		LtKrnExports.L_HeapTerm((void*)pHeap);
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00001AB0 File Offset: 0x00000EB0
	internal unsafe static void L_HeapFree(_HEAPDESC* pHeap, ulong uBlock)
	{
		LtKrnExports.L_HeapFree((void*)pHeap, uBlock);
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00001AC4 File Offset: 0x00000EC4
	internal static uint L_CalcConvertSize(int nInWidth, int nInBitsPixel, int nOutWidth, int nOutBitsPixel)
	{
		return LtKrnExports.L_CalcConvertSize(nInWidth, nInBitsPixel, nOutWidth, nOutBitsPixel);
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00001ADC File Offset: 0x00000EDC
	internal unsafe static int L_CompareBitmapToPalette(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CompareBitmapToPalette((void*)pBitmap, (void*)pPalette, uColors);
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00001AF4 File Offset: 0x00000EF4
	internal unsafe static int L_CopyGrayParams(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, int bAllocCopyOfLUT)
	{
		return LtKrnExports.L_CopyGrayParams((void*)pDstBitmap, (void*)pSrcBitmap, bAllocCopyOfLUT);
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00001B0C File Offset: 0x00000F0C
	internal unsafe static int L_CopyPlaybackParms(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc)
	{
		return LtKrnExports.L_CopyPlaybackParms((void*)pBitmapDst, (void*)pBitmapSrc);
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00001B20 File Offset: 0x00000F20
	internal static int L_CosValue(int nAngle)
	{
		return LtKrnExports.L_CosValue(nAngle);
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00001B34 File Offset: 0x00000F34
	internal unsafe static int L_CreateBitmapFixedPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateBitmapFixedPalette((void*)pBitmap);
	}

	// Token: 0x060000BC RID: 188 RVA: 0x00001B48 File Offset: 0x00000F48
	internal unsafe static int L_CreateBitmapGrayPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateBitmapGrayPalette((void*)pBitmap);
	}

	// Token: 0x060000BD RID: 189 RVA: 0x00001B5C File Offset: 0x00000F5C
	internal unsafe static tagRGBQUAD* L_CreateFixedPalette(uint uBitsPerPixel)
	{
		return LtKrnExports.L_CreateFixedPalette(uBitsPerPixel);
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00001B70 File Offset: 0x00000F70
	internal unsafe static tagRGBQUAD* L_CreateGrayPalette(uint uBitsPerPixel)
	{
		return LtKrnExports.L_CreateGrayPalette(uBitsPerPixel);
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00001B84 File Offset: 0x00000F84
	internal unsafe static void* L_CreatePalette(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreatePalette((void*)pPalette, uColors);
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00001B98 File Offset: 0x00000F98
	internal unsafe static int L_SetBitmapNewPalette(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, int nColors)
	{
		return LtKrnExports.L_SetBitmapNewPalette((void*)pBitmap, (void*)pPalette, nColors);
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00001BB0 File Offset: 0x00000FB0
	internal unsafe static tagRGBQUAD* L_CreateNewPalette(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreateNewPalette((void*)pPalette, uColors);
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00001BC4 File Offset: 0x00000FC4
	internal unsafe static HPALETTE__* L_CreateSystemPalette()
	{
		return LtKrnExports.L_CreateSystemPalette();
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00001BD8 File Offset: 0x00000FD8
	internal unsafe static uint L_GetNearestPaletteIndex(_BITMAPHANDLE* pBitmap, uint crColor)
	{
		return LtKrnExports.L_GetNearestPaletteIndex((void*)pBitmap, crColor);
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x00001BEC File Offset: 0x00000FEC
	internal unsafe static int L_DupBitmapNewDim(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int nNewWidth, int nNewHeight, int nBitsPerPixel, uint ulFlags)
	{
		return LtKrnExports.L_DupBitmapNewDim((void*)pDstBitmap, (void*)pSrcBitmap, uStructSize, nNewWidth, nNewHeight, nBitsPerPixel, ulFlags);
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00001C08 File Offset: 0x00001008
	internal unsafe static void L_FilterIO(method* ppOpenFile, method* ppReadFile, method* ppWriteFile, method* ppSeekFile, method* ppCloseFile, void** ppOpenUserData, void** ppReadUserData, void** ppWriteUserData, void** ppSeekUserData, void** ppCloseUserData)
	{
		LtKrnExports.L_FilterIO((void**)ppOpenFile, (void**)ppReadFile, (void**)ppWriteFile, (void**)ppSeekFile, (void**)ppCloseFile, ppOpenUserData, ppReadUserData, ppWriteUserData, ppSeekUserData, ppCloseUserData);
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x00001C2C File Offset: 0x0000102C
	internal unsafe static void L_GetFilterIOData(void** ppOpenData, void** ppReadData, void** ppWriteData, void** ppSeekData, void** ppCloseData)
	{
		LtKrnExports.L_GetFilterIOData(ppOpenData, ppReadData, ppWriteData, ppSeekData, ppCloseData);
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00001C44 File Offset: 0x00001044
	internal unsafe static uint L_FindPaletteIndex(tagRGBQUAD* pPalette, uint uColors, uint uRed, uint uGreen, uint uBlue)
	{
		return LtKrnExports.L_FindPaletteIndex((void*)pPalette, uColors, uRed, uGreen, uBlue);
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x00001C5C File Offset: 0x0000105C
	internal unsafe static int L_FlipCompressedBuffer(ushort* pSrcBuffer, ushort* pDestBuffer, uint nLines)
	{
		return LtKrnExports.L_FlipCompressedBuffer(pSrcBuffer, pDestBuffer, nLines);
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x00001C74 File Offset: 0x00001074
	internal unsafe static int L_FreeDuplicateBitmap(_BITMAPHANDLE* pBitmap, uint ulFlags)
	{
		return LtKrnExports.L_FreeDuplicateBitmap((void*)pBitmap, ulFlags);
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00001C88 File Offset: 0x00001088
	internal unsafe static void L_FreeGrayParams(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_FreeGrayParams((void*)pBitmap);
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00001C9C File Offset: 0x0000109C
	internal unsafe static byte* L_Get1BitOnTable()
	{
		return LtKrnExports.L_Get1BitOnTable();
	}

	// Token: 0x060000CC RID: 204 RVA: 0x00001CB0 File Offset: 0x000010B0
	internal unsafe static int L_GetBitmapColorCountExt(_BITMAPHANDLE* pBitmap, uint* puCount, tagRGBQUAD* pColors)
	{
		return LtKrnExports.L_GetBitmapColorCountExt((void*)pBitmap, puCount, (void*)pColors);
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00001CC8 File Offset: 0x000010C8
	internal unsafe static int L_GetChangeViewPerspectiveParams(int nSrcViewPerspective, int nDstViewPerspective, int* pbSrcFlip, int* pnAngle)
	{
		return LtKrnExports.L_GetChangeViewPerspectiveParams(nSrcViewPerspective, nDstViewPerspective, pbSrcFlip, pnAngle);
	}

	// Token: 0x060000CE RID: 206 RVA: 0x00001CE0 File Offset: 0x000010E0
	internal unsafe static int L_ChangeRectViewPerspective(int nSrcViewPerspective, int nSrcWidth, int nSrcHeight, int nDestViewPerspective, void* lprc)
	{
		return LtKrnExports.L_ChangeRectViewPerspective(nSrcViewPerspective, nSrcWidth, nSrcHeight, nDestViewPerspective, lprc);
	}

	// Token: 0x060000CF RID: 207 RVA: 0x00001CF8 File Offset: 0x000010F8
	internal static int L_GetDefaultXResolution()
	{
		return LtKrnExports.L_GetDefaultXResolution();
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00001D0C File Offset: 0x0000110C
	internal static int L_GetDefaultYResolution()
	{
		return LtKrnExports.L_GetDefaultYResolution();
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00001D20 File Offset: 0x00001120
	internal unsafe static void L_GetGrayParams(int nSrcBits, int nDestBits, int nLowBit, int nHighBit, int* pValidBits, uint* pMask16, int* pShiftRight)
	{
		LtKrnExports.L_GetGrayParams(nSrcBits, nDestBits, nLowBit, nHighBit, pValidBits, pMask16, pShiftRight);
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00001D3C File Offset: 0x0000113C
	internal unsafe static uint L_GetPaletteEntries(HPALETTE__* hPalette, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetPaletteEntries((void*)hPalette, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00001D54 File Offset: 0x00001154
	internal unsafe static uint L_GetBitmapPaletteEntries(_BITMAPHANDLE* pBitmap, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetBitmapPaletteEntries((void*)pBitmap, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x00001D6C File Offset: 0x0000116C
	internal unsafe static uint L_GetPaletteSize(HPALETTE__* hPalette)
	{
		return LtKrnExports.L_GetPaletteSize((void*)hPalette);
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x00001D80 File Offset: 0x00001180
	internal unsafe static int L_GrowBitmapHeap(_BITMAPHANDLE* pBitmap, ulong uSize)
	{
		return LtKrnExports.L_GrowBitmapHeap((void*)pBitmap, uSize);
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x00001D94 File Offset: 0x00001194
	internal unsafe static void L_InitGrayParams(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_InitGrayParams((void*)pBitmap);
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x00001DA8 File Offset: 0x000011A8
	internal unsafe static int L_IntChangeBitmapViewPerspective(_BITMAPHANDLE* pDestBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int ViewPerspective, uint uFlags)
	{
		return LtKrnExports.L_IntChangeBitmapViewPerspective((void*)pDestBitmap, (void*)pSrcBitmap, uStructSize, ViewPerspective, uFlags);
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x00001DC0 File Offset: 0x000011C0
	internal unsafe static int L_IntFlipBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntFlipBitmap((void*)pBitmap);
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x00001DD4 File Offset: 0x000011D4
	internal unsafe static tagRGBQUAD* L_IntGetFixedPalette(int nBitsPerPixel)
	{
		return LtKrnExports.L_IntGetFixedPalette(nBitsPerPixel);
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00001DE8 File Offset: 0x000011E8
	internal unsafe static tagRGBQUAD* L_IntGetNetscapePalette()
	{
		return LtKrnExports.L_IntGetNetscapePalette();
	}

	// Token: 0x060000DB RID: 219 RVA: 0x00001DFC File Offset: 0x000011FC
	internal unsafe static int L_IntReverseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntReverseBitmap((void*)pBitmap);
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00001E10 File Offset: 0x00001210
	internal unsafe static int L_IntRotateBitmap(_BITMAPHANDLE* pBitmap, int nAngle, uint uFlags, uint crFill, int nStatusStart, int nStatusStop, float fxCenter, float fyCenter)
	{
		return LtKrnExports.L_IntRotateBitmap((void*)pBitmap, nAngle, uFlags, crFill, nStatusStart, nStatusStop, fxCenter, fyCenter);
	}

	// Token: 0x060000DD RID: 221 RVA: 0x00001E30 File Offset: 0x00001230
	internal unsafe static int L_IntFlipBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntFlipBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00001E44 File Offset: 0x00001244
	internal unsafe static int L_IntRotateBitmapViewPerspective(_BITMAPHANDLE* pBitmap, int degrees)
	{
		return LtKrnExports.L_IntRotateBitmapViewPerspective((void*)pBitmap, degrees);
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00001E58 File Offset: 0x00001258
	internal unsafe static int L_IntReverseBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntReverseBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x00001E6C File Offset: 0x0000126C
	internal unsafe static int L_MirrorLine(byte* pLine, uint Width, int BitsPerPixel)
	{
		return LtKrnExports.L_MirrorLine(pLine, Width, BitsPerPixel);
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x00001E84 File Offset: 0x00001284
	internal unsafe static int L_MirrorFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtKrnExports.L_MirrorFromDIB((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x00001E9C File Offset: 0x0000129C
	internal unsafe static int L_MirrorCompressedBuffer(ushort* pSrcBuffer, ushort* pDestBuffer, uint nLines)
	{
		return LtKrnExports.L_MirrorCompressedBuffer(pSrcBuffer, pDestBuffer, nLines);
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x00001EB4 File Offset: 0x000012B4
	internal unsafe static int L_OsClose(L_HFILE__* hFile, void* pUserData)
	{
		return LtKrnExports.L_OsClose((void*)hFile, pUserData);
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x00001EC8 File Offset: 0x000012C8
	internal unsafe static L_HFILE__* L_OsCreat(char* pFile, int nAttr)
	{
		return LtKrnExports.L_OsCreat(pFile, nAttr);
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00001EDC File Offset: 0x000012DC
	internal unsafe static int L_OsDelete(char* pFile)
	{
		return LtKrnExports.L_OsDelete(pFile);
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00001EF0 File Offset: 0x000012F0
	internal unsafe static int L_OsSetFileSize(L_HFILE__* hFile, ulong uSize)
	{
		return LtKrnExports.L_OsSetFileSize((void*)hFile, uSize);
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00001F04 File Offset: 0x00001304
	internal unsafe static int L_OsGetTempName(char* pName)
	{
		return LtKrnExports.L_OsGetTempName(pName);
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x00001F18 File Offset: 0x00001318
	internal unsafe static L_HFILE__* L_OsOpen(char* pFile, int mode, int share, void* pUserData)
	{
		return LtKrnExports.L_OsOpen(pFile, mode, share, pUserData);
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00001F30 File Offset: 0x00001330
	internal unsafe static uint L_OsRead(L_HFILE__* fd, byte* pBuffer, uint nSize, void* pUserData)
	{
		return LtKrnExports.L_OsRead((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EA RID: 234 RVA: 0x00001F48 File Offset: 0x00001348
	internal unsafe static ulong L_OsReadBig(L_HFILE__* fd, byte* pBuffer, ulong nSize, void* pUserData)
	{
		return LtKrnExports.L_OsReadBig((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EB RID: 235 RVA: 0x00001F60 File Offset: 0x00001360
	internal unsafe static long L_OsSeek(L_HFILE__* fd, long pos, int origin, void* pUserData)
	{
		return LtKrnExports.L_OsSeek((void*)fd, pos, origin, pUserData);
	}

	// Token: 0x060000EC RID: 236 RVA: 0x00001F78 File Offset: 0x00001378
	internal unsafe static uint L_OsWrite(L_HFILE__* fd, byte* pBuffer, uint nSize, void* pUserData)
	{
		return LtKrnExports.L_OsWrite((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000ED RID: 237 RVA: 0x00001F90 File Offset: 0x00001390
	internal unsafe static ulong L_OsWriteBig(L_HFILE__* fd, byte* pBuffer, ulong nSize, void* pUserData)
	{
		return LtKrnExports.L_OsWriteBig((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EE RID: 238 RVA: 0x00001FA8 File Offset: 0x000013A8
	internal unsafe static int L_PutBitmapRowSegments(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, uint* pSegments, uint uSegmentCount, int fPreserveAlpha)
	{
		return LtKrnExports.L_PutBitmapRowSegments((void*)pBitmap, pBuffer, nRow, nCol, pSegments, uSegmentCount, fPreserveAlpha);
	}

	// Token: 0x060000EF RID: 239 RVA: 0x00001FC4 File Offset: 0x000013C4
	internal unsafe static int L_RedirectedClose(L_HFILE__* fd)
	{
		return LtKrnExports.L_RedirectedClose((void*)fd);
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00001FD8 File Offset: 0x000013D8
	internal unsafe static L_HFILE__* L_RedirectedOpen(char* pFile, int mode, int share)
	{
		return LtKrnExports.L_RedirectedOpen(pFile, mode, share);
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x00001FF0 File Offset: 0x000013F0
	internal unsafe static uint L_RedirectedRead(L_HFILE__* fd, byte* pBuffer, uint nSize)
	{
		return LtKrnExports.L_RedirectedRead((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x00002008 File Offset: 0x00001408
	internal unsafe static ulong L_RedirectedReadBig(L_HFILE__* fd, byte* pBuffer, ulong nSize)
	{
		return LtKrnExports.L_RedirectedReadBig((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00002020 File Offset: 0x00001420
	internal unsafe static long L_RedirectedSeek(L_HFILE__* fd, long pos, int origin)
	{
		return LtKrnExports.L_RedirectedSeek((void*)fd, pos, origin);
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x00002038 File Offset: 0x00001438
	internal unsafe static uint L_RedirectedWrite(L_HFILE__* fd, byte* pBuffer, uint nSize)
	{
		return LtKrnExports.L_RedirectedWrite((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x00002050 File Offset: 0x00001450
	internal unsafe static ulong L_RedirectedWriteBig(L_HFILE__* fd, byte* pBuffer, ulong nSize)
	{
		return LtKrnExports.L_RedirectedWriteBig((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x00002068 File Offset: 0x00001468
	internal unsafe static int L_CopyFile(char* pExistingFile, char* pNewFile, int bFailIfExists)
	{
		return LtKrnExports.L_CopyFile(pExistingFile, pNewFile, bFailIfExists);
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x00002080 File Offset: 0x00001480
	internal static int L_OsGetLastError(int nDefaultError)
	{
		return LtKrnExports.L_OsGetLastError(nDefaultError);
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x00002094 File Offset: 0x00001494
	internal unsafe static int L_ResampleBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_ResampleBitmap((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x000020AC File Offset: 0x000014AC
	internal unsafe static int L_ResampleBitmapInt(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pNewBitmap, uint uStructSize)
	{
		return LtKrnExports.L_ResampleBitmapInt((void*)pBitmap, (void*)pNewBitmap, uStructSize);
	}

	// Token: 0x060000FA RID: 250 RVA: 0x000020C4 File Offset: 0x000014C4
	internal unsafe static int L_BicubicResampleBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_BicubicResampleBitmap((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060000FB RID: 251 RVA: 0x000020DC File Offset: 0x000014DC
	internal unsafe static int L_BicubicResampleBitmapInt(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pNewBitmap, uint uStructSize)
	{
		return LtKrnExports.L_BicubicResampleBitmapInt((void*)pBitmap, (void*)pNewBitmap, uStructSize);
	}

	// Token: 0x060000FC RID: 252 RVA: 0x000020F4 File Offset: 0x000014F4
	internal unsafe static int L_RotateBuffer90(byte* pSrcBuffer, byte* pDstBuffer, int fClockwise, uint uWidth, uint uHeight, uint uBitsPerPixel)
	{
		return LtKrnExports.L_RotateBuffer90(pSrcBuffer, pDstBuffer, fClockwise, uWidth, uHeight, uBitsPerPixel);
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00002110 File Offset: 0x00001510
	internal unsafe static int L_RotateBuffer180(byte* pSrcBuffer, byte* pDstBuffer, uint uWidth, uint uHeight, uint uBitsPerPixel)
	{
		return LtKrnExports.L_RotateBuffer180(pSrcBuffer, pDstBuffer, uWidth, uHeight, uBitsPerPixel);
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00002128 File Offset: 0x00001528
	internal unsafe static int L_TrimBitmapHeap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_TrimBitmapHeap((void*)pBitmap);
	}

	// Token: 0x060000FF RID: 255 RVA: 0x0000213C File Offset: 0x0000153C
	internal static int L_SetDefaultXResolution(int nXResolution)
	{
		return LtKrnExports.L_SetDefaultXResolution(nXResolution);
	}

	// Token: 0x06000100 RID: 256 RVA: 0x00002150 File Offset: 0x00001550
	internal static int L_SetDefaultYResolution(int nYResolution)
	{
		return LtKrnExports.L_SetDefaultYResolution(nYResolution);
	}

	// Token: 0x06000101 RID: 257 RVA: 0x00002164 File Offset: 0x00001564
	internal unsafe static uint L_SetPaletteEntries(HPALETTE__* hPalette, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_SetPaletteEntries((void*)hPalette, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x06000102 RID: 258 RVA: 0x0000217C File Offset: 0x0000157C
	internal static int L_SinValue(int nAngle)
	{
		return LtKrnExports.L_SinValue(nAngle);
	}

	// Token: 0x06000103 RID: 259 RVA: 0x00002190 File Offset: 0x00001590
	internal static uint L_SQRT(uint ulValue)
	{
		return LtKrnExports.L_SQRT(ulValue);
	}

	// Token: 0x06000104 RID: 260 RVA: 0x000021A4 File Offset: 0x000015A4
	internal unsafe static int L_StartDitheringExt(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors, int nBitsPerPixel, uint* pMatchTable)
	{
		return LtKrnExports.L_StartDitheringExt((void*)pBitmap, (void*)pPalette, uColors, nBitsPerPixel, pMatchTable);
	}

	// Token: 0x06000105 RID: 261 RVA: 0x000021BC File Offset: 0x000015BC
	internal unsafe static void L_ReverseGetResizedScanLine(int BitsPerPixel, uint uOutBytes, int x0, int xS, int xr0, int xrS, byte* pSrc, byte* pDest, int nDestPixelsNeeded, int nDestWidth, int fxEnlarge)
	{
		LtKrnExports.L_ReverseGetResizedScanLine(BitsPerPixel, uOutBytes, x0, xS, xr0, xrS, pSrc, pDest, nDestPixelsNeeded, nDestWidth, fxEnlarge);
	}

	// Token: 0x06000106 RID: 262 RVA: 0x000021E0 File Offset: 0x000015E0
	internal unsafe static void L_GetResizedScanLine(int BitsPerPixel, uint uOutBytes, int x0, int xS, int xr0, int xrS, byte* pIn, byte* pDest, int nDestPixelsNeeded, int nDestWidth, int fxEnlarge)
	{
		LtKrnExports.L_GetResizedScanLine(BitsPerPixel, uOutBytes, x0, xS, xr0, xrS, pIn, pDest, nDestPixelsNeeded, nDestWidth, fxEnlarge);
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00002204 File Offset: 0x00001604
	internal unsafe static int L_IsGrayScalePalette(tagRGBQUAD* pPalette, uint nColors)
	{
		return LtKrnExports.L_IsGrayScalePalette((void*)pPalette, nColors);
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00002218 File Offset: 0x00001618
	internal unsafe static int L_RotateBitmap90(_BITMAPHANDLE* pBitmap, int fClockwise, int nStatusStart, int nStatusStop)
	{
		return LtKrnExports.L_RotateBitmap90((void*)pBitmap, fClockwise, nStatusStart, nStatusStop);
	}

	// Token: 0x06000109 RID: 265 RVA: 0x00002230 File Offset: 0x00001630
	internal static uint L_GetDefaultDithering()
	{
		return LtKrnExports.L_GetDefaultDithering();
	}

	// Token: 0x0600010A RID: 266 RVA: 0x00002244 File Offset: 0x00001644
	internal unsafe static int L_StartRedirectToBuffer(void** ppHandle, L_HFILE__** phFile, uint uFlags, byte* pBuffer, ulong dwBufferSize)
	{
		return LtKrnExports.L_StartRedirectToBuffer(ppHandle, (void**)phFile, uFlags, pBuffer, dwBufferSize);
	}

	// Token: 0x0600010B RID: 267 RVA: 0x0000225C File Offset: 0x0000165C
	internal unsafe static int L_StopRedirectToBuffer(void* pvData, byte** ppBuffer, ulong* pBufferSize)
	{
		return LtKrnExports.L_StopRedirectToBuffer(pvData, ppBuffer, pBufferSize);
	}

	// Token: 0x0600010C RID: 268 RVA: 0x00002274 File Offset: 0x00001674
	internal unsafe static int L_UpdateBitmapSize(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_UpdateBitmapSize((void*)pBitmap);
	}

	// Token: 0x0600010D RID: 269 RVA: 0x00002288 File Offset: 0x00001688
	internal unsafe static int L_CreateBitmapListOptPal(HBITMAPLIST__* hList, tagRGBQUAD* pPalette, uint* puColors, uint** ppMatchTable, int* pbGenerated)
	{
		return LtKrnExports.L_CreateBitmapListOptPal((void*)hList, (void*)pPalette, puColors, ppMatchTable, pbGenerated);
	}

	// Token: 0x0600010E RID: 270 RVA: 0x000022A0 File Offset: 0x000016A0
	internal static uint L_TlsAlloc()
	{
		return LtKrnExports.L_TlsAlloc();
	}

	// Token: 0x0600010F RID: 271 RVA: 0x000022B4 File Offset: 0x000016B4
	internal unsafe static int L_TlsSetValue(uint dwIndex, void* pValue)
	{
		return LtKrnExports.L_TlsSetValue(dwIndex, pValue);
	}

	// Token: 0x06000110 RID: 272 RVA: 0x000022C8 File Offset: 0x000016C8
	internal unsafe static void* L_TlsGetValue(uint dwIndex)
	{
		return LtKrnExports.L_TlsGetValue(dwIndex);
	}

	// Token: 0x06000111 RID: 273 RVA: 0x000022DC File Offset: 0x000016DC
	internal static int L_TlsFree(uint dwIndex)
	{
		return LtKrnExports.L_TlsFree(dwIndex);
	}

	// Token: 0x06000112 RID: 274 RVA: 0x000022F0 File Offset: 0x000016F0
	internal unsafe static int L_DeleteLeadRgn(void* pRgn)
	{
		return LtKrnExports.L_DeleteLeadRgn(pRgn);
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00002304 File Offset: 0x00001704
	internal unsafe static int L_KrnSizeBitmapRgn(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_KrnSizeBitmapRgn((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x06000114 RID: 276 RVA: 0x0000231C File Offset: 0x0000171C
	internal unsafe static int L_GetDisDispatch(void* pDispatchPtr)
	{
		return LtKrnExports.L_GetDisDispatch(pDispatchPtr);
	}

	// Token: 0x06000115 RID: 277 RVA: 0x00002330 File Offset: 0x00001730
	internal unsafe static int L_SetDisDispatch(void* pDispatchPtr)
	{
		return LtKrnExports.L_SetDisDispatch(pDispatchPtr);
	}

	// Token: 0x06000116 RID: 278 RVA: 0x00002344 File Offset: 0x00001744
	internal static void L_ResetDisDispatch()
	{
		LtKrnExports.L_ResetDisDispatch();
	}

	// Token: 0x06000117 RID: 279 RVA: 0x00002358 File Offset: 0x00001758
	internal unsafe static void L_SetRowAlphaValues(int nBitsPerPixel, byte* pRow, uint uBytesPerLine, ushort uAlpha)
	{
		LtKrnExports.L_SetRowAlphaValues(nBitsPerPixel, pRow, uBytesPerLine, uAlpha);
	}

	// Token: 0x06000118 RID: 280 RVA: 0x00002370 File Offset: 0x00001770
	internal unsafe static void L_ConvertToPremultipliedAlpha(int nBitsPerPixel, byte* pRow, uint uBytesPerLine)
	{
		LtKrnExports.L_ConvertToPremultipliedAlpha(nBitsPerPixel, pRow, uBytesPerLine);
	}

	// Token: 0x06000119 RID: 281 RVA: 0x00002388 File Offset: 0x00001788
	internal unsafe static void L_ConvertFromPremultipliedAlpha(int nBitsPerPixel, byte* pRow, uint uBytesPerLine)
	{
		LtKrnExports.L_ConvertFromPremultipliedAlpha(nBitsPerPixel, pRow, uBytesPerLine);
	}

	// Token: 0x0600011A RID: 282 RVA: 0x000023A0 File Offset: 0x000017A0
	internal unsafe static int L_AccessBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_AccessBitmap((void*)pBitmap);
	}

	// Token: 0x0600011B RID: 283 RVA: 0x000023B4 File Offset: 0x000017B4
	internal unsafe static int L_AllocateBitmap(_BITMAPHANDLE* pBitmap, uint uMemory)
	{
		return LtKrnExports.L_AllocateBitmap((void*)pBitmap, uMemory);
	}

	// Token: 0x0600011C RID: 284 RVA: 0x000023C8 File Offset: 0x000017C8
	internal unsafe static int L_ChangeBitmapHeight(_BITMAPHANDLE* pBitmap, int nHeight)
	{
		return LtKrnExports.L_ChangeBitmapHeight((void*)pBitmap, nHeight);
	}

	// Token: 0x0600011D RID: 285 RVA: 0x000023DC File Offset: 0x000017DC
	internal unsafe static int L_ChangeBitmapViewPerspective(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int ViewPerspective)
	{
		return LtKrnExports.L_ChangeBitmapViewPerspective((void*)pDstBitmap, (void*)pSrcBitmap, uStructSize, ViewPerspective);
	}

	// Token: 0x0600011E RID: 286 RVA: 0x000023F4 File Offset: 0x000017F4
	internal unsafe static int L_ChangeFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtKrnExports.L_ChangeFromDIB((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x0600011F RID: 287 RVA: 0x0000240C File Offset: 0x0000180C
	internal unsafe static void* L_ChangeToDIB(_BITMAPHANDLE* pBitmap, uint uType)
	{
		return LtKrnExports.L_ChangeToDIB((void*)pBitmap, uType);
	}

	// Token: 0x06000120 RID: 288 RVA: 0x00002420 File Offset: 0x00001820
	internal unsafe static int L_ClearBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ClearBitmap((void*)pBitmap);
	}

	// Token: 0x06000121 RID: 289 RVA: 0x00002434 File Offset: 0x00001834
	internal unsafe static int L_ClearNegativePixels(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ClearNegativePixels((void*)pBitmap);
	}

	// Token: 0x06000122 RID: 290 RVA: 0x00002448 File Offset: 0x00001848
	internal unsafe static int L_ColorResBitmap(_BITMAPHANDLE* pBitmapSrc, _BITMAPHANDLE* pBitmapDst, uint uStructSize, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors, method pfnCallback, void* pUserData)
	{
		return LtKrnExports.L_ColorResBitmap((void*)pBitmapSrc, (void*)pBitmapDst, uStructSize, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors, pfnCallback, pUserData);
	}

	// Token: 0x06000123 RID: 291 RVA: 0x0000246C File Offset: 0x0000186C
	internal unsafe static int L_ColorResBitmapList(HBITMAPLIST__* hList, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors)
	{
		return LtKrnExports.L_ColorResBitmapList((void*)hList, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors);
	}

	// Token: 0x06000124 RID: 292 RVA: 0x00002488 File Offset: 0x00001888
	internal unsafe static int L_ColorResBitmapListExt(HBITMAPLIST__* hList, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors, method pfnCallback, void* pUserData)
	{
		return LtKrnExports.L_ColorResBitmapListExt((void*)hList, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors, pfnCallback, pUserData);
	}

	// Token: 0x06000125 RID: 293 RVA: 0x000024A8 File Offset: 0x000018A8
	internal unsafe static int L_CompressRow(ushort* pRunBuffer, byte* pBuffer, int nCol, int nWidth)
	{
		return LtKrnExports.L_CompressRow(pRunBuffer, pBuffer, nCol, nWidth);
	}

	// Token: 0x06000126 RID: 294 RVA: 0x000024C0 File Offset: 0x000018C0
	internal unsafe static int L_CompressRows(ushort* pRunBuffer, byte* pBuffer, uint nWidth, uint nRows)
	{
		return LtKrnExports.L_CompressRows(pRunBuffer, pBuffer, nWidth, nRows);
	}

	// Token: 0x06000127 RID: 295 RVA: 0x000024D8 File Offset: 0x000018D8
	internal unsafe static int L_ConvertBuffer(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst)
	{
		return LtKrnExports.L_ConvertBuffer(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, (void*)pPaletteSrc, (void*)pPaletteDst);
	}

	// Token: 0x06000128 RID: 296 RVA: 0x000024F8 File Offset: 0x000018F8
	internal unsafe static int L_ConvertBufferExt(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, uint uFlags, int uLowBit, int uHighBit)
	{
		return LtKrnExports.L_ConvertBufferExt(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, (void*)pPaletteSrc, (void*)pPaletteDst, uFlags, uLowBit, uHighBit);
	}

	// Token: 0x06000129 RID: 297 RVA: 0x0000251C File Offset: 0x0000191C
	internal unsafe static int L_ConvertBufferExt2(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, tagL_RGBQUAD16* pPaletteSrc16, tagL_RGBQUAD16* pPaletteDst16, uint uFlags, int uLowBit, int uHighBit)
	{
		return LtKrnExports.L_ConvertBufferExt2(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, pPaletteSrc, pPaletteDst, pPaletteSrc16, pPaletteDst16, uFlags, uLowBit, uHighBit);
	}

	// Token: 0x0600012A RID: 298 RVA: 0x00002544 File Offset: 0x00001944
	internal unsafe static int L_ConvertBufferExt3(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, tagL_RGBQUAD16* pPaletteSrc16, tagL_RGBQUAD16* pPaletteDst16, uint uFlags, int uLowBit, int uHighBit, uint crTransparency)
	{
		return LtKrnExports.L_ConvertBufferExt3(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, pPaletteSrc, pPaletteDst, pPaletteSrc16, pPaletteDst16, uFlags, uLowBit, uHighBit, crTransparency);
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00002570 File Offset: 0x00001970
	internal unsafe static int L_ConvertFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, tagBITMAPINFO* pInfo, byte* pBits)
	{
		return LtKrnExports.L_ConvertFromDIB((void*)pBitmap, uStructSize, (void*)pInfo, pBits);
	}

	// Token: 0x0600012C RID: 300 RVA: 0x00002588 File Offset: 0x00001988
	internal unsafe static void* L_ConvertToDIB(_BITMAPHANDLE* pBitmap, uint uType)
	{
		return LtKrnExports.L_ConvertToDIB((void*)pBitmap, uType);
	}

	// Token: 0x0600012D RID: 301 RVA: 0x0000259C File Offset: 0x0000199C
	internal unsafe static int L_CopyBitmap(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize)
	{
		return LtKrnExports.L_CopyBitmap((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize);
	}

	// Token: 0x0600012E RID: 302 RVA: 0x000025B4 File Offset: 0x000019B4
	internal unsafe static int L_CopyBitmap2(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, uint uMemory)
	{
		return LtKrnExports.L_CopyBitmap2((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, uMemory);
	}

	// Token: 0x0600012F RID: 303 RVA: 0x000025CC File Offset: 0x000019CC
	internal unsafe static int L_CopyBitmapData(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc)
	{
		return LtKrnExports.L_CopyBitmapData((void*)pBitmapDst, (void*)pBitmapSrc);
	}

	// Token: 0x06000130 RID: 304 RVA: 0x000025E0 File Offset: 0x000019E0
	internal unsafe static int L_CopyBitmapHandle(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize)
	{
		return LtKrnExports.L_CopyBitmapHandle((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize);
	}

	// Token: 0x06000131 RID: 305 RVA: 0x000025F8 File Offset: 0x000019F8
	internal unsafe static int L_CopyBitmapListItems(HBITMAPLIST__** phList, HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_CopyBitmapListItems((void**)phList, (void*)hList, uIndex, uCount);
	}

	// Token: 0x06000132 RID: 306 RVA: 0x00002610 File Offset: 0x00001A10
	internal unsafe static int L_CopyBitmapRect(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight)
	{
		return LtKrnExports.L_CopyBitmapRect((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, nCol, nRow, uWidth, uHeight);
	}

	// Token: 0x06000133 RID: 307 RVA: 0x0000262C File Offset: 0x00001A2C
	internal unsafe static int L_CopyBitmapRect2(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight, uint uMemory)
	{
		return LtKrnExports.L_CopyBitmapRect2((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, nCol, nRow, uWidth, uHeight, uMemory);
	}

	// Token: 0x06000134 RID: 308 RVA: 0x0000264C File Offset: 0x00001A4C
	internal unsafe static int L_CreateBitmap(_BITMAPHANDLE* pBitmap, uint uStructSize, uint uMemory, uint uWidth, uint uHeight, uint uBitsPerPixel, uint uOrder, tagRGBQUAD* pPalette, uint uViewPerspective, byte* pData, ulong dwSize)
	{
		return LtKrnExports.L_CreateBitmap((void*)pBitmap, uStructSize, uMemory, uWidth, uHeight, uBitsPerPixel, uOrder, (void*)pPalette, uViewPerspective, pData, dwSize);
	}

	// Token: 0x06000135 RID: 309 RVA: 0x00002670 File Offset: 0x00001A70
	internal unsafe static int L_VersionInfo(_VERSIONINFO* pVersionInfo, uint uStructSize)
	{
		return LtKrnExports.L_VersionInfo(pVersionInfo, uStructSize);
	}

	// Token: 0x06000136 RID: 310 RVA: 0x00002684 File Offset: 0x00001A84
	internal unsafe static int L_CreateBitmapList(HBITMAPLIST__** phList)
	{
		return LtKrnExports.L_CreateBitmapList((void**)phList);
	}

	// Token: 0x06000137 RID: 311 RVA: 0x00002698 File Offset: 0x00001A98
	internal unsafe static uint* L_CreateUserMatchTable(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreateUserMatchTable((void*)pPalette, uColors);
	}

	// Token: 0x06000138 RID: 312 RVA: 0x000026AC File Offset: 0x00001AAC
	internal static int L_DefaultDithering(uint uMethod)
	{
		return LtKrnExports.L_DefaultDithering(uMethod);
	}

	// Token: 0x06000139 RID: 313 RVA: 0x000026C0 File Offset: 0x00001AC0
	internal unsafe static int L_DeleteBitmapListItems(HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_DeleteBitmapListItems((void*)hList, uIndex, uCount);
	}

	// Token: 0x0600013A RID: 314 RVA: 0x000026D8 File Offset: 0x00001AD8
	internal unsafe static int L_DestroyBitmapList(HBITMAPLIST__* hList)
	{
		return LtKrnExports.L_DestroyBitmapList((void*)hList);
	}

	// Token: 0x0600013B RID: 315 RVA: 0x000026EC File Offset: 0x00001AEC
	internal unsafe static int L_DitherLine(_BITMAPHANDLE* pBitmap, byte* pBufferSrc, byte* pBufferDst)
	{
		return LtKrnExports.L_DitherLine((void*)pBitmap, pBufferSrc, pBufferDst);
	}

	// Token: 0x0600013C RID: 316 RVA: 0x00002704 File Offset: 0x00001B04
	internal unsafe static int L_CopyBitmapPalette(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap)
	{
		return LtKrnExports.L_CopyBitmapPalette((void*)pDstBitmap, (void*)pSrcBitmap);
	}

	// Token: 0x0600013D RID: 317 RVA: 0x00002718 File Offset: 0x00001B18
	internal unsafe static HPALETTE__* L_DupBitmapPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_DupBitmapPalette((void*)pBitmap);
	}

	// Token: 0x0600013E RID: 318 RVA: 0x0000272C File Offset: 0x00001B2C
	internal unsafe static HPALETTE__* L_DupPalette(HPALETTE__* hPalette)
	{
		return LtKrnExports.L_DupPalette((void*)hPalette);
	}

	// Token: 0x0600013F RID: 319 RVA: 0x00002740 File Offset: 0x00001B40
	internal unsafe static int L_ExpandRow(ushort* pRunBuffer, byte* pBuffer, uint nCol, int nWidth)
	{
		return LtKrnExports.L_ExpandRow(pRunBuffer, pBuffer, nCol, nWidth);
	}

	// Token: 0x06000140 RID: 320 RVA: 0x00002758 File Offset: 0x00001B58
	internal unsafe static int L_ExpandRows(ushort* pRun, byte* pBuffer, uint nWidth, uint nRows)
	{
		return LtKrnExports.L_ExpandRows(pRun, pBuffer, nWidth, nRows);
	}

	// Token: 0x06000141 RID: 321 RVA: 0x00002770 File Offset: 0x00001B70
	internal unsafe static int L_FillBitmap(_BITMAPHANDLE* pBitmap, uint crFill)
	{
		return LtKrnExports.L_FillBitmap((void*)pBitmap, crFill);
	}

	// Token: 0x06000142 RID: 322 RVA: 0x00002784 File Offset: 0x00001B84
	internal unsafe static int L_FillBitmap2(_BITMAPHANDLE* pBitmap, uint crFill, byte bAlpha)
	{
		return LtKrnExports.L_FillBitmap2((void*)pBitmap, crFill, bAlpha);
	}

	// Token: 0x06000143 RID: 323 RVA: 0x0000279C File Offset: 0x00001B9C
	internal unsafe static int L_FlipBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_FlipBitmap((void*)pBitmap);
	}

	// Token: 0x06000144 RID: 324 RVA: 0x000027B0 File Offset: 0x00001BB0
	internal unsafe static void L_FreeBitmap(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_FreeBitmap((void*)pBitmap);
	}

	// Token: 0x06000145 RID: 325 RVA: 0x000027C4 File Offset: 0x00001BC4
	internal unsafe static int L_FreeUserMatchTable(uint* pTable)
	{
		return LtKrnExports.L_FreeUserMatchTable(pTable);
	}

	// Token: 0x06000146 RID: 326 RVA: 0x000027D8 File Offset: 0x00001BD8
	internal unsafe static int L_GetBitmapColors(_BITMAPHANDLE* pBitmap, int nIndex, int nCount, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetBitmapColors((void*)pBitmap, nIndex, nCount, (void*)pPalette);
	}

	// Token: 0x06000147 RID: 327 RVA: 0x000027F0 File Offset: 0x00001BF0
	internal unsafe static int L_GetBitmapListCount(HBITMAPLIST__* hList, uint* puCount)
	{
		return LtKrnExports.L_GetBitmapListCount((void*)hList, puCount);
	}

	// Token: 0x06000148 RID: 328 RVA: 0x00002804 File Offset: 0x00001C04
	internal unsafe static int L_GetBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap, uint uStructSize)
	{
		return LtKrnExports.L_GetBitmapListItem((void*)hList, uIndex, (void*)pBitmap, uStructSize);
	}

	// Token: 0x06000149 RID: 329 RVA: 0x0000281C File Offset: 0x00001C1C
	internal unsafe static long L_GetBitmapRow(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, ulong uBytes)
	{
		return LtKrnExports.L_GetBitmapRow((void*)pBitmap, pBuffer, nRow, uBytes);
	}

	// Token: 0x0600014A RID: 330 RVA: 0x00002834 File Offset: 0x00001C34
	internal unsafe static long L_GetBitmapRowCol(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetBitmapRowCol((void*)pBitmap, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x0600014B RID: 331 RVA: 0x0000284C File Offset: 0x00001C4C
	internal unsafe static long L_GetBitmapRowColCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, int nRow, int nCol, ulong uWidth)
	{
		return LtKrnExports.L_GetBitmapRowColCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nCol, uWidth);
	}

	// Token: 0x0600014C RID: 332 RVA: 0x00002868 File Offset: 0x00001C68
	internal unsafe static int L_GetBitmapRowCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, uint nRow, uint nLines)
	{
		return LtKrnExports.L_GetBitmapRowCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nLines);
	}

	// Token: 0x0600014D RID: 333 RVA: 0x00002880 File Offset: 0x00001C80
	internal unsafe static int L_GetFixedPalette(tagRGBQUAD* pPalette, int nBitsPerPixel)
	{
		return LtKrnExports.L_GetFixedPalette((void*)pPalette, nBitsPerPixel);
	}

	// Token: 0x0600014E RID: 334 RVA: 0x00002894 File Offset: 0x00001C94
	internal unsafe static uint L_GetPixelColor(_BITMAPHANDLE* pBitmap, int nRow, int nCol)
	{
		return LtKrnExports.L_GetPixelColor((void*)pBitmap, nRow, nCol);
	}

	// Token: 0x0600014F RID: 335 RVA: 0x000028AC File Offset: 0x00001CAC
	internal unsafe static method L_GetStatusCallBack(void** ppUserData)
	{
		return LtKrnExports.L_GetStatusCallBack(ppUserData);
	}

	// Token: 0x06000150 RID: 336 RVA: 0x000028C0 File Offset: 0x00001CC0
	internal unsafe static void L_SetStatusCallBack(method pfnCallback, void* pUserData, method* pfnOldCallback, void** ppOldUserData)
	{
		LtKrnExports.L_SetStatusCallBack(pfnCallback, pUserData, pfnOldCallback, ppOldUserData);
	}

	// Token: 0x06000151 RID: 337 RVA: 0x000028D8 File Offset: 0x00001CD8
	internal unsafe static void L_SetAllocateBitmapCallback(method pfnCallback, void* pUserData, method* pfnOldCallback, void** ppOldUserData)
	{
		LtKrnExports.L_SetAllocateBitmapCallback(pfnCallback, pUserData, pfnOldCallback, ppOldUserData);
	}

	// Token: 0x06000152 RID: 338 RVA: 0x000028F0 File Offset: 0x00001CF0
	internal unsafe static method L_GetCopyStatusCallBack(void** ppUserData)
	{
		return LtKrnExports.L_GetCopyStatusCallBack(ppUserData);
	}

	// Token: 0x06000153 RID: 339 RVA: 0x00002904 File Offset: 0x00001D04
	internal unsafe static void L_SetCopyStatusCallBack(method pfnCallback, void* pUserData, method* pOldFunction, void** ppUserData)
	{
		LtKrnExports.L_SetCopyStatusCallBack(pfnCallback, pUserData, pOldFunction, ppUserData);
	}

	// Token: 0x06000154 RID: 340 RVA: 0x0000291C File Offset: 0x00001D1C
	internal unsafe static void L_Gray32To16(int nWidth, uint* pInPixel, ushort* pOutPixel, uint uMask16, int nShiftRight, long nMinVal, long nMaxVal)
	{
		LtKrnExports.L_Gray32To16(nWidth, pInPixel, pOutPixel, uMask16, nShiftRight, nMinVal, nMaxVal);
	}

	// Token: 0x06000155 RID: 341 RVA: 0x00002938 File Offset: 0x00001D38
	internal unsafe static void L_Gray32To8(int nWidth, uint* pInPixel, byte* pOutPixel, uint uMask16, int nShiftRight, long nMinVal, long nMaxVal)
	{
		LtKrnExports.L_Gray32To8(nWidth, pInPixel, pOutPixel, uMask16, nShiftRight, nMinVal, nMaxVal);
	}

	// Token: 0x06000156 RID: 342 RVA: 0x00002954 File Offset: 0x00001D54
	internal unsafe static int L_GrayScaleBitmap(_BITMAPHANDLE* pBitmap, int nBitsPerPixel)
	{
		return LtKrnExports.L_GrayScaleBitmap((void*)pBitmap, nBitsPerPixel);
	}

	// Token: 0x06000157 RID: 343 RVA: 0x00002968 File Offset: 0x00001D68
	internal unsafe static int L_InitBitmap(_BITMAPHANDLE* pBitmap, uint uStructSize, int nWidth, int nHeight, int nBitsPerPixel)
	{
		return LtKrnExports.L_InitBitmap((void*)pBitmap, uStructSize, nWidth, nHeight, nBitsPerPixel);
	}

	// Token: 0x06000158 RID: 344 RVA: 0x00002980 File Offset: 0x00001D80
	internal unsafe static int L_InsertBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_InsertBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000159 RID: 345 RVA: 0x00002998 File Offset: 0x00001D98
	internal unsafe static int L_IsGrayScaleBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IsGrayScaleBitmap((void*)pBitmap);
	}

	// Token: 0x0600015A RID: 346 RVA: 0x000029AC File Offset: 0x00001DAC
	internal static int L_IsSupportLocked(uint uType)
	{
		return LtKrnExports.L_IsSupportLocked(uType);
	}

	// Token: 0x0600015B RID: 347 RVA: 0x000029C0 File Offset: 0x00001DC0
	internal unsafe static int L_PointFromBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, int* px, int* py)
	{
		return LtKrnExports.L_PointFromBitmap((void*)pBitmap, ViewPerspective, px, py);
	}

	// Token: 0x0600015C RID: 348 RVA: 0x000029D8 File Offset: 0x00001DD8
	internal unsafe static int L_PointToBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, int* px, int* py)
	{
		return LtKrnExports.L_PointToBitmap((void*)pBitmap, ViewPerspective, px, py);
	}

	// Token: 0x0600015D RID: 349 RVA: 0x000029F0 File Offset: 0x00001DF0
	internal unsafe static int L_PutBitmapColors(_BITMAPHANDLE* pBitmap, int nIndex, int nCount, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_PutBitmapColors((void*)pBitmap, nIndex, nCount, (void*)pPalette);
	}

	// Token: 0x0600015E RID: 350 RVA: 0x00002A08 File Offset: 0x00001E08
	internal unsafe static long L_PutBitmapRow(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, ulong uBytes)
	{
		return LtKrnExports.L_PutBitmapRow((void*)pBitmap, pBuffer, nRow, uBytes);
	}

	// Token: 0x0600015F RID: 351 RVA: 0x00002A20 File Offset: 0x00001E20
	internal unsafe static long L_PutBitmapRowCol(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_PutBitmapRowCol((void*)pBitmap, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x06000160 RID: 352 RVA: 0x00002A38 File Offset: 0x00001E38
	internal unsafe static long L_PutBitmapRowColCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, int nRow, int nCol, uint uWidth)
	{
		return LtKrnExports.L_PutBitmapRowColCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nCol, uWidth);
	}

	// Token: 0x06000161 RID: 353 RVA: 0x00002A54 File Offset: 0x00001E54
	internal unsafe static int L_PutBitmapRowCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, uint nRow, uint nLines)
	{
		return LtKrnExports.L_PutBitmapRowCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nLines);
	}

	// Token: 0x06000162 RID: 354 RVA: 0x00002A6C File Offset: 0x00001E6C
	internal unsafe static int L_PutPixelColor(_BITMAPHANDLE* pBitmap, int nRow, int nCol, uint crColor)
	{
		return LtKrnExports.L_PutPixelColor((void*)pBitmap, nRow, nCol, crColor);
	}

	// Token: 0x06000163 RID: 355 RVA: 0x00002A84 File Offset: 0x00001E84
	internal unsafe static int L_RectFromBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, tagRECT* lprc)
	{
		return LtKrnExports.L_RectFromBitmap((void*)pBitmap, ViewPerspective, (void*)lprc);
	}

	// Token: 0x06000164 RID: 356 RVA: 0x00002A9C File Offset: 0x00001E9C
	internal unsafe static int L_RectToBitmap(_BITMAPHANDLE* pBitmap, int nViewPerspective, tagRECT* lprc)
	{
		return LtKrnExports.L_RectToBitmap((void*)pBitmap, nViewPerspective, (void*)lprc);
	}

	// Token: 0x06000165 RID: 357 RVA: 0x00002AB4 File Offset: 0x00001EB4
	internal unsafe static void L_RedirectIO(method pfnOpen, method pfnRead, method pfnWrite, method pfnSeek, method pfnClose, void* pUserData)
	{
		LtKrnExports.L_RedirectIO(pfnOpen, pfnRead, pfnWrite, pfnSeek, pfnClose, pUserData);
	}

	// Token: 0x06000166 RID: 358 RVA: 0x00002AD0 File Offset: 0x00001ED0
	internal unsafe static int L_ReleaseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReleaseBitmap((void*)pBitmap);
	}

	// Token: 0x06000167 RID: 359 RVA: 0x00002AE4 File Offset: 0x00001EE4
	internal unsafe static int L_RemoveBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_RemoveBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000168 RID: 360 RVA: 0x00002AFC File Offset: 0x00001EFC
	internal unsafe static int L_ReplaceBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pNewBitmap, _BITMAPHANDLE* pOldBitmap, uint uStructSize)
	{
		return LtKrnExports.L_ReplaceBitmapListItem((void*)hList, uIndex, (void*)pNewBitmap, (void*)pOldBitmap, uStructSize);
	}

	// Token: 0x06000169 RID: 361 RVA: 0x00002B14 File Offset: 0x00001F14
	internal unsafe static int L_Resize(byte* pBuffer, int nRow, int nBitsPerPixel, int* pXSize, int* pYSize, void* pResizeData)
	{
		return LtKrnExports.L_Resize(pBuffer, nRow, nBitsPerPixel, pXSize, pYSize, pResizeData);
	}

	// Token: 0x0600016A RID: 362 RVA: 0x00002B30 File Offset: 0x00001F30
	internal unsafe static int L_ResizeBitmap(_BITMAPHANDLE* pBitmapSrc, _BITMAPHANDLE* pDestBitmap, uint uFlags)
	{
		return LtKrnExports.L_ResizeBitmap((void*)pBitmapSrc, (void*)pDestBitmap, uFlags);
	}

	// Token: 0x0600016B RID: 363 RVA: 0x00002B48 File Offset: 0x00001F48
	internal unsafe static int L_ReverseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReverseBitmap((void*)pBitmap);
	}

	// Token: 0x0600016C RID: 364 RVA: 0x00002B5C File Offset: 0x00001F5C
	internal unsafe static int L_RotateBitmap(_BITMAPHANDLE* pBitmap, int nAngle, uint uFlags, uint crFill)
	{
		return LtKrnExports.L_RotateBitmap((void*)pBitmap, nAngle, uFlags, crFill);
	}

	// Token: 0x0600016D RID: 365 RVA: 0x00002B74 File Offset: 0x00001F74
	internal unsafe static int L_RotateBitmapViewPerspective(_BITMAPHANDLE* pBitmap, int nAngle)
	{
		return LtKrnExports.L_RotateBitmapViewPerspective((void*)pBitmap, nAngle);
	}

	// Token: 0x0600016E RID: 366 RVA: 0x00002B88 File Offset: 0x00001F88
	internal unsafe static int L_SetBitmapDataPointer(_BITMAPHANDLE* pBitmap, byte* pData, ulong dwSize)
	{
		return LtKrnExports.L_SetBitmapDataPointer((void*)pBitmap, pData, dwSize);
	}

	// Token: 0x0600016F RID: 367 RVA: 0x00002BA0 File Offset: 0x00001FA0
	internal unsafe static int L_SetBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_SetBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000170 RID: 368 RVA: 0x00002BB8 File Offset: 0x00001FB8
	internal unsafe static uint* L_SetUserMatchTable(uint* pTable)
	{
		return LtKrnExports.L_SetUserMatchTable(pTable);
	}

	// Token: 0x06000171 RID: 369 RVA: 0x00002BCC File Offset: 0x00001FCC
	internal unsafe static int L_SizeBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight, uint uFlags)
	{
		return LtKrnExports.L_SizeBitmap((void*)pBitmap, nWidth, nHeight, uFlags);
	}

	// Token: 0x06000172 RID: 370 RVA: 0x00002BE4 File Offset: 0x00001FE4
	internal unsafe static int L_StartDithering(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_StartDithering((void*)pBitmap, (void*)pPalette, uColors);
	}

	// Token: 0x06000173 RID: 371 RVA: 0x00002BFC File Offset: 0x00001FFC
	internal unsafe static int L_StartResize(int nOldWidth, int nOldHeight, int nNewWidth, int nNewHeight, void** ppResizeData)
	{
		return LtKrnExports.L_StartResize(nOldWidth, nOldHeight, nNewWidth, nNewHeight, ppResizeData);
	}

	// Token: 0x06000174 RID: 372 RVA: 0x00002C14 File Offset: 0x00002014
	internal unsafe static int L_StopDithering(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_StopDithering((void*)pBitmap);
	}

	// Token: 0x06000175 RID: 373 RVA: 0x00002C28 File Offset: 0x00002028
	internal unsafe static int L_StopResize(void* pResizeData)
	{
		return LtKrnExports.L_StopResize(pResizeData);
	}

	// Token: 0x06000176 RID: 374 RVA: 0x00002C3C File Offset: 0x0000203C
	internal unsafe static uint L_TranslateBitmapColor(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint crColor)
	{
		return LtKrnExports.L_TranslateBitmapColor((void*)pBitmapDst, (void*)pBitmapSrc, crColor);
	}

	// Token: 0x06000177 RID: 375 RVA: 0x00002C54 File Offset: 0x00002054
	internal unsafe static int L_ToggleBitmapCompression(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ToggleBitmapCompression((void*)pBitmap);
	}

	// Token: 0x06000178 RID: 376 RVA: 0x00002C68 File Offset: 0x00002068
	internal unsafe static int L_TrimBitmap(_BITMAPHANDLE* pBitmap, int nCol, int nRow, uint uWidth, uint uHeight)
	{
		return LtKrnExports.L_TrimBitmap((void*)pBitmap, nCol, nRow, uWidth, uHeight);
	}

	// Token: 0x06000179 RID: 377 RVA: 0x00002C80 File Offset: 0x00002080
	internal unsafe static int L_SetLicenseFile(char* pszLicenseFile, char* pszDeveloperKey)
	{
		return LtKrnExports.L_SetLicenseFile(pszLicenseFile, pszDeveloperKey);
	}

	// Token: 0x0600017A RID: 378 RVA: 0x00002C94 File Offset: 0x00002094
	internal unsafe static int L_SetLicenseBuffer(byte* pLicenseBuffer, long nSize, char* pszDeveloperKey)
	{
		return LtKrnExports.L_SetLicenseBuffer(pLicenseBuffer, nSize, pszDeveloperKey);
	}

	// Token: 0x0600017B RID: 379 RVA: 0x00002CAC File Offset: 0x000020AC
	internal static int L_KernelHasExpired()
	{
		return LtKrnExports.L_KernelHasExpired();
	}

	// Token: 0x0600017C RID: 380 RVA: 0x00002CC0 File Offset: 0x000020C0
	internal unsafe static int L_IntInitLEADTOOLSData(int* exp_year, int* exp_month, int* exp_day, int bForce)
	{
		return LtKrnExports.L_IntInitLEADTOOLSData(exp_year, exp_month, exp_day, bForce);
	}

	// Token: 0x0600017D RID: 381 RVA: 0x00002CD8 File Offset: 0x000020D8
	internal unsafe static int L_FlipBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_FlipBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x0600017E RID: 382 RVA: 0x00002CEC File Offset: 0x000020EC
	internal unsafe static int L_ReverseBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReverseBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x0600017F RID: 383 RVA: 0x00002D00 File Offset: 0x00002100
	internal unsafe static int L_StartResizeBitmap(_BITMAPHANDLE* pBitmap, int nNewWidth, int nNewHeight, int nNewBits, tagRGBQUAD* pPalette, int nColors, uint uFlags, method pfnCallback, void* pCallbackData, void** ppResizeData)
	{
		return LtKrnExports.L_StartResizeBitmap((void*)pBitmap, nNewWidth, nNewHeight, nNewBits, (void*)pPalette, nColors, uFlags, pfnCallback, pCallbackData, ppResizeData);
	}

	// Token: 0x06000180 RID: 384 RVA: 0x00002D24 File Offset: 0x00002124
	internal unsafe static int L_GetResizedRowCol(void* pResizeData, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetResizedRowCol(pResizeData, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x06000181 RID: 385 RVA: 0x00002D3C File Offset: 0x0000213C
	internal unsafe static int L_StopResizeBitmap(void* pResizeData)
	{
		return LtKrnExports.L_StopResizeBitmap(pResizeData);
	}

	// Token: 0x06000182 RID: 386 RVA: 0x00002D50 File Offset: 0x00002150
	internal unsafe static int L_MoveBitmapListItems(HBITMAPLIST__** phList, HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_MoveBitmapListItems((void**)phList, (void*)hList, uIndex, uCount);
	}

	// Token: 0x06000183 RID: 387 RVA: 0x00002D68 File Offset: 0x00002168
	internal unsafe static int L_ChangeBitmapCompression(_BITMAPHANDLE* pBitmap, int nComp)
	{
		return LtKrnExports.L_ChangeBitmapCompression((void*)pBitmap, nComp);
	}

	// Token: 0x06000184 RID: 388 RVA: 0x00002D7C File Offset: 0x0000217C
	internal unsafe static int L_GetPixelData(_BITMAPHANDLE* pBitmap, void* pData, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetPixelData((void*)pBitmap, pData, nRow, nCol, uBytes);
	}

	// Token: 0x06000185 RID: 389 RVA: 0x00002D94 File Offset: 0x00002194
	internal unsafe static int L_PutPixelData(_BITMAPHANDLE* pBitmap, void* pData, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_PutPixelData((void*)pBitmap, pData, nRow, nCol, uBytes);
	}

	// Token: 0x06000186 RID: 390 RVA: 0x00002DAC File Offset: 0x000021AC
	internal static int L_SetDefaultMemoryType(uint uMemory)
	{
		return LtKrnExports.L_SetDefaultMemoryType(uMemory);
	}

	// Token: 0x06000187 RID: 391 RVA: 0x00002DC0 File Offset: 0x000021C0
	internal unsafe static int L_GetDefaultMemoryType(uint* puMemory)
	{
		return LtKrnExports.L_GetDefaultMemoryType(puMemory);
	}

	// Token: 0x06000188 RID: 392 RVA: 0x00002DD4 File Offset: 0x000021D4
	internal static int L_SetMemoryThresholds(int nTiledThreshold, long nMaxConvSize, long nTileSize, int nConvTiles, int nConvBuffers, uint uFlags)
	{
		return LtKrnExports.L_SetMemoryThresholds(nTiledThreshold, nMaxConvSize, nTileSize, nConvTiles, nConvBuffers, uFlags);
	}

	// Token: 0x06000189 RID: 393 RVA: 0x00002DF0 File Offset: 0x000021F0
	internal unsafe static void L_GetMemoryThresholds(int* pnTiledThreshold, long* pnMaxConvSize, long* pnTileSize, int* pnConvTiles, int* pnConvBuffers)
	{
		LtKrnExports.L_GetMemoryThresholds(pnTiledThreshold, pnMaxConvSize, pnTileSize, pnConvTiles, pnConvBuffers);
	}

	// Token: 0x0600018A RID: 394 RVA: 0x00002E08 File Offset: 0x00002208
	internal unsafe static int L_SetBitmapMemoryInfo(_BITMAPHANDLE* pBitmap, uint uMemory, long uTileSize, uint uTotalTiles, uint uConvTiles, uint uMaxTileViews, uint uTileViews, uint uFlags)
	{
		return LtKrnExports.L_SetBitmapMemoryInfo((void*)pBitmap, uMemory, uTileSize, uTotalTiles, uConvTiles, uMaxTileViews, uTileViews, uFlags);
	}

	// Token: 0x0600018B RID: 395 RVA: 0x00002E28 File Offset: 0x00002228
	internal unsafe static int L_GetBitmapMemoryInfo(_BITMAPHANDLE* pBitmap, uint* puMemory, long* puTileSize, uint* puTotalTiles, uint* puConvTiles, uint* puMaxTileViews, uint* puTileViews)
	{
		return LtKrnExports.L_GetBitmapMemoryInfo((void*)pBitmap, puMemory, puTileSize, puTotalTiles, puConvTiles, puMaxTileViews, puTileViews);
	}

	// Token: 0x0600018C RID: 396 RVA: 0x00002E44 File Offset: 0x00002244
	internal unsafe static int L_SetTempDirectory(char* pszTempDir)
	{
		return LtKrnExports.L_SetTempDirectory(pszTempDir);
	}

	// Token: 0x0600018D RID: 397 RVA: 0x00002E58 File Offset: 0x00002258
	internal unsafe static int L_GetTempDirectory(char* pszTempDir, ulong uSize)
	{
		return LtKrnExports.L_GetTempDirectory(pszTempDir, uSize);
	}

	// Token: 0x0600018E RID: 398 RVA: 0x00002E6C File Offset: 0x0000226C
	internal unsafe static int L_SetBitmapPalette(_BITMAPHANDLE* pBitmap, HPALETTE__* hPalette)
	{
		return LtKrnExports.L_SetBitmapPalette((void*)pBitmap, (void*)hPalette);
	}

	// Token: 0x0600018F RID: 399 RVA: 0x00002E80 File Offset: 0x00002280
	internal unsafe static int L_ScrambleBitmap(_BITMAPHANDLE* pBitmap, int nColStart, int nRowStart, int nWidth, int nHeight, uint uKey, uint uFlags)
	{
		return LtKrnExports.L_ScrambleBitmap((void*)pBitmap, nColStart, nRowStart, nWidth, nHeight, uKey, uFlags);
	}

	// Token: 0x06000190 RID: 400 RVA: 0x00002E9C File Offset: 0x0000229C
	internal unsafe static int L_CombineBitmapWarp(_BITMAPHANDLE* pBitmapDst, tagPOINT* ptDstArray, _BITMAPHANDLE* pBitmapSrc, tagPOINT ptSrc, int nSrcWidth, int nSrcHeight, uint uFlags)
	{
		return LtKrnExports.L_CombineBitmapWarp((void*)pBitmapDst, ptDstArray, (void*)pBitmapSrc, ptSrc, *(ref ptSrc + 4), nSrcWidth, nSrcHeight, uFlags);
	}

	// Token: 0x06000191 RID: 401 RVA: 0x00002EC0 File Offset: 0x000022C0
	internal unsafe static int L_SetOverlayBitmap(_BITMAPHANDLE* pBitmap, int nIndex, _BITMAPHANDLE* pOverlayBitmap, uint uFlags)
	{
		return LtKrnExports.L_SetOverlayBitmap((void*)pBitmap, nIndex, (void*)pOverlayBitmap, uFlags);
	}

	// Token: 0x06000192 RID: 402 RVA: 0x00002ED8 File Offset: 0x000022D8
	internal unsafe static int L_GetOverlayBitmap(_BITMAPHANDLE* pBitmap, int nIndex, _BITMAPHANDLE* pOverlayBitmap, uint uStructSize, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayBitmap((void*)pBitmap, nIndex, (void*)pOverlayBitmap, uStructSize, uFlags);
	}

	// Token: 0x06000193 RID: 403 RVA: 0x00002EF0 File Offset: 0x000022F0
	internal unsafe static int L_SetOverlayAttributes(_BITMAPHANDLE* pBitmap, int nIndex, _OVERLAYATTRIBUTES* pOverlayAttributes, uint uFlags)
	{
		return LtKrnExports.L_SetOverlayAttributes((void*)pBitmap, nIndex, (void*)pOverlayAttributes, uFlags);
	}

	// Token: 0x06000194 RID: 404 RVA: 0x00002F08 File Offset: 0x00002308
	internal unsafe static int L_GetOverlayAttributes(_BITMAPHANDLE* pBitmap, int nIndex, _OVERLAYATTRIBUTES* pOverlayAttributes, uint uStructSize, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayAttributes((void*)pBitmap, nIndex, (void*)pOverlayAttributes, uStructSize, uFlags);
	}

	// Token: 0x06000195 RID: 405 RVA: 0x00002F20 File Offset: 0x00002320
	internal unsafe static int L_UpdateBitmapOverlayBits(_BITMAPHANDLE* pBitmap, int nIndex, uint uFlags)
	{
		return LtKrnExports.L_UpdateBitmapOverlayBits((void*)pBitmap, nIndex, uFlags);
	}

	// Token: 0x06000196 RID: 406 RVA: 0x00002F38 File Offset: 0x00002338
	internal unsafe static int L_GetOverlayCount(_BITMAPHANDLE* pBitmap, uint* puCount, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayCount((void*)pBitmap, puCount, uFlags);
	}

	// Token: 0x06000197 RID: 407 RVA: 0x00002F50 File Offset: 0x00002350
	internal unsafe static HDC__* L_CreateLeadDC(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateLeadDC((void*)pBitmap);
	}

	// Token: 0x06000198 RID: 408 RVA: 0x00002F64 File Offset: 0x00002364
	internal unsafe static int L_DeleteLeadDC(HDC__* hDC)
	{
		return LtKrnExports.L_DeleteLeadDC((void*)hDC);
	}

	// Token: 0x06000199 RID: 409 RVA: 0x00002F78 File Offset: 0x00002378
	internal unsafe static int L_GetBitmapAlpha(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pAlpha, uint uStructSize)
	{
		return LtKrnExports.L_GetBitmapAlpha((void*)pBitmap, (void*)pAlpha, uStructSize);
	}

	// Token: 0x0600019A RID: 410 RVA: 0x00002F90 File Offset: 0x00002390
	internal unsafe static int L_SetBitmapAlpha(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pAlpha)
	{
		return LtKrnExports.L_SetBitmapAlpha((void*)pBitmap, (void*)pAlpha);
	}

	// Token: 0x0600019B RID: 411 RVA: 0x00002FA4 File Offset: 0x000023A4
	internal unsafe static int L_SetBitmapAlphaValues(_BITMAPHANDLE* pBitmap, ushort uAlpha)
	{
		return LtKrnExports.L_SetBitmapAlphaValues((void*)pBitmap, uAlpha);
	}

	// Token: 0x0600019C RID: 412 RVA: 0x00002FB8 File Offset: 0x000023B8
	internal unsafe static int L_ShearBitmap(_BITMAPHANDLE* pBitmap, int nAngle, int fHorizontal, uint crFill)
	{
		return LtKrnExports.L_ShearBitmap((void*)pBitmap, nAngle, fHorizontal, crFill);
	}

	// Token: 0x0600019D RID: 413 RVA: 0x00002FD0 File Offset: 0x000023D0
	internal static int L_HasExpired()
	{
		return LtKrnExports.L_HasExpired();
	}

	// Token: 0x0600019E RID: 414 RVA: 0x00002FE4 File Offset: 0x000023E4
	internal unsafe static char* L_SkipPath(char* path)
	{
		return LtKrnExports.L_SkipPath(path);
	}

	// Token: 0x0600019F RID: 415 RVA: 0x00002FF8 File Offset: 0x000023F8
	internal unsafe static int L_IsMissingFile(char* apiDllName)
	{
		return LtKrnExports.L_IsMissingFile(apiDllName);
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x0000300C File Offset: 0x0000240C
	internal unsafe static int L_CombineBitmapKrn(_BITMAPHANDLE* pBitmapDst, int nXDst, int nYDst, int nWidth, int nHeight, _BITMAPHANDLE* pBitmapSrc, int nXSrc, int nYSrc, uint uFlags)
	{
		return LtKrnExports.L_CombineBitmapKrn((void*)pBitmapDst, nXDst, nYDst, nWidth, nHeight, (void*)pBitmapSrc, nXSrc, nYSrc, uFlags);
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x0000302C File Offset: 0x0000242C
	internal unsafe static int L_IntGetMinMaxValGray(_BITMAPHANDLE* pBitmap, long* pMinVal, long* pMaxVal)
	{
		return LtKrnExports.L_IntGetMinMaxValGray((void*)pBitmap, pMinVal, pMaxVal);
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x00003044 File Offset: 0x00002444
	internal static int L_IntCheckShutdown()
	{
		return LtKrnExports.L_IntCheckShutdown();
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x00003058 File Offset: 0x00002458
	internal static void L_IntShutdown2(uint uType)
	{
		LtKrnExports.L_IntShutdown2(uType);
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x0000306C File Offset: 0x0000246C
	internal unsafe static tagHugeMemoryHandle* L_AllocHugeMemory(uint uSize)
	{
		return LtKrnExports.L_AllocHugeMemory(uSize);
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x00003080 File Offset: 0x00002480
	internal unsafe static void L_FreeHugeMemory(tagHugeMemoryHandle* pHandle)
	{
		LtKrnExports.L_FreeHugeMemory(pHandle);
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x00003094 File Offset: 0x00002494
	internal unsafe static int L_AccessHugeMemory(tagHugeMemoryHandle* pHandle, void** ppBuffer, uint uOffset, uint uMinSize)
	{
		return LtKrnExports.L_AccessHugeMemory(pHandle, ppBuffer, uOffset, uMinSize);
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x000030AC File Offset: 0x000024AC
	internal unsafe static int L_ZeroHugeMemory(tagHugeMemoryHandle* pHandle, uint uOffset, uint uSize)
	{
		return LtKrnExports.L_ZeroHugeMemory(pHandle, uOffset, uSize);
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x000030C4 File Offset: 0x000024C4
	internal unsafe static int L_DuplicateLUT(tagRGBQUAD** ppLUT8, uint* puLength8, tagL_RGBQUAD16** ppLUT16, uint* puLength16, uint uFlags)
	{
		return LtKrnExports.L_DuplicateLUT(ppLUT8, puLength8, ppLUT16, puLength16, uFlags);
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x000030DC File Offset: 0x000024DC
	internal unsafe static int L_IsBitmapLUTLengthValid(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IsBitmapLUTLengthValid(pBitmap);
	}

	// Token: 0x060001AA RID: 426 RVA: 0x000030F0 File Offset: 0x000024F0
	internal unsafe static tagL_RGBQUAD16* L_GetLUT16(_BITMAPHANDLE* pBitmap, int bIgnoreUseLUTFlag)
	{
		return LtKrnExports.L_GetLUT16(pBitmap, bIgnoreUseLUTFlag);
	}

	// Token: 0x060001AB RID: 427 RVA: 0x00003104 File Offset: 0x00002504
	internal unsafe static int L_BitmapHasMeaningfulAlpha(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_BitmapHasMeaningfulAlpha(pBitmap);
	}

	// Token: 0x060001AC RID: 428 RVA: 0x00003118 File Offset: 0x00002518
	internal unsafe static int L_IntBeginCopyBitmap(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uReason, uint* puMemoryType)
	{
		return LtKrnExports.L_IntBeginCopyBitmap(pDstBitmap, pSrcBitmap, uReason, puMemoryType);
	}

	// Token: 0x060001AD RID: 429 RVA: 0x00003130 File Offset: 0x00002530
	internal unsafe static int L_IntEndCopyBitmap(_BITMAPHANDLE* pSrcBitmap, uint uReason)
	{
		return LtKrnExports.L_IntEndCopyBitmap(pSrcBitmap, uReason);
	}

	// Token: 0x060001AE RID: 430 RVA: 0x00003144 File Offset: 0x00002544
	internal unsafe static int L_IntCopyBitmapAccess(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint dwFlags)
	{
		return LtKrnExports.L_IntCopyBitmapAccess(pDstBitmap, pSrcBitmap, dwFlags);
	}

	// Token: 0x060001AF RID: 431 RVA: 0x0000315C File Offset: 0x0000255C
	internal unsafe static int L_IntAccessBitmap(_BITMAPHANDLE* pBitmap, int* pbLocked)
	{
		return LtKrnExports.L_IntAccessBitmap(pBitmap, pbLocked);
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x00003170 File Offset: 0x00002570
	internal unsafe static int L_IntReleaseBitmap(_BITMAPHANDLE* pBitmap, int bLocked, int nRet)
	{
		return LtKrnExports.L_IntReleaseBitmap(pBitmap, bLocked, nRet);
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x00003188 File Offset: 0x00002588
	internal unsafe static int L_StartResizeBitmap2(_BITMAPHANDLE* pBitmap, int nNewWidth, int nNewHeight, int nNewBits, tagRGBQUAD* pPalette, int nColors, uint uFlags, method pfnCallback, void* pCallbackData, void** ppResizeData, int nLowBit, int nHighBit)
	{
		return LtKrnExports.L_StartResizeBitmap2(pBitmap, nNewWidth, nNewHeight, nNewBits, pPalette, nColors, uFlags, pfnCallback, pCallbackData, ppResizeData, nLowBit, nHighBit);
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x000031B0 File Offset: 0x000025B0
	internal unsafe static int L_InitBitmapWithCallbacks(_BITMAPHANDLE* pBitmap, uint uStructSize, int nWidth, int nHeight, int nBitsPerPixel, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_InitBitmapWithCallbacks(pBitmap, uStructSize, nWidth, nHeight, nBitsPerPixel, pDataCallbacks);
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x000031CC File Offset: 0x000025CC
	internal unsafe static int L_CreateBitmapWithCallbacks(_BITMAPHANDLE* pBitmap, uint uStructSize, uint uMemory, uint uWidth, uint uHeight, uint uBitsPerPixel, uint uOrder, tagRGBQUAD* pPalette, uint uViewPerspective, byte* pData, ulong dwSize, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_CreateBitmapWithCallbacks(pBitmap, uStructSize, uMemory, uWidth, uHeight, uBitsPerPixel, uOrder, pPalette, uViewPerspective, pData, (ulong)((uint)dwSize), pDataCallbacks);
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x000031F4 File Offset: 0x000025F4
	internal unsafe static int L_SetBitmapDataCallbacks(_BITMAPHANDLE* pBitmap, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_SetBitmapDataCallbacks(pBitmap, pDataCallbacks);
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x00003208 File Offset: 0x00002608
	internal unsafe static int L_GetBitmapDataCallbacks(_BITMAPHANDLE* pBitmap, _BITMAPHANDLEDATACALLBACKS** ppDataCallbacks)
	{
		return LtKrnExports.L_GetBitmapDataCallbacks(pBitmap, ppDataCallbacks);
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x0000321C File Offset: 0x0000261C
	internal unsafe static int L_IntResizeBitmap(_BITMAPHANDLE* pSrcBitmap, _BITMAPHANDLE* pDestBitmap, uint uFlags)
	{
		return LtKrnExports.L_IntResizeBitmap(pSrcBitmap, pDestBitmap, uFlags);
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x00003234 File Offset: 0x00002634
	internal unsafe static int L_PadPixelData(byte* pData, int nBitsPerPixel, int nPixels, int nHighBit, int nLowBit, int nPadValue)
	{
		return LtKrnExports.L_PadPixelData(pData, nBitsPerPixel, nPixels, nHighBit, nLowBit, nPadValue);
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x00003250 File Offset: 0x00002650
	internal unsafe static void L_WriteEvent(char* pszMessage, L_EVENT_LEVEL level)
	{
		LtKrnExports.L_WriteEvent(pszMessage, (L_EVENT_LEVEL)level);
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<wchar_t>(char* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060001BA RID: 442 RVA: 0x00015DB0 File Offset: 0x000151B0
	internal unsafe static char* NewArray<wchar_t>(int line, char* fileName, char* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x060001BB RID: 443 RVA: 0x00015DCC File Offset: 0x000151CC
	internal unsafe static void DeleteArray<wchar_t>(int line, char* fileName, char* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x060001BC RID: 444 RVA: 0x00004170 File Offset: 0x00003570
	internal static ref char PtrToStringChars(string s)
	{
		ref byte ptr = s;
		if (ref ptr != null)
		{
			ptr = (ulong)RuntimeHelpers.OffsetToStringData + ref ptr;
		}
		return ref ptr;
	}

	// Token: 0x060001BD RID: 445 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_BITMAPHANDLE>(_BITMAPHANDLE* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060001BE RID: 446 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_STARTDECOMPRESSDATA>(_STARTDECOMPRESSDATA* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060001BF RID: 447 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020tagRGBQUAD>(tagRGBQUAD* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<unsigned\u0020int>(uint* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x00015B74 File Offset: 0x00014F74
	internal unsafe static RasterStreamRedirectThunk* {ctor}(RasterStreamRedirectThunk* A_0, RasterStreamRedirects receiver)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(receiver)).ToPointer();
		return A_0;
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x00015E24 File Offset: 0x00015224
	internal unsafe static void {dtor}(Callback2DelegateThunk<Leadtools::Internal::RasterStreamRedirects>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x00015B74 File Offset: 0x00014F74
	internal unsafe static RasterCodecsOverlayThunk* {ctor}(RasterCodecsOverlayThunk* A_0, RasterCodecs receiver)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(receiver)).ToPointer();
		return A_0;
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x00015E24 File Offset: 0x00015224
	internal unsafe static void {dtor}(Callback2DelegateThunk<Leadtools::Codecs::RasterCodecs>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x00015B74 File Offset: 0x00014F74
	internal unsafe static RasterCompressDecompressThunk* {ctor}(RasterCompressDecompressThunk* A_0, RasterCodecs receiver)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(receiver)).ToPointer();
		return A_0;
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x00015B74 File Offset: 0x00014F74
	internal unsafe static RasterCodecsFeedLoadThunk* {ctor}(RasterCodecsFeedLoadThunk* A_0, RasterCodecs receiver)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(receiver)).ToPointer();
		return A_0;
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x00015B74 File Offset: 0x00014F74
	internal unsafe static RasterCodecsRedirectThunk* {ctor}(RasterCodecsRedirectThunk* A_0, RasterCodecs receiver)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(receiver)).ToPointer();
		return A_0;
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x000077A4 File Offset: 0x00006BA4
	internal unsafe static L_HFILE__* Open(char* pFile, int nMode, int nShare, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.CallRedirectOpen(pFile, nMode, nShare, pUserData);
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x000077D4 File Offset: 0x00006BD4
	internal unsafe static uint Read(L_HFILE__* nFd, byte* pBuf, uint uCount, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.CallRedirectRead(nFd, pBuf, uCount, pUserData);
	}

	// Token: 0x060001CA RID: 458 RVA: 0x00007804 File Offset: 0x00006C04
	internal unsafe static uint Write(L_HFILE__* nFd, byte* pBuf, uint uCount, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.CallRedirectWrite(nFd, pBuf, uCount, pUserData);
	}

	// Token: 0x060001CB RID: 459 RVA: 0x00007834 File Offset: 0x00006C34
	internal unsafe static long Seek(L_HFILE__* nFd, long nPos, int nOrigin, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.CallRedirectSeek(nFd, nPos, nOrigin, pUserData);
	}

	// Token: 0x060001CC RID: 460 RVA: 0x00007864 File Offset: 0x00006C64
	internal unsafe static int Close(L_HFILE__* nFd, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.CallRedirectClose(nFd, pUserData);
	}

	// Token: 0x060001CD RID: 461 RVA: 0x00015B74 File Offset: 0x00014F74
	internal unsafe static RasterCodecsThunk* {ctor}(RasterCodecsThunk* A_0, RasterCodecs receiver)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(receiver)).ToPointer();
		return A_0;
	}

	// Token: 0x060001CE RID: 462 RVA: 0x00007890 File Offset: 0x00006C90
	internal unsafe static int LoadInfoCallback(L_HFILE__* hFile, _LOADINFO* pInfo, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.LoadInfoCallback(hFile, pInfo, pUserData);
	}

	// Token: 0x060001CF RID: 463 RVA: 0x000078BC File Offset: 0x00006CBC
	internal unsafe static int FileReadCallback(_FILEINFO* pFileInfo, _BITMAPHANDLE* pBitmap, byte* pBuffer, uint uFlags, int nRow, int nLines, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.FileReadCallback(pFileInfo, pBitmap, pBuffer, uFlags, nRow, nLines, pUserData);
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x000078F0 File Offset: 0x00006CF0
	internal unsafe static int FileSaveCallback(_BITMAPHANDLE* pBitmap, byte* pBuffer, uint uRow, uint uLines, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.FileSaveCallback(pBitmap, pBuffer, uRow, uLines, pUserData);
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x00007920 File Offset: 0x00006D20
	internal unsafe static int EnumMarkersCallback(uint uMarker, uint uMarkerSize, byte* pMarkerData, void* pUserData, method pfnLEADCallback, void* pLEADUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.EnumMarkersCallback(uMarker, uMarkerSize, pMarkerData, pUserData, pfnLEADCallback, pLEADUserData);
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x00007954 File Offset: 0x00006D54
	internal unsafe static int EnumTagsCallback(ushort uTag, ushort uType, uint uCount, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.EnumTagsCallback(uTag, uType, uCount, pUserData);
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x00007984 File Offset: 0x00006D84
	internal unsafe static int EnumGeoKeysCallback(ushort uTag, ushort uType, uint uCount, void* pData, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.EnumGeoKeysCallback(uTag, uType, uCount, pData, pUserData);
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x000079B4 File Offset: 0x00006DB4
	internal unsafe static int TransformFileCallback(uint uMarker, uint uMarkerSize, byte* pMarkerData, void* pUserData, uint uTransform, method pfnLEADCallback, void* pLEADUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.TransformFileCallback(uMarker, uMarkerSize, pMarkerData, pUserData, uTransform, pfnLEADCallback, pLEADUserData);
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x000079E8 File Offset: 0x00006DE8
	internal unsafe static int OverlayCallback(_FILEOVERLAYCALLBACKDATA* pOverlayCallbackData, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.OverlayCallback(pOverlayCallbackData, pUserData);
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x00007A14 File Offset: 0x00006E14
	internal unsafe static int CompBuffCallback(_BITMAPHANDLE* pBitmap, byte* pBuffer, ulong uBytes, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.CompBuffCallback(pBitmap, pBuffer, uBytes, pUserData);
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x00007A44 File Offset: 0x00006E44
	internal unsafe static int FeedLoadCallback(_FILEINFO* pFileInfo, _BITMAPHANDLE* pBitmap, byte* pBuffer, uint uFlags, int nRow, int nLines, void* pUserData)
	{
		IntPtr value = new IntPtr(*(long*)pUserData);
		return ((GCHandle)value).Target.FeedLoadCallback(pFileInfo, pBitmap, pBuffer, uFlags, nRow, nLines, pUserData);
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x0000892C File Offset: 0x00007D2C
	internal unsafe static void Start(RasterCodecsRedirectThunk* A_0)
	{
		LtKrnExports.L_RedirectIO((void*)<Module>.__unep@?Open@RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FSAPEAUL_HFILE__@@PEA_WHHPEAX@Z, (void*)<Module>.__unep@?Read@RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FSAIPEAUL_HFILE__@@PEAEIPEAX@Z, (void*)<Module>.__unep@?Write@RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FSAIPEAUL_HFILE__@@PEAEIPEAX@Z, (void*)<Module>.__unep@?Seek@RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FSA_JPEAUL_HFILE__@@_JHPEAX@Z, (void*)<Module>.__unep@?Close@RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FSAHPEAUL_HFILE__@@PEAX@Z, A_0);
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x00008958 File Offset: 0x00007D58
	internal unsafe static void Stop(RasterCodecsRedirectThunk* A_0)
	{
		LtKrnExports.L_RedirectIO(null, null, null, null, null, null);
	}

	// Token: 0x060001DA RID: 474 RVA: 0x00015E24 File Offset: 0x00015224
	internal unsafe static void {dtor}(RasterCodecsThunk* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x060001DB RID: 475 RVA: 0x00015E24 File Offset: 0x00015224
	internal unsafe static void {dtor}(RasterStreamRedirectThunk* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x060001DC RID: 476 RVA: 0x00015B74 File Offset: 0x00014F74
	internal unsafe static Callback2DelegateThunk<Leadtools::Internal::RasterStreamRedirects>* {ctor}(Callback2DelegateThunk<Leadtools::Internal::RasterStreamRedirects>* A_0, RasterStreamRedirects receiver)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(receiver)).ToPointer();
		return A_0;
	}

	// Token: 0x060001DD RID: 477 RVA: 0x00015BD0 File Offset: 0x00014FD0
	[DebuggerStepThrough]
	internal unsafe static void {dtor}(gcroot<Leadtools::Internal::RasterStreamRedirects\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x060001DE RID: 478 RVA: 0x00015B74 File Offset: 0x00014F74
	internal unsafe static Callback2DelegateThunk<Leadtools::Codecs::RasterCodecs>* {ctor}(Callback2DelegateThunk<Leadtools::Codecs::RasterCodecs>* A_0, RasterCodecs receiver)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(receiver)).ToPointer();
		return A_0;
	}

	// Token: 0x060001DF RID: 479 RVA: 0x00015B9C File Offset: 0x00014F9C
	internal unsafe static RasterCodecs Receiver(Callback2DelegateThunk<Leadtools::Codecs::RasterCodecs>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x00015BC0 File Offset: 0x00014FC0
	internal unsafe static Callback2DelegateThunk<Leadtools::Codecs::RasterCodecs>* Thunk(void* userData)
	{
		return userData;
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x00015BD0 File Offset: 0x00014FD0
	[DebuggerStepThrough]
	internal unsafe static void {dtor}(gcroot<Leadtools::Codecs::RasterCodecs\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x00015BF8 File Offset: 0x00014FF8
	internal unsafe static M2UM<Leadtools::Codecs::CodecsThumbnailOptions,_THUMBOPTIONS>* {ctor}(M2UM<Leadtools::Codecs::CodecsThumbnailOptions,_THUMBOPTIONS>* A_0, ValueType managed)
	{
		if (managed != null)
		{
			IntPtr value = new IntPtr(A_0);
			((CodecsThumbnailOptions)managed).ToUnmanaged(value);
		}
		return A_0;
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x00015C20 File Offset: 0x00015020
	internal unsafe static _THUMBOPTIONS* Get(M2UM<Leadtools::Codecs::CodecsThumbnailOptions,_THUMBOPTIONS>* A_0, ValueType managed)
	{
		return (managed != null) ? A_0 : 0L;
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x00015C38 File Offset: 0x00015038
	internal unsafe static void Exit(M2UM<Leadtools::Codecs::CodecsThumbnailOptions,_THUMBOPTIONS>* A_0, ValueType managed)
	{
		if (managed != null)
		{
			IntPtr value = new IntPtr(A_0);
			((CodecsThumbnailOptions)managed).FromUnmanaged(value);
		}
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x00015C5C File Offset: 0x0001505C
	internal unsafe static gcroot<Leadtools::Internal::RasterStreamRedirects\u0020^>* {ctor}(gcroot<Leadtools::Internal::RasterStreamRedirects\u0020^>* A_0, RasterStreamRedirects t)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(t)).ToPointer();
		return A_0;
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x00015C5C File Offset: 0x0001505C
	internal unsafe static gcroot<Leadtools::Codecs::RasterCodecs\u0020^>* {ctor}(gcroot<Leadtools::Codecs::RasterCodecs\u0020^>* A_0, RasterCodecs t)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(t)).ToPointer();
		return A_0;
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x00015B9C File Offset: 0x00014F9C
	internal unsafe static RasterCodecs PE$AAVRasterCodecs@Codecs@Leadtools@@(gcroot<Leadtools::Codecs::RasterCodecs\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x0001EEEC File Offset: 0x0001E2EC
	internal unsafe static _FILEINFO* NewSingle<struct\u0020_FILEINFO>(int line, char* fileName, _FILEINFO* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x00015C80 File Offset: 0x00015080
	internal unsafe static void DeleteSingle<class\u0020Leadtools::Codecs::RasterCodecsRedirectThunk>(int line, char* fileName, RasterCodecsRedirectThunk* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		if (p != null)
		{
			IntPtr value = new IntPtr(*(long*)p);
			((GCHandle)value).Free();
			*(long*)p = 0L;
			<Module>.delete((void*)p);
		}
	}

	// Token: 0x060001EA RID: 490 RVA: 0x00015CC4 File Offset: 0x000150C4
	internal unsafe static void DeleteSingle<class\u0020Leadtools::Codecs::RasterCodecsOverlayThunk>(int line, char* fileName, RasterCodecsOverlayThunk* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		if (p != null)
		{
			IntPtr value = new IntPtr(*(long*)p);
			((GCHandle)value).Free();
			*(long*)p = 0L;
			<Module>.delete((void*)p);
		}
	}

	// Token: 0x060001EB RID: 491 RVA: 0x00015D08 File Offset: 0x00015108
	internal unsafe static void DeleteSingle<class\u0020Leadtools::Codecs::RasterCompressDecompressThunk>(int line, char* fileName, RasterCompressDecompressThunk* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		if (p != null)
		{
			IntPtr value = new IntPtr(*(long*)p);
			((GCHandle)value).Free();
			*(long*)p = 0L;
			<Module>.delete((void*)p);
		}
	}

	// Token: 0x060001EC RID: 492 RVA: 0x00015D4C File Offset: 0x0001514C
	internal unsafe static void DeleteSingle<class\u0020Leadtools::Codecs::RasterCodecsFeedLoadThunk>(int line, char* fileName, RasterCodecsFeedLoadThunk* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		if (p != null)
		{
			IntPtr value = new IntPtr(*(long*)p);
			((GCHandle)value).Free();
			*(long*)p = 0L;
			<Module>.delete((void*)p);
		}
	}

	// Token: 0x060001ED RID: 493 RVA: 0x00015D90 File Offset: 0x00015190
	internal unsafe static void DeleteSingle<struct\u0020_FILEINFO>(int line, char* fileName, _FILEINFO* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		<Module>.delete((void*)p);
	}

	// Token: 0x060001EE RID: 494 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_FILTERINFO>(_FILTERINFO* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060001EF RID: 495 RVA: 0x00015DB0 File Offset: 0x000151B0
	internal unsafe static _FILTERINFO* NewArray<struct\u0020_FILTERINFO>(int line, char* fileName, _FILTERINFO* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x00015DCC File Offset: 0x000151CC
	internal unsafe static void DeleteArray<struct\u0020_FILTERINFO>(int line, char* fileName, _FILTERINFO* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x0001EEEC File Offset: 0x0001E2EC
	internal unsafe static RasterCodecsRedirectThunk* NewSingle<class\u0020Leadtools::Codecs::RasterCodecsRedirectThunk>(int line, char* fileName, RasterCodecsRedirectThunk* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_FILEINFO>(_FILEINFO* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_FILEINFO,struct\u0020_FILEINFO>(_FILEINFO* dest, _FILEINFO* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x00015DB0 File Offset: 0x000151B0
	internal unsafe static byte* NewArray<unsigned\u0020char>(int line, char* fileName, byte* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x00015DCC File Offset: 0x000151CC
	internal unsafe static void DeleteArray<unsigned\u0020char>(int line, char* fileName, byte* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<unsigned\u0020char,unsigned\u0020char>(byte* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x00015DB0 File Offset: 0x000151B0
	internal unsafe static _DIMENSION* NewArray<struct\u0020_DIMENSION>(int line, char* fileName, _DIMENSION* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x00015DCC File Offset: 0x000151CC
	internal unsafe static void DeleteArray<struct\u0020_DIMENSION>(int line, char* fileName, _DIMENSION* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x0001EEEC File Offset: 0x0001E2EC
	internal unsafe static RasterCodecsOverlayThunk* NewSingle<class\u0020Leadtools::Codecs::RasterCodecsOverlayThunk>(int line, char* fileName, RasterCodecsOverlayThunk* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x060001FA RID: 506 RVA: 0x0001EEEC File Offset: 0x0001E2EC
	internal unsafe static RasterCompressDecompressThunk* NewSingle<class\u0020Leadtools::Codecs::RasterCompressDecompressThunk>(int line, char* fileName, RasterCompressDecompressThunk* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x060001FB RID: 507 RVA: 0x0001EEEC File Offset: 0x0001E2EC
	internal unsafe static _BITMAPHANDLE* NewSingle<struct\u0020_BITMAPHANDLE>(int line, char* fileName, _BITMAPHANDLE* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x060001FC RID: 508 RVA: 0x00015D90 File Offset: 0x00015190
	internal unsafe static void DeleteSingle<struct\u0020_BITMAPHANDLE>(int line, char* fileName, _BITMAPHANDLE* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		<Module>.delete((void*)p);
	}

	// Token: 0x060001FD RID: 509 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_DECOMPRESSDATA>(_DECOMPRESSDATA* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060001FE RID: 510 RVA: 0x0001EEEC File Offset: 0x0001E2EC
	internal unsafe static RasterCodecsFeedLoadThunk* NewSingle<class\u0020Leadtools::Codecs::RasterCodecsFeedLoadThunk>(int line, char* fileName, RasterCodecsFeedLoadThunk* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x060001FF RID: 511 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_PCDINFO>(_PCDINFO* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000200 RID: 512 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_LAYERINFO>(_LAYERINFO* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000201 RID: 513 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_CHANNELINFO>(_CHANNELINFO* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000202 RID: 514 RVA: 0x00015DB0 File Offset: 0x000151B0
	internal unsafe static _LAYERINFO* NewArray<struct\u0020_LAYERINFO>(int line, char* fileName, _LAYERINFO* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x06000203 RID: 515 RVA: 0x00015DCC File Offset: 0x000151CC
	internal unsafe static void DeleteArray<struct\u0020_LAYERINFO>(int line, char* fileName, _LAYERINFO* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x06000204 RID: 516 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_LOADFILEOPTION>(_LOADFILEOPTION* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000205 RID: 517 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_SAVEFILEOPTION>(_SAVEFILEOPTION* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000206 RID: 518 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_BITMAPHANDLE\u0020*>(_BITMAPHANDLE** dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000207 RID: 519 RVA: 0x00015DB0 File Offset: 0x000151B0
	internal unsafe static _BITMAPHANDLE** NewArray<struct\u0020_BITMAPHANDLE\u0020*>(int line, char* fileName, _BITMAPHANDLE** p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x06000208 RID: 520 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_BITMAPHANDLE,unsigned\u0020char>(_BITMAPHANDLE* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000209 RID: 521 RVA: 0x00015DCC File Offset: 0x000151CC
	internal unsafe static void DeleteArray<struct\u0020_BITMAPHANDLE\u0020*>(int line, char* fileName, _BITMAPHANDLE** p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x0600020A RID: 522 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<unsigned\u0020char,void>(byte* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, src, count);
	}

	// Token: 0x0600020B RID: 523 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_RASTERPDFINFO>(_RASTERPDFINFO* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600020C RID: 524 RVA: 0x00015DEC File Offset: 0x000151EC
	internal unsafe static void* __delDtor(RasterCodecsRedirectThunk* A_0, uint A_1)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
		if ((A_1 & 1U) != 0U)
		{
			<Module>.delete(A_0);
		}
		return A_0;
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00015DEC File Offset: 0x000151EC
	internal unsafe static void* __delDtor(RasterCodecsOverlayThunk* A_0, uint A_1)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
		if ((A_1 & 1U) != 0U)
		{
			<Module>.delete(A_0);
		}
		return A_0;
	}

	// Token: 0x0600020E RID: 526 RVA: 0x00015DEC File Offset: 0x000151EC
	internal unsafe static void* __delDtor(RasterCompressDecompressThunk* A_0, uint A_1)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
		if ((A_1 & 1U) != 0U)
		{
			<Module>.delete(A_0);
		}
		return A_0;
	}

	// Token: 0x0600020F RID: 527 RVA: 0x00015DEC File Offset: 0x000151EC
	internal unsafe static void* __delDtor(RasterCodecsFeedLoadThunk* A_0, uint A_1)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
		if ((A_1 & 1U) != 0U)
		{
			<Module>.delete(A_0);
		}
		return A_0;
	}

	// Token: 0x06000210 RID: 528 RVA: 0x00015E24 File Offset: 0x00015224
	internal unsafe static void {dtor}(RasterCodecsRedirectThunk* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x06000211 RID: 529 RVA: 0x00015E24 File Offset: 0x00015224
	internal unsafe static void {dtor}(RasterCodecsOverlayThunk* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x06000212 RID: 530 RVA: 0x00015E24 File Offset: 0x00015224
	internal unsafe static void {dtor}(RasterCompressDecompressThunk* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x06000213 RID: 531 RVA: 0x00015E24 File Offset: 0x00015224
	internal unsafe static void {dtor}(RasterCodecsFeedLoadThunk* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x06000214 RID: 532 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<char>(sbyte* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000215 RID: 533 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<char,char>(sbyte* dest, sbyte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000216 RID: 534 RVA: 0x0001EEEC File Offset: 0x0001E2EC
	internal unsafe static _THREADDATA* NewSingle<struct\u0020_THREADDATA>(int line, char* fileName, _THREADDATA* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x06000217 RID: 535 RVA: 0x0001EEEC File Offset: 0x0001E2EC
	internal unsafe static _LOADFILEOPTION* NewSingle<struct\u0020_LOADFILEOPTION>(int line, char* fileName, _LOADFILEOPTION* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x06000218 RID: 536 RVA: 0x0001EEEC File Offset: 0x0001E2EC
	internal unsafe static _SAVEFILEOPTION* NewSingle<struct\u0020_SAVEFILEOPTION>(int line, char* fileName, _SAVEFILEOPTION* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		return p;
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_THREADDATA>(_THREADDATA* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600021A RID: 538 RVA: 0x00015D90 File Offset: 0x00015190
	internal unsafe static void DeleteSingle<struct\u0020_THREADDATA>(int line, char* fileName, _THREADDATA* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		<Module>.delete((void*)p);
	}

	// Token: 0x0600021B RID: 539 RVA: 0x00015D90 File Offset: 0x00015190
	internal unsafe static void DeleteSingle<struct\u0020_LOADFILEOPTION>(int line, char* fileName, _LOADFILEOPTION* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		<Module>.delete((void*)p);
	}

	// Token: 0x0600021C RID: 540 RVA: 0x00015D90 File Offset: 0x00015190
	internal unsafe static void DeleteSingle<struct\u0020_SAVEFILEOPTION>(int line, char* fileName, _SAVEFILEOPTION* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)p, line, (char*)fileName);
		}
		<Module>.delete((void*)p);
	}

	// Token: 0x0600021D RID: 541 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_THREADDATA,struct\u0020_THREADDATA>(_THREADDATA* dest, _THREADDATA* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600021E RID: 542 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_LOADFILEOPTION,struct\u0020_LOADFILEOPTION>(_LOADFILEOPTION* dest, _LOADFILEOPTION* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600021F RID: 543 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_SAVEFILEOPTION,struct\u0020_SAVEFILEOPTION>(_SAVEFILEOPTION* dest, _SAVEFILEOPTION* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000220 RID: 544 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<unsigned\u0020int,unsigned\u0020int>(uint* dest, uint* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_FILEJ2KOPTIONS>(_FILEJ2KOPTIONS* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000222 RID: 546 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_FILEJ2KOPTIONS,struct\u0020_FILEJ2KOPTIONS>(_FILEJ2KOPTIONS* dest, _FILEJ2KOPTIONS* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000223 RID: 547 RVA: 0x00027D00 File Offset: 0x00027100
	internal unsafe static int DecodeABIC(byte* pInputData, long nLength, byte** ppOutputData, int nAlign, int nWidth, int nHeight, int bBiLevel)
	{
		L_DllLoader<IAbiDecoderEncoder> l_DllLoader = new L_DllLoader<IAbiDecoderEncoder>();
		if (l_DllLoader.Load((char*)(&<Module>.??_C@_1DE@MMGBBJMM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAA?$AAb?$AAi?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DE@MMGBBJMM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAA?$AAb?$AAi?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DM@GPIFEBOJ@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAA?$AAb?$AAi?$AA?4?$AAA?$AAb?$AAi?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@)) == 0)
		{
			return -823;
		}
		if (l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0N@HDHIEDKG@L_DecodeABIC?$AA@)) == 0)
		{
			return -823;
		}
		return l_DllLoader.TheObject.L_DecodeABIC(pInputData, nLength, ppOutputData, nAlign, nWidth, nHeight, bBiLevel);
	}

	// Token: 0x06000224 RID: 548 RVA: 0x00027D58 File Offset: 0x00027158
	internal unsafe static int EncodeABIC(byte* pInputData, int nAlign, int nWidth, int nHeight, byte** ppOutputData, long* pnLength, int bBiLevel)
	{
		L_DllLoader<IAbiDecoderEncoder> l_DllLoader = new L_DllLoader<IAbiDecoderEncoder>();
		if (l_DllLoader.Load((char*)(&<Module>.??_C@_1DE@MMGBBJMM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAA?$AAb?$AAi?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DE@MMGBBJMM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAA?$AAb?$AAi?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DM@GPIFEBOJ@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAA?$AAb?$AAi?$AA?4?$AAA?$AAb?$AAi?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@)) == 0)
		{
			return -823;
		}
		if (l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0N@EKBGGHJB@L_EncodeABIC?$AA@)) == 0)
		{
			return -823;
		}
		return l_DllLoader.TheObject.L_EncodeABIC(pInputData, nAlign, nWidth, nHeight, ppOutputData, pnLength, bBiLevel);
	}

	// Token: 0x06000225 RID: 549 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<void,unsigned\u0020char>(void* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy(dest, (void*)src, count);
	}

	// Token: 0x06000226 RID: 550 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_FILECOMMENTSTRINGS>(_FILECOMMENTSTRINGS* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000227 RID: 551 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_FILECOMMENTSTRINGS\u0020[248]>($ArrayType$$$BY0PI@U_FILECOMMENTSTRINGS@@* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000228 RID: 552 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<void,void>(void* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy(dest, src, count);
	}

	// Token: 0x06000229 RID: 553 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020MyEnumTagsCallbackData>(MyEnumTagsCallbackData* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020MyEnumGeoKeysCallbackData>(MyEnumGeoKeysCallbackData* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600022B RID: 555 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<char,unsigned\u0020char>(sbyte* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600022C RID: 556 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_ALLDECOMPRESSDATA>(_ALLDECOMPRESSDATA* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600022D RID: 557 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_STARTDECOMPRESSDATA,struct\u0020_STARTDECOMPRESSDATA>(_STARTDECOMPRESSDATA* dest, _STARTDECOMPRESSDATA* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600022E RID: 558 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020tagRGBQUAD,struct\u0020tagRGBQUAD>(tagRGBQUAD* dest, tagRGBQUAD* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600022F RID: 559 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<unsigned\u0020char,struct\u0020_DECOMPRESSDATA>(byte* dest, _DECOMPRESSDATA* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000230 RID: 560 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_DIMENSION,struct\u0020_DIMENSION>(_DIMENSION* dest, _DIMENSION* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000231 RID: 561 RVA: 0x0002F564 File Offset: 0x0002E964
	internal unsafe static byte* L_ChrMemory<unsigned\u0020char>(byte* dest, int c, ulong count)
	{
		return LtSystemExports.L_MemoryChr((void*)dest, c, count);
	}

	// Token: 0x06000232 RID: 562 RVA: 0x0002F57C File Offset: 0x0002E97C
	internal unsafe static int L_CompareMemory<unsigned\u0020char,unsigned\u0020char>(byte* dest, byte* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare((void*)dest, (void*)src, count);
	}

	// Token: 0x06000233 RID: 563 RVA: 0x0002F57C File Offset: 0x0002E97C
	internal unsafe static int L_CompareMemory<unsigned\u0020char,char>(byte* dest, sbyte* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare((void*)dest, (void*)src, count);
	}

	// Token: 0x06000234 RID: 564 RVA: 0x0002F594 File Offset: 0x0002E994
	internal unsafe static char* wcsstr(char* _Str, char* _SubStr)
	{
		return <Module>.wcsstr((char*)_Str, _SubStr);
	}

	// Token: 0x06000235 RID: 565 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_RASTERIZEDOCOPTIONS,struct\u0020_RASTERIZEDOCOPTIONS>(_RASTERIZEDOCOPTIONS* dest, _RASTERIZEDOCOPTIONS* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000236 RID: 566 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_FILEXPSOPTIONS,struct\u0020_FILEXPSOPTIONS>(_FILEXPSOPTIONS* dest, _FILEXPSOPTIONS* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000237 RID: 567 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_FILEXLSOPTIONS,struct\u0020_FILEXLSOPTIONS>(_FILEXLSOPTIONS* dest, _FILEXLSOPTIONS* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000238 RID: 568 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_FILEDOCOPTIONS,struct\u0020_FILEDOCOPTIONS>(_FILEDOCOPTIONS* dest, _FILEDOCOPTIONS* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000239 RID: 569 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_FILEANZOPTIONS,struct\u0020_FILEANZOPTIONS>(_FILEANZOPTIONS* dest, _FILEANZOPTIONS* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600023A RID: 570 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_FILEVFFOPTIONS,struct\u0020_FILEVFFOPTIONS>(_FILEVFFOPTIONS* dest, _FILEVFFOPTIONS* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600023B RID: 571 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_FILEPSTOPTIONS,struct\u0020_FILEPSTOPTIONS>(_FILEPSTOPTIONS* dest, _FILEPSTOPTIONS* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600023C RID: 572 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_FILERTFOPTIONS,struct\u0020_FILERTFOPTIONS>(_FILERTFOPTIONS* dest, _FILERTFOPTIONS* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600023D RID: 573 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_FILETXTOPTIONS,struct\u0020_FILETXTOPTIONS>(_FILETXTOPTIONS* dest, _FILETXTOPTIONS* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600023E RID: 574 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_FILEJBIG2OPTIONS,struct\u0020_FILEJBIG2OPTIONS>(_FILEJBIG2OPTIONS* dest, _FILEJBIG2OPTIONS* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600023F RID: 575 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_FILEPDFOPTIONS,struct\u0020_FILEPDFOPTIONS>(_FILEPDFOPTIONS* dest, _FILEPDFOPTIONS* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000240 RID: 576 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_FILEPDFSAVEOPTIONS,struct\u0020_FILEPDFSAVEOPTIONS>(_FILEPDFSAVEOPTIONS* dest, _FILEPDFSAVEOPTIONS* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000241 RID: 577 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_FILEPTKOPTIONS,struct\u0020_FILEPTKOPTIONS>(_FILEPTKOPTIONS* dest, _FILEPTKOPTIONS* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000242 RID: 578 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_VECTOROPTIONS,struct\u0020_VECTOROPTIONS>(_VECTOROPTIONS* dest, _VECTOROPTIONS* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000243 RID: 579 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_INFOLOADSTATE>(_INFOLOADSTATE* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000244 RID: 580 RVA: 0x00033FE4 File Offset: 0x000333E4
	internal unsafe static int Call_L_VecFree(_VECTORHANDLE* pVector)
	{
		return USE_LVKRN_NAME.lvkrnLoaders[0].TheObject.L_VecFree(pVector);
	}

	// Token: 0x06000245 RID: 581 RVA: 0x00034004 File Offset: 0x00033404
	internal unsafe static int Call_L_VecConvertFromEMF(HDC__* hDC, _VECTORHANDLE* pVector, HENHMETAFILE__* hEMF)
	{
		return USE_LVKRN_NAME.lvkrnLoaders[0].TheObject.L_VecConvertFromEMF(hDC, pVector, hEMF);
	}

	// Token: 0x06000246 RID: 582 RVA: 0x00034028 File Offset: 0x00033428
	internal unsafe static int LoadVectorFunctions(L_DllLoader<IVector> loader, LVKRNDISPATCH* pLvKrn)
	{
		if (loader.IsLoaded() == 0)
		{
			$ArrayType$$$BY0PA@_W $ArrayType$$$BY0PA@_W;
			<Module>.wcscpy_s((char*)(&$ArrayType$$$BY0PA@_W), 240UL, (char*)(&<Module>.??_C@_1EK@JEMFKMDI@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAV?$AAe?$AAc?$AAt?$AAo?$AAr?$AA?4?$AAI?$AAn?$AAt?$AAe?$AAr?$AAn?$AAa?$AAl?$AA?4?$AAV?$AAe?$AAc?$AAt?$AAo?$AAr@));
			if (loader.Load((char*)(&$ArrayType$$$BY0PA@_W), (char*)(&<Module>.??_C@_1CM@DMIEDIAC@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAV?$AAe?$AAc?$AAt?$AAo?$AAr?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&$ArrayType$$$BY0PA@_W)) == 0)
			{
				return 0;
			}
			if (loader.AddFunction((sbyte*)(&<Module>.??_C@_0L@PMNALPM@L_VecEvent?$AA@)) == 0 || loader.AddFunction((sbyte*)(&<Module>.??_C@_09LBKMEJCA@L_VecFree?$AA@)) == 0 || loader.AddFunction((sbyte*)(&<Module>.??_C@_0BE@DINCNFEK@L_VecConvertFromEMF?$AA@)) == 0)
			{
				loader.Unload();
				return 0;
			}
		}
		if (pLvKrn != null)
		{
			*(long*)pLvKrn = loader.TheObject.Get_L_VecEvent().ToPointer();
		}
		return 1;
	}

	// Token: 0x06000247 RID: 583 RVA: 0x000340AC File Offset: 0x000334AC
	internal unsafe static int LoadLVKRN(LVKRNDISPATCH* pLvKrn)
	{
		<Module>.EnterCriticalSection(&<Module>.critsec);
		int result = <Module>.?A0x44a152bc.LoadVectorFunctions(USE_LVKRN_NAME.lvkrnLoaders[0], pLvKrn);
		<Module>.LeaveCriticalSection(&<Module>.critsec);
		return result;
	}

	// Token: 0x06000248 RID: 584 RVA: 0x000340DC File Offset: 0x000334DC
	internal unsafe static void UnloadLVKRN()
	{
		<Module>.EnterCriticalSection(&<Module>.critsec);
		L_DllLoader<IVector> l_DllLoader = USE_LVKRN_NAME.lvkrnLoaders[0];
		if (l_DllLoader.IsLoaded() != 0)
		{
			l_DllLoader.Unload();
		}
		<Module>.LeaveCriticalSection(&<Module>.critsec);
	}

	// Token: 0x06000249 RID: 585 RVA: 0x00035DEC File Offset: 0x000351EC
	internal unsafe static int VecGetLayoutCount(char* pszFile, int* pnLayouts)
	{
		L_DllLoader<IDxfDecoderEncoder> l_DllLoader = new L_DllLoader<IDxfDecoderEncoder>();
		if (l_DllLoader.Load((char*)(&<Module>.??_C@_1DE@GMJLEIGP@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAD?$AAx?$AAf?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DE@GMJLEIGP@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAD?$AAx?$AAf?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DM@KKDBLHMP@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAD?$AAx?$AAf?$AA?4?$AAD?$AAx?$AAf?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@)) == 0)
		{
			return -309;
		}
		if (l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BE@DDBPIDBC@L_VecGetLayoutCount?$AA@)) == 0)
		{
			return -309;
		}
		return l_DllLoader.TheObject.L_VecGetLayoutCount(pszFile, pnLayouts);
	}

	// Token: 0x0600024A RID: 586 RVA: 0x00035E48 File Offset: 0x00035248
	internal unsafe static int wcscpy_s<240>($ArrayType$$$BY0PA@_W* _Dest, char* _Source)
	{
		return <Module>.wcscpy_s(_Dest, 240UL, _Source);
	}

	// Token: 0x0600024B RID: 587 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_VECTOREVENT>(_VECTOREVENT* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600024C RID: 588 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_THREADLOADSETTINGS,struct\u0020_THREADLOADSETTINGS>(_THREADLOADSETTINGS* dest, _THREADLOADSETTINGS* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x0600024D RID: 589 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_MEMFILE>(_MEMFILE* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600024E RID: 590 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_INFODISPATCH>(_INFODISPATCH* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x0600024F RID: 591 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<unsigned\u0020char>(byte* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000250 RID: 592 RVA: 0x0003A334 File Offset: 0x00039734
	internal unsafe static char* wcsrchr(char* _Str, [MarshalAs(UnmanagedType.U2)] char _Ch)
	{
		return <Module>.wcsrchr((char*)_Str, _Ch);
	}

	// Token: 0x06000251 RID: 593 RVA: 0x00041F08 File Offset: 0x00041308
	internal unsafe static int LoadSvgFunctions(L_DllLoader<ISvg> loader)
	{
		if (loader.IsLoaded() == 0)
		{
			$ArrayType$$$BY0PA@_W $ArrayType$$$BY0PA@_W;
			<Module>.wcscpy_s((char*)(&$ArrayType$$$BY0PA@_W), 240UL, (char*)(&<Module>.??_C@_1DM@NPLINMBO@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAS?$AAv?$AAg?$AA?4?$AAS?$AAv?$AAg?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@));
			if (loader.Load((char*)(&$ArrayType$$$BY0PA@_W), (char*)(&<Module>.??_C@_1CG@OEEPGEAD@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAS?$AAv?$AAg?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&$ArrayType$$$BY0PA@_W)) == 0)
			{
				return 0;
			}
			if (loader.AddFunction((sbyte*)(&<Module>.??_C@_0BC@KFMBFDHN@L_SvgLoadDocument?$AA@)) == 0 || loader.AddFunction((sbyte*)(&<Module>.??_C@_0N@GIDNMOIB@L_SvgFromEmf?$AA@)) == 0 || loader.AddFunction((sbyte*)(&<Module>.??_C@_0BF@IPKICPBP@L_SvgSetFlatDocument?$AA@)) == 0 || loader.AddFunction((sbyte*)(&<Module>.??_C@_0BK@BEPBAGOG@L_SvgOptimizeViewDocument?$AA@)) == 0 || loader.AddFunction((sbyte*)(&<Module>.??_C@_0O@BECDOBEN@L_SvgFreeNode?$AA@)) == 0 || loader.AddFunction((sbyte*)(&<Module>.??_C@_0N@BKGLBMBL@L_Draw_ToSvg?$AA@)) == 0 || loader.AddFunction((sbyte*)(&<Module>.??_C@_0BI@GHEGDDIJ@L_Draw_DestroySvgEngine?$AA@)) == 0)
			{
				loader.Unload();
				return 0;
			}
		}
		return 1;
	}

	// Token: 0x06000252 RID: 594 RVA: 0x00041FAC File Offset: 0x000413AC
	internal unsafe static int LoadLTSVG()
	{
		<Module>.EnterCriticalSection(&<Module>.critsec);
		int num = <Module>.?A0x697662e0.LoadSvgFunctions(USE_LTSVG_NAME.ltsvgLoaders[0]);
		<Module>.LeaveCriticalSection(&<Module>.critsec);
		return (num == 0) ? -1575 : 1;
	}

	// Token: 0x06000253 RID: 595 RVA: 0x00041FE4 File Offset: 0x000413E4
	internal unsafe static void FreeLTSVG()
	{
		<Module>.EnterCriticalSection(&<Module>.critsec);
		L_DllLoader<ISvg> l_DllLoader = USE_LTSVG_NAME.ltsvgLoaders[0];
		if (l_DllLoader.IsLoaded() != 0)
		{
			l_DllLoader.Unload();
		}
		<Module>.LeaveCriticalSection(&<Module>.critsec);
	}

	// Token: 0x06000254 RID: 596 RVA: 0x0004201C File Offset: 0x0004141C
	internal unsafe static int Call_L_SvgLoadDocument(char* fileName, void** docHandle, L_SvgLoadOptions* options)
	{
		return USE_LTSVG_NAME.ltsvgLoaders[0].TheObject.L_SvgLoadDocument(fileName, docHandle, options);
	}

	// Token: 0x06000255 RID: 597 RVA: 0x00042040 File Offset: 0x00041440
	internal unsafe static int Call_L_SvgFromEmf(HENHMETAFILE__* hEMF, int width, int height, uint flags, char* fileName)
	{
		return USE_LTSVG_NAME.ltsvgLoaders[0].TheObject.L_SvgFromEmf(hEMF, width, height, flags, fileName);
	}

	// Token: 0x06000256 RID: 598 RVA: 0x00042064 File Offset: 0x00041464
	internal unsafe static int Call_L_SvgFreeNode(void* node)
	{
		return USE_LTSVG_NAME.ltsvgLoaders[0].TheObject.L_SvgFreeNode(node);
	}

	// Token: 0x06000257 RID: 599 RVA: 0x00042084 File Offset: 0x00041484
	internal unsafe static int Call_L_SvgSetFlatDocument(void* docHandle, int flatDoc)
	{
		return USE_LTSVG_NAME.ltsvgLoaders[0].TheObject.L_SvgSetFlatDocument(docHandle, flatDoc);
	}

	// Token: 0x06000258 RID: 600 RVA: 0x000420A4 File Offset: 0x000414A4
	internal unsafe static int Call_L_SvgOptimizeViewDocument(void** docHandle)
	{
		return USE_LTSVG_NAME.ltsvgLoaders[0].TheObject.L_SvgOptimizeViewDocument(docHandle);
	}

	// Token: 0x06000259 RID: 601 RVA: 0x000420C4 File Offset: 0x000414C4
	internal unsafe static int Call_L_Draw_ToSvg(Engine** engine, void** docHandle, L_SvgCreateFileOptions* options)
	{
		return USE_LTSVG_NAME.ltsvgLoaders[0].TheObject.L_Draw_ToSvg(engine, docHandle, options);
	}

	// Token: 0x0600025A RID: 602 RVA: 0x000420E8 File Offset: 0x000414E8
	internal unsafe static int Call_L_Draw_DestroySvgEngine(Engine* engine)
	{
		return USE_LTSVG_NAME.ltsvgLoaders[0].TheObject.L_Draw_DestroySvgEngine(engine);
	}

	// Token: 0x0600025B RID: 603 RVA: 0x00042108 File Offset: 0x00041508
	internal unsafe static object Call_SvgCreateDocument(void* docHandle)
	{
		return USE_LTSVG_NAME.ltsvgLoaders[0].TheObject.CreateDocument(docHandle);
	}

	// Token: 0x0600025C RID: 604 RVA: 0x00042164 File Offset: 0x00041564
	internal unsafe static int LoadPdfFunctions(L_DllLoader<IPdfCodec> loader)
	{
		if (loader.IsLoaded() == 0)
		{
			$ArrayType$$$BY0PA@_W $ArrayType$$$BY0PA@_W;
			<Module>.wcscpy_s((char*)(&$ArrayType$$$BY0PA@_W), 240UL, (char*)(&<Module>.??_C@_1DM@IKJJMBPN@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAP?$AAd?$AAf?$AA?4?$AAP?$AAd?$AAf?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@));
			if (loader.Load((char*)(&$ArrayType$$$BY0PA@_W), (char*)(&<Module>.??_C@_1CG@PCEBEDOK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAP?$AAd?$AAf?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&$ArrayType$$$BY0PA@_W)) == 0)
			{
				return 0;
			}
			if (loader.AddFunction((sbyte*)(&<Module>.??_C@_0P@PGBNJDMA@L_PdfToSvgFile?$AA@)) == 0 || loader.AddFunction((sbyte*)(&<Module>.??_C@_0BD@MKFILFFG@L_PdfGetRasterType?$AA@)) == 0)
			{
				loader.Unload();
				return 0;
			}
		}
		return 1;
	}

	// Token: 0x0600025D RID: 605 RVA: 0x000421C4 File Offset: 0x000415C4
	internal unsafe static int LoadLTPDF()
	{
		<Module>.EnterCriticalSection(&<Module>.critsec);
		int num = <Module>.?A0x697662e0.LoadPdfFunctions(USE_LTPDF_NAME.ltpdfLoaders[0]);
		<Module>.LeaveCriticalSection(&<Module>.critsec);
		return (num == 0) ? -358 : 1;
	}

	// Token: 0x0600025E RID: 606 RVA: 0x000421FC File Offset: 0x000415FC
	internal unsafe static void FreeLTPDF()
	{
		<Module>.EnterCriticalSection(&<Module>.critsec);
		L_DllLoader<IPdfCodec> l_DllLoader = USE_LTPDF_NAME.ltpdfLoaders[0];
		if (l_DllLoader.IsLoaded() != 0)
		{
			l_DllLoader.Unload();
		}
		<Module>.LeaveCriticalSection(&<Module>.critsec);
	}

	// Token: 0x0600025F RID: 607 RVA: 0x00042234 File Offset: 0x00041634
	internal unsafe static int Call_L_PdfToSvgFile(char* pszFileName, sbyte* pszPassword, char* pszSvgFileName, int nPageNumber, int nResolution, _LOADSVGOPTIONS* pLoadSvgOptions)
	{
		return USE_LTPDF_NAME.ltpdfLoaders[0].TheObject.L_PdfToSvgFile(pszFileName, pszPassword, pszSvgFileName, nPageNumber, nResolution, pLoadSvgOptions);
	}

	// Token: 0x06000260 RID: 608 RVA: 0x0004225C File Offset: 0x0004165C
	internal unsafe static int Call_L_PdfGetRasterType(char* pszFileName, sbyte* pszPassword, int nFirstPage, int nLastPage, uint* puType)
	{
		return USE_LTPDF_NAME.ltpdfLoaders[0].TheObject.L_PdfGetRasterType(pszFileName, pszPassword, nFirstPage, nLastPage, puType);
	}

	// Token: 0x06000261 RID: 609 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_LOADDISPATCH>(_LOADDISPATCH* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000262 RID: 610 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_LOADINFO>(_LOADINFO* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000263 RID: 611 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_BITMAPHANDLE,struct\u0020_BITMAPHANDLE>(_BITMAPHANDLE* dest, _BITMAPHANDLE* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000264 RID: 612 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_RESIZEDATA>(_RESIZEDATA* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000265 RID: 613 RVA: 0x00032288 File Offset: 0x00031688
	internal unsafe static void L_CopyMemory<struct\u0020_LOADBITMAPMETAFILEOPTIONS,struct\u0020_LOADBITMAPMETAFILEOPTIONS>(_LOADBITMAPMETAFILEOPTIONS* dest, _LOADBITMAPMETAFILEOPTIONS* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000266 RID: 614 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_VECTORHANDLE>(_VECTORHANDLE* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000267 RID: 615 RVA: 0x00043230 File Offset: 0x00042630
	internal unsafe static int DeleteFile(char* lpFileName)
	{
		return <Module>.DeleteFileW(lpFileName);
	}

	// Token: 0x06000268 RID: 616 RVA: 0x00043244 File Offset: 0x00042644
	internal unsafe static uint GetTempFileName(char* lpPathName, char* lpPrefixString, uint uUnique, char* lpTempFileName)
	{
		return <Module>.GetTempFileNameW(lpPathName, lpPrefixString, uUnique, lpTempFileName);
	}

	// Token: 0x06000269 RID: 617 RVA: 0x0004325C File Offset: 0x0004265C
	internal static int USE_TRUE_EXPRESSION_FUNCTION()
	{
		return 1;
	}

	// Token: 0x0600026A RID: 618 RVA: 0x00043A2C File Offset: 0x00042E2C
	internal unsafe static int ManagedIsFilterFunctionOk(_FILEFILTER* flt, sbyte* fun)
	{
		return LoadersClass.Loaders[*(int*)flt].IsFunctionOk((sbyte*)fun);
	}

	// Token: 0x0600026B RID: 619 RVA: 0x00043A4C File Offset: 0x00042E4C
	internal unsafe static method ManagedGetFltFunction(int fmt, sbyte* fun)
	{
		return (LoadersClass.Loaders[fmt].IsFunctionOk((sbyte*)fun) != 0) ? 1L : 0L;
	}

	// Token: 0x0600026C RID: 620 RVA: 0x00043A70 File Offset: 0x00042E70
	internal unsafe static int ManagedFLTGETTAG(int fmt, _GETTAGDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltGetTag(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x0600026D RID: 621 RVA: 0x00043AB8 File Offset: 0x00042EB8
	internal unsafe static int ManagedFLTSETTAG(int fmt, _SETTAGDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltSetTag(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x0600026E RID: 622 RVA: 0x00043B00 File Offset: 0x00042F00
	internal unsafe static int ManagedFLTDELETETAG(int fmt, _DELETETAGDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltDeleteTag(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x0600026F RID: 623 RVA: 0x00043B48 File Offset: 0x00042F48
	internal unsafe static int ManagedFLTDELETECOMMENT(int fmt, _DELETECOMMENTDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltDeleteComment(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000270 RID: 624 RVA: 0x00043B90 File Offset: 0x00042F90
	internal unsafe static int ManagedFLTENUMTAGS(int fmt, _ENUMTAGSDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltEnumTags(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000271 RID: 625 RVA: 0x00043BD8 File Offset: 0x00042FD8
	internal unsafe static int ManagedFLTCOMMENT(int fmt, _COMMENTDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltComment(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000272 RID: 626 RVA: 0x00043C20 File Offset: 0x00043020
	internal unsafe static int ManagedFLTSIZECOMMENT(int fmt, _SIZECOMMENTDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltSizeComment(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000273 RID: 627 RVA: 0x00043C68 File Offset: 0x00043068
	internal unsafe static int ManagedFLTGETCOMMENT(int fmt, _GETCOMMENTDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltGetComment(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000274 RID: 628 RVA: 0x00043CB0 File Offset: 0x000430B0
	internal unsafe static int ManagedFLTSETCOMMENT(int fmt, _SETCOMMENTDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltSetComment(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000275 RID: 629 RVA: 0x00043CF8 File Offset: 0x000430F8
	internal unsafe static int ManagedFLTSETGEOKEY(int fmt, _SETGEOKEYDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltSetGeoKey(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000276 RID: 630 RVA: 0x00043D40 File Offset: 0x00043140
	internal unsafe static int ManagedFLTENUMGEOKEYS(int fmt, _ENUMGEOKEYSDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltEnumGeoKeys(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000277 RID: 631 RVA: 0x00043D88 File Offset: 0x00043188
	internal unsafe static int ManagedFLTGETRES(int fmt, _GETRESDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltGetRes(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000278 RID: 632 RVA: 0x00043DD0 File Offset: 0x000431D0
	internal unsafe static int ManagedFLTLOAD(int fmt, _LOADDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltLoad(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000279 RID: 633 RVA: 0x00043E18 File Offset: 0x00043218
	internal unsafe static int ManagedFLTSAVE(int fmt, _SAVEDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltSave(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x0600027A RID: 634 RVA: 0x00043E60 File Offset: 0x00043260
	internal unsafe static int ManagedFLTGETSTAMP(int fmt, _GETSTAMPDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltGetStamp(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x0600027B RID: 635 RVA: 0x00043EA8 File Offset: 0x000432A8
	internal unsafe static int ManagedFLTSETSTAMP(int fmt, _SETSTAMPDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltSetStamp(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x0600027C RID: 636 RVA: 0x00043EF0 File Offset: 0x000432F0
	internal unsafe static int ManagedFLTSTARTCOMPRESSBUFFER(int fmt, _STARTCOMPRESSBUFFERDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltStartCompressBuffer(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x0600027D RID: 637 RVA: 0x00043F38 File Offset: 0x00043338
	internal unsafe static int ManagedFLTCOMPRESSBUFFER(int fmt, _COMPRESSBUFFERDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltCompressBuffer(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x0600027E RID: 638 RVA: 0x00043F80 File Offset: 0x00043380
	internal unsafe static int ManagedFLTENDCOMPRESSBUFFER(int fmt, _ENDCOMPRESSBUFFERDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltEndCompressBuffer(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x0600027F RID: 639 RVA: 0x00043FC8 File Offset: 0x000433C8
	internal unsafe static int ManagedFLTENUMDIMENSIONS(int fmt, _ENUMDIMENSIONSDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltEnumDimensions(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000280 RID: 640 RVA: 0x00044010 File Offset: 0x00043410
	internal unsafe static int ManagedFLTSETDIMENSION(int fmt, _SETDIMENSIONDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltSetDimension(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000281 RID: 641 RVA: 0x00044058 File Offset: 0x00043458
	internal unsafe static int ManagedFLTGETDIMENSION(int fmt, _GETDIMENSIONDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltGetDimension(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000282 RID: 642 RVA: 0x000440A0 File Offset: 0x000434A0
	internal unsafe static int ManagedFLTGETTRANSFORMS(int fmt, _GETTRANSFORMSDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltGetTransforms(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000283 RID: 643 RVA: 0x000440E8 File Offset: 0x000434E8
	internal unsafe static int ManagedFLTSETTRANSFORMS(int fmt, _SETTRANSFORMSDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltSetTransforms(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000284 RID: 644 RVA: 0x00044130 File Offset: 0x00043530
	internal unsafe static int ManagedFLTSTARTSAVEDATA(int fmt, _SAVEDATADISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltStartSaveData(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000285 RID: 645 RVA: 0x00044178 File Offset: 0x00043578
	internal unsafe static int ManagedFLTSAVEDATA(int fmt, _SAVEDATADISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltSaveData(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000286 RID: 646 RVA: 0x000441C0 File Offset: 0x000435C0
	internal unsafe static int ManagedFLTSTOPSAVEDATA(int fmt, _SAVEDATADISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltStopSaveData(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000287 RID: 647 RVA: 0x00044208 File Offset: 0x00043608
	internal unsafe static int ManagedFLTDELETEPAGE(int fmt, _DELETEPAGEDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltDeletePage(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000288 RID: 648 RVA: 0x00044250 File Offset: 0x00043650
	internal unsafe static int ManagedFLTTRANSFORM(int fmt, _TRANSFORMDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltTransform(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000289 RID: 649 RVA: 0x00044298 File Offset: 0x00043698
	internal unsafe static int ManagedFLTGETEXTENSION(int fmt, _GETEXTENSIONDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltGetExtension(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x0600028A RID: 650 RVA: 0x000442E0 File Offset: 0x000436E0
	internal unsafe static int ManagedFLTGETMARKERS(int fmt, _GETMARKERSDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltGetMarkers(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x0600028B RID: 651 RVA: 0x00044328 File Offset: 0x00043728
	internal unsafe static int ManagedFLTCOMPACT(int fmt, _COMPACTDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltCompact(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x0600028C RID: 652 RVA: 0x00044370 File Offset: 0x00043770
	internal unsafe static int ManagedFLTLOADCMYKARRAY(int fmt, _LOADCMYKARRAYDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltLoadCMYKArray(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x0600028D RID: 653 RVA: 0x000443B8 File Offset: 0x000437B8
	internal unsafe static int ManagedFLTSAVECMYKARRAY(int fmt, _SAVECMYKARRAYDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltSaveCMYKArray(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x0600028E RID: 654 RVA: 0x00044400 File Offset: 0x00043800
	internal unsafe static int ManagedFLTINFO(int fmt, _INFODISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltInfo(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x0600028F RID: 655 RVA: 0x00044448 File Offset: 0x00043848
	internal unsafe static int ManagedFLTFREEDATA(int fmt, void* data, DATATYPE dataType)
	{
		int result;
		if (data != null)
		{
			_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
			if (<Module>.UseFilter(ptr) != null)
			{
				L_DllLoader<ICodec> l_DllLoader = LoadersClass.Loaders[fmt];
				int num;
				if (l_DllLoader.IsFunctionOk((sbyte*)(&<Module>.??_C@_0M@CFJEDECL@fltFreeData?$AA@)) != 0)
				{
					IntPtr data2 = new IntPtr(data);
					num = l_DllLoader.TheObject.fltFreeData(data2, (int)dataType);
				}
				else
				{
					num = LtSystemExports.L_GlobalFree(data, 229, (char*)(&<Module>.??_C@_1FC@GHHGJOBM@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAf?$AAi?$AAl?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAa?$AAn?$AAa?$AAg?$AAe?$AAd?$AAF?$AAi@));
				}
				result = <Module>.UnuseFilter(num, ptr);
			}
			else
			{
				result = 1;
			}
		}
		else
		{
			result = 1;
		}
		return result;
	}

	// Token: 0x06000290 RID: 656 RVA: 0x000444BC File Offset: 0x000438BC
	internal unsafe static int ManagedFLTREADFILEMETADATAITEMS(int fmt, _READFILEMETADATAITEMSDISPATCH* dis)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (<Module>.UseFilter(ptr) != null)
		{
			IntPtr dispatch = new IntPtr((void*)dis);
			result = <Module>.UnuseFilter(LoadersClass.Loaders[fmt].TheObject.fltReadFileMetaDataItems(dispatch), ptr);
		}
		else
		{
			result = -16;
		}
		return result;
	}

	// Token: 0x06000291 RID: 657 RVA: 0x000449F0 File Offset: 0x00043DF0
	internal unsafe static void LoadFileFilter(_FILEFILTER* pFilter)
	{
		if (*(int*)(pFilter + 4L / (long)sizeof(_FILEFILTER)) != 0 && *(int*)(pFilter + 8L / (long)sizeof(_FILEFILTER)) == 0)
		{
			$ArrayType$$$BY0CAA@_W $ArrayType$$$BY0CAA@_W;
			<Module>.?A0x12961aa3.GetFilterName((char*)(&$ArrayType$$$BY0CAA@_W), 512U, pFilter);
			uint errorMode = <Module>.SetErrorMode(32769U);
			L_DllLoader<ICodec> l_DllLoader = LoadersClass.Loaders[*(int*)pFilter];
			_FILEFILTER* ptr = pFilter + 36L / (long)sizeof(_FILEFILTER);
			ulong num = 240UL;
			_FILEFILTER* ptr2 = ptr;
			$ArrayType$$$BY0PA@_W $ArrayType$$$BY0PA@_W;
			<Module>.swprintf_s((char*)(&$ArrayType$$$BY0PA@_W), num, (char*)(&<Module>.??_C@_1DI@PMBHPPIB@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AA?$CF?$AAs?$AA?4?$AA?$CF?$AAs?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@), ptr2, (ushort*)ptr2);
			bool flag = l_DllLoader.LoadWithPath((char*)(&$ArrayType$$$BY0CAA@_W), (char*)(&$ArrayType$$$BY0CAA@_W), (char*)(&$ArrayType$$$BY0PA@_W)) != 0;
			<Module>.SetErrorMode(errorMode);
			if (!flag)
			{
				*(int*)(pFilter + 4L / (long)sizeof(_FILEFILTER)) = 0;
			}
		}
	}

	// Token: 0x06000292 RID: 658 RVA: 0x000047E4 File Offset: 0x00003BE4
	internal unsafe static void UnloadFileFilter(_FILEFILTER* A_0)
	{
	}

	// Token: 0x06000293 RID: 659 RVA: 0x00044A6C File Offset: 0x00043E6C
	internal unsafe static int IsFilterMissing(int fmt)
	{
		_FILEFILTER* ptr = (long)fmt * 44L + ref <Module>.?A0x12961aa3.FileMaster / sizeof(_FILEFILTER);
		int result;
		if (*(int*)(ptr + 4L / (long)sizeof(_FILEFILTER)) != 0 && *(int*)(ptr + 8L / (long)sizeof(_FILEFILTER)) == 0)
		{
			result = 0;
		}
		else
		{
			result = 1;
		}
		return result;
	}

	// Token: 0x06000294 RID: 660 RVA: 0x00044AA4 File Offset: 0x00043EA4
	internal unsafe static int ManagedUseFilter(_FILEFILTER* pFilter)
	{
		<Module>.EnterCriticalSection(&<Module>.critsec);
		L_DllLoader<ICodec> l_DllLoader = LoadersClass.Loaders[*(int*)pFilter];
		if (l_DllLoader.IsLoaded() == 0)
		{
			if (<Module>.?A0x12961aa3.uCacheMaxCount != 0U)
			{
				<Module>.?A0x12961aa3.LoadFileFilter(pFilter);
				l_DllLoader = LoadersClass.Loaders[*(int*)pFilter];
				if (l_DllLoader.IsLoaded() != 0)
				{
					<Module>.?A0x12961aa3.uCacheCount += 1U;
					*(int*)(pFilter + 16L / (long)sizeof(_FILEFILTER)) = *(int*)(pFilter + 16L / (long)sizeof(_FILEFILTER)) + 1;
					if (*(int*)(pFilter + 12L / (long)sizeof(_FILEFILTER)) != 0)
					{
						<Module>.LeaveCriticalSection(&<Module>.critsec);
						return 1;
					}
					<Module>.AddToTopLRU(pFilter);
					pFilter = <Module>.?A0x12961aa3.pPriorLast;
					if (<Module>.?A0x12961aa3.pPriorLast != null)
					{
						while (<Module>.?A0x12961aa3.uCacheCount > <Module>.?A0x12961aa3.uCacheMaxCount)
						{
							if (*(int*)(pFilter + 16L / (long)sizeof(_FILEFILTER)) == 0)
							{
								<Module>.RemoveFromLRU(pFilter);
								<Module>.?A0x12961aa3.uCacheCount += uint.MaxValue;
							}
							pFilter = *(long*)(pFilter + 20L / (long)sizeof(_FILEFILTER));
							if (pFilter == null)
							{
								break;
							}
						}
					}
					<Module>.LeaveCriticalSection(&<Module>.critsec);
					return 1;
				}
			}
			<Module>.LeaveCriticalSection(&<Module>.critsec);
			return 0;
		}
		L_DllLoader<ICodec>[] loaders = LoadersClass.Loaders;
		*(int*)(pFilter + 16L / (long)sizeof(_FILEFILTER)) = *(int*)(pFilter + 16L / (long)sizeof(_FILEFILTER)) + 1;
		if (pFilter != <Module>.?A0x12961aa3.pPriorFirst && *(int*)(pFilter + 12L / (long)sizeof(_FILEFILTER)) == 0)
		{
			<Module>.MoveToTopLRU(pFilter);
			<Module>.LeaveCriticalSection(&<Module>.critsec);
			return 1;
		}
		<Module>.LeaveCriticalSection(&<Module>.critsec);
		return 1;
	}

	// Token: 0x06000295 RID: 661 RVA: 0x00044BDC File Offset: 0x00043FDC
	internal unsafe static int ManagedUnuseFilter(int nRet, _FILEFILTER* pFilter)
	{
		<Module>.EnterCriticalSection(&<Module>.critsec);
		L_DllLoader<ICodec> l_DllLoader = LoadersClass.Loaders[*(int*)pFilter];
		try
		{
			if (l_DllLoader.IsLoaded() != 0)
			{
				*(int*)(pFilter + 16L / (long)sizeof(_FILEFILTER)) = *(int*)(pFilter + 16L / (long)sizeof(_FILEFILTER)) + -1;
			}
		}
		finally
		{
			<Module>.LeaveCriticalSection(&<Module>.critsec);
		}
		return nRet;
	}

	// Token: 0x06000296 RID: 662 RVA: 0x00044E50 File Offset: 0x00044250
	internal unsafe static int IgnoreFilters(_FILEFILTER* pFileMaster)
	{
		int num = 1;
		char* ptr = (char*)(&<Module>.?A0x12961aa3.aIgnoreFilters);
		for (;;)
		{
			char* ptr2 = ptr;
			if (*(short*)ptr != 0)
			{
				do
				{
					ptr2 += 2L / 2L;
				}
				while (*(short*)ptr2 != 0);
			}
			ulong num2 = (ulong)(ptr2 - ptr >> 1);
			if (num2 < 3UL)
			{
				break;
			}
			char c = ptr[6L / 2L];
			ptr[6L / 2L] = '\0';
			if (<Module>.wcsstr((char*)(&<Module>.?A0x12961aa3.aPreloadFilters), (char*)ptr) == null)
			{
				int num3 = <Module>.?A0x12961aa3.GetFilter(ptr);
				if (num3 != -1)
				{
					_FILEFILTER* ptr3 = (long)num3 * 44L + pFileMaster / sizeof(_FILEFILTER);
					if (LoadersClass.Loaders[*(int*)ptr3].IsLoaded() != 0)
					{
						num = ((*(int*)(ptr3 + 16L / (long)sizeof(_FILEFILTER)) != 0) ? 0 : num);
					}
					*(int*)(ptr3 + 8L / (long)sizeof(_FILEFILTER)) = 1;
				}
			}
			ptr[6L / 2L] = c;
			ptr = ((num2 < 4UL) ? num2 : 4UL) * 2UL + ptr / 2;
		}
		return num;
	}

	// Token: 0x06000297 RID: 663 RVA: 0x00044F00 File Offset: 0x00044300
	internal unsafe static int LoadFixedFilters(_FILEFILTER* pFileMaster)
	{
		uint num = 0U;
		char* ptr = (char*)(&<Module>.?A0x12961aa3.aPreloadFilters);
		if (0U < <Module>.?A0x12961aa3.uFixedCount)
		{
			do
			{
				char* ptr2 = ptr;
				if (*(short*)ptr != 0)
				{
					do
					{
						ptr2 += 2L / 2L;
					}
					while (*(short*)ptr2 != 0);
				}
				ulong num2 = (ulong)(ptr2 - ptr >> 1);
				if (num2 < 3UL)
				{
					break;
				}
				char c = ptr[6L / 2L];
				ptr[6L / 2L] = '\0';
				int num3 = <Module>.?A0x12961aa3.GetFilter(ptr);
				if (num3 != -1)
				{
					_FILEFILTER* ptr3 = (long)num3 * 44L + pFileMaster / sizeof(_FILEFILTER);
					<Module>.?A0x12961aa3.LoadFileFilter(ptr3);
					if (LoadersClass.Loaders[*(int*)ptr3].IsLoaded() != 0)
					{
						*(int*)(ptr3 + 12L / (long)sizeof(_FILEFILTER)) = 1;
						num += 1U;
					}
				}
				ptr[6L / 2L] = c;
				ptr = ((num2 < 4UL) ? num2 : 4UL) * 2UL + ptr / 2;
			}
			while (num < <Module>.?A0x12961aa3.uFixedCount);
		}
		return 1;
	}

	// Token: 0x06000298 RID: 664 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_FILEFILTER>(_FILEFILTER* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000299 RID: 665 RVA: 0x00045A68 File Offset: 0x00044E68
	internal unsafe static int _wcsupr_s<264>($ArrayType$$$BY0BAI@_W* _String)
	{
		return <Module>._wcsupr_s(_String, 264UL);
	}

	// Token: 0x0600029A RID: 666 RVA: 0x00045A84 File Offset: 0x00044E84
	internal unsafe static int wcscpy_s<8>($ArrayType$$$BY07_W* _Dest, char* _Source)
	{
		return <Module>.wcscpy_s(_Dest, 8UL, _Source);
	}

	// Token: 0x0600029B RID: 667 RVA: 0x00046764 File Offset: 0x00045B64
	internal unsafe static void L_MoveMemory<unsigned\u0020char,unsigned\u0020char>(byte* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryMove((void*)dest, (void*)src, count);
	}

	// Token: 0x0600029C RID: 668 RVA: 0x00047C94 File Offset: 0x00047094
	internal unsafe static int GetEmfHandleFromRtf(char* pRtfFileName, int nPageNumber, _FILERTFOPTIONS* pRtfOptions, _RASTERIZEDOCOPTIONS* pRasterizeDocOptions, HENHMETAFILE__** hEmfHandle)
	{
		L_DllLoader<IRtfCodec> l_DllLoader = new L_DllLoader<IRtfCodec>();
		if (l_DllLoader.Load((char*)(&<Module>.??_C@_1DE@OLGGHLDK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAR?$AAt?$AAf?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DE@OLGGHLDK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAR?$AAt?$AAf?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DM@DELKALC@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAR?$AAt?$AAf?$AA?4?$AAR?$AAt?$AAf?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@)) == 0)
		{
			return -1537;
		}
		if (l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BG@GBKNNCCL@L_GetEmfHandleFromRtf?$AA@)) == 0)
		{
			return -1537;
		}
		return l_DllLoader.TheObject.L_GetEmfHandleFromRtf((void*)pRtfFileName, nPageNumber, (void*)pRtfOptions, (void*)pRasterizeDocOptions, (void**)hEmfHandle);
	}

	// Token: 0x0600029D RID: 669 RVA: 0x00047D08 File Offset: 0x00047108
	internal unsafe static int GetEmfHandleFromHtm(char* pFileName, int nPageNumber, _RASTERIZEDOCOPTIONS* pRasterizeDocOptions, HENHMETAFILE__** hEmfHandle)
	{
		L_DllLoader<IHtmCodec> l_DllLoader = new L_DllLoader<IHtmCodec>();
		if (l_DllLoader.Load((char*)(&<Module>.??_C@_1DE@JIHINJEA@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAH?$AAt?$AAm?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DE@JIHINJEA@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAH?$AAt?$AAm?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DM@BKFPLECD@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAH?$AAt?$AAm?$AA?4?$AAH?$AAt?$AAm?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@)) == 0)
		{
			return -1595;
		}
		if (l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BG@LNPNLMBL@L_GetEmfHandleFromHtm?$AA@)) == 0)
		{
			return -1595;
		}
		return l_DllLoader.TheObject.L_GetEmfHandleFromHtm((void*)pFileName, nPageNumber, (void*)pRasterizeDocOptions, (void**)hEmfHandle);
	}

	// Token: 0x0600029E RID: 670 RVA: 0x00047D5C File Offset: 0x0004715C
	internal unsafe static int GetEmfHandleFromTxt(char* pTXTFileName, int nPageNumber, _FILETXTOPTIONS* pTXTOptions, _RASTERIZEDOCOPTIONS* pRasterizeDocOptions, HENHMETAFILE__** hEmfHandle)
	{
		L_DllLoader<ITxtCodec> l_DllLoader = new L_DllLoader<ITxtCodec>();
		if (l_DllLoader.Load((char*)(&<Module>.??_C@_1DE@MFOEOMLG@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAT?$AAx?$AAt?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DE@MFOEOMLG@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAT?$AAx?$AAt?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DM@COLLMLKP@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAT?$AAx?$AAt?$AA?4?$AAT?$AAx?$AAt?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@)) == 0)
		{
			return -16;
		}
		if (l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BG@DFCIAEEA@L_GetEmfHandleFromTxt?$AA@)) == 0)
		{
			return -16;
		}
		return l_DllLoader.TheObject.L_GetEmfHandleFromTxt((void*)pTXTFileName, nPageNumber, (void*)pTXTOptions, (void*)pRasterizeDocOptions, (void**)hEmfHandle);
	}

	// Token: 0x0600029F RID: 671 RVA: 0x00047DD8 File Offset: 0x000471D8
	internal unsafe static int GetRasterPdfInfo(char* pszPdfFileName, int nPageNumber, _RASTERPDFINFO* pRasterPdfInfo)
	{
		L_DllLoader<IPdfCodec> l_DllLoader = new L_DllLoader<IPdfCodec>();
		if (l_DllLoader.Load((char*)(&<Module>.??_C@_1CG@PCEBEDOK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAP?$AAd?$AAf?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1CG@PCEBEDOK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAP?$AAd?$AAf?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DM@IKJJMBPN@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAP?$AAd?$AAf?$AA?4?$AAP?$AAd?$AAf?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@)) == 0)
		{
			return -358;
		}
		if (l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BD@GNGIODFC@L_GetRasterPdfInfo?$AA@)) == 0)
		{
			return -358;
		}
		IntPtr pRasterPdfInfo2 = new IntPtr((void*)pRasterPdfInfo);
		IntPtr pszPdfFileName2 = new IntPtr((void*)pszPdfFileName);
		return l_DllLoader.TheObject.L_GetRasterPdfInfo(pszPdfFileName2, nPageNumber, pRasterPdfInfo2);
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x00049374 File Offset: 0x00048774
	internal static int GetToolkitLevel()
	{
		return (RasterSupport.KernelType != RasterKernelType.Evaluation) ? 1 : 3;
	}

	// Token: 0x060002A1 RID: 673 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020tagRGBQUAD\u0020[256]>($ArrayType$$$BY0BAA@UtagRGBQUAD@@* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x00035E64 File Offset: 0x00035264
	internal unsafe static void L_SetMemory<struct\u0020_SAVEDATADISPATCH>(_SAVEDATADISPATCH* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x0002F57C File Offset: 0x0002E97C
	internal unsafe static int L_CompareMemory<struct\u0020tagRGBQUAD,struct\u0020tagRGBQUAD>(tagRGBQUAD* dest, tagRGBQUAD* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare((void*)dest, (void*)src, count);
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x0004E464 File Offset: 0x0004D864
	internal unsafe static int ExtractXMPMetadata(char* pszSrc, char* pszDst)
	{
		L_DllLoader<IXmpDecoderEncoder> l_DllLoader = new L_DllLoader<IXmpDecoderEncoder>();
		if (l_DllLoader.Load((char*)(&<Module>.??_C@_1DE@FMMPPJCP@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAX?$AAm?$AAp?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DE@FMMPPJCP@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAX?$AAm?$AAp?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DM@DMEHCBB@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAX?$AAm?$AAp?$AA?4?$AAX?$AAm?$AAp?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@)) == 0)
		{
			return -1776;
		}
		if (l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BF@HFJFEADK@L_ExtractXMPMetadata?$AA@)) == 0)
		{
			return -1776;
		}
		return l_DllLoader.TheObject.L_ExtractXMPMetadata(pszSrc, pszDst);
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x0004E4B4 File Offset: 0x0004D8B4
	internal unsafe static int SaveXMPMetadata(char* pszXmlSrc, char* pszDst)
	{
		L_DllLoader<IXmpDecoderEncoder> l_DllLoader = new L_DllLoader<IXmpDecoderEncoder>();
		if (l_DllLoader.Load((char*)(&<Module>.??_C@_1DE@FMMPPJCP@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAX?$AAm?$AAp?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DE@FMMPPJCP@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAX?$AAm?$AAp?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@), (char*)(&<Module>.??_C@_1DM@DMEHCBB@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAX?$AAm?$AAp?$AA?4?$AAX?$AAm?$AAp?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@)) == 0)
		{
			return -1776;
		}
		if (l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BC@JLPAMCDM@L_SaveXMPMetadata?$AA@)) == 0)
		{
			return -1776;
		}
		return l_DllLoader.TheObject.L_SaveXMPMetadata(pszXmlSrc, pszDst);
	}

	// Token: 0x060002A6 RID: 678 RVA: 0x0004ED40 File Offset: 0x0004E140
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* _getFiberPtrId();

	// Token: 0x060002A7 RID: 679 RVA: 0x0004EBA0 File Offset: 0x0004DFA0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _amsg_exit(int);

	// Token: 0x060002A8 RID: 680 RVA: 0x0004EBB4 File Offset: 0x0004DFB4
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void __security_init_cookie();

	// Token: 0x060002A9 RID: 681 RVA: 0x0004FBD0 File Offset: 0x0004EFD0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void Sleep(uint);

	// Token: 0x060002AA RID: 682 RVA: 0x0004FDE6 File Offset: 0x0004F1E6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowModuleLoadException(string, Exception);

	// Token: 0x060002AB RID: 683 RVA: 0x0004FDD4 File Offset: 0x0004F1D4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowModuleLoadException(string);

	// Token: 0x060002AC RID: 684 RVA: 0x0004FDE0 File Offset: 0x0004F1E0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.DoDllLanguageSupportValidation();

	// Token: 0x060002AD RID: 685 RVA: 0x0004FDCE File Offset: 0x0004F1CE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowNestedModuleLoadException(Exception, Exception);

	// Token: 0x060002AE RID: 686 RVA: 0x0004FDDA File Offset: 0x0004F1DA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.RegisterModuleUninitializer(EventHandler);

	// Token: 0x060002AF RID: 687 RVA: 0x0004FDC8 File Offset: 0x0004F1C8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void <CrtImplementationDetails>.DoCallBackInDefaultDomain(method, void*);

	// Token: 0x060002B0 RID: 688 RVA: 0x0004FDB0 File Offset: 0x0004F1B0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _cexit();

	// Token: 0x060002B1 RID: 689 RVA: 0x0004EAB0 File Offset: 0x0004DEB0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _encode_pointer(void*);

	// Token: 0x060002B2 RID: 690 RVA: 0x0004EB9A File Offset: 0x0004DF9A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _decode_pointer(void*);

	// Token: 0x060002B3 RID: 691 RVA: 0x0004EB94 File Offset: 0x0004DF94
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _encoded_null();

	// Token: 0x060002B4 RID: 692 RVA: 0x0004FDB6 File Offset: 0x0004F1B6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int __FrameUnwindFilter(_EXCEPTION_POINTERS*);

	// Token: 0x060002B5 RID: 693 RVA: 0x0004FCF2 File Offset: 0x0004F0F2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void delete[](void*);

	// Token: 0x060002B6 RID: 694 RVA: 0x0004FCEC File Offset: 0x0004F0EC
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* new[](ulong, nothrow_t*);

	// Token: 0x060002B7 RID: 695 RVA: 0x0004FCE4 File Offset: 0x0004F0E4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int wcsncpy_s(char*, ulong, char*, ulong);

	// Token: 0x060002B8 RID: 696 RVA: 0x0004FD3E File Offset: 0x0004F13E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void delete(void*);

	// Token: 0x060002B9 RID: 697 RVA: 0x0004FD38 File Offset: 0x0004F138
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void delete(void*, nothrow_t*);

	// Token: 0x060002BA RID: 698 RVA: 0x0004FD18 File Offset: 0x0004F118
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* @new(ulong, nothrow_t*);

	// Token: 0x060002BB RID: 699 RVA: 0x0004FD10 File Offset: 0x0004F110
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void __CxxUnregisterExceptionObject(void*, int);

	// Token: 0x060002BC RID: 700 RVA: 0x0004FD0A File Offset: 0x0004F10A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int __CxxQueryExceptionSize();

	// Token: 0x060002BD RID: 701 RVA: 0x0004FD04 File Offset: 0x0004F104
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int __CxxDetectRethrow(void*);

	// Token: 0x060002BE RID: 702 RVA: 0x0004FCFE File Offset: 0x0004F0FE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int __CxxRegisterExceptionObject(void*, void*);

	// Token: 0x060002BF RID: 703 RVA: 0x0004FCF8 File Offset: 0x0004F0F8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int __CxxExceptionFilter(void*, void*, int, void*);

	// Token: 0x060002C0 RID: 704 RVA: 0x00027DB0 File Offset: 0x000271B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DecodeABIC(byte*, long, byte**, int, int, int, int);

	// Token: 0x060002C1 RID: 705 RVA: 0x00027DE0 File Offset: 0x000271E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_EncodeABIC(byte*, int, int, int, byte**, long*, int);

	// Token: 0x060002C2 RID: 706 RVA: 0x00027F90 File Offset: 0x00027390
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_TagsSupported(int);

	// Token: 0x060002C3 RID: 707 RVA: 0x000280A0 File Offset: 0x000274A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_GeoKeysSupported(int);

	// Token: 0x060002C4 RID: 708 RVA: 0x000281B0 File Offset: 0x000275B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_CommentsSupported(int);

	// Token: 0x060002C5 RID: 709 RVA: 0x00028390 File Offset: 0x00027790
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_MarkersSupported(int);

	// Token: 0x060002C6 RID: 710 RVA: 0x00028470 File Offset: 0x00027870
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_FileMetaDataItemsSupported(int);

	// Token: 0x060002C7 RID: 711 RVA: 0x000286D0 File Offset: 0x00027AD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetComment(uint, byte*, uint);

	// Token: 0x060002C8 RID: 712 RVA: 0x000287C0 File Offset: 0x00027BC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetTag(ushort, ushort*, uint*, void*);

	// Token: 0x060002C9 RID: 713 RVA: 0x00028950 File Offset: 0x00027D50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetComment(uint, byte*, uint);

	// Token: 0x060002CA RID: 714 RVA: 0x00028CA0 File Offset: 0x000280A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetTag(ushort, ushort, uint, void*);

	// Token: 0x060002CB RID: 715 RVA: 0x000291D0 File Offset: 0x000285D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReadFileTag(char*, ushort, ushort*, uint*, void*, _LOADFILEOPTION*);

	// Token: 0x060002CC RID: 716 RVA: 0x00029340 File Offset: 0x00028740
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WriteFileTag(char*, _SAVEFILEOPTION*);

	// Token: 0x060002CD RID: 717 RVA: 0x00029650 File Offset: 0x00028A50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_EnumFileTags(char*, uint, method, void*, _LOADFILEOPTION*);

	// Token: 0x060002CE RID: 718 RVA: 0x00029710 File Offset: 0x00028B10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WriteFileComment(char*, _SAVEFILEOPTION*);

	// Token: 0x060002CF RID: 719 RVA: 0x00029AD0 File Offset: 0x00028ED0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DeleteComment(char*, uint, uint, _SAVEFILEOPTION*);

	// Token: 0x060002D0 RID: 720 RVA: 0x0002A1F0 File Offset: 0x000295F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReadFileComment(char*, uint, byte*, uint, _LOADFILEOPTION*);

	// Token: 0x060002D1 RID: 721 RVA: 0x0002A360 File Offset: 0x00029760
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetFileCommentSize(char*, uint, uint*, _LOADFILEOPTION*);

	// Token: 0x060002D2 RID: 722 RVA: 0x0002A550 File Offset: 0x00029950
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReadFileCommentExt(char*, uint, _FILECOMMENTS*, byte*, uint*, _LOADFILEOPTION*);

	// Token: 0x060002D3 RID: 723 RVA: 0x0002A7C0 File Offset: 0x00029BC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WriteFileCommentExt(char*, uint, _FILECOMMENTS*, _SAVEFILEOPTION*);

	// Token: 0x060002D4 RID: 724 RVA: 0x0002ABF0 File Offset: 0x00029FF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WriteFileMetaData(char*, uint, _SAVEFILEOPTION*);

	// Token: 0x060002D5 RID: 725 RVA: 0x0002AEB0 File Offset: 0x0002A2B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetGeoKey(ushort, uint, uint, void*);

	// Token: 0x060002D6 RID: 726 RVA: 0x0002B130 File Offset: 0x0002A530
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetGeoKey(ushort, uint*, uint*, void*);

	// Token: 0x060002D7 RID: 727 RVA: 0x0002B2D0 File Offset: 0x0002A6D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WriteFileGeoKey(char*, _SAVEFILEOPTION*);

	// Token: 0x060002D8 RID: 728 RVA: 0x0002B410 File Offset: 0x0002A810
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_EnumFileGeoKeys(char*, uint, method, void*, _LOADFILEOPTION*);

	// Token: 0x060002D9 RID: 729 RVA: 0x0002B580 File Offset: 0x0002A980
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReadFileGeoKey(char*, ushort, uint*, uint*, void*, _LOADFILEOPTION*);

	// Token: 0x060002DA RID: 730 RVA: 0x0002B6E0 File Offset: 0x0002AAE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReadFileTags(char*, uint, uint*, _LEADFILETAG**, ulong*, byte**, _LOADFILEOPTION*);

	// Token: 0x060002DB RID: 731 RVA: 0x0002BE70 File Offset: 0x0002B270
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReadFileGeoKeys(char*, uint, uint*, _LEADFILETAG**, ulong*, byte**, _LOADFILEOPTION*);

	// Token: 0x060002DC RID: 732 RVA: 0x0002BFB0 File Offset: 0x0002B3B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FreeFileTags(uint, _LEADFILETAG*, ulong, byte*);

	// Token: 0x060002DD RID: 733 RVA: 0x0002C010 File Offset: 0x0002B410
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReadFileComments(char*, uint, uint*, _LEADFILECOMMENT**, ulong*, byte**, _LOADFILEOPTION*);

	// Token: 0x060002DE RID: 734 RVA: 0x0002C530 File Offset: 0x0002B930
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FreeFileComments(uint, _LEADFILECOMMENT*, ulong, byte*);

	// Token: 0x060002DF RID: 735 RVA: 0x0002C5F0 File Offset: 0x0002B9F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_FreeFileMetaDataItems(_L_FILEMETADATAITEMS*);

	// Token: 0x060002E0 RID: 736 RVA: 0x0002CCE0 File Offset: 0x0002C0E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReadFileMetaDataItems(char*, _L_FILEMETADATAITEMS*, _LOADFILEOPTION*);

	// Token: 0x060002E1 RID: 737 RVA: 0x0004FBF4 File Offset: 0x0004EFF4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int MultiByteToWideChar(uint, uint, sbyte*, int, char*, int);

	// Token: 0x060002E2 RID: 738 RVA: 0x0004FD44 File Offset: 0x0004F144
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int wcscpy_s(char*, ulong, char*);

	// Token: 0x060002E3 RID: 739 RVA: 0x0002CE60 File Offset: 0x0002C260
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StartCompressBuffer(_BITMAPHANDLE*, method, ulong, ulong, byte*, int, int, void*, _SAVEFILEOPTION*);

	// Token: 0x060002E4 RID: 740 RVA: 0x0002D050 File Offset: 0x0002C450
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CompressBuffer(byte*);

	// Token: 0x060002E5 RID: 741 RVA: 0x0002D130 File Offset: 0x0002C530
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_EndCompressBuffer();

	// Token: 0x060002E6 RID: 742 RVA: 0x0002D200 File Offset: 0x0002C600
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FileConvert(char*, char*, int, int, int, int, int, _LOADFILEOPTION*, _SAVEFILEOPTION*, _FILEINFO*);

	// Token: 0x060002E7 RID: 743 RVA: 0x0002D3B0 File Offset: 0x0002C7B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StartDecompressBuffer(void**, _STARTDECOMPRESSDATA*);

	// Token: 0x060002E8 RID: 744 RVA: 0x0002D7C0 File Offset: 0x0002CBC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StopDecompressBuffer(void*);

	// Token: 0x060002E9 RID: 745 RVA: 0x0002DAE0 File Offset: 0x0002CEE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DecompressBuffer(void*, _DECOMPRESSDATA*);

	// Token: 0x060002EA RID: 746 RVA: 0x0004FC00 File Offset: 0x0004F000
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GlobalUnlock(void*);

	// Token: 0x060002EB RID: 747 RVA: 0x0004FBFA File Offset: 0x0004EFFA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GlobalLock(void*);

	// Token: 0x060002EC RID: 748 RVA: 0x0002DCB0 File Offset: 0x0002D0B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DeletePage(char*, int, uint, _SAVEFILEOPTION*);

	// Token: 0x060002ED RID: 749 RVA: 0x0002E200 File Offset: 0x0002D600
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReadLoadResolutions(char*, _DIMENSION*, int*, _LOADFILEOPTION*);

	// Token: 0x060002EE RID: 750 RVA: 0x0002E470 File Offset: 0x0002D870
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntSetLoadResolution(int, uint, uint, _THREADLOADSETTINGS*);

	// Token: 0x060002EF RID: 751 RVA: 0x0002E680 File Offset: 0x0002DA80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IntGetLoadResolution(int, uint*, uint*, _THREADLOADSETTINGS*);

	// Token: 0x060002F0 RID: 752 RVA: 0x0002E870 File Offset: 0x0002DC70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_SetLoadResolution(int, uint, uint);

	// Token: 0x060002F1 RID: 753 RVA: 0x0002E940 File Offset: 0x0002DD40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetLoadResolution(int, uint*, uint*, _LOADFILEOPTION*);

	// Token: 0x060002F2 RID: 754 RVA: 0x0002EC40 File Offset: 0x0002E040
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetSaveResolution(uint, _DIMENSION*);

	// Token: 0x060002F3 RID: 755 RVA: 0x0002ED90 File Offset: 0x0002E190
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetSaveResolution(uint*, _DIMENSION*);

	// Token: 0x060002F4 RID: 756 RVA: 0x0002EEA0 File Offset: 0x0002E2A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReadFileExtensions(char*, _EXTENSIONLIST**, _LOADFILEOPTION*);

	// Token: 0x060002F5 RID: 757 RVA: 0x0002EFD0 File Offset: 0x0002E3D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FreeExtensions(_EXTENSIONLIST*);

	// Token: 0x060002F6 RID: 758 RVA: 0x0002F270 File Offset: 0x0002E670
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadExtensionStamp(_EXTENSIONLIST*, _BITMAPHANDLE*, uint);

	// Token: 0x060002F7 RID: 759 RVA: 0x0002F4C0 File Offset: 0x0002E8C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetExtensionAudio(_EXTENSIONLIST*, int, byte**, ulong*);

	// Token: 0x060002F8 RID: 760 RVA: 0x0004FD4A File Offset: 0x0004F14A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern char* wcsstr(char*, char*);

	// Token: 0x060002F9 RID: 761 RVA: 0x0002F640 File Offset: 0x0002EA40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetDefaultLoadFileOption(_LOADFILEOPTION*, uint);

	// Token: 0x060002FA RID: 762 RVA: 0x0002F6B0 File Offset: 0x0002EAB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetDefaultSaveFileOption(_SAVEFILEOPTION*, uint);

	// Token: 0x060002FB RID: 763 RVA: 0x0002F780 File Offset: 0x0002EB80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetRasterizeDocOptions(_RASTERIZEDOCOPTIONS*, uint);

	// Token: 0x060002FC RID: 764 RVA: 0x0002F880 File Offset: 0x0002EC80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetRasterizeDocOptions(_RASTERIZEDOCOPTIONS*);

	// Token: 0x060002FD RID: 765 RVA: 0x0002F9F0 File Offset: 0x0002EDF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetXPSOptions(_FILEXPSOPTIONS*, uint);

	// Token: 0x060002FE RID: 766 RVA: 0x0002FAF0 File Offset: 0x0002EEF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetXPSOptions(_FILEXPSOPTIONS*);

	// Token: 0x060002FF RID: 767 RVA: 0x0002FBE0 File Offset: 0x0002EFE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetXLSOptions(_FILEXLSOPTIONS*, uint);

	// Token: 0x06000300 RID: 768 RVA: 0x0002FCE0 File Offset: 0x0002F0E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetXLSOptions(_FILEXLSOPTIONS*);

	// Token: 0x06000301 RID: 769 RVA: 0x0002FDE0 File Offset: 0x0002F1E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetDOCOptions(_FILEDOCOPTIONS*, uint);

	// Token: 0x06000302 RID: 770 RVA: 0x0002FEE0 File Offset: 0x0002F2E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetDOCOptions(_FILEDOCOPTIONS*);

	// Token: 0x06000303 RID: 771 RVA: 0x0002FFE0 File Offset: 0x0002F3E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetANZOptions(_FILEANZOPTIONS*, uint);

	// Token: 0x06000304 RID: 772 RVA: 0x000300E0 File Offset: 0x0002F4E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetANZOptions(_FILEANZOPTIONS*);

	// Token: 0x06000305 RID: 773 RVA: 0x000301E0 File Offset: 0x0002F5E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetVFFOptions(_FILEVFFOPTIONS*, uint);

	// Token: 0x06000306 RID: 774 RVA: 0x000302E0 File Offset: 0x0002F6E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetVFFOptions(_FILEVFFOPTIONS*);

	// Token: 0x06000307 RID: 775 RVA: 0x000303E0 File Offset: 0x0002F7E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetPSTOptions(_FILEPSTOPTIONS*, uint);

	// Token: 0x06000308 RID: 776 RVA: 0x000304E0 File Offset: 0x0002F8E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetPSTOptions(_FILEPSTOPTIONS*);

	// Token: 0x06000309 RID: 777 RVA: 0x000305E0 File Offset: 0x0002F9E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetRTFOptions(_FILERTFOPTIONS*, uint);

	// Token: 0x0600030A RID: 778 RVA: 0x000306D0 File Offset: 0x0002FAD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetRTFOptions(_FILERTFOPTIONS*);

	// Token: 0x0600030B RID: 779 RVA: 0x000307D0 File Offset: 0x0002FBD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetTXTOptions(_FILETXTOPTIONS*, uint);

	// Token: 0x0600030C RID: 780 RVA: 0x000308D0 File Offset: 0x0002FCD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetTXTOptions(_FILETXTOPTIONS*);

	// Token: 0x0600030D RID: 781 RVA: 0x000309E0 File Offset: 0x0002FDE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetJBIG2Options(_FILEJBIG2OPTIONS*, uint);

	// Token: 0x0600030E RID: 782 RVA: 0x00030AE0 File Offset: 0x0002FEE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetJBIG2Options(_FILEJBIG2OPTIONS*);

	// Token: 0x0600030F RID: 783 RVA: 0x00030C70 File Offset: 0x00030070
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetPDFInitDir(char*, ulong);

	// Token: 0x06000310 RID: 784 RVA: 0x00030D50 File Offset: 0x00030150
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetPDFInitDir(char*);

	// Token: 0x06000311 RID: 785 RVA: 0x00030E30 File Offset: 0x00030230
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetPDFOptions(_FILEPDFOPTIONS*, uint);

	// Token: 0x06000312 RID: 786 RVA: 0x00030F30 File Offset: 0x00030330
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetPDFOptions(_FILEPDFOPTIONS*);

	// Token: 0x06000313 RID: 787 RVA: 0x00031030 File Offset: 0x00030430
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetPDFSaveOptions(_FILEPDFSAVEOPTIONS*, uint);

	// Token: 0x06000314 RID: 788 RVA: 0x00031130 File Offset: 0x00030530
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetPDFSaveOptions(_FILEPDFSAVEOPTIONS*);

	// Token: 0x06000315 RID: 789 RVA: 0x00031240 File Offset: 0x00030640
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetPTKOptions(_FILEPTKOPTIONS*, uint);

	// Token: 0x06000316 RID: 790 RVA: 0x00031340 File Offset: 0x00030740
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetPTKOptions(_FILEPTKOPTIONS*);

	// Token: 0x06000317 RID: 791 RVA: 0x00031430 File Offset: 0x00030830
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetJ2KOptions(_FILEJ2KOPTIONS*, uint);

	// Token: 0x06000318 RID: 792 RVA: 0x000315A0 File Offset: 0x000309A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetJ2KOptions(_FILEJ2KOPTIONS*);

	// Token: 0x06000319 RID: 793 RVA: 0x000316B0 File Offset: 0x00030AB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetDefaultJ2KOptions(_FILEJ2KOPTIONS*, uint);

	// Token: 0x0600031A RID: 794 RVA: 0x00031710 File Offset: 0x00030B10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetPNGTRNS(byte*, uint);

	// Token: 0x0600031B RID: 795 RVA: 0x000317F0 File Offset: 0x00030BF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern uint L_GetPNGTRNS(byte*);

	// Token: 0x0600031C RID: 796 RVA: 0x000318B0 File Offset: 0x00030CB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_SetTIFOptions(_FILETIFOPTIONS*);

	// Token: 0x0600031D RID: 797 RVA: 0x00031970 File Offset: 0x00030D70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetWMFResolution(int*, int*);

	// Token: 0x0600031E RID: 798 RVA: 0x00031A50 File Offset: 0x00030E50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_SetWMFResolution(int, int);

	// Token: 0x0600031F RID: 799 RVA: 0x00031B30 File Offset: 0x00030F30
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetPCDResolution(char*, _PCDINFO*);

	// Token: 0x06000320 RID: 800 RVA: 0x00031B80 File Offset: 0x00030F80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_SetPCDResolution(int);

	// Token: 0x06000321 RID: 801 RVA: 0x000320A0 File Offset: 0x000314A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetVectorOptions(_VECTOROPTIONS*, uint);

	// Token: 0x06000322 RID: 802 RVA: 0x000321A0 File Offset: 0x000315A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetVectorOptions(_VECTOROPTIONS*);

	// Token: 0x06000323 RID: 803 RVA: 0x000330B0 File Offset: 0x000324B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StartFeedLoad(_BITMAPHANDLE*, uint, int, int, uint, method, void*, void**, _LOADFILEOPTION*, _FILEINFO*);

	// Token: 0x06000324 RID: 804 RVA: 0x00033700 File Offset: 0x00032B00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FeedLoad(void*, byte*, ulong);

	// Token: 0x06000325 RID: 805 RVA: 0x00033790 File Offset: 0x00032B90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StopFeedLoad(void*);

	// Token: 0x06000326 RID: 806 RVA: 0x00033B30 File Offset: 0x00032F30
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StartFeedInfo(void**, _FILEINFO*, uint, uint, _LOADFILEOPTION*);

	// Token: 0x06000327 RID: 807 RVA: 0x00033DE0 File Offset: 0x000331E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FeedInfo(void*, byte*, ulong);

	// Token: 0x06000328 RID: 808 RVA: 0x00033E90 File Offset: 0x00033290
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StopFeedInfo(void*);

	// Token: 0x06000329 RID: 809 RVA: 0x0004FC30 File Offset: 0x0004F030
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int WriteFile(void*, void*, uint, uint*, _OVERLAPPED*);

	// Token: 0x0600032A RID: 810 RVA: 0x0004FC2A File Offset: 0x0004F02A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetFilePointerEx(void*, _LARGE_INTEGER, _LARGE_INTEGER*, uint);

	// Token: 0x0600032B RID: 811 RVA: 0x0004FC24 File Offset: 0x0004F024
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int ReadFile(void*, void*, uint, uint*, _OVERLAPPED*);

	// Token: 0x0600032C RID: 812 RVA: 0x0004FC1E File Offset: 0x0004F01E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GetCurrentThread();

	// Token: 0x0600032D RID: 813 RVA: 0x0004FC18 File Offset: 0x0004F018
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GetCurrentProcess();

	// Token: 0x0600032E RID: 814 RVA: 0x0004FC12 File Offset: 0x0004F012
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void ExitThread(uint);

	// Token: 0x0600032F RID: 815 RVA: 0x0004FC0C File Offset: 0x0004F00C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint WaitForSingleObject(void*, uint);

	// Token: 0x06000330 RID: 816 RVA: 0x0004FC06 File Offset: 0x0004F006
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetEvent(void*);

	// Token: 0x06000331 RID: 817 RVA: 0x0004FD56 File Offset: 0x0004F156
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int wcscat_s(char*, ulong, char*);

	// Token: 0x06000332 RID: 818 RVA: 0x0004FD50 File Offset: 0x0004F150
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int _wsplitpath_s(char*, char*, ulong, char*, ulong, char*, ulong, char*, ulong);

	// Token: 0x06000333 RID: 819 RVA: 0x0004FC3C File Offset: 0x0004F03C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void LeaveCriticalSection(_RTL_CRITICAL_SECTION*);

	// Token: 0x06000334 RID: 820 RVA: 0x0004FC36 File Offset: 0x0004F036
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void EnterCriticalSection(_RTL_CRITICAL_SECTION*);

	// Token: 0x06000335 RID: 821 RVA: 0x00035E90 File Offset: 0x00035290
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FileInfo(char*, _FILEINFO*, uint, uint, _LOADFILEOPTION*);

	// Token: 0x06000336 RID: 822 RVA: 0x0004FD6E File Offset: 0x0004F16E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern sbyte* strstr(sbyte*, sbyte*);

	// Token: 0x06000337 RID: 823 RVA: 0x0004FD68 File Offset: 0x0004F168
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int _strnicmp(sbyte*, sbyte*, ulong);

	// Token: 0x06000338 RID: 824 RVA: 0x0004FD62 File Offset: 0x0004F162
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int isspace(int);

	// Token: 0x06000339 RID: 825 RVA: 0x0004FC42 File Offset: 0x0004F042
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern uint GetLastError();

	// Token: 0x0600033A RID: 826 RVA: 0x0004FD5C File Offset: 0x0004F15C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern char* wcsrchr(char*, [MarshalAs(UnmanagedType.U2)] char);

	// Token: 0x0600033B RID: 827 RVA: 0x0003ED50 File Offset: 0x0003E150
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadCustomFile(char*, _BITMAPHANDLE*, uint, int, int, uint, method, void*, _LOADFILEOPTION*, _FILEINFO*, _LOADCUSTOMFILEOPTION*, method, void*);

	// Token: 0x0600033C RID: 828 RVA: 0x0003EE50 File Offset: 0x0003E250
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadFile(char*, _BITMAPHANDLE*, uint, int, int, uint, method, void*, _LOADFILEOPTION*, _FILEINFO*);

	// Token: 0x0600033D RID: 829 RVA: 0x0003EFB0 File Offset: 0x0003E3B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadBitmap(char*, _BITMAPHANDLE*, uint, int, int, _LOADFILEOPTION*, _FILEINFO*);

	// Token: 0x0600033E RID: 830 RVA: 0x0003F090 File Offset: 0x0003E490
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadBitmapList(char*, HBITMAPLIST__**, int, int, _LOADFILEOPTION*, _FILEINFO*);

	// Token: 0x0600033F RID: 831 RVA: 0x0003F280 File Offset: 0x0003E680
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadFileTile(char*, _BITMAPHANDLE*, uint, int, int, uint, uint, int, int, uint, method, void*, _LOADFILEOPTION*, _FILEINFO*);

	// Token: 0x06000340 RID: 832 RVA: 0x0003F3C0 File Offset: 0x0003E7C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadMemoryTile(byte*, _BITMAPHANDLE*, uint, int, int, uint, uint, int, int, uint, method, void*, long, _LOADFILEOPTION*, _FILEINFO*);

	// Token: 0x06000341 RID: 833 RVA: 0x0003FD40 File Offset: 0x0003F140
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadBitmapResize(char*, _BITMAPHANDLE*, uint, int, int, int, uint, int, _LOADFILEOPTION*, _FILEINFO*);

	// Token: 0x06000342 RID: 834 RVA: 0x00040890 File Offset: 0x0003FC90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadLayer(char*, _BITMAPHANDLE*, uint, int, int, int, _LAYERINFO*, _LOADFILEOPTION*);

	// Token: 0x06000343 RID: 835 RVA: 0x000409B0 File Offset: 0x0003FDB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadChannel(char*, _BITMAPHANDLE*, uint, int, int, int, _CHANNELINFO*, _LOADFILEOPTION*);

	// Token: 0x06000344 RID: 836 RVA: 0x00040AF0 File Offset: 0x0003FEF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetOverlayCallback(method, void*, uint);

	// Token: 0x06000345 RID: 837 RVA: 0x00040BF0 File Offset: 0x0003FFF0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetOverlayCallback(method*, void**, uint*);

	// Token: 0x06000346 RID: 838 RVA: 0x00040F20 File Offset: 0x00040320
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadFileCMYKArray(char*, _BITMAPHANDLE**, uint, uint, int, uint, method, void*, _LOADFILEOPTION*, _FILEINFO*);

	// Token: 0x06000347 RID: 839 RVA: 0x00041420 File Offset: 0x00040820
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_GetLoadStatus();

	// Token: 0x06000348 RID: 840 RVA: 0x00041AC0 File Offset: 0x00040EC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadBitmapMetafile(char*, _LOADBITMAPMETAFILEOPTIONS*, _LOADFILEOPTION*, _FILEINFO*);

	// Token: 0x06000349 RID: 841 RVA: 0x00042280 File Offset: 0x00041680
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CanLoadSvg(char*, int*, _LOADFILEOPTION*);

	// Token: 0x0600034A RID: 842 RVA: 0x00042810 File Offset: 0x00041C10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadSvg(char*, _LOADSVGOPTIONS*, _LOADFILEOPTION*);

	// Token: 0x0600034B RID: 843 RVA: 0x0004FC5A File Offset: 0x0004F05A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int DeleteFileW(char*);

	// Token: 0x0600034C RID: 844 RVA: 0x0004FCDE File Offset: 0x0004F0DE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GetStockObject(int);

	// Token: 0x0600034D RID: 845 RVA: 0x0004FCD8 File Offset: 0x0004F0D8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* SelectObject(HDC__*, void*);

	// Token: 0x0600034E RID: 846 RVA: 0x0004FC54 File Offset: 0x0004F054
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint GetTempFileNameW(char*, char*, uint, char*);

	// Token: 0x0600034F RID: 847 RVA: 0x0004FC4E File Offset: 0x0004F04E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint GetTempPathW(uint, char*);

	// Token: 0x06000350 RID: 848 RVA: 0x0004FCD2 File Offset: 0x0004F0D2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GetDeviceCaps(HDC__*, int);

	// Token: 0x06000351 RID: 849 RVA: 0x0004FCA2 File Offset: 0x0004F0A2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int FillRect(HDC__*, tagRECT*, HBRUSH__*);

	// Token: 0x06000352 RID: 850 RVA: 0x0004FCCC File Offset: 0x0004F0CC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetStretchBltMode(HDC__*, int);

	// Token: 0x06000353 RID: 851 RVA: 0x0004FCC6 File Offset: 0x0004F0C6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetBkMode(HDC__*, int);

	// Token: 0x06000354 RID: 852 RVA: 0x0004FCC0 File Offset: 0x0004F0C0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetWindowExtEx(HDC__*, int, int, tagSIZE*);

	// Token: 0x06000355 RID: 853 RVA: 0x0004FCBA File Offset: 0x0004F0BA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetWindowOrgEx(HDC__*, int, int, tagPOINT*);

	// Token: 0x06000356 RID: 854 RVA: 0x0004FCB4 File Offset: 0x0004F0B4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetViewportExtEx(HDC__*, int, int, tagSIZE*);

	// Token: 0x06000357 RID: 855 RVA: 0x0004FCAE File Offset: 0x0004F0AE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetViewportOrgEx(HDC__*, int, int, tagPOINT*);

	// Token: 0x06000358 RID: 856 RVA: 0x0004FCA8 File Offset: 0x0004F0A8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetMapMode(HDC__*, int);

	// Token: 0x06000359 RID: 857 RVA: 0x0004FD8C File Offset: 0x0004F18C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern ulong fwrite(void*, ulong, ulong, _iobuf*);

	// Token: 0x0600035A RID: 858 RVA: 0x0004FD86 File Offset: 0x0004F186
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int fseek(_iobuf*, int, int);

	// Token: 0x0600035B RID: 859 RVA: 0x0004FD80 File Offset: 0x0004F180
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int fclose(_iobuf*);

	// Token: 0x0600035C RID: 860 RVA: 0x0004FD7A File Offset: 0x0004F17A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern ulong fread(void*, ulong, ulong, _iobuf*);

	// Token: 0x0600035D RID: 861 RVA: 0x0004FD74 File Offset: 0x0004F174
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int _wfopen_s(_iobuf**, char*, char*);

	// Token: 0x0600035E RID: 862 RVA: 0x0004FC48 File Offset: 0x0004F048
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int MulDiv(int, int, int);

	// Token: 0x0600035F RID: 863 RVA: 0x0004FC9C File Offset: 0x0004F09C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int SetRect(tagRECT*, int, int, int, int);

	// Token: 0x06000360 RID: 864 RVA: 0x00043270 File Offset: 0x00042670
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern method L_SetLoadInfoCallback(method, void*);

	// Token: 0x06000361 RID: 865 RVA: 0x00043340 File Offset: 0x00042740
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* L_GetLoadInfoCallbackData();

	// Token: 0x06000362 RID: 866 RVA: 0x00043400 File Offset: 0x00042800
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetLoadInfo(L_HFILE__*, _LOADINFO*);

	// Token: 0x06000363 RID: 867 RVA: 0x0004FC66 File Offset: 0x0004F066
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void DeleteCriticalSection(_RTL_CRITICAL_SECTION*);

	// Token: 0x06000364 RID: 868 RVA: 0x0004FC60 File Offset: 0x0004F060
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void InitializeCriticalSection(_RTL_CRITICAL_SECTION*);

	// Token: 0x06000365 RID: 869 RVA: 0x00044780 File Offset: 0x00043B80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void MoveToTopLRU(_FILEFILTER*);

	// Token: 0x06000366 RID: 870 RVA: 0x000447E0 File Offset: 0x00043BE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void AddToTopLRU(_FILEFILTER*);

	// Token: 0x06000367 RID: 871 RVA: 0x00044820 File Offset: 0x00043C20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void RemoveFromLRU(_FILEFILTER*);

	// Token: 0x06000368 RID: 872 RVA: 0x00044860 File Offset: 0x00043C60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void GetFilterName(char*, uint, _FILEFILTER*);

	// Token: 0x06000369 RID: 873 RVA: 0x00044D40 File Offset: 0x00044140
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int GetFilter(char*);

	// Token: 0x0600036A RID: 874 RVA: 0x000452F0 File Offset: 0x000446F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_PreLoadFilters(int, int, char*);

	// Token: 0x0600036B RID: 875 RVA: 0x000453A0 File Offset: 0x000447A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern long L_GetPreLoadFilters(char*, ulong, int*, int*);

	// Token: 0x0600036C RID: 876 RVA: 0x00045490 File Offset: 0x00044890
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_EnableFastFileInfo(int);

	// Token: 0x0600036D RID: 877 RVA: 0x00045550 File Offset: 0x00044950
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_IgnoreFilters(char*);

	// Token: 0x0600036E RID: 878 RVA: 0x000455E0 File Offset: 0x000449E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern long L_GetIgnoreFilters(char*, ulong);

	// Token: 0x0600036F RID: 879 RVA: 0x000456B0 File Offset: 0x00044AB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FreeFilterInfo(_FILTERINFO*, uint, uint);

	// Token: 0x06000370 RID: 880 RVA: 0x000458A0 File Offset: 0x00044CA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetFilterInfo(char*, _FILTERINFO*, uint);

	// Token: 0x06000371 RID: 881 RVA: 0x00045920 File Offset: 0x00044D20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetFilterInfo(_FILTERINFO*, uint, uint);

	// Token: 0x06000372 RID: 882 RVA: 0x000459B0 File Offset: 0x00044DB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetFilterListInfo(_FILTERINFO**, uint*);

	// Token: 0x06000373 RID: 883 RVA: 0x00045A40 File Offset: 0x00044E40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void PrepareFileFilters(HINSTANCE__*);

	// Token: 0x06000374 RID: 884 RVA: 0x00045A50 File Offset: 0x00044E50
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int UseFilter(_FILEFILTER*);

	// Token: 0x06000375 RID: 885 RVA: 0x00045A60 File Offset: 0x00044E60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int UnuseFilter(int, _FILEFILTER*);

	// Token: 0x06000376 RID: 886 RVA: 0x0004FD9E File Offset: 0x0004F19E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int _wcsupr_s(char*, ulong);

	// Token: 0x06000377 RID: 887 RVA: 0x0004FD98 File Offset: 0x0004F198
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int swprintf_s(char*, ulong, char*, __arglist);

	// Token: 0x06000378 RID: 888 RVA: 0x0004FC6C File Offset: 0x0004F06C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern uint SetErrorMode(uint);

	// Token: 0x06000379 RID: 889 RVA: 0x0004FD92 File Offset: 0x0004F192
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int _wcsicmp(char*, char*);

	// Token: 0x0600037A RID: 890 RVA: 0x00045AA0 File Offset: 0x00044EA0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CreateMarkers(void**);

	// Token: 0x0600037B RID: 891 RVA: 0x00045C40 File Offset: 0x00045040
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadMarkers(char*, void**, uint);

	// Token: 0x0600037C RID: 892 RVA: 0x00045D00 File Offset: 0x00045100
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FreeMarkers(void*);

	// Token: 0x0600037D RID: 893 RVA: 0x00045D60 File Offset: 0x00045160
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SetMarkers(void*, uint);

	// Token: 0x0600037E RID: 894 RVA: 0x00045E30 File Offset: 0x00045230
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetMarkers(void**, uint);

	// Token: 0x0600037F RID: 895 RVA: 0x000460A0 File Offset: 0x000454A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_EnumMarkers(void*, uint, method, void*);

	// Token: 0x06000380 RID: 896 RVA: 0x000461B0 File Offset: 0x000455B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DeleteMarker(void*, uint, int);

	// Token: 0x06000381 RID: 897 RVA: 0x00046210 File Offset: 0x00045610
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DeleteMarkerIndex(void*, uint);

	// Token: 0x06000382 RID: 898 RVA: 0x00046420 File Offset: 0x00045820
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_InsertMarker(void*, uint, uint, uint, byte*);

	// Token: 0x06000383 RID: 899 RVA: 0x00046540 File Offset: 0x00045940
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CopyMarkers(void**, void*);

	// Token: 0x06000384 RID: 900 RVA: 0x00046640 File Offset: 0x00045A40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetMarkerCount(void*, uint*);

	// Token: 0x06000385 RID: 901 RVA: 0x000466D0 File Offset: 0x00045AD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetMarker(void*, uint, uint*, uint*, byte*);

	// Token: 0x06000386 RID: 902 RVA: 0x00046780 File Offset: 0x00045B80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReadFileCommentMemory(byte*, uint, byte*, uint, long, _LOADFILEOPTION*);

	// Token: 0x06000387 RID: 903 RVA: 0x00046830 File Offset: 0x00045C30
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReadFileTagMemory(byte*, ushort, ushort*, uint*, void*, long, _LOADFILEOPTION*);

	// Token: 0x06000388 RID: 904 RVA: 0x0004FC78 File Offset: 0x0004F078
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void OutputDebugStringW(char*);

	// Token: 0x06000389 RID: 905 RVA: 0x0004FC72 File Offset: 0x0004F072
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern ulong GlobalSize(void*);

	// Token: 0x0600038A RID: 906 RVA: 0x00046E00 File Offset: 0x00046200
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_StartRedirectMemory(_MEMFILE*, byte*, ulong);

	// Token: 0x0600038B RID: 907 RVA: 0x00046EA0 File Offset: 0x000462A0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_StopRedirectMemory(_MEMFILE*, void**, ulong*, int);

	// Token: 0x0600038C RID: 908 RVA: 0x00046F90 File Offset: 0x00046390
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_StartSaveRedirectMemory(_MEMFILE*, void**, ulong*);

	// Token: 0x0600038D RID: 909 RVA: 0x00047030 File Offset: 0x00046430
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SaveBitmapBuffer(byte*, ulong, ulong*, _BITMAPHANDLE*, int, int, int, method, void*, _SAVEFILEOPTION*);

	// Token: 0x0600038E RID: 910 RVA: 0x00047110 File Offset: 0x00046510
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SaveBitmapMemory(void**, _BITMAPHANDLE*, int, int, int, ulong*, _SAVEFILEOPTION*);

	// Token: 0x0600038F RID: 911 RVA: 0x00047230 File Offset: 0x00046630
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SaveFileBuffer(byte*, ulong, ulong*, _BITMAPHANDLE*, int, int, int, uint, method, method, void*, _SAVEFILEOPTION*);

	// Token: 0x06000390 RID: 912 RVA: 0x00047340 File Offset: 0x00046740
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SaveFileMemory(void**, _BITMAPHANDLE*, int, int, int, uint, method, void*, ulong*, _SAVEFILEOPTION*);

	// Token: 0x06000391 RID: 913 RVA: 0x00047490 File Offset: 0x00046890
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_FileInfoMemory(byte*, _FILEINFO*, uint, long, uint, _LOADFILEOPTION*);

	// Token: 0x06000392 RID: 914 RVA: 0x00047580 File Offset: 0x00046980
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadBitmapMemory(byte*, _BITMAPHANDLE*, uint, int, int, long, _LOADFILEOPTION*, _FILEINFO*);

	// Token: 0x06000393 RID: 915 RVA: 0x00047660 File Offset: 0x00046A60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadMemory(byte*, _BITMAPHANDLE*, uint, int, int, uint, method, void*, long, _LOADFILEOPTION*, _FILEINFO*);

	// Token: 0x06000394 RID: 916 RVA: 0x0004FC84 File Offset: 0x0004F084
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern uint GlobalFlags(void*);

	// Token: 0x06000395 RID: 917 RVA: 0x0004FC7E File Offset: 0x0004F07E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GlobalHandle(void*);

	// Token: 0x06000396 RID: 918 RVA: 0x00047990 File Offset: 0x00046D90
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_StartRedirectOffset(_OFFSETFILE*, L_HFILE__*, long, long);

	// Token: 0x06000397 RID: 919 RVA: 0x00047A40 File Offset: 0x00046E40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_StopRedirectOffset(_OFFSETFILE*, long*);

	// Token: 0x06000398 RID: 920 RVA: 0x00047A80 File Offset: 0x00046E80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_LoadFileOffset(L_HFILE__*, long, long, _BITMAPHANDLE*, uint, int, int, uint, method, void*, _LOADFILEOPTION*, _FILEINFO*);

	// Token: 0x06000399 RID: 921 RVA: 0x00047B40 File Offset: 0x00046F40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SaveFileOffset(L_HFILE__*, long, long*, _BITMAPHANDLE*, int, int, int, uint, method, void*, _SAVEFILEOPTION*);

	// Token: 0x0600039A RID: 922 RVA: 0x00047C30 File Offset: 0x00047030
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReadFileCommentOffset(L_HFILE__*, long, long, uint, byte*, uint, _LOADFILEOPTION*);

	// Token: 0x0600039B RID: 923 RVA: 0x00047CF0 File Offset: 0x000470F0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetEmfHandleFromRtf(char*, int, _FILERTFOPTIONS*, _RASTERIZEDOCOPTIONS*, HENHMETAFILE__**);

	// Token: 0x0600039C RID: 924 RVA: 0x00047DB0 File Offset: 0x000471B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetEmfHandleFromHtm(char*, int, _RASTERIZEDOCOPTIONS*, HENHMETAFILE__**);

	// Token: 0x0600039D RID: 925 RVA: 0x00047E40 File Offset: 0x00047240
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_GetRasterPdfInfo(char*, int, _RASTERPDFINFO*);

	// Token: 0x0600039E RID: 926 RVA: 0x00049860 File Offset: 0x00048C60
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SaveFile(char*, _BITMAPHANDLE*, int, int, int, uint, method, void*, _SAVEFILEOPTION*);

	// Token: 0x0600039F RID: 927 RVA: 0x000498E0 File Offset: 0x00048CE0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SaveCustomFile(char*, _BITMAPHANDLE*, int, int, int, uint, _SAVEFILEOPTION*, _SAVECUSTOMFILEOPTION*, method, void*);

	// Token: 0x060003A0 RID: 928 RVA: 0x0004A500 File Offset: 0x00049900
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SaveBitmap(char*, _BITMAPHANDLE*, int, int, int, _SAVEFILEOPTION*);

	// Token: 0x060003A1 RID: 929 RVA: 0x0004A580 File Offset: 0x00049980
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SaveBitmapList(char*, HBITMAPLIST__*, int, int, int, _SAVEFILEOPTION*);

	// Token: 0x060003A2 RID: 930 RVA: 0x0004ACD0 File Offset: 0x0004A0D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SaveFileTile(char*, _BITMAPHANDLE*, int, int, method, void*, _SAVEFILEOPTION*);

	// Token: 0x060003A3 RID: 931 RVA: 0x0004B290 File Offset: 0x0004A690
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StartSaveData(void**, char*, int, int, int, uint, uint, int, tagRGBQUAD*, uint, int, int, int, _SAVEFILEOPTION*);

	// Token: 0x060003A4 RID: 932 RVA: 0x0004B500 File Offset: 0x0004A900
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SaveData(void*, byte*, ulong);

	// Token: 0x060003A5 RID: 933 RVA: 0x0004B530 File Offset: 0x0004A930
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_StopSaveData(void*);

	// Token: 0x060003A6 RID: 934 RVA: 0x0004B580 File Offset: 0x0004A980
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SaveBitmapWithLayers(char*, _BITMAPHANDLE*, int, int, int, HBITMAPLIST__*, _LAYERINFO*, int, _SAVEFILEOPTION*);

	// Token: 0x060003A7 RID: 935 RVA: 0x0004BA20 File Offset: 0x0004AE20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SaveFileCMYKArray(char*, _BITMAPHANDLE**, uint, int, int, int, uint, method, void*, _SAVEFILEOPTION*);

	// Token: 0x060003A8 RID: 936 RVA: 0x0004FDA4 File Offset: 0x0004F1A4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int strcpy_s(sbyte*, ulong, sbyte*);

	// Token: 0x060003A9 RID: 937 RVA: 0x0004C870 File Offset: 0x0004BC70
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReadFileStamp(char*, _BITMAPHANDLE*, uint, _LOADFILEOPTION*);

	// Token: 0x060003AA RID: 938 RVA: 0x0004CBD0 File Offset: 0x0004BFD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WriteFileStamp(char*, _BITMAPHANDLE*, _SAVEFILEOPTION*);

	// Token: 0x060003AB RID: 939 RVA: 0x0004CE40 File Offset: 0x0004C240
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void InitThreadData(_THREADDATA*);

	// Token: 0x060003AC RID: 940 RVA: 0x0004D400 File Offset: 0x0004C800
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_AllocThreadData(int);

	// Token: 0x060003AD RID: 941 RVA: 0x0004D490 File Offset: 0x0004C890
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void L_FreeThreadData(int);

	// Token: 0x060003AE RID: 942 RVA: 0x0004D520 File Offset: 0x0004C920
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int SetThreadData(_THREADDATA*);

	// Token: 0x060003AF RID: 943 RVA: 0x0004FC96 File Offset: 0x0004F096
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int FreeLibrary(HINSTANCE__*);

	// Token: 0x060003B0 RID: 944 RVA: 0x0004FC90 File Offset: 0x0004F090
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern method GetProcAddress(HINSTANCE__*, sbyte*);

	// Token: 0x060003B1 RID: 945 RVA: 0x0004FC8A File Offset: 0x0004F08A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern HINSTANCE__* LoadLibraryW(char*);

	// Token: 0x060003B2 RID: 946 RVA: 0x0004EB8E File Offset: 0x0004DF8E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void free(void*);

	// Token: 0x060003B3 RID: 947 RVA: 0x0004FDAA File Offset: 0x0004F1AA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* calloc(ulong, ulong);

	// Token: 0x060003B4 RID: 948 RVA: 0x0004D810 File Offset: 0x0004CC10
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CreateThumbnailFromFile(char*, _BITMAPHANDLE*, uint, _THUMBOPTIONS*, method, void*, _LOADFILEOPTION*, _FILEINFO*);

	// Token: 0x060003B5 RID: 949 RVA: 0x0004DCB0 File Offset: 0x0004D0B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_MakeThumbnail(_BITMAPHANDLE*, uint, int, int, int, uint, int, int, uint, int);

	// Token: 0x060003B6 RID: 950 RVA: 0x0004E100 File Offset: 0x0004D500
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_CompactFile(char*, char*, uint, _LOADFILEOPTION*, _SAVEFILEOPTION*);

	// Token: 0x060003B7 RID: 951 RVA: 0x0004E1D0 File Offset: 0x0004D5D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_DeleteTag(char*, int, uint, uint, _SAVEFILEOPTION*);

	// Token: 0x060003B8 RID: 952 RVA: 0x0004E260 File Offset: 0x0004D660
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ReadFileTransforms(char*, _FILETRANSFORMS*, _LOADFILEOPTION*);

	// Token: 0x060003B9 RID: 953 RVA: 0x0004E310 File Offset: 0x0004D710
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_WriteFileTransforms(char*, _FILETRANSFORMS*, int, _SAVEFILEOPTION*);

	// Token: 0x060003BA RID: 954 RVA: 0x0004E370 File Offset: 0x0004D770
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_MarkerCallbackProxy(method, uint, uint, byte*, void*);

	// Token: 0x060003BB RID: 955 RVA: 0x0004E3B0 File Offset: 0x0004D7B0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_TransformFile(char*, char*, uint, method, void*, _LOADFILEOPTION*);

	// Token: 0x060003BC RID: 956 RVA: 0x0004E510 File Offset: 0x0004D910
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_ExtractXMPMetadata(char*, char*);

	// Token: 0x060003BD RID: 957 RVA: 0x0004E520 File Offset: 0x0004D920
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_SaveXMPMetadata(char*, char*);

	// Token: 0x04000001 RID: 1 RVA: 0x00054418 File Offset: 0x00052818
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_z;

	// Token: 0x04000002 RID: 2 RVA: 0x00054420 File Offset: 0x00052820
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_a;

	// Token: 0x04000003 RID: 3
	[FixedAddressValueType]
	internal static Progress.State ?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000004 RID: 4 RVA: 0x000543E0 File Offset: 0x000527E0
	internal static method ?InitializedVtables$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000005 RID: 5
	[FixedAddressValueType]
	internal static bool ?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA;

	// Token: 0x04000006 RID: 6 RVA: 0x000543D8 File Offset: 0x000527D8
	internal static method ?IsDefaultDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000007 RID: 7 RVA: 0x000543C0 File Offset: 0x000527C0
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_a;

	// Token: 0x04000008 RID: 8
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000009 RID: 9 RVA: 0x000543F8 File Offset: 0x000527F8
	internal static method ?InitializedPerAppDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x0400000A RID: 10 RVA: 0x00054400 File Offset: 0x00052800
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_z;

	// Token: 0x0400000B RID: 11
	[FixedAddressValueType]
	internal static Progress.State ?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x0400000C RID: 12 RVA: 0x000543E8 File Offset: 0x000527E8
	internal static method ?InitializedNative$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x0400000D RID: 13 RVA: 0x00054428 File Offset: 0x00052828
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_z;

	// Token: 0x0400000E RID: 14
	[FixedAddressValueType]
	internal static int ?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x0400000F RID: 15 RVA: 0x000543D0 File Offset: 0x000527D0
	internal static method ?Uninitialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000010 RID: 16
	[FixedAddressValueType]
	internal static int ?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x04000011 RID: 17 RVA: 0x000543C8 File Offset: 0x000527C8
	internal static method ?Initialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000012 RID: 18 RVA: 0x000CA26B File Offset: 0x000C866B
	internal static bool ?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000013 RID: 19
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000014 RID: 20 RVA: 0x000CA268 File Offset: 0x000C8668
	internal static bool ?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000015 RID: 21 RVA: 0x000CA269 File Offset: 0x000C8669
	internal static bool ?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000016 RID: 22 RVA: 0x000CA264 File Offset: 0x000C8664
	internal static int ?Count@AllDomains@<CrtImplementationDetails>@@2HA;

	// Token: 0x04000017 RID: 23 RVA: 0x00056F7C File Offset: 0x0005537C
	internal static uint ?ProcessAttach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x04000018 RID: 24 RVA: 0x00056F80 File Offset: 0x00055380
	internal static uint ?ThreadAttach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x04000019 RID: 25 RVA: 0x000C6024 File Offset: 0x000C4424
	internal static TriBool.State ?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x0400001A RID: 26 RVA: 0x00056F78 File Offset: 0x00055378
	internal static uint ?ProcessDetach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001B RID: 27 RVA: 0x00056F84 File Offset: 0x00055384
	internal static uint ?ThreadDetach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001C RID: 28 RVA: 0x00056F88 File Offset: 0x00055388
	internal static uint ?ProcessVerifier@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001D RID: 29 RVA: 0x000C6020 File Offset: 0x000C4420
	internal static TriBool.State ?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x0400001E RID: 30 RVA: 0x000CA26A File Offset: 0x000C866A
	internal static bool ?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x0400001F RID: 31 RVA: 0x00054408 File Offset: 0x00052808
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_a;

	// Token: 0x04000020 RID: 32 RVA: 0x000543F0 File Offset: 0x000527F0
	internal static method ?InitializedPerProcess$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000021 RID: 33 RVA: 0x000C6030 File Offset: 0x000C4430
	public static method __m2mep@?IsInDllMain@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000022 RID: 34 RVA: 0x000C6040 File Offset: 0x000C4440
	public static method __m2mep@?IsInProcessAttach@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000023 RID: 35 RVA: 0x000C6050 File Offset: 0x000C4450
	public static method __m2mep@?IsInProcessDetach@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000024 RID: 36 RVA: 0x000C6060 File Offset: 0x000C4460
	public static method __m2mep@?IsInVcclrit@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000025 RID: 37 RVA: 0x000C6070 File Offset: 0x000C4470
	public static method __m2mep@?IsSafeForManagedCode@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000026 RID: 38 RVA: 0x000C6080 File Offset: 0x000C4480
	public static method __m2mep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000027 RID: 39 RVA: 0x000C6090 File Offset: 0x000C4490
	public static method __m2mep@?HasPerProcess@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000028 RID: 40 RVA: 0x000C60A0 File Offset: 0x000C44A0
	public static method __m2mep@?HasNative@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000029 RID: 41 RVA: 0x000C60B0 File Offset: 0x000C44B0
	public static method __m2mep@?NeedsInitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x0400002A RID: 42 RVA: 0x000C60C0 File Offset: 0x000C44C0
	public static method __m2mep@?NeedsUninitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x0400002B RID: 43 RVA: 0x000C60D0 File Offset: 0x000C44D0
	public static method __m2mep@?Initialize@DefaultDomain@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x0400002C RID: 44 RVA: 0x000C6170 File Offset: 0x000C4570
	public static method __m2mep@?InitializeVtables@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002D RID: 45 RVA: 0x000C6180 File Offset: 0x000C4580
	public static method __m2mep@?InitializeDefaultAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002E RID: 46 RVA: 0x000C6190 File Offset: 0x000C4590
	public static method __m2mep@?InitializeNative@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002F RID: 47 RVA: 0x000C61A0 File Offset: 0x000C45A0
	public static method __m2mep@?InitializePerProcess@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000030 RID: 48 RVA: 0x000C61B0 File Offset: 0x000C45B0
	public static method __m2mep@?InitializePerAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000031 RID: 49 RVA: 0x000C61C0 File Offset: 0x000C45C0
	public static method __m2mep@?InitializeUninitializer@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000032 RID: 50 RVA: 0x000C61D0 File Offset: 0x000C45D0
	public static method __m2mep@?_Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000033 RID: 51 RVA: 0x000C60E0 File Offset: 0x000C44E0
	public static method __m2mep@?UninitializeAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000034 RID: 52 RVA: 0x000C60F0 File Offset: 0x000C44F0
	public static method __m2mep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000035 RID: 53 RVA: 0x000C6100 File Offset: 0x000C4500
	public static method __m2mep@?UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000036 RID: 54 RVA: 0x000C6110 File Offset: 0x000C4510
	public static method __m2mep@?DomainUnload@LanguageSupport@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@PE$AAVEventArgs@4@@Z;

	// Token: 0x04000037 RID: 55 RVA: 0x000C6120 File Offset: 0x000C4520
	public static method __m2mep@?Cleanup@LanguageSupport@<CrtImplementationDetails>@@$$FAEAMXPE$AAVException@System@@@Z;

	// Token: 0x04000038 RID: 56 RVA: 0x000C61E0 File Offset: 0x000C45E0
	public static method __m2mep@?Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FQEAAXXZ;

	// Token: 0x04000039 RID: 57 RVA: 0x000C6210 File Offset: 0x000C4610
	public static method cctor@@$$FYMXXZ;

	// Token: 0x0400003A RID: 58 RVA: 0x000C61F0 File Offset: 0x000C45F0
	public static method __m2mep@??0LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ;

	// Token: 0x0400003B RID: 59 RVA: 0x000C6200 File Offset: 0x000C4600
	public static method __m2mep@??1LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ;

	// Token: 0x0400003C RID: 60 RVA: 0x000C6130 File Offset: 0x000C4530
	public static method __m2mep@??0?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ;

	// Token: 0x0400003D RID: 61 RVA: 0x000C6140 File Offset: 0x000C4540
	public static method __m2mep@??1?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ;

	// Token: 0x0400003E RID: 62 RVA: 0x000C6150 File Offset: 0x000C4550
	public static method __m2mep@??4?$gcroot@PE$AAVString@System@@@@$$FQEAMAEAU0@PE$AAVString@System@@@Z;

	// Token: 0x0400003F RID: 63 RVA: 0x000C6160 File Offset: 0x000C4560
	public static method __m2mep@??B?$gcroot@PE$AAVString@System@@@@$$FQEBMPE$AAVString@System@@XZ;

	// Token: 0x04000040 RID: 64 RVA: 0x00056F90 File Offset: 0x00055390
	public unsafe static int** __unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000041 RID: 65 RVA: 0x00056F98 File Offset: 0x00055398
	public unsafe static int** __unep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000042 RID: 66
	[FixedAddressValueType]
	internal static ulong __exit_list_size_app_domain;

	// Token: 0x04000043 RID: 67
	[FixedAddressValueType]
	internal unsafe static method* __onexitbegin_app_domain;

	// Token: 0x04000044 RID: 68 RVA: 0x000CA450 File Offset: 0x000C8850
	internal static ulong __exit_list_size;

	// Token: 0x04000045 RID: 69
	[FixedAddressValueType]
	internal unsafe static method* __onexitend_app_domain;

	// Token: 0x04000046 RID: 70 RVA: 0x000CA440 File Offset: 0x000C8840
	internal unsafe static method* __onexitbegin_m;

	// Token: 0x04000047 RID: 71 RVA: 0x000CA448 File Offset: 0x000C8848
	internal unsafe static method* __onexitend_m;

	// Token: 0x04000048 RID: 72
	[FixedAddressValueType]
	internal static int ?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA;

	// Token: 0x04000049 RID: 73
	[FixedAddressValueType]
	internal unsafe static void* ?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA;

	// Token: 0x0400004A RID: 74 RVA: 0x000C6258 File Offset: 0x000C4658
	public static method __m2mep@?_handle@AtExitLock@<CrtImplementationDetails>@@$$FCMPE$AAVGCHandle@InteropServices@Runtime@System@@XZ;

	// Token: 0x0400004B RID: 75 RVA: 0x000C6358 File Offset: 0x000C4758
	public static method __m2mep@?_lock_Construct@AtExitLock@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@@Z;

	// Token: 0x0400004C RID: 76 RVA: 0x000C6268 File Offset: 0x000C4668
	public static method __m2mep@?_lock_Set@AtExitLock@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@@Z;

	// Token: 0x0400004D RID: 77 RVA: 0x000C6278 File Offset: 0x000C4678
	public static method __m2mep@?_lock_Get@AtExitLock@<CrtImplementationDetails>@@$$FCMPE$AAVObject@System@@XZ;

	// Token: 0x0400004E RID: 78 RVA: 0x000C6288 File Offset: 0x000C4688
	public static method __m2mep@?_lock_Destruct@AtExitLock@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x0400004F RID: 79 RVA: 0x000C6298 File Offset: 0x000C4698
	public static method __m2mep@?IsInitialized@AtExitLock@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000050 RID: 80 RVA: 0x000C6368 File Offset: 0x000C4768
	public static method __m2mep@?AddRef@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000051 RID: 81 RVA: 0x000C62A8 File Offset: 0x000C46A8
	public static method __m2mep@?RemoveRef@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000052 RID: 82 RVA: 0x000C62B8 File Offset: 0x000C46B8
	public static method __m2mep@?Enter@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000053 RID: 83 RVA: 0x000C62C8 File Offset: 0x000C46C8
	public static method __m2mep@?Exit@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000054 RID: 84 RVA: 0x000C62D8 File Offset: 0x000C46D8
	public static method __m2mep@?__global_lock@?A0xc4a6f7f0@@$$FYA_NXZ;

	// Token: 0x04000055 RID: 85 RVA: 0x000C62E8 File Offset: 0x000C46E8
	public static method __m2mep@?__global_unlock@?A0xc4a6f7f0@@$$FYA_NXZ;

	// Token: 0x04000056 RID: 86 RVA: 0x000C6378 File Offset: 0x000C4778
	public static method __m2mep@?__alloc_global_lock@?A0xc4a6f7f0@@$$FYA_NXZ;

	// Token: 0x04000057 RID: 87 RVA: 0x000C62F8 File Offset: 0x000C46F8
	public static method __m2mep@?__dealloc_global_lock@?A0xc4a6f7f0@@$$FYAXXZ;

	// Token: 0x04000058 RID: 88 RVA: 0x000C6308 File Offset: 0x000C4708
	public static method __m2mep@?_atexit_helper@@$$J0YMHP6MXXZPEA_KPEAPEAP6MXXZ2@Z;

	// Token: 0x04000059 RID: 89 RVA: 0x000C6318 File Offset: 0x000C4718
	public static method __m2mep@?_exit_callback@@$$J0YMXXZ;

	// Token: 0x0400005A RID: 90 RVA: 0x000C6388 File Offset: 0x000C4788
	public static method __m2mep@?_initatexit_m@@$$J0YMHXZ;

	// Token: 0x0400005B RID: 91 RVA: 0x000C6398 File Offset: 0x000C4798
	public static method __m2mep@?_onexit_m@@$$J0YMP6MHXZP6MHXZ@Z;

	// Token: 0x0400005C RID: 92 RVA: 0x000C6328 File Offset: 0x000C4728
	public static method __m2mep@?_atexit_m@@$$J0YMHP6MXXZ@Z;

	// Token: 0x0400005D RID: 93 RVA: 0x000C63A8 File Offset: 0x000C47A8
	public static method __m2mep@?_initatexit_app_domain@@$$J0YMHXZ;

	// Token: 0x0400005E RID: 94 RVA: 0x000C6338 File Offset: 0x000C4738
	public static method __m2mep@?_app_exit_callback@@$$J0YMXXZ;

	// Token: 0x0400005F RID: 95 RVA: 0x000C63B8 File Offset: 0x000C47B8
	public static method __m2mep@?_onexit_m_appdomain@@$$J0YMP6MHXZP6MHXZ@Z;

	// Token: 0x04000060 RID: 96 RVA: 0x000C6348 File Offset: 0x000C4748
	public static method __m2mep@?_atexit_m_appdomain@@$$J0YMHP6MXXZ@Z;

	// Token: 0x04000061 RID: 97 RVA: 0x000C63C8 File Offset: 0x000C47C8
	public static method __m2mep@?_initterm_e@@$$FYMHPEAP6AHXZ0@Z;

	// Token: 0x04000062 RID: 98 RVA: 0x000C63D8 File Offset: 0x000C47D8
	public static method __m2mep@?_initterm@@$$FYMXPEAP6AXXZ0@Z;

	// Token: 0x04000063 RID: 99 RVA: 0x000C63E8 File Offset: 0x000C47E8
	public static method __m2mep@?Handle@ThisModule@<CrtImplementationDetails>@@$$FCM?AVModuleHandle@System@@XZ;

	// Token: 0x04000064 RID: 100 RVA: 0x000C6408 File Offset: 0x000C4808
	public static method __m2mep@?_initterm_m@@$$FYMXPEBQ6MPEBXXZ0@Z;

	// Token: 0x04000065 RID: 101 RVA: 0x000C63F8 File Offset: 0x000C47F8
	public static method __m2mep@??$ResolveMethod@$$A6MPEBXXZ@ThisModule@<CrtImplementationDetails>@@$$FSMP6MPEBXXZP6MPEBXXZ@Z;

	// Token: 0x04000066 RID: 102 RVA: 0x000C6418 File Offset: 0x000C4818
	public static method __m2mep@?___CxxCallUnwindDtor@@$$J0YMXP6MXPEAX@Z0@Z;

	// Token: 0x04000067 RID: 103 RVA: 0x000C6428 File Offset: 0x000C4828
	public static method __m2mep@?___CxxCallUnwindDelDtor@@$$J0YMXP6MXPEAX@Z0@Z;

	// Token: 0x04000068 RID: 104 RVA: 0x000C6438 File Offset: 0x000C4838
	public static method __m2mep@?___CxxCallUnwindVecDtor@@$$J0YMXP6MXPEAX_KHP6MX0@Z@Z01H2@Z;

	// Token: 0x04000069 RID: 105 RVA: 0x00057010 File Offset: 0x00055410
	internal static $ArrayType$$$BY0P@$$CBD ??_C@_0P@GHFPNOJB@bad?5allocation?$AA@;

	// Token: 0x0400006A RID: 106 RVA: 0x000CA568 File Offset: 0x000C8968
	internal static int __@@_PchSym_@00@UyowUBGUCCCUhlfixvhUovzwBFUwlgmvgUxlwvxhUcGEivovzhvBJCAAIUhgwzucOlyq@;

	// Token: 0x0400006B RID: 107 RVA: 0x000D7650 File Offset: 0x000D5A50
	internal static double LT_NaN;

	// Token: 0x0400006C RID: 108 RVA: 0x00058D80 File Offset: 0x00057180
	internal static $ArrayType$$$BY01$$CBI _mynan;

	// Token: 0x0400006D RID: 109 RVA: 0x00054410 File Offset: 0x00052810
	internal static method LT_NaN$initializer$;

	// Token: 0x0400006E RID: 110 RVA: 0x000C7AB0 File Offset: 0x000C5EB0
	internal unsafe static sbyte* _bad_alloc_Message;

	// Token: 0x0400006F RID: 111 RVA: 0x000C97B8 File Offset: 0x000C7BB8
	public static method __m2mep@?L_GetScreenDpiX@@$$J0YAHXZ;

	// Token: 0x04000070 RID: 112 RVA: 0x000C97A8 File Offset: 0x000C7BA8
	public static method __m2mep@?L_GetScreenDpiY@@$$J0YAHXZ;

	// Token: 0x04000071 RID: 113 RVA: 0x000C9798 File Offset: 0x000C7B98
	public static method __m2mep@?L_MemoryCopy@@$$J0YAPEAXPEAXPEBX_K@Z;

	// Token: 0x04000072 RID: 114 RVA: 0x000C9788 File Offset: 0x000C7B88
	public static method __m2mep@?L_MemoryMove@@$$J0YAXPEAXPEBX_K@Z;

	// Token: 0x04000073 RID: 115 RVA: 0x000C9778 File Offset: 0x000C7B78
	public static method __m2mep@?L_MemoryCompare@@$$J0YAHPEBX0_K@Z;

	// Token: 0x04000074 RID: 116 RVA: 0x000C9768 File Offset: 0x000C7B68
	public static method __m2mep@?L_MemoryCompareI@@$$J0YAHPEBX0_K@Z;

	// Token: 0x04000075 RID: 117 RVA: 0x000C9758 File Offset: 0x000C7B58
	public static method __m2mep@?L_MemorySet@@$$J0YAXPEAXH_K@Z;

	// Token: 0x04000076 RID: 118 RVA: 0x000C9748 File Offset: 0x000C7B48
	public static method __m2mep@?L_MemoryChr@@$$J0YAPEBXPEBXH_K@Z;

	// Token: 0x04000077 RID: 119 RVA: 0x000C9738 File Offset: 0x000C7B38
	public static method __m2mep@?L_GlobalAlloc@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x04000078 RID: 120 RVA: 0x000C9728 File Offset: 0x000C7B28
	public static method __m2mep@?L_GlobalAllocInit@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x04000079 RID: 121 RVA: 0x000C9718 File Offset: 0x000C7B18
	public static method __m2mep@?L_GlobalRealloc@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007A RID: 122 RVA: 0x000C9708 File Offset: 0x000C7B08
	public static method __m2mep@?L_GlobalFree@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x0400007B RID: 123 RVA: 0x000C96F8 File Offset: 0x000C7AF8
	public static method __m2mep@?L_LocalAlloc@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x0400007C RID: 124 RVA: 0x000C96E8 File Offset: 0x000C7AE8
	public static method __m2mep@?L_LocalAllocInit@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x0400007D RID: 125 RVA: 0x000C96D8 File Offset: 0x000C7AD8
	public static method __m2mep@?L_LocalRealloc@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007E RID: 126 RVA: 0x000C96C8 File Offset: 0x000C7AC8
	public static method __m2mep@?L_LocalReallocInit@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007F RID: 127 RVA: 0x000C96B8 File Offset: 0x000C7AB8
	public static method __m2mep@?L_LocalFree@@$$J0YAXPEAXHPEB_W@Z;

	// Token: 0x04000080 RID: 128 RVA: 0x000C96A8 File Offset: 0x000C7AA8
	public static method __m2mep@?L_OsAllocHandle@@$$J0YAPEAXI_KHPEB_W@Z;

	// Token: 0x04000081 RID: 129 RVA: 0x000C9698 File Offset: 0x000C7A98
	public static method __m2mep@?L_OsAllocHandleInit@@$$J0YAPEAXI_KHPEB_W@Z;

	// Token: 0x04000082 RID: 130 RVA: 0x000C9688 File Offset: 0x000C7A88
	public static method __m2mep@?L_OsReallocHandle@@$$J0YAPEAXPEAX_KIHPEB_W@Z;

	// Token: 0x04000083 RID: 131 RVA: 0x000C9678 File Offset: 0x000C7A78
	public static method __m2mep@?L_OsLockHandle@@$$J0YAPEAXPEAX@Z;

	// Token: 0x04000084 RID: 132 RVA: 0x000C9668 File Offset: 0x000C7A68
	public static method __m2mep@?L_OsUnlockHandle@@$$J0YAHPEAX@Z;

	// Token: 0x04000085 RID: 133 RVA: 0x000C9658 File Offset: 0x000C7A58
	public static method __m2mep@?L_OsFreeHandle@@$$J0YAPEAXPEAXHPEB_W@Z;

	// Token: 0x04000086 RID: 134 RVA: 0x000C9648 File Offset: 0x000C7A48
	public static method __m2mep@?L_ResourceLogStart@@$$J0YAXI@Z;

	// Token: 0x04000087 RID: 135 RVA: 0x000C9638 File Offset: 0x000C7A38
	public static method __m2mep@?L_ResourceLogStop@@$$J0YAXPEB_W@Z;

	// Token: 0x04000088 RID: 136 RVA: 0x000C9628 File Offset: 0x000C7A28
	public static method __m2mep@?L_ResourceLog@@$$J0YAXW4RESOURCE_LOG_TYPE@@_KIIIHPEB_W@Z;

	// Token: 0x04000089 RID: 137 RVA: 0x000C9618 File Offset: 0x000C7A18
	public static method __m2mep@?L_ResourceAdd@@$$J0YAXW4RESOURCE_TYPE@@PEAXHPEB_W@Z;

	// Token: 0x0400008A RID: 138 RVA: 0x000C9608 File Offset: 0x000C7A08
	public static method __m2mep@?L_ResourceRemove@@$$J0YAXW4RESOURCE_TYPE@@PEAXHPEB_W@Z;

	// Token: 0x0400008B RID: 139 RVA: 0x000C95F8 File Offset: 0x000C79F8
	public static method __m2mep@?L_ResourceLeakDetect@@$$J0YAXH@Z;

	// Token: 0x0400008C RID: 140 RVA: 0x000C95E8 File Offset: 0x000C79E8
	public static method __m2mep@?L_ResourceLeakReport@@$$J0YAXPEB_W@Z;

	// Token: 0x0400008D RID: 141 RVA: 0x000C95D8 File Offset: 0x000C79D8
	public static method __m2mep@?L_Setlocale@@$$FYAPEADHPEBD@Z;

	// Token: 0x0400008E RID: 142 RVA: 0x000C95C8 File Offset: 0x000C79C8
	public static method __m2mep@?L_WinCreateDCA@@$$J0YAPEAUHDC__@@PEBD00PEBU_devicemodeA@@HPEB_W@Z;

	// Token: 0x0400008F RID: 143 RVA: 0x000C95B8 File Offset: 0x000C79B8
	public static method __m2mep@?L_WinCreateDCW@@$$J0YAPEAUHDC__@@PEB_W00PEBU_devicemodeW@@H0@Z;

	// Token: 0x04000090 RID: 144 RVA: 0x000C95A8 File Offset: 0x000C79A8
	public static method __m2mep@?L_WinCreateCompatibleDC@@$$J0YAPEAUHDC__@@PEAU1@HPEB_W@Z;

	// Token: 0x04000091 RID: 145 RVA: 0x000C9598 File Offset: 0x000C7998
	public static method __m2mep@?L_WinDeleteDC@@$$J0YAHPEAUHDC__@@HPEB_W@Z;

	// Token: 0x04000092 RID: 146 RVA: 0x000C9588 File Offset: 0x000C7988
	public static method __m2mep@?L_WinGetDC@@$$J0YAPEAUHDC__@@PEAUHWND__@@HPEB_W@Z;

	// Token: 0x04000093 RID: 147 RVA: 0x000C9578 File Offset: 0x000C7978
	public static method __m2mep@?L_WinGetDCEx@@$$J0YAPEAUHDC__@@PEAUHWND__@@PEAUHRGN__@@IHPEB_W@Z;

	// Token: 0x04000094 RID: 148 RVA: 0x000C9568 File Offset: 0x000C7968
	public static method __m2mep@?L_WinGetWindowDC@@$$J0YAPEAUHDC__@@PEAUHWND__@@HPEB_W@Z;

	// Token: 0x04000095 RID: 149 RVA: 0x000C9558 File Offset: 0x000C7958
	public static method __m2mep@?L_WinReleaseDC@@$$J0YAHPEAUHWND__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x04000096 RID: 150 RVA: 0x000C9548 File Offset: 0x000C7948
	public static method __m2mep@?L_WinDeleteObject@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x04000097 RID: 151 RVA: 0x000C9538 File Offset: 0x000C7938
	public static method __m2mep@?L_WinCreateBitmap@@$$J0YAPEAUHBITMAP__@@HHIIPEBXHPEB_W@Z;

	// Token: 0x04000098 RID: 152 RVA: 0x000C9528 File Offset: 0x000C7928
	public static method __m2mep@?L_WinCreateBitmapIndirect@@$$J0YAPEAUHBITMAP__@@PEBUtagBITMAP@@HPEB_W@Z;

	// Token: 0x04000099 RID: 153 RVA: 0x000C9518 File Offset: 0x000C7918
	public static method __m2mep@?L_WinCreateCompatibleBitmap@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@HHHPEB_W@Z;

	// Token: 0x0400009A RID: 154 RVA: 0x000C9508 File Offset: 0x000C7908
	public static method __m2mep@?L_WinCreateDIBitmap@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEBUtagBITMAPINFOHEADER@@IPEBXPEBUtagBITMAPINFO@@IHPEB_W@Z;

	// Token: 0x0400009B RID: 155 RVA: 0x000C94F8 File Offset: 0x000C78F8
	public static method __m2mep@?L_WinCreateDIBSection@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEBUtagBITMAPINFO@@IPEAPEAXPEAXIHPEB_W@Z;

	// Token: 0x0400009C RID: 156 RVA: 0x000C94E8 File Offset: 0x000C78E8
	public static method __m2mep@?L_WinLoadBitmapA@@$$J0YAPEAUHBITMAP__@@PEAUHINSTANCE__@@PEBDHPEB_W@Z;

	// Token: 0x0400009D RID: 157 RVA: 0x000C94D8 File Offset: 0x000C78D8
	public static method __m2mep@?L_WinLoadBitmapW@@$$J0YAPEAUHBITMAP__@@PEAUHINSTANCE__@@PEB_WH1@Z;

	// Token: 0x0400009E RID: 158 RVA: 0x000C94C8 File Offset: 0x000C78C8
	public static method __m2mep@?L_WinLoadImageA@@$$J0YAPEAXPEAUHINSTANCE__@@PEBDIHHIHPEB_W@Z;

	// Token: 0x0400009F RID: 159 RVA: 0x000C94B8 File Offset: 0x000C78B8
	public static method __m2mep@?L_WinLoadImageW@@$$J0YAPEAXPEAUHINSTANCE__@@PEB_WIHHIH1@Z;

	// Token: 0x040000A0 RID: 160 RVA: 0x000C94A8 File Offset: 0x000C78A8
	public static method __m2mep@?L_WinCreatePen@@$$J0YAPEAUHPEN__@@HHKHPEB_W@Z;

	// Token: 0x040000A1 RID: 161 RVA: 0x000C9498 File Offset: 0x000C7898
	public static method __m2mep@?L_WinCreatePenIndirect@@$$J0YAPEAUHPEN__@@PEBUtagLOGPEN@@HPEB_W@Z;

	// Token: 0x040000A2 RID: 162 RVA: 0x000C9488 File Offset: 0x000C7888
	public static method __m2mep@?L_WinExtCreatePen@@$$J0YAPEAUHPEN__@@IIPEBUtagLOGBRUSH@@IPEBIHPEB_W@Z;

	// Token: 0x040000A3 RID: 163 RVA: 0x000C9478 File Offset: 0x000C7878
	public static method __m2mep@?L_WinCreateBrushIndirect@@$$J0YAPEAUHBRUSH__@@PEBUtagLOGBRUSH@@HPEB_W@Z;

	// Token: 0x040000A4 RID: 164 RVA: 0x000C9468 File Offset: 0x000C7868
	public static method __m2mep@?L_WinCreateDIBPatternBrushPt@@$$J0YAPEAUHBRUSH__@@PEBXIHPEB_W@Z;

	// Token: 0x040000A5 RID: 165 RVA: 0x000C9458 File Offset: 0x000C7858
	public static method __m2mep@?L_WinCreateHatchBrush@@$$J0YAPEAUHBRUSH__@@HKHPEB_W@Z;

	// Token: 0x040000A6 RID: 166 RVA: 0x000C9448 File Offset: 0x000C7848
	public static method __m2mep@?L_WinCreatePatternBrush@@$$J0YAPEAUHBRUSH__@@PEAUHBITMAP__@@HPEB_W@Z;

	// Token: 0x040000A7 RID: 167 RVA: 0x000C9438 File Offset: 0x000C7838
	public static method __m2mep@?L_WinCreateSolidBrush@@$$J0YAPEAUHBRUSH__@@KHPEB_W@Z;

	// Token: 0x040000A8 RID: 168 RVA: 0x000C9428 File Offset: 0x000C7828
	public static method __m2mep@?L_WinCreatePalette@@$$J0YAPEAUHPALETTE__@@PEBUtagLOGPALETTE@@HPEB_W@Z;

	// Token: 0x040000A9 RID: 169 RVA: 0x000C9418 File Offset: 0x000C7818
	public static method __m2mep@?L_WinCreateFontA@@$$J0YAPEAUHFONT__@@HHHHHIIIIIIIIPEBDHPEB_W@Z;

	// Token: 0x040000AA RID: 170 RVA: 0x000C9408 File Offset: 0x000C7808
	public static method __m2mep@?L_WinCreateFontW@@$$J0YAPEAUHFONT__@@HHHHHIIIIIIIIPEB_WH0@Z;

	// Token: 0x040000AB RID: 171 RVA: 0x000C93F8 File Offset: 0x000C77F8
	public static method __m2mep@?L_WinCreateFontIndirectA@@$$J0YAPEAUHFONT__@@PEBUtagLOGFONTA@@HPEB_W@Z;

	// Token: 0x040000AC RID: 172 RVA: 0x000C93E8 File Offset: 0x000C77E8
	public static method __m2mep@?L_WinCreateFontIndirectW@@$$J0YAPEAUHFONT__@@PEBUtagLOGFONTW@@HPEB_W@Z;

	// Token: 0x040000AD RID: 173 RVA: 0x000C93D8 File Offset: 0x000C77D8
	public static method __m2mep@?L_WinCreateEllipticRgn@@$$J0YAPEAUHRGN__@@HHHHHPEB_W@Z;

	// Token: 0x040000AE RID: 174 RVA: 0x000C93C8 File Offset: 0x000C77C8
	public static method __m2mep@?L_WinCreateEllipticRgnIndirect@@$$J0YAPEAUHRGN__@@PEBUtagRECT@@HPEB_W@Z;

	// Token: 0x040000AF RID: 175 RVA: 0x000C93B8 File Offset: 0x000C77B8
	public static method __m2mep@?L_WinCreatePolygonRgn@@$$J0YAPEAUHRGN__@@PEBUtagPOINT@@HHHPEB_W@Z;

	// Token: 0x040000B0 RID: 176 RVA: 0x000C93A8 File Offset: 0x000C77A8
	public static method __m2mep@?L_WinCreatePolyPolygonRgn@@$$J0YAPEAUHRGN__@@PEBUtagPOINT@@PEBHHHHPEB_W@Z;

	// Token: 0x040000B1 RID: 177 RVA: 0x000C9398 File Offset: 0x000C7798
	public static method __m2mep@?L_WinCreateRectRgn@@$$J0YAPEAUHRGN__@@HHHHHPEB_W@Z;

	// Token: 0x040000B2 RID: 178 RVA: 0x000C9388 File Offset: 0x000C7788
	public static method __m2mep@?L_WinCreateRectRgnIndirect@@$$J0YAPEAUHRGN__@@PEBUtagRECT@@HPEB_W@Z;

	// Token: 0x040000B3 RID: 179 RVA: 0x000C9378 File Offset: 0x000C7778
	public static method __m2mep@?L_WinCreateRoundRectRgn@@$$J0YAPEAUHRGN__@@HHHHHHHPEB_W@Z;

	// Token: 0x040000B4 RID: 180 RVA: 0x000C9368 File Offset: 0x000C7768
	public static method __m2mep@?L_WinExtCreateRegion@@$$J0YAPEAUHRGN__@@PEBUtagXFORM@@IPEBU_RGNDATA@@HPEB_W@Z;

	// Token: 0x040000B5 RID: 181 RVA: 0x000C9358 File Offset: 0x000C7758
	public static method __m2mep@?L_WinPathToRegion@@$$J0YAPEAUHRGN__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000B6 RID: 182 RVA: 0x000C9348 File Offset: 0x000C7748
	public static method __m2mep@?L_WinCloseHandle@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x040000B7 RID: 183 RVA: 0x000C9338 File Offset: 0x000C7738
	public static method __m2mep@?L_WinCreateWindowExA@@$$J0YAPEAUHWND__@@IPEBD0IHHHHPEAU1@PEAUHMENU__@@PEAUHINSTANCE__@@PEAXHPEB_W@Z;

	// Token: 0x040000B8 RID: 184 RVA: 0x000C9328 File Offset: 0x000C7728
	public static method __m2mep@?L_WinCreateWindowExW@@$$J0YAPEAUHWND__@@IPEB_W0IHHHHPEAU1@PEAUHMENU__@@PEAUHINSTANCE__@@PEAXH0@Z;

	// Token: 0x040000B9 RID: 185 RVA: 0x000C9318 File Offset: 0x000C7718
	public static method __m2mep@?L_WinDestroyWindow@@$$J0YAHPEAUHWND__@@HPEB_W@Z;

	// Token: 0x040000BA RID: 186 RVA: 0x000C9308 File Offset: 0x000C7708
	public static method __m2mep@?L_WinCreateDialogIndirectParamA@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBUDLGTEMPLATE@@PEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BB RID: 187 RVA: 0x000C92F8 File Offset: 0x000C76F8
	public static method __m2mep@?L_WinCreateDialogIndirectParamW@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBUDLGTEMPLATE@@PEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BC RID: 188 RVA: 0x000C92E8 File Offset: 0x000C76E8
	public static method __m2mep@?L_WinCreateDialogParamA@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBDPEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BD RID: 189 RVA: 0x000C92D8 File Offset: 0x000C76D8
	public static method __m2mep@?L_WinCreateDialogParamW@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEB_WPEAU1@P6A_J2I_K_J@Z4H1@Z;

	// Token: 0x040000BE RID: 190 RVA: 0x000C92C8 File Offset: 0x000C76C8
	public static method __m2mep@?L_WinCreateFileA@@$$J0YAPEAXPEBDIIPEAU_SECURITY_ATTRIBUTES@@IIPEAXHPEB_W@Z;

	// Token: 0x040000BF RID: 191 RVA: 0x000C92B8 File Offset: 0x000C76B8
	public static method __m2mep@?L_WinCreateFileW@@$$J0YAPEAXPEB_WIIPEAU_SECURITY_ATTRIBUTES@@IIPEAXH0@Z;

	// Token: 0x040000C0 RID: 192 RVA: 0x000C92A8 File Offset: 0x000C76A8
	public static method __m2mep@?L_WinCreateFileMappingA@@$$J0YAPEAXPEAXPEAU_SECURITY_ATTRIBUTES@@IIIPEBDHPEB_W@Z;

	// Token: 0x040000C1 RID: 193 RVA: 0x000C9298 File Offset: 0x000C7698
	public static method __m2mep@?L_WinCreateFileMappingW@@$$J0YAPEAXPEAXPEAU_SECURITY_ATTRIBUTES@@IIIPEB_WH2@Z;

	// Token: 0x040000C2 RID: 194 RVA: 0x000C9288 File Offset: 0x000C7688
	public static method __m2mep@?L_WinCloseEnhMetaFile@@$$J0YAPEAUHENHMETAFILE__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000C3 RID: 195 RVA: 0x000C9278 File Offset: 0x000C7678
	public static method __m2mep@?L_WinCopyEnhMetaFileA@@$$J0YAPEAUHENHMETAFILE__@@PEAU1@PEBDHPEB_W@Z;

	// Token: 0x040000C4 RID: 196 RVA: 0x000C9268 File Offset: 0x000C7668
	public static method __m2mep@?L_WinCopyEnhMetaFileW@@$$J0YAPEAUHENHMETAFILE__@@PEAU1@PEB_WH1@Z;

	// Token: 0x040000C5 RID: 197 RVA: 0x000C9258 File Offset: 0x000C7658
	public static method __m2mep@?L_WinCreateEnhMetaFileA@@$$J0YAPEAUHDC__@@PEAU1@PEBDPEBUtagRECT@@1HPEB_W@Z;

	// Token: 0x040000C6 RID: 198 RVA: 0x000C9248 File Offset: 0x000C7648
	public static method __m2mep@?L_WinCreateEnhMetaFileW@@$$J0YAPEAUHDC__@@PEAU1@PEB_WPEBUtagRECT@@1H1@Z;

	// Token: 0x040000C7 RID: 199 RVA: 0x000C9238 File Offset: 0x000C7638
	public static method __m2mep@?L_WinDeleteEnhMetaFile@@$$J0YAHPEAUHENHMETAFILE__@@HPEB_W@Z;

	// Token: 0x040000C8 RID: 200 RVA: 0x000C9228 File Offset: 0x000C7628
	public static method __m2mep@?L_WinGetEnhMetaFileA@@$$J0YAPEAUHENHMETAFILE__@@PEBDHPEB_W@Z;

	// Token: 0x040000C9 RID: 201 RVA: 0x000C9218 File Offset: 0x000C7618
	public static method __m2mep@?L_WinGetEnhMetaFileW@@$$J0YAPEAUHENHMETAFILE__@@PEB_WH0@Z;

	// Token: 0x040000CA RID: 202 RVA: 0x000C9208 File Offset: 0x000C7608
	public static method __m2mep@?L_WinCloseMetaFile@@$$J0YAPEAUHMETAFILE__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000CB RID: 203 RVA: 0x000C91F8 File Offset: 0x000C75F8
	public static method __m2mep@?L_WinCopyMetaFileA@@$$J0YAPEAUHMETAFILE__@@PEAU1@PEBDHPEB_W@Z;

	// Token: 0x040000CC RID: 204 RVA: 0x000C91E8 File Offset: 0x000C75E8
	public static method __m2mep@?L_WinCopyMetaFileW@@$$J0YAPEAUHMETAFILE__@@PEAU1@PEB_WH1@Z;

	// Token: 0x040000CD RID: 205 RVA: 0x000C91D8 File Offset: 0x000C75D8
	public static method __m2mep@?L_WinCreateMetaFileA@@$$J0YAPEAUHDC__@@PEBDHPEB_W@Z;

	// Token: 0x040000CE RID: 206 RVA: 0x000C91C8 File Offset: 0x000C75C8
	public static method __m2mep@?L_WinCreateMetaFileW@@$$J0YAPEAUHDC__@@PEB_WH0@Z;

	// Token: 0x040000CF RID: 207 RVA: 0x000C91B8 File Offset: 0x000C75B8
	public static method __m2mep@?L_WinDeleteMetaFile@@$$J0YAHPEAUHMETAFILE__@@HPEB_W@Z;

	// Token: 0x040000D0 RID: 208 RVA: 0x000C91A8 File Offset: 0x000C75A8
	public static method __m2mep@?L_WinGetMetaFileA@@$$J0YAPEAUHMETAFILE__@@PEBDHPEB_W@Z;

	// Token: 0x040000D1 RID: 209 RVA: 0x000C9198 File Offset: 0x000C7598
	public static method __m2mep@?L_WinGetMetaFileW@@$$J0YAPEAUHMETAFILE__@@PEB_WH0@Z;

	// Token: 0x040000D2 RID: 210 RVA: 0x000C9188 File Offset: 0x000C7588
	public static method __m2mep@?L_WinSetMetaFileBitsEx@@$$J0YAPEAUHMETAFILE__@@IPEBEHPEB_W@Z;

	// Token: 0x040000D3 RID: 211 RVA: 0x000C9178 File Offset: 0x000C7578
	public static method __m2mep@?L_WinSetEnhMetaFileBits@@$$J0YAPEAUHENHMETAFILE__@@IPEBEHPEB_W@Z;

	// Token: 0x040000D4 RID: 212 RVA: 0x000C9168 File Offset: 0x000C7568
	public static method __m2mep@?L_WinCreateThread@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@_KP6AKPEAX@Z2KPEAKHPEB_W@Z;

	// Token: 0x040000D5 RID: 213 RVA: 0x000C9158 File Offset: 0x000C7558
	public static method __m2mep@?L_WinCreateEventA@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HHPEBDHPEB_W@Z;

	// Token: 0x040000D6 RID: 214 RVA: 0x000C9148 File Offset: 0x000C7548
	public static method __m2mep@?L_WinCreateEventW@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HHPEB_WH1@Z;

	// Token: 0x040000D7 RID: 215 RVA: 0x000C9138 File Offset: 0x000C7538
	public static method __m2mep@?L_WinCreateMutexA@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HPEBDHPEB_W@Z;

	// Token: 0x040000D8 RID: 216 RVA: 0x000C9128 File Offset: 0x000C7528
	public static method __m2mep@?L_WinCreateMutexW@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HPEB_WH1@Z;

	// Token: 0x040000D9 RID: 217 RVA: 0x000C9118 File Offset: 0x000C7518
	public static method __m2mep@?L_WinDuplicateHandle@@$$J0YAHPEAX00PEAPEAXIHIHPEB_W@Z;

	// Token: 0x040000DA RID: 218 RVA: 0x000C9108 File Offset: 0x000C7508
	public static method __m2mep@?L_LeadThreadCreateAndRun@@$$FYAHPEAU_LEAD_THREAD_DATA@@@Z;

	// Token: 0x040000DB RID: 219 RVA: 0x000C90F8 File Offset: 0x000C74F8
	public static method __m2mep@?L_HeapInit@@$$FYAPEAU_HEAPDESC@@_K@Z;

	// Token: 0x040000DC RID: 220 RVA: 0x000C90E8 File Offset: 0x000C74E8
	public static method __m2mep@?L_HeapTerm@@$$FYAXPEAU_HEAPDESC@@@Z;

	// Token: 0x040000DD RID: 221 RVA: 0x000C90D8 File Offset: 0x000C74D8
	public static method __m2mep@?L_HeapFree@@$$FYAXPEAU_HEAPDESC@@_K@Z;

	// Token: 0x040000DE RID: 222 RVA: 0x000C90C8 File Offset: 0x000C74C8
	public static method __m2mep@?L_CalcConvertSize@@$$FYAIHHHH@Z;

	// Token: 0x040000DF RID: 223 RVA: 0x000C90B8 File Offset: 0x000C74B8
	public static method __m2mep@?L_CompareBitmapToPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E0 RID: 224 RVA: 0x000C90A8 File Offset: 0x000C74A8
	public static method __m2mep@?L_CopyGrayParams@@$$FYAHPEAU_BITMAPHANDLE@@0H@Z;

	// Token: 0x040000E1 RID: 225 RVA: 0x000C9098 File Offset: 0x000C7498
	public static method __m2mep@?L_CopyPlaybackParms@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x040000E2 RID: 226 RVA: 0x000C9088 File Offset: 0x000C7488
	public static method __m2mep@?L_CosValue@@$$FYAHH@Z;

	// Token: 0x040000E3 RID: 227 RVA: 0x000C9078 File Offset: 0x000C7478
	public static method __m2mep@?L_CreateBitmapFixedPalette@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000E4 RID: 228 RVA: 0x000C9068 File Offset: 0x000C7468
	public static method __m2mep@?L_CreateBitmapGrayPalette@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000E5 RID: 229 RVA: 0x000C9058 File Offset: 0x000C7458
	public static method __m2mep@?L_CreateFixedPalette@@$$FYAPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E6 RID: 230 RVA: 0x000C9048 File Offset: 0x000C7448
	public static method __m2mep@?L_CreateGrayPalette@@$$FYAPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E7 RID: 231 RVA: 0x000C9038 File Offset: 0x000C7438
	public static method __m2mep@?L_CreatePalette@@$$FYAPEAXPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E8 RID: 232 RVA: 0x000C9028 File Offset: 0x000C7428
	public static method __m2mep@?L_SetBitmapNewPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@H@Z;

	// Token: 0x040000E9 RID: 233 RVA: 0x000C9018 File Offset: 0x000C7418
	public static method __m2mep@?L_CreateNewPalette@@$$FYAPEAUtagRGBQUAD@@PEAU1@I@Z;

	// Token: 0x040000EA RID: 234 RVA: 0x000C9008 File Offset: 0x000C7408
	public static method __m2mep@?L_CreateSystemPalette@@$$FYAPEAUHPALETTE__@@XZ;

	// Token: 0x040000EB RID: 235 RVA: 0x000C8FF8 File Offset: 0x000C73F8
	public static method __m2mep@?L_GetNearestPaletteIndex@@$$FYAIPEAU_BITMAPHANDLE@@K@Z;

	// Token: 0x040000EC RID: 236 RVA: 0x000C8FE8 File Offset: 0x000C73E8
	public static method __m2mep@?L_DupBitmapNewDim@@$$FYAHPEAU_BITMAPHANDLE@@0IHHHI@Z;

	// Token: 0x040000ED RID: 237 RVA: 0x000C8FD8 File Offset: 0x000C73D8
	public static method __m2mep@?L_FilterIO@@$$FYAXPEAP6APEAUL_HFILE__@@PEA_WHHPEAX@ZPEAP6AIPEAU1@PEAEI1@Z5PEAP6A_J3_JH1@ZPEAP6AH31@ZPEAPEAX9999@Z;

	// Token: 0x040000EE RID: 238 RVA: 0x000C8FC8 File Offset: 0x000C73C8
	public static method __m2mep@?L_GetFilterIOData@@$$FYAXPEAPEAX0000@Z;

	// Token: 0x040000EF RID: 239 RVA: 0x000C8FB8 File Offset: 0x000C73B8
	public static method __m2mep@?L_FindPaletteIndex@@$$FYAIPEAUtagRGBQUAD@@IIII@Z;

	// Token: 0x040000F0 RID: 240 RVA: 0x000C8FA8 File Offset: 0x000C73A8
	public static method __m2mep@?L_FlipCompressedBuffer@@$$FYAHPEAG0I@Z;

	// Token: 0x040000F1 RID: 241 RVA: 0x000C8F98 File Offset: 0x000C7398
	public static method __m2mep@?L_FreeDuplicateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040000F2 RID: 242 RVA: 0x000C8F88 File Offset: 0x000C7388
	public static method __m2mep@?L_FreeGrayParams@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000F3 RID: 243 RVA: 0x000C8F78 File Offset: 0x000C7378
	public static method __m2mep@?L_Get1BitOnTable@@$$FYAPEAEXZ;

	// Token: 0x040000F4 RID: 244 RVA: 0x000C8F68 File Offset: 0x000C7368
	public static method __m2mep@?L_GetBitmapColorCountExt@@$$FYAHPEAU_BITMAPHANDLE@@PEAIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000F5 RID: 245 RVA: 0x000C8F58 File Offset: 0x000C7358
	public static method __m2mep@?L_GetChangeViewPerspectiveParams@@$$FYAHHHPEAH0@Z;

	// Token: 0x040000F6 RID: 246 RVA: 0x000C8F48 File Offset: 0x000C7348
	public static method __m2mep@?L_ChangeRectViewPerspective@@$$FYAHHHHHPEAX@Z;

	// Token: 0x040000F7 RID: 247 RVA: 0x000C8F38 File Offset: 0x000C7338
	public static method __m2mep@?L_GetDefaultXResolution@@$$FYAHXZ;

	// Token: 0x040000F8 RID: 248 RVA: 0x000C8F28 File Offset: 0x000C7328
	public static method __m2mep@?L_GetDefaultYResolution@@$$FYAHXZ;

	// Token: 0x040000F9 RID: 249 RVA: 0x000C8F18 File Offset: 0x000C7318
	public static method __m2mep@?L_GetGrayParams@@$$FYAXHHHHPEAHPEAI0@Z;

	// Token: 0x040000FA RID: 250 RVA: 0x000C8F08 File Offset: 0x000C7308
	public static method __m2mep@?L_GetPaletteEntries@@$$FYAIPEAUHPALETTE__@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000FB RID: 251 RVA: 0x000C8EF8 File Offset: 0x000C72F8
	public static method __m2mep@?L_GetBitmapPaletteEntries@@$$FYAIPEAU_BITMAPHANDLE@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000FC RID: 252 RVA: 0x000C8EE8 File Offset: 0x000C72E8
	public static method __m2mep@?L_GetPaletteSize@@$$FYAIPEAUHPALETTE__@@@Z;

	// Token: 0x040000FD RID: 253 RVA: 0x000C8ED8 File Offset: 0x000C72D8
	public static method __m2mep@?L_GrowBitmapHeap@@$$FYAHPEAU_BITMAPHANDLE@@_K@Z;

	// Token: 0x040000FE RID: 254 RVA: 0x000C8EC8 File Offset: 0x000C72C8
	public static method __m2mep@?L_InitGrayParams@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000FF RID: 255 RVA: 0x000C8EB8 File Offset: 0x000C72B8
	public static method __m2mep@?L_IntChangeBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@0IHI@Z;

	// Token: 0x04000100 RID: 256 RVA: 0x000C8EA8 File Offset: 0x000C72A8
	public static method __m2mep@?L_IntFlipBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000101 RID: 257 RVA: 0x000C8E98 File Offset: 0x000C7298
	public static method __m2mep@?L_IntGetFixedPalette@@$$FYAPEAUtagRGBQUAD@@H@Z;

	// Token: 0x04000102 RID: 258 RVA: 0x000C8E88 File Offset: 0x000C7288
	public static method __m2mep@?L_IntGetNetscapePalette@@$$FYAPEAUtagRGBQUAD@@XZ;

	// Token: 0x04000103 RID: 259 RVA: 0x000C8E78 File Offset: 0x000C7278
	public static method __m2mep@?L_IntReverseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000104 RID: 260 RVA: 0x000C8E68 File Offset: 0x000C7268
	public static method __m2mep@?L_IntRotateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HIKHHMM@Z;

	// Token: 0x04000105 RID: 261 RVA: 0x000C8E58 File Offset: 0x000C7258
	public static method __m2mep@?L_IntFlipBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000106 RID: 262 RVA: 0x000C8E48 File Offset: 0x000C7248
	public static method __m2mep@?L_IntRotateBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000107 RID: 263 RVA: 0x000C8E38 File Offset: 0x000C7238
	public static method __m2mep@?L_IntReverseBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000108 RID: 264 RVA: 0x000C8E28 File Offset: 0x000C7228
	public static method __m2mep@?L_MirrorLine@@$$FYAHPEAEIH@Z;

	// Token: 0x04000109 RID: 265 RVA: 0x000C8E18 File Offset: 0x000C7218
	public static method __m2mep@?L_MirrorFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x0400010A RID: 266 RVA: 0x000C8E08 File Offset: 0x000C7208
	public static method __m2mep@?L_MirrorCompressedBuffer@@$$FYAHPEAG0I@Z;

	// Token: 0x0400010B RID: 267 RVA: 0x000C8DF8 File Offset: 0x000C71F8
	public static method __m2mep@?L_OsClose@@$$FYAHPEAUL_HFILE__@@PEAX@Z;

	// Token: 0x0400010C RID: 268 RVA: 0x000C8DE8 File Offset: 0x000C71E8
	public static method __m2mep@?L_OsCreat@@$$FYAPEAUL_HFILE__@@PEA_WH@Z;

	// Token: 0x0400010D RID: 269 RVA: 0x000C8DD8 File Offset: 0x000C71D8
	public static method __m2mep@?L_OsDelete@@$$FYAHPEA_W@Z;

	// Token: 0x0400010E RID: 270 RVA: 0x000C8DC8 File Offset: 0x000C71C8
	public static method __m2mep@?L_OsSetFileSize@@$$FYAHPEAUL_HFILE__@@_K@Z;

	// Token: 0x0400010F RID: 271 RVA: 0x000C8DB8 File Offset: 0x000C71B8
	public static method __m2mep@?L_OsGetTempName@@$$FYAHPEA_W@Z;

	// Token: 0x04000110 RID: 272 RVA: 0x000C8DA8 File Offset: 0x000C71A8
	public static method __m2mep@?L_OsOpen@@$$FYAPEAUL_HFILE__@@PEA_WHHPEAX@Z;

	// Token: 0x04000111 RID: 273 RVA: 0x000C8D98 File Offset: 0x000C7198
	public static method __m2mep@?L_OsRead@@$$FYAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000112 RID: 274 RVA: 0x000C8D88 File Offset: 0x000C7188
	public static method __m2mep@?L_OsReadBig@@$$FYA_KPEAUL_HFILE__@@PEAE_KPEAX@Z;

	// Token: 0x04000113 RID: 275 RVA: 0x000C8D78 File Offset: 0x000C7178
	public static method __m2mep@?L_OsSeek@@$$FYA_JPEAUL_HFILE__@@_JHPEAX@Z;

	// Token: 0x04000114 RID: 276 RVA: 0x000C8D68 File Offset: 0x000C7168
	public static method __m2mep@?L_OsWrite@@$$FYAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000115 RID: 277 RVA: 0x000C8D58 File Offset: 0x000C7158
	public static method __m2mep@?L_OsWriteBig@@$$FYA_KPEAUL_HFILE__@@PEAE_KPEAX@Z;

	// Token: 0x04000116 RID: 278 RVA: 0x000C8D48 File Offset: 0x000C7148
	public static method __m2mep@?L_PutBitmapRowSegments@@$$FYAHPEAU_BITMAPHANDLE@@PEAEHHPEAIIH@Z;

	// Token: 0x04000117 RID: 279 RVA: 0x000C8D38 File Offset: 0x000C7138
	public static method __m2mep@?L_RedirectedClose@@$$FYAHPEAUL_HFILE__@@@Z;

	// Token: 0x04000118 RID: 280 RVA: 0x000C8D28 File Offset: 0x000C7128
	public static method __m2mep@?L_RedirectedOpen@@$$FYAPEAUL_HFILE__@@PEA_WHH@Z;

	// Token: 0x04000119 RID: 281 RVA: 0x000C8D18 File Offset: 0x000C7118
	public static method __m2mep@?L_RedirectedRead@@$$FYAIPEAUL_HFILE__@@PEAEI@Z;

	// Token: 0x0400011A RID: 282 RVA: 0x000C8D08 File Offset: 0x000C7108
	public static method __m2mep@?L_RedirectedReadBig@@$$FYA_KPEAUL_HFILE__@@PEAE_K@Z;

	// Token: 0x0400011B RID: 283 RVA: 0x000C8CF8 File Offset: 0x000C70F8
	public static method __m2mep@?L_RedirectedSeek@@$$FYA_JPEAUL_HFILE__@@_JH@Z;

	// Token: 0x0400011C RID: 284 RVA: 0x000C8CE8 File Offset: 0x000C70E8
	public static method __m2mep@?L_RedirectedWrite@@$$FYAIPEAUL_HFILE__@@PEAEI@Z;

	// Token: 0x0400011D RID: 285 RVA: 0x000C8CD8 File Offset: 0x000C70D8
	public static method __m2mep@?L_RedirectedWriteBig@@$$FYA_KPEAUL_HFILE__@@PEAE_K@Z;

	// Token: 0x0400011E RID: 286 RVA: 0x000C8CC8 File Offset: 0x000C70C8
	public static method __m2mep@?L_CopyFile@@$$FYAHPEA_W0H@Z;

	// Token: 0x0400011F RID: 287 RVA: 0x000C8CB8 File Offset: 0x000C70B8
	public static method __m2mep@?L_OsGetLastError@@$$FYAHH@Z;

	// Token: 0x04000120 RID: 288 RVA: 0x000C8CA8 File Offset: 0x000C70A8
	public static method __m2mep@?L_ResampleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000121 RID: 289 RVA: 0x000C8C98 File Offset: 0x000C7098
	public static method __m2mep@?L_ResampleBitmapInt@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000122 RID: 290 RVA: 0x000C8C88 File Offset: 0x000C7088
	public static method __m2mep@?L_BicubicResampleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000123 RID: 291 RVA: 0x000C8C78 File Offset: 0x000C7078
	public static method __m2mep@?L_BicubicResampleBitmapInt@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000124 RID: 292 RVA: 0x000C8C68 File Offset: 0x000C7068
	public static method __m2mep@?L_RotateBuffer90@@$$FYAHPEAE0HIII@Z;

	// Token: 0x04000125 RID: 293 RVA: 0x000C8C58 File Offset: 0x000C7058
	public static method __m2mep@?L_RotateBuffer180@@$$FYAHPEAE0III@Z;

	// Token: 0x04000126 RID: 294 RVA: 0x000C8C48 File Offset: 0x000C7048
	public static method __m2mep@?L_TrimBitmapHeap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000127 RID: 295 RVA: 0x000C8C38 File Offset: 0x000C7038
	public static method __m2mep@?L_SetDefaultXResolution@@$$FYAHH@Z;

	// Token: 0x04000128 RID: 296 RVA: 0x000C8C28 File Offset: 0x000C7028
	public static method __m2mep@?L_SetDefaultYResolution@@$$FYAHH@Z;

	// Token: 0x04000129 RID: 297 RVA: 0x000C8C18 File Offset: 0x000C7018
	public static method __m2mep@?L_SetPaletteEntries@@$$FYAIPEAUHPALETTE__@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x0400012A RID: 298 RVA: 0x000C8C08 File Offset: 0x000C7008
	public static method __m2mep@?L_SinValue@@$$FYAHH@Z;

	// Token: 0x0400012B RID: 299 RVA: 0x000C8BF8 File Offset: 0x000C6FF8
	public static method __m2mep@?L_SQRT@@$$FYAII@Z;

	// Token: 0x0400012C RID: 300 RVA: 0x000C8BE8 File Offset: 0x000C6FE8
	public static method __m2mep@?L_StartDitheringExt@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@IHPEAI@Z;

	// Token: 0x0400012D RID: 301 RVA: 0x000C8BD8 File Offset: 0x000C6FD8
	public static method __m2mep@?L_ReverseGetResizedScanLine@@$$FYAXHIHHHHPEAE0HHH@Z;

	// Token: 0x0400012E RID: 302 RVA: 0x000C8BC8 File Offset: 0x000C6FC8
	public static method __m2mep@?L_GetResizedScanLine@@$$FYAXHIHHHHPEAE0HHH@Z;

	// Token: 0x0400012F RID: 303 RVA: 0x000C8BB8 File Offset: 0x000C6FB8
	public static method __m2mep@?L_IsGrayScalePalette@@$$FYAHPEAUtagRGBQUAD@@I@Z;

	// Token: 0x04000130 RID: 304 RVA: 0x000C8BA8 File Offset: 0x000C6FA8
	public static method __m2mep@?L_RotateBitmap90@@$$FYAHPEAU_BITMAPHANDLE@@HHH@Z;

	// Token: 0x04000131 RID: 305 RVA: 0x000C8B98 File Offset: 0x000C6F98
	public static method __m2mep@?L_GetDefaultDithering@@$$FYAIXZ;

	// Token: 0x04000132 RID: 306 RVA: 0x000C8B88 File Offset: 0x000C6F88
	public static method __m2mep@?L_StartRedirectToBuffer@@$$FYAHPEAPEAXPEAPEAUL_HFILE__@@IPEAE_K@Z;

	// Token: 0x04000133 RID: 307 RVA: 0x000C8B78 File Offset: 0x000C6F78
	public static method __m2mep@?L_StopRedirectToBuffer@@$$FYAHPEAXPEAPEAEPEA_K@Z;

	// Token: 0x04000134 RID: 308 RVA: 0x000C8B68 File Offset: 0x000C6F68
	public static method __m2mep@?L_UpdateBitmapSize@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000135 RID: 309 RVA: 0x000C8B58 File Offset: 0x000C6F58
	public static method __m2mep@?L_CreateBitmapListOptPal@@$$FYAHPEAUHBITMAPLIST__@@PEAUtagRGBQUAD@@PEAIPEAPEAIPEAH@Z;

	// Token: 0x04000136 RID: 310 RVA: 0x000C8B48 File Offset: 0x000C6F48
	public static method __m2mep@?L_TlsAlloc@@$$FYAIXZ;

	// Token: 0x04000137 RID: 311 RVA: 0x000C8B38 File Offset: 0x000C6F38
	public static method __m2mep@?L_TlsSetValue@@$$FYAHIPEAX@Z;

	// Token: 0x04000138 RID: 312 RVA: 0x000C8B28 File Offset: 0x000C6F28
	public static method __m2mep@?L_TlsGetValue@@$$FYAPEAXI@Z;

	// Token: 0x04000139 RID: 313 RVA: 0x000C8B18 File Offset: 0x000C6F18
	public static method __m2mep@?L_TlsFree@@$$FYAHI@Z;

	// Token: 0x0400013A RID: 314 RVA: 0x000C8B08 File Offset: 0x000C6F08
	public static method __m2mep@?L_DeleteLeadRgn@@$$FYAHPEAX@Z;

	// Token: 0x0400013B RID: 315 RVA: 0x000C8AF8 File Offset: 0x000C6EF8
	public static method __m2mep@?L_KrnSizeBitmapRgn@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x0400013C RID: 316 RVA: 0x000C8AE8 File Offset: 0x000C6EE8
	public static method __m2mep@?L_GetDisDispatch@@$$FYAHPEAX@Z;

	// Token: 0x0400013D RID: 317 RVA: 0x000C8AD8 File Offset: 0x000C6ED8
	public static method __m2mep@?L_SetDisDispatch@@$$FYAHPEAX@Z;

	// Token: 0x0400013E RID: 318 RVA: 0x000C8AC8 File Offset: 0x000C6EC8
	public static method __m2mep@?L_ResetDisDispatch@@$$FYAXXZ;

	// Token: 0x0400013F RID: 319 RVA: 0x000C8AB8 File Offset: 0x000C6EB8
	public static method __m2mep@?L_SetRowAlphaValues@@$$FYAXHPEAEIG@Z;

	// Token: 0x04000140 RID: 320 RVA: 0x000C8AA8 File Offset: 0x000C6EA8
	public static method __m2mep@?L_ConvertToPremultipliedAlpha@@$$FYAXHPEAEI@Z;

	// Token: 0x04000141 RID: 321 RVA: 0x000C8A98 File Offset: 0x000C6E98
	public static method __m2mep@?L_ConvertFromPremultipliedAlpha@@$$FYAXHPEAEI@Z;

	// Token: 0x04000142 RID: 322 RVA: 0x000C8A88 File Offset: 0x000C6E88
	public static method __m2mep@?L_AccessBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000143 RID: 323 RVA: 0x000C8A78 File Offset: 0x000C6E78
	public static method __m2mep@?L_AllocateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000144 RID: 324 RVA: 0x000C8A68 File Offset: 0x000C6E68
	public static method __m2mep@?L_ChangeBitmapHeight@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000145 RID: 325 RVA: 0x000C8A58 File Offset: 0x000C6E58
	public static method __m2mep@?L_ChangeBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@0IH@Z;

	// Token: 0x04000146 RID: 326 RVA: 0x000C8A48 File Offset: 0x000C6E48
	public static method __m2mep@?L_ChangeFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x04000147 RID: 327 RVA: 0x000C8A38 File Offset: 0x000C6E38
	public static method __m2mep@?L_ChangeToDIB@@$$FYAPEAXPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000148 RID: 328 RVA: 0x000C8A28 File Offset: 0x000C6E28
	public static method __m2mep@?L_ClearBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000149 RID: 329 RVA: 0x000C8A18 File Offset: 0x000C6E18
	public static method __m2mep@?L_ClearNegativePixels@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400014A RID: 330 RVA: 0x000C8A08 File Offset: 0x000C6E08
	public static method __m2mep@?L_ColorResBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0IHIPEAUtagRGBQUAD@@PEAUHPALETTE__@@IP6AH0PEAEHPEAX@Z4@Z;

	// Token: 0x0400014B RID: 331 RVA: 0x000C89F8 File Offset: 0x000C6DF8
	public static method __m2mep@?L_ColorResBitmapList@@$$FYAHPEAUHBITMAPLIST__@@HIPEAUtagRGBQUAD@@PEAUHPALETTE__@@I@Z;

	// Token: 0x0400014C RID: 332 RVA: 0x000C89E8 File Offset: 0x000C6DE8
	public static method __m2mep@?L_ColorResBitmapListExt@@$$FYAHPEAUHBITMAPLIST__@@HIPEAUtagRGBQUAD@@PEAUHPALETTE__@@IP6AHPEAU_BITMAPHANDLE@@PEAEIIHPEAX@Z5@Z;

	// Token: 0x0400014D RID: 333 RVA: 0x000C89D8 File Offset: 0x000C6DD8
	public static method __m2mep@?L_CompressRow@@$$FYAHPEAGPEAEHH@Z;

	// Token: 0x0400014E RID: 334 RVA: 0x000C89C8 File Offset: 0x000C6DC8
	public static method __m2mep@?L_CompressRows@@$$FYAHPEAGPEAEII@Z;

	// Token: 0x0400014F RID: 335 RVA: 0x000C89B8 File Offset: 0x000C6DB8
	public static method __m2mep@?L_ConvertBuffer@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1@Z;

	// Token: 0x04000150 RID: 336 RVA: 0x000C89A8 File Offset: 0x000C6DA8
	public static method __m2mep@?L_ConvertBufferExt@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1IHH@Z;

	// Token: 0x04000151 RID: 337 RVA: 0x000C8998 File Offset: 0x000C6D98
	public static method __m2mep@?L_ConvertBufferExt2@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1PEAUtagL_RGBQUAD16@@2IHH@Z;

	// Token: 0x04000152 RID: 338 RVA: 0x000C8988 File Offset: 0x000C6D88
	public static method __m2mep@?L_ConvertBufferExt3@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1PEAUtagL_RGBQUAD16@@2IHHK@Z;

	// Token: 0x04000153 RID: 339 RVA: 0x000C8978 File Offset: 0x000C6D78
	public static method __m2mep@?L_ConvertFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAUtagBITMAPINFO@@PEAE@Z;

	// Token: 0x04000154 RID: 340 RVA: 0x000C8968 File Offset: 0x000C6D68
	public static method __m2mep@?L_ConvertToDIB@@$$FYAPEAXPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000155 RID: 341 RVA: 0x000C8958 File Offset: 0x000C6D58
	public static method __m2mep@?L_CopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000156 RID: 342 RVA: 0x000C8948 File Offset: 0x000C6D48
	public static method __m2mep@?L_CopyBitmap2@@$$FYAHPEAU_BITMAPHANDLE@@0II@Z;

	// Token: 0x04000157 RID: 343 RVA: 0x000C8938 File Offset: 0x000C6D38
	public static method __m2mep@?L_CopyBitmapData@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x04000158 RID: 344 RVA: 0x000C8928 File Offset: 0x000C6D28
	public static method __m2mep@?L_CopyBitmapHandle@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000159 RID: 345 RVA: 0x000C8918 File Offset: 0x000C6D18
	public static method __m2mep@?L_CopyBitmapListItems@@$$FYAHPEAPEAUHBITMAPLIST__@@PEAU1@II@Z;

	// Token: 0x0400015A RID: 346 RVA: 0x000C8908 File Offset: 0x000C6D08
	public static method __m2mep@?L_CopyBitmapRect@@$$FYAHPEAU_BITMAPHANDLE@@0IHHII@Z;

	// Token: 0x0400015B RID: 347 RVA: 0x000C88F8 File Offset: 0x000C6CF8
	public static method __m2mep@?L_CopyBitmapRect2@@$$FYAHPEAU_BITMAPHANDLE@@0IHHIII@Z;

	// Token: 0x0400015C RID: 348 RVA: 0x000C88E8 File Offset: 0x000C6CE8
	public static method __m2mep@?L_CreateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IIIIIIPEAUtagRGBQUAD@@IPEAE_K@Z;

	// Token: 0x0400015D RID: 349 RVA: 0x000C88D8 File Offset: 0x000C6CD8
	public static method __m2mep@?L_VersionInfo@@$$FYAHPEAU_VERSIONINFO@@I@Z;

	// Token: 0x0400015E RID: 350 RVA: 0x000C88C8 File Offset: 0x000C6CC8
	public static method __m2mep@?L_CreateBitmapList@@$$FYAHPEAPEAUHBITMAPLIST__@@@Z;

	// Token: 0x0400015F RID: 351 RVA: 0x000C88B8 File Offset: 0x000C6CB8
	public static method __m2mep@?L_CreateUserMatchTable@@$$FYAPEAIPEAUtagRGBQUAD@@I@Z;

	// Token: 0x04000160 RID: 352 RVA: 0x000C88A8 File Offset: 0x000C6CA8
	public static method __m2mep@?L_DefaultDithering@@$$FYAHI@Z;

	// Token: 0x04000161 RID: 353 RVA: 0x000C8898 File Offset: 0x000C6C98
	public static method __m2mep@?L_DeleteBitmapListItems@@$$FYAHPEAUHBITMAPLIST__@@II@Z;

	// Token: 0x04000162 RID: 354 RVA: 0x000C8888 File Offset: 0x000C6C88
	public static method __m2mep@?L_DestroyBitmapList@@$$FYAHPEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000163 RID: 355 RVA: 0x000C8878 File Offset: 0x000C6C78
	public static method __m2mep@?L_DitherLine@@$$FYAHPEAU_BITMAPHANDLE@@PEAE1@Z;

	// Token: 0x04000164 RID: 356 RVA: 0x000C8868 File Offset: 0x000C6C68
	public static method __m2mep@?L_CopyBitmapPalette@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x04000165 RID: 357 RVA: 0x000C8858 File Offset: 0x000C6C58
	public static method __m2mep@?L_DupBitmapPalette@@$$FYAPEAUHPALETTE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000166 RID: 358 RVA: 0x000C8848 File Offset: 0x000C6C48
	public static method __m2mep@?L_DupPalette@@$$FYAPEAUHPALETTE__@@PEAU1@@Z;

	// Token: 0x04000167 RID: 359 RVA: 0x000C8838 File Offset: 0x000C6C38
	public static method __m2mep@?L_ExpandRow@@$$FYAHPEAGPEAEIH@Z;

	// Token: 0x04000168 RID: 360 RVA: 0x000C8828 File Offset: 0x000C6C28
	public static method __m2mep@?L_ExpandRows@@$$FYAHPEAGPEAEII@Z;

	// Token: 0x04000169 RID: 361 RVA: 0x000C8818 File Offset: 0x000C6C18
	public static method __m2mep@?L_FillBitmap@@$$FYAHPEAU_BITMAPHANDLE@@K@Z;

	// Token: 0x0400016A RID: 362 RVA: 0x000C8808 File Offset: 0x000C6C08
	public static method __m2mep@?L_FillBitmap2@@$$FYAHPEAU_BITMAPHANDLE@@KE@Z;

	// Token: 0x0400016B RID: 363 RVA: 0x000C87F8 File Offset: 0x000C6BF8
	public static method __m2mep@?L_FlipBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400016C RID: 364 RVA: 0x000C87E8 File Offset: 0x000C6BE8
	public static method __m2mep@?L_FreeBitmap@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400016D RID: 365 RVA: 0x000C87D8 File Offset: 0x000C6BD8
	public static method __m2mep@?L_FreeUserMatchTable@@$$FYAHPEAI@Z;

	// Token: 0x0400016E RID: 366 RVA: 0x000C87C8 File Offset: 0x000C6BC8
	public static method __m2mep@?L_GetBitmapColors@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@@Z;

	// Token: 0x0400016F RID: 367 RVA: 0x000C87B8 File Offset: 0x000C6BB8
	public static method __m2mep@?L_GetBitmapListCount@@$$FYAHPEAUHBITMAPLIST__@@PEAI@Z;

	// Token: 0x04000170 RID: 368 RVA: 0x000C87A8 File Offset: 0x000C6BA8
	public static method __m2mep@?L_GetBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000171 RID: 369 RVA: 0x000C8798 File Offset: 0x000C6B98
	public static method __m2mep@?L_GetBitmapRow@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEH_K@Z;

	// Token: 0x04000172 RID: 370 RVA: 0x000C8788 File Offset: 0x000C6B88
	public static method __m2mep@?L_GetBitmapRowCol@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEHH_K@Z;

	// Token: 0x04000173 RID: 371 RVA: 0x000C8778 File Offset: 0x000C6B78
	public static method __m2mep@?L_GetBitmapRowColCompressed@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEPEAGHH_K@Z;

	// Token: 0x04000174 RID: 372 RVA: 0x000C8768 File Offset: 0x000C6B68
	public static method __m2mep@?L_GetBitmapRowCompressed@@$$FYAHPEAU_BITMAPHANDLE@@PEAEPEAGII@Z;

	// Token: 0x04000175 RID: 373 RVA: 0x000C8758 File Offset: 0x000C6B58
	public static method __m2mep@?L_GetFixedPalette@@$$FYAHPEAUtagRGBQUAD@@H@Z;

	// Token: 0x04000176 RID: 374 RVA: 0x000C8748 File Offset: 0x000C6B48
	public static method __m2mep@?L_GetPixelColor@@$$FYAKPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000177 RID: 375 RVA: 0x000C8738 File Offset: 0x000C6B38
	public static method __m2mep@?L_GetStatusCallBack@@$$FYAP6AHHPEAX@ZPEAPEAX@Z;

	// Token: 0x04000178 RID: 376 RVA: 0x000C8728 File Offset: 0x000C6B28
	public static method __m2mep@?L_SetStatusCallBack@@$$FYAXP6AHHPEAX@Z0PEAP6AHH0@ZPEAPEAX@Z;

	// Token: 0x04000179 RID: 377 RVA: 0x000C8718 File Offset: 0x000C6B18
	public static method __m2mep@?L_SetAllocateBitmapCallback@@$$FYAXP6AHPEAU_ALLOCATEBITMAPCALLBACKDATA@@PEAX@Z1PEAP6AH01@ZPEAPEAX@Z;

	// Token: 0x0400017A RID: 378 RVA: 0x000C8708 File Offset: 0x000C6B08
	public static method __m2mep@?L_GetCopyStatusCallBack@@$$FYAP6AHHPEAX@ZPEAPEAX@Z;

	// Token: 0x0400017B RID: 379 RVA: 0x000C86F8 File Offset: 0x000C6AF8
	public static method __m2mep@?L_SetCopyStatusCallBack@@$$FYAXP6AHHPEAX@Z0PEAP6AHH0@ZPEAPEAX@Z;

	// Token: 0x0400017C RID: 380 RVA: 0x000C86E8 File Offset: 0x000C6AE8
	public static method __m2mep@?L_Gray32To16@@$$FYAXHPEAIPEAGIH_J2@Z;

	// Token: 0x0400017D RID: 381 RVA: 0x000C86D8 File Offset: 0x000C6AD8
	public static method __m2mep@?L_Gray32To8@@$$FYAXHPEAIPEAEIH_J2@Z;

	// Token: 0x0400017E RID: 382 RVA: 0x000C86C8 File Offset: 0x000C6AC8
	public static method __m2mep@?L_GrayScaleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400017F RID: 383 RVA: 0x000C86B8 File Offset: 0x000C6AB8
	public static method __m2mep@?L_InitBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IHHH@Z;

	// Token: 0x04000180 RID: 384 RVA: 0x000C86A8 File Offset: 0x000C6AA8
	public static method __m2mep@?L_InsertBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000181 RID: 385 RVA: 0x000C8698 File Offset: 0x000C6A98
	public static method __m2mep@?L_IsGrayScaleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000182 RID: 386 RVA: 0x000C8688 File Offset: 0x000C6A88
	public static method __m2mep@?L_IsSupportLocked@@$$FYAHI@Z;

	// Token: 0x04000183 RID: 387 RVA: 0x000C8678 File Offset: 0x000C6A78
	public static method __m2mep@?L_PointFromBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAH1@Z;

	// Token: 0x04000184 RID: 388 RVA: 0x000C8668 File Offset: 0x000C6A68
	public static method __m2mep@?L_PointToBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAH1@Z;

	// Token: 0x04000185 RID: 389 RVA: 0x000C8658 File Offset: 0x000C6A58
	public static method __m2mep@?L_PutBitmapColors@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@@Z;

	// Token: 0x04000186 RID: 390 RVA: 0x000C8648 File Offset: 0x000C6A48
	public static method __m2mep@?L_PutBitmapRow@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEH_K@Z;

	// Token: 0x04000187 RID: 391 RVA: 0x000C8638 File Offset: 0x000C6A38
	public static method __m2mep@?L_PutBitmapRowCol@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEHH_K@Z;

	// Token: 0x04000188 RID: 392 RVA: 0x000C8628 File Offset: 0x000C6A28
	public static method __m2mep@?L_PutBitmapRowColCompressed@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEPEAGHHI@Z;

	// Token: 0x04000189 RID: 393 RVA: 0x000C8618 File Offset: 0x000C6A18
	public static method __m2mep@?L_PutBitmapRowCompressed@@$$FYAHPEAU_BITMAPHANDLE@@PEAEPEAGII@Z;

	// Token: 0x0400018A RID: 394 RVA: 0x000C8608 File Offset: 0x000C6A08
	public static method __m2mep@?L_PutPixelColor@@$$FYAHPEAU_BITMAPHANDLE@@HHK@Z;

	// Token: 0x0400018B RID: 395 RVA: 0x000C85F8 File Offset: 0x000C69F8
	public static method __m2mep@?L_RectFromBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAUtagRECT@@@Z;

	// Token: 0x0400018C RID: 396 RVA: 0x000C85E8 File Offset: 0x000C69E8
	public static method __m2mep@?L_RectToBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAUtagRECT@@@Z;

	// Token: 0x0400018D RID: 397 RVA: 0x000C85D8 File Offset: 0x000C69D8
	public static method __m2mep@?L_RedirectIO@@$$FYAXP6APEAUL_HFILE__@@PEA_WHHPEAX@ZP6AIPEAU1@PEAEI1@Z5P6A_J3_JH1@ZP6AH31@Z1@Z;

	// Token: 0x0400018E RID: 398 RVA: 0x000C85C8 File Offset: 0x000C69C8
	public static method __m2mep@?L_ReleaseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400018F RID: 399 RVA: 0x000C85B8 File Offset: 0x000C69B8
	public static method __m2mep@?L_RemoveBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000190 RID: 400 RVA: 0x000C85A8 File Offset: 0x000C69A8
	public static method __m2mep@?L_ReplaceBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@1I@Z;

	// Token: 0x04000191 RID: 401 RVA: 0x000C8598 File Offset: 0x000C6998
	public static method __m2mep@?L_Resize@@$$FYAHPEAEHHPEAH1PEAX@Z;

	// Token: 0x04000192 RID: 402 RVA: 0x000C8588 File Offset: 0x000C6988
	public static method __m2mep@?L_ResizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000193 RID: 403 RVA: 0x000C8578 File Offset: 0x000C6978
	public static method __m2mep@?L_ReverseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000194 RID: 404 RVA: 0x000C8568 File Offset: 0x000C6968
	public static method __m2mep@?L_RotateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HIK@Z;

	// Token: 0x04000195 RID: 405 RVA: 0x000C8558 File Offset: 0x000C6958
	public static method __m2mep@?L_RotateBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000196 RID: 406 RVA: 0x000C8548 File Offset: 0x000C6948
	public static method __m2mep@?L_SetBitmapDataPointer@@$$FYAHPEAU_BITMAPHANDLE@@PEAE_K@Z;

	// Token: 0x04000197 RID: 407 RVA: 0x000C8538 File Offset: 0x000C6938
	public static method __m2mep@?L_SetBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000198 RID: 408 RVA: 0x000C8528 File Offset: 0x000C6928
	public static method __m2mep@?L_SetUserMatchTable@@$$FYAPEAIPEAI@Z;

	// Token: 0x04000199 RID: 409 RVA: 0x000C8518 File Offset: 0x000C6918
	public static method __m2mep@?L_SizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHI@Z;

	// Token: 0x0400019A RID: 410 RVA: 0x000C8508 File Offset: 0x000C6908
	public static method __m2mep@?L_StartDithering@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@I@Z;

	// Token: 0x0400019B RID: 411 RVA: 0x000C84F8 File Offset: 0x000C68F8
	public static method __m2mep@?L_StartResize@@$$FYAHHHHHPEAPEAX@Z;

	// Token: 0x0400019C RID: 412 RVA: 0x000C84E8 File Offset: 0x000C68E8
	public static method __m2mep@?L_StopDithering@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400019D RID: 413 RVA: 0x000C84D8 File Offset: 0x000C68D8
	public static method __m2mep@?L_StopResize@@$$FYAHPEAX@Z;

	// Token: 0x0400019E RID: 414 RVA: 0x000C84C8 File Offset: 0x000C68C8
	public static method __m2mep@?L_TranslateBitmapColor@@$$FYAKPEAU_BITMAPHANDLE@@0K@Z;

	// Token: 0x0400019F RID: 415 RVA: 0x000C84B8 File Offset: 0x000C68B8
	public static method __m2mep@?L_ToggleBitmapCompression@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A0 RID: 416 RVA: 0x000C84A8 File Offset: 0x000C68A8
	public static method __m2mep@?L_TrimBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHII@Z;

	// Token: 0x040001A1 RID: 417 RVA: 0x000C8498 File Offset: 0x000C6898
	public static method __m2mep@?L_SetLicenseFile@@$$FYAHPEA_W0@Z;

	// Token: 0x040001A2 RID: 418 RVA: 0x000C8488 File Offset: 0x000C6888
	public static method __m2mep@?L_SetLicenseBuffer@@$$FYAHPEAE_JPEA_W@Z;

	// Token: 0x040001A3 RID: 419 RVA: 0x000C8478 File Offset: 0x000C6878
	public static method __m2mep@?L_KernelHasExpired@@$$FYAHXZ;

	// Token: 0x040001A4 RID: 420 RVA: 0x000C8468 File Offset: 0x000C6868
	public static method __m2mep@?L_IntInitLEADTOOLSData@@$$J0YAHPEAH00H@Z;

	// Token: 0x040001A5 RID: 421 RVA: 0x000C8458 File Offset: 0x000C6858
	public static method __m2mep@?L_FlipBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A6 RID: 422 RVA: 0x000C8448 File Offset: 0x000C6848
	public static method __m2mep@?L_ReverseBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A7 RID: 423 RVA: 0x000C8438 File Offset: 0x000C6838
	public static method __m2mep@?L_StartResizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAX@Z;

	// Token: 0x040001A8 RID: 424 RVA: 0x000C8428 File Offset: 0x000C6828
	public static method __m2mep@?L_GetResizedRowCol@@$$FYAHPEAXPEAEHH_K@Z;

	// Token: 0x040001A9 RID: 425 RVA: 0x000C8418 File Offset: 0x000C6818
	public static method __m2mep@?L_StopResizeBitmap@@$$FYAHPEAX@Z;

	// Token: 0x040001AA RID: 426 RVA: 0x000C8408 File Offset: 0x000C6808
	public static method __m2mep@?L_MoveBitmapListItems@@$$FYAHPEAPEAUHBITMAPLIST__@@PEAU1@II@Z;

	// Token: 0x040001AB RID: 427 RVA: 0x000C83F8 File Offset: 0x000C67F8
	public static method __m2mep@?L_ChangeBitmapCompression@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001AC RID: 428 RVA: 0x000C83E8 File Offset: 0x000C67E8
	public static method __m2mep@?L_GetPixelData@@$$FYAHPEAU_BITMAPHANDLE@@PEAXHH_K@Z;

	// Token: 0x040001AD RID: 429 RVA: 0x000C83D8 File Offset: 0x000C67D8
	public static method __m2mep@?L_PutPixelData@@$$FYAHPEAU_BITMAPHANDLE@@PEAXHH_K@Z;

	// Token: 0x040001AE RID: 430 RVA: 0x000C83C8 File Offset: 0x000C67C8
	public static method __m2mep@?L_SetDefaultMemoryType@@$$FYAHI@Z;

	// Token: 0x040001AF RID: 431 RVA: 0x000C83B8 File Offset: 0x000C67B8
	public static method __m2mep@?L_GetDefaultMemoryType@@$$FYAHPEAI@Z;

	// Token: 0x040001B0 RID: 432 RVA: 0x000C83A8 File Offset: 0x000C67A8
	public static method __m2mep@?L_SetMemoryThresholds@@$$FYAHH_J0HHI@Z;

	// Token: 0x040001B1 RID: 433 RVA: 0x000C8398 File Offset: 0x000C6798
	public static method __m2mep@?L_GetMemoryThresholds@@$$FYAXPEAHPEA_J100@Z;

	// Token: 0x040001B2 RID: 434 RVA: 0x000C8388 File Offset: 0x000C6788
	public static method __m2mep@?L_SetBitmapMemoryInfo@@$$FYAHPEAU_BITMAPHANDLE@@I_JIIIII@Z;

	// Token: 0x040001B3 RID: 435 RVA: 0x000C8378 File Offset: 0x000C6778
	public static method __m2mep@?L_GetBitmapMemoryInfo@@$$FYAHPEAU_BITMAPHANDLE@@PEAIPEA_J1111@Z;

	// Token: 0x040001B4 RID: 436 RVA: 0x000C8368 File Offset: 0x000C6768
	public static method __m2mep@?L_SetTempDirectory@@$$FYAHPEA_W@Z;

	// Token: 0x040001B5 RID: 437 RVA: 0x000C8358 File Offset: 0x000C6758
	public static method __m2mep@?L_GetTempDirectory@@$$FYAHPEA_W_K@Z;

	// Token: 0x040001B6 RID: 438 RVA: 0x000C8348 File Offset: 0x000C6748
	public static method __m2mep@?L_SetBitmapPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUHPALETTE__@@@Z;

	// Token: 0x040001B7 RID: 439 RVA: 0x000C8338 File Offset: 0x000C6738
	public static method __m2mep@?L_ScrambleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHHII@Z;

	// Token: 0x040001B8 RID: 440 RVA: 0x000C8328 File Offset: 0x000C6728
	public static method __m2mep@?L_CombineBitmapWarp@@$$FYAHPEAU_BITMAPHANDLE@@QEAUtagPOINT@@0U2@HHI@Z;

	// Token: 0x040001B9 RID: 441 RVA: 0x000C8318 File Offset: 0x000C6718
	public static method __m2mep@?L_SetOverlayBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H0I@Z;

	// Token: 0x040001BA RID: 442 RVA: 0x000C8308 File Offset: 0x000C6708
	public static method __m2mep@?L_GetOverlayBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H0II@Z;

	// Token: 0x040001BB RID: 443 RVA: 0x000C82F8 File Offset: 0x000C66F8
	public static method __m2mep@?L_SetOverlayAttributes@@$$FYAHPEAU_BITMAPHANDLE@@HPEAU_OVERLAYATTRIBUTES@@I@Z;

	// Token: 0x040001BC RID: 444 RVA: 0x000C82E8 File Offset: 0x000C66E8
	public static method __m2mep@?L_GetOverlayAttributes@@$$FYAHPEAU_BITMAPHANDLE@@HPEAU_OVERLAYATTRIBUTES@@II@Z;

	// Token: 0x040001BD RID: 445 RVA: 0x000C82D8 File Offset: 0x000C66D8
	public static method __m2mep@?L_UpdateBitmapOverlayBits@@$$FYAHPEAU_BITMAPHANDLE@@HI@Z;

	// Token: 0x040001BE RID: 446 RVA: 0x000C82C8 File Offset: 0x000C66C8
	public static method __m2mep@?L_GetOverlayCount@@$$FYAHPEAU_BITMAPHANDLE@@PEAII@Z;

	// Token: 0x040001BF RID: 447 RVA: 0x000C82B8 File Offset: 0x000C66B8
	public static method __m2mep@?L_CreateLeadDC@@$$FYAPEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001C0 RID: 448 RVA: 0x000C82A8 File Offset: 0x000C66A8
	public static method __m2mep@?L_DeleteLeadDC@@$$FYAHPEAUHDC__@@@Z;

	// Token: 0x040001C1 RID: 449 RVA: 0x000C8298 File Offset: 0x000C6698
	public static method __m2mep@?L_GetBitmapAlpha@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001C2 RID: 450 RVA: 0x000C8288 File Offset: 0x000C6688
	public static method __m2mep@?L_SetBitmapAlpha@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x040001C3 RID: 451 RVA: 0x000C8278 File Offset: 0x000C6678
	public static method __m2mep@?L_SetBitmapAlphaValues@@$$FYAHPEAU_BITMAPHANDLE@@G@Z;

	// Token: 0x040001C4 RID: 452 RVA: 0x000C8268 File Offset: 0x000C6668
	public static method __m2mep@?L_ShearBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHK@Z;

	// Token: 0x040001C5 RID: 453 RVA: 0x000C8258 File Offset: 0x000C6658
	public static method __m2mep@?L_HasExpired@@$$FYAHXZ;

	// Token: 0x040001C6 RID: 454 RVA: 0x000C8248 File Offset: 0x000C6648
	public static method __m2mep@?L_SkipPath@@$$FYAPEB_WPEB_W@Z;

	// Token: 0x040001C7 RID: 455 RVA: 0x000C8238 File Offset: 0x000C6638
	public static method __m2mep@?L_IsMissingFile@@$$FYAHPEB_W@Z;

	// Token: 0x040001C8 RID: 456 RVA: 0x000C8228 File Offset: 0x000C6628
	public static method __m2mep@?L_CombineBitmapKrn@@$$FYAHPEAU_BITMAPHANDLE@@HHHH0HHI@Z;

	// Token: 0x040001C9 RID: 457 RVA: 0x000C8218 File Offset: 0x000C6618
	public static method __m2mep@?L_IntGetMinMaxValGray@@$$FYAHPEAU_BITMAPHANDLE@@PEA_J1@Z;

	// Token: 0x040001CA RID: 458 RVA: 0x000C8208 File Offset: 0x000C6608
	public static method __m2mep@?L_IntCheckShutdown@@$$FYAHXZ;

	// Token: 0x040001CB RID: 459 RVA: 0x000C81F8 File Offset: 0x000C65F8
	public static method __m2mep@?L_IntShutdown2@@$$FYAXI@Z;

	// Token: 0x040001CC RID: 460 RVA: 0x000C81E8 File Offset: 0x000C65E8
	public static method __m2mep@?L_AllocHugeMemory@@$$FYAPEAUtagHugeMemoryHandle@@I@Z;

	// Token: 0x040001CD RID: 461 RVA: 0x000C81D8 File Offset: 0x000C65D8
	public static method __m2mep@?L_FreeHugeMemory@@$$FYAXPEAUtagHugeMemoryHandle@@@Z;

	// Token: 0x040001CE RID: 462 RVA: 0x000C81C8 File Offset: 0x000C65C8
	public static method __m2mep@?L_AccessHugeMemory@@$$FYAHPEAUtagHugeMemoryHandle@@PEAPEAXII@Z;

	// Token: 0x040001CF RID: 463 RVA: 0x000C81B8 File Offset: 0x000C65B8
	public static method __m2mep@?L_ZeroHugeMemory@@$$FYAHPEAUtagHugeMemoryHandle@@II@Z;

	// Token: 0x040001D0 RID: 464 RVA: 0x000C81A8 File Offset: 0x000C65A8
	public static method __m2mep@?L_DuplicateLUT@@$$FYAHPEFAPEAUtagRGBQUAD@@PEFAIPEFAPEAUtagL_RGBQUAD16@@1I@Z;

	// Token: 0x040001D1 RID: 465 RVA: 0x000C8198 File Offset: 0x000C6598
	public static method __m2mep@?L_IsBitmapLUTLengthValid@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001D2 RID: 466 RVA: 0x000C8188 File Offset: 0x000C6588
	public static method __m2mep@?L_GetLUT16@@$$FYAPEAUtagL_RGBQUAD16@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001D3 RID: 467 RVA: 0x000C8178 File Offset: 0x000C6578
	public static method __m2mep@?L_BitmapHasMeaningfulAlpha@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001D4 RID: 468 RVA: 0x000C8168 File Offset: 0x000C6568
	public static method __m2mep@?L_IntBeginCopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0IPEAI@Z;

	// Token: 0x040001D5 RID: 469 RVA: 0x000C8158 File Offset: 0x000C6558
	public static method __m2mep@?L_IntEndCopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040001D6 RID: 470 RVA: 0x000C8148 File Offset: 0x000C6548
	public static method __m2mep@?L_IntCopyBitmapAccess@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001D7 RID: 471 RVA: 0x000C8138 File Offset: 0x000C6538
	public static method __m2mep@?L_IntAccessBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAH@Z;

	// Token: 0x040001D8 RID: 472 RVA: 0x000C8128 File Offset: 0x000C6528
	public static method __m2mep@?L_IntReleaseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x040001D9 RID: 473 RVA: 0x000C8118 File Offset: 0x000C6518
	public static method __m2mep@?L_StartResizeBitmap2@@$$J0YAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAXHH@Z;

	// Token: 0x040001DA RID: 474 RVA: 0x000C8108 File Offset: 0x000C6508
	public static method __m2mep@?L_InitBitmapWithCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@IHHHQEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DB RID: 475 RVA: 0x000C80F8 File Offset: 0x000C64F8
	public static method __m2mep@?L_CreateBitmapWithCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@IIIIIIPEAUtagRGBQUAD@@IPEAE_KQEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DC RID: 476 RVA: 0x000C80E8 File Offset: 0x000C64E8
	public static method __m2mep@?L_SetBitmapDataCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@QEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DD RID: 477 RVA: 0x000C80D8 File Offset: 0x000C64D8
	public static method __m2mep@?L_GetBitmapDataCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DE RID: 478 RVA: 0x000C80C8 File Offset: 0x000C64C8
	public static method __m2mep@?L_IntResizeBitmap@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001DF RID: 479 RVA: 0x000C80B8 File Offset: 0x000C64B8
	public static method __m2mep@?L_PadPixelData@@$$J0YAHPEAEHHHHH@Z;

	// Token: 0x040001E0 RID: 480 RVA: 0x000C80A8 File Offset: 0x000C64A8
	public static method __m2mep@?L_WriteEvent@@$$J0YAXPEB_WW4L_EVENT_LEVEL@@@Z;

	// Token: 0x040001E1 RID: 481 RVA: 0x00058D88 File Offset: 0x00057188
	internal static $ArrayType$$$BY0BH@$$CB_W ??_C@_1CO@NNCEJNGL@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAd?$AAe?$AAc?$AAI?$AAn?$AAf?$AAo?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x040001E2 RID: 482 RVA: 0x000CA018 File Offset: 0x000C8418
	public static method __m2mep@??$L_SetMemory@_W@LT_Namespace@@$$FYAXPEA_WH_K@Z;

	// Token: 0x040001E3 RID: 483 RVA: 0x000CA008 File Offset: 0x000C8408
	public static method __m2mep@??$NewArray@_W@LT_Namespace@@$$FYAPEA_WHPEB_WPEA_W@Z;

	// Token: 0x040001E4 RID: 484 RVA: 0x000C9FF8 File Offset: 0x000C83F8
	public static method __m2mep@??$DeleteArray@_W@LT_Namespace@@$$FYAXHPEA_W0@Z;

	// Token: 0x040001E5 RID: 485 RVA: 0x000C8098 File Offset: 0x000C6498
	public static method __m2mep@?PtrToStringChars@@$$FYMPE$CB_WPE$ABVString@System@@@Z;

	// Token: 0x040001E6 RID: 486 RVA: 0x000C9FE8 File Offset: 0x000C83E8
	public static method __m2mep@??$L_SetMemory@U_BITMAPHANDLE@@@LT_Namespace@@$$FYAXPEAU_BITMAPHANDLE@@H_K@Z;

	// Token: 0x040001E7 RID: 487 RVA: 0x000C9FD8 File Offset: 0x000C83D8
	public static method __m2mep@??$L_SetMemory@U_STARTDECOMPRESSDATA@@@LT_Namespace@@$$FYAXPEAU_STARTDECOMPRESSDATA@@H_K@Z;

	// Token: 0x040001E8 RID: 488 RVA: 0x000C9FC8 File Offset: 0x000C83C8
	public static method __m2mep@??$L_SetMemory@UtagRGBQUAD@@@LT_Namespace@@$$FYAXPEAUtagRGBQUAD@@H_K@Z;

	// Token: 0x040001E9 RID: 489 RVA: 0x000C9FB8 File Offset: 0x000C83B8
	public static method __m2mep@??$L_SetMemory@I@LT_Namespace@@$$FYAXPEAIH_K@Z;

	// Token: 0x040001EA RID: 490 RVA: 0x00058DB8 File Offset: 0x000571B8
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@EEDOPHIL@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x040001EB RID: 491 RVA: 0x00058DF0 File Offset: 0x000571F0
	internal static $ArrayType$$$BY06$$CB_W ??_C@_1O@DCDBNKKO@?$AAS?$AAt?$AAr?$AAe?$AAa?$AAm?$AA?$AA@;

	// Token: 0x040001EC RID: 492 RVA: 0x000C8088 File Offset: 0x000C6488
	public static method __m2mep@??0RasterStreamRedirectThunk@LM_Namespace@@$$FQEAM@PE$AAVRasterStreamRedirects@Internal@Leadtools@@@Z;

	// Token: 0x040001ED RID: 493 RVA: 0x000C8078 File Offset: 0x000C6478
	public static method __m2mep@??1?$Callback2DelegateThunk@VRasterStreamRedirects@Internal@Leadtools@@@LM_Namespace@@$$FQEAA@XZ;

	// Token: 0x040001EE RID: 494 RVA: 0x000C8068 File Offset: 0x000C6468
	public static method __m2mep@??0RasterCodecsOverlayThunk@Codecs@Leadtools@@$$FQEAM@PE$AAVRasterCodecs@12@@Z;

	// Token: 0x040001EF RID: 495 RVA: 0x000C8058 File Offset: 0x000C6458
	public static method __m2mep@??1?$Callback2DelegateThunk@VRasterCodecs@Codecs@Leadtools@@@LM_Namespace@@$$FQEAA@XZ;

	// Token: 0x040001F0 RID: 496 RVA: 0x000C9FA8 File Offset: 0x000C83A8
	public static method __m2mep@??0RasterCompressDecompressThunk@Codecs@Leadtools@@$$FQEAM@PE$AAVRasterCodecs@12@@Z;

	// Token: 0x040001F1 RID: 497 RVA: 0x000C9F98 File Offset: 0x000C8398
	public static method __m2mep@??0RasterCodecsFeedLoadThunk@Codecs@Leadtools@@$$FQEAM@PE$AAVRasterCodecs@12@@Z;

	// Token: 0x040001F2 RID: 498 RVA: 0x000C9F88 File Offset: 0x000C8388
	public static method __m2mep@??0RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FQEAM@PE$AAVRasterCodecs@12@@Z;

	// Token: 0x040001F3 RID: 499 RVA: 0x000C9F78 File Offset: 0x000C8378
	public static method __m2mep@?Open@RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FSAPEAUL_HFILE__@@PEA_WHHPEAX@Z;

	// Token: 0x040001F4 RID: 500 RVA: 0x000C9F68 File Offset: 0x000C8368
	public static method __m2mep@?Read@RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FSAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x040001F5 RID: 501 RVA: 0x000C9F58 File Offset: 0x000C8358
	public static method __m2mep@?Write@RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FSAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x040001F6 RID: 502 RVA: 0x000C9F48 File Offset: 0x000C8348
	public static method __m2mep@?Seek@RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FSA_JPEAUL_HFILE__@@_JHPEAX@Z;

	// Token: 0x040001F7 RID: 503 RVA: 0x000C9F38 File Offset: 0x000C8338
	public static method __m2mep@?Close@RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FSAHPEAUL_HFILE__@@PEAX@Z;

	// Token: 0x040001F8 RID: 504 RVA: 0x000C9F28 File Offset: 0x000C8328
	public static method __m2mep@??0RasterCodecsThunk@Codecs@Leadtools@@$$FQEAM@PE$AAVRasterCodecs@12@@Z;

	// Token: 0x040001F9 RID: 505 RVA: 0x000CA0A8 File Offset: 0x000C84A8
	public static method __m2mep@?LoadInfoCallback@RasterCodecsThunk@Codecs@Leadtools@@$$FSAHPEAUL_HFILE__@@PEAU_LOADINFO@@PEAX@Z;

	// Token: 0x040001FA RID: 506 RVA: 0x000CA098 File Offset: 0x000C8498
	public static method __m2mep@?FileReadCallback@RasterCodecsThunk@Codecs@Leadtools@@$$FSAHPEAU_FILEINFO@@PEAU_BITMAPHANDLE@@PEAEIHHPEAX@Z;

	// Token: 0x040001FB RID: 507 RVA: 0x000CA078 File Offset: 0x000C8478
	public static method __m2mep@?FileSaveCallback@RasterCodecsThunk@Codecs@Leadtools@@$$FSAHPEAU_BITMAPHANDLE@@PEAEIIPEAX@Z;

	// Token: 0x040001FC RID: 508 RVA: 0x000C9F18 File Offset: 0x000C8318
	public static method __m2mep@?EnumMarkersCallback@RasterCodecsThunk@Codecs@Leadtools@@$$FSAHIIPEAEPEAXP6AHII01@Z1@Z;

	// Token: 0x040001FD RID: 509 RVA: 0x000CA068 File Offset: 0x000C8468
	public static method __m2mep@?EnumTagsCallback@RasterCodecsThunk@Codecs@Leadtools@@$$FSAHGGIPEAX@Z;

	// Token: 0x040001FE RID: 510 RVA: 0x000CA058 File Offset: 0x000C8458
	public static method __m2mep@?EnumGeoKeysCallback@RasterCodecsThunk@Codecs@Leadtools@@$$FSAHGGIPEAX0@Z;

	// Token: 0x040001FF RID: 511 RVA: 0x000C8048 File Offset: 0x000C6448
	public static method __m2mep@?TransformFileCallback@RasterCodecsThunk@Codecs@Leadtools@@$$FSAHIIPEAEPEAXIP6AHII01@Z1@Z;

	// Token: 0x04000200 RID: 512 RVA: 0x000C9F08 File Offset: 0x000C8308
	public static method __m2mep@?OverlayCallback@RasterCodecsOverlayThunk@Codecs@Leadtools@@$$FSAHPEAU_FILEOVERLAYCALLBACKDATA@@PEAX@Z;

	// Token: 0x04000201 RID: 513 RVA: 0x000C8038 File Offset: 0x000C6438
	public static method __m2mep@?CompBuffCallback@RasterCompressDecompressThunk@Codecs@Leadtools@@$$FSAHPEAU_BITMAPHANDLE@@PEAE_KPEAX@Z;

	// Token: 0x04000202 RID: 514 RVA: 0x000CA088 File Offset: 0x000C8488
	public static method __m2mep@?FeedLoadCallback@RasterCodecsFeedLoadThunk@Codecs@Leadtools@@$$FSAHPEAU_FILEINFO@@PEAU_BITMAPHANDLE@@PEAEIHHPEAX@Z;

	// Token: 0x04000203 RID: 515 RVA: 0x000CA048 File Offset: 0x000C8448
	public static method __m2mep@?Start@RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FQEAAXXZ;

	// Token: 0x04000204 RID: 516 RVA: 0x000C9EF8 File Offset: 0x000C82F8
	public static method __m2mep@?Stop@RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FQEAAXXZ;

	// Token: 0x04000205 RID: 517 RVA: 0x000C9EE8 File Offset: 0x000C82E8
	public static method __m2mep@??1RasterCodecsThunk@Codecs@Leadtools@@$$FQEAA@XZ;

	// Token: 0x04000206 RID: 518 RVA: 0x000C9ED8 File Offset: 0x000C82D8
	public static method __m2mep@??1RasterStreamRedirectThunk@LM_Namespace@@$$FQEAA@XZ;

	// Token: 0x04000207 RID: 519 RVA: 0x000C8028 File Offset: 0x000C6428
	public static method __m2mep@??0?$Callback2DelegateThunk@VRasterStreamRedirects@Internal@Leadtools@@@LM_Namespace@@$$FQEAM@PE$AAVRasterStreamRedirects@Internal@Leadtools@@@Z;

	// Token: 0x04000208 RID: 520 RVA: 0x000C8018 File Offset: 0x000C6418
	public static method __m2mep@??1?$gcroot@PE$AAVRasterStreamRedirects@Internal@Leadtools@@@@$$FQEAA@XZ;

	// Token: 0x04000209 RID: 521 RVA: 0x000C8008 File Offset: 0x000C6408
	public static method __m2mep@??0?$Callback2DelegateThunk@VRasterCodecs@Codecs@Leadtools@@@LM_Namespace@@$$FQEAM@PE$AAVRasterCodecs@Codecs@Leadtools@@@Z;

	// Token: 0x0400020A RID: 522 RVA: 0x000C7FF8 File Offset: 0x000C63F8
	public static method __m2mep@?Receiver@?$Callback2DelegateThunk@VRasterCodecs@Codecs@Leadtools@@@LM_Namespace@@$$FQEAMPE$AAVRasterCodecs@Codecs@Leadtools@@XZ;

	// Token: 0x0400020B RID: 523 RVA: 0x000C7FE8 File Offset: 0x000C63E8
	public static method __m2mep@?Thunk@?$Callback2DelegateThunk@VRasterCodecs@Codecs@Leadtools@@@LM_Namespace@@$$FSAPEAV12@PEAX@Z;

	// Token: 0x0400020C RID: 524 RVA: 0x000C7FD8 File Offset: 0x000C63D8
	public static method __m2mep@??1?$gcroot@PE$AAVRasterCodecs@Codecs@Leadtools@@@@$$FQEAA@XZ;

	// Token: 0x0400020D RID: 525 RVA: 0x000C9EC8 File Offset: 0x000C82C8
	public static method __m2mep@??0?$M2UM@UCodecsThumbnailOptions@Codecs@Leadtools@@U_THUMBOPTIONS@@@LM_Namespace@@$$FQEAM@PE$AAUCodecsThumbnailOptions@Codecs@Leadtools@@@Z;

	// Token: 0x0400020E RID: 526 RVA: 0x000C7FC8 File Offset: 0x000C63C8
	public static method __m2mep@?Get@?$M2UM@UCodecsThumbnailOptions@Codecs@Leadtools@@U_THUMBOPTIONS@@@LM_Namespace@@$$FQEAMPEAU_THUMBOPTIONS@@PE$AAUCodecsThumbnailOptions@Codecs@Leadtools@@@Z;

	// Token: 0x0400020F RID: 527 RVA: 0x000C7FB8 File Offset: 0x000C63B8
	public static method __m2mep@?Exit@?$M2UM@UCodecsThumbnailOptions@Codecs@Leadtools@@U_THUMBOPTIONS@@@LM_Namespace@@$$FQEAMXPE$AAUCodecsThumbnailOptions@Codecs@Leadtools@@@Z;

	// Token: 0x04000210 RID: 528 RVA: 0x000C7FA8 File Offset: 0x000C63A8
	public static method __m2mep@??0?$gcroot@PE$AAVRasterStreamRedirects@Internal@Leadtools@@@@$$FQEAM@PE$AAVRasterStreamRedirects@Internal@Leadtools@@@Z;

	// Token: 0x04000211 RID: 529 RVA: 0x000C7F98 File Offset: 0x000C6398
	public static method __m2mep@??0?$gcroot@PE$AAVRasterCodecs@Codecs@Leadtools@@@@$$FQEAM@PE$AAVRasterCodecs@Codecs@Leadtools@@@Z;

	// Token: 0x04000212 RID: 530 RVA: 0x000C7F88 File Offset: 0x000C6388
	public static method __m2mep@??B?$gcroot@PE$AAVRasterCodecs@Codecs@Leadtools@@@@$$FQEBMPE$AAVRasterCodecs@Codecs@Leadtools@@XZ;

	// Token: 0x04000213 RID: 531 RVA: 0x000C9EB8 File Offset: 0x000C82B8
	public static method __m2mep@??$NewSingle@U_FILEINFO@@@LT_Namespace@@$$FYAPEAU_FILEINFO@@HPEA_WPEAU1@@Z;

	// Token: 0x04000214 RID: 532 RVA: 0x000C9EA8 File Offset: 0x000C82A8
	public static method __m2mep@??$DeleteSingle@VRasterCodecsRedirectThunk@Codecs@Leadtools@@@LT_Namespace@@$$FYAXHPEA_WPEAVRasterCodecsRedirectThunk@Codecs@Leadtools@@@Z;

	// Token: 0x04000215 RID: 533 RVA: 0x000C9E98 File Offset: 0x000C8298
	public static method __m2mep@??$DeleteSingle@VRasterCodecsOverlayThunk@Codecs@Leadtools@@@LT_Namespace@@$$FYAXHPEA_WPEAVRasterCodecsOverlayThunk@Codecs@Leadtools@@@Z;

	// Token: 0x04000216 RID: 534 RVA: 0x000C9E88 File Offset: 0x000C8288
	public static method __m2mep@??$DeleteSingle@VRasterCompressDecompressThunk@Codecs@Leadtools@@@LT_Namespace@@$$FYAXHPEA_WPEAVRasterCompressDecompressThunk@Codecs@Leadtools@@@Z;

	// Token: 0x04000217 RID: 535 RVA: 0x000C9E78 File Offset: 0x000C8278
	public static method __m2mep@??$DeleteSingle@VRasterCodecsFeedLoadThunk@Codecs@Leadtools@@@LT_Namespace@@$$FYAXHPEA_WPEAVRasterCodecsFeedLoadThunk@Codecs@Leadtools@@@Z;

	// Token: 0x04000218 RID: 536 RVA: 0x000C9E68 File Offset: 0x000C8268
	public static method __m2mep@??$DeleteSingle@U_FILEINFO@@@LT_Namespace@@$$FYAXHPEA_WPEAU_FILEINFO@@@Z;

	// Token: 0x04000219 RID: 537 RVA: 0x000C9E58 File Offset: 0x000C8258
	public static method __m2mep@??$L_SetMemory@U_FILTERINFO@@@LT_Namespace@@$$FYAXPEAU_FILTERINFO@@H_K@Z;

	// Token: 0x0400021A RID: 538 RVA: 0x000C9E48 File Offset: 0x000C8248
	public static method __m2mep@??$NewArray@U_FILTERINFO@@@LT_Namespace@@$$FYAPEAU_FILTERINFO@@HPEB_WPEAU1@@Z;

	// Token: 0x0400021B RID: 539 RVA: 0x000C9E38 File Offset: 0x000C8238
	public static method __m2mep@??$DeleteArray@U_FILTERINFO@@@LT_Namespace@@$$FYAXHPEA_WPEAU_FILTERINFO@@@Z;

	// Token: 0x0400021C RID: 540 RVA: 0x000C9E28 File Offset: 0x000C8228
	public static method __m2mep@??$NewSingle@VRasterCodecsRedirectThunk@Codecs@Leadtools@@@LT_Namespace@@$$FYAPEAVRasterCodecsRedirectThunk@Codecs@Leadtools@@HPEA_WPEAV123@@Z;

	// Token: 0x0400021D RID: 541 RVA: 0x000C9E18 File Offset: 0x000C8218
	public static method __m2mep@??$L_SetMemory@U_FILEINFO@@@LT_Namespace@@$$FYAXPEAU_FILEINFO@@H_K@Z;

	// Token: 0x0400021E RID: 542 RVA: 0x000C9E08 File Offset: 0x000C8208
	public static method __m2mep@??$L_CopyMemory@U_FILEINFO@@U1@@LT_Namespace@@$$FYAXPEAU_FILEINFO@@PEBU1@_K@Z;

	// Token: 0x0400021F RID: 543 RVA: 0x000C9DF8 File Offset: 0x000C81F8
	public static method __m2mep@??$NewArray@E@LT_Namespace@@$$FYAPEAEHPEB_WPEAE@Z;

	// Token: 0x04000220 RID: 544 RVA: 0x000C9DE8 File Offset: 0x000C81E8
	public static method __m2mep@??$DeleteArray@E@LT_Namespace@@$$FYAXHPEA_WPEAE@Z;

	// Token: 0x04000221 RID: 545 RVA: 0x000C9DD8 File Offset: 0x000C81D8
	public static method __m2mep@??$L_CopyMemory@EE@LT_Namespace@@$$FYAXPEAEPEBE_K@Z;

	// Token: 0x04000222 RID: 546 RVA: 0x000C9DC8 File Offset: 0x000C81C8
	public static method __m2mep@??$NewArray@U_DIMENSION@@@LT_Namespace@@$$FYAPEAU_DIMENSION@@HPEB_WPEAU1@@Z;

	// Token: 0x04000223 RID: 547 RVA: 0x000C9DB8 File Offset: 0x000C81B8
	public static method __m2mep@??$DeleteArray@U_DIMENSION@@@LT_Namespace@@$$FYAXHPEA_WPEAU_DIMENSION@@@Z;

	// Token: 0x04000224 RID: 548 RVA: 0x000C9DA8 File Offset: 0x000C81A8
	public static method __m2mep@??$NewSingle@VRasterCodecsOverlayThunk@Codecs@Leadtools@@@LT_Namespace@@$$FYAPEAVRasterCodecsOverlayThunk@Codecs@Leadtools@@HPEA_WPEAV123@@Z;

	// Token: 0x04000225 RID: 549 RVA: 0x000C9D98 File Offset: 0x000C8198
	public static method __m2mep@??$NewSingle@VRasterCompressDecompressThunk@Codecs@Leadtools@@@LT_Namespace@@$$FYAPEAVRasterCompressDecompressThunk@Codecs@Leadtools@@HPEA_WPEAV123@@Z;

	// Token: 0x04000226 RID: 550 RVA: 0x000C9D88 File Offset: 0x000C8188
	public static method __m2mep@??$NewSingle@U_BITMAPHANDLE@@@LT_Namespace@@$$FYAPEAU_BITMAPHANDLE@@HPEA_WPEAU1@@Z;

	// Token: 0x04000227 RID: 551 RVA: 0x000C9D78 File Offset: 0x000C8178
	public static method __m2mep@??$DeleteSingle@U_BITMAPHANDLE@@@LT_Namespace@@$$FYAXHPEA_WPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000228 RID: 552 RVA: 0x000C9D68 File Offset: 0x000C8168
	public static method __m2mep@??$L_SetMemory@U_DECOMPRESSDATA@@@LT_Namespace@@$$FYAXPEAU_DECOMPRESSDATA@@H_K@Z;

	// Token: 0x04000229 RID: 553 RVA: 0x000C9D58 File Offset: 0x000C8158
	public static method __m2mep@??$NewSingle@VRasterCodecsFeedLoadThunk@Codecs@Leadtools@@@LT_Namespace@@$$FYAPEAVRasterCodecsFeedLoadThunk@Codecs@Leadtools@@HPEA_WPEAV123@@Z;

	// Token: 0x0400022A RID: 554 RVA: 0x000C9D48 File Offset: 0x000C8148
	public static method __m2mep@??$L_SetMemory@U_PCDINFO@@@LT_Namespace@@$$FYAXPEAU_PCDINFO@@H_K@Z;

	// Token: 0x0400022B RID: 555 RVA: 0x000C9D38 File Offset: 0x000C8138
	public static method __m2mep@??$L_SetMemory@U_LAYERINFO@@@LT_Namespace@@$$FYAXPEAU_LAYERINFO@@H_K@Z;

	// Token: 0x0400022C RID: 556 RVA: 0x000C9D28 File Offset: 0x000C8128
	public static method __m2mep@??$L_SetMemory@U_CHANNELINFO@@@LT_Namespace@@$$FYAXPEAU_CHANNELINFO@@H_K@Z;

	// Token: 0x0400022D RID: 557 RVA: 0x000C9D18 File Offset: 0x000C8118
	public static method __m2mep@??$NewArray@U_LAYERINFO@@@LT_Namespace@@$$FYAPEAU_LAYERINFO@@HPEB_WPEAU1@@Z;

	// Token: 0x0400022E RID: 558 RVA: 0x000C9D08 File Offset: 0x000C8108
	public static method __m2mep@??$DeleteArray@U_LAYERINFO@@@LT_Namespace@@$$FYAXHPEA_WPEAU_LAYERINFO@@@Z;

	// Token: 0x0400022F RID: 559 RVA: 0x000C9CF8 File Offset: 0x000C80F8
	public static method __m2mep@??$L_SetMemory@U_LOADFILEOPTION@@@LT_Namespace@@$$FYAXPEAU_LOADFILEOPTION@@H_K@Z;

	// Token: 0x04000230 RID: 560 RVA: 0x000C9CE8 File Offset: 0x000C80E8
	public static method __m2mep@??$L_SetMemory@U_SAVEFILEOPTION@@@LT_Namespace@@$$FYAXPEAU_SAVEFILEOPTION@@H_K@Z;

	// Token: 0x04000231 RID: 561 RVA: 0x000C9CD8 File Offset: 0x000C80D8
	public static method __m2mep@??$L_SetMemory@PEAU_BITMAPHANDLE@@@LT_Namespace@@$$FYAXPEAPEAU_BITMAPHANDLE@@H_K@Z;

	// Token: 0x04000232 RID: 562 RVA: 0x000C9CC8 File Offset: 0x000C80C8
	public static method __m2mep@??$NewArray@PEAU_BITMAPHANDLE@@@LT_Namespace@@$$FYAPEAPEAU_BITMAPHANDLE@@HPEB_WPEAPEAU1@@Z;

	// Token: 0x04000233 RID: 563 RVA: 0x000C9CB8 File Offset: 0x000C80B8
	public static method __m2mep@??$L_CopyMemory@U_BITMAPHANDLE@@E@LT_Namespace@@$$FYAXPEAU_BITMAPHANDLE@@PEBE_K@Z;

	// Token: 0x04000234 RID: 564 RVA: 0x000C9CA8 File Offset: 0x000C80A8
	public static method __m2mep@??$DeleteArray@PEAU_BITMAPHANDLE@@@LT_Namespace@@$$FYAXHPEA_WPEAPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000235 RID: 565 RVA: 0x000C9C98 File Offset: 0x000C8098
	public static method __m2mep@??$L_CopyMemory@EX@LT_Namespace@@$$FYAXPEAEPEBX_K@Z;

	// Token: 0x04000236 RID: 566 RVA: 0x000C9C88 File Offset: 0x000C8088
	public static method __m2mep@??$L_SetMemory@U_RASTERPDFINFO@@@LT_Namespace@@$$FYAXPEAU_RASTERPDFINFO@@H_K@Z;

	// Token: 0x04000237 RID: 567 RVA: 0x000C9C78 File Offset: 0x000C8078
	public static method __m2mep@??_GRasterCodecsRedirectThunk@Codecs@Leadtools@@$$FQEAAPEAXI@Z;

	// Token: 0x04000238 RID: 568 RVA: 0x000C9C68 File Offset: 0x000C8068
	public static method __m2mep@??_GRasterCodecsOverlayThunk@Codecs@Leadtools@@$$FQEAAPEAXI@Z;

	// Token: 0x04000239 RID: 569 RVA: 0x000C9C58 File Offset: 0x000C8058
	public static method __m2mep@??_GRasterCompressDecompressThunk@Codecs@Leadtools@@$$FQEAAPEAXI@Z;

	// Token: 0x0400023A RID: 570 RVA: 0x000C9C48 File Offset: 0x000C8048
	public static method __m2mep@??_GRasterCodecsFeedLoadThunk@Codecs@Leadtools@@$$FQEAAPEAXI@Z;

	// Token: 0x0400023B RID: 571 RVA: 0x000C9C38 File Offset: 0x000C8038
	public static method __m2mep@??1RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FQEAA@XZ;

	// Token: 0x0400023C RID: 572 RVA: 0x000C9C28 File Offset: 0x000C8028
	public static method __m2mep@??1RasterCodecsOverlayThunk@Codecs@Leadtools@@$$FQEAA@XZ;

	// Token: 0x0400023D RID: 573 RVA: 0x000C9C18 File Offset: 0x000C8018
	public static method __m2mep@??1RasterCompressDecompressThunk@Codecs@Leadtools@@$$FQEAA@XZ;

	// Token: 0x0400023E RID: 574 RVA: 0x000C9C08 File Offset: 0x000C8008
	public static method __m2mep@??1RasterCodecsFeedLoadThunk@Codecs@Leadtools@@$$FQEAA@XZ;

	// Token: 0x0400023F RID: 575 RVA: 0x0005A8A8 File Offset: 0x00058CA8
	public unsafe static int** __unep@?CompBuffCallback@RasterCompressDecompressThunk@Codecs@Leadtools@@$$FSAHPEAU_BITMAPHANDLE@@PEAE_KPEAX@Z;

	// Token: 0x04000240 RID: 576 RVA: 0x0005A8B0 File Offset: 0x00058CB0
	public unsafe static int** __unep@?TransformFileCallback@RasterCodecsThunk@Codecs@Leadtools@@$$FSAHIIPEAEPEAXIP6AHII01@Z1@Z;

	// Token: 0x04000241 RID: 577 RVA: 0x0005A8B8 File Offset: 0x00058CB8
	public unsafe static int** __unep@?OverlayCallback@RasterCodecsOverlayThunk@Codecs@Leadtools@@$$FSAHPEAU_FILEOVERLAYCALLBACKDATA@@PEAX@Z;

	// Token: 0x04000242 RID: 578 RVA: 0x0005A8C0 File Offset: 0x00058CC0
	public unsafe static int** __unep@?EnumMarkersCallback@RasterCodecsThunk@Codecs@Leadtools@@$$FSAHIIPEAEPEAXP6AHII01@Z1@Z;

	// Token: 0x04000243 RID: 579 RVA: 0x0005A8C8 File Offset: 0x00058CC8
	public unsafe static int** __unep@?Close@RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FSAHPEAUL_HFILE__@@PEAX@Z;

	// Token: 0x04000244 RID: 580 RVA: 0x0005A8D0 File Offset: 0x00058CD0
	public unsafe static int** __unep@?Seek@RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FSA_JPEAUL_HFILE__@@_JHPEAX@Z;

	// Token: 0x04000245 RID: 581 RVA: 0x0005A8D8 File Offset: 0x00058CD8
	public unsafe static int** __unep@?Write@RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FSAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000246 RID: 582 RVA: 0x0005A8E0 File Offset: 0x00058CE0
	public unsafe static int** __unep@?Read@RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FSAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000247 RID: 583 RVA: 0x0005A8E8 File Offset: 0x00058CE8
	public unsafe static int** __unep@?Open@RasterCodecsRedirectThunk@Codecs@Leadtools@@$$FSAPEAUL_HFILE__@@PEA_WHHPEAX@Z;

	// Token: 0x04000248 RID: 584 RVA: 0x0005A8F8 File Offset: 0x00058CF8
	public unsafe static int** __unep@?EnumGeoKeysCallback@RasterCodecsThunk@Codecs@Leadtools@@$$FSAHGGIPEAX0@Z;

	// Token: 0x04000249 RID: 585 RVA: 0x0005A900 File Offset: 0x00058D00
	public unsafe static int** __unep@?EnumTagsCallback@RasterCodecsThunk@Codecs@Leadtools@@$$FSAHGGIPEAX@Z;

	// Token: 0x0400024A RID: 586 RVA: 0x0005A8F0 File Offset: 0x00058CF0
	public unsafe static int** __unep@?FileSaveCallback@RasterCodecsThunk@Codecs@Leadtools@@$$FSAHPEAU_BITMAPHANDLE@@PEAEIIPEAX@Z;

	// Token: 0x0400024B RID: 587 RVA: 0x0005A910 File Offset: 0x00058D10
	public unsafe static int** __unep@?FeedLoadCallback@RasterCodecsFeedLoadThunk@Codecs@Leadtools@@$$FSAHPEAU_FILEINFO@@PEAU_BITMAPHANDLE@@PEAEIHHPEAX@Z;

	// Token: 0x0400024C RID: 588 RVA: 0x0005A908 File Offset: 0x00058D08
	public unsafe static int** __unep@?FileReadCallback@RasterCodecsThunk@Codecs@Leadtools@@$$FSAHPEAU_FILEINFO@@PEAU_BITMAPHANDLE@@PEAEIHHPEAX@Z;

	// Token: 0x0400024D RID: 589 RVA: 0x0005A918 File Offset: 0x00058D18
	public unsafe static int** __unep@?LoadInfoCallback@RasterCodecsThunk@Codecs@Leadtools@@$$FSAHPEAUL_HFILE__@@PEAU_LOADINFO@@PEAX@Z;

	// Token: 0x0400024E RID: 590 RVA: 0x00058E00 File Offset: 0x00057200
	internal static $ArrayType$$$BY0BJ@$$CB_W ??_C@_1DC@GKAKJDFP@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x0400024F RID: 591 RVA: 0x000C9BF8 File Offset: 0x000C7FF8
	public static method __m2mep@??$L_SetMemory@D@LT_Namespace@@$$FYAXPEADH_K@Z;

	// Token: 0x04000250 RID: 592 RVA: 0x000C9BE8 File Offset: 0x000C7FE8
	public static method __m2mep@??$L_CopyMemory@DD@LT_Namespace@@$$FYAXPEADPEBD_K@Z;

	// Token: 0x04000251 RID: 593 RVA: 0x00058E38 File Offset: 0x00057238
	internal static $ArrayType$$$BY0BH@$$CB_W ??_C@_1CO@IEPKGLPL@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAI?$AAm?$AAa?$AAg?$AAe?$AAI?$AAn?$AAf?$AAo?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x04000252 RID: 594 RVA: 0x00058E68 File Offset: 0x00057268
	internal static $ArrayType$$$BY0BL@$$CB_W ??_C@_1DG@LELIEKLE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AAO?$AAp?$AAt?$AAi?$AAo?$AAn?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x04000253 RID: 595 RVA: 0x000C9BD8 File Offset: 0x000C7FD8
	public static method __m2mep@??$NewSingle@U_THREADDATA@@@LT_Namespace@@$$FYAPEAU_THREADDATA@@HPEA_WPEAU1@@Z;

	// Token: 0x04000254 RID: 596 RVA: 0x000C9BC8 File Offset: 0x000C7FC8
	public static method __m2mep@??$NewSingle@U_LOADFILEOPTION@@@LT_Namespace@@$$FYAPEAU_LOADFILEOPTION@@HPEA_WPEAU1@@Z;

	// Token: 0x04000255 RID: 597 RVA: 0x000C9BB8 File Offset: 0x000C7FB8
	public static method __m2mep@??$NewSingle@U_SAVEFILEOPTION@@@LT_Namespace@@$$FYAPEAU_SAVEFILEOPTION@@HPEA_WPEAU1@@Z;

	// Token: 0x04000256 RID: 598 RVA: 0x000C9BA8 File Offset: 0x000C7FA8
	public static method __m2mep@??$L_SetMemory@U_THREADDATA@@@LT_Namespace@@$$FYAXPEAU_THREADDATA@@H_K@Z;

	// Token: 0x04000257 RID: 599 RVA: 0x000C9B98 File Offset: 0x000C7F98
	public static method __m2mep@??$DeleteSingle@U_THREADDATA@@@LT_Namespace@@$$FYAXHPEA_WPEAU_THREADDATA@@@Z;

	// Token: 0x04000258 RID: 600 RVA: 0x000C9B88 File Offset: 0x000C7F88
	public static method __m2mep@??$DeleteSingle@U_LOADFILEOPTION@@@LT_Namespace@@$$FYAXHPEA_WPEAU_LOADFILEOPTION@@@Z;

	// Token: 0x04000259 RID: 601 RVA: 0x000C9B78 File Offset: 0x000C7F78
	public static method __m2mep@??$DeleteSingle@U_SAVEFILEOPTION@@@LT_Namespace@@$$FYAXHPEA_WPEAU_SAVEFILEOPTION@@@Z;

	// Token: 0x0400025A RID: 602 RVA: 0x000C9B68 File Offset: 0x000C7F68
	public static method __m2mep@??$L_CopyMemory@U_THREADDATA@@U1@@LT_Namespace@@$$FYAXPEAU_THREADDATA@@PEBU1@_K@Z;

	// Token: 0x0400025B RID: 603 RVA: 0x000C9B58 File Offset: 0x000C7F58
	public static method __m2mep@??$L_CopyMemory@U_LOADFILEOPTION@@U1@@LT_Namespace@@$$FYAXPEAU_LOADFILEOPTION@@PEBU1@_K@Z;

	// Token: 0x0400025C RID: 604 RVA: 0x000C9B48 File Offset: 0x000C7F48
	public static method __m2mep@??$L_CopyMemory@U_SAVEFILEOPTION@@U1@@LT_Namespace@@$$FYAXPEAU_SAVEFILEOPTION@@PEBU1@_K@Z;

	// Token: 0x0400025D RID: 605 RVA: 0x000C9B38 File Offset: 0x000C7F38
	public static method __m2mep@??$L_CopyMemory@II@LT_Namespace@@$$FYAXPEAIPEBI_K@Z;

	// Token: 0x0400025E RID: 606 RVA: 0x000C9B28 File Offset: 0x000C7F28
	public static method __m2mep@??$L_SetMemory@U_FILEJ2KOPTIONS@@@LT_Namespace@@$$FYAXPEAU_FILEJ2KOPTIONS@@H_K@Z;

	// Token: 0x0400025F RID: 607 RVA: 0x000C9B18 File Offset: 0x000C7F18
	public static method __m2mep@??$L_CopyMemory@U_FILEJ2KOPTIONS@@U1@@LT_Namespace@@$$FYAXPEAU_FILEJ2KOPTIONS@@PEBU1@_K@Z;

	// Token: 0x04000260 RID: 608 RVA: 0x00058EA0 File Offset: 0x000572A0
	internal static $ArrayType$$$BY0BO@$$CB_W ??_C@_1DM@GPIFEBOJ@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAA?$AAb?$AAi?$AA?4?$AAA?$AAb?$AAi?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@;

	// Token: 0x04000261 RID: 609 RVA: 0x00058EE0 File Offset: 0x000572E0
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@MMGBBJMM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAA?$AAb?$AAi?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x04000262 RID: 610 RVA: 0x00058F18 File Offset: 0x00057318
	internal static $ArrayType$$$BY0N@$$CBD ??_C@_0N@HDHIEDKG@L_DecodeABIC?$AA@;

	// Token: 0x04000263 RID: 611 RVA: 0x00058F28 File Offset: 0x00057328
	internal static $ArrayType$$$BY0N@$$CBD ??_C@_0N@EKBGGHJB@L_EncodeABIC?$AA@;

	// Token: 0x04000264 RID: 612 RVA: 0x000C7F78 File Offset: 0x000C6378
	public static method __m2mep@?DecodeABIC@?A0x104843ff@@$$FYAHPEAE_JPEAPEAEHHHH@Z;

	// Token: 0x04000265 RID: 613 RVA: 0x000C7F68 File Offset: 0x000C6368
	public static method __m2mep@?EncodeABIC@?A0x104843ff@@$$FYAHPEAEHHHPEAPEAEPEA_JH@Z;

	// Token: 0x04000266 RID: 614 RVA: 0x00058F40 File Offset: 0x00057340
	internal static $ArrayType$$$BY0CB@$$CB_W ??_C@_1EC@NKENKKNM@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAf?$AAi?$AAl?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAl?$AAe?$AAa?$AAn?$AA?4?$AAc?$AAp?$AAp@;

	// Token: 0x04000267 RID: 615 RVA: 0x00059118 File Offset: 0x00057518
	internal static $ArrayType$$$BY06$$CB_W ??_C@_1O@KOAKCBNK@?$AAa?$AAr?$AAt?$AAi?$AAs?$AAt?$AA?$AA@;

	// Token: 0x04000268 RID: 616 RVA: 0x00059100 File Offset: 0x00057500
	internal static $ArrayType$$$BY09$$CB_W ??_C@_1BE@MFDLGJAO@?$AAc?$AAo?$AAp?$AAy?$AAr?$AAi?$AAg?$AAh?$AAt?$AA?$AA@;

	// Token: 0x04000269 RID: 617 RVA: 0x000590E8 File Offset: 0x000574E8
	internal static $ArrayType$$$BY08$$CB_W ??_C@_1BC@CIAIJBHD@?$AAd?$AAa?$AAt?$AAe?$AAt?$AAi?$AAm?$AAe?$AA?$AA@;

	// Token: 0x0400026A RID: 618 RVA: 0x000590D0 File Offset: 0x000574D0
	internal static $ArrayType$$$BY0M@$$CB_W ??_C@_1BI@MFBGCOGB@?$AAd?$AAe?$AAs?$AAc?$AAr?$AAi?$AAp?$AAt?$AAi?$AAo?$AAn?$AA?$AA@;

	// Token: 0x0400026B RID: 619 RVA: 0x000590B0 File Offset: 0x000574B0
	internal static $ArrayType$$$BY0O@$$CB_W ??_C@_1BM@KKCGCNK@?$AAh?$AAo?$AAs?$AAt?$AA_?$AAc?$AAo?$AAm?$AAp?$AAu?$AAt?$AAe?$AAr?$AA?$AA@;

	// Token: 0x0400026C RID: 620 RVA: 0x000590A0 File Offset: 0x000574A0
	internal static $ArrayType$$$BY04$$CB_W ??_C@_19EKOGEAME@?$AAm?$AAa?$AAk?$AAe?$AA?$AA@;

	// Token: 0x0400026D RID: 621 RVA: 0x00059090 File Offset: 0x00057490
	internal static $ArrayType$$$BY05$$CB_W ??_C@_1M@GPFDHDJI@?$AAm?$AAo?$AAd?$AAe?$AAl?$AA?$AA@;

	// Token: 0x0400026E RID: 622 RVA: 0x00059068 File Offset: 0x00057468
	internal static $ArrayType$$$BY0BB@$$CB_W ??_C@_1CC@JFKHPKDJ@?$AAn?$AAa?$AAm?$AAe?$AA_?$AAo?$AAf?$AA_?$AAd?$AAo?$AAc?$AAu?$AAm?$AAe?$AAn?$AAt?$AA?$AA@;

	// Token: 0x0400026F RID: 623 RVA: 0x00059048 File Offset: 0x00057448
	internal static $ArrayType$$$BY0N@$$CB_W ??_C@_1BK@IAFKDJFN@?$AAn?$AAa?$AAm?$AAe?$AA_?$AAo?$AAf?$AA_?$AAp?$AAa?$AAg?$AAe?$AA?$AA@;

	// Token: 0x04000270 RID: 624 RVA: 0x00059030 File Offset: 0x00057430
	internal static $ArrayType$$$BY08$$CB_W ??_C@_1BC@BNDEHIAO@?$AAs?$AAo?$AAf?$AAt?$AAw?$AAa?$AAr?$AAe?$AA?$AA@;

	// Token: 0x04000271 RID: 625 RVA: 0x00059008 File Offset: 0x00057408
	internal static $ArrayType$$$BY0BC@$$CB_W ??_C@_1CE@PJJDMAGD@?$AAd?$AAa?$AAt?$AAe?$AAt?$AAi?$AAm?$AAe?$AA_?$AAo?$AAr?$AAi?$AAg?$AAi?$AAn?$AAa?$AAl?$AA?$AA@;

	// Token: 0x04000272 RID: 626 RVA: 0x00058FE0 File Offset: 0x000573E0
	internal static $ArrayType$$$BY0BD@$$CB_W ??_C@_1CG@BNFKPPOI@?$AAd?$AAa?$AAt?$AAe?$AAt?$AAi?$AAm?$AAe?$AA_?$AAd?$AAi?$AAg?$AAi?$AAt?$AAi?$AAz?$AAe?$AAd?$AA?$AA@;

	// Token: 0x04000273 RID: 627 RVA: 0x00058FD0 File Offset: 0x000573D0
	internal static $ArrayType$$$BY05$$CB_W ??_C@_1M@NFEAPLNL@?$AAt?$AAi?$AAt?$AAl?$AAe?$AA?$AA@;

	// Token: 0x04000274 RID: 628 RVA: 0x00058FB8 File Offset: 0x000573B8
	internal static $ArrayType$$$BY0L@$$CB_W ??_C@_1BG@EHLFFDOA@?$AAd?$AAi?$AAs?$AAc?$AAl?$AAa?$AAi?$AAm?$AAe?$AAr?$AA?$AA@;

	// Token: 0x04000275 RID: 629 RVA: 0x00058FA8 File Offset: 0x000573A8
	internal static $ArrayType$$$BY07$$CB_W ??_C@_1BA@HMPNKADB@?$AAw?$AAa?$AAr?$AAn?$AAi?$AAn?$AAg?$AA?$AA@;

	// Token: 0x04000276 RID: 630 RVA: 0x00058F88 File Offset: 0x00057388
	internal static $ArrayType$$$BY0O@$$CB_W ??_C@_1BM@POGBOPCN@?$AAm?$AAi?$AAs?$AAc?$AAe?$AAl?$AAl?$AAa?$AAn?$AAe?$AAo?$AAu?$AAs?$AA?$AA@;

	// Token: 0x04000277 RID: 631 RVA: 0x00059130 File Offset: 0x00057530
	internal static $ArrayType$$$BY0CD@$$CB_W ??_C@_1EG@HFPACDLM@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAf?$AAi?$AAl?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAe?$AAn?$AAt?$AA?4?$AAc@;

	// Token: 0x04000278 RID: 632 RVA: 0x000C7A30 File Offset: 0x000C5E30
	internal static $ArrayType$$$BY0BA@PEB_W g_commentMetaData_names;

	// Token: 0x04000279 RID: 633 RVA: 0x00058D40 File Offset: 0x00057140
	internal static $ArrayType$$$BY0BA@$$CBI g_commentMetaData_types;

	// Token: 0x0400027A RID: 634 RVA: 0x000C9B08 File Offset: 0x000C7F08
	public static method __m2mep@??$L_CopyMemory@XE@LT_Namespace@@$$FYAXPEAXPEBE_K@Z;

	// Token: 0x0400027B RID: 635 RVA: 0x000C9AF8 File Offset: 0x000C7EF8
	public static method __m2mep@??$L_SetMemory@U_FILECOMMENTSTRINGS@@@LT_Namespace@@$$FYAXPEAU_FILECOMMENTSTRINGS@@H_K@Z;

	// Token: 0x0400027C RID: 636 RVA: 0x000C9AE8 File Offset: 0x000C7EE8
	public static method __m2mep@??$L_SetMemory@$$BY0PI@U_FILECOMMENTSTRINGS@@@LT_Namespace@@$$FYAXPEAY0PI@U_FILECOMMENTSTRINGS@@H_K@Z;

	// Token: 0x0400027D RID: 637 RVA: 0x000C9AD8 File Offset: 0x000C7ED8
	public static method __m2mep@??$L_CopyMemory@XX@LT_Namespace@@$$FYAXPEAXPEBX_K@Z;

	// Token: 0x0400027E RID: 638 RVA: 0x000C9AC8 File Offset: 0x000C7EC8
	public static method __m2mep@??$L_SetMemory@UMyEnumTagsCallbackData@@@LT_Namespace@@$$FYAXPEAUMyEnumTagsCallbackData@@H_K@Z;

	// Token: 0x0400027F RID: 639 RVA: 0x000C9AB8 File Offset: 0x000C7EB8
	public static method __m2mep@??$L_SetMemory@UMyEnumGeoKeysCallbackData@@@LT_Namespace@@$$FYAXPEAUMyEnumGeoKeysCallbackData@@H_K@Z;

	// Token: 0x04000280 RID: 640 RVA: 0x000C9AA8 File Offset: 0x000C7EA8
	public static method __m2mep@??$L_CopyMemory@DE@LT_Namespace@@$$FYAXPEADPEBE_K@Z;

	// Token: 0x04000281 RID: 641 RVA: 0x00059180 File Offset: 0x00057580
	internal static $ArrayType$$$BY0CD@$$CB_W ??_C@_1EG@EFGKOMEB@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAf?$AAi?$AAl?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAt?$AA?4?$AAc@;

	// Token: 0x04000282 RID: 642 RVA: 0x000591D0 File Offset: 0x000575D0
	internal static $ArrayType$$$BY0CC@$$CB_W ??_C@_1EE@PDHBDFLP@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAf?$AAi?$AAl?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAD?$AAe?$AAc?$AAo?$AAm?$AAp?$AA?4?$AAc?$AAp@;

	// Token: 0x04000283 RID: 643 RVA: 0x000D7658 File Offset: 0x000D5A58
	internal static int ?bFinished@?1??DecompressFileReadCallback@@YAHPEAU_FILEINFO@@PEAU_BITMAPHANDLE@@PEAEIHHPEAX@Z@4HA;

	// Token: 0x04000284 RID: 644 RVA: 0x000C9A98 File Offset: 0x000C7E98
	public static method __m2mep@??$L_SetMemory@U_ALLDECOMPRESSDATA@@@LT_Namespace@@$$FYAXPEAU_ALLDECOMPRESSDATA@@H_K@Z;

	// Token: 0x04000285 RID: 645 RVA: 0x000C9A88 File Offset: 0x000C7E88
	public static method __m2mep@??$L_CopyMemory@U_STARTDECOMPRESSDATA@@U1@@LT_Namespace@@$$FYAXPEAU_STARTDECOMPRESSDATA@@PEBU1@_K@Z;

	// Token: 0x04000286 RID: 646 RVA: 0x000C9A78 File Offset: 0x000C7E78
	public static method __m2mep@??$L_CopyMemory@UtagRGBQUAD@@U1@@LT_Namespace@@$$FYAXPEAUtagRGBQUAD@@PEBU1@_K@Z;

	// Token: 0x04000287 RID: 647 RVA: 0x000C9A68 File Offset: 0x000C7E68
	public static method __m2mep@??$L_CopyMemory@EU_DECOMPRESSDATA@@@LT_Namespace@@$$FYAXPEAEPEBU_DECOMPRESSDATA@@_K@Z;

	// Token: 0x04000288 RID: 648 RVA: 0x00059218 File Offset: 0x00057618
	internal static $ArrayType$$$BY0BP@$$CB_W ??_C@_1DO@EPODBJIJ@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAf?$AAi?$AAl?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAD?$AAi?$AAm?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x04000289 RID: 649 RVA: 0x000C9A58 File Offset: 0x000C7E58
	public static method __m2mep@??$L_CopyMemory@U_DIMENSION@@U1@@LT_Namespace@@$$FYAXPEAU_DIMENSION@@PEBU1@_K@Z;

	// Token: 0x0400028A RID: 650 RVA: 0x00059260 File Offset: 0x00057660
	internal static $ArrayType$$$BY0CD@$$CB_W ??_C@_1EG@GLHEIPCH@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAf?$AAi?$AAl?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAE?$AAx?$AAt?$AAe?$AAn?$AAs?$AAn?$AA?4?$AAc@;

	// Token: 0x0400028B RID: 651 RVA: 0x000592A8 File Offset: 0x000576A8
	internal static $ArrayType$$$BY07$$CB_W ??_C@_1BA@LEPJIIOK@?$AAU?$AAn?$AAk?$AAn?$AAo?$AAw?$AAn?$AA?$AA@;

	// Token: 0x0400028C RID: 652 RVA: 0x000592B8 File Offset: 0x000576B8
	internal static $ArrayType$$$BY0M@$$CB_W ??_C@_1BI@POFFFBOH@?$AAS?$AAc?$AAr?$AAe?$AAe?$AAn?$AA?5?$AAN?$AAa?$AAi?$AAl?$AA?$AA@;

	// Token: 0x0400028D RID: 653 RVA: 0x000592D0 File Offset: 0x000576D0
	internal static $ArrayType$$$BY05$$CB_W ??_C@_1M@CHJDJLFF@?$AAA?$AAu?$AAd?$AAi?$AAo?$AA?$AA@;

	// Token: 0x0400028E RID: 654 RVA: 0x000592E0 File Offset: 0x000576E0
	internal static $ArrayType$$$BY04$$CB_W ??_C@_19GFDACHI@?$AAI?$AAn?$AAf?$AAo?$AA?$AA@;

	// Token: 0x0400028F RID: 655 RVA: 0x000592EC File Offset: 0x000576EC
	internal static $ArrayType$$$BY04$$CBD ??_C@_04EPCGJKAP@RIFF?$AA@;

	// Token: 0x04000290 RID: 656 RVA: 0x000592F4 File Offset: 0x000576F4
	internal static $ArrayType$$$BY04$$CBD ??_C@_04HFHJMNCD@WAVE?$AA@;

	// Token: 0x04000291 RID: 657 RVA: 0x000C9A48 File Offset: 0x000C7E48
	public static method __m2mep@??$L_ChrMemory@E@LT_Namespace@@$$FYAPEBEPEBEH_K@Z;

	// Token: 0x04000292 RID: 658 RVA: 0x000C9A38 File Offset: 0x000C7E38
	public static method __m2mep@??$L_CompareMemory@EE@LT_Namespace@@$$FYAHPEBE0_K@Z;

	// Token: 0x04000293 RID: 659 RVA: 0x000C9A28 File Offset: 0x000C7E28
	public static method __m2mep@??$L_CompareMemory@ED@LT_Namespace@@$$FYAHPEBEPEBD_K@Z;

	// Token: 0x04000294 RID: 660 RVA: 0x000C7F58 File Offset: 0x000C6358
	public static method __m2mep@?wcsstr@@$$FYAPEA_WPEA_WPEB_W@Z;

	// Token: 0x04000295 RID: 661 RVA: 0x00058CB0 File Offset: 0x000570B0
	internal static _FILEJ2KOPTIONS DefJ2KOptions;

	// Token: 0x04000296 RID: 662 RVA: 0x00058C90 File Offset: 0x00057090
	internal static _VECTOROPTIONS DefVectorOptions;

	// Token: 0x04000297 RID: 663 RVA: 0x00058C38 File Offset: 0x00057038
	internal static _FILEPTKOPTIONS DefPTKOptions;

	// Token: 0x04000298 RID: 664 RVA: 0x00058C40 File Offset: 0x00057040
	internal static _FILEJBIG2OPTIONS DefJBIG2Options;

	// Token: 0x04000299 RID: 665 RVA: 0x00058C30 File Offset: 0x00057030
	internal static _FILERTFOPTIONS DefRTFOptions;

	// Token: 0x0400029A RID: 666 RVA: 0x00058BC0 File Offset: 0x00056FC0
	internal static _FILETXTOPTIONS DefTXTOptions;

	// Token: 0x0400029B RID: 667 RVA: 0x00058BA8 File Offset: 0x00056FA8
	internal static _FILEPSTOPTIONS DefPSTOptions;

	// Token: 0x0400029C RID: 668 RVA: 0x00058B98 File Offset: 0x00056F98
	internal static _FILEVFFOPTIONS DefVFFOptions;

	// Token: 0x0400029D RID: 669 RVA: 0x00058B88 File Offset: 0x00056F88
	internal static _FILEANZOPTIONS DefANZOptions;

	// Token: 0x0400029E RID: 670 RVA: 0x00058B40 File Offset: 0x00056F40
	internal static _RASTERIZEDOCOPTIONS DefRasterizeDocOptions;

	// Token: 0x0400029F RID: 671 RVA: 0x00058B28 File Offset: 0x00056F28
	internal static _FILEDOCOPTIONS DefDOCOptions;

	// Token: 0x040002A0 RID: 672 RVA: 0x00058B20 File Offset: 0x00056F20
	internal static _FILEXLSOPTIONS DefXLSOptions;

	// Token: 0x040002A1 RID: 673 RVA: 0x0005803C File Offset: 0x0005643C
	internal static _FILEXPSOPTIONS DefXPSOptions;

	// Token: 0x040002A2 RID: 674 RVA: 0x00058910 File Offset: 0x00056D10
	internal static _FILEPDFSAVEOPTIONS DefPDFSaveOptions;

	// Token: 0x040002A3 RID: 675 RVA: 0x00058690 File Offset: 0x00056A90
	internal static _FILEPDFOPTIONS DefPDFOptions;

	// Token: 0x040002A4 RID: 676 RVA: 0x00058040 File Offset: 0x00056440
	internal static _SAVEFILEOPTION DefSaveOptions;

	// Token: 0x040002A5 RID: 677 RVA: 0x00058000 File Offset: 0x00056400
	internal static _LOADFILEOPTION DefLoadOptions;

	// Token: 0x040002A6 RID: 678 RVA: 0x000C9A18 File Offset: 0x000C7E18
	public static method __m2mep@??$L_CopyMemory@U_RASTERIZEDOCOPTIONS@@U1@@LT_Namespace@@$$FYAXPEAU_RASTERIZEDOCOPTIONS@@PEBU1@_K@Z;

	// Token: 0x040002A7 RID: 679 RVA: 0x000C9A08 File Offset: 0x000C7E08
	public static method __m2mep@??$L_CopyMemory@U_FILEXPSOPTIONS@@U1@@LT_Namespace@@$$FYAXPEAU_FILEXPSOPTIONS@@PEBU1@_K@Z;

	// Token: 0x040002A8 RID: 680 RVA: 0x000C99F8 File Offset: 0x000C7DF8
	public static method __m2mep@??$L_CopyMemory@U_FILEXLSOPTIONS@@U1@@LT_Namespace@@$$FYAXPEAU_FILEXLSOPTIONS@@PEBU1@_K@Z;

	// Token: 0x040002A9 RID: 681 RVA: 0x000C99E8 File Offset: 0x000C7DE8
	public static method __m2mep@??$L_CopyMemory@U_FILEDOCOPTIONS@@U1@@LT_Namespace@@$$FYAXPEAU_FILEDOCOPTIONS@@PEBU1@_K@Z;

	// Token: 0x040002AA RID: 682 RVA: 0x000C99D8 File Offset: 0x000C7DD8
	public static method __m2mep@??$L_CopyMemory@U_FILEANZOPTIONS@@U1@@LT_Namespace@@$$FYAXPEAU_FILEANZOPTIONS@@PEBU1@_K@Z;

	// Token: 0x040002AB RID: 683 RVA: 0x000C99C8 File Offset: 0x000C7DC8
	public static method __m2mep@??$L_CopyMemory@U_FILEVFFOPTIONS@@U1@@LT_Namespace@@$$FYAXPEAU_FILEVFFOPTIONS@@PEBU1@_K@Z;

	// Token: 0x040002AC RID: 684 RVA: 0x000C99B8 File Offset: 0x000C7DB8
	public static method __m2mep@??$L_CopyMemory@U_FILEPSTOPTIONS@@U1@@LT_Namespace@@$$FYAXPEAU_FILEPSTOPTIONS@@PEBU1@_K@Z;

	// Token: 0x040002AD RID: 685 RVA: 0x000C99A8 File Offset: 0x000C7DA8
	public static method __m2mep@??$L_CopyMemory@U_FILERTFOPTIONS@@U1@@LT_Namespace@@$$FYAXPEAU_FILERTFOPTIONS@@PEBU1@_K@Z;

	// Token: 0x040002AE RID: 686 RVA: 0x000C9998 File Offset: 0x000C7D98
	public static method __m2mep@??$L_CopyMemory@U_FILETXTOPTIONS@@U1@@LT_Namespace@@$$FYAXPEAU_FILETXTOPTIONS@@PEBU1@_K@Z;

	// Token: 0x040002AF RID: 687 RVA: 0x000C9988 File Offset: 0x000C7D88
	public static method __m2mep@??$L_CopyMemory@U_FILEJBIG2OPTIONS@@U1@@LT_Namespace@@$$FYAXPEAU_FILEJBIG2OPTIONS@@PEBU1@_K@Z;

	// Token: 0x040002B0 RID: 688 RVA: 0x000C9978 File Offset: 0x000C7D78
	public static method __m2mep@??$L_CopyMemory@U_FILEPDFOPTIONS@@U1@@LT_Namespace@@$$FYAXPEAU_FILEPDFOPTIONS@@PEBU1@_K@Z;

	// Token: 0x040002B1 RID: 689 RVA: 0x000C9968 File Offset: 0x000C7D68
	public static method __m2mep@??$L_CopyMemory@U_FILEPDFSAVEOPTIONS@@U1@@LT_Namespace@@$$FYAXPEAU_FILEPDFSAVEOPTIONS@@PEBU1@_K@Z;

	// Token: 0x040002B2 RID: 690 RVA: 0x000C9958 File Offset: 0x000C7D58
	public static method __m2mep@??$L_CopyMemory@U_FILEPTKOPTIONS@@U1@@LT_Namespace@@$$FYAXPEAU_FILEPTKOPTIONS@@PEBU1@_K@Z;

	// Token: 0x040002B3 RID: 691 RVA: 0x000C9948 File Offset: 0x000C7D48
	public static method __m2mep@??$L_CopyMemory@U_VECTOROPTIONS@@U1@@LT_Namespace@@$$FYAXPEAU_VECTOROPTIONS@@PEBU1@_K@Z;

	// Token: 0x040002B4 RID: 692 RVA: 0x00059300 File Offset: 0x00057700
	internal static $ArrayType$$$BY0CA@$$CB_W ??_C@_1EA@DHJOCHIJ@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAf?$AAi?$AAl?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAF?$AAe?$AAe?$AAd?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x040002B5 RID: 693 RVA: 0x00059340 File Offset: 0x00057740
	internal static $ArrayType$$$BY05$$CB_W ??_C@_1M@FPCJHGLF@?$AAD?$AAU?$AAM?$AAM?$AAY?$AA?$AA@;

	// Token: 0x040002B6 RID: 694 RVA: 0x000C9938 File Offset: 0x000C7D38
	public static method __m2mep@??$L_SetMemory@U_INFOLOADSTATE@@@LT_Namespace@@$$FYAXPEAU_INFOLOADSTATE@@H_K@Z;

	// Token: 0x040002B7 RID: 695 RVA: 0x00059350 File Offset: 0x00057750
	internal static $ArrayType$$$BY0CF@$$CB_W ??_C@_1EK@JEMFKMDI@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAV?$AAe?$AAc?$AAt?$AAo?$AAr?$AA?4?$AAI?$AAn?$AAt?$AAe?$AAr?$AAn?$AAa?$AAl?$AA?4?$AAV?$AAe?$AAc?$AAt?$AAo?$AAr@;

	// Token: 0x040002B8 RID: 696 RVA: 0x000593A0 File Offset: 0x000577A0
	internal static $ArrayType$$$BY0BG@$$CB_W ??_C@_1CM@DMIEDIAC@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAV?$AAe?$AAc?$AAt?$AAo?$AAr?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002B9 RID: 697 RVA: 0x000593D0 File Offset: 0x000577D0
	internal static $ArrayType$$$BY0L@$$CBD ??_C@_0L@PMNALPM@L_VecEvent?$AA@;

	// Token: 0x040002BA RID: 698 RVA: 0x000593E0 File Offset: 0x000577E0
	internal static $ArrayType$$$BY09$$CBD ??_C@_09LBKMEJCA@L_VecFree?$AA@;

	// Token: 0x040002BB RID: 699 RVA: 0x000593F0 File Offset: 0x000577F0
	internal static $ArrayType$$$BY0BE@$$CBD ??_C@_0BE@DINCNFEK@L_VecConvertFromEMF?$AA@;

	// Token: 0x040002BC RID: 700 RVA: 0x00059410 File Offset: 0x00057810
	internal static $ArrayType$$$BY0CD@$$CB_W ??_C@_1EG@IAHADHJE@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAf?$AAi?$AAl?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAF?$AAe?$AAe?$AAd?$AAV?$AAe?$AAc?$AA?4?$AAc@;

	// Token: 0x040002BD RID: 701 RVA: 0x00059458 File Offset: 0x00057858
	internal static $ArrayType$$$BY01$$CB_W ??_C@_13NOLLCAOD@?$AA?$AA?$AA?$AA@;

	// Token: 0x040002BE RID: 702 RVA: 0x00059460 File Offset: 0x00057860
	internal static $ArrayType$$$BY04$$CB_W ??_C@_19KLMLHLJG@?$AAN?$AAo?$AAn?$AAe?$AA?$AA@;

	// Token: 0x040002BF RID: 703 RVA: 0x00059470 File Offset: 0x00057870
	internal static $ArrayType$$$BY0BO@$$CB_W ??_C@_1DM@KKDBLHMP@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAD?$AAx?$AAf?$AA?4?$AAD?$AAx?$AAf?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@;

	// Token: 0x040002C0 RID: 704 RVA: 0x000594B0 File Offset: 0x000578B0
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@GMJLEIGP@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAD?$AAx?$AAf?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002C1 RID: 705 RVA: 0x000594E8 File Offset: 0x000578E8
	internal static $ArrayType$$$BY0BE@$$CBD ??_C@_0BE@DDBPIDBC@L_VecGetLayoutCount?$AA@;

	// Token: 0x040002C2 RID: 706 RVA: 0x000C7F48 File Offset: 0x000C6348
	public static method __m2mep@?Call_L_VecFree@@$$J0YAHPEAU_VECTORHANDLE@@@Z;

	// Token: 0x040002C3 RID: 707 RVA: 0x000C7F38 File Offset: 0x000C6338
	public static method __m2mep@?Call_L_VecConvertFromEMF@@$$J0YAHPEAUHDC__@@PEAU_VECTORHANDLE@@PEAUHENHMETAFILE__@@@Z;

	// Token: 0x040002C4 RID: 708 RVA: 0x000C7F28 File Offset: 0x000C6328
	public static method __m2mep@?LoadVectorFunctions@?A0x44a152bc@@$$FYMHPE$AAV?$L_DllLoader@PE$AAUIVector@Internal@Leadtools@@@Internal@Leadtools@@PEAULVKRNDISPATCH@@@Z;

	// Token: 0x040002C5 RID: 709 RVA: 0x000C9928 File Offset: 0x000C7D28
	public static method __m2mep@?LoadLVKRN@@$$FYAHPEAULVKRNDISPATCH@@@Z;

	// Token: 0x040002C6 RID: 710 RVA: 0x000C7F18 File Offset: 0x000C6318
	public static method __m2mep@?UnloadLVKRN@@$$FYAXXZ;

	// Token: 0x040002C7 RID: 711 RVA: 0x000C7F08 File Offset: 0x000C6308
	public static method __m2mep@?VecGetLayoutCount@?A0x44a152bc@@$$FYAHPEA_WPEAH@Z;

	// Token: 0x040002C8 RID: 712 RVA: 0x000C7EF8 File Offset: 0x000C62F8
	public static method __m2mep@??$wcscpy_s@$0PA@@@$$FYAHAEAY0PA@_WPEB_W@Z;

	// Token: 0x040002C9 RID: 713 RVA: 0x000C9918 File Offset: 0x000C7D18
	public static method __m2mep@??$L_SetMemory@U_VECTOREVENT@@@LT_Namespace@@$$FYAXPEAU_VECTOREVENT@@H_K@Z;

	// Token: 0x040002CA RID: 714 RVA: 0x000C9908 File Offset: 0x000C7D08
	public static method __m2mep@??$L_CopyMemory@U_THREADLOADSETTINGS@@U1@@LT_Namespace@@$$FYAXPEAU_THREADLOADSETTINGS@@PEBU1@_K@Z;

	// Token: 0x040002CB RID: 715 RVA: 0x000C98F8 File Offset: 0x000C7CF8
	public static method __m2mep@??$L_SetMemory@U_MEMFILE@@@LT_Namespace@@$$FYAXPEAU_MEMFILE@@H_K@Z;

	// Token: 0x040002CC RID: 716 RVA: 0x000C98E8 File Offset: 0x000C7CE8
	public static method __m2mep@??$L_SetMemory@U_INFODISPATCH@@@LT_Namespace@@$$FYAXPEAU_INFODISPATCH@@H_K@Z;

	// Token: 0x040002CD RID: 717 RVA: 0x00059500 File Offset: 0x00057900
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@ICLKONHN@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAf?$AAi?$AAl?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAF?$AAi?$AAl?$AAe?$AAI?$AAn?$AAf?$AAo?$AA?4@;

	// Token: 0x040002CE RID: 718 RVA: 0x00059548 File Offset: 0x00057948
	internal static $ArrayType$$$BY05$$CBD ??_C@_05BNLOFACN@?$DM?$DPsvg?$AA@;

	// Token: 0x040002CF RID: 719 RVA: 0x00059550 File Offset: 0x00057950
	internal static $ArrayType$$$BY04$$CBD ??_C@_04FOEGLLJF@?$DMsvg?$AA@;

	// Token: 0x040002D0 RID: 720 RVA: 0x00059558 File Offset: 0x00057958
	internal static $ArrayType$$$BY05$$CBD ??_C@_05DJDIECHG@?$DM?$DPxml?$AA@;

	// Token: 0x040002D1 RID: 721 RVA: 0x00059560 File Offset: 0x00057960
	internal static $ArrayType$$$BY04$$CBD ??_C@_04HKMAKJMO@?$DMxml?$AA@;

	// Token: 0x040002D2 RID: 722 RVA: 0x00059568 File Offset: 0x00057968
	internal static $ArrayType$$$BY04$$CBD ??_C@_04FDLNHGOJ@?$DMSVG?$AA@;

	// Token: 0x040002D3 RID: 723 RVA: 0x00059570 File Offset: 0x00057970
	internal static $ArrayType$$$BY05$$CBD ??_C@_05DPMLNIOK@AC101?$AA@;

	// Token: 0x040002D4 RID: 724 RVA: 0x00059578 File Offset: 0x00057978
	internal static $ArrayType$$$BY06$$CBD ??_C@_06OKOILHAI@?$CIDWF?5V?$AA@;

	// Token: 0x040002D5 RID: 725 RVA: 0x00059580 File Offset: 0x00057980
	internal static $ArrayType$$$BY04$$CBD ??_C@_04PFJEJHJC@NITF?$AA@;

	// Token: 0x040002D6 RID: 726 RVA: 0x00059588 File Offset: 0x00057988
	internal static $ArrayType$$$BY04$$CBD ??_C@_04NOMOBAEK@NSIF?$AA@;

	// Token: 0x040002D7 RID: 727 RVA: 0x00059590 File Offset: 0x00057990
	internal static $ArrayType$$$BY08$$CBD ??_C@_08DEILPFGJ@Paint?5Sh?$AA@;

	// Token: 0x040002D8 RID: 728 RVA: 0x0005959C File Offset: 0x0005799C
	internal static $ArrayType$$$BY05$$CBD ??_C@_05PJNNOOBF@?$DMhtml?$AA@;

	// Token: 0x040002D9 RID: 729 RVA: 0x000595A8 File Offset: 0x000579A8
	internal static $ArrayType$$$BY0P@$$CBD ??_C@_0P@LJCHAOBM@?$DM?$CBdoctype?5html?$AA@;

	// Token: 0x040002DA RID: 730 RVA: 0x00057FF0 File Offset: 0x000563F0
	internal static $ArrayType$$$BY08$$CBE EML_SIG;

	// Token: 0x040002DB RID: 731 RVA: 0x00057FE0 File Offset: 0x000563E0
	internal static $ArrayType$$$BY08$$CBE MSG_SIG;

	// Token: 0x040002DC RID: 732 RVA: 0x00057FD8 File Offset: 0x000563D8
	internal static $ArrayType$$$BY04$$CBE PST_SIG;

	// Token: 0x040002DD RID: 733 RVA: 0x00057FD4 File Offset: 0x000563D4
	internal static $ArrayType$$$BY03$$CBE PANASONIC_SIG;

	// Token: 0x040002DE RID: 734 RVA: 0x00057FCC File Offset: 0x000563CC
	internal static $ArrayType$$$BY04$$CBE OLYMPUS_SIG2;

	// Token: 0x040002DF RID: 735 RVA: 0x00057FC4 File Offset: 0x000563C4
	internal static $ArrayType$$$BY04$$CBE OLYMPUS_SIG1;

	// Token: 0x040002E0 RID: 736 RVA: 0x00057FB8 File Offset: 0x000563B8
	internal static $ArrayType$$$BY08$$CBE FUJI_SIG;

	// Token: 0x040002E1 RID: 737 RVA: 0x00057FB0 File Offset: 0x000563B0
	internal static $ArrayType$$$BY02$$CBE DCF_SIG5;

	// Token: 0x040002E2 RID: 738 RVA: 0x00057FA8 File Offset: 0x000563A8
	internal static $ArrayType$$$BY04$$CBE DCF_SIG4;

	// Token: 0x040002E3 RID: 739 RVA: 0x00057FA0 File Offset: 0x000563A0
	internal static $ArrayType$$$BY04$$CBE DCF_SIG3;

	// Token: 0x040002E4 RID: 740 RVA: 0x00057F88 File Offset: 0x00056388
	internal static $ArrayType$$$BY0BF@$$CBE DCF_SIG2;

	// Token: 0x040002E5 RID: 741 RVA: 0x00057F80 File Offset: 0x00056380
	internal static $ArrayType$$$BY04$$CBE DCF_SIG1;

	// Token: 0x040002E6 RID: 742 RVA: 0x00057F78 File Offset: 0x00056378
	internal static $ArrayType$$$BY06$$CBE PDF_SIG;

	// Token: 0x040002E7 RID: 743 RVA: 0x00057F70 File Offset: 0x00056370
	internal static $ArrayType$$$BY04$$CBE JPM_SIG;

	// Token: 0x040002E8 RID: 744 RVA: 0x00057F68 File Offset: 0x00056368
	internal static $ArrayType$$$BY04$$CBE SNP_SIG;

	// Token: 0x040002E9 RID: 745 RVA: 0x00057F60 File Offset: 0x00056360
	internal static $ArrayType$$$BY04$$CBE TDBVISTA_SIG;

	// Token: 0x040002EA RID: 746 RVA: 0x00057F58 File Offset: 0x00056358
	internal static $ArrayType$$$BY04$$CBE DIC_SIG;

	// Token: 0x040002EB RID: 747 RVA: 0x00057F50 File Offset: 0x00056350
	internal static $ArrayType$$$BY07$$CBE MIF_SIG;

	// Token: 0x040002EC RID: 748 RVA: 0x00057F40 File Offset: 0x00056340
	internal static $ArrayType$$$BY08$$CBE MNG_SIG;

	// Token: 0x040002ED RID: 749 RVA: 0x00057F34 File Offset: 0x00056334
	internal static $ArrayType$$$BY04$$CBE PNGICO_SIG;

	// Token: 0x040002EE RID: 750 RVA: 0x00057F2C File Offset: 0x0005632C
	internal static $ArrayType$$$BY04$$CBE HDP_SIG2;

	// Token: 0x040002EF RID: 751 RVA: 0x00057F24 File Offset: 0x00056324
	internal static $ArrayType$$$BY04$$CBE HDP_SIG1;

	// Token: 0x040002F0 RID: 752 RVA: 0x00057F18 File Offset: 0x00056318
	internal static $ArrayType$$$BY08$$CBE SGM_SIG2;

	// Token: 0x040002F1 RID: 753 RVA: 0x00057F08 File Offset: 0x00056308
	internal static $ArrayType$$$BY08$$CBE SGM_SIG;

	// Token: 0x040002F2 RID: 754 RVA: 0x00057EF8 File Offset: 0x000562F8
	internal static $ArrayType$$$BY0L@$$CBE WMZ2_SIG;

	// Token: 0x040002F3 RID: 755 RVA: 0x00057EE8 File Offset: 0x000562E8
	internal static $ArrayType$$$BY0L@$$CBE WMZ1_SIG;

	// Token: 0x040002F4 RID: 756 RVA: 0x00057EE0 File Offset: 0x000562E0
	internal static $ArrayType$$$BY07$$CBE RTF_SIG;

	// Token: 0x040002F5 RID: 757 RVA: 0x00057ED4 File Offset: 0x000562D4
	internal static $ArrayType$$$BY05$$CBE SFF_SIG;

	// Token: 0x040002F6 RID: 758 RVA: 0x00057ECC File Offset: 0x000562CC
	internal static $ArrayType$$$BY04$$CBE CIN_SIG;

	// Token: 0x040002F7 RID: 759 RVA: 0x00057EB8 File Offset: 0x000562B8
	internal static $ArrayType$$$BY0BB@$$CBE CRW_SIG;

	// Token: 0x040002F8 RID: 760 RVA: 0x00057EA8 File Offset: 0x000562A8
	internal static $ArrayType$$$BY08$$CBE FIT_SIG;

	// Token: 0x040002F9 RID: 761 RVA: 0x00057E9C File Offset: 0x0005629C
	internal static $ArrayType$$$BY05$$CBE ANN_SIG;

	// Token: 0x040002FA RID: 762 RVA: 0x00057E90 File Offset: 0x00056290
	internal static $ArrayType$$$BY08$$CBE RAS_SIG;

	// Token: 0x040002FB RID: 763 RVA: 0x00057E80 File Offset: 0x00056280
	internal static $ArrayType$$$BY08$$CBE VEC_SIG4;

	// Token: 0x040002FC RID: 764 RVA: 0x00057E70 File Offset: 0x00056270
	internal static $ArrayType$$$BY08$$CBE VEC_SIG3;

	// Token: 0x040002FD RID: 765 RVA: 0x00057E60 File Offset: 0x00056260
	internal static $ArrayType$$$BY08$$CBE VEC_SIG2;

	// Token: 0x040002FE RID: 766 RVA: 0x00057E50 File Offset: 0x00056250
	internal static $ArrayType$$$BY08$$CBE VEC_SIG1;

	// Token: 0x040002FF RID: 767 RVA: 0x00057E40 File Offset: 0x00056240
	internal static $ArrayType$$$BY08$$CBE OLE_SIG2;

	// Token: 0x04000300 RID: 768 RVA: 0x00057E30 File Offset: 0x00056230
	internal static $ArrayType$$$BY08$$CBE OLE_SIG1;

	// Token: 0x04000301 RID: 769 RVA: 0x000C98D8 File Offset: 0x000C7CD8
	public static method __m2mep@??$L_SetMemory@E@LT_Namespace@@$$FYAXPEAEH_K@Z;

	// Token: 0x04000302 RID: 770 RVA: 0x000C7EE8 File Offset: 0x000C62E8
	public static method __m2mep@?wcsrchr@@$$FYAPEA_WPEA_W_W@Z;

	// Token: 0x04000303 RID: 771 RVA: 0x000C7AB8 File Offset: 0x000C5EB8
	internal static int ?bLoadLibraries@?1??L_GetLinkFilename@@YAHPEA_W0_K@Z@4HA;

	// Token: 0x04000304 RID: 772 RVA: 0x000595C0 File Offset: 0x000579C0
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@NGMPFNJP@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAf?$AAi?$AAl?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAL?$AAo?$AAa?$AAd?$AAF?$AAi?$AAl?$AAe?$AA?4@;

	// Token: 0x04000305 RID: 773 RVA: 0x00059608 File Offset: 0x00057A08
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17EGKHDABF@?$AAr?$AAb?$AA?$CL?$AA?$AA@;

	// Token: 0x04000306 RID: 774 RVA: 0x00059610 File Offset: 0x00057A10
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17KIPBDKBC@?$AAe?$AAm?$AAf?$AA?$AA@;

	// Token: 0x04000307 RID: 775 RVA: 0x00059618 File Offset: 0x00057A18
	internal static $ArrayType$$$BY09$$CB_W ??_C@_1BE@JBMDHAMN@?$AAL?$AAE?$AAA?$AAD?$AAT?$AAO?$AAO?$AAL?$AAS?$AA?$AA@;

	// Token: 0x04000308 RID: 776 RVA: 0x00059630 File Offset: 0x00057A30
	internal static $ArrayType$$$BY0BD@$$CB_W ??_C@_1CG@OEEPGEAD@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAS?$AAv?$AAg?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x04000309 RID: 777 RVA: 0x00059658 File Offset: 0x00057A58
	internal static $ArrayType$$$BY0BO@$$CB_W ??_C@_1DM@NPLINMBO@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAS?$AAv?$AAg?$AA?4?$AAS?$AAv?$AAg?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@;

	// Token: 0x0400030A RID: 778 RVA: 0x00059698 File Offset: 0x00057A98
	internal static $ArrayType$$$BY0BC@$$CBD ??_C@_0BC@KFMBFDHN@L_SvgLoadDocument?$AA@;

	// Token: 0x0400030B RID: 779 RVA: 0x000596B0 File Offset: 0x00057AB0
	internal static $ArrayType$$$BY0N@$$CBD ??_C@_0N@GIDNMOIB@L_SvgFromEmf?$AA@;

	// Token: 0x0400030C RID: 780 RVA: 0x000596C0 File Offset: 0x00057AC0
	internal static $ArrayType$$$BY0BF@$$CBD ??_C@_0BF@IPKICPBP@L_SvgSetFlatDocument?$AA@;

	// Token: 0x0400030D RID: 781 RVA: 0x000596D8 File Offset: 0x00057AD8
	internal static $ArrayType$$$BY0BK@$$CBD ??_C@_0BK@BEPBAGOG@L_SvgOptimizeViewDocument?$AA@;

	// Token: 0x0400030E RID: 782 RVA: 0x000596F8 File Offset: 0x00057AF8
	internal static $ArrayType$$$BY0O@$$CBD ??_C@_0O@BECDOBEN@L_SvgFreeNode?$AA@;

	// Token: 0x0400030F RID: 783 RVA: 0x00059708 File Offset: 0x00057B08
	internal static $ArrayType$$$BY0N@$$CBD ??_C@_0N@BKGLBMBL@L_Draw_ToSvg?$AA@;

	// Token: 0x04000310 RID: 784 RVA: 0x00059718 File Offset: 0x00057B18
	internal static $ArrayType$$$BY0BI@$$CBD ??_C@_0BI@GHEGDDIJ@L_Draw_DestroySvgEngine?$AA@;

	// Token: 0x04000311 RID: 785 RVA: 0x00059730 File Offset: 0x00057B30
	internal static $ArrayType$$$BY0BD@$$CB_W ??_C@_1CG@PCEBEDOK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAP?$AAd?$AAf?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x04000312 RID: 786 RVA: 0x00059758 File Offset: 0x00057B58
	internal static $ArrayType$$$BY0BO@$$CB_W ??_C@_1DM@IKJJMBPN@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAP?$AAd?$AAf?$AA?4?$AAP?$AAd?$AAf?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@;

	// Token: 0x04000313 RID: 787 RVA: 0x00059798 File Offset: 0x00057B98
	internal static $ArrayType$$$BY0P@$$CBD ??_C@_0P@PGBNJDMA@L_PdfToSvgFile?$AA@;

	// Token: 0x04000314 RID: 788 RVA: 0x000597A8 File Offset: 0x00057BA8
	internal static $ArrayType$$$BY0BD@$$CBD ??_C@_0BD@MKFILFFG@L_PdfGetRasterType?$AA@;

	// Token: 0x04000315 RID: 789 RVA: 0x000597C0 File Offset: 0x00057BC0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17MDIIJHID@?$AAs?$AAv?$AAg?$AA?$AA@;

	// Token: 0x04000316 RID: 790 RVA: 0x000C98C8 File Offset: 0x000C7CC8
	public static method __m2mep@?LoadSvgFunctions@?A0x697662e0@@$$FYMHPE$AAV?$L_DllLoader@PE$AAUISvg@Internal@Leadtools@@@Internal@Leadtools@@@Z;

	// Token: 0x04000317 RID: 791 RVA: 0x000CA038 File Offset: 0x000C8438
	public static method __m2mep@?LoadLTSVG@?A0x697662e0@@$$FYAHXZ;

	// Token: 0x04000318 RID: 792 RVA: 0x000C7ED8 File Offset: 0x000C62D8
	public static method __m2mep@?FreeLTSVG@@$$FYAXXZ;

	// Token: 0x04000319 RID: 793 RVA: 0x000C7EC8 File Offset: 0x000C62C8
	public static method __m2mep@?Call_L_SvgLoadDocument@?A0x697662e0@@$$FYAHPEB_WPEAPEAXPEBUL_SvgLoadOptions@@@Z;

	// Token: 0x0400031A RID: 794 RVA: 0x000C7EB8 File Offset: 0x000C62B8
	public static method __m2mep@?Call_L_SvgFromEmf@?A0x697662e0@@$$FYAHPEAUHENHMETAFILE__@@HHIPEB_W@Z;

	// Token: 0x0400031B RID: 795 RVA: 0x000C7EA8 File Offset: 0x000C62A8
	public static method __m2mep@?Call_L_SvgFreeNode@?A0x697662e0@@$$FYAHPEAX@Z;

	// Token: 0x0400031C RID: 796 RVA: 0x000C7E98 File Offset: 0x000C6298
	public static method __m2mep@?Call_L_SvgSetFlatDocument@?A0x697662e0@@$$FYAHPEAXH@Z;

	// Token: 0x0400031D RID: 797 RVA: 0x000C7E88 File Offset: 0x000C6288
	public static method __m2mep@?Call_L_SvgOptimizeViewDocument@?A0x697662e0@@$$FYAHPEAPEAX@Z;

	// Token: 0x0400031E RID: 798 RVA: 0x000C7E78 File Offset: 0x000C6278
	public static method __m2mep@?Call_L_Draw_ToSvg@?A0x697662e0@@$$FYAHPEAPEAVEngine@drawing@lt@@PEAPEAXPEBUL_SvgCreateFileOptions@@@Z;

	// Token: 0x0400031F RID: 799 RVA: 0x000C7E68 File Offset: 0x000C6268
	public static method __m2mep@?Call_L_Draw_DestroySvgEngine@?A0x697662e0@@$$FYAHPEAVEngine@drawing@lt@@@Z;

	// Token: 0x04000320 RID: 800 RVA: 0x000C7E58 File Offset: 0x000C6258
	public static method __m2mep@?Call_SvgCreateDocument@@$$J0YMPE$AAVObject@System@@PEAX@Z;

	// Token: 0x04000321 RID: 801 RVA: 0x000C98B8 File Offset: 0x000C7CB8
	public static method __m2mep@?LoadPdfFunctions@?A0x697662e0@@$$FYMHPE$AAV?$L_DllLoader@PE$AAUIPdfCodec@Internal@Leadtools@@@Internal@Leadtools@@@Z;

	// Token: 0x04000322 RID: 802 RVA: 0x000CA028 File Offset: 0x000C8428
	public static method __m2mep@?LoadLTPDF@?A0x697662e0@@$$FYAHXZ;

	// Token: 0x04000323 RID: 803 RVA: 0x000C7E48 File Offset: 0x000C6248
	public static method __m2mep@?FreeLTPDF@@$$FYAXXZ;

	// Token: 0x04000324 RID: 804 RVA: 0x000C7E38 File Offset: 0x000C6238
	public static method __m2mep@?Call_L_PdfToSvgFile@?A0x697662e0@@$$FYAHPEB_WPEBD0HHPEBU_LOADSVGOPTIONS@@@Z;

	// Token: 0x04000325 RID: 805 RVA: 0x000C7E28 File Offset: 0x000C6228
	public static method __m2mep@?Call_L_PdfGetRasterType@?A0x697662e0@@$$FYAHPEB_WPEBDHHPEAI@Z;

	// Token: 0x04000326 RID: 806 RVA: 0x000C98A8 File Offset: 0x000C7CA8
	public static method __m2mep@??$L_SetMemory@U_LOADDISPATCH@@@LT_Namespace@@$$FYAXPEAU_LOADDISPATCH@@H_K@Z;

	// Token: 0x04000327 RID: 807 RVA: 0x000C9898 File Offset: 0x000C7C98
	public static method __m2mep@??$L_SetMemory@U_LOADINFO@@@LT_Namespace@@$$FYAXPEAU_LOADINFO@@H_K@Z;

	// Token: 0x04000328 RID: 808 RVA: 0x000C9888 File Offset: 0x000C7C88
	public static method __m2mep@??$L_CopyMemory@U_BITMAPHANDLE@@U1@@LT_Namespace@@$$FYAXPEAU_BITMAPHANDLE@@PEBU1@_K@Z;

	// Token: 0x04000329 RID: 809 RVA: 0x000C9878 File Offset: 0x000C7C78
	public static method __m2mep@??$L_SetMemory@U_RESIZEDATA@@@LT_Namespace@@$$FYAXPEAU_RESIZEDATA@@H_K@Z;

	// Token: 0x0400032A RID: 810 RVA: 0x000C9868 File Offset: 0x000C7C68
	public static method __m2mep@??$L_CopyMemory@U_LOADBITMAPMETAFILEOPTIONS@@U1@@LT_Namespace@@$$FYAXPEAU_LOADBITMAPMETAFILEOPTIONS@@PEBU1@_K@Z;

	// Token: 0x0400032B RID: 811 RVA: 0x000C9858 File Offset: 0x000C7C58
	public static method __m2mep@??$L_SetMemory@U_VECTORHANDLE@@@LT_Namespace@@$$FYAXPEAU_VECTORHANDLE@@H_K@Z;

	// Token: 0x0400032C RID: 812 RVA: 0x000C7E18 File Offset: 0x000C6218
	public static method __m2mep@?DeleteFile@@$$J0YAHPEB_W@Z;

	// Token: 0x0400032D RID: 813 RVA: 0x000C7E08 File Offset: 0x000C6208
	public static method __m2mep@?GetTempFileName@@$$J0YAIPEB_W0IPEA_W@Z;

	// Token: 0x0400032E RID: 814 RVA: 0x000C7DF8 File Offset: 0x000C61F8
	public static method __m2mep@?USE_TRUE_EXPRESSION_FUNCTION@?A0x697662e0@@$$J0YAHXZ;

	// Token: 0x0400032F RID: 815 RVA: 0x000597C8 File Offset: 0x00057BC8
	internal static $ArrayType$$$BY0BC@$$CB_W ??_C@_1CE@CILFABAD@?$AAC?$AAC?$AAI?$AAT?$AAT?$AA?5?$AAG?$AAr?$AAo?$AAu?$AAp?$AA?5?$AA3?$AA?5?$AAF?$AAa?$AAx?$AA?$AA@;

	// Token: 0x04000330 RID: 816 RVA: 0x000597F0 File Offset: 0x00057BF0
	internal static $ArrayType$$$BY0BC@$$CB_W ??_C@_1CE@FMCNOIIM@?$AAC?$AAC?$AAI?$AAT?$AAT?$AA?5?$AAG?$AAr?$AAo?$AAu?$AAp?$AA?5?$AA4?$AA?5?$AAF?$AAa?$AAx?$AA?$AA@;

	// Token: 0x04000331 RID: 817 RVA: 0x00059818 File Offset: 0x00057C18
	internal static $ArrayType$$$BY07$$CB_W ??_C@_1BA@GGKDACIA@?$AAR?$AAa?$AAw?$AA?5?$AAR?$AAG?$AAB?$AA?$AA@;

	// Token: 0x04000332 RID: 818 RVA: 0x00059828 File Offset: 0x00057C28
	internal static $ArrayType$$$BY08$$CB_W ??_C@_1BC@OKKLNMNM@?$AAR?$AAa?$AAw?$AA?5?$AAR?$AAL?$AAE?$AA4?$AA?$AA@;

	// Token: 0x04000333 RID: 819 RVA: 0x00059840 File Offset: 0x00057C40
	internal static $ArrayType$$$BY08$$CB_W ??_C@_1BC@KAHNGDGE@?$AAR?$AAa?$AAw?$AA?5?$AAR?$AAL?$AAE?$AA8?$AA?$AA@;

	// Token: 0x04000334 RID: 820 RVA: 0x00059858 File Offset: 0x00057C58
	internal static $ArrayType$$$BY0O@$$CB_W ??_C@_1BM@EGIBLDFN@?$AAR?$AAa?$AAw?$AA?5?$AAB?$AAI?$AAT?$AAF?$AAI?$AAE?$AAL?$AAD?$AAS?$AA?$AA@;

	// Token: 0x04000335 RID: 821 RVA: 0x00059878 File Offset: 0x00057C78
	internal static $ArrayType$$$BY0N@$$CB_W ??_C@_1BK@PAFELMCN@?$AAR?$AAa?$AAw?$AA?5?$AAP?$AAa?$AAc?$AAk?$AAB?$AAi?$AAt?$AAs?$AA?$AA@;

	// Token: 0x04000336 RID: 822 RVA: 0x00059898 File Offset: 0x00057C98
	internal static $ArrayType$$$BY09$$CB_W ??_C@_1BE@NPGKIGLJ@?$AAR?$AAa?$AAw?$AA?5?$AAC?$AAC?$AAI?$AAT?$AAT?$AA?$AA@;

	// Token: 0x04000337 RID: 823 RVA: 0x000598B0 File Offset: 0x00057CB0
	internal static $ArrayType$$$BY08$$CB_W ??_C@_1BC@IMEMDGNG@?$AAR?$AAa?$AAw?$AA?5?$AAJ?$AAP?$AAE?$AAG?$AA?$AA@;

	// Token: 0x04000338 RID: 824 RVA: 0x000598C8 File Offset: 0x00057CC8
	internal static $ArrayType$$$BY04$$CB_W ??_C@_19KHEDJCPA@?$AAA?$AAB?$AAI?$AAC?$AA?$AA@;

	// Token: 0x04000339 RID: 825 RVA: 0x000D6E40 File Offset: 0x000D5240
	internal static uint _uUsage;

	// Token: 0x0400033A RID: 826 RVA: 0x0005A130 File Offset: 0x00058530
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17BIAMLPHA@?$AAF?$AAa?$AAx?$AA?$AA@;

	// Token: 0x0400033B RID: 827 RVA: 0x0005A128 File Offset: 0x00058528
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17LPJCBFHI@?$AAF?$AAA?$AAX?$AA?$AA@;

	// Token: 0x0400033C RID: 828 RVA: 0x0005A120 File Offset: 0x00058520
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17OCJKFJIA@?$AAC?$AAm?$AAp?$AA?$AA@;

	// Token: 0x0400033D RID: 829 RVA: 0x0005A100 File Offset: 0x00058500
	internal static $ArrayType$$$BY0N@$$CB_W ??_C@_1BK@IAEIDPPK@?$AAJ?$AAP?$AAG?$AA?0?$AAJ?$AAP?$AAE?$AAG?$AA?0?$AAC?$AAM?$AAP?$AA?$AA@;

	// Token: 0x0400033E RID: 830 RVA: 0x0005A0F8 File Offset: 0x000584F8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17HKAHCLOH@?$AAT?$AAi?$AAf?$AA?$AA@;

	// Token: 0x0400033F RID: 831 RVA: 0x0005A0F0 File Offset: 0x000584F0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17NNJJIBOP@?$AAT?$AAI?$AAF?$AA?$AA@;

	// Token: 0x04000340 RID: 832 RVA: 0x0005A0E8 File Offset: 0x000584E8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17NNNKHCCO@?$AAT?$AAg?$AAa?$AA?$AA@;

	// Token: 0x04000341 RID: 833 RVA: 0x0005A0E0 File Offset: 0x000584E0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17HKEENICG@?$AAT?$AAG?$AAA?$AA?$AA@;

	// Token: 0x04000342 RID: 834 RVA: 0x0005A0D8 File Offset: 0x000584D8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17CODAFJBO@?$AAB?$AAm?$AAp?$AA?$AA@;

	// Token: 0x04000343 RID: 835 RVA: 0x0005A0D0 File Offset: 0x000584D0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17IJKOPDBG@?$AAB?$AAM?$AAP?$AA?$AA@;

	// Token: 0x04000344 RID: 836 RVA: 0x0005A0C8 File Offset: 0x000584C8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17OPBACGNH@?$AAP?$AAc?$AAx?$AA?$AA@;

	// Token: 0x04000345 RID: 837 RVA: 0x0005A0B8 File Offset: 0x000584B8
	internal static $ArrayType$$$BY07$$CB_W ??_C@_1BA@KDHBPCNA@?$AAP?$AAC?$AAX?$AA?0?$AAD?$AAC?$AAX?$AA?$AA@;

	// Token: 0x04000346 RID: 838 RVA: 0x0005A0B0 File Offset: 0x000584B0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17IPJHHBNM@?$AAC?$AAa?$AAl?$AA?$AA@;

	// Token: 0x04000347 RID: 839 RVA: 0x0005A0A8 File Offset: 0x000584A8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17CIAJNLNE@?$AAC?$AAA?$AAL?$AA?$AA@;

	// Token: 0x04000348 RID: 840 RVA: 0x0005A0A0 File Offset: 0x000584A0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17IIDDBNCP@?$AAG?$AAi?$AAf?$AA?$AA@;

	// Token: 0x04000349 RID: 841 RVA: 0x0005A098 File Offset: 0x00058498
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17CPKNLHCH@?$AAG?$AAI?$AAF?$AA?$AA@;

	// Token: 0x0400034A RID: 842 RVA: 0x0005A090 File Offset: 0x00058490
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17FLPEHCMA@?$AAP?$AAn?$AAg?$AA?$AA@;

	// Token: 0x0400034B RID: 843 RVA: 0x0005A088 File Offset: 0x00058488
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17PMGKNIMI@?$AAP?$AAN?$AAG?$AA?$AA@;

	// Token: 0x0400034C RID: 844 RVA: 0x0005A080 File Offset: 0x00058480
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17GPBJGOBC@?$AAW?$AAm?$AAf?$AA?$AA@;

	// Token: 0x0400034D RID: 845 RVA: 0x0005A078 File Offset: 0x00058478
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17MIIHMEBK@?$AAW?$AAM?$AAF?$AA?$AA@;

	// Token: 0x0400034E RID: 846 RVA: 0x0005A070 File Offset: 0x00058470
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17IJAIOOKM@?$AAE?$AAp?$AAs?$AA?$AA@;

	// Token: 0x0400034F RID: 847 RVA: 0x0005A068 File Offset: 0x00058468
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17COJGEEKE@?$AAE?$AAP?$AAS?$AA?$AA@;

	// Token: 0x04000350 RID: 848 RVA: 0x0005A060 File Offset: 0x00058460
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17PGAJMMGL@?$AAP?$AAs?$AAd?$AA?$AA@;

	// Token: 0x04000351 RID: 849 RVA: 0x0005A058 File Offset: 0x00058458
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17FBJHGGGD@?$AAP?$AAS?$AAD?$AA?$AA@;

	// Token: 0x04000352 RID: 850 RVA: 0x0005A050 File Offset: 0x00058450
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17MCHOHDLI@?$AAM?$AAa?$AAc?$AA?$AA@;

	// Token: 0x04000353 RID: 851 RVA: 0x0005A048 File Offset: 0x00058448
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17GFOANJLA@?$AAM?$AAA?$AAC?$AA?$AA@;

	// Token: 0x04000354 RID: 852 RVA: 0x0005A040 File Offset: 0x00058440
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17LOJECKGO@?$AAI?$AAm?$AAg?$AA?$AA@;

	// Token: 0x04000355 RID: 853 RVA: 0x0005A038 File Offset: 0x00058438
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17BJAKIAGG@?$AAI?$AAM?$AAG?$AA?$AA@;

	// Token: 0x04000356 RID: 854 RVA: 0x0005A030 File Offset: 0x00058430
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17MOMMCIFJ@?$AAM?$AAs?$AAp?$AA?$AA@;

	// Token: 0x04000357 RID: 855 RVA: 0x0005A028 File Offset: 0x00058428
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17GJFCICFB@?$AAM?$AAS?$AAP?$AA?$AA@;

	// Token: 0x04000358 RID: 856 RVA: 0x0005A020 File Offset: 0x00058420
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17GIONBIDC@?$AAW?$AAp?$AAg?$AA?$AA@;

	// Token: 0x04000359 RID: 857 RVA: 0x0005A018 File Offset: 0x00058418
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17MPHDLCDK@?$AAW?$AAP?$AAG?$AA?$AA@;

	// Token: 0x0400035A RID: 858 RVA: 0x0005A010 File Offset: 0x00058410
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17DHPMAHKA@?$AAR?$AAa?$AAs?$AA?$AA@;

	// Token: 0x0400035B RID: 859 RVA: 0x0005A008 File Offset: 0x00058408
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17JAGCKNKI@?$AAR?$AAA?$AAS?$AA?$AA@;

	// Token: 0x0400035C RID: 860 RVA: 0x0005A000 File Offset: 0x00058400
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17KFMGJJGP@?$AAP?$AAc?$AAt?$AA?$AA@;

	// Token: 0x0400035D RID: 861 RVA: 0x00059FE8 File Offset: 0x000583E8
	internal static $ArrayType$$$BY08$$CB_W ??_C@_1BC@GKIFDDIE@?$AAP?$AAC?$AAT?$AA?0?$AAP?$AAI?$AAC?$AAT?$AA?$AA@;

	// Token: 0x0400035E RID: 862 RVA: 0x00059FE0 File Offset: 0x000583E0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17LFBILOHN@?$AAW?$AAf?$AAx?$AA?$AA@;

	// Token: 0x0400035F RID: 863 RVA: 0x00059FD8 File Offset: 0x000583D8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17BCIGBEHF@?$AAW?$AAF?$AAX?$AA?$AA@;

	// Token: 0x04000360 RID: 864 RVA: 0x00059FD0 File Offset: 0x000583D0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17KBPFBEMC@?$AAI?$AAc?$AAa?$AA?$AA@;

	// Token: 0x04000361 RID: 865 RVA: 0x00059FC8 File Offset: 0x000583C8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17GGLLOMK@?$AAI?$AAC?$AAA?$AA?$AA@;

	// Token: 0x04000362 RID: 866 RVA: 0x00059FC0 File Offset: 0x000583C0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17PFNPMOPA@?$AAP?$AAc?$AAd?$AA?$AA@;

	// Token: 0x04000363 RID: 867 RVA: 0x00059FB8 File Offset: 0x000583B8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17FCEBGEPI@?$AAP?$AAC?$AAD?$AA?$AA@;

	// Token: 0x04000364 RID: 868 RVA: 0x00059FB0 File Offset: 0x000583B0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17NDBPHLNG@?$AAL?$AAm?$AAa?$AA?$AA@;

	// Token: 0x04000365 RID: 869 RVA: 0x00059FA8 File Offset: 0x000583A8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17HEIBNBNO@?$AAL?$AAM?$AAA?$AA?$AA@;

	// Token: 0x04000366 RID: 870 RVA: 0x00059FA0 File Offset: 0x000583A0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17MBKKNEDI@?$AAL?$AAm?$AAb?$AA?$AA@;

	// Token: 0x04000367 RID: 871 RVA: 0x00059F98 File Offset: 0x00058398
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17GGDEHODA@?$AAL?$AAM?$AAB?$AA?$AA@;

	// Token: 0x04000368 RID: 872 RVA: 0x00059F90 File Offset: 0x00058390
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17OELPLELA@?$AAA?$AAv?$AAi?$AA?$AA@;

	// Token: 0x04000369 RID: 873 RVA: 0x00059F88 File Offset: 0x00058388
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17EDCBBOLI@?$AAA?$AAV?$AAI?$AA?$AA@;

	// Token: 0x0400036A RID: 874 RVA: 0x00059F80 File Offset: 0x00058380
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17NAIGGOEO@?$AAF?$AAp?$AAx?$AA?$AA@;

	// Token: 0x0400036B RID: 875 RVA: 0x00059F78 File Offset: 0x00058378
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17HHBIMEEG@?$AAF?$AAP?$AAX?$AA?$AA@;

	// Token: 0x0400036C RID: 876 RVA: 0x00059F70 File Offset: 0x00058370
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17DBGCOKPO@?$AAD?$AAi?$AAc?$AA?$AA@;

	// Token: 0x0400036D RID: 877 RVA: 0x00059F60 File Offset: 0x00058360
	internal static $ArrayType$$$BY07$$CB_W ??_C@_1BA@FJBNLEAN@?$AAD?$AAI?$AAC?$AA?0?$AAD?$AAC?$AAM?$AA?$AA@;

	// Token: 0x0400036E RID: 878 RVA: 0x00059F58 File Offset: 0x00058358
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17NNIJLPMI@?$AAA?$AAw?$AAd?$AA?$AA@;

	// Token: 0x0400036F RID: 879 RVA: 0x00059F50 File Offset: 0x00058350
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17HKBHBFMA@?$AAA?$AAW?$AAD?$AA?$AA@;

	// Token: 0x04000370 RID: 880 RVA: 0x00059F48 File Offset: 0x00058348
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17DEEJJCKE@?$AAP?$AAn?$AAm?$AA?$AA@;

	// Token: 0x04000371 RID: 881 RVA: 0x00059F40 File Offset: 0x00058340
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17JDNHDIKM@?$AAP?$AAN?$AAM?$AA?$AA@;

	// Token: 0x04000372 RID: 882 RVA: 0x00059F38 File Offset: 0x00058338
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17ICHNEOCB@?$AAC?$AAu?$AAt?$AA?$AA@;

	// Token: 0x04000373 RID: 883 RVA: 0x00059F30 File Offset: 0x00058330
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17CFODOECJ@?$AAC?$AAU?$AAT?$AA?$AA@;

	// Token: 0x04000374 RID: 884 RVA: 0x00059F28 File Offset: 0x00058328
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17NOHAOKPK@?$AAX?$AAp?$AAm?$AA?$AA@;

	// Token: 0x04000375 RID: 885 RVA: 0x00059F20 File Offset: 0x00058320
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17HJOOEAPC@?$AAX?$AAP?$AAM?$AA?$AA@;

	// Token: 0x04000376 RID: 886 RVA: 0x00059F18 File Offset: 0x00058318
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17JAGOEJGK@?$AAX?$AAb?$AAm?$AA?$AA@;

	// Token: 0x04000377 RID: 887 RVA: 0x00059F10 File Offset: 0x00058310
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17DHPAODGC@?$AAX?$AAB?$AAM?$AA?$AA@;

	// Token: 0x04000378 RID: 888 RVA: 0x00059F08 File Offset: 0x00058308
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17GMOPLNMI@?$AAI?$AAf?$AAf?$AA?$AA@;

	// Token: 0x04000379 RID: 889 RVA: 0x00059F00 File Offset: 0x00058300
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17MLHBBHMA@?$AAI?$AAF?$AAF?$AA?$AA@;

	// Token: 0x0400037A RID: 890 RVA: 0x00059EF8 File Offset: 0x000582F8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17LOHNJFMI@?$AAX?$AAw?$AAd?$AA?$AA@;

	// Token: 0x0400037B RID: 891 RVA: 0x00059EF0 File Offset: 0x000582F0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17BJODDPMA@?$AAX?$AAW?$AAD?$AA?$AA@;

	// Token: 0x0400037C RID: 892 RVA: 0x00059EE8 File Offset: 0x000582E8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17CJMGIKCF@?$AAC?$AAl?$AAp?$AA?$AA@;

	// Token: 0x0400037D RID: 893 RVA: 0x00059EE0 File Offset: 0x000582E0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17IOFICACN@?$AAC?$AAL?$AAP?$AA?$AA@;

	// Token: 0x0400037E RID: 894 RVA: 0x00059ED8 File Offset: 0x000582D8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17MODGMLPC@?$AAD?$AAx?$AAf?$AA?$AA@;

	// Token: 0x0400037F RID: 895 RVA: 0x00059ED0 File Offset: 0x000582D0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17GJKIGBPK@?$AAD?$AAX?$AAF?$AA?$AA@;

	// Token: 0x04000380 RID: 896 RVA: 0x00059EC8 File Offset: 0x000582C8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17MBENJPFI@?$AAJ?$AAb?$AAg?$AA?$AA@;

	// Token: 0x04000381 RID: 897 RVA: 0x00059EC0 File Offset: 0x000582C0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17GGNDDFFA@?$AAJ?$AAB?$AAG?$AA?$AA@;

	// Token: 0x04000382 RID: 898 RVA: 0x00059EB8 File Offset: 0x000582B8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17LDKDEEG@?$AAA?$AAn?$AAi?$AA?$AA@;

	// Token: 0x04000383 RID: 899 RVA: 0x00059EB0 File Offset: 0x000582B0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17KMKEJOEO@?$AAA?$AAN?$AAI?$AA?$AA@;

	// Token: 0x04000384 RID: 900 RVA: 0x00059EA8 File Offset: 0x000582A8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17JKENHJDN@?$AAI?$AAt?$AAg?$AA?$AA@;

	// Token: 0x04000385 RID: 901 RVA: 0x00059EA0 File Offset: 0x000582A0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17DNNDNDDF@?$AAI?$AAT?$AAG?$AA?$AA@;

	// Token: 0x04000386 RID: 902 RVA: 0x00059E98 File Offset: 0x00058298
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17IFJGDFNB@?$AAM?$AAp?$AAg?$AA?$AA@;

	// Token: 0x04000387 RID: 903 RVA: 0x00059E80 File Offset: 0x00058280
	internal static $ArrayType$$$BY08$$CB_W ??_C@_1BC@EHOAAIJI@?$AAM?$AAP?$AAG?$AA?0?$AAM?$AAP?$AAE?$AAG?$AA?$AA@;

	// Token: 0x04000388 RID: 904 RVA: 0x00059E78 File Offset: 0x00058278
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17CDIKHMDA@?$AAF?$AAl?$AAc?$AA?$AA@;

	// Token: 0x04000389 RID: 905 RVA: 0x00059E70 File Offset: 0x00058270
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17IEBENGDI@?$AAF?$AAL?$AAC?$AA?$AA@;

	// Token: 0x0400038A RID: 906 RVA: 0x00059E68 File Offset: 0x00058268
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17OBHCPFKE@?$AAC?$AAg?$AAm?$AA?$AA@;

	// Token: 0x0400038B RID: 907 RVA: 0x00059E60 File Offset: 0x00058260
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17EGOMFPKM@?$AAC?$AAG?$AAM?$AA?$AA@;

	// Token: 0x0400038C RID: 908 RVA: 0x00059E58 File Offset: 0x00058258
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17IHAINIGO@?$AAD?$AAr?$AAw?$AA?$AA@;

	// Token: 0x0400038D RID: 909 RVA: 0x00059E50 File Offset: 0x00058250
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17CAJGHCGG@?$AAD?$AAR?$AAW?$AA?$AA@;

	// Token: 0x0400038E RID: 910 RVA: 0x00059E48 File Offset: 0x00058248
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17PJACFDFD@?$AAD?$AAg?$AAn?$AA?$AA@;

	// Token: 0x0400038F RID: 911 RVA: 0x00059E40 File Offset: 0x00058240
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17FOJMPJFL@?$AAD?$AAG?$AAN?$AA?$AA@;

	// Token: 0x04000390 RID: 912 RVA: 0x00059E38 File Offset: 0x00058238
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17DCADDCF@?$AAR?$AAt?$AAf?$AA?$AA@;

	// Token: 0x04000391 RID: 913 RVA: 0x00059E30 File Offset: 0x00058230
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17KELOJJCN@?$AAR?$AAT?$AAF?$AA?$AA@;

	// Token: 0x04000392 RID: 914 RVA: 0x00059E28 File Offset: 0x00058228
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17DJFKJJMH@?$AAH?$AAt?$AAm?$AA?$AA@;

	// Token: 0x04000393 RID: 915 RVA: 0x00059E10 File Offset: 0x00058210
	internal static $ArrayType$$$BY08$$CB_W ??_C@_1BC@PMCNDPLB@?$AAH?$AAT?$AAM?$AA?0?$AAH?$AAT?$AAM?$AAL?$AA?$AA@;

	// Token: 0x04000394 RID: 916 RVA: 0x00059E08 File Offset: 0x00058208
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17BCKLFDNI@?$AAS?$AAg?$AAi?$AA?$AA@;

	// Token: 0x04000395 RID: 917 RVA: 0x00059E00 File Offset: 0x00058200
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17LFDFPJNA@?$AAS?$AAG?$AAI?$AA?$AA@;

	// Token: 0x04000396 RID: 918 RVA: 0x00059DF8 File Offset: 0x000581F8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17HIDOBMND@?$AAV?$AAe?$AAc?$AA?$AA@;

	// Token: 0x04000397 RID: 919 RVA: 0x00059DF0 File Offset: 0x000581F0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17NPKALGNL@?$AAV?$AAE?$AAC?$AA?$AA@;

	// Token: 0x04000398 RID: 920 RVA: 0x00059DE8 File Offset: 0x000581E8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17EIJNGFMN@?$AAT?$AAx?$AAt?$AA?$AA@;

	// Token: 0x04000399 RID: 921 RVA: 0x00059DC0 File Offset: 0x000581C0
	internal static $ArrayType$$$BY0BB@$$CB_W ??_C@_1CC@FAICMFDE@?$AAT?$AAX?$AAT?$AA?0?$AAT?$AAE?$AAX?$AAT?$AA?0?$AAI?$AAN?$AAI?$AA?0?$AAB?$AAA?$AAT?$AA?$AA@;

	// Token: 0x0400039A RID: 922 RVA: 0x00059DB8 File Offset: 0x000581B8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17IHNMBOEC@?$AAD?$AAw?$AAg?$AA?$AA@;

	// Token: 0x0400039B RID: 923 RVA: 0x00059DB0 File Offset: 0x000581B0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17CAECLEEK@?$AAD?$AAW?$AAG?$AA?$AA@;

	// Token: 0x0400039C RID: 924 RVA: 0x00059DA8 File Offset: 0x000581A8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17DPGAHJCH@?$AAD?$AAw?$AAf?$AA?$AA@;

	// Token: 0x0400039D RID: 925 RVA: 0x00059D90 File Offset: 0x00058190
	internal static $ArrayType$$$BY08$$CB_W ??_C@_1BC@KHCLBOMC@?$AAD?$AAW?$AAF?$AA?0?$AAD?$AAW?$AAF?$AAX?$AA?$AA@;

	// Token: 0x0400039E RID: 926 RVA: 0x00059D88 File Offset: 0x00058188
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17ECNDDGMD@?$AAP?$AAd?$AAf?$AA?$AA@;

	// Token: 0x0400039F RID: 927 RVA: 0x00059D80 File Offset: 0x00058180
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17OFENJMML@?$AAP?$AAD?$AAF?$AA?$AA@;

	// Token: 0x040003A0 RID: 928 RVA: 0x00059D78 File Offset: 0x00058178
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17DHJABGNH@?$AAW?$AAr?$AAd?$AA?$AA@;

	// Token: 0x040003A1 RID: 929 RVA: 0x00059D68 File Offset: 0x00058168
	internal static $ArrayType$$$BY07$$CB_W ??_C@_1BA@FMPNGHCH@?$AAW?$AAR?$AAD?$AA?0?$AAD?$AAO?$AAC?$AA?$AA@;

	// Token: 0x040003A2 RID: 930 RVA: 0x00059D60 File Offset: 0x00058160
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17LIJOJAPH@?$AAR?$AAa?$AAw?$AA?$AA@;

	// Token: 0x040003A3 RID: 931 RVA: 0x00059D58 File Offset: 0x00058158
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17BPAADKPP@?$AAR?$AAA?$AAW?$AA?$AA@;

	// Token: 0x040003A4 RID: 932 RVA: 0x00059D50 File Offset: 0x00058150
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17DKPOPFNF@?$AAS?$AAv?$AAg?$AA?$AA@;

	// Token: 0x040003A5 RID: 933 RVA: 0x00059D48 File Offset: 0x00058148
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17JNGAFPNN@?$AAS?$AAV?$AAG?$AA?$AA@;

	// Token: 0x040003A6 RID: 934 RVA: 0x00059D40 File Offset: 0x00058140
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17IHBFCIBH@?$AAJ?$AA2?$AAk?$AA?$AA@;

	// Token: 0x040003A7 RID: 935 RVA: 0x00059D38 File Offset: 0x00058138
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17CHCHIHCJ@?$AAJ?$AA2?$AAK?$AA?$AA@;

	// Token: 0x040003A8 RID: 936 RVA: 0x00059D30 File Offset: 0x00058130
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17DNIPCNCE@?$AAG?$AAb?$AAr?$AA?$AA@;

	// Token: 0x040003A9 RID: 937 RVA: 0x00059D28 File Offset: 0x00058128
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17JKBBIHCM@?$AAG?$AAB?$AAR?$AA?$AA@;

	// Token: 0x040003AA RID: 938 RVA: 0x00059D20 File Offset: 0x00058120
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17CIDEBHEB@?$AAN?$AAt?$AAf?$AA?$AA@;

	// Token: 0x040003AB RID: 939 RVA: 0x00059D18 File Offset: 0x00058118
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17IPKKLNEJ@?$AAN?$AAT?$AAF?$AA?$AA@;

	// Token: 0x040003AC RID: 940 RVA: 0x00059D10 File Offset: 0x00058110
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17HPENGBDJ@?$AAC?$AAm?$AAw?$AA?$AA@;

	// Token: 0x040003AD RID: 941 RVA: 0x00059D08 File Offset: 0x00058108
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17NINDMLDB@?$AAC?$AAM?$AAW?$AA?$AA@;

	// Token: 0x040003AE RID: 942 RVA: 0x00059D00 File Offset: 0x00058100
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17BKGLGGFB@?$AAW?$AAm?$AAp?$AA?$AA@;

	// Token: 0x040003AF RID: 943 RVA: 0x00059CE8 File Offset: 0x000580E8
	internal static $ArrayType$$$BY08$$CB_W ??_C@_1BC@LIFLLBFI@?$AAW?$AAM?$AAP?$AA?0?$AAW?$AAB?$AAM?$AAP?$AA?$AA@;

	// Token: 0x040003B0 RID: 944 RVA: 0x00059CE0 File Offset: 0x000580E0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17LDGPOMIF@?$AAP?$AAt?$AAk?$AA?$AA@;

	// Token: 0x040003B1 RID: 945 RVA: 0x00059CD8 File Offset: 0x000580D8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17BEPBEGIN@?$AAP?$AAT?$AAK?$AA?$AA@;

	// Token: 0x040003B2 RID: 946 RVA: 0x00059CD0 File Offset: 0x000580D0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17CLEJJOIM@?$AAS?$AAc?$AAt?$AA?$AA@;

	// Token: 0x040003B3 RID: 947 RVA: 0x00059CC8 File Offset: 0x000580C8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17IMNHDEIE@?$AAS?$AAC?$AAT?$AA?$AA@;

	// Token: 0x040003B4 RID: 948 RVA: 0x00059CC0 File Offset: 0x000580C0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17DAGLOGBP@?$AAP?$AAc?$AAl?$AA?$AA@;

	// Token: 0x040003B5 RID: 949 RVA: 0x00059C80 File Offset: 0x00058080
	internal static $ArrayType$$$BY0BP@$$CB_W ??_C@_1DO@DACHCGH@?$AAP?$AAC?$AAL?$AA?0?$AAP?$AAR?$AAN?$AA?0?$AAP?$AAL?$AAT?$AA?0?$AAH?$AAG?$AAL?$AA?0?$AAP?$AAS?$AA?0?$AAH?$AAP?$AAG?$AAL?$AA?0?$AAP?$AAX?$AAL?$AA?0?$AAX?$AAL?$AA?$AA@;

	// Token: 0x040003B6 RID: 950 RVA: 0x00059C78 File Offset: 0x00058078
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17MKHIKODO@?$AAA?$AAf?$AAp?$AA?$AA@;

	// Token: 0x040003B7 RID: 951 RVA: 0x00059C70 File Offset: 0x00058070
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17GNOGAEDG@?$AAA?$AAF?$AAP?$AA?$AA@;

	// Token: 0x040003B8 RID: 952 RVA: 0x00059C68 File Offset: 0x00058068
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17MOOMPJBI@?$AAS?$AAh?$AAp?$AA?$AA@;

	// Token: 0x040003B9 RID: 953 RVA: 0x00059C60 File Offset: 0x00058060
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17GJHCFDBA@?$AAS?$AAH?$AAP?$AA?$AA@;

	// Token: 0x040003BA RID: 954 RVA: 0x00059C58 File Offset: 0x00058058
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17JOCBGIKL@?$AAS?$AAm?$AAp?$AA?$AA@;

	// Token: 0x040003BB RID: 955 RVA: 0x00059C50 File Offset: 0x00058050
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17DJLPMCKD@?$AAS?$AAM?$AAP?$AA?$AA@;

	// Token: 0x040003BC RID: 956 RVA: 0x00059C48 File Offset: 0x00058048
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17KEEHBIKM@?$AAV?$AAp?$AAg?$AA?$AA@;

	// Token: 0x040003BD RID: 957 RVA: 0x00059C40 File Offset: 0x00058040
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17DNJLCKE@?$AAV?$AAP?$AAG?$AA?$AA@;

	// Token: 0x040003BE RID: 958 RVA: 0x00059C38 File Offset: 0x00058038
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17CHCOHBGP@?$AAC?$AAm?$AAx?$AA?$AA@;

	// Token: 0x040003BF RID: 959 RVA: 0x00059C30 File Offset: 0x00058030
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17IALANLGH@?$AAC?$AAM?$AAX?$AA?$AA@;

	// Token: 0x040003C0 RID: 960 RVA: 0x00059C28 File Offset: 0x00058028
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17FENMOLIM@?$AAK?$AAd?$AAc?$AA?$AA@;

	// Token: 0x040003C1 RID: 961 RVA: 0x00059C20 File Offset: 0x00058020
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17PDECEBIE@?$AAK?$AAD?$AAC?$AA?$AA@;

	// Token: 0x040003C2 RID: 962 RVA: 0x00059C18 File Offset: 0x00058018
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17MAOAJOAH@?$AAD?$AAc?$AAs?$AA?$AA@;

	// Token: 0x040003C3 RID: 963 RVA: 0x00059C10 File Offset: 0x00058010
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17GHHODEAP@?$AAD?$AAC?$AAS?$AA?$AA@;

	// Token: 0x040003C4 RID: 964 RVA: 0x00059C08 File Offset: 0x00058008
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17CJHCAMKD@?$AAP?$AAs?$AAp?$AA?$AA@;

	// Token: 0x040003C5 RID: 965 RVA: 0x00059C00 File Offset: 0x00058000
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17IOOMKGKL@?$AAP?$AAS?$AAP?$AA?$AA@;

	// Token: 0x040003C6 RID: 966 RVA: 0x00059BF8 File Offset: 0x00057FF8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17DLJHLJJO@?$AAT?$AAf?$AAx?$AA?$AA@;

	// Token: 0x040003C7 RID: 967 RVA: 0x00059BF0 File Offset: 0x00057FF0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17JMAJBDJG@?$AAT?$AAF?$AAX?$AA?$AA@;

	// Token: 0x040003C8 RID: 968 RVA: 0x00059BE8 File Offset: 0x00057FE8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17IDCIAJMO@?$AAE?$AAc?$AAw?$AA?$AA@;

	// Token: 0x040003C9 RID: 969 RVA: 0x00059BE0 File Offset: 0x00057FE0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17CELGKDMG@?$AAE?$AAC?$AAW?$AA?$AA@;

	// Token: 0x040003CA RID: 970 RVA: 0x00059BD8 File Offset: 0x00057FD8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17HIFMPJGC@?$AAD?$AAc?$AAr?$AA?$AA@;

	// Token: 0x040003CB RID: 971 RVA: 0x00059BD0 File Offset: 0x00057FD0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17NPMCFDGK@?$AAD?$AAC?$AAR?$AA?$AA@;

	// Token: 0x040003CC RID: 972 RVA: 0x00059BC8 File Offset: 0x00057FC8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17LOIJICKF@?$AAF?$AAi?$AAt?$AA?$AA@;

	// Token: 0x040003CD RID: 973 RVA: 0x00059BC0 File Offset: 0x00057FC0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17BJBHCIKN@?$AAF?$AAI?$AAT?$AA?$AA@;

	// Token: 0x040003CE RID: 974 RVA: 0x00059BB8 File Offset: 0x00057FB8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17INMNNBHH@?$AAC?$AAr?$AAw?$AA?$AA@;

	// Token: 0x040003CF RID: 975 RVA: 0x00059BB0 File Offset: 0x00057FB0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17CKFDHLHP@?$AAC?$AAR?$AAW?$AA?$AA@;

	// Token: 0x040003D0 RID: 976 RVA: 0x00059BA8 File Offset: 0x00057FA8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17MJMNDLDK@?$AAC?$AAi?$AAn?$AA?$AA@;

	// Token: 0x040003D1 RID: 977 RVA: 0x00059BA0 File Offset: 0x00057FA0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17GOFDJBDC@?$AAC?$AAI?$AAN?$AA?$AA@;

	// Token: 0x040003D2 RID: 978 RVA: 0x00059B98 File Offset: 0x00057F98
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17IBJEJACL@?$AAS?$AAf?$AAf?$AA?$AA@;

	// Token: 0x040003D3 RID: 979 RVA: 0x00059B90 File Offset: 0x00057F90
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17CGAKDKCD@?$AAS?$AAF?$AAF?$AA?$AA@;

	// Token: 0x040003D4 RID: 980 RVA: 0x00059B88 File Offset: 0x00057F88
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17NKMLOKHF@?$AAS?$AAi?$AAd?$AA?$AA@;

	// Token: 0x040003D5 RID: 981 RVA: 0x00059B80 File Offset: 0x00057F80
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17HNFFEAHN@?$AAS?$AAI?$AAD?$AA?$AA@;

	// Token: 0x040003D6 RID: 982 RVA: 0x00059B78 File Offset: 0x00057F78
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17HFNGIGDF@?$AAW?$AAm?$AAz?$AA?$AA@;

	// Token: 0x040003D7 RID: 983 RVA: 0x00059B70 File Offset: 0x00057F70
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17NCEICMDN@?$AAW?$AAM?$AAZ?$AA?$AA@;

	// Token: 0x040003D8 RID: 984 RVA: 0x00059B68 File Offset: 0x00057F68
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17NADBDPPN@?$AAD?$AAj?$AAv?$AA?$AA@;

	// Token: 0x040003D9 RID: 985 RVA: 0x00059B60 File Offset: 0x00057F60
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17HHKPJFPF@?$AAD?$AAJ?$AAV?$AA?$AA@;

	// Token: 0x040003DA RID: 986 RVA: 0x00059B58 File Offset: 0x00057F58
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17JNMJMEIP@?$AAS?$AAg?$AAm?$AA?$AA@;

	// Token: 0x040003DB RID: 987 RVA: 0x00059B40 File Offset: 0x00057F40
	internal static $ArrayType$$$BY0M@$$CB_W ??_C@_1BI@HBMLOIOC@?$AAS?$AAG?$AAM?$AA?0?$AAM?$AAR?$AAC?$AA?0?$AAJ?$AAP?$AAG?$AA?$AA@;

	// Token: 0x040003DC RID: 988 RVA: 0x00059B38 File Offset: 0x00057F38
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17BDEFBEFJ@?$AAA?$AAb?$AAc?$AA?$AA@;

	// Token: 0x040003DD RID: 989 RVA: 0x00059B28 File Offset: 0x00057F28
	internal static $ArrayType$$$BY07$$CB_W ??_C@_1BA@JJJDEFLH@?$AAA?$AAB?$AAC?$AA?0?$AAN?$AAI?$AAE?$AA?$AA@;

	// Token: 0x040003DE RID: 990 RVA: 0x00059B20 File Offset: 0x00057F20
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17OFNIMCK@?$AAN?$AAa?$AAp?$AA?$AA@;

	// Token: 0x040003DF RID: 991 RVA: 0x00059B18 File Offset: 0x00057F18
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17KJMDCGCC@?$AAN?$AAA?$AAP?$AA?$AA@;

	// Token: 0x040003E0 RID: 992 RVA: 0x00059B10 File Offset: 0x00057F10
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17DNJOGAMI@?$AAJ?$AAb?$AA2?$AA?$AA@;

	// Token: 0x040003E1 RID: 993 RVA: 0x00059B00 File Offset: 0x00057F00
	internal static $ArrayType$$$BY07$$CB_W ??_C@_1BA@DICDJFCD@?$AAJ?$AAB?$AA2?$AA?0?$AAJ?$AAB?$AAG?$AA?$AA@;

	// Token: 0x040003E2 RID: 994 RVA: 0x00059AF8 File Offset: 0x00057EF8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17HMPIPEDN@?$AAA?$AAb?$AAi?$AA?$AA@;

	// Token: 0x040003E3 RID: 995 RVA: 0x00059AE0 File Offset: 0x00057EE0
	internal static $ArrayType$$$BY08$$CB_W ??_C@_1BC@FCADFBJ@?$AAA?$AAB?$AAI?$AAC?$AA?0?$AAI?$AAC?$AAA?$AA?$AA@;

	// Token: 0x040003E4 RID: 996 RVA: 0x00059AD8 File Offset: 0x00057ED8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17JIPPBEBO@?$AAH?$AAd?$AAp?$AA?$AA@;

	// Token: 0x040003E5 RID: 997 RVA: 0x00059AC8 File Offset: 0x00057EC8
	internal static $ArrayType$$$BY07$$CB_W ??_C@_1BA@LCFHNLID@?$AAW?$AAD?$AAP?$AA?0?$AAH?$AAD?$AAP?$AA?$AA@;

	// Token: 0x040003E6 RID: 998 RVA: 0x00059AC0 File Offset: 0x00057EC0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17GOLGMKFG@?$AAX?$AAp?$AAs?$AA?$AA@;

	// Token: 0x040003E7 RID: 999 RVA: 0x00059AB8 File Offset: 0x00057EB8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17MJCIGAFO@?$AAX?$AAP?$AAS?$AA?$AA@;

	// Token: 0x040003E8 RID: 1000 RVA: 0x00059AB0 File Offset: 0x00057EB0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17HDIAMDFI@?$AAJ?$AAp?$AA2?$AA?$AA@;

	// Token: 0x040003E9 RID: 1001 RVA: 0x00059AA0 File Offset: 0x00057EA0
	internal static $ArrayType$$$BY07$$CB_W ??_C@_1BA@GPGFBKLF@?$AAJ?$AAP?$AAX?$AA?0?$AAJ?$AAP?$AA2?$AA?$AA@;

	// Token: 0x040003EA RID: 1002 RVA: 0x00059A98 File Offset: 0x00057E98
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17LMEKFGDK@?$AAM?$AAn?$AAg?$AA?$AA@;

	// Token: 0x040003EB RID: 1003 RVA: 0x00059A90 File Offset: 0x00057E90
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17BLNEPMDC@?$AAM?$AAN?$AAG?$AA?$AA@;

	// Token: 0x040003EC RID: 1004 RVA: 0x00059A88 File Offset: 0x00057E88
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17BJPDABOH@?$AAM?$AAi?$AAf?$AA?$AA@;

	// Token: 0x040003ED RID: 1005 RVA: 0x00059A80 File Offset: 0x00057E80
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17LOGNKLOP@?$AAM?$AAI?$AAF?$AA?$AA@;

	// Token: 0x040003EE RID: 1006 RVA: 0x00059A78 File Offset: 0x00057E78
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17PPBBDBD@?$AAE?$AA0?$AA0?$AA?$AA@;

	// Token: 0x040003EF RID: 1007 RVA: 0x00059A70 File Offset: 0x00057E70
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17EJPLKPGO@?$AAT?$AAd?$AAb?$AA?$AA@;

	// Token: 0x040003F0 RID: 1008 RVA: 0x00059A68 File Offset: 0x00057E68
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17OOGFAFGG@?$AAT?$AAD?$AAB?$AA?$AA@;

	// Token: 0x040003F1 RID: 1009 RVA: 0x00059A60 File Offset: 0x00057E60
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17BILFBKAF@?$AAS?$AAn?$AAp?$AA?$AA@;

	// Token: 0x040003F2 RID: 1010 RVA: 0x00059A58 File Offset: 0x00057E58
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17LPCLLAAN@?$AAS?$AAN?$AAP?$AA?$AA@;

	// Token: 0x040003F3 RID: 1011 RVA: 0x00059A50 File Offset: 0x00057E50
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17BKKCAILG@?$AAX?$AAl?$AAs?$AA?$AA@;

	// Token: 0x040003F4 RID: 1012 RVA: 0x00059A48 File Offset: 0x00057E48
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17LNDMKCLO@?$AAX?$AAL?$AAS?$AA?$AA@;

	// Token: 0x040003F5 RID: 1013 RVA: 0x00059A40 File Offset: 0x00057E40
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17OHDLAJOD@?$AAD?$AAo?$AAc?$AA?$AA@;

	// Token: 0x040003F6 RID: 1014 RVA: 0x00059A38 File Offset: 0x00057E38
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17EAKFKDOL@?$AAD?$AAO?$AAC?$AA?$AA@;

	// Token: 0x040003F7 RID: 1015 RVA: 0x00059A30 File Offset: 0x00057E30
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17EJJGMMDH@?$AAA?$AAn?$AAz?$AA?$AA@;

	// Token: 0x040003F8 RID: 1016 RVA: 0x00059A28 File Offset: 0x00057E28
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17OOAIGGDP@?$AAA?$AAN?$AAZ?$AA?$AA@;

	// Token: 0x040003F9 RID: 1017 RVA: 0x00059A20 File Offset: 0x00057E20
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17CAIEOJFK@?$AAP?$AAp?$AAt?$AA?$AA@;

	// Token: 0x040003FA RID: 1018 RVA: 0x00059A18 File Offset: 0x00057E18
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17IHBKEDFC@?$AAP?$AAP?$AAT?$AA?$AA@;

	// Token: 0x040003FB RID: 1019 RVA: 0x00059A10 File Offset: 0x00057E10
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17OAOONMKM@?$AAJ?$AAp?$AAm?$AA?$AA@;

	// Token: 0x040003FC RID: 1020 RVA: 0x00059A08 File Offset: 0x00057E08
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17EHHAHGKE@?$AAJ?$AAP?$AAM?$AA?$AA@;

	// Token: 0x040003FD RID: 1021 RVA: 0x00059A00 File Offset: 0x00057E00
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17MJHEJOEP@?$AAV?$AAf?$AAf?$AA?$AA@;

	// Token: 0x040003FE RID: 1022 RVA: 0x000599F8 File Offset: 0x00057DF8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17GOOKDEEH@?$AAV?$AAF?$AAF?$AA?$AA@;

	// Token: 0x040003FF RID: 1023 RVA: 0x000599F0 File Offset: 0x00057DF0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17GACDNJHN@?$AAD?$AAo?$AAx?$AA?$AA@;

	// Token: 0x04000400 RID: 1024 RVA: 0x000599E0 File Offset: 0x00057DE0
	internal static $ArrayType$$$BY04$$CB_W ??_C@_19PMOMLPJN@?$AAD?$AAO?$AAC?$AAX?$AA?$AA@;

	// Token: 0x04000401 RID: 1025 RVA: 0x000599D8 File Offset: 0x00057DD8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17MNKDIPLH@?$AAX?$AAl?$AAx?$AA?$AA@;

	// Token: 0x04000402 RID: 1026 RVA: 0x000599C8 File Offset: 0x00057DC8
	internal static $ArrayType$$$BY04$$CB_W ??_C@_19EMCHNLID@?$AAX?$AAL?$AAS?$AAX?$AA?$AA@;

	// Token: 0x04000403 RID: 1027 RVA: 0x000599C0 File Offset: 0x00057DC0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17GKFCFGOC@?$AAP?$AAp?$AAx?$AA?$AA@;

	// Token: 0x04000404 RID: 1028 RVA: 0x000599B0 File Offset: 0x00057DB0
	internal static $ArrayType$$$BY04$$CB_W ??_C@_19GJOBIPKL@?$AAP?$AAP?$AAT?$AAX?$AA?$AA@;

	// Token: 0x04000405 RID: 1029 RVA: 0x000599A8 File Offset: 0x00057DA8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17EMHBJAI@?$AAJ?$AAx?$AAr?$AA?$AA@;

	// Token: 0x04000406 RID: 1030 RVA: 0x00059980 File Offset: 0x00057D80
	internal static $ArrayType$$$BY0BB@$$CB_W ??_C@_1CC@PKAFEBJP@?$AAJ?$AAP?$AAG?$AA?0?$AAJ?$AAP?$AAE?$AAG?$AA?0?$AAH?$AAD?$AAP?$AA?0?$AAJ?$AAX?$AAR?$AA?$AA@;

	// Token: 0x04000407 RID: 1031 RVA: 0x00059978 File Offset: 0x00057D78
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17CEDMDOOA@?$AAJ?$AAl?$AAs?$AA?$AA@;

	// Token: 0x04000408 RID: 1032 RVA: 0x00059950 File Offset: 0x00057D50
	internal static $ArrayType$$$BY0BB@$$CB_W ??_C@_1CC@NKPOGGHH@?$AAJ?$AAP?$AAG?$AA?0?$AAJ?$AAP?$AAE?$AAG?$AA?0?$AAH?$AAD?$AAP?$AA?0?$AAJ?$AAL?$AAS?$AA?$AA@;

	// Token: 0x04000409 RID: 1033 RVA: 0x00059948 File Offset: 0x00057D48
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17KHCHDJKK@?$AAD?$AAc?$AAf?$AA?$AA@;

	// Token: 0x0400040A RID: 1034 RVA: 0x00059940 File Offset: 0x00057D40
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17LJJDKC@?$AAD?$AAC?$AAF?$AA?$AA@;

	// Token: 0x0400040B RID: 1035 RVA: 0x00059938 File Offset: 0x00057D38
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17EAMIHFKN@?$AAM?$AAo?$AAb?$AA?$AA@;

	// Token: 0x0400040C RID: 1036 RVA: 0x00059930 File Offset: 0x00057D30
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17OHFGNPKF@?$AAM?$AAO?$AAB?$AA?$AA@;

	// Token: 0x0400040D RID: 1037 RVA: 0x00059928 File Offset: 0x00057D28
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17FDLHAKK@?$AAP?$AAu?$AAb?$AA?$AA@;

	// Token: 0x0400040E RID: 1038 RVA: 0x00059920 File Offset: 0x00057D20
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17KCKFNKKC@?$AAP?$AAU?$AAB?$AA?$AA@;

	// Token: 0x0400040F RID: 1039 RVA: 0x00059918 File Offset: 0x00057D18
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17DIAAFIMA@?$AAI?$AAn?$AAg?$AA?$AA@;

	// Token: 0x04000410 RID: 1040 RVA: 0x00059910 File Offset: 0x00057D10
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17JPJOPCMI@?$AAI?$AAN?$AAG?$AA?$AA@;

	// Token: 0x04000411 RID: 1041 RVA: 0x00059908 File Offset: 0x00057D08
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17KGBAJLPE@?$AAP?$AAs?$AAt?$AA?$AA@;

	// Token: 0x04000412 RID: 1042 RVA: 0x000598E8 File Offset: 0x00057CE8
	internal static $ArrayType$$$BY0BA@$$CB_W ??_C@_1CA@CGHKLFNA@?$AAP?$AAS?$AAT?$AA?0?$AAM?$AAS?$AAG?$AA?0?$AAE?$AAM?$AAL?$AA?0?$AAM?$AAH?$AAT?$AA?$AA@;

	// Token: 0x04000413 RID: 1043 RVA: 0x000598E0 File Offset: 0x00057CE0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17MDELHEPN@?$AAX?$AAm?$AAp?$AA?$AA@;

	// Token: 0x04000414 RID: 1044 RVA: 0x000598D8 File Offset: 0x00057CD8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17GENFNOPF@?$AAX?$AAM?$AAP?$AA?$AA@;

	// Token: 0x04000415 RID: 1045 RVA: 0x0005A138 File Offset: 0x00058538
	internal static $ArrayType$$$BY0M@$$CBD ??_C@_0M@CFJEDECL@fltFreeData?$AA@;

	// Token: 0x04000416 RID: 1046 RVA: 0x0005A150 File Offset: 0x00058550
	internal static $ArrayType$$$BY0CJ@$$CB_W ??_C@_1FC@GHHGJOBM@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAf?$AAi?$AAl?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAa?$AAn?$AAa?$AAg?$AAe?$AAd?$AAF?$AAi@;

	// Token: 0x04000417 RID: 1047 RVA: 0x0005A1A8 File Offset: 0x000585A8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17JGPMEAPG@?$AAD?$AAI?$AAC?$AA?$AA@;

	// Token: 0x04000418 RID: 1048 RVA: 0x0005A1B0 File Offset: 0x000585B0
	internal static $ArrayType$$$BY0BA@$$CB_W ??_C@_1CA@HGNDEHFM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAD?$AAi?$AAc?$AAo?$AAm?$AA?$AA@;

	// Token: 0x04000419 RID: 1049 RVA: 0x0005A1D0 File Offset: 0x000585D0
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17DKFHGOIH@?$AAS?$AAG?$AAM?$AA?$AA@;

	// Token: 0x0400041A RID: 1050 RVA: 0x0005A1D8 File Offset: 0x000585D8
	internal static $ArrayType$$$BY0O@$$CB_W ??_C@_1BM@IGOIBMGB@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAM?$AAr?$AAc?$AA?$AA@;

	// Token: 0x0400041B RID: 1051 RVA: 0x0005A1F8 File Offset: 0x000585F8
	internal static $ArrayType$$$BY03$$CB_W ??_C@_17HECMMGGO@?$AAJ?$AAP?$AA2?$AA?$AA@;

	// Token: 0x0400041C RID: 1052 RVA: 0x0005A200 File Offset: 0x00058600
	internal static $ArrayType$$$BY0BD@$$CB_W ??_C@_1CG@BADOCAHF@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAJ?$AAp?$AAe?$AAg?$AA2?$AA0?$AA0?$AA0?$AA?$AA@;

	// Token: 0x0400041D RID: 1053 RVA: 0x0005A228 File Offset: 0x00058628
	internal static $ArrayType$$$BY0O@$$CB_W ??_C@_1BM@IDAHCJCP@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAP?$AAd?$AAf?$AA?$AA@;

	// Token: 0x0400041E RID: 1054 RVA: 0x0005A248 File Offset: 0x00058648
	internal static $ArrayType$$$BY0O@$$CB_W ??_C@_1BM@PLCKOKDJ@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAS?$AAv?$AAg?$AA?$AA@;

	// Token: 0x0400041F RID: 1055 RVA: 0x0005A268 File Offset: 0x00058668
	internal static $ArrayType$$$BY0BE@$$CB_W ??_C@_1CI@JHLDOIHO@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AA?$CF?$AAs?$AA?$AA@;

	// Token: 0x04000420 RID: 1056 RVA: 0x0005A290 File Offset: 0x00058690
	internal static $ArrayType$$$BY0BM@$$CB_W ??_C@_1DI@PMBHPPIB@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AA?$CF?$AAs?$AA?4?$AA?$CF?$AAs?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@;

	// Token: 0x04000421 RID: 1057 RVA: 0x000D3E88 File Offset: 0x000D2288
	internal static _RTL_CRITICAL_SECTION critsec;

	// Token: 0x04000422 RID: 1058 RVA: 0x000D3EB0 File Offset: 0x000D22B0
	internal unsafe static _FILEFILTER* pPriorLast;

	// Token: 0x04000423 RID: 1059 RVA: 0x000D3EB8 File Offset: 0x000D22B8
	internal unsafe static _FILEFILTER* pPriorFirst;

	// Token: 0x04000424 RID: 1060 RVA: 0x000D3E84 File Offset: 0x000D2284
	internal static LOAD_STATES nLoadState;

	// Token: 0x04000425 RID: 1061 RVA: 0x000D6E44 File Offset: 0x000D5244
	internal static uint uCacheCount;

	// Token: 0x04000426 RID: 1062 RVA: 0x000C6468 File Offset: 0x000C4868
	internal static uint uCacheMaxCount;

	// Token: 0x04000427 RID: 1063 RVA: 0x000C6464 File Offset: 0x000C4864
	internal static uint uFixedCount;

	// Token: 0x04000428 RID: 1064 RVA: 0x000C7230 File Offset: 0x000C5630
	internal static $ArrayType$$$BY0EAA@_W aPreloadFilters;

	// Token: 0x04000429 RID: 1065 RVA: 0x000D6E50 File Offset: 0x000D5250
	internal static $ArrayType$$$BY0EAA@_W aIgnoreFilters;

	// Token: 0x0400042A RID: 1066 RVA: 0x000C6470 File Offset: 0x000C4870
	internal static $ArrayType$$$BY0GO@U_INTFILTERINFO@@ Filters;

	// Token: 0x0400042B RID: 1067 RVA: 0x000D4020 File Offset: 0x000D2420
	internal static $ArrayType$$$BY0GO@U_FILEFILTER@@ FileMaster;

	// Token: 0x0400042C RID: 1068 RVA: 0x000C7DE8 File Offset: 0x000C61E8
	public static method __m2mep@?ManagedIsFilterFunctionOk@@$$FYAHPEAU_FILEFILTER@@PEAD@Z;

	// Token: 0x0400042D RID: 1069 RVA: 0x000C7DD8 File Offset: 0x000C61D8
	public static method __m2mep@?ManagedGetFltFunction@@$$FYAP6A_JXZHPEAD@Z;

	// Token: 0x0400042E RID: 1070 RVA: 0x000C7DC8 File Offset: 0x000C61C8
	public static method __m2mep@?ManagedFLTGETTAG@@$$FYAHHPEAU_GETTAGDISPATCH@@@Z;

	// Token: 0x0400042F RID: 1071 RVA: 0x000C7DB8 File Offset: 0x000C61B8
	public static method __m2mep@?ManagedFLTSETTAG@@$$FYAHHPEAU_SETTAGDISPATCH@@@Z;

	// Token: 0x04000430 RID: 1072 RVA: 0x000C7DA8 File Offset: 0x000C61A8
	public static method __m2mep@?ManagedFLTDELETETAG@@$$FYAHHPEAU_DELETETAGDISPATCH@@@Z;

	// Token: 0x04000431 RID: 1073 RVA: 0x000C7D98 File Offset: 0x000C6198
	public static method __m2mep@?ManagedFLTDELETECOMMENT@@$$FYAHHPEAU_DELETECOMMENTDISPATCH@@@Z;

	// Token: 0x04000432 RID: 1074 RVA: 0x000C7D88 File Offset: 0x000C6188
	public static method __m2mep@?ManagedFLTENUMTAGS@@$$FYAHHPEAU_ENUMTAGSDISPATCH@@@Z;

	// Token: 0x04000433 RID: 1075 RVA: 0x000C7D78 File Offset: 0x000C6178
	public static method __m2mep@?ManagedFLTCOMMENT@@$$FYAHHPEAU_COMMENTDISPATCH@@@Z;

	// Token: 0x04000434 RID: 1076 RVA: 0x000C7D68 File Offset: 0x000C6168
	public static method __m2mep@?ManagedFLTSIZECOMMENT@@$$FYAHHPEAU_SIZECOMMENTDISPATCH@@@Z;

	// Token: 0x04000435 RID: 1077 RVA: 0x000C7D58 File Offset: 0x000C6158
	public static method __m2mep@?ManagedFLTGETCOMMENT@@$$FYAHHPEAU_GETCOMMENTDISPATCH@@@Z;

	// Token: 0x04000436 RID: 1078 RVA: 0x000C7D48 File Offset: 0x000C6148
	public static method __m2mep@?ManagedFLTSETCOMMENT@@$$FYAHHPEAU_SETCOMMENTDISPATCH@@@Z;

	// Token: 0x04000437 RID: 1079 RVA: 0x000C7D38 File Offset: 0x000C6138
	public static method __m2mep@?ManagedFLTSETGEOKEY@@$$FYAHHPEAU_SETGEOKEYDISPATCH@@@Z;

	// Token: 0x04000438 RID: 1080 RVA: 0x000C7D28 File Offset: 0x000C6128
	public static method __m2mep@?ManagedFLTENUMGEOKEYS@@$$FYAHHPEAU_ENUMGEOKEYSDISPATCH@@@Z;

	// Token: 0x04000439 RID: 1081 RVA: 0x000C7D18 File Offset: 0x000C6118
	public static method __m2mep@?ManagedFLTGETRES@@$$FYAHHPEAU_GETRESDISPATCH@@@Z;

	// Token: 0x0400043A RID: 1082 RVA: 0x000C7D08 File Offset: 0x000C6108
	public static method __m2mep@?ManagedFLTLOAD@@$$FYAHHPEAU_LOADDISPATCH@@@Z;

	// Token: 0x0400043B RID: 1083 RVA: 0x000C7CF8 File Offset: 0x000C60F8
	public static method __m2mep@?ManagedFLTSAVE@@$$FYAHHPEAU_SAVEDISPATCH@@@Z;

	// Token: 0x0400043C RID: 1084 RVA: 0x000C7CE8 File Offset: 0x000C60E8
	public static method __m2mep@?ManagedFLTGETSTAMP@@$$FYAHHPEAU_GETSTAMPDISPATCH@@@Z;

	// Token: 0x0400043D RID: 1085 RVA: 0x000C7CD8 File Offset: 0x000C60D8
	public static method __m2mep@?ManagedFLTSETSTAMP@@$$FYAHHPEAU_SETSTAMPDISPATCH@@@Z;

	// Token: 0x0400043E RID: 1086 RVA: 0x000C7CC8 File Offset: 0x000C60C8
	public static method __m2mep@?ManagedFLTSTARTCOMPRESSBUFFER@@$$FYAHHPEAU_STARTCOMPRESSBUFFERDISPATCH@@@Z;

	// Token: 0x0400043F RID: 1087 RVA: 0x000C7CB8 File Offset: 0x000C60B8
	public static method __m2mep@?ManagedFLTCOMPRESSBUFFER@@$$FYAHHPEAU_COMPRESSBUFFERDISPATCH@@@Z;

	// Token: 0x04000440 RID: 1088 RVA: 0x000C7CA8 File Offset: 0x000C60A8
	public static method __m2mep@?ManagedFLTENDCOMPRESSBUFFER@@$$FYAHHPEAU_ENDCOMPRESSBUFFERDISPATCH@@@Z;

	// Token: 0x04000441 RID: 1089 RVA: 0x000C7C98 File Offset: 0x000C6098
	public static method __m2mep@?ManagedFLTENUMDIMENSIONS@@$$FYAHHPEAU_ENUMDIMENSIONSDISPATCH@@@Z;

	// Token: 0x04000442 RID: 1090 RVA: 0x000C7C88 File Offset: 0x000C6088
	public static method __m2mep@?ManagedFLTSETDIMENSION@@$$FYAHHPEAU_SETDIMENSIONDISPATCH@@@Z;

	// Token: 0x04000443 RID: 1091 RVA: 0x000C7C78 File Offset: 0x000C6078
	public static method __m2mep@?ManagedFLTGETDIMENSION@@$$FYAHHPEAU_GETDIMENSIONDISPATCH@@@Z;

	// Token: 0x04000444 RID: 1092 RVA: 0x000C7C68 File Offset: 0x000C6068
	public static method __m2mep@?ManagedFLTGETTRANSFORMS@@$$FYAHHPEAU_GETTRANSFORMSDISPATCH@@@Z;

	// Token: 0x04000445 RID: 1093 RVA: 0x000C7C58 File Offset: 0x000C6058
	public static method __m2mep@?ManagedFLTSETTRANSFORMS@@$$FYAHHPEAU_SETTRANSFORMSDISPATCH@@@Z;

	// Token: 0x04000446 RID: 1094 RVA: 0x000C7C48 File Offset: 0x000C6048
	public static method __m2mep@?ManagedFLTSTARTSAVEDATA@@$$FYAHHPEAU_SAVEDATADISPATCH@@@Z;

	// Token: 0x04000447 RID: 1095 RVA: 0x000C7C38 File Offset: 0x000C6038
	public static method __m2mep@?ManagedFLTSAVEDATA@@$$FYAHHPEAU_SAVEDATADISPATCH@@@Z;

	// Token: 0x04000448 RID: 1096 RVA: 0x000C7C28 File Offset: 0x000C6028
	public static method __m2mep@?ManagedFLTSTOPSAVEDATA@@$$FYAHHPEAU_SAVEDATADISPATCH@@@Z;

	// Token: 0x04000449 RID: 1097 RVA: 0x000C7C18 File Offset: 0x000C6018
	public static method __m2mep@?ManagedFLTDELETEPAGE@@$$FYAHHPEAU_DELETEPAGEDISPATCH@@@Z;

	// Token: 0x0400044A RID: 1098 RVA: 0x000C7C08 File Offset: 0x000C6008
	public static method __m2mep@?ManagedFLTTRANSFORM@@$$FYAHHPEAU_TRANSFORMDISPATCH@@@Z;

	// Token: 0x0400044B RID: 1099 RVA: 0x000C7BF8 File Offset: 0x000C5FF8
	public static method __m2mep@?ManagedFLTGETEXTENSION@@$$FYAHHPEAU_GETEXTENSIONDISPATCH@@@Z;

	// Token: 0x0400044C RID: 1100 RVA: 0x000C7BE8 File Offset: 0x000C5FE8
	public static method __m2mep@?ManagedFLTGETMARKERS@@$$FYAHHPEAU_GETMARKERSDISPATCH@@@Z;

	// Token: 0x0400044D RID: 1101 RVA: 0x000C7BD8 File Offset: 0x000C5FD8
	public static method __m2mep@?ManagedFLTCOMPACT@@$$FYAHHPEAU_COMPACTDISPATCH@@@Z;

	// Token: 0x0400044E RID: 1102 RVA: 0x000C7BC8 File Offset: 0x000C5FC8
	public static method __m2mep@?ManagedFLTLOADCMYKARRAY@@$$FYAHHPEAU_LOADCMYKARRAYDISPATCH@@@Z;

	// Token: 0x0400044F RID: 1103 RVA: 0x000C7BB8 File Offset: 0x000C5FB8
	public static method __m2mep@?ManagedFLTSAVECMYKARRAY@@$$FYAHHPEAU_SAVECMYKARRAYDISPATCH@@@Z;

	// Token: 0x04000450 RID: 1104 RVA: 0x000C7BA8 File Offset: 0x000C5FA8
	public static method __m2mep@?ManagedFLTINFO@@$$FYAHHPEAU_INFODISPATCH@@@Z;

	// Token: 0x04000451 RID: 1105 RVA: 0x000C9848 File Offset: 0x000C7C48
	public static method __m2mep@?ManagedFLTFREEDATA@?A0x12961aa3@@$$FYAHHPEAXW4DATATYPE@@@Z;

	// Token: 0x04000452 RID: 1106 RVA: 0x000C7B98 File Offset: 0x000C5F98
	public static method __m2mep@?ManagedFLTREADFILEMETADATAITEMS@@$$FYAHHPEAU_READFILEMETADATAITEMSDISPATCH@@@Z;

	// Token: 0x04000453 RID: 1107 RVA: 0x000C7B88 File Offset: 0x000C5F88
	public static method __m2mep@?LoadFileFilter@?A0x12961aa3@@$$FYAXPEAU_FILEFILTER@@@Z;

	// Token: 0x04000454 RID: 1108 RVA: 0x000C7B78 File Offset: 0x000C5F78
	public static method __m2mep@?UnloadFileFilter@?A0x12961aa3@@$$FYAXPEAU_FILEFILTER@@@Z;

	// Token: 0x04000455 RID: 1109 RVA: 0x000C7B68 File Offset: 0x000C5F68
	public static method __m2mep@?IsFilterMissing@@$$FYAHH@Z;

	// Token: 0x04000456 RID: 1110 RVA: 0x000C9838 File Offset: 0x000C7C38
	public static method __m2mep@?ManagedUseFilter@?A0x12961aa3@@$$FYAHPEAU_FILEFILTER@@@Z;

	// Token: 0x04000457 RID: 1111 RVA: 0x000C7B58 File Offset: 0x000C5F58
	public static method __m2mep@?ManagedUnuseFilter@?A0x12961aa3@@$$FYAHHPEAU_FILEFILTER@@@Z;

	// Token: 0x04000458 RID: 1112 RVA: 0x000C9828 File Offset: 0x000C7C28
	public static method __m2mep@?IgnoreFilters@?A0x12961aa3@@$$FYAHQEAU_FILEFILTER@@@Z;

	// Token: 0x04000459 RID: 1113 RVA: 0x000C9818 File Offset: 0x000C7C18
	public static method __m2mep@?LoadFixedFilters@?A0x12961aa3@@$$FYAHQEAU_FILEFILTER@@@Z;

	// Token: 0x0400045A RID: 1114 RVA: 0x000C9808 File Offset: 0x000C7C08
	public static method __m2mep@??$L_SetMemory@U_FILEFILTER@@@LT_Namespace@@$$FYAXPEAU_FILEFILTER@@H_K@Z;

	// Token: 0x0400045B RID: 1115 RVA: 0x000C7B48 File Offset: 0x000C5F48
	public static method __m2mep@??$_wcsupr_s@$0BAI@@@$$FYAHAEAY0BAI@_W@Z;

	// Token: 0x0400045C RID: 1116 RVA: 0x000C7B38 File Offset: 0x000C5F38
	public static method __m2mep@??$wcscpy_s@$07@@$$FYAHAEAY07_WPEB_W@Z;

	// Token: 0x0400045D RID: 1117 RVA: 0x0005A2D0 File Offset: 0x000586D0
	internal static $ArrayType$$$BY0CD@$$CB_W ??_C@_1EG@HGIIBCJN@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAf?$AAi?$AAl?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAa?$AAr?$AAk?$AAe?$AAr?$AAs?$AA?4?$AAc@;

	// Token: 0x0400045E RID: 1118 RVA: 0x000C97F8 File Offset: 0x000C7BF8
	public static method __m2mep@??$L_MoveMemory@EE@LT_Namespace@@$$FYAXPEAEPEBE_K@Z;

	// Token: 0x0400045F RID: 1119 RVA: 0x0005A318 File Offset: 0x00058718
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@HOALMIFJ@?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?6?$AA?$AA@;

	// Token: 0x04000460 RID: 1120 RVA: 0x0005A350 File Offset: 0x00058750
	internal static $ArrayType$$$BY0BM@$$CB_W ??_C@_1DI@EMDDEOIL@?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?5?$AAL?$AA_?$AAW?$AAr?$AAi?$AAt?$AAe?$AAF?$AAi?$AAl?$AAe?$AAT?$AAa?$AAg?$AAM?$AAe?$AAm?$AAo?$AAr?$AAy?$AA?6?$AA?$AA@;

	// Token: 0x04000461 RID: 1121 RVA: 0x0005A390 File Offset: 0x00058790
	internal static $ArrayType$$$BY0EN@$$CB_W ??_C@_1JK@BIIDFGKF@?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?5?$AA?$CK?$AAp?$AAh?$AAH?$AAa?$AAn?$AAd?$AAl?$AAe?$AA?5?$AAw?$AAa?$AAs?$AA?5?$AAn?$AAo?$AAn?$AA?9?$AAN?$AAU?$AAL?$AAL?$AA?4?$AA?5?$AA?5?$AAA@;

	// Token: 0x04000462 RID: 1122 RVA: 0x0005A430 File Offset: 0x00058830
	internal static $ArrayType$$$BY0CG@$$CB_W ??_C@_1EM@KLMECAJD@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAf?$AAi?$AAl?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAe?$AAm?$AAC?$AAo?$AAm?$AAm?$AAe?$AAn@;

	// Token: 0x04000463 RID: 1123 RVA: 0x0005A480 File Offset: 0x00058880
	internal static $ArrayType$$$BY0CD@$$CB_W ??_C@_1EG@PBLDNPHK@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAf?$AAi?$AAl?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAe?$AAm?$AAF?$AAi?$AAl?$AAe?$AA?4?$AAc@;

	// Token: 0x04000464 RID: 1124 RVA: 0x0005A4C8 File Offset: 0x000588C8
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@FBACDJEN@?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?$CD?$AA?5?$AAL?$AA_?$AAS?$AAa?$AAv?$AAe?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AAM?$AAe?$AAm?$AAo?$AAr?$AAy?$AA?6?$AA?$AA@;

	// Token: 0x04000465 RID: 1125 RVA: 0x0005A500 File Offset: 0x00058900
	internal static $ArrayType$$$BY06$$CB_W ??_C@_1O@LMEEEHLB@?$AAO?$AAf?$AAf?$AAs?$AAe?$AAt?$AA?$AA@;

	// Token: 0x04000466 RID: 1126 RVA: 0x0005A510 File Offset: 0x00058910
	internal static $ArrayType$$$BY0BO@$$CB_W ??_C@_1DM@DELKALC@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAR?$AAt?$AAf?$AA?4?$AAR?$AAt?$AAf?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@;

	// Token: 0x04000467 RID: 1127 RVA: 0x0005A550 File Offset: 0x00058950
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@OLGGHLDK@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAR?$AAt?$AAf?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x04000468 RID: 1128 RVA: 0x0005A588 File Offset: 0x00058988
	internal static $ArrayType$$$BY0BG@$$CBD ??_C@_0BG@GBKNNCCL@L_GetEmfHandleFromRtf?$AA@;

	// Token: 0x04000469 RID: 1129 RVA: 0x0005A5A0 File Offset: 0x000589A0
	internal static $ArrayType$$$BY0BO@$$CB_W ??_C@_1DM@BKFPLECD@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAH?$AAt?$AAm?$AA?4?$AAH?$AAt?$AAm?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@;

	// Token: 0x0400046A RID: 1130 RVA: 0x0005A5E0 File Offset: 0x000589E0
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@JIHINJEA@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAH?$AAt?$AAm?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x0400046B RID: 1131 RVA: 0x0005A618 File Offset: 0x00058A18
	internal static $ArrayType$$$BY0BG@$$CBD ??_C@_0BG@LNPNLMBL@L_GetEmfHandleFromHtm?$AA@;

	// Token: 0x0400046C RID: 1132 RVA: 0x0005A630 File Offset: 0x00058A30
	internal static $ArrayType$$$BY0BO@$$CB_W ??_C@_1DM@COLLMLKP@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAT?$AAx?$AAt?$AA?4?$AAT?$AAx?$AAt?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@;

	// Token: 0x0400046D RID: 1133 RVA: 0x0005A670 File Offset: 0x00058A70
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@MFOEOMLG@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAT?$AAx?$AAt?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x0400046E RID: 1134 RVA: 0x0005A6A8 File Offset: 0x00058AA8
	internal static $ArrayType$$$BY0BG@$$CBD ??_C@_0BG@DFCIAEEA@L_GetEmfHandleFromTxt?$AA@;

	// Token: 0x0400046F RID: 1135 RVA: 0x0005A6C0 File Offset: 0x00058AC0
	internal static $ArrayType$$$BY0BD@$$CBD ??_C@_0BD@GNGIODFC@L_GetRasterPdfInfo?$AA@;

	// Token: 0x04000470 RID: 1136 RVA: 0x000C7B28 File Offset: 0x000C5F28
	public static method __m2mep@?GetEmfHandleFromRtf@?A0x652ac8e9@@$$FYAHPEA_WHPEAU_FILERTFOPTIONS@@PEAU_RASTERIZEDOCOPTIONS@@PEAPEAUHENHMETAFILE__@@@Z;

	// Token: 0x04000471 RID: 1137 RVA: 0x000C7B18 File Offset: 0x000C5F18
	public static method __m2mep@?GetEmfHandleFromHtm@?A0x652ac8e9@@$$FYAHPEA_WHPEAU_RASTERIZEDOCOPTIONS@@PEAPEAUHENHMETAFILE__@@@Z;

	// Token: 0x04000472 RID: 1138 RVA: 0x000C7B08 File Offset: 0x000C5F08
	public static method __m2mep@?GetEmfHandleFromTxt@?A0x652ac8e9@@$$FYAHPEA_WHPEAU_FILETXTOPTIONS@@PEAU_RASTERIZEDOCOPTIONS@@PEAPEAUHENHMETAFILE__@@@Z;

	// Token: 0x04000473 RID: 1139 RVA: 0x000C7AF8 File Offset: 0x000C5EF8
	public static method __m2mep@?GetRasterPdfInfo@?A0x652ac8e9@@$$FYAHPEA_WHPEAU_RASTERPDFINFO@@@Z;

	// Token: 0x04000474 RID: 1140 RVA: 0x0005A6E0 File Offset: 0x00058AE0
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@DKAOHBNE@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAf?$AAi?$AAl?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAS?$AAa?$AAv?$AAe?$AAF?$AAi?$AAl?$AAe?$AA?4@;

	// Token: 0x04000475 RID: 1141 RVA: 0x0005A728 File Offset: 0x00058B28
	internal static $ArrayType$$$BY01$$CBD ??_C@_01LOCGONAA@?$AA?$AA@;

	// Token: 0x04000476 RID: 1142 RVA: 0x0005A730 File Offset: 0x00058B30
	internal static $ArrayType$$$BY0BH@$$CBD ??_C@_0BH@PGECPAA@LEADTOOLS?5?9?5Unlicensed?$AA@;

	// Token: 0x04000477 RID: 1143 RVA: 0x000C7AE8 File Offset: 0x000C5EE8
	public static method __m2mep@?GetToolkitLevel@?A0x7b3f7867@@$$FYAHXZ;

	// Token: 0x04000478 RID: 1144 RVA: 0x000C97E8 File Offset: 0x000C7BE8
	public static method __m2mep@??$L_SetMemory@$$BY0BAA@UtagRGBQUAD@@@LT_Namespace@@$$FYAXPEAY0BAA@UtagRGBQUAD@@H_K@Z;

	// Token: 0x04000479 RID: 1145 RVA: 0x000C97D8 File Offset: 0x000C7BD8
	public static method __m2mep@??$L_SetMemory@U_SAVEDATADISPATCH@@@LT_Namespace@@$$FYAXPEAU_SAVEDATADISPATCH@@H_K@Z;

	// Token: 0x0400047A RID: 1146 RVA: 0x000C97C8 File Offset: 0x000C7BC8
	public static method __m2mep@??$L_CompareMemory@UtagRGBQUAD@@U1@@LT_Namespace@@$$FYAHPEBUtagRGBQUAD@@0_K@Z;

	// Token: 0x0400047B RID: 1147 RVA: 0x0005A750 File Offset: 0x00058B50
	internal static $ArrayType$$$BY0CC@$$CB_W ??_C@_1EE@PMHOGOCI@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAf?$AAi?$AAl?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAT?$AAh?$AAr?$AAe?$AAa?$AAd?$AA?4?$AAc?$AAp@;

	// Token: 0x0400047C RID: 1148 RVA: 0x0005A798 File Offset: 0x00058B98
	internal static $ArrayType$$$BY09$$CB_W ??_C@_1BE@DBKAINNB@?$AAO?$AAL?$AAE?$AA3?$AA2?$AA?4?$AAD?$AAL?$AAL?$AA?$AA@;

	// Token: 0x0400047D RID: 1149 RVA: 0x0005A7B0 File Offset: 0x00058BB0
	internal static $ArrayType$$$BY0N@$$CBD ??_C@_0N@JGHNIJDF@CoInitialize?$AA@;

	// Token: 0x0400047E RID: 1150 RVA: 0x0005A7C0 File Offset: 0x00058BC0
	internal static $ArrayType$$$BY0P@$$CBD ??_C@_0P@EGMOFMDE@CoUninitialize?$AA@;

	// Token: 0x0400047F RID: 1151 RVA: 0x0005A7D0 File Offset: 0x00058BD0
	internal static $ArrayType$$$BY0BB@$$CBD ??_C@_0BB@FBCNKNOO@CoCreateInstance?$AA@;

	// Token: 0x04000480 RID: 1152 RVA: 0x000D5588 File Offset: 0x000D3988
	internal static method pCoCreateInstance;

	// Token: 0x04000481 RID: 1153 RVA: 0x000D5590 File Offset: 0x000D3990
	internal static method pCoUninitialize;

	// Token: 0x04000482 RID: 1154 RVA: 0x000D5598 File Offset: 0x000D3998
	internal static method pCoInitialize;

	// Token: 0x04000483 RID: 1155 RVA: 0x000D55A0 File Offset: 0x000D39A0
	internal unsafe static HINSTANCE__* g_hOLE32Instance;

	// Token: 0x04000484 RID: 1156 RVA: 0x000D55B0 File Offset: 0x000D39B0
	internal static _THREADDATA g_ltfilThreadData;

	// Token: 0x04000485 RID: 1157 RVA: 0x000C6460 File Offset: 0x000C4860
	internal static uint g_dwTlsIndex;

	// Token: 0x04000486 RID: 1158 RVA: 0x0005A7E8 File Offset: 0x00058BE8
	internal static $ArrayType$$$BY0BO@$$CB_W ??_C@_1DM@DMEHCBB@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAX?$AAm?$AAp?$AA?4?$AAX?$AAm?$AAp?$AAC?$AAo?$AAd?$AAe?$AAc?$AA?$AA@;

	// Token: 0x04000487 RID: 1159 RVA: 0x0005A828 File Offset: 0x00058C28
	internal static $ArrayType$$$BY0BK@$$CB_W ??_C@_1DE@FMMPPJCP@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AA?4?$AAX?$AAm?$AAp?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x04000488 RID: 1160 RVA: 0x0005A860 File Offset: 0x00058C60
	internal static $ArrayType$$$BY0BF@$$CBD ??_C@_0BF@HFJFEADK@L_ExtractXMPMetadata?$AA@;

	// Token: 0x04000489 RID: 1161 RVA: 0x0005A878 File Offset: 0x00058C78
	internal static $ArrayType$$$BY0BC@$$CBD ??_C@_0BC@JLPAMCDM@L_SaveXMPMetadata?$AA@;

	// Token: 0x0400048A RID: 1162 RVA: 0x000C7AD8 File Offset: 0x000C5ED8
	public static method __m2mep@?ExtractXMPMetadata@?A0xd323ecba@@$$FYAHPEA_W0@Z;

	// Token: 0x0400048B RID: 1163 RVA: 0x000C7AC8 File Offset: 0x000C5EC8
	public static method __m2mep@?SaveXMPMetadata@?A0xd323ecba@@$$FYAHPEA_W0@Z;

	// Token: 0x0400048C RID: 1164 RVA: 0x000543A0 File Offset: 0x000527A0
	public static $ArrayType$$$BY0A@P6AXXZ __xc_z;

	// Token: 0x0400048D RID: 1165 RVA: 0x000C600C File Offset: 0x000C440C
	public static volatile uint __native_vcclrit_reason;

	// Token: 0x0400048E RID: 1166 RVA: 0x00054398 File Offset: 0x00052798
	public static $ArrayType$$$BY0A@P6AXXZ __xc_a;

	// Token: 0x0400048F RID: 1167 RVA: 0x000543A8 File Offset: 0x000527A8
	public static $ArrayType$$$BY0A@P6AHXZ __xi_a;

	// Token: 0x04000490 RID: 1168 RVA: 0x000D7BD0 File Offset: 0x000D5FD0
	public static volatile __enative_startup_state __native_startup_state;

	// Token: 0x04000491 RID: 1169 RVA: 0x000543B8 File Offset: 0x000527B8
	public static $ArrayType$$$BY0A@P6AHXZ __xi_z;

	// Token: 0x04000492 RID: 1170 RVA: 0x000D7BD8 File Offset: 0x000D5FD8
	public unsafe static volatile void* __native_startup_lock;

	// Token: 0x04000493 RID: 1171 RVA: 0x000C6008 File Offset: 0x000C4408
	public static volatile uint __native_dllmain_reason;

	// Token: 0x04000494 RID: 1172 RVA: 0x000CA0D0 File Offset: 0x000C84D0
	public static nothrow_t nothrow;

	// Token: 0x04000495 RID: 1173 RVA: 0x00056B40 File Offset: 0x00054F40
	public static _GUID IID_IPersistFile;

	// Token: 0x04000496 RID: 1174 RVA: 0x00056650 File Offset: 0x00054A50
	public static _GUID CLSID_ShellLink;

	// Token: 0x04000497 RID: 1175 RVA: 0x000546D0 File Offset: 0x00052AD0
	public static _GUID IID_IShellLinkW;
}
