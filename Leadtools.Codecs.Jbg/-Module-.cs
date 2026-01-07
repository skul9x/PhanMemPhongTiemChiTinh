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
	// Token: 0x06000001 RID: 1 RVA: 0x0000F4B0 File Offset: 0x0000E8B0
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInDllMain()
	{
		return (<Module>.__native_dllmain_reason != uint.MaxValue) ? 1 : 0;
	}

	// Token: 0x06000002 RID: 2 RVA: 0x0000F4CC File Offset: 0x0000E8CC
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInProcessAttach()
	{
		return (<Module>.__native_dllmain_reason == 1U) ? 1 : 0;
	}

	// Token: 0x06000003 RID: 3 RVA: 0x0000F4E4 File Offset: 0x0000E8E4
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInProcessDetach()
	{
		return (<Module>.__native_dllmain_reason == 0U) ? 1 : 0;
	}

	// Token: 0x06000004 RID: 4 RVA: 0x0000F4FC File Offset: 0x0000E8FC
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.NativeDll.IsInVcclrit()
	{
		return (<Module>.__native_vcclrit_reason != uint.MaxValue) ? 1 : 0;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x0000F518 File Offset: 0x0000E918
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

	// Token: 0x06000006 RID: 6 RVA: 0x0000F580 File Offset: 0x0000E980
	internal unsafe static int <CrtImplementationDetails>.DefaultDomain.DoNothing(void* cookie)
	{
		GC.KeepAlive(int.MaxValue);
		return 0;
	}

	// Token: 0x06000007 RID: 7 RVA: 0x0000F5A0 File Offset: 0x0000E9A0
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

	// Token: 0x06000008 RID: 8 RVA: 0x0000F5F4 File Offset: 0x0000E9F4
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

	// Token: 0x06000009 RID: 9 RVA: 0x0000F674 File Offset: 0x0000EA74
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

	// Token: 0x0600000A RID: 10 RVA: 0x0000F6B0 File Offset: 0x0000EAB0
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.DefaultDomain.NeedsUninitialization()
	{
		return <Module>.?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;
	}

	// Token: 0x0600000B RID: 11 RVA: 0x0000F6C4 File Offset: 0x0000EAC4
	internal static void <CrtImplementationDetails>.DefaultDomain.Initialize()
	{
		<Module>.<CrtImplementationDetails>.DoCallBackInDefaultDomain(<Module>.__unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z, null);
	}

	// Token: 0x0600000C RID: 12 RVA: 0x0001076C File Offset: 0x0000FB6C
	internal static void ??__E?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00010780 File Offset: 0x0000FB80
	internal static void ??__E?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		<Module>.?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	// Token: 0x0600000E RID: 14 RVA: 0x00010794 File Offset: 0x0000FB94
	internal static void ??__E?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA@@YMXXZ()
	{
		<Module>.?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA = false;
	}

	// Token: 0x0600000F RID: 15 RVA: 0x000107A8 File Offset: 0x0000FBA8
	internal static void ??__E?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000010 RID: 16 RVA: 0x000107BC File Offset: 0x0000FBBC
	internal static void ??__E?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000011 RID: 17 RVA: 0x000107D0 File Offset: 0x0000FBD0
	internal static void ??__E?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000012 RID: 18 RVA: 0x000107E4 File Offset: 0x0000FBE4
	internal static void ??__E?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A@@YMXXZ()
	{
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)0;
	}

	// Token: 0x06000013 RID: 19 RVA: 0x0000F8B0 File Offset: 0x0000ECB0
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeVtables(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during vtable initialization.\n");
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initterm_m((method*)(&<Module>.?A0x1386e2db.__xi_vt_a), (method*)(&<Module>.?A0x1386e2db.__xi_vt_z));
		<Module>.?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x0000F8E4 File Offset: 0x0000ECE4
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeDefaultAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load while attempting to initialize the default appdomain.\n");
		<Module>.<CrtImplementationDetails>.DefaultDomain.Initialize();
	}

	// Token: 0x06000015 RID: 21 RVA: 0x0000F904 File Offset: 0x0000ED04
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

	// Token: 0x06000016 RID: 22 RVA: 0x0000F9A0 File Offset: 0x0000EDA0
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

	// Token: 0x06000017 RID: 23 RVA: 0x0000F9E0 File Offset: 0x0000EDE0
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializePerAppDomain(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during appdomain initialization.\n");
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)1;
		<Module>._initatexit_app_domain();
		<Module>._initterm_m((method*)(&<Module>.?A0x1386e2db.__xc_ma_a), (method*)(&<Module>.?A0x1386e2db.__xc_ma_z));
		<Module>.?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A = (Progress.State)2;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x0000FA1C File Offset: 0x0000EE1C
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeUninitializer(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.=(A_0, "The C++ module failed to load during registration for the unload events.\n");
		<Module>.<CrtImplementationDetails>.RegisterModuleUninitializer(new EventHandler(<Module>.<CrtImplementationDetails>.LanguageSupport.DomainUnload));
	}

	// Token: 0x06000019 RID: 25 RVA: 0x0000FA48 File Offset: 0x0000EE48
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

	// Token: 0x0600001A RID: 26 RVA: 0x0000F6E0 File Offset: 0x0000EAE0
	internal static void <CrtImplementationDetails>.LanguageSupport.UninitializeAppDomain()
	{
		<Module>._app_exit_callback();
	}

	// Token: 0x0600001B RID: 27 RVA: 0x0000F6F4 File Offset: 0x0000EAF4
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

	// Token: 0x0600001C RID: 28 RVA: 0x0000F730 File Offset: 0x0000EB30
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

	// Token: 0x0600001D RID: 29 RVA: 0x0000F768 File Offset: 0x0000EB68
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

	// Token: 0x0600001E RID: 30 RVA: 0x0000F7A4 File Offset: 0x0000EBA4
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

	// Token: 0x0600001F RID: 31 RVA: 0x0000FB50 File Offset: 0x0000EF50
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

	// Token: 0x06000020 RID: 32 RVA: 0x0000FC40 File Offset: 0x0000F040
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

	// Token: 0x06000021 RID: 33 RVA: 0x0000FC0C File Offset: 0x0000F00C
	internal unsafe static LanguageSupport* <CrtImplementationDetails>.LanguageSupport.{ctor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{ctor}(A_0);
		return A_0;
	}

	// Token: 0x06000022 RID: 34 RVA: 0x0000FC28 File Offset: 0x0000F028
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.{dtor}(LanguageSupport* A_0)
	{
		<Module>.gcroot<System::String\u0020^>.{dtor}(A_0);
	}

	// Token: 0x06000023 RID: 35 RVA: 0x0000F818 File Offset: 0x0000EC18
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* {ctor}(gcroot<System::String\u0020^>* A_0)
	{
		*A_0 = ((IntPtr)GCHandle.Alloc(null)).ToPointer();
		return A_0;
	}

	// Token: 0x06000024 RID: 36 RVA: 0x0000F83C File Offset: 0x0000EC3C
	[DebuggerStepThrough]
	internal unsafe static void {dtor}(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Free();
		*A_0 = 0L;
	}

	// Token: 0x06000025 RID: 37 RVA: 0x0000F864 File Offset: 0x0000EC64
	[DebuggerStepThrough]
	internal unsafe static gcroot<System::String\u0020^>* =(gcroot<System::String\u0020^>* A_0, string t)
	{
		IntPtr value = new IntPtr(*A_0);
		((GCHandle)value).Target = t;
		return A_0;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x0000F88C File Offset: 0x0000EC8C
	internal unsafe static string PE$AAVString@System@@(gcroot<System::String\u0020^>* A_0)
	{
		IntPtr value = new IntPtr(*A_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x0000FC90 File Offset: 0x0000F090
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

	// Token: 0x06000028 RID: 40 RVA: 0x0001016C File Offset: 0x0000F56C
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock._lock_Construct(object value)
	{
		<Module>.?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA = null;
		<Module>.<CrtImplementationDetails>.AtExitLock._lock_Set(value);
	}

	// Token: 0x06000029 RID: 41 RVA: 0x0000FCC0 File Offset: 0x0000F0C0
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

	// Token: 0x0600002A RID: 42 RVA: 0x0000FD10 File Offset: 0x0000F110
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

	// Token: 0x0600002B RID: 43 RVA: 0x0000FD34 File Offset: 0x0000F134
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

	// Token: 0x0600002C RID: 44 RVA: 0x0000FD5C File Offset: 0x0000F15C
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.AtExitLock.IsInitialized()
	{
		return (<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get() != null) ? 1 : 0;
	}

	// Token: 0x0600002D RID: 45 RVA: 0x00010188 File Offset: 0x0000F588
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

	// Token: 0x0600002E RID: 46 RVA: 0x0000FD78 File Offset: 0x0000F178
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.RemoveRef()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA += -1;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x0600002F RID: 47 RVA: 0x0000FDA0 File Offset: 0x0000F1A0
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.Enter()
	{
		Monitor.Enter(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
	}

	// Token: 0x06000030 RID: 48 RVA: 0x0000FDB8 File Offset: 0x0000F1B8
	[DebuggerStepThrough]
	internal static void <CrtImplementationDetails>.AtExitLock.Exit()
	{
		Monitor.Exit(<Module>.<CrtImplementationDetails>.AtExitLock._lock_Get());
	}

	// Token: 0x06000031 RID: 49 RVA: 0x0000FDD0 File Offset: 0x0000F1D0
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

	// Token: 0x06000032 RID: 50 RVA: 0x0000FDF4 File Offset: 0x0000F1F4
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

	// Token: 0x06000033 RID: 51 RVA: 0x000101C0 File Offset: 0x0000F5C0
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool __alloc_global_lock()
	{
		<Module>.<CrtImplementationDetails>.AtExitLock.AddRef();
		return <Module>.<CrtImplementationDetails>.AtExitLock.IsInitialized();
	}

	// Token: 0x06000034 RID: 52 RVA: 0x0000FD78 File Offset: 0x0000F178
	[DebuggerStepThrough]
	internal static void __dealloc_global_lock()
	{
		<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA += -1;
		if (<Module>.?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA == 0)
		{
			<Module>.<CrtImplementationDetails>.AtExitLock._lock_Destruct();
		}
	}

	// Token: 0x06000035 RID: 53 RVA: 0x0000FE18 File Offset: 0x0000F218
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

	// Token: 0x06000036 RID: 54 RVA: 0x0000FF90 File Offset: 0x0000F390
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

	// Token: 0x06000037 RID: 55 RVA: 0x000101D8 File Offset: 0x0000F5D8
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

	// Token: 0x06000038 RID: 56 RVA: 0x00010220 File Offset: 0x0000F620
	internal static method _onexit_m(method _Function)
	{
		return (<Module>._atexit_m(_Function) == -1) ? 0L : _Function;
	}

	// Token: 0x06000039 RID: 57 RVA: 0x0001003C File Offset: 0x0000F43C
	internal unsafe static int _atexit_m(method func)
	{
		return <Module>._atexit_helper(<Module>._encode_pointer(func), &<Module>.?A0x27fb6efc.__exit_list_size, &<Module>.?A0x27fb6efc.__onexitend_m, &<Module>.?A0x27fb6efc.__onexitbegin_m);
	}

	// Token: 0x0600003A RID: 58 RVA: 0x0001023C File Offset: 0x0000F63C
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

	// Token: 0x0600003B RID: 59 RVA: 0x00010064 File Offset: 0x0000F464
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

	// Token: 0x0600003C RID: 60 RVA: 0x00010280 File Offset: 0x0000F680
	internal static method _onexit_m_appdomain(method _Function)
	{
		return (<Module>._atexit_m_appdomain(_Function) == -1) ? 0L : _Function;
	}

	// Token: 0x0600003D RID: 61 RVA: 0x00010144 File Offset: 0x0000F544
	[DebuggerStepThrough]
	internal unsafe static int _atexit_m_appdomain(method func)
	{
		return <Module>._atexit_helper(<Module>._encode_pointer(func), &<Module>.__exit_list_size_app_domain, &<Module>.__onexitend_app_domain, &<Module>.__onexitbegin_app_domain);
	}

	// Token: 0x0600003E RID: 62 RVA: 0x0001029C File Offset: 0x0000F69C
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

	// Token: 0x0600003F RID: 63 RVA: 0x000102CC File Offset: 0x0000F6CC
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

	// Token: 0x06000040 RID: 64 RVA: 0x000102F4 File Offset: 0x0000F6F4
	[DebuggerStepThrough]
	internal static ModuleHandle <CrtImplementationDetails>.ThisModule.Handle()
	{
		return typeof(ThisModule).Module.ModuleHandle;
	}

	// Token: 0x06000041 RID: 65 RVA: 0x00010344 File Offset: 0x0000F744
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

	// Token: 0x06000042 RID: 66 RVA: 0x00010318 File Offset: 0x0000F718
	[DebuggerStepThrough]
	internal static method <CrtImplementationDetails>.ThisModule.ResolveMethod<void\u0020const\u0020*\u0020__clrcall(void)>(method methodToken)
	{
		return <Module>.<CrtImplementationDetails>.ThisModule.Handle().ResolveMethodHandle(methodToken).GetFunctionPointer().ToPointer();
	}

	// Token: 0x06000043 RID: 67 RVA: 0x00010374 File Offset: 0x0000F774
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

	// Token: 0x06000044 RID: 68 RVA: 0x00010374 File Offset: 0x0000F774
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

	// Token: 0x06000045 RID: 69 RVA: 0x000103B8 File Offset: 0x0000F7B8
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

	// Token: 0x06000046 RID: 70 RVA: 0x00010754 File Offset: 0x0000FB54
	internal static void ??__E?A0x244f210d@LT_NaN@@YMXXZ()
	{
		<Module>.?A0x244f210d.LT_NaN = <Module>.?A0x244f210d._mynan;
	}

	// Token: 0x06000047 RID: 71 RVA: 0x000010E8 File Offset: 0x000004E8
	internal static int L_GetScreenDpiX()
	{
		return LtSystemExports.L_GetScreenDpiX();
	}

	// Token: 0x06000048 RID: 72 RVA: 0x000010FC File Offset: 0x000004FC
	internal static int L_GetScreenDpiY()
	{
		return LtSystemExports.L_GetScreenDpiY();
	}

	// Token: 0x06000049 RID: 73 RVA: 0x00001110 File Offset: 0x00000510
	internal unsafe static void* L_MemoryCopy(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCopy(dest, src, count);
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00001128 File Offset: 0x00000528
	internal unsafe static void L_MemoryMove(void* dest, void* src, ulong count)
	{
		LtSystemExports.L_MemoryMove(dest, src, count);
	}

	// Token: 0x0600004B RID: 75 RVA: 0x00001140 File Offset: 0x00000540
	internal unsafe static int L_MemoryCompare(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompare(dest, src, count);
	}

	// Token: 0x0600004C RID: 76 RVA: 0x00001158 File Offset: 0x00000558
	internal unsafe static int L_MemoryCompareI(void* dest, void* src, ulong count)
	{
		return LtSystemExports.L_MemoryCompareI(dest, src, count);
	}

	// Token: 0x0600004D RID: 77 RVA: 0x00001170 File Offset: 0x00000570
	internal unsafe static void L_MemorySet(void* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet(dest, c, count);
	}

	// Token: 0x0600004E RID: 78 RVA: 0x00001188 File Offset: 0x00000588
	internal unsafe static void* L_MemoryChr(void* buf, int c, ulong count)
	{
		return LtSystemExports.L_MemoryChr(buf, c, count);
	}

	// Token: 0x0600004F RID: 79 RVA: 0x000011A0 File Offset: 0x000005A0
	internal unsafe static void* L_GlobalAlloc(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalAlloc(num, size, line, fileName);
	}

	// Token: 0x06000050 RID: 80 RVA: 0x000011B8 File Offset: 0x000005B8
	internal unsafe static void* L_GlobalAllocInit(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalAllocInit(num, size, line, fileName);
	}

	// Token: 0x06000051 RID: 81 RVA: 0x000011D0 File Offset: 0x000005D0
	internal unsafe static void* L_GlobalRealloc(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalRealloc(ptr, size, line, fileName);
	}

	// Token: 0x06000052 RID: 82 RVA: 0x000011E8 File Offset: 0x000005E8
	internal unsafe static int L_GlobalFree(void* ptr, int line, char* fileName)
	{
		return LtSystemExports.L_GlobalFree(ptr, line, fileName);
	}

	// Token: 0x06000053 RID: 83 RVA: 0x00001200 File Offset: 0x00000600
	internal unsafe static void* L_LocalAlloc(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalAlloc(num, size, line, fileName);
	}

	// Token: 0x06000054 RID: 84 RVA: 0x00001218 File Offset: 0x00000618
	internal unsafe static void* L_LocalAllocInit(ulong num, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalAllocInit(num, size, line, fileName);
	}

	// Token: 0x06000055 RID: 85 RVA: 0x00001230 File Offset: 0x00000630
	internal unsafe static void* L_LocalRealloc(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalRealloc(ptr, size, line, fileName);
	}

	// Token: 0x06000056 RID: 86 RVA: 0x00001248 File Offset: 0x00000648
	internal unsafe static void* L_LocalReallocInit(void* ptr, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_LocalReallocInit(ptr, size, line, fileName);
	}

	// Token: 0x06000057 RID: 87 RVA: 0x00001260 File Offset: 0x00000660
	internal unsafe static void L_LocalFree(void* ptr, int line, char* fileName)
	{
		LtSystemExports.L_LocalFree(ptr, line, fileName);
	}

	// Token: 0x06000058 RID: 88 RVA: 0x00001278 File Offset: 0x00000678
	internal unsafe static void* L_OsAllocHandle(uint type, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_OsAllocHandle(type, size, line, fileName);
	}

	// Token: 0x06000059 RID: 89 RVA: 0x00001290 File Offset: 0x00000690
	internal unsafe static void* L_OsAllocHandleInit(uint flags, ulong size, int line, char* fileName)
	{
		return LtSystemExports.L_OsAllocHandleInit(flags, size, line, fileName);
	}

	// Token: 0x0600005A RID: 90 RVA: 0x000012A8 File Offset: 0x000006A8
	internal unsafe static void* L_OsReallocHandle(void* handle, ulong size, uint flags, int line, char* fileName)
	{
		return LtSystemExports.L_OsReallocHandle(handle, size, flags, line, fileName);
	}

	// Token: 0x0600005B RID: 91 RVA: 0x000012C0 File Offset: 0x000006C0
	internal unsafe static void* L_OsLockHandle(void* handle)
	{
		return LtSystemExports.L_OsLockHandle(handle);
	}

	// Token: 0x0600005C RID: 92 RVA: 0x000012D4 File Offset: 0x000006D4
	internal unsafe static int L_OsUnlockHandle(void* handle)
	{
		return LtSystemExports.L_OsUnlockHandle(handle);
	}

	// Token: 0x0600005D RID: 93 RVA: 0x000012E8 File Offset: 0x000006E8
	internal unsafe static void* L_OsFreeHandle(void* handle, int line, char* fileName)
	{
		return LtSystemExports.L_OsFreeHandle(handle, line, fileName);
	}

	// Token: 0x0600005E RID: 94 RVA: 0x00001300 File Offset: 0x00000700
	internal static void L_ResourceLogStart(uint maxAllocSize)
	{
		LtSystemExports.L_ResourceLogStart(maxAllocSize);
	}

	// Token: 0x0600005F RID: 95 RVA: 0x00001314 File Offset: 0x00000714
	internal unsafe static void L_ResourceLogStop(char* logFileName)
	{
		LtSystemExports.L_ResourceLogStop(logFileName);
	}

	// Token: 0x06000060 RID: 96 RVA: 0x00001328 File Offset: 0x00000728
	internal unsafe static void L_ResourceLog(RESOURCE_LOG_TYPE type, ulong size, uint width, uint height, uint bitsPerPixel, int line, char* fileName)
	{
		LtSystemExports.L_ResourceLog((RESOURCE_LOG_TYPE)type, size, width, height, bitsPerPixel, line, fileName);
	}

	// Token: 0x06000061 RID: 97 RVA: 0x00001344 File Offset: 0x00000744
	internal unsafe static void L_ResourceAdd(RESOURCE_TYPE type, void* handle, int line, char* fileName)
	{
		LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)type, handle, line, fileName);
	}

	// Token: 0x06000062 RID: 98 RVA: 0x0000135C File Offset: 0x0000075C
	internal unsafe static void L_ResourceRemove(RESOURCE_TYPE type, void* handle, int line, char* fileName)
	{
		LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)type, handle, line, fileName);
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00001374 File Offset: 0x00000774
	internal static void L_ResourceLeakDetect(int enable)
	{
		LtSystemExports.L_ResourceLeakDetect(enable);
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00001388 File Offset: 0x00000788
	internal unsafe static void L_ResourceLeakReport(char* fileName)
	{
		LtSystemExports.L_ResourceLeakReport(fileName);
	}

	// Token: 0x06000065 RID: 101 RVA: 0x0000139C File Offset: 0x0000079C
	internal unsafe static sbyte* L_Setlocale(int category, sbyte* locale)
	{
		return LtSystemExports.L_Setlocale(category, locale);
	}

	// Token: 0x06000066 RID: 102 RVA: 0x000013B0 File Offset: 0x000007B0
	internal unsafe static HDC__* L_WinCreateDCA(sbyte* pwszDriver, sbyte* pwszDevice, sbyte* pszPort, _devicemodeA* pdm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDCA(pwszDriver, pwszDevice, pszPort, (void*)pdm, line, fileName);
	}

	// Token: 0x06000067 RID: 103 RVA: 0x000013CC File Offset: 0x000007CC
	internal unsafe static HDC__* L_WinCreateDCW(char* pwszDriver, char* pwszDevice, char* pszPort, _devicemodeW* pdm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDCW(pwszDriver, pwszDevice, pszPort, (void*)pdm, line, fileName);
	}

	// Token: 0x06000068 RID: 104 RVA: 0x000013E8 File Offset: 0x000007E8
	internal unsafe static HDC__* L_WinCreateCompatibleDC(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateCompatibleDC((void*)hdc, line, fileName);
	}

	// Token: 0x06000069 RID: 105 RVA: 0x00001400 File Offset: 0x00000800
	internal unsafe static int L_WinDeleteDC(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteDC((void*)hdc, line, fileName);
	}

	// Token: 0x0600006A RID: 106 RVA: 0x00001418 File Offset: 0x00000818
	internal unsafe static HDC__* L_WinGetDC(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetDC((void*)hWnd, line, fileName);
	}

	// Token: 0x0600006B RID: 107 RVA: 0x00001430 File Offset: 0x00000830
	internal unsafe static HDC__* L_WinGetDCEx(HWND__* hWnd, HRGN__* hrgnClip, uint flags, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetDCEx((void*)hWnd, (void*)hrgnClip, flags, line, fileName);
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00001448 File Offset: 0x00000848
	internal unsafe static HDC__* L_WinGetWindowDC(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetWindowDC((void*)hWnd, line, fileName);
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00001460 File Offset: 0x00000860
	internal unsafe static int L_WinReleaseDC(HWND__* hWnd, HDC__* hDC, int line, char* fileName)
	{
		return LtSystemExports.L_WinReleaseDC((void*)hWnd, (void*)hDC, line, fileName);
	}

	// Token: 0x0600006E RID: 110 RVA: 0x00001478 File Offset: 0x00000878
	internal unsafe static int L_WinDeleteObject(void* ho, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteObject(ho, line, fileName);
	}

	// Token: 0x0600006F RID: 111 RVA: 0x00001490 File Offset: 0x00000890
	internal unsafe static HBITMAP__* L_WinCreateBitmap(int nWidth, int nHeight, uint nPlanes, uint nBitCount, void* lpBits, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBitmap(nWidth, nHeight, nPlanes, nBitCount, lpBits, line, fileName);
	}

	// Token: 0x06000070 RID: 112 RVA: 0x000014AC File Offset: 0x000008AC
	internal unsafe static HBITMAP__* L_WinCreateBitmapIndirect(tagBITMAP* pbm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBitmapIndirect((void*)pbm, line, fileName);
	}

	// Token: 0x06000071 RID: 113 RVA: 0x000014C4 File Offset: 0x000008C4
	internal unsafe static HBITMAP__* L_WinCreateCompatibleBitmap(HDC__* hdc, int cx, int cy, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateCompatibleBitmap((void*)hdc, cx, cy, line, fileName);
	}

	// Token: 0x06000072 RID: 114 RVA: 0x000014DC File Offset: 0x000008DC
	internal unsafe static HBITMAP__* L_WinCreateDIBitmap(HDC__* hdc, tagBITMAPINFOHEADER* pbmih, uint flInit, void* pjBits, tagBITMAPINFO* pbmi, uint iUsage, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBitmap((void*)hdc, (void*)pbmih, flInit, pjBits, (void*)pbmi, iUsage, line, fileName);
	}

	// Token: 0x06000073 RID: 115 RVA: 0x000014FC File Offset: 0x000008FC
	internal unsafe static HBITMAP__* L_WinCreateDIBSection(HDC__* hdc, tagBITMAPINFO* lpbmi, uint usage, void** ppvBits, void* hSection, uint offset, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBSection((void*)hdc, (void*)lpbmi, usage, ppvBits, hSection, offset, line, fileName);
	}

	// Token: 0x06000074 RID: 116 RVA: 0x0000151C File Offset: 0x0000091C
	internal unsafe static HBITMAP__* L_WinLoadBitmapA(HINSTANCE__* hInstance, sbyte* lpBitmapName, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadBitmapA((void*)hInstance, lpBitmapName, line, fileName);
	}

	// Token: 0x06000075 RID: 117 RVA: 0x00001534 File Offset: 0x00000934
	internal unsafe static HBITMAP__* L_WinLoadBitmapW(HINSTANCE__* hInstance, char* lpBitmapName, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadBitmapW((void*)hInstance, lpBitmapName, line, fileName);
	}

	// Token: 0x06000076 RID: 118 RVA: 0x0000154C File Offset: 0x0000094C
	internal unsafe static void* L_WinLoadImageA(HINSTANCE__* hInstance, sbyte* name, uint type, int cx, int cy, uint fuLoad, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadImageA((void*)hInstance, name, type, cx, cy, fuLoad, line, fileName);
	}

	// Token: 0x06000077 RID: 119 RVA: 0x0000156C File Offset: 0x0000096C
	internal unsafe static void* L_WinLoadImageW(HINSTANCE__* hInstance, char* name, uint type, int cx, int cy, uint fuLoad, int line, char* fileName)
	{
		return LtSystemExports.L_WinLoadImageW((void*)hInstance, name, type, cx, cy, fuLoad, line, fileName);
	}

	// Token: 0x06000078 RID: 120 RVA: 0x0000158C File Offset: 0x0000098C
	internal unsafe static HPEN__* L_WinCreatePen(int iStyle, int cWidth, uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePen(iStyle, cWidth, color, line, fileName);
	}

	// Token: 0x06000079 RID: 121 RVA: 0x000015A4 File Offset: 0x000009A4
	internal unsafe static HPEN__* L_WinCreatePenIndirect(tagLOGPEN* plpen, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePenIndirect((void*)plpen, line, fileName);
	}

	// Token: 0x0600007A RID: 122 RVA: 0x000015BC File Offset: 0x000009BC
	internal unsafe static HPEN__* L_WinExtCreatePen(uint iPenStyle, uint cWidth, tagLOGBRUSH* plbrush, uint cStyle, uint* pstyle, int line, char* fileName)
	{
		return LtSystemExports.L_WinExtCreatePen(iPenStyle, cWidth, (void*)plbrush, cStyle, pstyle, line, fileName);
	}

	// Token: 0x0600007B RID: 123 RVA: 0x000015D8 File Offset: 0x000009D8
	internal unsafe static HBRUSH__* L_WinCreateBrushIndirect(tagLOGBRUSH* plbrush, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateBrushIndirect((void*)plbrush, line, fileName);
	}

	// Token: 0x0600007C RID: 124 RVA: 0x000015F0 File Offset: 0x000009F0
	internal unsafe static HBRUSH__* L_WinCreateDIBPatternBrushPt(void* lpPackedDIB, uint iUsage, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDIBPatternBrushPt(lpPackedDIB, iUsage, line, fileName);
	}

	// Token: 0x0600007D RID: 125 RVA: 0x00001608 File Offset: 0x00000A08
	internal unsafe static HBRUSH__* L_WinCreateHatchBrush(int iHatch, uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateHatchBrush(iHatch, color, line, fileName);
	}

	// Token: 0x0600007E RID: 126 RVA: 0x00001620 File Offset: 0x00000A20
	internal unsafe static HBRUSH__* L_WinCreatePatternBrush(HBITMAP__* hbm, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePatternBrush((void*)hbm, line, fileName);
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00001638 File Offset: 0x00000A38
	internal unsafe static HBRUSH__* L_WinCreateSolidBrush(uint color, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateSolidBrush(color, line, fileName);
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00001650 File Offset: 0x00000A50
	internal unsafe static HPALETTE__* L_WinCreatePalette(tagLOGPALETTE* plpal, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePalette((void*)plpal, line, fileName);
	}

	// Token: 0x06000081 RID: 129 RVA: 0x00001668 File Offset: 0x00000A68
	internal unsafe static HFONT__* L_WinCreateFontA(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, sbyte* pszFaceName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontA(cHeight, cWidth, cEscapement, cOrientation, cWeight, bItalic, bUnderline, bStrikeOut, iCharSet, iOutPrecision, iClipPrecision, iQuality, iPitchAndFamily, pszFaceName, line, fileName);
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00001698 File Offset: 0x00000A98
	internal unsafe static HFONT__* L_WinCreateFontW(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, char* pszFaceName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontW(cHeight, cWidth, cEscapement, cOrientation, cWeight, bItalic, bUnderline, bStrikeOut, iCharSet, iOutPrecision, iClipPrecision, iQuality, iPitchAndFamily, pszFaceName, line, fileName);
	}

	// Token: 0x06000083 RID: 131 RVA: 0x000016C8 File Offset: 0x00000AC8
	internal unsafe static HFONT__* L_WinCreateFontIndirectA(tagLOGFONTA* lplf, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontIndirectA((void*)lplf, line, fileName);
	}

	// Token: 0x06000084 RID: 132 RVA: 0x000016E0 File Offset: 0x00000AE0
	internal unsafe static HFONT__* L_WinCreateFontIndirectW(tagLOGFONTW* lplf, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFontIndirectW((void*)lplf, line, fileName);
	}

	// Token: 0x06000085 RID: 133 RVA: 0x000016F8 File Offset: 0x00000AF8
	internal unsafe static HRGN__* L_WinCreateEllipticRgn(int x1, int y1, int x2, int y2, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEllipticRgn(x1, y1, x2, y2, line, fileName);
	}

	// Token: 0x06000086 RID: 134 RVA: 0x00001714 File Offset: 0x00000B14
	internal unsafe static HRGN__* L_WinCreateEllipticRgnIndirect(tagRECT* lprect, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEllipticRgnIndirect((void*)lprect, line, fileName);
	}

	// Token: 0x06000087 RID: 135 RVA: 0x0000172C File Offset: 0x00000B2C
	internal unsafe static HRGN__* L_WinCreatePolygonRgn(tagPOINT* pptl, int cPoint, int iMode, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePolygonRgn((void*)pptl, cPoint, iMode, line, fileName);
	}

	// Token: 0x06000088 RID: 136 RVA: 0x00001744 File Offset: 0x00000B44
	internal unsafe static HRGN__* L_WinCreatePolyPolygonRgn(tagPOINT* pptl, int* pc, int cPoly, int iMode, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreatePolyPolygonRgn((void*)pptl, pc, cPoly, iMode, line, fileName);
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00001760 File Offset: 0x00000B60
	internal unsafe static HRGN__* L_WinCreateRectRgn(int x1, int y1, int x2, int y2, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRectRgn(x1, y1, x2, y2, line, fileName);
	}

	// Token: 0x0600008A RID: 138 RVA: 0x0000177C File Offset: 0x00000B7C
	internal unsafe static HRGN__* L_WinCreateRectRgnIndirect(tagRECT* lprect, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRectRgnIndirect((void*)lprect, line, fileName);
	}

	// Token: 0x0600008B RID: 139 RVA: 0x00001794 File Offset: 0x00000B94
	internal unsafe static HRGN__* L_WinCreateRoundRectRgn(int x1, int y1, int x2, int y2, int w, int h, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateRoundRectRgn(x1, y1, x2, y2, w, h, line, fileName);
	}

	// Token: 0x0600008C RID: 140 RVA: 0x000017B4 File Offset: 0x00000BB4
	internal unsafe static HRGN__* L_WinExtCreateRegion(tagXFORM* lpx, uint nCount, _RGNDATA* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinExtCreateRegion((void*)lpx, nCount, (void*)lpData, line, fileName);
	}

	// Token: 0x0600008D RID: 141 RVA: 0x000017CC File Offset: 0x00000BCC
	internal unsafe static HRGN__* L_WinPathToRegion(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinPathToRegion((void*)hdc, line, fileName);
	}

	// Token: 0x0600008E RID: 142 RVA: 0x000017E4 File Offset: 0x00000BE4
	internal unsafe static int L_WinCloseHandle(void* hObject, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseHandle(hObject, line, fileName);
	}

	// Token: 0x0600008F RID: 143 RVA: 0x000017FC File Offset: 0x00000BFC
	internal unsafe static HWND__* L_WinCreateWindowExA(uint dwExStyle, sbyte* lpClassName, sbyte* lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, HWND__* hWndParent, HMENU__* hMenu, HINSTANCE__* hInstance, void* lpParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateWindowExA(dwExStyle, lpClassName, lpWindowName, dwStyle, X, Y, nWidth, nHeight, (void*)hWndParent, (void*)hMenu, (void*)hInstance, lpParam, line, fileName);
	}

	// Token: 0x06000090 RID: 144 RVA: 0x00001828 File Offset: 0x00000C28
	internal unsafe static HWND__* L_WinCreateWindowExW(uint dwExStyle, char* lpClassName, char* lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, HWND__* hWndParent, HMENU__* hMenu, HINSTANCE__* hInstance, void* lpParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateWindowExW(dwExStyle, lpClassName, lpWindowName, dwStyle, X, Y, nWidth, nHeight, (void*)hWndParent, (void*)hMenu, (void*)hInstance, lpParam, line, fileName);
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00001854 File Offset: 0x00000C54
	internal unsafe static int L_WinDestroyWindow(HWND__* hWnd, int line, char* fileName)
	{
		return LtSystemExports.L_WinDestroyWindow((void*)hWnd, line, fileName);
	}

	// Token: 0x06000092 RID: 146 RVA: 0x0000186C File Offset: 0x00000C6C
	internal unsafe static HWND__* L_WinCreateDialogIndirectParamA(HINSTANCE__* hInstance, DLGTEMPLATE* lpTemplate, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogIndirectParamA((void*)hInstance, (void*)lpTemplate, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000093 RID: 147 RVA: 0x00001888 File Offset: 0x00000C88
	internal unsafe static HWND__* L_WinCreateDialogIndirectParamW(HINSTANCE__* hInstance, DLGTEMPLATE* lpTemplate, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogIndirectParamW((void*)hInstance, (void*)lpTemplate, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000094 RID: 148 RVA: 0x000018A4 File Offset: 0x00000CA4
	internal unsafe static HWND__* L_WinCreateDialogParamA(HINSTANCE__* hInstance, sbyte* lpTemplateName, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogParamA((void*)hInstance, lpTemplateName, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000095 RID: 149 RVA: 0x000018C0 File Offset: 0x00000CC0
	internal unsafe static HWND__* L_WinCreateDialogParamW(HINSTANCE__* hInstance, char* lpTemplateName, HWND__* hWndParent, method lpDialogFunc, long dwInitParam, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateDialogParamW((void*)hInstance, lpTemplateName, (void*)hWndParent, lpDialogFunc, dwInitParam, line, fileName);
	}

	// Token: 0x06000096 RID: 150 RVA: 0x000018DC File Offset: 0x00000CDC
	internal unsafe static void* L_WinCreateFileA(sbyte* lpFileName, uint dwDesiredAccess, uint dwShareMode, _SECURITY_ATTRIBUTES* lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, void* hTemplateFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileA(lpFileName, dwDesiredAccess, dwShareMode, (void*)lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile, line, fileName);
	}

	// Token: 0x06000097 RID: 151 RVA: 0x000018FC File Offset: 0x00000CFC
	internal unsafe static void* L_WinCreateFileW(char* lpFileName, uint dwDesiredAccess, uint dwShareMode, _SECURITY_ATTRIBUTES* lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, void* hTemplateFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileW(lpFileName, dwDesiredAccess, dwShareMode, (void*)lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile, line, fileName);
	}

	// Token: 0x06000098 RID: 152 RVA: 0x0000191C File Offset: 0x00000D1C
	internal unsafe static void* L_WinCreateFileMappingA(void* hFile, _SECURITY_ATTRIBUTES* lpFileMappingAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileMappingA(hFile, (void*)lpFileMappingAttributes, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, lpName, line, fileName);
	}

	// Token: 0x06000099 RID: 153 RVA: 0x0000193C File Offset: 0x00000D3C
	internal unsafe static void* L_WinCreateFileMappingW(void* hFile, _SECURITY_ATTRIBUTES* lpFileMappingAttributes, uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateFileMappingW(hFile, (void*)lpFileMappingAttributes, flProtect, dwMaximumSizeHigh, dwMaximumSizeLow, lpName, line, fileName);
	}

	// Token: 0x0600009A RID: 154 RVA: 0x0000195C File Offset: 0x00000D5C
	internal unsafe static HENHMETAFILE__* L_WinCloseEnhMetaFile(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseEnhMetaFile((void*)hdc, line, fileName);
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00001974 File Offset: 0x00000D74
	internal unsafe static HENHMETAFILE__* L_WinCopyEnhMetaFileA(HENHMETAFILE__* hEnh, sbyte* lpFileName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyEnhMetaFileA((void*)hEnh, lpFileName, line, fileName);
	}

	// Token: 0x0600009C RID: 156 RVA: 0x0000198C File Offset: 0x00000D8C
	internal unsafe static HENHMETAFILE__* L_WinCopyEnhMetaFileW(HENHMETAFILE__* hEnh, char* lpFileName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyEnhMetaFileW((void*)hEnh, lpFileName, line, fileName);
	}

	// Token: 0x0600009D RID: 157 RVA: 0x000019A4 File Offset: 0x00000DA4
	internal unsafe static HDC__* L_WinCreateEnhMetaFileA(HDC__* hdc, sbyte* lpFilename, tagRECT* lprc, sbyte* lpDesc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEnhMetaFileA((void*)hdc, lpFilename, (void*)lprc, lpDesc, line, fileName);
	}

	// Token: 0x0600009E RID: 158 RVA: 0x000019C0 File Offset: 0x00000DC0
	internal unsafe static HDC__* L_WinCreateEnhMetaFileW(HDC__* hdc, char* lpFilename, tagRECT* lprc, char* lpDesc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEnhMetaFileW((void*)hdc, lpFilename, (void*)lprc, lpDesc, line, fileName);
	}

	// Token: 0x0600009F RID: 159 RVA: 0x000019DC File Offset: 0x00000DDC
	internal unsafe static int L_WinDeleteEnhMetaFile(HENHMETAFILE__* hmf, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteEnhMetaFile((void*)hmf, line, fileName);
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x000019F4 File Offset: 0x00000DF4
	internal unsafe static HENHMETAFILE__* L_WinGetEnhMetaFileA(sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetEnhMetaFileA(lpName, line, fileName);
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x00001A0C File Offset: 0x00000E0C
	internal unsafe static HENHMETAFILE__* L_WinGetEnhMetaFileW(char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetEnhMetaFileW(lpName, line, fileName);
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x00001A24 File Offset: 0x00000E24
	internal unsafe static HMETAFILE__* L_WinCloseMetaFile(HDC__* hdc, int line, char* fileName)
	{
		return LtSystemExports.L_WinCloseMetaFile((void*)hdc, line, fileName);
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00001A3C File Offset: 0x00000E3C
	internal unsafe static HMETAFILE__* L_WinCopyMetaFileA(HMETAFILE__* hmf, sbyte* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyMetaFileA((void*)hmf, pszFile, line, fileName);
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x00001A54 File Offset: 0x00000E54
	internal unsafe static HMETAFILE__* L_WinCopyMetaFileW(HMETAFILE__* hmf, char* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCopyMetaFileW((void*)hmf, pszFile, line, fileName);
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00001A6C File Offset: 0x00000E6C
	internal unsafe static HDC__* L_WinCreateMetaFileA(sbyte* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMetaFileA(pszFile, line, fileName);
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x00001A84 File Offset: 0x00000E84
	internal unsafe static HDC__* L_WinCreateMetaFileW(char* pszFile, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMetaFileW(pszFile, line, fileName);
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x00001A9C File Offset: 0x00000E9C
	internal unsafe static int L_WinDeleteMetaFile(HMETAFILE__* hmf, int line, char* fileName)
	{
		return LtSystemExports.L_WinDeleteMetaFile((void*)hmf, line, fileName);
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00001AB4 File Offset: 0x00000EB4
	internal unsafe static HMETAFILE__* L_WinGetMetaFileA(sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetMetaFileA(lpName, line, fileName);
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x00001ACC File Offset: 0x00000ECC
	internal unsafe static HMETAFILE__* L_WinGetMetaFileW(char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinGetMetaFileW(lpName, line, fileName);
	}

	// Token: 0x060000AA RID: 170 RVA: 0x00001AE4 File Offset: 0x00000EE4
	internal unsafe static HMETAFILE__* L_WinSetMetaFileBitsEx(uint nSize, byte* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinSetMetaFileBitsEx(nSize, lpData, line, fileName);
	}

	// Token: 0x060000AB RID: 171 RVA: 0x00001AFC File Offset: 0x00000EFC
	internal unsafe static HENHMETAFILE__* L_WinSetEnhMetaFileBits(uint cbBuffer, byte* lpData, int line, char* fileName)
	{
		return LtSystemExports.L_WinSetEnhMetaFileBits(cbBuffer, lpData, line, fileName);
	}

	// Token: 0x060000AC RID: 172 RVA: 0x00001B14 File Offset: 0x00000F14
	internal unsafe static void* L_WinCreateThread(_SECURITY_ATTRIBUTES* lpThreadAttributes, ulong dwStackSize, method lpStartAddress, void* lpParameter, uint dwCreationFlags, uint* lpThreadId, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateThread((void*)lpThreadAttributes, dwStackSize, lpStartAddress, lpParameter, dwCreationFlags, lpThreadId, line, fileName);
	}

	// Token: 0x060000AD RID: 173 RVA: 0x00001B34 File Offset: 0x00000F34
	internal unsafe static void* L_WinCreateEventA(_SECURITY_ATTRIBUTES* lpEventAttributes, int bManualReset, int bInitialState, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEventA((void*)lpEventAttributes, bManualReset, bInitialState, lpName, line, fileName);
	}

	// Token: 0x060000AE RID: 174 RVA: 0x00001B50 File Offset: 0x00000F50
	internal unsafe static void* L_WinCreateEventW(_SECURITY_ATTRIBUTES* lpEventAttributes, int bManualReset, int bInitialState, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateEventW((void*)lpEventAttributes, bManualReset, bInitialState, lpName, line, fileName);
	}

	// Token: 0x060000AF RID: 175 RVA: 0x00001B6C File Offset: 0x00000F6C
	internal unsafe static void* L_WinCreateMutexA(_SECURITY_ATTRIBUTES* lpMutexAttributes, int bInitialOwner, sbyte* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMutexA((void*)lpMutexAttributes, bInitialOwner, lpName, line, fileName);
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00001B84 File Offset: 0x00000F84
	internal unsafe static void* L_WinCreateMutexW(_SECURITY_ATTRIBUTES* lpMutexAttributes, int bInitialOwner, char* lpName, int line, char* fileName)
	{
		return LtSystemExports.L_WinCreateMutexW((void*)lpMutexAttributes, bInitialOwner, lpName, line, fileName);
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x00001B9C File Offset: 0x00000F9C
	internal unsafe static int L_WinDuplicateHandle(void* hSourceProcessHandle, void* hSourceHandle, void* hTargetProcessHandle, void** lpTargetHandle, uint dwDesiredAccess, int bInheritHandle, uint dwOptions, int line, char* fileName)
	{
		return LtSystemExports.L_WinDuplicateHandle(hSourceProcessHandle, hSourceHandle, hTargetProcessHandle, lpTargetHandle, dwDesiredAccess, bInheritHandle, dwOptions, line, fileName);
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x00001BBC File Offset: 0x00000FBC
	internal unsafe static int L_LeadThreadCreateAndRun(_LEAD_THREAD_DATA* pData)
	{
		return LtSystemExports.L_LeadThreadCreateAndRun((void*)pData);
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x00001BD0 File Offset: 0x00000FD0
	internal unsafe static _HEAPDESC* L_HeapInit(ulong uInitialHeapSize)
	{
		return LtKrnExports.L_HeapInit(uInitialHeapSize);
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x00001BE4 File Offset: 0x00000FE4
	internal unsafe static void L_HeapTerm(_HEAPDESC* pHeap)
	{
		LtKrnExports.L_HeapTerm((void*)pHeap);
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00001BF8 File Offset: 0x00000FF8
	internal unsafe static void L_HeapFree(_HEAPDESC* pHeap, ulong uBlock)
	{
		LtKrnExports.L_HeapFree((void*)pHeap, uBlock);
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00001C0C File Offset: 0x0000100C
	internal static uint L_CalcConvertSize(int nInWidth, int nInBitsPixel, int nOutWidth, int nOutBitsPixel)
	{
		return LtKrnExports.L_CalcConvertSize(nInWidth, nInBitsPixel, nOutWidth, nOutBitsPixel);
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00001C24 File Offset: 0x00001024
	internal unsafe static int L_CompareBitmapToPalette(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CompareBitmapToPalette((void*)pBitmap, (void*)pPalette, uColors);
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00001C3C File Offset: 0x0000103C
	internal unsafe static int L_CopyGrayParams(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, int bAllocCopyOfLUT)
	{
		return LtKrnExports.L_CopyGrayParams((void*)pDstBitmap, (void*)pSrcBitmap, bAllocCopyOfLUT);
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00001C54 File Offset: 0x00001054
	internal unsafe static int L_CopyPlaybackParms(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc)
	{
		return LtKrnExports.L_CopyPlaybackParms((void*)pBitmapDst, (void*)pBitmapSrc);
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00001C68 File Offset: 0x00001068
	internal static int L_CosValue(int nAngle)
	{
		return LtKrnExports.L_CosValue(nAngle);
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00001C7C File Offset: 0x0000107C
	internal unsafe static int L_CreateBitmapFixedPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateBitmapFixedPalette((void*)pBitmap);
	}

	// Token: 0x060000BC RID: 188 RVA: 0x00001C90 File Offset: 0x00001090
	internal unsafe static int L_CreateBitmapGrayPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateBitmapGrayPalette((void*)pBitmap);
	}

	// Token: 0x060000BD RID: 189 RVA: 0x00001CA4 File Offset: 0x000010A4
	internal unsafe static tagRGBQUAD* L_CreateFixedPalette(uint uBitsPerPixel)
	{
		return LtKrnExports.L_CreateFixedPalette(uBitsPerPixel);
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00001CB8 File Offset: 0x000010B8
	internal unsafe static tagRGBQUAD* L_CreateGrayPalette(uint uBitsPerPixel)
	{
		return LtKrnExports.L_CreateGrayPalette(uBitsPerPixel);
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00001CCC File Offset: 0x000010CC
	internal unsafe static void* L_CreatePalette(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreatePalette((void*)pPalette, uColors);
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00001CE0 File Offset: 0x000010E0
	internal unsafe static int L_SetBitmapNewPalette(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, int nColors)
	{
		return LtKrnExports.L_SetBitmapNewPalette((void*)pBitmap, (void*)pPalette, nColors);
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00001CF8 File Offset: 0x000010F8
	internal unsafe static tagRGBQUAD* L_CreateNewPalette(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreateNewPalette((void*)pPalette, uColors);
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00001D0C File Offset: 0x0000110C
	internal unsafe static HPALETTE__* L_CreateSystemPalette()
	{
		return LtKrnExports.L_CreateSystemPalette();
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00001D20 File Offset: 0x00001120
	internal unsafe static uint L_GetNearestPaletteIndex(_BITMAPHANDLE* pBitmap, uint crColor)
	{
		return LtKrnExports.L_GetNearestPaletteIndex((void*)pBitmap, crColor);
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x00001D34 File Offset: 0x00001134
	internal unsafe static int L_DupBitmapNewDim(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int nNewWidth, int nNewHeight, int nBitsPerPixel, uint ulFlags)
	{
		return LtKrnExports.L_DupBitmapNewDim((void*)pDstBitmap, (void*)pSrcBitmap, uStructSize, nNewWidth, nNewHeight, nBitsPerPixel, ulFlags);
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00001D50 File Offset: 0x00001150
	internal unsafe static void L_FilterIO(method* ppOpenFile, method* ppReadFile, method* ppWriteFile, method* ppSeekFile, method* ppCloseFile, void** ppOpenUserData, void** ppReadUserData, void** ppWriteUserData, void** ppSeekUserData, void** ppCloseUserData)
	{
		LtKrnExports.L_FilterIO((void**)ppOpenFile, (void**)ppReadFile, (void**)ppWriteFile, (void**)ppSeekFile, (void**)ppCloseFile, ppOpenUserData, ppReadUserData, ppWriteUserData, ppSeekUserData, ppCloseUserData);
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x00001D74 File Offset: 0x00001174
	internal unsafe static void L_GetFilterIOData(void** ppOpenData, void** ppReadData, void** ppWriteData, void** ppSeekData, void** ppCloseData)
	{
		LtKrnExports.L_GetFilterIOData(ppOpenData, ppReadData, ppWriteData, ppSeekData, ppCloseData);
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00001D8C File Offset: 0x0000118C
	internal unsafe static uint L_FindPaletteIndex(tagRGBQUAD* pPalette, uint uColors, uint uRed, uint uGreen, uint uBlue)
	{
		return LtKrnExports.L_FindPaletteIndex((void*)pPalette, uColors, uRed, uGreen, uBlue);
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x00001DA4 File Offset: 0x000011A4
	internal unsafe static int L_FlipCompressedBuffer(ushort* pSrcBuffer, ushort* pDestBuffer, uint nLines)
	{
		return LtKrnExports.L_FlipCompressedBuffer(pSrcBuffer, pDestBuffer, nLines);
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x00001DBC File Offset: 0x000011BC
	internal unsafe static int L_FreeDuplicateBitmap(_BITMAPHANDLE* pBitmap, uint ulFlags)
	{
		return LtKrnExports.L_FreeDuplicateBitmap((void*)pBitmap, ulFlags);
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00001DD0 File Offset: 0x000011D0
	internal unsafe static void L_FreeGrayParams(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_FreeGrayParams((void*)pBitmap);
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00001DE4 File Offset: 0x000011E4
	internal unsafe static byte* L_Get1BitOnTable()
	{
		return LtKrnExports.L_Get1BitOnTable();
	}

	// Token: 0x060000CC RID: 204 RVA: 0x00001DF8 File Offset: 0x000011F8
	internal unsafe static int L_GetBitmapColorCountExt(_BITMAPHANDLE* pBitmap, uint* puCount, tagRGBQUAD* pColors)
	{
		return LtKrnExports.L_GetBitmapColorCountExt((void*)pBitmap, puCount, (void*)pColors);
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00001E10 File Offset: 0x00001210
	internal unsafe static int L_GetChangeViewPerspectiveParams(int nSrcViewPerspective, int nDstViewPerspective, int* pbSrcFlip, int* pnAngle)
	{
		return LtKrnExports.L_GetChangeViewPerspectiveParams(nSrcViewPerspective, nDstViewPerspective, pbSrcFlip, pnAngle);
	}

	// Token: 0x060000CE RID: 206 RVA: 0x00001E28 File Offset: 0x00001228
	internal unsafe static int L_ChangeRectViewPerspective(int nSrcViewPerspective, int nSrcWidth, int nSrcHeight, int nDestViewPerspective, void* lprc)
	{
		return LtKrnExports.L_ChangeRectViewPerspective(nSrcViewPerspective, nSrcWidth, nSrcHeight, nDestViewPerspective, lprc);
	}

	// Token: 0x060000CF RID: 207 RVA: 0x00001E40 File Offset: 0x00001240
	internal static int L_GetDefaultXResolution()
	{
		return LtKrnExports.L_GetDefaultXResolution();
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00001E54 File Offset: 0x00001254
	internal static int L_GetDefaultYResolution()
	{
		return LtKrnExports.L_GetDefaultYResolution();
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00001E68 File Offset: 0x00001268
	internal unsafe static void L_GetGrayParams(int nSrcBits, int nDestBits, int nLowBit, int nHighBit, int* pValidBits, uint* pMask16, int* pShiftRight)
	{
		LtKrnExports.L_GetGrayParams(nSrcBits, nDestBits, nLowBit, nHighBit, pValidBits, pMask16, pShiftRight);
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00001E84 File Offset: 0x00001284
	internal unsafe static uint L_GetPaletteEntries(HPALETTE__* hPalette, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetPaletteEntries((void*)hPalette, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00001E9C File Offset: 0x0000129C
	internal unsafe static uint L_GetBitmapPaletteEntries(_BITMAPHANDLE* pBitmap, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetBitmapPaletteEntries((void*)pBitmap, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x00001EB4 File Offset: 0x000012B4
	internal unsafe static uint L_GetPaletteSize(HPALETTE__* hPalette)
	{
		return LtKrnExports.L_GetPaletteSize((void*)hPalette);
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x00001EC8 File Offset: 0x000012C8
	internal unsafe static int L_GrowBitmapHeap(_BITMAPHANDLE* pBitmap, ulong uSize)
	{
		return LtKrnExports.L_GrowBitmapHeap((void*)pBitmap, uSize);
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x00001EDC File Offset: 0x000012DC
	internal unsafe static void L_InitGrayParams(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_InitGrayParams((void*)pBitmap);
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x00001EF0 File Offset: 0x000012F0
	internal unsafe static int L_IntChangeBitmapViewPerspective(_BITMAPHANDLE* pDestBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int ViewPerspective, uint uFlags)
	{
		return LtKrnExports.L_IntChangeBitmapViewPerspective((void*)pDestBitmap, (void*)pSrcBitmap, uStructSize, ViewPerspective, uFlags);
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x00001F08 File Offset: 0x00001308
	internal unsafe static int L_IntFlipBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntFlipBitmap((void*)pBitmap);
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x00001F1C File Offset: 0x0000131C
	internal unsafe static tagRGBQUAD* L_IntGetFixedPalette(int nBitsPerPixel)
	{
		return LtKrnExports.L_IntGetFixedPalette(nBitsPerPixel);
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00001F30 File Offset: 0x00001330
	internal unsafe static tagRGBQUAD* L_IntGetNetscapePalette()
	{
		return LtKrnExports.L_IntGetNetscapePalette();
	}

	// Token: 0x060000DB RID: 219 RVA: 0x00001F44 File Offset: 0x00001344
	internal unsafe static int L_IntReverseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntReverseBitmap((void*)pBitmap);
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00001F58 File Offset: 0x00001358
	internal unsafe static int L_IntRotateBitmap(_BITMAPHANDLE* pBitmap, int nAngle, uint uFlags, uint crFill, int nStatusStart, int nStatusStop, float fxCenter, float fyCenter)
	{
		return LtKrnExports.L_IntRotateBitmap((void*)pBitmap, nAngle, uFlags, crFill, nStatusStart, nStatusStop, fxCenter, fyCenter);
	}

	// Token: 0x060000DD RID: 221 RVA: 0x00001F78 File Offset: 0x00001378
	internal unsafe static int L_IntFlipBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntFlipBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00001F8C File Offset: 0x0000138C
	internal unsafe static int L_IntRotateBitmapViewPerspective(_BITMAPHANDLE* pBitmap, int degrees)
	{
		return LtKrnExports.L_IntRotateBitmapViewPerspective((void*)pBitmap, degrees);
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00001FA0 File Offset: 0x000013A0
	internal unsafe static int L_IntReverseBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IntReverseBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x00001FB4 File Offset: 0x000013B4
	internal unsafe static int L_MirrorLine(byte* pLine, uint Width, int BitsPerPixel)
	{
		return LtKrnExports.L_MirrorLine(pLine, Width, BitsPerPixel);
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x00001FCC File Offset: 0x000013CC
	internal unsafe static int L_MirrorFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtKrnExports.L_MirrorFromDIB((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x00001FE4 File Offset: 0x000013E4
	internal unsafe static int L_MirrorCompressedBuffer(ushort* pSrcBuffer, ushort* pDestBuffer, uint nLines)
	{
		return LtKrnExports.L_MirrorCompressedBuffer(pSrcBuffer, pDestBuffer, nLines);
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x00001FFC File Offset: 0x000013FC
	internal unsafe static int L_OsClose(L_HFILE__* hFile, void* pUserData)
	{
		return LtKrnExports.L_OsClose((void*)hFile, pUserData);
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x00002010 File Offset: 0x00001410
	internal unsafe static L_HFILE__* L_OsCreat(char* pFile, int nAttr)
	{
		return LtKrnExports.L_OsCreat(pFile, nAttr);
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00002024 File Offset: 0x00001424
	internal unsafe static int L_OsDelete(char* pFile)
	{
		return LtKrnExports.L_OsDelete(pFile);
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00002038 File Offset: 0x00001438
	internal unsafe static int L_OsSetFileSize(L_HFILE__* hFile, ulong uSize)
	{
		return LtKrnExports.L_OsSetFileSize((void*)hFile, uSize);
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x0000204C File Offset: 0x0000144C
	internal unsafe static int L_OsGetTempName(char* pName)
	{
		return LtKrnExports.L_OsGetTempName(pName);
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x00002060 File Offset: 0x00001460
	internal unsafe static L_HFILE__* L_OsOpen(char* pFile, int mode, int share, void* pUserData)
	{
		return LtKrnExports.L_OsOpen(pFile, mode, share, pUserData);
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00002078 File Offset: 0x00001478
	internal unsafe static uint L_OsRead(L_HFILE__* fd, byte* pBuffer, uint nSize, void* pUserData)
	{
		return LtKrnExports.L_OsRead((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EA RID: 234 RVA: 0x00002090 File Offset: 0x00001490
	internal unsafe static ulong L_OsReadBig(L_HFILE__* fd, byte* pBuffer, ulong nSize, void* pUserData)
	{
		return LtKrnExports.L_OsReadBig((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EB RID: 235 RVA: 0x000020A8 File Offset: 0x000014A8
	internal unsafe static long L_OsSeek(L_HFILE__* fd, long pos, int origin, void* pUserData)
	{
		return LtKrnExports.L_OsSeek((void*)fd, pos, origin, pUserData);
	}

	// Token: 0x060000EC RID: 236 RVA: 0x000020C0 File Offset: 0x000014C0
	internal unsafe static uint L_OsWrite(L_HFILE__* fd, byte* pBuffer, uint nSize, void* pUserData)
	{
		return LtKrnExports.L_OsWrite((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000ED RID: 237 RVA: 0x000020D8 File Offset: 0x000014D8
	internal unsafe static ulong L_OsWriteBig(L_HFILE__* fd, byte* pBuffer, ulong nSize, void* pUserData)
	{
		return LtKrnExports.L_OsWriteBig((void*)fd, pBuffer, nSize, pUserData);
	}

	// Token: 0x060000EE RID: 238 RVA: 0x000020F0 File Offset: 0x000014F0
	internal unsafe static int L_PutBitmapRowSegments(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, uint* pSegments, uint uSegmentCount, int fPreserveAlpha)
	{
		return LtKrnExports.L_PutBitmapRowSegments((void*)pBitmap, pBuffer, nRow, nCol, pSegments, uSegmentCount, fPreserveAlpha);
	}

	// Token: 0x060000EF RID: 239 RVA: 0x0000210C File Offset: 0x0000150C
	internal unsafe static int L_RedirectedClose(L_HFILE__* fd)
	{
		return LtKrnExports.L_RedirectedClose((void*)fd);
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00002120 File Offset: 0x00001520
	internal unsafe static L_HFILE__* L_RedirectedOpen(char* pFile, int mode, int share)
	{
		return LtKrnExports.L_RedirectedOpen(pFile, mode, share);
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x00002138 File Offset: 0x00001538
	internal unsafe static uint L_RedirectedRead(L_HFILE__* fd, byte* pBuffer, uint nSize)
	{
		return LtKrnExports.L_RedirectedRead((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x00002150 File Offset: 0x00001550
	internal unsafe static ulong L_RedirectedReadBig(L_HFILE__* fd, byte* pBuffer, ulong nSize)
	{
		return LtKrnExports.L_RedirectedReadBig((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00002168 File Offset: 0x00001568
	internal unsafe static long L_RedirectedSeek(L_HFILE__* fd, long pos, int origin)
	{
		return LtKrnExports.L_RedirectedSeek((void*)fd, pos, origin);
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x00002180 File Offset: 0x00001580
	internal unsafe static uint L_RedirectedWrite(L_HFILE__* fd, byte* pBuffer, uint nSize)
	{
		return LtKrnExports.L_RedirectedWrite((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x00002198 File Offset: 0x00001598
	internal unsafe static ulong L_RedirectedWriteBig(L_HFILE__* fd, byte* pBuffer, ulong nSize)
	{
		return LtKrnExports.L_RedirectedWriteBig((void*)fd, pBuffer, nSize);
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x000021B0 File Offset: 0x000015B0
	internal unsafe static int L_CopyFile(char* pExistingFile, char* pNewFile, int bFailIfExists)
	{
		return LtKrnExports.L_CopyFile(pExistingFile, pNewFile, bFailIfExists);
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x000021C8 File Offset: 0x000015C8
	internal static int L_OsGetLastError(int nDefaultError)
	{
		return LtKrnExports.L_OsGetLastError(nDefaultError);
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x000021DC File Offset: 0x000015DC
	internal unsafe static int L_ResampleBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_ResampleBitmap((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x000021F4 File Offset: 0x000015F4
	internal unsafe static int L_ResampleBitmapInt(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pNewBitmap, uint uStructSize)
	{
		return LtKrnExports.L_ResampleBitmapInt((void*)pBitmap, (void*)pNewBitmap, uStructSize);
	}

	// Token: 0x060000FA RID: 250 RVA: 0x0000220C File Offset: 0x0000160C
	internal unsafe static int L_BicubicResampleBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_BicubicResampleBitmap((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060000FB RID: 251 RVA: 0x00002224 File Offset: 0x00001624
	internal unsafe static int L_BicubicResampleBitmapInt(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pNewBitmap, uint uStructSize)
	{
		return LtKrnExports.L_BicubicResampleBitmapInt((void*)pBitmap, (void*)pNewBitmap, uStructSize);
	}

	// Token: 0x060000FC RID: 252 RVA: 0x0000223C File Offset: 0x0000163C
	internal unsafe static int L_RotateBuffer90(byte* pSrcBuffer, byte* pDstBuffer, int fClockwise, uint uWidth, uint uHeight, uint uBitsPerPixel)
	{
		return LtKrnExports.L_RotateBuffer90(pSrcBuffer, pDstBuffer, fClockwise, uWidth, uHeight, uBitsPerPixel);
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00002258 File Offset: 0x00001658
	internal unsafe static int L_RotateBuffer180(byte* pSrcBuffer, byte* pDstBuffer, uint uWidth, uint uHeight, uint uBitsPerPixel)
	{
		return LtKrnExports.L_RotateBuffer180(pSrcBuffer, pDstBuffer, uWidth, uHeight, uBitsPerPixel);
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00002270 File Offset: 0x00001670
	internal unsafe static int L_TrimBitmapHeap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_TrimBitmapHeap((void*)pBitmap);
	}

	// Token: 0x060000FF RID: 255 RVA: 0x00002284 File Offset: 0x00001684
	internal static int L_SetDefaultXResolution(int nXResolution)
	{
		return LtKrnExports.L_SetDefaultXResolution(nXResolution);
	}

	// Token: 0x06000100 RID: 256 RVA: 0x00002298 File Offset: 0x00001698
	internal static int L_SetDefaultYResolution(int nYResolution)
	{
		return LtKrnExports.L_SetDefaultYResolution(nYResolution);
	}

	// Token: 0x06000101 RID: 257 RVA: 0x000022AC File Offset: 0x000016AC
	internal unsafe static uint L_SetPaletteEntries(HPALETTE__* hPalette, uint uStart, uint uColors, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_SetPaletteEntries((void*)hPalette, uStart, uColors, (void*)pPalette);
	}

	// Token: 0x06000102 RID: 258 RVA: 0x000022C4 File Offset: 0x000016C4
	internal static int L_SinValue(int nAngle)
	{
		return LtKrnExports.L_SinValue(nAngle);
	}

	// Token: 0x06000103 RID: 259 RVA: 0x000022D8 File Offset: 0x000016D8
	internal static uint L_SQRT(uint ulValue)
	{
		return LtKrnExports.L_SQRT(ulValue);
	}

	// Token: 0x06000104 RID: 260 RVA: 0x000022EC File Offset: 0x000016EC
	internal unsafe static int L_StartDitheringExt(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors, int nBitsPerPixel, uint* pMatchTable)
	{
		return LtKrnExports.L_StartDitheringExt((void*)pBitmap, (void*)pPalette, uColors, nBitsPerPixel, pMatchTable);
	}

	// Token: 0x06000105 RID: 261 RVA: 0x00002304 File Offset: 0x00001704
	internal unsafe static void L_ReverseGetResizedScanLine(int BitsPerPixel, uint uOutBytes, int x0, int xS, int xr0, int xrS, byte* pSrc, byte* pDest, int nDestPixelsNeeded, int nDestWidth, int fxEnlarge)
	{
		LtKrnExports.L_ReverseGetResizedScanLine(BitsPerPixel, uOutBytes, x0, xS, xr0, xrS, pSrc, pDest, nDestPixelsNeeded, nDestWidth, fxEnlarge);
	}

	// Token: 0x06000106 RID: 262 RVA: 0x00002328 File Offset: 0x00001728
	internal unsafe static void L_GetResizedScanLine(int BitsPerPixel, uint uOutBytes, int x0, int xS, int xr0, int xrS, byte* pIn, byte* pDest, int nDestPixelsNeeded, int nDestWidth, int fxEnlarge)
	{
		LtKrnExports.L_GetResizedScanLine(BitsPerPixel, uOutBytes, x0, xS, xr0, xrS, pIn, pDest, nDestPixelsNeeded, nDestWidth, fxEnlarge);
	}

	// Token: 0x06000107 RID: 263 RVA: 0x0000234C File Offset: 0x0000174C
	internal unsafe static int L_IsGrayScalePalette(tagRGBQUAD* pPalette, uint nColors)
	{
		return LtKrnExports.L_IsGrayScalePalette((void*)pPalette, nColors);
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00002360 File Offset: 0x00001760
	internal unsafe static int L_RotateBitmap90(_BITMAPHANDLE* pBitmap, int fClockwise, int nStatusStart, int nStatusStop)
	{
		return LtKrnExports.L_RotateBitmap90((void*)pBitmap, fClockwise, nStatusStart, nStatusStop);
	}

	// Token: 0x06000109 RID: 265 RVA: 0x00002378 File Offset: 0x00001778
	internal static uint L_GetDefaultDithering()
	{
		return LtKrnExports.L_GetDefaultDithering();
	}

	// Token: 0x0600010A RID: 266 RVA: 0x0000238C File Offset: 0x0000178C
	internal unsafe static int L_StartRedirectToBuffer(void** ppHandle, L_HFILE__** phFile, uint uFlags, byte* pBuffer, ulong dwBufferSize)
	{
		return LtKrnExports.L_StartRedirectToBuffer(ppHandle, (void**)phFile, uFlags, pBuffer, dwBufferSize);
	}

	// Token: 0x0600010B RID: 267 RVA: 0x000023A4 File Offset: 0x000017A4
	internal unsafe static int L_StopRedirectToBuffer(void* pvData, byte** ppBuffer, ulong* pBufferSize)
	{
		return LtKrnExports.L_StopRedirectToBuffer(pvData, ppBuffer, pBufferSize);
	}

	// Token: 0x0600010C RID: 268 RVA: 0x000023BC File Offset: 0x000017BC
	internal unsafe static int L_UpdateBitmapSize(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_UpdateBitmapSize((void*)pBitmap);
	}

	// Token: 0x0600010D RID: 269 RVA: 0x000023D0 File Offset: 0x000017D0
	internal unsafe static int L_CreateBitmapListOptPal(HBITMAPLIST__* hList, tagRGBQUAD* pPalette, uint* puColors, uint** ppMatchTable, int* pbGenerated)
	{
		return LtKrnExports.L_CreateBitmapListOptPal((void*)hList, (void*)pPalette, puColors, ppMatchTable, pbGenerated);
	}

	// Token: 0x0600010E RID: 270 RVA: 0x000023E8 File Offset: 0x000017E8
	internal static uint L_TlsAlloc()
	{
		return LtKrnExports.L_TlsAlloc();
	}

	// Token: 0x0600010F RID: 271 RVA: 0x000023FC File Offset: 0x000017FC
	internal unsafe static int L_TlsSetValue(uint dwIndex, void* pValue)
	{
		return LtKrnExports.L_TlsSetValue(dwIndex, pValue);
	}

	// Token: 0x06000110 RID: 272 RVA: 0x00002410 File Offset: 0x00001810
	internal unsafe static void* L_TlsGetValue(uint dwIndex)
	{
		return LtKrnExports.L_TlsGetValue(dwIndex);
	}

	// Token: 0x06000111 RID: 273 RVA: 0x00002424 File Offset: 0x00001824
	internal static int L_TlsFree(uint dwIndex)
	{
		return LtKrnExports.L_TlsFree(dwIndex);
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00002438 File Offset: 0x00001838
	internal unsafe static int L_DeleteLeadRgn(void* pRgn)
	{
		return LtKrnExports.L_DeleteLeadRgn(pRgn);
	}

	// Token: 0x06000113 RID: 275 RVA: 0x0000244C File Offset: 0x0000184C
	internal unsafe static int L_KrnSizeBitmapRgn(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtKrnExports.L_KrnSizeBitmapRgn((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x06000114 RID: 276 RVA: 0x00002464 File Offset: 0x00001864
	internal unsafe static int L_GetDisDispatch(void* pDispatchPtr)
	{
		return LtKrnExports.L_GetDisDispatch(pDispatchPtr);
	}

	// Token: 0x06000115 RID: 277 RVA: 0x00002478 File Offset: 0x00001878
	internal unsafe static int L_SetDisDispatch(void* pDispatchPtr)
	{
		return LtKrnExports.L_SetDisDispatch(pDispatchPtr);
	}

	// Token: 0x06000116 RID: 278 RVA: 0x0000248C File Offset: 0x0000188C
	internal static void L_ResetDisDispatch()
	{
		LtKrnExports.L_ResetDisDispatch();
	}

	// Token: 0x06000117 RID: 279 RVA: 0x000024A0 File Offset: 0x000018A0
	internal unsafe static void L_SetRowAlphaValues(int nBitsPerPixel, byte* pRow, uint uBytesPerLine, ushort uAlpha)
	{
		LtKrnExports.L_SetRowAlphaValues(nBitsPerPixel, pRow, uBytesPerLine, uAlpha);
	}

	// Token: 0x06000118 RID: 280 RVA: 0x000024B8 File Offset: 0x000018B8
	internal unsafe static void L_ConvertToPremultipliedAlpha(int nBitsPerPixel, byte* pRow, uint uBytesPerLine)
	{
		LtKrnExports.L_ConvertToPremultipliedAlpha(nBitsPerPixel, pRow, uBytesPerLine);
	}

	// Token: 0x06000119 RID: 281 RVA: 0x000024D0 File Offset: 0x000018D0
	internal unsafe static void L_ConvertFromPremultipliedAlpha(int nBitsPerPixel, byte* pRow, uint uBytesPerLine)
	{
		LtKrnExports.L_ConvertFromPremultipliedAlpha(nBitsPerPixel, pRow, uBytesPerLine);
	}

	// Token: 0x0600011A RID: 282 RVA: 0x000024E8 File Offset: 0x000018E8
	internal unsafe static int L_AccessBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_AccessBitmap((void*)pBitmap);
	}

	// Token: 0x0600011B RID: 283 RVA: 0x000024FC File Offset: 0x000018FC
	internal unsafe static int L_AllocateBitmap(_BITMAPHANDLE* pBitmap, uint uMemory)
	{
		return LtKrnExports.L_AllocateBitmap((void*)pBitmap, uMemory);
	}

	// Token: 0x0600011C RID: 284 RVA: 0x00002510 File Offset: 0x00001910
	internal unsafe static int L_ChangeBitmapHeight(_BITMAPHANDLE* pBitmap, int nHeight)
	{
		return LtKrnExports.L_ChangeBitmapHeight((void*)pBitmap, nHeight);
	}

	// Token: 0x0600011D RID: 285 RVA: 0x00002524 File Offset: 0x00001924
	internal unsafe static int L_ChangeBitmapViewPerspective(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uStructSize, int ViewPerspective)
	{
		return LtKrnExports.L_ChangeBitmapViewPerspective((void*)pDstBitmap, (void*)pSrcBitmap, uStructSize, ViewPerspective);
	}

	// Token: 0x0600011E RID: 286 RVA: 0x0000253C File Offset: 0x0000193C
	internal unsafe static int L_ChangeFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtKrnExports.L_ChangeFromDIB((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x0600011F RID: 287 RVA: 0x00002554 File Offset: 0x00001954
	internal unsafe static void* L_ChangeToDIB(_BITMAPHANDLE* pBitmap, uint uType)
	{
		return LtKrnExports.L_ChangeToDIB((void*)pBitmap, uType);
	}

	// Token: 0x06000120 RID: 288 RVA: 0x00002568 File Offset: 0x00001968
	internal unsafe static int L_ClearBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ClearBitmap((void*)pBitmap);
	}

	// Token: 0x06000121 RID: 289 RVA: 0x0000257C File Offset: 0x0000197C
	internal unsafe static int L_ClearNegativePixels(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ClearNegativePixels((void*)pBitmap);
	}

	// Token: 0x06000122 RID: 290 RVA: 0x00002590 File Offset: 0x00001990
	internal unsafe static int L_ColorResBitmap(_BITMAPHANDLE* pBitmapSrc, _BITMAPHANDLE* pBitmapDst, uint uStructSize, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors, method pfnCallback, void* pUserData)
	{
		return LtKrnExports.L_ColorResBitmap((void*)pBitmapSrc, (void*)pBitmapDst, uStructSize, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors, pfnCallback, pUserData);
	}

	// Token: 0x06000123 RID: 291 RVA: 0x000025B4 File Offset: 0x000019B4
	internal unsafe static int L_ColorResBitmapList(HBITMAPLIST__* hList, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors)
	{
		return LtKrnExports.L_ColorResBitmapList((void*)hList, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors);
	}

	// Token: 0x06000124 RID: 292 RVA: 0x000025D0 File Offset: 0x000019D0
	internal unsafe static int L_ColorResBitmapListExt(HBITMAPLIST__* hList, int nBitsPerPixel, uint uFlags, tagRGBQUAD* pPalette, HPALETTE__* hPalette, uint uColors, method pfnCallback, void* pUserData)
	{
		return LtKrnExports.L_ColorResBitmapListExt((void*)hList, nBitsPerPixel, uFlags, (void*)pPalette, (void*)hPalette, uColors, pfnCallback, pUserData);
	}

	// Token: 0x06000125 RID: 293 RVA: 0x000025F0 File Offset: 0x000019F0
	internal unsafe static int L_CompressRow(ushort* pRunBuffer, byte* pBuffer, int nCol, int nWidth)
	{
		return LtKrnExports.L_CompressRow(pRunBuffer, pBuffer, nCol, nWidth);
	}

	// Token: 0x06000126 RID: 294 RVA: 0x00002608 File Offset: 0x00001A08
	internal unsafe static int L_CompressRows(ushort* pRunBuffer, byte* pBuffer, uint nWidth, uint nRows)
	{
		return LtKrnExports.L_CompressRows(pRunBuffer, pBuffer, nWidth, nRows);
	}

	// Token: 0x06000127 RID: 295 RVA: 0x00002620 File Offset: 0x00001A20
	internal unsafe static int L_ConvertBuffer(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst)
	{
		return LtKrnExports.L_ConvertBuffer(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, (void*)pPaletteSrc, (void*)pPaletteDst);
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00002640 File Offset: 0x00001A40
	internal unsafe static int L_ConvertBufferExt(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, uint uFlags, int uLowBit, int uHighBit)
	{
		return LtKrnExports.L_ConvertBufferExt(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, (void*)pPaletteSrc, (void*)pPaletteDst, uFlags, uLowBit, uHighBit);
	}

	// Token: 0x06000129 RID: 297 RVA: 0x00002664 File Offset: 0x00001A64
	internal unsafe static int L_ConvertBufferExt2(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, tagL_RGBQUAD16* pPaletteSrc16, tagL_RGBQUAD16* pPaletteDst16, uint uFlags, int uLowBit, int uHighBit)
	{
		return LtKrnExports.L_ConvertBufferExt2(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, pPaletteSrc, pPaletteDst, pPaletteSrc16, pPaletteDst16, uFlags, uLowBit, uHighBit);
	}

	// Token: 0x0600012A RID: 298 RVA: 0x0000268C File Offset: 0x00001A8C
	internal unsafe static int L_ConvertBufferExt3(byte* pBuffer, int nWidth, int nBitsPerPixelSrc, int nBitsPerPixelDst, int nOrderSrc, int nOrderDst, tagRGBQUAD* pPaletteSrc, tagRGBQUAD* pPaletteDst, tagL_RGBQUAD16* pPaletteSrc16, tagL_RGBQUAD16* pPaletteDst16, uint uFlags, int uLowBit, int uHighBit, uint crTransparency)
	{
		return LtKrnExports.L_ConvertBufferExt3(pBuffer, nWidth, nBitsPerPixelSrc, nBitsPerPixelDst, nOrderSrc, nOrderDst, pPaletteSrc, pPaletteDst, pPaletteSrc16, pPaletteDst16, uFlags, uLowBit, uHighBit, crTransparency);
	}

	// Token: 0x0600012B RID: 299 RVA: 0x000026B8 File Offset: 0x00001AB8
	internal unsafe static int L_ConvertFromDIB(_BITMAPHANDLE* pBitmap, uint uStructSize, tagBITMAPINFO* pInfo, byte* pBits)
	{
		return LtKrnExports.L_ConvertFromDIB((void*)pBitmap, uStructSize, (void*)pInfo, pBits);
	}

	// Token: 0x0600012C RID: 300 RVA: 0x000026D0 File Offset: 0x00001AD0
	internal unsafe static void* L_ConvertToDIB(_BITMAPHANDLE* pBitmap, uint uType)
	{
		return LtKrnExports.L_ConvertToDIB((void*)pBitmap, uType);
	}

	// Token: 0x0600012D RID: 301 RVA: 0x000026E4 File Offset: 0x00001AE4
	internal unsafe static int L_CopyBitmap(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize)
	{
		return LtKrnExports.L_CopyBitmap((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize);
	}

	// Token: 0x0600012E RID: 302 RVA: 0x000026FC File Offset: 0x00001AFC
	internal unsafe static int L_CopyBitmap2(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, uint uMemory)
	{
		return LtKrnExports.L_CopyBitmap2((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, uMemory);
	}

	// Token: 0x0600012F RID: 303 RVA: 0x00002714 File Offset: 0x00001B14
	internal unsafe static int L_CopyBitmapData(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc)
	{
		return LtKrnExports.L_CopyBitmapData((void*)pBitmapDst, (void*)pBitmapSrc);
	}

	// Token: 0x06000130 RID: 304 RVA: 0x00002728 File Offset: 0x00001B28
	internal unsafe static int L_CopyBitmapHandle(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize)
	{
		return LtKrnExports.L_CopyBitmapHandle((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize);
	}

	// Token: 0x06000131 RID: 305 RVA: 0x00002740 File Offset: 0x00001B40
	internal unsafe static int L_CopyBitmapListItems(HBITMAPLIST__** phList, HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_CopyBitmapListItems((void**)phList, (void*)hList, uIndex, uCount);
	}

	// Token: 0x06000132 RID: 306 RVA: 0x00002758 File Offset: 0x00001B58
	internal unsafe static int L_CopyBitmapRect(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight)
	{
		return LtKrnExports.L_CopyBitmapRect((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, nCol, nRow, uWidth, uHeight);
	}

	// Token: 0x06000133 RID: 307 RVA: 0x00002774 File Offset: 0x00001B74
	internal unsafe static int L_CopyBitmapRect2(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint uStructSize, int nCol, int nRow, uint uWidth, uint uHeight, uint uMemory)
	{
		return LtKrnExports.L_CopyBitmapRect2((void*)pBitmapDst, (void*)pBitmapSrc, uStructSize, nCol, nRow, uWidth, uHeight, uMemory);
	}

	// Token: 0x06000134 RID: 308 RVA: 0x00002794 File Offset: 0x00001B94
	internal unsafe static int L_CreateBitmap(_BITMAPHANDLE* pBitmap, uint uStructSize, uint uMemory, uint uWidth, uint uHeight, uint uBitsPerPixel, uint uOrder, tagRGBQUAD* pPalette, uint uViewPerspective, byte* pData, ulong dwSize)
	{
		return LtKrnExports.L_CreateBitmap((void*)pBitmap, uStructSize, uMemory, uWidth, uHeight, uBitsPerPixel, uOrder, (void*)pPalette, uViewPerspective, pData, dwSize);
	}

	// Token: 0x06000135 RID: 309 RVA: 0x000027B8 File Offset: 0x00001BB8
	internal unsafe static int L_VersionInfo(_VERSIONINFO* pVersionInfo, uint uStructSize)
	{
		return LtKrnExports.L_VersionInfo(pVersionInfo, uStructSize);
	}

	// Token: 0x06000136 RID: 310 RVA: 0x000027CC File Offset: 0x00001BCC
	internal unsafe static int L_CreateBitmapList(HBITMAPLIST__** phList)
	{
		return LtKrnExports.L_CreateBitmapList((void**)phList);
	}

	// Token: 0x06000137 RID: 311 RVA: 0x000027E0 File Offset: 0x00001BE0
	internal unsafe static uint* L_CreateUserMatchTable(tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_CreateUserMatchTable((void*)pPalette, uColors);
	}

	// Token: 0x06000138 RID: 312 RVA: 0x000027F4 File Offset: 0x00001BF4
	internal static int L_DefaultDithering(uint uMethod)
	{
		return LtKrnExports.L_DefaultDithering(uMethod);
	}

	// Token: 0x06000139 RID: 313 RVA: 0x00002808 File Offset: 0x00001C08
	internal unsafe static int L_DeleteBitmapListItems(HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_DeleteBitmapListItems((void*)hList, uIndex, uCount);
	}

	// Token: 0x0600013A RID: 314 RVA: 0x00002820 File Offset: 0x00001C20
	internal unsafe static int L_DestroyBitmapList(HBITMAPLIST__* hList)
	{
		return LtKrnExports.L_DestroyBitmapList((void*)hList);
	}

	// Token: 0x0600013B RID: 315 RVA: 0x00002834 File Offset: 0x00001C34
	internal unsafe static int L_DitherLine(_BITMAPHANDLE* pBitmap, byte* pBufferSrc, byte* pBufferDst)
	{
		return LtKrnExports.L_DitherLine((void*)pBitmap, pBufferSrc, pBufferDst);
	}

	// Token: 0x0600013C RID: 316 RVA: 0x0000284C File Offset: 0x00001C4C
	internal unsafe static int L_CopyBitmapPalette(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap)
	{
		return LtKrnExports.L_CopyBitmapPalette((void*)pDstBitmap, (void*)pSrcBitmap);
	}

	// Token: 0x0600013D RID: 317 RVA: 0x00002860 File Offset: 0x00001C60
	internal unsafe static HPALETTE__* L_DupBitmapPalette(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_DupBitmapPalette((void*)pBitmap);
	}

	// Token: 0x0600013E RID: 318 RVA: 0x00002874 File Offset: 0x00001C74
	internal unsafe static HPALETTE__* L_DupPalette(HPALETTE__* hPalette)
	{
		return LtKrnExports.L_DupPalette((void*)hPalette);
	}

	// Token: 0x0600013F RID: 319 RVA: 0x00002888 File Offset: 0x00001C88
	internal unsafe static int L_ExpandRow(ushort* pRunBuffer, byte* pBuffer, uint nCol, int nWidth)
	{
		return LtKrnExports.L_ExpandRow(pRunBuffer, pBuffer, nCol, nWidth);
	}

	// Token: 0x06000140 RID: 320 RVA: 0x000028A0 File Offset: 0x00001CA0
	internal unsafe static int L_ExpandRows(ushort* pRun, byte* pBuffer, uint nWidth, uint nRows)
	{
		return LtKrnExports.L_ExpandRows(pRun, pBuffer, nWidth, nRows);
	}

	// Token: 0x06000141 RID: 321 RVA: 0x000028B8 File Offset: 0x00001CB8
	internal unsafe static int L_FillBitmap(_BITMAPHANDLE* pBitmap, uint crFill)
	{
		return LtKrnExports.L_FillBitmap((void*)pBitmap, crFill);
	}

	// Token: 0x06000142 RID: 322 RVA: 0x000028CC File Offset: 0x00001CCC
	internal unsafe static int L_FillBitmap2(_BITMAPHANDLE* pBitmap, uint crFill, byte bAlpha)
	{
		return LtKrnExports.L_FillBitmap2((void*)pBitmap, crFill, bAlpha);
	}

	// Token: 0x06000143 RID: 323 RVA: 0x000028E4 File Offset: 0x00001CE4
	internal unsafe static int L_FlipBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_FlipBitmap((void*)pBitmap);
	}

	// Token: 0x06000144 RID: 324 RVA: 0x000028F8 File Offset: 0x00001CF8
	internal unsafe static void L_FreeBitmap(_BITMAPHANDLE* pBitmap)
	{
		LtKrnExports.L_FreeBitmap((void*)pBitmap);
	}

	// Token: 0x06000145 RID: 325 RVA: 0x0000290C File Offset: 0x00001D0C
	internal unsafe static int L_FreeUserMatchTable(uint* pTable)
	{
		return LtKrnExports.L_FreeUserMatchTable(pTable);
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00002920 File Offset: 0x00001D20
	internal unsafe static int L_GetBitmapColors(_BITMAPHANDLE* pBitmap, int nIndex, int nCount, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_GetBitmapColors((void*)pBitmap, nIndex, nCount, (void*)pPalette);
	}

	// Token: 0x06000147 RID: 327 RVA: 0x00002938 File Offset: 0x00001D38
	internal unsafe static int L_GetBitmapListCount(HBITMAPLIST__* hList, uint* puCount)
	{
		return LtKrnExports.L_GetBitmapListCount((void*)hList, puCount);
	}

	// Token: 0x06000148 RID: 328 RVA: 0x0000294C File Offset: 0x00001D4C
	internal unsafe static int L_GetBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap, uint uStructSize)
	{
		return LtKrnExports.L_GetBitmapListItem((void*)hList, uIndex, (void*)pBitmap, uStructSize);
	}

	// Token: 0x06000149 RID: 329 RVA: 0x00002964 File Offset: 0x00001D64
	internal unsafe static long L_GetBitmapRow(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, ulong uBytes)
	{
		return LtKrnExports.L_GetBitmapRow((void*)pBitmap, pBuffer, nRow, uBytes);
	}

	// Token: 0x0600014A RID: 330 RVA: 0x0000297C File Offset: 0x00001D7C
	internal unsafe static long L_GetBitmapRowCol(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetBitmapRowCol((void*)pBitmap, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x0600014B RID: 331 RVA: 0x00002994 File Offset: 0x00001D94
	internal unsafe static long L_GetBitmapRowColCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, int nRow, int nCol, ulong uWidth)
	{
		return LtKrnExports.L_GetBitmapRowColCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nCol, uWidth);
	}

	// Token: 0x0600014C RID: 332 RVA: 0x000029B0 File Offset: 0x00001DB0
	internal unsafe static int L_GetBitmapRowCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, uint nRow, uint nLines)
	{
		return LtKrnExports.L_GetBitmapRowCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nLines);
	}

	// Token: 0x0600014D RID: 333 RVA: 0x000029C8 File Offset: 0x00001DC8
	internal unsafe static int L_GetFixedPalette(tagRGBQUAD* pPalette, int nBitsPerPixel)
	{
		return LtKrnExports.L_GetFixedPalette((void*)pPalette, nBitsPerPixel);
	}

	// Token: 0x0600014E RID: 334 RVA: 0x000029DC File Offset: 0x00001DDC
	internal unsafe static uint L_GetPixelColor(_BITMAPHANDLE* pBitmap, int nRow, int nCol)
	{
		return LtKrnExports.L_GetPixelColor((void*)pBitmap, nRow, nCol);
	}

	// Token: 0x0600014F RID: 335 RVA: 0x000029F4 File Offset: 0x00001DF4
	internal unsafe static method L_GetStatusCallBack(void** ppUserData)
	{
		return LtKrnExports.L_GetStatusCallBack(ppUserData);
	}

	// Token: 0x06000150 RID: 336 RVA: 0x00002A08 File Offset: 0x00001E08
	internal unsafe static void L_SetStatusCallBack(method pfnCallback, void* pUserData, method* pfnOldCallback, void** ppOldUserData)
	{
		LtKrnExports.L_SetStatusCallBack(pfnCallback, pUserData, pfnOldCallback, ppOldUserData);
	}

	// Token: 0x06000151 RID: 337 RVA: 0x00002A20 File Offset: 0x00001E20
	internal unsafe static void L_SetAllocateBitmapCallback(method pfnCallback, void* pUserData, method* pfnOldCallback, void** ppOldUserData)
	{
		LtKrnExports.L_SetAllocateBitmapCallback(pfnCallback, pUserData, pfnOldCallback, ppOldUserData);
	}

	// Token: 0x06000152 RID: 338 RVA: 0x00002A38 File Offset: 0x00001E38
	internal unsafe static method L_GetCopyStatusCallBack(void** ppUserData)
	{
		return LtKrnExports.L_GetCopyStatusCallBack(ppUserData);
	}

	// Token: 0x06000153 RID: 339 RVA: 0x00002A4C File Offset: 0x00001E4C
	internal unsafe static void L_SetCopyStatusCallBack(method pfnCallback, void* pUserData, method* pOldFunction, void** ppUserData)
	{
		LtKrnExports.L_SetCopyStatusCallBack(pfnCallback, pUserData, pOldFunction, ppUserData);
	}

	// Token: 0x06000154 RID: 340 RVA: 0x00002A64 File Offset: 0x00001E64
	internal unsafe static void L_Gray32To16(int nWidth, uint* pInPixel, ushort* pOutPixel, uint uMask16, int nShiftRight, long nMinVal, long nMaxVal)
	{
		LtKrnExports.L_Gray32To16(nWidth, pInPixel, pOutPixel, uMask16, nShiftRight, nMinVal, nMaxVal);
	}

	// Token: 0x06000155 RID: 341 RVA: 0x00002A80 File Offset: 0x00001E80
	internal unsafe static void L_Gray32To8(int nWidth, uint* pInPixel, byte* pOutPixel, uint uMask16, int nShiftRight, long nMinVal, long nMaxVal)
	{
		LtKrnExports.L_Gray32To8(nWidth, pInPixel, pOutPixel, uMask16, nShiftRight, nMinVal, nMaxVal);
	}

	// Token: 0x06000156 RID: 342 RVA: 0x00002A9C File Offset: 0x00001E9C
	internal unsafe static int L_GrayScaleBitmap(_BITMAPHANDLE* pBitmap, int nBitsPerPixel)
	{
		return LtKrnExports.L_GrayScaleBitmap((void*)pBitmap, nBitsPerPixel);
	}

	// Token: 0x06000157 RID: 343 RVA: 0x00002AB0 File Offset: 0x00001EB0
	internal unsafe static int L_InitBitmap(_BITMAPHANDLE* pBitmap, uint uStructSize, int nWidth, int nHeight, int nBitsPerPixel)
	{
		return LtKrnExports.L_InitBitmap((void*)pBitmap, uStructSize, nWidth, nHeight, nBitsPerPixel);
	}

	// Token: 0x06000158 RID: 344 RVA: 0x00002AC8 File Offset: 0x00001EC8
	internal unsafe static int L_InsertBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_InsertBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000159 RID: 345 RVA: 0x00002AE0 File Offset: 0x00001EE0
	internal unsafe static int L_IsGrayScaleBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IsGrayScaleBitmap((void*)pBitmap);
	}

	// Token: 0x0600015A RID: 346 RVA: 0x00002AF4 File Offset: 0x00001EF4
	internal static int L_IsSupportLocked(uint uType)
	{
		return LtKrnExports.L_IsSupportLocked(uType);
	}

	// Token: 0x0600015B RID: 347 RVA: 0x00002B08 File Offset: 0x00001F08
	internal unsafe static int L_PointFromBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, int* px, int* py)
	{
		return LtKrnExports.L_PointFromBitmap((void*)pBitmap, ViewPerspective, px, py);
	}

	// Token: 0x0600015C RID: 348 RVA: 0x00002B20 File Offset: 0x00001F20
	internal unsafe static int L_PointToBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, int* px, int* py)
	{
		return LtKrnExports.L_PointToBitmap((void*)pBitmap, ViewPerspective, px, py);
	}

	// Token: 0x0600015D RID: 349 RVA: 0x00002B38 File Offset: 0x00001F38
	internal unsafe static int L_PutBitmapColors(_BITMAPHANDLE* pBitmap, int nIndex, int nCount, tagRGBQUAD* pPalette)
	{
		return LtKrnExports.L_PutBitmapColors((void*)pBitmap, nIndex, nCount, (void*)pPalette);
	}

	// Token: 0x0600015E RID: 350 RVA: 0x00002B50 File Offset: 0x00001F50
	internal unsafe static long L_PutBitmapRow(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, ulong uBytes)
	{
		return LtKrnExports.L_PutBitmapRow((void*)pBitmap, pBuffer, nRow, uBytes);
	}

	// Token: 0x0600015F RID: 351 RVA: 0x00002B68 File Offset: 0x00001F68
	internal unsafe static long L_PutBitmapRowCol(_BITMAPHANDLE* pBitmap, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_PutBitmapRowCol((void*)pBitmap, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x06000160 RID: 352 RVA: 0x00002B80 File Offset: 0x00001F80
	internal unsafe static long L_PutBitmapRowColCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, int nRow, int nCol, uint uWidth)
	{
		return LtKrnExports.L_PutBitmapRowColCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nCol, uWidth);
	}

	// Token: 0x06000161 RID: 353 RVA: 0x00002B9C File Offset: 0x00001F9C
	internal unsafe static int L_PutBitmapRowCompressed(_BITMAPHANDLE* pBitmap, byte* pWorkBuffer, ushort* pRunBuffer, uint nRow, uint nLines)
	{
		return LtKrnExports.L_PutBitmapRowCompressed((void*)pBitmap, pWorkBuffer, pRunBuffer, nRow, nLines);
	}

	// Token: 0x06000162 RID: 354 RVA: 0x00002BB4 File Offset: 0x00001FB4
	internal unsafe static int L_PutPixelColor(_BITMAPHANDLE* pBitmap, int nRow, int nCol, uint crColor)
	{
		return LtKrnExports.L_PutPixelColor((void*)pBitmap, nRow, nCol, crColor);
	}

	// Token: 0x06000163 RID: 355 RVA: 0x00002BCC File Offset: 0x00001FCC
	internal unsafe static int L_RectFromBitmap(_BITMAPHANDLE* pBitmap, int ViewPerspective, tagRECT* lprc)
	{
		return LtKrnExports.L_RectFromBitmap((void*)pBitmap, ViewPerspective, (void*)lprc);
	}

	// Token: 0x06000164 RID: 356 RVA: 0x00002BE4 File Offset: 0x00001FE4
	internal unsafe static int L_RectToBitmap(_BITMAPHANDLE* pBitmap, int nViewPerspective, tagRECT* lprc)
	{
		return LtKrnExports.L_RectToBitmap((void*)pBitmap, nViewPerspective, (void*)lprc);
	}

	// Token: 0x06000165 RID: 357 RVA: 0x00002BFC File Offset: 0x00001FFC
	internal unsafe static void L_RedirectIO(method pfnOpen, method pfnRead, method pfnWrite, method pfnSeek, method pfnClose, void* pUserData)
	{
		LtKrnExports.L_RedirectIO(pfnOpen, pfnRead, pfnWrite, pfnSeek, pfnClose, pUserData);
	}

	// Token: 0x06000166 RID: 358 RVA: 0x00002C18 File Offset: 0x00002018
	internal unsafe static int L_ReleaseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReleaseBitmap((void*)pBitmap);
	}

	// Token: 0x06000167 RID: 359 RVA: 0x00002C2C File Offset: 0x0000202C
	internal unsafe static int L_RemoveBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_RemoveBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000168 RID: 360 RVA: 0x00002C44 File Offset: 0x00002044
	internal unsafe static int L_ReplaceBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pNewBitmap, _BITMAPHANDLE* pOldBitmap, uint uStructSize)
	{
		return LtKrnExports.L_ReplaceBitmapListItem((void*)hList, uIndex, (void*)pNewBitmap, (void*)pOldBitmap, uStructSize);
	}

	// Token: 0x06000169 RID: 361 RVA: 0x00002C5C File Offset: 0x0000205C
	internal unsafe static int L_Resize(byte* pBuffer, int nRow, int nBitsPerPixel, int* pXSize, int* pYSize, void* pResizeData)
	{
		return LtKrnExports.L_Resize(pBuffer, nRow, nBitsPerPixel, pXSize, pYSize, pResizeData);
	}

	// Token: 0x0600016A RID: 362 RVA: 0x00002C78 File Offset: 0x00002078
	internal unsafe static int L_ResizeBitmap(_BITMAPHANDLE* pBitmapSrc, _BITMAPHANDLE* pDestBitmap, uint uFlags)
	{
		return LtKrnExports.L_ResizeBitmap((void*)pBitmapSrc, (void*)pDestBitmap, uFlags);
	}

	// Token: 0x0600016B RID: 363 RVA: 0x00002C90 File Offset: 0x00002090
	internal unsafe static int L_ReverseBitmap(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReverseBitmap((void*)pBitmap);
	}

	// Token: 0x0600016C RID: 364 RVA: 0x00002CA4 File Offset: 0x000020A4
	internal unsafe static int L_RotateBitmap(_BITMAPHANDLE* pBitmap, int nAngle, uint uFlags, uint crFill)
	{
		return LtKrnExports.L_RotateBitmap((void*)pBitmap, nAngle, uFlags, crFill);
	}

	// Token: 0x0600016D RID: 365 RVA: 0x00002CBC File Offset: 0x000020BC
	internal unsafe static int L_RotateBitmapViewPerspective(_BITMAPHANDLE* pBitmap, int nAngle)
	{
		return LtKrnExports.L_RotateBitmapViewPerspective((void*)pBitmap, nAngle);
	}

	// Token: 0x0600016E RID: 366 RVA: 0x00002CD0 File Offset: 0x000020D0
	internal unsafe static int L_SetBitmapDataPointer(_BITMAPHANDLE* pBitmap, byte* pData, ulong dwSize)
	{
		return LtKrnExports.L_SetBitmapDataPointer((void*)pBitmap, pData, dwSize);
	}

	// Token: 0x0600016F RID: 367 RVA: 0x00002CE8 File Offset: 0x000020E8
	internal unsafe static int L_SetBitmapListItem(HBITMAPLIST__* hList, uint uIndex, _BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_SetBitmapListItem((void*)hList, uIndex, (void*)pBitmap);
	}

	// Token: 0x06000170 RID: 368 RVA: 0x00002D00 File Offset: 0x00002100
	internal unsafe static uint* L_SetUserMatchTable(uint* pTable)
	{
		return LtKrnExports.L_SetUserMatchTable(pTable);
	}

	// Token: 0x06000171 RID: 369 RVA: 0x00002D14 File Offset: 0x00002114
	internal unsafe static int L_SizeBitmap(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight, uint uFlags)
	{
		return LtKrnExports.L_SizeBitmap((void*)pBitmap, nWidth, nHeight, uFlags);
	}

	// Token: 0x06000172 RID: 370 RVA: 0x00002D2C File Offset: 0x0000212C
	internal unsafe static int L_StartDithering(_BITMAPHANDLE* pBitmap, tagRGBQUAD* pPalette, uint uColors)
	{
		return LtKrnExports.L_StartDithering((void*)pBitmap, (void*)pPalette, uColors);
	}

	// Token: 0x06000173 RID: 371 RVA: 0x00002D44 File Offset: 0x00002144
	internal unsafe static int L_StartResize(int nOldWidth, int nOldHeight, int nNewWidth, int nNewHeight, void** ppResizeData)
	{
		return LtKrnExports.L_StartResize(nOldWidth, nOldHeight, nNewWidth, nNewHeight, ppResizeData);
	}

	// Token: 0x06000174 RID: 372 RVA: 0x00002D5C File Offset: 0x0000215C
	internal unsafe static int L_StopDithering(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_StopDithering((void*)pBitmap);
	}

	// Token: 0x06000175 RID: 373 RVA: 0x00002D70 File Offset: 0x00002170
	internal unsafe static int L_StopResize(void* pResizeData)
	{
		return LtKrnExports.L_StopResize(pResizeData);
	}

	// Token: 0x06000176 RID: 374 RVA: 0x00002D84 File Offset: 0x00002184
	internal unsafe static uint L_TranslateBitmapColor(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, uint crColor)
	{
		return LtKrnExports.L_TranslateBitmapColor((void*)pBitmapDst, (void*)pBitmapSrc, crColor);
	}

	// Token: 0x06000177 RID: 375 RVA: 0x00002D9C File Offset: 0x0000219C
	internal unsafe static int L_ToggleBitmapCompression(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ToggleBitmapCompression((void*)pBitmap);
	}

	// Token: 0x06000178 RID: 376 RVA: 0x00002DB0 File Offset: 0x000021B0
	internal unsafe static int L_TrimBitmap(_BITMAPHANDLE* pBitmap, int nCol, int nRow, uint uWidth, uint uHeight)
	{
		return LtKrnExports.L_TrimBitmap((void*)pBitmap, nCol, nRow, uWidth, uHeight);
	}

	// Token: 0x06000179 RID: 377 RVA: 0x00002DC8 File Offset: 0x000021C8
	internal unsafe static int L_SetLicenseFile(char* pszLicenseFile, char* pszDeveloperKey)
	{
		return LtKrnExports.L_SetLicenseFile(pszLicenseFile, pszDeveloperKey);
	}

	// Token: 0x0600017A RID: 378 RVA: 0x00002DDC File Offset: 0x000021DC
	internal unsafe static int L_SetLicenseBuffer(byte* pLicenseBuffer, long nSize, char* pszDeveloperKey)
	{
		return LtKrnExports.L_SetLicenseBuffer(pLicenseBuffer, nSize, pszDeveloperKey);
	}

	// Token: 0x0600017B RID: 379 RVA: 0x00002DF4 File Offset: 0x000021F4
	internal static int L_KernelHasExpired()
	{
		return LtKrnExports.L_KernelHasExpired();
	}

	// Token: 0x0600017C RID: 380 RVA: 0x00002E08 File Offset: 0x00002208
	internal unsafe static int L_IntInitLEADTOOLSData(int* exp_year, int* exp_month, int* exp_day, int bForce)
	{
		return LtKrnExports.L_IntInitLEADTOOLSData(exp_year, exp_month, exp_day, bForce);
	}

	// Token: 0x0600017D RID: 381 RVA: 0x00002E20 File Offset: 0x00002220
	internal unsafe static int L_FlipBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_FlipBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x0600017E RID: 382 RVA: 0x00002E34 File Offset: 0x00002234
	internal unsafe static int L_ReverseBitmapViewPerspective(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_ReverseBitmapViewPerspective((void*)pBitmap);
	}

	// Token: 0x0600017F RID: 383 RVA: 0x00002E48 File Offset: 0x00002248
	internal unsafe static int L_StartResizeBitmap(_BITMAPHANDLE* pBitmap, int nNewWidth, int nNewHeight, int nNewBits, tagRGBQUAD* pPalette, int nColors, uint uFlags, method pfnCallback, void* pCallbackData, void** ppResizeData)
	{
		return LtKrnExports.L_StartResizeBitmap((void*)pBitmap, nNewWidth, nNewHeight, nNewBits, (void*)pPalette, nColors, uFlags, pfnCallback, pCallbackData, ppResizeData);
	}

	// Token: 0x06000180 RID: 384 RVA: 0x00002E6C File Offset: 0x0000226C
	internal unsafe static int L_GetResizedRowCol(void* pResizeData, byte* pBuffer, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetResizedRowCol(pResizeData, pBuffer, nRow, nCol, uBytes);
	}

	// Token: 0x06000181 RID: 385 RVA: 0x00002E84 File Offset: 0x00002284
	internal unsafe static int L_StopResizeBitmap(void* pResizeData)
	{
		return LtKrnExports.L_StopResizeBitmap(pResizeData);
	}

	// Token: 0x06000182 RID: 386 RVA: 0x00002E98 File Offset: 0x00002298
	internal unsafe static int L_MoveBitmapListItems(HBITMAPLIST__** phList, HBITMAPLIST__* hList, uint uIndex, uint uCount)
	{
		return LtKrnExports.L_MoveBitmapListItems((void**)phList, (void*)hList, uIndex, uCount);
	}

	// Token: 0x06000183 RID: 387 RVA: 0x00002EB0 File Offset: 0x000022B0
	internal unsafe static int L_ChangeBitmapCompression(_BITMAPHANDLE* pBitmap, int nComp)
	{
		return LtKrnExports.L_ChangeBitmapCompression((void*)pBitmap, nComp);
	}

	// Token: 0x06000184 RID: 388 RVA: 0x00002EC4 File Offset: 0x000022C4
	internal unsafe static int L_GetPixelData(_BITMAPHANDLE* pBitmap, void* pData, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_GetPixelData((void*)pBitmap, pData, nRow, nCol, uBytes);
	}

	// Token: 0x06000185 RID: 389 RVA: 0x00002EDC File Offset: 0x000022DC
	internal unsafe static int L_PutPixelData(_BITMAPHANDLE* pBitmap, void* pData, int nRow, int nCol, ulong uBytes)
	{
		return LtKrnExports.L_PutPixelData((void*)pBitmap, pData, nRow, nCol, uBytes);
	}

	// Token: 0x06000186 RID: 390 RVA: 0x00002EF4 File Offset: 0x000022F4
	internal static int L_SetDefaultMemoryType(uint uMemory)
	{
		return LtKrnExports.L_SetDefaultMemoryType(uMemory);
	}

	// Token: 0x06000187 RID: 391 RVA: 0x00002F08 File Offset: 0x00002308
	internal unsafe static int L_GetDefaultMemoryType(uint* puMemory)
	{
		return LtKrnExports.L_GetDefaultMemoryType(puMemory);
	}

	// Token: 0x06000188 RID: 392 RVA: 0x00002F1C File Offset: 0x0000231C
	internal static int L_SetMemoryThresholds(int nTiledThreshold, long nMaxConvSize, long nTileSize, int nConvTiles, int nConvBuffers, uint uFlags)
	{
		return LtKrnExports.L_SetMemoryThresholds(nTiledThreshold, nMaxConvSize, nTileSize, nConvTiles, nConvBuffers, uFlags);
	}

	// Token: 0x06000189 RID: 393 RVA: 0x00002F38 File Offset: 0x00002338
	internal unsafe static void L_GetMemoryThresholds(int* pnTiledThreshold, long* pnMaxConvSize, long* pnTileSize, int* pnConvTiles, int* pnConvBuffers)
	{
		LtKrnExports.L_GetMemoryThresholds(pnTiledThreshold, pnMaxConvSize, pnTileSize, pnConvTiles, pnConvBuffers);
	}

	// Token: 0x0600018A RID: 394 RVA: 0x00002F50 File Offset: 0x00002350
	internal unsafe static int L_SetBitmapMemoryInfo(_BITMAPHANDLE* pBitmap, uint uMemory, long uTileSize, uint uTotalTiles, uint uConvTiles, uint uMaxTileViews, uint uTileViews, uint uFlags)
	{
		return LtKrnExports.L_SetBitmapMemoryInfo((void*)pBitmap, uMemory, uTileSize, uTotalTiles, uConvTiles, uMaxTileViews, uTileViews, uFlags);
	}

	// Token: 0x0600018B RID: 395 RVA: 0x00002F70 File Offset: 0x00002370
	internal unsafe static int L_GetBitmapMemoryInfo(_BITMAPHANDLE* pBitmap, uint* puMemory, long* puTileSize, uint* puTotalTiles, uint* puConvTiles, uint* puMaxTileViews, uint* puTileViews)
	{
		return LtKrnExports.L_GetBitmapMemoryInfo((void*)pBitmap, puMemory, puTileSize, puTotalTiles, puConvTiles, puMaxTileViews, puTileViews);
	}

	// Token: 0x0600018C RID: 396 RVA: 0x00002F8C File Offset: 0x0000238C
	internal unsafe static int L_SetTempDirectory(char* pszTempDir)
	{
		return LtKrnExports.L_SetTempDirectory(pszTempDir);
	}

	// Token: 0x0600018D RID: 397 RVA: 0x00002FA0 File Offset: 0x000023A0
	internal unsafe static int L_GetTempDirectory(char* pszTempDir, ulong uSize)
	{
		return LtKrnExports.L_GetTempDirectory(pszTempDir, uSize);
	}

	// Token: 0x0600018E RID: 398 RVA: 0x00002FB4 File Offset: 0x000023B4
	internal unsafe static int L_SetBitmapPalette(_BITMAPHANDLE* pBitmap, HPALETTE__* hPalette)
	{
		return LtKrnExports.L_SetBitmapPalette((void*)pBitmap, (void*)hPalette);
	}

	// Token: 0x0600018F RID: 399 RVA: 0x00002FC8 File Offset: 0x000023C8
	internal unsafe static int L_ScrambleBitmap(_BITMAPHANDLE* pBitmap, int nColStart, int nRowStart, int nWidth, int nHeight, uint uKey, uint uFlags)
	{
		return LtKrnExports.L_ScrambleBitmap((void*)pBitmap, nColStart, nRowStart, nWidth, nHeight, uKey, uFlags);
	}

	// Token: 0x06000190 RID: 400 RVA: 0x00002FE4 File Offset: 0x000023E4
	internal unsafe static int L_CombineBitmapWarp(_BITMAPHANDLE* pBitmapDst, tagPOINT* ptDstArray, _BITMAPHANDLE* pBitmapSrc, tagPOINT ptSrc, int nSrcWidth, int nSrcHeight, uint uFlags)
	{
		return LtKrnExports.L_CombineBitmapWarp((void*)pBitmapDst, ptDstArray, (void*)pBitmapSrc, ptSrc, *(ref ptSrc + 4), nSrcWidth, nSrcHeight, uFlags);
	}

	// Token: 0x06000191 RID: 401 RVA: 0x00003008 File Offset: 0x00002408
	internal unsafe static int L_SetOverlayBitmap(_BITMAPHANDLE* pBitmap, int nIndex, _BITMAPHANDLE* pOverlayBitmap, uint uFlags)
	{
		return LtKrnExports.L_SetOverlayBitmap((void*)pBitmap, nIndex, (void*)pOverlayBitmap, uFlags);
	}

	// Token: 0x06000192 RID: 402 RVA: 0x00003020 File Offset: 0x00002420
	internal unsafe static int L_GetOverlayBitmap(_BITMAPHANDLE* pBitmap, int nIndex, _BITMAPHANDLE* pOverlayBitmap, uint uStructSize, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayBitmap((void*)pBitmap, nIndex, (void*)pOverlayBitmap, uStructSize, uFlags);
	}

	// Token: 0x06000193 RID: 403 RVA: 0x00003038 File Offset: 0x00002438
	internal unsafe static int L_SetOverlayAttributes(_BITMAPHANDLE* pBitmap, int nIndex, _OVERLAYATTRIBUTES* pOverlayAttributes, uint uFlags)
	{
		return LtKrnExports.L_SetOverlayAttributes((void*)pBitmap, nIndex, (void*)pOverlayAttributes, uFlags);
	}

	// Token: 0x06000194 RID: 404 RVA: 0x00003050 File Offset: 0x00002450
	internal unsafe static int L_GetOverlayAttributes(_BITMAPHANDLE* pBitmap, int nIndex, _OVERLAYATTRIBUTES* pOverlayAttributes, uint uStructSize, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayAttributes((void*)pBitmap, nIndex, (void*)pOverlayAttributes, uStructSize, uFlags);
	}

	// Token: 0x06000195 RID: 405 RVA: 0x00003068 File Offset: 0x00002468
	internal unsafe static int L_UpdateBitmapOverlayBits(_BITMAPHANDLE* pBitmap, int nIndex, uint uFlags)
	{
		return LtKrnExports.L_UpdateBitmapOverlayBits((void*)pBitmap, nIndex, uFlags);
	}

	// Token: 0x06000196 RID: 406 RVA: 0x00003080 File Offset: 0x00002480
	internal unsafe static int L_GetOverlayCount(_BITMAPHANDLE* pBitmap, uint* puCount, uint uFlags)
	{
		return LtKrnExports.L_GetOverlayCount((void*)pBitmap, puCount, uFlags);
	}

	// Token: 0x06000197 RID: 407 RVA: 0x00003098 File Offset: 0x00002498
	internal unsafe static HDC__* L_CreateLeadDC(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_CreateLeadDC((void*)pBitmap);
	}

	// Token: 0x06000198 RID: 408 RVA: 0x000030AC File Offset: 0x000024AC
	internal unsafe static int L_DeleteLeadDC(HDC__* hDC)
	{
		return LtKrnExports.L_DeleteLeadDC((void*)hDC);
	}

	// Token: 0x06000199 RID: 409 RVA: 0x000030C0 File Offset: 0x000024C0
	internal unsafe static int L_GetBitmapAlpha(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pAlpha, uint uStructSize)
	{
		return LtKrnExports.L_GetBitmapAlpha((void*)pBitmap, (void*)pAlpha, uStructSize);
	}

	// Token: 0x0600019A RID: 410 RVA: 0x000030D8 File Offset: 0x000024D8
	internal unsafe static int L_SetBitmapAlpha(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pAlpha)
	{
		return LtKrnExports.L_SetBitmapAlpha((void*)pBitmap, (void*)pAlpha);
	}

	// Token: 0x0600019B RID: 411 RVA: 0x000030EC File Offset: 0x000024EC
	internal unsafe static int L_SetBitmapAlphaValues(_BITMAPHANDLE* pBitmap, ushort uAlpha)
	{
		return LtKrnExports.L_SetBitmapAlphaValues((void*)pBitmap, uAlpha);
	}

	// Token: 0x0600019C RID: 412 RVA: 0x00003100 File Offset: 0x00002500
	internal unsafe static int L_ShearBitmap(_BITMAPHANDLE* pBitmap, int nAngle, int fHorizontal, uint crFill)
	{
		return LtKrnExports.L_ShearBitmap((void*)pBitmap, nAngle, fHorizontal, crFill);
	}

	// Token: 0x0600019D RID: 413 RVA: 0x00003118 File Offset: 0x00002518
	internal static int L_HasExpired()
	{
		return LtKrnExports.L_HasExpired();
	}

	// Token: 0x0600019E RID: 414 RVA: 0x0000312C File Offset: 0x0000252C
	internal unsafe static char* L_SkipPath(char* path)
	{
		return LtKrnExports.L_SkipPath(path);
	}

	// Token: 0x0600019F RID: 415 RVA: 0x00003140 File Offset: 0x00002540
	internal unsafe static int L_IsMissingFile(char* apiDllName)
	{
		return LtKrnExports.L_IsMissingFile(apiDllName);
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x00003154 File Offset: 0x00002554
	internal unsafe static int L_CombineBitmapKrn(_BITMAPHANDLE* pBitmapDst, int nXDst, int nYDst, int nWidth, int nHeight, _BITMAPHANDLE* pBitmapSrc, int nXSrc, int nYSrc, uint uFlags)
	{
		return LtKrnExports.L_CombineBitmapKrn((void*)pBitmapDst, nXDst, nYDst, nWidth, nHeight, (void*)pBitmapSrc, nXSrc, nYSrc, uFlags);
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x00003174 File Offset: 0x00002574
	internal unsafe static int L_IntGetMinMaxValGray(_BITMAPHANDLE* pBitmap, long* pMinVal, long* pMaxVal)
	{
		return LtKrnExports.L_IntGetMinMaxValGray((void*)pBitmap, pMinVal, pMaxVal);
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x0000318C File Offset: 0x0000258C
	internal static int L_IntCheckShutdown()
	{
		return LtKrnExports.L_IntCheckShutdown();
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x000031A0 File Offset: 0x000025A0
	internal static void L_IntShutdown2(uint uType)
	{
		LtKrnExports.L_IntShutdown2(uType);
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x000031B4 File Offset: 0x000025B4
	internal unsafe static tagHugeMemoryHandle* L_AllocHugeMemory(uint uSize)
	{
		return LtKrnExports.L_AllocHugeMemory(uSize);
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x000031C8 File Offset: 0x000025C8
	internal unsafe static void L_FreeHugeMemory(tagHugeMemoryHandle* pHandle)
	{
		LtKrnExports.L_FreeHugeMemory(pHandle);
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x000031DC File Offset: 0x000025DC
	internal unsafe static int L_AccessHugeMemory(tagHugeMemoryHandle* pHandle, void** ppBuffer, uint uOffset, uint uMinSize)
	{
		return LtKrnExports.L_AccessHugeMemory(pHandle, ppBuffer, uOffset, uMinSize);
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x000031F4 File Offset: 0x000025F4
	internal unsafe static int L_ZeroHugeMemory(tagHugeMemoryHandle* pHandle, uint uOffset, uint uSize)
	{
		return LtKrnExports.L_ZeroHugeMemory(pHandle, uOffset, uSize);
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x0000320C File Offset: 0x0000260C
	internal unsafe static int L_DuplicateLUT(tagRGBQUAD** ppLUT8, uint* puLength8, tagL_RGBQUAD16** ppLUT16, uint* puLength16, uint uFlags)
	{
		return LtKrnExports.L_DuplicateLUT(ppLUT8, puLength8, ppLUT16, puLength16, uFlags);
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x00003224 File Offset: 0x00002624
	internal unsafe static int L_IsBitmapLUTLengthValid(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_IsBitmapLUTLengthValid(pBitmap);
	}

	// Token: 0x060001AA RID: 426 RVA: 0x00003238 File Offset: 0x00002638
	internal unsafe static tagL_RGBQUAD16* L_GetLUT16(_BITMAPHANDLE* pBitmap, int bIgnoreUseLUTFlag)
	{
		return LtKrnExports.L_GetLUT16(pBitmap, bIgnoreUseLUTFlag);
	}

	// Token: 0x060001AB RID: 427 RVA: 0x0000324C File Offset: 0x0000264C
	internal unsafe static int L_BitmapHasMeaningfulAlpha(_BITMAPHANDLE* pBitmap)
	{
		return LtKrnExports.L_BitmapHasMeaningfulAlpha(pBitmap);
	}

	// Token: 0x060001AC RID: 428 RVA: 0x00003260 File Offset: 0x00002660
	internal unsafe static int L_IntBeginCopyBitmap(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint uReason, uint* puMemoryType)
	{
		return LtKrnExports.L_IntBeginCopyBitmap(pDstBitmap, pSrcBitmap, uReason, puMemoryType);
	}

	// Token: 0x060001AD RID: 429 RVA: 0x00003278 File Offset: 0x00002678
	internal unsafe static int L_IntEndCopyBitmap(_BITMAPHANDLE* pSrcBitmap, uint uReason)
	{
		return LtKrnExports.L_IntEndCopyBitmap(pSrcBitmap, uReason);
	}

	// Token: 0x060001AE RID: 430 RVA: 0x0000328C File Offset: 0x0000268C
	internal unsafe static int L_IntCopyBitmapAccess(_BITMAPHANDLE* pDstBitmap, _BITMAPHANDLE* pSrcBitmap, uint dwFlags)
	{
		return LtKrnExports.L_IntCopyBitmapAccess(pDstBitmap, pSrcBitmap, dwFlags);
	}

	// Token: 0x060001AF RID: 431 RVA: 0x000032A4 File Offset: 0x000026A4
	internal unsafe static int L_IntAccessBitmap(_BITMAPHANDLE* pBitmap, int* pbLocked)
	{
		return LtKrnExports.L_IntAccessBitmap(pBitmap, pbLocked);
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x000032B8 File Offset: 0x000026B8
	internal unsafe static int L_IntReleaseBitmap(_BITMAPHANDLE* pBitmap, int bLocked, int nRet)
	{
		return LtKrnExports.L_IntReleaseBitmap(pBitmap, bLocked, nRet);
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x000032D0 File Offset: 0x000026D0
	internal unsafe static int L_StartResizeBitmap2(_BITMAPHANDLE* pBitmap, int nNewWidth, int nNewHeight, int nNewBits, tagRGBQUAD* pPalette, int nColors, uint uFlags, method pfnCallback, void* pCallbackData, void** ppResizeData, int nLowBit, int nHighBit)
	{
		return LtKrnExports.L_StartResizeBitmap2(pBitmap, nNewWidth, nNewHeight, nNewBits, pPalette, nColors, uFlags, pfnCallback, pCallbackData, ppResizeData, nLowBit, nHighBit);
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x000032F8 File Offset: 0x000026F8
	internal unsafe static int L_InitBitmapWithCallbacks(_BITMAPHANDLE* pBitmap, uint uStructSize, int nWidth, int nHeight, int nBitsPerPixel, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_InitBitmapWithCallbacks(pBitmap, uStructSize, nWidth, nHeight, nBitsPerPixel, pDataCallbacks);
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x00003314 File Offset: 0x00002714
	internal unsafe static int L_CreateBitmapWithCallbacks(_BITMAPHANDLE* pBitmap, uint uStructSize, uint uMemory, uint uWidth, uint uHeight, uint uBitsPerPixel, uint uOrder, tagRGBQUAD* pPalette, uint uViewPerspective, byte* pData, ulong dwSize, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_CreateBitmapWithCallbacks(pBitmap, uStructSize, uMemory, uWidth, uHeight, uBitsPerPixel, uOrder, pPalette, uViewPerspective, pData, (ulong)((uint)dwSize), pDataCallbacks);
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x0000333C File Offset: 0x0000273C
	internal unsafe static int L_SetBitmapDataCallbacks(_BITMAPHANDLE* pBitmap, _BITMAPHANDLEDATACALLBACKS* pDataCallbacks)
	{
		return LtKrnExports.L_SetBitmapDataCallbacks(pBitmap, pDataCallbacks);
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x00003350 File Offset: 0x00002750
	internal unsafe static int L_GetBitmapDataCallbacks(_BITMAPHANDLE* pBitmap, _BITMAPHANDLEDATACALLBACKS** ppDataCallbacks)
	{
		return LtKrnExports.L_GetBitmapDataCallbacks(pBitmap, ppDataCallbacks);
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x00003364 File Offset: 0x00002764
	internal unsafe static int L_IntResizeBitmap(_BITMAPHANDLE* pSrcBitmap, _BITMAPHANDLE* pDestBitmap, uint uFlags)
	{
		return LtKrnExports.L_IntResizeBitmap(pSrcBitmap, pDestBitmap, uFlags);
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x0000337C File Offset: 0x0000277C
	internal unsafe static int L_PadPixelData(byte* pData, int nBitsPerPixel, int nPixels, int nHighBit, int nLowBit, int nPadValue)
	{
		return LtKrnExports.L_PadPixelData(pData, nBitsPerPixel, nPixels, nHighBit, nLowBit, nPadValue);
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x00003398 File Offset: 0x00002798
	internal unsafe static void L_WriteEvent(char* pszMessage, L_EVENT_LEVEL level)
	{
		LtKrnExports.L_WriteEvent(pszMessage, (L_EVENT_LEVEL)level);
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x000033AC File Offset: 0x000027AC
	internal unsafe static int L_CopyMetaBitmap(_METABITMAP* pDst, _METABITMAP* pSrc)
	{
		return LtDisExports.L_CopyMetaBitmap((void*)pDst, (void*)pSrc);
	}

	// Token: 0x060001BA RID: 442 RVA: 0x000033C0 File Offset: 0x000027C0
	internal unsafe static HMETAFILE__* L_CopyMetafile(HMETAFILE__* hwmf, int bEMF)
	{
		return LtDisExports.L_CopyMetafile((void*)hwmf, bEMF);
	}

	// Token: 0x060001BB RID: 443 RVA: 0x000033D4 File Offset: 0x000027D4
	internal unsafe static void L_DeleteMetaBitmap(_METABITMAP* pMetaBitmap)
	{
		LtDisExports.L_DeleteMetaBitmap((void*)pMetaBitmap);
	}

	// Token: 0x060001BC RID: 444 RVA: 0x000033E8 File Offset: 0x000027E8
	internal unsafe static int L_GetMetafileInfo(HMETAFILE__* hMetafile, _METABITMAP* pMetaBitmap)
	{
		return LtDisExports.L_GetMetafileInfo((void*)hMetafile, (void*)pMetaBitmap);
	}

	// Token: 0x060001BD RID: 445 RVA: 0x000033FC File Offset: 0x000027FC
	internal unsafe static int L_PaintMetaBitmap(HDC__* hDC, _METABITMAP* pMetaBitmap, tagRECT* lprc)
	{
		return LtDisExports.L_PaintMetaBitmap((void*)hDC, (void*)pMetaBitmap, (void*)lprc);
	}

	// Token: 0x060001BE RID: 446 RVA: 0x00003414 File Offset: 0x00002814
	internal unsafe static int L_AllocateMetaBitmapBits(_METABITMAP* pMetaBitmap, void** ppMetaBits, uint* pdwMetaBitsSize)
	{
		return LtDisExports.L_AllocateMetaBitmapBits((void*)pMetaBitmap, ppMetaBits, pdwMetaBitsSize);
	}

	// Token: 0x060001BF RID: 447 RVA: 0x0000342C File Offset: 0x0000282C
	internal unsafe static int L_LoadMetaBitmap(char* pFile, _METABITMAP* pMetaBitmap)
	{
		return LtDisExports.L_LoadMetaBitmap(pFile, (void*)pMetaBitmap);
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x00003440 File Offset: 0x00002840
	internal unsafe static int L_ParseMetaBits(byte* pData, uint dwSize, _METABITMAP* pMetaBitmap, int bLoad)
	{
		return LtDisExports.L_ParseMetaBits(pData, dwSize, (void*)pMetaBitmap, bLoad);
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x00003458 File Offset: 0x00002858
	internal unsafe static void* L_CopyLeadRgnPtr(void* pRgn, int* pnRet)
	{
		return LtDisExports.L_CopyLeadRgnPtr(pRgn, pnRet);
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x0000346C File Offset: 0x0000286C
	internal unsafe static int L_CopyBitmapRgn(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pBitmapSrc, int nXOffset, int nYOffset)
	{
		return LtDisExports.L_CopyBitmapRgn((void*)pBitmapDst, (void*)pBitmapSrc, nXOffset, nYOffset);
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x00003484 File Offset: 0x00002884
	internal unsafe static int L_IntRotateBitmapRgn(_BITMAPHANDLE* pBitmap, int nOldWidth, int nOldHeight, int nAngle)
	{
		return LtDisExports.L_IntRotateBitmapRgn((void*)pBitmap, nOldWidth, nOldHeight, nAngle);
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x0000349C File Offset: 0x0000289C
	internal unsafe static int L_FlipBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_FlipBitmapRgn((void*)pBitmap);
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x000034B0 File Offset: 0x000028B0
	internal unsafe static int L_ReverseBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ReverseBitmapRgn((void*)pBitmap);
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x000034C4 File Offset: 0x000028C4
	internal unsafe static int L_SizeBitmapRgn(_BITMAPHANDLE* pBitmap, int nWidth, int nHeight)
	{
		return LtDisExports.L_SizeBitmapRgn((void*)pBitmap, nWidth, nHeight);
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x000034DC File Offset: 0x000028DC
	internal unsafe static int L_CopyLeadRgn(_LEADRGN** ppRgnOut, _LEADRGN* pRgn)
	{
		return LtDisExports.L_CopyLeadRgn((void**)ppRgnOut, (void*)pRgn);
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x000034F0 File Offset: 0x000028F0
	internal unsafe static int L_ConvertHandleToRgn(HRGN__* hRgn, _LEADRGN** ppRgn, int bNoClip)
	{
		return LtDisExports.L_ConvertHandleToRgn((void*)hRgn, (void**)ppRgn, bNoClip);
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x00003508 File Offset: 0x00002908
	internal unsafe static int L_SetBitmapRgn(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _LEADRGN* pRgn, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgn((void*)pBitmap, (void*)pXForm, (void*)pRgn, uCombineMode);
	}

	// Token: 0x060001CA RID: 458 RVA: 0x00003520 File Offset: 0x00002920
	internal unsafe static int L_OffsetLeadRgn(_LEADRGN* pRgn, int dx, int dy)
	{
		return LtDisExports.L_OffsetLeadRgn((void*)pRgn, dx, dy);
	}

	// Token: 0x060001CB RID: 459 RVA: 0x00003538 File Offset: 0x00002938
	internal unsafe static int L_IntShearBitmapRgn(_BITMAPHANDLE* pBitmap, int nAngle)
	{
		return LtDisExports.L_IntShearBitmapRgn((void*)pBitmap, nAngle);
	}

	// Token: 0x060001CC RID: 460 RVA: 0x0000354C File Offset: 0x0000294C
	internal unsafe static int L_IntSetBitmapRgnColor(_BITMAPHANDLE* pBitmap, uint crColor, uint uCombineMode)
	{
		return LtDisExports.L_IntSetBitmapRgnColor((void*)pBitmap, crColor, uCombineMode);
	}

	// Token: 0x060001CD RID: 461 RVA: 0x00003564 File Offset: 0x00002964
	internal unsafe static int L_IntSetBitmapRgnMagicWand(_BITMAPHANDLE* pBitmap, int x, int y, uint crBorderColor, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode, int bBorderValid)
	{
		return LtDisExports.L_IntSetBitmapRgnMagicWand((void*)pBitmap, x, y, crBorderColor, crLowerTolerance, crUpperTolerance, uCombineMode, bBorderValid);
	}

	// Token: 0x060001CE RID: 462 RVA: 0x00003584 File Offset: 0x00002984
	internal unsafe static int L_IntSetBitmapRgnRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_IntSetBitmapRgnRect((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x060001CF RID: 463 RVA: 0x0000359C File Offset: 0x0000299C
	internal unsafe static int L_FlipLeadRgn(_LEADRGN* pRgn, int nHeight)
	{
		return LtDisExports.L_FlipLeadRgn((void*)pRgn, nHeight);
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x000035B0 File Offset: 0x000029B0
	internal unsafe static int L_RotateLeadRgn(_LEADRGN* pRgn, int nSrcWidth, int nSrcHeight, int nDestWidth, int nDestHeight, int nAngle)
	{
		return LtDisExports.L_RotateLeadRgn((void*)pRgn, nSrcWidth, nSrcHeight, nDestWidth, nDestHeight, nAngle);
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x000035CC File Offset: 0x000029CC
	internal unsafe static int L_FrameBitmapRgn2(HDC__* hDC, HRGN__* hRgn, tagRECT* prcRgnBox, uint uType)
	{
		return LtDisExports.L_FrameBitmapRgn2((void*)hDC, (void*)hRgn, (void*)prcRgnBox, uType);
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x000035E4 File Offset: 0x000029E4
	internal unsafe static void L_GetDitherFlags(HDC__* hDC, _BITMAPHANDLE* pBitmap, int* pBitsPixel, int* pFlags)
	{
		LtDisExports.L_GetDitherFlags((void*)hDC, (void*)pBitmap, pBitsPixel, pFlags);
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x000035FC File Offset: 0x000029FC
	internal unsafe static int L_IntGetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__** phRgn, int* pfCopy)
	{
		return LtDisExports.L_IntGetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void**)phRgn, pfCopy);
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x00003614 File Offset: 0x00002A14
	internal unsafe static HMETAFILE__* L_ConvertToMetafile(_BITMAPHANDLE* pBitmap, int bEnhanced)
	{
		return LtDisExports.L_ConvertToMetafile((void*)pBitmap, bEnhanced);
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x00003628 File Offset: 0x00002A28
	internal unsafe static int L_ConvertFromMetafile(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromMetafile((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x00003640 File Offset: 0x00002A40
	internal unsafe static HMETAFILE__* L_ChangeToMetafile(_BITMAPHANDLE* pBitmap, int bEnhanced)
	{
		return LtDisExports.L_ChangeToMetafile((void*)pBitmap, bEnhanced);
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x00003654 File Offset: 0x00002A54
	internal unsafe static int L_ChangeFromMetafile(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromMetafile((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x0000366C File Offset: 0x00002A6C
	internal unsafe static int L_GetResizedRgnHandle(_BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pDst, HRGN__** phRgn, int* pfCopy)
	{
		return LtDisExports.L_GetResizedRgnHandle((void*)pBitmap, (void*)pSrc, (void*)pDst, (void**)phRgn, pfCopy);
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x00003684 File Offset: 0x00002A84
	internal unsafe static int L_SegmentsToRegion(_LEADRGN** ppleadRgn, tagPOINT* pSegments, tagL_SEGMENTTYPE* pSegmentType, uint nSegmentCounter, uint uFillMode)
	{
		return LtDisExports.L_SegmentsToRegion(ppleadRgn, pSegments, pSegmentType, nSegmentCounter, uFillMode);
	}

	// Token: 0x060001DA RID: 474 RVA: 0x0000369C File Offset: 0x00002A9C
	internal unsafe static int L_RegionToSegments(_LEADRGN* pleadRgn, tagPOINT** ppSegments, tagL_SEGMENTTYPE** ppSegmentType, uint* pSegmentCounter)
	{
		return LtDisExports.L_RegionToSegments(pleadRgn, ppSegments, ppSegmentType, pSegmentCounter);
	}

	// Token: 0x060001DB RID: 475 RVA: 0x000036B4 File Offset: 0x00002AB4
	internal unsafe static void L_FreeRegionSegments(tagPOINT** ppSegments, tagL_SEGMENTTYPE** ppSegmentType)
	{
		LtDisExports.L_FreeRegionSegments(ppSegments, ppSegmentType);
	}

	// Token: 0x060001DC RID: 476 RVA: 0x000036C8 File Offset: 0x00002AC8
	internal unsafe static int L_DIBToLead(_BITMAPHANDLE* pBitmap, uint uStructSize, void* hDIB)
	{
		return LtDisExports.L_DIBToLead((void*)pBitmap, uStructSize, hDIB);
	}

	// Token: 0x060001DD RID: 477 RVA: 0x000036E0 File Offset: 0x00002AE0
	internal unsafe static int L_CheckPaintCallbackData(_PAINTCALLBACKDATA* pSrcCallbackData, _PAINTCALLBACKDATA* pDstCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* prcDestClip)
	{
		return LtDisExports.L_CheckPaintCallbackData((void*)pSrcCallbackData, (void*)pDstCallbackData, (void*)pBitmap, (void*)prcDestClip);
	}

	// Token: 0x060001DE RID: 478 RVA: 0x000036F8 File Offset: 0x00002AF8
	internal unsafe static int L_AppendPlayback(HPLAYBACK__* hPlayback, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_AppendPlayback((void*)hPlayback, (void*)pBitmap);
	}

	// Token: 0x060001DF RID: 479 RVA: 0x0000370C File Offset: 0x00002B0C
	internal unsafe static int L_CancelPlaybackWait(HPLAYBACK__* hPlayback)
	{
		return LtDisExports.L_CancelPlaybackWait((void*)hPlayback);
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x00003720 File Offset: 0x00002B20
	internal unsafe static int L_ChangeFromDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, HBITMAP__* hBitmap, HPALETTE__* hPalette)
	{
		return LtDisExports.L_ChangeFromDDB((void*)hDC, (void*)pBitmap, uStructSize, (void*)hBitmap, (void*)hPalette);
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x00003738 File Offset: 0x00002B38
	internal unsafe static HBITMAP__* L_ChangeToDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToDDB((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x0000374C File Offset: 0x00002B4C
	internal unsafe static int L_ClearPlaybackUpdateRect(HPLAYBACK__* hPlayback)
	{
		return LtDisExports.L_ClearPlaybackUpdateRect((void*)hPlayback);
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x00003760 File Offset: 0x00002B60
	internal static int L_ClipboardReady()
	{
		return LtDisExports.L_ClipboardReady();
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x00003774 File Offset: 0x00002B74
	internal unsafe static int L_ConvertColorSpace(byte* pBufferSrc, byte* pBufferDst, int nWidth, int nFormatSrc, int nFormatDst)
	{
		return LtDisExports.L_ConvertColorSpace(pBufferSrc, pBufferDst, nWidth, nFormatSrc, nFormatDst);
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x0000378C File Offset: 0x00002B8C
	internal unsafe static int L_ConvertFromDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, HBITMAP__* hBitmap, HPALETTE__* hPalette)
	{
		return LtDisExports.L_ConvertFromDDB((void*)hDC, (void*)pBitmap, uStructSize, (void*)hBitmap, (void*)hPalette);
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x000037A4 File Offset: 0x00002BA4
	internal unsafe static HBITMAP__* L_ConvertToDDB(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToDDB((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x000037B8 File Offset: 0x00002BB8
	internal unsafe static int L_CopyFromClipboard(HWND__* hWnd, _BITMAPHANDLE* pBitmap, uint uStructSize)
	{
		return LtDisExports.L_CopyFromClipboard((void*)hWnd, (void*)pBitmap, uStructSize);
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x000037D0 File Offset: 0x00002BD0
	internal unsafe static int L_CopyToClipboard(HWND__* hWnd, _BITMAPHANDLE* pBitmap, uint uFlags)
	{
		return LtDisExports.L_CopyToClipboard((void*)hWnd, (void*)pBitmap, uFlags);
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x000037E8 File Offset: 0x00002BE8
	internal unsafe static HPALETTE__* L_CreatePaintPalette(HDC__* hDC, _BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_CreatePaintPalette((void*)hDC, (void*)pBitmap);
	}

	// Token: 0x060001EA RID: 490 RVA: 0x000037FC File Offset: 0x00002BFC
	internal unsafe static int L_CreatePlayback(HPLAYBACK__** phPlayback, _BITMAPHANDLE* pBitmap, HBITMAPLIST__* hList)
	{
		return LtDisExports.L_CreatePlayback((void**)phPlayback, (void*)pBitmap, (void*)hList);
	}

	// Token: 0x060001EB RID: 491 RVA: 0x00003814 File Offset: 0x00002C14
	internal unsafe static int L_DestroyPlayback(HPLAYBACK__* hPlayback, HBITMAPLIST__** phList)
	{
		return LtDisExports.L_DestroyPlayback((void*)hPlayback, (void**)phList);
	}

	// Token: 0x060001EC RID: 492 RVA: 0x00003828 File Offset: 0x00002C28
	internal static uint L_GetDisplayMode()
	{
		return LtDisExports.L_GetDisplayMode();
	}

	// Token: 0x060001ED RID: 493 RVA: 0x0000383C File Offset: 0x00002C3C
	internal unsafe static int L_GetPaintContrast(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintContrast((void*)pBitmap);
	}

	// Token: 0x060001EE RID: 494 RVA: 0x00003850 File Offset: 0x00002C50
	internal unsafe static uint L_GetPaintGamma(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintGamma((void*)pBitmap);
	}

	// Token: 0x060001EF RID: 495 RVA: 0x00003864 File Offset: 0x00002C64
	internal unsafe static int L_GetPaintIntensity(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_GetPaintIntensity((void*)pBitmap);
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x00003878 File Offset: 0x00002C78
	internal unsafe static int L_GetPlaybackDelay(HPLAYBACK__* hPlayback, uint* puDelay)
	{
		return LtDisExports.L_GetPlaybackDelay((void*)hPlayback, puDelay);
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x0000388C File Offset: 0x00002C8C
	internal unsafe static int L_GetPlaybackIndex(HPLAYBACK__* hPlayback, int* pnIndex)
	{
		return LtDisExports.L_GetPlaybackIndex((void*)hPlayback, pnIndex);
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x000038A0 File Offset: 0x00002CA0
	internal unsafe static int L_GetPlaybackState(HPLAYBACK__* hPlayback, uint* puState)
	{
		return LtDisExports.L_GetPlaybackState((void*)hPlayback, puState);
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x000038B4 File Offset: 0x00002CB4
	internal unsafe static int L_GetPlaybackUpdateRect(HPLAYBACK__* hPlayback, tagRECT* prcUpdate, int fClear)
	{
		return LtDisExports.L_GetPlaybackUpdateRect((void*)hPlayback, (void*)prcUpdate, fClear);
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x000038CC File Offset: 0x00002CCC
	internal unsafe static int L_PaintDC(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDC((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x000038E8 File Offset: 0x00002CE8
	internal unsafe static int L_PaintDCBuffer(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintDCBuffer((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x0000390C File Offset: 0x00002D0C
	internal unsafe static int L_PaintDCOverlayCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, int nIndex, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDCOverlayCallback((void*)pCallbackData, (void*)pBitmap, nIndex, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x0000392C File Offset: 0x00002D2C
	internal unsafe static int L_PaintDCBufferCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pSrcClip, tagRECT* pDest, tagRECT* pDestClip, uint uROP3, byte* pBuffer, int nBufferRow, int nNumRows)
	{
		return LtDisExports.L_PaintDCBufferCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pSrcClip, (void*)pDest, (void*)pDestClip, uROP3, pBuffer, nBufferRow, nNumRows);
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x00003950 File Offset: 0x00002D50
	internal unsafe static int L_PaintDCCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pSrcClip, tagRECT* pDest, tagRECT* pDestClip, uint uROP3)
	{
		return LtDisExports.L_PaintDCCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pSrcClip, (void*)pDest, (void*)pDestClip, uROP3);
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x0000396C File Offset: 0x00002D6C
	internal unsafe static int L_PaintRgnDCCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintRgnDCCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x060001FA RID: 506 RVA: 0x00003988 File Offset: 0x00002D88
	internal unsafe static int L_PaintRgnDCBufferCallback(_PAINTCALLBACKDATA* pCallbackData, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintRgnDCBufferCallback((void*)pCallbackData, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x060001FB RID: 507 RVA: 0x000039AC File Offset: 0x00002DAC
	internal unsafe static int L_ProcessPlayback(HPLAYBACK__* hPlayback, uint* puState)
	{
		return LtDisExports.L_ProcessPlayback((void*)hPlayback, puState);
	}

	// Token: 0x060001FC RID: 508 RVA: 0x000039C0 File Offset: 0x00002DC0
	internal unsafe static _HSVREF L_RGBtoHSV(uint crColor)
	{
		_HSVREF result;
		LtDisExports.L_RGBtoHSV(crColor, (void*)(&result));
		return result;
	}

	// Token: 0x060001FD RID: 509 RVA: 0x000039D8 File Offset: 0x00002DD8
	internal unsafe static uint L_HSVtoRGB(_HSVREF hsvColor)
	{
		return LtDisExports.L_HSVtoRGB((void*)(&hsvColor));
	}

	// Token: 0x060001FE RID: 510 RVA: 0x000039EC File Offset: 0x00002DEC
	internal static uint L_SetDisplayMode(uint uFlagPos, uint uFlagSet)
	{
		return LtDisExports.L_SetDisplayMode(uFlagPos, uFlagSet);
	}

	// Token: 0x060001FF RID: 511 RVA: 0x00003A00 File Offset: 0x00002E00
	internal unsafe static int L_SetPaintContrast(_BITMAPHANDLE* pBitmap, int nValue)
	{
		return LtDisExports.L_SetPaintContrast((void*)pBitmap, nValue);
	}

	// Token: 0x06000200 RID: 512 RVA: 0x00003A14 File Offset: 0x00002E14
	internal unsafe static int L_SetPaintGamma(_BITMAPHANDLE* pBitmap, uint uValue)
	{
		return LtDisExports.L_SetPaintGamma((void*)pBitmap, uValue);
	}

	// Token: 0x06000201 RID: 513 RVA: 0x00003A28 File Offset: 0x00002E28
	internal unsafe static int L_SetPaintIntensity(_BITMAPHANDLE* pBitmap, int nValue)
	{
		return LtDisExports.L_SetPaintIntensity((void*)pBitmap, nValue);
	}

	// Token: 0x06000202 RID: 514 RVA: 0x00003A3C File Offset: 0x00002E3C
	internal unsafe static int L_SetPlaybackIndex(HPLAYBACK__* hPlayback, int nIndex)
	{
		return LtDisExports.L_SetPlaybackIndex((void*)hPlayback, nIndex);
	}

	// Token: 0x06000203 RID: 515 RVA: 0x00003A50 File Offset: 0x00002E50
	internal unsafe static int L_UnderlayBitmap(_BITMAPHANDLE* pBitmapDst, _BITMAPHANDLE* pUnderlay, uint uFlags)
	{
		return LtDisExports.L_UnderlayBitmap((void*)pBitmapDst, (void*)pUnderlay, uFlags);
	}

	// Token: 0x06000204 RID: 516 RVA: 0x00003A68 File Offset: 0x00002E68
	internal unsafe static int L_ValidatePlaybackLines(HPLAYBACK__* hPlayback, int nRow, int nLines)
	{
		return LtDisExports.L_ValidatePlaybackLines((void*)hPlayback, nRow, nLines);
	}

	// Token: 0x06000205 RID: 517 RVA: 0x00003A80 File Offset: 0x00002E80
	internal unsafe static int L_WindowLevel(_BITMAPHANDLE* pBitmap, int nLowBit, int nHighBit, tagRGBQUAD* pLUT, uint ulLUTLength, uint uFlags)
	{
		return LtDisExports.L_WindowLevel((void*)pBitmap, nLowBit, nHighBit, (void*)pLUT, ulLUTLength, uFlags);
	}

	// Token: 0x06000206 RID: 518 RVA: 0x00003A9C File Offset: 0x00002E9C
	internal unsafe static int L_WindowLevelExt(_BITMAPHANDLE* pBitmap, int nLowBit, int nHighBit, tagL_RGBQUAD16* pLUT, uint ulLUTLength, uint uFlags)
	{
		return LtDisExports.L_WindowLevelExt((void*)pBitmap, nLowBit, nHighBit, (void*)pLUT, ulLUTLength, uFlags);
	}

	// Token: 0x06000207 RID: 519 RVA: 0x00003AB8 File Offset: 0x00002EB8
	internal unsafe static int L_WindowLevelFillLUT(tagRGBQUAD* pLUT, uint ulLUTLen, uint crStart, uint crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUT((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x06000208 RID: 520 RVA: 0x00003AE0 File Offset: 0x00002EE0
	internal unsafe static int L_WindowLevelFillLUT2(tagRGBQUAD* pLUT, uint ulLUTLen, uint crStart, uint crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUT2((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x06000209 RID: 521 RVA: 0x00003B08 File Offset: 0x00002F08
	internal unsafe static int L_WindowLevelFillLUTExt(tagL_RGBQUAD16* pLUT, uint ulLUTLen, tagL_RGBQUAD16 crStart, tagL_RGBQUAD16 crEnd, int nLow, int nHigh, uint uLowBit, uint uHighBit, int nMinValue, int nMaxValue, int nFactor, uint uFlags)
	{
		return LtDisExports.L_WindowLevelFillLUTExt((void*)pLUT, ulLUTLen, crStart, crEnd, nLow, nHigh, uLowBit, uHighBit, nMinValue, nMaxValue, nFactor, uFlags);
	}

	// Token: 0x0600020A RID: 522 RVA: 0x00003B30 File Offset: 0x00002F30
	internal unsafe static int L_GetBitmapClipSegments(_BITMAPHANDLE* pBitmap, int nRow, uint* pSegmentBuffer, uint* puSegmentCount)
	{
		return LtDisExports.L_GetBitmapClipSegments((void*)pBitmap, nRow, pSegmentBuffer, puSegmentCount);
	}

	// Token: 0x0600020B RID: 523 RVA: 0x00003B48 File Offset: 0x00002F48
	internal unsafe static int L_GetBitmapClipSegmentsMax(_BITMAPHANDLE* pBitmap, uint* puMaxSegments)
	{
		return LtDisExports.L_GetBitmapClipSegmentsMax((void*)pBitmap, puMaxSegments);
	}

	// Token: 0x0600020C RID: 524 RVA: 0x00003B5C File Offset: 0x00002F5C
	internal unsafe static HDC__* L_PrintBitmap(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nX, int nY, int nWidth, int nHeight, int fEndDoc)
	{
		return LtDisExports.L_PrintBitmap((void*)hDC, (void*)pBitmap, nX, nY, nWidth, nHeight, fEndDoc);
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00003B78 File Offset: 0x00002F78
	internal unsafe static HDC__* L_PrintBitmapFast(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nX, int nY, int nWidth, int nHeight, int fEndDoc)
	{
		return LtDisExports.L_PrintBitmapFast((void*)hDC, (void*)pBitmap, nX, nY, nWidth, nHeight, fEndDoc);
	}

	// Token: 0x0600020E RID: 526 RVA: 0x00003B94 File Offset: 0x00002F94
	internal unsafe static int L_ScreenCaptureBitmap(HDC__* hDC, _BITMAPHANDLE* pBitmap, uint uStructSize, tagRECT* pRect)
	{
		return LtDisExports.L_ScreenCaptureBitmap((void*)hDC, (void*)pBitmap, uStructSize, (void*)pRect);
	}

	// Token: 0x0600020F RID: 527 RVA: 0x00003BAC File Offset: 0x00002FAC
	internal unsafe static int L_BitmapHasRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_BitmapHasRgn((void*)pBitmap);
	}

	// Token: 0x06000210 RID: 528 RVA: 0x00003BC0 File Offset: 0x00002FC0
	internal unsafe static int L_CreateMaskFromBitmapRgn(_BITMAPHANDLE* pBitmap, _BITMAPHANDLE* pMask, uint uStructSize)
	{
		return LtDisExports.L_CreateMaskFromBitmapRgn((void*)pBitmap, (void*)pMask, uStructSize);
	}

	// Token: 0x06000211 RID: 529 RVA: 0x00003BD8 File Offset: 0x00002FD8
	internal unsafe static int L_CurveToBezier(_CURVE* pCurve, int* pOutPointCount, tagPOINT* OutPoint)
	{
		return LtDisExports.L_CurveToBezier((void*)pCurve, pOutPointCount, (void*)OutPoint);
	}

	// Token: 0x06000212 RID: 530 RVA: 0x00003BF0 File Offset: 0x00002FF0
	internal unsafe static int L_FrameBitmapRgn(HDC__* hDC, _BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, uint uType)
	{
		return LtDisExports.L_FrameBitmapRgn((void*)hDC, (void*)pBitmap, (void*)pXForm, uType);
	}

	// Token: 0x06000213 RID: 531 RVA: 0x00003C08 File Offset: 0x00003008
	internal unsafe static int L_ColorBitmapRgn(HDC__* hDC, _BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, uint crRgnColor)
	{
		return LtDisExports.L_ColorBitmapRgn((void*)hDC, (void*)pBitmap, (void*)pXForm, crRgnColor);
	}

	// Token: 0x06000214 RID: 532 RVA: 0x00003C20 File Offset: 0x00003020
	internal unsafe static int L_FreeBitmapRgn(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_FreeBitmapRgn((void*)pBitmap);
	}

	// Token: 0x06000215 RID: 533 RVA: 0x00003C34 File Offset: 0x00003034
	internal unsafe static int L_GetBitmapRgnArea(_BITMAPHANDLE* pBitmap, ulong* puArea)
	{
		return LtDisExports.L_GetBitmapRgnArea((void*)pBitmap, puArea);
	}

	// Token: 0x06000216 RID: 534 RVA: 0x00003C48 File Offset: 0x00003048
	internal unsafe static int L_GetBitmapRgnBounds(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect)
	{
		return LtDisExports.L_GetBitmapRgnBounds((void*)pBitmap, (void*)pXForm, (void*)pRect);
	}

	// Token: 0x06000217 RID: 535 RVA: 0x00003C60 File Offset: 0x00003060
	internal unsafe static int L_GetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__** phRgn)
	{
		return LtDisExports.L_GetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void**)phRgn);
	}

	// Token: 0x06000218 RID: 536 RVA: 0x00003C78 File Offset: 0x00003078
	internal unsafe static int L_IsPtInBitmapRgn(_BITMAPHANDLE* pBitmap, int nRow, int nCol)
	{
		return LtDisExports.L_IsPtInBitmapRgn((void*)pBitmap, nRow, nCol);
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00003C90 File Offset: 0x00003090
	internal unsafe static int L_OffsetBitmapRgn(_BITMAPHANDLE* pBitmap, int nRowOffset, int nColOffset)
	{
		return LtDisExports.L_OffsetBitmapRgn((void*)pBitmap, nRowOffset, nColOffset);
	}

	// Token: 0x0600021A RID: 538 RVA: 0x00003CA8 File Offset: 0x000030A8
	internal unsafe static int L_PaintRgnDC(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintRgnDC((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x0600021B RID: 539 RVA: 0x00003CC4 File Offset: 0x000030C4
	internal unsafe static int L_PaintRgnDCBuffer(HDC__* hDC, _BITMAPHANDLE* pBitmap, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, byte* pBuffer, int nRow, int nCount)
	{
		return LtDisExports.L_PaintRgnDCBuffer((void*)hDC, (void*)pBitmap, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, pBuffer, nRow, nCount);
	}

	// Token: 0x0600021C RID: 540 RVA: 0x00003CE8 File Offset: 0x000030E8
	internal unsafe static int L_SetBitmapRgnColor(_BITMAPHANDLE* pBitmap, uint crColor, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColor((void*)pBitmap, crColor, uCombineMode);
	}

	// Token: 0x0600021D RID: 541 RVA: 0x00003D00 File Offset: 0x00003100
	internal unsafe static int L_SetBitmapRgnColorHSVRange(_BITMAPHANDLE* pBitmap, _HSVREF hsvLower, _HSVREF hsvUpper, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColorHSVRange((void*)pBitmap, (void*)(&hsvLower), (void*)(&hsvUpper), uCombineMode);
	}

	// Token: 0x0600021E RID: 542 RVA: 0x00003D18 File Offset: 0x00003118
	internal unsafe static int L_SetBitmapRgnColorRGBRange(_BITMAPHANDLE* pBitmap, uint crLower, uint crUpper, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnColorRGBRange((void*)pBitmap, crLower, crUpper, uCombineMode);
	}

	// Token: 0x0600021F RID: 543 RVA: 0x00003D30 File Offset: 0x00003130
	internal unsafe static int L_SetBitmapRgnMagicWand(_BITMAPHANDLE* pBitmap, int x, int y, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnMagicWand((void*)pBitmap, x, y, crLowerTolerance, crUpperTolerance, uCombineMode);
	}

	// Token: 0x06000220 RID: 544 RVA: 0x00003D4C File Offset: 0x0000314C
	internal unsafe static int L_SetBitmapRgnEllipse(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnEllipse((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00003D64 File Offset: 0x00003164
	internal unsafe static int L_SetBitmapRgnFromMask(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _BITMAPHANDLE* pMask, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnFromMask((void*)pBitmap, (void*)pXForm, (void*)pMask, uCombineMode);
	}

	// Token: 0x06000222 RID: 546 RVA: 0x00003D7C File Offset: 0x0000317C
	internal unsafe static int L_SetBitmapRgnHandle(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, HRGN__* hRgn, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnHandle((void*)pBitmap, (void*)pXForm, (void*)hRgn, uCombineMode);
	}

	// Token: 0x06000223 RID: 547 RVA: 0x00003D94 File Offset: 0x00003194
	internal unsafe static int L_SetBitmapRgnPolygon(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagPOINT* pPoints, uint uPoints, uint uFillMode, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnPolygon((void*)pBitmap, (void*)pXForm, (void*)pPoints, uPoints, uFillMode, uCombineMode);
	}

	// Token: 0x06000224 RID: 548 RVA: 0x00003DB0 File Offset: 0x000031B0
	internal unsafe static int L_SetBitmapRgnRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnRect((void*)pBitmap, (void*)pXForm, (void*)pRect, uCombineMode);
	}

	// Token: 0x06000225 RID: 549 RVA: 0x00003DC8 File Offset: 0x000031C8
	internal unsafe static int L_SetBitmapRgnRoundRect(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect, int nWidthEllipse, int nHeightEllipse, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnRoundRect((void*)pBitmap, (void*)pXForm, (void*)pRect, nWidthEllipse, nHeightEllipse, uCombineMode);
	}

	// Token: 0x06000226 RID: 550 RVA: 0x00003DE4 File Offset: 0x000031E4
	internal unsafe static int L_SetBitmapRgnCurve(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, _CURVE* pCurve, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnCurve((void*)pBitmap, (void*)pXForm, (void*)pCurve, uCombineMode);
	}

	// Token: 0x06000227 RID: 551 RVA: 0x00003DFC File Offset: 0x000031FC
	internal unsafe static int L_GetBitmapRgnData(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, int nDataSize, void* pData)
	{
		return LtDisExports.L_GetBitmapRgnData((void*)pBitmap, (void*)pXForm, nDataSize, pData);
	}

	// Token: 0x06000228 RID: 552 RVA: 0x00003E14 File Offset: 0x00003214
	internal unsafe static int L_SetBitmapRgnData(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, int nDataSize, void* pData, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnData((void*)pBitmap, (void*)pXForm, nDataSize, pData, uCombineMode);
	}

	// Token: 0x06000229 RID: 553 RVA: 0x00003E2C File Offset: 0x0000322C
	internal unsafe static int L_SetBitmapRgnClip(_BITMAPHANDLE* pBitmap, int bClip)
	{
		return LtDisExports.L_SetBitmapRgnClip((void*)pBitmap, bClip);
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00003E40 File Offset: 0x00003240
	internal unsafe static int L_GetBitmapRgnClip(_BITMAPHANDLE* pBitmap, int* pbClip)
	{
		return LtDisExports.L_GetBitmapRgnClip((void*)pBitmap, pbClip);
	}

	// Token: 0x0600022B RID: 555 RVA: 0x00003E54 File Offset: 0x00003254
	internal unsafe static int L_GetBitmapRgnBoundsClip(_BITMAPHANDLE* pBitmap, _RGNXFORM* pXForm, tagRECT* pRect)
	{
		return LtDisExports.L_GetBitmapRgnBoundsClip((void*)pBitmap, (void*)pXForm, (void*)pRect);
	}

	// Token: 0x0600022C RID: 556 RVA: 0x00003E6C File Offset: 0x0000326C
	internal unsafe static int L_ConvertFromWMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromWMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x0600022D RID: 557 RVA: 0x00003E84 File Offset: 0x00003284
	internal unsafe static int L_ConvertFromWMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ConvertFromWMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x0600022E RID: 558 RVA: 0x00003EA0 File Offset: 0x000032A0
	internal unsafe static int L_ChangeFromWMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromWMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x0600022F RID: 559 RVA: 0x00003EB8 File Offset: 0x000032B8
	internal unsafe static int L_ChangeFromWMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ChangeFromWMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000230 RID: 560 RVA: 0x00003ED4 File Offset: 0x000032D4
	internal unsafe static HMETAFILE__* L_ConvertToWMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToWMF((void*)pBitmap);
	}

	// Token: 0x06000231 RID: 561 RVA: 0x00003EE8 File Offset: 0x000032E8
	internal unsafe static HMETAFILE__* L_ChangeToWMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToWMF((void*)pBitmap);
	}

	// Token: 0x06000232 RID: 562 RVA: 0x00003EFC File Offset: 0x000032FC
	internal unsafe static int L_ConvertFromEMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ConvertFromEMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x06000233 RID: 563 RVA: 0x00003F14 File Offset: 0x00003314
	internal unsafe static int L_ConvertFromEMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ConvertFromEMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000234 RID: 564 RVA: 0x00003F30 File Offset: 0x00003330
	internal unsafe static int L_ChangeFromEMF(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight)
	{
		return LtDisExports.L_ChangeFromEMF((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight);
	}

	// Token: 0x06000235 RID: 565 RVA: 0x00003F48 File Offset: 0x00003348
	internal unsafe static int L_ChangeFromEMF2(_BITMAPHANDLE* pBitmap, uint uStructSize, HENHMETAFILE__* hWmf, uint uWidth, uint uHeight, uint clrBackground)
	{
		return LtDisExports.L_ChangeFromEMF2((void*)pBitmap, uStructSize, (void*)hWmf, uWidth, uHeight, clrBackground);
	}

	// Token: 0x06000236 RID: 566 RVA: 0x00003F64 File Offset: 0x00003364
	internal unsafe static HENHMETAFILE__* L_ConvertToEMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ConvertToEMF((void*)pBitmap);
	}

	// Token: 0x06000237 RID: 567 RVA: 0x00003F78 File Offset: 0x00003378
	internal unsafe static HENHMETAFILE__* L_ChangeToEMF(_BITMAPHANDLE* pBitmap)
	{
		return LtDisExports.L_ChangeToEMF((void*)pBitmap);
	}

	// Token: 0x06000238 RID: 568 RVA: 0x00003F8C File Offset: 0x0000338C
	internal unsafe static int L_PaintDCOverlay(HDC__* hDC, _BITMAPHANDLE* pBitmap, int nIndex, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3)
	{
		return LtDisExports.L_PaintDCOverlay((void*)hDC, (void*)pBitmap, nIndex, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3);
	}

	// Token: 0x06000239 RID: 569 RVA: 0x00003FAC File Offset: 0x000033AC
	internal unsafe static int L_SetBitmapRgnBorder(_BITMAPHANDLE* pBitmap, int x, int y, uint crBorderColor, uint crLowerTolerance, uint crUpperTolerance, uint uCombineMode)
	{
		return LtDisExports.L_SetBitmapRgnBorder((void*)pBitmap, x, y, crBorderColor, crLowerTolerance, crUpperTolerance, uCombineMode);
	}

	// Token: 0x0600023A RID: 570 RVA: 0x00003FC8 File Offset: 0x000033C8
	internal unsafe static int L_CalculatePaintModeRectangle(uint uSrcWidth, uint uSrcHeight, tagRECT* prcDestRect, uint uSizeMode, uint uHorzAlignMode, uint uVertAlignMode)
	{
		return LtDisExports.L_CalculatePaintModeRectangle(uSrcWidth, uSrcHeight, (void*)prcDestRect, uSizeMode, uHorzAlignMode, uVertAlignMode);
	}

	// Token: 0x0600023B RID: 571 RVA: 0x00003FE4 File Offset: 0x000033E4
	internal unsafe static int L_PaintDCCMYKArray(HDC__* hDC, _BITMAPHANDLE** ppBitmapArray, uint uBitmapArrayCount, tagRECT* pSrc, tagRECT* pClipSrc, tagRECT* pDst, tagRECT* pClipDst, uint uROP3, void* hClrHandle)
	{
		return LtDisExports.L_PaintDCCMYKArray((void*)hDC, (void**)ppBitmapArray, uBitmapArrayCount, (void*)pSrc, (void*)pClipSrc, (void*)pDst, (void*)pClipDst, uROP3, hClrHandle);
	}

	// Token: 0x0600023C RID: 572 RVA: 0x00004004 File Offset: 0x00003404
	internal unsafe static int L_DoubleBufferEnable(void* hDoubleBufferHandle, int bEnable)
	{
		return LtDisExports.L_DoubleBufferEnable(hDoubleBufferHandle, bEnable);
	}

	// Token: 0x0600023D RID: 573 RVA: 0x00004018 File Offset: 0x00003418
	internal unsafe static int L_DoubleBufferCreateHandle(void** phDoubleBufferHandle)
	{
		return LtDisExports.L_DoubleBufferCreateHandle(phDoubleBufferHandle);
	}

	// Token: 0x0600023E RID: 574 RVA: 0x0000402C File Offset: 0x0000342C
	internal unsafe static int L_DoubleBufferDestroyHandle(void* hDoubleBufferHandle)
	{
		return LtDisExports.L_DoubleBufferDestroyHandle(hDoubleBufferHandle);
	}

	// Token: 0x0600023F RID: 575 RVA: 0x00004040 File Offset: 0x00003440
	internal unsafe static HDC__* L_DoubleBufferBegin(void* hDoubleBufferHandle, HDC__* hDC, int cx, int cy)
	{
		return LtDisExports.L_DoubleBufferBegin(hDoubleBufferHandle, (void*)hDC, cx, cy);
	}

	// Token: 0x06000240 RID: 576 RVA: 0x00004058 File Offset: 0x00003458
	internal unsafe static int L_DoubleBufferEnd(void* hDoubleBufferHandle, HDC__* hDC)
	{
		return LtDisExports.L_DoubleBufferEnd(hDoubleBufferHandle, (void*)hDC);
	}

	// Token: 0x06000241 RID: 577 RVA: 0x0000406C File Offset: 0x0000346C
	internal unsafe static int L_StartMagGlass(HWND__* hWnd, _BITMAPHANDLE* pBitmap, tagRECT* prcDst, _MAGGLASSOPTIONS* pMagGlassOptions, method pfnCallback, void* pUserData)
	{
		return LtDisExports.L_StartMagGlass((void*)hWnd, (void*)pBitmap, (void*)prcDst, (void*)pMagGlassOptions, pfnCallback, pUserData);
	}

	// Token: 0x06000242 RID: 578 RVA: 0x00004088 File Offset: 0x00003488
	internal unsafe static int L_StopMagGlass(HWND__* hWnd)
	{
		return LtDisExports.L_StopMagGlass((void*)hWnd);
	}

	// Token: 0x06000243 RID: 579 RVA: 0x0000409C File Offset: 0x0000349C
	internal unsafe static int L_UpdateMagGlassRect(HWND__* hWnd, tagRECT* prcDst)
	{
		return LtDisExports.L_UpdateMagGlassRect((void*)hWnd, (void*)prcDst);
	}

	// Token: 0x06000244 RID: 580 RVA: 0x000040B0 File Offset: 0x000034B0
	internal unsafe static int L_UpdateMagGlassPaintFlags(HWND__* hWnd, uint uPaintFlags)
	{
		return LtDisExports.L_UpdateMagGlassPaintFlags((void*)hWnd, uPaintFlags);
	}

	// Token: 0x06000245 RID: 581 RVA: 0x000040C4 File Offset: 0x000034C4
	internal unsafe static int L_UpdateMagGlass(HWND__* hWnd, uint* pColor, byte* pMaskPlane, int nMaskPlaneStart, int nMaskPlaneEnd, int bUpdateBitmap)
	{
		return LtDisExports.L_UpdateMagGlass((void*)hWnd, pColor, pMaskPlane, nMaskPlaneStart, nMaskPlaneEnd, bUpdateBitmap);
	}

	// Token: 0x06000246 RID: 582 RVA: 0x000040E0 File Offset: 0x000034E0
	internal unsafe static int L_UpdateMagGlassBitmap(HWND__* hWnd, _BITMAPHANDLE* pBitmap, int bUpdateBitmap)
	{
		return LtDisExports.L_UpdateMagGlassBitmap((void*)hWnd, (void*)pBitmap, bUpdateBitmap);
	}

	// Token: 0x06000247 RID: 583 RVA: 0x000040F8 File Offset: 0x000034F8
	internal unsafe static int L_WindowHasMagGlass(HWND__* hWnd)
	{
		return LtDisExports.L_WindowHasMagGlass((void*)hWnd);
	}

	// Token: 0x06000248 RID: 584 RVA: 0x0000410C File Offset: 0x0000350C
	internal unsafe static int L_SetMagGlassOwnerDrawCallback(HWND__* hWnd, method pfnCallback, void* pUserData)
	{
		return LtDisExports.L_SetMagGlassOwnerDrawCallback((void*)hWnd, pfnCallback, pUserData);
	}

	// Token: 0x06000249 RID: 585 RVA: 0x00004124 File Offset: 0x00003524
	internal unsafe static int L_SetMagGlassPaintOptions(HWND__* hWnd, _MAGGLASSPAINTOPTIONS* pMagGlassPaintOptions)
	{
		return LtDisExports.L_SetMagGlassPaintOptions((void*)hWnd, (void*)pMagGlassPaintOptions);
	}

	// Token: 0x0600024A RID: 586 RVA: 0x00004138 File Offset: 0x00003538
	internal unsafe static int L_ShowMagGlass(HWND__* hWnd, int bShowMagGlass)
	{
		return LtDisExports.L_ShowMagGlass((void*)hWnd, bShowMagGlass);
	}

	// Token: 0x0600024B RID: 587 RVA: 0x0000414C File Offset: 0x0000354C
	internal unsafe static int L_SetMagGlassPos(HWND__* hWnd, int xPos, int yPos)
	{
		return LtDisExports.L_SetMagGlassPos((void*)hWnd, xPos, yPos);
	}

	// Token: 0x0600024C RID: 588 RVA: 0x00004164 File Offset: 0x00003564
	internal unsafe static int L_UpdateMagGlassShape(HWND__* hWnd, uint uMagGlassShape, HRGN__* hMagGlassRgn)
	{
		return LtDisExports.L_UpdateMagGlassShape((void*)hWnd, uMagGlassShape, (void*)hMagGlassRgn);
	}

	// Token: 0x0600024D RID: 589 RVA: 0x0000417C File Offset: 0x0000357C
	internal unsafe static int L_CreateGdiPlusPaintCallbacks(_GDIPLUSPAINTCALLBACKOPTIONS* pOptions, _BITMAPHANDLE* pBitmap, _PAINTCALLBACKDATA* pPaintCallbacks)
	{
		return LtDisExports.L_CreateGdiPlusPaintCallbacks(pOptions, pBitmap, pPaintCallbacks);
	}

	// Token: 0x0600024E RID: 590 RVA: 0x00004194 File Offset: 0x00003594
	internal unsafe static int L_FreeGdiPlusPaintCallbacks(_PAINTCALLBACKDATA* pPaintCallbacks)
	{
		return LtDisExports.L_FreeGdiPlusPaintCallbacks(pPaintCallbacks);
	}

	// Token: 0x0600024F RID: 591 RVA: 0x00001188 File Offset: 0x00000588
	internal unsafe static byte* L_ChrMemory<unsigned\u0020char>(byte* dest, int c, ulong count)
	{
		return LtSystemExports.L_MemoryChr((void*)dest, c, count);
	}

	// Token: 0x06000250 RID: 592 RVA: 0x00005C34 File Offset: 0x00005034
	internal unsafe static void L_CopyMemory<unsigned\u0020char,unsigned\u0020char>(byte* dest, byte* src, ulong count)
	{
		LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
	}

	// Token: 0x06000251 RID: 593 RVA: 0x00005C4C File Offset: 0x0000504C
	internal static int abs(int _X)
	{
		return Math.Abs(_X);
	}

	// Token: 0x06000252 RID: 594 RVA: 0x00001170 File Offset: 0x00000570
	internal unsafe static void L_SetMemory<unsigned\u0020char>(byte* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet((void*)dest, c, count);
	}

	// Token: 0x06000253 RID: 595 RVA: 0x00001170 File Offset: 0x00000570
	internal unsafe static void L_SetMemory<void>(void* dest, int c, ulong count)
	{
		LtSystemExports.L_MemorySet(dest, c, count);
	}

	// Token: 0x06000254 RID: 596 RVA: 0x0000ED04 File Offset: 0x0000E104
	internal unsafe static float frexpf(float _X, int* _Y)
	{
		return <Module>.frexp((double)_X, _Y);
	}

	// Token: 0x06000255 RID: 597 RVA: 0x0000ED04 File Offset: 0x0000E104
	internal unsafe static float frexp(float _X, int* _Y)
	{
		return <Module>.frexp((double)_X, _Y);
	}

	// Token: 0x06000256 RID: 598 RVA: 0x0000ED1C File Offset: 0x0000E11C
	internal static float ceil(float _X)
	{
		return <Module>.ceilf(_X);
	}

	// Token: 0x06000257 RID: 599 RVA: 0x0000ED30 File Offset: 0x0000E130
	internal static float fabsf(float _X)
	{
		return (float)Math.Abs((double)_X);
	}

	// Token: 0x06000258 RID: 600 RVA: 0x0000ED30 File Offset: 0x0000E130
	internal static float fabs(float _X)
	{
		return (float)Math.Abs((double)_X);
	}

	// Token: 0x06000259 RID: 601 RVA: 0x0000F570 File Offset: 0x0000E970
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern void* _getFiberPtrId();

	// Token: 0x0600025A RID: 602 RVA: 0x0000F3D0 File Offset: 0x0000E7D0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _amsg_exit(int);

	// Token: 0x0600025B RID: 603 RVA: 0x0000F3E4 File Offset: 0x0000E7E4
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public static extern void __security_init_cookie();

	// Token: 0x0600025C RID: 604 RVA: 0x00010400 File Offset: 0x0000F800
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void Sleep(uint);

	// Token: 0x0600025D RID: 605 RVA: 0x0001046C File Offset: 0x0000F86C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowModuleLoadException(string, Exception);

	// Token: 0x0600025E RID: 606 RVA: 0x0001045A File Offset: 0x0000F85A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowModuleLoadException(string);

	// Token: 0x0600025F RID: 607 RVA: 0x00010466 File Offset: 0x0000F866
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.DoDllLanguageSupportValidation();

	// Token: 0x06000260 RID: 608 RVA: 0x00010454 File Offset: 0x0000F854
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.ThrowNestedModuleLoadException(Exception, Exception);

	// Token: 0x06000261 RID: 609 RVA: 0x00010460 File Offset: 0x0000F860
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void <CrtImplementationDetails>.RegisterModuleUninitializer(EventHandler);

	// Token: 0x06000262 RID: 610 RVA: 0x0001044E File Offset: 0x0000F84E
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void <CrtImplementationDetails>.DoCallBackInDefaultDomain(method, void*);

	// Token: 0x06000263 RID: 611 RVA: 0x00010442 File Offset: 0x0000F842
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern void _cexit();

	// Token: 0x06000264 RID: 612 RVA: 0x0000F2DC File Offset: 0x0000E6DC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _encode_pointer(void*);

	// Token: 0x06000265 RID: 613 RVA: 0x0000F3CA File Offset: 0x0000E7CA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _decode_pointer(void*);

	// Token: 0x06000266 RID: 614 RVA: 0x0000F3C4 File Offset: 0x0000E7C4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern void* _encoded_null();

	// Token: 0x06000267 RID: 615 RVA: 0x00010448 File Offset: 0x0000F848
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int __FrameUnwindFilter(_EXCEPTION_POINTERS*);

	// Token: 0x06000268 RID: 616 RVA: 0x00004230 File Offset: 0x00003630
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltSaveBuffer(byte*, tagBITMAPINFOHEADER*, byte*, ulong*, int, uint, uint, byte*, int);

	// Token: 0x06000269 RID: 617 RVA: 0x00004320 File Offset: 0x00003720
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltSave(_SAVEDISPATCH*);

	// Token: 0x0600026A RID: 618 RVA: 0x00004E10 File Offset: 0x00004210
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltInfo(_INFODISPATCH*);

	// Token: 0x0600026B RID: 619 RVA: 0x00005240 File Offset: 0x00004640
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltLoadBuffer(byte*, ulong, byte*, int, int, int, uint, void*, uint);

	// Token: 0x0600026C RID: 620 RVA: 0x00005480 File Offset: 0x00004880
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltLoad(_LOADDISPATCH*);

	// Token: 0x0600026D RID: 621 RVA: 0x000059B0 File Offset: 0x00004DB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltGetDimension(_GETDIMENSIONDISPATCH*);

	// Token: 0x0600026E RID: 622 RVA: 0x000059D0 File Offset: 0x00004DD0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	public unsafe static extern int fltEnumDimensions(_ENUMDIMENSIONSDISPATCH*);

	// Token: 0x0600026F RID: 623 RVA: 0x0001042A File Offset: 0x0000F82A
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern int wcscpy_s(char*, ulong, char*);

	// Token: 0x06000270 RID: 624 RVA: 0x00010424 File Offset: 0x0000F824
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern int labs(int);

	// Token: 0x06000271 RID: 625 RVA: 0x0001043C File Offset: 0x0000F83C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public unsafe static extern double frexp(double, int*);

	// Token: 0x06000272 RID: 626 RVA: 0x00010436 File Offset: 0x0000F836
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern float ceilf(float);

	// Token: 0x06000273 RID: 627 RVA: 0x00010430 File Offset: 0x0000F830
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	public static extern double fabs(double);

	// Token: 0x04000001 RID: 1 RVA: 0x00014208 File Offset: 0x00012408
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_z;

	// Token: 0x04000002 RID: 2 RVA: 0x00014210 File Offset: 0x00012410
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_a;

	// Token: 0x04000003 RID: 3
	[FixedAddressValueType]
	internal static Progress.State ?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000004 RID: 4 RVA: 0x000141D0 File Offset: 0x000123D0
	internal static method ?InitializedVtables$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000005 RID: 5
	[FixedAddressValueType]
	internal static bool ?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA;

	// Token: 0x04000006 RID: 6 RVA: 0x000141C8 File Offset: 0x000123C8
	internal static method ?IsDefaultDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000007 RID: 7 RVA: 0x000141B0 File Offset: 0x000123B0
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_a;

	// Token: 0x04000008 RID: 8
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000009 RID: 9 RVA: 0x000141E8 File Offset: 0x000123E8
	internal static method ?InitializedPerAppDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x0400000A RID: 10 RVA: 0x000141F0 File Offset: 0x000123F0
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_z;

	// Token: 0x0400000B RID: 11
	[FixedAddressValueType]
	internal static Progress.State ?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x0400000C RID: 12 RVA: 0x000141D8 File Offset: 0x000123D8
	internal static method ?InitializedNative$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x0400000D RID: 13 RVA: 0x00014218 File Offset: 0x00012418
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_z;

	// Token: 0x0400000E RID: 14
	[FixedAddressValueType]
	internal static int ?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x0400000F RID: 15 RVA: 0x000141C0 File Offset: 0x000123C0
	internal static method ?Uninitialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000010 RID: 16
	[FixedAddressValueType]
	internal static int ?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	// Token: 0x04000011 RID: 17 RVA: 0x000141B8 File Offset: 0x000123B8
	internal static method ?Initialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000012 RID: 18 RVA: 0x00044403 File Offset: 0x00042203
	internal static bool ?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000013 RID: 19
	[FixedAddressValueType]
	internal static Progress.State ?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4State@Progress@2@A;

	// Token: 0x04000014 RID: 20 RVA: 0x00044400 File Offset: 0x00042200
	internal static bool ?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000015 RID: 21 RVA: 0x00044401 File Offset: 0x00042201
	internal static bool ?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x04000016 RID: 22 RVA: 0x000443FC File Offset: 0x000421FC
	internal static int ?Count@AllDomains@<CrtImplementationDetails>@@2HA;

	// Token: 0x04000017 RID: 23 RVA: 0x0001422C File Offset: 0x0001242C
	internal static uint ?ProcessAttach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x04000018 RID: 24 RVA: 0x00014230 File Offset: 0x00012430
	internal static uint ?ThreadAttach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x04000019 RID: 25 RVA: 0x0003F01C File Offset: 0x0003CE1C
	internal static TriBool.State ?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x0400001A RID: 26 RVA: 0x00014228 File Offset: 0x00012428
	internal static uint ?ProcessDetach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001B RID: 27 RVA: 0x00014234 File Offset: 0x00012434
	internal static uint ?ThreadDetach@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001C RID: 28 RVA: 0x00014238 File Offset: 0x00012438
	internal static uint ?ProcessVerifier@NativeDll@<CrtImplementationDetails>@@0IB;

	// Token: 0x0400001D RID: 29 RVA: 0x0003F018 File Offset: 0x0003CE18
	internal static TriBool.State ?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4State@TriBool@2@A;

	// Token: 0x0400001E RID: 30 RVA: 0x00044402 File Offset: 0x00042202
	internal static bool ?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA;

	// Token: 0x0400001F RID: 31 RVA: 0x000141F8 File Offset: 0x000123F8
	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_a;

	// Token: 0x04000020 RID: 32 RVA: 0x000141E0 File Offset: 0x000123E0
	internal static method ?InitializedPerProcess$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA;

	// Token: 0x04000021 RID: 33 RVA: 0x0003F028 File Offset: 0x0003CE28
	public static method __m2mep@?IsInDllMain@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000022 RID: 34 RVA: 0x0003F038 File Offset: 0x0003CE38
	public static method __m2mep@?IsInProcessAttach@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000023 RID: 35 RVA: 0x0003F048 File Offset: 0x0003CE48
	public static method __m2mep@?IsInProcessDetach@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000024 RID: 36 RVA: 0x0003F058 File Offset: 0x0003CE58
	public static method __m2mep@?IsInVcclrit@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000025 RID: 37 RVA: 0x0003F068 File Offset: 0x0003CE68
	public static method __m2mep@?IsSafeForManagedCode@NativeDll@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000026 RID: 38 RVA: 0x0003F078 File Offset: 0x0003CE78
	public static method __m2mep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000027 RID: 39 RVA: 0x0003F088 File Offset: 0x0003CE88
	public static method __m2mep@?HasPerProcess@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000028 RID: 40 RVA: 0x0003F098 File Offset: 0x0003CE98
	public static method __m2mep@?HasNative@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000029 RID: 41 RVA: 0x0003F0A8 File Offset: 0x0003CEA8
	public static method __m2mep@?NeedsInitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x0400002A RID: 42 RVA: 0x0003F0B8 File Offset: 0x0003CEB8
	public static method __m2mep@?NeedsUninitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x0400002B RID: 43 RVA: 0x0003F0C8 File Offset: 0x0003CEC8
	public static method __m2mep@?Initialize@DefaultDomain@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x0400002C RID: 44 RVA: 0x0003F168 File Offset: 0x0003CF68
	public static method __m2mep@?InitializeVtables@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002D RID: 45 RVA: 0x0003F178 File Offset: 0x0003CF78
	public static method __m2mep@?InitializeDefaultAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002E RID: 46 RVA: 0x0003F188 File Offset: 0x0003CF88
	public static method __m2mep@?InitializeNative@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x0400002F RID: 47 RVA: 0x0003F198 File Offset: 0x0003CF98
	public static method __m2mep@?InitializePerProcess@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000030 RID: 48 RVA: 0x0003F1A8 File Offset: 0x0003CFA8
	public static method __m2mep@?InitializePerAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000031 RID: 49 RVA: 0x0003F1B8 File Offset: 0x0003CFB8
	public static method __m2mep@?InitializeUninitializer@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000032 RID: 50 RVA: 0x0003F1C8 File Offset: 0x0003CFC8
	public static method __m2mep@?_Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ;

	// Token: 0x04000033 RID: 51 RVA: 0x0003F0D8 File Offset: 0x0003CED8
	public static method __m2mep@?UninitializeAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000034 RID: 52 RVA: 0x0003F0E8 File Offset: 0x0003CEE8
	public static method __m2mep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000035 RID: 53 RVA: 0x0003F0F8 File Offset: 0x0003CEF8
	public static method __m2mep@?UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x04000036 RID: 54 RVA: 0x0003F108 File Offset: 0x0003CF08
	public static method __m2mep@?DomainUnload@LanguageSupport@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@PE$AAVEventArgs@4@@Z;

	// Token: 0x04000037 RID: 55 RVA: 0x0003F118 File Offset: 0x0003CF18
	public static method __m2mep@?Cleanup@LanguageSupport@<CrtImplementationDetails>@@$$FAEAMXPE$AAVException@System@@@Z;

	// Token: 0x04000038 RID: 56 RVA: 0x0003F1D8 File Offset: 0x0003CFD8
	public static method __m2mep@?Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FQEAAXXZ;

	// Token: 0x04000039 RID: 57 RVA: 0x0003F208 File Offset: 0x0003D008
	public static method cctor@@$$FYMXXZ;

	// Token: 0x0400003A RID: 58 RVA: 0x0003F1E8 File Offset: 0x0003CFE8
	public static method __m2mep@??0LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ;

	// Token: 0x0400003B RID: 59 RVA: 0x0003F1F8 File Offset: 0x0003CFF8
	public static method __m2mep@??1LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ;

	// Token: 0x0400003C RID: 60 RVA: 0x0003F128 File Offset: 0x0003CF28
	public static method __m2mep@??0?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ;

	// Token: 0x0400003D RID: 61 RVA: 0x0003F138 File Offset: 0x0003CF38
	public static method __m2mep@??1?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ;

	// Token: 0x0400003E RID: 62 RVA: 0x0003F148 File Offset: 0x0003CF48
	public static method __m2mep@??4?$gcroot@PE$AAVString@System@@@@$$FQEAMAEAU0@PE$AAVString@System@@@Z;

	// Token: 0x0400003F RID: 63 RVA: 0x0003F158 File Offset: 0x0003CF58
	public static method __m2mep@??B?$gcroot@PE$AAVString@System@@@@$$FQEBMPE$AAVString@System@@XZ;

	// Token: 0x04000040 RID: 64 RVA: 0x00014240 File Offset: 0x00012440
	public unsafe static int** __unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000041 RID: 65 RVA: 0x00014248 File Offset: 0x00012448
	public unsafe static int** __unep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z;

	// Token: 0x04000042 RID: 66
	[FixedAddressValueType]
	internal static ulong __exit_list_size_app_domain;

	// Token: 0x04000043 RID: 67
	[FixedAddressValueType]
	internal unsafe static method* __onexitbegin_app_domain;

	// Token: 0x04000044 RID: 68 RVA: 0x000445E8 File Offset: 0x000423E8
	internal static ulong __exit_list_size;

	// Token: 0x04000045 RID: 69
	[FixedAddressValueType]
	internal unsafe static method* __onexitend_app_domain;

	// Token: 0x04000046 RID: 70 RVA: 0x000445D8 File Offset: 0x000423D8
	internal unsafe static method* __onexitbegin_m;

	// Token: 0x04000047 RID: 71 RVA: 0x000445E0 File Offset: 0x000423E0
	internal unsafe static method* __onexitend_m;

	// Token: 0x04000048 RID: 72
	[FixedAddressValueType]
	internal static int ?_ref_count@AtExitLock@<CrtImplementationDetails>@@$$Q0HA;

	// Token: 0x04000049 RID: 73
	[FixedAddressValueType]
	internal unsafe static void* ?_lock@AtExitLock@<CrtImplementationDetails>@@$$Q0PEAXEA;

	// Token: 0x0400004A RID: 74 RVA: 0x0003F250 File Offset: 0x0003D050
	public static method __m2mep@?_handle@AtExitLock@<CrtImplementationDetails>@@$$FCMPE$AAVGCHandle@InteropServices@Runtime@System@@XZ;

	// Token: 0x0400004B RID: 75 RVA: 0x0003F350 File Offset: 0x0003D150
	public static method __m2mep@?_lock_Construct@AtExitLock@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@@Z;

	// Token: 0x0400004C RID: 76 RVA: 0x0003F260 File Offset: 0x0003D060
	public static method __m2mep@?_lock_Set@AtExitLock@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@@Z;

	// Token: 0x0400004D RID: 77 RVA: 0x0003F270 File Offset: 0x0003D070
	public static method __m2mep@?_lock_Get@AtExitLock@<CrtImplementationDetails>@@$$FCMPE$AAVObject@System@@XZ;

	// Token: 0x0400004E RID: 78 RVA: 0x0003F280 File Offset: 0x0003D080
	public static method __m2mep@?_lock_Destruct@AtExitLock@<CrtImplementationDetails>@@$$FCAXXZ;

	// Token: 0x0400004F RID: 79 RVA: 0x0003F290 File Offset: 0x0003D090
	public static method __m2mep@?IsInitialized@AtExitLock@<CrtImplementationDetails>@@$$FSA_NXZ;

	// Token: 0x04000050 RID: 80 RVA: 0x0003F360 File Offset: 0x0003D160
	public static method __m2mep@?AddRef@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000051 RID: 81 RVA: 0x0003F2A0 File Offset: 0x0003D0A0
	public static method __m2mep@?RemoveRef@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000052 RID: 82 RVA: 0x0003F2B0 File Offset: 0x0003D0B0
	public static method __m2mep@?Enter@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000053 RID: 83 RVA: 0x0003F2C0 File Offset: 0x0003D0C0
	public static method __m2mep@?Exit@AtExitLock@<CrtImplementationDetails>@@$$FSAXXZ;

	// Token: 0x04000054 RID: 84 RVA: 0x0003F2D0 File Offset: 0x0003D0D0
	public static method __m2mep@?__global_lock@?A0x27fb6efc@@$$FYA_NXZ;

	// Token: 0x04000055 RID: 85 RVA: 0x0003F2E0 File Offset: 0x0003D0E0
	public static method __m2mep@?__global_unlock@?A0x27fb6efc@@$$FYA_NXZ;

	// Token: 0x04000056 RID: 86 RVA: 0x0003F370 File Offset: 0x0003D170
	public static method __m2mep@?__alloc_global_lock@?A0x27fb6efc@@$$FYA_NXZ;

	// Token: 0x04000057 RID: 87 RVA: 0x0003F2F0 File Offset: 0x0003D0F0
	public static method __m2mep@?__dealloc_global_lock@?A0x27fb6efc@@$$FYAXXZ;

	// Token: 0x04000058 RID: 88 RVA: 0x0003F300 File Offset: 0x0003D100
	public static method __m2mep@?_atexit_helper@@$$J0YMHP6MXXZPEA_KPEAPEAP6MXXZ2@Z;

	// Token: 0x04000059 RID: 89 RVA: 0x0003F310 File Offset: 0x0003D110
	public static method __m2mep@?_exit_callback@@$$J0YMXXZ;

	// Token: 0x0400005A RID: 90 RVA: 0x0003F380 File Offset: 0x0003D180
	public static method __m2mep@?_initatexit_m@@$$J0YMHXZ;

	// Token: 0x0400005B RID: 91 RVA: 0x0003F390 File Offset: 0x0003D190
	public static method __m2mep@?_onexit_m@@$$J0YMP6MHXZP6MHXZ@Z;

	// Token: 0x0400005C RID: 92 RVA: 0x0003F320 File Offset: 0x0003D120
	public static method __m2mep@?_atexit_m@@$$J0YMHP6MXXZ@Z;

	// Token: 0x0400005D RID: 93 RVA: 0x0003F3A0 File Offset: 0x0003D1A0
	public static method __m2mep@?_initatexit_app_domain@@$$J0YMHXZ;

	// Token: 0x0400005E RID: 94 RVA: 0x0003F330 File Offset: 0x0003D130
	public static method __m2mep@?_app_exit_callback@@$$J0YMXXZ;

	// Token: 0x0400005F RID: 95 RVA: 0x0003F3B0 File Offset: 0x0003D1B0
	public static method __m2mep@?_onexit_m_appdomain@@$$J0YMP6MHXZP6MHXZ@Z;

	// Token: 0x04000060 RID: 96 RVA: 0x0003F340 File Offset: 0x0003D140
	public static method __m2mep@?_atexit_m_appdomain@@$$J0YMHP6MXXZ@Z;

	// Token: 0x04000061 RID: 97 RVA: 0x0003F3C0 File Offset: 0x0003D1C0
	public static method __m2mep@?_initterm_e@@$$FYMHPEAP6AHXZ0@Z;

	// Token: 0x04000062 RID: 98 RVA: 0x0003F3D0 File Offset: 0x0003D1D0
	public static method __m2mep@?_initterm@@$$FYMXPEAP6AXXZ0@Z;

	// Token: 0x04000063 RID: 99 RVA: 0x0003F3E0 File Offset: 0x0003D1E0
	public static method __m2mep@?Handle@ThisModule@<CrtImplementationDetails>@@$$FCM?AVModuleHandle@System@@XZ;

	// Token: 0x04000064 RID: 100 RVA: 0x0003F400 File Offset: 0x0003D200
	public static method __m2mep@?_initterm_m@@$$FYMXPEBQ6MPEBXXZ0@Z;

	// Token: 0x04000065 RID: 101 RVA: 0x0003F3F0 File Offset: 0x0003D1F0
	public static method __m2mep@??$ResolveMethod@$$A6MPEBXXZ@ThisModule@<CrtImplementationDetails>@@$$FSMP6MPEBXXZP6MPEBXXZ@Z;

	// Token: 0x04000066 RID: 102 RVA: 0x0003F410 File Offset: 0x0003D210
	public static method __m2mep@?___CxxCallUnwindDtor@@$$J0YMXP6MXPEAX@Z0@Z;

	// Token: 0x04000067 RID: 103 RVA: 0x0003F420 File Offset: 0x0003D220
	public static method __m2mep@?___CxxCallUnwindDelDtor@@$$J0YMXP6MXPEAX@Z0@Z;

	// Token: 0x04000068 RID: 104 RVA: 0x0003F430 File Offset: 0x0003D230
	public static method __m2mep@?___CxxCallUnwindVecDtor@@$$J0YMXP6MXPEAX_KHP6MX0@Z@Z01H2@Z;

	// Token: 0x04000069 RID: 105 RVA: 0x00014298 File Offset: 0x00012498
	internal static $ArrayType$$$BY0P@$$CBD ??_C@_0P@GHFPNOJB@bad?5allocation?$AA@;

	// Token: 0x0400006A RID: 106 RVA: 0x00044C00 File Offset: 0x00042A00
	internal static double LT_NaN;

	// Token: 0x0400006B RID: 107 RVA: 0x000144B8 File Offset: 0x000126B8
	internal static $ArrayType$$$BY01$$CBI _mynan;

	// Token: 0x0400006C RID: 108 RVA: 0x00014200 File Offset: 0x00012400
	internal static method LT_NaN$initializer$;

	// Token: 0x0400006D RID: 109 RVA: 0x00042130 File Offset: 0x0003FF30
	internal unsafe static sbyte* _bad_alloc_Message;

	// Token: 0x0400006E RID: 110 RVA: 0x00044B08 File Offset: 0x00042908
	internal static int __@@_PchSym_@00@UovzwBFUwlgmvgUurogvihUqytUcGEivovzhvBJCAAIUhgwzucOlyq@;

	// Token: 0x0400006F RID: 111 RVA: 0x000441F0 File Offset: 0x00041FF0
	public static method __m2mep@?L_GetScreenDpiX@@$$J0YAHXZ;

	// Token: 0x04000070 RID: 112 RVA: 0x000441E0 File Offset: 0x00041FE0
	public static method __m2mep@?L_GetScreenDpiY@@$$J0YAHXZ;

	// Token: 0x04000071 RID: 113 RVA: 0x000441D0 File Offset: 0x00041FD0
	public static method __m2mep@?L_MemoryCopy@@$$J0YAPEAXPEAXPEBX_K@Z;

	// Token: 0x04000072 RID: 114 RVA: 0x000441C0 File Offset: 0x00041FC0
	public static method __m2mep@?L_MemoryMove@@$$J0YAXPEAXPEBX_K@Z;

	// Token: 0x04000073 RID: 115 RVA: 0x000441B0 File Offset: 0x00041FB0
	public static method __m2mep@?L_MemoryCompare@@$$J0YAHPEBX0_K@Z;

	// Token: 0x04000074 RID: 116 RVA: 0x000441A0 File Offset: 0x00041FA0
	public static method __m2mep@?L_MemoryCompareI@@$$J0YAHPEBX0_K@Z;

	// Token: 0x04000075 RID: 117 RVA: 0x00044190 File Offset: 0x00041F90
	public static method __m2mep@?L_MemorySet@@$$J0YAXPEAXH_K@Z;

	// Token: 0x04000076 RID: 118 RVA: 0x00044180 File Offset: 0x00041F80
	public static method __m2mep@?L_MemoryChr@@$$J0YAPEBXPEBXH_K@Z;

	// Token: 0x04000077 RID: 119 RVA: 0x00044170 File Offset: 0x00041F70
	public static method __m2mep@?L_GlobalAlloc@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x04000078 RID: 120 RVA: 0x00044160 File Offset: 0x00041F60
	public static method __m2mep@?L_GlobalAllocInit@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x04000079 RID: 121 RVA: 0x00044150 File Offset: 0x00041F50
	public static method __m2mep@?L_GlobalRealloc@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007A RID: 122 RVA: 0x00044140 File Offset: 0x00041F40
	public static method __m2mep@?L_GlobalFree@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x0400007B RID: 123 RVA: 0x00044130 File Offset: 0x00041F30
	public static method __m2mep@?L_LocalAlloc@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x0400007C RID: 124 RVA: 0x00044120 File Offset: 0x00041F20
	public static method __m2mep@?L_LocalAllocInit@@$$J0YAPEAX_K0HPEB_W@Z;

	// Token: 0x0400007D RID: 125 RVA: 0x00044110 File Offset: 0x00041F10
	public static method __m2mep@?L_LocalRealloc@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007E RID: 126 RVA: 0x00044100 File Offset: 0x00041F00
	public static method __m2mep@?L_LocalReallocInit@@$$J0YAPEAXPEAX_KHPEB_W@Z;

	// Token: 0x0400007F RID: 127 RVA: 0x000440F0 File Offset: 0x00041EF0
	public static method __m2mep@?L_LocalFree@@$$J0YAXPEAXHPEB_W@Z;

	// Token: 0x04000080 RID: 128 RVA: 0x000440E0 File Offset: 0x00041EE0
	public static method __m2mep@?L_OsAllocHandle@@$$J0YAPEAXI_KHPEB_W@Z;

	// Token: 0x04000081 RID: 129 RVA: 0x000440D0 File Offset: 0x00041ED0
	public static method __m2mep@?L_OsAllocHandleInit@@$$J0YAPEAXI_KHPEB_W@Z;

	// Token: 0x04000082 RID: 130 RVA: 0x000440C0 File Offset: 0x00041EC0
	public static method __m2mep@?L_OsReallocHandle@@$$J0YAPEAXPEAX_KIHPEB_W@Z;

	// Token: 0x04000083 RID: 131 RVA: 0x000440B0 File Offset: 0x00041EB0
	public static method __m2mep@?L_OsLockHandle@@$$J0YAPEAXPEAX@Z;

	// Token: 0x04000084 RID: 132 RVA: 0x000440A0 File Offset: 0x00041EA0
	public static method __m2mep@?L_OsUnlockHandle@@$$J0YAHPEAX@Z;

	// Token: 0x04000085 RID: 133 RVA: 0x00044090 File Offset: 0x00041E90
	public static method __m2mep@?L_OsFreeHandle@@$$J0YAPEAXPEAXHPEB_W@Z;

	// Token: 0x04000086 RID: 134 RVA: 0x00044080 File Offset: 0x00041E80
	public static method __m2mep@?L_ResourceLogStart@@$$J0YAXI@Z;

	// Token: 0x04000087 RID: 135 RVA: 0x00044070 File Offset: 0x00041E70
	public static method __m2mep@?L_ResourceLogStop@@$$J0YAXPEB_W@Z;

	// Token: 0x04000088 RID: 136 RVA: 0x00044060 File Offset: 0x00041E60
	public static method __m2mep@?L_ResourceLog@@$$J0YAXW4RESOURCE_LOG_TYPE@@_KIIIHPEB_W@Z;

	// Token: 0x04000089 RID: 137 RVA: 0x00044050 File Offset: 0x00041E50
	public static method __m2mep@?L_ResourceAdd@@$$J0YAXW4RESOURCE_TYPE@@PEAXHPEB_W@Z;

	// Token: 0x0400008A RID: 138 RVA: 0x00044040 File Offset: 0x00041E40
	public static method __m2mep@?L_ResourceRemove@@$$J0YAXW4RESOURCE_TYPE@@PEAXHPEB_W@Z;

	// Token: 0x0400008B RID: 139 RVA: 0x00044030 File Offset: 0x00041E30
	public static method __m2mep@?L_ResourceLeakDetect@@$$J0YAXH@Z;

	// Token: 0x0400008C RID: 140 RVA: 0x00044020 File Offset: 0x00041E20
	public static method __m2mep@?L_ResourceLeakReport@@$$J0YAXPEB_W@Z;

	// Token: 0x0400008D RID: 141 RVA: 0x00044010 File Offset: 0x00041E10
	public static method __m2mep@?L_Setlocale@@$$FYAPEADHPEBD@Z;

	// Token: 0x0400008E RID: 142 RVA: 0x00044000 File Offset: 0x00041E00
	public static method __m2mep@?L_WinCreateDCA@@$$J0YAPEAUHDC__@@PEBD00PEBU_devicemodeA@@HPEB_W@Z;

	// Token: 0x0400008F RID: 143 RVA: 0x00043FF0 File Offset: 0x00041DF0
	public static method __m2mep@?L_WinCreateDCW@@$$J0YAPEAUHDC__@@PEB_W00PEBU_devicemodeW@@H0@Z;

	// Token: 0x04000090 RID: 144 RVA: 0x00043FE0 File Offset: 0x00041DE0
	public static method __m2mep@?L_WinCreateCompatibleDC@@$$J0YAPEAUHDC__@@PEAU1@HPEB_W@Z;

	// Token: 0x04000091 RID: 145 RVA: 0x00043FD0 File Offset: 0x00041DD0
	public static method __m2mep@?L_WinDeleteDC@@$$J0YAHPEAUHDC__@@HPEB_W@Z;

	// Token: 0x04000092 RID: 146 RVA: 0x00043FC0 File Offset: 0x00041DC0
	public static method __m2mep@?L_WinGetDC@@$$J0YAPEAUHDC__@@PEAUHWND__@@HPEB_W@Z;

	// Token: 0x04000093 RID: 147 RVA: 0x00043FB0 File Offset: 0x00041DB0
	public static method __m2mep@?L_WinGetDCEx@@$$J0YAPEAUHDC__@@PEAUHWND__@@PEAUHRGN__@@IHPEB_W@Z;

	// Token: 0x04000094 RID: 148 RVA: 0x00043FA0 File Offset: 0x00041DA0
	public static method __m2mep@?L_WinGetWindowDC@@$$J0YAPEAUHDC__@@PEAUHWND__@@HPEB_W@Z;

	// Token: 0x04000095 RID: 149 RVA: 0x00043F90 File Offset: 0x00041D90
	public static method __m2mep@?L_WinReleaseDC@@$$J0YAHPEAUHWND__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x04000096 RID: 150 RVA: 0x00043F80 File Offset: 0x00041D80
	public static method __m2mep@?L_WinDeleteObject@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x04000097 RID: 151 RVA: 0x00043F70 File Offset: 0x00041D70
	public static method __m2mep@?L_WinCreateBitmap@@$$J0YAPEAUHBITMAP__@@HHIIPEBXHPEB_W@Z;

	// Token: 0x04000098 RID: 152 RVA: 0x00043F60 File Offset: 0x00041D60
	public static method __m2mep@?L_WinCreateBitmapIndirect@@$$J0YAPEAUHBITMAP__@@PEBUtagBITMAP@@HPEB_W@Z;

	// Token: 0x04000099 RID: 153 RVA: 0x00043F50 File Offset: 0x00041D50
	public static method __m2mep@?L_WinCreateCompatibleBitmap@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@HHHPEB_W@Z;

	// Token: 0x0400009A RID: 154 RVA: 0x00043F40 File Offset: 0x00041D40
	public static method __m2mep@?L_WinCreateDIBitmap@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEBUtagBITMAPINFOHEADER@@IPEBXPEBUtagBITMAPINFO@@IHPEB_W@Z;

	// Token: 0x0400009B RID: 155 RVA: 0x00043F30 File Offset: 0x00041D30
	public static method __m2mep@?L_WinCreateDIBSection@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEBUtagBITMAPINFO@@IPEAPEAXPEAXIHPEB_W@Z;

	// Token: 0x0400009C RID: 156 RVA: 0x00043F20 File Offset: 0x00041D20
	public static method __m2mep@?L_WinLoadBitmapA@@$$J0YAPEAUHBITMAP__@@PEAUHINSTANCE__@@PEBDHPEB_W@Z;

	// Token: 0x0400009D RID: 157 RVA: 0x00043F10 File Offset: 0x00041D10
	public static method __m2mep@?L_WinLoadBitmapW@@$$J0YAPEAUHBITMAP__@@PEAUHINSTANCE__@@PEB_WH1@Z;

	// Token: 0x0400009E RID: 158 RVA: 0x00043F00 File Offset: 0x00041D00
	public static method __m2mep@?L_WinLoadImageA@@$$J0YAPEAXPEAUHINSTANCE__@@PEBDIHHIHPEB_W@Z;

	// Token: 0x0400009F RID: 159 RVA: 0x00043EF0 File Offset: 0x00041CF0
	public static method __m2mep@?L_WinLoadImageW@@$$J0YAPEAXPEAUHINSTANCE__@@PEB_WIHHIH1@Z;

	// Token: 0x040000A0 RID: 160 RVA: 0x00043EE0 File Offset: 0x00041CE0
	public static method __m2mep@?L_WinCreatePen@@$$J0YAPEAUHPEN__@@HHKHPEB_W@Z;

	// Token: 0x040000A1 RID: 161 RVA: 0x00043ED0 File Offset: 0x00041CD0
	public static method __m2mep@?L_WinCreatePenIndirect@@$$J0YAPEAUHPEN__@@PEBUtagLOGPEN@@HPEB_W@Z;

	// Token: 0x040000A2 RID: 162 RVA: 0x00043EC0 File Offset: 0x00041CC0
	public static method __m2mep@?L_WinExtCreatePen@@$$J0YAPEAUHPEN__@@IIPEBUtagLOGBRUSH@@IPEBIHPEB_W@Z;

	// Token: 0x040000A3 RID: 163 RVA: 0x00043EB0 File Offset: 0x00041CB0
	public static method __m2mep@?L_WinCreateBrushIndirect@@$$J0YAPEAUHBRUSH__@@PEBUtagLOGBRUSH@@HPEB_W@Z;

	// Token: 0x040000A4 RID: 164 RVA: 0x00043EA0 File Offset: 0x00041CA0
	public static method __m2mep@?L_WinCreateDIBPatternBrushPt@@$$J0YAPEAUHBRUSH__@@PEBXIHPEB_W@Z;

	// Token: 0x040000A5 RID: 165 RVA: 0x00043E90 File Offset: 0x00041C90
	public static method __m2mep@?L_WinCreateHatchBrush@@$$J0YAPEAUHBRUSH__@@HKHPEB_W@Z;

	// Token: 0x040000A6 RID: 166 RVA: 0x00043E80 File Offset: 0x00041C80
	public static method __m2mep@?L_WinCreatePatternBrush@@$$J0YAPEAUHBRUSH__@@PEAUHBITMAP__@@HPEB_W@Z;

	// Token: 0x040000A7 RID: 167 RVA: 0x00043E70 File Offset: 0x00041C70
	public static method __m2mep@?L_WinCreateSolidBrush@@$$J0YAPEAUHBRUSH__@@KHPEB_W@Z;

	// Token: 0x040000A8 RID: 168 RVA: 0x00043E60 File Offset: 0x00041C60
	public static method __m2mep@?L_WinCreatePalette@@$$J0YAPEAUHPALETTE__@@PEBUtagLOGPALETTE@@HPEB_W@Z;

	// Token: 0x040000A9 RID: 169 RVA: 0x00043E50 File Offset: 0x00041C50
	public static method __m2mep@?L_WinCreateFontA@@$$J0YAPEAUHFONT__@@HHHHHIIIIIIIIPEBDHPEB_W@Z;

	// Token: 0x040000AA RID: 170 RVA: 0x00043E40 File Offset: 0x00041C40
	public static method __m2mep@?L_WinCreateFontW@@$$J0YAPEAUHFONT__@@HHHHHIIIIIIIIPEB_WH0@Z;

	// Token: 0x040000AB RID: 171 RVA: 0x00043E30 File Offset: 0x00041C30
	public static method __m2mep@?L_WinCreateFontIndirectA@@$$J0YAPEAUHFONT__@@PEBUtagLOGFONTA@@HPEB_W@Z;

	// Token: 0x040000AC RID: 172 RVA: 0x00043E20 File Offset: 0x00041C20
	public static method __m2mep@?L_WinCreateFontIndirectW@@$$J0YAPEAUHFONT__@@PEBUtagLOGFONTW@@HPEB_W@Z;

	// Token: 0x040000AD RID: 173 RVA: 0x00043E10 File Offset: 0x00041C10
	public static method __m2mep@?L_WinCreateEllipticRgn@@$$J0YAPEAUHRGN__@@HHHHHPEB_W@Z;

	// Token: 0x040000AE RID: 174 RVA: 0x00043E00 File Offset: 0x00041C00
	public static method __m2mep@?L_WinCreateEllipticRgnIndirect@@$$J0YAPEAUHRGN__@@PEBUtagRECT@@HPEB_W@Z;

	// Token: 0x040000AF RID: 175 RVA: 0x00043DF0 File Offset: 0x00041BF0
	public static method __m2mep@?L_WinCreatePolygonRgn@@$$J0YAPEAUHRGN__@@PEBUtagPOINT@@HHHPEB_W@Z;

	// Token: 0x040000B0 RID: 176 RVA: 0x00043DE0 File Offset: 0x00041BE0
	public static method __m2mep@?L_WinCreatePolyPolygonRgn@@$$J0YAPEAUHRGN__@@PEBUtagPOINT@@PEBHHHHPEB_W@Z;

	// Token: 0x040000B1 RID: 177 RVA: 0x00043DD0 File Offset: 0x00041BD0
	public static method __m2mep@?L_WinCreateRectRgn@@$$J0YAPEAUHRGN__@@HHHHHPEB_W@Z;

	// Token: 0x040000B2 RID: 178 RVA: 0x00043DC0 File Offset: 0x00041BC0
	public static method __m2mep@?L_WinCreateRectRgnIndirect@@$$J0YAPEAUHRGN__@@PEBUtagRECT@@HPEB_W@Z;

	// Token: 0x040000B3 RID: 179 RVA: 0x00043DB0 File Offset: 0x00041BB0
	public static method __m2mep@?L_WinCreateRoundRectRgn@@$$J0YAPEAUHRGN__@@HHHHHHHPEB_W@Z;

	// Token: 0x040000B4 RID: 180 RVA: 0x00043DA0 File Offset: 0x00041BA0
	public static method __m2mep@?L_WinExtCreateRegion@@$$J0YAPEAUHRGN__@@PEBUtagXFORM@@IPEBU_RGNDATA@@HPEB_W@Z;

	// Token: 0x040000B5 RID: 181 RVA: 0x00043D90 File Offset: 0x00041B90
	public static method __m2mep@?L_WinPathToRegion@@$$J0YAPEAUHRGN__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000B6 RID: 182 RVA: 0x00043D80 File Offset: 0x00041B80
	public static method __m2mep@?L_WinCloseHandle@@$$J0YAHPEAXHPEB_W@Z;

	// Token: 0x040000B7 RID: 183 RVA: 0x00043D70 File Offset: 0x00041B70
	public static method __m2mep@?L_WinCreateWindowExA@@$$J0YAPEAUHWND__@@IPEBD0IHHHHPEAU1@PEAUHMENU__@@PEAUHINSTANCE__@@PEAXHPEB_W@Z;

	// Token: 0x040000B8 RID: 184 RVA: 0x00043D60 File Offset: 0x00041B60
	public static method __m2mep@?L_WinCreateWindowExW@@$$J0YAPEAUHWND__@@IPEB_W0IHHHHPEAU1@PEAUHMENU__@@PEAUHINSTANCE__@@PEAXH0@Z;

	// Token: 0x040000B9 RID: 185 RVA: 0x00043D50 File Offset: 0x00041B50
	public static method __m2mep@?L_WinDestroyWindow@@$$J0YAHPEAUHWND__@@HPEB_W@Z;

	// Token: 0x040000BA RID: 186 RVA: 0x00043D40 File Offset: 0x00041B40
	public static method __m2mep@?L_WinCreateDialogIndirectParamA@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBUDLGTEMPLATE@@PEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BB RID: 187 RVA: 0x00043D30 File Offset: 0x00041B30
	public static method __m2mep@?L_WinCreateDialogIndirectParamW@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBUDLGTEMPLATE@@PEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BC RID: 188 RVA: 0x00043D20 File Offset: 0x00041B20
	public static method __m2mep@?L_WinCreateDialogParamA@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEBDPEAU1@P6A_J2I_K_J@Z4HPEB_W@Z;

	// Token: 0x040000BD RID: 189 RVA: 0x00043D10 File Offset: 0x00041B10
	public static method __m2mep@?L_WinCreateDialogParamW@@$$J0YAPEAUHWND__@@PEAUHINSTANCE__@@PEB_WPEAU1@P6A_J2I_K_J@Z4H1@Z;

	// Token: 0x040000BE RID: 190 RVA: 0x00043D00 File Offset: 0x00041B00
	public static method __m2mep@?L_WinCreateFileA@@$$J0YAPEAXPEBDIIPEAU_SECURITY_ATTRIBUTES@@IIPEAXHPEB_W@Z;

	// Token: 0x040000BF RID: 191 RVA: 0x00043CF0 File Offset: 0x00041AF0
	public static method __m2mep@?L_WinCreateFileW@@$$J0YAPEAXPEB_WIIPEAU_SECURITY_ATTRIBUTES@@IIPEAXH0@Z;

	// Token: 0x040000C0 RID: 192 RVA: 0x00043CE0 File Offset: 0x00041AE0
	public static method __m2mep@?L_WinCreateFileMappingA@@$$J0YAPEAXPEAXPEAU_SECURITY_ATTRIBUTES@@IIIPEBDHPEB_W@Z;

	// Token: 0x040000C1 RID: 193 RVA: 0x00043CD0 File Offset: 0x00041AD0
	public static method __m2mep@?L_WinCreateFileMappingW@@$$J0YAPEAXPEAXPEAU_SECURITY_ATTRIBUTES@@IIIPEB_WH2@Z;

	// Token: 0x040000C2 RID: 194 RVA: 0x00043CC0 File Offset: 0x00041AC0
	public static method __m2mep@?L_WinCloseEnhMetaFile@@$$J0YAPEAUHENHMETAFILE__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000C3 RID: 195 RVA: 0x00043CB0 File Offset: 0x00041AB0
	public static method __m2mep@?L_WinCopyEnhMetaFileA@@$$J0YAPEAUHENHMETAFILE__@@PEAU1@PEBDHPEB_W@Z;

	// Token: 0x040000C4 RID: 196 RVA: 0x00043CA0 File Offset: 0x00041AA0
	public static method __m2mep@?L_WinCopyEnhMetaFileW@@$$J0YAPEAUHENHMETAFILE__@@PEAU1@PEB_WH1@Z;

	// Token: 0x040000C5 RID: 197 RVA: 0x00043C90 File Offset: 0x00041A90
	public static method __m2mep@?L_WinCreateEnhMetaFileA@@$$J0YAPEAUHDC__@@PEAU1@PEBDPEBUtagRECT@@1HPEB_W@Z;

	// Token: 0x040000C6 RID: 198 RVA: 0x00043C80 File Offset: 0x00041A80
	public static method __m2mep@?L_WinCreateEnhMetaFileW@@$$J0YAPEAUHDC__@@PEAU1@PEB_WPEBUtagRECT@@1H1@Z;

	// Token: 0x040000C7 RID: 199 RVA: 0x00043C70 File Offset: 0x00041A70
	public static method __m2mep@?L_WinDeleteEnhMetaFile@@$$J0YAHPEAUHENHMETAFILE__@@HPEB_W@Z;

	// Token: 0x040000C8 RID: 200 RVA: 0x00043C60 File Offset: 0x00041A60
	public static method __m2mep@?L_WinGetEnhMetaFileA@@$$J0YAPEAUHENHMETAFILE__@@PEBDHPEB_W@Z;

	// Token: 0x040000C9 RID: 201 RVA: 0x00043C50 File Offset: 0x00041A50
	public static method __m2mep@?L_WinGetEnhMetaFileW@@$$J0YAPEAUHENHMETAFILE__@@PEB_WH0@Z;

	// Token: 0x040000CA RID: 202 RVA: 0x00043C40 File Offset: 0x00041A40
	public static method __m2mep@?L_WinCloseMetaFile@@$$J0YAPEAUHMETAFILE__@@PEAUHDC__@@HPEB_W@Z;

	// Token: 0x040000CB RID: 203 RVA: 0x00043C30 File Offset: 0x00041A30
	public static method __m2mep@?L_WinCopyMetaFileA@@$$J0YAPEAUHMETAFILE__@@PEAU1@PEBDHPEB_W@Z;

	// Token: 0x040000CC RID: 204 RVA: 0x00043C20 File Offset: 0x00041A20
	public static method __m2mep@?L_WinCopyMetaFileW@@$$J0YAPEAUHMETAFILE__@@PEAU1@PEB_WH1@Z;

	// Token: 0x040000CD RID: 205 RVA: 0x00043C10 File Offset: 0x00041A10
	public static method __m2mep@?L_WinCreateMetaFileA@@$$J0YAPEAUHDC__@@PEBDHPEB_W@Z;

	// Token: 0x040000CE RID: 206 RVA: 0x00043C00 File Offset: 0x00041A00
	public static method __m2mep@?L_WinCreateMetaFileW@@$$J0YAPEAUHDC__@@PEB_WH0@Z;

	// Token: 0x040000CF RID: 207 RVA: 0x00043BF0 File Offset: 0x000419F0
	public static method __m2mep@?L_WinDeleteMetaFile@@$$J0YAHPEAUHMETAFILE__@@HPEB_W@Z;

	// Token: 0x040000D0 RID: 208 RVA: 0x00043BE0 File Offset: 0x000419E0
	public static method __m2mep@?L_WinGetMetaFileA@@$$J0YAPEAUHMETAFILE__@@PEBDHPEB_W@Z;

	// Token: 0x040000D1 RID: 209 RVA: 0x00043BD0 File Offset: 0x000419D0
	public static method __m2mep@?L_WinGetMetaFileW@@$$J0YAPEAUHMETAFILE__@@PEB_WH0@Z;

	// Token: 0x040000D2 RID: 210 RVA: 0x00043BC0 File Offset: 0x000419C0
	public static method __m2mep@?L_WinSetMetaFileBitsEx@@$$J0YAPEAUHMETAFILE__@@IPEBEHPEB_W@Z;

	// Token: 0x040000D3 RID: 211 RVA: 0x00043BB0 File Offset: 0x000419B0
	public static method __m2mep@?L_WinSetEnhMetaFileBits@@$$J0YAPEAUHENHMETAFILE__@@IPEBEHPEB_W@Z;

	// Token: 0x040000D4 RID: 212 RVA: 0x00043BA0 File Offset: 0x000419A0
	public static method __m2mep@?L_WinCreateThread@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@_KP6AKPEAX@Z2KPEAKHPEB_W@Z;

	// Token: 0x040000D5 RID: 213 RVA: 0x00043B90 File Offset: 0x00041990
	public static method __m2mep@?L_WinCreateEventA@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HHPEBDHPEB_W@Z;

	// Token: 0x040000D6 RID: 214 RVA: 0x00043B80 File Offset: 0x00041980
	public static method __m2mep@?L_WinCreateEventW@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HHPEB_WH1@Z;

	// Token: 0x040000D7 RID: 215 RVA: 0x00043B70 File Offset: 0x00041970
	public static method __m2mep@?L_WinCreateMutexA@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HPEBDHPEB_W@Z;

	// Token: 0x040000D8 RID: 216 RVA: 0x00043B60 File Offset: 0x00041960
	public static method __m2mep@?L_WinCreateMutexW@@$$J0YAPEAXPEAU_SECURITY_ATTRIBUTES@@HPEB_WH1@Z;

	// Token: 0x040000D9 RID: 217 RVA: 0x00043B50 File Offset: 0x00041950
	public static method __m2mep@?L_WinDuplicateHandle@@$$J0YAHPEAX00PEAPEAXIHIHPEB_W@Z;

	// Token: 0x040000DA RID: 218 RVA: 0x00043B40 File Offset: 0x00041940
	public static method __m2mep@?L_LeadThreadCreateAndRun@@$$FYAHPEAU_LEAD_THREAD_DATA@@@Z;

	// Token: 0x040000DB RID: 219 RVA: 0x00043B30 File Offset: 0x00041930
	public static method __m2mep@?L_HeapInit@@$$FYAPEAU_HEAPDESC@@_K@Z;

	// Token: 0x040000DC RID: 220 RVA: 0x00043B20 File Offset: 0x00041920
	public static method __m2mep@?L_HeapTerm@@$$FYAXPEAU_HEAPDESC@@@Z;

	// Token: 0x040000DD RID: 221 RVA: 0x00043B10 File Offset: 0x00041910
	public static method __m2mep@?L_HeapFree@@$$FYAXPEAU_HEAPDESC@@_K@Z;

	// Token: 0x040000DE RID: 222 RVA: 0x00043B00 File Offset: 0x00041900
	public static method __m2mep@?L_CalcConvertSize@@$$FYAIHHHH@Z;

	// Token: 0x040000DF RID: 223 RVA: 0x00043AF0 File Offset: 0x000418F0
	public static method __m2mep@?L_CompareBitmapToPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E0 RID: 224 RVA: 0x00043AE0 File Offset: 0x000418E0
	public static method __m2mep@?L_CopyGrayParams@@$$FYAHPEAU_BITMAPHANDLE@@0H@Z;

	// Token: 0x040000E1 RID: 225 RVA: 0x00043AD0 File Offset: 0x000418D0
	public static method __m2mep@?L_CopyPlaybackParms@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x040000E2 RID: 226 RVA: 0x00043AC0 File Offset: 0x000418C0
	public static method __m2mep@?L_CosValue@@$$FYAHH@Z;

	// Token: 0x040000E3 RID: 227 RVA: 0x00043AB0 File Offset: 0x000418B0
	public static method __m2mep@?L_CreateBitmapFixedPalette@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000E4 RID: 228 RVA: 0x00043AA0 File Offset: 0x000418A0
	public static method __m2mep@?L_CreateBitmapGrayPalette@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000E5 RID: 229 RVA: 0x00043A90 File Offset: 0x00041890
	public static method __m2mep@?L_CreateFixedPalette@@$$FYAPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E6 RID: 230 RVA: 0x00043A80 File Offset: 0x00041880
	public static method __m2mep@?L_CreateGrayPalette@@$$FYAPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E7 RID: 231 RVA: 0x00043A70 File Offset: 0x00041870
	public static method __m2mep@?L_CreatePalette@@$$FYAPEAXPEAUtagRGBQUAD@@I@Z;

	// Token: 0x040000E8 RID: 232 RVA: 0x00043A60 File Offset: 0x00041860
	public static method __m2mep@?L_SetBitmapNewPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@H@Z;

	// Token: 0x040000E9 RID: 233 RVA: 0x00043A50 File Offset: 0x00041850
	public static method __m2mep@?L_CreateNewPalette@@$$FYAPEAUtagRGBQUAD@@PEAU1@I@Z;

	// Token: 0x040000EA RID: 234 RVA: 0x00043A40 File Offset: 0x00041840
	public static method __m2mep@?L_CreateSystemPalette@@$$FYAPEAUHPALETTE__@@XZ;

	// Token: 0x040000EB RID: 235 RVA: 0x00043A30 File Offset: 0x00041830
	public static method __m2mep@?L_GetNearestPaletteIndex@@$$FYAIPEAU_BITMAPHANDLE@@K@Z;

	// Token: 0x040000EC RID: 236 RVA: 0x00043A20 File Offset: 0x00041820
	public static method __m2mep@?L_DupBitmapNewDim@@$$FYAHPEAU_BITMAPHANDLE@@0IHHHI@Z;

	// Token: 0x040000ED RID: 237 RVA: 0x00043A10 File Offset: 0x00041810
	public static method __m2mep@?L_FilterIO@@$$FYAXPEAP6APEAUL_HFILE__@@PEA_WHHPEAX@ZPEAP6AIPEAU1@PEAEI1@Z5PEAP6A_J3_JH1@ZPEAP6AH31@ZPEAPEAX9999@Z;

	// Token: 0x040000EE RID: 238 RVA: 0x00043A00 File Offset: 0x00041800
	public static method __m2mep@?L_GetFilterIOData@@$$FYAXPEAPEAX0000@Z;

	// Token: 0x040000EF RID: 239 RVA: 0x000439F0 File Offset: 0x000417F0
	public static method __m2mep@?L_FindPaletteIndex@@$$FYAIPEAUtagRGBQUAD@@IIII@Z;

	// Token: 0x040000F0 RID: 240 RVA: 0x000439E0 File Offset: 0x000417E0
	public static method __m2mep@?L_FlipCompressedBuffer@@$$FYAHPEAG0I@Z;

	// Token: 0x040000F1 RID: 241 RVA: 0x000439D0 File Offset: 0x000417D0
	public static method __m2mep@?L_FreeDuplicateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040000F2 RID: 242 RVA: 0x000439C0 File Offset: 0x000417C0
	public static method __m2mep@?L_FreeGrayParams@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000F3 RID: 243 RVA: 0x000439B0 File Offset: 0x000417B0
	public static method __m2mep@?L_Get1BitOnTable@@$$FYAPEAEXZ;

	// Token: 0x040000F4 RID: 244 RVA: 0x000439A0 File Offset: 0x000417A0
	public static method __m2mep@?L_GetBitmapColorCountExt@@$$FYAHPEAU_BITMAPHANDLE@@PEAIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000F5 RID: 245 RVA: 0x00043990 File Offset: 0x00041790
	public static method __m2mep@?L_GetChangeViewPerspectiveParams@@$$FYAHHHPEAH0@Z;

	// Token: 0x040000F6 RID: 246 RVA: 0x00043980 File Offset: 0x00041780
	public static method __m2mep@?L_ChangeRectViewPerspective@@$$FYAHHHHHPEAX@Z;

	// Token: 0x040000F7 RID: 247 RVA: 0x00043970 File Offset: 0x00041770
	public static method __m2mep@?L_GetDefaultXResolution@@$$FYAHXZ;

	// Token: 0x040000F8 RID: 248 RVA: 0x00043960 File Offset: 0x00041760
	public static method __m2mep@?L_GetDefaultYResolution@@$$FYAHXZ;

	// Token: 0x040000F9 RID: 249 RVA: 0x00043950 File Offset: 0x00041750
	public static method __m2mep@?L_GetGrayParams@@$$FYAXHHHHPEAHPEAI0@Z;

	// Token: 0x040000FA RID: 250 RVA: 0x00043940 File Offset: 0x00041740
	public static method __m2mep@?L_GetPaletteEntries@@$$FYAIPEAUHPALETTE__@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000FB RID: 251 RVA: 0x00043930 File Offset: 0x00041730
	public static method __m2mep@?L_GetBitmapPaletteEntries@@$$FYAIPEAU_BITMAPHANDLE@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x040000FC RID: 252 RVA: 0x00043920 File Offset: 0x00041720
	public static method __m2mep@?L_GetPaletteSize@@$$FYAIPEAUHPALETTE__@@@Z;

	// Token: 0x040000FD RID: 253 RVA: 0x00043910 File Offset: 0x00041710
	public static method __m2mep@?L_GrowBitmapHeap@@$$FYAHPEAU_BITMAPHANDLE@@_K@Z;

	// Token: 0x040000FE RID: 254 RVA: 0x00043900 File Offset: 0x00041700
	public static method __m2mep@?L_InitGrayParams@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040000FF RID: 255 RVA: 0x000438F0 File Offset: 0x000416F0
	public static method __m2mep@?L_IntChangeBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@0IHI@Z;

	// Token: 0x04000100 RID: 256 RVA: 0x000438E0 File Offset: 0x000416E0
	public static method __m2mep@?L_IntFlipBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000101 RID: 257 RVA: 0x000438D0 File Offset: 0x000416D0
	public static method __m2mep@?L_IntGetFixedPalette@@$$FYAPEAUtagRGBQUAD@@H@Z;

	// Token: 0x04000102 RID: 258 RVA: 0x000438C0 File Offset: 0x000416C0
	public static method __m2mep@?L_IntGetNetscapePalette@@$$FYAPEAUtagRGBQUAD@@XZ;

	// Token: 0x04000103 RID: 259 RVA: 0x000438B0 File Offset: 0x000416B0
	public static method __m2mep@?L_IntReverseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000104 RID: 260 RVA: 0x000438A0 File Offset: 0x000416A0
	public static method __m2mep@?L_IntRotateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HIKHHMM@Z;

	// Token: 0x04000105 RID: 261 RVA: 0x00043890 File Offset: 0x00041690
	public static method __m2mep@?L_IntFlipBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000106 RID: 262 RVA: 0x00043880 File Offset: 0x00041680
	public static method __m2mep@?L_IntRotateBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000107 RID: 263 RVA: 0x00043870 File Offset: 0x00041670
	public static method __m2mep@?L_IntReverseBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000108 RID: 264 RVA: 0x00043860 File Offset: 0x00041660
	public static method __m2mep@?L_MirrorLine@@$$FYAHPEAEIH@Z;

	// Token: 0x04000109 RID: 265 RVA: 0x00043850 File Offset: 0x00041650
	public static method __m2mep@?L_MirrorFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x0400010A RID: 266 RVA: 0x00043840 File Offset: 0x00041640
	public static method __m2mep@?L_MirrorCompressedBuffer@@$$FYAHPEAG0I@Z;

	// Token: 0x0400010B RID: 267 RVA: 0x00043830 File Offset: 0x00041630
	public static method __m2mep@?L_OsClose@@$$FYAHPEAUL_HFILE__@@PEAX@Z;

	// Token: 0x0400010C RID: 268 RVA: 0x00043820 File Offset: 0x00041620
	public static method __m2mep@?L_OsCreat@@$$FYAPEAUL_HFILE__@@PEA_WH@Z;

	// Token: 0x0400010D RID: 269 RVA: 0x00043810 File Offset: 0x00041610
	public static method __m2mep@?L_OsDelete@@$$FYAHPEA_W@Z;

	// Token: 0x0400010E RID: 270 RVA: 0x00043800 File Offset: 0x00041600
	public static method __m2mep@?L_OsSetFileSize@@$$FYAHPEAUL_HFILE__@@_K@Z;

	// Token: 0x0400010F RID: 271 RVA: 0x000437F0 File Offset: 0x000415F0
	public static method __m2mep@?L_OsGetTempName@@$$FYAHPEA_W@Z;

	// Token: 0x04000110 RID: 272 RVA: 0x000437E0 File Offset: 0x000415E0
	public static method __m2mep@?L_OsOpen@@$$FYAPEAUL_HFILE__@@PEA_WHHPEAX@Z;

	// Token: 0x04000111 RID: 273 RVA: 0x000437D0 File Offset: 0x000415D0
	public static method __m2mep@?L_OsRead@@$$FYAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000112 RID: 274 RVA: 0x000437C0 File Offset: 0x000415C0
	public static method __m2mep@?L_OsReadBig@@$$FYA_KPEAUL_HFILE__@@PEAE_KPEAX@Z;

	// Token: 0x04000113 RID: 275 RVA: 0x000437B0 File Offset: 0x000415B0
	public static method __m2mep@?L_OsSeek@@$$FYA_JPEAUL_HFILE__@@_JHPEAX@Z;

	// Token: 0x04000114 RID: 276 RVA: 0x000437A0 File Offset: 0x000415A0
	public static method __m2mep@?L_OsWrite@@$$FYAIPEAUL_HFILE__@@PEAEIPEAX@Z;

	// Token: 0x04000115 RID: 277 RVA: 0x00043790 File Offset: 0x00041590
	public static method __m2mep@?L_OsWriteBig@@$$FYA_KPEAUL_HFILE__@@PEAE_KPEAX@Z;

	// Token: 0x04000116 RID: 278 RVA: 0x00043780 File Offset: 0x00041580
	public static method __m2mep@?L_PutBitmapRowSegments@@$$FYAHPEAU_BITMAPHANDLE@@PEAEHHPEAIIH@Z;

	// Token: 0x04000117 RID: 279 RVA: 0x00043770 File Offset: 0x00041570
	public static method __m2mep@?L_RedirectedClose@@$$FYAHPEAUL_HFILE__@@@Z;

	// Token: 0x04000118 RID: 280 RVA: 0x00043760 File Offset: 0x00041560
	public static method __m2mep@?L_RedirectedOpen@@$$FYAPEAUL_HFILE__@@PEA_WHH@Z;

	// Token: 0x04000119 RID: 281 RVA: 0x00043750 File Offset: 0x00041550
	public static method __m2mep@?L_RedirectedRead@@$$FYAIPEAUL_HFILE__@@PEAEI@Z;

	// Token: 0x0400011A RID: 282 RVA: 0x00043740 File Offset: 0x00041540
	public static method __m2mep@?L_RedirectedReadBig@@$$FYA_KPEAUL_HFILE__@@PEAE_K@Z;

	// Token: 0x0400011B RID: 283 RVA: 0x00043730 File Offset: 0x00041530
	public static method __m2mep@?L_RedirectedSeek@@$$FYA_JPEAUL_HFILE__@@_JH@Z;

	// Token: 0x0400011C RID: 284 RVA: 0x00043720 File Offset: 0x00041520
	public static method __m2mep@?L_RedirectedWrite@@$$FYAIPEAUL_HFILE__@@PEAEI@Z;

	// Token: 0x0400011D RID: 285 RVA: 0x00043710 File Offset: 0x00041510
	public static method __m2mep@?L_RedirectedWriteBig@@$$FYA_KPEAUL_HFILE__@@PEAE_K@Z;

	// Token: 0x0400011E RID: 286 RVA: 0x00043700 File Offset: 0x00041500
	public static method __m2mep@?L_CopyFile@@$$FYAHPEA_W0H@Z;

	// Token: 0x0400011F RID: 287 RVA: 0x000436F0 File Offset: 0x000414F0
	public static method __m2mep@?L_OsGetLastError@@$$FYAHH@Z;

	// Token: 0x04000120 RID: 288 RVA: 0x000436E0 File Offset: 0x000414E0
	public static method __m2mep@?L_ResampleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000121 RID: 289 RVA: 0x000436D0 File Offset: 0x000414D0
	public static method __m2mep@?L_ResampleBitmapInt@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000122 RID: 290 RVA: 0x000436C0 File Offset: 0x000414C0
	public static method __m2mep@?L_BicubicResampleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000123 RID: 291 RVA: 0x000436B0 File Offset: 0x000414B0
	public static method __m2mep@?L_BicubicResampleBitmapInt@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000124 RID: 292 RVA: 0x000436A0 File Offset: 0x000414A0
	public static method __m2mep@?L_RotateBuffer90@@$$FYAHPEAE0HIII@Z;

	// Token: 0x04000125 RID: 293 RVA: 0x00043690 File Offset: 0x00041490
	public static method __m2mep@?L_RotateBuffer180@@$$FYAHPEAE0III@Z;

	// Token: 0x04000126 RID: 294 RVA: 0x00043680 File Offset: 0x00041480
	public static method __m2mep@?L_TrimBitmapHeap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000127 RID: 295 RVA: 0x00043670 File Offset: 0x00041470
	public static method __m2mep@?L_SetDefaultXResolution@@$$FYAHH@Z;

	// Token: 0x04000128 RID: 296 RVA: 0x00043660 File Offset: 0x00041460
	public static method __m2mep@?L_SetDefaultYResolution@@$$FYAHH@Z;

	// Token: 0x04000129 RID: 297 RVA: 0x00043650 File Offset: 0x00041450
	public static method __m2mep@?L_SetPaletteEntries@@$$FYAIPEAUHPALETTE__@@IIPEAUtagRGBQUAD@@@Z;

	// Token: 0x0400012A RID: 298 RVA: 0x00043640 File Offset: 0x00041440
	public static method __m2mep@?L_SinValue@@$$FYAHH@Z;

	// Token: 0x0400012B RID: 299 RVA: 0x00043630 File Offset: 0x00041430
	public static method __m2mep@?L_SQRT@@$$FYAII@Z;

	// Token: 0x0400012C RID: 300 RVA: 0x00043620 File Offset: 0x00041420
	public static method __m2mep@?L_StartDitheringExt@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@IHPEAI@Z;

	// Token: 0x0400012D RID: 301 RVA: 0x00043610 File Offset: 0x00041410
	public static method __m2mep@?L_ReverseGetResizedScanLine@@$$FYAXHIHHHHPEAE0HHH@Z;

	// Token: 0x0400012E RID: 302 RVA: 0x00043600 File Offset: 0x00041400
	public static method __m2mep@?L_GetResizedScanLine@@$$FYAXHIHHHHPEAE0HHH@Z;

	// Token: 0x0400012F RID: 303 RVA: 0x000435F0 File Offset: 0x000413F0
	public static method __m2mep@?L_IsGrayScalePalette@@$$FYAHPEAUtagRGBQUAD@@I@Z;

	// Token: 0x04000130 RID: 304 RVA: 0x000435E0 File Offset: 0x000413E0
	public static method __m2mep@?L_RotateBitmap90@@$$FYAHPEAU_BITMAPHANDLE@@HHH@Z;

	// Token: 0x04000131 RID: 305 RVA: 0x000435D0 File Offset: 0x000413D0
	public static method __m2mep@?L_GetDefaultDithering@@$$FYAIXZ;

	// Token: 0x04000132 RID: 306 RVA: 0x000435C0 File Offset: 0x000413C0
	public static method __m2mep@?L_StartRedirectToBuffer@@$$FYAHPEAPEAXPEAPEAUL_HFILE__@@IPEAE_K@Z;

	// Token: 0x04000133 RID: 307 RVA: 0x000435B0 File Offset: 0x000413B0
	public static method __m2mep@?L_StopRedirectToBuffer@@$$FYAHPEAXPEAPEAEPEA_K@Z;

	// Token: 0x04000134 RID: 308 RVA: 0x000435A0 File Offset: 0x000413A0
	public static method __m2mep@?L_UpdateBitmapSize@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000135 RID: 309 RVA: 0x00043590 File Offset: 0x00041390
	public static method __m2mep@?L_CreateBitmapListOptPal@@$$FYAHPEAUHBITMAPLIST__@@PEAUtagRGBQUAD@@PEAIPEAPEAIPEAH@Z;

	// Token: 0x04000136 RID: 310 RVA: 0x00043580 File Offset: 0x00041380
	public static method __m2mep@?L_TlsAlloc@@$$FYAIXZ;

	// Token: 0x04000137 RID: 311 RVA: 0x00043570 File Offset: 0x00041370
	public static method __m2mep@?L_TlsSetValue@@$$FYAHIPEAX@Z;

	// Token: 0x04000138 RID: 312 RVA: 0x00043560 File Offset: 0x00041360
	public static method __m2mep@?L_TlsGetValue@@$$FYAPEAXI@Z;

	// Token: 0x04000139 RID: 313 RVA: 0x00043550 File Offset: 0x00041350
	public static method __m2mep@?L_TlsFree@@$$FYAHI@Z;

	// Token: 0x0400013A RID: 314 RVA: 0x00043540 File Offset: 0x00041340
	public static method __m2mep@?L_DeleteLeadRgn@@$$FYAHPEAX@Z;

	// Token: 0x0400013B RID: 315 RVA: 0x00043530 File Offset: 0x00041330
	public static method __m2mep@?L_KrnSizeBitmapRgn@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x0400013C RID: 316 RVA: 0x00043520 File Offset: 0x00041320
	public static method __m2mep@?L_GetDisDispatch@@$$FYAHPEAX@Z;

	// Token: 0x0400013D RID: 317 RVA: 0x00043510 File Offset: 0x00041310
	public static method __m2mep@?L_SetDisDispatch@@$$FYAHPEAX@Z;

	// Token: 0x0400013E RID: 318 RVA: 0x00043500 File Offset: 0x00041300
	public static method __m2mep@?L_ResetDisDispatch@@$$FYAXXZ;

	// Token: 0x0400013F RID: 319 RVA: 0x000434F0 File Offset: 0x000412F0
	public static method __m2mep@?L_SetRowAlphaValues@@$$FYAXHPEAEIG@Z;

	// Token: 0x04000140 RID: 320 RVA: 0x000434E0 File Offset: 0x000412E0
	public static method __m2mep@?L_ConvertToPremultipliedAlpha@@$$FYAXHPEAEI@Z;

	// Token: 0x04000141 RID: 321 RVA: 0x000434D0 File Offset: 0x000412D0
	public static method __m2mep@?L_ConvertFromPremultipliedAlpha@@$$FYAXHPEAEI@Z;

	// Token: 0x04000142 RID: 322 RVA: 0x000434C0 File Offset: 0x000412C0
	public static method __m2mep@?L_AccessBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000143 RID: 323 RVA: 0x000434B0 File Offset: 0x000412B0
	public static method __m2mep@?L_AllocateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000144 RID: 324 RVA: 0x000434A0 File Offset: 0x000412A0
	public static method __m2mep@?L_ChangeBitmapHeight@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000145 RID: 325 RVA: 0x00043490 File Offset: 0x00041290
	public static method __m2mep@?L_ChangeBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@0IH@Z;

	// Token: 0x04000146 RID: 326 RVA: 0x00043480 File Offset: 0x00041280
	public static method __m2mep@?L_ChangeFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x04000147 RID: 327 RVA: 0x00043470 File Offset: 0x00041270
	public static method __m2mep@?L_ChangeToDIB@@$$FYAPEAXPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000148 RID: 328 RVA: 0x00043460 File Offset: 0x00041260
	public static method __m2mep@?L_ClearBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000149 RID: 329 RVA: 0x00043450 File Offset: 0x00041250
	public static method __m2mep@?L_ClearNegativePixels@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400014A RID: 330 RVA: 0x00043440 File Offset: 0x00041240
	public static method __m2mep@?L_ColorResBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0IHIPEAUtagRGBQUAD@@PEAUHPALETTE__@@IP6AH0PEAEHPEAX@Z4@Z;

	// Token: 0x0400014B RID: 331 RVA: 0x00043430 File Offset: 0x00041230
	public static method __m2mep@?L_ColorResBitmapList@@$$FYAHPEAUHBITMAPLIST__@@HIPEAUtagRGBQUAD@@PEAUHPALETTE__@@I@Z;

	// Token: 0x0400014C RID: 332 RVA: 0x00043420 File Offset: 0x00041220
	public static method __m2mep@?L_ColorResBitmapListExt@@$$FYAHPEAUHBITMAPLIST__@@HIPEAUtagRGBQUAD@@PEAUHPALETTE__@@IP6AHPEAU_BITMAPHANDLE@@PEAEIIHPEAX@Z5@Z;

	// Token: 0x0400014D RID: 333 RVA: 0x00043410 File Offset: 0x00041210
	public static method __m2mep@?L_CompressRow@@$$FYAHPEAGPEAEHH@Z;

	// Token: 0x0400014E RID: 334 RVA: 0x00043400 File Offset: 0x00041200
	public static method __m2mep@?L_CompressRows@@$$FYAHPEAGPEAEII@Z;

	// Token: 0x0400014F RID: 335 RVA: 0x000433F0 File Offset: 0x000411F0
	public static method __m2mep@?L_ConvertBuffer@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1@Z;

	// Token: 0x04000150 RID: 336 RVA: 0x000433E0 File Offset: 0x000411E0
	public static method __m2mep@?L_ConvertBufferExt@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1IHH@Z;

	// Token: 0x04000151 RID: 337 RVA: 0x000433D0 File Offset: 0x000411D0
	public static method __m2mep@?L_ConvertBufferExt2@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1PEAUtagL_RGBQUAD16@@2IHH@Z;

	// Token: 0x04000152 RID: 338 RVA: 0x000433C0 File Offset: 0x000411C0
	public static method __m2mep@?L_ConvertBufferExt3@@$$FYAHPEAEHHHHHPEAUtagRGBQUAD@@1PEAUtagL_RGBQUAD16@@2IHHK@Z;

	// Token: 0x04000153 RID: 339 RVA: 0x000433B0 File Offset: 0x000411B0
	public static method __m2mep@?L_ConvertFromDIB@@$$FYAHPEAU_BITMAPHANDLE@@IPEAUtagBITMAPINFO@@PEAE@Z;

	// Token: 0x04000154 RID: 340 RVA: 0x000433A0 File Offset: 0x000411A0
	public static method __m2mep@?L_ConvertToDIB@@$$FYAPEAXPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000155 RID: 341 RVA: 0x00043390 File Offset: 0x00041190
	public static method __m2mep@?L_CopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000156 RID: 342 RVA: 0x00043380 File Offset: 0x00041180
	public static method __m2mep@?L_CopyBitmap2@@$$FYAHPEAU_BITMAPHANDLE@@0II@Z;

	// Token: 0x04000157 RID: 343 RVA: 0x00043370 File Offset: 0x00041170
	public static method __m2mep@?L_CopyBitmapData@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x04000158 RID: 344 RVA: 0x00043360 File Offset: 0x00041160
	public static method __m2mep@?L_CopyBitmapHandle@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000159 RID: 345 RVA: 0x00043350 File Offset: 0x00041150
	public static method __m2mep@?L_CopyBitmapListItems@@$$FYAHPEAPEAUHBITMAPLIST__@@PEAU1@II@Z;

	// Token: 0x0400015A RID: 346 RVA: 0x00043340 File Offset: 0x00041140
	public static method __m2mep@?L_CopyBitmapRect@@$$FYAHPEAU_BITMAPHANDLE@@0IHHII@Z;

	// Token: 0x0400015B RID: 347 RVA: 0x00043330 File Offset: 0x00041130
	public static method __m2mep@?L_CopyBitmapRect2@@$$FYAHPEAU_BITMAPHANDLE@@0IHHIII@Z;

	// Token: 0x0400015C RID: 348 RVA: 0x00043320 File Offset: 0x00041120
	public static method __m2mep@?L_CreateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IIIIIIPEAUtagRGBQUAD@@IPEAE_K@Z;

	// Token: 0x0400015D RID: 349 RVA: 0x00043310 File Offset: 0x00041110
	public static method __m2mep@?L_VersionInfo@@$$FYAHPEAU_VERSIONINFO@@I@Z;

	// Token: 0x0400015E RID: 350 RVA: 0x00043300 File Offset: 0x00041100
	public static method __m2mep@?L_CreateBitmapList@@$$FYAHPEAPEAUHBITMAPLIST__@@@Z;

	// Token: 0x0400015F RID: 351 RVA: 0x000432F0 File Offset: 0x000410F0
	public static method __m2mep@?L_CreateUserMatchTable@@$$FYAPEAIPEAUtagRGBQUAD@@I@Z;

	// Token: 0x04000160 RID: 352 RVA: 0x000432E0 File Offset: 0x000410E0
	public static method __m2mep@?L_DefaultDithering@@$$FYAHI@Z;

	// Token: 0x04000161 RID: 353 RVA: 0x000432D0 File Offset: 0x000410D0
	public static method __m2mep@?L_DeleteBitmapListItems@@$$FYAHPEAUHBITMAPLIST__@@II@Z;

	// Token: 0x04000162 RID: 354 RVA: 0x000432C0 File Offset: 0x000410C0
	public static method __m2mep@?L_DestroyBitmapList@@$$FYAHPEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000163 RID: 355 RVA: 0x000432B0 File Offset: 0x000410B0
	public static method __m2mep@?L_DitherLine@@$$FYAHPEAU_BITMAPHANDLE@@PEAE1@Z;

	// Token: 0x04000164 RID: 356 RVA: 0x000432A0 File Offset: 0x000410A0
	public static method __m2mep@?L_CopyBitmapPalette@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x04000165 RID: 357 RVA: 0x00043290 File Offset: 0x00041090
	public static method __m2mep@?L_DupBitmapPalette@@$$FYAPEAUHPALETTE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000166 RID: 358 RVA: 0x00043280 File Offset: 0x00041080
	public static method __m2mep@?L_DupPalette@@$$FYAPEAUHPALETTE__@@PEAU1@@Z;

	// Token: 0x04000167 RID: 359 RVA: 0x00043270 File Offset: 0x00041070
	public static method __m2mep@?L_ExpandRow@@$$FYAHPEAGPEAEIH@Z;

	// Token: 0x04000168 RID: 360 RVA: 0x00043260 File Offset: 0x00041060
	public static method __m2mep@?L_ExpandRows@@$$FYAHPEAGPEAEII@Z;

	// Token: 0x04000169 RID: 361 RVA: 0x00043250 File Offset: 0x00041050
	public static method __m2mep@?L_FillBitmap@@$$FYAHPEAU_BITMAPHANDLE@@K@Z;

	// Token: 0x0400016A RID: 362 RVA: 0x00043240 File Offset: 0x00041040
	public static method __m2mep@?L_FillBitmap2@@$$FYAHPEAU_BITMAPHANDLE@@KE@Z;

	// Token: 0x0400016B RID: 363 RVA: 0x00043230 File Offset: 0x00041030
	public static method __m2mep@?L_FlipBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400016C RID: 364 RVA: 0x00043220 File Offset: 0x00041020
	public static method __m2mep@?L_FreeBitmap@@$$FYAXPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400016D RID: 365 RVA: 0x00043210 File Offset: 0x00041010
	public static method __m2mep@?L_FreeUserMatchTable@@$$FYAHPEAI@Z;

	// Token: 0x0400016E RID: 366 RVA: 0x00043200 File Offset: 0x00041000
	public static method __m2mep@?L_GetBitmapColors@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@@Z;

	// Token: 0x0400016F RID: 367 RVA: 0x000431F0 File Offset: 0x00040FF0
	public static method __m2mep@?L_GetBitmapListCount@@$$FYAHPEAUHBITMAPLIST__@@PEAI@Z;

	// Token: 0x04000170 RID: 368 RVA: 0x000431E0 File Offset: 0x00040FE0
	public static method __m2mep@?L_GetBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000171 RID: 369 RVA: 0x000431D0 File Offset: 0x00040FD0
	public static method __m2mep@?L_GetBitmapRow@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEH_K@Z;

	// Token: 0x04000172 RID: 370 RVA: 0x000431C0 File Offset: 0x00040FC0
	public static method __m2mep@?L_GetBitmapRowCol@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEHH_K@Z;

	// Token: 0x04000173 RID: 371 RVA: 0x000431B0 File Offset: 0x00040FB0
	public static method __m2mep@?L_GetBitmapRowColCompressed@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEPEAGHH_K@Z;

	// Token: 0x04000174 RID: 372 RVA: 0x000431A0 File Offset: 0x00040FA0
	public static method __m2mep@?L_GetBitmapRowCompressed@@$$FYAHPEAU_BITMAPHANDLE@@PEAEPEAGII@Z;

	// Token: 0x04000175 RID: 373 RVA: 0x00043190 File Offset: 0x00040F90
	public static method __m2mep@?L_GetFixedPalette@@$$FYAHPEAUtagRGBQUAD@@H@Z;

	// Token: 0x04000176 RID: 374 RVA: 0x00043180 File Offset: 0x00040F80
	public static method __m2mep@?L_GetPixelColor@@$$FYAKPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000177 RID: 375 RVA: 0x00043170 File Offset: 0x00040F70
	public static method __m2mep@?L_GetStatusCallBack@@$$FYAP6AHHPEAX@ZPEAPEAX@Z;

	// Token: 0x04000178 RID: 376 RVA: 0x00043160 File Offset: 0x00040F60
	public static method __m2mep@?L_SetStatusCallBack@@$$FYAXP6AHHPEAX@Z0PEAP6AHH0@ZPEAPEAX@Z;

	// Token: 0x04000179 RID: 377 RVA: 0x00043150 File Offset: 0x00040F50
	public static method __m2mep@?L_SetAllocateBitmapCallback@@$$FYAXP6AHPEAU_ALLOCATEBITMAPCALLBACKDATA@@PEAX@Z1PEAP6AH01@ZPEAPEAX@Z;

	// Token: 0x0400017A RID: 378 RVA: 0x00043140 File Offset: 0x00040F40
	public static method __m2mep@?L_GetCopyStatusCallBack@@$$FYAP6AHHPEAX@ZPEAPEAX@Z;

	// Token: 0x0400017B RID: 379 RVA: 0x00043130 File Offset: 0x00040F30
	public static method __m2mep@?L_SetCopyStatusCallBack@@$$FYAXP6AHHPEAX@Z0PEAP6AHH0@ZPEAPEAX@Z;

	// Token: 0x0400017C RID: 380 RVA: 0x00043120 File Offset: 0x00040F20
	public static method __m2mep@?L_Gray32To16@@$$FYAXHPEAIPEAGIH_J2@Z;

	// Token: 0x0400017D RID: 381 RVA: 0x00043110 File Offset: 0x00040F10
	public static method __m2mep@?L_Gray32To8@@$$FYAXHPEAIPEAEIH_J2@Z;

	// Token: 0x0400017E RID: 382 RVA: 0x00043100 File Offset: 0x00040F00
	public static method __m2mep@?L_GrayScaleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400017F RID: 383 RVA: 0x000430F0 File Offset: 0x00040EF0
	public static method __m2mep@?L_InitBitmap@@$$FYAHPEAU_BITMAPHANDLE@@IHHH@Z;

	// Token: 0x04000180 RID: 384 RVA: 0x000430E0 File Offset: 0x00040EE0
	public static method __m2mep@?L_InsertBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000181 RID: 385 RVA: 0x000430D0 File Offset: 0x00040ED0
	public static method __m2mep@?L_IsGrayScaleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000182 RID: 386 RVA: 0x000430C0 File Offset: 0x00040EC0
	public static method __m2mep@?L_IsSupportLocked@@$$FYAHI@Z;

	// Token: 0x04000183 RID: 387 RVA: 0x000430B0 File Offset: 0x00040EB0
	public static method __m2mep@?L_PointFromBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAH1@Z;

	// Token: 0x04000184 RID: 388 RVA: 0x000430A0 File Offset: 0x00040EA0
	public static method __m2mep@?L_PointToBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAH1@Z;

	// Token: 0x04000185 RID: 389 RVA: 0x00043090 File Offset: 0x00040E90
	public static method __m2mep@?L_PutBitmapColors@@$$FYAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@@Z;

	// Token: 0x04000186 RID: 390 RVA: 0x00043080 File Offset: 0x00040E80
	public static method __m2mep@?L_PutBitmapRow@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEH_K@Z;

	// Token: 0x04000187 RID: 391 RVA: 0x00043070 File Offset: 0x00040E70
	public static method __m2mep@?L_PutBitmapRowCol@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEHH_K@Z;

	// Token: 0x04000188 RID: 392 RVA: 0x00043060 File Offset: 0x00040E60
	public static method __m2mep@?L_PutBitmapRowColCompressed@@$$FYA_JPEAU_BITMAPHANDLE@@PEAEPEAGHHI@Z;

	// Token: 0x04000189 RID: 393 RVA: 0x00043050 File Offset: 0x00040E50
	public static method __m2mep@?L_PutBitmapRowCompressed@@$$FYAHPEAU_BITMAPHANDLE@@PEAEPEAGII@Z;

	// Token: 0x0400018A RID: 394 RVA: 0x00043040 File Offset: 0x00040E40
	public static method __m2mep@?L_PutPixelColor@@$$FYAHPEAU_BITMAPHANDLE@@HHK@Z;

	// Token: 0x0400018B RID: 395 RVA: 0x00043030 File Offset: 0x00040E30
	public static method __m2mep@?L_RectFromBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAUtagRECT@@@Z;

	// Token: 0x0400018C RID: 396 RVA: 0x00043020 File Offset: 0x00040E20
	public static method __m2mep@?L_RectToBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HPEAUtagRECT@@@Z;

	// Token: 0x0400018D RID: 397 RVA: 0x00043010 File Offset: 0x00040E10
	public static method __m2mep@?L_RedirectIO@@$$FYAXP6APEAUL_HFILE__@@PEA_WHHPEAX@ZP6AIPEAU1@PEAEI1@Z5P6A_J3_JH1@ZP6AH31@Z1@Z;

	// Token: 0x0400018E RID: 398 RVA: 0x00043000 File Offset: 0x00040E00
	public static method __m2mep@?L_ReleaseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400018F RID: 399 RVA: 0x00042FF0 File Offset: 0x00040DF0
	public static method __m2mep@?L_RemoveBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000190 RID: 400 RVA: 0x00042FE0 File Offset: 0x00040DE0
	public static method __m2mep@?L_ReplaceBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@1I@Z;

	// Token: 0x04000191 RID: 401 RVA: 0x00042FD0 File Offset: 0x00040DD0
	public static method __m2mep@?L_Resize@@$$FYAHPEAEHHPEAH1PEAX@Z;

	// Token: 0x04000192 RID: 402 RVA: 0x00042FC0 File Offset: 0x00040DC0
	public static method __m2mep@?L_ResizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000193 RID: 403 RVA: 0x00042FB0 File Offset: 0x00040DB0
	public static method __m2mep@?L_ReverseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000194 RID: 404 RVA: 0x00042FA0 File Offset: 0x00040DA0
	public static method __m2mep@?L_RotateBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HIK@Z;

	// Token: 0x04000195 RID: 405 RVA: 0x00042F90 File Offset: 0x00040D90
	public static method __m2mep@?L_RotateBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000196 RID: 406 RVA: 0x00042F80 File Offset: 0x00040D80
	public static method __m2mep@?L_SetBitmapDataPointer@@$$FYAHPEAU_BITMAPHANDLE@@PEAE_K@Z;

	// Token: 0x04000197 RID: 407 RVA: 0x00042F70 File Offset: 0x00040D70
	public static method __m2mep@?L_SetBitmapListItem@@$$FYAHPEAUHBITMAPLIST__@@IPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000198 RID: 408 RVA: 0x00042F60 File Offset: 0x00040D60
	public static method __m2mep@?L_SetUserMatchTable@@$$FYAPEAIPEAI@Z;

	// Token: 0x04000199 RID: 409 RVA: 0x00042F50 File Offset: 0x00040D50
	public static method __m2mep@?L_SizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHI@Z;

	// Token: 0x0400019A RID: 410 RVA: 0x00042F40 File Offset: 0x00040D40
	public static method __m2mep@?L_StartDithering@@$$FYAHPEAU_BITMAPHANDLE@@PEAUtagRGBQUAD@@I@Z;

	// Token: 0x0400019B RID: 411 RVA: 0x00042F30 File Offset: 0x00040D30
	public static method __m2mep@?L_StartResize@@$$FYAHHHHHPEAPEAX@Z;

	// Token: 0x0400019C RID: 412 RVA: 0x00042F20 File Offset: 0x00040D20
	public static method __m2mep@?L_StopDithering@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400019D RID: 413 RVA: 0x00042F10 File Offset: 0x00040D10
	public static method __m2mep@?L_StopResize@@$$FYAHPEAX@Z;

	// Token: 0x0400019E RID: 414 RVA: 0x00042F00 File Offset: 0x00040D00
	public static method __m2mep@?L_TranslateBitmapColor@@$$FYAKPEAU_BITMAPHANDLE@@0K@Z;

	// Token: 0x0400019F RID: 415 RVA: 0x00042EF0 File Offset: 0x00040CF0
	public static method __m2mep@?L_ToggleBitmapCompression@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A0 RID: 416 RVA: 0x00042EE0 File Offset: 0x00040CE0
	public static method __m2mep@?L_TrimBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHII@Z;

	// Token: 0x040001A1 RID: 417 RVA: 0x00042ED0 File Offset: 0x00040CD0
	public static method __m2mep@?L_SetLicenseFile@@$$FYAHPEA_W0@Z;

	// Token: 0x040001A2 RID: 418 RVA: 0x00042EC0 File Offset: 0x00040CC0
	public static method __m2mep@?L_SetLicenseBuffer@@$$FYAHPEAE_JPEA_W@Z;

	// Token: 0x040001A3 RID: 419 RVA: 0x00042EB0 File Offset: 0x00040CB0
	public static method __m2mep@?L_KernelHasExpired@@$$FYAHXZ;

	// Token: 0x040001A4 RID: 420 RVA: 0x00042EA0 File Offset: 0x00040CA0
	public static method __m2mep@?L_IntInitLEADTOOLSData@@$$J0YAHPEAH00H@Z;

	// Token: 0x040001A5 RID: 421 RVA: 0x00042E90 File Offset: 0x00040C90
	public static method __m2mep@?L_FlipBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A6 RID: 422 RVA: 0x00042E80 File Offset: 0x00040C80
	public static method __m2mep@?L_ReverseBitmapViewPerspective@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001A7 RID: 423 RVA: 0x00042E70 File Offset: 0x00040C70
	public static method __m2mep@?L_StartResizeBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAX@Z;

	// Token: 0x040001A8 RID: 424 RVA: 0x00042E60 File Offset: 0x00040C60
	public static method __m2mep@?L_GetResizedRowCol@@$$FYAHPEAXPEAEHH_K@Z;

	// Token: 0x040001A9 RID: 425 RVA: 0x00042E50 File Offset: 0x00040C50
	public static method __m2mep@?L_StopResizeBitmap@@$$FYAHPEAX@Z;

	// Token: 0x040001AA RID: 426 RVA: 0x00042E40 File Offset: 0x00040C40
	public static method __m2mep@?L_MoveBitmapListItems@@$$FYAHPEAPEAUHBITMAPLIST__@@PEAU1@II@Z;

	// Token: 0x040001AB RID: 427 RVA: 0x00042E30 File Offset: 0x00040C30
	public static method __m2mep@?L_ChangeBitmapCompression@@$$FYAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001AC RID: 428 RVA: 0x00042E20 File Offset: 0x00040C20
	public static method __m2mep@?L_GetPixelData@@$$FYAHPEAU_BITMAPHANDLE@@PEAXHH_K@Z;

	// Token: 0x040001AD RID: 429 RVA: 0x00042E10 File Offset: 0x00040C10
	public static method __m2mep@?L_PutPixelData@@$$FYAHPEAU_BITMAPHANDLE@@PEAXHH_K@Z;

	// Token: 0x040001AE RID: 430 RVA: 0x00042E00 File Offset: 0x00040C00
	public static method __m2mep@?L_SetDefaultMemoryType@@$$FYAHI@Z;

	// Token: 0x040001AF RID: 431 RVA: 0x00042DF0 File Offset: 0x00040BF0
	public static method __m2mep@?L_GetDefaultMemoryType@@$$FYAHPEAI@Z;

	// Token: 0x040001B0 RID: 432 RVA: 0x00042DE0 File Offset: 0x00040BE0
	public static method __m2mep@?L_SetMemoryThresholds@@$$FYAHH_J0HHI@Z;

	// Token: 0x040001B1 RID: 433 RVA: 0x00042DD0 File Offset: 0x00040BD0
	public static method __m2mep@?L_GetMemoryThresholds@@$$FYAXPEAHPEA_J100@Z;

	// Token: 0x040001B2 RID: 434 RVA: 0x00042DC0 File Offset: 0x00040BC0
	public static method __m2mep@?L_SetBitmapMemoryInfo@@$$FYAHPEAU_BITMAPHANDLE@@I_JIIIII@Z;

	// Token: 0x040001B3 RID: 435 RVA: 0x00042DB0 File Offset: 0x00040BB0
	public static method __m2mep@?L_GetBitmapMemoryInfo@@$$FYAHPEAU_BITMAPHANDLE@@PEAIPEA_J1111@Z;

	// Token: 0x040001B4 RID: 436 RVA: 0x00042DA0 File Offset: 0x00040BA0
	public static method __m2mep@?L_SetTempDirectory@@$$FYAHPEA_W@Z;

	// Token: 0x040001B5 RID: 437 RVA: 0x00042D90 File Offset: 0x00040B90
	public static method __m2mep@?L_GetTempDirectory@@$$FYAHPEA_W_K@Z;

	// Token: 0x040001B6 RID: 438 RVA: 0x00042D80 File Offset: 0x00040B80
	public static method __m2mep@?L_SetBitmapPalette@@$$FYAHPEAU_BITMAPHANDLE@@PEAUHPALETTE__@@@Z;

	// Token: 0x040001B7 RID: 439 RVA: 0x00042D70 File Offset: 0x00040B70
	public static method __m2mep@?L_ScrambleBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHHHII@Z;

	// Token: 0x040001B8 RID: 440 RVA: 0x00042D60 File Offset: 0x00040B60
	public static method __m2mep@?L_CombineBitmapWarp@@$$FYAHPEAU_BITMAPHANDLE@@QEAUtagPOINT@@0U2@HHI@Z;

	// Token: 0x040001B9 RID: 441 RVA: 0x00042D50 File Offset: 0x00040B50
	public static method __m2mep@?L_SetOverlayBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H0I@Z;

	// Token: 0x040001BA RID: 442 RVA: 0x00042D40 File Offset: 0x00040B40
	public static method __m2mep@?L_GetOverlayBitmap@@$$FYAHPEAU_BITMAPHANDLE@@H0II@Z;

	// Token: 0x040001BB RID: 443 RVA: 0x00042D30 File Offset: 0x00040B30
	public static method __m2mep@?L_SetOverlayAttributes@@$$FYAHPEAU_BITMAPHANDLE@@HPEAU_OVERLAYATTRIBUTES@@I@Z;

	// Token: 0x040001BC RID: 444 RVA: 0x00042D20 File Offset: 0x00040B20
	public static method __m2mep@?L_GetOverlayAttributes@@$$FYAHPEAU_BITMAPHANDLE@@HPEAU_OVERLAYATTRIBUTES@@II@Z;

	// Token: 0x040001BD RID: 445 RVA: 0x00042D10 File Offset: 0x00040B10
	public static method __m2mep@?L_UpdateBitmapOverlayBits@@$$FYAHPEAU_BITMAPHANDLE@@HI@Z;

	// Token: 0x040001BE RID: 446 RVA: 0x00042D00 File Offset: 0x00040B00
	public static method __m2mep@?L_GetOverlayCount@@$$FYAHPEAU_BITMAPHANDLE@@PEAII@Z;

	// Token: 0x040001BF RID: 447 RVA: 0x00042CF0 File Offset: 0x00040AF0
	public static method __m2mep@?L_CreateLeadDC@@$$FYAPEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001C0 RID: 448 RVA: 0x00042CE0 File Offset: 0x00040AE0
	public static method __m2mep@?L_DeleteLeadDC@@$$FYAHPEAUHDC__@@@Z;

	// Token: 0x040001C1 RID: 449 RVA: 0x00042CD0 File Offset: 0x00040AD0
	public static method __m2mep@?L_GetBitmapAlpha@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001C2 RID: 450 RVA: 0x00042CC0 File Offset: 0x00040AC0
	public static method __m2mep@?L_SetBitmapAlpha@@$$FYAHPEAU_BITMAPHANDLE@@0@Z;

	// Token: 0x040001C3 RID: 451 RVA: 0x00042CB0 File Offset: 0x00040AB0
	public static method __m2mep@?L_SetBitmapAlphaValues@@$$FYAHPEAU_BITMAPHANDLE@@G@Z;

	// Token: 0x040001C4 RID: 452 RVA: 0x00042CA0 File Offset: 0x00040AA0
	public static method __m2mep@?L_ShearBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HHK@Z;

	// Token: 0x040001C5 RID: 453 RVA: 0x00042C90 File Offset: 0x00040A90
	public static method __m2mep@?L_HasExpired@@$$FYAHXZ;

	// Token: 0x040001C6 RID: 454 RVA: 0x00042C80 File Offset: 0x00040A80
	public static method __m2mep@?L_SkipPath@@$$FYAPEB_WPEB_W@Z;

	// Token: 0x040001C7 RID: 455 RVA: 0x00042C70 File Offset: 0x00040A70
	public static method __m2mep@?L_IsMissingFile@@$$FYAHPEB_W@Z;

	// Token: 0x040001C8 RID: 456 RVA: 0x00042C60 File Offset: 0x00040A60
	public static method __m2mep@?L_CombineBitmapKrn@@$$FYAHPEAU_BITMAPHANDLE@@HHHH0HHI@Z;

	// Token: 0x040001C9 RID: 457 RVA: 0x00042C50 File Offset: 0x00040A50
	public static method __m2mep@?L_IntGetMinMaxValGray@@$$FYAHPEAU_BITMAPHANDLE@@PEA_J1@Z;

	// Token: 0x040001CA RID: 458 RVA: 0x00042C40 File Offset: 0x00040A40
	public static method __m2mep@?L_IntCheckShutdown@@$$FYAHXZ;

	// Token: 0x040001CB RID: 459 RVA: 0x00042C30 File Offset: 0x00040A30
	public static method __m2mep@?L_IntShutdown2@@$$FYAXI@Z;

	// Token: 0x040001CC RID: 460 RVA: 0x00042C20 File Offset: 0x00040A20
	public static method __m2mep@?L_AllocHugeMemory@@$$FYAPEAUtagHugeMemoryHandle@@I@Z;

	// Token: 0x040001CD RID: 461 RVA: 0x00042C10 File Offset: 0x00040A10
	public static method __m2mep@?L_FreeHugeMemory@@$$FYAXPEAUtagHugeMemoryHandle@@@Z;

	// Token: 0x040001CE RID: 462 RVA: 0x00042C00 File Offset: 0x00040A00
	public static method __m2mep@?L_AccessHugeMemory@@$$FYAHPEAUtagHugeMemoryHandle@@PEAPEAXII@Z;

	// Token: 0x040001CF RID: 463 RVA: 0x00042BF0 File Offset: 0x000409F0
	public static method __m2mep@?L_ZeroHugeMemory@@$$FYAHPEAUtagHugeMemoryHandle@@II@Z;

	// Token: 0x040001D0 RID: 464 RVA: 0x00042BE0 File Offset: 0x000409E0
	public static method __m2mep@?L_DuplicateLUT@@$$FYAHPEFAPEAUtagRGBQUAD@@PEFAIPEFAPEAUtagL_RGBQUAD16@@1I@Z;

	// Token: 0x040001D1 RID: 465 RVA: 0x00042BD0 File Offset: 0x000409D0
	public static method __m2mep@?L_IsBitmapLUTLengthValid@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001D2 RID: 466 RVA: 0x00042BC0 File Offset: 0x000409C0
	public static method __m2mep@?L_GetLUT16@@$$FYAPEAUtagL_RGBQUAD16@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001D3 RID: 467 RVA: 0x00042BB0 File Offset: 0x000409B0
	public static method __m2mep@?L_BitmapHasMeaningfulAlpha@@$$FYAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001D4 RID: 468 RVA: 0x00042BA0 File Offset: 0x000409A0
	public static method __m2mep@?L_IntBeginCopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@0IPEAI@Z;

	// Token: 0x040001D5 RID: 469 RVA: 0x00042B90 File Offset: 0x00040990
	public static method __m2mep@?L_IntEndCopyBitmap@@$$FYAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x040001D6 RID: 470 RVA: 0x00042B80 File Offset: 0x00040980
	public static method __m2mep@?L_IntCopyBitmapAccess@@$$FYAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001D7 RID: 471 RVA: 0x00042B70 File Offset: 0x00040970
	public static method __m2mep@?L_IntAccessBitmap@@$$FYAHPEAU_BITMAPHANDLE@@PEAH@Z;

	// Token: 0x040001D8 RID: 472 RVA: 0x00042B60 File Offset: 0x00040960
	public static method __m2mep@?L_IntReleaseBitmap@@$$FYAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x040001D9 RID: 473 RVA: 0x00042B50 File Offset: 0x00040950
	public static method __m2mep@?L_StartResizeBitmap2@@$$J0YAHPEAU_BITMAPHANDLE@@HHHPEAUtagRGBQUAD@@HIP6AH0PEAEHH_KPEAX@Z4PEAPEAXHH@Z;

	// Token: 0x040001DA RID: 474 RVA: 0x00042B40 File Offset: 0x00040940
	public static method __m2mep@?L_InitBitmapWithCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@IHHHQEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DB RID: 475 RVA: 0x00042B30 File Offset: 0x00040930
	public static method __m2mep@?L_CreateBitmapWithCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@IIIIIIPEAUtagRGBQUAD@@IPEAE_KQEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DC RID: 476 RVA: 0x00042B20 File Offset: 0x00040920
	public static method __m2mep@?L_SetBitmapDataCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@QEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DD RID: 477 RVA: 0x00042B10 File Offset: 0x00040910
	public static method __m2mep@?L_GetBitmapDataCallbacks@@$$FYAHPEAU_BITMAPHANDLE@@PEAPEAU_BITMAPHANDLEDATACALLBACKS@@@Z;

	// Token: 0x040001DE RID: 478 RVA: 0x00042B00 File Offset: 0x00040900
	public static method __m2mep@?L_IntResizeBitmap@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x040001DF RID: 479 RVA: 0x00042AF0 File Offset: 0x000408F0
	public static method __m2mep@?L_PadPixelData@@$$J0YAHPEAEHHHHH@Z;

	// Token: 0x040001E0 RID: 480 RVA: 0x00042AE0 File Offset: 0x000408E0
	public static method __m2mep@?L_WriteEvent@@$$J0YAXPEB_WW4L_EVENT_LEVEL@@@Z;

	// Token: 0x040001E1 RID: 481 RVA: 0x00042AD0 File Offset: 0x000408D0
	public static method __m2mep@?L_CopyMetaBitmap@@$$J0YAHPEAU_METABITMAP@@0@Z;

	// Token: 0x040001E2 RID: 482 RVA: 0x00042AC0 File Offset: 0x000408C0
	public static method __m2mep@?L_CopyMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU1@H@Z;

	// Token: 0x040001E3 RID: 483 RVA: 0x00042AB0 File Offset: 0x000408B0
	public static method __m2mep@?L_DeleteMetaBitmap@@$$J0YAXPEAU_METABITMAP@@@Z;

	// Token: 0x040001E4 RID: 484 RVA: 0x00042AA0 File Offset: 0x000408A0
	public static method __m2mep@?L_GetMetafileInfo@@$$J0YAHPEAUHMETAFILE__@@PEAU_METABITMAP@@@Z;

	// Token: 0x040001E5 RID: 485 RVA: 0x00042A90 File Offset: 0x00040890
	public static method __m2mep@?L_PaintMetaBitmap@@$$J0YAHPEAUHDC__@@PEAU_METABITMAP@@PEAUtagRECT@@@Z;

	// Token: 0x040001E6 RID: 486 RVA: 0x00042A80 File Offset: 0x00040880
	public static method __m2mep@?L_AllocateMetaBitmapBits@@$$J0YAHPEAU_METABITMAP@@PEAPEAXPEAI@Z;

	// Token: 0x040001E7 RID: 487 RVA: 0x00042A70 File Offset: 0x00040870
	public static method __m2mep@?L_LoadMetaBitmap@@$$J0YAHPEA_WPEAU_METABITMAP@@@Z;

	// Token: 0x040001E8 RID: 488 RVA: 0x00042A60 File Offset: 0x00040860
	public static method __m2mep@?L_ParseMetaBits@@$$J0YAHPEAEIPEAU_METABITMAP@@H@Z;

	// Token: 0x040001E9 RID: 489 RVA: 0x00042A50 File Offset: 0x00040850
	public static method __m2mep@?L_CopyLeadRgnPtr@@$$J0YAPEAXPEAXPEAH@Z;

	// Token: 0x040001EA RID: 490 RVA: 0x00042A40 File Offset: 0x00040840
	public static method __m2mep@?L_CopyBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@0HH@Z;

	// Token: 0x040001EB RID: 491 RVA: 0x00042A30 File Offset: 0x00040830
	public static method __m2mep@?L_IntRotateBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HHH@Z;

	// Token: 0x040001EC RID: 492 RVA: 0x00042A20 File Offset: 0x00040820
	public static method __m2mep@?L_FlipBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001ED RID: 493 RVA: 0x00042A10 File Offset: 0x00040810
	public static method __m2mep@?L_ReverseBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x040001EE RID: 494 RVA: 0x00042A00 File Offset: 0x00040800
	public static method __m2mep@?L_SizeBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x040001EF RID: 495 RVA: 0x000429F0 File Offset: 0x000407F0
	public static method __m2mep@?L_CopyLeadRgn@@$$J0YAHPEAPEAU_LEADRGN@@PEAU1@@Z;

	// Token: 0x040001F0 RID: 496 RVA: 0x000429E0 File Offset: 0x000407E0
	public static method __m2mep@?L_ConvertHandleToRgn@@$$J0YAHPEAUHRGN__@@PEAPEAU_LEADRGN@@H@Z;

	// Token: 0x040001F1 RID: 497 RVA: 0x000429D0 File Offset: 0x000407D0
	public static method __m2mep@?L_SetBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAU_LEADRGN@@I@Z;

	// Token: 0x040001F2 RID: 498 RVA: 0x000429C0 File Offset: 0x000407C0
	public static method __m2mep@?L_OffsetLeadRgn@@$$J0YAHPEAU_LEADRGN@@HH@Z;

	// Token: 0x040001F3 RID: 499 RVA: 0x000429B0 File Offset: 0x000407B0
	public static method __m2mep@?L_IntShearBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001F4 RID: 500 RVA: 0x000429A0 File Offset: 0x000407A0
	public static method __m2mep@?L_IntSetBitmapRgnColor@@$$J0YAHPEAU_BITMAPHANDLE@@KI@Z;

	// Token: 0x040001F5 RID: 501 RVA: 0x00042990 File Offset: 0x00040790
	public static method __m2mep@?L_IntSetBitmapRgnMagicWand@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKKIH@Z;

	// Token: 0x040001F6 RID: 502 RVA: 0x00042980 File Offset: 0x00040780
	public static method __m2mep@?L_IntSetBitmapRgnRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x040001F7 RID: 503 RVA: 0x00042970 File Offset: 0x00040770
	public static method __m2mep@?L_FlipLeadRgn@@$$J0YAHPEAU_LEADRGN@@H@Z;

	// Token: 0x040001F8 RID: 504 RVA: 0x00042960 File Offset: 0x00040760
	public static method __m2mep@?L_RotateLeadRgn@@$$J0YAHPEAU_LEADRGN@@HHHHH@Z;

	// Token: 0x040001F9 RID: 505 RVA: 0x00042950 File Offset: 0x00040750
	public static method __m2mep@?L_FrameBitmapRgn2@@$$J0YAHPEAUHDC__@@PEAUHRGN__@@PEAUtagRECT@@I@Z;

	// Token: 0x040001FA RID: 506 RVA: 0x00042940 File Offset: 0x00040740
	public static method __m2mep@?L_GetDitherFlags@@$$J0YAXPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAH2@Z;

	// Token: 0x040001FB RID: 507 RVA: 0x00042930 File Offset: 0x00040730
	public static method __m2mep@?L_IntGetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAPEAUHRGN__@@PEAH@Z;

	// Token: 0x040001FC RID: 508 RVA: 0x00042920 File Offset: 0x00040720
	public static method __m2mep@?L_ConvertToMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001FD RID: 509 RVA: 0x00042910 File Offset: 0x00040710
	public static method __m2mep@?L_ConvertFromMetafile@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x040001FE RID: 510 RVA: 0x00042900 File Offset: 0x00040700
	public static method __m2mep@?L_ChangeToMetafile@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x040001FF RID: 511 RVA: 0x000428F0 File Offset: 0x000406F0
	public static method __m2mep@?L_ChangeFromMetafile@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000200 RID: 512 RVA: 0x000428E0 File Offset: 0x000406E0
	public static method __m2mep@?L_GetResizedRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAUtagRECT@@1PEAPEAUHRGN__@@PEAH@Z;

	// Token: 0x04000201 RID: 513 RVA: 0x000428D0 File Offset: 0x000406D0
	public static method __m2mep@?L_SegmentsToRegion@@$$J0YAHPEAPEAU_LEADRGN@@PEBUtagPOINT@@PEBW4tagL_SEGMENTTYPE@@II@Z;

	// Token: 0x04000202 RID: 514 RVA: 0x000428C0 File Offset: 0x000406C0
	public static method __m2mep@?L_RegionToSegments@@$$J0YAHPEAU_LEADRGN@@PEAPEAUtagPOINT@@PEAPEAW4tagL_SEGMENTTYPE@@PEAI@Z;

	// Token: 0x04000203 RID: 515 RVA: 0x000428B0 File Offset: 0x000406B0
	public static method __m2mep@?L_FreeRegionSegments@@$$J0YAXPEAPEAUtagPOINT@@PEAPEAW4tagL_SEGMENTTYPE@@@Z;

	// Token: 0x04000204 RID: 516 RVA: 0x000428A0 File Offset: 0x000406A0
	public static method __m2mep@?L_DIBToLead@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAX@Z;

	// Token: 0x04000205 RID: 517 RVA: 0x00042890 File Offset: 0x00040690
	public static method __m2mep@?L_CheckPaintCallbackData@@$$J0YAHPEAU_PAINTCALLBACKDATA@@0PEAU_BITMAPHANDLE@@PEAUtagRECT@@@Z;

	// Token: 0x04000206 RID: 518 RVA: 0x00042880 File Offset: 0x00040680
	public static method __m2mep@?L_AppendPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000207 RID: 519 RVA: 0x00042870 File Offset: 0x00040670
	public static method __m2mep@?L_CancelPlaybackWait@@$$J0YAHPEAUHPLAYBACK__@@@Z;

	// Token: 0x04000208 RID: 520 RVA: 0x00042860 File Offset: 0x00040660
	public static method __m2mep@?L_ChangeFromDDB@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUHBITMAP__@@PEAUHPALETTE__@@@Z;

	// Token: 0x04000209 RID: 521 RVA: 0x00042850 File Offset: 0x00040650
	public static method __m2mep@?L_ChangeToDDB@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400020A RID: 522 RVA: 0x00042840 File Offset: 0x00040640
	public static method __m2mep@?L_ClearPlaybackUpdateRect@@$$J0YAHPEAUHPLAYBACK__@@@Z;

	// Token: 0x0400020B RID: 523 RVA: 0x00042830 File Offset: 0x00040630
	public static method __m2mep@?L_ClipboardReady@@$$J0YAHXZ;

	// Token: 0x0400020C RID: 524 RVA: 0x00042820 File Offset: 0x00040620
	public static method __m2mep@?L_ConvertColorSpace@@$$J0YAHPEAE0HHH@Z;

	// Token: 0x0400020D RID: 525 RVA: 0x00042810 File Offset: 0x00040610
	public static method __m2mep@?L_ConvertFromDDB@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUHBITMAP__@@PEAUHPALETTE__@@@Z;

	// Token: 0x0400020E RID: 526 RVA: 0x00042800 File Offset: 0x00040600
	public static method __m2mep@?L_ConvertToDDB@@$$J0YAPEAUHBITMAP__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400020F RID: 527 RVA: 0x000427F0 File Offset: 0x000405F0
	public static method __m2mep@?L_CopyFromClipboard@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000210 RID: 528 RVA: 0x000427E0 File Offset: 0x000405E0
	public static method __m2mep@?L_CopyToClipboard@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000211 RID: 529 RVA: 0x000427D0 File Offset: 0x000405D0
	public static method __m2mep@?L_CreatePaintPalette@@$$J0YAPEAUHPALETTE__@@PEAUHDC__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000212 RID: 530 RVA: 0x000427C0 File Offset: 0x000405C0
	public static method __m2mep@?L_CreatePlayback@@$$J0YAHPEAPEAUHPLAYBACK__@@PEAU_BITMAPHANDLE@@PEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000213 RID: 531 RVA: 0x000427B0 File Offset: 0x000405B0
	public static method __m2mep@?L_DestroyPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAPEAUHBITMAPLIST__@@@Z;

	// Token: 0x04000214 RID: 532 RVA: 0x000427A0 File Offset: 0x000405A0
	public static method __m2mep@?L_GetDisplayMode@@$$J0YAIXZ;

	// Token: 0x04000215 RID: 533 RVA: 0x00042790 File Offset: 0x00040590
	public static method __m2mep@?L_GetPaintContrast@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000216 RID: 534 RVA: 0x00042780 File Offset: 0x00040580
	public static method __m2mep@?L_GetPaintGamma@@$$J0YAIPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000217 RID: 535 RVA: 0x00042770 File Offset: 0x00040570
	public static method __m2mep@?L_GetPaintIntensity@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000218 RID: 536 RVA: 0x00042760 File Offset: 0x00040560
	public static method __m2mep@?L_GetPlaybackDelay@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x04000219 RID: 537 RVA: 0x00042750 File Offset: 0x00040550
	public static method __m2mep@?L_GetPlaybackIndex@@$$J0YAHPEAUHPLAYBACK__@@PEAH@Z;

	// Token: 0x0400021A RID: 538 RVA: 0x00042740 File Offset: 0x00040540
	public static method __m2mep@?L_GetPlaybackState@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x0400021B RID: 539 RVA: 0x00042730 File Offset: 0x00040530
	public static method __m2mep@?L_GetPlaybackUpdateRect@@$$J0YAHPEAUHPLAYBACK__@@PEAUtagRECT@@H@Z;

	// Token: 0x0400021C RID: 540 RVA: 0x00042720 File Offset: 0x00040520
	public static method __m2mep@?L_PaintDC@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x0400021D RID: 541 RVA: 0x00042710 File Offset: 0x00040510
	public static method __m2mep@?L_PaintDCBuffer@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x0400021E RID: 542 RVA: 0x00042700 File Offset: 0x00040500
	public static method __m2mep@?L_PaintDCOverlayCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@HPEAUtagRECT@@222I@Z;

	// Token: 0x0400021F RID: 543 RVA: 0x000426F0 File Offset: 0x000404F0
	public static method __m2mep@?L_PaintDCBufferCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000220 RID: 544 RVA: 0x000426E0 File Offset: 0x000404E0
	public static method __m2mep@?L_PaintDCCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000221 RID: 545 RVA: 0x000426D0 File Offset: 0x000404D0
	public static method __m2mep@?L_PaintRgnDCCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000222 RID: 546 RVA: 0x000426C0 File Offset: 0x000404C0
	public static method __m2mep@?L_PaintRgnDCBufferCallback@@$$J0YAHPEAU_PAINTCALLBACKDATA@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000223 RID: 547 RVA: 0x000426B0 File Offset: 0x000404B0
	public static method __m2mep@?L_ProcessPlayback@@$$J0YAHPEAUHPLAYBACK__@@PEAI@Z;

	// Token: 0x04000224 RID: 548 RVA: 0x000426A0 File Offset: 0x000404A0
	public static method __m2mep@?L_RGBtoHSV@@$$J0YA?AU_HSVREF@@K@Z;

	// Token: 0x04000225 RID: 549 RVA: 0x00042690 File Offset: 0x00040490
	public static method __m2mep@?L_HSVtoRGB@@$$J0YAKU_HSVREF@@@Z;

	// Token: 0x04000226 RID: 550 RVA: 0x00042680 File Offset: 0x00040480
	public static method __m2mep@?L_SetDisplayMode@@$$J0YAIII@Z;

	// Token: 0x04000227 RID: 551 RVA: 0x00042670 File Offset: 0x00040470
	public static method __m2mep@?L_SetPaintContrast@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000228 RID: 552 RVA: 0x00042660 File Offset: 0x00040460
	public static method __m2mep@?L_SetPaintGamma@@$$J0YAHPEAU_BITMAPHANDLE@@I@Z;

	// Token: 0x04000229 RID: 553 RVA: 0x00042650 File Offset: 0x00040450
	public static method __m2mep@?L_SetPaintIntensity@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400022A RID: 554 RVA: 0x00042640 File Offset: 0x00040440
	public static method __m2mep@?L_SetPlaybackIndex@@$$J0YAHPEAUHPLAYBACK__@@H@Z;

	// Token: 0x0400022B RID: 555 RVA: 0x00042630 File Offset: 0x00040430
	public static method __m2mep@?L_UnderlayBitmap@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x0400022C RID: 556 RVA: 0x00042620 File Offset: 0x00040420
	public static method __m2mep@?L_ValidatePlaybackLines@@$$J0YAHPEAUHPLAYBACK__@@HH@Z;

	// Token: 0x0400022D RID: 557 RVA: 0x00042610 File Offset: 0x00040410
	public static method __m2mep@?L_WindowLevel@@$$J0YAHPEAU_BITMAPHANDLE@@HHPEAUtagRGBQUAD@@II@Z;

	// Token: 0x0400022E RID: 558 RVA: 0x00042600 File Offset: 0x00040400
	public static method __m2mep@?L_WindowLevelExt@@$$J0YAHPEAU_BITMAPHANDLE@@HHPEAUtagL_RGBQUAD16@@II@Z;

	// Token: 0x0400022F RID: 559 RVA: 0x000425F0 File Offset: 0x000403F0
	public static method __m2mep@?L_WindowLevelFillLUT@@$$J0YAHPEAUtagRGBQUAD@@IKKHHIIHHHI@Z;

	// Token: 0x04000230 RID: 560 RVA: 0x000425E0 File Offset: 0x000403E0
	public static method __m2mep@?L_WindowLevelFillLUT2@@$$J0YAHPEAUtagRGBQUAD@@IKKHHIIHHHI@Z;

	// Token: 0x04000231 RID: 561 RVA: 0x000425D0 File Offset: 0x000403D0
	public static method __m2mep@?L_WindowLevelFillLUTExt@@$$J0YAHPEAUtagL_RGBQUAD16@@IU1@1HHIIHHHI@Z;

	// Token: 0x04000232 RID: 562 RVA: 0x000425C0 File Offset: 0x000403C0
	public static method __m2mep@?L_GetBitmapClipSegments@@$$J0YAHPEAU_BITMAPHANDLE@@HPEAI1@Z;

	// Token: 0x04000233 RID: 563 RVA: 0x000425B0 File Offset: 0x000403B0
	public static method __m2mep@?L_GetBitmapClipSegmentsMax@@$$J0YAHPEAU_BITMAPHANDLE@@PEAI@Z;

	// Token: 0x04000234 RID: 564 RVA: 0x000425A0 File Offset: 0x000403A0
	public static method __m2mep@?L_PrintBitmap@@$$J0YAPEAUHDC__@@PEAU1@PEAU_BITMAPHANDLE@@HHHHH@Z;

	// Token: 0x04000235 RID: 565 RVA: 0x00042590 File Offset: 0x00040390
	public static method __m2mep@?L_PrintBitmapFast@@$$J0YAPEAUHDC__@@PEAU1@PEAU_BITMAPHANDLE@@HHHHH@Z;

	// Token: 0x04000236 RID: 566 RVA: 0x00042580 File Offset: 0x00040380
	public static method __m2mep@?L_ScreenCaptureBitmap@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@IPEAUtagRECT@@@Z;

	// Token: 0x04000237 RID: 567 RVA: 0x00042570 File Offset: 0x00040370
	public static method __m2mep@?L_BitmapHasRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000238 RID: 568 RVA: 0x00042560 File Offset: 0x00040360
	public static method __m2mep@?L_CreateMaskFromBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@0I@Z;

	// Token: 0x04000239 RID: 569 RVA: 0x00042550 File Offset: 0x00040350
	public static method __m2mep@?L_CurveToBezier@@$$J0YAHPEAU_CURVE@@PEAHPEAUtagPOINT@@@Z;

	// Token: 0x0400023A RID: 570 RVA: 0x00042540 File Offset: 0x00040340
	public static method __m2mep@?L_FrameBitmapRgn@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@I@Z;

	// Token: 0x0400023B RID: 571 RVA: 0x00042530 File Offset: 0x00040330
	public static method __m2mep@?L_ColorBitmapRgn@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@K@Z;

	// Token: 0x0400023C RID: 572 RVA: 0x00042520 File Offset: 0x00040320
	public static method __m2mep@?L_FreeBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400023D RID: 573 RVA: 0x00042510 File Offset: 0x00040310
	public static method __m2mep@?L_GetBitmapRgnArea@@$$J0YAHPEAU_BITMAPHANDLE@@PEA_K@Z;

	// Token: 0x0400023E RID: 574 RVA: 0x00042500 File Offset: 0x00040300
	public static method __m2mep@?L_GetBitmapRgnBounds@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@@Z;

	// Token: 0x0400023F RID: 575 RVA: 0x000424F0 File Offset: 0x000402F0
	public static method __m2mep@?L_GetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAPEAUHRGN__@@@Z;

	// Token: 0x04000240 RID: 576 RVA: 0x000424E0 File Offset: 0x000402E0
	public static method __m2mep@?L_IsPtInBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000241 RID: 577 RVA: 0x000424D0 File Offset: 0x000402D0
	public static method __m2mep@?L_OffsetBitmapRgn@@$$J0YAHPEAU_BITMAPHANDLE@@HH@Z;

	// Token: 0x04000242 RID: 578 RVA: 0x000424C0 File Offset: 0x000402C0
	public static method __m2mep@?L_PaintRgnDC@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222I@Z;

	// Token: 0x04000243 RID: 579 RVA: 0x000424B0 File Offset: 0x000402B0
	public static method __m2mep@?L_PaintRgnDCBuffer@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@222IPEAEHH@Z;

	// Token: 0x04000244 RID: 580 RVA: 0x000424A0 File Offset: 0x000402A0
	public static method __m2mep@?L_SetBitmapRgnColor@@$$J0YAHPEAU_BITMAPHANDLE@@KI@Z;

	// Token: 0x04000245 RID: 581 RVA: 0x00042490 File Offset: 0x00040290
	public static method __m2mep@?L_SetBitmapRgnColorHSVRange@@$$J0YAHPEAU_BITMAPHANDLE@@U_HSVREF@@1I@Z;

	// Token: 0x04000246 RID: 582 RVA: 0x00042480 File Offset: 0x00040280
	public static method __m2mep@?L_SetBitmapRgnColorRGBRange@@$$J0YAHPEAU_BITMAPHANDLE@@KKI@Z;

	// Token: 0x04000247 RID: 583 RVA: 0x00042470 File Offset: 0x00040270
	public static method __m2mep@?L_SetBitmapRgnMagicWand@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKI@Z;

	// Token: 0x04000248 RID: 584 RVA: 0x00042460 File Offset: 0x00040260
	public static method __m2mep@?L_SetBitmapRgnEllipse@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x04000249 RID: 585 RVA: 0x00042450 File Offset: 0x00040250
	public static method __m2mep@?L_SetBitmapRgnFromMask@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@0I@Z;

	// Token: 0x0400024A RID: 586 RVA: 0x00042440 File Offset: 0x00040240
	public static method __m2mep@?L_SetBitmapRgnHandle@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUHRGN__@@I@Z;

	// Token: 0x0400024B RID: 587 RVA: 0x00042430 File Offset: 0x00040230
	public static method __m2mep@?L_SetBitmapRgnPolygon@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagPOINT@@III@Z;

	// Token: 0x0400024C RID: 588 RVA: 0x00042420 File Offset: 0x00040220
	public static method __m2mep@?L_SetBitmapRgnRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@I@Z;

	// Token: 0x0400024D RID: 589 RVA: 0x00042410 File Offset: 0x00040210
	public static method __m2mep@?L_SetBitmapRgnRoundRect@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@HHI@Z;

	// Token: 0x0400024E RID: 590 RVA: 0x00042400 File Offset: 0x00040200
	public static method __m2mep@?L_SetBitmapRgnCurve@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAU_CURVE@@I@Z;

	// Token: 0x0400024F RID: 591 RVA: 0x000423F0 File Offset: 0x000401F0
	public static method __m2mep@?L_GetBitmapRgnData@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@HPEAX@Z;

	// Token: 0x04000250 RID: 592 RVA: 0x000423E0 File Offset: 0x000401E0
	public static method __m2mep@?L_SetBitmapRgnData@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@HPEAXI@Z;

	// Token: 0x04000251 RID: 593 RVA: 0x000423D0 File Offset: 0x000401D0
	public static method __m2mep@?L_SetBitmapRgnClip@@$$J0YAHPEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x04000252 RID: 594 RVA: 0x000423C0 File Offset: 0x000401C0
	public static method __m2mep@?L_GetBitmapRgnClip@@$$J0YAHPEAU_BITMAPHANDLE@@PEAH@Z;

	// Token: 0x04000253 RID: 595 RVA: 0x000423B0 File Offset: 0x000401B0
	public static method __m2mep@?L_GetBitmapRgnBoundsClip@@$$J0YAHPEAU_BITMAPHANDLE@@PEAU_RGNXFORM@@PEAUtagRECT@@@Z;

	// Token: 0x04000254 RID: 596 RVA: 0x000423A0 File Offset: 0x000401A0
	public static method __m2mep@?L_ConvertFromWMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000255 RID: 597 RVA: 0x00042390 File Offset: 0x00040190
	public static method __m2mep@?L_ConvertFromWMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@IIK@Z;

	// Token: 0x04000256 RID: 598 RVA: 0x00042380 File Offset: 0x00040180
	public static method __m2mep@?L_ChangeFromWMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@II@Z;

	// Token: 0x04000257 RID: 599 RVA: 0x00042370 File Offset: 0x00040170
	public static method __m2mep@?L_ChangeFromWMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHMETAFILE__@@IIK@Z;

	// Token: 0x04000258 RID: 600 RVA: 0x00042360 File Offset: 0x00040160
	public static method __m2mep@?L_ConvertToWMF@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000259 RID: 601 RVA: 0x00042350 File Offset: 0x00040150
	public static method __m2mep@?L_ChangeToWMF@@$$J0YAPEAUHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400025A RID: 602 RVA: 0x00042340 File Offset: 0x00040140
	public static method __m2mep@?L_ConvertFromEMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@II@Z;

	// Token: 0x0400025B RID: 603 RVA: 0x00042330 File Offset: 0x00040130
	public static method __m2mep@?L_ConvertFromEMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@IIK@Z;

	// Token: 0x0400025C RID: 604 RVA: 0x00042320 File Offset: 0x00040120
	public static method __m2mep@?L_ChangeFromEMF@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@II@Z;

	// Token: 0x0400025D RID: 605 RVA: 0x00042310 File Offset: 0x00040110
	public static method __m2mep@?L_ChangeFromEMF2@@$$J0YAHPEAU_BITMAPHANDLE@@IPEAUHENHMETAFILE__@@IIK@Z;

	// Token: 0x0400025E RID: 606 RVA: 0x00042300 File Offset: 0x00040100
	public static method __m2mep@?L_ConvertToEMF@@$$J0YAPEAUHENHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x0400025F RID: 607 RVA: 0x000422F0 File Offset: 0x000400F0
	public static method __m2mep@?L_ChangeToEMF@@$$J0YAPEAUHENHMETAFILE__@@PEAU_BITMAPHANDLE@@@Z;

	// Token: 0x04000260 RID: 608 RVA: 0x000422E0 File Offset: 0x000400E0
	public static method __m2mep@?L_PaintDCOverlay@@$$J0YAHPEAUHDC__@@PEAU_BITMAPHANDLE@@HPEAUtagRECT@@222I@Z;

	// Token: 0x04000261 RID: 609 RVA: 0x000422D0 File Offset: 0x000400D0
	public static method __m2mep@?L_SetBitmapRgnBorder@@$$J0YAHPEAU_BITMAPHANDLE@@HHKKKI@Z;

	// Token: 0x04000262 RID: 610 RVA: 0x000422C0 File Offset: 0x000400C0
	public static method __m2mep@?L_CalculatePaintModeRectangle@@$$J0YAHIIPEAUtagRECT@@III@Z;

	// Token: 0x04000263 RID: 611 RVA: 0x000422B0 File Offset: 0x000400B0
	public static method __m2mep@?L_PaintDCCMYKArray@@$$J0YAHPEAUHDC__@@PEAPEAU_BITMAPHANDLE@@IPEAUtagRECT@@222IPEAX@Z;

	// Token: 0x04000264 RID: 612 RVA: 0x000422A0 File Offset: 0x000400A0
	public static method __m2mep@?L_DoubleBufferEnable@@$$J0YAHPEAXH@Z;

	// Token: 0x04000265 RID: 613 RVA: 0x00042290 File Offset: 0x00040090
	public static method __m2mep@?L_DoubleBufferCreateHandle@@$$J0YAHPEAPEAX@Z;

	// Token: 0x04000266 RID: 614 RVA: 0x00042280 File Offset: 0x00040080
	public static method __m2mep@?L_DoubleBufferDestroyHandle@@$$J0YAHPEAX@Z;

	// Token: 0x04000267 RID: 615 RVA: 0x00042270 File Offset: 0x00040070
	public static method __m2mep@?L_DoubleBufferBegin@@$$J0YAPEAUHDC__@@PEAXPEAU1@HH@Z;

	// Token: 0x04000268 RID: 616 RVA: 0x00042260 File Offset: 0x00040060
	public static method __m2mep@?L_DoubleBufferEnd@@$$J0YAHPEAXPEAUHDC__@@@Z;

	// Token: 0x04000269 RID: 617 RVA: 0x00042250 File Offset: 0x00040050
	public static method __m2mep@?L_StartMagGlass@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@PEAUtagRECT@@PEAU_MAGGLASSOPTIONS@@P6AH0HHPEAE_KPEAX@Z6@Z;

	// Token: 0x0400026A RID: 618 RVA: 0x00042240 File Offset: 0x00040040
	public static method __m2mep@?L_StopMagGlass@@$$J0YAHPEAUHWND__@@@Z;

	// Token: 0x0400026B RID: 619 RVA: 0x00042230 File Offset: 0x00040030
	public static method __m2mep@?L_UpdateMagGlassRect@@$$J0YAHPEAUHWND__@@PEAUtagRECT@@@Z;

	// Token: 0x0400026C RID: 620 RVA: 0x00042220 File Offset: 0x00040020
	public static method __m2mep@?L_UpdateMagGlassPaintFlags@@$$J0YAHPEAUHWND__@@I@Z;

	// Token: 0x0400026D RID: 621 RVA: 0x00042210 File Offset: 0x00040010
	public static method __m2mep@?L_UpdateMagGlass@@$$J0YAHPEAUHWND__@@PEAKPEAEHHH@Z;

	// Token: 0x0400026E RID: 622 RVA: 0x00042200 File Offset: 0x00040000
	public static method __m2mep@?L_UpdateMagGlassBitmap@@$$J0YAHPEAUHWND__@@PEAU_BITMAPHANDLE@@H@Z;

	// Token: 0x0400026F RID: 623 RVA: 0x000421F0 File Offset: 0x0003FFF0
	public static method __m2mep@?L_WindowHasMagGlass@@$$J0YAHPEAUHWND__@@@Z;

	// Token: 0x04000270 RID: 624 RVA: 0x000421E0 File Offset: 0x0003FFE0
	public static method __m2mep@?L_SetMagGlassOwnerDrawCallback@@$$J0YAHPEAUHWND__@@P6AH0PEAUHDC__@@HHPEAUtagRECT@@PEAX@Z3@Z;

	// Token: 0x04000271 RID: 625 RVA: 0x000421D0 File Offset: 0x0003FFD0
	public static method __m2mep@?L_SetMagGlassPaintOptions@@$$J0YAHPEAUHWND__@@PEAU_MAGGLASSPAINTOPTIONS@@@Z;

	// Token: 0x04000272 RID: 626 RVA: 0x000421C0 File Offset: 0x0003FFC0
	public static method __m2mep@?L_ShowMagGlass@@$$J0YAHPEAUHWND__@@H@Z;

	// Token: 0x04000273 RID: 627 RVA: 0x000421B0 File Offset: 0x0003FFB0
	public static method __m2mep@?L_SetMagGlassPos@@$$J0YAHPEAUHWND__@@HH@Z;

	// Token: 0x04000274 RID: 628 RVA: 0x000421A0 File Offset: 0x0003FFA0
	public static method __m2mep@?L_UpdateMagGlassShape@@$$J0YAHPEAUHWND__@@IPEAUHRGN__@@@Z;

	// Token: 0x04000275 RID: 629 RVA: 0x00042190 File Offset: 0x0003FF90
	public static method __m2mep@?L_CreateGdiPlusPaintCallbacks@@$$J0YAHQEAU_GDIPLUSPAINTCALLBACKOPTIONS@@PEAU_BITMAPHANDLE@@PEAU_PAINTCALLBACKDATA@@@Z;

	// Token: 0x04000276 RID: 630 RVA: 0x00042180 File Offset: 0x0003FF80
	public static method __m2mep@?L_FreeGdiPlusPaintCallbacks@@$$J0YAHPEAU_PAINTCALLBACKDATA@@@Z;

	// Token: 0x04000277 RID: 631 RVA: 0x00014EC0 File Offset: 0x000130C0
	internal static $ArrayType$$$BY0CI@$$CB_W ??_C@_1FA@JONDKDHP@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAJ?$AAb?$AAg?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000278 RID: 632 RVA: 0x00014F10 File Offset: 0x00013110
	internal static $ArrayType$$$BY04$$CB_W ??_C@_19NAMBPOFA@?$AAJ?$AAB?$AAI?$AAG?$AA?$AA@;

	// Token: 0x04000279 RID: 633 RVA: 0x00014DC0 File Offset: 0x00012FC0
	internal static $ArrayType$$$BY0BAA@$$CBE uSTSection2;

	// Token: 0x0400027A RID: 634 RVA: 0x000149C0 File Offset: 0x00012BC0
	internal static $ArrayType$$$BY0BAA@$$CBH nPixSection2;

	// Token: 0x0400027B RID: 635 RVA: 0x000148C0 File Offset: 0x00012AC0
	internal static $ArrayType$$$BY0BAA@$$CBE uSTSection1;

	// Token: 0x0400027C RID: 636 RVA: 0x000144C0 File Offset: 0x000126C0
	internal static $ArrayType$$$BY0BAA@$$CBH nPixSection1;

	// Token: 0x0400027D RID: 637 RVA: 0x00040630 File Offset: 0x0003E430
	internal static $ArrayType$$$BY0BLAA@E JBG_DPTABLE;

	// Token: 0x0400027E RID: 638 RVA: 0x0003F630 File Offset: 0x0003D430
	internal static $ArrayType$$$BY0BAAA@E JBG_RESRED;

	// Token: 0x0400027F RID: 639 RVA: 0x0003F5B0 File Offset: 0x0003D3B0
	internal static $ArrayType$$$BY0HB@E JBG_NLPS;

	// Token: 0x04000280 RID: 640 RVA: 0x0003F530 File Offset: 0x0003D330
	internal static $ArrayType$$$BY0HB@E JBG_NMPS;

	// Token: 0x04000281 RID: 641 RVA: 0x0003F440 File Offset: 0x0003D240
	internal static $ArrayType$$$BY0HB@F JBG_LSZ;

	// Token: 0x04000282 RID: 642 RVA: 0x000144A0 File Offset: 0x000126A0
	internal static $ArrayType$$$BY172$$CBE Sequence;

	// Token: 0x04000283 RID: 643 RVA: 0x00044250 File Offset: 0x00042050
	public static method __m2mep@??$L_ChrMemory@E@LT_Namespace@@$$FYAPEBEPEBEH_K@Z;

	// Token: 0x04000284 RID: 644 RVA: 0x00044240 File Offset: 0x00042040
	public static method __m2mep@??$L_CopyMemory@EE@LT_Namespace@@$$FYAXPEAEPEBE_K@Z;

	// Token: 0x04000285 RID: 645 RVA: 0x00042170 File Offset: 0x0003FF70
	public static method __m2mep@?abs@@$$FYAJJ@Z;

	// Token: 0x04000286 RID: 646 RVA: 0x00014F20 File Offset: 0x00013120
	internal static $ArrayType$$$BY0CN@$$CB_W ??_C@_1FK@GLGPFACC@?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AA?4?$AA?4?$AA?2?$AAA?$AAP?$AAI?$AA?2?$AAF?$AAi?$AAl?$AAt?$AAe?$AAr?$AAs?$AA?2?$AAJ?$AAb?$AAg?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2@;

	// Token: 0x04000287 RID: 647 RVA: 0x000143A0 File Offset: 0x000125A0
	internal static $ArrayType$$$BY0BAA@$$CBE TIFFBitRevTable;

	// Token: 0x04000288 RID: 648 RVA: 0x00044230 File Offset: 0x00042030
	public static method __m2mep@??$L_SetMemory@E@LT_Namespace@@$$FYAXPEAEH_K@Z;

	// Token: 0x04000289 RID: 649 RVA: 0x00044220 File Offset: 0x00042020
	public static method __m2mep@??$L_SetMemory@X@LT_Namespace@@$$FYAXPEAXH_K@Z;

	// Token: 0x0400028A RID: 650 RVA: 0x00042160 File Offset: 0x0003FF60
	public static method __m2mep@?frexpf@@$$J0YAMMPEAH@Z;

	// Token: 0x0400028B RID: 651 RVA: 0x00044210 File Offset: 0x00042010
	public static method __m2mep@?frexp@@$$FYAMMPEAH@Z;

	// Token: 0x0400028C RID: 652 RVA: 0x00042150 File Offset: 0x0003FF50
	public static method __m2mep@?ceil@@$$FYAMM@Z;

	// Token: 0x0400028D RID: 653 RVA: 0x00042140 File Offset: 0x0003FF40
	public static method __m2mep@?fabsf@@$$J0YAMM@Z;

	// Token: 0x0400028E RID: 654 RVA: 0x00044200 File Offset: 0x00042000
	public static method __m2mep@?fabs@@$$FYAMM@Z;

	// Token: 0x0400028F RID: 655 RVA: 0x00014190 File Offset: 0x00012390
	public static $ArrayType$$$BY0A@P6AXXZ __xc_z;

	// Token: 0x04000290 RID: 656 RVA: 0x0003F004 File Offset: 0x0003CE04
	public static volatile uint __native_vcclrit_reason;

	// Token: 0x04000291 RID: 657 RVA: 0x00014188 File Offset: 0x00012388
	public static $ArrayType$$$BY0A@P6AXXZ __xc_a;

	// Token: 0x04000292 RID: 658 RVA: 0x00014198 File Offset: 0x00012398
	public static $ArrayType$$$BY0A@P6AHXZ __xi_a;

	// Token: 0x04000293 RID: 659 RVA: 0x00045180 File Offset: 0x00042F80
	public static volatile __enative_startup_state __native_startup_state;

	// Token: 0x04000294 RID: 660 RVA: 0x000141A8 File Offset: 0x000123A8
	public static $ArrayType$$$BY0A@P6AHXZ __xi_z;

	// Token: 0x04000295 RID: 661 RVA: 0x00045188 File Offset: 0x00042F88
	public unsafe static volatile void* __native_startup_lock;

	// Token: 0x04000296 RID: 662 RVA: 0x0003F000 File Offset: 0x0003CE00
	public static volatile uint __native_dllmain_reason;
}
