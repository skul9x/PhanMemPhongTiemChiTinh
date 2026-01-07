using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using <CppImplementationDetails>;
using <CrtImplementationDetails>;
using Leadtools.ImageProcessing.Core;
using Leadtools.Internal;
using std;

// Token: 0x02000001 RID: 1
internal class <Module>
{
	// Token: 0x06000001 RID: 1 RVA: 0x00020420 File Offset: 0x0001F820
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInDllMain()
	{
		return (<Module>.__native_dllmain_reason != uint.MaxValue) ? 1 : 0;
	}

	// Token: 0x06000002 RID: 2 RVA: 0x0002043C File Offset: 0x0001F83C
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInProcessAttach()
	{
		return (<Module>.__native_dllmain_reason == 1U) ? 1 : 0;
	}

	// Token: 0x06000003 RID: 3 RVA: 0x00020454 File Offset: 0x0001F854
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInProcessDetach()
	{
		return (<Module>.__native_dllmain_reason == 0U) ? 1 : 0;
	}

	// Token: 0x06000004 RID: 4 RVA: 0x0002046C File Offset: 0x0001F86C
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInVcclrit()
	{
		return (<Module>.__native_vcclrit_reason != uint.MaxValue) ? 1 : 0;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x00020488 File Offset: 0x0001F888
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

	// Token: 0x06000006 RID: 6 RVA: 0x000204F0 File Offset: 0x0001F8F0
	internal unsafe static int <CrtImplementationDetails>.DefaultDomain.DoNothing(void* cookie)
	{
		GC.KeepAlive(int.MaxValue);
		return 0;
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00020510 File Offset: 0x0001F910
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

	// Token: 0x06000008 RID: 8 RVA: 0x00020564 File Offset: 0x0001F964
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

	// Token: 0x06000009 RID: 9 RVA: 0x000205E4 File Offset: 0x0001F9E4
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

	// Token: 0x0600000A RID: 10 RVA: 0x00020620 File Offset: 0x0001FA20
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.DefaultDomain.NeedsUninitialization()
	{
		return <Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;
	}

	// Token: 0x0600000B RID: 11 RVA: 0x00020634 File Offset: 0x0001FA34
	internal static void <CrtImplementationDetails>.DefaultDomain.Initialize()
	{
		<Module>.<CrtImplementationDetails>.DoCallBackInDefaultDomain(<Module>.__unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z, null);
	}

	// Token: 0x0600000C RID: 12 RVA: 0x000217DC File Offset: 0x00020BDC
	internal static void ??__E?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600000D RID: 13 RVA: 0x000217F0 File Offset: 0x00020BF0
	internal static void ??__E?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600000E RID: 14 RVA: 0x00021804 File Offset: 0x00020C04
	internal static void ??__E?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA@@YMXXZ()
	{
		<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA = false;
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00021818 File Offset: 0x00020C18
	internal static void ??__E?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000010 RID: 16 RVA: 0x0002182C File Offset: 0x00020C2C
	internal static void ??__E?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00021840 File Offset: 0x00020C40
	internal static void ??__E?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000012 RID: 18 RVA: 0x00021854 File Offset: 0x00020C54
	internal static void ??__E?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000013 RID: 19 RVA: 0x00020820 File Offset: 0x0001FC20
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeVtables(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during vtable initialization.\n");
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initterm_m((method*)(&<Module>.?A0x1386e2db.__xi_vt_a), (method*)(&<Module>.?A0x1386e2db.__xi_vt_z));
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00020854 File Offset: 0x0001FC54
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeDefaultAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load while attempting to initialize the default appdomain.\n");
		<Module>.<CrtImplementationDetails>.DefaultDomain.Initialize();
	}

	// Token: 0x06000015 RID: 21 RVA: 0x00020874 File Offset: 0x0001FC74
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

	// Token: 0x06000016 RID: 22 RVA: 0x00020910 File Offset: 0x0001FD10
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

	// Token: 0x06000017 RID: 23 RVA: 0x00020950 File Offset: 0x0001FD50
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializePerAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during appdomain initialization.\n");
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initatexit_app_domain();
		<Module>._initterm_m((method*)(&<Module>.?A0x1386e2db.__xc_ma_a), (method*)(&<Module>.?A0x1386e2db.__xc_ma_z));
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x0002098C File Offset: 0x0001FD8C
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeUninitializer(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during registration for the unload events.\n");
		<Module>.<CrtImplementationDetails>.RegisterModuleUninitializer(new EventHandler(<Module>.<CrtImplementationDetails>.LanguageSupport.DomainUnload));
	}

	// Token: 0x06000019 RID: 25 RVA: 0x000209B8 File Offset: 0x0001FDB8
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

	// Token: 0x0600001A RID: 26 RVA: 0x00020650 File Offset: 0x0001FA50
	internal static void <CrtImplementationDetails>.LanguageSupport.UninitializeAppDomain()
	{
		<Module>._app_exit_callback();
	}

	// Token: 0x0600001B RID: 27 RVA: 0x00020664 File Offset: 0x0001FA64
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

	// Token: 0x0600001C RID: 28 RVA: 0x000206A0 File Offset: 0x0001FAA0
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

	// Token: 0x0600001D RID: 29 RVA: 0x000206D8 File Offset: 0x0001FAD8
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

	// Token: 0x0600001E RID: 30 RVA: 0x00020714 File Offset: 0x0001FB14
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

	// Token: 0x0600001F RID: 31 RVA: 0x00020AC0 File Offset: 0x0001FEC0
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

	// Token: 0x06000020 RID: 32 RVA: 0x00020BB0 File Offset: 0x0001FFB0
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

	// Token: 0x06000021 RID: 33 RVA: 0x00020B7C File Offset: 0x0001FF7C
	internal unsafe static LanguageSupport* <CrtImplementationDetails>.LanguageSupport.{ctor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{ctor}(A_0);
		return A_0;
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00020B98 File Offset: 0x0001FF98
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.{dtor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{dtor}(A_0);
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00020788 File Offset: 0x0001FB88
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* {ctor}(gcroot<System::String\u0020^>* A_0)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(null)).ToPointer();
		return A_0;
	}

	// Token: 0x06000024 RID: 36 RVA: 0x000207AC File Offset: 0x0001FBAC
	[DebuggerStepThrough]
	internal unsafe static void {dtor}(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x06000025 RID: 37 RVA: 0x000207D4 File Offset: 0x0001FBD4
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* =(gcroot<System::String\u0020^>* A_0, string t)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Target = t;
		return A_0;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x000207FC File Offset: 0x0001FBFC
	internal unsafe static string PE$AAVString@System@@(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x00020C00 File Offset: 0x00020000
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

	// Token: 0x06000028 RID: 40 RVA: 0x00021104 File Offset: 0x00020504
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock._lock_Construct(object value)
	{
		<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA = null;
		<Module>.<CrtImplementationDetails>.AtExitLock._lock_Set(value);
	}

	// Token: 0x06000029 RID: 41 RVA: 0x00020C30 File Offset: 0x00020030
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

	// Token: 0x0600002A RID: 42 RVA: 0x00020C80 File Offset: 0x00020080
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

	// Token: 0x0600002B RID: 43 RVA: 0x00020CA4 File Offset: 0x000200A4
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

	// Token: 0x0600002C RID: 44 RVA: 0x00020CCC File Offset: 0x000200CC
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.AtExitLock.IsInitialized()
	{
		return (<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get() != null) ? 1 : 0;
	}

	// Token: 0x0600002D RID: 45 RVA: 0x00021120 File Offset: 0x00020520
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

	// Token: 0x0600002E RID: 46 RVA: 0x00020CE8 File Offset: 0x000200E8
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.RemoveRef()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA += -1;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00020D10 File Offset: 0x00020110
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.Enter()
	{
		Monitor.Enter(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
	}

	// Token: 0x06000030 RID: 48 RVA: 0x00020D28 File Offset: 0x00020128
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.Exit()
	{
		Monitor.Exit(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
	}

	// Token: 0x06000031 RID: 49 RVA: 0x00020D40 File Offset: 0x00020140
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

	// Token: 0x06000032 RID: 50 RVA: 0x00020D64 File Offset: 0x00020164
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

	// Token: 0x06000033 RID: 51 RVA: 0x00021158 File Offset: 0x00020558
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool __alloc_global_lock()
	{
		<Module>.<CrtImplementationDetails>.AtExitLock.AddRef();
		return <Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized();
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00020D88 File Offset: 0x00020188
	[DebuggerStepThrough]
	internal static void __dealloc_global_lock()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA += -1;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x06000035 RID: 53 RVA: 0x00020DB0 File Offset: 0x000201B0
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

	// Token: 0x06000036 RID: 54 RVA: 0x00020F28 File Offset: 0x00020328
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

	// Token: 0x06000037 RID: 55 RVA: 0x00021170 File Offset: 0x00020570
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

	// Token: 0x06000038 RID: 56 RVA: 0x000211B8 File Offset: 0x000205B8
	internal static method _onexit_m(method _Function)
	{
		return (<Module>._atexit_m(_Function) == -1) ? 0L : _Function;
	}

	// Token: 0x06000039 RID: 57 RVA: 0x00020FD4 File Offset: 0x000203D4
	internal unsafe static int _atexit_m(method func)
	{
		return <Module>._atexit_helper(<Module>._encode_pointer(func), &<Module>.?A0x27fb6efc.__exit_list_size, &<Module>.?A0x27fb6efc.__onexitend_m, &<Module>.?A0x27fb6efc.__onexitbegin_m);
	}

	// Token: 0x0600003A RID: 58 RVA: 0x000211D4 File Offset: 0x000205D4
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

	// Token: 0x0600003B RID: 59 RVA: 0x00020FFC File Offset: 0x000203FC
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

	// Token: 0x0600003C RID: 60 RVA: 0x00021218 File Offset: 0x00020618
	internal static method _onexit_m_appdomain(method _Function)
	{
		return (<Module>._atexit_m_appdomain(_Function) == -1) ? 0L : _Function;
	}

	// Token: 0x0600003D RID: 61 RVA: 0x000210DC File Offset: 0x000204DC
	[DebuggerStepThrough]
	internal unsafe static int _atexit_m_appdomain(method func)
	{
		return <Module>._atexit_helper(<Module>._encode_pointer(func), &<Module>.__exit_list_size_app_domain, &<Module>.__onexitend_app_domain, &<Module>.__onexitbegin_app_domain);
	}

	// Token: 0x0600003E RID: 62 RVA: 0x00021234 File Offset: 0x00020634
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

	// Token: 0x0600003F RID: 63 RVA: 0x00021264 File Offset: 0x00020664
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

	// Token: 0x06000040 RID: 64 RVA: 0x0002128C File Offset: 0x0002068C
	[DebuggerStepThrough]
	internal static ModuleHandle <CrtImplementationDetails>.ThisModule.Handle()
	{
		return typeof(ThisModule).Module.ModuleHandle;
	}

	// Token: 0x06000041 RID: 65 RVA: 0x000212DC File Offset: 0x000206DC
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

	// Token: 0x06000042 RID: 66 RVA: 0x000212B0 File Offset: 0x000206B0
	[DebuggerStepThrough]
	internal static method <CrtImplementationDetails>.ThisModule.ResolveMethod<void\u0020const\u0020*\u0020__clrcall(void)>(method methodToken)
	{
		return <Module>.<CrtImplementationDetails>.ThisModule.Handle().ResolveMethodHandle(methodToken).GetFunctionPointer().ToPointer();
	}

	// Token: 0x06000043 RID: 67 RVA: 0x0002130C File Offset: 0x0002070C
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

	// Token: 0x06000044 RID: 68 RVA: 0x00021350 File Offset: 0x00020750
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

	// Token: 0x06000045 RID: 69 RVA: 0x00021394 File Offset: 0x00020794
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

	// Token: 0x06000046 RID: 70 RVA: 0x000217C4 File Offset: 0x00020BC4
	internal static void ??__E?A0xe3241b2a@LT_NaN@@YMXXZ()
	{
		<Module>.?A0xe3241b2a.LT_NaN = <Module>.?A0xe3241b2a._mynan;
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

	// Token: 0x0600004A RID: 74 RVA: 0x00001040 File Offset: 0x00000440
	internal unsafe static void L_MemoryMove(void* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryMove(dest, src, count);
	}

	// Token: 0x0600004B RID: 75 RVA: 0x00001058 File Offset: 0x00000458
	internal unsafe static int L_MemoryCompare(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare(dest, src, count);
	}

	// Token: 0x0600004C RID: 76 RVA: 0x00001070 File Offset: 0x00000470
	internal unsafe static int L_MemoryCompareI(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompareI(dest, src, count);
	}

	// Token: 0x0600004D RID: 77 RVA: 0x00001088 File Offset: 0x00000488
	internal unsafe static void L_MemorySet(void* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet(dest, c, count);
	}

	// Token: 0x0600004E RID: 78 RVA: 0x000010A0 File Offset: 0x000004A0
	internal unsafe static void* L_MemoryChr(void* buf, int c, ulong count)
	{
		return LtSystemExports.L_MemoryChr(buf, c, count);
	}

	// Token: 0x0600004F RID: 79 RVA: 0x000010B8 File Offset: 0x000004B8
	internal unsafe static void* L_GlobalAlloc(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalAlloc(num, size, line, fileName);
	}

	// Token: 0x06000050 RID: 80 RVA: 0x000010D0 File Offset: 0x000004D0
	internal unsafe static void* L_GlobalAllocInit(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalAllocInit(num, size, line, fileName);
	}

	// Token: 0x06000051 RID: 81 RVA: 0x000010E8 File Offset: 0x000004E8
	internal unsafe static void* L_GlobalRealloc(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalRealloc(ptr, size, line, fileName);
	}

	// Token: 0x06000052 RID: 82 RVA: 0x00001100 File Offset: 0x00000500
	internal unsafe static int L_GlobalFree(void* ptr, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalFree(ptr, line, fileName);
	}

	// Token: 0x06000053 RID: 83 RVA: 0x00001118 File Offset: 0x00000518
	internal unsafe static void* L_LocalAlloc(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalAlloc(num, size, line, fileName);
	}

	// Token: 0x06000054 RID: 84 RVA: 0x00001130 File Offset: 0x00000530
	internal unsafe static void* L_LocalAllocInit(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalAllocInit(num, size, line, fileName);
	}

	// Token: 0x06000055 RID: 85 RVA: 0x00001148 File Offset: 0x00000548
	internal unsafe static void* L_LocalRealloc(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalRealloc(ptr, size, line, fileName);
	}

	// Token: 0x06000056 RID: 86 RVA: 0x00001160 File Offset: 0x00000560
	internal unsafe static void* L_LocalReallocInit(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalReallocInit(ptr, size, line, fileName);
	}

	// Token: 0x06000057 RID: 87 RVA: 0x00001178 File Offset: 0x00000578
	internal unsafe static void L_LocalFree(void* ptr, int line, char* fileName)
	{
		LtSystemExports.L_LocalFree(ptr, line, fileName);
	}

	// Token: 0x06000058 RID: 88 RVA: 0x00001190 File Offset: 0x00000590
	internal unsafe static void* L_OsAllocHandle(uint type, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_OsAllocHandle(type, size, line, fileName);
	}

	// Token: 0x06000059 RID: 89 RVA: 0x000011A8 File Offset: 0x000005A8
	internal unsafe static void* L_OsAllocHandleInit(uint flags, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_OsAllocHandleInit(flags, size, line, fileName);
	}

	// Token: 0x0600005A RID: 90 RVA: 0x000011C0 File Offset: 0x000005C0
	internal unsafe static void* L_OsReallocHandle(void* handle, ulong size, uint flags, int line, char* fileName)
	{
		return LtSystemExports.L_OsReallocHandle(handle, size, flags, line, fileName);
	}

	// Token: 0x0600005B RID: 91 RVA: 0x000011D8 File Offset: 0x000005D8
	internal unsafe static void* L_OsLockHandle(void* handle)
	{
		return LtSystemExports.L_OsLockHandle(handle);
	}

	// Token: 0x0600005C RID: 92 RVA: 0x000011EC File Offset: 0x000005EC
	internal unsafe static int L_OsUnlockHandle(void* handle)
	{
		return LtSystemExports.L_OsUnlockHandle(handle);
	}

	// Token: 0x0600005D RID: 93 RVA: 0x00001200 File Offset: 0x00000600
	internal unsafe static void* L_OsFreeHandle(void* handle, int line, char* fileName)
	{
		return LtSystemExports.L_OsFreeHandle(handle, line, fileName);
	}

	// Token: 0x0600005E RID: 94 RVA: 0x00001218 File Offset: 0x00000618
	internal static void L_ResourceLogStart(uint maxAllocSize)
	{
		LtSystemExports.L_ResourceLogStart(maxAllocSize);
	}

	// Token: 0x0600005F RID: 95 RVA: 0x0000122C File Offset: 0x0000062C
	internal unsafe static void L_ResourceLogStop(char* logFileName)
	{
		LtSystemExports.L_ResourceLogStop(logFileName);
	}

	// Token: 0x06000060 RID: 96 RVA: 0x00001240 File Offset: 0x00000640
	internal unsafe static void L_ResourceLog(RESOURCE_LOG_TYPE type, ulong size, uint width, uint height, uint bitsPerPixel, int line, char* fileName)
	{
		LtSystemExports.L_ResourceLog((RESOURCE_LOG_TYPE)type, size, width, height, bitsPerPixel, line, fileName);
	}

	// Token: 0x06000061 RID: 97 RVA: 0x0000125C File Offset: 0x0000065C
	internal unsafe static void L_ResourceAdd(RESOURCE_TYPE type, void* handle, int line, char* fileName)
	{
		LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)type, handle, line, fileName);
	}

	// Token: 0x06000062 RID: 98 RVA: 0x00001274 File Offset: 0x00000674
	internal unsafe static void L_ResourceRemove(RESOURCE_TYPE type, void* handle, int line, char* fileName)
	{
		LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)type, handle, line, fileName);
	}

	// Token: 0x06000063 RID: 99 RVA: 0x0000128C File Offset: 0x0000068C
	internal static void L_ResourceLeakDetect(int enable)
	{
		LtSystemExports.L_ResourceLeakDetect(enable);
	}

	// Token: 0x06000064 RID: 100 RVA: 0x000012A0 File Offset: 0x000006A0
	internal unsafe static void L_ResourceLeakReport(char* fileName)
	{
		LtSystemExports.L_ResourceLeakReport(fileName);
	}

	// Token: 0x06000065 RID: 101 RVA: 0x000012B4 File Offset: 0x000006B4
	internal unsafe static sbyte* L_Setlocale(int category, sbyte* locale)
	{
		return LtSystemExports.L_Setlocale(category, locale);
	}

	// Token: 0x06000066 RID: 102 RVA: 0x000012C8 File Offset: 0x000006C8
	internal unsafe static HDC__* L_WinCreateDCA(sbyte* pwszDriver, sbyte* pwszDevice, sbyte* pszPort, _devicemodeA* pdm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDCA(pwszDriver, pwszDevice, pszPort, (void*)pdm, line, fileName);
	}

	// Token: 0x06000067 RID: 103 RVA: 0x000012E4 File Offset: 0x000006E4
	internal unsafe static HDC__* L_WinCreateDCW(char* pwszDriver, char* pwszDevice, char* pszPort, _devicemodeW* pdm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDCW(pwszDriver, pwszDevice, pszPort, (void*)pdm, line, fileName);
	}

	// Token: 0x06000068 RID: 104 RVA: 0x00001300 File Offset: 0x00000700
	internal unsafe static HDC__* L_WinCreateCompatibleDC(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateCompatibleDC((void*)hdc, line, fileName);
	}

	// Token: 0x06000069 RID: 105 RVA: 0x00001318 File Offset: 0x00000718
	internal unsafe static int L_WinDeleteDC(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteDC((void*)hdc, line, fileName);
	}

	// Token: 0x0600006A RID: 106 RVA: 0x00001330 File Offset: 0x00000730
	internal unsafe static HDC__* L_WinGetDC(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetDC((void*)hWnd, line, fileName);
	}

	// Token: 0x0600006B RID: 107 RVA: 0x00001348 File Offset: 0x00000748
	internal unsafe static HDC__* L_WinGetDCEx(HWND__* hWnd, HRGN__* hrgnClip, uint flags, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetDCEx((void*)hWnd, (void*)hrgnClip, flags, line, fileName);
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00001360 File Offset: 0x00000760
	internal unsafe static HDC__* L_WinGetWindowDC(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetWindowDC((void*)hWnd, line, fileName);
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00001378 File Offset: 0x00000778
	internal unsafe static int L_WinReleaseDC(HWND__* hWnd, HDC__* hDC, int line, char* fileName)
	{
		return LtSystemExports.L_WinReleaseDC((void*)hWnd, (void*)hDC, line, fileName);
	}

	// Token: 0x0600006E RID: 110 RVA: 0x00001390 File Offset: 0x00000790
	internal unsafe static int L_WinDeleteObject(void* ho, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteObject(ho, line, fileName);
	}

	// Token: 0x0600006F RID: 111 RVA: 0x000013A8 File Offset: 0x000007A8
	internal unsafe static HBITMAP__* L_WinCreateBitmap(int nWidth, int nHeight, uint nPlanes, uint nBitCount, void* lpBits, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBitmap(nWidth, nHeight, nPlanes, nBitCount, lpBits, line, fileName);
	}

	// Token: 0x06000070 RID: 112 RVA: 0x000013C4 File Offset: 0x000007C4
	internal unsafe static HBITMAP__* L_WinCreateBitmapIndirect(tagBITMAP* pbm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBitmapIndirect((void*)pbm, line, fileName);
	}

	// Token: 0x06000071 RID: 113 RVA: 0x000013DC File Offset: 0x000007DC
	internal unsafe static HBITMAP__* L_WinCreateCompatibleBitmap(HDC__* hdc, int cx, int cy, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateCompatibleBitmap((void*)hdc, cx, cy, line, fileName);
	}

	// Token: 0x06000072 RID: 114 RVA: 0x000013F4 File Offset: 0x000007F4
	internal unsafe static HBITMAP__* L_WinCreateDIBitmap(HDC__* hdc, tagBITMAPINFOHEADER* pbmih, uint flInit, void* pjBits, tagBITMAPINFO* pbmi, uint iUsage, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBitmap((void*)hdc, (void*)pbmih, flInit, pjBits, (void*)pbmi, iUsage, line, fileName);
	}

	// Token: 0x06000073 RID: 115 RVA: 0x00001414 File Offset: 0x00000814
	internal unsafe static HBITMAP__* L_WinCreateDIBSection(HDC__* hdc, tagBITMAPINFO* lpbmi, uint usage, void** ppvBits, void* hSection, uint offset, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBSection((void*)hdc, (void*)lpbmi, usage, ppvBits, hSection, offset, line, fileName);
	}

	// Token: 0x06000074 RID: 116 RVA: 0x00001434 File Offset: 0x00000834
	internal unsafe static HBITMAP__* L_WinLoadBitmapA(HINSTANCE__* hInstance, sbyte* lpBitmapName, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadBitmapA((void*)hInstance, lpBitmapName, line, fileName);
	}

	// Token: 0x06000075 RID: 117 RVA: 0x0000144C File Offset: 0x0000084C
	internal unsafe static HBITMAP__* L_WinLoadBitmapW(HINSTANCE__* hInstance, char* lpBitmapName, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadBitmapW((void*)hInstance, lpBitmapName, line, fileName);
	}

	// Token: 0x06000076 RID: 118 RVA: 0x00001464 File Offset: 0x00000864
	internal unsafe static void* L_WinLoadImageA(HINSTANCE__* hInstance, sbyte* name, uint type, int cx, int cy, uint fuLoad, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadImageA((void*)hInstance, name, type, cx, cy, fuLoad, line, fileName);
	}

	// Token: 0x06000077 RID: 119 RVA: 0x00001484 File Offset: 0x00000884
	internal unsafe static void* L_WinLoadImageW(HINSTANCE__* hInstance, char* name, uint type, int cx, int cy, uint fuLoad, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadImageW((void*)hInstance, name, type, cx, cy, fuLoad, line, fileName);
	}

	// Token: 0x06000078 RID: 120 RVA: 0x000014A4 File Offset: 0x000008A4
	internal unsafe static HPEN__* L_WinCreatePen(int iStyle, int cWidth, uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePen(iStyle, cWidth, color, line, fileName);
	}

	// Token: 0x06000079 RID: 121 RVA: 0x000014BC File Offset: 0x000008BC
	internal unsafe static HPEN__* L_WinCreatePenIndirect(tagLOGPEN* plpen, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePenIndirect((void*)plpen, line, fileName);
	}

	// Token: 0x0600007A RID: 122 RVA: 0x000014D4 File Offset: 0x000008D4
	internal unsafe static HPEN__* L_WinExtCreatePen(uint iPenStyle, uint cWidth, tagLOGBRUSH* plbrush, uint cStyle, uint* pstyle, int line, char* fileName)
	{
		return LtSystemExports.L_WinExtCreatePen(iPenStyle, cWidth, (void*)plbrush, cStyle, pstyle, line, fileName);
	}

	// Token: 0x0600007B RID: 123 RVA: 0x000014F0 File Offset: 0x000008F0
	internal unsafe static HBRUSH__* L_WinCreateBrushIndirect(tagLOGBRUSH* plbrush, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBrushIndirect((void*)plbrush, line, fileName);
	}

	// Token: 0x0600007C RID: 124 RVA: 0x00001508 File Offset: 0x00000908
	internal unsafe static HBRUSH__* L_WinCreateDIBPatternBrushPt(void* lpPackedDIB, uint iUsage, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBPatternBrushPt(lpPackedDIB, iUsage, line, fileName);
	}

	// Token: 0x0600007D RID: 125 RVA: 0x00001520 File Offset: 0x00000920
	internal unsafe static HBRUSH__* L_WinCreateHatchBrush(int iHatch, uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateHatchBrush(iHatch, color, line, fileName);
	}

	// Token: 0x0600007E RID: 126 RVA: 0x00001538 File Offset: 0x00000938
	internal unsafe static HBRUSH__* L_WinCreatePatternBrush(HBITMAP__* hbm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePatternBrush((void*)hbm, line, fileName);
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00001550 File Offset: 0x00000950
	internal unsafe static HBRUSH__* L_WinCreateSolidBrush(uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateSolidBrush(color, line, fileName);
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00001568 File Offset: 0x00000968
	internal unsafe static HPALETTE__* L_WinCreatePalette(tagLOGPALETTE* plpal, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePalette((void*)plpal, line, fileName);
	}

	// Token: 0x06000081 RID: 129 RVA: 0x00001580 File Offset: 0x00000980
	internal unsafe static HFONT__* L_WinCreateFontA(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, sbyte* pszFaceName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontA(cHeight, cWidth, cEscapement, cOrientation, cWeight, bItalic, bUnderline, bStrikeOut, iCharSet, iOutPrecision, iClipPrecision, iQuality, iPitchAndFamily, pszFaceName, line, fileName);
	}

	// Token: 0x06000082 RID: 130 RVA: 0x000015B0 File Offset: 0x000009B0
	internal unsafe static HFONT__* L_WinCreateFontW(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, char* pszFaceName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontW(cHeight, cWidth, cEscapement, cOrientation, cWeight, bItalic, bUnderline, bStrikeOut, iCharSet, iOutPrecision, iClipPrecision, iQuality, iPitchAndFamily, pszFaceName, line, fileName);
	}

	// Token: 0x06000083 RID: 131 RVA: 0x000015E0 File Offset: 0x000009E0
	internal unsafe static HFONT__* L_WinCreateFontIndirectA(tagLOGFONTA* lplf, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontIndirectA((void*)lplf, line, fileName);
	}

	// Token: 0x06000084 RID: 132 RVA: 0x000015F8 File Offset: 0x000009F8
	internal unsafe static HFONT__* L_WinCreateFontIndirectW(tagLOGFONTW* lplf, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontIndirectW((void*)lplf, line, fileName);
	}

	// Token: 0x06000085 RID: 133 RVA: 0x00001610 File Offset: 0x00000A10
	internal unsafe static HRGN__* L_WinCreateEllipticRgn(int x1, int y1, int x2, int y2, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEllipticRgn(x1, y1, x2, y2, line, fileName);
	}

	// Token: 0x06000086 RID: 134 RVA: 0x0000162C File Offset: 0x00000A2C
	internal unsafe static HRGN__* L_WinCreateEllipticRgnIndirect(tagRECT* lprect, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEllipticRgnIndirect((void*)lprect, line, fileName);
	}

	// Token: 0x06000087 RID: 135 RVA: 0x00001644 File Offset: 0x00000A44
	internal unsafe static HRGN__* L_WinCreatePolygonRgn(tagPOINT* pptl, int cPoint, int iMode, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePolygonRgn((void*)pptl, cPoint, iMode, line, fileName);
	}

	// Token: 0x06000088 RID: 136 RVA: 0x0000165C File Offset: 0x00000A5C
	internal unsafe static HRGN__* L_WinCreatePolyPolygonRgn(tagPOINT* pptl, int* pc, int cPoly, int iMode, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePolyPolygonRgn((void*)pptl, pc, cPoly, iMode, line, fileName);
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00001678 File Offset: 0x00000A78
	internal unsafe static HRGN__* L_WinCreateRectRgn(int x1, int y1, int x2, int y2, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRectRgn(x1, y1, x2, y2, line, fileName);
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00001694 File Offset: 0x00000A94
	internal unsafe static HRGN__* L_WinCreateRectRgnIndirect(tagRECT* lprect, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRectRgnIndirect((void*)lprect, line, fileName);
	}

	// Token: 0x0600008B RID: 139 RVA: 0x000016AC File Offset: 0x00000AAC
	internal unsafe static HRGN__* L_WinCreateRoundRectRgn(int x1, int y1, int x2, int y2, int w, int h, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRoundRectRgn(x1, y1, x2, y2, w, h, line, fileName);
	}

	// Token: 0x0600008C RID: 140 RVA: 0x000016CC File Offset: 0x00000ACC
	internal unsafe static HRGN__* L_WinExtCreateRegion(tagXFORM* lpx, uint nCount, _RGNDATA* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinExtCreateRegion((void*)lpx, nCount, (void*)lpData, line, fileName);
	}

	// Token: 0x0600008D RID: 141 RVA: 0x000016E4 File Offset: 0x00000AE4
	internal unsafe static HRGN__* L_WinPathToRegion(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinPathToRegion((void*)hdc, line, fileName);
	}

	// Token: 0x0600008E RID: 142 RVA: 0x000016FC File Offset: 0x00000AFC
	internal unsafe static int L_WinCloseHandle(void* hObject, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseHandle(hObject, line, fileName);
	}

	// Token: 0x0600008F RID: 143 RVA: 0x00001714 File Offset: 0x00000B14
	internal unsafe static HWND__* L_WinCreateWindowExA(uint dwExStyle, sbyte* lpClassName, sbyte* lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, HWND__* hWndParent, HMENU__* hMenu, HINSTANCE__* hInstance, void* lpParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateWindowExA(dwExStyle, lpClassName, lpWindowName, dwStyle, X, Y, nWidth, nHeight, (void*)hWndParent, (void*)hMenu, (void*)hInstance, lpParam, line, fileName);
	}

	// Token: 0x06000090 RID: 144 RVA: 0x00001740 File Offset: 0x00000B40
	internal unsafe static HWND__* L_WinCreateWindowExW(uint dwExStyle, char* lpClassName, char* lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, HWND__* hWndParent, HMENU__* hMenu, HINSTANCE__* hInstance, void* lpParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateWindowExW(dwExStyle, lpClassName, lpWindowName, dwStyle, X, Y, nWidth, nHeight, (void*)hWndParent, (void*)hMenu, (void*)hInstance, lpParam, line, fileName);
	}

	// Token: 0x06000091 RID: 145 RVA: 0x0000176C File Offset: 0x00000B6C
	internal unsafe static int L_WinDestroyWindow(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinDestroyWindow((void*)hWnd, line, fileName);
	}

	// Token: 0x06000092 RID: 146 RVA: 0x00001784 File Offset: 0x00000B84
	internal unsafe static HWND__* L_WinCreateDialogIndirectParamA(HINSTANCE__* hInstance, DLGTEMPLATE* lpTemplate, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogIndirectParamA((void*)hInstance, (void*)lpTemplate, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000093 RID: 147 RVA: 0x000017A0 File Offset: 0x00000BA0
	internal unsafe static HWND__* L_WinCreateDialogIndirectParamW(HINSTANCE__* hInstance, DLGTEMPLATE* lpTemplate, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogIndirectParamW((void*)hInstance, (void*)lpTemplate, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000094 RID: 148 RVA: 0x000017BC File Offset: 0x00000BBC
	internal unsafe static HWND__* L_WinCreateDialogParamA(HINSTANCE__* hInstance, sbyte* lpTemplateName, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogParamA((void*)hInstance, lpTemplateName, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000095 RID: 149 RVA: 0x000017D8 File Offset: 0x00000BD8
	internal unsafe static HWND__* L_WinCreateDialogParamW(HINSTANCE__* hInstance, char* lpTemplateName, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogParamW((void*)hInstance, lpTemplateName, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000096 RID: 150 RVA: 0x000017F4 File Offset: 0x00000BF4
	internal unsafe static void* L_WinCreateFileA(sbyte* lpFileName, uint dwDesiredAccess, uint dwShareMode, _SECURITY_ATTRIBUTES* lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, void* hTemplateFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileA(lpFileName, dwDesiredAccess, dwShareMode, (void*)lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile, line, fileName);
	}

	// Token: 0x06000097 RID: 151 RVA: 0x00001814 File Offset: 0x00000C14
	internal unsafe static void* L_WinCreateFileW(char* lpFileName, uint dwDesiredAccess, uint dwShareMode, _SECURITY_ATTRIBUTES* lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, void* hTemplateFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileW(lpFileName, dwDesiredAccess, dwShareMode, (void*)lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile, line, fileName);
	}

	// Token: 0x06000098 RID: 152 RVA: 0x00001834 File Offset: 0x00000C34
	internal unsafe static void* L_WinCreateFileMappingA(void* hFile, _SECURITY_ATTRIBUTES* lpFileMappingAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileMappingA(hFile, (void*)lpFileMappingAttributes, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, lpName, line, fileName);
	}

	// Token: 0x06000099 RID: 153 RVA: 0x00001854 File Offset: 0x00000C54
	internal unsafe static void* L_WinCreateFileMappingW(void* hFile, _SECURITY_ATTRIBUTES* lpFileMappingAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileMappingW(hFile, (void*)lpFileMappingAttributes, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, lpName, line, fileName);
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00001874 File Offset: 0x00000C74
	internal unsafe static HENHMETAFILE__* L_WinCloseEnhMetaFile(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseEnhMetaFile((void*)hdc, line, fileName);
	}

	// Token: 0x0600009B RID: 155 RVA: 0x0000188C File Offset: 0x00000C8C
	internal unsafe static HENHMETAFILE__* L_WinCopyEnhMetaFileA(HENHMETAFILE__* hEnh, sbyte* lpFileName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyEnhMetaFileA((void*)hEnh, lpFileName, line, fileName);
	}

	// Token: 0x0600009C RID: 156 RVA: 0x000018A4 File Offset: 0x00000CA4
	internal unsafe static HENHMETAFILE__* L_WinCopyEnhMetaFileW(HENHMETAFILE__* hEnh, char* lpFileName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyEnhMetaFileW((void*)hEnh, lpFileName, line, fileName);
	}

	// Token: 0x0600009D RID: 157 RVA: 0x000018BC File Offset: 0x00000CBC
	internal unsafe static HDC__* L_WinCreateEnhMetaFileA(HDC__* hdc, sbyte* lpFilename, tagRECT* lprc, sbyte* lpDesc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEnhMetaFileA((void*)hdc, lpFilename, (void*)lprc, lpDesc, line, fileName);
	}

	// Token: 0x0600009E RID: 158 RVA: 0x000018D8 File Offset: 0x00000CD8
	internal unsafe static HDC__* L_WinCreateEnhMetaFileW(HDC__* hdc, char* lpFilename, tagRECT* lprc, char* lpDesc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEnhMetaFileW((void*)hdc, lpFilename, (void*)lprc, lpDesc, line, fileName);
	}

	// Token: 0x0600009F RID: 159 RVA: 0x000018F4 File Offset: 0x00000CF4
	internal unsafe static int L_WinDeleteEnhMetaFile(HENHMETAFILE__* hmf, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteEnhMetaFile((void*)hmf, line, fileName);
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x0000190C File Offset: 0x00000D0C
	internal unsafe static HENHMETAFILE__* L_WinGetEnhMetaFileA(sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetEnhMetaFileA(lpName, line, fileName);
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x00001924 File Offset: 0x00000D24
	internal unsafe static HENHMETAFILE__* L_WinGetEnhMetaFileW(char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetEnhMetaFileW(lpName, line, fileName);
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x0000193C File Offset: 0x00000D3C
	internal unsafe static HMETAFILE__* L_WinCloseMetaFile(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseMetaFile((void*)hdc, line, fileName);
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00001954 File Offset: 0x00000D54
	internal unsafe static HMETAFILE__* L_WinCopyMetaFileA(HMETAFILE__* hmf, sbyte* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyMetaFileA((void*)hmf, pszFile, line, fileName);
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x0000196C File Offset: 0x00000D6C
	internal unsafe static HMETAFILE__* L_WinCopyMetaFileW(HMETAFILE__* hmf, char* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyMetaFileW((void*)hmf, pszFile, line, fileName);
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00001984 File Offset: 0x00000D84
	internal unsafe static HDC__* L_WinCreateMetaFileA(sbyte* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMetaFileA(pszFile, line, fileName);
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x0000199C File Offset: 0x00000D9C
	internal unsafe static HDC__* L_WinCreateMetaFileW(char* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMetaFileW(pszFile, line, fileName);
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x000019B4 File Offset: 0x00000DB4
	internal unsafe static int L_WinDeleteMetaFile(HMETAFILE__* hmf, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteMetaFile((void*)hmf, line, fileName);
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x000019CC File Offset: 0x00000DCC
	internal unsafe static HMETAFILE__* L_WinGetMetaFileA(sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetMetaFileA(lpName, line, fileName);
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x000019E4 File Offset: 0x00000DE4
	internal unsafe static HMETAFILE__* L_WinGetMetaFileW(char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetMetaFileW(lpName, line, fileName);
	}

	// Token: 0x060000AA RID: 170 RVA: 0x000019FC File Offset: 0x00000DFC
	internal unsafe static HMETAFILE__* L_WinSetMetaFileBitsEx(uint nSize, byte* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinSetMetaFileBitsEx(nSize, lpData, line, fileName);
	}

	// Token: 0x060000AB RID: 171 RVA: 0x00001A14 File Offset: 0x00000E14
	internal unsafe static HENHMETAFILE__* L_WinSetEnhMetaFileBits(uint cbBuffer, byte* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinSetEnhMetaFileBits(cbBuffer, lpData, line, fileName);
	}

	// Token: 0x060000AC RID: 172 RVA: 0x00001A2C File Offset: 0x00000E2C
	internal unsafe static void* L_WinCreateThread(_SECURITY_ATTRIBUTES* lpThreadAttributes, ulong dwStackSize, method lpStartAddress, void* lpParameter, uint dwCreationFlags, uint* lpThreadId, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateThread((void*)lpThreadAttributes, dwStackSize, lpStartAddress, lpParameter, dwCreationFlags, lpThreadId, line, fileName);
	}

	// Token: 0x060000AD RID: 173 RVA: 0x00001A4C File Offset: 0x00000E4C
	internal unsafe static void* L_WinCreateEventA(_SECURITY_ATTRIBUTES* lpEventAttributes, int bManualReset, int bInitialState, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEventA((void*)lpEventAttributes, bManualReset, bInitialState, lpName, line, fileName);
	}

	// Token: 0x060000AE RID: 174 RVA: 0x00001A68 File Offset: 0x00000E68
	internal unsafe static void* L_WinCreateEventW(_SECURITY_ATTRIBUTES* lpEventAttributes, int bManualReset, int bInitialState, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEventW((void*)lpEventAttributes, bManualReset, bInitialState, lpName, line, fileName);
	}

	// Token: 0x060000AF RID: 175 RVA: 0x00001A84 File Offset: 0x00000E84
	internal unsafe static void* L_WinCreateMutexA(_SECURITY_ATTRIBUTES* lpMutexAttributes, int bInitialOwner, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMutexA((void*)lpMutexAttributes, bInitialOwner, lpName, line, fileName);
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00001A9C File Offset: 0x00000E9C
	internal unsafe static void* L_WinCreateMutexW(_SECURITY_ATTRIBUTES* lpMutexAttributes, int bInitialOwner, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMutexW((void*)lpMutexAttributes, bInitialOwner, lpName, line, fileName);
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x00001AB4 File Offset: 0x00000EB4
	internal unsafe static int L_WinDuplicateHandle(void* hSourceProcessHandle, void* hSourceHandle, void* hTargetProcessHandle, void** lpTargetHandle, uint dwDesiredAccess, int bInheritHandle, uint dwOptions, int line, char* fileName)
	{
		return LtSystemExports.L_WinDuplicateHandle(hSourceProcessHandle, hSourceHandle, hTargetProcessHandle, lpTargetHandle, dwDesiredAccess, bInheritHandle, dwOptions, line, fileName);
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x00001AD4 File Offset: 0x00000ED4
	internal unsafe static int L_LeadThreadCreateAndRun(_LEAD_THREAD_DATA* pData)
	{
		return LtSystemExports.L_LeadThreadCreateAndRun((void*)pData);
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x00001AE8 File Offset: 0x00000EE8
	internal unsafe static _HEAPDESC* L_HeapInit(ulong uInitialHeapSize)
	{
		return LtKrnExports.L_HeapInit(uInitialHeapSize);
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x00001AFC File Offset: 0x00000EFC
	internal unsafe static void L_HeapTerm(_HEAPDESC* pHeap)
	{
		LtKrnExports.L_HeapTerm((void*)pHeap);
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00001B10 File Offset: 0x00000F10
	internal unsafe static void L_HeapFree(_HEAPDESC* pHeap, ulong uBlock)
	{
		LtKrnExports.L_HeapFree((void*)pHeap, uBlock);
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00001B24 File Offset: 0x00000F24
	internal static uint L_CalcConvertSize(int nInWidth, int nInBitsPixel, int nOutWidth, int nOutBitsPixel)
	{
		return LtKrnExports.L_CalcConvertSize(nInWidth, nInBitsPixel, nOutWidth, nOutBitsPixel);
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00001B3C File Offset: 0x00000F3C
	internal unsafe static int L_CompareBitmapToPalette(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CompareBitmapToPalette((void*)pBitmap, (void*)pPalette, uColors);
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00001B54 File Offset: 0x00000F54
	internal unsafe static int L_CopyGrayParams(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, int bAllocCopyOfLUT)
	{
		return LtKrnExports.L_CopyGrayParams((void*)pDstBitmap, (void*)pSrcBitmap, bAllocCopyOfLUT);
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00001B6C File Offset: 0x00000F6C
	internal unsafe static int L_CopyPlaybackParms(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc)
	{
		return LtKrnExports.L_CopyPlaybackParms((void*)pBitmapDst, (void*)pBitmapSrc);
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00001B80 File Offset: 0x00000F80
	internal static int L_CosValue(int nAngle)
	{
		return LtKrnExports.L_CosValue(nAngle);
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00001B94 File Offset: 0x00000F94
	internal unsafe static int L_CreateBitmapFixedPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateBitmapFixedPalette((void*)pBitmap);
	}

	// Token: 0x060000BC RID: 188 RVA: 0x00001BA8 File Offset: 0x00000FA8
	internal unsafe static int L_CreateBitmapGrayPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateBitmapGrayPalette((void*)pBitmap);
	}

	// Token: 0x060000BD RID: 189 RVA: 0x00001BBC File Offset: 0x00000FBC
	internal unsafe static tagRGBQUAD* L_CreateFixedPalette(uint uBitsPerPixel)
	{
		return LtKrnExports.L_CreateFixedPalette(uBitsPerPixel);
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00001BD0 File Offset: 0x00000FD0
	internal unsafe static tagRGBQUAD* L_CreateGrayPalette(uint uBitsPerPixel)
	{
		return LtKrnExports.L_CreateGrayPalette(uBitsPerPixel);
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00001BE4 File Offset: 0x00000FE4
	internal unsafe static void* L_CreatePalette(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreatePalette((void*)pPalette, uColors);
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00001BF8 File Offset: 0x00000FF8
	internal unsafe static int L_SetBitmapNewPalette(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, int nColors)
	{
		return LtKrnExports.L_SetBitmapNewPalette((void*)pBitmap, (void*)pPalette, nColors);
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00001C10 File Offset: 0x00001010
	internal unsafe static tagRGBQUAD* L_CreateNewPalette(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreateNewPalette((void*)pPalette, uColors);
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00001C24 File Offset: 0x00001024
	internal unsafe static HPALETTE__* L_CreateSystemPalette()
	{
		return LtKrnExports.L_CreateSystemPalette();
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00001C38 File Offset: 0x00001038
	internal unsafe static uint L_GetNearestPaletteIndex(_BITMAPHANDLE* pBitmap, uint crColor)
	{
		return LtKrnExports.L_GetNearestPaletteIndex((void*)pBitmap, crColor);
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x00001C4C File Offset: 0x0000104C
	internal unsafe static int L_DupBitmapNewDim(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int nNewWidth, int nNewHeight, int nBitsPerPixel, uint ulFlags)
	{
		return LtKrnExports.L_DupBitmapNewDim((void*)pDstBitmap, (void*)pSrcBitmap, uStructSize, nNewWidth, nNewHeight, nBitsPerPixel, ulFlags);
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00001C68 File Offset: 0x00001068
	internal unsafe static void L_FilterIO(method* ppOpenFile, method* ppReadFile, method* ppWriteFile, method* ppSeekFile, method* ppCloseFile, void** ppOpenUserData, void** ppReadUserData, void** ppWriteUserData, void** ppSeekUserData, void** ppCloseUserData)
	{
		LtKrnExports.L_FilterIO((void**)ppOpenFile, (void**)ppReadFile, (void**)ppWriteFile, (void**)ppSeekFile, (void**)ppCloseFile, ppOpenUserData, ppReadUserData, ppWriteUserData, ppSeekUserData, ppCloseUserData);
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x00001C8C File Offset: 0x0000108C
	internal unsafe static void L_GetFilterIOData(void** ppOpenData, void** ppReadData, void** ppWriteData, void** ppSeekData, void** ppCloseData)
	{
		LtKrnExports.L_GetFilterIOData(ppOpenData, ppReadData, ppWriteData, ppSeekData, ppCloseData);
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00001CA4 File Offset: 0x000010A4
	internal unsafe static uint L_FindPaletteIndex(tagRGBQUAD* pPalette, uint uColors, uint uRed, uint uGreen, uint uBlue)
	{
		return LtKrnExports.L_FindPaletteIndex((void*)pPalette, uColors, uRed, uGreen, uBlue);
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x00001CBC File Offset: 0x000010BC
	internal unsafe static int L_FlipCompressedBuffer(ushort* pSrcBuffer, ushort* pDestBuffer, uint nLines)
	{
		return LtKrnExports.L_FlipCompressedBuffer(pSrcBuffer, pDestBuffer, nLines);
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x00001CD4 File Offset: 0x000010D4
	internal unsafe static int L_FreeDuplicateBitmap(_BITMAPHANDLE* pBitmap, uint ulFlags)
	{
		return LtKrnExports.L_FreeDuplicateBitmap((void*)pBitmap, ulFlags);
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00001CE8 File Offset: 0x000010E8
	internal unsafe static void L_FreeGrayParams(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_FreeGrayParams((void*)pBitmap);
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00001CFC File Offset: 0x000010FC
	internal unsafe static byte* L_Get1BitOnTable()
	{
		return LtKrnExports.L_Get1BitOnTable();
	}

	// Token: 0x060000CC RID: 204 RVA: 0x00001D10 File Offset: 0x00001110
	internal unsafe static int L_GetBitmapColorCountExt(_BITMAPHANDLE* pBitmap, uint* puCount, tagRGBQUAD* pColors)
	{
		return LtKrnExports.L_GetBitmapColorCountExt((void*)pBitmap, puCount, (void*)pColors);
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00001D28 File Offset: 0x00001128
	internal unsafe static int L_GetChangeViewPerspectiveParams(int nSrcViewPerspective, int nDstViewPerspective, int* pbSrcFlip, int* pnAngle)
	{
		return LtKrnExports.L_GetChangeViewPerspectiveParams(nSrcViewPerspective, nDstViewPerspective, pbSrcFlip, pnAngle);
	}

	// Token: 0x060000CE RID: 206 RVA: 0x00001D40 File Offset: 0x00001140
	internal unsafe static int L_ChangeRectViewPerspective(int nSrcViewPerspective, int nSrcWidth, int nSrcHeight, int nDestViewPerspective, void* lprc)
	{
		return LtKrnExports.L_ChangeRectViewPerspective(nSrcViewPerspective, nSrcWidth, nSrcHeight, nDestViewPerspective, lprc);
	}

	// Token: 0x060000CF RID: 207 RVA: 0x00001D58 File Offset: 0x00001158
	internal static int L_GetDefaultXResolution()
	{
		return LtKrnExports.L_GetDefaultXResolution();
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00001D6C File Offset: 0x0000116C
	internal static int L_GetDefaultYResolution()
	{
		return LtKrnExports.L_GetDefaultYResolution();
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00001D80 File Offset: 0x00001180
	internal unsafe static void L_GetGrayParams(int nSrcBits, int nDestBits, int nLowBit, int nHighBit, int* pValidBits, uint* pMask16, int* pShiftRight)
	{
		LtKrnExports.L_GetGrayParams(nSrcBits, nDestBits, nLowBit, nHighBit, pValidBits, pMask16, pShiftRight);
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00001D9C File Offset: 0x0000119C
	internal unsafe static uint L_GetPaletteEntries(HPALETTE__* hPalette, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetPaletteEntries((void*)hPalette, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00001DB4 File Offset: 0x000011B4
	internal unsafe static uint L_GetBitmapPaletteEntries(_BITMAPHANDLE* pBitmap, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetBitmapPaletteEntries((void*)pBitmap, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x00001DCC File Offset: 0x000011CC
	internal unsafe static uint L_GetPaletteSize(HPALETTE__* hPalette)
	{
		return LtKrnExports.L_GetPaletteSize((void*)hPalette);
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x00001DE0 File Offset: 0x000011E0
	internal unsafe static int L_GrowBitmapHeap(_BITMAPHANDLE* pBitmap, ulong uSize)
	{
		return LtKrnExports.L_GrowBitmapHeap((void*)pBitmap, uSize);
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x00001DF4 File Offset: 0x000011F4
	internal unsafe static void L_InitGrayParams(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_InitGrayParams((void*)pBitmap);
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x00001E08 File Offset: 0x00001208
	internal unsafe static int L_IntChangeBitmapViewPerspective(_BITMAPHANDLE* pDestBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int ViewPerspective, uint uFlags)
	{
		return LtKrnExports.L_IntChangeBitmapViewPerspective((void*)pDestBitmap, (void*)pSrcBitmap, uStructSize, ViewPerspective, uFlags);
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x00001E20 File Offset: 0x00001220
	internal unsafe static int L_IntFlipBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntFlipBitmap((void*)pBitmap);
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x00001E34 File Offset: 0x00001234
	internal unsafe static tagRGBQUAD* L_IntGetFixedPalette(int nBitsPerPixel)
	{
		return LtKrnExports.L_IntGetFixedPalette(nBitsPerPixel);
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00001E48 File Offset: 0x00001248
	internal unsafe static tagRGBQUAD* L_IntGetNetscapePalette()
	{
		return LtKrnExports.L_IntGetNetscapePalette();
	}

	// Token: 0x060000DB RID: 219 RVA: 0x00001E5C File Offset: 0x0000125C
	internal unsafe static int L_IntReverseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntReverseBitmap((void*)pBitmap);
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00001E70 File Offset: 0x00001270
	internal unsafe static int L_IntRotateBitmap(_BITMAPHANDLE* pBitmap, int nAngle, uint uFlags, uint crFill, int nStatusStart, int nStatusStop, float fxCenter, float fyCenter)
	{
		return LtKrnExports.L_IntRotateBitmap((void*)pBitmap, nAngle, uFlags, crFill, nStatusStart, nStatusStop, fxCenter, fyCenter);
	}

	// Token: 0x060000DD RID: 221 RVA: 0x00001E90 File Offset: 0x00001290
	internal unsafe static int L_IntFlipBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntFlipBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00001EA4 File Offset: 0x000012A4
	internal unsafe static int L_IntRotateBitmapViewPerspective(_BITMAPHANDLE* pBitmap, int degrees)
	{
		return LtKrnExports.L_IntRotateBitmapViewPerspective((void*)pBitmap, degrees);
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00001EB8 File Offset: 0x000012B8
	internal unsafe static int L_IntReverseBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntReverseBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x00001ECC File Offset: 0x000012CC
	internal unsafe static int L_MirrorLine(byte* pLine, uint Width, int BitsPerPixel)
	{
		return LtKrnExports.L_MirrorLine(pLine, Width, BitsPerPixel);
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x00001EE4 File Offset: 0x000012E4
	internal unsafe static int L_MirrorFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtKrnExports.L_MirrorFromDIB((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x00001EFC File Offset: 0x000012FC
	internal unsafe static int L_MirrorCompressedBuffer(ushort* pSrcBuffer, ushort* pDestBuffer, uint nLines)
	{
		return LtKrnExports.L_MirrorCompressedBuffer(pSrcBuffer, pDestBuffer, nLines);
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x00001F14 File Offset: 0x00001314
	internal unsafe static int L_OsClose(L_HFILE__* hFile, void* pUserData)
	{
		return LtKrnExports.L_OsClose((void*)hFile, pUserData);
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x00001F28 File Offset: 0x00001328
	internal unsafe static L_HFILE__* L_OsCreat(char* pFile, int nAttr)
	{
		return LtKrnExports.L_OsCreat(pFile, nAttr);
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00001F3C File Offset: 0x0000133C
	internal unsafe static int L_OsDelete(char* pFile)
	{
		return LtKrnExports.L_OsDelete(pFile);
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00001F50 File Offset: 0x00001350
	internal unsafe static int L_OsSetFileSize(L_HFILE__* hFile, ulong uSize)
	{
		return LtKrnExports.L_OsSetFileSize((void*)hFile, uSize);
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00001F64 File Offset: 0x00001364
	internal unsafe static int L_OsGetTempName(char* pName)
	{
		return LtKrnExports.L_OsGetTempName(pName);
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x00001F78 File Offset: 0x00001378
	internal unsafe static L_HFILE__* L_OsOpen(char* pFile, int mode, int share, void* pUserData)
	{
		return LtKrnExports.L_OsOpen(pFile, mode, share, pUserData);
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00001F90 File Offset: 0x00001390
	internal unsafe static uint L_OsRead(L_HFILE__* fd, byte* pBuffer, uint nSize, void* pUserData)
	{
		return LtKrnExports.L_OsRead((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EA RID: 234 RVA: 0x00001FA8 File Offset: 0x000013A8
	internal unsafe static ulong L_OsReadBig(L_HFILE__* fd, byte* pBuffer, ulong nSize, void* pUserData)
	{
		return LtKrnExports.L_OsReadBig((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EB RID: 235 RVA: 0x00001FC0 File Offset: 0x000013C0
	internal unsafe static long L_OsSeek(L_HFILE__* fd, long pos, int origin, void* pUserData)
	{
		return LtKrnExports.L_OsSeek((void*)fd, pos, origin, pUserData);
	}

	// Token: 0x060000EC RID: 236 RVA: 0x00001FD8 File Offset: 0x000013D8
	internal unsafe static uint L_OsWrite(L_HFILE__* fd, byte* pBuffer, uint nSize, void* pUserData)
	{
		return LtKrnExports.L_OsWrite((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000ED RID: 237 RVA: 0x00001FF0 File Offset: 0x000013F0
	internal unsafe static ulong L_OsWriteBig(L_HFILE__* fd, byte* pBuffer, ulong nSize, void* pUserData)
	{
		return LtKrnExports.L_OsWriteBig((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EE RID: 238 RVA: 0x00002008 File Offset: 0x00001408
	internal unsafe static int L_PutBitmapRowSegments(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, uint* pSegments, uint uSegmentCount, int fPreserveAlpha)
	{
		return LtKrnExports.L_PutBitmapRowSegments((void*)pBitmap, pBuffer, nRow, nCol, pSegments, uSegmentCount, fPreserveAlpha);
	}

	// Token: 0x060000EF RID: 239 RVA: 0x00002024 File Offset: 0x00001424
	internal unsafe static int L_RedirectedClose(L_HFILE__* fd)
	{
		return LtKrnExports.L_RedirectedClose((void*)fd);
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00002038 File Offset: 0x00001438
	internal unsafe static L_HFILE__* L_RedirectedOpen(char* pFile, int mode, int share)
	{
		return LtKrnExports.L_RedirectedOpen(pFile, mode, share);
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x00002050 File Offset: 0x00001450
	internal unsafe static uint L_RedirectedRead(L_HFILE__* fd, byte* pBuffer, uint nSize)
	{
		return LtKrnExports.L_RedirectedRead((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x00002068 File Offset: 0x00001468
	internal unsafe static ulong L_RedirectedReadBig(L_HFILE__* fd, byte* pBuffer, ulong nSize)
	{
		return LtKrnExports.L_RedirectedReadBig((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00002080 File Offset: 0x00001480
	internal unsafe static long L_RedirectedSeek(L_HFILE__* fd, long pos, int origin)
	{
		return LtKrnExports.L_RedirectedSeek((void*)fd, pos, origin);
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x00002098 File Offset: 0x00001498
	internal unsafe static uint L_RedirectedWrite(L_HFILE__* fd, byte* pBuffer, uint nSize)
	{
		return LtKrnExports.L_RedirectedWrite((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x000020B0 File Offset: 0x000014B0
	internal unsafe static ulong L_RedirectedWriteBig(L_HFILE__* fd, byte* pBuffer, ulong nSize)
	{
		return LtKrnExports.L_RedirectedWriteBig((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x000020C8 File Offset: 0x000014C8
	internal unsafe static int L_CopyFile(char* pExistingFile, char* pNewFile, int bFailIfExists)
	{
		return LtKrnExports.L_CopyFile(pExistingFile, pNewFile, bFailIfExists);
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x000020E0 File Offset: 0x000014E0
	internal static int L_OsGetLastError(int nDefaultError)
	{
		return LtKrnExports.L_OsGetLastError(nDefaultError);
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x000020F4 File Offset: 0x000014F4
	internal unsafe static int L_ResampleBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_ResampleBitmap((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x0000210C File Offset: 0x0000150C
	internal unsafe static int L_ResampleBitmapInt(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pNewBitmap, uint uStructSize)
	{
		return LtKrnExports.L_ResampleBitmapInt((void*)pBitmap, (void*)pNewBitmap, uStructSize);
	}

	// Token: 0x060000FA RID: 250 RVA: 0x00002124 File Offset: 0x00001524
	internal unsafe static int L_BicubicResampleBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_BicubicResampleBitmap((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060000FB RID: 251 RVA: 0x0000213C File Offset: 0x0000153C
	internal unsafe static int L_BicubicResampleBitmapInt(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pNewBitmap, uint uStructSize)
	{
		return LtKrnExports.L_BicubicResampleBitmapInt((void*)pBitmap, (void*)pNewBitmap, uStructSize);
	}

	// Token: 0x060000FC RID: 252 RVA: 0x00002154 File Offset: 0x00001554
	internal unsafe static int L_RotateBuffer90(byte* pSrcBuffer, byte* pDstBuffer, int fClockwise, uint uWidth, uint uHeight, uint uBitsPerPixel)
	{
		return LtKrnExports.L_RotateBuffer90(pSrcBuffer, pDstBuffer, fClockwise, uWidth, uHeight, uBitsPerPixel);
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00002170 File Offset: 0x00001570
	internal unsafe static int L_RotateBuffer180(byte* pSrcBuffer, byte* pDstBuffer, uint uWidth, uint uHeight, uint uBitsPerPixel)
	{
		return LtKrnExports.L_RotateBuffer180(pSrcBuffer, pDstBuffer, uWidth, uHeight, uBitsPerPixel);
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00002188 File Offset: 0x00001588
	internal unsafe static int L_TrimBitmapHeap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_TrimBitmapHeap((void*)pBitmap);
	}

	// Token: 0x060000FF RID: 255 RVA: 0x0000219C File Offset: 0x0000159C
	internal static int L_SetDefaultXResolution(int nXResolution)
	{
		return LtKrnExports.L_SetDefaultXResolution(nXResolution);
	}

	// Token: 0x06000100 RID: 256 RVA: 0x000021B0 File Offset: 0x000015B0
	internal static int L_SetDefaultYResolution(int nYResolution)
	{
		return LtKrnExports.L_SetDefaultYResolution(nYResolution);
	}

	// Token: 0x06000101 RID: 257 RVA: 0x000021C4 File Offset: 0x000015C4
	internal unsafe static uint L_SetPaletteEntries(HPALETTE__* hPalette, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_SetPaletteEntries((void*)hPalette, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x06000102 RID: 258 RVA: 0x000021DC File Offset: 0x000015DC
	internal static int L_SinValue(int nAngle)
	{
		return LtKrnExports.L_SinValue(nAngle);
	}

	// Token: 0x06000103 RID: 259 RVA: 0x000021F0 File Offset: 0x000015F0
	internal static uint L_SQRT(uint ulValue)
	{
		return LtKrnExports.L_SQRT(ulValue);
	}

	// Token: 0x06000104 RID: 260 RVA: 0x00002204 File Offset: 0x00001604
	internal unsafe static int L_StartDitheringExt(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors, int nBitsPerPixel, uint* pMatchTable)
	{
		return LtKrnExports.L_StartDitheringExt((void*)pBitmap, (void*)pPalette, uColors, nBitsPerPixel, pMatchTable);
	}

	// Token: 0x06000105 RID: 261 RVA: 0x0000221C File Offset: 0x0000161C
	internal unsafe static void L_ReverseGetResizedScanLine(int BitsPerPixel, uint uOutBytes, int x0, int xS, int xr0, int xrS, byte* pSrc, byte* pDest, int nDestPixelsNeeded, int nDestWidth, int fxEnlarge)
	{
		LtKrnExports.L_ReverseGetResizedScanLine(BitsPerPixel, uOutBytes, x0, xS, xr0, xrS, pSrc, pDest, nDestPixelsNeeded, nDestWidth, fxEnlarge);
	}

	// Token: 0x06000106 RID: 262 RVA: 0x00002240 File Offset: 0x00001640
	internal unsafe static void L_GetResizedScanLine(int BitsPerPixel, uint uOutBytes, int x0, int xS, int xr0, int xrS, byte* pIn, byte* pDest, int nDestPixelsNeeded, int nDestWidth, int fxEnlarge)
	{
		LtKrnExports.L_GetResizedScanLine(BitsPerPixel, uOutBytes, x0, xS, xr0, xrS, pIn, pDest, nDestPixelsNeeded, nDestWidth, fxEnlarge);
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00002264 File Offset: 0x00001664
	internal unsafe static int L_IsGrayScalePalette(tagRGBQUAD* pPalette, uint nColors)
	{
		return LtKrnExports.L_IsGrayScalePalette((void*)pPalette, nColors);
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00002278 File Offset: 0x00001678
	internal unsafe static int L_RotateBitmap90(_BITMAPHANDLE* pBitmap, int fClockwise, int nStatusStart, int nStatusStop)
	{
		return LtKrnExports.L_RotateBitmap90((void*)pBitmap, fClockwise, nStatusStart, nStatusStop);
	}

	// Token: 0x06000109 RID: 265 RVA: 0x00002290 File Offset: 0x00001690
	internal static uint L_GetDefaultDithering()
	{
		return LtKrnExports.L_GetDefaultDithering();
	}

	// Token: 0x0600010A RID: 266 RVA: 0x000022A4 File Offset: 0x000016A4
	internal unsafe static int L_StartRedirectToBuffer(void** ppHandle, L_HFILE__** phFile, uint uFlags, byte* pBuffer, ulong dwBufferSize)
	{
		return LtKrnExports.L_StartRedirectToBuffer(ppHandle, (void**)phFile, uFlags, pBuffer, dwBufferSize);
	}

	// Token: 0x0600010B RID: 267 RVA: 0x000022BC File Offset: 0x000016BC
	internal unsafe static int L_StopRedirectToBuffer(void* pvData, byte** ppBuffer, ulong* pBufferSize)
	{
		return LtKrnExports.L_StopRedirectToBuffer(pvData, ppBuffer, pBufferSize);
	}

	// Token: 0x0600010C RID: 268 RVA: 0x000022D4 File Offset: 0x000016D4
	internal unsafe static int L_UpdateBitmapSize(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_UpdateBitmapSize((void*)pBitmap);
	}

	// Token: 0x0600010D RID: 269 RVA: 0x000022E8 File Offset: 0x000016E8
	internal unsafe static int L_CreateBitmapListOptPal(HBITMAPLIST__* hList, tagRGBQUAD* pPalette, uint* puColors, uint** ppMatchTable, int* pbGenerated)
	{
		return LtKrnExports.L_CreateBitmapListOptPal((void*)hList, (void*)pPalette, puColors, ppMatchTable, pbGenerated);
	}

	// Token: 0x0600010E RID: 270 RVA: 0x00002300 File Offset: 0x00001700
	internal static uint L_TlsAlloc()
	{
		return LtKrnExports.L_TlsAlloc();
	}

	// Token: 0x0600010F RID: 271 RVA: 0x00002314 File Offset: 0x00001714
	internal unsafe static int L_TlsSetValue(uint dwIndex, void* pValue)
	{
		return LtKrnExports.L_TlsSetValue(dwIndex, pValue);
	}

	// Token: 0x06000110 RID: 272 RVA: 0x00002328 File Offset: 0x00001728
	internal unsafe static void* L_TlsGetValue(uint dwIndex)
	{
		return LtKrnExports.L_TlsGetValue(dwIndex);
	}

	// Token: 0x06000111 RID: 273 RVA: 0x0000233C File Offset: 0x0000173C
	internal static int L_TlsFree(uint dwIndex)
	{
		return LtKrnExports.L_TlsFree(dwIndex);
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00002350 File Offset: 0x00001750
	internal unsafe static int L_DeleteLeadRgn(void* pRgn)
	{
		return LtKrnExports.L_DeleteLeadRgn(pRgn);
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00002364 File Offset: 0x00001764
	internal unsafe static int L_KrnSizeBitmapRgn(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_KrnSizeBitmapRgn((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x06000114 RID: 276 RVA: 0x0000237C File Offset: 0x0000177C
	internal unsafe static int L_GetDisDispatch(void* pDispatchPtr)
	{
		return LtKrnExports.L_GetDisDispatch(pDispatchPtr);
	}

	// Token: 0x06000115 RID: 277 RVA: 0x00002390 File Offset: 0x00001790
	internal unsafe static int L_SetDisDispatch(void* pDispatchPtr)
	{
		return LtKrnExports.L_SetDisDispatch(pDispatchPtr);
	}

	// Token: 0x06000116 RID: 278 RVA: 0x000023A4 File Offset: 0x000017A4
	internal static void L_ResetDisDispatch()
	{
		LtKrnExports.L_ResetDisDispatch();
	}

	// Token: 0x06000117 RID: 279 RVA: 0x000023B8 File Offset: 0x000017B8
	internal unsafe static void L_SetRowAlphaValues(int nBitsPerPixel, byte* pRow, uint uBytesPerLine, ushort uAlpha)
	{
		LtKrnExports.L_SetRowAlphaValues(nBitsPerPixel, pRow, uBytesPerLine, uAlpha);
	}

	// Token: 0x06000118 RID: 280 RVA: 0x000023D0 File Offset: 0x000017D0
	internal unsafe static void L_ConvertToPremultipliedAlpha(int nBitsPerPixel, byte* pRow, uint uBytesPerLine)
	{
		LtKrnExports.L_ConvertToPremultipliedAlpha(nBitsPerPixel, pRow, uBytesPerLine);
	}

	// Token: 0x06000119 RID: 281 RVA: 0x000023E8 File Offset: 0x000017E8
	internal unsafe static void L_ConvertFromPremultipliedAlpha(int nBitsPerPixel, byte* pRow, uint uBytesPerLine)
	{
		LtKrnExports.L_ConvertFromPremultipliedAlpha(nBitsPerPixel, pRow, uBytesPerLine);
	}

	// Token: 0x0600011A RID: 282 RVA: 0x00002400 File Offset: 0x00001800
	internal unsafe static int L_AccessBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_AccessBitmap((void*)pBitmap);
	}

	// Token: 0x0600011B RID: 283 RVA: 0x00002414 File Offset: 0x00001814
	internal unsafe static int L_AllocateBitmap(_BITMAPHANDLE* pBitmap, uint uMemory)
	{
		return LtKrnExports.L_AllocateBitmap((void*)pBitmap, uMemory);
	}

	// Token: 0x0600011C RID: 284 RVA: 0x00002428 File Offset: 0x00001828
	internal unsafe static int L_ChangeBitmapHeight(_BITMAPHANDLE* pBitmap, int nHeight)
	{
		return LtKrnExports.L_ChangeBitmapHeight((void*)pBitmap, nHeight);
	}

	// Token: 0x0600011D RID: 285 RVA: 0x0000243C File Offset: 0x0000183C
	internal unsafe static int L_ChangeBitmapViewPerspective(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int ViewPerspective)
	{
		return LtKrnExports.L_ChangeBitmapViewPerspective((void*)pDstBitmap, (void*)pSrcBitmap, uStructSize, ViewPerspective);
	}

	// Token: 0x0600011E RID: 286 RVA: 0x00002454 File Offset: 0x00001854
	internal unsafe static int L_ChangeFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtKrnExports.L_ChangeFromDIB((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x0600011F RID: 287 RVA: 0x0000246C File Offset: 0x0000186C
	internal unsafe static void* L_ChangeToDIB(_BITMAPHANDLE* pBitmap, uint uType)
	{
		return LtKrnExports.L_ChangeToDIB((void*)pBitmap, uType);
	}

	// Token: 0x06000120 RID: 288 RVA: 0x00002480 File Offset: 0x00001880
	internal unsafe static int L_ClearBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ClearBitmap((void*)pBitmap);
	}

	// Token: 0x06000121 RID: 289 RVA: 0x00002494 File Offset: 0x00001894
	internal unsafe static int L_ClearNegativePixels(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ClearNegativePixels((void*)pBitmap);
	}

	// Token: 0x06000122 RID: 290 RVA: 0x000024A8 File Offset: 0x000018A8
	internal unsafe static int L_ColorResBitmap(_BITMAPHANDLE* pBitmapSrc, _BITMAPHANDLE* pBitmapDst, uint uStructSize, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors, method pfnCallback, void* pUserData)
	{
		return LtKrnExports.L_ColorResBitmap((void*)pBitmapSrc, (void*)pBitmapDst, uStructSize, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors, pfnCallback, pUserData);
	}

	// Token: 0x06000123 RID: 291 RVA: 0x000024CC File Offset: 0x000018CC
	internal unsafe static int L_ColorResBitmapList(HBITMAPLIST__* hList, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors)
	{
		return LtKrnExports.L_ColorResBitmapList((void*)hList, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors);
	}

	// Token: 0x06000124 RID: 292 RVA: 0x000024E8 File Offset: 0x000018E8
	internal unsafe static int L_ColorResBitmapListExt(HBITMAPLIST__* hList, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors, method pfnCallback, void* pUserData)
	{
		return LtKrnExports.L_ColorResBitmapListExt((void*)hList, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors, pfnCallback, pUserData);
	}

	// Token: 0x06000125 RID: 293 RVA: 0x00002508 File Offset: 0x00001908
	internal unsafe static int L_CompressRow(ushort* pRunBuffer, byte* pBuffer, int nCol, int nWidth)
	{
		return LtKrnExports.L_CompressRow(pRunBuffer, pBuffer, nCol, nWidth);
	}

	// Token: 0x06000126 RID: 294 RVA: 0x00002520 File Offset: 0x00001920
	internal unsafe static int L_CompressRows(ushort* pRunBuffer, byte* pBuffer, uint nWidth, uint nRows)
	{
		return LtKrnExports.L_CompressRows(pRunBuffer, pBuffer, nWidth, nRows);
	}

	// Token: 0x06000127 RID: 295 RVA: 0x00002538 File Offset: 0x00001938
	internal unsafe static int L_ConvertBuffer(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst)
	{
		return LtKrnExports.L_ConvertBuffer(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, (void*)pPaletteSrc, (void*)pPaletteDst);
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00002558 File Offset: 0x00001958
	internal unsafe static int L_ConvertBufferExt(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, uint uFlags, int uLowBit, int uHighBit)
	{
		return LtKrnExports.L_ConvertBufferExt(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, (void*)pPaletteSrc, (void*)pPaletteDst, uFlags, uLowBit, uHighBit);
	}

	// Token: 0x06000129 RID: 297 RVA: 0x0000257C File Offset: 0x0000197C
	internal unsafe static int L_ConvertBufferExt2(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, tagL_RGBQUAD16* pPaletteSrc16, tagL_RGBQUAD16* pPaletteDst16, uint uFlags, int uLowBit, int uHighBit)
	{
		return LtKrnExports.L_ConvertBufferExt2(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, pPaletteSrc, pPaletteDst, pPaletteSrc16, pPaletteDst16, uFlags, uLowBit, uHighBit);
	}

	// Token: 0x0600012A RID: 298 RVA: 0x000025A4 File Offset: 0x000019A4
	internal unsafe static int L_ConvertBufferExt3(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, tagL_RGBQUAD16* pPaletteSrc16, tagL_RGBQUAD16* pPaletteDst16, uint uFlags, int uLowBit, int uHighBit, uint crTransparency)
	{
		return LtKrnExports.L_ConvertBufferExt3(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, pPaletteSrc, pPaletteDst, pPaletteSrc16, pPaletteDst16, uFlags, uLowBit, uHighBit, crTransparency);
	}

	// Token: 0x0600012B RID: 299 RVA: 0x000025D0 File Offset: 0x000019D0
	internal unsafe static int L_ConvertFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, tagBITMAPINFO* pInfo, byte* pBits)
	{
		return LtKrnExports.L_ConvertFromDIB((void*)pBitmap, uStructSize, (void*)pInfo, pBits);
	}

	// Token: 0x0600012C RID: 300 RVA: 0x000025E8 File Offset: 0x000019E8
	internal unsafe static void* L_ConvertToDIB(_BITMAPHANDLE* pBitmap, uint uType)
	{
		return LtKrnExports.L_ConvertToDIB((void*)pBitmap, uType);
	}

	// Token: 0x0600012D RID: 301 RVA: 0x000025FC File Offset: 0x000019FC
	internal unsafe static int L_CopyBitmap(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize)
	{
		return LtKrnExports.L_CopyBitmap((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize);
	}

	// Token: 0x0600012E RID: 302 RVA: 0x00002614 File Offset: 0x00001A14
	internal unsafe static int L_CopyBitmap2(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, uint uMemory)
	{
		return LtKrnExports.L_CopyBitmap2((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, uMemory);
	}

	// Token: 0x0600012F RID: 303 RVA: 0x0000262C File Offset: 0x00001A2C
	internal unsafe static int L_CopyBitmapData(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc)
	{
		return LtKrnExports.L_CopyBitmapData((void*)pBitmapDst, (void*)pBitmapSrc);
	}

	// Token: 0x06000130 RID: 304 RVA: 0x00002640 File Offset: 0x00001A40
	internal unsafe static int L_CopyBitmapHandle(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize)
	{
		return LtKrnExports.L_CopyBitmapHandle((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize);
	}

	// Token: 0x06000131 RID: 305 RVA: 0x00002658 File Offset: 0x00001A58
	internal unsafe static int L_CopyBitmapListItems(HBITMAPLIST__** phList, HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_CopyBitmapListItems((void**)phList, (void*)hList, uIndex, uCount);
	}

	// Token: 0x06000132 RID: 306 RVA: 0x00002670 File Offset: 0x00001A70
	internal unsafe static int L_CopyBitmapRect(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight)
	{
		return LtKrnExports.L_CopyBitmapRect((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, nCol, nRow, uWidth, uHeight);
	}

	// Token: 0x06000133 RID: 307 RVA: 0x0000268C File Offset: 0x00001A8C
	internal unsafe static int L_CopyBitmapRect2(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight, uint uMemory)
	{
		return LtKrnExports.L_CopyBitmapRect2((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, nCol, nRow, uWidth, uHeight, uMemory);
	}

	// Token: 0x06000134 RID: 308 RVA: 0x000026AC File Offset: 0x00001AAC
	internal unsafe static int L_CreateBitmap(_BITMAPHANDLE* pBitmap, uint uStructSize, uint uMemory, uint uWidth, uint uHeight, uint uBitsPerPixel, uint uOrder, tagRGBQUAD* pPalette, uint uViewPerspective, byte* pData, ulong dwSize)
	{
		return LtKrnExports.L_CreateBitmap((void*)pBitmap, uStructSize, uMemory, uWidth, uHeight, uBitsPerPixel, uOrder, (void*)pPalette, uViewPerspective, pData, dwSize);
	}

	// Token: 0x06000135 RID: 309 RVA: 0x000026D0 File Offset: 0x00001AD0
	internal unsafe static int L_VersionInfo(_VERSIONINFO* pVersionInfo, uint uStructSize)
	{
		return LtKrnExports.L_VersionInfo(pVersionInfo, uStructSize);
	}

	// Token: 0x06000136 RID: 310 RVA: 0x000026E4 File Offset: 0x00001AE4
	internal unsafe static int L_CreateBitmapList(HBITMAPLIST__** phList)
	{
		return LtKrnExports.L_CreateBitmapList((void**)phList);
	}

	// Token: 0x06000137 RID: 311 RVA: 0x000026F8 File Offset: 0x00001AF8
	internal unsafe static uint* L_CreateUserMatchTable(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreateUserMatchTable((void*)pPalette, uColors);
	}

	// Token: 0x06000138 RID: 312 RVA: 0x0000270C File Offset: 0x00001B0C
	internal static int L_DefaultDithering(uint uMethod)
	{
		return LtKrnExports.L_DefaultDithering(uMethod);
	}

	// Token: 0x06000139 RID: 313 RVA: 0x00002720 File Offset: 0x00001B20
	internal unsafe static int L_DeleteBitmapListItems(HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_DeleteBitmapListItems((void*)hList, uIndex, uCount);
	}

	// Token: 0x0600013A RID: 314 RVA: 0x00002738 File Offset: 0x00001B38
	internal unsafe static int L_DestroyBitmapList(HBITMAPLIST__* hList)
	{
		return LtKrnExports.L_DestroyBitmapList((void*)hList);
	}

	// Token: 0x0600013B RID: 315 RVA: 0x0000274C File Offset: 0x00001B4C
	internal unsafe static int L_DitherLine(_BITMAPHANDLE* pBitmap, byte* pBufferSrc, byte* pBufferDst)
	{
		return LtKrnExports.L_DitherLine((void*)pBitmap, pBufferSrc, pBufferDst);
	}

	// Token: 0x0600013C RID: 316 RVA: 0x00002764 File Offset: 0x00001B64
	internal unsafe static int L_CopyBitmapPalette(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap)
	{
		return LtKrnExports.L_CopyBitmapPalette((void*)pDstBitmap, (void*)pSrcBitmap);
	}

	// Token: 0x0600013D RID: 317 RVA: 0x00002778 File Offset: 0x00001B78
	internal unsafe static HPALETTE__* L_DupBitmapPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_DupBitmapPalette((void*)pBitmap);
	}

	// Token: 0x0600013E RID: 318 RVA: 0x0000278C File Offset: 0x00001B8C
	internal unsafe static HPALETTE__* L_DupPalette(HPALETTE__* hPalette)
	{
		return LtKrnExports.L_DupPalette((void*)hPalette);
	}

	// Token: 0x0600013F RID: 319 RVA: 0x000027A0 File Offset: 0x00001BA0
	internal unsafe static int L_ExpandRow(ushort* pRunBuffer, byte* pBuffer, uint nCol, int nWidth)
	{
		return LtKrnExports.L_ExpandRow(pRunBuffer, pBuffer, nCol, nWidth);
	}

	// Token: 0x06000140 RID: 320 RVA: 0x000027B8 File Offset: 0x00001BB8
	internal unsafe static int L_ExpandRows(ushort* pRun, byte* pBuffer, uint nWidth, uint nRows)
	{
		return LtKrnExports.L_ExpandRows(pRun, pBuffer, nWidth, nRows);
	}

	// Token: 0x06000141 RID: 321 RVA: 0x000027D0 File Offset: 0x00001BD0
	internal unsafe static int L_FillBitmap(_BITMAPHANDLE* pBitmap, uint crFill)
	{
		return LtKrnExports.L_FillBitmap((void*)pBitmap, crFill);
	}

	// Token: 0x06000142 RID: 322 RVA: 0x000027E4 File Offset: 0x00001BE4
	internal unsafe static int L_FillBitmap2(_BITMAPHANDLE* pBitmap, uint crFill, byte bAlpha)
	{
		return LtKrnExports.L_FillBitmap2((void*)pBitmap, crFill, bAlpha);
	}

	// Token: 0x06000143 RID: 323 RVA: 0x000027FC File Offset: 0x00001BFC
	internal unsafe static int L_FlipBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_FlipBitmap((void*)pBitmap);
	}

	// Token: 0x06000144 RID: 324 RVA: 0x00002810 File Offset: 0x00001C10
	internal unsafe static void L_FreeBitmap(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_FreeBitmap((void*)pBitmap);
	}

	// Token: 0x06000145 RID: 325 RVA: 0x00002824 File Offset: 0x00001C24
	internal unsafe static int L_FreeUserMatchTable(uint* pTable)
	{
		return LtKrnExports.L_FreeUserMatchTable(pTable);
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00002838 File Offset: 0x00001C38
	internal unsafe static int L_GetBitmapColors(_BITMAPHANDLE* pBitmap, int nIndex, int nCount, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetBitmapColors((void*)pBitmap, nIndex, nCount, (void*)pPalette);
	}

	// Token: 0x06000147 RID: 327 RVA: 0x00002850 File Offset: 0x00001C50
	internal unsafe static int L_GetBitmapListCount(HBITMAPLIST__* hList, uint* puCount)
	{
		return LtKrnExports.L_GetBitmapListCount((void*)hList, puCount);
	}

	// Token: 0x06000148 RID: 328 RVA: 0x00002864 File Offset: 0x00001C64
	internal unsafe static int L_GetBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap, uint uStructSize)
	{
		return LtKrnExports.L_GetBitmapListItem((void*)hList, uIndex, (void*)pBitmap, uStructSize);
	}

	// Token: 0x06000149 RID: 329 RVA: 0x0000287C File Offset: 0x00001C7C
	internal unsafe static long L_GetBitmapRow(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, ulong uBytes)
	{
		return LtKrnExports.L_GetBitmapRow((void*)pBitmap, pBuffer, nRow, uBytes);
	}

	// Token: 0x0600014A RID: 330 RVA: 0x00002894 File Offset: 0x00001C94
	internal unsafe static long L_GetBitmapRowCol(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetBitmapRowCol((void*)pBitmap, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x0600014B RID: 331 RVA: 0x000028AC File Offset: 0x00001CAC
	internal unsafe static long L_GetBitmapRowColCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, int nRow, int nCol, ulong uWidth)
	{
		return LtKrnExports.L_GetBitmapRowColCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nCol, uWidth);
	}

	// Token: 0x0600014C RID: 332 RVA: 0x000028C8 File Offset: 0x00001CC8
	internal unsafe static int L_GetBitmapRowCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, uint nRow, uint nLines)
	{
		return LtKrnExports.L_GetBitmapRowCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nLines);
	}

	// Token: 0x0600014D RID: 333 RVA: 0x000028E0 File Offset: 0x00001CE0
	internal unsafe static int L_GetFixedPalette(tagRGBQUAD* pPalette, int nBitsPerPixel)
	{
		return LtKrnExports.L_GetFixedPalette((void*)pPalette, nBitsPerPixel);
	}

	// Token: 0x0600014E RID: 334 RVA: 0x000028F4 File Offset: 0x00001CF4
	internal unsafe static uint L_GetPixelColor(_BITMAPHANDLE* pBitmap, int nRow, int nCol)
	{
		return LtKrnExports.L_GetPixelColor((void*)pBitmap, nRow, nCol);
	}

	// Token: 0x0600014F RID: 335 RVA: 0x0000290C File Offset: 0x00001D0C
	internal unsafe static method L_GetStatusCallBack(void** ppUserData)
	{
		return LtKrnExports.L_GetStatusCallBack(ppUserData);
	}

	// Token: 0x06000150 RID: 336 RVA: 0x00002920 File Offset: 0x00001D20
	internal unsafe static void L_SetStatusCallBack(method pfnCallback, void* pUserData, method* pfnOldCallback, void** ppOldUserData)
	{
		LtKrnExports.L_SetStatusCallBack(pfnCallback, pUserData, pfnOldCallback, ppOldUserData);
	}

	// Token: 0x06000151 RID: 337 RVA: 0x00002938 File Offset: 0x00001D38
	internal unsafe static void L_SetAllocateBitmapCallback(method pfnCallback, void* pUserData, method* pfnOldCallback, void** ppOldUserData)
	{
		LtKrnExports.L_SetAllocateBitmapCallback(pfnCallback, pUserData, pfnOldCallback, ppOldUserData);
	}

	// Token: 0x06000152 RID: 338 RVA: 0x00002950 File Offset: 0x00001D50
	internal unsafe static method L_GetCopyStatusCallBack(void** ppUserData)
	{
		return LtKrnExports.L_GetCopyStatusCallBack(ppUserData);
	}

	// Token: 0x06000153 RID: 339 RVA: 0x00002964 File Offset: 0x00001D64
	internal unsafe static void L_SetCopyStatusCallBack(method pfnCallback, void* pUserData, method* pOldFunction, void** ppUserData)
	{
		LtKrnExports.L_SetCopyStatusCallBack(pfnCallback, pUserData, pOldFunction, ppUserData);
	}

	// Token: 0x06000154 RID: 340 RVA: 0x0000297C File Offset: 0x00001D7C
	internal unsafe static void L_Gray32To16(int nWidth, uint* pInPixel, ushort* pOutPixel, uint uMask16, int nShiftRight, long nMinVal, long nMaxVal)
	{
		LtKrnExports.L_Gray32To16(nWidth, pInPixel, pOutPixel, uMask16, nShiftRight, nMinVal, nMaxVal);
	}

	// Token: 0x06000155 RID: 341 RVA: 0x00002998 File Offset: 0x00001D98
	internal unsafe static void L_Gray32To8(int nWidth, uint* pInPixel, byte* pOutPixel, uint uMask16, int nShiftRight, long nMinVal, long nMaxVal)
	{
		LtKrnExports.L_Gray32To8(nWidth, pInPixel, pOutPixel, uMask16, nShiftRight, nMinVal, nMaxVal);
	}

	// Token: 0x06000156 RID: 342 RVA: 0x000029B4 File Offset: 0x00001DB4
	internal unsafe static int L_GrayScaleBitmap(_BITMAPHANDLE* pBitmap, int nBitsPerPixel)
	{
		return LtKrnExports.L_GrayScaleBitmap((void*)pBitmap, nBitsPerPixel);
	}

	// Token: 0x06000157 RID: 343 RVA: 0x000029C8 File Offset: 0x00001DC8
	internal unsafe static int L_InitBitmap(_BITMAPHANDLE* pBitmap, uint uStructSize, int nWidth, int nHeight, int nBitsPerPixel)
	{
		return LtKrnExports.L_InitBitmap((void*)pBitmap, uStructSize, nWidth, nHeight, nBitsPerPixel);
	}

	// Token: 0x06000158 RID: 344 RVA: 0x000029E0 File Offset: 0x00001DE0
	internal unsafe static int L_InsertBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_InsertBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000159 RID: 345 RVA: 0x000029F8 File Offset: 0x00001DF8
	internal unsafe static int L_IsGrayScaleBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IsGrayScaleBitmap((void*)pBitmap);
	}

	// Token: 0x0600015A RID: 346 RVA: 0x00002A0C File Offset: 0x00001E0C
	internal static int L_IsSupportLocked(uint uType)
	{
		return LtKrnExports.L_IsSupportLocked(uType);
	}

	// Token: 0x0600015B RID: 347 RVA: 0x00002A20 File Offset: 0x00001E20
	internal unsafe static int L_PointFromBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, int* px, int* py)
	{
		return LtKrnExports.L_PointFromBitmap((void*)pBitmap, ViewPerspective, px, py);
	}

	// Token: 0x0600015C RID: 348 RVA: 0x00002A38 File Offset: 0x00001E38
	internal unsafe static int L_PointToBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, int* px, int* py)
	{
		return LtKrnExports.L_PointToBitmap((void*)pBitmap, ViewPerspective, px, py);
	}

	// Token: 0x0600015D RID: 349 RVA: 0x00002A50 File Offset: 0x00001E50
	internal unsafe static int L_PutBitmapColors(_BITMAPHANDLE* pBitmap, int nIndex, int nCount, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_PutBitmapColors((void*)pBitmap, nIndex, nCount, (void*)pPalette);
	}

	// Token: 0x0600015E RID: 350 RVA: 0x00002A68 File Offset: 0x00001E68
	internal unsafe static long L_PutBitmapRow(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, ulong uBytes)
	{
		return LtKrnExports.L_PutBitmapRow((void*)pBitmap, pBuffer, nRow, uBytes);
	}

	// Token: 0x0600015F RID: 351 RVA: 0x00002A80 File Offset: 0x00001E80
	internal unsafe static long L_PutBitmapRowCol(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_PutBitmapRowCol((void*)pBitmap, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x06000160 RID: 352 RVA: 0x00002A98 File Offset: 0x00001E98
	internal unsafe static long L_PutBitmapRowColCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, int nRow, int nCol, uint uWidth)
	{
		return LtKrnExports.L_PutBitmapRowColCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nCol, uWidth);
	}

	// Token: 0x06000161 RID: 353 RVA: 0x00002AB4 File Offset: 0x00001EB4
	internal unsafe static int L_PutBitmapRowCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, uint nRow, uint nLines)
	{
		return LtKrnExports.L_PutBitmapRowCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nLines);
	}

	// Token: 0x06000162 RID: 354 RVA: 0x00002ACC File Offset: 0x00001ECC
	internal unsafe static int L_PutPixelColor(_BITMAPHANDLE* pBitmap, int nRow, int nCol, uint crColor)
	{
		return LtKrnExports.L_PutPixelColor((void*)pBitmap, nRow, nCol, crColor);
	}

	// Token: 0x06000163 RID: 355 RVA: 0x00002AE4 File Offset: 0x00001EE4
	internal unsafe static int L_RectFromBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, tagRECT* lprc)
	{
		return LtKrnExports.L_RectFromBitmap((void*)pBitmap, ViewPerspective, (void*)lprc);
	}

	// Token: 0x06000164 RID: 356 RVA: 0x00002AFC File Offset: 0x00001EFC
	internal unsafe static int L_RectToBitmap(_BITMAPHANDLE* pBitmap, int nViewPerspective, tagRECT* lprc)
	{
		return LtKrnExports.L_RectToBitmap((void*)pBitmap, nViewPerspective, (void*)lprc);
	}

	// Token: 0x06000165 RID: 357 RVA: 0x00002B14 File Offset: 0x00001F14
	internal unsafe static void L_RedirectIO(method pfnOpen, method pfnRead, method pfnWrite, method pfnSeek, method pfnClose, void* pUserData)
	{
		LtKrnExports.L_RedirectIO(pfnOpen, pfnRead, pfnWrite, pfnSeek, pfnClose, pUserData);
	}

	// Token: 0x06000166 RID: 358 RVA: 0x00002B30 File Offset: 0x00001F30
	internal unsafe static int L_ReleaseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReleaseBitmap((void*)pBitmap);
	}

	// Token: 0x06000167 RID: 359 RVA: 0x00002B44 File Offset: 0x00001F44
	internal unsafe static int L_RemoveBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_RemoveBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000168 RID: 360 RVA: 0x00002B5C File Offset: 0x00001F5C
	internal unsafe static int L_ReplaceBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pNewBitmap, _BITMAPHANDLE* pOldBitmap, uint uStructSize)
	{
		return LtKrnExports.L_ReplaceBitmapListItem((void*)hList, uIndex, (void*)pNewBitmap, (void*)pOldBitmap, uStructSize);
	}

	// Token: 0x06000169 RID: 361 RVA: 0x00002B74 File Offset: 0x00001F74
	internal unsafe static int L_Resize(byte* pBuffer, int nRow, int nBitsPerPixel, int* pXSize, int* pYSize, void* pResizeData)
	{
		return LtKrnExports.L_Resize(pBuffer, nRow, nBitsPerPixel, pXSize, pYSize, pResizeData);
	}

	// Token: 0x0600016A RID: 362 RVA: 0x00002B90 File Offset: 0x00001F90
	internal unsafe static int L_ResizeBitmap(_BITMAPHANDLE* pBitmapSrc, _BITMAPHANDLE* pDestBitmap, uint uFlags)
	{
		return LtKrnExports.L_ResizeBitmap((void*)pBitmapSrc, (void*)pDestBitmap, uFlags);
	}

	// Token: 0x0600016B RID: 363 RVA: 0x00002BA8 File Offset: 0x00001FA8
	internal unsafe static int L_ReverseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReverseBitmap((void*)pBitmap);
	}

	// Token: 0x0600016C RID: 364 RVA: 0x00002BBC File Offset: 0x00001FBC
	internal unsafe static int L_RotateBitmap(_BITMAPHANDLE* pBitmap, int nAngle, uint uFlags, uint crFill)
	{
		return LtKrnExports.L_RotateBitmap((void*)pBitmap, nAngle, uFlags, crFill);
	}

	// Token: 0x0600016D RID: 365 RVA: 0x00002BD4 File Offset: 0x00001FD4
	internal unsafe static int L_RotateBitmapViewPerspective(_BITMAPHANDLE* pBitmap, int nAngle)
	{
		return LtKrnExports.L_RotateBitmapViewPerspective((void*)pBitmap, nAngle);
	}

	// Token: 0x0600016E RID: 366 RVA: 0x00002BE8 File Offset: 0x00001FE8
	internal unsafe static int L_SetBitmapDataPointer(_BITMAPHANDLE* pBitmap, byte* pData, ulong dwSize)
	{
		return LtKrnExports.L_SetBitmapDataPointer((void*)pBitmap, pData, dwSize);
	}

	// Token: 0x0600016F RID: 367 RVA: 0x00002C00 File Offset: 0x00002000
	internal unsafe static int L_SetBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_SetBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000170 RID: 368 RVA: 0x00002C18 File Offset: 0x00002018
	internal unsafe static uint* L_SetUserMatchTable(uint* pTable)
	{
		return LtKrnExports.L_SetUserMatchTable(pTable);
	}

	// Token: 0x06000171 RID: 369 RVA: 0x00002C2C File Offset: 0x0000202C
	internal unsafe static int L_SizeBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight, uint uFlags)
	{
		return LtKrnExports.L_SizeBitmap((void*)pBitmap, nWidth, nHeight, uFlags);
	}

	// Token: 0x06000172 RID: 370 RVA: 0x00002C44 File Offset: 0x00002044
	internal unsafe static int L_StartDithering(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_StartDithering((void*)pBitmap, (void*)pPalette, uColors);
	}

	// Token: 0x06000173 RID: 371 RVA: 0x00002C5C File Offset: 0x0000205C
	internal unsafe static int L_StartResize(int nOldWidth, int nOldHeight, int nNewWidth, int nNewHeight, void** ppResizeData)
	{
		return LtKrnExports.L_StartResize(nOldWidth, nOldHeight, nNewWidth, nNewHeight, ppResizeData);
	}

	// Token: 0x06000174 RID: 372 RVA: 0x00002C74 File Offset: 0x00002074
	internal unsafe static int L_StopDithering(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_StopDithering((void*)pBitmap);
	}

	// Token: 0x06000175 RID: 373 RVA: 0x00002C88 File Offset: 0x00002088
	internal unsafe static int L_StopResize(void* pResizeData)
	{
		return LtKrnExports.L_StopResize(pResizeData);
	}

	// Token: 0x06000176 RID: 374 RVA: 0x00002C9C File Offset: 0x0000209C
	internal unsafe static uint L_TranslateBitmapColor(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint crColor)
	{
		return LtKrnExports.L_TranslateBitmapColor((void*)pBitmapDst, (void*)pBitmapSrc, crColor);
	}

	// Token: 0x06000177 RID: 375 RVA: 0x00002CB4 File Offset: 0x000020B4
	internal unsafe static int L_ToggleBitmapCompression(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ToggleBitmapCompression((void*)pBitmap);
	}

	// Token: 0x06000178 RID: 376 RVA: 0x00002CC8 File Offset: 0x000020C8
	internal unsafe static int L_TrimBitmap(_BITMAPHANDLE* pBitmap, int nCol, int nRow, uint uWidth, uint uHeight)
	{
		return LtKrnExports.L_TrimBitmap((void*)pBitmap, nCol, nRow, uWidth, uHeight);
	}

	// Token: 0x06000179 RID: 377 RVA: 0x00002CE0 File Offset: 0x000020E0
	internal unsafe static int L_SetLicenseFile(char* pszLicenseFile, char* pszDeveloperKey)
	{
		return LtKrnExports.L_SetLicenseFile(pszLicenseFile, pszDeveloperKey);
	}

	// Token: 0x0600017A RID: 378 RVA: 0x00002CF4 File Offset: 0x000020F4
	internal unsafe static int L_SetLicenseBuffer(byte* pLicenseBuffer, long nSize, char* pszDeveloperKey)
	{
		return LtKrnExports.L_SetLicenseBuffer(pLicenseBuffer, nSize, pszDeveloperKey);
	}

	// Token: 0x0600017B RID: 379 RVA: 0x00002D0C File Offset: 0x0000210C
	internal static int L_KernelHasExpired()
	{
		return LtKrnExports.L_KernelHasExpired();
	}

	// Token: 0x0600017C RID: 380 RVA: 0x00002D20 File Offset: 0x00002120
	internal unsafe static int L_IntInitLEADTOOLSData(int* exp_year, int* exp_month, int* exp_day, int bForce)
	{
		return LtKrnExports.L_IntInitLEADTOOLSData(exp_year, exp_month, exp_day, bForce);
	}

	// Token: 0x0600017D RID: 381 RVA: 0x00002D38 File Offset: 0x00002138
	internal unsafe static int L_FlipBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_FlipBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x0600017E RID: 382 RVA: 0x00002D4C File Offset: 0x0000214C
	internal unsafe static int L_ReverseBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReverseBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x0600017F RID: 383 RVA: 0x00002D60 File Offset: 0x00002160
	internal unsafe static int L_StartResizeBitmap(_BITMAPHANDLE* pBitmap, int nNewWidth, int nNewHeight, int nNewBits, tagRGBQUAD* pPalette, int nColors, uint uFlags, method pfnCallback, void* pCallbackData, void** ppResizeData)
	{
		return LtKrnExports.L_StartResizeBitmap((void*)pBitmap, nNewWidth, nNewHeight, nNewBits, (void*)pPalette, nColors, uFlags, pfnCallback, pCallbackData, ppResizeData);
	}

	// Token: 0x06000180 RID: 384 RVA: 0x00002D84 File Offset: 0x00002184
	internal unsafe static int L_GetResizedRowCol(void* pResizeData, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetResizedRowCol(pResizeData, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x06000181 RID: 385 RVA: 0x00002D9C File Offset: 0x0000219C
	internal unsafe static int L_StopResizeBitmap(void* pResizeData)
	{
		return LtKrnExports.L_StopResizeBitmap(pResizeData);
	}

	// Token: 0x06000182 RID: 386 RVA: 0x00002DB0 File Offset: 0x000021B0
	internal unsafe static int L_MoveBitmapListItems(HBITMAPLIST__** phList, HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_MoveBitmapListItems((void**)phList, (void*)hList, uIndex, uCount);
	}

	// Token: 0x06000183 RID: 387 RVA: 0x00002DC8 File Offset: 0x000021C8
	internal unsafe static int L_ChangeBitmapCompression(_BITMAPHANDLE* pBitmap, int nComp)
	{
		return LtKrnExports.L_ChangeBitmapCompression((void*)pBitmap, nComp);
	}

	// Token: 0x06000184 RID: 388 RVA: 0x00002DDC File Offset: 0x000021DC
	internal unsafe static int L_GetPixelData(_BITMAPHANDLE* pBitmap, void* pData, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetPixelData((void*)pBitmap, pData, nRow, nCol, uBytes);
	}

	// Token: 0x06000185 RID: 389 RVA: 0x00002DF4 File Offset: 0x000021F4
	internal unsafe static int L_PutPixelData(_BITMAPHANDLE* pBitmap, void* pData, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_PutPixelData((void*)pBitmap, pData, nRow, nCol, uBytes);
	}

	// Token: 0x06000186 RID: 390 RVA: 0x00002E0C File Offset: 0x0000220C
	internal static int L_SetDefaultMemoryType(uint uMemory)
	{
		return LtKrnExports.L_SetDefaultMemoryType(uMemory);
	}

	// Token: 0x06000187 RID: 391 RVA: 0x00002E20 File Offset: 0x00002220
	internal unsafe static int L_GetDefaultMemoryType(uint* puMemory)
	{
		return LtKrnExports.L_GetDefaultMemoryType(puMemory);
	}

	// Token: 0x06000188 RID: 392 RVA: 0x00002E34 File Offset: 0x00002234
	internal static int L_SetMemoryThresholds(int nTiledThreshold, long nMaxConvSize, long nTileSize, int nConvTiles, int nConvBuffers, uint uFlags)
	{
		return LtKrnExports.L_SetMemoryThresholds(nTiledThreshold, nMaxConvSize, nTileSize, nConvTiles, nConvBuffers, uFlags);
	}

	// Token: 0x06000189 RID: 393 RVA: 0x00002E50 File Offset: 0x00002250
	internal unsafe static void L_GetMemoryThresholds(int* pnTiledThreshold, long* pnMaxConvSize, long* pnTileSize, int* pnConvTiles, int* pnConvBuffers)
	{
		LtKrnExports.L_GetMemoryThresholds(pnTiledThreshold, pnMaxConvSize, pnTileSize, pnConvTiles, pnConvBuffers);
	}

	// Token: 0x0600018A RID: 394 RVA: 0x00002E68 File Offset: 0x00002268
	internal unsafe static int L_SetBitmapMemoryInfo(_BITMAPHANDLE* pBitmap, uint uMemory, long uTileSize, uint uTotalTiles, uint uConvTiles, uint uMaxTileViews, uint uTileViews, uint uFlags)
	{
		return LtKrnExports.L_SetBitmapMemoryInfo((void*)pBitmap, uMemory, uTileSize, uTotalTiles, uConvTiles, uMaxTileViews, uTileViews, uFlags);
	}

	// Token: 0x0600018B RID: 395 RVA: 0x00002E88 File Offset: 0x00002288
	internal unsafe static int L_GetBitmapMemoryInfo(_BITMAPHANDLE* pBitmap, uint* puMemory, long* puTileSize, uint* puTotalTiles, uint* puConvTiles, uint* puMaxTileViews, uint* puTileViews)
	{
		return LtKrnExports.L_GetBitmapMemoryInfo((void*)pBitmap, puMemory, puTileSize, puTotalTiles, puConvTiles, puMaxTileViews, puTileViews);
	}

	// Token: 0x0600018C RID: 396 RVA: 0x00002EA4 File Offset: 0x000022A4
	internal unsafe static int L_SetTempDirectory(char* pszTempDir)
	{
		return LtKrnExports.L_SetTempDirectory(pszTempDir);
	}

	// Token: 0x0600018D RID: 397 RVA: 0x00002EB8 File Offset: 0x000022B8
	internal unsafe static int L_GetTempDirectory(char* pszTempDir, ulong uSize)
	{
		return LtKrnExports.L_GetTempDirectory(pszTempDir, uSize);
	}

	// Token: 0x0600018E RID: 398 RVA: 0x00002ECC File Offset: 0x000022CC
	internal unsafe static int L_SetBitmapPalette(_BITMAPHANDLE* pBitmap, HPALETTE__* hPalette)
	{
		return LtKrnExports.L_SetBitmapPalette((void*)pBitmap, (void*)hPalette);
	}

	// Token: 0x0600018F RID: 399 RVA: 0x00002EE0 File Offset: 0x000022E0
	internal unsafe static int L_ScrambleBitmap(_BITMAPHANDLE* pBitmap, int nColStart, int nRowStart, int nWidth, int nHeight, uint uKey, uint uFlags)
	{
		return LtKrnExports.L_ScrambleBitmap((void*)pBitmap, nColStart, nRowStart, nWidth, nHeight, uKey, uFlags);
	}

	// Token: 0x06000190 RID: 400 RVA: 0x00002EFC File Offset: 0x000022FC
	internal unsafe static int L_CombineBitmapWarp(_BITMAPHANDLE* pBitmapDst, tagPOINT* ptDstArray, _BITMAPHANDLE* pBitmapSrc, tagPOINT ptSrc, int nSrcWidth, int nSrcHeight, uint uFlags)
	{
		return LtKrnExports.L_CombineBitmapWarp((void*)pBitmapDst, ptDstArray, (void*)pBitmapSrc, ptSrc, *(ref ptSrc + 4), nSrcWidth, nSrcHeight, uFlags);
	}

	// Token: 0x06000191 RID: 401 RVA: 0x00002F20 File Offset: 0x00002320
	internal unsafe static int L_SetOverlayBitmap(_BITMAPHANDLE* pBitmap, int nIndex, _BITMAPHANDLE* pOverlayBitmap, uint uFlags)
	{
		return LtKrnExports.L_SetOverlayBitmap((void*)pBitmap, nIndex, (void*)pOverlayBitmap, uFlags);
	}

	// Token: 0x06000192 RID: 402 RVA: 0x00002F38 File Offset: 0x00002338
	internal unsafe static int L_GetOverlayBitmap(_BITMAPHANDLE* pBitmap, int nIndex, _BITMAPHANDLE* pOverlayBitmap, uint uStructSize, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayBitmap((void*)pBitmap, nIndex, (void*)pOverlayBitmap, uStructSize, uFlags);
	}

	// Token: 0x06000193 RID: 403 RVA: 0x00002F50 File Offset: 0x00002350
	internal unsafe static int L_SetOverlayAttributes(_BITMAPHANDLE* pBitmap, int nIndex, _OVERLAYATTRIBUTES* pOverlayAttributes, uint uFlags)
	{
		return LtKrnExports.L_SetOverlayAttributes((void*)pBitmap, nIndex, (void*)pOverlayAttributes, uFlags);
	}

	// Token: 0x06000194 RID: 404 RVA: 0x00002F68 File Offset: 0x00002368
	internal unsafe static int L_GetOverlayAttributes(_BITMAPHANDLE* pBitmap, int nIndex, _OVERLAYATTRIBUTES* pOverlayAttributes, uint uStructSize, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayAttributes((void*)pBitmap, nIndex, (void*)pOverlayAttributes, uStructSize, uFlags);
	}

	// Token: 0x06000195 RID: 405 RVA: 0x00002F80 File Offset: 0x00002380
	internal unsafe static int L_UpdateBitmapOverlayBits(_BITMAPHANDLE* pBitmap, int nIndex, uint uFlags)
	{
		return LtKrnExports.L_UpdateBitmapOverlayBits((void*)pBitmap, nIndex, uFlags);
	}

	// Token: 0x06000196 RID: 406 RVA: 0x00002F98 File Offset: 0x00002398
	internal unsafe static int L_GetOverlayCount(_BITMAPHANDLE* pBitmap, uint* puCount, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayCount((void*)pBitmap, puCount, uFlags);
	}

	// Token: 0x06000197 RID: 407 RVA: 0x00002FB0 File Offset: 0x000023B0
	internal unsafe static HDC__* L_CreateLeadDC(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateLeadDC((void*)pBitmap);
	}

	// Token: 0x06000198 RID: 408 RVA: 0x00002FC4 File Offset: 0x000023C4
	internal unsafe static int L_DeleteLeadDC(HDC__* hDC)
	{
		return LtKrnExports.L_DeleteLeadDC((void*)hDC);
	}

	// Token: 0x06000199 RID: 409 RVA: 0x00002FD8 File Offset: 0x000023D8
	internal unsafe static int L_GetBitmapAlpha(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pAlpha, uint uStructSize)
	{
		return LtKrnExports.L_GetBitmapAlpha((void*)pBitmap, (void*)pAlpha, uStructSize);
	}

	// Token: 0x0600019A RID: 410 RVA: 0x00002FF0 File Offset: 0x000023F0
	internal unsafe static int L_SetBitmapAlpha(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pAlpha)
	{
		return LtKrnExports.L_SetBitmapAlpha((void*)pBitmap, (void*)pAlpha);
	}

	// Token: 0x0600019B RID: 411 RVA: 0x00003004 File Offset: 0x00002404
	internal unsafe static int L_SetBitmapAlphaValues(_BITMAPHANDLE* pBitmap, ushort uAlpha)
	{
		return LtKrnExports.L_SetBitmapAlphaValues((void*)pBitmap, uAlpha);
	}

	// Token: 0x0600019C RID: 412 RVA: 0x00003018 File Offset: 0x00002418
	internal unsafe static int L_ShearBitmap(_BITMAPHANDLE* pBitmap, int nAngle, int fHorizontal, uint crFill)
	{
		return LtKrnExports.L_ShearBitmap((void*)pBitmap, nAngle, fHorizontal, crFill);
	}

	// Token: 0x0600019D RID: 413 RVA: 0x00003030 File Offset: 0x00002430
	internal static int L_HasExpired()
	{
		return LtKrnExports.L_HasExpired();
	}

	// Token: 0x0600019E RID: 414 RVA: 0x00003044 File Offset: 0x00002444
	internal unsafe static char* L_SkipPath(char* path)
	{
		return LtKrnExports.L_SkipPath(path);
	}

	// Token: 0x0600019F RID: 415 RVA: 0x00003058 File Offset: 0x00002458
	internal unsafe static int L_IsMissingFile(char* apiDllName)
	{
		return LtKrnExports.L_IsMissingFile(apiDllName);
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x0000306C File Offset: 0x0000246C
	internal unsafe static int L_CombineBitmapKrn(_BITMAPHANDLE* pBitmapDst, int nXDst, int nYDst, int nWidth, int nHeight, _BITMAPHANDLE* pBitmapSrc, int nXSrc, int nYSrc, uint uFlags)
	{
		return LtKrnExports.L_CombineBitmapKrn((void*)pBitmapDst, nXDst, nYDst, nWidth, nHeight, (void*)pBitmapSrc, nXSrc, nYSrc, uFlags);
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x0000308C File Offset: 0x0000248C
	internal unsafe static int L_IntGetMinMaxValGray(_BITMAPHANDLE* pBitmap, long* pMinVal, long* pMaxVal)
	{
		return LtKrnExports.L_IntGetMinMaxValGray((void*)pBitmap, pMinVal, pMaxVal);
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x000030A4 File Offset: 0x000024A4
	internal static int L_IntCheckShutdown()
	{
		return LtKrnExports.L_IntCheckShutdown();
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x000030B8 File Offset: 0x000024B8
	internal static void L_IntShutdown2(uint uType)
	{
		LtKrnExports.L_IntShutdown2(uType);
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x000030CC File Offset: 0x000024CC
	internal unsafe static tagHugeMemoryHandle* L_AllocHugeMemory(uint uSize)
	{
		return LtKrnExports.L_AllocHugeMemory(uSize);
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x000030E0 File Offset: 0x000024E0
	internal unsafe static void L_FreeHugeMemory(tagHugeMemoryHandle* pHandle)
	{
		LtKrnExports.L_FreeHugeMemory(pHandle);
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x000030F4 File Offset: 0x000024F4
	internal unsafe static int L_AccessHugeMemory(tagHugeMemoryHandle* pHandle, void** ppBuffer, uint uOffset, uint uMinSize)
	{
		return LtKrnExports.L_AccessHugeMemory(pHandle, ppBuffer, uOffset, uMinSize);
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x0000310C File Offset: 0x0000250C
	internal unsafe static int L_ZeroHugeMemory(tagHugeMemoryHandle* pHandle, uint uOffset, uint uSize)
	{
		return LtKrnExports.L_ZeroHugeMemory(pHandle, uOffset, uSize);
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x00003124 File Offset: 0x00002524
	internal unsafe static int L_DuplicateLUT(tagRGBQUAD** ppLUT8, uint* puLength8, tagL_RGBQUAD16** ppLUT16, uint* puLength16, uint uFlags)
	{
		return LtKrnExports.L_DuplicateLUT(ppLUT8, puLength8, ppLUT16, puLength16, uFlags);
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x0000313C File Offset: 0x0000253C
	internal unsafe static int L_IsBitmapLUTLengthValid(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IsBitmapLUTLengthValid(pBitmap);
	}

	// Token: 0x060001AA RID: 426 RVA: 0x00003150 File Offset: 0x00002550
	internal unsafe static tagL_RGBQUAD16* L_GetLUT16(_BITMAPHANDLE* pBitmap, int bIgnoreUseLUTFlag)
	{
		return LtKrnExports.L_GetLUT16(pBitmap, bIgnoreUseLUTFlag);
	}

	// Token: 0x060001AB RID: 427 RVA: 0x00003164 File Offset: 0x00002564
	internal unsafe static int L_BitmapHasMeaningfulAlpha(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_BitmapHasMeaningfulAlpha(pBitmap);
	}

	// Token: 0x060001AC RID: 428 RVA: 0x00003178 File Offset: 0x00002578
	internal unsafe static int L_IntBeginCopyBitmap(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uReason, uint* puMemoryType)
	{
		return LtKrnExports.L_IntBeginCopyBitmap(pDstBitmap, pSrcBitmap, uReason, puMemoryType);
	}

	// Token: 0x060001AD RID: 429 RVA: 0x00003190 File Offset: 0x00002590
	internal unsafe static int L_IntEndCopyBitmap(_BITMAPHANDLE* pSrcBitmap, uint uReason)
	{
		return LtKrnExports.L_IntEndCopyBitmap(pSrcBitmap, uReason);
	}

	// Token: 0x060001AE RID: 430 RVA: 0x000031A4 File Offset: 0x000025A4
	internal unsafe static int L_IntCopyBitmapAccess(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint dwFlags)
	{
		return LtKrnExports.L_IntCopyBitmapAccess(pDstBitmap, pSrcBitmap, dwFlags);
	}

	// Token: 0x060001AF RID: 431 RVA: 0x000031BC File Offset: 0x000025BC
	internal unsafe static int L_IntAccessBitmap(_BITMAPHANDLE* pBitmap, int* pbLocked)
	{
		return LtKrnExports.L_IntAccessBitmap(pBitmap, pbLocked);
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x000031D0 File Offset: 0x000025D0
	internal unsafe static int L_IntReleaseBitmap(_BITMAPHANDLE* pBitmap, int bLocked, int nRet)
	{
		return LtKrnExports.L_IntReleaseBitmap(pBitmap, bLocked, nRet);
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x000031E8 File Offset: 0x000025E8
	internal unsafe static int L_StartResizeBitmap2(_BITMAPHANDLE* pBitmap, int nNewWidth, int nNewHeight, int nNewBits, tagRGBQUAD* pPalette, int nColors, uint uFlags, method pfnCallback, void* pCallbackData, void** ppResizeData, int nLowBit, int nHighBit)
	{
		return LtKrnExports.L_StartResizeBitmap2(pBitmap, nNewWidth, nNewHeight, nNewBits, pPalette, nColors, uFlags, pfnCallback, pCallbackData, ppResizeData, nLowBit, nHighBit);
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x00003210 File Offset: 0x00002610
	internal unsafe static int L_InitBitmapWithCallbacks(_BITMAPHANDLE* pBitmap, uint uStructSize, int nWidth, int nHeight, int nBitsPerPixel, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_InitBitmapWithCallbacks(pBitmap, uStructSize, nWidth, nHeight, nBitsPerPixel, pDataCallbacks);
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x0000322C File Offset: 0x0000262C
	internal unsafe static int L_CreateBitmapWithCallbacks(_BITMAPHANDLE* pBitmap, uint uStructSize, uint uMemory, uint uWidth, uint uHeight, uint uBitsPerPixel, uint uOrder, tagRGBQUAD* pPalette, uint uViewPerspective, byte* pData, ulong dwSize, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_CreateBitmapWithCallbacks(pBitmap, uStructSize, uMemory, uWidth, uHeight, uBitsPerPixel, uOrder, pPalette, uViewPerspective, pData, (ulong)((uint)dwSize), pDataCallbacks);
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x00003254 File Offset: 0x00002654
	internal unsafe static int L_SetBitmapDataCallbacks(_BITMAPHANDLE* pBitmap, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_SetBitmapDataCallbacks(pBitmap, pDataCallbacks);
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x00003268 File Offset: 0x00002668
	internal unsafe static int L_GetBitmapDataCallbacks(_BITMAPHANDLE* pBitmap, _BITMAPHANDLEDATACALLBACKS** ppDataCallbacks)
	{
		return LtKrnExports.L_GetBitmapDataCallbacks(pBitmap, ppDataCallbacks);
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x0000327C File Offset: 0x0000267C
	internal unsafe static int L_IntResizeBitmap(_BITMAPHANDLE* pSrcBitmap, _BITMAPHANDLE* pDestBitmap, uint uFlags)
	{
		return LtKrnExports.L_IntResizeBitmap(pSrcBitmap, pDestBitmap, uFlags);
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x00003294 File Offset: 0x00002694
	internal unsafe static int L_PadPixelData(byte* pData, int nBitsPerPixel, int nPixels, int nHighBit, int nLowBit, int nPadValue)
	{
		return LtKrnExports.L_PadPixelData(pData, nBitsPerPixel, nPixels, nHighBit, nLowBit, nPadValue);
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x000032B0 File Offset: 0x000026B0
	internal unsafe static void L_WriteEvent(char* pszMessage, L_EVENT_LEVEL level)
	{
		LtKrnExports.L_WriteEvent(pszMessage, (L_EVENT_LEVEL)level);
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x000032C4 File Offset: 0x000026C4
	internal unsafe static int L_CopyMetaBitmap(_METABITMAP* pDst, _METABITMAP* pSrc)
	{
		return LtDisExports.L_CopyMetaBitmap((void*)pDst, (void*)pSrc);
	}

	// Token: 0x060001BA RID: 442 RVA: 0x000032D8 File Offset: 0x000026D8
	internal unsafe static HMETAFILE__* L_CopyMetafile(HMETAFILE__* hwmf, int bEMF)
	{
		return LtDisExports.L_CopyMetafile((void*)hwmf, bEMF);
	}

	// Token: 0x060001BB RID: 443 RVA: 0x000032EC File Offset: 0x000026EC
	internal unsafe static void L_DeleteMetaBitmap(_METABITMAP* pMetaBitmap)
	{
		LtDisExports.L_DeleteMetaBitmap((void*)pMetaBitmap);
	}

	// Token: 0x060001BC RID: 444 RVA: 0x00003300 File Offset: 0x00002700
	internal unsafe static int L_GetMetafileInfo(HMETAFILE__* hMetafile, _METABITMAP* pMetaBitmap)
	{
		return LtDisExports.L_GetMetafileInfo((void*)hMetafile, (void*)pMetaBitmap);
	}

	// Token: 0x060001BD RID: 445 RVA: 0x00003314 File Offset: 0x00002714
	internal unsafe static int L_PaintMetaBitmap(HDC__* hDC, _METABITMAP* pMetaBitmap, tagRECT* lprc)
	{
		return LtDisExports.L_PaintMetaBitmap((void*)hDC, (void*)pMetaBitmap, (void*)lprc);
	}

	// Token: 0x060001BE RID: 446 RVA: 0x0000332C File Offset: 0x0000272C
	internal unsafe static int L_AllocateMetaBitmapBits(_METABITMAP* pMetaBitmap, void** ppMetaBits, uint* pdwMetaBitsSize)
	{
		return LtDisExports.L_AllocateMetaBitmapBits((void*)pMetaBitmap, ppMetaBits, pdwMetaBitsSize);
	}

	// Token: 0x060001BF RID: 447 RVA: 0x00003344 File Offset: 0x00002744
	internal unsafe static int L_LoadMetaBitmap(char* pFile, _METABITMAP* pMetaBitmap)
	{
		return LtDisExports.L_LoadMetaBitmap(pFile, (void*)pMetaBitmap);
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x00003358 File Offset: 0x00002758
	internal unsafe static int L_ParseMetaBits(byte* pData, uint dwSize, _METABITMAP* pMetaBitmap, int bLoad)
	{
		return LtDisExports.L_ParseMetaBits(pData, dwSize, (void*)pMetaBitmap, bLoad);
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x00003370 File Offset: 0x00002770
	internal unsafe static void* L_CopyLeadRgnPtr(void* pRgn, int* pnRet)
	{
		return LtDisExports.L_CopyLeadRgnPtr(pRgn, pnRet);
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x00003384 File Offset: 0x00002784
	internal unsafe static int L_CopyBitmapRgn(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, int nXOffset, int nYOffset)
	{
		return LtDisExports.L_CopyBitmapRgn((void*)pBitmapDst, (void*)pBitmapSrc, nXOffset, nYOffset);
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x0000339C File Offset: 0x0000279C
	internal unsafe static int L_IntRotateBitmapRgn(_BITMAPHANDLE* pBitmap, int nOldWidth, int nOldHeight, int nAngle)
	{
		return LtDisExports.L_IntRotateBitmapRgn((void*)pBitmap, nOldWidth, nOldHeight, nAngle);
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x000033B4 File Offset: 0x000027B4
	internal unsafe static int L_FlipBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_FlipBitmapRgn((void*)pBitmap);
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x000033C8 File Offset: 0x000027C8
	internal unsafe static int L_ReverseBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ReverseBitmapRgn((void*)pBitmap);
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x000033DC File Offset: 0x000027DC
	internal unsafe static int L_SizeBitmapRgn(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtDisExports.L_SizeBitmapRgn((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x000033F4 File Offset: 0x000027F4
	internal unsafe static int L_CopyLeadRgn(_LEADRGN** ppRgnOut, _LEADRGN* pRgn)
	{
		return LtDisExports.L_CopyLeadRgn((void**)ppRgnOut, (void*)pRgn);
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x00003408 File Offset: 0x00002808
	internal unsafe static int L_ConvertHandleToRgn(HRGN__* hRgn, _LEADRGN** ppRgn, int bNoClip)
	{
		return LtDisExports.L_ConvertHandleToRgn((void*)hRgn, (void**)ppRgn, bNoClip);
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x00003420 File Offset: 0x00002820
	internal unsafe static int L_SetBitmapRgn(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _LEADRGN* pRgn, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgn((void*)pBitmap, (void*)pXForm, (void*)pRgn, uCombineMode);
	}

	// Token: 0x060001CA RID: 458 RVA: 0x00003438 File Offset: 0x00002838
	internal unsafe static int L_OffsetLeadRgn(_LEADRGN* pRgn, int dx, int dy)
	{
		return LtDisExports.L_OffsetLeadRgn((void*)pRgn, dx, dy);
	}

	// Token: 0x060001CB RID: 459 RVA: 0x00003450 File Offset: 0x00002850
	internal unsafe static int L_IntShearBitmapRgn(_BITMAPHANDLE* pBitmap, int nAngle)
	{
		return LtDisExports.L_IntShearBitmapRgn((void*)pBitmap, nAngle);
	}

	// Token: 0x060001CC RID: 460 RVA: 0x00003464 File Offset: 0x00002864
	internal unsafe static int L_IntSetBitmapRgnColor(_BITMAPHANDLE* pBitmap, uint crColor, uint uCombineMode)
	{
		return LtDisExports.L_IntSetBitmapRgnColor((void*)pBitmap, crColor, uCombineMode);
	}

	// Token: 0x060001CD RID: 461 RVA: 0x0000347C File Offset: 0x0000287C
	internal unsafe static int L_IntSetBitmapRgnMagicWand(_BITMAPHANDLE* pBitmap, int x, int y, uint crBorderColor, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode, int bBorderValid)
	{
		return LtDisExports.L_IntSetBitmapRgnMagicWand((void*)pBitmap, x, y, crBorderColor, crLowerTolerance, crUpperTolerance, uCombineMode, bBorderValid);
	}

	// Token: 0x060001CE RID: 462 RVA: 0x0000349C File Offset: 0x0000289C
	internal unsafe static int L_IntSetBitmapRgnRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_IntSetBitmapRgnRect((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x060001CF RID: 463 RVA: 0x000034B4 File Offset: 0x000028B4
	internal unsafe static int L_FlipLeadRgn(_LEADRGN* pRgn, int nHeight)
	{
		return LtDisExports.L_FlipLeadRgn((void*)pRgn, nHeight);
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x000034C8 File Offset: 0x000028C8
	internal unsafe static int L_RotateLeadRgn(_LEADRGN* pRgn, int nSrcWidth, int nSrcHeight, int nDestWidth, int nDestHeight, int nAngle)
	{
		return LtDisExports.L_RotateLeadRgn((void*)pRgn, nSrcWidth, nSrcHeight, nDestWidth, nDestHeight, nAngle);
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x000034E4 File Offset: 0x000028E4
	internal unsafe static int L_FrameBitmapRgn2(HDC__* hDC, HRGN__* hRgn, tagRECT* prcRgnBox, uint uType)
	{
		return LtDisExports.L_FrameBitmapRgn2((void*)hDC, (void*)hRgn, (void*)prcRgnBox, uType);
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x000034FC File Offset: 0x000028FC
	internal unsafe static void L_GetDitherFlags(HDC__* hDC, _BITMAPHANDLE* pBitmap, int* pBitsPixel, int* pFlags)
	{
		LtDisExports.L_GetDitherFlags((void*)hDC, (void*)pBitmap, pBitsPixel, pFlags);
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x00003514 File Offset: 0x00002914
	internal unsafe static int L_IntGetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__** phRgn, int* pfCopy)
	{
		return LtDisExports.L_IntGetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void**)phRgn, pfCopy);
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x0000352C File Offset: 0x0000292C
	internal unsafe static HMETAFILE__* L_ConvertToMetafile(_BITMAPHANDLE* pBitmap, int bEnhanced)
	{
		return LtDisExports.L_ConvertToMetafile((void*)pBitmap, bEnhanced);
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x00003540 File Offset: 0x00002940
	internal unsafe static int L_ConvertFromMetafile(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromMetafile((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x00003558 File Offset: 0x00002958
	internal unsafe static HMETAFILE__* L_ChangeToMetafile(_BITMAPHANDLE* pBitmap, int bEnhanced)
	{
		return LtDisExports.L_ChangeToMetafile((void*)pBitmap, bEnhanced);
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x0000356C File Offset: 0x0000296C
	internal unsafe static int L_ChangeFromMetafile(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromMetafile((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x00003584 File Offset: 0x00002984
	internal unsafe static int L_GetResizedRgnHandle(_BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pDst, HRGN__** phRgn, int* pfCopy)
	{
		return LtDisExports.L_GetResizedRgnHandle((void*)pBitmap, (void*)pSrc, (void*)pDst, (void**)phRgn, pfCopy);
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x0000359C File Offset: 0x0000299C
	internal unsafe static int L_SegmentsToRegion(_LEADRGN** ppleadRgn, tagPOINT* pSegments, tagL_SEGMENTTYPE* pSegmentType, uint nSegmentCounter, uint uFillMode)
	{
		return LtDisExports.L_SegmentsToRegion(ppleadRgn, pSegments, pSegmentType, nSegmentCounter, uFillMode);
	}

	// Token: 0x060001DA RID: 474 RVA: 0x000035B4 File Offset: 0x000029B4
	internal unsafe static int L_RegionToSegments(_LEADRGN* pleadRgn, tagPOINT** ppSegments, tagL_SEGMENTTYPE** ppSegmentType, uint* pSegmentCounter)
	{
		return LtDisExports.L_RegionToSegments(pleadRgn, ppSegments, ppSegmentType, pSegmentCounter);
	}

	// Token: 0x060001DB RID: 475 RVA: 0x000035CC File Offset: 0x000029CC
	internal unsafe static void L_FreeRegionSegments(tagPOINT** ppSegments, tagL_SEGMENTTYPE** ppSegmentType)
	{
		LtDisExports.L_FreeRegionSegments(ppSegments, ppSegmentType);
	}

	// Token: 0x060001DC RID: 476 RVA: 0x000035E0 File Offset: 0x000029E0
	internal unsafe static int L_DIBToLead(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtDisExports.L_DIBToLead((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x060001DD RID: 477 RVA: 0x000035F8 File Offset: 0x000029F8
	internal unsafe static int L_CheckPaintCallbackData(_PAINTCALLBACKDATA* pSrcCallbackData, _PAINTCALLBACKDATA* pDstCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* prcDestClip)
	{
		return LtDisExports.L_CheckPaintCallbackData((void*)pSrcCallbackData, (void*)pDstCallbackData, (void*)pBitmap, (void*)prcDestClip);
	}

	// Token: 0x060001DE RID: 478 RVA: 0x00003610 File Offset: 0x00002A10
	internal unsafe static int L_AppendPlayback(HPLAYBACK__* hPlayback, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_AppendPlayback((void*)hPlayback, (void*)pBitmap);
	}

	// Token: 0x060001DF RID: 479 RVA: 0x00003624 File Offset: 0x00002A24
	internal unsafe static int L_CancelPlaybackWait(HPLAYBACK__* hPlayback)
	{
		return LtDisExports.L_CancelPlaybackWait((void*)hPlayback);
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x00003638 File Offset: 0x00002A38
	internal unsafe static int L_ChangeFromDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, HBITMAP__* hBitmap, HPALETTE__* hPalette)
	{
		return LtDisExports.L_ChangeFromDDB((void*)hDC, (void*)pBitmap, uStructSize, (void*)hBitmap, (void*)hPalette);
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x00003650 File Offset: 0x00002A50
	internal unsafe static HBITMAP__* L_ChangeToDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToDDB((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x00003664 File Offset: 0x00002A64
	internal unsafe static int L_ClearPlaybackUpdateRect(HPLAYBACK__* hPlayback)
	{
		return LtDisExports.L_ClearPlaybackUpdateRect((void*)hPlayback);
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x00003678 File Offset: 0x00002A78
	internal static int L_ClipboardReady()
	{
		return LtDisExports.L_ClipboardReady();
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x0000368C File Offset: 0x00002A8C
	internal unsafe static int L_ConvertColorSpace(byte* pBufferSrc, byte* pBufferDst, int nWidth, int nFormatSrc, int nFormatDst)
	{
		return LtDisExports.L_ConvertColorSpace(pBufferSrc, pBufferDst, nWidth, nFormatSrc, nFormatDst);
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x000036A4 File Offset: 0x00002AA4
	internal unsafe static int L_ConvertFromDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, HBITMAP__* hBitmap, HPALETTE__* hPalette)
	{
		return LtDisExports.L_ConvertFromDDB((void*)hDC, (void*)pBitmap, uStructSize, (void*)hBitmap, (void*)hPalette);
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x000036BC File Offset: 0x00002ABC
	internal unsafe static HBITMAP__* L_ConvertToDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToDDB((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x000036D0 File Offset: 0x00002AD0
	internal unsafe static int L_CopyFromClipboard(HWND__* hWnd, _BITMAPHANDLE* pBitmap, uint uStructSize)
	{
		return LtDisExports.L_CopyFromClipboard((void*)hWnd, (void*)pBitmap, uStructSize);
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x000036E8 File Offset: 0x00002AE8
	internal unsafe static int L_CopyToClipboard(HWND__* hWnd, _BITMAPHANDLE* pBitmap, uint uFlags)
	{
		return LtDisExports.L_CopyToClipboard((void*)hWnd, (void*)pBitmap, uFlags);
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x00003700 File Offset: 0x00002B00
	internal unsafe static HPALETTE__* L_CreatePaintPalette(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_CreatePaintPalette((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001EA RID: 490 RVA: 0x00003714 File Offset: 0x00002B14
	internal unsafe static int L_CreatePlayback(HPLAYBACK__** phPlayback, _BITMAPHANDLE* pBitmap, HBITMAPLIST__* hList)
	{
		return LtDisExports.L_CreatePlayback((void**)phPlayback, (void*)pBitmap, (void*)hList);
	}

	// Token: 0x060001EB RID: 491 RVA: 0x0000372C File Offset: 0x00002B2C
	internal unsafe static int L_DestroyPlayback(HPLAYBACK__* hPlayback, HBITMAPLIST__** phList)
	{
		return LtDisExports.L_DestroyPlayback((void*)hPlayback, (void**)phList);
	}

	// Token: 0x060001EC RID: 492 RVA: 0x00003740 File Offset: 0x00002B40
	internal static uint L_GetDisplayMode()
	{
		return LtDisExports.L_GetDisplayMode();
	}

	// Token: 0x060001ED RID: 493 RVA: 0x00003754 File Offset: 0x00002B54
	internal unsafe static int L_GetPaintContrast(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintContrast((void*)pBitmap);
	}

	// Token: 0x060001EE RID: 494 RVA: 0x00003768 File Offset: 0x00002B68
	internal unsafe static uint L_GetPaintGamma(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintGamma((void*)pBitmap);
	}

	// Token: 0x060001EF RID: 495 RVA: 0x0000377C File Offset: 0x00002B7C
	internal unsafe static int L_GetPaintIntensity(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintIntensity((void*)pBitmap);
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x00003790 File Offset: 0x00002B90
	internal unsafe static int L_GetPlaybackDelay(HPLAYBACK__* hPlayback, uint* puDelay)
	{
		return LtDisExports.L_GetPlaybackDelay((void*)hPlayback, puDelay);
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x000037A4 File Offset: 0x00002BA4
	internal unsafe static int L_GetPlaybackIndex(HPLAYBACK__* hPlayback, int* pnIndex)
	{
		return LtDisExports.L_GetPlaybackIndex((void*)hPlayback, pnIndex);
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x000037B8 File Offset: 0x00002BB8
	internal unsafe static int L_GetPlaybackState(HPLAYBACK__* hPlayback, uint* puState)
	{
		return LtDisExports.L_GetPlaybackState((void*)hPlayback, puState);
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x000037CC File Offset: 0x00002BCC
	internal unsafe static int L_GetPlaybackUpdateRect(HPLAYBACK__* hPlayback, tagRECT* prcUpdate, int fClear)
	{
		return LtDisExports.L_GetPlaybackUpdateRect((void*)hPlayback, (void*)prcUpdate, fClear);
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x000037E4 File Offset: 0x00002BE4
	internal unsafe static int L_PaintDC(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDC((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x00003800 File Offset: 0x00002C00
	internal unsafe static int L_PaintDCBuffer(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintDCBuffer((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x00003824 File Offset: 0x00002C24
	internal unsafe static int L_PaintDCOverlayCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, int nIndex, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDCOverlayCallback((void*)pCallbackData, (void*)pBitmap, nIndex, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x00003844 File Offset: 0x00002C44
	internal unsafe static int L_PaintDCBufferCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pSrcClip, tagRECT* pDest, tagRECT* pDestClip, uint uROP3, byte* pBuffer, int nBufferRow, int nNumRows)
	{
		return LtDisExports.L_PaintDCBufferCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pSrcClip, (void*)pDest, (void*)pDestClip, uROP3, pBuffer, nBufferRow, nNumRows);
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x00003868 File Offset: 0x00002C68
	internal unsafe static int L_PaintDCCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pSrcClip, tagRECT* pDest, tagRECT* pDestClip, uint uROP3)
	{
		return LtDisExports.L_PaintDCCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pSrcClip, (void*)pDest, (void*)pDestClip, uROP3);
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x00003884 File Offset: 0x00002C84
	internal unsafe static int L_PaintRgnDCCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintRgnDCCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001FA RID: 506 RVA: 0x000038A0 File Offset: 0x00002CA0
	internal unsafe static int L_PaintRgnDCBufferCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintRgnDCBufferCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x060001FB RID: 507 RVA: 0x000038C4 File Offset: 0x00002CC4
	internal unsafe static int L_ProcessPlayback(HPLAYBACK__* hPlayback, uint* puState)
	{
		return LtDisExports.L_ProcessPlayback((void*)hPlayback, puState);
	}

	// Token: 0x060001FC RID: 508 RVA: 0x000038D8 File Offset: 0x00002CD8
	internal unsafe static _HSVREF L_RGBtoHSV(uint crColor)
	{
		_HSVREF result;
		LtDisExports.L_RGBtoHSV(crColor, (void*)(&result));
		return result;
	}

	// Token: 0x060001FD RID: 509 RVA: 0x000038F0 File Offset: 0x00002CF0
	internal unsafe static uint L_HSVtoRGB(_HSVREF hsvColor)
	{
		return LtDisExports.L_HSVtoRGB((void*)(&hsvColor));
	}

	// Token: 0x060001FE RID: 510 RVA: 0x00003904 File Offset: 0x00002D04
	internal static uint L_SetDisplayMode(uint uFlagPos, uint uFlagSet)
	{
		return LtDisExports.L_SetDisplayMode(uFlagPos, uFlagSet);
	}

	// Token: 0x060001FF RID: 511 RVA: 0x00003918 File Offset: 0x00002D18
	internal unsafe static int L_SetPaintContrast(_BITMAPHANDLE* pBitmap, int nValue)
	{
		return LtDisExports.L_SetPaintContrast((void*)pBitmap, nValue);
	}

	// Token: 0x06000200 RID: 512 RVA: 0x0000392C File Offset: 0x00002D2C
	internal unsafe static int L_SetPaintGamma(_BITMAPHANDLE* pBitmap, uint uValue)
	{
		return LtDisExports.L_SetPaintGamma((void*)pBitmap, uValue);
	}

	// Token: 0x06000201 RID: 513 RVA: 0x00003940 File Offset: 0x00002D40
	internal unsafe static int L_SetPaintIntensity(_BITMAPHANDLE* pBitmap, int nValue)
	{
		return LtDisExports.L_SetPaintIntensity((void*)pBitmap, nValue);
	}

	// Token: 0x06000202 RID: 514 RVA: 0x00003954 File Offset: 0x00002D54
	internal unsafe static int L_SetPlaybackIndex(HPLAYBACK__* hPlayback, int nIndex)
	{
		return LtDisExports.L_SetPlaybackIndex((void*)hPlayback, nIndex);
	}

	// Token: 0x06000203 RID: 515 RVA: 0x00003968 File Offset: 0x00002D68
	internal unsafe static int L_UnderlayBitmap(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pUnderlay, uint uFlags)
	{
		return LtDisExports.L_UnderlayBitmap((void*)pBitmapDst, (void*)pUnderlay, uFlags);
	}

	// Token: 0x06000204 RID: 516 RVA: 0x00003980 File Offset: 0x00002D80
	internal unsafe static int L_ValidatePlaybackLines(HPLAYBACK__* hPlayback, int nRow, int nLines)
	{
		return LtDisExports.L_ValidatePlaybackLines((void*)hPlayback, nRow, nLines);
	}

	// Token: 0x06000205 RID: 517 RVA: 0x00003998 File Offset: 0x00002D98
	internal unsafe static int L_WindowLevel(_BITMAPHANDLE* pBitmap, int nLowBit, int nHighBit, tagRGBQUAD* pLUT, uint ulLUTLength, uint uFlags)
	{
		return LtDisExports.L_WindowLevel((void*)pBitmap, nLowBit, nHighBit, (void*)pLUT, ulLUTLength, uFlags);
	}

	// Token: 0x06000206 RID: 518 RVA: 0x000039B4 File Offset: 0x00002DB4
	internal unsafe static int L_WindowLevelExt(_BITMAPHANDLE* pBitmap, int nLowBit, int nHighBit, tagL_RGBQUAD16* pLUT, uint ulLUTLength, uint uFlags)
	{
		return LtDisExports.L_WindowLevelExt((void*)pBitmap, nLowBit, nHighBit, (void*)pLUT, ulLUTLength, uFlags);
	}

	// Token: 0x06000207 RID: 519 RVA: 0x000039D0 File Offset: 0x00002DD0
	internal unsafe static int L_WindowLevelFillLUT(tagRGBQUAD* pLUT, uint ulLUTLen, uint crStart, uint crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUT((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x06000208 RID: 520 RVA: 0x000039F8 File Offset: 0x00002DF8
	internal unsafe static int L_WindowLevelFillLUT2(tagRGBQUAD* pLUT, uint ulLUTLen, uint crStart, uint crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUT2((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x06000209 RID: 521 RVA: 0x00003A20 File Offset: 0x00002E20
	internal unsafe static int L_WindowLevelFillLUTExt(tagL_RGBQUAD16* pLUT, uint ulLUTLen, tagL_RGBQUAD16 crStart, tagL_RGBQUAD16 crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUTExt((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x0600020A RID: 522 RVA: 0x00003A48 File Offset: 0x00002E48
	internal unsafe static int L_GetBitmapClipSegments(_BITMAPHANDLE* pBitmap, int nRow, uint* pSegmentBuffer, uint* puSegmentCount)
	{
		return LtDisExports.L_GetBitmapClipSegments((void*)pBitmap, nRow, pSegmentBuffer, puSegmentCount);
	}

	// Token: 0x0600020B RID: 523 RVA: 0x00003A60 File Offset: 0x00002E60
	internal unsafe static int L_GetBitmapClipSegmentsMax(_BITMAPHANDLE* pBitmap, uint* puMaxSegments)
	{
		return LtDisExports.L_GetBitmapClipSegmentsMax((void*)pBitmap, puMaxSegments);
	}

	// Token: 0x0600020C RID: 524 RVA: 0x00003A74 File Offset: 0x00002E74
	internal unsafe static HDC__* L_PrintBitmap(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nX, int nY, int nWidth, int nHeight, int fEndDoc)
	{
		return LtDisExports.L_PrintBitmap((void*)hDC, (void*)pBitmap, nX, nY, nWidth, nHeight, fEndDoc);
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00003A90 File Offset: 0x00002E90
	internal unsafe static HDC__* L_PrintBitmapFast(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nX, int nY, int nWidth, int nHeight, int fEndDoc)
	{
		return LtDisExports.L_PrintBitmapFast((void*)hDC, (void*)pBitmap, nX, nY, nWidth, nHeight, fEndDoc);
	}

	// Token: 0x0600020E RID: 526 RVA: 0x00003AAC File Offset: 0x00002EAC
	internal unsafe static int L_ScreenCaptureBitmap(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, tagRECT* pRect)
	{
		return LtDisExports.L_ScreenCaptureBitmap((void*)hDC, (void*)pBitmap, uStructSize, (void*)pRect);
	}

	// Token: 0x0600020F RID: 527 RVA: 0x00003AC4 File Offset: 0x00002EC4
	internal unsafe static int L_BitmapHasRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_BitmapHasRgn((void*)pBitmap);
	}

	// Token: 0x06000210 RID: 528 RVA: 0x00003AD8 File Offset: 0x00002ED8
	internal unsafe static int L_CreateMaskFromBitmapRgn(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pMask, uint uStructSize)
	{
		return LtDisExports.L_CreateMaskFromBitmapRgn((void*)pBitmap, (void*)pMask, uStructSize);
	}

	// Token: 0x06000211 RID: 529 RVA: 0x00003AF0 File Offset: 0x00002EF0
	internal unsafe static int L_CurveToBezier(_CURVE* pCurve, int* pOutPointCount, tagPOINT* OutPoint)
	{
		return LtDisExports.L_CurveToBezier((void*)pCurve, pOutPointCount, (void*)OutPoint);
	}

	// Token: 0x06000212 RID: 530 RVA: 0x00003B08 File Offset: 0x00002F08
	internal unsafe static int L_FrameBitmapRgn(HDC__* hDC, _BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, uint uType)
	{
		return LtDisExports.L_FrameBitmapRgn((void*)hDC, (void*)pBitmap, (void*)pXForm, uType);
	}

	// Token: 0x06000213 RID: 531 RVA: 0x00003B20 File Offset: 0x00002F20
	internal unsafe static int L_ColorBitmapRgn(HDC__* hDC, _BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, uint crRgnColor)
	{
		return LtDisExports.L_ColorBitmapRgn((void*)hDC, (void*)pBitmap, (void*)pXForm, crRgnColor);
	}

	// Token: 0x06000214 RID: 532 RVA: 0x00003B38 File Offset: 0x00002F38
	internal unsafe static int L_FreeBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_FreeBitmapRgn((void*)pBitmap);
	}

	// Token: 0x06000215 RID: 533 RVA: 0x00003B4C File Offset: 0x00002F4C
	internal unsafe static int L_GetBitmapRgnArea(_BITMAPHANDLE* pBitmap, ulong* puArea)
	{
		return LtDisExports.L_GetBitmapRgnArea((void*)pBitmap, puArea);
	}

	// Token: 0x06000216 RID: 534 RVA: 0x00003B60 File Offset: 0x00002F60
	internal unsafe static int L_GetBitmapRgnBounds(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect)
	{
		return LtDisExports.L_GetBitmapRgnBounds((void*)pBitmap, (void*)pXForm, (void*)pRect);
	}

	// Token: 0x06000217 RID: 535 RVA: 0x00003B78 File Offset: 0x00002F78
	internal unsafe static int L_GetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__** phRgn)
	{
		return LtDisExports.L_GetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void**)phRgn);
	}

	// Token: 0x06000218 RID: 536 RVA: 0x00003B90 File Offset: 0x00002F90
	internal unsafe static int L_IsPtInBitmapRgn(_BITMAPHANDLE* pBitmap, int nRow, int nCol)
	{
		return LtDisExports.L_IsPtInBitmapRgn((void*)pBitmap, nRow, nCol);
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00003BA8 File Offset: 0x00002FA8
	internal unsafe static int L_OffsetBitmapRgn(_BITMAPHANDLE* pBitmap, int nRowOffset, int nColOffset)
	{
		return LtDisExports.L_OffsetBitmapRgn((void*)pBitmap, nRowOffset, nColOffset);
	}

	// Token: 0x0600021A RID: 538 RVA: 0x00003BC0 File Offset: 0x00002FC0
	internal unsafe static int L_PaintRgnDC(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintRgnDC((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x0600021B RID: 539 RVA: 0x00003BDC File Offset: 0x00002FDC
	internal unsafe static int L_PaintRgnDCBuffer(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintRgnDCBuffer((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x0600021C RID: 540 RVA: 0x00003C00 File Offset: 0x00003000
	internal unsafe static int L_SetBitmapRgnColor(_BITMAPHANDLE* pBitmap, uint crColor, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColor((void*)pBitmap, crColor, uCombineMode);
	}

	// Token: 0x0600021D RID: 541 RVA: 0x00003C18 File Offset: 0x00003018
	internal unsafe static int L_SetBitmapRgnColorHSVRange(_BITMAPHANDLE* pBitmap, _HSVREF hsvLower, _HSVREF hsvUpper, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColorHSVRange((void*)pBitmap, (void*)(&hsvLower), (void*)(&hsvUpper), uCombineMode);
	}

	// Token: 0x0600021E RID: 542 RVA: 0x00003C30 File Offset: 0x00003030
	internal unsafe static int L_SetBitmapRgnColorRGBRange(_BITMAPHANDLE* pBitmap, uint crLower, uint crUpper, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColorRGBRange((void*)pBitmap, crLower, crUpper, uCombineMode);
	}

	// Token: 0x0600021F RID: 543 RVA: 0x00003C48 File Offset: 0x00003048
	internal unsafe static int L_SetBitmapRgnMagicWand(_BITMAPHANDLE* pBitmap, int x, int y, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnMagicWand((void*)pBitmap, x, y, crLowerTolerance, crUpperTolerance, uCombineMode);
	}

	// Token: 0x06000220 RID: 544 RVA: 0x00003C64 File Offset: 0x00003064
	internal unsafe static int L_SetBitmapRgnEllipse(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnEllipse((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00003C7C File Offset: 0x0000307C
	internal unsafe static int L_SetBitmapRgnFromMask(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _BITMAPHANDLE* pMask, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnFromMask((void*)pBitmap, (void*)pXForm, (void*)pMask, uCombineMode);
	}

	// Token: 0x06000222 RID: 546 RVA: 0x00003C94 File Offset: 0x00003094
	internal unsafe static int L_SetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__* hRgn, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void*)hRgn, uCombineMode);
	}

	// Token: 0x06000223 RID: 547 RVA: 0x00003CAC File Offset: 0x000030AC
	internal unsafe static int L_SetBitmapRgnPolygon(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagPOINT* pPoints, uint uPoints, uint uFillMode, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnPolygon((void*)pBitmap, (void*)pXForm, (void*)pPoints, uPoints, uFillMode, uCombineMode);
	}

	// Token: 0x06000224 RID: 548 RVA: 0x00003CC8 File Offset: 0x000030C8
	internal unsafe static int L_SetBitmapRgnRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnRect((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x06000225 RID: 549 RVA: 0x00003CE0 File Offset: 0x000030E0
	internal unsafe static int L_SetBitmapRgnRoundRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, int nWidthEllipse, int nHeightEllipse, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnRoundRect((void*)pBitmap, (void*)pXForm, (void*)pRect, nWidthEllipse, nHeightEllipse, uCombineMode);
	}

	// Token: 0x06000226 RID: 550 RVA: 0x00003CFC File Offset: 0x000030FC
	internal unsafe static int L_SetBitmapRgnCurve(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _CURVE* pCurve, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnCurve((void*)pBitmap, (void*)pXForm, (void*)pCurve, uCombineMode);
	}

	// Token: 0x06000227 RID: 551 RVA: 0x00003D14 File Offset: 0x00003114
	internal unsafe static int L_GetBitmapRgnData(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, int nDataSize, void* pData)
	{
		return LtDisExports.L_GetBitmapRgnData((void*)pBitmap, (void*)pXForm, nDataSize, pData);
	}

	// Token: 0x06000228 RID: 552 RVA: 0x00003D2C File Offset: 0x0000312C
	internal unsafe static int L_SetBitmapRgnData(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, int nDataSize, void* pData, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnData((void*)pBitmap, (void*)pXForm, nDataSize, pData, uCombineMode);
	}

	// Token: 0x06000229 RID: 553 RVA: 0x00003D44 File Offset: 0x00003144
	internal unsafe static int L_SetBitmapRgnClip(_BITMAPHANDLE* pBitmap, int bClip)
	{
		return LtDisExports.L_SetBitmapRgnClip((void*)pBitmap, bClip);
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00003D58 File Offset: 0x00003158
	internal unsafe static int L_GetBitmapRgnClip(_BITMAPHANDLE* pBitmap, int* pbClip)
	{
		return LtDisExports.L_GetBitmapRgnClip((void*)pBitmap, pbClip);
	}

	// Token: 0x0600022B RID: 555 RVA: 0x00003D6C File Offset: 0x0000316C
	internal unsafe static int L_GetBitmapRgnBoundsClip(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect)
	{
		return LtDisExports.L_GetBitmapRgnBoundsClip((void*)pBitmap, (void*)pXForm, (void*)pRect);
	}

	// Token: 0x0600022C RID: 556 RVA: 0x00003D84 File Offset: 0x00003184
	internal unsafe static int L_ConvertFromWMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromWMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x0600022D RID: 557 RVA: 0x00003D9C File Offset: 0x0000319C
	internal unsafe static int L_ConvertFromWMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ConvertFromWMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x0600022E RID: 558 RVA: 0x00003DB8 File Offset: 0x000031B8
	internal unsafe static int L_ChangeFromWMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromWMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x0600022F RID: 559 RVA: 0x00003DD0 File Offset: 0x000031D0
	internal unsafe static int L_ChangeFromWMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ChangeFromWMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000230 RID: 560 RVA: 0x00003DEC File Offset: 0x000031EC
	internal unsafe static HMETAFILE__* L_ConvertToWMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToWMF((void*)pBitmap);
	}

	// Token: 0x06000231 RID: 561 RVA: 0x00003E00 File Offset: 0x00003200
	internal unsafe static HMETAFILE__* L_ChangeToWMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToWMF((void*)pBitmap);
	}

	// Token: 0x06000232 RID: 562 RVA: 0x00003E14 File Offset: 0x00003214
	internal unsafe static int L_ConvertFromEMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromEMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x06000233 RID: 563 RVA: 0x00003E2C File Offset: 0x0000322C
	internal unsafe static int L_ConvertFromEMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ConvertFromEMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000234 RID: 564 RVA: 0x00003E48 File Offset: 0x00003248
	internal unsafe static int L_ChangeFromEMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromEMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x06000235 RID: 565 RVA: 0x00003E60 File Offset: 0x00003260
	internal unsafe static int L_ChangeFromEMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ChangeFromEMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000236 RID: 566 RVA: 0x00003E7C File Offset: 0x0000327C
	internal unsafe static HENHMETAFILE__* L_ConvertToEMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToEMF((void*)pBitmap);
	}

	// Token: 0x06000237 RID: 567 RVA: 0x00003E90 File Offset: 0x00003290
	internal unsafe static HENHMETAFILE__* L_ChangeToEMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToEMF((void*)pBitmap);
	}

	// Token: 0x06000238 RID: 568 RVA: 0x00003EA4 File Offset: 0x000032A4
	internal unsafe static int L_PaintDCOverlay(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nIndex, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDCOverlay((void*)hDC, (void*)pBitmap, nIndex, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x06000239 RID: 569 RVA: 0x00003EC4 File Offset: 0x000032C4
	internal unsafe static int L_SetBitmapRgnBorder(_BITMAPHANDLE* pBitmap, int x, int y, uint crBorderColor, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnBorder((void*)pBitmap, x, y, crBorderColor, crLowerTolerance, crUpperTolerance, uCombineMode);
	}

	// Token: 0x0600023A RID: 570 RVA: 0x00003EE0 File Offset: 0x000032E0
	internal unsafe static int L_CalculatePaintModeRectangle(uint uSrcWidth, uint uSrcHeight, tagRECT* prcDestRect, uint uSizeMode, uint uHorzAlignMode, uint uVertAlignMode)
	{
		return LtDisExports.L_CalculatePaintModeRectangle(uSrcWidth, uSrcHeight, (void*)prcDestRect, uSizeMode, uHorzAlignMode, uVertAlignMode);
	}

	// Token: 0x0600023B RID: 571 RVA: 0x00003EFC File Offset: 0x000032FC
	internal unsafe static int L_PaintDCCMYKArray(HDC__* hDC, _BITMAPHANDLE** ppBitmapArray, uint uBitmapArrayCount, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, void* hClrHandle)
	{
		return LtDisExports.L_PaintDCCMYKArray((void*)hDC, (void**)ppBitmapArray, uBitmapArrayCount, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, hClrHandle);
	}

	// Token: 0x0600023C RID: 572 RVA: 0x00003F1C File Offset: 0x0000331C
	internal unsafe static int L_DoubleBufferEnable(void* hDoubleBufferHandle, int bEnable)
	{
		return LtDisExports.L_DoubleBufferEnable(hDoubleBufferHandle, bEnable);
	}

	// Token: 0x0600023D RID: 573 RVA: 0x00003F30 File Offset: 0x00003330
	internal unsafe static int L_DoubleBufferCreateHandle(void** phDoubleBufferHandle)
	{
		return LtDisExports.L_DoubleBufferCreateHandle(phDoubleBufferHandle);
	}

	// Token: 0x0600023E RID: 574 RVA: 0x00003F44 File Offset: 0x00003344
	internal unsafe static int L_DoubleBufferDestroyHandle(void* hDoubleBufferHandle)
	{
		return LtDisExports.L_DoubleBufferDestroyHandle(hDoubleBufferHandle);
	}

	// Token: 0x0600023F RID: 575 RVA: 0x00003F58 File Offset: 0x00003358
	internal unsafe static HDC__* L_DoubleBufferBegin(void* hDoubleBufferHandle, HDC__* hDC, int cx, int cy)
	{
		return LtDisExports.L_DoubleBufferBegin(hDoubleBufferHandle, (void*)hDC, cx, cy);
	}

	// Token: 0x06000240 RID: 576 RVA: 0x00003F70 File Offset: 0x00003370
	internal unsafe static int L_DoubleBufferEnd(void* hDoubleBufferHandle, HDC__* hDC)
	{
		return LtDisExports.L_DoubleBufferEnd(hDoubleBufferHandle, (void*)hDC);
	}

	// Token: 0x06000241 RID: 577 RVA: 0x00003F84 File Offset: 0x00003384
	internal unsafe static int L_StartMagGlass(HWND__* hWnd, _BITMAPHANDLE* pBitmap, tagRECT* prcDst, _MAGGLASSOPTIONS* pMagGlassOptions, method pfnCallback, void* pUserData)
	{
		return LtDisExports.L_StartMagGlass((void*)hWnd, (void*)pBitmap, (void*)prcDst, (void*)pMagGlassOptions, pfnCallback, pUserData);
	}

	// Token: 0x06000242 RID: 578 RVA: 0x00003FA0 File Offset: 0x000033A0
	internal unsafe static int L_StopMagGlass(HWND__* hWnd)
	{
		return LtDisExports.L_StopMagGlass((void*)hWnd);
	}

	// Token: 0x06000243 RID: 579 RVA: 0x00003FB4 File Offset: 0x000033B4
	internal unsafe static int L_UpdateMagGlassRect(HWND__* hWnd, tagRECT* prcDst)
	{
		return LtDisExports.L_UpdateMagGlassRect((void*)hWnd, (void*)prcDst);
	}

	// Token: 0x06000244 RID: 580 RVA: 0x00003FC8 File Offset: 0x000033C8
	internal unsafe static int L_UpdateMagGlassPaintFlags(HWND__* hWnd, uint uPaintFlags)
	{
		return LtDisExports.L_UpdateMagGlassPaintFlags((void*)hWnd, uPaintFlags);
	}

	// Token: 0x06000245 RID: 581 RVA: 0x00003FDC File Offset: 0x000033DC
	internal unsafe static int L_UpdateMagGlass(HWND__* hWnd, uint* pColor, byte* pMaskPlane, int nMaskPlaneStart, int nMaskPlaneEnd, int bUpdateBitmap)
	{
		return LtDisExports.L_UpdateMagGlass((void*)hWnd, pColor, pMaskPlane, nMaskPlaneStart, nMaskPlaneEnd, bUpdateBitmap);
	}

	// Token: 0x06000246 RID: 582 RVA: 0x00003FF8 File Offset: 0x000033F8
	internal unsafe static int L_UpdateMagGlassBitmap(HWND__* hWnd, _BITMAPHANDLE* pBitmap, int bUpdateBitmap)
	{
		return LtDisExports.L_UpdateMagGlassBitmap((void*)hWnd, (void*)pBitmap, bUpdateBitmap);
	}

	// Token: 0x06000247 RID: 583 RVA: 0x00004010 File Offset: 0x00003410
	internal unsafe static int L_WindowHasMagGlass(HWND__* hWnd)
	{
		return LtDisExports.L_WindowHasMagGlass((void*)hWnd);
	}

	// Token: 0x06000248 RID: 584 RVA: 0x00004024 File Offset: 0x00003424
	internal unsafe static int L_SetMagGlassOwnerDrawCallback(HWND__* hWnd, method pfnCallback, void* pUserData)
	{
		return LtDisExports.L_SetMagGlassOwnerDrawCallback((void*)hWnd, pfnCallback, pUserData);
	}

	// Token: 0x06000249 RID: 585 RVA: 0x0000403C File Offset: 0x0000343C
	internal unsafe static int L_SetMagGlassPaintOptions(HWND__* hWnd, _MAGGLASSPAINTOPTIONS* pMagGlassPaintOptions)
	{
		return LtDisExports.L_SetMagGlassPaintOptions((void*)hWnd, (void*)pMagGlassPaintOptions);
	}

	// Token: 0x0600024A RID: 586 RVA: 0x00004050 File Offset: 0x00003450
	internal unsafe static int L_ShowMagGlass(HWND__* hWnd, int bShowMagGlass)
	{
		return LtDisExports.L_ShowMagGlass((void*)hWnd, bShowMagGlass);
	}

	// Token: 0x0600024B RID: 587 RVA: 0x00004064 File Offset: 0x00003464
	internal unsafe static int L_SetMagGlassPos(HWND__* hWnd, int xPos, int yPos)
	{
		return LtDisExports.L_SetMagGlassPos((void*)hWnd, xPos, yPos);
	}

	// Token: 0x0600024C RID: 588 RVA: 0x0000407C File Offset: 0x0000347C
	internal unsafe static int L_UpdateMagGlassShape(HWND__* hWnd, uint uMagGlassShape, HRGN__* hMagGlassRgn)
	{
		return LtDisExports.L_UpdateMagGlassShape((void*)hWnd, uMagGlassShape, (void*)hMagGlassRgn);
	}

	// Token: 0x0600024D RID: 589 RVA: 0x00004094 File Offset: 0x00003494
	internal unsafe static int L_CreateGdiPlusPaintCallbacks(_GDIPLUSPAINTCALLBACKOPTIONS* pOptions, _BITMAPHANDLE* pBitmap, _PAINTCALLBACKDATA* pPaintCallbacks)
	{
		return LtDisExports.L_CreateGdiPlusPaintCallbacks(pOptions, pBitmap, pPaintCallbacks);
	}

	// Token: 0x0600024E RID: 590 RVA: 0x000040AC File Offset: 0x000034AC
	internal unsafe static int L_FreeGdiPlusPaintCallbacks(_PAINTCALLBACKDATA* pPaintCallbacks)
	{
		return LtDisExports.L_FreeGdiPlusPaintCallbacks(pPaintCallbacks);
	}

	// Token: 0x0600024F RID: 591 RVA: 0x000040C0 File Offset: 0x000034C0
	internal unsafe static int L_AutoDocumentBinarization(_BITMAPHANDLE* pBitmap)
	{
		return LtImgCorExports.L_AutoDocumentBinarization((void*)pBitmap);
	}

	// Token: 0x06000250 RID: 592 RVA: 0x000040D4 File Offset: 0x000034D4
	internal unsafe static int L_AnalyzeBarcode(_BITMAPHANDLE* pBitmap, int* pBCType, tagRECT* pBCLoc, uint uFlags)
	{
		return LtImgCorExports.L_AnalyzeBarcode((void*)pBitmap, pBCType, pBCLoc, uFlags);
	}

	// Token: 0x06000251 RID: 593 RVA: 0x000040EC File Offset: 0x000034EC
	internal unsafe static int L_AutoLineRemove(_BITMAPHANDLE* pBitmap)
	{
		return LtImgCorExports.L_AutoLineRemove((void*)pBitmap);
	}

	// Token: 0x06000252 RID: 594 RVA: 0x00004100 File Offset: 0x00003500
	internal unsafe static int L_DocumentSegmentBitmap(_BITMAPHANDLE* pBitmap, int* AlmostBalckAndWhite, uint Flags)
	{
		return LtImgCorExports.L_DocumentSegmentBitmap((void*)pBitmap, AlmostBalckAndWhite, Flags);
	}

	// Token: 0x06000253 RID: 595 RVA: 0x00004118 File Offset: 0x00003518
	internal unsafe static int L_IsFigureImage(_BITMAPHANDLE* pOrigBitmap, int* IsFigureDoc)
	{
		return LtImgCorExports.L_IsFigureImage((void*)pOrigBitmap, IsFigureDoc);
	}

	// Token: 0x06000254 RID: 596 RVA: 0x0000412C File Offset: 0x0000352C
	internal unsafe static int L_MICRDetection(_BITMAPHANDLE* pBitmap, tagRECT Inrc, tagRECT* Outrc, uint Flags)
	{
		return LtImgCorExports.L_MICRDetection((void*)pBitmap, Inrc, (void*)Outrc, Flags);
	}

	// Token: 0x06000255 RID: 597 RVA: 0x00004144 File Offset: 0x00003544
	internal unsafe static int L_CLAHE(_BITMAPHANDLE* pBitmap, float Alpha, uint TileSize, float nfclipLimit, uint nx, uint uFlags)
	{
		return LtImgCorExports.L_CLAHE((void*)pBitmap, Alpha, TileSize, nfclipLimit, nx, uFlags);
	}

	// Token: 0x06000256 RID: 598 RVA: 0x00004160 File Offset: 0x00003560
	internal unsafe static int L_Keystone(_BITMAPHANDLE* pBitmap, tagPOINT* pPoints, _BITMAPHANDLE* pOutBitmap)
	{
		return LtImgCorExports.L_Keystone((void*)pBitmap, pPoints, pOutBitmap);
	}

	// Token: 0x06000257 RID: 599 RVA: 0x00004178 File Offset: 0x00003578
	internal unsafe static int L_BlurDetection(_BITMAPHANDLE* pBitmap, int* Blurred, double* BlurExtent)
	{
		return LtImgCorExports.L_BlurDetection((void*)pBitmap, Blurred, BlurExtent);
	}

	// Token: 0x06000258 RID: 600 RVA: 0x00004190 File Offset: 0x00003590
	internal unsafe static int L_MRZDetection(_BITMAPHANDLE* pBitmap, tagRECT Inrc, tagRECT* Outrc)
	{
		return LtImgCorExports.L_MRZDetection((void*)pBitmap, Inrc, (void*)Outrc);
	}

	// Token: 0x06000259 RID: 601 RVA: 0x000041A8 File Offset: 0x000035A8
	internal unsafe static int L_PerspectiveDeskew(_BITMAPHANDLE* pBitmap)
	{
		return LtImgCorExports.L_PerspectiveDeskew((void*)pBitmap);
	}

	// Token: 0x0600025A RID: 602 RVA: 0x000041BC File Offset: 0x000035BC
	internal unsafe static int L_SignalToNoiseRatio(_BITMAPHANDLE* pBitmap, float* SNR)
	{
		return LtImgCorExports.L_SignalToNoiseRatio((void*)pBitmap, SNR);
	}

	// Token: 0x0600025B RID: 603 RVA: 0x000041D0 File Offset: 0x000035D0
	internal unsafe static int L_GlareDetection(_BITMAPHANDLE* pBitmap)
	{
		return LtImgCorExports.L_GlareDetection((void*)pBitmap);
	}

	// Token: 0x0600025C RID: 604 RVA: 0x000041E4 File Offset: 0x000035E4
	internal unsafe static void L_TextBlurFree(tagRECT* pNonBlurredBlocks, tagRECT* pBlurredBlocks)
	{
		LtImgCorExports.L_TextBlurFree(pNonBlurredBlocks, pBlurredBlocks);
	}

	// Token: 0x0600025D RID: 605 RVA: 0x000041F8 File Offset: 0x000035F8
	internal unsafe static int L_TextBlurDetector(_BITMAPHANDLE* pBitmap, tagRECT** pNonBlurredBlocks, int* NonBlurredBlocksCount, tagRECT** pBlurredBlocks, int* BlurredBlocksCount, tagRECT* CombinedTextBlocks)
	{
		return LtImgCorExports.L_TextBlurDetector((void*)pBitmap, pNonBlurredBlocks, NonBlurredBlocksCount, pBlurredBlocks, BlurredBlocksCount, CombinedTextBlocks);
	}

	// Token: 0x0600025E RID: 606 RVA: 0x00004214 File Offset: 0x00003614
	internal unsafe static void L_FreeManualPerspectiveDeskewBitmap(_BITMAPHANDLE* pBitmap)
	{
		LtImgCorExports.L_FreeManualPerspectiveDeskewBitmap((void*)pBitmap);
	}

	// Token: 0x0600025F RID: 607 RVA: 0x00004228 File Offset: 0x00003628
	internal unsafe static int L_ManualPerspectiveDeskew(_BITMAPHANDLE* pBitmap, _MANUALPERSPECTIVEDESKEWPOINTS* InPoints, _BITMAPHANDLE** ppOutBitmap)
	{
		return LtImgCorExports.L_ManualPerspectiveDeskew((void*)pBitmap, (void*)InPoints, ppOutBitmap);
	}

	// Token: 0x06000260 RID: 608 RVA: 0x00004240 File Offset: 0x00003640
	internal unsafe static int L_WatershedBitmap(_BITMAPHANDLE* pBitmap, tagPOINT** ppPoints, int* pLengths, int nSize)
	{
		return LtImgCorExports.L_WatershedBitmap((void*)pBitmap, ppPoints, pLengths, nSize);
	}

	// Token: 0x06000261 RID: 609 RVA: 0x00004258 File Offset: 0x00003658
	internal unsafe static int L_AlignImages(_BITMAPHANDLE* pRefBitmap, _BITMAPHANDLE* pTempBitmap, _BITMAPHANDLE** ppOutBitmap, tagPOINT* RefPoints, tagPOINT* TempPoints, int PointsCount, uint nTransformationMethod)
	{
		return LtImgCorExports.L_AlignImages((void*)pRefBitmap, (void*)pTempBitmap, ppOutBitmap, (void*)RefPoints, (void*)TempPoints, PointsCount, nTransformationMethod);
	}

	// Token: 0x06000262 RID: 610 RVA: 0x00004274 File Offset: 0x00003674
	internal unsafe static int L_OtsuThreshold(_BITMAPHANDLE* pBitmap, int nClusters)
	{
		return LtImgCorExports.L_OtsuThreshold((void*)pBitmap, nClusters);
	}

	// Token: 0x06000263 RID: 611 RVA: 0x00004288 File Offset: 0x00003688
	internal unsafe static int L_LevelsetBitmapRgn(_BITMAPHANDLE* pBitmap, int LambdaIn, int LambdaOut)
	{
		return LtImgCorExports.L_LevelsetBitmapRgn((void*)pBitmap, LambdaIn, LambdaOut);
	}

	// Token: 0x06000264 RID: 612 RVA: 0x000042A0 File Offset: 0x000036A0
	internal unsafe static int L_LambdaConnectedness(_BITMAPHANDLE* pBitmap, int lambdaVal)
	{
		return LtImgCorExports.L_LambdaConnectedness((void*)pBitmap, lambdaVal);
	}

	// Token: 0x06000265 RID: 613 RVA: 0x000042B4 File Offset: 0x000036B4
	internal unsafe static int L_KMeansBitmapSegmentation(_BITMAPHANDLE* pBitmap, uint nCluster, uint** ppOutCenters, int* nOutCentersCount, uint* pInCenters, uint uFlags)
	{
		return LtImgCorExports.L_KMeansBitmapSegmentation((void*)pBitmap, nCluster, ppOutCenters, nOutCentersCount, (void*)pInCenters, uFlags);
	}

	// Token: 0x06000266 RID: 614 RVA: 0x000042D0 File Offset: 0x000036D0
	internal unsafe static void L_FreeKmeansOutput(uint* pOutCenters)
	{
		LtImgCorExports.L_FreeKmeansOutput((void*)pOutCenters);
	}

	// Token: 0x06000267 RID: 615 RVA: 0x000042E4 File Offset: 0x000036E4
	internal unsafe static int L_GWireInit(_BITMAPHANDLE* pBitmap, GWIREHANDLE__*** pHGWire, int nExternalEnergy)
	{
		return LtImgCorExports.L_GWireInit((void*)pBitmap, (void**)pHGWire, nExternalEnergy);
	}

	// Token: 0x06000268 RID: 616 RVA: 0x000042FC File Offset: 0x000036FC
	internal unsafe static int L_GWireSetSeedPoint(GWIREHANDLE__* hGWire, tagPOINT ptSeed)
	{
		return LtImgCorExports.L_GWireSetSeedPoint((void*)hGWire, ptSeed);
	}

	// Token: 0x06000269 RID: 617 RVA: 0x00004310 File Offset: 0x00003710
	internal unsafe static int L_GWireGetMinPath(GWIREHANDLE__* hGWire, tagPOINT ptTarget, tagPOINT** pOutPath, int* nOutLength)
	{
		return LtImgCorExports.L_GWireGetMinPath((void*)hGWire, ptTarget, pOutPath, nOutLength);
	}

	// Token: 0x0600026A RID: 618 RVA: 0x00004328 File Offset: 0x00003728
	internal unsafe static void L_DestroyGWireHandle(GWIREHANDLE__* hGwire)
	{
		LtImgCorExports.L_DestroyGWireHandle((void*)hGwire);
	}

	// Token: 0x0600026B RID: 619 RVA: 0x0000433C File Offset: 0x0000373C
	internal unsafe static void L_FreeGWirePath(tagPOINT* pGWirePath)
	{
		LtImgCorExports.L_FreeGWirePath(pGWirePath);
	}

	// Token: 0x0600026C RID: 620 RVA: 0x00004350 File Offset: 0x00003750
	internal unsafe static int L_GetAutoTrimRect(_BITMAPHANDLE* pBitmap, uint uThreshold, tagRECT* pRect, uint uFlags)
	{
		return LtImgCorExports.L_GetAutoTrimRect((void*)pBitmap, uThreshold, pRect, uFlags);
	}

	// Token: 0x0600026D RID: 621 RVA: 0x00004368 File Offset: 0x00003768
	internal unsafe static int L_AutoTrimBitmap(_BITMAPHANDLE* pBitmap, uint uThreshold, uint uFlags)
	{
		return LtImgCorExports.L_AutoTrimBitmap((void*)pBitmap, uThreshold, uFlags);
	}

	// Token: 0x0600026E RID: 622 RVA: 0x00004380 File Offset: 0x00003780
	internal unsafe static int L_DespeckleBitmap(_BITMAPHANDLE* pBitmap, uint uFlags)
	{
		return LtImgCorExports.L_DespeckleBitmap((void*)pBitmap, uFlags);
	}

	// Token: 0x0600026F RID: 623 RVA: 0x00004394 File Offset: 0x00003794
	internal unsafe static int L_MinFilterBitmap(_BITMAPHANDLE* pBitmap, uint uDim, uint uFlags)
	{
		return LtImgCorExports.L_MinFilterBitmap((void*)pBitmap, uDim, uFlags);
	}

	// Token: 0x06000270 RID: 624 RVA: 0x000043AC File Offset: 0x000037AC
	internal unsafe static int L_MaxFilterBitmap(_BITMAPHANDLE* pBitmap, uint uDim, uint uFlags)
	{
		return LtImgCorExports.L_MaxFilterBitmap((void*)pBitmap, uDim, uFlags);
	}

	// Token: 0x06000271 RID: 625 RVA: 0x000043C4 File Offset: 0x000037C4
	internal unsafe static int L_GetMinMaxBits(_BITMAPHANDLE* pBitmap, int* pLowBit, int* pHighBit, uint uFlags)
	{
		return LtImgCorExports.L_GetMinMaxBits((void*)pBitmap, pLowBit, pHighBit, uFlags);
	}

	// Token: 0x06000272 RID: 626 RVA: 0x000043DC File Offset: 0x000037DC
	internal unsafe static int L_GetMinMaxVal(_BITMAPHANDLE* pBitmap, int* pMinVal, int* pMaxVal, uint uFlags)
	{
		return LtImgCorExports.L_GetMinMaxVal((void*)pBitmap, pMinVal, pMaxVal, uFlags);
	}

	// Token: 0x06000273 RID: 627 RVA: 0x000043F4 File Offset: 0x000037F4
	internal unsafe static int L_MedianFilterBitmap(_BITMAPHANDLE* pBitmap, uint uDim, uint uFlags)
	{
		return LtImgCorExports.L_MedianFilterBitmap((void*)pBitmap, uDim, uFlags);
	}

	// Token: 0x06000274 RID: 628 RVA: 0x0000440C File Offset: 0x0000380C
	internal unsafe static int L_ConvertBitmapSignedToUnsigned(_BITMAPHANDLE* pBitmap, uint uShift, uint uFlags)
	{
		return LtImgCorExports.L_ConvertBitmapSignedToUnsigned((void*)pBitmap, uShift, uFlags);
	}

	// Token: 0x06000275 RID: 629 RVA: 0x00004424 File Offset: 0x00003824
	internal unsafe static int L_WindowLevelBitmap(_BITMAPHANDLE* pBitmap, int nLowBit, int nHighBit, tagRGBQUAD* pLUT, uint uLUTLength, int nOrderDst, uint uFlags)
	{
		return LtImgCorExports.L_WindowLevelBitmap((void*)pBitmap, nLowBit, nHighBit, pLUT, uLUTLength, nOrderDst, uFlags);
	}

	// Token: 0x06000276 RID: 630 RVA: 0x00004440 File Offset: 0x00003840
	internal unsafe static int L_WindowLevelBitmapExt(_BITMAPHANDLE* pBitmap, int nLowBit, int nHighBit, tagL_RGBQUAD16* pLUT, uint uLUTLength, int nOrderDst, uint uFlags)
	{
		return LtImgCorExports.L_WindowLevelBitmapExt((void*)pBitmap, nLowBit, nHighBit, pLUT, uLUTLength, nOrderDst, uFlags);
	}

	// Token: 0x06000277 RID: 631 RVA: 0x0000445C File Offset: 0x0000385C
	internal unsafe static int L_AutoBinarizeBitmap(_BITMAPHANDLE* pBitmap, uint uFactor, uint uFlags)
	{
		return LtImgCorExports.L_AutoBinarizeBitmap((void*)pBitmap, uFactor, uFlags);
	}

	// Token: 0x06000278 RID: 632 RVA: 0x00004474 File Offset: 0x00003874
	internal unsafe static int L_InvertedPageBitmap(_BITMAPHANDLE* pBitmap, int* bIsInverted, uint uFlags)
	{
		return LtImgCorExports.L_InvertedPageBitmap((void*)pBitmap, bIsInverted, uFlags);
	}

	// Token: 0x06000279 RID: 633 RVA: 0x0000448C File Offset: 0x0000388C
	internal unsafe static int L_SmoothBitmap(_BITMAPHANDLE* pBitmap, _SMOOTH* pSmooth, method pfnCallback, void* pUserData, uint uFlags)
	{
		return LtImgCorExports.L_SmoothBitmap((void*)pBitmap, (void*)pSmooth, pfnCallback, pUserData, uFlags);
	}

	// Token: 0x0600027A RID: 634 RVA: 0x000044A4 File Offset: 0x000038A4
	internal unsafe static int L_LineRemoveBitmap(_BITMAPHANDLE* pBitmap, _LINEREMOVE* pLineRemove, method pfnCallback, void* pUserData, uint uFlags)
	{
		return LtImgCorExports.L_LineRemoveBitmap((void*)pBitmap, (void*)pLineRemove, pfnCallback, pUserData, uFlags);
	}

	// Token: 0x0600027B RID: 635 RVA: 0x000044BC File Offset: 0x000038BC
	internal unsafe static int L_BorderRemoveBitmap(_BITMAPHANDLE* pBitmap, _BORDERREMOVE* pBorderRemove, method pfnCallback, void* pUserData, uint uFlags)
	{
		return LtImgCorExports.L_BorderRemoveBitmap((void*)pBitmap, (void*)pBorderRemove, pfnCallback, pUserData, uFlags);
	}

	// Token: 0x0600027C RID: 636 RVA: 0x000044D4 File Offset: 0x000038D4
	internal unsafe static int L_InvertedTextBitmap(_BITMAPHANDLE* pBitmap, _INVERTEDTEXT* pInvertedText, method pfnCallback, void* pUserData, uint uFlags)
	{
		return LtImgCorExports.L_InvertedTextBitmap((void*)pBitmap, (void*)pInvertedText, pfnCallback, pUserData, uFlags);
	}

	// Token: 0x0600027D RID: 637 RVA: 0x000044EC File Offset: 0x000038EC
	internal unsafe static int L_DotRemoveBitmap(_BITMAPHANDLE* pBitmap, _DOTREMOVE* pDotRemove, method pfnCallback, void* pUserData, uint uFlags)
	{
		return LtImgCorExports.L_DotRemoveBitmap((void*)pBitmap, (void*)pDotRemove, pfnCallback, pUserData, uFlags);
	}

	// Token: 0x0600027E RID: 638 RVA: 0x00004504 File Offset: 0x00003904
	internal unsafe static int L_HolePunchRemoveBitmap(_BITMAPHANDLE* pBitmap, _HOLEPUNCH* pHolePunch, method pfnCallback, void* pUserData, uint uFlags)
	{
		return LtImgCorExports.L_HolePunchRemoveBitmap((void*)pBitmap, (void*)pHolePunch, pfnCallback, pUserData, uFlags);
	}

	// Token: 0x0600027F RID: 639 RVA: 0x0000451C File Offset: 0x0000391C
	internal unsafe static int L_StapleRemoveBitmap(_BITMAPHANDLE* pBitmap, _STAPLE* pStaplePunch, method pfnCallback, void* pUserData, uint uFlags)
	{
		return LtImgCorExports.L_StapleRemoveBitmap((void*)pBitmap, (void*)pStaplePunch, pfnCallback, pUserData, uFlags);
	}

	// Token: 0x06000280 RID: 640 RVA: 0x00004534 File Offset: 0x00003934
	internal unsafe static int L_HalfToneBitmap(_BITMAPHANDLE* pBitmap, uint uType, int nAngle, uint uDim, HBITMAPLIST__* hList, uint uFlags)
	{
		return LtImgCorExports.L_HalfToneBitmap((void*)pBitmap, uType, nAngle, uDim, (void*)hList, uFlags);
	}

	// Token: 0x06000281 RID: 641 RVA: 0x00004550 File Offset: 0x00003950
	internal unsafe static int L_FrqFilterMaskBitmap(_BITMAPHANDLE* pMaskBitmap, _FTARRAY* pFTArray, int bOnOff, uint uFlags)
	{
		return LtImgCorExports.L_FrqFilterMaskBitmap((void*)pMaskBitmap, (void*)pFTArray, bOnOff, uFlags);
	}

	// Token: 0x06000282 RID: 642 RVA: 0x00004568 File Offset: 0x00003968
	internal unsafe static int L_AllocFTArray(_BITMAPHANDLE* pBitmap, _FTARRAY** ppFTArray, uint uStructSize, uint uFlags)
	{
		return LtImgCorExports.L_AllocFTArray((void*)pBitmap, (void**)ppFTArray, uStructSize, uFlags);
	}

	// Token: 0x06000283 RID: 643 RVA: 0x00004580 File Offset: 0x00003980
	internal unsafe static int L_FreeFTArray(_FTARRAY* pFTArray, uint uFlags)
	{
		return LtImgCorExports.L_FreeFTArray((void*)pFTArray, uFlags);
	}

	// Token: 0x06000284 RID: 644 RVA: 0x00004594 File Offset: 0x00003994
	internal unsafe static int L_CorrelationBitmap(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pCorBitmap, tagPOINT* pPoints, uint uMaxPoints, uint* puNumOfPoints, uint uXStep, uint uYStep, uint uThreshold, uint uFlags)
	{
		return LtImgCorExports.L_CorrelationBitmap((void*)pBitmap, (void*)pCorBitmap, pPoints, uMaxPoints, puNumOfPoints, uXStep, uYStep, uThreshold, uFlags);
	}

	// Token: 0x06000285 RID: 645 RVA: 0x000045B4 File Offset: 0x000039B4
	internal unsafe static int L_ShiftBitmapData(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uSrcLowBit, uint uSrcHighBit, uint uDstLowBit, uint uDstBitsPerPixel, uint uFlags)
	{
		return LtImgCorExports.L_ShiftBitmapData((void*)pDstBitmap, (void*)pSrcBitmap, uSrcLowBit, uSrcHighBit, uDstLowBit, uDstBitsPerPixel, uFlags);
	}

	// Token: 0x06000286 RID: 646 RVA: 0x000045D0 File Offset: 0x000039D0
	internal unsafe static int L_SelectBitmapData(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint crColor, uint uSrcLowBit, uint uSrcHighBit, uint uThreshold, int bCombine, uint uFlags)
	{
		return LtImgCorExports.L_SelectBitmapData((void*)pDstBitmap, (void*)pSrcBitmap, crColor, uSrcLowBit, uSrcHighBit, uThreshold, bCombine, uFlags);
	}

	// Token: 0x06000287 RID: 647 RVA: 0x000045F0 File Offset: 0x000039F0
	internal unsafe static int L_ColorizeGrayBitmap(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, _LTGRAYCOLOR* pGrayColors, uint uCount, uint uFlags)
	{
		return LtImgCorExports.L_ColorizeGrayBitmap((void*)pDstBitmap, (void*)pSrcBitmap, (void*)pGrayColors, uCount, uFlags);
	}

	// Token: 0x06000288 RID: 648 RVA: 0x00004608 File Offset: 0x00003A08
	internal unsafe static int L_IsRegMarkBitmap(_BITMAPHANDLE* pBitmap, uint uType, uint uMinScale, uint uMaxScale, uint uWidth, uint uHeight, uint uFlags)
	{
		return LtImgCorExports.L_IsRegMarkBitmap((void*)pBitmap, uType, uMinScale, uMaxScale, uWidth, uHeight, uFlags);
	}

	// Token: 0x06000289 RID: 649 RVA: 0x00004624 File Offset: 0x00003A24
	internal unsafe static int L_GetMarksCenterMassBitmap(_BITMAPHANDLE* pBitmap, tagPOINT* pMarkPoints, tagPOINT* pMarkCMPoints, uint uMarksCount, uint uFlags)
	{
		return LtImgCorExports.L_GetMarksCenterMassBitmap((void*)pBitmap, pMarkPoints, pMarkCMPoints, uMarksCount, uFlags);
	}

	// Token: 0x0600028A RID: 650 RVA: 0x0000463C File Offset: 0x00003A3C
	internal unsafe static int L_SearchRegMarksBitmap(_BITMAPHANDLE* pBitmap, _SEARCHMARKS* pSearchMarks, uint uMarkCount, uint uFlags)
	{
		return LtImgCorExports.L_SearchRegMarksBitmap((void*)pBitmap, (void*)pSearchMarks, uMarkCount, uFlags);
	}

	// Token: 0x0600028B RID: 651 RVA: 0x00004654 File Offset: 0x00003A54
	internal unsafe static int L_GetTransformationParameters(_BITMAPHANDLE* pBitmap, tagPOINT* pRefPoints, tagPOINT* pTrnsPoints, int* pnXTranslation, int* pnYTranslation, int* pnAngle, uint* puXScale, uint* puYScale, uint uFlags)
	{
		return LtImgCorExports.L_GetTransformationParameters((void*)pBitmap, pRefPoints, pTrnsPoints, pnXTranslation, pnYTranslation, pnAngle, puXScale, puYScale, uFlags);
	}

	// Token: 0x0600028C RID: 652 RVA: 0x00004674 File Offset: 0x00003A74
	internal unsafe static int L_CorrelationListBitmap(_BITMAPHANDLE* pBitmap, HBITMAPLIST__* hCorList, tagPOINT* pPoints, uint* puListIndex, uint uMaxPoints, uint* puNumOfPoints, uint uXStep, uint uYStep, uint uThreshold, uint uFlags)
	{
		return LtImgCorExports.L_CorrelationListBitmap((void*)pBitmap, (void*)hCorList, pPoints, puListIndex, uMaxPoints, puNumOfPoints, uXStep, uYStep, uThreshold, uFlags);
	}

	// Token: 0x0600028D RID: 653 RVA: 0x00004698 File Offset: 0x00003A98
	internal unsafe static int L_SetKaufmannRgnBitmap(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pKaufmannProcBitmap, int nRadius, int nMinInput, int nMaxInput, int nRgnThreshold, tagPOINT ptRgnStart, int bRemoveHoles, ulong* puPixelsCount, uint uCombineMode, uint uFlags)
	{
		return LtImgCorExports.L_SetKaufmannRgnBitmap((void*)pBitmap, (void*)pKaufmannProcBitmap, nRadius, nMinInput, nMaxInput, nRgnThreshold, ptRgnStart, bRemoveHoles, puPixelsCount, uCombineMode, uFlags);
	}

	// Token: 0x0600028E RID: 654 RVA: 0x000046BC File Offset: 0x00003ABC
	internal unsafe static int L_SliceBitmap(_BITMAPHANDLE* pBitmap, _SLICEBITMAPOPTIONS* pOptions, int* pnDeskewAngle, method pfnCallback, void* pUserData, uint uFlags)
	{
		return LtImgCorExports.L_SliceBitmap((void*)pBitmap, (void*)pOptions, pnDeskewAngle, pfnCallback, pUserData, uFlags);
	}

	// Token: 0x0600028F RID: 655 RVA: 0x000046D8 File Offset: 0x00003AD8
	internal unsafe static int L_ShiftMinimumToZero(_BITMAPHANDLE* pBitmap, uint* puShiftAmount, uint uFlags)
	{
		return LtImgCorExports.L_ShiftMinimumToZero((void*)pBitmap, puShiftAmount, uFlags);
	}

	// Token: 0x06000290 RID: 656 RVA: 0x000046F0 File Offset: 0x00003AF0
	internal unsafe static int L_ShiftZeroToNegative(_BITMAPHANDLE* pBitmap, int nShiftAmount, int nMinInput, int nMaxInput, int nMinOutput, int nMaxOutput, uint uFlags)
	{
		return LtImgCorExports.L_ShiftZeroToNegative((void*)pBitmap, nShiftAmount, nMinInput, nMaxInput, nMinOutput, nMaxOutput, uFlags);
	}

	// Token: 0x06000291 RID: 657 RVA: 0x0000470C File Offset: 0x00003B0C
	internal unsafe static int L_IntFreeZoneData(_LEADZONE* pZones)
	{
		return LtImgCorExports.L_IntFreeZoneData(pZones);
	}

	// Token: 0x06000292 RID: 658 RVA: 0x00004720 File Offset: 0x00003B20
	internal unsafe static int L_IntAutoZoneBitmap(_BITMAPHANDLE* pBitmap, _LEADZONE** phZones, uint* puCount, uint uFlags, method pCallback, void* pUserData, uint* puDitheringTupe, uint* puDotMatrixType, tagRECT** UndelineRects, int* UnderLineCount, _BITMAPHANDLE** pTableImage, tagRECT** CheckBoxesRects, int* CheckBoxesCount, int** ppUnderLinesType)
	{
		return LtImgCorExports.L_IntAutoZoneBitmap(pBitmap, phZones, puCount, uFlags, pCallback, pUserData, puDitheringTupe, puDotMatrixType, UndelineRects, UnderLineCount, pTableImage, CheckBoxesRects, CheckBoxesCount, ppUnderLinesType);
	}

	// Token: 0x06000293 RID: 659 RVA: 0x0000474C File Offset: 0x00003B4C
	internal unsafe static int L_FreeZoneData(_LEADZONE* pZones, int nCount)
	{
		return LtImgCorExports.L_FreeZoneData(pZones, nCount);
	}

	// Token: 0x06000294 RID: 660 RVA: 0x00004760 File Offset: 0x00003B60
	internal unsafe static int L_AutoZoneBitmap(_BITMAPHANDLE* pBitmap, _LEADZONE** phZones, uint* puCount, uint uFlags, method pCallback, void* pUserData)
	{
		return LtImgCorExports.L_AutoZoneBitmap(pBitmap, phZones, puCount, uFlags, pCallback, pUserData);
	}

	// Token: 0x06000295 RID: 661 RVA: 0x0000477C File Offset: 0x00003B7C
	internal unsafe static int L_DeskewBitmap(_BITMAPHANDLE* pBitmap, int* pnAngle, uint crBack, uint uFlags)
	{
		return LtImgCorExports.L_DeskewBitmap((void*)pBitmap, pnAngle, crBack, uFlags);
	}

	// Token: 0x06000296 RID: 662 RVA: 0x00004794 File Offset: 0x00003B94
	internal unsafe static int L_FFTBitmap(_BITMAPHANDLE* pBitmap, _FTARRAY* pFTArray, uint uFlags)
	{
		return LtImgCorExports.L_FFTBitmap((void*)pBitmap, (void*)pFTArray, uFlags);
	}

	// Token: 0x06000297 RID: 663 RVA: 0x000047AC File Offset: 0x00003BAC
	internal unsafe static int L_FTDisplayBitmap(_BITMAPHANDLE* pBitmap, _FTARRAY* pFTArray, uint uFlags)
	{
		return LtImgCorExports.L_FTDisplayBitmap((void*)pBitmap, (void*)pFTArray, uFlags);
	}

	// Token: 0x06000298 RID: 664 RVA: 0x000047C4 File Offset: 0x00003BC4
	internal unsafe static int L_DFTBitmap(_BITMAPHANDLE* pBitmap, _FTARRAY* pFTArray, tagRECT* prcRange, uint uFlags)
	{
		return LtImgCorExports.L_DFTBitmap((void*)pBitmap, (void*)pFTArray, prcRange, uFlags);
	}

	// Token: 0x06000299 RID: 665 RVA: 0x000047DC File Offset: 0x00003BDC
	internal unsafe static int L_FrqFilterBitmap(_FTARRAY* pFTArray, tagRECT* prcRange, uint uFlags)
	{
		return LtImgCorExports.L_FrqFilterBitmap((void*)pFTArray, prcRange, uFlags);
	}

	// Token: 0x0600029A RID: 666 RVA: 0x000047F4 File Offset: 0x00003BF4
	internal unsafe static int L_SubtractBackgroundBitmap(_BITMAPHANDLE* pBitmap, uint uRollingBall, uint uShrinkSize, uint uBrightnessFactor, uint uFlags)
	{
		return LtImgCorExports.L_SubtractBackgroundBitmap((void*)pBitmap, uRollingBall, uShrinkSize, uBrightnessFactor, uFlags);
	}

	// Token: 0x0600029B RID: 667 RVA: 0x0000480C File Offset: 0x00003C0C
	internal unsafe static int L_ApplyModalityLUT(_BITMAPHANDLE* pBitmap, ushort* pLUT, _DICOMLUTDESCRIPTOR* pLUTDescriptor, uint uFlags)
	{
		return LtImgCorExports.L_ApplyModalityLUT((void*)pBitmap, pLUT, (void*)pLUTDescriptor, uFlags);
	}

	// Token: 0x0600029C RID: 668 RVA: 0x00004824 File Offset: 0x00003C24
	internal unsafe static int L_ApplyLinearModalityLUT(_BITMAPHANDLE* pBitmap, double fIntercept, double fSlope, uint uFlags)
	{
		return LtImgCorExports.L_ApplyLinearModalityLUT((void*)pBitmap, fIntercept, fSlope, uFlags);
	}

	// Token: 0x0600029D RID: 669 RVA: 0x0000483C File Offset: 0x00003C3C
	internal unsafe static int L_ApplyVOILUT(_BITMAPHANDLE* pBitmap, ushort* pLUT, _DICOMLUTDESCRIPTOR* pLUTDescriptor, uint uFlags)
	{
		return LtImgCorExports.L_ApplyVOILUT((void*)pBitmap, pLUT, (void*)pLUTDescriptor, uFlags);
	}

	// Token: 0x0600029E RID: 670 RVA: 0x00004854 File Offset: 0x00003C54
	internal unsafe static int L_ApplyLinearVOILUT(_BITMAPHANDLE* pBitmap, double fCenter, double fWidth, uint uFlags)
	{
		return LtImgCorExports.L_ApplyLinearVOILUT((void*)pBitmap, fCenter, fWidth, uFlags);
	}

	// Token: 0x0600029F RID: 671 RVA: 0x0000486C File Offset: 0x00003C6C
	internal unsafe static int L_GetLinearVOILUT(_BITMAPHANDLE* pBitmap, double* pCenter, double* pWidth, uint uFlags)
	{
		return LtImgCorExports.L_GetLinearVOILUT((void*)pBitmap, pCenter, pWidth, uFlags);
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x00004884 File Offset: 0x00003C84
	internal unsafe static int L_CountLUTColors(tagRGBQUAD* pLUT, uint ulLLUTLen, uint* pNumberOfEntries, int* pFirstIndex, uint uFlags)
	{
		return LtImgCorExports.L_CountLUTColors(pLUT, ulLLUTLen, pNumberOfEntries, pFirstIndex, uFlags);
	}

	// Token: 0x060002A1 RID: 673 RVA: 0x0000489C File Offset: 0x00003C9C
	internal unsafe static int L_CountLUTColorsExt(tagL_RGBQUAD16* pLUT, uint ulLLUTLen, uint* pNumberOfEntries, int* pFirstIndex, uint uFlags)
	{
		return LtImgCorExports.L_CountLUTColorsExt((void*)pLUT, ulLLUTLen, pNumberOfEntries, pFirstIndex, uFlags);
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x000048B4 File Offset: 0x00003CB4
	internal unsafe static int L_MultiScaleEnhancementBitmap(_BITMAPHANDLE* pBitmap, uint uContrast, uint uEdgeLevels, uint uEdgeCoeff, uint uLatitudeLevels, uint uLatitudeCoeff, uint uFlags)
	{
		return LtImgCorExports.L_MultiScaleEnhancementBitmap((void*)pBitmap, uContrast, uEdgeLevels, uEdgeCoeff, uLatitudeLevels, uLatitudeCoeff, uFlags);
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x000048D0 File Offset: 0x00003CD0
	internal unsafe static int L_DigitalSubtractBitmap(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pMaskBitmap, uint uFlags)
	{
		return LtImgCorExports.L_DigitalSubtractBitmap((void*)pBitmap, (void*)pMaskBitmap, uFlags);
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x000048E8 File Offset: 0x00003CE8
	internal unsafe static int L_ApplyTransformationParameters(_BITMAPHANDLE* pBitmap, int nXTranslation, int nYTranslation, int nAngle, uint uXScale, uint uYScale, uint uFlags)
	{
		return LtImgCorExports.L_ApplyTransformationParameters((void*)pBitmap, nXTranslation, nYTranslation, nAngle, uXScale, uYScale, uFlags);
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x00004904 File Offset: 0x00003D04
	internal unsafe static int L_ConvertBitmapUnsignedToSigned(_BITMAPHANDLE* pBitmap, uint uFlag)
	{
		return LtImgCorExports.L_ConvertBitmapUnsignedToSigned((void*)pBitmap, uFlag);
	}

	// Token: 0x060002A6 RID: 678 RVA: 0x00004918 File Offset: 0x00003D18
	internal unsafe static int L_HalfTonePatternBitmap(_BITMAPHANDLE* pBitmap, uint uContrast, uint uRipple, uint uAngleContrast, uint uAngleRipple, int nAngleOffset, uint crForGround, uint crBackGround, uint uFlag)
	{
		return LtImgCorExports.L_HalfTonePatternBitmap((void*)pBitmap, uContrast, uRipple, uAngleContrast, uAngleRipple, nAngleOffset, crForGround, crBackGround, uFlag);
	}

	// Token: 0x060002A7 RID: 679 RVA: 0x00004938 File Offset: 0x00003D38
	internal unsafe static int L_OMR(_BITMAPHANDLE* pBitmap, _tagOMRZONE* pOmrZones, uint uOmrZonesCount, uint uFlags)
	{
		return LtImgCorExports.L_OMR((void*)pBitmap, (void*)pOmrZones, uOmrZonesCount, uFlags);
	}

	// Token: 0x060002A8 RID: 680 RVA: 0x00004950 File Offset: 0x00003D50
	internal unsafe static int L_GetBitmapBackgroundColor(_BITMAPHANDLE* pBitmap, tagRECT* pRect, uint uCount, tagRGBQUAD* pBackgroundColors, uint uFlags)
	{
		return LtImgCorExports.L_GetBitmapBackgroundColor((void*)pBitmap, (void*)pRect, uCount, (void*)pBackgroundColors, uFlags);
	}

	// Token: 0x060002A9 RID: 681 RVA: 0x00005CE4 File Offset: 0x000050E4
	internal unsafe static void L_CopyMemory<char,char>(sbyte* dest, sbyte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060002AA RID: 682 RVA: 0x00005CFC File Offset: 0x000050FC
	internal unsafe static sbyte* NewArray<char>(int line, char* fileName, sbyte* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)p, line, fileName);
		}
		return p;
	}

	// Token: 0x060002AB RID: 683 RVA: 0x00005D18 File Offset: 0x00005118
	internal unsafe static void DeleteArray<char>(int line, char* fileName, sbyte* p)
	{
		if (p != null)
		{
			LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)p, line, (char*)fileName);
		}
		<Module>.delete[]((void*)p);
	}

	// Token: 0x060002AC RID: 684 RVA: 0x00005D38 File Offset: 0x00005138
	internal unsafe static void L_SetMemory<struct\u0020_tagBarCodeData>(_tagBarCodeData* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002AD RID: 685 RVA: 0x0000F3A0 File Offset: 0x0000E7A0
	internal unsafe static void L_SetMemory<char>(sbyte* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002AE RID: 686 RVA: 0x0000F3B8 File Offset: 0x0000E7B8
	internal unsafe static void L_SetMemory<struct\u0020_tagBarCodeColor>(_tagBarCodeColor* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002AF RID: 687 RVA: 0x0000F3D0 File Offset: 0x0000E7D0
	internal unsafe static void L_SetMemory<struct\u0020_tagBarCode1D>(_tagBarCode1D* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002B0 RID: 688 RVA: 0x0000F3E8 File Offset: 0x0000E7E8
	internal unsafe static void L_SetMemory<struct\u0020_tagBarCodeWritePDF>(_tagBarCodeWritePDF* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x0000F400 File Offset: 0x0000E800
	internal unsafe static void L_SetMemory<struct\u0020_tagBARCODEWRITEDM>(_tagBARCODEWRITEDM* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x0000F418 File Offset: 0x0000E818
	internal unsafe static void L_SetMemory<struct\u0020_tagBARCODEWRITEQR>(_tagBARCODEWRITEQR* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002B3 RID: 691 RVA: 0x0000F430 File Offset: 0x0000E830
	internal unsafe static void L_SetMemory<struct\u0020_tagBARCODEWRITEAZTEC>(_tagBARCODEWRITEAZTEC* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002B4 RID: 692 RVA: 0x0000F448 File Offset: 0x0000E848
	internal unsafe static void L_SetMemory<struct\u0020_tagBARCODEWRITEMAXI>(_tagBARCODEWRITEMAXI* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002B5 RID: 693 RVA: 0x0000F460 File Offset: 0x0000E860
	internal unsafe static void L_SetMemory<struct\u0020_tagBARCODEWRITEMICROQR>(_tagBARCODEWRITEMICROQR* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x0000F478 File Offset: 0x0000E878
	internal unsafe static void L_SetMemory<struct\u0020_tagBarCodeReadPDF>(_tagBarCodeReadPDF* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002B7 RID: 695 RVA: 0x000192C8 File Offset: 0x000186C8
	internal unsafe static void L_SetMemory<unsigned\u0020char>(byte* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002B8 RID: 696 RVA: 0x000192E0 File Offset: 0x000186E0
	internal unsafe static void L_CopyMemory<unsigned\u0020char,char>(byte* dest, sbyte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x0001F4A0 File Offset: 0x0001E8A0
	internal unsafe static void L_SetMemory<struct\u0020tagAXIMAGE32>(tagAXIMAGE32* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002BA RID: 698 RVA: 0x0001F4B8 File Offset: 0x0001E8B8
	internal unsafe static void L_SetMemory<struct\u0020tagAXBAR32>(tagAXBAR32* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002BB RID: 699 RVA: 0x0001F4D0 File Offset: 0x0001E8D0
	internal unsafe static void L_CopyMemory<void,char>(void* dest, sbyte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy(dest, (void*)src, count);
	}

	// Token: 0x060002BC RID: 700 RVA: 0x0001F4E8 File Offset: 0x0001E8E8
	internal unsafe static void L_SetMemory<struct\u0020_BITMAPHANDLE>(_BITMAPHANDLE* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002BD RID: 701 RVA: 0x0001F500 File Offset: 0x0001E900
	internal unsafe static void L_SetMemory<struct\u0020tagRGBQUAD>(tagRGBQUAD* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x060002BE RID: 702 RVA: 0x0001F518 File Offset: 0x0001E918
	internal static int abs(int _X)
	{
		return Math.Abs(_X);
	}

	// Token: 0x060002BF RID: 703 RVA: 0x0001F6F0 File Offset: 0x0001EAF0
	internal unsafe static int LoadBarcodeReadDll(BarcodeDllType type)
	{
		int result = 1;
		<Module>.?A0x891e43c4.MyEnterCriticalSection();
		try
		{
			L_DllLoader<IBarcodeRead> l_DllLoader = BarcodeReadLoaders.barcodeReadLoaders[(int)type];
			if (l_DllLoader.IsLoaded() == 0)
			{
				char* ptr = *((long)type * 8L + ref <Module>.?A0x891e43c4.g_readDllsFileNames);
				$ArrayType$$$BY0GE@_W $ArrayType$$$BY0GE@_W;
				<Module>.?A0x891e43c4.BuildObjectName(1, ptr, (char*)(&$ArrayType$$$BY0GE@_W), 100UL);
				L_DllLoader<IBarcodeRead> l_DllLoader2 = l_DllLoader;
				char* ptr2 = ptr;
				if (l_DllLoader2.Load(ptr2, ptr2, (char*)(&$ArrayType$$$BY0GE@_W)) == 0)
				{
					result = -1382;
				}
				else if (type != (BarcodeDllType)4 && type != (BarcodeDllType)5 && type != (BarcodeDllType)6)
				{
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BC@IHHOKJAL@ltbarr_GetVersion?$AA@));
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0M@JDJGGDFK@ltbarr_Init?$AA@));
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0M@BHHGABCB@ltbarr_Read?$AA@));
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BC@PJPGDOGE@ltbarr_ReadBitmap?$AA@));
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0P@JNEJPPGI@ltbarr_ReadDib?$AA@));
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BA@CLCAEBBN@ltbarr_ReadFile?$AA@));
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BE@NMGGFBKP@ltbarr_ReadPassword?$AA@));
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BC@DKDMGJKE@ltbarr_FreeMemory?$AA@));
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BI@MANAIDCD@ltbarr_GetStartPosition?$AA@));
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BF@MKCDOEIA@ltbarr_GetNextSymbol?$AA@));
					$ArrayType$$$BY0GE@E $ArrayType$$$BY0GE@E;
					<Module>.LT_Namespace.L_SetMemory<unsigned\u0020char>((byte*)(&$ArrayType$$$BY0GE@E), 0, 100UL);
					<Module>.CallReadReadPassword(type, <Module>.?A0x891e43c4.GetPasswordString((byte*)(&$ArrayType$$$BY0GE@E)));
				}
				else
				{
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0M@BHHGABCB@ltbarr_Read?$AA@));
				}
			}
		}
		finally
		{
			<Module>.?A0x891e43c4.MyLeaveCriticalSection();
		}
		return result;
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x0001F824 File Offset: 0x0001EC24
	internal static void FreeBarcodeReadDll(BarcodeDllType type)
	{
		<Module>.?A0x891e43c4.MyEnterCriticalSection();
		try
		{
			L_DllLoader<IBarcodeRead> l_DllLoader = BarcodeReadLoaders.barcodeReadLoaders[(int)type];
			l_DllLoader.Unload();
		}
		finally
		{
			<Module>.?A0x891e43c4.MyLeaveCriticalSection();
		}
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x0001F86C File Offset: 0x0001EC6C
	internal unsafe static int LoadBarcodeWriteDll(BarcodeDllType type)
	{
		int result = 1;
		<Module>.?A0x891e43c4.MyEnterCriticalSection();
		try
		{
			L_DllLoader<IBarcodeWrite> l_DllLoader = BarcodeWriteLoaders.barcodeWriteLoaders[(int)type];
			if (l_DllLoader.IsLoaded() == 0)
			{
				char* ptr = *((long)type * 8L + ref <Module>.?A0x891e43c4.g_writeDllsFileNames);
				$ArrayType$$$BY0GE@_W $ArrayType$$$BY0GE@_W;
				<Module>.?A0x891e43c4.BuildObjectName(0, ptr, (char*)(&$ArrayType$$$BY0GE@_W), 100UL);
				L_DllLoader<IBarcodeWrite> l_DllLoader2 = l_DllLoader;
				char* ptr2 = ptr;
				if (l_DllLoader2.Load(ptr2, ptr2, (char*)(&$ArrayType$$$BY0GE@_W)) == 0)
				{
					result = -1382;
				}
				else if (type != (BarcodeDllType)4 && type != (BarcodeDllType)5 && type != (BarcodeDllType)6)
				{
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BC@JKFBBKBI@ltbarw_GetVersion?$AA@));
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0M@MBKOEMPN@ltbarw_Init?$AA@));
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0N@EHILKGGH@ltbarw_Write?$AA@));
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BD@PKEAHEFJ@ltbarw_WriteBitmap?$AA@));
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BA@MLBEKKMF@ltbarw_WriteDib?$AA@));
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0P@MFIAANA@ltbarw_GetSize?$AA@));
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0BF@CAIHLCCJ@ltbarw_WritePassword?$AA@));
					$ArrayType$$$BY0GE@E $ArrayType$$$BY0GE@E;
					<Module>.LT_Namespace.L_SetMemory<unsigned\u0020char>((byte*)(&$ArrayType$$$BY0GE@E), 0, 100UL);
					<Module>.CallWriteWritePassword(type, <Module>.?A0x891e43c4.GetPasswordString((byte*)(&$ArrayType$$$BY0GE@E)));
				}
				else
				{
					l_DllLoader.AddFunction((sbyte*)(&<Module>.??_C@_0N@EHILKGGH@ltbarw_Write?$AA@));
				}
			}
		}
		finally
		{
			<Module>.?A0x891e43c4.MyLeaveCriticalSection();
		}
		return result;
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x0001F974 File Offset: 0x0001ED74
	internal static void FreeBarcodeWriteDll(BarcodeDllType type)
	{
		<Module>.?A0x891e43c4.MyEnterCriticalSection();
		try
		{
			L_DllLoader<IBarcodeWrite> l_DllLoader = BarcodeWriteLoaders.barcodeWriteLoaders[(int)type];
			l_DllLoader.Unload();
		}
		finally
		{
			<Module>.?A0x891e43c4.MyLeaveCriticalSection();
		}
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x0001F9BC File Offset: 0x0001EDBC
	internal static void FreeAllLoadedDlls()
	{
		<Module>.?A0x891e43c4.MyEnterCriticalSection();
		try
		{
			for (int i = 0; i < 7; i++)
			{
				L_DllLoader<IBarcodeRead> l_DllLoader = BarcodeReadLoaders.barcodeReadLoaders[i];
				L_DllLoader<IBarcodeWrite> l_DllLoader2 = BarcodeWriteLoaders.barcodeWriteLoaders[i];
				if (l_DllLoader.IsLoaded() != 0)
				{
					l_DllLoader.Unload();
				}
				if (l_DllLoader2.IsLoaded() != 0)
				{
					l_DllLoader2.Unload();
				}
			}
		}
		finally
		{
			<Module>.?A0x891e43c4.MyLeaveCriticalSection();
		}
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x0001FA30 File Offset: 0x0001EE30
	internal unsafe static int CallReadInit(BarcodeDllType type, void* pBar, int nSize, int* pLTParam)
	{
		L_DllLoader<IBarcodeRead> l_DllLoader = BarcodeReadLoaders.barcodeReadLoaders[(int)type];
		if (l_DllLoader.IsLoaded() != 0 && l_DllLoader.IsFunctionOk((sbyte*)(&<Module>.??_C@_0M@JDJGGDFK@ltbarr_Init?$AA@)) != 0)
		{
			return l_DllLoader.TheObject.ltbarr_Init(pBar, nSize, pLTParam);
		}
		return *((long)type * 4L + ref <Module>.?A0x891e43c4.g_readDllFunctionsErrorCode);
	}

	// Token: 0x060002C5 RID: 709 RVA: 0x0001FA78 File Offset: 0x0001EE78
	internal unsafe static int CallReadReadDib(BarcodeDllType type, void* pImage, void* pBar, tagBITMAPINFO* pbmi, int* pLTParam)
	{
		L_DllLoader<IBarcodeRead> l_DllLoader = BarcodeReadLoaders.barcodeReadLoaders[(int)type];
		if (l_DllLoader.IsLoaded() != 0 && l_DllLoader.IsFunctionOk((sbyte*)(&<Module>.??_C@_0P@JNEJPPGI@ltbarr_ReadDib?$AA@)) != 0)
		{
			return l_DllLoader.TheObject.ltbarr_ReadDib(pImage, pBar, pbmi, pLTParam);
		}
		return *((long)type * 4L + ref <Module>.?A0x891e43c4.g_readDllFunctionsErrorCode);
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x0001FAC0 File Offset: 0x0001EEC0
	internal unsafe static int CallBarcodeRead(BarcodeDllType type, void* pImage, ReadStructure* pBar, int* pLTParam)
	{
		L_DllLoader<IBarcodeRead> l_DllLoader = BarcodeReadLoaders.barcodeReadLoaders[(int)type];
		if (l_DllLoader.IsLoaded() != 0 && l_DllLoader.IsFunctionOk((sbyte*)(&<Module>.??_C@_0M@BHHGABCB@ltbarr_Read?$AA@)) != 0)
		{
			return l_DllLoader.TheObject.ltbarr_Read(pImage, (void*)pBar, pLTParam);
		}
		return *((long)type * 4L + ref <Module>.?A0x891e43c4.g_readDllFunctionsErrorCode);
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x0001FB08 File Offset: 0x0001EF08
	internal unsafe static int CallBarcodeWrite(BarcodeDllType type, void* pImage, void* @params)
	{
		L_DllLoader<IBarcodeWrite> l_DllLoader = BarcodeWriteLoaders.barcodeWriteLoaders[(int)type];
		if (l_DllLoader.IsLoaded() != 0 && l_DllLoader.IsFunctionOk((sbyte*)(&<Module>.??_C@_0N@EHILKGGH@ltbarw_Write?$AA@)) != 0)
		{
			return l_DllLoader.TheObject.ltbarw_Write(pImage, @params, null);
		}
		return *((long)type * 4L + ref <Module>.?A0x891e43c4.g_writeDllFunctionsErrorCode);
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x0001FB50 File Offset: 0x0001EF50
	internal unsafe static int CallReadReadPassword(BarcodeDllType type, sbyte* pPassword)
	{
		L_DllLoader<IBarcodeRead> l_DllLoader = BarcodeReadLoaders.barcodeReadLoaders[(int)type];
		if (l_DllLoader.IsLoaded() != 0 && l_DllLoader.IsFunctionOk((sbyte*)(&<Module>.??_C@_0BE@NMGGFBKP@ltbarr_ReadPassword?$AA@)) != 0)
		{
			l_DllLoader.TheObject.ltbarr_ReadPassword(pPassword);
			return 1;
		}
		return *((long)type * 4L + ref <Module>.?A0x891e43c4.g_readDllFunctionsErrorCode);
	}

	// Token: 0x060002C9 RID: 713 RVA: 0x0001FB94 File Offset: 0x0001EF94
	internal unsafe static int CallWriteInit(BarcodeDllType type, void* pBar, int nSize, int* pLTParam)
	{
		L_DllLoader<IBarcodeWrite> l_DllLoader = BarcodeWriteLoaders.barcodeWriteLoaders[(int)type];
		if (l_DllLoader.IsLoaded() != 0 && l_DllLoader.IsFunctionOk((sbyte*)(&<Module>.??_C@_0M@MBKOEMPN@ltbarw_Init?$AA@)) != 0)
		{
			return l_DllLoader.TheObject.ltbarw_Init(pBar, nSize, pLTParam);
		}
		return *((long)type * 4L + ref <Module>.?A0x891e43c4.g_writeDllFunctionsErrorCode);
	}

	// Token: 0x060002CA RID: 714 RVA: 0x0001FBDC File Offset: 0x0001EFDC
	internal unsafe static int CallWriteDib(BarcodeDllType type, void* pImage, void* pBar, tagBITMAPINFO* pbmi, int* pLTParam)
	{
		L_DllLoader<IBarcodeWrite> l_DllLoader = BarcodeWriteLoaders.barcodeWriteLoaders[(int)type];
		if (l_DllLoader.IsLoaded() != 0 && l_DllLoader.IsFunctionOk((sbyte*)(&<Module>.??_C@_0BA@MLBEKKMF@ltbarw_WriteDib?$AA@)) != 0)
		{
			return l_DllLoader.TheObject.ltbarw_WriteDib(pImage, pBar, pbmi, pLTParam);
		}
		return *((long)type * 4L + ref <Module>.?A0x891e43c4.g_writeDllFunctionsErrorCode);
	}

	// Token: 0x060002CB RID: 715 RVA: 0x0001FC24 File Offset: 0x0001F024
	internal unsafe static int CallWriteGetSize(BarcodeDllType type, void* pImage, void* pBar, int* pLTParam)
	{
		L_DllLoader<IBarcodeWrite> l_DllLoader = BarcodeWriteLoaders.barcodeWriteLoaders[(int)type];
		if (l_DllLoader.IsLoaded() != 0 && l_DllLoader.IsFunctionOk((sbyte*)(&<Module>.??_C@_0P@MFIAANA@ltbarw_GetSize?$AA@)) != 0)
		{
			return l_DllLoader.TheObject.ltbarw_GetSize(pImage, pBar, pLTParam);
		}
		return *((long)type * 4L + ref <Module>.?A0x891e43c4.g_writeDllFunctionsErrorCode);
	}

	// Token: 0x060002CC RID: 716 RVA: 0x0001FC6C File Offset: 0x0001F06C
	internal unsafe static int CallWriteWritePassword(BarcodeDllType type, sbyte* pPassword)
	{
		L_DllLoader<IBarcodeWrite> l_DllLoader = BarcodeWriteLoaders.barcodeWriteLoaders[(int)type];
		if (l_DllLoader.IsLoaded() != 0 && l_DllLoader.IsFunctionOk((sbyte*)(&<Module>.??_C@_0BF@CAIHLCCJ@ltbarw_WritePassword?$AA@)) != 0)
		{
			l_DllLoader.TheObject.ltbarw_WritePassword(pPassword);
			return 1;
		}
		return *((long)type * 4L + ref <Module>.?A0x891e43c4.g_writeDllFunctionsErrorCode);
	}

	// Token: 0x060002CD RID: 717 RVA: 0x000204E0 File Offset: 0x0001F8E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* _getFiberPtrId();

	// Token: 0x060002CE RID: 718 RVA: 0x00020340 File Offset: 0x0001F740
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _amsg_exit(int);

	// Token: 0x060002CF RID: 719 RVA: 0x00020354 File Offset: 0x0001F754
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void __security_init_cookie();

	// Token: 0x060002D0 RID: 720 RVA: 0x000213DC File Offset: 0x000207DC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void Sleep(uint);

	// Token: 0x060002D1 RID: 721 RVA: 0x000214BE File Offset: 0x000208BE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowModuleLoadException(string, Exception);

	// Token: 0x060002D2 RID: 722 RVA: 0x000214AC File Offset: 0x000208AC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowModuleLoadException(string);

	// Token: 0x060002D3 RID: 723 RVA: 0x000214B8 File Offset: 0x000208B8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.DoDllLanguageSupportValidation();

	// Token: 0x060002D4 RID: 724 RVA: 0x000214A6 File Offset: 0x000208A6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowNestedModuleLoadException(Exception, Exception);

	// Token: 0x060002D5 RID: 725 RVA: 0x000214B2 File Offset: 0x000208B2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.RegisterModuleUninitializer(EventHandler);

	// Token: 0x060002D6 RID: 726 RVA: 0x000214A0 File Offset: 0x000208A0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void <CrtImplementationDetails>.DoCallBackInDefaultDomain(method, void*);

	// Token: 0x060002D7 RID: 727 RVA: 0x00021466 File Offset: 0x00020866
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _cexit();

	// Token: 0x060002D8 RID: 728 RVA: 0x00020254 File Offset: 0x0001F654
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _encode_pointer(void*);

	// Token: 0x060002D9 RID: 729 RVA: 0x0002033A File Offset: 0x0001F73A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _decode_pointer(void*);

	// Token: 0x060002DA RID: 730 RVA: 0x00020334 File Offset: 0x0001F734
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _encoded_null();

	// Token: 0x060002DB RID: 731 RVA: 0x0002146C File Offset: 0x0002086C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int __FrameUnwindFilter(_EXCEPTION_POINTERS*);

	// Token: 0x060002DC RID: 732 RVA: 0x00021424 File Offset: 0x00020824
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void delete[](void*);

	// Token: 0x060002DD RID: 733 RVA: 0x0002141E File Offset: 0x0002081E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern sbyte* strtok_s(sbyte*, sbyte*, sbyte**);

	// Token: 0x060002DE RID: 734 RVA: 0x00021418 File Offset: 0x00020818
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* new[](ulong, nothrow_t*);

	// Token: 0x060002DF RID: 735 RVA: 0x00021442 File Offset: 0x00020842
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void __CxxUnregisterExceptionObject(void*, int);

	// Token: 0x060002E0 RID: 736 RVA: 0x0002143C File Offset: 0x0002083C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int __CxxQueryExceptionSize();

	// Token: 0x060002E1 RID: 737 RVA: 0x00021436 File Offset: 0x00020836
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int __CxxDetectRethrow(void*);

	// Token: 0x060002E2 RID: 738 RVA: 0x00021430 File Offset: 0x00020830
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int __CxxRegisterExceptionObject(void*, void*);

	// Token: 0x060002E3 RID: 739 RVA: 0x0002142A File Offset: 0x0002082A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int __CxxExceptionFilter(void*, void*, int, void*);

	// Token: 0x060002E4 RID: 740 RVA: 0x00014DD0 File Offset: 0x000141D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int IntBarCodeRead(_BITMAPHANDLE*, tagRECT*, uint, int, uint, int, _tagBarCode1D*, _tagBarCodeReadPDF*, _tagBarCodeColor*, _tagBarCodeData**, uint, int, _tagBARCODEDOUBLEPASSDATA*);

	// Token: 0x060002E5 RID: 741 RVA: 0x00015900 File Offset: 0x00014D00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_BarCodeRead(_BITMAPHANDLE*, tagRECT*, uint, int, uint, int, _tagBarCode1D*, _tagBarCodeReadPDF*, _tagBarCodeColor*, _tagBarCodeData**, uint);

	// Token: 0x060002E6 RID: 742 RVA: 0x00018300 File Offset: 0x00017700
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_BarCodeWrite(_BITMAPHANDLE*, _tagBarCodeData*, _tagBarCodeColor*, uint, _tagBarCode1D*, _tagBarCodeWritePDF*, _tagBARCODEWRITEDM*, _tagBARCODEWRITEQR*, _tagBARCODEWRITEAZTEC*, _tagBARCODEWRITEMAXI*, _tagBARCODEWRITEMICROQR*, tagRECT*);

	// Token: 0x060002E7 RID: 743 RVA: 0x00018E00 File Offset: 0x00018200
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void L_BarCodeFree(_tagBarCodeData**);

	// Token: 0x060002E8 RID: 744 RVA: 0x00018F10 File Offset: 0x00018310
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_BarCodeIsDuplicated(_tagBarCodeData*);

	// Token: 0x060002E9 RID: 745 RVA: 0x00018F80 File Offset: 0x00018380
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_BarCodeGetFirstDuplicated(_tagBarCodeData*, int);

	// Token: 0x060002EA RID: 746 RVA: 0x00019160 File Offset: 0x00018560
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int L_BarCodeGetNextDuplicated(_tagBarCodeData*, int);

	// Token: 0x060002EB RID: 747 RVA: 0x000191E0 File Offset: 0x000185E0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern int L_BarCodeInit(int);

	// Token: 0x060002EC RID: 748 RVA: 0x000192C0 File Offset: 0x000186C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void L_BarCodeExit();

	// Token: 0x060002ED RID: 749 RVA: 0x0002140C File Offset: 0x0002080C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int MulDiv(int, int, int);

	// Token: 0x060002EE RID: 750 RVA: 0x00021448 File Offset: 0x00020848
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int strcpy_s(sbyte*, ulong, sbyte*);

	// Token: 0x060002EF RID: 751 RVA: 0x00021406 File Offset: 0x00020806
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int GlobalUnlock(void*);

	// Token: 0x060002F0 RID: 752 RVA: 0x00021400 File Offset: 0x00020800
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* GlobalLock(void*);

	// Token: 0x060002F1 RID: 753 RVA: 0x00021412 File Offset: 0x00020812
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int WideCharToMultiByte(uint, uint, char*, int, sbyte*, int, sbyte*, int*);

	// Token: 0x060002F2 RID: 754 RVA: 0x00021454 File Offset: 0x00020854
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int sprintf_s(sbyte*, ulong, sbyte*, __arglist);

	// Token: 0x060002F3 RID: 755 RVA: 0x0002144E File Offset: 0x0002084E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int labs(int);

	// Token: 0x060002F4 RID: 756 RVA: 0x0001F5D0 File Offset: 0x0001E9D0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void MyEnterCriticalSection();

	// Token: 0x060002F5 RID: 757 RVA: 0x0001F620 File Offset: 0x0001EA20
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void MyLeaveCriticalSection();

	// Token: 0x060002F6 RID: 758 RVA: 0x0001F630 File Offset: 0x0001EA30
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern sbyte* GetPasswordString(byte*);

	// Token: 0x060002F7 RID: 759 RVA: 0x0001F680 File Offset: 0x0001EA80
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void BuildObjectName(int, char*, char*, ulong);

	// Token: 0x060002F8 RID: 760 RVA: 0x00021460 File Offset: 0x00020860
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int wcscat_s(char*, ulong, char*);

	// Token: 0x060002F9 RID: 761 RVA: 0x0002145A File Offset: 0x0002085A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int wcsncpy_s(char*, ulong, char*, ulong);

	// Token: 0x04000001 RID: 1 RVA: 0x00025270 File Offset: 0x00023E70
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_z;

	// Token: 0x04000002 RID: 2 RVA: 0x00025278 File Offset: 0x00023E78
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_a;

	// Token: 0x04000003 RID: 3
	[FixedAddressValueType]
	internal static Progress.State ?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000004 RID: 4 RVA: 0x00025238 File Offset: 0x00023E38
	internal static method ?InitializedVtables$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000005 RID: 5
	[FixedAddressValueType]
	internal static bool ?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA;

	// Token: 0x04000006 RID: 6 RVA: 0x00025230 File Offset: 0x00023E30
	internal static method ?IsDefaultDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000007 RID: 7 RVA: 0x00025218 File Offset: 0x00023E18
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_a;

	// Token: 0x04000008 RID: 8
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000009 RID: 9 RVA: 0x00025250 File Offset: 0x00023E50
	internal static method ?InitializedPerAppDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x0400000A RID: 10 RVA: 0x00025258 File Offset: 0x00023E58
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_z;

	// Token: 0x0400000B RID: 11
	[FixedAddressValueType]
	internal static Progress.State ?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x0400000C RID: 12 RVA: 0x00025240 File Offset: 0x00023E40
	internal static method ?InitializedNative$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x0400000D RID: 13 RVA: 0x00025280 File Offset: 0x00023E80
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_z;

	// Token: 0x0400000E RID: 14
	[FixedAddressValueType]
	internal static int ?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x0400000F RID: 15 RVA: 0x00025228 File Offset: 0x00023E28
	internal static method ?Uninitialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000010 RID: 16
	[FixedAddressValueType]
	internal static int ?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x04000011 RID: 17 RVA: 0x00025220 File Offset: 0x00023E20
	internal static method ?Initialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000012 RID: 18 RVA: 0x00076EFB File Offset: 0x00075AFB
	internal static bool ?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000013 RID: 19
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000014 RID: 20 RVA: 0x00076EF8 File Offset: 0x00075AF8
	internal static bool ?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000015 RID: 21 RVA: 0x00076EF9 File Offset: 0x00075AF9
	internal static bool ?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000016 RID: 22 RVA: 0x00076EF4 File Offset: 0x00075AF4
	internal static int ?Count@AllDomains@<CrtImplementationDetails>@@2HA;

	// Token: 0x04000017 RID: 23 RVA: 0x000252BC File Offset: 0x00023EBC
	internal static uint ?ProcessAttach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x04000018 RID: 24 RVA: 0x000252C0 File Offset: 0x00023EC0
	internal static uint ?ThreadAttach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x04000019 RID: 25 RVA: 0x00074024 File Offset: 0x00072C24
	internal static TriBool.State ?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x0400001A RID: 26 RVA: 0x000252B8 File Offset: 0x00023EB8
	internal static uint ?ProcessDetach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001B RID: 27 RVA: 0x000252C4 File Offset: 0x00023EC4
	internal static uint ?ThreadDetach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001C RID: 28 RVA: 0x000252C8 File Offset: 0x00023EC8
	internal static uint ?ProcessVerifier@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001D RID: 29 RVA: 0x00074020 File Offset: 0x00072C20
	internal static TriBool.State ?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x0400001E RID: 30 RVA: 0x00076EFA File Offset: 0x00075AFA
	internal static bool ?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x0400001F RID: 31 RVA: 0x00025260 File Offset: 0x00023E60
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_a;

	// Token: 0x04000020 RID: 32 RVA: 0x00025248 File Offset: 0x00023E48
	internal static method ?InitializedPerProcess$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000021 RID: 33 RVA: 0x00074030 File Offset: 0x00072C30
	public static method __m2mep@?IsInDllMain@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000022 RID: 34 RVA: 0x00074040 File Offset: 0x00072C40
	public static method __m2mep@?IsInProcessAttach@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000023 RID: 35 RVA: 0x00074050 File Offset: 0x00072C50
	public static method __m2mep@?IsInProcessDetach@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000024 RID: 36 RVA: 0x00074060 File Offset: 0x00072C60
	public static method __m2mep@?IsInVcclrit@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000025 RID: 37 RVA: 0x00074070 File Offset: 0x00072C70
	public static method __m2mep@?IsSafeForManagedCode@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000026 RID: 38 RVA: 0x00074080 File Offset: 0x00072C80
	public static method __m2mep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000027 RID: 39 RVA: 0x00074090 File Offset: 0x00072C90
	public static method __m2mep@?HasPerProcess@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000028 RID: 40 RVA: 0x000740A0 File Offset: 0x00072CA0
	public static method __m2mep@?HasNative@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000029 RID: 41 RVA: 0x000740B0 File Offset: 0x00072CB0
	public static method __m2mep@?NeedsInitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x0400002A RID: 42 RVA: 0x000740C0 File Offset: 0x00072CC0
	public static method __m2mep@?NeedsUninitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x0400002B RID: 43 RVA: 0x000740D0 File Offset: 0x00072CD0
	public static method __m2mep@?Initialize@DefaultDomain@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x0400002C RID: 44 RVA: 0x00074170 File Offset: 0x00072D70
	public static method __m2mep@?InitializeVtables@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002D RID: 45 RVA: 0x00074180 File Offset: 0x00072D80
	public static method __m2mep@?InitializeDefaultAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002E RID: 46 RVA: 0x00074190 File Offset: 0x00072D90
	public static method __m2mep@?InitializeNative@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002F RID: 47 RVA: 0x000741A0 File Offset: 0x00072DA0
	public static method __m2mep@?InitializePerProcess@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000030 RID: 48 RVA: 0x000741B0 File Offset: 0x00072DB0
	public static method __m2mep@?InitializePerAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000031 RID: 49 RVA: 0x000741C0 File Offset: 0x00072DC0
	public static method __m2mep@?InitializeUninitializer@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000032 RID: 50 RVA: 0x000741D0 File Offset: 0x00072DD0
	public static method __m2mep@?_Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000033 RID: 51 RVA: 0x000740E0 File Offset: 0x00072CE0
	public static method __m2mep@?UninitializeAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000034 RID: 52 RVA: 0x000740F0 File Offset: 0x00072CF0
	public static method __m2mep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000035 RID: 53 RVA: 0x00074100 File Offset: 0x00072D00
	public static method __m2mep@?UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000036 RID: 54 RVA: 0x00074110 File Offset: 0x00072D10
	public static method __m2mep@?DomainUnload@LanguageSupport@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@PE$AAVEventArgs@4@@Z;

	// Token: 0x04000037 RID: 55 RVA: 0x00074120 File Offset: 0x00072D20
	public static method __m2mep@?Cleanup@LanguageSupport@<CrtImplementationDetails>@@$$FAEAMXPE$AAVException@System@@@Z;

	// Token: 0x04000038 RID: 56 RVA: 0x000741E0 File Offset: 0x00072DE0
	public static method __m2mep@?Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FQEAAXXZ;

	// Token: 0x04000039 RID: 57 RVA: 0x00074210 File Offset: 0x00072E10
	public static method cctor@@$$FYMXXZ;

	// Token: 0x0400003A RID: 58 RVA: 0x000741F0 File Offset: 0x00072DF0
	public static method __m2mep@??0LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ;

	// Token: 0x0400003B RID: 59 RVA: 0x00074200 File Offset: 0x00072E00
	public static method __m2mep@??1LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ;

	// Token: 0x0400003C RID: 60 RVA: 0x00074130 File Offset: 0x00072D30
	public static method __m2mep@??0?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ;

	// Token: 0x0400003D RID: 61 RVA: 0x00074140 File Offset: 0x00072D40
	public static method __m2mep@??1?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ;

	// Token: 0x0400003E RID: 62 RVA: 0x00074150 File Offset: 0x00072D50
	public static method __m2mep@??4?$gcroot@PE$AAVString@System@@@@$$FQEAMAEAU0@PE$AAVString@System@@@Z;

	// Token: 0x0400003F RID: 63 RVA: 0x00074160 File Offset: 0x00072D60
	public static method __m2mep@??B?$gcroot@PE$AAVString@System@@@@$$FQEBMPE$AAVString@System@@XZ;

	// Token: 0x04000040 RID: 64 RVA: 0x000252D0 File Offset: 0x00023ED0
	public unsafe static int** __unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000041 RID: 65 RVA: 0x000252D8 File Offset: 0x00023ED8
	public unsafe static int** __unep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000042 RID: 66
	[FixedAddressValueType]
	internal static ulong __exit_list_size_app_domain;

	// Token: 0x04000043 RID: 67
	[FixedAddressValueType]
	internal unsafe static method* __onexitbegin_app_domain;

	// Token: 0x04000044 RID: 68 RVA: 0x000770E0 File Offset: 0x00075CE0
	internal static ulong __exit_list_size;

	// Token: 0x04000045 RID: 69
	[FixedAddressValueType]
	internal unsafe static method* __onexitend_app_domain;

	// Token: 0x04000046 RID: 70 RVA: 0x000770D0 File Offset: 0x00075CD0
	internal unsafe static method* __onexitbegin_m;

	// Token: 0x04000047 RID: 71 RVA: 0x000770D8 File Offset: 0x00075CD8
	internal unsafe static method* __onexitend_m;

	// Token: 0x04000048 RID: 72
	[FixedAddressValueType]
	internal static int ?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA;

	// Token: 0x04000049 RID: 73
	[FixedAddressValueType]
	internal unsafe static void* ?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA;

	// Token: 0x0400004A RID: 74 RVA: 0x00074258 File Offset: 0x00072E58
	public static method __m2mep@?_handle@AtExitLock@<CrtImplementationDetails>@@$$FCMPE$AAVGCHandle@InteropServices@Runtime@System@@XZ;

	// Token: 0x0400004B RID: 75 RVA: 0x00074358 File Offset: 0x00072F58
	public static method __m2mep@?_lock_Construct@AtExitLock@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@@Z;

	// Token: 0x0400004C RID: 76 RVA: 0x00074268 File Offset: 0x00072E68
	public static method __m2mep@?_lock_Set@AtExitLock@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@@Z;

	// Token: 0x0400004D RID: 77 RVA: 0x00074278 File Offset: 0x00072E78
	public static method __m2mep@?_lock_Get@AtExitLock@<CrtImplementationDetails>@@$$FCMPE$AAVObject@System@@XZ;

	// Token: 0x0400004E RID: 78 RVA: 0x00074288 File Offset: 0x00072E88
	public static method __m2mep@?_lock_Destruct@AtExitLock@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x0400004F RID: 79 RVA: 0x00074298 File Offset: 0x00072E98
	public static method __m2mep@?IsInitialized@AtExitLock@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000050 RID: 80 RVA: 0x00074368 File Offset: 0x00072F68
	public static method __m2mep@?AddRef@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000051 RID: 81 RVA: 0x000742A8 File Offset: 0x00072EA8
	public static method __m2mep@?RemoveRef@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000052 RID: 82 RVA: 0x000742B8 File Offset: 0x00072EB8
	public static method __m2mep@?Enter@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000053 RID: 83 RVA: 0x000742C8 File Offset: 0x00072EC8
	public static method __m2mep@?Exit@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000054 RID: 84 RVA: 0x000742D8 File Offset: 0x00072ED8
	public static method __m2mep@?__global_lock@?A0x27fb6efc@@$$FYA_NXZ;

	// Token: 0x04000055 RID: 85 RVA: 0x000742E8 File Offset: 0x00072EE8
	public static method __m2mep@?__global_unlock@?A0x27fb6efc@@$$FYA_NXZ;

	// Token: 0x04000056 RID: 86 RVA: 0x00074378 File Offset: 0x00072F78
	public static method __m2mep@?__alloc_global_lock@?A0x27fb6efc@@$$FYA_NXZ;

	// Token: 0x04000057 RID: 87 RVA: 0x000742F8 File Offset: 0x00072EF8
	public static method __m2mep@?__dealloc_global_lock@?A0x27fb6efc@@$$FYAXXZ;

	// Token: 0x04000058 RID: 88 RVA: 0x00074308 File Offset: 0x00072F08
	public static method __m2mep@?_atexit_helper@@$$J0YMHP6MXXZPEA_KPEAPEAP6MXXZ2@Z;

	// Token: 0x04000059 RID: 89 RVA: 0x00074318 File Offset: 0x00072F18
	public static method __m2mep@?_exit_callback@@$$J0YMXXZ;

	// Token: 0x0400005A RID: 90 RVA: 0x00074388 File Offset: 0x00072F88
	public static method __m2mep@?_initatexit_m@@$$J0YMHXZ;

	// Token: 0x0400005B RID: 91 RVA: 0x00074398 File Offset: 0x00072F98
	public static method __m2mep@?_onexit_m@@$$J0YMP6MHXZP6MHXZ@Z;

	// Token: 0x0400005C RID: 92 RVA: 0x00074328 File Offset: 0x00072F28
	public static method __m2mep@?_atexit_m@@$$J0YMHP6MXXZ@Z;

	// Token: 0x0400005D RID: 93 RVA: 0x000743A8 File Offset: 0x00072FA8
	public static method __m2mep@?_initatexit_app_domain@@$$J0YMHXZ;

	// Token: 0x0400005E RID: 94 RVA: 0x00074338 File Offset: 0x00072F38
	public static method __m2mep@?_app_exit_callback@@$$J0YMXXZ;

	// Token: 0x0400005F RID: 95 RVA: 0x000743B8 File Offset: 0x00072FB8
	public static method __m2mep@?_onexit_m_appdomain@@$$J0YMP6MHXZP6MHXZ@Z;

	// Token: 0x04000060 RID: 96 RVA: 0x00074348 File Offset: 0x00072F48
	public static method __m2mep@?_atexit_m_appdomain@@$$J0YMHP6MXXZ@Z;

	// Token: 0x04000061 RID: 97 RVA: 0x000743C8 File Offset: 0x00072FC8
	public static method __m2mep@?_initterm_e@@$$FYMHPEAP6AHXZ0@Z;

	// Token: 0x04000062 RID: 98 RVA: 0x000743D8 File Offset: 0x00072FD8
	public static method __m2mep@?_initterm@@$$FYMXPEAP6AXXZ0@Z;

	// Token: 0x04000063 RID: 99 RVA: 0x000743E8 File Offset: 0x00072FE8
	public static method __m2mep@?Handle@ThisModule@<CrtImplementationDetails>@@$$FCM?AVModuleHandle@System@@XZ;

	// Token: 0x04000064 RID: 100 RVA: 0x00074408 File Offset: 0x00073008
	public static method __m2mep@?_initterm_m@@$$FYMXPEBQ6MPEBXXZ0@Z;

	// Token: 0x04000065 RID: 101 RVA: 0x000743F8 File Offset: 0x00072FF8
	public static method __m2mep@??$ResolveMethod@$$A6MPEBXXZ@ThisModule@<CrtImplementationDetails>@@$$FSMP6MPEBXXZP6MPEBXXZ@Z;

	// Token: 0x04000066 RID: 102 RVA: 0x00074418 File Offset: 0x00073018
	public static method __m2mep@?___CxxCallUnwindDtor@@$$J0YMXP6MXPEAX@Z0@Z;

	// Token: 0x04000067 RID: 103 RVA: 0x00074428 File Offset: 0x00073028
	public static method __m2mep@?___CxxCallUnwindDelDtor@@$$J0YMXP6MXPEAX@Z0@Z;

	// Token: 0x04000068 RID: 104 RVA: 0x00074438 File Offset: 0x00073038
	public static method __m2mep@?___CxxCallUnwindVecDtor@@$$J0YMXP6MXPEAX_KHP6MX0@Z@Z01H2@Z;

	// Token: 0x04000069 RID: 105 RVA: 0x00025350 File Offset: 0x00023F50
	internal static $ArrayType$$$BY0P@$$CBD ??_C@_0P@GHFPNOJB@bad?5allocation?$AA@;

	// Token: 0x0400006A RID: 106 RVA: 0x0007EAB8 File Offset: 0x0007D6B8
	internal static double LT_NaN;

	// Token: 0x0400006B RID: 107 RVA: 0x00026638 File Offset: 0x00025238
	internal static $ArrayType$$$BY01$$CBI _mynan;

	// Token: 0x0400006C RID: 108 RVA: 0x00025268 File Offset: 0x00023E68
	internal static method LT_NaN$initializer$;

	// Token: 0x0400006D RID: 109 RVA: 0x00077494 File Offset: 0x00076094
	internal static int __@@_PchSym_@00@UovzwBFUwlgmvgUyzixlwvUcGEivovzhvBJCAAIUhgwzucOlyq@;

	// Token: 0x0400006E RID: 110 RVA: 0x000744E0 File Offset: 0x000730E0
	internal unsafe static sbyte* _bad_alloc_Message;

	// Token: 0x0400006F RID: 111 RVA: 0x00076BD0 File Offset: 0x000757D0
	public static method __m2mep@?L_GetScreenDpiX@@$$J0YAHXZ;

	// Token: 0x04000070 RID: 112 RVA: 0x00076BC0 File Offset: 0x000757C0
	public static method __m2mep@?L_GetScreenDpiY@@$$J0YAHXZ;

	// Token: 0x04000071 RID: 113 RVA: 0x00076BB0 File Offset: 0x000757B0
	public static method __m2mep@?L_MemoryCopy@@$$J0YAPEAXPEAXPEBX_K@Z;

	// Token: 0x04000072 RID: 114 RVA: 0x00076BA0 File Offset: 0x000757A0
	public static method __m2mep@?L_MemoryMove@@$$J0YAXPEAXPEBX_K@Z;

	// Token: 0x04000073 RID: 115 RVA: 0x00076B90 File Offset: 0x00075790
	public static method __m2mep@?L_MemoryCompare@@$$J0YAHPEBX0_K@Z;

	// Token: 0x04000074 RID: 116 RVA: 0x00076B80 File Offset: 0x00075780
	public static method __m2mep@?L_MemoryCompareI@@$$J0YAHPEBX0_K@Z;

	// Token: 0x04000075 RID: 117 RVA: 0x00076B70 File Offset: 0x00075770
	public static method __m2mep@?L_MemorySet@@$$J0YAXPEAXH_K@Z;

	// Token: 0x04000076 RID: 118 RVA: 0x00076B60 File Offset: 0x00075760
	public static method __m2mep@?L_MemoryChr@@$$J0YAPEBXPEBXH_K@Z;

	// Token: 0x04000077 RID: 119 RVA: 0x00076B50 File Offset: 0x00075750
	public static method __m2mep@?L_GlobalAlloc@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x04000078 RID: 120 RVA: 0x00076B40 File Offset: 0x00075740
	public static method __m2mep@?L_GlobalAllocInit@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x04000079 RID: 121 RVA: 0x00076B30 File Offset: 0x00075730
	public static method __m2mep@?L_GlobalRealloc@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007A RID: 122 RVA: 0x00076B20 File Offset: 0x00075720
	public static method __m2mep@?L_GlobalFree@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x0400007B RID: 123 RVA: 0x00076B10 File Offset: 0x00075710
	public static method __m2mep@?L_LocalAlloc@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x0400007C RID: 124 RVA: 0x00076B00 File Offset: 0x00075700
	public static method __m2mep@?L_LocalAllocInit@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x0400007D RID: 125 RVA: 0x00076AF0 File Offset: 0x000756F0
	public static method __m2mep@?L_LocalRealloc@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007E RID: 126 RVA: 0x00076AE0 File Offset: 0x000756E0
	public static method __m2mep@?L_LocalReallocInit@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007F RID: 127 RVA: 0x00076AD0 File Offset: 0x000756D0
	public static method __m2mep@?L_LocalFree@@$$J0YAXPEAXHPEB_W@Z;

	// Token: 0x04000080 RID: 128 RVA: 0x00076AC0 File Offset: 0x000756C0
	public static method __m2mep@?L_OsAllocHandle@@$$J0YAPEAXI_KHPEB_W@Z;

	// Token: 0x04000081 RID: 129 RVA: 0x00076AB0 File Offset: 0x000756B0
	public static method __m2mep@?L_OsAllocHandleInit@@$$J0YAPEAXI_KHPEB_W@Z;

	// Token: 0x04000082 RID: 130 RVA: 0x00076AA0 File Offset: 0x000756A0
	public static method __m2mep@?L_OsReallocHandle@@$$J0YAPEAXPEAX_KIHPEB_W@Z;

	// Token: 0x04000083 RID: 131 RVA: 0x00076A90 File Offset: 0x00075690
	public static method __m2mep@?L_OsLockHandle@@$$J0YAPEAXPEAX@Z;

	// Token: 0x04000084 RID: 132 RVA: 0x00076A80 File Offset: 0x00075680
	public static method __m2mep@?L_OsUnlockHandle@@$$J0YAHPEAX@Z;

	// Token: 0x04000085 RID: 133 RVA: 0x00076A70 File Offset: 0x00075670
	public static method __m2mep@?L_OsFreeHandle@@$$J0YAPEAXPEAXHPEB_W@Z;

	// Token: 0x04000086 RID: 134 RVA: 0x00076A60 File Offset: 0x00075660
	public static method __m2mep@?L_ResourceLogStart@@$$J0YAXI@Z;

	// Token: 0x04000087 RID: 135 RVA: 0x00076A50 File Offset: 0x00075650
	public static method __m2mep@?L_ResourceLogStop@@$$J0YAXPEB_W@Z;

	// Token: 0x04000088 RID: 136 RVA: 0x00076A40 File Offset: 0x00075640
	public static method __m2mep@?L_ResourceLog@@$$J0YAXW4RESOURCE_LOG_TYPE@@_KIIIHPEB_W@Z;

	// Token: 0x04000089 RID: 137 RVA: 0x00076A30 File Offset: 0x00075630
	public static method __m2mep@?L_ResourceAdd@@$$J0YAXW4RESOURCE_TYPE@@PEAXHPEB_W@Z;

	// Token: 0x0400008A RID: 138 RVA: 0x00076A20 File Offset: 0x00075620
	public static method __m2mep@?L_ResourceRemove@@$$J0YAXW4RESOURCE_TYPE@@PEAXHPEB_W@Z;

	// Token: 0x0400008B RID: 139 RVA: 0x00076A10 File Offset: 0x00075610
	public static method __m2mep@?L_ResourceLeakDetect@@$$J0YAXH@Z;

	// Token: 0x0400008C RID: 140 RVA: 0x00076A00 File Offset: 0x00075600
	public static method __m2mep@?L_ResourceLeakReport@@$$J0YAXPEB_W@Z;

	// Token: 0x0400008D RID: 141 RVA: 0x000769F0 File Offset: 0x000755F0
	public static method __m2mep@?L_Setlocale@@$$FYAPEADHPEBD@Z;

	// Token: 0x0400008E RID: 142 RVA: 0x000769E0 File Offset: 0x000755E0
	public static method __m2mep@?L_WinCreateDCA@@$$J0YAPEAUHDC__@@PEBD00PEBU_devicemodeA@@HPEB_W@Z;

	// Token: 0x0400008F RID: 143 RVA: 0x000769D0 File Offset: 0x000755D0
	public static method __m2mep@?L_WinCreateDCW@@$$J0YAPEAUHDC__@@PEB_W00PEBU_devicemodeW@@H0@Z;

	// Token: 0x04000090 RID: 144 RVA: 0x000769C0 File Offset: 0x000755C0
	public static method __m2mep@?L_WinCreateCompatibleDC@@$$J0YAPEAUHDC__@@PEAU1@HPEB_W@Z;

	// Token: 0x04000091 RID: 145 RVA: 0x000769B0 File Offset: 0x000755B0
	public static method __m2mep@?L_WinDeleteDC@@$$J0YAHPEAUHDC__@@HPEB_W@Z;

	// Token: 0x04000092 RID: 146 RVA: 0x000769A0 File Offset: 0x000755A0
	public static method __m2mep@?L_WinGetDC@@$$J0YAPEAUHDC__@@PEAUHWND__@@HPEB_W@Z;

	// Token: 0x04000093 RID: 147 RVA: 0x00076990 File Offset: 0x00075590
	public static method __m2mep@?L_WinGetDCEx@@$$J0YAPEAUHDC__@@PEAUHWND__@@PEAUHRGN__@@IHPEB_W@Z;

	// Token: 0x04000094 RID: 148 RVA: 0x00076980 File Offset: 0x00075580
	public static method __m2mep@?L_WinGetWindowDC@@$$J0YAPEAUHDC__@@PEAUHWND__@@HPEB_W@Z;

	// Token: 0x04000095 RID: 149 RVA: 0x00076970 File Offset: 0x00075570
	public static method __m2mep@?L_WinReleaseDC@@$$J0YAHPEAUHWND__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x04000096 RID: 150 RVA: 0x00076960 File Offset: 0x00075560
	public static method __m2mep@?L_WinDeleteObject@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x04000097 RID: 151 RVA: 0x00076950 File Offset: 0x00075550
	public static method __m2mep@?L_WinCreateBitmap@@$$J0YAPEAUHBITMAP__@@HHIIPEBXHPEB_W@Z;

	// Token: 0x04000098 RID: 152 RVA: 0x00076940 File Offset: 0x00075540
	public static method __m2mep@?L_WinCreateBitmapIndirect@@$$J0YAPEAUHBITMAP__@@PEBUtagBITMAP@@HPEB_W@Z;

	// Token: 0x04000099 RID: 153 RVA: 0x00076930 File Offset: 0x00075530
	public static method __m2mep@?L_WinCreateCompatibleBitmap@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@HHHPEB_W@Z;

	// Token: 0x0400009A RID: 154 RVA: 0x00076920 File Offset: 0x00075520
	public static method __m2mep@?L_WinCreateDIBitmap@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEBUtagBITMAPINFOHEADER@@IPEBXPEBUtagBITMAPINFO@@IHPEB_W@Z;

	// Token: 0x0400009B RID: 155 RVA: 0x00076910 File Offset: 0x00075510
	public static method __m2mep@?L_WinCreateDIBSection@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEBUtagBITMAPINFO@@IPEAPEAXPEAXIHPEB_W@Z;

	// Token: 0x0400009C RID: 156 RVA: 0x00076900 File Offset: 0x00075500
	public static method __m2mep@?L_WinLoadBitmapA@@$$J0YAPEAUHBITMAP__@@PEAUHINSTANCE__@@PEBDHPEB_W@Z;

	// Token: 0x0400009D RID: 157 RVA: 0x000768F0 File Offset: 0x000754F0
	public static method __m2mep@?L_WinLoadBitmapW@@$$J0YAPEAUHBITMAP__@@PEAUHINSTANCE__@@PEB_WH1@Z;

	// Token: 0x0400009E RID: 158 RVA: 0x000768E0 File Offset: 0x000754E0
	public static method __m2mep@?L_WinLoadImageA@@$$J0YAPEAXPEAUHINSTANCE__@@PEBDIHHIHPEB_W@Z;

	// Token: 0x0400009F RID: 159 RVA: 0x000768D0 File Offset: 0x000754D0
	public static method __m2mep@?L_WinLoadImageW@@$$J0YAPEAXPEAUHINSTANCE__@@PEB_WIHHIH1@Z;

	// Token: 0x040000A0 RID: 160 RVA: 0x000768C0 File Offset: 0x000754C0
	public static method __m2mep@?L_WinCreatePen@@$$J0YAPEAUHPEN__@@HHKHPEB_W@Z;

	// Token: 0x040000A1 RID: 161 RVA: 0x000768B0 File Offset: 0x000754B0
	public static method __m2mep@?L_WinCreatePenIndirect@@$$J0YAPEAUHPEN__@@PEBUtagLOGPEN@@HPEB_W@Z;

	// Token: 0x040000A2 RID: 162 RVA: 0x000768A0 File Offset: 0x000754A0
	public static method __m2mep@?L_WinExtCreatePen@@$$J0YAPEAUHPEN__@@IIPEBUtagLOGBRUSH@@IPEBIHPEB_W@Z;

	// Token: 0x040000A3 RID: 163 RVA: 0x00076890 File Offset: 0x00075490
	public static method __m2mep@?L_WinCreateBrushIndirect@@$$J0YAPEAUHBRUSH__@@PEBUtagLOGBRUSH@@HPEB_W@Z;

	// Token: 0x040000A4 RID: 164 RVA: 0x00076880 File Offset: 0x00075480
	public static method __m2mep@?L_WinCreateDIBPatternBrushPt@@$$J0YAPEAUHBRUSH__@@PEBXIHPEB_W@Z;

	// Token: 0x040000A5 RID: 165 RVA: 0x00076870 File Offset: 0x00075470
	public static method __m2mep@?L_WinCreateHatchBrush@@$$J0YAPEAUHBRUSH__@@HKHPEB_W@Z;

	// Token: 0x040000A6 RID: 166 RVA: 0x00076860 File Offset: 0x00075460
	public static method __m2mep@?L_WinCreatePatternBrush@@$$J0YAPEAUHBRUSH__@@PEAUHBITMAP__@@HPEB_W@Z;

	// Token: 0x040000A7 RID: 167 RVA: 0x00076850 File Offset: 0x00075450
	public static method __m2mep@?L_WinCreateSolidBrush@@$$J0YAPEAUHBRUSH__@@KHPEB_W@Z;

	// Token: 0x040000A8 RID: 168 RVA: 0x00076840 File Offset: 0x00075440
	public static method __m2mep@?L_WinCreatePalette@@$$J0YAPEAUHPALETTE__@@PEBUtagLOGPALETTE@@HPEB_W@Z;

	// Token: 0x040000A9 RID: 169 RVA: 0x00076830 File Offset: 0x00075430
	public static method __m2mep@?L_WinCreateFontA@@$$J0YAPEAUHFONT__@@HHHHHIIIIIIIIPEBDHPEB_W@Z;

	// Token: 0x040000AA RID: 170 RVA: 0x00076820 File Offset: 0x00075420
	public static method __m2mep@?L_WinCreateFontW@@$$J0YAPEAUHFONT__@@HHHHHIIIIIIIIPEB_WH0@Z;

	// Token: 0x040000AB RID: 171 RVA: 0x00076810 File Offset: 0x00075410
	public static method __m2mep@?L_WinCreateFontIndirectA@@$$J0YAPEAUHFONT__@@PEBUtagLOGFONTA@@HPEB_W@Z;

	// Token: 0x040000AC RID: 172 RVA: 0x00076800 File Offset: 0x00075400
	public static method __m2mep@?L_WinCreateFontIndirectW@@$$J0YAPEAUHFONT__@@PEBUtagLOGFONTW@@HPEB_W@Z;

	// Token: 0x040000AD RID: 173 RVA: 0x000767F0 File Offset: 0x000753F0
	public static method __m2mep@?L_WinCreateEllipticRgn@@$$J0YAPEAUHRGN__@@HHHHHPEB_W@Z;

	// Token: 0x040000AE RID: 174 RVA: 0x000767E0 File Offset: 0x000753E0
	public static method __m2mep@?L_WinCreateEllipticRgnIndirect@@$$J0YAPEAUHRGN__@@PEBUtagRECT@@HPEB_W@Z;

	// Token: 0x040000AF RID: 175 RVA: 0x000767D0 File Offset: 0x000753D0
	public static method __m2mep@?L_WinCreatePolygonRgn@@$$J0YAPEAUHRGN__@@PEBUtagPOINT@@HHHPEB_W@Z;

	// Token: 0x040000B0 RID: 176 RVA: 0x000767C0 File Offset: 0x000753C0
	public static method __m2mep@?L_WinCreatePolyPolygonRgn@@$$J0YAPEAUHRGN__@@PEBUtagPOINT@@PEBHHHHPEB_W@Z;

	// Token: 0x040000B1 RID: 177 RVA: 0x000767B0 File Offset: 0x000753B0
	public static method __m2mep@?L_WinCreateRectRgn@@$$J0YAPEAUHRGN__@@HHHHHPEB_W@Z;

	// Token: 0x040000B2 RID: 178 RVA: 0x000767A0 File Offset: 0x000753A0
	public static method __m2mep@?L_WinCreateRectRgnIndirect@@$$J0YAPEAUHRGN__@@PEBUtagRECT@@HPEB_W@Z;

	// Token: 0x040000B3 RID: 179 RVA: 0x00076790 File Offset: 0x00075390
	public static method __m2mep@?L_WinCreateRoundRectRgn@@$$J0YAPEAUHRGN__@@HHHHHHHPEB_W@Z;

	// Token: 0x040000B4 RID: 180 RVA: 0x00076780 File Offset: 0x00075380
	public static method __m2mep@?L_WinExtCreateRegion@@$$J0YAPEAUHRGN__@@PEBUtagXFORM@@IPEBU_RGNDATA@@HPEB_W@Z;

	// Token: 0x040000B5 RID: 181 RVA: 0x00076770 File Offset: 0x00075370
	public static method __m2mep@?L_WinPathToRegion@@$$J0YAPEAUHRGN__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000B6 RID: 182 RVA: 0x00076760 File Offset: 0x00075360
	public static method __m2mep@?L_WinCloseHandle@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x040000B7 RID: 183 RVA: 0x00076750 File Offset: 0x00075350
	public static method __m2mep@?L_WinCreateWindowExA@@$$J0YAPEAUHWND__@@IPEBD0IHHHHPEAU1@PEAUHMENU__@@PEAUHINSTANCE__@@PEAXHPEB_W@Z;

	// Token: 0x040000B8 RID: 184 RVA: 0x00076740 File Offset: 0x00075340
	public static method __m2mep@?L_WinCreateWindowExW@@$$J0YAPEAUHWND__@@IPEB_W0IHHHHPEAU1@PEAUHMENU__@@PEAUHINSTANCE__@@PEAXH0@Z;

	// Token: 0x040000B9 RID: 185 RVA: 0x00076730 File Offset: 0x00075330
	public static method __m2mep@?L_WinDestroyWindow@@$$J0YAHPEAUHWND__@@HPEB_W@Z;

	// Token: 0x040000BA RID: 186 RVA: 0x00076720 File Offset: 0x00075320
	public static method __m2mep@?L_WinCreateDialogIndirectParamA@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBUDLGTEMPLATE@@PEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BB RID: 187 RVA: 0x00076710 File Offset: 0x00075310
	public static method __m2mep@?L_WinCreateDialogIndirectParamW@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBUDLGTEMPLATE@@PEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BC RID: 188 RVA: 0x00076700 File Offset: 0x00075300
	public static method __m2mep@?L_WinCreateDialogParamA@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBDPEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BD RID: 189 RVA: 0x000766F0 File Offset: 0x000752F0
	public static method __m2mep@?L_WinCreateDialogParamW@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEB_WPEAU1@P6A_J2I_K_J@Z4H1@Z;

	// Token: 0x040000BE RID: 190 RVA: 0x000766E0 File Offset: 0x000752E0
	public static method __m2mep@?L_WinCreateFileA@@$$J0YAPEAXPEBDIIPEAU_SECURITY_ATTRIBUTES@@IIPEAXHPEB_W@Z;

	// Token: 0x040000BF RID: 191 RVA: 0x000766D0 File Offset: 0x000752D0
	public static method __m2mep@?L_WinCreateFileW@@$$J0YAPEAXPEB_WIIPEAU_SECURITY_ATTRIBUTES@@IIPEAXH0@Z;

	// Token: 0x040000C0 RID: 192 RVA: 0x000766C0 File Offset: 0x000752C0
	public static method __m2mep@?L_WinCreateFileMappingA@@$$J0YAPEAXPEAXPEAU_SECURITY_ATTRIBUTES@@IIIPEBDHPEB_W@Z;

	// Token: 0x040000C1 RID: 193 RVA: 0x000766B0 File Offset: 0x000752B0
	public static method __m2mep@?L_WinCreateFileMappingW@@$$J0YAPEAXPEAXPEAU_SECURITY_ATTRIBUTES@@IIIPEB_WH2@Z;

	// Token: 0x040000C2 RID: 194 RVA: 0x000766A0 File Offset: 0x000752A0
	public static method __m2mep@?L_WinCloseEnhMetaFile@@$$J0YAPEAUHENHMETAFILE__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000C3 RID: 195 RVA: 0x00076690 File Offset: 0x00075290
	public static method __m2mep@?L_WinCopyEnhMetaFileA@@$$J0YAPEAUHENHMETAFILE__@@PEAU1@PEBDHPEB_W@Z;

	// Token: 0x040000C4 RID: 196 RVA: 0x00076680 File Offset: 0x00075280
	public static method __m2mep@?L_WinCopyEnhMetaFileW@@$$J0YAPEAUHENHMETAFILE__@@PEAU1@PEB_WH1@Z;

	// Token: 0x040000C5 RID: 197 RVA: 0x00076670 File Offset: 0x00075270
	public static method __m2mep@?L_WinCreateEnhMetaFileA@@$$J0YAPEAUHDC__@@PEAU1@PEBDPEBUtagRECT@@1HPEB_W@Z;

	// Token: 0x040000C6 RID: 198 RVA: 0x00076660 File Offset: 0x00075260
	public static method __m2mep@?L_WinCreateEnhMetaFileW@@$$J0YAPEAUHDC__@@PEAU1@PEB_WPEBUtagRECT@@1H1@Z;

	// Token: 0x040000C7 RID: 199 RVA: 0x00076650 File Offset: 0x00075250
	public static method __m2mep@?L_WinDeleteEnhMetaFile@@$$J0YAHPEAUHENHMETAFILE__@@HPEB_W@Z;

	// Token: 0x040000C8 RID: 200 RVA: 0x00076640 File Offset: 0x00075240
	public static method __m2mep@?L_WinGetEnhMetaFileA@@$$J0YAPEAUHENHMETAFILE__@@PEBDHPEB_W@Z;

	// Token: 0x040000C9 RID: 201 RVA: 0x00076630 File Offset: 0x00075230
	public static method __m2mep@?L_WinGetEnhMetaFileW@@$$J0YAPEAUHENHMETAFILE__@@PEB_WH0@Z;

	// Token: 0x040000CA RID: 202 RVA: 0x00076620 File Offset: 0x00075220
	public static method __m2mep@?L_WinCloseMetaFile@@$$J0YAPEAUHMETAFILE__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000CB RID: 203 RVA: 0x00076610 File Offset: 0x00075210
	public static method __m2mep@?L_WinCopyMetaFileA@@$$J0YAPEAUHMETAFILE__@@PEAU1@PEBDHPEB_W@Z;

	// Token: 0x040000CC RID: 204 RVA: 0x00076600 File Offset: 0x00075200
	public static method __m2mep@?L_WinCopyMetaFileW@@$$J0YAPEAUHMETAFILE__@@PEAU1@PEB_WH1@Z;

	// Token: 0x040000CD RID: 205 RVA: 0x000765F0 File Offset: 0x000751F0
	public static method __m2mep@?L_WinCreateMetaFileA@@$$J0YAPEAUHDC__@@PEBDHPEB_W@Z;

	// Token: 0x040000CE RID: 206 RVA: 0x000765E0 File Offset: 0x000751E0
	public static method __m2mep@?L_WinCreateMetaFileW@@$$J0YAPEAUHDC__@@PEB_WH0@Z;

	// Token: 0x040000CF RID: 207 RVA: 0x000765D0 File Offset: 0x000751D0
	public static method __m2mep@?L_WinDeleteMetaFile@@$$J0YAHPEAUHMETAFILE__@@HPEB_W@Z;

	// Token: 0x040000D0 RID: 208 RVA: 0x000765C0 File Offset: 0x000751C0
	public static method __m2mep@?L_WinGetMetaFileA@@$$J0YAPEAUHMETAFILE__@@PEBDHPEB_W@Z;

	// Token: 0x040000D1 RID: 209 RVA: 0x000765B0 File Offset: 0x000751B0
	public static method __m2mep@?L_WinGetMetaFileW@@$$J0YAPEAUHMETAFILE__@@PEB_WH0@Z;

	// Token: 0x040000D2 RID: 210 RVA: 0x000765A0 File Offset: 0x000751A0
	public static method __m2mep@?L_WinSetMetaFileBitsEx@@$$J0YAPEAUHMETAFILE__@@IPEBEHPEB_W@Z;

	// Token: 0x040000D3 RID: 211 RVA: 0x00076590 File Offset: 0x00075190
	public static method __m2mep@?L_WinSetEnhMetaFileBits@@$$J0YAPEAUHENHMETAFILE__@@IPEBEHPEB_W@Z;

	// Token: 0x040000D4 RID: 212 RVA: 0x00076580 File Offset: 0x00075180
	public static method __m2mep@?L_WinCreateThread@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@_KP6AKPEAX@Z2KPEAKHPEB_W@Z;

	// Token: 0x040000D5 RID: 213 RVA: 0x00076570 File Offset: 0x00075170
	public static method __m2mep@?L_WinCreateEventA@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HHPEBDHPEB_W@Z;

	// Token: 0x040000D6 RID: 214 RVA: 0x00076560 File Offset: 0x00075160
	public static method __m2mep@?L_WinCreateEventW@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HHPEB_WH1@Z;

	// Token: 0x040000D7 RID: 215 RVA: 0x00076550 File Offset: 0x00075150
	public static method __m2mep@?L_WinCreateMutexA@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HPEBDHPEB_W@Z;

	// Token: 0x040000D8 RID: 216 RVA: 0x00076540 File Offset: 0x00075140
	public static method __m2mep@?L_WinCreateMutexW@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HPEB_WH1@Z;

	// Token: 0x040000D9 RID: 217 RVA: 0x00076530 File Offset: 0x00075130
	public static method __m2mep@?L_WinDuplicateHandle@@$$J0YAHPEAX00PEAPEAXIHIHPEB_W@Z;

	// Token: 0x040000DA RID: 218 RVA: 0x00076520 File Offset: 0x00075120
	public static method __m2mep@?L_LeadThreadCreateAndRun@@$$FYAHPEAU_LEAD_THREAD_DATA@@@Z;

	// Token: 0x040000DB RID: 219 RVA: 0x00076510 File Offset: 0x00075110
	public static method __m2mep@?L_HeapInit@@$$FYAPEAU_HEAPDESC@@_K@Z;

	// Token: 0x040000DC RID: 220 RVA: 0x00076500 File Offset: 0x00075100
	public static method __m2mep@?L_HeapTerm@@$$FYAXPEAU_HEAPDESC@@@Z;

	// Token: 0x040000DD RID: 221 RVA: 0x000764F0 File Offset: 0x000750F0
	public static method __m2mep@?L_HeapFree@@$$FYAXPEAU_HEAPDESC@@_K@Z;

	// Token: 0x040000DE RID: 222 RVA: 0x000764E0 File Offset: 0x000750E0
	public static method __m2mep@?L_CalcConvertSize@@$$FYAIHHHH@Z;

	// Token: 0x040000DF RID: 223 RVA: 0x000764D0 File Offset: 0x000750D0
	public static method __m2mep@?L_CompareBitmapToPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E0 RID: 224 RVA: 0x000764C0 File Offset: 0x000750C0
	public static method __m2mep@?L_CopyGrayParams@@$$FYAHPEAU_BITMAPHANDLE@@0H@Z;

	// Token: 0x040000E1 RID: 225 RVA: 0x000764B0 File Offset: 0x000750B0
	public static method __m2mep@?L_CopyPlaybackParms@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x040000E2 RID: 226 RVA: 0x000764A0 File Offset: 0x000750A0
	public static method __m2mep@?L_CosValue@@$$FYAHH@Z;

	// Token: 0x040000E3 RID: 227 RVA: 0x00076490 File Offset: 0x00075090
	public static method __m2mep@?L_CreateBitmapFixedPalette@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000E4 RID: 228 RVA: 0x00076480 File Offset: 0x00075080
	public static method __m2mep@?L_CreateBitmapGrayPalette@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000E5 RID: 229 RVA: 0x00076470 File Offset: 0x00075070
	public static method __m2mep@?L_CreateFixedPalette@@$$FYAPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E6 RID: 230 RVA: 0x00076460 File Offset: 0x00075060
	public static method __m2mep@?L_CreateGrayPalette@@$$FYAPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E7 RID: 231 RVA: 0x00076450 File Offset: 0x00075050
	public static method __m2mep@?L_CreatePalette@@$$FYAPEAXPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E8 RID: 232 RVA: 0x00076440 File Offset: 0x00075040
	public static method __m2mep@?L_SetBitmapNewPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@H@Z;

	// Token: 0x040000E9 RID: 233 RVA: 0x00076430 File Offset: 0x00075030
	public static method __m2mep@?L_CreateNewPalette@@$$FYAPEAUtagRGBQUAD@@PEAU1@I@Z;

	// Token: 0x040000EA RID: 234 RVA: 0x00076420 File Offset: 0x00075020
	public static method __m2mep@?L_CreateSystemPalette@@$$FYAPEAUHPALETTE__@@XZ;

	// Token: 0x040000EB RID: 235 RVA: 0x00076410 File Offset: 0x00075010
	public static method __m2mep@?L_GetNearestPaletteIndex@@$$FYAIPEAU_BITMAPHANDLE@@K@Z;

	// Token: 0x040000EC RID: 236 RVA: 0x00076400 File Offset: 0x00075000
	public static method __m2mep@?L_DupBitmapNewDim@@$$FYAHPEAU_BITMAPHANDLE@@0IHHHI@Z;

	// Token: 0x040000ED RID: 237 RVA: 0x000763F0 File Offset: 0x00074FF0
	public static method __m2mep@?L_FilterIO@@$$FYAXPEAP6APEAUL_HFILE__@@PEA_WHHPEAX@ZPEAP6AIPEAU1@PEAEI1@Z5PEAP6A_J3_JH1@ZPEAP6AH31@ZPEAPEAX9999@Z;

	// Token: 0x040000EE RID: 238 RVA: 0x000763E0 File Offset: 0x00074FE0
	public static method __m2mep@?L_GetFilterIOData@@$$FYAXPEAPEAX0000@Z;

	// Token: 0x040000EF RID: 239 RVA: 0x000763D0 File Offset: 0x00074FD0
	public static method __m2mep@?L_FindPaletteIndex@@$$FYAIPEAUtagRGBQUAD@@IIII@Z;

	// Token: 0x040000F0 RID: 240 RVA: 0x000763C0 File Offset: 0x00074FC0
	public static method __m2mep@?L_FlipCompressedBuffer@@$$FYAHPEAG0I@Z;

	// Token: 0x040000F1 RID: 241 RVA: 0x000763B0 File Offset: 0x00074FB0
	public static method __m2mep@?L_FreeDuplicateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040000F2 RID: 242 RVA: 0x000763A0 File Offset: 0x00074FA0
	public static method __m2mep@?L_FreeGrayParams@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000F3 RID: 243 RVA: 0x00076390 File Offset: 0x00074F90
	public static method __m2mep@?L_Get1BitOnTable@@$$FYAPEAEXZ;

	// Token: 0x040000F4 RID: 244 RVA: 0x00076380 File Offset: 0x00074F80
	public static method __m2mep@?L_GetBitmapColorCountExt@@$$FYAHPEAU_BITMAPHANDLE@@PEAIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000F5 RID: 245 RVA: 0x00076370 File Offset: 0x00074F70
	public static method __m2mep@?L_GetChangeViewPerspectiveParams@@$$FYAHHHPEAH0@Z;

	// Token: 0x040000F6 RID: 246 RVA: 0x00076360 File Offset: 0x00074F60
	public static method __m2mep@?L_ChangeRectViewPerspective@@$$FYAHHHHHPEAX@Z;

	// Token: 0x040000F7 RID: 247 RVA: 0x00076350 File Offset: 0x00074F50
	public static method __m2mep@?L_GetDefaultXResolution@@$$FYAHXZ;

	// Token: 0x040000F8 RID: 248 RVA: 0x00076340 File Offset: 0x00074F40
	public static method __m2mep@?L_GetDefaultYResolution@@$$FYAHXZ;

	// Token: 0x040000F9 RID: 249 RVA: 0x00076330 File Offset: 0x00074F30
	public static method __m2mep@?L_GetGrayParams@@$$FYAXHHHHPEAHPEAI0@Z;

	// Token: 0x040000FA RID: 250 RVA: 0x00076320 File Offset: 0x00074F20
	public static method __m2mep@?L_GetPaletteEntries@@$$FYAIPEAUHPALETTE__@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000FB RID: 251 RVA: 0x00076310 File Offset: 0x00074F10
	public static method __m2mep@?L_GetBitmapPaletteEntries@@$$FYAIPEAU_BITMAPHANDLE@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000FC RID: 252 RVA: 0x00076300 File Offset: 0x00074F00
	public static method __m2mep@?L_GetPaletteSize@@$$FYAIPEAUHPALETTE__@@@Z;

	// Token: 0x040000FD RID: 253 RVA: 0x000762F0 File Offset: 0x00074EF0
	public static method __m2mep@?L_GrowBitmapHeap@@$$FYAHPEAU_BITMAPHANDLE@@_K@Z;

	// Token: 0x040000FE RID: 254 RVA: 0x000762E0 File Offset: 0x00074EE0
	public static method __m2mep@?L_InitGrayParams@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000FF RID: 255 RVA: 0x000762D0 File Offset: 0x00074ED0
	public static method __m2mep@?L_IntChangeBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@0IHI@Z;

	// Token: 0x04000100 RID: 256 RVA: 0x000762C0 File Offset: 0x00074EC0
	public static method __m2mep@?L_IntFlipBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000101 RID: 257 RVA: 0x000762B0 File Offset: 0x00074EB0
	public static method __m2mep@?L_IntGetFixedPalette@@$$FYAPEAUtagRGBQUAD@@H@Z;

	// Token: 0x04000102 RID: 258 RVA: 0x000762A0 File Offset: 0x00074EA0
	public static method __m2mep@?L_IntGetNetscapePalette@@$$FYAPEAUtagRGBQUAD@@XZ;

	// Token: 0x04000103 RID: 259 RVA: 0x00076290 File Offset: 0x00074E90
	public static method __m2mep@?L_IntReverseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000104 RID: 260 RVA: 0x00076280 File Offset: 0x00074E80
	public static method __m2mep@?L_IntRotateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HIKHHMM@Z;

	// Token: 0x04000105 RID: 261 RVA: 0x00076270 File Offset: 0x00074E70
	public static method __m2mep@?L_IntFlipBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000106 RID: 262 RVA: 0x00076260 File Offset: 0x00074E60
	public static method __m2mep@?L_IntRotateBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000107 RID: 263 RVA: 0x00076250 File Offset: 0x00074E50
	public static method __m2mep@?L_IntReverseBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000108 RID: 264 RVA: 0x00076240 File Offset: 0x00074E40
	public static method __m2mep@?L_MirrorLine@@$$FYAHPEAEIH@Z;

	// Token: 0x04000109 RID: 265 RVA: 0x00076230 File Offset: 0x00074E30
	public static method __m2mep@?L_MirrorFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x0400010A RID: 266 RVA: 0x00076220 File Offset: 0x00074E20
	public static method __m2mep@?L_MirrorCompressedBuffer@@$$FYAHPEAG0I@Z;

	// Token: 0x0400010B RID: 267 RVA: 0x00076210 File Offset: 0x00074E10
	public static method __m2mep@?L_OsClose@@$$FYAHPEAUL_HFILE__@@PEAX@Z;

	// Token: 0x0400010C RID: 268 RVA: 0x00076200 File Offset: 0x00074E00
	public static method __m2mep@?L_OsCreat@@$$FYAPEAUL_HFILE__@@PEA_WH@Z;

	// Token: 0x0400010D RID: 269 RVA: 0x000761F0 File Offset: 0x00074DF0
	public static method __m2mep@?L_OsDelete@@$$FYAHPEA_W@Z;

	// Token: 0x0400010E RID: 270 RVA: 0x000761E0 File Offset: 0x00074DE0
	public static method __m2mep@?L_OsSetFileSize@@$$FYAHPEAUL_HFILE__@@_K@Z;

	// Token: 0x0400010F RID: 271 RVA: 0x000761D0 File Offset: 0x00074DD0
	public static method __m2mep@?L_OsGetTempName@@$$FYAHPEA_W@Z;

	// Token: 0x04000110 RID: 272 RVA: 0x000761C0 File Offset: 0x00074DC0
	public static method __m2mep@?L_OsOpen@@$$FYAPEAUL_HFILE__@@PEA_WHHPEAX@Z;

	// Token: 0x04000111 RID: 273 RVA: 0x000761B0 File Offset: 0x00074DB0
	public static method __m2mep@?L_OsRead@@$$FYAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000112 RID: 274 RVA: 0x000761A0 File Offset: 0x00074DA0
	public static method __m2mep@?L_OsReadBig@@$$FYA_KPEAUL_HFILE__@@PEAE_KPEAX@Z;

	// Token: 0x04000113 RID: 275 RVA: 0x00076190 File Offset: 0x00074D90
	public static method __m2mep@?L_OsSeek@@$$FYA_JPEAUL_HFILE__@@_JHPEAX@Z;

	// Token: 0x04000114 RID: 276 RVA: 0x00076180 File Offset: 0x00074D80
	public static method __m2mep@?L_OsWrite@@$$FYAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000115 RID: 277 RVA: 0x00076170 File Offset: 0x00074D70
	public static method __m2mep@?L_OsWriteBig@@$$FYA_KPEAUL_HFILE__@@PEAE_KPEAX@Z;

	// Token: 0x04000116 RID: 278 RVA: 0x00076160 File Offset: 0x00074D60
	public static method __m2mep@?L_PutBitmapRowSegments@@$$FYAHPEAU_BITMAPHANDLE@@PEAEHHPEAIIH@Z;

	// Token: 0x04000117 RID: 279 RVA: 0x00076150 File Offset: 0x00074D50
	public static method __m2mep@?L_RedirectedClose@@$$FYAHPEAUL_HFILE__@@@Z;

	// Token: 0x04000118 RID: 280 RVA: 0x00076140 File Offset: 0x00074D40
	public static method __m2mep@?L_RedirectedOpen@@$$FYAPEAUL_HFILE__@@PEA_WHH@Z;

	// Token: 0x04000119 RID: 281 RVA: 0x00076130 File Offset: 0x00074D30
	public static method __m2mep@?L_RedirectedRead@@$$FYAIPEAUL_HFILE__@@PEAEI@Z;

	// Token: 0x0400011A RID: 282 RVA: 0x00076120 File Offset: 0x00074D20
	public static method __m2mep@?L_RedirectedReadBig@@$$FYA_KPEAUL_HFILE__@@PEAE_K@Z;

	// Token: 0x0400011B RID: 283 RVA: 0x00076110 File Offset: 0x00074D10
	public static method __m2mep@?L_RedirectedSeek@@$$FYA_JPEAUL_HFILE__@@_JH@Z;

	// Token: 0x0400011C RID: 284 RVA: 0x00076100 File Offset: 0x00074D00
	public static method __m2mep@?L_RedirectedWrite@@$$FYAIPEAUL_HFILE__@@PEAEI@Z;

	// Token: 0x0400011D RID: 285 RVA: 0x000760F0 File Offset: 0x00074CF0
	public static method __m2mep@?L_RedirectedWriteBig@@$$FYA_KPEAUL_HFILE__@@PEAE_K@Z;

	// Token: 0x0400011E RID: 286 RVA: 0x000760E0 File Offset: 0x00074CE0
	public static method __m2mep@?L_CopyFile@@$$FYAHPEA_W0H@Z;

	// Token: 0x0400011F RID: 287 RVA: 0x000760D0 File Offset: 0x00074CD0
	public static method __m2mep@?L_OsGetLastError@@$$FYAHH@Z;

	// Token: 0x04000120 RID: 288 RVA: 0x000760C0 File Offset: 0x00074CC0
	public static method __m2mep@?L_ResampleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000121 RID: 289 RVA: 0x000760B0 File Offset: 0x00074CB0
	public static method __m2mep@?L_ResampleBitmapInt@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000122 RID: 290 RVA: 0x000760A0 File Offset: 0x00074CA0
	public static method __m2mep@?L_BicubicResampleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000123 RID: 291 RVA: 0x00076090 File Offset: 0x00074C90
	public static method __m2mep@?L_BicubicResampleBitmapInt@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000124 RID: 292 RVA: 0x00076080 File Offset: 0x00074C80
	public static method __m2mep@?L_RotateBuffer90@@$$FYAHPEAE0HIII@Z;

	// Token: 0x04000125 RID: 293 RVA: 0x00076070 File Offset: 0x00074C70
	public static method __m2mep@?L_RotateBuffer180@@$$FYAHPEAE0III@Z;

	// Token: 0x04000126 RID: 294 RVA: 0x00076060 File Offset: 0x00074C60
	public static method __m2mep@?L_TrimBitmapHeap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000127 RID: 295 RVA: 0x00076050 File Offset: 0x00074C50
	public static method __m2mep@?L_SetDefaultXResolution@@$$FYAHH@Z;

	// Token: 0x04000128 RID: 296 RVA: 0x00076040 File Offset: 0x00074C40
	public static method __m2mep@?L_SetDefaultYResolution@@$$FYAHH@Z;

	// Token: 0x04000129 RID: 297 RVA: 0x00076030 File Offset: 0x00074C30
	public static method __m2mep@?L_SetPaletteEntries@@$$FYAIPEAUHPALETTE__@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x0400012A RID: 298 RVA: 0x00076020 File Offset: 0x00074C20
	public static method __m2mep@?L_SinValue@@$$FYAHH@Z;

	// Token: 0x0400012B RID: 299 RVA: 0x00076010 File Offset: 0x00074C10
	public static method __m2mep@?L_SQRT@@$$FYAII@Z;

	// Token: 0x0400012C RID: 300 RVA: 0x00076000 File Offset: 0x00074C00
	public static method __m2mep@?L_StartDitheringExt@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@IHPEAI@Z;

	// Token: 0x0400012D RID: 301 RVA: 0x00075FF0 File Offset: 0x00074BF0
	public static method __m2mep@?L_ReverseGetResizedScanLine@@$$FYAXHIHHHHPEAE0HHH@Z;

	// Token: 0x0400012E RID: 302 RVA: 0x00075FE0 File Offset: 0x00074BE0
	public static method __m2mep@?L_GetResizedScanLine@@$$FYAXHIHHHHPEAE0HHH@Z;

	// Token: 0x0400012F RID: 303 RVA: 0x00075FD0 File Offset: 0x00074BD0
	public static method __m2mep@?L_IsGrayScalePalette@@$$FYAHPEAUtagRGBQUAD@@I@Z;

	// Token: 0x04000130 RID: 304 RVA: 0x00075FC0 File Offset: 0x00074BC0
	public static method __m2mep@?L_RotateBitmap90@@$$FYAHPEAU_BITMAPHANDLE@@HHH@Z;

	// Token: 0x04000131 RID: 305 RVA: 0x00075FB0 File Offset: 0x00074BB0
	public static method __m2mep@?L_GetDefaultDithering@@$$FYAIXZ;

	// Token: 0x04000132 RID: 306 RVA: 0x00075FA0 File Offset: 0x00074BA0
	public static method __m2mep@?L_StartRedirectToBuffer@@$$FYAHPEAPEAXPEAPEAUL_HFILE__@@IPEAE_K@Z;

	// Token: 0x04000133 RID: 307 RVA: 0x00075F90 File Offset: 0x00074B90
	public static method __m2mep@?L_StopRedirectToBuffer@@$$FYAHPEAXPEAPEAEPEA_K@Z;

	// Token: 0x04000134 RID: 308 RVA: 0x00075F80 File Offset: 0x00074B80
	public static method __m2mep@?L_UpdateBitmapSize@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000135 RID: 309 RVA: 0x00075F70 File Offset: 0x00074B70
	public static method __m2mep@?L_CreateBitmapListOptPal@@$$FYAHPEAUHBITMAPLIST__@@PEAUtagRGBQUAD@@PEAIPEAPEAIPEAH@Z;

	// Token: 0x04000136 RID: 310 RVA: 0x00075F60 File Offset: 0x00074B60
	public static method __m2mep@?L_TlsAlloc@@$$FYAIXZ;

	// Token: 0x04000137 RID: 311 RVA: 0x00075F50 File Offset: 0x00074B50
	public static method __m2mep@?L_TlsSetValue@@$$FYAHIPEAX@Z;

	// Token: 0x04000138 RID: 312 RVA: 0x00075F40 File Offset: 0x00074B40
	public static method __m2mep@?L_TlsGetValue@@$$FYAPEAXI@Z;

	// Token: 0x04000139 RID: 313 RVA: 0x00075F30 File Offset: 0x00074B30
	public static method __m2mep@?L_TlsFree@@$$FYAHI@Z;

	// Token: 0x0400013A RID: 314 RVA: 0x00075F20 File Offset: 0x00074B20
	public static method __m2mep@?L_DeleteLeadRgn@@$$FYAHPEAX@Z;

	// Token: 0x0400013B RID: 315 RVA: 0x00075F10 File Offset: 0x00074B10
	public static method __m2mep@?L_KrnSizeBitmapRgn@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x0400013C RID: 316 RVA: 0x00075F00 File Offset: 0x00074B00
	public static method __m2mep@?L_GetDisDispatch@@$$FYAHPEAX@Z;

	// Token: 0x0400013D RID: 317 RVA: 0x00075EF0 File Offset: 0x00074AF0
	public static method __m2mep@?L_SetDisDispatch@@$$FYAHPEAX@Z;

	// Token: 0x0400013E RID: 318 RVA: 0x00075EE0 File Offset: 0x00074AE0
	public static method __m2mep@?L_ResetDisDispatch@@$$FYAXXZ;

	// Token: 0x0400013F RID: 319 RVA: 0x00075ED0 File Offset: 0x00074AD0
	public static method __m2mep@?L_SetRowAlphaValues@@$$FYAXHPEAEIG@Z;

	// Token: 0x04000140 RID: 320 RVA: 0x00075EC0 File Offset: 0x00074AC0
	public static method __m2mep@?L_ConvertToPremultipliedAlpha@@$$FYAXHPEAEI@Z;

	// Token: 0x04000141 RID: 321 RVA: 0x00075EB0 File Offset: 0x00074AB0
	public static method __m2mep@?L_ConvertFromPremultipliedAlpha@@$$FYAXHPEAEI@Z;

	// Token: 0x04000142 RID: 322 RVA: 0x00075EA0 File Offset: 0x00074AA0
	public static method __m2mep@?L_AccessBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000143 RID: 323 RVA: 0x00075E90 File Offset: 0x00074A90
	public static method __m2mep@?L_AllocateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000144 RID: 324 RVA: 0x00075E80 File Offset: 0x00074A80
	public static method __m2mep@?L_ChangeBitmapHeight@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000145 RID: 325 RVA: 0x00075E70 File Offset: 0x00074A70
	public static method __m2mep@?L_ChangeBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@0IH@Z;

	// Token: 0x04000146 RID: 326 RVA: 0x00075E60 File Offset: 0x00074A60
	public static method __m2mep@?L_ChangeFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x04000147 RID: 327 RVA: 0x00075E50 File Offset: 0x00074A50
	public static method __m2mep@?L_ChangeToDIB@@$$FYAPEAXPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000148 RID: 328 RVA: 0x00075E40 File Offset: 0x00074A40
	public static method __m2mep@?L_ClearBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000149 RID: 329 RVA: 0x00075E30 File Offset: 0x00074A30
	public static method __m2mep@?L_ClearNegativePixels@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400014A RID: 330 RVA: 0x00075E20 File Offset: 0x00074A20
	public static method __m2mep@?L_ColorResBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0IHIPEAUtagRGBQUAD@@PEAUHPALETTE__@@IP6AH0PEAEHPEAX@Z4@Z;

	// Token: 0x0400014B RID: 331 RVA: 0x00075E10 File Offset: 0x00074A10
	public static method __m2mep@?L_ColorResBitmapList@@$$FYAHPEAUHBITMAPLIST__@@HIPEAUtagRGBQUAD@@PEAUHPALETTE__@@I@Z;

	// Token: 0x0400014C RID: 332 RVA: 0x00075E00 File Offset: 0x00074A00
	public static method __m2mep@?L_ColorResBitmapListExt@@$$FYAHPEAUHBITMAPLIST__@@HIPEAUtagRGBQUAD@@PEAUHPALETTE__@@IP6AHPEAU_BITMAPHANDLE@@PEAEIIHPEAX@Z5@Z;

	// Token: 0x0400014D RID: 333 RVA: 0x00075DF0 File Offset: 0x000749F0
	public static method __m2mep@?L_CompressRow@@$$FYAHPEAGPEAEHH@Z;

	// Token: 0x0400014E RID: 334 RVA: 0x00075DE0 File Offset: 0x000749E0
	public static method __m2mep@?L_CompressRows@@$$FYAHPEAGPEAEII@Z;

	// Token: 0x0400014F RID: 335 RVA: 0x00075DD0 File Offset: 0x000749D0
	public static method __m2mep@?L_ConvertBuffer@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1@Z;

	// Token: 0x04000150 RID: 336 RVA: 0x00075DC0 File Offset: 0x000749C0
	public static method __m2mep@?L_ConvertBufferExt@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1IHH@Z;

	// Token: 0x04000151 RID: 337 RVA: 0x00075DB0 File Offset: 0x000749B0
	public static method __m2mep@?L_ConvertBufferExt2@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1PEAUtagL_RGBQUAD16@@2IHH@Z;

	// Token: 0x04000152 RID: 338 RVA: 0x00075DA0 File Offset: 0x000749A0
	public static method __m2mep@?L_ConvertBufferExt3@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1PEAUtagL_RGBQUAD16@@2IHHK@Z;

	// Token: 0x04000153 RID: 339 RVA: 0x00075D90 File Offset: 0x00074990
	public static method __m2mep@?L_ConvertFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAUtagBITMAPINFO@@PEAE@Z;

	// Token: 0x04000154 RID: 340 RVA: 0x00075D80 File Offset: 0x00074980
	public static method __m2mep@?L_ConvertToDIB@@$$FYAPEAXPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000155 RID: 341 RVA: 0x00075D70 File Offset: 0x00074970
	public static method __m2mep@?L_CopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000156 RID: 342 RVA: 0x00075D60 File Offset: 0x00074960
	public static method __m2mep@?L_CopyBitmap2@@$$FYAHPEAU_BITMAPHANDLE@@0II@Z;

	// Token: 0x04000157 RID: 343 RVA: 0x00075D50 File Offset: 0x00074950
	public static method __m2mep@?L_CopyBitmapData@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x04000158 RID: 344 RVA: 0x00075D40 File Offset: 0x00074940
	public static method __m2mep@?L_CopyBitmapHandle@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000159 RID: 345 RVA: 0x00075D30 File Offset: 0x00074930
	public static method __m2mep@?L_CopyBitmapListItems@@$$FYAHPEAPEAUHBITMAPLIST__@@PEAU1@II@Z;

	// Token: 0x0400015A RID: 346 RVA: 0x00075D20 File Offset: 0x00074920
	public static method __m2mep@?L_CopyBitmapRect@@$$FYAHPEAU_BITMAPHANDLE@@0IHHII@Z;

	// Token: 0x0400015B RID: 347 RVA: 0x00075D10 File Offset: 0x00074910
	public static method __m2mep@?L_CopyBitmapRect2@@$$FYAHPEAU_BITMAPHANDLE@@0IHHIII@Z;

	// Token: 0x0400015C RID: 348 RVA: 0x00075D00 File Offset: 0x00074900
	public static method __m2mep@?L_CreateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IIIIIIPEAUtagRGBQUAD@@IPEAE_K@Z;

	// Token: 0x0400015D RID: 349 RVA: 0x00075CF0 File Offset: 0x000748F0
	public static method __m2mep@?L_VersionInfo@@$$FYAHPEAU_VERSIONINFO@@I@Z;

	// Token: 0x0400015E RID: 350 RVA: 0x00075CE0 File Offset: 0x000748E0
	public static method __m2mep@?L_CreateBitmapList@@$$FYAHPEAPEAUHBITMAPLIST__@@@Z;

	// Token: 0x0400015F RID: 351 RVA: 0x00075CD0 File Offset: 0x000748D0
	public static method __m2mep@?L_CreateUserMatchTable@@$$FYAPEAIPEAUtagRGBQUAD@@I@Z;

	// Token: 0x04000160 RID: 352 RVA: 0x00075CC0 File Offset: 0x000748C0
	public static method __m2mep@?L_DefaultDithering@@$$FYAHI@Z;

	// Token: 0x04000161 RID: 353 RVA: 0x00075CB0 File Offset: 0x000748B0
	public static method __m2mep@?L_DeleteBitmapListItems@@$$FYAHPEAUHBITMAPLIST__@@II@Z;

	// Token: 0x04000162 RID: 354 RVA: 0x00075CA0 File Offset: 0x000748A0
	public static method __m2mep@?L_DestroyBitmapList@@$$FYAHPEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000163 RID: 355 RVA: 0x00075C90 File Offset: 0x00074890
	public static method __m2mep@?L_DitherLine@@$$FYAHPEAU_BITMAPHANDLE@@PEAE1@Z;

	// Token: 0x04000164 RID: 356 RVA: 0x00075C80 File Offset: 0x00074880
	public static method __m2mep@?L_CopyBitmapPalette@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x04000165 RID: 357 RVA: 0x00075C70 File Offset: 0x00074870
	public static method __m2mep@?L_DupBitmapPalette@@$$FYAPEAUHPALETTE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000166 RID: 358 RVA: 0x00075C60 File Offset: 0x00074860
	public static method __m2mep@?L_DupPalette@@$$FYAPEAUHPALETTE__@@PEAU1@@Z;

	// Token: 0x04000167 RID: 359 RVA: 0x00075C50 File Offset: 0x00074850
	public static method __m2mep@?L_ExpandRow@@$$FYAHPEAGPEAEIH@Z;

	// Token: 0x04000168 RID: 360 RVA: 0x00075C40 File Offset: 0x00074840
	public static method __m2mep@?L_ExpandRows@@$$FYAHPEAGPEAEII@Z;

	// Token: 0x04000169 RID: 361 RVA: 0x00075C30 File Offset: 0x00074830
	public static method __m2mep@?L_FillBitmap@@$$FYAHPEAU_BITMAPHANDLE@@K@Z;

	// Token: 0x0400016A RID: 362 RVA: 0x00075C20 File Offset: 0x00074820
	public static method __m2mep@?L_FillBitmap2@@$$FYAHPEAU_BITMAPHANDLE@@KE@Z;

	// Token: 0x0400016B RID: 363 RVA: 0x00075C10 File Offset: 0x00074810
	public static method __m2mep@?L_FlipBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400016C RID: 364 RVA: 0x00075C00 File Offset: 0x00074800
	public static method __m2mep@?L_FreeBitmap@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400016D RID: 365 RVA: 0x00075BF0 File Offset: 0x000747F0
	public static method __m2mep@?L_FreeUserMatchTable@@$$FYAHPEAI@Z;

	// Token: 0x0400016E RID: 366 RVA: 0x00075BE0 File Offset: 0x000747E0
	public static method __m2mep@?L_GetBitmapColors@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@@Z;

	// Token: 0x0400016F RID: 367 RVA: 0x00075BD0 File Offset: 0x000747D0
	public static method __m2mep@?L_GetBitmapListCount@@$$FYAHPEAUHBITMAPLIST__@@PEAI@Z;

	// Token: 0x04000170 RID: 368 RVA: 0x00075BC0 File Offset: 0x000747C0
	public static method __m2mep@?L_GetBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000171 RID: 369 RVA: 0x00075BB0 File Offset: 0x000747B0
	public static method __m2mep@?L_GetBitmapRow@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEH_K@Z;

	// Token: 0x04000172 RID: 370 RVA: 0x00075BA0 File Offset: 0x000747A0
	public static method __m2mep@?L_GetBitmapRowCol@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEHH_K@Z;

	// Token: 0x04000173 RID: 371 RVA: 0x00075B90 File Offset: 0x00074790
	public static method __m2mep@?L_GetBitmapRowColCompressed@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEPEAGHH_K@Z;

	// Token: 0x04000174 RID: 372 RVA: 0x00075B80 File Offset: 0x00074780
	public static method __m2mep@?L_GetBitmapRowCompressed@@$$FYAHPEAU_BITMAPHANDLE@@PEAEPEAGII@Z;

	// Token: 0x04000175 RID: 373 RVA: 0x00075B70 File Offset: 0x00074770
	public static method __m2mep@?L_GetFixedPalette@@$$FYAHPEAUtagRGBQUAD@@H@Z;

	// Token: 0x04000176 RID: 374 RVA: 0x00075B60 File Offset: 0x00074760
	public static method __m2mep@?L_GetPixelColor@@$$FYAKPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000177 RID: 375 RVA: 0x00075B50 File Offset: 0x00074750
	public static method __m2mep@?L_GetStatusCallBack@@$$FYAP6AHHPEAX@ZPEAPEAX@Z;

	// Token: 0x04000178 RID: 376 RVA: 0x00075B40 File Offset: 0x00074740
	public static method __m2mep@?L_SetStatusCallBack@@$$FYAXP6AHHPEAX@Z0PEAP6AHH0@ZPEAPEAX@Z;

	// Token: 0x04000179 RID: 377 RVA: 0x00075B30 File Offset: 0x00074730
	public static method __m2mep@?L_SetAllocateBitmapCallback@@$$FYAXP6AHPEAU_ALLOCATEBITMAPCALLBACKDATA@@PEAX@Z1PEAP6AH01@ZPEAPEAX@Z;

	// Token: 0x0400017A RID: 378 RVA: 0x00075B20 File Offset: 0x00074720
	public static method __m2mep@?L_GetCopyStatusCallBack@@$$FYAP6AHHPEAX@ZPEAPEAX@Z;

	// Token: 0x0400017B RID: 379 RVA: 0x00075B10 File Offset: 0x00074710
	public static method __m2mep@?L_SetCopyStatusCallBack@@$$FYAXP6AHHPEAX@Z0PEAP6AHH0@ZPEAPEAX@Z;

	// Token: 0x0400017C RID: 380 RVA: 0x00075B00 File Offset: 0x00074700
	public static method __m2mep@?L_Gray32To16@@$$FYAXHPEAIPEAGIH_J2@Z;

	// Token: 0x0400017D RID: 381 RVA: 0x00075AF0 File Offset: 0x000746F0
	public static method __m2mep@?L_Gray32To8@@$$FYAXHPEAIPEAEIH_J2@Z;

	// Token: 0x0400017E RID: 382 RVA: 0x00075AE0 File Offset: 0x000746E0
	public static method __m2mep@?L_GrayScaleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400017F RID: 383 RVA: 0x00075AD0 File Offset: 0x000746D0
	public static method __m2mep@?L_InitBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IHHH@Z;

	// Token: 0x04000180 RID: 384 RVA: 0x00075AC0 File Offset: 0x000746C0
	public static method __m2mep@?L_InsertBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000181 RID: 385 RVA: 0x00075AB0 File Offset: 0x000746B0
	public static method __m2mep@?L_IsGrayScaleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000182 RID: 386 RVA: 0x00075AA0 File Offset: 0x000746A0
	public static method __m2mep@?L_IsSupportLocked@@$$FYAHI@Z;

	// Token: 0x04000183 RID: 387 RVA: 0x00075A90 File Offset: 0x00074690
	public static method __m2mep@?L_PointFromBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAH1@Z;

	// Token: 0x04000184 RID: 388 RVA: 0x00075A80 File Offset: 0x00074680
	public static method __m2mep@?L_PointToBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAH1@Z;

	// Token: 0x04000185 RID: 389 RVA: 0x00075A70 File Offset: 0x00074670
	public static method __m2mep@?L_PutBitmapColors@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@@Z;

	// Token: 0x04000186 RID: 390 RVA: 0x00075A60 File Offset: 0x00074660
	public static method __m2mep@?L_PutBitmapRow@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEH_K@Z;

	// Token: 0x04000187 RID: 391 RVA: 0x00075A50 File Offset: 0x00074650
	public static method __m2mep@?L_PutBitmapRowCol@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEHH_K@Z;

	// Token: 0x04000188 RID: 392 RVA: 0x00075A40 File Offset: 0x00074640
	public static method __m2mep@?L_PutBitmapRowColCompressed@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEPEAGHHI@Z;

	// Token: 0x04000189 RID: 393 RVA: 0x00075A30 File Offset: 0x00074630
	public static method __m2mep@?L_PutBitmapRowCompressed@@$$FYAHPEAU_BITMAPHANDLE@@PEAEPEAGII@Z;

	// Token: 0x0400018A RID: 394 RVA: 0x00075A20 File Offset: 0x00074620
	public static method __m2mep@?L_PutPixelColor@@$$FYAHPEAU_BITMAPHANDLE@@HHK@Z;

	// Token: 0x0400018B RID: 395 RVA: 0x00075A10 File Offset: 0x00074610
	public static method __m2mep@?L_RectFromBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAUtagRECT@@@Z;

	// Token: 0x0400018C RID: 396 RVA: 0x00075A00 File Offset: 0x00074600
	public static method __m2mep@?L_RectToBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAUtagRECT@@@Z;

	// Token: 0x0400018D RID: 397 RVA: 0x000759F0 File Offset: 0x000745F0
	public static method __m2mep@?L_RedirectIO@@$$FYAXP6APEAUL_HFILE__@@PEA_WHHPEAX@ZP6AIPEAU1@PEAEI1@Z5P6A_J3_JH1@ZP6AH31@Z1@Z;

	// Token: 0x0400018E RID: 398 RVA: 0x000759E0 File Offset: 0x000745E0
	public static method __m2mep@?L_ReleaseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400018F RID: 399 RVA: 0x000759D0 File Offset: 0x000745D0
	public static method __m2mep@?L_RemoveBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000190 RID: 400 RVA: 0x000759C0 File Offset: 0x000745C0
	public static method __m2mep@?L_ReplaceBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@1I@Z;

	// Token: 0x04000191 RID: 401 RVA: 0x000759B0 File Offset: 0x000745B0
	public static method __m2mep@?L_Resize@@$$FYAHPEAEHHPEAH1PEAX@Z;

	// Token: 0x04000192 RID: 402 RVA: 0x000759A0 File Offset: 0x000745A0
	public static method __m2mep@?L_ResizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000193 RID: 403 RVA: 0x00075990 File Offset: 0x00074590
	public static method __m2mep@?L_ReverseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000194 RID: 404 RVA: 0x00075980 File Offset: 0x00074580
	public static method __m2mep@?L_RotateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HIK@Z;

	// Token: 0x04000195 RID: 405 RVA: 0x00075970 File Offset: 0x00074570
	public static method __m2mep@?L_RotateBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000196 RID: 406 RVA: 0x00075960 File Offset: 0x00074560
	public static method __m2mep@?L_SetBitmapDataPointer@@$$FYAHPEAU_BITMAPHANDLE@@PEAE_K@Z;

	// Token: 0x04000197 RID: 407 RVA: 0x00075950 File Offset: 0x00074550
	public static method __m2mep@?L_SetBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000198 RID: 408 RVA: 0x00075940 File Offset: 0x00074540
	public static method __m2mep@?L_SetUserMatchTable@@$$FYAPEAIPEAI@Z;

	// Token: 0x04000199 RID: 409 RVA: 0x00075930 File Offset: 0x00074530
	public static method __m2mep@?L_SizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHI@Z;

	// Token: 0x0400019A RID: 410 RVA: 0x00075920 File Offset: 0x00074520
	public static method __m2mep@?L_StartDithering@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@I@Z;

	// Token: 0x0400019B RID: 411 RVA: 0x00075910 File Offset: 0x00074510
	public static method __m2mep@?L_StartResize@@$$FYAHHHHHPEAPEAX@Z;

	// Token: 0x0400019C RID: 412 RVA: 0x00075900 File Offset: 0x00074500
	public static method __m2mep@?L_StopDithering@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400019D RID: 413 RVA: 0x000758F0 File Offset: 0x000744F0
	public static method __m2mep@?L_StopResize@@$$FYAHPEAX@Z;

	// Token: 0x0400019E RID: 414 RVA: 0x000758E0 File Offset: 0x000744E0
	public static method __m2mep@?L_TranslateBitmapColor@@$$FYAKPEAU_BITMAPHANDLE@@0K@Z;

	// Token: 0x0400019F RID: 415 RVA: 0x000758D0 File Offset: 0x000744D0
	public static method __m2mep@?L_ToggleBitmapCompression@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A0 RID: 416 RVA: 0x000758C0 File Offset: 0x000744C0
	public static method __m2mep@?L_TrimBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHII@Z;

	// Token: 0x040001A1 RID: 417 RVA: 0x000758B0 File Offset: 0x000744B0
	public static method __m2mep@?L_SetLicenseFile@@$$FYAHPEA_W0@Z;

	// Token: 0x040001A2 RID: 418 RVA: 0x000758A0 File Offset: 0x000744A0
	public static method __m2mep@?L_SetLicenseBuffer@@$$FYAHPEAE_JPEA_W@Z;

	// Token: 0x040001A3 RID: 419 RVA: 0x00075890 File Offset: 0x00074490
	public static method __m2mep@?L_KernelHasExpired@@$$FYAHXZ;

	// Token: 0x040001A4 RID: 420 RVA: 0x00075880 File Offset: 0x00074480
	public static method __m2mep@?L_IntInitLEADTOOLSData@@$$J0YAHPEAH00H@Z;

	// Token: 0x040001A5 RID: 421 RVA: 0x00075870 File Offset: 0x00074470
	public static method __m2mep@?L_FlipBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A6 RID: 422 RVA: 0x00075860 File Offset: 0x00074460
	public static method __m2mep@?L_ReverseBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A7 RID: 423 RVA: 0x00075850 File Offset: 0x00074450
	public static method __m2mep@?L_StartResizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAX@Z;

	// Token: 0x040001A8 RID: 424 RVA: 0x00075840 File Offset: 0x00074440
	public static method __m2mep@?L_GetResizedRowCol@@$$FYAHPEAXPEAEHH_K@Z;

	// Token: 0x040001A9 RID: 425 RVA: 0x00075830 File Offset: 0x00074430
	public static method __m2mep@?L_StopResizeBitmap@@$$FYAHPEAX@Z;

	// Token: 0x040001AA RID: 426 RVA: 0x00075820 File Offset: 0x00074420
	public static method __m2mep@?L_MoveBitmapListItems@@$$FYAHPEAPEAUHBITMAPLIST__@@PEAU1@II@Z;

	// Token: 0x040001AB RID: 427 RVA: 0x00075810 File Offset: 0x00074410
	public static method __m2mep@?L_ChangeBitmapCompression@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001AC RID: 428 RVA: 0x00075800 File Offset: 0x00074400
	public static method __m2mep@?L_GetPixelData@@$$FYAHPEAU_BITMAPHANDLE@@PEAXHH_K@Z;

	// Token: 0x040001AD RID: 429 RVA: 0x000757F0 File Offset: 0x000743F0
	public static method __m2mep@?L_PutPixelData@@$$FYAHPEAU_BITMAPHANDLE@@PEAXHH_K@Z;

	// Token: 0x040001AE RID: 430 RVA: 0x000757E0 File Offset: 0x000743E0
	public static method __m2mep@?L_SetDefaultMemoryType@@$$FYAHI@Z;

	// Token: 0x040001AF RID: 431 RVA: 0x000757D0 File Offset: 0x000743D0
	public static method __m2mep@?L_GetDefaultMemoryType@@$$FYAHPEAI@Z;

	// Token: 0x040001B0 RID: 432 RVA: 0x000757C0 File Offset: 0x000743C0
	public static method __m2mep@?L_SetMemoryThresholds@@$$FYAHH_J0HHI@Z;

	// Token: 0x040001B1 RID: 433 RVA: 0x000757B0 File Offset: 0x000743B0
	public static method __m2mep@?L_GetMemoryThresholds@@$$FYAXPEAHPEA_J100@Z;

	// Token: 0x040001B2 RID: 434 RVA: 0x000757A0 File Offset: 0x000743A0
	public static method __m2mep@?L_SetBitmapMemoryInfo@@$$FYAHPEAU_BITMAPHANDLE@@I_JIIIII@Z;

	// Token: 0x040001B3 RID: 435 RVA: 0x00075790 File Offset: 0x00074390
	public static method __m2mep@?L_GetBitmapMemoryInfo@@$$FYAHPEAU_BITMAPHANDLE@@PEAIPEA_J1111@Z;

	// Token: 0x040001B4 RID: 436 RVA: 0x00075780 File Offset: 0x00074380
	public static method __m2mep@?L_SetTempDirectory@@$$FYAHPEA_W@Z;

	// Token: 0x040001B5 RID: 437 RVA: 0x00075770 File Offset: 0x00074370
	public static method __m2mep@?L_GetTempDirectory@@$$FYAHPEA_W_K@Z;

	// Token: 0x040001B6 RID: 438 RVA: 0x00075760 File Offset: 0x00074360
	public static method __m2mep@?L_SetBitmapPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUHPALETTE__@@@Z;

	// Token: 0x040001B7 RID: 439 RVA: 0x00075750 File Offset: 0x00074350
	public static method __m2mep@?L_ScrambleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHHII@Z;

	// Token: 0x040001B8 RID: 440 RVA: 0x00075740 File Offset: 0x00074340
	public static method __m2mep@?L_CombineBitmapWarp@@$$FYAHPEAU_BITMAPHANDLE@@QEAUtagPOINT@@0U2@HHI@Z;

	// Token: 0x040001B9 RID: 441 RVA: 0x00075730 File Offset: 0x00074330
	public static method __m2mep@?L_SetOverlayBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H0I@Z;

	// Token: 0x040001BA RID: 442 RVA: 0x00075720 File Offset: 0x00074320
	public static method __m2mep@?L_GetOverlayBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H0II@Z;

	// Token: 0x040001BB RID: 443 RVA: 0x00075710 File Offset: 0x00074310
	public static method __m2mep@?L_SetOverlayAttributes@@$$FYAHPEAU_BITMAPHANDLE@@HPEAU_OVERLAYATTRIBUTES@@I@Z;

	// Token: 0x040001BC RID: 444 RVA: 0x00075700 File Offset: 0x00074300
	public static method __m2mep@?L_GetOverlayAttributes@@$$FYAHPEAU_BITMAPHANDLE@@HPEAU_OVERLAYATTRIBUTES@@II@Z;

	// Token: 0x040001BD RID: 445 RVA: 0x000756F0 File Offset: 0x000742F0
	public static method __m2mep@?L_UpdateBitmapOverlayBits@@$$FYAHPEAU_BITMAPHANDLE@@HI@Z;

	// Token: 0x040001BE RID: 446 RVA: 0x000756E0 File Offset: 0x000742E0
	public static method __m2mep@?L_GetOverlayCount@@$$FYAHPEAU_BITMAPHANDLE@@PEAII@Z;

	// Token: 0x040001BF RID: 447 RVA: 0x000756D0 File Offset: 0x000742D0
	public static method __m2mep@?L_CreateLeadDC@@$$FYAPEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001C0 RID: 448 RVA: 0x000756C0 File Offset: 0x000742C0
	public static method __m2mep@?L_DeleteLeadDC@@$$FYAHPEAUHDC__@@@Z;

	// Token: 0x040001C1 RID: 449 RVA: 0x000756B0 File Offset: 0x000742B0
	public static method __m2mep@?L_GetBitmapAlpha@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001C2 RID: 450 RVA: 0x000756A0 File Offset: 0x000742A0
	public static method __m2mep@?L_SetBitmapAlpha@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x040001C3 RID: 451 RVA: 0x00075690 File Offset: 0x00074290
	public static method __m2mep@?L_SetBitmapAlphaValues@@$$FYAHPEAU_BITMAPHANDLE@@G@Z;

	// Token: 0x040001C4 RID: 452 RVA: 0x00075680 File Offset: 0x00074280
	public static method __m2mep@?L_ShearBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHK@Z;

	// Token: 0x040001C5 RID: 453 RVA: 0x00075670 File Offset: 0x00074270
	public static method __m2mep@?L_HasExpired@@$$FYAHXZ;

	// Token: 0x040001C6 RID: 454 RVA: 0x00075660 File Offset: 0x00074260
	public static method __m2mep@?L_SkipPath@@$$FYAPEB_WPEB_W@Z;

	// Token: 0x040001C7 RID: 455 RVA: 0x00075650 File Offset: 0x00074250
	public static method __m2mep@?L_IsMissingFile@@$$FYAHPEB_W@Z;

	// Token: 0x040001C8 RID: 456 RVA: 0x00075640 File Offset: 0x00074240
	public static method __m2mep@?L_CombineBitmapKrn@@$$FYAHPEAU_BITMAPHANDLE@@HHHH0HHI@Z;

	// Token: 0x040001C9 RID: 457 RVA: 0x00075630 File Offset: 0x00074230
	public static method __m2mep@?L_IntGetMinMaxValGray@@$$FYAHPEAU_BITMAPHANDLE@@PEA_J1@Z;

	// Token: 0x040001CA RID: 458 RVA: 0x00075620 File Offset: 0x00074220
	public static method __m2mep@?L_IntCheckShutdown@@$$FYAHXZ;

	// Token: 0x040001CB RID: 459 RVA: 0x00075610 File Offset: 0x00074210
	public static method __m2mep@?L_IntShutdown2@@$$FYAXI@Z;

	// Token: 0x040001CC RID: 460 RVA: 0x00075600 File Offset: 0x00074200
	public static method __m2mep@?L_AllocHugeMemory@@$$FYAPEAUtagHugeMemoryHandle@@I@Z;

	// Token: 0x040001CD RID: 461 RVA: 0x000755F0 File Offset: 0x000741F0
	public static method __m2mep@?L_FreeHugeMemory@@$$FYAXPEAUtagHugeMemoryHandle@@@Z;

	// Token: 0x040001CE RID: 462 RVA: 0x000755E0 File Offset: 0x000741E0
	public static method __m2mep@?L_AccessHugeMemory@@$$FYAHPEAUtagHugeMemoryHandle@@PEAPEAXII@Z;

	// Token: 0x040001CF RID: 463 RVA: 0x000755D0 File Offset: 0x000741D0
	public static method __m2mep@?L_ZeroHugeMemory@@$$FYAHPEAUtagHugeMemoryHandle@@II@Z;

	// Token: 0x040001D0 RID: 464 RVA: 0x000755C0 File Offset: 0x000741C0
	public static method __m2mep@?L_DuplicateLUT@@$$FYAHPEFAPEAUtagRGBQUAD@@PEFAIPEFAPEAUtagL_RGBQUAD16@@1I@Z;

	// Token: 0x040001D1 RID: 465 RVA: 0x000755B0 File Offset: 0x000741B0
	public static method __m2mep@?L_IsBitmapLUTLengthValid@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001D2 RID: 466 RVA: 0x000755A0 File Offset: 0x000741A0
	public static method __m2mep@?L_GetLUT16@@$$FYAPEAUtagL_RGBQUAD16@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001D3 RID: 467 RVA: 0x00075590 File Offset: 0x00074190
	public static method __m2mep@?L_BitmapHasMeaningfulAlpha@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001D4 RID: 468 RVA: 0x00075580 File Offset: 0x00074180
	public static method __m2mep@?L_IntBeginCopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0IPEAI@Z;

	// Token: 0x040001D5 RID: 469 RVA: 0x00075570 File Offset: 0x00074170
	public static method __m2mep@?L_IntEndCopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040001D6 RID: 470 RVA: 0x00075560 File Offset: 0x00074160
	public static method __m2mep@?L_IntCopyBitmapAccess@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001D7 RID: 471 RVA: 0x00075550 File Offset: 0x00074150
	public static method __m2mep@?L_IntAccessBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAH@Z;

	// Token: 0x040001D8 RID: 472 RVA: 0x00075540 File Offset: 0x00074140
	public static method __m2mep@?L_IntReleaseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x040001D9 RID: 473 RVA: 0x00075530 File Offset: 0x00074130
	public static method __m2mep@?L_StartResizeBitmap2@@$$J0YAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAXHH@Z;

	// Token: 0x040001DA RID: 474 RVA: 0x00075520 File Offset: 0x00074120
	public static method __m2mep@?L_InitBitmapWithCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@IHHHQEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DB RID: 475 RVA: 0x00075510 File Offset: 0x00074110
	public static method __m2mep@?L_CreateBitmapWithCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@IIIIIIPEAUtagRGBQUAD@@IPEAE_KQEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DC RID: 476 RVA: 0x00075500 File Offset: 0x00074100
	public static method __m2mep@?L_SetBitmapDataCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@QEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DD RID: 477 RVA: 0x000754F0 File Offset: 0x000740F0
	public static method __m2mep@?L_GetBitmapDataCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DE RID: 478 RVA: 0x000754E0 File Offset: 0x000740E0
	public static method __m2mep@?L_IntResizeBitmap@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001DF RID: 479 RVA: 0x000754D0 File Offset: 0x000740D0
	public static method __m2mep@?L_PadPixelData@@$$J0YAHPEAEHHHHH@Z;

	// Token: 0x040001E0 RID: 480 RVA: 0x000754C0 File Offset: 0x000740C0
	public static method __m2mep@?L_WriteEvent@@$$J0YAXPEB_WW4L_EVENT_LEVEL@@@Z;

	// Token: 0x040001E1 RID: 481 RVA: 0x000754B0 File Offset: 0x000740B0
	public static method __m2mep@?L_CopyMetaBitmap@@$$J0YAHPEAU_METABITMAP@@0@Z;

	// Token: 0x040001E2 RID: 482 RVA: 0x000754A0 File Offset: 0x000740A0
	public static method __m2mep@?L_CopyMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU1@H@Z;

	// Token: 0x040001E3 RID: 483 RVA: 0x00075490 File Offset: 0x00074090
	public static method __m2mep@?L_DeleteMetaBitmap@@$$J0YAXPEAU_METABITMAP@@@Z;

	// Token: 0x040001E4 RID: 484 RVA: 0x00075480 File Offset: 0x00074080
	public static method __m2mep@?L_GetMetafileInfo@@$$J0YAHPEAUHMETAFILE__@@PEAU_METABITMAP@@@Z;

	// Token: 0x040001E5 RID: 485 RVA: 0x00075470 File Offset: 0x00074070
	public static method __m2mep@?L_PaintMetaBitmap@@$$J0YAHPEAUHDC__@@PEAU_METABITMAP@@PEAUtagRECT@@@Z;

	// Token: 0x040001E6 RID: 486 RVA: 0x00075460 File Offset: 0x00074060
	public static method __m2mep@?L_AllocateMetaBitmapBits@@$$J0YAHPEAU_METABITMAP@@PEAPEAXPEAI@Z;

	// Token: 0x040001E7 RID: 487 RVA: 0x00075450 File Offset: 0x00074050
	public static method __m2mep@?L_LoadMetaBitmap@@$$J0YAHPEA_WPEAU_METABITMAP@@@Z;

	// Token: 0x040001E8 RID: 488 RVA: 0x00075440 File Offset: 0x00074040
	public static method __m2mep@?L_ParseMetaBits@@$$J0YAHPEAEIPEAU_METABITMAP@@H@Z;

	// Token: 0x040001E9 RID: 489 RVA: 0x00075430 File Offset: 0x00074030
	public static method __m2mep@?L_CopyLeadRgnPtr@@$$J0YAPEAXPEAXPEAH@Z;

	// Token: 0x040001EA RID: 490 RVA: 0x00075420 File Offset: 0x00074020
	public static method __m2mep@?L_CopyBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@0HH@Z;

	// Token: 0x040001EB RID: 491 RVA: 0x00075410 File Offset: 0x00074010
	public static method __m2mep@?L_IntRotateBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HHH@Z;

	// Token: 0x040001EC RID: 492 RVA: 0x00075400 File Offset: 0x00074000
	public static method __m2mep@?L_FlipBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001ED RID: 493 RVA: 0x000753F0 File Offset: 0x00073FF0
	public static method __m2mep@?L_ReverseBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001EE RID: 494 RVA: 0x000753E0 File Offset: 0x00073FE0
	public static method __m2mep@?L_SizeBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x040001EF RID: 495 RVA: 0x000753D0 File Offset: 0x00073FD0
	public static method __m2mep@?L_CopyLeadRgn@@$$J0YAHPEAPEAU_LEADRGN@@PEAU1@@Z;

	// Token: 0x040001F0 RID: 496 RVA: 0x000753C0 File Offset: 0x00073FC0
	public static method __m2mep@?L_ConvertHandleToRgn@@$$J0YAHPEAUHRGN__@@PEAPEAU_LEADRGN@@H@Z;

	// Token: 0x040001F1 RID: 497 RVA: 0x000753B0 File Offset: 0x00073FB0
	public static method __m2mep@?L_SetBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAU_LEADRGN@@I@Z;

	// Token: 0x040001F2 RID: 498 RVA: 0x000753A0 File Offset: 0x00073FA0
	public static method __m2mep@?L_OffsetLeadRgn@@$$J0YAHPEAU_LEADRGN@@HH@Z;

	// Token: 0x040001F3 RID: 499 RVA: 0x00075390 File Offset: 0x00073F90
	public static method __m2mep@?L_IntShearBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001F4 RID: 500 RVA: 0x00075380 File Offset: 0x00073F80
	public static method __m2mep@?L_IntSetBitmapRgnColor@@$$J0YAHPEAU_BITMAPHANDLE@@KI@Z;

	// Token: 0x040001F5 RID: 501 RVA: 0x00075370 File Offset: 0x00073F70
	public static method __m2mep@?L_IntSetBitmapRgnMagicWand@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKKIH@Z;

	// Token: 0x040001F6 RID: 502 RVA: 0x00075360 File Offset: 0x00073F60
	public static method __m2mep@?L_IntSetBitmapRgnRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x040001F7 RID: 503 RVA: 0x00075350 File Offset: 0x00073F50
	public static method __m2mep@?L_FlipLeadRgn@@$$J0YAHPEAU_LEADRGN@@H@Z;

	// Token: 0x040001F8 RID: 504 RVA: 0x00075340 File Offset: 0x00073F40
	public static method __m2mep@?L_RotateLeadRgn@@$$J0YAHPEAU_LEADRGN@@HHHHH@Z;

	// Token: 0x040001F9 RID: 505 RVA: 0x00075330 File Offset: 0x00073F30
	public static method __m2mep@?L_FrameBitmapRgn2@@$$J0YAHPEAUHDC__@@PEAUHRGN__@@PEAUtagRECT@@I@Z;

	// Token: 0x040001FA RID: 506 RVA: 0x00075320 File Offset: 0x00073F20
	public static method __m2mep@?L_GetDitherFlags@@$$J0YAXPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAH2@Z;

	// Token: 0x040001FB RID: 507 RVA: 0x00075310 File Offset: 0x00073F10
	public static method __m2mep@?L_IntGetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAPEAUHRGN__@@PEAH@Z;

	// Token: 0x040001FC RID: 508 RVA: 0x00075300 File Offset: 0x00073F00
	public static method __m2mep@?L_ConvertToMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001FD RID: 509 RVA: 0x000752F0 File Offset: 0x00073EF0
	public static method __m2mep@?L_ConvertFromMetafile@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x040001FE RID: 510 RVA: 0x000752E0 File Offset: 0x00073EE0
	public static method __m2mep@?L_ChangeToMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001FF RID: 511 RVA: 0x000752D0 File Offset: 0x00073ED0
	public static method __m2mep@?L_ChangeFromMetafile@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000200 RID: 512 RVA: 0x000752C0 File Offset: 0x00073EC0
	public static method __m2mep@?L_GetResizedRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAUtagRECT@@1PEAPEAUHRGN__@@PEAH@Z;

	// Token: 0x04000201 RID: 513 RVA: 0x000752B0 File Offset: 0x00073EB0
	public static method __m2mep@?L_SegmentsToRegion@@$$J0YAHPEAPEAU_LEADRGN@@PEBUtagPOINT@@PEBW4tagL_SEGMENTTYPE@@II@Z;

	// Token: 0x04000202 RID: 514 RVA: 0x000752A0 File Offset: 0x00073EA0
	public static method __m2mep@?L_RegionToSegments@@$$J0YAHPEAU_LEADRGN@@PEAPEAUtagPOINT@@PEAPEAW4tagL_SEGMENTTYPE@@PEAI@Z;

	// Token: 0x04000203 RID: 515 RVA: 0x00075290 File Offset: 0x00073E90
	public static method __m2mep@?L_FreeRegionSegments@@$$J0YAXPEAPEAUtagPOINT@@PEAPEAW4tagL_SEGMENTTYPE@@@Z;

	// Token: 0x04000204 RID: 516 RVA: 0x00075280 File Offset: 0x00073E80
	public static method __m2mep@?L_DIBToLead@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x04000205 RID: 517 RVA: 0x00075270 File Offset: 0x00073E70
	public static method __m2mep@?L_CheckPaintCallbackData@@$$J0YAHPEAU_PAINTCALLBACKDATA@@0PEAU_BITMAPHANDLE@@PEAUtagRECT@@@Z;

	// Token: 0x04000206 RID: 518 RVA: 0x00075260 File Offset: 0x00073E60
	public static method __m2mep@?L_AppendPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000207 RID: 519 RVA: 0x00075250 File Offset: 0x00073E50
	public static method __m2mep@?L_CancelPlaybackWait@@$$J0YAHPEAUHPLAYBACK__@@@Z;

	// Token: 0x04000208 RID: 520 RVA: 0x00075240 File Offset: 0x00073E40
	public static method __m2mep@?L_ChangeFromDDB@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUHBITMAP__@@PEAUHPALETTE__@@@Z;

	// Token: 0x04000209 RID: 521 RVA: 0x00075230 File Offset: 0x00073E30
	public static method __m2mep@?L_ChangeToDDB@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400020A RID: 522 RVA: 0x00075220 File Offset: 0x00073E20
	public static method __m2mep@?L_ClearPlaybackUpdateRect@@$$J0YAHPEAUHPLAYBACK__@@@Z;

	// Token: 0x0400020B RID: 523 RVA: 0x00075210 File Offset: 0x00073E10
	public static method __m2mep@?L_ClipboardReady@@$$J0YAHXZ;

	// Token: 0x0400020C RID: 524 RVA: 0x00075200 File Offset: 0x00073E00
	public static method __m2mep@?L_ConvertColorSpace@@$$J0YAHPEAE0HHH@Z;

	// Token: 0x0400020D RID: 525 RVA: 0x000751F0 File Offset: 0x00073DF0
	public static method __m2mep@?L_ConvertFromDDB@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUHBITMAP__@@PEAUHPALETTE__@@@Z;

	// Token: 0x0400020E RID: 526 RVA: 0x000751E0 File Offset: 0x00073DE0
	public static method __m2mep@?L_ConvertToDDB@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400020F RID: 527 RVA: 0x000751D0 File Offset: 0x00073DD0
	public static method __m2mep@?L_CopyFromClipboard@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000210 RID: 528 RVA: 0x000751C0 File Offset: 0x00073DC0
	public static method __m2mep@?L_CopyToClipboard@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000211 RID: 529 RVA: 0x000751B0 File Offset: 0x00073DB0
	public static method __m2mep@?L_CreatePaintPalette@@$$J0YAPEAUHPALETTE__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000212 RID: 530 RVA: 0x000751A0 File Offset: 0x00073DA0
	public static method __m2mep@?L_CreatePlayback@@$$J0YAHPEAPEAUHPLAYBACK__@@PEAU_BITMAPHANDLE@@PEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000213 RID: 531 RVA: 0x00075190 File Offset: 0x00073D90
	public static method __m2mep@?L_DestroyPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAPEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000214 RID: 532 RVA: 0x00075180 File Offset: 0x00073D80
	public static method __m2mep@?L_GetDisplayMode@@$$J0YAIXZ;

	// Token: 0x04000215 RID: 533 RVA: 0x00075170 File Offset: 0x00073D70
	public static method __m2mep@?L_GetPaintContrast@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000216 RID: 534 RVA: 0x00075160 File Offset: 0x00073D60
	public static method __m2mep@?L_GetPaintGamma@@$$J0YAIPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000217 RID: 535 RVA: 0x00075150 File Offset: 0x00073D50
	public static method __m2mep@?L_GetPaintIntensity@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000218 RID: 536 RVA: 0x00075140 File Offset: 0x00073D40
	public static method __m2mep@?L_GetPlaybackDelay@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x04000219 RID: 537 RVA: 0x00075130 File Offset: 0x00073D30
	public static method __m2mep@?L_GetPlaybackIndex@@$$J0YAHPEAUHPLAYBACK__@@PEAH@Z;

	// Token: 0x0400021A RID: 538 RVA: 0x00075120 File Offset: 0x00073D20
	public static method __m2mep@?L_GetPlaybackState@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x0400021B RID: 539 RVA: 0x00075110 File Offset: 0x00073D10
	public static method __m2mep@?L_GetPlaybackUpdateRect@@$$J0YAHPEAUHPLAYBACK__@@PEAUtagRECT@@H@Z;

	// Token: 0x0400021C RID: 540 RVA: 0x00075100 File Offset: 0x00073D00
	public static method __m2mep@?L_PaintDC@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x0400021D RID: 541 RVA: 0x000750F0 File Offset: 0x00073CF0
	public static method __m2mep@?L_PaintDCBuffer@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x0400021E RID: 542 RVA: 0x000750E0 File Offset: 0x00073CE0
	public static method __m2mep@?L_PaintDCOverlayCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@HPEAUtagRECT@@222I@Z;

	// Token: 0x0400021F RID: 543 RVA: 0x000750D0 File Offset: 0x00073CD0
	public static method __m2mep@?L_PaintDCBufferCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000220 RID: 544 RVA: 0x000750C0 File Offset: 0x00073CC0
	public static method __m2mep@?L_PaintDCCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000221 RID: 545 RVA: 0x000750B0 File Offset: 0x00073CB0
	public static method __m2mep@?L_PaintRgnDCCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000222 RID: 546 RVA: 0x000750A0 File Offset: 0x00073CA0
	public static method __m2mep@?L_PaintRgnDCBufferCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000223 RID: 547 RVA: 0x00075090 File Offset: 0x00073C90
	public static method __m2mep@?L_ProcessPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x04000224 RID: 548 RVA: 0x00075080 File Offset: 0x00073C80
	public static method __m2mep@?L_RGBtoHSV@@$$J0YA?AU_HSVREF@@K@Z;

	// Token: 0x04000225 RID: 549 RVA: 0x00075070 File Offset: 0x00073C70
	public static method __m2mep@?L_HSVtoRGB@@$$J0YAKU_HSVREF@@@Z;

	// Token: 0x04000226 RID: 550 RVA: 0x00075060 File Offset: 0x00073C60
	public static method __m2mep@?L_SetDisplayMode@@$$J0YAIII@Z;

	// Token: 0x04000227 RID: 551 RVA: 0x00075050 File Offset: 0x00073C50
	public static method __m2mep@?L_SetPaintContrast@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000228 RID: 552 RVA: 0x00075040 File Offset: 0x00073C40
	public static method __m2mep@?L_SetPaintGamma@@$$J0YAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000229 RID: 553 RVA: 0x00075030 File Offset: 0x00073C30
	public static method __m2mep@?L_SetPaintIntensity@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400022A RID: 554 RVA: 0x00075020 File Offset: 0x00073C20
	public static method __m2mep@?L_SetPlaybackIndex@@$$J0YAHPEAUHPLAYBACK__@@H@Z;

	// Token: 0x0400022B RID: 555 RVA: 0x00075010 File Offset: 0x00073C10
	public static method __m2mep@?L_UnderlayBitmap@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x0400022C RID: 556 RVA: 0x00075000 File Offset: 0x00073C00
	public static method __m2mep@?L_ValidatePlaybackLines@@$$J0YAHPEAUHPLAYBACK__@@HH@Z;

	// Token: 0x0400022D RID: 557 RVA: 0x00074FF0 File Offset: 0x00073BF0
	public static method __m2mep@?L_WindowLevel@@$$J0YAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@II@Z;

	// Token: 0x0400022E RID: 558 RVA: 0x00074FE0 File Offset: 0x00073BE0
	public static method __m2mep@?L_WindowLevelExt@@$$J0YAHPEAU_BITMAPHANDLE@@HHPEAUtagL_RGBQUAD16@@II@Z;

	// Token: 0x0400022F RID: 559 RVA: 0x00074FD0 File Offset: 0x00073BD0
	public static method __m2mep@?L_WindowLevelFillLUT@@$$J0YAHPEAUtagRGBQUAD@@IKKHHIIHHHI@Z;

	// Token: 0x04000230 RID: 560 RVA: 0x00074FC0 File Offset: 0x00073BC0
	public static method __m2mep@?L_WindowLevelFillLUT2@@$$J0YAHPEAUtagRGBQUAD@@IKKHHIIHHHI@Z;

	// Token: 0x04000231 RID: 561 RVA: 0x00074FB0 File Offset: 0x00073BB0
	public static method __m2mep@?L_WindowLevelFillLUTExt@@$$J0YAHPEAUtagL_RGBQUAD16@@IU1@1HHIIHHHI@Z;

	// Token: 0x04000232 RID: 562 RVA: 0x00074FA0 File Offset: 0x00073BA0
	public static method __m2mep@?L_GetBitmapClipSegments@@$$J0YAHPEAU_BITMAPHANDLE@@HPEAI1@Z;

	// Token: 0x04000233 RID: 563 RVA: 0x00074F90 File Offset: 0x00073B90
	public static method __m2mep@?L_GetBitmapClipSegmentsMax@@$$J0YAHPEAU_BITMAPHANDLE@@PEAI@Z;

	// Token: 0x04000234 RID: 564 RVA: 0x00074F80 File Offset: 0x00073B80
	public static method __m2mep@?L_PrintBitmap@@$$J0YAPEAUHDC__@@PEAU1@PEAU_BITMAPHANDLE@@HHHHH@Z;

	// Token: 0x04000235 RID: 565 RVA: 0x00074F70 File Offset: 0x00073B70
	public static method __m2mep@?L_PrintBitmapFast@@$$J0YAPEAUHDC__@@PEAU1@PEAU_BITMAPHANDLE@@HHHHH@Z;

	// Token: 0x04000236 RID: 566 RVA: 0x00074F60 File Offset: 0x00073B60
	public static method __m2mep@?L_ScreenCaptureBitmap@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUtagRECT@@@Z;

	// Token: 0x04000237 RID: 567 RVA: 0x00074F50 File Offset: 0x00073B50
	public static method __m2mep@?L_BitmapHasRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000238 RID: 568 RVA: 0x00074F40 File Offset: 0x00073B40
	public static method __m2mep@?L_CreateMaskFromBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000239 RID: 569 RVA: 0x00074F30 File Offset: 0x00073B30
	public static method __m2mep@?L_CurveToBezier@@$$J0YAHPEAU_CURVE@@PEAHPEAUtagPOINT@@@Z;

	// Token: 0x0400023A RID: 570 RVA: 0x00074F20 File Offset: 0x00073B20
	public static method __m2mep@?L_FrameBitmapRgn@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@I@Z;

	// Token: 0x0400023B RID: 571 RVA: 0x00074F10 File Offset: 0x00073B10
	public static method __m2mep@?L_ColorBitmapRgn@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@K@Z;

	// Token: 0x0400023C RID: 572 RVA: 0x00074F00 File Offset: 0x00073B00
	public static method __m2mep@?L_FreeBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400023D RID: 573 RVA: 0x00074EF0 File Offset: 0x00073AF0
	public static method __m2mep@?L_GetBitmapRgnArea@@$$J0YAHPEAU_BITMAPHANDLE@@PEA_K@Z;

	// Token: 0x0400023E RID: 574 RVA: 0x00074EE0 File Offset: 0x00073AE0
	public static method __m2mep@?L_GetBitmapRgnBounds@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@@Z;

	// Token: 0x0400023F RID: 575 RVA: 0x00074ED0 File Offset: 0x00073AD0
	public static method __m2mep@?L_GetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAPEAUHRGN__@@@Z;

	// Token: 0x04000240 RID: 576 RVA: 0x00074EC0 File Offset: 0x00073AC0
	public static method __m2mep@?L_IsPtInBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000241 RID: 577 RVA: 0x00074EB0 File Offset: 0x00073AB0
	public static method __m2mep@?L_OffsetBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000242 RID: 578 RVA: 0x00074EA0 File Offset: 0x00073AA0
	public static method __m2mep@?L_PaintRgnDC@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000243 RID: 579 RVA: 0x00074E90 File Offset: 0x00073A90
	public static method __m2mep@?L_PaintRgnDCBuffer@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000244 RID: 580 RVA: 0x00074E80 File Offset: 0x00073A80
	public static method __m2mep@?L_SetBitmapRgnColor@@$$J0YAHPEAU_BITMAPHANDLE@@KI@Z;

	// Token: 0x04000245 RID: 581 RVA: 0x00074E70 File Offset: 0x00073A70
	public static method __m2mep@?L_SetBitmapRgnColorHSVRange@@$$J0YAHPEAU_BITMAPHANDLE@@U_HSVREF@@1I@Z;

	// Token: 0x04000246 RID: 582 RVA: 0x00074E60 File Offset: 0x00073A60
	public static method __m2mep@?L_SetBitmapRgnColorRGBRange@@$$J0YAHPEAU_BITMAPHANDLE@@KKI@Z;

	// Token: 0x04000247 RID: 583 RVA: 0x00074E50 File Offset: 0x00073A50
	public static method __m2mep@?L_SetBitmapRgnMagicWand@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKI@Z;

	// Token: 0x04000248 RID: 584 RVA: 0x00074E40 File Offset: 0x00073A40
	public static method __m2mep@?L_SetBitmapRgnEllipse@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x04000249 RID: 585 RVA: 0x00074E30 File Offset: 0x00073A30
	public static method __m2mep@?L_SetBitmapRgnFromMask@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@0I@Z;

	// Token: 0x0400024A RID: 586 RVA: 0x00074E20 File Offset: 0x00073A20
	public static method __m2mep@?L_SetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUHRGN__@@I@Z;

	// Token: 0x0400024B RID: 587 RVA: 0x00074E10 File Offset: 0x00073A10
	public static method __m2mep@?L_SetBitmapRgnPolygon@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagPOINT@@III@Z;

	// Token: 0x0400024C RID: 588 RVA: 0x00074E00 File Offset: 0x00073A00
	public static method __m2mep@?L_SetBitmapRgnRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x0400024D RID: 589 RVA: 0x00074DF0 File Offset: 0x000739F0
	public static method __m2mep@?L_SetBitmapRgnRoundRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@HHI@Z;

	// Token: 0x0400024E RID: 590 RVA: 0x00074DE0 File Offset: 0x000739E0
	public static method __m2mep@?L_SetBitmapRgnCurve@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAU_CURVE@@I@Z;

	// Token: 0x0400024F RID: 591 RVA: 0x00074DD0 File Offset: 0x000739D0
	public static method __m2mep@?L_GetBitmapRgnData@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@HPEAX@Z;

	// Token: 0x04000250 RID: 592 RVA: 0x00074DC0 File Offset: 0x000739C0
	public static method __m2mep@?L_SetBitmapRgnData@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@HPEAXI@Z;

	// Token: 0x04000251 RID: 593 RVA: 0x00074DB0 File Offset: 0x000739B0
	public static method __m2mep@?L_SetBitmapRgnClip@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000252 RID: 594 RVA: 0x00074DA0 File Offset: 0x000739A0
	public static method __m2mep@?L_GetBitmapRgnClip@@$$J0YAHPEAU_BITMAPHANDLE@@PEAH@Z;

	// Token: 0x04000253 RID: 595 RVA: 0x00074D90 File Offset: 0x00073990
	public static method __m2mep@?L_GetBitmapRgnBoundsClip@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@@Z;

	// Token: 0x04000254 RID: 596 RVA: 0x00074D80 File Offset: 0x00073980
	public static method __m2mep@?L_ConvertFromWMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000255 RID: 597 RVA: 0x00074D70 File Offset: 0x00073970
	public static method __m2mep@?L_ConvertFromWMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@IIK@Z;

	// Token: 0x04000256 RID: 598 RVA: 0x00074D60 File Offset: 0x00073960
	public static method __m2mep@?L_ChangeFromWMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000257 RID: 599 RVA: 0x00074D50 File Offset: 0x00073950
	public static method __m2mep@?L_ChangeFromWMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@IIK@Z;

	// Token: 0x04000258 RID: 600 RVA: 0x00074D40 File Offset: 0x00073940
	public static method __m2mep@?L_ConvertToWMF@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000259 RID: 601 RVA: 0x00074D30 File Offset: 0x00073930
	public static method __m2mep@?L_ChangeToWMF@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400025A RID: 602 RVA: 0x00074D20 File Offset: 0x00073920
	public static method __m2mep@?L_ConvertFromEMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@II@Z;

	// Token: 0x0400025B RID: 603 RVA: 0x00074D10 File Offset: 0x00073910
	public static method __m2mep@?L_ConvertFromEMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@IIK@Z;

	// Token: 0x0400025C RID: 604 RVA: 0x00074D00 File Offset: 0x00073900
	public static method __m2mep@?L_ChangeFromEMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@II@Z;

	// Token: 0x0400025D RID: 605 RVA: 0x00074CF0 File Offset: 0x000738F0
	public static method __m2mep@?L_ChangeFromEMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@IIK@Z;

	// Token: 0x0400025E RID: 606 RVA: 0x00074CE0 File Offset: 0x000738E0
	public static method __m2mep@?L_ConvertToEMF@@$$J0YAPEAUHENHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400025F RID: 607 RVA: 0x00074CD0 File Offset: 0x000738D0
	public static method __m2mep@?L_ChangeToEMF@@$$J0YAPEAUHENHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000260 RID: 608 RVA: 0x00074CC0 File Offset: 0x000738C0
	public static method __m2mep@?L_PaintDCOverlay@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@HPEAUtagRECT@@222I@Z;

	// Token: 0x04000261 RID: 609 RVA: 0x00074CB0 File Offset: 0x000738B0
	public static method __m2mep@?L_SetBitmapRgnBorder@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKKI@Z;

	// Token: 0x04000262 RID: 610 RVA: 0x00074CA0 File Offset: 0x000738A0
	public static method __m2mep@?L_CalculatePaintModeRectangle@@$$J0YAHIIPEAUtagRECT@@III@Z;

	// Token: 0x04000263 RID: 611 RVA: 0x00074C90 File Offset: 0x00073890
	public static method __m2mep@?L_PaintDCCMYKArray@@$$J0YAHPEAUHDC__@@PEAPEAU_BITMAPHANDLE@@IPEAUtagRECT@@222IPEAX@Z;

	// Token: 0x04000264 RID: 612 RVA: 0x00074C80 File Offset: 0x00073880
	public static method __m2mep@?L_DoubleBufferEnable@@$$J0YAHPEAXH@Z;

	// Token: 0x04000265 RID: 613 RVA: 0x00074C70 File Offset: 0x00073870
	public static method __m2mep@?L_DoubleBufferCreateHandle@@$$J0YAHPEAPEAX@Z;

	// Token: 0x04000266 RID: 614 RVA: 0x00074C60 File Offset: 0x00073860
	public static method __m2mep@?L_DoubleBufferDestroyHandle@@$$J0YAHPEAX@Z;

	// Token: 0x04000267 RID: 615 RVA: 0x00074C50 File Offset: 0x00073850
	public static method __m2mep@?L_DoubleBufferBegin@@$$J0YAPEAUHDC__@@PEAXPEAU1@HH@Z;

	// Token: 0x04000268 RID: 616 RVA: 0x00074C40 File Offset: 0x00073840
	public static method __m2mep@?L_DoubleBufferEnd@@$$J0YAHPEAXPEAUHDC__@@@Z;

	// Token: 0x04000269 RID: 617 RVA: 0x00074C30 File Offset: 0x00073830
	public static method __m2mep@?L_StartMagGlass@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@PEAU_MAGGLASSOPTIONS@@P6AH0HHPEAE_KPEAX@Z6@Z;

	// Token: 0x0400026A RID: 618 RVA: 0x00074C20 File Offset: 0x00073820
	public static method __m2mep@?L_StopMagGlass@@$$J0YAHPEAUHWND__@@@Z;

	// Token: 0x0400026B RID: 619 RVA: 0x00074C10 File Offset: 0x00073810
	public static method __m2mep@?L_UpdateMagGlassRect@@$$J0YAHPEAUHWND__@@PEAUtagRECT@@@Z;

	// Token: 0x0400026C RID: 620 RVA: 0x00074C00 File Offset: 0x00073800
	public static method __m2mep@?L_UpdateMagGlassPaintFlags@@$$J0YAHPEAUHWND__@@I@Z;

	// Token: 0x0400026D RID: 621 RVA: 0x00074BF0 File Offset: 0x000737F0
	public static method __m2mep@?L_UpdateMagGlass@@$$J0YAHPEAUHWND__@@PEAKPEAEHHH@Z;

	// Token: 0x0400026E RID: 622 RVA: 0x00074BE0 File Offset: 0x000737E0
	public static method __m2mep@?L_UpdateMagGlassBitmap@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400026F RID: 623 RVA: 0x00074BD0 File Offset: 0x000737D0
	public static method __m2mep@?L_WindowHasMagGlass@@$$J0YAHPEAUHWND__@@@Z;

	// Token: 0x04000270 RID: 624 RVA: 0x00074BC0 File Offset: 0x000737C0
	public static method __m2mep@?L_SetMagGlassOwnerDrawCallback@@$$J0YAHPEAUHWND__@@P6AH0PEAUHDC__@@HHPEAUtagRECT@@PEAX@Z3@Z;

	// Token: 0x04000271 RID: 625 RVA: 0x00074BB0 File Offset: 0x000737B0
	public static method __m2mep@?L_SetMagGlassPaintOptions@@$$J0YAHPEAUHWND__@@PEAU_MAGGLASSPAINTOPTIONS@@@Z;

	// Token: 0x04000272 RID: 626 RVA: 0x00074BA0 File Offset: 0x000737A0
	public static method __m2mep@?L_ShowMagGlass@@$$J0YAHPEAUHWND__@@H@Z;

	// Token: 0x04000273 RID: 627 RVA: 0x00074B90 File Offset: 0x00073790
	public static method __m2mep@?L_SetMagGlassPos@@$$J0YAHPEAUHWND__@@HH@Z;

	// Token: 0x04000274 RID: 628 RVA: 0x00074B80 File Offset: 0x00073780
	public static method __m2mep@?L_UpdateMagGlassShape@@$$J0YAHPEAUHWND__@@IPEAUHRGN__@@@Z;

	// Token: 0x04000275 RID: 629 RVA: 0x00074B70 File Offset: 0x00073770
	public static method __m2mep@?L_CreateGdiPlusPaintCallbacks@@$$J0YAHQEAU_GDIPLUSPAINTCALLBACKOPTIONS@@PEAU_BITMAPHANDLE@@PEAU_PAINTCALLBACKDATA@@@Z;

	// Token: 0x04000276 RID: 630 RVA: 0x00074B60 File Offset: 0x00073760
	public static method __m2mep@?L_FreeGdiPlusPaintCallbacks@@$$J0YAHPEAU_PAINTCALLBACKDATA@@@Z;

	// Token: 0x04000277 RID: 631 RVA: 0x00074B50 File Offset: 0x00073750
	public static method __m2mep@?L_AutoDocumentBinarization@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000278 RID: 632 RVA: 0x00074B40 File Offset: 0x00073740
	public static method __m2mep@?L_AnalyzeBarcode@@$$FYAHPEAU_BITMAPHANDLE@@PEAHPEAUtagRECT@@I@Z;

	// Token: 0x04000279 RID: 633 RVA: 0x00074B30 File Offset: 0x00073730
	public static method __m2mep@?L_AutoLineRemove@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400027A RID: 634 RVA: 0x00074B20 File Offset: 0x00073720
	public static method __m2mep@?L_DocumentSegmentBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAHI@Z;

	// Token: 0x0400027B RID: 635 RVA: 0x00074B10 File Offset: 0x00073710
	public static method __m2mep@?L_IsFigureImage@@$$FYAHPEAU_BITMAPHANDLE@@PEAH@Z;

	// Token: 0x0400027C RID: 636 RVA: 0x00074B00 File Offset: 0x00073700
	public static method __m2mep@?L_MICRDetection@@$$FYAHPEAU_BITMAPHANDLE@@UtagRECT@@PEAU2@I@Z;

	// Token: 0x0400027D RID: 637 RVA: 0x00074AF0 File Offset: 0x000736F0
	public static method __m2mep@?L_CLAHE@@$$FYAHPEAU_BITMAPHANDLE@@MIMII@Z;

	// Token: 0x0400027E RID: 638 RVA: 0x00074AE0 File Offset: 0x000736E0
	public static method __m2mep@?L_Keystone@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagPOINT@@0@Z;

	// Token: 0x0400027F RID: 639 RVA: 0x00074AD0 File Offset: 0x000736D0
	public static method __m2mep@?L_BlurDetection@@$$FYAHPEAU_BITMAPHANDLE@@PEAHPEAN@Z;

	// Token: 0x04000280 RID: 640 RVA: 0x00074AC0 File Offset: 0x000736C0
	public static method __m2mep@?L_MRZDetection@@$$FYAHPEAU_BITMAPHANDLE@@UtagRECT@@PEAU2@@Z;

	// Token: 0x04000281 RID: 641 RVA: 0x00074AB0 File Offset: 0x000736B0
	public static method __m2mep@?L_PerspectiveDeskew@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000282 RID: 642 RVA: 0x00074AA0 File Offset: 0x000736A0
	public static method __m2mep@?L_SignalToNoiseRatio@@$$FYAHPEAU_BITMAPHANDLE@@PEAM@Z;

	// Token: 0x04000283 RID: 643 RVA: 0x00074A90 File Offset: 0x00073690
	public static method __m2mep@?L_GlareDetection@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000284 RID: 644 RVA: 0x00074A80 File Offset: 0x00073680
	public static method __m2mep@?L_TextBlurFree@@$$FYAXPEAUtagRECT@@0@Z;

	// Token: 0x04000285 RID: 645 RVA: 0x00074A70 File Offset: 0x00073670
	public static method __m2mep@?L_TextBlurDetector@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAUtagRECT@@PEAH12PEAU2@@Z;

	// Token: 0x04000286 RID: 646 RVA: 0x00074A60 File Offset: 0x00073660
	public static method __m2mep@?L_FreeManualPerspectiveDeskewBitmap@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000287 RID: 647 RVA: 0x00074A50 File Offset: 0x00073650
	public static method __m2mep@?L_ManualPerspectiveDeskew@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_MANUALPERSPECTIVEDESKEWPOINTS@@PEAPEAU1@@Z;

	// Token: 0x04000288 RID: 648 RVA: 0x00074A40 File Offset: 0x00073640
	public static method __m2mep@?L_WatershedBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAUtagPOINT@@PEAHH@Z;

	// Token: 0x04000289 RID: 649 RVA: 0x00074A30 File Offset: 0x00073630
	public static method __m2mep@?L_AlignImages@@$$FYAHPEAU_BITMAPHANDLE@@0PEAPEAU1@PEAUtagPOINT@@2HI@Z;

	// Token: 0x0400028A RID: 650 RVA: 0x00074A20 File Offset: 0x00073620
	public static method __m2mep@?L_OtsuThreshold@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400028B RID: 651 RVA: 0x00074A10 File Offset: 0x00073610
	public static method __m2mep@?L_LevelsetBitmapRgn@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x0400028C RID: 652 RVA: 0x00074A00 File Offset: 0x00073600
	public static method __m2mep@?L_LambdaConnectedness@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400028D RID: 653 RVA: 0x000749F0 File Offset: 0x000735F0
	public static method __m2mep@?L_KMeansBitmapSegmentation@@$$FYAHPEAU_BITMAPHANDLE@@IPEAPEAKPEAHPEAKI@Z;

	// Token: 0x0400028E RID: 654 RVA: 0x000749E0 File Offset: 0x000735E0
	public static method __m2mep@?L_FreeKmeansOutput@@$$FYAXPEAK@Z;

	// Token: 0x0400028F RID: 655 RVA: 0x000749D0 File Offset: 0x000735D0
	public static method __m2mep@?L_GWireInit@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAPEAUGWIREHANDLE__@@H@Z;

	// Token: 0x04000290 RID: 656 RVA: 0x000749C0 File Offset: 0x000735C0
	public static method __m2mep@?L_GWireSetSeedPoint@@$$FYAHPEAUGWIREHANDLE__@@UtagPOINT@@@Z;

	// Token: 0x04000291 RID: 657 RVA: 0x000749B0 File Offset: 0x000735B0
	public static method __m2mep@?L_GWireGetMinPath@@$$FYAHPEAUGWIREHANDLE__@@UtagPOINT@@PEAPEAU2@PEAH@Z;

	// Token: 0x04000292 RID: 658 RVA: 0x000749A0 File Offset: 0x000735A0
	public static method __m2mep@?L_DestroyGWireHandle@@$$FYAXPEAUGWIREHANDLE__@@@Z;

	// Token: 0x04000293 RID: 659 RVA: 0x00074990 File Offset: 0x00073590
	public static method __m2mep@?L_FreeGWirePath@@$$FYAXPEAUtagPOINT@@@Z;

	// Token: 0x04000294 RID: 660 RVA: 0x00074980 File Offset: 0x00073580
	public static method __m2mep@?L_GetAutoTrimRect@@$$FYAHPEAU_BITMAPHANDLE@@IPEAUtagRECT@@I@Z;

	// Token: 0x04000295 RID: 661 RVA: 0x00074970 File Offset: 0x00073570
	public static method __m2mep@?L_AutoTrimBitmap@@$$FYAHPEAU_BITMAPHANDLE@@II@Z;

	// Token: 0x04000296 RID: 662 RVA: 0x00074960 File Offset: 0x00073560
	public static method __m2mep@?L_DespeckleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000297 RID: 663 RVA: 0x00074950 File Offset: 0x00073550
	public static method __m2mep@?L_MinFilterBitmap@@$$FYAHPEAU_BITMAPHANDLE@@II@Z;

	// Token: 0x04000298 RID: 664 RVA: 0x00074940 File Offset: 0x00073540
	public static method __m2mep@?L_MaxFilterBitmap@@$$FYAHPEAU_BITMAPHANDLE@@II@Z;

	// Token: 0x04000299 RID: 665 RVA: 0x00074930 File Offset: 0x00073530
	public static method __m2mep@?L_GetMinMaxBits@@$$FYAHPEAU_BITMAPHANDLE@@PEAH1I@Z;

	// Token: 0x0400029A RID: 666 RVA: 0x00074920 File Offset: 0x00073520
	public static method __m2mep@?L_GetMinMaxVal@@$$FYAHPEAU_BITMAPHANDLE@@PEAH1I@Z;

	// Token: 0x0400029B RID: 667 RVA: 0x00074910 File Offset: 0x00073510
	public static method __m2mep@?L_MedianFilterBitmap@@$$FYAHPEAU_BITMAPHANDLE@@II@Z;

	// Token: 0x0400029C RID: 668 RVA: 0x00074900 File Offset: 0x00073500
	public static method __m2mep@?L_ConvertBitmapSignedToUnsigned@@$$FYAHPEAU_BITMAPHANDLE@@II@Z;

	// Token: 0x0400029D RID: 669 RVA: 0x000748F0 File Offset: 0x000734F0
	public static method __m2mep@?L_WindowLevelBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@IHI@Z;

	// Token: 0x0400029E RID: 670 RVA: 0x000748E0 File Offset: 0x000734E0
	public static method __m2mep@?L_WindowLevelBitmapExt@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAUtagL_RGBQUAD16@@IHI@Z;

	// Token: 0x0400029F RID: 671 RVA: 0x000748D0 File Offset: 0x000734D0
	public static method __m2mep@?L_AutoBinarizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@II@Z;

	// Token: 0x040002A0 RID: 672 RVA: 0x000748C0 File Offset: 0x000734C0
	public static method __m2mep@?L_InvertedPageBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAHI@Z;

	// Token: 0x040002A1 RID: 673 RVA: 0x000748B0 File Offset: 0x000734B0
	public static method __m2mep@?L_SmoothBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_SMOOTH@@P6AHIHHHIPEAX@Z2I@Z;

	// Token: 0x040002A2 RID: 674 RVA: 0x000748A0 File Offset: 0x000734A0
	public static method __m2mep@?L_LineRemoveBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_LINEREMOVE@@P6AHPEAUHRGN__@@HHHPEAX@Z3I@Z;

	// Token: 0x040002A3 RID: 675 RVA: 0x00074890 File Offset: 0x00073490
	public static method __m2mep@?L_BorderRemoveBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_BORDERREMOVE@@P6AHPEAUHRGN__@@IPEAUtagRECT@@PEAX@Z4I@Z;

	// Token: 0x040002A4 RID: 676 RVA: 0x00074880 File Offset: 0x00073480
	public static method __m2mep@?L_InvertedTextBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_INVERTEDTEXT@@P6AHPEAUHRGN__@@PEAUtagRECT@@HHPEAX@Z4I@Z;

	// Token: 0x040002A5 RID: 677 RVA: 0x00074870 File Offset: 0x00073470
	public static method __m2mep@?L_DotRemoveBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_DOTREMOVE@@P6AHPEAUHRGN__@@PEAUtagRECT@@HHPEAX@Z4I@Z;

	// Token: 0x040002A6 RID: 678 RVA: 0x00074860 File Offset: 0x00073460
	public static method __m2mep@?L_HolePunchRemoveBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_HOLEPUNCH@@P6AHPEAUHRGN__@@PEAUtagRECT@@HHHHPEAX@Z4I@Z;

	// Token: 0x040002A7 RID: 679 RVA: 0x00074850 File Offset: 0x00073450
	public static method __m2mep@?L_StapleRemoveBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_STAPLE@@P6AHPEAUHRGN__@@PEAUtagRECT@@IIPEAX@Z4I@Z;

	// Token: 0x040002A8 RID: 680 RVA: 0x00074840 File Offset: 0x00073440
	public static method __m2mep@?L_HalfToneBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IHIPEAUHBITMAPLIST__@@I@Z;

	// Token: 0x040002A9 RID: 681 RVA: 0x00074830 File Offset: 0x00073430
	public static method __m2mep@?L_FrqFilterMaskBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_FTARRAY@@HI@Z;

	// Token: 0x040002AA RID: 682 RVA: 0x00074820 File Offset: 0x00073420
	public static method __m2mep@?L_AllocFTArray@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAU_FTARRAY@@II@Z;

	// Token: 0x040002AB RID: 683 RVA: 0x00074810 File Offset: 0x00073410
	public static method __m2mep@?L_FreeFTArray@@$$FYAHPEAU_FTARRAY@@I@Z;

	// Token: 0x040002AC RID: 684 RVA: 0x00074800 File Offset: 0x00073400
	public static method __m2mep@?L_CorrelationBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0PEAUtagPOINT@@IPEAIIIII@Z;

	// Token: 0x040002AD RID: 685 RVA: 0x000747F0 File Offset: 0x000733F0
	public static method __m2mep@?L_ShiftBitmapData@@$$FYAHPEAU_BITMAPHANDLE@@0IIIII@Z;

	// Token: 0x040002AE RID: 686 RVA: 0x000747E0 File Offset: 0x000733E0
	public static method __m2mep@?L_SelectBitmapData@@$$FYAHPEAU_BITMAPHANDLE@@0KIIIHI@Z;

	// Token: 0x040002AF RID: 687 RVA: 0x000747D0 File Offset: 0x000733D0
	public static method __m2mep@?L_ColorizeGrayBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0PEAU_LTGRAYCOLOR@@II@Z;

	// Token: 0x040002B0 RID: 688 RVA: 0x000747C0 File Offset: 0x000733C0
	public static method __m2mep@?L_IsRegMarkBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IIIIII@Z;

	// Token: 0x040002B1 RID: 689 RVA: 0x000747B0 File Offset: 0x000733B0
	public static method __m2mep@?L_GetMarksCenterMassBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagPOINT@@1II@Z;

	// Token: 0x040002B2 RID: 690 RVA: 0x000747A0 File Offset: 0x000733A0
	public static method __m2mep@?L_SearchRegMarksBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_SEARCHMARKS@@II@Z;

	// Token: 0x040002B3 RID: 691 RVA: 0x00074790 File Offset: 0x00073390
	public static method __m2mep@?L_GetTransformationParameters@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagPOINT@@1PEAH22PEAI3I@Z;

	// Token: 0x040002B4 RID: 692 RVA: 0x00074780 File Offset: 0x00073380
	public static method __m2mep@?L_CorrelationListBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAUHBITMAPLIST__@@PEAUtagPOINT@@PEAII3IIII@Z;

	// Token: 0x040002B5 RID: 693 RVA: 0x00074770 File Offset: 0x00073370
	public static method __m2mep@?L_SetKaufmannRgnBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0HHHHUtagPOINT@@HPEA_KII@Z;

	// Token: 0x040002B6 RID: 694 RVA: 0x00074760 File Offset: 0x00073360
	public static method __m2mep@?L_SliceBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_SLICEBITMAPOPTIONS@@PEAHP6AH0PEAUtagRECT@@HPEAX@Z4I@Z;

	// Token: 0x040002B7 RID: 695 RVA: 0x00074750 File Offset: 0x00073350
	public static method __m2mep@?L_ShiftMinimumToZero@@$$FYAHPEAU_BITMAPHANDLE@@PEAII@Z;

	// Token: 0x040002B8 RID: 696 RVA: 0x00074740 File Offset: 0x00073340
	public static method __m2mep@?L_ShiftZeroToNegative@@$$FYAHPEAU_BITMAPHANDLE@@HHHHHI@Z;

	// Token: 0x040002B9 RID: 697 RVA: 0x00074730 File Offset: 0x00073330
	public static method __m2mep@?L_IntFreeZoneData@@$$FYAHPEAU_LEADZONE@@@Z;

	// Token: 0x040002BA RID: 698 RVA: 0x00074720 File Offset: 0x00073320
	public static method __m2mep@?L_IntAutoZoneBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAU_LEADZONE@@PEAIIP6AHPEAUtagRECT@@IPEAX@Z422PEAPEAU3@PEAHPEAPEAU1@67PEAPEAH@Z;

	// Token: 0x040002BB RID: 699 RVA: 0x00074710 File Offset: 0x00073310
	public static method __m2mep@?L_FreeZoneData@@$$FYAHPEAU_LEADZONE@@H@Z;

	// Token: 0x040002BC RID: 700 RVA: 0x00074700 File Offset: 0x00073300
	public static method __m2mep@?L_AutoZoneBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAU_LEADZONE@@PEAIIP6AHPEAUtagRECT@@IPEAX@Z4@Z;

	// Token: 0x040002BD RID: 701 RVA: 0x000746F0 File Offset: 0x000732F0
	public static method __m2mep@?L_DeskewBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAHKI@Z;

	// Token: 0x040002BE RID: 702 RVA: 0x000746E0 File Offset: 0x000732E0
	public static method __m2mep@?L_FFTBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_FTARRAY@@I@Z;

	// Token: 0x040002BF RID: 703 RVA: 0x000746D0 File Offset: 0x000732D0
	public static method __m2mep@?L_FTDisplayBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_FTARRAY@@I@Z;

	// Token: 0x040002C0 RID: 704 RVA: 0x000746C0 File Offset: 0x000732C0
	public static method __m2mep@?L_DFTBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_FTARRAY@@PEAUtagRECT@@I@Z;

	// Token: 0x040002C1 RID: 705 RVA: 0x000746B0 File Offset: 0x000732B0
	public static method __m2mep@?L_FrqFilterBitmap@@$$FYAHPEAU_FTARRAY@@PEAUtagRECT@@I@Z;

	// Token: 0x040002C2 RID: 706 RVA: 0x000746A0 File Offset: 0x000732A0
	public static method __m2mep@?L_SubtractBackgroundBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IIII@Z;

	// Token: 0x040002C3 RID: 707 RVA: 0x00074690 File Offset: 0x00073290
	public static method __m2mep@?L_ApplyModalityLUT@@$$FYAHPEAU_BITMAPHANDLE@@PEAGPEAU_DICOMLUTDESCRIPTOR@@I@Z;

	// Token: 0x040002C4 RID: 708 RVA: 0x00074680 File Offset: 0x00073280
	public static method __m2mep@?L_ApplyLinearModalityLUT@@$$FYAHPEAU_BITMAPHANDLE@@NNI@Z;

	// Token: 0x040002C5 RID: 709 RVA: 0x00074670 File Offset: 0x00073270
	public static method __m2mep@?L_ApplyVOILUT@@$$FYAHPEAU_BITMAPHANDLE@@PEAGPEAU_DICOMLUTDESCRIPTOR@@I@Z;

	// Token: 0x040002C6 RID: 710 RVA: 0x00074660 File Offset: 0x00073260
	public static method __m2mep@?L_ApplyLinearVOILUT@@$$FYAHPEAU_BITMAPHANDLE@@NNI@Z;

	// Token: 0x040002C7 RID: 711 RVA: 0x00074650 File Offset: 0x00073250
	public static method __m2mep@?L_GetLinearVOILUT@@$$FYAHPEAU_BITMAPHANDLE@@PEAN1I@Z;

	// Token: 0x040002C8 RID: 712 RVA: 0x00074640 File Offset: 0x00073240
	public static method __m2mep@?L_CountLUTColors@@$$FYAHPEAUtagRGBQUAD@@IPEAIPEAHI@Z;

	// Token: 0x040002C9 RID: 713 RVA: 0x00074630 File Offset: 0x00073230
	public static method __m2mep@?L_CountLUTColorsExt@@$$FYAHPEAUtagL_RGBQUAD16@@IPEAIPEAHI@Z;

	// Token: 0x040002CA RID: 714 RVA: 0x00074620 File Offset: 0x00073220
	public static method __m2mep@?L_MultiScaleEnhancementBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IIIIII@Z;

	// Token: 0x040002CB RID: 715 RVA: 0x00074610 File Offset: 0x00073210
	public static method __m2mep@?L_DigitalSubtractBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040002CC RID: 716 RVA: 0x00074600 File Offset: 0x00073200
	public static method __m2mep@?L_ApplyTransformationParameters@@$$FYAHPEAU_BITMAPHANDLE@@HHHIII@Z;

	// Token: 0x040002CD RID: 717 RVA: 0x000745F0 File Offset: 0x000731F0
	public static method __m2mep@?L_ConvertBitmapUnsignedToSigned@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040002CE RID: 718 RVA: 0x000745E0 File Offset: 0x000731E0
	public static method __m2mep@?L_HalfTonePatternBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IIIIHKKI@Z;

	// Token: 0x040002CF RID: 719 RVA: 0x000745D0 File Offset: 0x000731D0
	public static method __m2mep@?L_OMR@@$$FYAHPEAU_BITMAPHANDLE@@PEAU_tagOMRZONE@@II@Z;

	// Token: 0x040002D0 RID: 720 RVA: 0x000745C0 File Offset: 0x000731C0
	public static method __m2mep@?L_GetBitmapBackgroundColor@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRECT@@IPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040002D1 RID: 721 RVA: 0x00026640 File Offset: 0x00025240
	internal static $ArrayType$$$BY0BJ@$$CB_W ??_C@_1DC@NGHKLKKP@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AAD?$AAa?$AAt?$AAa?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x040002D2 RID: 722 RVA: 0x00026672 File Offset: 0x00025272
	internal static $ArrayType$$$BY00$$CBD ??_C@_00CNPNBAHC@?$AA@;

	// Token: 0x040002D3 RID: 723 RVA: 0x00076D20 File Offset: 0x00075920
	public static method __m2mep@??$L_CopyMemory@DD@LT_Namespace@@$$FYAXPEADPEBD_K@Z;

	// Token: 0x040002D4 RID: 724 RVA: 0x00076D10 File Offset: 0x00075910
	public static method __m2mep@??$NewArray@D@LT_Namespace@@$$FYAPEADHPEB_WPEAD@Z;

	// Token: 0x040002D5 RID: 725 RVA: 0x00076D00 File Offset: 0x00075900
	public static method __m2mep@??$DeleteArray@D@LT_Namespace@@$$FYAXHPEA_WPEAD@Z;

	// Token: 0x040002D6 RID: 726 RVA: 0x00076CF0 File Offset: 0x000758F0
	public static method __m2mep@??$L_SetMemory@U_tagBarCodeData@@@LT_Namespace@@$$FYAXPEAU_tagBarCodeData@@H_K@Z;

	// Token: 0x040002D7 RID: 727 RVA: 0x00026678 File Offset: 0x00025278
	internal static $ArrayType$$$BY0BF@$$CB_W ??_C@_1CK@MCLLELOC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AA2?$AAU?$AA?2?$AAM?$AA2?$AAU?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@;

	// Token: 0x040002D8 RID: 728 RVA: 0x00076CE0 File Offset: 0x000758E0
	public static method __m2mep@??$L_SetMemory@D@LT_Namespace@@$$FYAXPEADH_K@Z;

	// Token: 0x040002D9 RID: 729 RVA: 0x00076CD0 File Offset: 0x000758D0
	public static method __m2mep@??$L_SetMemory@U_tagBarCodeColor@@@LT_Namespace@@$$FYAXPEAU_tagBarCodeColor@@H_K@Z;

	// Token: 0x040002DA RID: 730 RVA: 0x00076CC0 File Offset: 0x000758C0
	public static method __m2mep@??$L_SetMemory@U_tagBarCode1D@@@LT_Namespace@@$$FYAXPEAU_tagBarCode1D@@H_K@Z;

	// Token: 0x040002DB RID: 731 RVA: 0x00076CB0 File Offset: 0x000758B0
	public static method __m2mep@??$L_SetMemory@U_tagBarCodeWritePDF@@@LT_Namespace@@$$FYAXPEAU_tagBarCodeWritePDF@@H_K@Z;

	// Token: 0x040002DC RID: 732 RVA: 0x00076CA0 File Offset: 0x000758A0
	public static method __m2mep@??$L_SetMemory@U_tagBARCODEWRITEDM@@@LT_Namespace@@$$FYAXPEAU_tagBARCODEWRITEDM@@H_K@Z;

	// Token: 0x040002DD RID: 733 RVA: 0x00076C90 File Offset: 0x00075890
	public static method __m2mep@??$L_SetMemory@U_tagBARCODEWRITEQR@@@LT_Namespace@@$$FYAXPEAU_tagBARCODEWRITEQR@@H_K@Z;

	// Token: 0x040002DE RID: 734 RVA: 0x00076C80 File Offset: 0x00075880
	public static method __m2mep@??$L_SetMemory@U_tagBARCODEWRITEAZTEC@@@LT_Namespace@@$$FYAXPEAU_tagBARCODEWRITEAZTEC@@H_K@Z;

	// Token: 0x040002DF RID: 735 RVA: 0x00076C70 File Offset: 0x00075870
	public static method __m2mep@??$L_SetMemory@U_tagBARCODEWRITEMAXI@@@LT_Namespace@@$$FYAXPEAU_tagBARCODEWRITEMAXI@@H_K@Z;

	// Token: 0x040002E0 RID: 736 RVA: 0x00076C60 File Offset: 0x00075860
	public static method __m2mep@??$L_SetMemory@U_tagBARCODEWRITEMICROQR@@@LT_Namespace@@$$FYAXPEAU_tagBARCODEWRITEMICROQR@@H_K@Z;

	// Token: 0x040002E1 RID: 737 RVA: 0x00076C50 File Offset: 0x00075850
	public static method __m2mep@??$L_SetMemory@U_tagBarCodeReadPDF@@@LT_Namespace@@$$FYAXPEAU_tagBarCodeReadPDF@@H_K@Z;

	// Token: 0x040002E2 RID: 738 RVA: 0x000266B0 File Offset: 0x000252B0
	internal static $ArrayType$$$BY0CD@$$CB_W ??_C@_1EG@JCNBGMOB@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAb?$AAa?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAa?$AAr?$AAC?$AAo?$AAd?$AAe?$AA?4?$AAc@;

	// Token: 0x040002E3 RID: 739 RVA: 0x000744D8 File Offset: 0x000730D8
	internal unsafe static int* pLTPrm;

	// Token: 0x040002E4 RID: 740 RVA: 0x000744C0 File Offset: 0x000730C0
	internal static $ArrayType$$$BY0BF@D pBC;

	// Token: 0x040002E5 RID: 741 RVA: 0x00076C40 File Offset: 0x00075840
	public static method __m2mep@??$L_SetMemory@E@LT_Namespace@@$$FYAXPEAEH_K@Z;

	// Token: 0x040002E6 RID: 742 RVA: 0x00076C30 File Offset: 0x00075830
	public static method __m2mep@??$L_CopyMemory@ED@LT_Namespace@@$$FYAXPEAEPEBD_K@Z;

	// Token: 0x040002E7 RID: 743 RVA: 0x00026700 File Offset: 0x00025300
	internal static $ArrayType$$$BY0CE@$$CB_W ??_C@_1EI@KGPFOFOC@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAL?$AAt?$AAb?$AAa?$AAr?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAa?$AAr?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4@;

	// Token: 0x040002E8 RID: 744 RVA: 0x00026748 File Offset: 0x00025348
	internal static $ArrayType$$$BY03$$CBD ??_C@_03LIBMPEC@?$CFhs?$AA@;

	// Token: 0x040002E9 RID: 745 RVA: 0x00026750 File Offset: 0x00025350
	internal static $ArrayType$$$BY0CO@$$CBD ??_C@_0CO@MFAABOGJ@?$CFc?$CFc?$CFc?$CFc?$CFc?$CFc?$CFc?$CF0?42d?$CF0?49d?$CFc?$CF0?43d?$CF@;

	// Token: 0x040002EA RID: 746 RVA: 0x00026780 File Offset: 0x00025380
	internal static $ArrayType$$$BY0BL@$$CBD ??_C@_0BL@BGMMOMGD@?$CF0?49d?$CFc?$CF0?43d?$CFc?$CF0?43d?$CFc?$CFhs?$CFc?$AA@;

	// Token: 0x040002EB RID: 747 RVA: 0x000267A0 File Offset: 0x000253A0
	internal static $ArrayType$$$BY0CL@$$CBD ??_C@_0CL@IOJGBAEK@?$CFc?$CFc?$CFc?$CFc?$CFc?$CFc?$CFc?$CF0?42d?$CFs?$CFc?$CF0?43d?$CFc?$CF0@;

	// Token: 0x040002EC RID: 748 RVA: 0x000267D0 File Offset: 0x000253D0
	internal static $ArrayType$$$BY0BI@$$CBD ??_C@_0BI@HNIBMLGE@?$CFs?$CFc?$CF0?43d?$CFc?$CF0?43d?$CFc?$CFhs?$CFc?$AA@;

	// Token: 0x040002ED RID: 749 RVA: 0x00076C20 File Offset: 0x00075820
	public static method __m2mep@??$L_SetMemory@UtagAXIMAGE32@@@LT_Namespace@@$$FYAXPEAUtagAXIMAGE32@@H_K@Z;

	// Token: 0x040002EE RID: 750 RVA: 0x00076C10 File Offset: 0x00075810
	public static method __m2mep@??$L_SetMemory@UtagAXBAR32@@@LT_Namespace@@$$FYAXPEAUtagAXBAR32@@H_K@Z;

	// Token: 0x040002EF RID: 751 RVA: 0x00076C00 File Offset: 0x00075800
	public static method __m2mep@??$L_CopyMemory@XD@LT_Namespace@@$$FYAXPEAXPEBD_K@Z;

	// Token: 0x040002F0 RID: 752 RVA: 0x00076BF0 File Offset: 0x000757F0
	public static method __m2mep@??$L_SetMemory@U_BITMAPHANDLE@@@LT_Namespace@@$$FYAXPEAU_BITMAPHANDLE@@H_K@Z;

	// Token: 0x040002F1 RID: 753 RVA: 0x00076BE0 File Offset: 0x000757E0
	public static method __m2mep@??$L_SetMemory@UtagRGBQUAD@@@LT_Namespace@@$$FYAXPEAUtagRGBQUAD@@H_K@Z;

	// Token: 0x040002F2 RID: 754 RVA: 0x000745B0 File Offset: 0x000731B0
	public static method __m2mep@?abs@@$$FYAJJ@Z;

	// Token: 0x040002F3 RID: 755 RVA: 0x00026A30 File Offset: 0x00025630
	internal static $ArrayType$$$BY0BM@$$CB_W ??_C@_1DI@CFMAIDLM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AA?4?$AAO?$AAn?$AAe?$AAD?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002F4 RID: 756 RVA: 0x000269F0 File Offset: 0x000255F0
	internal static $ArrayType$$$BY0BP@$$CB_W ??_C@_1DO@FAOKCCDM@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AA?4?$AAP?$AAd?$AAf?$AAR?$AAe?$AAa?$AAd?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002F5 RID: 757 RVA: 0x000269A0 File Offset: 0x000255A0
	internal static $ArrayType$$$BY0CG@$$CB_W ??_C@_1EM@HMBNOGFD@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AA?4?$AAD?$AAa?$AAt?$AAa?$AAm?$AAa?$AAt?$AAr?$AAi?$AAx?$AAR?$AAe?$AAa?$AAd@;

	// Token: 0x040002F6 RID: 758 RVA: 0x00026958 File Offset: 0x00025558
	internal static $ArrayType$$$BY0BO@$$CB_W ??_C@_1DM@FLGEGIIC@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AA?4?$AAQ?$AAr?$AAR?$AAe?$AAa?$AAd?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002F7 RID: 759 RVA: 0x00026910 File Offset: 0x00025510
	internal static $ArrayType$$$BY0CC@$$CB_W ??_C@_1EE@JHOMNEHD@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AA?4?$AAL?$AAe?$AAa?$AAd?$AA2?$AAD?$AAR?$AAe?$AAa?$AAd?$AA?4?$AAd?$AAl?$AAl@;

	// Token: 0x040002F8 RID: 760 RVA: 0x000268D0 File Offset: 0x000254D0
	internal static $ArrayType$$$BY0CA@$$CB_W ??_C@_1EA@KFNKBOEN@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AA?4?$AAP?$AAd?$AAf?$AAW?$AAr?$AAi?$AAt?$AAe?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002F9 RID: 761 RVA: 0x00026880 File Offset: 0x00025480
	internal static $ArrayType$$$BY0CH@$$CB_W ??_C@_1EO@NLLGEDHL@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AA?4?$AAD?$AAa?$AAt?$AAa?$AAm?$AAa?$AAt?$AAr?$AAi?$AAx?$AAW?$AAr?$AAi?$AAt@;

	// Token: 0x040002FA RID: 762 RVA: 0x00026838 File Offset: 0x00025438
	internal static $ArrayType$$$BY0BP@$$CB_W ??_C@_1DO@EJJFDOHL@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AA?4?$AAQ?$AAr?$AAW?$AAr?$AAi?$AAt?$AAe?$AA?4?$AAd?$AAl?$AAl?$AA?$AA?$AA?$AA@;

	// Token: 0x040002FB RID: 763 RVA: 0x000267F0 File Offset: 0x000253F0
	internal static $ArrayType$$$BY0CD@$$CB_W ??_C@_1EG@IGOFNNKI@?$AAL?$AAe?$AAa?$AAd?$AAt?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AA?4?$AAL?$AAe?$AAa?$AAd?$AA2?$AAD?$AAW?$AAr?$AAi?$AAt?$AAe?$AA?4?$AAd?$AAl@;

	// Token: 0x040002FC RID: 764 RVA: 0x00026A68 File Offset: 0x00025668
	internal static $ArrayType$$$BY0N@$$CB_W ??_C@_1BK@NHEDGPBP@?$AA?4?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AAR?$AAe?$AAa?$AAd?$AA?$AA@;

	// Token: 0x040002FD RID: 765 RVA: 0x00026A88 File Offset: 0x00025688
	internal static $ArrayType$$$BY0O@$$CB_W ??_C@_1BM@JBENFGIK@?$AA?4?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AAW?$AAr?$AAi?$AAt?$AAe?$AA?$AA@;

	// Token: 0x040002FE RID: 766 RVA: 0x00026AA8 File Offset: 0x000256A8
	internal static $ArrayType$$$BY0M@$$CBD ??_C@_0M@BHHGABCB@ltbarr_Read?$AA@;

	// Token: 0x040002FF RID: 767 RVA: 0x00026AB8 File Offset: 0x000256B8
	internal static $ArrayType$$$BY0BC@$$CBD ??_C@_0BC@IHHOKJAL@ltbarr_GetVersion?$AA@;

	// Token: 0x04000300 RID: 768 RVA: 0x00026AD0 File Offset: 0x000256D0
	internal static $ArrayType$$$BY0M@$$CBD ??_C@_0M@JDJGGDFK@ltbarr_Init?$AA@;

	// Token: 0x04000301 RID: 769 RVA: 0x00026AE0 File Offset: 0x000256E0
	internal static $ArrayType$$$BY0BC@$$CBD ??_C@_0BC@PJPGDOGE@ltbarr_ReadBitmap?$AA@;

	// Token: 0x04000302 RID: 770 RVA: 0x00026AF8 File Offset: 0x000256F8
	internal static $ArrayType$$$BY0P@$$CBD ??_C@_0P@JNEJPPGI@ltbarr_ReadDib?$AA@;

	// Token: 0x04000303 RID: 771 RVA: 0x00026B08 File Offset: 0x00025708
	internal static $ArrayType$$$BY0BA@$$CBD ??_C@_0BA@CLCAEBBN@ltbarr_ReadFile?$AA@;

	// Token: 0x04000304 RID: 772 RVA: 0x00026B18 File Offset: 0x00025718
	internal static $ArrayType$$$BY0BE@$$CBD ??_C@_0BE@NMGGFBKP@ltbarr_ReadPassword?$AA@;

	// Token: 0x04000305 RID: 773 RVA: 0x00026B30 File Offset: 0x00025730
	internal static $ArrayType$$$BY0BC@$$CBD ??_C@_0BC@DKDMGJKE@ltbarr_FreeMemory?$AA@;

	// Token: 0x04000306 RID: 774 RVA: 0x00026B48 File Offset: 0x00025748
	internal static $ArrayType$$$BY0BI@$$CBD ??_C@_0BI@MANAIDCD@ltbarr_GetStartPosition?$AA@;

	// Token: 0x04000307 RID: 775 RVA: 0x00026B60 File Offset: 0x00025760
	internal static $ArrayType$$$BY0BF@$$CBD ??_C@_0BF@MKCDOEIA@ltbarr_GetNextSymbol?$AA@;

	// Token: 0x04000308 RID: 776 RVA: 0x00026B78 File Offset: 0x00025778
	internal static $ArrayType$$$BY0N@$$CBD ??_C@_0N@EHILKGGH@ltbarw_Write?$AA@;

	// Token: 0x04000309 RID: 777 RVA: 0x00026B88 File Offset: 0x00025788
	internal static $ArrayType$$$BY0BC@$$CBD ??_C@_0BC@JKFBBKBI@ltbarw_GetVersion?$AA@;

	// Token: 0x0400030A RID: 778 RVA: 0x00026BA0 File Offset: 0x000257A0
	internal static $ArrayType$$$BY0M@$$CBD ??_C@_0M@MBKOEMPN@ltbarw_Init?$AA@;

	// Token: 0x0400030B RID: 779 RVA: 0x00026BB0 File Offset: 0x000257B0
	internal static $ArrayType$$$BY0BD@$$CBD ??_C@_0BD@PKEAHEFJ@ltbarw_WriteBitmap?$AA@;

	// Token: 0x0400030C RID: 780 RVA: 0x00026BC8 File Offset: 0x000257C8
	internal static $ArrayType$$$BY0BA@$$CBD ??_C@_0BA@MLBEKKMF@ltbarw_WriteDib?$AA@;

	// Token: 0x0400030D RID: 781 RVA: 0x00026BD8 File Offset: 0x000257D8
	internal static $ArrayType$$$BY0P@$$CBD ??_C@_0P@MFIAANA@ltbarw_GetSize?$AA@;

	// Token: 0x0400030E RID: 782 RVA: 0x00026BE8 File Offset: 0x000257E8
	internal static $ArrayType$$$BY0BF@$$CBD ??_C@_0BF@CAIHLCCJ@ltbarw_WritePassword?$AA@;

	// Token: 0x0400030F RID: 783 RVA: 0x00026618 File Offset: 0x00025218
	internal static $ArrayType$$$BY0BK@$$CBD szAxtelPassword;

	// Token: 0x04000310 RID: 784 RVA: 0x0007EA7C File Offset: 0x0007D67C
	internal static volatile int m_nLock;

	// Token: 0x04000311 RID: 785 RVA: 0x000265F8 File Offset: 0x000251F8
	internal static $ArrayType$$$BY06$$CBH g_writeDllFunctionsErrorCode;

	// Token: 0x04000312 RID: 786 RVA: 0x000265D8 File Offset: 0x000251D8
	internal static $ArrayType$$$BY06$$CBH g_readDllFunctionsErrorCode;

	// Token: 0x04000313 RID: 787 RVA: 0x00074488 File Offset: 0x00073088
	internal static $ArrayType$$$BY06PEB_W g_writeDllsFileNames;

	// Token: 0x04000314 RID: 788 RVA: 0x00074450 File Offset: 0x00073050
	internal static $ArrayType$$$BY06PEB_W g_readDllsFileNames;

	// Token: 0x04000315 RID: 789 RVA: 0x0007EAA0 File Offset: 0x0007D6A0
	internal unsafe static HWND__* g_hWndNag;

	// Token: 0x04000316 RID: 790 RVA: 0x00076D40 File Offset: 0x00075940
	public static method __m2mep@?LoadBarcodeReadDll@@$$FYAHW4BarcodeDllType@@@Z;

	// Token: 0x04000317 RID: 791 RVA: 0x000745A0 File Offset: 0x000731A0
	public static method __m2mep@?FreeBarcodeReadDll@@$$FYAXW4BarcodeDllType@@@Z;

	// Token: 0x04000318 RID: 792 RVA: 0x00076D30 File Offset: 0x00075930
	public static method __m2mep@?LoadBarcodeWriteDll@@$$FYAHW4BarcodeDllType@@@Z;

	// Token: 0x04000319 RID: 793 RVA: 0x00074590 File Offset: 0x00073190
	public static method __m2mep@?FreeBarcodeWriteDll@@$$FYAXW4BarcodeDllType@@@Z;

	// Token: 0x0400031A RID: 794 RVA: 0x00074580 File Offset: 0x00073180
	public static method __m2mep@?FreeAllLoadedDlls@@$$FYAXXZ;

	// Token: 0x0400031B RID: 795 RVA: 0x00074570 File Offset: 0x00073170
	public static method __m2mep@?CallReadInit@@$$FYAHW4BarcodeDllType@@PEAXHPEAH@Z;

	// Token: 0x0400031C RID: 796 RVA: 0x00074560 File Offset: 0x00073160
	public static method __m2mep@?CallReadReadDib@@$$FYAHW4BarcodeDllType@@PEAX1PEAUtagBITMAPINFO@@PEAH@Z;

	// Token: 0x0400031D RID: 797 RVA: 0x00074550 File Offset: 0x00073150
	public static method __m2mep@?CallBarcodeRead@@$$FYAHW4BarcodeDllType@@PEAXPEAUReadStructure@@PEAH@Z;

	// Token: 0x0400031E RID: 798 RVA: 0x00074540 File Offset: 0x00073140
	public static method __m2mep@?CallBarcodeWrite@@$$FYAHW4BarcodeDllType@@PEAX1@Z;

	// Token: 0x0400031F RID: 799 RVA: 0x00074530 File Offset: 0x00073130
	public static method __m2mep@?CallReadReadPassword@@$$FYAHW4BarcodeDllType@@PEBD@Z;

	// Token: 0x04000320 RID: 800 RVA: 0x00074520 File Offset: 0x00073120
	public static method __m2mep@?CallWriteInit@@$$FYAHW4BarcodeDllType@@PEAXHPEAH@Z;

	// Token: 0x04000321 RID: 801 RVA: 0x00074510 File Offset: 0x00073110
	public static method __m2mep@?CallWriteDib@@$$FYAHW4BarcodeDllType@@PEAX1PEAUtagBITMAPINFO@@PEAH@Z;

	// Token: 0x04000322 RID: 802 RVA: 0x00074500 File Offset: 0x00073100
	public static method __m2mep@?CallWriteGetSize@@$$FYAHW4BarcodeDllType@@PEAX1PEAH@Z;

	// Token: 0x04000323 RID: 803 RVA: 0x000744F0 File Offset: 0x000730F0
	public static method __m2mep@?CallWriteWritePassword@@$$FYAHW4BarcodeDllType@@PEBD@Z;

	// Token: 0x04000324 RID: 804 RVA: 0x000251F8 File Offset: 0x00023DF8
	public static $ArrayType$$$BY0A@P6AXXZ __xc_z;

	// Token: 0x04000325 RID: 805 RVA: 0x0007400C File Offset: 0x00072C0C
	public static volatile uint __native_vcclrit_reason;

	// Token: 0x04000326 RID: 806 RVA: 0x000251F0 File Offset: 0x00023DF0
	public static $ArrayType$$$BY0A@P6AXXZ __xc_a;

	// Token: 0x04000327 RID: 807 RVA: 0x00025200 File Offset: 0x00023E00
	public static $ArrayType$$$BY0A@P6AHXZ __xi_a;

	// Token: 0x04000328 RID: 808 RVA: 0x0007F030 File Offset: 0x0007DC30
	public static volatile __enative_startup_state __native_startup_state;

	// Token: 0x04000329 RID: 809 RVA: 0x00025210 File Offset: 0x00023E10
	public static $ArrayType$$$BY0A@P6AHXZ __xi_z;

	// Token: 0x0400032A RID: 810 RVA: 0x0007F038 File Offset: 0x0007DC38
	public unsafe static volatile void* __native_startup_lock;

	// Token: 0x0400032B RID: 811 RVA: 0x00074008 File Offset: 0x00072C08
	public static volatile uint __native_dllmain_reason;

	// Token: 0x0400032C RID: 812 RVA: 0x00076D60 File Offset: 0x00075960
	public static nothrow_t nothrow;
}
